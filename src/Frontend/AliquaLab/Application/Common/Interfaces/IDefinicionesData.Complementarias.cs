using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Nombres en <c>elementosdefL</c> de los elementos complementarios (8 a 10 y 16) y de costos (21 a 23).</summary>
public partial interface IDefinicionesData
{
    /// <summary>Configuración de un elemento complementario, o <c>null</c> si no está definido.</summary>
    Task<DefinicionComplementaria?> FindComplementaryDefinitionAsync(
        GrupoElemento group, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">El elemento no está definido.</exception>
    Task UpdateComplementaryDefinitionAsync(
        GrupoElemento group, DefinicionComplementaria definition, CancellationToken cancellationToken = default);

    /// <summary>Nombre de un elemento de costos, o <c>null</c> si no está definido.</summary>
    Task<string?> FindCostNameAsync(GrupoElemento group, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">El elemento no está definido.</exception>
    Task UpdateCostNameAsync(GrupoElemento group, string name, CancellationToken cancellationToken = default);
}
