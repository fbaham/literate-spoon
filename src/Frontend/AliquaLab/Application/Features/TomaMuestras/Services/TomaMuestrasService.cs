using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.TomaMuestras.Services;

/// <summary>
/// Reglas de <c>Menu21_TomadeMuestras</c>: leer la etiqueta de un tubo, mostrar la orden y registrar cuándo se tomó la
/// muestra.
/// </summary>
/// <remarks>
/// Diferencias con el legacy: leer un código no graba nada (las etiquetas que falten se graban junto con la toma); las
/// etiquetas ya grabadas, que son las impresas, no se regeneran; y las que faltan se arman con las reglas del ingreso de
/// órdenes (<c>parametrosgloL.contenido</c> y largo de cada categoría).
/// </remarks>
public sealed class TomaMuestrasService : ITomaMuestrasService
{
    private const int PrefixLength = 2;
    private const int DayDigits = 3;
    private const int DefaultDigits = 8;

    private readonly ITomaMuestrasData _data;
    private readonly IOrdenData _orders;
    private readonly IPacienteService _patients;
    private readonly ILookupService _lookups;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<RegistroTomaInput> _validator;
    private readonly ILogger<TomaMuestrasService> _logger;

    public TomaMuestrasService(
        ITomaMuestrasData data,
        IOrdenData orders,
        IPacienteService patients,
        ILookupService lookups,
        IAuthorizationService authorization,
        IValidator<RegistroTomaInput> validator,
        ILogger<TomaMuestrasService> logger)
    {
        _data = data;
        _orders = orders;
        _patients = patients;
        _lookups = lookups;
        _authorization = authorization;
        _validator = validator;
        _logger = logger;
    }

    public async Task<TomaOrdenDto> FindByBarcodeAsync(
        string barcode, DateOnly attentionDate, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var code = (barcode ?? string.Empty).Trim();
        var parameters = await _data.GetParametersAsync(cancellationToken);
        var candidates = await SearchAsync(code, attentionDate, parameters, cancellationToken);
        var loaded = new List<(Orden Order, Samples Samples)>(candidates.Count);

        foreach (var candidate in candidates)
        {
            var order = await _orders.GetAsync(candidate.Periodo, candidate.Unico, cancellationToken);

            if (order is not null)
            {
                order = order with { Numero = candidate.Numero };
                loaded.Add((order, await BuildSamplesAsync(order, parameters, cancellationToken)));
            }
        }

        // Con numeración por centro varias órdenes comparten número: decide la etiqueta leída.
        var matching = loaded
            .Where(x => x.Samples.List.Any(m => string.Equals(m.CodigoBarras, code, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        var chosen = matching.Count > 0 ? matching : loaded;

        return chosen.Count switch
        {
            0 => throw new NotFoundException("No se encontró una orden para ese código de barras."),
            1 => await ToDtoAsync(chosen[0].Order, chosen[0].Samples, cancellationToken),
            _ => throw new ConflictException(
                "El código de barras corresponde a más de una orden; no se puede identificar al paciente."),
        };
    }

    public async Task RegisterAsync(RegistroTomaInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _validator.ValidateRequestAsync(input, cancellationToken);

        var period = await _orders.FindPeriodAsync(input.Unico, cancellationToken);
        var order = period is null ? null : await _orders.GetAsync(period.Value, input.Unico, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("No se encontró la orden.");
        }

        var parameters = await _data.GetParametersAsync(cancellationToken);
        var number = await _data.FindNumberAsync(parameters.Numeracion, order.Unico, cancellationToken);
        var samples = await BuildSamplesAsync(
            order with { Numero = number ?? order.Numero }, parameters, cancellationToken);

        await _data.SaveSamplingAsync(
            order.Periodo, order.Unico, order.Procedencia, input.Tomada, samples.Missing, cancellationToken);

        _logger.LogInformation("Toma de muestra registrada en la orden {Order}.", order.Unico);
    }

    private static ValidationException InvalidBarcode()
    {
        return new ValidationException(
            new[] { new ValidationError("Codigo", "El código de barras no corresponde a una etiqueta de muestra.") });
    }

    private async Task<IReadOnlyList<OrdenIndice>> SearchAsync(
        string code, DateOnly attentionDate, ParametrosTomaMuestras parameters, CancellationToken cancellationToken)
    {
        // Los dos primeros caracteres son la categoría de la muestra.
        var digits = code.Length > PrefixLength ? code[PrefixLength..] : string.Empty;
        var numbering = parameters.Numeracion;
        var date = attentionDate;

        if (parameters.Contenido == ContenidoCodigoBarra.NumeroInterno)
        {
            numbering = "unico";
        }
        else if (parameters.Contenido == ContenidoCodigoBarra.DiaYFolio)
        {
            if (digits.Length <= DayDigits
                || !int.TryParse(digits.AsSpan(0, DayDigits), NumberStyles.None, CultureInfo.InvariantCulture, out var day)
                || day < 1
                || day > (DateTime.IsLeapYear(date.Year) ? 366 : 365))
            {
                throw InvalidBarcode();
            }

            date = new DateOnly(date.Year, 1, 1).AddDays(day - 1);
            digits = digits[DayDigits..];
        }

        if (!long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number <= 0)
        {
            throw InvalidBarcode();
        }

        return await _data.FindOrdersAsync(numbering, number, date, cancellationToken);
    }

    /// <summary>
    /// Muestras de los exámenes pendientes. Usa las etiquetas grabadas; a un examen sin ellas se le asignan la de su
    /// categoría y, si esa ya la aporta otro examen (o no tiene), las de las prestaciones que contiene.
    /// </summary>
    private async Task<Samples> BuildSamplesAsync(
        Orden order, ParametrosTomaMuestras parameters, CancellationToken cancellationToken)
    {
        var requests = order.Peticiones.Where(p => p.Situacion != EstadoOrden.Eliminado).ToList();
        var exams = (await _data.GetExamsAsync(requests.Select(p => p.Examen).Distinct().ToList(), cancellationToken))
            .ToDictionary(e => e.Codigo, StringComparer.OrdinalIgnoreCase);
        var categories = (await _data.GetCategoriesAsync(cancellationToken))
            .ToDictionary(c => c.Codigo, StringComparer.OrdinalIgnoreCase);
        var codes = new List<string>();
        var missing = new Dictionary<int, string>();

        string CodeFor(string category)
        {
            return EtiquetasMuestra.Codigo(
                category, parameters.Contenido, categories.GetValueOrDefault(category)?.Digitos ?? DefaultDigits,
                order.Numero, order.Unico, order.FechaAtencion);
        }

        var generatedByLine = EtiquetasPorExamen.Generar(requests, exams, CodeFor);

        foreach (var request in requests)
        {
            if (request.Situacion.EsValidado())
            {
                continue;
            }

            var stored = EtiquetasMuestra.Leer(request.Etiquetas);

            if (stored.Count == 0 && generatedByLine.TryGetValue(request.Linea, out var generated))
            {
                var text = EtiquetasMuestra.Componer(generated);
                missing[request.Linea] = text;
                stored = EtiquetasMuestra.Leer(text);
            }

            codes.AddRange(stored);
        }

        var list = codes
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(code => new MuestraDto(
                code,
                categories.GetValueOrDefault(code.Length > PrefixLength ? code[..PrefixLength] : code)?.Descripcion
                    ?? string.Empty))
            .ToList();

        return new Samples(list, missing, exams);
    }

    private async Task<TomaOrdenDto> ToDtoAsync(Orden order, Samples samples, CancellationToken cancellationToken)
    {
        var patient = await _patients.GetAsync(order.IdPaciente, cancellationToken);
        var exams = new List<ExamenTomaDto>();

        foreach (var request in order.Peticiones.Where(p => p.Situacion != EstadoOrden.Eliminado))
        {
            var exam = samples.Exams.GetValueOrDefault(request.Examen);
            var section = await _lookups.GetNameAsync(
                TipoElemento.Seccion, exam?.Seccion, cancellationToken: cancellationToken);
            var name = exam is null || exam.Nombre.Length == 0 ? request.Examen : exam.Nombre;
            exams.Add(new ExamenTomaDto(request.Linea, name, section));
        }

        var data = new List<DatoOrdenDto>();

        foreach (var number in Orden.NumerosDeElemento)
        {
            var code = order.Elementos.GetValueOrDefault(number, string.Empty);

            if (code.Length == 0)
            {
                continue;
            }

            var label = await _lookups.GetElementLabelAsync(number, cancellationToken);

            if (label.Length == 0)
            {
                continue;
            }

            var value = number == 16
                ? await _lookups.GetNameAsync(Catalogo.Elemento16, code, cancellationToken: cancellationToken)
                : await _lookups.GetNameAsync((TipoElemento)number, code, cancellationToken: cancellationToken);
            data.Add(new DatoOrdenDto(label, value.Length > 0 ? value : code));
        }

        return new TomaOrdenDto
        {
            Unico = order.Unico,
            Numero = order.Numero,
            FechaAtencion = order.FechaAtencion,
            TomaRegistrada = new FechasHorasOrden(order.FechasHoras).TomaDeMuestra,
            Paciente = patient.Nombre,
            Documento = patient.Cedula,
            Sexo = patient.Sexo,
            Edad = patient.Edad,
            Datos = data,
            Observacion = order.Observacion,
            Urgente = order.Urgente,
            Examenes = exams,
            Muestras = samples.List,
        };
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.TomaMuestras);
    }

    private sealed record Samples(
        IReadOnlyList<MuestraDto> List,
        IReadOnlyDictionary<int, string> Missing,
        IReadOnlyDictionary<string, ExamenMuestra> Exams);
}
