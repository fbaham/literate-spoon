using AliquaLab.Application.Features.Soporte.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Consultas de diagnóstico sobre la conexión activa. Solo lee metadatos (<c>sys.*</c> y propiedades del servidor);
/// no hay SQL libre ni escrituras.
/// </summary>
public interface ISoporteData
{
    Task<InformacionServidor> GetServerInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>Estado de las tablas pedidas, en el mismo orden. Los nombres viajan como parámetros.</summary>
    Task<IReadOnlyList<EstadoTabla>> GetTableStatesAsync(
        IReadOnlyList<string> tables, CancellationToken cancellationToken = default);
}
