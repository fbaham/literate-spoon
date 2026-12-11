using System.Collections.Concurrent;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Legacy;

/// <summary>
/// Columnas que tiene cada tabla de la base. Las tablas mensuales cambian de columnas entre meses, así que los
/// <c>SELECT</c> deben armarse solo con las que existen.
/// </summary>
/// <remarks>Las columnas se cachean por tabla durante la vida de la aplicación; una tabla inexistente no se cachea.</remarks>
public sealed class LegacySchemaCatalog
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ConcurrentDictionary<string, IReadOnlyList<string>> _cache = new(StringComparer.OrdinalIgnoreCase);

    public LegacySchemaCatalog(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <summary>
    /// Columnas de la tabla (nombre sin esquema ni corchetes) en su orden físico. Lanza
    /// <see cref="NotFoundException"/> si la tabla no existe.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetColumnsAsync(string table, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(table);

        if (_cache.TryGetValue(table, out var cached))
        {
            return cached;
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var columns = (await connection.QueryAsync<string>(new CommandDefinition(
            """
            SELECT c.name
            FROM sys.tables t
            JOIN sys.columns c ON c.object_id = t.object_id
            WHERE t.schema_id = SCHEMA_ID(N'dbo') AND t.name = @table
            ORDER BY c.column_id
            """,
            new { table },
            cancellationToken: cancellationToken))).ToArray();

        if (columns.Length == 0)
        {
            throw new NotFoundException($"No existe la tabla \"{table}\".");
        }

        return _cache.GetOrAdd(table, Array.AsReadOnly(columns));
    }

    /// <summary>
    /// Lista para un <c>SELECT</c> con las columnas pedidas que existen en la tabla, en el orden pedido
    /// (p. ej. <c>[unico], [linea]</c>). Las que no existen se omiten. El texto sale del catálogo de la base, nunca
    /// de <paramref name="wanted"/>. Lanza <see cref="NotFoundException"/> si no existe la tabla o ninguna columna.
    /// </summary>
    public async Task<string> BuildSelectListAsync(
        string table, IEnumerable<string> wanted, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(wanted);

        var columns = (await GetColumnsAsync(table, cancellationToken))
            .ToDictionary(column => column, StringComparer.OrdinalIgnoreCase);

        var selected = new List<string>();

        foreach (var name in wanted.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (columns.TryGetValue(name, out var column))
            {
                selected.Add("[" + column.Replace("]", "]]", StringComparison.Ordinal) + "]");
            }
        }

        return selected.Count > 0
            ? string.Join(", ", selected)
            : throw new NotFoundException($"La tabla \"{table}\" no tiene ninguna de las columnas pedidas.");
    }
}
