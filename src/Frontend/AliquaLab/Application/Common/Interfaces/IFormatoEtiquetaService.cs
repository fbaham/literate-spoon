using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formatos de etiquetas. Requiere acceso al módulo.</summary>
public interface IFormatoEtiquetaService
{
    Task<OpcionesEtiquetas> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoEtiqueta>> GetAsync(int format, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(CancellationToken cancellationToken = default);

    Task CopyAsync(int source, int target, CancellationToken cancellationToken = default);

    /// <summary>Elimina un formato que no sea de los tres base ni esté en uso.</summary>
    Task DeleteAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Graba solo lo que cambió.</summary>
    Task SaveAsync(int format, IReadOnlyList<ElementoEtiqueta> elements, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetStationsAsync(int format, CancellationToken cancellationToken = default);
}
