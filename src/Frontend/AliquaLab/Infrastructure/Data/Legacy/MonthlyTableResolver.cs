using System.Collections.Concurrent;
using System.Data.Common;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.ValueObjects;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Legacy;

/// <summary>
/// Resuelve las tablas mensuales contra <c>sys.tables</c>. El nombre se arma solo con un prefijo de la lista blanca y
/// el sufijo <c>AAAAMM</c> del período (igual que el legacy: año + mes con dos dígitos).
/// </summary>
/// <remarks>
/// Se cachean solo las tablas que existen: una que falta se vuelve a consultar, porque Neolab puede crearla en
/// cualquier momento sobre la misma base.
/// </remarks>
public sealed class MonthlyTableResolver : IMonthlyTableResolver
{
    private static readonly IReadOnlyDictionary<TablaMensual, string> Prefixes = new Dictionary<TablaMensual, string>
    {
        [TablaMensual.Ordenes] = "ordenesL",
        [TablaMensual.Peticiones] = "peticionesL",
        [TablaMensual.Logs] = "logsL",
        [TablaMensual.InstanciasLog] = "instanciaslogL",
        [TablaMensual.CargasLog] = "cargaslogL",
        [TablaMensual.Comandos] = "comandosL",
    };

    // Las que crea Menu00_Base.BuscarPeriodo; cargaslogL y comandosL no las crea el legacy.
    private static readonly TablaMensual[] PeriodTables =
        [TablaMensual.Logs, TablaMensual.Ordenes, TablaMensual.Peticiones, TablaMensual.InstanciasLog];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ConcurrentDictionary<(TablaMensual, PeriodoMensual), MonthlyTable> _cache = new();

    public MonthlyTableResolver(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<MonthlyTable> ResolveAsync(
        TablaMensual table, PeriodoMensual period, CancellationToken cancellationToken = default)
    {
        var prefix = PrefixOf(table);
        EnsureValid(period);

        if (_cache.TryGetValue((table, period), out var cached))
        {
            return cached;
        }

        var name = prefix + period.ToTableSuffix();

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        if (!await ExistsAsync(connection, null, name, cancellationToken))
        {
            throw new NotFoundException($"No existe la tabla mensual \"{name}\".");
        }

        return Remember(table, period);
    }

    public async Task<IReadOnlyList<MonthlyTable>> ResolveRangeAsync(
        TablaMensual table, PeriodoMensual from, PeriodoMensual to, CancellationToken cancellationToken = default)
    {
        PrefixOf(table);
        EnsureValid(from);
        EnsureValid(to);

        var periods = PeriodoMensual.Range(from, to);

        if (periods.Any(period => !_cache.ContainsKey((table, period))))
        {
            await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

            foreach (var period in await ExistingPeriodsAsync(connection, null, table, cancellationToken))
            {
                Remember(table, period);
            }
        }

        var tables = new List<MonthlyTable>();

        foreach (var period in periods)
        {
            if (_cache.TryGetValue((table, period), out var found))
            {
                tables.Add(found);
            }
        }

        return tables;
    }

    public async Task<IReadOnlyList<MonthlyTable>> CreatePeriodAsync(
        PeriodoMensual period, CancellationToken cancellationToken = default)
    {
        EnsureValid(period);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        // Evita que dos estaciones creen el mismo período a la vez.
        await connection.ExecuteAsync(new CommandDefinition(
            """
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @result < 0 THROW 50000, 'No se pudo bloquear la creación del período mensual.', 1;
            """,
            new { resource = "AliquaLab:periodo:" + period.ToTableSuffix() },
            transaction,
            cancellationToken: cancellationToken));

        var created = new List<MonthlyTable>();

        foreach (var table in PeriodTables)
        {
            var name = PrefixOf(table) + period.ToTableSuffix();

            if (await ExistsAsync(connection, transaction, name, cancellationToken))
            {
                continue;
            }

            var existing = await ExistingPeriodsAsync(connection, transaction, table, cancellationToken);
            var previous = existing.Where(candidate => candidate < period).ToList();

            if (previous.Count == 0)
            {
                throw new NotFoundException(
                    $"No hay una tabla \"{PrefixOf(table)}\" anterior a {period.ToTableSuffix()} de la cual copiar la estructura.");
            }

            var newTable = new MonthlyTable(table, period, name);
            var template = new MonthlyTable(table, previous.Max(), PrefixOf(table) + previous.Max().ToTableSuffix());

            await CopyStructureAsync(connection, transaction, template, newTable, cancellationToken);
            created.Add(newTable);
        }

        await transaction.CommitAsync(cancellationToken);

        foreach (var table in created)
        {
            Remember(table.Table, table.Period);
        }

        return created;
    }

    private static string PrefixOf(TablaMensual table)
    {
        return Prefixes.TryGetValue(table, out var prefix)
            ? prefix
            : throw new ArgumentOutOfRangeException(nameof(table), table, "La tabla mensual no está en la lista permitida.");
    }

    private static void EnsureValid(PeriodoMensual period)
    {
        // default(PeriodoMensual) se salta las validaciones del constructor.
        ArgumentOutOfRangeException.ThrowIfEqual(period, default);
    }

    private static async Task<bool> ExistsAsync(
        DbConnection connection, DbTransaction? transaction, string name, CancellationToken cancellationToken)
    {
        var count = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name = @name",
            new { name },
            transaction,
            cancellationToken: cancellationToken));

        return count > 0;
    }

    private static async Task<List<PeriodoMensual>> ExistingPeriodsAsync(
        DbConnection connection, DbTransaction? transaction, TablaMensual table, CancellationToken cancellationToken)
    {
        var prefix = PrefixOf(table);
        var names = await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name LIKE @pattern",
            new { pattern = prefix + "[0-9][0-9][0-9][0-9][0-9][0-9]" },
            transaction,
            cancellationToken: cancellationToken));

        var periods = new List<PeriodoMensual>();

        foreach (var name in names)
        {
            if (PeriodoMensual.TryParseTableSuffix(name[prefix.Length..], out var period))
            {
                periods.Add(period);
            }
        }

        return periods;
    }

    /// <summary>
    /// Columnas (tipo, nulabilidad y collation) con <c>SELECT INTO</c> sin filas, más las restricciones
    /// <c>DEFAULT</c>, que Neolab necesita al insertar. Las tablas mensuales no tienen índices, claves ni triggers.
    /// </summary>
    private static async Task CopyStructureAsync(
        DbConnection connection,
        DbTransaction transaction,
        MonthlyTable template,
        MonthlyTable target,
        CancellationToken cancellationToken)
    {
        // Los identificadores salen de la lista blanca + período; las columnas y sus DEFAULT, del catálogo.
        await connection.ExecuteAsync(new CommandDefinition(
            $"SELECT TOP (0) * INTO {target.SqlName} FROM {template.SqlName}",
            transaction: transaction,
            cancellationToken: cancellationToken));

        var defaults = await connection.QueryAsync<(string Column, string Definition)>(new CommandDefinition(
            """
            SELECT QUOTENAME(c.name), d.definition
            FROM sys.default_constraints d
            JOIN sys.columns c ON c.object_id = d.parent_object_id AND c.column_id = d.parent_column_id
            WHERE d.parent_object_id = OBJECT_ID(@template)
            ORDER BY c.column_id
            """,
            new { template = template.SqlName },
            transaction,
            cancellationToken: cancellationToken));

        foreach (var (column, definition) in defaults)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                $"ALTER TABLE {target.SqlName} ADD DEFAULT {definition} FOR {column}",
                transaction: transaction,
                cancellationToken: cancellationToken));
        }
    }

    private MonthlyTable Remember(TablaMensual table, PeriodoMensual period)
    {
        return _cache.GetOrAdd(
            (table, period),
            static key => new MonthlyTable(key.Item1, key.Item2, Prefixes[key.Item1] + key.Item2.ToTableSuffix()));
    }
}
