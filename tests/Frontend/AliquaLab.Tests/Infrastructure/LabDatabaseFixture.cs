using AliquaLab.Application;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Respawn;
using Testcontainers.MsSql;

namespace AliquaLab.Tests.Infrastructure
{
    /// <summary>
    /// Base de las pruebas que necesitan base de datos: un SQL Server efímero (Testcontainers) con el esquema de
    /// referencia de labocenter, vaciado antes de cada prueba. Solo se usan datos sintéticos y la conexión siempre
    /// apunta al contenedor de la prueba, nunca a la configuración de la máquina.
    /// </summary>
    public abstract class LabDatabaseFixture
    {
        [SetUp]
        public Task ResetDatabaseAsync()
        {
            return LabDatabase.ResetAsync();
        }

        /// <summary>Cadena de conexión a la base efímera.</summary>
        protected static string ConnectionString => LabDatabase.ConnectionString;

        /// <summary>Ejecuta <paramref name="action"/> con un servicio resuelto en un scope nuevo.</summary>
        protected static async Task<TResult> WithServiceAsync<TService, TResult>(Func<TService, Task<TResult>> action)
            where TService : notnull
        {
            await using var scope = LabDatabase.Services.CreateAsyncScope();
            return await action(scope.ServiceProvider.GetRequiredService<TService>());
        }

        /// <summary>Igual que la otra sobrecarga, para acciones sin resultado.</summary>
        protected static async Task WithServiceAsync<TService>(Func<TService, Task> action)
            where TService : notnull
        {
            await using var scope = LabDatabase.Services.CreateAsyncScope();
            await action(scope.ServiceProvider.GetRequiredService<TService>());
        }

        /// <summary>
        /// Inserta una fila sintética: cada propiedad de <paramref name="row"/> es una columna. Los valores van
        /// parametrizados; los nombres de tabla y columna salen del código de la prueba y se escapan.
        /// </summary>
        protected static async Task InsertAsync(string table, object row)
        {
            var properties = row.GetType().GetProperties();
            var columns = string.Join(", ", properties.Select(p => Quote(p.Name)));
            var parameters = string.Join(", ", properties.Select(p => "@" + p.Name));

            await ExecuteAsync($"INSERT INTO [dbo].{Quote(table)} ({columns}) VALUES ({parameters})", row);
        }

        protected static async Task<int> ExecuteAsync(string sql, object? parameters = null)
        {
            await using var connection = new SqlConnection(LabDatabase.ConnectionString);
            return await connection.ExecuteAsync(sql, parameters);
        }

        protected static async Task<T?> ScalarAsync<T>(string sql, object? parameters = null)
        {
            await using var connection = new SqlConnection(LabDatabase.ConnectionString);
            return await connection.ExecuteScalarAsync<T>(sql, parameters);
        }

        private static string Quote(string identifier)
        {
            return "[" + identifier.Replace("]", "]]", StringComparison.Ordinal) + "]";
        }
    }

    /// <summary>Contenedor compartido por toda la corrida; se levanta solo si alguna prueba lo necesita.</summary>
    internal static class LabDatabase
    {
        private const string Image = "mcr.microsoft.com/mssql/server:2022-latest";
        private const string DatabaseName = "labocenter";

        private static readonly SemaphoreSlim Gate = new(1, 1);

        private static MsSqlContainer? _container;
        private static Respawner? _respawner;
        private static ServiceProvider? _services;
        private static string? _connectionString;

        public static string ConnectionString =>
            _connectionString ?? throw new InvalidOperationException("La base de pruebas no está iniciada.");

        public static IServiceProvider Services =>
            _services ?? throw new InvalidOperationException("La base de pruebas no está iniciada.");

        public static async Task ResetAsync()
        {
            await EnsureStartedAsync();

            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await _respawner!.ResetAsync(connection);
        }

        public static async Task DisposeAsync()
        {
            if (_services is not null)
            {
                await _services.DisposeAsync();
                _services = null;
            }

            if (_container is not null)
            {
                await _container.DisposeAsync();
                _container = null;
            }

            _respawner = null;
            _connectionString = null;
        }

        private static async Task EnsureStartedAsync()
        {
            await Gate.WaitAsync();
            try
            {
                if (_respawner is not null)
                {
                    return;
                }

                _container = new MsSqlBuilder(Image).Build();
                await _container.StartAsync();

                var master = _container.GetConnectionString();
                await using (var connection = new SqlConnection(master))
                {
                    // Misma collation y nivel de compatibilidad que la base real.
                    await connection.ExecuteAsync($"CREATE DATABASE [{DatabaseName}] COLLATE Modern_Spanish_CI_AS");
                    await connection.ExecuteAsync($"ALTER DATABASE [{DatabaseName}] SET COMPATIBILITY_LEVEL = 120");
                }

                _connectionString = new SqlConnectionStringBuilder(master) { InitialCatalog = DatabaseName }.ConnectionString;

                var schema = await File.ReadAllTextAsync(
                    Path.Combine(AppContext.BaseDirectory, "Schema", "labocenter.schema.sql"));

                await using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    await connection.ExecuteAsync(schema, commandTimeout: 120);
                    _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions { DbAdapter = DbAdapter.SqlServer });
                }

                _services = BuildServices(_connectionString);
            }
            finally
            {
                Gate.Release();
            }
        }

        private static ServiceProvider BuildServices(string connectionString)
        {
            // Builder vacío: no lee appsettings, variables de entorno ni user secrets.
            var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
            builder.Services.AddLogging();
            builder.AddApplication();
            builder.AddInfrastructure();

            // AddInfrastructure puede tomar la cadena del archivo protegido de la máquina; este PostConfigure
            // corre después y garantiza que las pruebas solo usen el contenedor efímero.
            builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);

            return builder.Services.BuildServiceProvider(validateScopes: true);
        }
    }
}

namespace AliquaLab.Tests
{
    /// <summary>Libera el contenedor al terminar todas las pruebas del ensamblado.</summary>
    [SetUpFixture]
    public sealed class LabDatabaseTeardown
    {
        [OneTimeTearDown]
        public Task DisposeDatabaseAsync()
        {
            return Infrastructure.LabDatabase.DisposeAsync();
        }
    }
}
