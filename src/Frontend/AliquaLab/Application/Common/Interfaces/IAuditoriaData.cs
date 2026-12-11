namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Fila de <c>ingresosL</c> tal como está en la base.</summary>
/// <param name="FechaHora">Momento del ingreso (<c>yyMMddHHmm</c>).</param>
public sealed record IngresoRegistro(
    string Estacion, string Usuario, long Sesion, string FechaHora, int Condicion, int Cierre);

/// <summary>Fila de <c>logsLAAAAMM</c> tal como está en la base (sin <c>unico</c> ni otros datos de la orden).</summary>
/// <param name="Fecha">Momento de la acción (<c>yyyyMMddHHmm</c>).</param>
public sealed record LogRegistro(
    string Fecha, string Accion, string Detalle, string Usuario, string Estacion, int? Secuencia);

/// <summary>Consultas de solo lectura de la auditoría: <c>ingresosL</c> y <c>logsLAAAAMM</c>. Nunca escribe.</summary>
public interface IAuditoriaData
{
    /// <summary>Ingresos entre dos marcas <c>yyMMddHHmm</c> (inclusive), por estación y hora.</summary>
    Task<IReadOnlyList<IngresoRegistro>> ListSessionsAsync(
        string from, string to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Acciones de un mes entre dos marcas <c>yyyyMMddHHmm</c> (inclusive), por fecha. Los filtros nulos no se aplican.
    /// Devuelve a lo más <paramref name="limit"/> filas.
    /// </summary>
    Task<IReadOnlyList<LogRegistro>> ListActionsAsync(
        MonthlyTable table,
        string from,
        string to,
        string? userCode,
        string? station,
        string? action,
        int limit,
        CancellationToken cancellationToken = default);
}
