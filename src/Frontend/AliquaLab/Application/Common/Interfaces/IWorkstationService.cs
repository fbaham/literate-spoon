using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Workstation.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Estación en la que corre la aplicación y parámetros que se muestran al ingresar.</summary>
public interface IWorkstationService
{
    /// <summary>
    /// Datos de la estación para el ingreso y la barra de estado. No requiere sesión. Si el equipo no está registrado,
    /// <see cref="WorkstationInfo.StationCode"/> es <c>null</c>.
    /// </summary>
    Task<WorkstationInfo> GetWorkstationAsync(string hostName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Código de la estación en red registrada con ese nombre de equipo (<c>BuscarNombreEstacion</c>), o <c>null</c>.
    /// </summary>
    Task<string?> FindStationCodeAsync(string hostName, CancellationToken cancellationToken = default);

    /// <summary>Indica si la estación es la definida como servidor (<c>EsServidor</c>).</summary>
    Task<bool> IsServerAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marcas de interacción de la estación (<c>InteraccionDe</c>, <c>parametroslocL.interaccion</c>), o cadena vacía.
    /// </summary>
    Task<string> GetInteractionAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>Nombre del cliente y modo de operación (<c>EstadoCliente</c> / <c>AlcanceDe</c>).</summary>
    Task<ClientState> GetClientStateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Módulo que se abre al ingresar (<c>usuariosL.predeterminado</c> del usuario de la sesión). <c>null</c> significa
    /// quedarse en el menú principal: sin sesión, sin preferencia, valor desconocido o módulo sin permiso.
    /// </summary>
    Task<Modulo?> GetStartupModuleAsync(CancellationToken cancellationToken = default);
}
