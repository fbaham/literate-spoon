using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Elementos de <c>elementosdetL</c> (definiciones adicionales y constituyentes).</summary>
public partial interface IDefinicionesData
{
    /// <summary>Elementos del grupo, ordenados por nombre (las categorías, por código).</summary>
    Task<IReadOnlyList<ElementoDetalle>> ListElementsAsync(
        GrupoElemento group, CancellationToken cancellationToken = default);

    Task<ElementoDetalle?> FindElementAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El código o el nombre ya existen en el grupo.</exception>
    Task CreateElementAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El nombre nuevo ya existe o el código está repetido.</exception>
    Task UpdateElementAsync(GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default);

    Task DeleteElementAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default);

    /// <summary>Configuración de un elemento adicional (5 a 7), o <c>null</c> si no está definido.</summary>
    Task<DefinicionAdicional?> FindAdditionalDefinitionAsync(
        GrupoElemento group, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">El elemento no está definido.</exception>
    Task UpdateAdditionalDefinitionAsync(
        GrupoElemento group, DefinicionAdicional definition, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el código de un elemento adicional y sus referencias en <paramref name="orderTables"/>, en una
    /// transacción.
    /// </summary>
    Task ChangeElementCodeAsync(
        GrupoElemento group, string current, string replacement, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Pasa las órdenes de <paramref name="sources"/> a <paramref name="target"/> y elimina esos elementos, en una
    /// transacción.
    /// </summary>
    Task MergeElementsAsync(
        GrupoElemento group, string target, IReadOnlyList<string> sources, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default);

    /// <summary>Identificaciones de los exámenes de una categoría.</summary>
    Task<IReadOnlyList<string>> GetExamsOfCategoryAsync(string codigo, CancellationToken cancellationToken = default);
}
