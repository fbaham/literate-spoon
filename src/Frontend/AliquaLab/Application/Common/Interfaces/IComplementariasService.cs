using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Definiciones complementarias (<c>Menu65</c>): elementos 8, 9, 10 y 16. Cada uno exige su propio atributo del perfil.
/// </summary>
public interface IComplementariasService : IElementosService
{
    /// <summary>Los elementos que el usuario puede editar y los exámenes para los que pueden ser obligatorios.</summary>
    Task<ComplementariasSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task UpdateDefinitionAsync(
        GrupoElemento group, DefinicionComplementaria definition, CancellationToken cancellationToken = default);

    /// <summary>Cambio permanente de código, que también alcanza a las órdenes ya ingresadas. Confirmar antes.</summary>
    Task ChangeCodeAsync(
        GrupoElemento group, string current, string replacement, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fusiona <paramref name="sources"/> en <paramref name="target"/>: sus órdenes pasan a ese código y los fusionados
    /// se eliminan. No se puede deshacer. Confirmar antes.
    /// </summary>
    Task MergeAsync(
        GrupoElemento group, string target, IReadOnlyCollection<string> sources,
        CancellationToken cancellationToken = default);
}
