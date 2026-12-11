using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Soporte.Services;

/// <summary>
/// Funciones legítimas de <c>Ventana_Soporte</c> y <c>Ventana_Servidor</c>: diagnóstico y cambio de la conexión.
/// El resto del legacy (importaciones desde otras bases, reparaciones y borrados masivos, traspasos y pruebas de
/// conexión con credenciales escritas en pantalla) no se porta; ver <c>docs/aliqualab/MatrizParidad.md</c>.
/// </summary>
/// <remarks>
/// Nunca se registra ni se devuelve la clave. Cambiar la conexión exige que la nueva responda y sea la base del
/// laboratorio (el legacy exigía <c>parametrosgloL</c>) y que el usuario lo confirme; surte efecto al reiniciar.
/// </remarks>
public sealed class SoporteService : ISoporteService
{
    /// <summary>Tablas fijas que usa la aplicación; el diagnóstico informa las que no existan.</summary>
    public static readonly IReadOnlyList<string> RequiredTables =
    [
        "parametrosgloL", "parametroslocL", "usuariosL", "ingresosL", "correlativosL", "pacientesL", "citacionesL",
        "cotizacionesL", "elementosdefL", "elementos1L", "elementosdetL", "examenesdefL", "examenesdetL",
        "examenescosL", "formatosL", "relacionesL", "analizadoresL", "equivalenciasL", "instanciasdefL",
        "instanciasdetL", "respaldosL",
    ];

    private static readonly TablaMensual[] MonthlyFamilies =
        [TablaMensual.Ordenes, TablaMensual.Peticiones, TablaMensual.Logs, TablaMensual.InstanciasLog];

    private readonly IConnectionSettingsStore _connections;
    private readonly ISoporteData _data;
    private readonly IMonthlyTableResolver _monthly;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly ClinicalCalendar _calendar;
    private readonly TimeProvider _timeProvider;
    private readonly IValidator<ConexionPropuesta> _validator;
    private readonly ILogger<SoporteService> _logger;

    public SoporteService(
        IConnectionSettingsStore connections,
        ISoporteData data,
        IMonthlyTableResolver monthly,
        ICurrentSession session,
        IAuthorizationService authorization,
        ClinicalCalendar calendar,
        TimeProvider timeProvider,
        IValidator<ConexionPropuesta> validator,
        ILogger<SoporteService> logger)
    {
        _connections = connections;
        _data = data;
        _monthly = monthly;
        _session = session;
        _authorization = authorization;
        _calendar = calendar;
        _timeProvider = timeProvider;
        _validator = validator;
        _logger = logger;
    }

    public ConexionActual GetConnection()
    {
        EnsureAccess();

        return _connections.GetCurrent();
    }

    public async Task<DiagnosticoSistema> DiagnoseAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var connection = _connections.GetCurrent();
        var version = typeof(SoporteService).Assembly.GetName().Version?.ToString() ?? string.Empty;
        var station = _session.Current?.Station ?? string.Empty;

        try
        {
            var server = await _data.GetServerInfoAsync(cancellationToken);
            var tables = await _data.GetTableStatesAsync(RequiredTables, cancellationToken);
            var monthly = await GetMonthlyStatesAsync(cancellationToken);

            var diagnosis = new DiagnosticoSistema(
                version, Environment.MachineName, station, connection, true, "Conexión activa.", server, tables, monthly);

            return diagnosis with
            {
                Mensaje = diagnosis.TablasFaltantes.Count == 0
                    ? "Conexión activa y todas las tablas esperadas existen."
                    : $"Conexión activa; faltan {diagnosis.TablasFaltantes.Count} tabla(s).",
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Los mensajes de SqlClient no incluyen la clave; igual solo se informa un texto fijo al usuario.
            _logger.LogWarning(ex, "No se pudo completar el diagnóstico de la base de datos.");

            return new DiagnosticoSistema(
                version, Environment.MachineName, station, connection, false,
                "No se pudo consultar la base de datos con la conexión activa.", null, [], []);
        }
    }

    public async Task<ResultadoPruebaConexion> TestConnectionAsync(
        ConexionPropuesta connection, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _validator.ValidateRequestAsync(connection, cancellationToken);

        return await _connections.ProbeAsync(connection, cancellationToken);
    }

    public async Task<ResultadoConexionGuardada> SaveConnectionAsync(
        ConexionPropuesta connection, bool confirmed, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _validator.ValidateRequestAsync(connection, cancellationToken);
        RequireConfirmation(confirmed);

        var probe = await _connections.ProbeAsync(connection, cancellationToken);

        if (!probe.Exito)
        {
            throw new ValidationException([new ValidationError(nameof(connection), probe.Mensaje)]);
        }

        if (!probe.EsBaseDeLaboratorio)
        {
            throw new ValidationException(
                [new ValidationError(nameof(connection), "No se encuentra base de datos del laboratorio en la ubicación indicada.")]);
        }

        _connections.Save(connection);
        _logger.LogWarning(
            "Conexión a la base de datos cambiada por {User} (servidor {Server}, base {Database}); se aplica al reiniciar.",
            _session.Current?.User.Codigo, connection.Servidor, connection.BaseDatos);

        return new ResultadoConexionGuardada(true, "Conexión guardada. Reinicie AliquaLab para usarla.");
    }

    public ResultadoConexionGuardada ClearSavedConnection(bool confirmed)
    {
        EnsureAccess();
        RequireConfirmation(confirmed);

        _connections.ClearSaved();
        _logger.LogWarning(
            "Conexión guardada eliminada por {User}; se aplica al reiniciar.", _session.Current?.User.Codigo);

        return new ResultadoConexionGuardada(
            true, "Conexión guardada eliminada. Al reiniciar se usará la configuración de la aplicación.");
    }

    private static void RequireConfirmation(bool confirmed)
    {
        if (!confirmed)
        {
            throw new ValidationException([new ValidationError("confirmado", "Debe confirmar el cambio de conexión.")]);
        }
    }

    private void EnsureAccess() => _authorization.EnsureCanAccess(Modulo.Soporte);

    /// <summary>Tablas del mes actual de cada familia; las que no existen se informan por nombre esperado.</summary>
    private async Task<IReadOnlyList<EstadoTabla>> GetMonthlyStatesAsync(CancellationToken cancellationToken)
    {
        var period = PeriodoMensual.From(_calendar.Today(_timeProvider));
        var expected = new List<string>();

        foreach (var family in MonthlyFamilies)
        {
            var found = await _monthly.ResolveRangeAsync(family, period, period, cancellationToken);
            expected.Add(found.Count > 0 ? found[0].Name : ExpectedName(family, period));
        }

        return await _data.GetTableStatesAsync(expected, cancellationToken);
    }

    private static string ExpectedName(TablaMensual family, PeriodoMensual period)
    {
        var prefix = family switch
        {
            TablaMensual.Ordenes => "ordenesL",
            TablaMensual.Peticiones => "peticionesL",
            TablaMensual.Logs => "logsL",
            _ => "instanciaslogL",
        };

        return prefix + period.ToTableSuffix();
    }
}
