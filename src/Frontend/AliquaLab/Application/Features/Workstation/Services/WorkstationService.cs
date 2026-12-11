using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Workstation.Dtos;

namespace AliquaLab.Application.Features.Workstation.Services;

/// <summary>
/// Reemplaza la parte de estación y parámetros del arranque de <c>Menu00_Base</c>. Es de solo lectura.
/// </summary>
/// <remarks>
/// No porta las actualizaciones de esquema, la licencia ni la consulta remota con la que <c>EstadoCliente</c> activaba
/// el modo consulta (y lo escribía en <c>parametrosgloL.alcance</c>): aquí ese modo solo se lee. Tampoco registra el
/// nombre del equipo en una estación a partir de los archivos locales del legacy.
/// </remarks>
public sealed class WorkstationService : IWorkstationService
{
    /// <summary>Módulos que el legacy abre solos al ingresar; cualquier otro valor deja el menú principal.</summary>
    private static readonly Modulo[] StartupModules =
    [
        Modulo.Citaciones,
        Modulo.Cotizaciones,
        Modulo.TomaMuestras,
        Modulo.RecepcionMuestras,
        Modulo.Atencion,
        Modulo.EstadisticaGeneral,
        Modulo.EstadisticaEspecifica,
        Modulo.EstadisticaValorizada,
        Modulo.ControlCalidad,
    ];

    private readonly IWorkstationData _data;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;

    public WorkstationService(IWorkstationData data, ICurrentSession session, IAuthorizationService authorization)
    {
        _data = data;
        _session = session;
        _authorization = authorization;
    }

    public async Task<WorkstationInfo> GetWorkstationAsync(string hostName, CancellationToken cancellationToken = default)
    {
        var station = await FindStationCodeAsync(hostName, cancellationToken);
        var parameters = await _data.FindGlobalParametersAsync(cancellationToken);
        var serverName = await _data.GetDatabaseServerNameAsync(cancellationToken);

        return new WorkstationInfo(
            hostName, station, IsServer(parameters, station), serverName, ToClientState(parameters));
    }

    public async Task<string?> FindStationCodeAsync(string hostName, CancellationToken cancellationToken = default)
    {
        // Un nombre vacío coincidiría con las estaciones que nunca registraron el suyo.
        if (string.IsNullOrWhiteSpace(hostName))
        {
            return null;
        }

        var station = await _data.FindStationCodeAsync(hostName, cancellationToken);

        return string.IsNullOrWhiteSpace(station) ? null : station;
    }

    public async Task<bool> IsServerAsync(string station, CancellationToken cancellationToken = default)
    {
        return IsServer(await _data.FindGlobalParametersAsync(cancellationToken), station);
    }

    public async Task<string> GetInteractionAsync(string station, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(station))
        {
            return string.Empty;
        }

        return await _data.FindStationInteractionAsync(station, cancellationToken) ?? string.Empty;
    }

    public async Task<ClientState> GetClientStateAsync(CancellationToken cancellationToken = default)
    {
        return ToClientState(await _data.FindGlobalParametersAsync(cancellationToken));
    }

    public async Task<Modulo?> GetStartupModuleAsync(CancellationToken cancellationToken = default)
    {
        if (_session.Current is not { } session)
        {
            return null;
        }

        var value = await _data.FindUserStartupModuleAsync(session.User.Codigo, cancellationToken);

        if (value is not { } number)
        {
            return null;
        }

        var module = (Modulo)number;

        // El legacy abría el módulo aunque el perfil no lo permitiera.
        return StartupModules.Contains(module) && _authorization.CanAccess(module) ? module : null;
    }

    private static bool IsServer(GlobalParameters? parameters, string? station)
    {
        // Sin distinguir mayúsculas ni espacios finales, como la comparación SQL del legacy.
        return !string.IsNullOrWhiteSpace(station)
            && string.Equals(
                parameters?.ServerStation.TrimEnd(' '), station.TrimEnd(' '), StringComparison.OrdinalIgnoreCase);
    }

    private static ClientState ToClientState(GlobalParameters? parameters)
    {
        return new ClientState(parameters?.ClientName ?? string.Empty, parameters?.ConsultationOnly ?? false);
    }
}
