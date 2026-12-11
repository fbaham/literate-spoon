using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formatos de etiquetas: <c>formatosL</c> (<c>tipo = 'etiquetas'</c>) y <c>elementosinfL</c> (sección B).</summary>
public interface IFormatoEtiquetaData
{
    Task<IReadOnlyList<int>> GetFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Datos que puede imprimir un texto (<c>elementosdefL.barra = 1</c>).</summary>
    Task<IReadOnlyList<OrigenCampo>> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoEtiqueta>> GetElementsAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Crea un formato con sus diez elementos ocultos y devuelve su número.</summary>
    Task<int> CreateAsync(CancellationToken cancellationToken = default);

    /// <summary>Copia la posición, visibilidad, dato y letra de cada elemento sobre el otro formato.</summary>
    /// <exception cref="Exceptions.NotFoundException">Alguno de los dos no tiene elementos.</exception>
    Task CopyAsync(int source, int target, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">Alguna estación usa el formato.</exception>
    Task DeleteAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Graba esos elementos en una sola transacción.</summary>
    Task SaveAsync(int format, IReadOnlyList<ElementoEtiqueta> elements, CancellationToken cancellationToken = default);

    /// <summary>Estaciones que imprimen con el formato.</summary>
    Task<IReadOnlyList<string>> GetStationsAsync(int format, CancellationToken cancellationToken = default);
}
