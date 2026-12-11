using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Comprueba que el esquema de referencia se aplica y que el fixture aísla las pruebas.</summary>
[TestFixture]
public class LabDatabaseFixtureTests : LabDatabaseFixture
{
    [Test]
    public async Task ShouldApplyReferenceSchemaWithoutData()
    {
        var tables = await ScalarAsync<int>("SELECT COUNT(*) FROM sys.tables");
        var rows = await ScalarAsync<long>(
            "SELECT ISNULL(SUM(p.rows), 0) FROM sys.partitions p JOIN sys.tables t ON t.object_id = p.object_id WHERE p.index_id IN (0, 1)");

        Assert.Multiple(() =>
        {
            // 67 tablas no mensuales + 22 variantes de columnas de las mensuales.
            Assert.That(tables, Is.EqualTo(89));
            Assert.That(rows, Is.Zero);
        });
    }

    [Test]
    public async Task ShouldResolveServicesAgainstEphemeralDatabase()
    {
        var result = await WithServiceAsync((DatabaseHealthCheck healthCheck) => healthCheck.CheckAsync());

        var dataSource = await WithServiceAsync(async (IDbConnectionFactory factory) =>
        {
            await using var connection = await factory.OpenAsync();
            return connection.DataSource;
        });

        Assert.Multiple(() =>
        {
            Assert.That(result.IsHealthy, Is.True);
            Assert.That(dataSource, Is.EqualTo(new SqlConnectionStringBuilder(ConnectionString).DataSource));
        });
    }

    [Test]
    public async Task ShouldSeedSyntheticRow()
    {
        await InsertAsync("sexosL", new { codigo = "X", nombre = "Sintético" });

        Assert.That(
            await ScalarAsync<string>("SELECT nombre FROM sexosL WHERE codigo = @codigo", new { codigo = "X" }),
            Is.EqualTo("Sintético"));
    }

    [Test]
    public async Task ShouldEmptyTablesOnReset()
    {
        await InsertAsync("sexosL", new { codigo = "X", nombre = "Sintético" });

        await ResetDatabaseAsync();

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM sexosL"), Is.Zero);
    }
}
