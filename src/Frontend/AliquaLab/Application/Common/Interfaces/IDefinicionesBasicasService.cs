using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Definiciones básicas (<c>Menu61</c>): centros (elemento 1), el nombre de ese elemento y sus agrupaciones. Todas las
/// operaciones exigen acceso al módulo de definiciones básicas.
/// </summary>
public interface IDefinicionesBasicasService
{
    /// <summary>Nombre del elemento y las listas que necesita la ficha de un centro.</summary>
    Task<DefinicionesBasicasSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Cambia el nombre, el plural y el uso de las prestaciones asociadas del elemento 1.</summary>
    Task UpdateDefinitionAsync(DefinicionElemento definition, CancellationToken cancellationToken = default);

    /// <summary>Todos los centros, ordenados por nombre.</summary>
    Task<IReadOnlyList<CentroListItemDto>> ListCentrosAsync(CancellationToken cancellationToken = default);

    Task<Centro> GetCentroAsync(string codigo, CancellationToken cancellationToken = default);

    Task CreateCentroAsync(Centro centro, CancellationToken cancellationToken = default);

    /// <summary>Modifica el centro con ese código; para cambiar el código use <see cref="ChangeCentroCodeAsync"/>.</summary>
    Task UpdateCentroAsync(Centro centro, CancellationToken cancellationToken = default);

    /// <summary>Cambio permanente de código, que también alcanza a las órdenes ya ingresadas. Confirmar antes.</summary>
    Task ChangeCentroCodeAsync(string current, string replacement, CancellationToken cancellationToken = default);

    Task DeleteCentroAsync(string codigo, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fusiona <paramref name="sources"/> en <paramref name="target"/>: sus órdenes pasan a ese código y los centros
    /// fusionados se eliminan. No se puede deshacer. Confirmar antes.
    /// </summary>
    Task MergeCentrosAsync(
        string target, IReadOnlyCollection<string> sources, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgrupacionCentros>> ListGroupsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea la agrupación y devuelve el código asignado.</summary>
    Task<string> CreateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default);

    Task UpdateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default);

    Task DeleteGroupAsync(string codigo, CancellationToken cancellationToken = default);
}
