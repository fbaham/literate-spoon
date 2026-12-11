using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formatos de comprobantes (0 y 1). Requiere acceso al módulo.</summary>
public interface IFormatoComprobanteService
{
    Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<FormatoComprobante> GetAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Graba solo lo que cambió. <paramref name="newLogo"/> reemplaza el logo.</summary>
    Task SaveAsync(
        int format, FormatoComprobante value, byte[]? newLogo = null, CancellationToken cancellationToken = default);

    Task<byte[]?> GetImageAsync(long id, CancellationToken cancellationToken = default);
}
