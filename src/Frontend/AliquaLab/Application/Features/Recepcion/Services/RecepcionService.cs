using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Application.Features.TomaMuestras.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Recepcion.Services;

/// <summary>
/// Reglas de <c>Menu22_Recepcion</c>: ver los tubos de las órdenes de un día, registrar la condición con que llegan,
/// mantener las condiciones y enviar los rechazos.
/// </summary>
/// <remarks>
/// Diferencias con el legacy: consultar no graba (el legacy borraba y regeneraba las etiquetas de todas las órdenes al
/// pulsar "Aplicar"; aquí las que faltan se graban junto con la recepción); los exámenes validados o revisados no se
/// listan ni reciben registros; y repetir una recepción no duplica registros ni comentarios.
/// </remarks>
public sealed partial class RecepcionService : IRecepcionService
{
    private const int PrefixLength = 2;
    private const int DefaultDigits = 8;
    private const int ChunkSize = 1000;
    private const string ReceptionAction = "Recepción de Muestra";

    private readonly IRecepcionData _data;
    private readonly ITomaMuestrasData _samples;
    private readonly IOrdenData _orders;
    private readonly IPacienteService _patients;
    private readonly IFileTransfer _files;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly IValidator<RecepcionInput> _validator;
    private readonly IValidator<CondicionDto> _conditionValidator;
    private readonly ILogger<RecepcionService> _logger;

    public RecepcionService(
        IRecepcionData data,
        ITomaMuestrasData samples,
        IOrdenData orders,
        IPacienteService patients,
        IFileTransfer files,
        IAuthorizationService authorization,
        ICurrentSession session,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        IValidator<RecepcionInput> validator,
        IValidator<CondicionDto> conditionValidator,
        ILogger<RecepcionService> logger)
    {
        _data = data;
        _samples = samples;
        _orders = orders;
        _patients = patients;
        _files = files;
        _authorization = authorization;
        _session = session;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _validator = validator;
        _conditionValidator = conditionValidator;
        _logger = logger;
    }

    public async Task<OpcionesRecepcion> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return new OpcionesRecepcion(
            await _data.GetCentersAsync(cancellationToken),
            await _data.GetCenterGroupsAsync(cancellationToken),
            _session.Current?.User.EsAdmin == true,
            _authorization.HasPermission(Permission.WebEnvioResultados)
                && await _data.IsWebEnabledAsync(cancellationToken));
    }

    public async Task<ListadoRecepcion> ListAsync(
        RecepcionFiltro filter, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var tubes = (await LoadDayAsync(filter, cancellationToken)).Select(t => t.Dto).ToList();

        return new ListadoRecepcion(
            tubes.Where(t => t.Condicion.Length == 0).ToList(),
            tubes.Where(t => t.Condicion.Length > 0).ToList());
    }

    public async Task<ResultadoRecepcion> ReceiveAsync(
        RecepcionInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _validator.ValidateRequestAsync(input, cancellationToken);
        var session = _session.Current ?? throw new ForbiddenAccessException("Debe iniciar sesión.");
        var parameters = await _samples.GetParametersAsync(cancellationToken);

        // Primero se revisa todo: un código equivocado no debe dejar la lista grabada a medias.
        var prepared = new List<PreparedOrder>();

        foreach (var group in input.Tubos.GroupBy(t => t.Unico))
        {
            prepared.Add(await PrepareAsync(group.Key, group.ToList(), parameters, cancellationToken));
        }

        var moment = _calendar.ToClinicalTime(_timeProvider.GetUtcNow()).DateTime;
        var saved = 0;
        var unchanged = 0;
        var skipped = new List<string>();

        // Una transacción por orden. Si una falla, repetir la lista completa no duplica las ya grabadas.
        foreach (var (order, tubes, labels) in prepared)
        {
            var result = await _data.SaveReceptionAsync(
                order.Periodo,
                order.Unico,
                order.Procedencia,
                new GrabacionRecepcion(
                    tubes, labels, input.AgregarComentario, moment, session.User.Codigo, session.Station),
                cancellationToken);
            saved += result.Grabados;
            unchanged += result.SinCambios;
            skipped.AddRange(result.Omitidos);
            _logger.LogInformation(
                "Recepción en la orden {Order}: {Saved} muestras grabadas.", order.Unico, result.Grabados);
        }

        return new ResultadoRecepcion(saved, unchanged, skipped);
    }

    private async Task<PreparedOrder> PrepareAsync(
        long unico,
        IReadOnlyList<TuboRecibido> received,
        ParametrosTomaMuestras parameters,
        CancellationToken cancellationToken)
    {
        var period = await _orders.FindPeriodAsync(unico, cancellationToken);
        var order = (period is null ? null : await _orders.GetAsync(period.Value, unico, cancellationToken))
            ?? throw new NotFoundException("No se encontró la orden de una muestra.");
        var number = await _samples.FindNumberAsync(parameters.Numeracion, order.Unico, cancellationToken);
        var requests = order.Peticiones.Where(p => p.Situacion != EstadoOrden.Eliminado).ToList();
        var catalog = await LoadCatalogAsync(requests, cancellationToken);
        var labels = LabelsOf(requests, order.Unico, number ?? order.Numero, order.FechaAtencion, parameters, catalog);
        var tubes = new List<TuboAGrabar>();
        var missing = new Dictionary<int, string>();

        foreach (var tube in received)
        {
            var code = tube.CodigoBarras.Trim();
            var lines = requests
                .Where(p => catalog.Receivable.Contains(p.Examen)
                    && labels.TryGetValue(p.Linea, out var line)
                    && line.Codes.Contains(code, StringComparer.OrdinalIgnoreCase))
                .Select(p => p.Linea)
                .ToList();

            if (lines.Count == 0)
            {
                throw new ValidationException(new[]
                {
                    new ValidationError(
                        nameof(RecepcionInput.Tubos), $"El código {code} no corresponde a una muestra de su orden."),
                });
            }

            foreach (var line in lines)
            {
                if (labels[line].Missing is { } text)
                {
                    missing[line] = text;
                }
            }

            tubes.Add(new TuboAGrabar(code, tube.Condicion.Trim(), lines));
        }

        return new PreparedOrder(order, tubes, missing);
    }

    /// <summary>Etiquetas de cada examen: las grabadas, que son las impresas, o las que le corresponderían.</summary>
    private static Dictionary<int, LineLabels> LabelsOf(
        IReadOnlyList<Peticion> requests,
        long unico,
        long number,
        DateOnly date,
        ParametrosTomaMuestras parameters,
        Catalog catalog)
    {
        var generated = EtiquetasPorExamen.Generar(
            requests,
            catalog.Exams,
            category => EtiquetasMuestra.Codigo(
                category, parameters.Contenido, catalog.Categories.GetValueOrDefault(category)?.Digitos ?? DefaultDigits,
                number, unico, date));
        var result = new Dictionary<int, LineLabels>();

        foreach (var request in requests)
        {
            var stored = EtiquetasMuestra.Leer(request.Etiquetas);

            if (stored.Count > 0)
            {
                result[request.Linea] = new LineLabels(stored, null);
            }
            else if (generated.TryGetValue(request.Linea, out var codes))
            {
                var text = EtiquetasMuestra.Componer(codes);
                result[request.Linea] = new LineLabels(EtiquetasMuestra.Leer(text), text);
            }
        }

        return result;
    }

    private async Task<Catalog> LoadCatalogAsync(
        IReadOnlyCollection<Peticion> requests, CancellationToken cancellationToken)
    {
        var codes = requests.Select(p => p.Examen).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var exams = new Dictionary<string, ExamenMuestra>(StringComparer.OrdinalIgnoreCase);
        var receivable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var chunk in codes.Chunk(ChunkSize))
        {
            foreach (var exam in await _samples.GetExamsAsync(chunk, cancellationToken))
            {
                exams[exam.Codigo] = exam;
            }

            receivable.UnionWith(await _data.GetReceivableExamsAsync(chunk, cancellationToken));
        }

        var categories = (await _samples.GetCategoriesAsync(cancellationToken))
            .ToDictionary(c => c.Codigo, StringComparer.OrdinalIgnoreCase);

        return new Catalog(exams, categories, receivable);
    }

    /// <summary>Tubos de las órdenes seleccionadas que tienen exámenes recepcionables sin validar.</summary>
    private async Task<List<DayTube>> LoadDayAsync(RecepcionFiltro filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        HashSet<string>? centers = null;

        if (filter.Alcance != AlcanceRecepcion.Todos)
        {
            if (string.IsNullOrWhiteSpace(filter.Codigo))
            {
                throw new ValidationException(new[]
                {
                    new ValidationError(nameof(filter.Codigo), "Seleccione el centro o la agrupación."),
                });
            }

            centers = new HashSet<string>(
                filter.Alcance == AlcanceRecepcion.Centro
                    ? [filter.Codigo.Trim()]
                    : await _data.GetGroupCentersAsync(filter.Codigo, cancellationToken),
                StringComparer.OrdinalIgnoreCase);
        }

        var parameters = await _samples.GetParametersAsync(cancellationToken);
        var orders = (await _data.GetDayOrdersAsync(parameters.Numeracion, filter.Fecha, cancellationToken))
            .Where(o => centers is null || centers.Contains(o.Procedencia.Trim()))
            .ToList();

        if (orders.Count == 0)
        {
            return [];
        }

        var catalog = await LoadCatalogAsync(orders.SelectMany(o => o.Peticiones).ToList(), cancellationToken);
        var logs = new List<RegistroMuestra>();

        foreach (var month in orders.GroupBy(o => o.Periodo))
        {
            logs.AddRange(await _data.GetSampleLogsAsync(
                month.Key, month.Select(o => o.Unico).ToList(), cancellationToken));
        }

        var receptions = logs
            .Where(l => string.Equals(l.Accion, ReceptionAction, StringComparison.OrdinalIgnoreCase))
            .ToLookup(l => (l.Unico, l.Linea));
        var tubes = new List<DayTube>();

        foreach (var order in orders)
        {
            var requests = order.Peticiones.Where(p => p.Situacion != EstadoOrden.Eliminado).ToList();
            var labels = LabelsOf(requests, order.Unico, order.Numero, filter.Fecha, parameters, catalog);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var request in requests)
            {
                if (request.Situacion.EsValidado()
                    || !catalog.Receivable.Contains(request.Examen)
                    || !labels.TryGetValue(request.Linea, out var line))
                {
                    continue;
                }

                foreach (var code in line.Codes.Where(seen.Add))
                {
                    // Como el legacy, el primer examen del tubo define su situación.
                    var condition = receptions[(order.Unico, request.Linea)]
                        .Select(l => ConditionFor(l.Detalle, code))
                        .FirstOrDefault(c => c is not null) ?? string.Empty;
                    var category = code.Length > PrefixLength ? code[..PrefixLength] : code;
                    var content = catalog.Categories.GetValueOrDefault(category)?.Descripcion ?? string.Empty;

                    tubes.Add(new DayTube(new TuboDto(order.Unico, order.Numero, code, content, condition), order));
                }
            }
        }

        return tubes;
    }

    /// <summary>
    /// Condición de un detalle de recepción (diez caracteres de código, un espacio y la condición); <c>null</c> si es
    /// de otro tubo.
    /// </summary>
    private static string? ConditionFor(string detail, string code)
    {
        if (!string.Equals(detail[..Math.Min(10, detail.Length)].Trim(), code, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return detail.Length > 11 ? detail[11..].TrimEnd() : string.Empty;
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.RecepcionMuestras);
    }

    private sealed record Catalog(
        IReadOnlyDictionary<string, ExamenMuestra> Exams,
        IReadOnlyDictionary<string, CategoriaMuestra> Categories,
        IReadOnlySet<string> Receivable);

    /// <param name="Missing">Texto a grabar en <c>etiquetas</c>, si el examen todavía no lo tiene.</param>
    private sealed record LineLabels(IReadOnlyList<string> Codes, string? Missing);

    private sealed record DayTube(TuboDto Dto, OrdenDelDia Order);

    private sealed record PreparedOrder(Orden Order, List<TuboAGrabar> Tubes, Dictionary<int, string> Labels);
}
