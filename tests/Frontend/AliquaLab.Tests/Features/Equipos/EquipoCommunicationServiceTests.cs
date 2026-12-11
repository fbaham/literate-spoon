using System.Net;
using AliquaLab.Application;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Devices;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Equipos;

/// <summary>Recepción con un canal falso y carga contra la base efímera. Datos sintéticos.</summary>
[TestFixture]
public class EquipoCommunicationServiceTests : LabDatabaseFixture
{
    private const string Code = "1|N|HEMO           |";

    private static readonly DateOnly Day = new(2026, 12, 11);

    private readonly List<ServiceProvider> _providers = [];
    private FakeChannel _channel = null!;
    private string _queue = null!;

    [SetUp]
    public async Task SeedAsync()
    {
        _channel = new FakeChannel();
        _queue = Directory.CreateTempSubdirectory("aliqualab-cola-").FullName;
        await EquipoCommunicationSeed.InsertAsync(InsertAsync);
    }

    [TearDown]
    public async Task CleanUpAsync()
    {
        foreach (var provider in _providers)
        {
            await provider.DisposeAsync();
        }

        _providers.Clear();
        _channel.Dispose();
        Directory.Delete(_queue, recursive: true);
    }

    [Test]
    public async Task ShouldNotOpenAnythingUntilTheUserStartsAndThenSaveWhatArrives()
    {
        var service = Build();
        Assert.That(_channel.Opened, Is.Zero);

        await service.StartAsync(2);
        var data = new string('a', 250) + new string('b', 30);
        _channel.Receive(data);
        await service.FlushAsync();

        var log = await service.GetLogAsync(2, Day);
        Assert.That(string.Concat(log.Select(e => e.Registro)), Is.EqualTo(data));
        Assert.That(log, Has.Count.EqualTo(2));
        Assert.That(log.Select(e => e.Agente), Is.All.EqualTo("ALQ"));
        Assert.That(service.PendingCount, Is.Zero);
        Assert.That(service.GetState(2).Activa, Is.True);

        await service.StopAsync(2);
        Assert.That(_channel.IsOpen, Is.False);
    }

    [Test]
    public async Task ShouldKeepDataQueuedWhileTheDatabaseFailsAndSaveItAfterARestart()
    {
        var broken = Build("Server=127.0.0.1,1;Database=x;User Id=x;Password=x;Connect Timeout=1;Encrypt=False", true);
        await broken.StartAsync(2);
        _channel.Receive("trama sintética 1");
        _channel.Receive("trama sintética 2");
        await broken.FlushAsync();

        Assert.That(broken.PendingCount, Is.EqualTo(2));
        Assert.That(broken.QueueError, Is.Not.Empty);
        // En disco no queda legible.
        Assert.That(
            Directory.GetFiles(_queue).Select(File.ReadAllText), Has.None.Contains("trama"));
        await _providers[0].DisposeAsync();

        _channel = new FakeChannel();
        var restarted = Build();
        await restarted.FlushAsync();

        Assert.That(restarted.PendingCount, Is.Zero);
        Assert.That(
            (await restarted.GetLogAsync(2, Day)).Select(e => e.Registro),
            Is.EqualTo(new[] { "trama sintética 1", "trama sintética 2" }));
    }

    [Test]
    public async Task ShouldNotDuplicateAFrameThatIsSavedTwice()
    {
        Build();
        var data = _providers[0].GetRequiredService<IEquipoCommunicationData>();
        var frame = new TramaPendiente
        {
            Id = Guid.NewGuid(), Instancia = 2, Recibida = Day.ToDateTime(new TimeOnly(10, 0)), Secuencia = 5,
            Datos = new string('x', 300),
        };

        await data.AppendLogAsync(frame);
        await data.AppendLogAsync(frame);

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciaslogL202612"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldLoadAResultOnceEvenIfTheFrameIsRepeated()
    {
        var service = Build();
        await InsertRequestAsync(1, "Ingresado", Code + "|ref|");
        var request = Request(Frame("5.2"), Frame("5.2"));

        var preview = await service.PreviewAsync(request);
        Assert.That(await ResultAsync(), Is.EqualTo(Code + "|ref|"), "analizar no escribe");
        Assert.That(preview.Resultados.Single().Situacion, Is.EqualTo(SituacionResultado.Listo));

        var first = await service.LoadAsync(request);
        var second = await service.LoadAsync(request);

        Assert.That(first.Resultados.Single().Situacion, Is.EqualTo(SituacionResultado.Cargado));
        Assert.That(second.Resultados.Single().Situacion, Is.EqualTo(SituacionResultado.SinCambios));
        Assert.That(await ResultAsync(), Is.EqualTo(Code + "5.2|ref|"));
        Assert.That(await ScalarAsync<string>("SELECT estado FROM peticionesL202612"), Is.EqualTo("Recibido"));
        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(COUNT(*), '|', MAX(detalle), '|', MAX(usuario)) FROM logsL202612"),
            Is.EqualTo("1|Hem= 5.2; |U01"));
    }

    [TestCase("Validado")]
    [TestCase("Revisado")]
    [TestCase("Rechazado")]
    [TestCase("Desconocido")]
    public async Task ShouldNeverOverwriteAClosedRequest(string state)
    {
        var service = Build();
        await InsertRequestAsync(1, state, Code + "9.9|ref|");

        var report = await service.LoadAsync(Request(Frame("5.2")));

        Assert.That(report.Resultados.Single().Situacion, Is.EqualTo(SituacionResultado.NoCargado));
        Assert.That(await ResultAsync(), Is.EqualTo(Code + "9.9|ref|"));
    }

    [TestCase("fvalidacion = '202612110900'")]
    [TestCase("impreso = 1")]
    [TestCase("transmitido = 1")]
    public async Task ShouldNotOverwriteAResultAlreadyValidatedOrDelivered(string mark)
    {
        var service = Build();
        await InsertRequestAsync(1, "Recibido", Code + "9.9|ref|");
        await ExecuteAsync("UPDATE peticionesL202612 SET " + mark);

        await service.LoadAsync(Request(Frame("5.2")));

        Assert.That(await ResultAsync(), Is.EqualTo(Code + "9.9|ref|"));
    }

    [Test]
    public async Task ShouldNotWriteIfTheRequestWasValidatedAfterItWasRead()
    {
        Build();
        await InsertRequestAsync(1, "Validado", Code + "|ref|");
        var data = _providers[0].GetRequiredService<IEquipoCommunicationData>();

        var applied = await data.ApplyResultAsync(
            new CambioResultado("202612", 7, 1, 1, Code + "|ref|", Code + "5.2|ref|"),
            new AuditoriaCarga("202612111000", "x", "U01", "01"));

        Assert.That(applied, Is.False);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612"), Is.Zero);
    }

    [Test]
    public async Task ShouldNotLoadWhenTheOrderNumberIsAmbiguousOrUnknown()
    {
        var service = Build();
        await InsertRequestAsync(1, "Ingresado", Code + "|ref|");
        await InsertAsync("ordenesL", new { unico = 8, ganual = 123, aa = 2026, mm = 12, dd = 11, tabla = "202612" });

        var ambiguous = await service.LoadAsync(Request(Frame("5.2")));
        await ExecuteAsync("DELETE FROM ordenesL");
        var unknown = await service.LoadAsync(Request(Frame("5.2")));

        Assert.That(ambiguous.Resultados.Single().Motivo, Does.Contain("más de una"));
        Assert.That(unknown.Resultados.Single().Motivo, Does.Contain("No hay una orden"));
        Assert.That(await ResultAsync(), Is.EqualTo(Code + "|ref|"));
    }

    [Test]
    public async Task ShouldNotLoadWhenTheExamIsTwiceInTheOrderOrTheSelectionDisagrees()
    {
        var service = Build();
        await InsertRequestAsync(1, "Ingresado", Code + "|ref|");

        var disagree = await service.LoadAsync(Request(Frame("5.2"), Frame("6.0")));
        await InsertRequestAsync(2, "Ingresado", Code + "|ref|");
        var twice = await service.LoadAsync(Request(Frame("5.2")));

        Assert.That(disagree.Resultados.Select(r => r.Situacion), Is.All.EqualTo(SituacionResultado.NoCargado));
        Assert.That(twice.Resultados.Single().Motivo, Does.Contain("más de una vez"));
        Assert.That(
            await ScalarAsync<int>("SELECT COUNT(*) FROM peticionesL202612 WHERE estado = 'Ingresado'"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldRequireAnAdministrator()
    {
        var service = Build(administrator: false);

        await Assert.ThatAsync(() => service.StartAsync(2), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => service.LoadAsync(Request(Frame("5.2"))), Throws.TypeOf<ForbiddenAccessException>());
        Assert.That(_channel.Opened, Is.Zero);
    }

    private static string Frame(string value) =>
        EquipoCommunicationParserTests.Bf("000123", $"OBX|1|NM|1^V_WBC||{value}|u\r") + "\u0004";

    private static SolicitudCarga Request(params string[] frames) => new()
    {
        Instancia = 2,
        Fecha = Day,
        Entradas = frames.Select((f, i) => new EntradaRegistro("20261211100000", i, "", f)).ToList(),
    };

    private static Task InsertRequestAsync(int line, string state, string result) => InsertAsync(
        "peticionesL202612", new { unico = 7, linea = line, examen = "HEMO", estado = state, lineas = 1, resultado1 = result });

    private static Task<string?> ResultAsync() =>
        ScalarAsync<string>("SELECT TOP (1) resultado1 FROM peticionesL202612 ORDER BY linea");

    private IEquipoCommunicationService Build(string? connectionString = null, bool administrator = true)
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        var connection = connectionString ?? ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connection);
        builder.Services.AddSingleton<TimeProvider>(new FixedTime());
        builder.Services.AddSingleton<IEquipoChannelProvider>(new FakeProvider(_channel));
        builder.Services.AddSingleton<IEquipoInbox>(new FileEquipoInbox(_queue, NullLogger<FileEquipoInbox>.Instance));

        // Sin base no se puede leer la definición del equipo.
        if (connectionString is not null)
        {
            builder.Services.AddSingleton<IEquipoConfigData>(new OfflineConfig());
        }

        var provider = builder.Services.BuildServiceProvider(validateScopes: true);
        _providers.Add(provider);
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", NivelAdministrador = administrator ? 2 : 0 };
        provider.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        return provider.GetRequiredService<IEquipoCommunicationService>();
    }

    private sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 11, 15, 0, 0, TimeSpan.Zero);
    }

    private sealed class OfflineConfig : IEquipoConfigData
    {
        public Task<InstanciaEquipo?> FindInstanceAsync(int instance, CancellationToken cancellationToken = default) =>
            Task.FromResult<InstanciaEquipo?>(new InstanciaEquipo { Instancia = instance });

        public Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task SaveInstanceAsync(InstanciaEquipo value, int? original, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<bool> DeleteInstanceAsync(int instance, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<ExamenComunicable>> GetExamsAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<Analizador>> GetAnalyzersAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task SaveAnalyzerAsync(Analizador value, string? originalName, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<bool> DeleteAnalyzerAsync(string name, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<Equivalencia>> GetEquivalencesAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<int> SaveEquivalenceAsync(Equivalencia value, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<bool> DeleteEquivalenceAsync(string code, int line, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}

/// <summary>Equipo, mapeo, examen y orden sintéticos.</summary>
internal static class EquipoCommunicationSeed
{
    public static async Task InsertAsync(Func<string, object, Task> insert)
    {
        await insert("analizadoresL", new { nombre = "Analizador Ficticio", sigla = "BF-68" });
        await insert("examenesdefL", new
        {
            codigo = "HEMO", sigla = "Hem", compacto = "Hemograma", comunicable = 1, tipo = "N", estadistica = "",
            restringidosel = 0, restringidores = 0, restringidoimp = 0, restringidoest = 0, restringidoweb = 0,
            rango = "", integral = 0, seleccion = "",
        });
        await insert("instanciasdefL", new
        {
            instancia = 2, estacion = "00", analizador = "Analizador Ficticio", numero = 1, digitos = 6, registro = 0,
            carga = 1, protocolo = 4, puerto = 5100, parametros = "", ubicacion = "", posicion = "1;6",
            control1 = "", control2 = "", control3 = "", adicional = "", perfil = "",
        });
        await insert("instanciasdetL", new
        {
            instancia = 2, estacion = "00", linea = 1, idtec = "WBC", codigo = "1|N|HEMO           |", examen = "HEMO",
            formato = "", habilitado = 1,
        });
        await insert("parametrosgloL", new
        {
            orden = "ganual", laboratorio = "", critico = 0, id = "", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0,
        });
        await insert("ordenesL", new { unico = 7, ganual = 123, aa = 2026, mm = 12, dd = 11, tabla = "202612" });
    }
}

internal sealed class FakeProvider(FakeChannel channel) : IEquipoChannelProvider
{
    public IDeviceChannel Create(ConexionEquipo connection) => channel;
}

internal sealed class FakeChannel : IDeviceChannel
{
    public event EventHandler<DeviceConnectionEventArgs>? Connected;

    public event EventHandler<DeviceDataEventArgs>? DataReceived;

    public event EventHandler<DeviceConnectionEventArgs>? Disconnected;

    public int Opened { get; private set; }

    public bool IsOpen { get; private set; }

    public void Receive(string data) =>
        DataReceived?.Invoke(this, new DeviceDataEventArgs(new IPEndPoint(IPAddress.Loopback, 1), data));

    public Task OpenAsync(CancellationToken cancellationToken = default)
    {
        Opened++;
        IsOpen = true;
        Connected?.Invoke(this, new DeviceConnectionEventArgs(new IPEndPoint(IPAddress.Loopback, 1)));
        return Task.CompletedTask;
    }

    public Task SendAsync(string data, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("La recepción no debe enviar nada.");

    public Task CloseAsync()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Disconnected?.Invoke(this, new DeviceConnectionEventArgs(new IPEndPoint(IPAddress.Loopback, 1)));
        }

        return Task.CompletedTask;
    }

    public void Dispose() => IsOpen = false;

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
