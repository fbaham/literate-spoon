using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Application.Features.Equipos.Models;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Equipos.Services;

/// <summary>
/// Carga de resultados (botón "Incorporar" de <c>Menu82</c>). Siempre la inicia el usuario: el legacy no carga solo
/// desde esta ventana y el significado de <c>instanciasdefL.carga</c> es ambiguo, así que se trata como manual.
/// </summary>
public sealed partial class EquipoCommunicationService
{
    /// <summary>Estados en que un resultado se puede escribir; cualquier otro (validado, revisado...) no se toca.</summary>
    public static readonly IReadOnlyList<string> OpenStates =
        ["Ingresado", "Solicitado", "Procesado", "Recepcionado", "Recibido", "Intermedio", "Digitado"];

    /// <summary>Tamaño de las columnas <c>resultadoN</c>.</summary>
    private const int ResultLength = 250;

    public async Task<InformeCarga> PreviewAsync(
        SolicitudCarga request, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var (items, notes) = await ResolveAsync(request, cancellationToken);

        return new InformeCarga(items.Select(i => i.Result).ToList(), notes);
    }

    public async Task<InformeCarga> LoadAsync(SolicitudCarga request, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var session = _session.Current ?? throw new ForbiddenAccessException("Debe iniciar sesión.");
        var (items, notes) = await ResolveAsync(request, cancellationToken);
        var results = new List<ResultadoEquipo>();
        var loaded = 0;

        foreach (var (result, change, label, _) in items)
        {
            if (result.Situacion != SituacionResultado.Listo || change is null)
            {
                results.Add(result);
                continue;
            }

            var now = _calendar.ToClinicalTime(_time.GetUtcNow());
            var audit = new AuditoriaCarga(
                now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture),
                $"{label}= {result.Valor}; ",
                session.User.Codigo,
                session.Station);

            if (await _data.ApplyResultAsync(change, audit, cancellationToken))
            {
                loaded++;
                results.Add(result with { Situacion = SituacionResultado.Cargado });
            }
            else
            {
                results.Add(result with
                {
                    Situacion = SituacionResultado.NoCargado,
                    Motivo = "La petición cambió mientras se cargaba; vuelva a analizar.",
                });
            }
        }

        _logger.LogInformation("{Count} resultados incorporados desde la instancia {Instance} por {User}.",
            loaded, request.Instancia, session.User.Codigo);

        return new InformeCarga(results, notes);
    }

    private async Task<(List<Item> Items, IReadOnlyList<string> Notes)> ResolveAsync(
        SolicitudCarga request, CancellationToken cancellationToken)
    {
        var instance = await _config.FindInstanceAsync(request.Instancia, cancellationToken)
            ?? throw new NotFoundException($"La instancia {InstanciaEquipo.NombreDe(request.Instancia)} ya no existe.");
        var code = (await _config.GetAnalyzersAsync(cancellationToken))
            .FirstOrDefault(a => string.Equals(a.Nombre, instance.Analizador, StringComparison.OrdinalIgnoreCase))
            ?.Sigla.Trim() ?? string.Empty;

        if (!AnalyzerParsers.IsSupported(code))
        {
            return ([], ["El sistema no interpreta las tramas de este analizador; no se carga nada."]);
        }

        // El Vitros depende de cómo venía cortada cada fila del programa de captura anterior.
        if (code == AnalyzerParsers.Vitros250 && request.Entradas.Any(e => e.Agente == EntradaRegistro.AgentePropio))
        {
            return ([],
            [
                "Las tramas del Vitros 250 recibidas por AliquaLab no se pueden interpretar: se desconoce cómo se "
                + "dividían en filas. No se carga nada.",
            ]);
        }

        var mappings = await _data.GetMappingsAsync(request.Instancia, cancellationToken);
        var reading = AnalyzerParsers.Parse(
            code, request.Entradas.Select(e => e.Registro).ToList(), instance, mappings, request.FechaCompacta);
        var numbering = (await _data.GetOrderNumberingAsync(cancellationToken)).Trim();
        var items = new List<Item>();

        foreach (var sample in reading.Muestras)
        {
            var problem = string.Empty;
            OrdenEncontrada? order = null;
            IReadOnlyList<PeticionEquipo> requests = [];

            if (instance.DigitosOrden <= 0
                || !long.TryParse(sample.Orden.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                || number <= 0)
            {
                problem = "La muestra no trae un número de orden válido.";
            }
            else
            {
                var orders = await _data.FindOrdersAsync(numbering, number, request.Fecha, cancellationToken);

                if (orders.Count != 1)
                {
                    problem = orders.Count == 0
                        ? "No hay una orden con ese número en la fecha seleccionada."
                        : "Hay más de una orden con ese número.";
                }
                else
                {
                    order = orders[0];

                    try
                    {
                        requests = await _data.GetRequestsAsync(order.Tabla, order.Unico, cancellationToken);
                    }
                    catch (NotFoundException)
                    {
                        problem = "No se encontraron las peticiones de la orden.";
                    }
                }
            }

            foreach (var value in sample.Valores)
            {
                var targets = mappings.Where(m => m.Habilitado && (value.Linea is { } line
                    ? m.Linea == line
                    : string.Equals(m.IdTecnica, value.Item, StringComparison.Ordinal)
                        && (value.Categoria is null
                            || string.Equals(m.Categoria.Trim(), value.Categoria, StringComparison.Ordinal))));

                foreach (var mapping in targets)
                {
                    var read = new ResultadoEquipo
                    {
                        Orden = sample.Orden,
                        Item = value.Item,
                        Examen = mapping.Examen,
                        Valor = value.Valor,
                    };

                    items.Add(order is null || problem.Length > 0
                        ? new Item(read with { Motivo = problem })
                        : Match(code, read, mapping, order, requests));
                }
            }
        }

        return (Deduplicate(items), reading.Avisos);
    }

    /// <summary>Ubica el único lugar de la orden que corresponde al mapeo.</summary>
    private static Item Match(
        string code, ResultadoEquipo read, MapeoEquipo mapping, OrdenEncontrada order,
        IReadOnlyList<PeticionEquipo> requests)
    {
        // BF-6800 y Advia comparan el código completo de 20 caracteres; H9 y Vitros, solo el examen.
        var byCode = code is AnalyzerParsers.Bf6800 or AnalyzerParsers.Advia560;
        var wanted = byCode ? mapping.Codigo : mapping.Examen.Trim();
        var places = new List<(PeticionEquipo Request, int Position, string Text)>();

        foreach (var request in requests.Where(r => r.Comunicable))
        {
            for (var n = 0; n < request.Resultados.Count; n++)
            {
                var text = request.Resultados[n];
                var key = byCode ? AnalyzerParsers.Mid(text, 1, 20) : AnalyzerParsers.Mid(text, 5, 15).Trim();

                if (wanted.Length > 0 && string.Equals(key, wanted, StringComparison.Ordinal))
                {
                    places.Add((request, n + 1, text));
                    break;
                }
            }
        }

        if (places.Count != 1)
        {
            return Rejected(places.Count == 0
                ? "La orden no tiene un examen comunicable para este dato."
                : "El examen está más de una vez en la orden.");
        }

        var (target, position, current) = places[0];
        var end = current.Length > 20 ? current.IndexOf('|', 20) : -1;

        if (end < 0)
        {
            return Rejected("El resultado de la petición no tiene el formato esperado.");
        }

        var previous = current[20..end];
        var place = (order.Tabla, order.Unico, target.Linea, position);

        if (ResultFormat.Apply(code, mapping.Formato, read.Valor) is not { } value)
        {
            return Rejected("El valor recibido no es válido para el formato configurado.");
        }

        read = read with { Valor = value, ValorActual = previous };

        if (target.Cerrada || !OpenStates.Contains(target.Estado, StringComparer.Ordinal))
        {
            return Rejected($"La petición está cerrada (estado \"{target.Estado}\"); no se modifica.");
        }

        if (string.Equals(previous, value, StringComparison.Ordinal))
        {
            return new Item(read with { Situacion = SituacionResultado.SinCambios }, Place: place);
        }

        var updated = current[..20] + value + current[end..];

        if (updated.Length > ResultLength)
        {
            return Rejected("El resultado no cabe en la petición.");
        }

        return new Item(
            read with { Situacion = SituacionResultado.Listo },
            new CambioResultado(order.Tabla, order.Unico, target.Linea, position, current, updated),
            target.Sigla.Length > 0 ? target.Sigla : mapping.Examen,
            place);

        Item Rejected(string reason) => new(read with { Motivo = reason });
    }

    /// <summary>
    /// Una trama repetida produce el mismo cambio: se deja uno. Si la selección trae valores distintos para el mismo
    /// lugar, no se carga ninguno.
    /// </summary>
    private static List<Item> Deduplicate(List<Item> items)
    {
        var output = new List<Item>();

        foreach (var group in items.GroupBy(i => i.Place ?? i.Result))
        {
            if (group.Select(i => i.Result.Valor).Distinct(StringComparer.Ordinal).Count() > 1)
            {
                output.AddRange(group.Select(i => new Item(i.Result with
                {
                    Situacion = SituacionResultado.NoCargado,
                    Motivo = "La selección trae valores distintos para el mismo examen; marque solo una trama.",
                })));
            }
            else
            {
                output.Add(group.First());
            }
        }

        return output;
    }

    /// <param name="Place">Lugar de la petición al que apunta, si se identificó.</param>
    private sealed record Item(
        ResultadoEquipo Result, CambioResultado? Change = null, string Label = "", object? Place = null);
}
