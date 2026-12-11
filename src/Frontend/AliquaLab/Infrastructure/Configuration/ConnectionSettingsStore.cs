using System.Diagnostics;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Configuration;

/// <summary>
/// Conexión de la instalación para la pantalla de soporte. Lee la cadena activa sin exponer la clave, prueba una
/// conexión propuesta y guarda la nueva en el archivo cifrado con DPAPI (<see cref="IProtectedSettingsStore"/>).
/// </summary>
/// <remarks>
/// Nada de lo que sale de esta clase contiene la clave: ni los mensajes de la prueba (se traducen por número de
/// error) ni el registro. El cambio se aplica al reiniciar, porque la cadena se lee al iniciar el host.
/// </remarks>
public sealed class ConnectionSettingsStore : IConnectionSettingsStore
{
    private const int LoginFailed = 18456;
    private const int CannotOpenDatabase = 4060;
    private const int ProbeTimeoutSeconds = 8;

    private readonly IProtectedSettingsStore _store;
    private readonly SqlConnectionStringBuilder _active;
    private readonly bool _startedFromProtectedFile;
    private readonly ILogger<ConnectionSettingsStore> _logger;

    /// <param name="store">Archivo protegido.</param>
    /// <param name="options">Opciones ya resueltas al iniciar (la cadena activa de esta ejecución).</param>
    /// <param name="startedFromProtectedFile">La cadena activa salió del archivo protegido al iniciar.</param>
    /// <param name="logger">Bitácora.</param>
    public ConnectionSettingsStore(
        IProtectedSettingsStore store,
        IOptions<DatabaseOptions> options,
        bool startedFromProtectedFile,
        ILogger<ConnectionSettingsStore> logger)
    {
        _store = store;
        _startedFromProtectedFile = startedFromProtectedFile;
        _logger = logger;
        _active = new SqlConnectionStringBuilder(SqlConnectionFactory.BuildConnectionString(options.Value));
    }

    public ConexionActual GetCurrent()
    {
        var saved = _store.ReadConnectionString();
        var pending = saved is null
            ? _startedFromProtectedFile
            : !SameConnection(saved, _active);

        return new ConexionActual(
            _active.DataSource,
            _active.InitialCatalog,
            _active.IntegratedSecurity,
            _active.IntegratedSecurity ? string.Empty : _active.UserID,
            _active.Encrypt != SqlConnectionEncryptOption.Optional,
            _active.TrustServerCertificate,
            _startedFromProtectedFile ? OrigenConexion.ArchivoProtegido : OrigenConexion.Configuracion,
            saved is not null,
            pending);
    }

    public async Task<ResultadoPruebaConexion> ProbeAsync(
        ConexionPropuesta connection, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);

        var builder = Build(connection);
        builder.ConnectTimeout = ProbeTimeoutSeconds;
        builder.Pooling = false;

        var clock = Stopwatch.StartNew();

        try
        {
            await using var sql = new SqlConnection(builder.ConnectionString);
            await sql.OpenAsync(cancellationToken);

            await using var command = sql.CreateCommand();
            command.CommandText =
                """
                SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(50)),
                       (SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name = N'parametrosgloL')
                """;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);

            var version = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
            var isLab = reader.GetInt32(1) > 0;
            clock.Stop();

            return new ResultadoPruebaConexion(
                true,
                isLab
                    ? "Conexión correcta: es la base de datos del laboratorio."
                    : "Conexión correcta, pero la base no contiene las tablas del laboratorio (falta parametrosgloL).",
                version,
                isLab,
                clock.Elapsed);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            clock.Stop();
            var number = (ex as SqlException)?.Number ?? 0;
            // Solo el número de error: así la bitácora nunca recibe datos de la cadena.
            _logger.LogWarning("Falló la prueba de conexión ({ErrorType}, error {Number})", ex.GetType().Name, number);

            return new ResultadoPruebaConexion(false, DescribeFailure(number), string.Empty, false, clock.Elapsed);
        }
    }

    public void Save(ConexionPropuesta connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        _store.SaveConnectionString(Build(connection).ConnectionString);
    }

    public void ClearSaved() => _store.Clear();

    private static SqlConnectionStringBuilder Build(ConexionPropuesta connection)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = connection.Servidor.Trim(),
            InitialCatalog = connection.BaseDatos.Trim(),
            Encrypt = connection.Cifrar ? SqlConnectionEncryptOption.Mandatory : SqlConnectionEncryptOption.Optional,
            TrustServerCertificate = connection.ConfiarCertificado,
            ApplicationName = "AliquaLab",
        };

        if (connection.SeguridadIntegrada)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = connection.Usuario.Trim();
            builder.Password = connection.Clave;
        }

        return builder;
    }

    private static bool SameConnection(string saved, SqlConnectionStringBuilder active)
    {
        try
        {
            var other = new SqlConnectionStringBuilder(saved);

            return string.Equals(other.DataSource, active.DataSource, StringComparison.OrdinalIgnoreCase)
                && string.Equals(other.InitialCatalog, active.InitialCatalog, StringComparison.OrdinalIgnoreCase)
                && other.IntegratedSecurity == active.IntegratedSecurity
                && string.Equals(other.UserID, active.UserID, StringComparison.OrdinalIgnoreCase)
                && other.Password == active.Password
                && other.Encrypt == active.Encrypt
                && other.TrustServerCertificate == active.TrustServerCertificate;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static string DescribeFailure(int number) => number switch
    {
        LoginFailed => "El servidor rechazó el usuario o la clave.",
        CannotOpenDatabase => "La base de datos no existe o el usuario no tiene acceso a ella.",
        _ => "No se encuentra el servidor en la ubicación indicada o no responde.",
    };
}
