using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Valorización de prestaciones: listas de precios, precios por examen, relaciones que asignan una lista según
/// previsión, convenio u otros elementos de costo, y descuentos entre exámenes. Todo exige el módulo.
/// </summary>
/// <remarks>
/// Todas las operaciones lanzan <see cref="Exceptions.ForbiddenAccessException"/> sin permiso; las escrituras,
/// <see cref="Exceptions.ValidationException"/>, <see cref="Exceptions.NotFoundException"/> o
/// <see cref="Exceptions.ConflictException"/>.
/// </remarks>
public interface IValorizacionService
{
    Task<IReadOnlyList<ListaPrecios>> GetListsAsync(CancellationToken cancellationToken = default);

    Task CreateListAsync(ListaPrecios list, CancellationToken cancellationToken = default);

    Task UpdateListAsync(ListaPrecios list, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina la definición de la lista; sus precios se conservan. No se puede si otra lista depende de ella o una
    /// relación la usa.
    /// </summary>
    Task DeleteListAsync(int number, CancellationToken cancellationToken = default);

    /// <summary>Exámenes valorizados e insumos, ordenados por nombre.</summary>
    Task<IReadOnlyList<ExamenValorizadoDto>> GetPricesAsync(CancellationToken cancellationToken = default);

    /// <summary>Graba todos los cambios o ninguno.</summary>
    Task SavePricesAsync(IReadOnlyList<PrecioCambio> changes, CancellationToken cancellationToken = default);

    /// <summary>Calcula los precios de una lista desde la lista de la que depende.</summary>
    Task<CalculoListaResult> CalculateListAsync(int number, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CondicionPreciosDto>> GetConditionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RelacionDto>> GetRelationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea la relación (sin índice) o modifica la existente.</summary>
    Task SaveRelationAsync(RelacionInput relation, CancellationToken cancellationToken = default);

    Task DeleteRelationAsync(int index, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DescuentoDto>> GetDiscountsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea el descuento (sin índice) o modifica el existente.</summary>
    Task SaveDiscountAsync(DescuentoInput discount, CancellationToken cancellationToken = default);

    Task DeleteDiscountAsync(int index, CancellationToken cancellationToken = default);

    /// <summary>
    /// Importa los precios de una lista. Las filas inválidas se informan y no se graban; las válidas se graban juntas.
    /// </summary>
    Task<ImportacionPreciosResult> ImportAsync(
        SpreadsheetTable table, ImportacionPreciosOptions options, CancellationToken cancellationToken = default);

    /// <summary>Planilla con código, prestación, genérico y una columna por cada lista pedida.</summary>
    Task<SpreadsheetTable> BuildExportAsync(
        IReadOnlyList<int> lists, CancellationToken cancellationToken = default);
}
