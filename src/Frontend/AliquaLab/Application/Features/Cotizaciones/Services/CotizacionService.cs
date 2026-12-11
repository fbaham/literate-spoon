using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Cotizaciones.Dtos;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Cotizaciones.Services;

/// <summary>
/// Cotizaciones. En Neolab <c>Menu12_Cotizaciones</c> nunca se implementó: los montos se calculan con las reglas del
/// ingreso de órdenes de <c>Menu23_Atencion</c> (<c>DeterminarLista</c>, <c>CostoDe</c>,
/// <c>ValorActualizadoDe</c> y examen adjunto).
/// </summary>
/// <remarks>
/// Los precios se leen del puerto de datos y no de <see cref="IValorizacionService"/>, que exige el permiso de
/// administrar precios.
/// </remarks>
public sealed partial class CotizacionService : ICotizacionService
{
    /// <summary>Tope de la lista de presupuestos emitidos.</summary>
    public const int MaxListed = 500;

    private const string NotFound = "No se encontró el presupuesto.";

    private readonly ICotizacionData _data;
    private readonly IPrestacionData _prices;
    private readonly IPrestacionService _exams;
    private readonly IPacienteService _patients;
    private readonly IPdfService _pdf;
    private readonly IAuthorizationService _authorization;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly IValidator<CotizacionCalculoRequest> _detailValidator;
    private readonly IValidator<CotizacionInput> _inputValidator;
    private readonly ILogger<CotizacionService> _logger;

    public CotizacionService(
        ICotizacionData data,
        IPrestacionData prices,
        IPrestacionService exams,
        IPacienteService patients,
        IPdfService pdf,
        IAuthorizationService authorization,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        IValidator<CotizacionCalculoRequest> detailValidator,
        IValidator<CotizacionInput> inputValidator,
        ILogger<CotizacionService> logger)
    {
        _data = data;
        _prices = prices;
        _exams = exams;
        _patients = patients;
        _pdf = pdf;
        _authorization = authorization;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _detailValidator = detailValidator;
        _inputValidator = inputValidator;
        _logger = logger;
    }

    public async Task<CotizacionOpcionesDto> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var lists = await _prices.ListPriceListsAsync(cancellationToken);
        var conditions = await _prices.ListPriceConditionsAsync(cancellationToken);
        var exams = await _prices.ListPricedExamsAsync(cancellationToken);

        return new CotizacionOpcionesDto(
            lists,
            conditions.Where(c => PresupuestoRegistro.Elementos.Contains(c.Numero)).ToList(),
            exams.Select(e => new OpcionDto(e.Codigo, e.Nombre)).ToList());
    }

    public async Task<CotizacionCalculoDto> CalculateAsync(
        CotizacionCalculoRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _detailValidator.ValidateRequestAsync(request, cancellationToken);

        return await PriceAsync(request, cancellationToken);
    }

    public async Task<long> CreateAsync(CotizacionInput input, CancellationToken cancellationToken = default)
    {
        EnsurePermission(Permission.CotizacionesIngreso);
        var normalized = input with { Observacion = (input.Observacion ?? string.Empty).Trim() };
        await _inputValidator.ValidateRequestAsync(normalized, cancellationToken);

        var patient = await _patients.GetAsync(normalized.IdPaciente, cancellationToken);
        var calculation = await PriceAsync(normalized.Detalle, cancellationToken);
        var now = _calendar.ToClinicalTime(_timeProvider.GetUtcNow());

        var number = await _data.CreateAsync(
            new PresupuestoRegistro
            {
                IdPaciente = patient.Id,
                Cedula = patient.Cedula,
                Fecha = ToNumber(DateOnly.FromDateTime(now.DateTime)),
                Hora = now.ToString("HH:mm", CultureInfo.InvariantCulture),
                Condiciones = normalized.Detalle.Condiciones.ToDictionary(c => c.Elemento, c => c.Codigo),
                Observacion = normalized.Observacion,
                Lineas = calculation.Lineas.Select(l => new PresupuestoLinea(l.Codigo, l.Valor)).ToList(),
            },
            cancellationToken);

        _logger.LogInformation("Presupuesto {Number} grabado con {Lines} líneas.", number, calculation.Lineas.Count);

        return number;
    }

    public async Task<CotizacionDto> GetAsync(long number, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var record = await _data.FindAsync(number, cancellationToken) ?? throw new NotFoundException(NotFound);
        var lines = new List<CotizacionLineaDto>();

        foreach (var line in record.Lineas)
        {
            // Un examen eliminado después de cotizar se muestra por su código.
            var exam = await FindExamAsync(line.Examen, cancellationToken);
            lines.Add(new CotizacionLineaDto(line.Examen, exam?.Nombre ?? line.Examen, line.Valor));
        }

        var name = string.Empty;

        try
        {
            name = (await _patients.GetAsync(record.IdPaciente, cancellationToken)).Nombre;
        }
        catch (NotFoundException)
        {
            // El presupuesto se sigue pudiendo ver aunque el paciente ya no exista.
        }

        return new CotizacionDto
        {
            Numero = record.Numero,
            Fecha = ToDate(record.Fecha),
            Hora = record.Hora,
            IdPaciente = record.IdPaciente,
            Documento = record.Cedula,
            NombrePaciente = name,
            Observacion = record.Observacion,
            Anulada = IsAnnulled(record),
            Lineas = lines,
        };
    }

    public async Task<IReadOnlyList<CotizacionListItemDto>> ListAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (from > to)
        {
            throw new ValidationException(
                [new ValidationError(nameof(from), "La fecha inicial es posterior a la final.")]);
        }

        var records = await _data.ListAsync(ToNumber(from), ToNumber(to), MaxListed, cancellationToken);

        return records
            .Select(r => new CotizacionListItemDto(
                r.Numero, ToDate(r.Fecha), r.Hora, r.Cedula, r.Lineas.Count, r.Lineas.Sum(l => l.Valor), IsAnnulled(r)))
            .ToList();
    }

    public async Task AnnulAsync(long number, CancellationToken cancellationToken = default)
    {
        EnsurePermission(Permission.CotizacionesEliminacion);
        await _data.AnnulAsync(number, cancellationToken);
        _logger.LogInformation("Presupuesto {Number} anulado.", number);
    }

    private async Task<CotizacionCalculoDto> PriceAsync(
        CotizacionCalculoRequest request, CancellationToken cancellationToken)
    {
        var list = request.Lista ?? await DetermineListAsync(request.Condiciones, cancellationToken);

        if (request.Lista is not null
            && (await _prices.ListPriceListsAsync(cancellationToken)).All(l => l.Numero != list))
        {
            throw new NotFoundException("No se encontró la lista de precios.");
        }

        // La tabla no tiene claves: como el legacy, vale la primera fila.
        var prices = (await _prices.ListPricesAsync(cancellationToken))
            .Where(p => p.Lista == list)
            .GroupBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Valor, StringComparer.OrdinalIgnoreCase);
        long PriceOf(string code) => prices.GetValueOrDefault(code);

        var requested = new HashSet<string>(request.Examenes, StringComparer.OrdinalIgnoreCase);
        var included = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Los adjuntos no reciben descuento.
        var lines = new List<(string Code, string Name, long Value, bool Discountable)>();

        foreach (var code in request.Examenes)
        {
            var exam = await FindExamAsync(code, cancellationToken)
                ?? throw new NotFoundException("No se encontró uno de los exámenes pedidos.");

            lines.Add((exam.Codigo, exam.Nombre, PriceOf(exam.Codigo), true));
            included.Add(exam.Codigo);

            if (exam.Adjunto.Length == 0
                || await FindExamAsync(exam.Adjunto, cancellationToken) is not { } attached)
            {
                continue;
            }

            // Un insumo se repite por cada examen que lo lleva; otro adjunto va una sola vez.
            if (attached.Tipo != TipoExamen.Insumo
                && (requested.Contains(attached.Codigo) || included.Contains(attached.Codigo)))
            {
                continue;
            }

            lines.Add((attached.Codigo, attached.Nombre, exam.SinCosto ? 0 : PriceOf(attached.Codigo), false));
            included.Add(attached.Codigo);
        }

        if (lines.Count > PresupuestoRegistro.MaxLineas)
        {
            throw new ValidationException(
            [
                new ValidationError(
                    nameof(request.Examenes),
                    $"Con los exámenes adjuntos se superan las {PresupuestoRegistro.MaxLineas} líneas."),
            ]);
        }

        var discounts = await _prices.ListRelationsAsync(RelacionFila.TipoDescuento, cancellationToken);

        var result = lines.Select(line =>
        {
            // Solo cuenta el primer descuento definido para el examen.
            var discount = line.Discountable
                ? discounts.FirstOrDefault(d => string.Equals(d.Valor1, line.Code, StringComparison.OrdinalIgnoreCase))
                : null;
            var value = discount is not null && included.Contains(discount.Valor2) ? discount.Costo2 : line.Value;

            return new CotizacionLineaDto(line.Code, line.Name, value);
        }).ToList();

        return new CotizacionCalculoDto(list, result);
    }

    /// <summary>La primera relación cuya primera condición coincide con lo elegido; 0 si ninguna.</summary>
    private async Task<int> DetermineListAsync(
        IReadOnlyList<CondicionValor> conditions, CancellationToken cancellationToken)
    {
        var relations = await _prices.ListRelationsAsync(RelacionFila.TipoRelacion, cancellationToken);
        var match = relations.FirstOrDefault(r => conditions.Any(c =>
            c.Elemento == r.Condicion1 && string.Equals(c.Codigo, r.Valor1, StringComparison.OrdinalIgnoreCase)));

        return match?.Lista ?? 0;
    }

    private async Task<Examen?> FindExamAsync(string code, CancellationToken cancellationToken)
    {
        try
        {
            return (await _exams.GetAsync(code, cancellationToken)).Definicion;
        }
        catch (NotFoundException)
        {
            return null;
        }
    }

    private static bool IsAnnulled(PresupuestoRegistro record)
    {
        return string.Equals(record.Estado, PresupuestoRegistro.EstadoAnulado, StringComparison.OrdinalIgnoreCase);
    }

    private static long ToNumber(DateOnly date)
    {
        return (date.Year * 10000L) + (date.Month * 100) + date.Day;
    }

    private static DateOnly? ToDate(long number)
    {
        return DateOnly.TryParseExact(
            number.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date)
            ? date
            : null;
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.Cotizaciones);
    }

    private void EnsurePermission(Permission permission)
    {
        if (!_authorization.HasPermission(permission))
        {
            throw new ForbiddenAccessException("No tiene permiso para realizar esta acción sobre las cotizaciones.");
        }
    }
}
