using System.Text.Json;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Application.Features.Soporte.Services;
using AliquaLab.Application.Features.Soporte.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Features.Soporte;

/// <summary>
/// Soporte sobre la base efímera. El archivo protegido es uno temporal de la prueba: nunca se toca el de la máquina.
/// Las claves de la base efímera y las inventadas aquí no deben aparecer en ningún resultado ni en la bitácora.
/// </summary>
[TestFixture]
public class SoporteServiceTests : LabDatabaseFixture
{
    private const string WrongPassword = "Clave-Incorrecta-Inventada-1";

    private string _directory = null!;
    private ProtectedSettingsStore _store = null!;
    private string _file = null!;
    private CurrentSession _session = null!;
    private ListLogger<SoporteService> _logger = null!;
    private ListLogger<ConnectionSettingsStore> _storeLogger = null!;
    private ConnectionSettingsStore _connections = null!;
    private DateOnly _today = new(2026, 12, 11);

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _directory = Path.Combine(Path.GetTempPath(), "aliqualab-soporte-" + Guid.NewGuid().ToString("N"));
        _file = Path.Combine(_directory, "connection.dat");
        _store = new ProtectedSettingsStore(_file);
        _session = new CurrentSession();
        SignIn(admin: true);
        _logger = new ListLogger<SoporteService>();
        _storeLogger = new ListLogger<ConnectionSettingsStore>();
        _connections = new ConnectionSettingsStore(
            _store,
            Options.Create(new DatabaseOptions { ConnectionString = ConnectionString }),
            startedFromProtectedFile: false,
            _storeLogger);
        await Task.CompletedTask;
    }

    [TearDown]
    public void DeleteTemporaryFiles()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Test]
    public async Task ShouldRequireAdministrator()
    {
        SignIn(admin: false);
        var service = await CreateAsync();

        Assert.Throws<ForbiddenAccessException>(() => service.GetConnection());
        await Assert.ThatAsync(() => service.DiagnoseAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => service.TestConnectionAsync(ValidDraft()), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => service.SaveConnectionAsync(ValidDraft(), true), Throws.TypeOf<ForbiddenAccessException>());
        Assert.Throws<ForbiddenAccessException>(() => service.ClearSavedConnection(true));
        Assert.That(File.Exists(_file), Is.False);
    }

    [Test]
    public async Task ShouldDiagnoseConnectionServerAndTables()
    {
        var service = await CreateAsync();

        var diagnosis = await service.DiagnoseAsync();

        Assert.Multiple(() =>
        {
            Assert.That(diagnosis.ConexionActiva, Is.True);
            Assert.That(diagnosis.Servidor!.BaseDatos, Is.EqualTo("labocenter"));
            Assert.That(diagnosis.Servidor.Version, Is.Not.Empty);
            Assert.That(diagnosis.Estacion, Is.EqualTo("01"));
            Assert.That(diagnosis.Tablas, Has.Count.EqualTo(SoporteService.RequiredTables.Count));
            Assert.That(diagnosis.Tablas.All(t => t.Existe && t.Columnas > 0), Is.True);
            // El mes de la fecha fija tiene sus cuatro tablas en el esquema de referencia.
            Assert.That(diagnosis.TablasDelMes.Select(t => t.Nombre), Is.EqualTo(new[]
            {
                "ordenesL202612", "peticionesL202612", "logsL202612", "instanciaslogL202612",
            }));
            Assert.That(diagnosis.TablasFaltantes, Is.Empty);
            Assert.That(diagnosis.Mensaje, Does.Contain("todas las tablas"));
        });
    }

    [Test]
    public async Task ShouldCountRowsFromMetadata()
    {
        await InsertAsync("sexosL", new { codigo = "X", nombre = "Ficticio" });
        var service = await CreateAsync();

        var states = await WithServiceAsync((ISoporteData data) => data.GetTableStatesAsync(["sexosL", "noExisteL"]));

        Assert.That(states[0], Is.EqualTo(new EstadoTabla("sexosL", true, states[0].Columnas, 1)));
        Assert.That(states[1], Is.EqualTo(new EstadoTabla("noExisteL", false, 0, 0)));
        Assert.That(service.GetConnection().BaseDatos, Is.EqualTo("labocenter"));
    }

    [Test]
    public async Task ShouldReportMissingMonthlyTables()
    {
        _today = new DateOnly(2026, 8, 20);
        var service = await CreateAsync();

        var diagnosis = await service.DiagnoseAsync();

        Assert.That(
            diagnosis.TablasFaltantes,
            Is.EqualTo(new[] { "ordenesL202608", "peticionesL202608", "logsL202608", "instanciaslogL202608" }));
        Assert.That(diagnosis.Mensaje, Does.Contain("faltan 4"));
    }

    [Test]
    public async Task ShouldReportAnInactiveConnectionWithoutDetails()
    {
        var unreachable = new ConnectionSettingsStore(
            _store,
            Options.Create(new DatabaseOptions
            {
                ConnectionString = "Server=127.0.0.1,1;Database=labocenter;User Id=sa;Password=" + WrongPassword
                    + ";Connect Timeout=3;TrustServerCertificate=True",
            }),
            false,
            _storeLogger);
        var service = await CreateAsync(unreachable, FailingData.Instance);

        var diagnosis = await service.DiagnoseAsync();

        Assert.Multiple(() =>
        {
            Assert.That(diagnosis.ConexionActiva, Is.False);
            Assert.That(diagnosis.Servidor, Is.Null);
            Assert.That(diagnosis.Tablas, Is.Empty);
            Assert.That(JsonSerializer.Serialize(diagnosis), Does.Not.Contain(WrongPassword));
        });
    }

    [Test]
    public async Task ShouldDescribeTheCurrentConnectionWithoutThePassword()
    {
        var sqlAuth = new ConnectionSettingsStore(
            _store,
            Options.Create(new DatabaseOptions
            {
                Server = "servidor-ficticio", Database = "labocenter", IntegratedSecurity = false,
                User = "usuario_prueba", Password = WrongPassword, Encrypt = true,
            }),
            false,
            _storeLogger);

        var current = sqlAuth.GetCurrent();

        Assert.Multiple(() =>
        {
            Assert.That(current.Servidor, Is.EqualTo("servidor-ficticio"));
            Assert.That(current.Usuario, Is.EqualTo("usuario_prueba"));
            Assert.That(current.SeguridadIntegrada, Is.False);
            Assert.That(current.Origen, Is.EqualTo(OrigenConexion.Configuracion));
            Assert.That(JsonSerializer.Serialize(current), Does.Not.Contain(WrongPassword));
            Assert.That(current.ToString(), Does.Not.Contain(WrongPassword));
        });
        await Task.CompletedTask;
    }

    [Test]
    public async Task ShouldTestAValidConnectionWithoutSavingIt()
    {
        var service = await CreateAsync();

        var result = await service.TestConnectionAsync(ValidDraft());

        Assert.Multiple(() =>
        {
            Assert.That(result.Exito, Is.True);
            Assert.That(result.EsBaseDeLaboratorio, Is.True);
            Assert.That(result.VersionServidor, Is.Not.Empty);
            Assert.That(File.Exists(_file), Is.False);
        });
    }

    [Test]
    public async Task ShouldRejectWrongCredentialsWithoutLeakingThem()
    {
        var service = await CreateAsync();

        var result = await service.TestConnectionAsync(ValidDraft() with { Clave = WrongPassword });

        Assert.Multiple(() =>
        {
            Assert.That(result.Exito, Is.False);
            Assert.That(result.Mensaje, Is.EqualTo("El servidor rechazó el usuario o la clave."));
            Assert.That(result.Mensaje, Does.Not.Contain(WrongPassword));
            Assert.That(_storeLogger.Text, Does.Not.Contain(WrongPassword));
        });
    }

    [Test]
    public async Task ShouldReportAnUnreachableServer()
    {
        var service = await CreateAsync();

        var result = await service.TestConnectionAsync(ValidDraft() with { Servidor = "127.0.0.1,1" });

        Assert.That(result.Exito, Is.False);
        Assert.That(result.Mensaje, Does.Contain("No se encuentra el servidor"));
    }

    [Test]
    public async Task ShouldFlagADatabaseThatIsNotTheLaboratory()
    {
        var service = await CreateAsync();

        var result = await service.TestConnectionAsync(ValidDraft() with { BaseDatos = "master" });

        Assert.Multiple(() =>
        {
            Assert.That(result.Exito, Is.True);
            Assert.That(result.EsBaseDeLaboratorio, Is.False);
            Assert.That(result.Mensaje, Does.Contain("parametrosgloL"));
        });
    }

    [TestCase("", "labocenter", "Indique el servidor.")]
    [TestCase("srv;Database=otra", "labocenter", "El servidor no admite")]
    [TestCase("srv", "", "Indique la base de datos.")]
    [TestCase("srv", "bd'x", "La base de datos no admite")]
    public async Task ShouldValidateTheDraft(string server, string database, string message)
    {
        var service = await CreateAsync();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => service.TestConnectionAsync(
            new ConexionPropuesta(server, database, true, string.Empty, string.Empty, true, true)));

        Assert.That(exception!.Errors.Select(e => e.Message), Has.Some.Contains(message));
    }

    [Test]
    public async Task ShouldRequireUserAndPasswordForSqlAuthentication()
    {
        var service = await CreateAsync();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => service.TestConnectionAsync(
            new ConexionPropuesta("srv", "labocenter", false, string.Empty, string.Empty, true, true)));

        Assert.That(
            exception!.Errors.Select(e => e.Message),
            Is.SupersetOf(new[] { "Indique el usuario.", "Indique la clave." }));
    }

    [Test]
    public async Task ShouldNotSaveWithoutConfirmation()
    {
        var service = await CreateAsync();

        await Assert.ThatAsync(
            () => service.SaveConnectionAsync(ValidDraft(), confirmed: false), Throws.TypeOf<ValidationException>());

        Assert.That(File.Exists(_file), Is.False);
        Assert.Throws<ValidationException>(() => service.ClearSavedConnection(confirmed: false));
    }

    [Test]
    public async Task ShouldNotSaveAConnectionThatDoesNotRespond()
    {
        var service = await CreateAsync();

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.SaveConnectionAsync(ValidDraft() with { Clave = WrongPassword }, confirmed: true));

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Errors[0].Message, Does.Contain("rechazó"));
            Assert.That(File.Exists(_file), Is.False);
        });
    }

    [Test]
    public async Task ShouldNotSaveADatabaseThatIsNotTheLaboratory()
    {
        var service = await CreateAsync();

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.SaveConnectionAsync(ValidDraft() with { BaseDatos = "master" }, confirmed: true));

        Assert.That(exception!.Errors[0].Message, Does.Contain("base de datos del laboratorio"));
        Assert.That(File.Exists(_file), Is.False);
    }

    [Test]
    public async Task ShouldSaveTheConnectionEncryptedAndAskForARestart()
    {
        var service = await CreateAsync();
        var draft = ValidDraft();

        var result = await service.SaveConnectionAsync(draft, confirmed: true);

        var saved = _store.ReadConnectionString();
        var raw = await File.ReadAllBytesAsync(_file);
        var current = service.GetConnection();

        Assert.Multiple(() =>
        {
            Assert.That(result.RequiereReinicio, Is.True);
            Assert.That(saved, Does.Contain("labocenter"));
            Assert.That(new SqlConnectionStringBuilder(saved).Password, Is.EqualTo(draft.Clave));
            Assert.That(System.Text.Encoding.UTF8.GetString(raw), Does.Not.Contain(draft.Clave));
            Assert.That(current.HayArchivoProtegido, Is.True);
            // Es la misma conexión que ya usa esta ejecución, así que no hay nada pendiente.
            Assert.That(current.CambioPendiente, Is.False);
            Assert.That(_logger.Text, Does.Contain("Conexión a la base de datos cambiada"));
            Assert.That(_logger.Text, Does.Not.Contain(draft.Clave));
            Assert.That(_storeLogger.Text, Does.Not.Contain(draft.Clave));
        });
    }

    [Test]
    public async Task ShouldMarkAPendingChangeWhenTheSavedConnectionDiffers()
    {
        var service = await CreateAsync();

        await service.SaveConnectionAsync(ValidDraft() with { Cifrar = false }, true);

        Assert.That(service.GetConnection().CambioPendiente, Is.True);
    }

    [Test]
    public async Task ShouldClearTheSavedConnection()
    {
        var service = await CreateAsync();
        await service.SaveConnectionAsync(ValidDraft(), confirmed: true);

        var result = service.ClearSavedConnection(confirmed: true);

        Assert.Multiple(() =>
        {
            Assert.That(result.RequiereReinicio, Is.True);
            Assert.That(File.Exists(_file), Is.False);
            Assert.That(service.GetConnection().HayArchivoProtegido, Is.False);
            Assert.That(_logger.Text, Does.Contain("Conexión guardada eliminada"));
        });
    }

    [Test]
    public async Task ShouldKeepTheStartupConnectionAsPendingWhenTheProtectedFileIsRemoved()
    {
        _store.SaveConnectionString(ConnectionString);
        var fromFile = new ConnectionSettingsStore(
            _store, Options.Create(new DatabaseOptions { ConnectionString = ConnectionString }), true, _storeLogger);
        Assert.That(fromFile.GetCurrent().Origen, Is.EqualTo(OrigenConexion.ArchivoProtegido));
        Assert.That(fromFile.GetCurrent().CambioPendiente, Is.False);

        fromFile.ClearSaved();

        Assert.That(fromFile.GetCurrent().CambioPendiente, Is.True);
        await Task.CompletedTask;
    }

    private static ConexionPropuesta ValidDraft()
    {
        var builder = new SqlConnectionStringBuilder(ConnectionString);

        return new ConexionPropuesta(
            builder.DataSource, builder.InitialCatalog, builder.IntegratedSecurity, builder.UserID, builder.Password,
            true, true);
    }

    private void SignIn(bool admin)
    {
        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", NivelAdministrador = admin ? 1 : 0 };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private async Task<SoporteService> CreateAsync(
        ConnectionSettingsStore? connections = null, ISoporteData? data = null)
    {
        data ??= await WithServiceAsync((ISoporteData d) => Task.FromResult(d));
        var monthly = await WithServiceAsync((IMonthlyTableResolver r) => Task.FromResult(r));

        return new SoporteService(
            connections ?? _connections,
            data,
            monthly,
            _session,
            new AuthorizationService(_session),
            new ClinicalCalendar(),
            new FixedTimeProvider(() => _today),
            new ConexionPropuestaValidator(),
            _logger);
    }

    private sealed class FixedTimeProvider(Func<DateOnly> today) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            new(today().ToDateTime(new TimeOnly(15, 0), DateTimeKind.Utc));
    }

    private sealed class FailingData : ISoporteData
    {
        public static FailingData Instance { get; } = new();

        public Task<InformacionServidor> GetServerInfoAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("sin conexión");

        public Task<IReadOnlyList<EstadoTabla>> GetTableStatesAsync(
            IReadOnlyList<string> tables, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("sin conexión");
    }

    private sealed class ListLogger<T> : ILogger<T>
    {
        private readonly List<string> _lines = [];

        public string Text => string.Join(Environment.NewLine, _lines);

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            _lines.Add(formatter(state, exception) + exception);
        }
    }
}
