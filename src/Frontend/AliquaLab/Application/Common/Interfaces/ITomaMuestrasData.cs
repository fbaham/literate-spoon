using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Common.Interfaces;

/// <param name="Numeracion">Correlativo visible de las órdenes (<c>parametrosgloL.orden</c>), en minúsculas.</param>
/// <param name="Contenido">Qué número llevan las etiquetas.</param>
public sealed record ParametrosTomaMuestras(string Numeracion, ContenidoCodigoBarra Contenido);

/// <summary>Una orden del índice <c>ordenesL</c> que calza con un número buscado.</summary>
/// <param name="Unico">Número interno.</param>
/// <param name="Numero">Número visible, según la numeración configurada.</param>
/// <param name="Periodo">Mes de sus tablas.</param>
public sealed record OrdenIndice(long Unico, long Numero, PeriodoMensual Periodo);

/// <summary>Examen visto desde la toma de muestras.</summary>
/// <param name="Codigo">Código del examen.</param>
/// <param name="Nombre">Nombre compacto.</param>
/// <param name="Seccion">Código de la sección.</param>
/// <param name="Categoria">Categoría de muestra del examen; vacía si no lleva etiqueta.</param>
/// <param name="CategoriasIncluidas">Categorías de las prestaciones que contiene.</param>
public sealed record ExamenMuestra(
    string Codigo, string Nombre, string Seccion, string Categoria, IReadOnlyList<string> CategoriasIncluidas);

/// <summary>Categoría de muestra (elemento 4).</summary>
/// <param name="Codigo">Código.</param>
/// <param name="Descripcion">Nombre, con el compacto entre corchetes si tiene.</param>
/// <param name="Digitos">Largo de su código de barras (columna <c>grupo</c>; 8 si no está definido).</param>
public sealed record CategoriaMuestra(string Codigo, string Descripcion, int Digitos);

/// <summary>Consultas y grabación de la toma de muestras.</summary>
public interface ITomaMuestrasData
{
    Task<ParametrosTomaMuestras> GetParametersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Órdenes con ese número. <paramref name="numbering"/> es una numeración de <c>parametrosgloL.orden</c> y
    /// <paramref name="date"/> delimita el día, semana, mes o año según ella. Las numeraciones por centro pueden
    /// devolver varias.
    /// </summary>
    Task<IReadOnlyList<OrdenIndice>> FindOrdersAsync(
        string numbering, long number, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Correlativo de la orden en el índice; <c>null</c> si no está.</summary>
    Task<long?> FindNumberAsync(string numbering, long unico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExamenMuestra>> GetExamsAsync(
        IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaMuestra>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba la fecha y hora de la toma y las etiquetas que falten, en una sola transacción y respetando la marca de
    /// bloqueo del legacy. No toca estados ni resultados, ni reemplaza etiquetas ya grabadas o de exámenes validados
    /// o eliminados.
    /// </summary>
    /// <param name="period">Mes de la orden.</param>
    /// <param name="unico">Número interno de la orden.</param>
    /// <param name="origin">Procedencia, para la marca de bloqueo por centro.</param>
    /// <param name="takenAt">Fecha y hora de la toma.</param>
    /// <param name="labels">Texto de <c>etiquetas</c> por línea.</param>
    /// <param name="cancellationToken">Cancelación.</param>
    /// <exception cref="Exceptions.NotFoundException">No existe la orden.</exception>
    Task SaveSamplingAsync(
        PeriodoMensual period,
        long unico,
        string origin,
        DateTime takenAt,
        IReadOnlyDictionary<int, string> labels,
        CancellationToken cancellationToken = default);
}
