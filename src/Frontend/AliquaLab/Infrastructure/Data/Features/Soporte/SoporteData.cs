using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Soporte;

/// <summary>
/// Diagnóstico de la base: propiedades del servidor y metadatos de tablas (<c>sys.tables</c>, <c>sys.partitions</c>).
/// No lee filas de datos del laboratorio ni escribe nada. Las columnas salen de <see cref="LegacySchemaCatalog"/>.
/// </summary>
public sealed class SoporteData : ISoporteData
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly LegacySchemaCatalog _schema;

    public SoporteData(IDbConnectionFactory connectionFactory, LegacySchemaCatalog schema)
    {
        _connectionFactory = connectionFactory;
        _schema = schema;
    }

    public async Task<InformacionServidor> GetServerInfoAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleAsync<ServerRow>(new CommandDefinition(
            """
            SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(50)) AS Version,
                   CAST(SERVERPROPERTY('Edition') AS nvarchar(100)) AS Edicion,
                   DB_NAME() AS BaseDatos,
                   CAST(DATABASEPROPERTYEX(DB_NAME(), 'Collation') AS nvarchar(100)) AS Intercalacion,
                   SYSDATETIME() AS HoraServidor
            """,
            cancellationToken: cancellationToken));

        return new InformacionServidor(
            row.Version ?? string.Empty, row.Edicion ?? string.Empty, row.BaseDatos ?? string.Empty,
            row.Intercalacion ?? string.Empty, row.HoraServidor);
    }

    public async Task<IReadOnlyList<EstadoTabla>> GetTableStatesAsync(
        IReadOnlyList<string> tables, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tables);

        if (tables.Count == 0)
        {
            return [];
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<TableRow>(new CommandDefinition(
            """
            SELECT t.name AS Nombre, ISNULL(SUM(p.rows), 0) AS Filas
            FROM sys.tables t
            LEFT JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
            WHERE t.schema_id = SCHEMA_ID(N'dbo') AND t.name IN @tables
            GROUP BY t.name
            """,
            new { tables },
            cancellationToken: cancellationToken))).ToDictionary(r => r.Nombre, StringComparer.OrdinalIgnoreCase);

        var result = new List<EstadoTabla>(tables.Count);

        foreach (var table in tables)
        {
            if (rows.TryGetValue(table, out var row))
            {
                var columns = await _schema.GetColumnsAsync(row.Nombre, cancellationToken);
                result.Add(new EstadoTabla(row.Nombre, true, columns.Count, row.Filas));
            }
            else
            {
                result.Add(new EstadoTabla(table, false, 0, 0));
            }
        }

        return result;
    }

    private sealed record ServerRow(
        string? Version, string? Edicion, string? BaseDatos, string? Intercalacion, DateTime HoraServidor);

    private sealed record TableRow(string Nombre, long Filas);
}
