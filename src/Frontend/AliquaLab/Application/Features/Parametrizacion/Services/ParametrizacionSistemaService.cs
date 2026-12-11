using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Parametrizacion.Services;

/// <summary>
/// Reglas de <c>Menu51_ParametrizacionSistema</c>. No se portan la licencia, el reinicio de correlativos, las
/// estaciones autónomas, los períodos anuales ni la mantención de la base web.
/// </summary>
public sealed class ParametrizacionSistemaService : IParametrizacionSistemaService
{
    private const int MinPeriodYear = 2000;
    private const int MaxPeriodYear = 2099;
    private const int MaxNameLength = 50;

    private readonly IParametrizacionData _data;
    private readonly IMonthlyTableResolver _tables;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly ClinicalCalendar _calendar;
    private readonly TimeProvider _timeProvider;
    private readonly IValidator<NumeracionOrdenes> _numberingValidator;
    private readonly IValidator<OpcionesSistema> _optionsValidator;
    private readonly IValidator<ConexionWeb> _webValidator;
    private readonly IValidator<ConfiguracionRemotaInput> _remoteValidator;
    private readonly IValidator<ConfiguracionEstacion> _stationValidator;
    private readonly ILogger<ParametrizacionSistemaService> _logger;

    public ParametrizacionSistemaService(
        IParametrizacionData data,
        IMonthlyTableResolver tables,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        ClinicalCalendar calendar,
        TimeProvider timeProvider,
        IValidator<NumeracionOrdenes> numberingValidator,
        IValidator<OpcionesSistema> optionsValidator,
        IValidator<ConexionWeb> webValidator,
        IValidator<ConfiguracionRemotaInput> remoteValidator,
        IValidator<ConfiguracionEstacion> stationValidator,
        ILogger<ParametrizacionSistemaService> logger)
    {
        _data = data;
        _tables = tables;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _calendar = calendar;
        _timeProvider = timeProvider;
        _numberingValidator = numberingValidator;
        _optionsValidator = optionsValidator;
        _webValidator = webValidator;
        _remoteValidator = remoteValidator;
        _stationValidator = stationValidator;
        _logger = logger;
    }

    public Task<NumeracionOrdenes> GetNumberingAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetNumberingAsync(cancellationToken);
    }

    public async Task SaveNumberingAsync(NumeracionOrdenes numbering, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _numberingValidator.ValidateRequestAsync(numbering, cancellationToken);

        await _data.UpdateNumberingAsync(
            numbering.Inicial.Length == 0 ? numbering with { Inicial = "1" } : numbering, cancellationToken);
        Log("Numeración de órdenes modificada");
    }

    public Task<OpcionesSistema> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetOptionsAsync(cancellationToken);
    }

    public async Task SaveOptionsAsync(OpcionesSistema options, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _optionsValidator.ValidateRequestAsync(options, cancellationToken);

        await _data.UpdateOptionsAsync(options, cancellationToken);
        Log("Especificaciones del sistema modificadas");
    }

    public Task<ConexionWeb> GetWebConnectionAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetWebConnectionAsync(cancellationToken);
    }

    public async Task SaveWebConnectionAsync(ConexionWeb connection, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _webValidator.ValidateRequestAsync(connection, cancellationToken);

        await _data.UpdateWebConnectionAsync(
            connection with { Activa = connection.Activa && connection.ConBaseDatos }, cancellationToken);
        Log("Conexión web modificada");
    }

    public Task<VigenciaSistema> GetValidityAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetValidityAsync(cancellationToken);
    }

    public async Task SaveValidityAsync(VigenciaSistema validity, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(validity);

        if (validity.Inicio is null)
        {
            throw Invalid(nameof(validity.Inicio), "Indique la fecha de inicio.");
        }

        if (validity.Termino < validity.Inicio)
        {
            throw Invalid(nameof(validity.Termino), "La fecha de término no puede ser anterior a la de inicio.");
        }

        await _data.UpdateValidityAsync(validity, cancellationToken);
        Log("Fechas del sistema modificadas");
    }

    public Task<ConfiguracionRemota> GetRemoteSettingsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetRemoteSettingsAsync(cancellationToken);
    }

    public async Task SaveRemoteSettingsAsync(
        ConfiguracionRemotaInput settings, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _remoteValidator.ValidateRequestAsync(settings, cancellationToken);

        await _data.UpdateRemoteSettingsAsync(settings, cancellationToken);
        Log("Accesos remotos modificados");
    }

    public Task<IReadOnlyList<DatoSistema>> GetPatientFieldsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetPatientFieldsAsync(cancellationToken);
    }

    public async Task SavePatientFieldsAsync(
        IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var current = await _data.GetPatientFieldsAsync(cancellationToken);
        EnsureSameFields(current, fields);

        if (fields.Any(field => string.IsNullOrWhiteSpace(field.Nombre) || field.Nombre.Length > MaxNameLength))
        {
            throw Invalid(nameof(fields), "Cada dato debe tener un nombre de 1 a 50 caracteres.");
        }

        await _data.UpdatePatientFieldsAsync(
            Merge(current, fields, (stored, field) => stored with
            {
                // De los fijos, solo el primero admite cambio de nombre.
                Nombre = !stored.Fijo || stored.Numero == current[0].Numero ? field.Nombre.Trim() : stored.Nombre,
                // Un dato obligatorio siempre está activo.
                Activo = stored.Fijo || field.Activo || field.Obligatorio,
                Obligatorio = field.Obligatorio,
            }),
            cancellationToken);
        _lookups.Invalidate();
        Log("Datos del paciente modificados");
    }

    public Task<IReadOnlyList<DatoSistema>> GetOrderFieldsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetOrderFieldsAsync(cancellationToken);
    }

    public async Task SaveOrderFieldsAsync(
        IReadOnlyList<DatoSistema> fields, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var current = await _data.GetOrderFieldsAsync(cancellationToken);
        EnsureSameFields(current, fields);
        var numbering = await _data.GetNumberingAsync(cancellationToken);

        // Con numeración automática por grupo, el elemento que agrupa es obligatorio (misma lista que el legacy).
        var groupRequired = numbering.Numeracion == "sistema"
            && numbering.Orden is "gdiario" or "gmensual" or "ganual" or "gunico";

        await _data.UpdateOrderFieldsAsync(
            Merge(current, fields, (stored, field) =>
            {
                var required = field.Obligatorio || (stored.Fijo && groupRequired);

                return stored with
                {
                    Activo = stored.Fijo || field.Activo || required,
                    Obligatorio = required,
                    EnResultados = field.EnResultados,
                    EnIngresos = field.EnIngresos,
                };
            }),
            cancellationToken);
        _lookups.Invalidate();
        Log("Datos de la orden modificados");
    }

    public Task<IReadOnlyList<Correlativo>> GetCountersAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetCountersAsync(cancellationToken);
    }

    public async Task UpdateCounterAsync(
        Correlativo current, long newValue, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(current);

        if (newValue < 0)
        {
            throw Invalid(nameof(newValue), "El correlativo no puede ser negativo.");
        }

        if (!await _data.UpdateCounterAsync(current, newValue, cancellationToken))
        {
            throw new ConflictException("El correlativo cambió o ya no existe. Vuelva a leer la lista.");
        }

        _logger.LogInformation(
            "Correlativo {Type} cambiado de {Previous} a {Value} por {Actor}.",
            current.Tipo, current.Valor, newValue, Actor());
    }

    public Task<IReadOnlyList<Estacion>> GetStationsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetStationsAsync(cancellationToken);
    }

    public async Task RenameStationAsync(
        string station, string description, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var trimmed = description?.Trim() ?? string.Empty;

        if (trimmed.Length > MaxNameLength)
        {
            throw Invalid(nameof(description), "La descripción admite hasta 50 caracteres.");
        }

        if (!await _data.RenameStationAsync(station, trimmed, cancellationToken))
        {
            throw StationNotFound();
        }

        Log("Descripción de estación modificada");
    }

    public async Task SaveStationAsync(
        string station, ConfiguracionEstacion configuration, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _stationValidator.ValidateRequestAsync(configuration, cancellationToken);

        if (!await _data.UpdateStationAsync(station, configuration, cancellationToken))
        {
            throw StationNotFound();
        }

        Log("Configuración de estación modificada");
    }

    public async Task SetServerStationAsync(string station, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var found = await FindStationAsync(station, cancellationToken);

        await _data.SetServerStationAsync(found.Codigo, cancellationToken);
        _logger.LogInformation("Estación servidor cambiada a {Station} por {Actor}.", found.Codigo, Actor());
    }

    public async Task DeleteStationAsync(string station, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var found = await FindStationAsync(station, cancellationToken);

        if (found.EsServidor)
        {
            throw new ConflictException("No se puede eliminar la estación servidor.");
        }

        if (string.Equals(found.Codigo, _session.Current?.Station, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("No se puede eliminar la estación en uso.");
        }

        await _data.DeleteStationAsync(found.Codigo, cancellationToken);
        _logger.LogInformation("Estación {Station} eliminada por {Actor}.", found.Codigo, Actor());
    }

    public async Task<IReadOnlyList<PeriodoMensual>> GetPeriodsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var tables = await _tables.ResolveRangeAsync(
            TablaMensual.Ordenes,
            new PeriodoMensual(MinPeriodYear, 1),
            new PeriodoMensual(MaxPeriodYear, 12),
            cancellationToken);

        return tables.Select(table => table.Period).ToList();
    }

    public async Task<PeriodoMensual> GetNextPeriodAsync(CancellationToken cancellationToken = default)
    {
        var periods = await GetPeriodsAsync(cancellationToken);

        return periods.Count > 0
            ? periods[^1].Next()
            : PeriodoMensual.From(_calendar.Today(_timeProvider));
    }

    public async Task<bool> CreatePeriodAsync(PeriodoMensual period, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (period.Year is < MinPeriodYear or > MaxPeriodYear)
        {
            throw Invalid(nameof(period), "El año del período debe estar entre 2000 y 2099.");
        }

        var created = await _tables.CreatePeriodAsync(period, cancellationToken);

        if (created.Count > 0)
        {
            _logger.LogInformation("Período {Period} creado por {Actor}.", period.ToTableSuffix(), Actor());
        }

        return created.Count > 0;
    }

    public Task<IReadOnlyList<ImagenPropia>> GetImagesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetImagesAsync(cancellationToken);
    }

    public async Task<byte[]> GetImageContentAsync(long id, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.FindImageContentAsync(id, cancellationToken) ?? throw ImageNotFound();
    }

    public Task<UsoImagen> GetImageUsageAsync(long id, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.GetImageUsageAsync(id, cancellationToken);
    }

    public async Task DeleteImageAsync(long id, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (await _data.FindImageContentAsync(id, cancellationToken) is null)
        {
            throw ImageNotFound();
        }

        if ((await _data.GetImageUsageAsync(id, cancellationToken)).EnUso)
        {
            throw new ConflictException("La imagen está en uso en formatos o firmas de usuarios.");
        }

        await _data.DeleteImageAsync(id, cancellationToken);
        _logger.LogInformation("Imagen {Id} eliminada por {Actor}.", id, Actor());
    }

    private static void EnsureSameFields(IReadOnlyList<DatoSistema> current, IReadOnlyList<DatoSistema> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);

        var fixedCount = current.Count(field => field.Fijo);

        if (!fields.Select(f => f.Numero).Order().SequenceEqual(current.Select(f => f.Numero).Order())
            || !fields.Take(fixedCount).Select(f => f.Numero).SequenceEqual(current.Take(fixedCount).Select(f => f.Numero)))
        {
            throw Invalid(nameof(fields), "La lista de datos no coincide con la definida. Vuelva a leerla.");
        }
    }

    private static List<DatoSistema> Merge(
        IReadOnlyList<DatoSistema> current,
        IReadOnlyList<DatoSistema> fields,
        Func<DatoSistema, DatoSistema, DatoSistema> merge)
    {
        var stored = current.ToDictionary(field => field.Numero);

        return fields.Select(field => merge(stored[field.Numero], field)).ToList();
    }

    private async Task<Estacion> FindStationAsync(string station, CancellationToken cancellationToken)
    {
        var stations = await _data.GetStationsAsync(cancellationToken);

        return stations.FirstOrDefault(s => string.Equals(s.Codigo, station, StringComparison.OrdinalIgnoreCase))
            ?? throw StationNotFound();
    }

    private static NotFoundException StationNotFound() => new("La estación no existe.");

    private static NotFoundException ImageNotFound() => new("La imagen no existe.");

    private static ValidationException Invalid(string property, string message) =>
        new([new ValidationError(property, message)]);

    private void EnsureAccess() => _authorization.EnsureCanAccess(Modulo.ParametrizacionSistema);

    private string? Actor() => _session.Current?.User.Codigo;

    private void Log(string action) => _logger.LogInformation("{Action} por {Actor}.", action, Actor());
}
