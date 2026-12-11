using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Auditoria.Dtos;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Features.Auditoria.Services;

/// <summary>
/// Reglas de <c>Menu35_AuditoriaSesiones</c>: ingresos del día (<c>ingresosL</c>), historial de acciones
/// (<c>logsLAAAAMM</c>) y su reporte PDF. Solo lee.
/// </summary>
/// <remarks>
/// A diferencia del legacy: no existe "provocar el cierre de sesión" (escribía <c>ingresosL.cierre</c>), el rango del
/// historial se acota en días y filas porque las tablas mensuales no tienen índices, el PDF sale del resultado ya
/// mostrado y se abre desde la carpeta temporal en lugar de <c>reporte.pdf</c> en el directorio actual, y todo
/// filtro viaja como parámetro SQL.
/// </remarks>
public sealed partial class AuditoriaService : IAuditoriaService
{
    /// <summary>Máximo de días que puede abarcar una consulta de acciones.</summary>
    public const int MaxDays = 92;

    /// <summary>Máximo de registros devueltos por consulta; sobre eso el resultado queda marcado como truncado.</summary>
    public const int MaxRows = 5000;

    /// <summary>Acciones del filtro del legacy, más las que graba AliquaLab.</summary>
    public static readonly IReadOnlyList<string> KnownActions =
    [
        "Desvalidación de Resultado",
        "Eliminación de Examen",
        "Envío a Web de Informe",
        "Impresión de Informe de Resultados",
        "Ingreso de Examen",
        "Ingreso de Orden",
        "Modificación de Orden",
        "Modificación de Resultado",
        "Reenvío desde Registro",
        "Validación de Resultado",
    ];

    private const string SessionStampFormat = "yyMMddHHmm";
    private const string LogStampFormat = "yyyyMMddHHmm";

    private readonly IAuditoriaData _data;
    private readonly IMonthlyTableResolver _tables;
    private readonly IUsuarioData _users;
    private readonly IParametrizacionLocalData _stations;
    private readonly ILookupService _lookups;
    private readonly IPdfService _pdf;
    private readonly IAuthorizationService _authorization;

    public AuditoriaService(
        IAuditoriaData data,
        IMonthlyTableResolver tables,
        IUsuarioData users,
        IParametrizacionLocalData stations,
        ILookupService lookups,
        IPdfService pdf,
        IAuthorizationService authorization)
    {
        _data = data;
        _tables = tables;
        _users = users;
        _stations = stations;
        _lookups = lookups;
        _pdf = pdf;
        _authorization = authorization;
    }

    public async Task<AuditoriaOpciones> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var users = (await _users.ListAsync(cancellationToken))
            .Where(user => user.Habilitado)
            .OrderBy(user => user.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .Select(user => new LookupItem(user.Codigo, user.Nombre))
            .ToList();
        var stations = (await _stations.GetLocalStationsAsync(cancellationToken)).ToList();

        return new AuditoriaOpciones(users, stations, KnownActions);
    }

    public async Task<IReadOnlyList<IngresosEstacion>> GetSessionsAsync(
        DateOnly day, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        // ingresosL guarda el año con dos dígitos.
        if (day.Year is < 2000 or > 2099)
        {
            throw new ValidationException([new ValidationError(nameof(day), "La fecha debe estar entre los años 2000 y 2099.")]);
        }

        var stamp = day.ToString("yyMMdd", CultureInfo.InvariantCulture);
        var rows = await _data.ListSessionsAsync(stamp + "0000", stamp + "2359", cancellationToken);
        var result = new List<IngresosEstacion>();

        foreach (var group in rows.GroupBy(row => row.Estacion.Trim(), StringComparer.OrdinalIgnoreCase)
                     .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase))
        {
            var sessions = new List<IngresoSesion>();

            foreach (var row in group.OrderBy(row => row.FechaHora, StringComparer.Ordinal))
            {
                sessions.Add(new IngresoSesion(
                    group.Key,
                    row.Usuario,
                    await _lookups.GetUserNameAsync(row.Usuario, cancellationToken),
                    row.Sesion,
                    ParseStamp(row.FechaHora, SessionStampFormat),
                    row.Condicion switch
                    {
                        1 => CondicionSesion.Activa,
                        2 => CondicionSesion.Cerrada,
                        _ => CondicionSesion.Desconocida,
                    },
                    row.Cierre == 1));
            }

            result.Add(new IngresosEstacion(group.Key, sessions));
        }

        return result;
    }

    public async Task<ResultadoAcciones> GetActionsAsync(
        FiltroAcciones filter, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(filter);
        Validate(filter);

        var tables = await _tables.ResolveRangeAsync(
            TablaMensual.Logs, PeriodoMensual.From(filter.Desde), PeriodoMensual.From(filter.Hasta), cancellationToken);
        var from = filter.Desde.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "0000";
        var to = filter.Hasta.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "2359";
        var records = new List<RegistroAccion>();
        var truncated = false;

        foreach (var table in tables)
        {
            // Una fila de más sirve para saber si se llegó al tope.
            var rows = await _data.ListActionsAsync(
                table,
                from,
                to,
                Clean(filter.Usuario),
                Clean(filter.Estacion),
                Clean(filter.Accion),
                MaxRows - records.Count + 1,
                cancellationToken);

            foreach (var row in rows)
            {
                if (records.Count == MaxRows)
                {
                    truncated = true;
                    break;
                }

                var moment = ParseStamp(row.Fecha, LogStampFormat);
                records.Add(new RegistroAccion(
                    moment is { } value ? DateOnly.FromDateTime(value) : null,
                    moment is { } time ? time.ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty,
                    row.Accion,
                    row.Detalle,
                    row.Usuario,
                    await _lookups.GetUserNameAsync(row.Usuario, cancellationToken),
                    row.Estacion,
                    row.Secuencia));
            }

            if (truncated)
            {
                break;
            }
        }

        return new ResultadoAcciones(records, truncated);
    }

    private static void Validate(FiltroAcciones filter)
    {
        var errors = new List<ValidationError>();

        if (filter.Desde > filter.Hasta)
        {
            errors.Add(new ValidationError(nameof(filter.Desde), "La fecha inicial no puede ser posterior a la final."));
        }
        else if (filter.Hasta.DayNumber - filter.Desde.DayNumber + 1 > MaxDays)
        {
            errors.Add(new ValidationError(
                nameof(filter.Hasta), $"El rango no puede superar {MaxDays} días; acótelo para consultar."));
        }

        if (filter.Desde.Year < PeriodoMensual.MinYear || filter.Hasta.Year < PeriodoMensual.MinYear)
        {
            errors.Add(new ValidationError(nameof(filter.Desde), "La fecha no es válida."));
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static DateTime? ParseStamp(string? text, string format)
    {
        var trimmed = text?.Trim();

        return trimmed is { Length: > 0 }
            && DateTime.TryParseExact(
                trimmed.Length > format.Length ? trimmed[..format.Length] : trimmed,
                format,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var moment)
                ? moment
                : null;
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.AuditoriaSesiones);
    }
}
