using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Auditoria;

/// <summary>
/// Lectura de <c>ingresosL</c> y <c>logsLAAAAMM</c>. Solo SELECT, con SQL parametrizado; el nombre de la tabla mensual
/// viene de <see cref="IMonthlyTableResolver"/>. Las tablas no tienen índices: siempre se filtra por rango y se limita
/// el número de filas.
/// </summary>
public sealed class AuditoriaData : IAuditoriaData
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AuditoriaData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<IngresoRegistro>> ListSessionsAsync(
        string from, string to, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<SessionRow>(new CommandDefinition(
            """
            SELECT ISNULL(estacion, '') AS Estacion, ISNULL(usuario, '') AS Usuario, sesion AS Sesion,
                ISNULL(fechahora, '') AS FechaHora, CAST(condicion AS int) AS Condicion, CAST(cierre AS int) AS Cierre
            FROM [dbo].[ingresosL]
            WHERE fechahora >= @from AND fechahora <= @to
            ORDER BY estacion, fechahora, sesion
            """,
            new { from, to },
            cancellationToken: cancellationToken));

        return rows.Select(r => new IngresoRegistro(r.Estacion, r.Usuario, r.Sesion, r.FechaHora, r.Condicion, r.Cierre))
            .ToList();
    }

    public async Task<IReadOnlyList<LogRegistro>> ListActionsAsync(
        MonthlyTable table,
        string from,
        string to,
        string? userCode,
        string? station,
        string? action,
        int limit,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);

        if (table.Table != TablaMensual.Logs)
        {
            throw new ArgumentOutOfRangeException(nameof(table), table.Table, "Solo se auditan las tablas de logs.");
        }

        var filters = string.Empty;

        if (userCode is not null)
        {
            filters += " AND usuario = @userCode";
        }

        if (station is not null)
        {
            filters += " AND estacion = @station";
        }

        if (action is not null)
        {
            filters += " AND accion = @action";
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Solo las columnas que se muestran; no hay campos de clave en esta tabla.
        var rows = await connection.QueryAsync<LogRow>(new CommandDefinition(
            $"""
            SELECT TOP (@limit) ISNULL(fecha, '') AS Fecha, ISNULL(accion, '') AS Accion, ISNULL(detalle, '') AS Detalle,
                ISNULL(usuario, '') AS Usuario, ISNULL(estacion, '') AS Estacion, secuencia AS Secuencia
            FROM {table.SqlName}
            WHERE fecha >= @from AND fecha <= @to{filters}
            ORDER BY fecha, secuencia
            """,
            new { limit, from, to, userCode, station, action },
            cancellationToken: cancellationToken));

        return rows.Select(r => new LogRegistro(r.Fecha, r.Accion, r.Detalle, r.Usuario, r.Estacion, r.Secuencia)).ToList();
    }

    private sealed class SessionRow
    {
        public string Estacion { get; set; } = string.Empty;

        public string Usuario { get; set; } = string.Empty;

        public long Sesion { get; set; }

        public string FechaHora { get; set; } = string.Empty;

        public int Condicion { get; set; }

        public int Cierre { get; set; }
    }

    private sealed class LogRow
    {
        public string Fecha { get; set; } = string.Empty;

        public string Accion { get; set; } = string.Empty;

        public string Detalle { get; set; } = string.Empty;

        public string Usuario { get; set; } = string.Empty;

        public string Estacion { get; set; } = string.Empty;

        public int? Secuencia { get; set; }
    }
}
