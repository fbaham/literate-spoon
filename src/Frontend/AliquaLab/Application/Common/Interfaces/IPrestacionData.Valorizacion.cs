using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Fila de <c>relacionesL</c>: relación de lista (tipo <c>R</c>) o descuento (tipo <c>D</c>).</summary>
public sealed record RelacionFila
{
    public const string TipoRelacion = "R";
    public const string TipoDescuento = "D";

    public int Indice { get; init; }

    public string Tipo { get; init; } = TipoRelacion;

    public int Condicion1 { get; init; }

    public string Valor1 { get; init; } = string.Empty;

    public int Condicion2 { get; init; }

    public string Valor2 { get; init; } = string.Empty;

    public int Condicion3 { get; init; }

    public string Valor3 { get; init; } = string.Empty;

    public int Lista { get; init; }

    public long Costo1 { get; init; }

    public long Costo2 { get; init; }
}

/// <summary>Examen que lleva precio.</summary>
/// <param name="Valorizado">Falso en los insumos que no están marcados como valorizados.</param>
public sealed record ExamenConPrecio(string Codigo, string Nombre, string Compacto, string Generico, bool Valorizado);

public sealed record PrecioFila(string Codigo, int Lista, long Valor);

public partial interface IPrestacionData
{
    /// <summary>Listas ordenadas por número.</summary>
    Task<IReadOnlyList<ListaPrecios>> ListPriceListsAsync(CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El número ya está asignado.</exception>
    Task CreatePriceListAsync(ListaPrecios list, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe la lista.</exception>
    Task UpdatePriceListAsync(ListaPrecios list, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe la lista.</exception>
    /// <exception cref="Exceptions.ConflictException">Otra lista o una relación la usa.</exception>
    Task DeletePriceListAsync(int number, CancellationToken cancellationToken = default);

    /// <summary>Exámenes valorizados e insumos, ordenados por nombre.</summary>
    Task<IReadOnlyList<ExamenConPrecio>> ListPricedExamsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrecioFila>> ListPricesAsync(CancellationToken cancellationToken = default);

    /// <summary>Graba o quita cada precio, todo en una transacción.</summary>
    Task SavePricesAsync(IReadOnlyList<PrecioCambio> changes, CancellationToken cancellationToken = default);

    /// <summary>Elementos marcados como "de costo", con sus valores.</summary>
    Task<IReadOnlyList<CondicionPreciosDto>> ListPriceConditionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RelacionFila>> ListRelationsAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>Crea la fila con el siguiente índice libre (se ignora el que traiga).</summary>
    Task CreateRelationAsync(RelacionFila relation, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe ese índice con ese tipo.</exception>
    /// <exception cref="Exceptions.ConflictException">El índice está repetido.</exception>
    Task UpdateRelationAsync(RelacionFila relation, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe ese índice con ese tipo.</exception>
    /// <exception cref="Exceptions.ConflictException">El índice está repetido.</exception>
    Task DeleteRelationAsync(int index, string type, CancellationToken cancellationToken = default);
}
