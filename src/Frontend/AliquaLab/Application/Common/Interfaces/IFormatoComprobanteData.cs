using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Comprobantes: <c>elementosinfL</c> (sección R, conjunto 0 y 1), <c>parametrosgloL.recibo1</c> y el logo.</summary>
public interface IFormatoComprobanteData
{
    /// <summary>Elementos de <c>elementosdefL</c> con <c>listado</c> 10 (orden) y 11 o 12 (detalle).</summary>
    Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoComprobante>> GetElementsAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Texto de <c>recibo1</c>; <c>null</c> si no hay parámetros generales.</summary>
    Task<string?> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task<byte[]?> FindImageAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba en una sola transacción los elementos, las opciones (si no son <c>null</c>) y, si hay una imagen nueva,
    /// el logo de los comprobantes (fila <c>tipo = 'recibo'</c> de <c>imagenesL</c>), apuntando a él el elemento
    /// <paramref name="imageElement"/>.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">Algún elemento ya no existe o no hay parámetros.</exception>
    Task SaveAsync(
        int format, IReadOnlyList<ElementoComprobante> elements, string? settings, int? imageElement, byte[]? image,
        CancellationToken cancellationToken = default);
}
