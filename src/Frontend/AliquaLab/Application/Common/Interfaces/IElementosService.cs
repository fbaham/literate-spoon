using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Mantención de los registros de un elemento (código, nombre, identificación, habilitado y selecto).</summary>
public interface IElementosService
{
    Task<IReadOnlyList<ElementoDetalle>> ListAsync(GrupoElemento group, CancellationToken cancellationToken = default);

    Task<ElementoDetalle> GetAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    Task CreateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    /// <summary>Modifica el registro con ese código.</summary>
    Task UpdateAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    Task DeleteAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);
}
