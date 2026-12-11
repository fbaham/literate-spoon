using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Familias de tablas mensuales del legacy. Es la lista blanca: no existe otra forma de pedir una tabla.</summary>
public enum TablaMensual
{
    Ordenes,
    Peticiones,
    Logs,
    InstanciasLog,
    CargasLog,
    Comandos,
}

/// <summary>Tabla mensual cuya existencia ya fue verificada en la base.</summary>
/// <param name="Table">Familia a la que pertenece.</param>
/// <param name="Period">Mes de la tabla.</param>
/// <param name="Name">Nombre sin esquema ni corchetes (p. ej. <c>ordenesL202403</c>).</param>
public sealed record MonthlyTable(TablaMensual Table, PeriodoMensual Period, string Name)
{
    /// <summary>Nombre calificado y delimitado, listo para usar en SQL (<c>[dbo].[ordenesL202403]</c>).</summary>
    public string SqlName => $"[dbo].[{Name}]";
}

/// <summary>
/// Resuelve las tablas mensuales (<c>ordenesLAAAAMM</c>, <c>peticionesLAAAAMM</c>, etc.). Es el único origen
/// permitido de esos nombres al armar SQL.
/// </summary>
public interface IMonthlyTableResolver
{
    /// <summary>
    /// Tabla del período. Lanza <see cref="NotFoundException"/> si no existe y
    /// <see cref="ArgumentOutOfRangeException"/> si la familia o el período no son válidos.
    /// </summary>
    Task<MonthlyTable> ResolveAsync(TablaMensual table, PeriodoMensual period, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tablas existentes entre los dos períodos (inclusive), en orden ascendente, para consultas que cruzan meses.
    /// Los meses sin tabla se omiten, así que la lista puede venir vacía.
    /// </summary>
    Task<IReadOnlyList<MonthlyTable>> ResolveRangeAsync(
        TablaMensual table, PeriodoMensual from, PeriodoMensual to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea las tablas del período que el legacy crea para un mes nuevo (órdenes, peticiones, logs e instancias de
    /// log) y que todavía falten, copiando la estructura del mes anterior más reciente de cada una. Es idempotente y
    /// atómico: devuelve solo las tablas creadas. Lanza <see cref="NotFoundException"/> si alguna no tiene un mes
    /// anterior del cual copiar.
    /// </summary>
    Task<IReadOnlyList<MonthlyTable>> CreatePeriodAsync(PeriodoMensual period, CancellationToken cancellationToken = default);
}
