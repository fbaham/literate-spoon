using AliquaLab.Application.Features.Workstation.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Consultas de estación y parámetros sobre <c>parametrosgloL</c>, <c>parametroslocL</c> y <c>usuariosL</c>.</summary>
public interface IWorkstationData
{
    /// <summary>Código de la estación en red (<c>red = 1</c>) con ese nombre de equipo, o <c>null</c>.</summary>
    Task<string?> FindStationCodeAsync(string hostName, CancellationToken cancellationToken = default);

    /// <summary><c>interaccion</c> de la estación en red, o <c>null</c>.</summary>
    Task<string?> FindStationInteractionAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>Parámetros globales, o <c>null</c> si la tabla está vacía.</summary>
    Task<GlobalParameters?> FindGlobalParametersAsync(CancellationToken cancellationToken = default);

    /// <summary><c>usuariosL.predeterminado</c> del usuario, o <c>null</c>.</summary>
    Task<int?> FindUserStartupModuleAsync(string userCode, CancellationToken cancellationToken = default);

    /// <summary>Nombre del servidor de base de datos configurado.</summary>
    Task<string> GetDatabaseServerNameAsync(CancellationToken cancellationToken = default);
}
