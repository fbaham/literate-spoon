using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Datos de los maestros de definiciones. Se declara <c>partial</c>: cada grupo de definiciones agrega sus operaciones
/// en un archivo propio.
/// </summary>
public partial interface IDefinicionesData
{
    /// <summary>Nombre configurado del tipo de elemento, o <c>null</c> si no está definido.</summary>
    Task<DefinicionElemento?> FindDefinitionAsync(TipoElemento type, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">El tipo no está definido.</exception>
    Task UpdateDefinitionAsync(
        TipoElemento type, DefinicionElemento definition, CancellationToken cancellationToken = default);

    /// <summary>Números de los formatos de informe de procedencias (sin el 0).</summary>
    Task<IReadOnlyList<int>> GetReportFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Exámenes habilitados que se pueden asociar a un centro.</summary>
    Task<IReadOnlyList<ExamenAsociableDto>> GetAssignableExamsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CentroListItemDto>> ListCentrosAsync(CancellationToken cancellationToken = default);

    Task<Centro?> FindCentroAsync(string codigo, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El código o el nombre ya existen.</exception>
    Task CreateCentroAsync(Centro centro, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El nombre nuevo ya existe o el código está repetido.</exception>
    Task UpdateCentroAsync(Centro centro, CancellationToken cancellationToken = default);

    Task DeleteCentroAsync(string codigo, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el código del centro y de sus referencias en las órdenes de <paramref name="orderTables"/> y en las
    /// agrupaciones, todo en una transacción.
    /// </summary>
    Task ChangeCentroCodeAsync(
        string current, string replacement, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Pasa las órdenes y agrupaciones de <paramref name="sources"/> a <paramref name="target"/> y elimina esos
    /// centros, todo en una transacción.
    /// </summary>
    Task MergeCentrosAsync(
        string target, IReadOnlyList<string> sources, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgrupacionCentros>> ListGroupsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea la agrupación con el siguiente código numérico y lo devuelve.</summary>
    Task<string> CreateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default);

    Task UpdateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default);

    Task DeleteGroupAsync(string codigo, CancellationToken cancellationToken = default);
}
