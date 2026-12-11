using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Definiciones adicionales (<c>Menu62</c>): elementos 5 a 7 y los médicos publicados en la web. Cada elemento exige su
/// propio atributo del perfil.
/// </summary>
public interface IDefinicionesAdicionalesService
{
    /// <summary>Los elementos que el usuario puede editar y las listas para asociarlos.</summary>
    Task<DefinicionesAdicionalesSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task UpdateDefinitionAsync(
        GrupoElemento group, DefinicionAdicional definition, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoDetalle>> ListAsync(GrupoElemento group, CancellationToken cancellationToken = default);

    Task<ElementoDetalle> GetAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    Task CreateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    /// <summary>Modifica el elemento con ese código; para cambiar el código use <see cref="ChangeCodeAsync"/>.</summary>
    Task UpdateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    /// <summary>Cambio permanente de código, que también alcanza a las órdenes ya ingresadas. Confirmar antes.</summary>
    Task ChangeCodeAsync(
        GrupoElemento group, string current, string replacement, CancellationToken cancellationToken = default);

    Task DeleteAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fusiona <paramref name="sources"/> en <paramref name="target"/>: sus órdenes pasan a ese código y los fusionados
    /// se eliminan. No se puede deshacer. Confirmar antes.
    /// </summary>
    Task MergeAsync(
        GrupoElemento group, string target, IReadOnlyCollection<string> sources,
        CancellationToken cancellationToken = default);

    /// <summary>Médicos publicados en la web, sin sus accesos. Solo administradores con usuarios web.</summary>
    Task<IReadOnlyList<ProcedenciaWebDto>> GetMedicosWebAsync(CancellationToken cancellationToken = default);

    /// <summary>Médicos del laboratorio, para agregarlos a la publicación.</summary>
    Task<IReadOnlyList<ProcedenciaWebDto>> GetMedicosLocalesAsync(CancellationToken cancellationToken = default);

    Task SaveMedicosWebAsync(
        IReadOnlyList<ProcedenciaWebInput> medicos, CancellationToken cancellationToken = default);
}
