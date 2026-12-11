using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Firma y datos del director técnico (<c>usuariosL.funcion = 'DT'</c>).</summary>
public sealed record FirmaDirector(
    string Registro1, string Registro2, string Registro3, string Formato, string Ubicacion);

/// <summary>
/// Formatos de informe: <c>formatosL</c> (<c>tipo = 'procedencias'</c>), <c>elementosinfL</c> (secciones I, E y P) e
/// <c>imagenesL</c>.
/// </summary>
public interface IFormatoInformeData
{
    Task<IReadOnlyList<int>> GetFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Elementos que se pueden mostrar en un informe (<c>elementosdefL.informe = 1</c>).</summary>
    Task<IReadOnlyList<OrigenCampo>> GetFieldSourcesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoInforme>> GetElementsAsync(
        int format, string section, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea el formato siguiente al mayor, con la distribución del formato 0 (o la general) y esos elementos.
    /// </summary>
    Task<int> CreateAsync(IReadOnlyList<ElementoInforme> elements, CancellationToken cancellationToken = default);

    /// <summary>Elimina un formato y sus elementos. Las imágenes se conservan.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    /// <exception cref="Exceptions.ConflictException">Lo usa alguna procedencia.</exception>
    Task DeleteAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Reemplaza los elementos de <paramref name="target"/> por una copia de los de <paramref name="source"/>.</summary>
    /// <exception cref="Exceptions.NotFoundException">Alguno no existe, o el origen no tiene elementos.</exception>
    Task CopyAsync(int source, int target, CancellationToken cancellationToken = default);

    /// <summary>Graba esos elementos y sus imágenes nuevas en una sola transacción.</summary>
    /// <exception cref="Exceptions.NotFoundException">Alguno de los elementos ya no existe.</exception>
    Task SaveElementsAsync(CambiosSeccion changes, CancellationToken cancellationToken = default);

    /// <summary>Procedencias que usan el formato; las que lo usan para la web terminan en " (web)".</summary>
    Task<IReadOnlyList<string>> GetUsageAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Distribución del formato; con <c>null</c>, la general. <c>null</c> si no hay.</summary>
    Task<string?> GetLayoutAsync(int? format, CancellationToken cancellationToken = default);

    /// <summary>Graba la distribución del formato; con <c>null</c>, la general.</summary>
    /// <exception cref="Exceptions.NotFoundException">El formato no existe.</exception>
    Task SaveLayoutAsync(int? format, string layout, CancellationToken cancellationToken = default);

    Task<byte[]?> FindImageAsync(long id, CancellationToken cancellationToken = default);

    Task<FirmaDirector?> FindDirectorSignatureAsync(CancellationToken cancellationToken = default);
}
