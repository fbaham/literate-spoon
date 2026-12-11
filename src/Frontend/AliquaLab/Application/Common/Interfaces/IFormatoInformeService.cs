using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formatos de informe y su distribución. Requiere acceso al módulo.</summary>
public interface IFormatoInformeService
{
    Task<OpcionesFormatoInforme> GetOptionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoInforme>> GetElementsAsync(
        int format, string section, CancellationToken cancellationToken = default);

    /// <summary>Crea un formato con todos los elementos ocultos y devuelve su número.</summary>
    Task<int> CreateAsync(CancellationToken cancellationToken = default);

    /// <summary>El formato 0 no se puede eliminar, ni uno que use alguna procedencia.</summary>
    Task DeleteAsync(int format, CancellationToken cancellationToken = default);

    Task CopyAsync(int source, int target, CancellationToken cancellationToken = default);

    /// <summary>Graba solo los elementos que cambiaron.</summary>
    Task SaveSectionAsync(CambiosSeccion changes, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetUsageAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Con <c>null</c>, la distribución general.</summary>
    Task<DistribucionInforme> GetLayoutAsync(int? format, CancellationToken cancellationToken = default);

    Task SaveLayoutAsync(int? format, DistribucionInforme layout, CancellationToken cancellationToken = default);

    Task<byte[]?> GetImageAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Genera un PDF con una sección, tal como está guardada, y devuelve su ruta.</summary>
    Task<string> CreatePreviewAsync(int format, string section, CancellationToken cancellationToken = default);
}
