using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>
/// Resolución de tablas mensuales y catálogo de columnas contra el esquema de referencia, que trae solo algunos meses
/// de cada familia (p. ej. órdenes: 202312, 202402, 202512, 202607, 202610, 202611 y 202612).
/// </summary>
[TestFixture]
public class MonthlyTableResolverTests : LabDatabaseFixture
{
    private HashSet<string> _originalTables = [];
    private MonthlyTableResolver _resolver = null!;
    private LegacySchemaCatalog _catalog = null!;

    [SetUp]
    public async Task CreateSubjectsAsync()
    {
        // Instancias nuevas por prueba: así la caché no arrastra tablas que otra prueba creó y borró.
        var factory = await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f));
        _resolver = new MonthlyTableResolver(factory);
        _catalog = new LegacySchemaCatalog(factory);
        _originalTables = await TableNamesAsync();
    }

    [TearDown]
    public async Task DropCreatedTablesAsync()
    {
        // El contenedor se comparte y Respawn solo borra filas: el esquema debe quedar como estaba.
        foreach (var table in (await TableNamesAsync()).Except(_originalTables))
        {
            await ExecuteAsync($"DROP TABLE [dbo].[{table}]");
        }
    }

    [TestCase(TablaMensual.Ordenes, 2026, 12, "ordenesL202612")]
    [TestCase(TablaMensual.Peticiones, 2023, 2, "peticionesL202302")]
    [TestCase(TablaMensual.Logs, 2026, 7, "logsL202607")]
    [TestCase(TablaMensual.InstanciasLog, 2026, 12, "instanciaslogL202612")]
    [TestCase(TablaMensual.CargasLog, 2026, 7, "cargaslogL202607")]
    [TestCase(TablaMensual.Comandos, 2021, 3, "comandosL202103")]
    public async Task ShouldResolveExistingTable(TablaMensual table, int year, int month, string expected)
    {
        var resolved = await _resolver.ResolveAsync(table, new PeriodoMensual(year, month));

        Assert.Multiple(() =>
        {
            Assert.That(resolved.Name, Is.EqualTo(expected));
            Assert.That(resolved.SqlName, Is.EqualTo($"[dbo].[{expected}]"));
        });
        Assert.That(await ScalarAsync<int>($"SELECT COUNT(*) FROM {resolved.SqlName}"), Is.Zero);
    }

    [Test]
    public async Task ShouldBeRegisteredInServices()
    {
        var resolved = await WithServiceAsync(
            (IMonthlyTableResolver resolver) => resolver.ResolveAsync(TablaMensual.Ordenes, new PeriodoMensual(2026, 12)));

        var columns = await WithServiceAsync((LegacySchemaCatalog catalog) => catalog.GetColumnsAsync(resolved.Name));

        Assert.That(columns, Does.Contain("unico"));
    }

    [Test]
    public async Task ShouldThrowWhenTableDoesNotExist()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _resolver.ResolveAsync(TablaMensual.Ordenes, new PeriodoMensual(2026, 8)));

        Assert.That(exception!.Message, Does.Contain("ordenesL202608"));
    }

    [Test]
    public async Task ShouldRejectTableOutsideWhitelist()
    {
        var period = new PeriodoMensual(2026, 12);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _resolver.ResolveAsync((TablaMensual)99, period));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _resolver.ResolveRangeAsync((TablaMensual)99, period, period));
    }

    [Test]
    public async Task ShouldRejectUninitializedPeriod()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _resolver.ResolveAsync(TablaMensual.Ordenes, default));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _resolver.CreatePeriodAsync(default));
    }

    [Test]
    public async Task ShouldSeeTableCreatedAfterAFailedLookup()
    {
        var period = new PeriodoMensual(2027, 1);
        await Assert.ThrowsAsync<NotFoundException>(() => _resolver.ResolveAsync(TablaMensual.Ordenes, period));

        await ExecuteAsync("CREATE TABLE [dbo].[ordenesL202701] (unico bigint)");

        Assert.That((await _resolver.ResolveAsync(TablaMensual.Ordenes, period)).Name, Is.EqualTo("ordenesL202701"));
    }

    [Test]
    public async Task ShouldCacheExistingTable()
    {
        var period = new PeriodoMensual(2027, 1);
        await ExecuteAsync("CREATE TABLE [dbo].[ordenesL202701] (unico bigint)");
        await _resolver.ResolveAsync(TablaMensual.Ordenes, period);

        await ExecuteAsync("DROP TABLE [dbo].[ordenesL202701]");

        Assert.That((await _resolver.ResolveAsync(TablaMensual.Ordenes, period)).Name, Is.EqualTo("ordenesL202701"));
    }

    [Test]
    public async Task ShouldResolveRangeAcrossYearsSkippingMissingMonths()
    {
        var tables = await _resolver.ResolveRangeAsync(
            TablaMensual.Ordenes, new PeriodoMensual(2025, 11), new PeriodoMensual(2026, 11));

        Assert.That(
            tables.Select(t => t.Name),
            Is.EqualTo(new[] { "ordenesL202512", "ordenesL202607", "ordenesL202610", "ordenesL202611" }));
    }

    [Test]
    public async Task ShouldReturnEmptyRangeWhenNoMonthExists()
    {
        var tables = await _resolver.ResolveRangeAsync(
            TablaMensual.Ordenes, new PeriodoMensual(2019, 1), new PeriodoMensual(2019, 12));

        Assert.That(tables, Is.Empty);
    }

    [Test]
    public async Task ShouldRejectInvertedRange()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _resolver.ResolveRangeAsync(
                TablaMensual.Ordenes, new PeriodoMensual(2026, 12), new PeriodoMensual(2026, 11)));
    }

    [Test]
    public async Task ShouldCreateNewPeriodCopyingPreviousStructure()
    {
        var created = await _resolver.CreatePeriodAsync(new PeriodoMensual(2027, 1));

        Assert.That(
            created.Select(t => t.Name),
            Is.EquivalentTo(new[] { "logsL202701", "ordenesL202701", "peticionesL202701", "instanciaslogL202701" }));

        foreach (var table in created)
        {
            var template = table.Name[..^6] + "202612";

            Assert.That(await StructureAsync(table.Name), Is.EqualTo(await StructureAsync(template)), table.Name);
        }

        Assert.That(
            (await _resolver.ResolveAsync(TablaMensual.Peticiones, new PeriodoMensual(2027, 1))).Name,
            Is.EqualTo("peticionesL202701"));
    }

    [Test]
    public async Task ShouldApplyCopiedDefaultsOnInsert()
    {
        await _resolver.CreatePeriodAsync(new PeriodoMensual(2027, 1));

        await ExecuteAsync("INSERT INTO [dbo].[ordenesL202701] (unico) VALUES (1)");

        Assert.That(await ScalarAsync<long>("SELECT orden FROM [dbo].[ordenesL202701]"), Is.Zero);
    }

    [Test]
    public async Task ShouldNotCopyRowsToNewPeriod()
    {
        await ExecuteAsync("INSERT INTO [dbo].[ordenesL202612] (unico) VALUES (1)");

        await _resolver.CreatePeriodAsync(new PeriodoMensual(2027, 1));

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM [dbo].[ordenesL202701]"), Is.Zero);
    }

    [Test]
    public async Task ShouldCreateOnlyMissingTables()
    {
        await ExecuteAsync("CREATE TABLE [dbo].[ordenesL202701] (unico bigint)");

        var created = await _resolver.CreatePeriodAsync(new PeriodoMensual(2027, 1));
        var again = await _resolver.CreatePeriodAsync(new PeriodoMensual(2027, 1));

        Assert.Multiple(() =>
        {
            Assert.That(
                created.Select(t => t.Name),
                Is.EquivalentTo(new[] { "logsL202701", "peticionesL202701", "instanciaslogL202701" }));
            Assert.That(again, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldCreatePeriodOnceWhenCalledConcurrently()
    {
        var period = new PeriodoMensual(2027, 1);

        var results = await Task.WhenAll(
            Enumerable.Range(0, 4).Select(_ => _resolver.CreatePeriodAsync(period)));

        Assert.That(results.Sum(r => r.Count), Is.EqualTo(4));
    }

    [Test]
    public async Task ShouldCreateNothingWhenSomeTableHasNoPreviousMonth()
    {
        // Para 202303 hay logs anteriores (202302), pero ninguna tabla de órdenes (la primera es 202312).
        await Assert.ThrowsAsync<NotFoundException>(() => _resolver.CreatePeriodAsync(new PeriodoMensual(2023, 3)));

        Assert.That(await TableNamesAsync(), Is.EquivalentTo(_originalTables));
    }

    [Test]
    public async Task ShouldListColumnsOfEachMonth()
    {
        var older = await _catalog.GetColumnsAsync("peticionesL202302");
        var newer = await _catalog.GetColumnsAsync("peticionesL202612");

        Assert.Multiple(() =>
        {
            Assert.That(older[0], Is.EqualTo("unico"));
            Assert.That(older, Does.Not.Contain("resultado51"));
            Assert.That(newer, Does.Contain("resultado100"));
        });
    }

    [Test]
    public async Task ShouldBuildSelectListOnlyWithExistingColumns()
    {
        var selectList = await _catalog.BuildSelectListAsync(
            "peticionesL202302", ["LINEA", "unico", "resultado51", "unico], (SELECT 1) AS [x"]);

        Assert.That(selectList, Is.EqualTo("[linea], [unico]"));
        await Assert.DoesNotThrowAsync(() => ExecuteAsync($"SELECT {selectList} FROM [dbo].[peticionesL202302]"));
    }

    [Test]
    public async Task ShouldThrowWhenNoRequestedColumnExists()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _catalog.BuildSelectListAsync("peticionesL202302", ["resultado51"]));
    }

    [TestCase("ordenesL202608")]
    [TestCase("ordenesL202612]; DROP TABLE [sexosL")]
    public async Task ShouldThrowForColumnsOfUnknownTable(string table)
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _catalog.GetColumnsAsync(table));
    }

    private static async Task<HashSet<string>> TableNamesAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        return (await connection.QueryAsync<string>("SELECT name FROM sys.tables")).ToHashSet();
    }

    /// <summary>Definición de cada columna (tipo, largo, nulabilidad, collation y DEFAULT) en su orden.</summary>
    private static async Task<List<string>> StructureAsync(string table)
    {
        await using var connection = new SqlConnection(ConnectionString);
        var columns = await connection.QueryAsync<string>(
            """
            SELECT CONCAT(c.name, '|', TYPE_NAME(c.user_type_id), '|', c.max_length, '|', c.is_nullable, '|',
                          c.collation_name, '|', d.definition)
            FROM sys.columns c
            LEFT JOIN sys.default_constraints d
                ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
            WHERE c.object_id = OBJECT_ID(@table)
            ORDER BY c.column_id
            """,
            new { table = "dbo." + table });

        return columns.ToList();
    }
}
