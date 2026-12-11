using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Definiciones constituyentes (<c>Menu63</c>): tipos de muestra, secciones, subsecciones y categorías (rotulación de
/// tubos). Cada grupo exige su propio atributo del perfil.
/// </summary>
public interface IConstituyentesService
{
    /// <summary>Los grupos que el usuario puede editar y los formatos de informe.</summary>
    Task<ConstituyentesSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Cambia el nombre y el plural de las secciones, subsecciones o categorías.</summary>
    Task RenameGroupAsync(
        GrupoElemento group, string nombre, string plural, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoDetalle>> ListAsync(GrupoElemento group, CancellationToken cancellationToken = default);

    Task<ElementoDetalle> GetAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    Task CreateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    Task UpdateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    Task DeleteAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    /// <summary>Identificaciones de los exámenes que usan la categoría.</summary>
    Task<IReadOnlyList<string>> GetExamsOfCategoryAsync(string codigo, CancellationToken cancellationToken = default);
}
