using AliquaLab.Application;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Tests.Features.Recepcion;

/// <summary>Todos los pacientes, órdenes y exámenes son inventados. El FTP es falso.</summary>
[TestFixture]
public class RecepcionServiceTests : LabDatabaseFixture
{
    private static readonly DateOnly Date = new(2026, 12, 15);
    private static readonly PeriodoMensual Period = new(2026, 12);
    private static readonly RecepcionFiltro Day = new(Date);

    private ServiceProvider _services = null!;
    private IRecepcionService _service = null!;
    private IOrdenData _orders = null!;
    private FakeFileTransfer _files = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        // 15:30 UTC del 15 de diciembre: 12:30 en Santiago.
        builder.Services.AddSingleton<TimeProvider>(
            new FixedClock(new DateTimeOffset(2026, 12, 15, 15, 30, 0, TimeSpan.Zero)));
        _files = new FakeFileTransfer();
        builder.Services.AddSingleton<IFileTransfer>(_files);
        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        SignIn(0, Permission.TomaRecepcionMuestras);
        _service = _services.GetRequiredService<IRecepcionService>();
        _orders = _services.GetRequiredService<IOrdenData>();

        await ConfigureAsync();
        await InsertAsync("pacientesL", new
        {
            id = "500", nombre = "Paciente Ficticio", cedula = "11.111.111-1", pasaporte = "", fingreso = "", propio = "",
        });
        await InsertAsync("elementosdetL", new
        {
            numero = 4, codigo = "SA", nombre = "Suero", compacto = "Rojo", grupo = "8",
        });
        await InsertAsync("elementosdetL", new
        {
            numero = 4, codigo = "OR", nombre = "Orina", compacto = "", grupo = "8",
        });
        await InsertExamAsync("EX1", "SA");
        await InsertExamAsync("EX2", "SA");
        await InsertExamAsync("EX3", "OR");
        await InsertExamAsync("SINREC", "OR", receivable: false);
        await InsertExamAsync("COMENT", "", receivable: false, type: "R");
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldListTheTubesOfTheDayWithoutWritingAnything()
    {
        var order = await CreateAsync(
            new Peticion { Examen = "EX1" },
            new Peticion { Examen = "EX2" },
            new Peticion { Examen = "EX3", Estado = "Validado" },
            new Peticion { Examen = "SINREC" });

        var list = await _service.ListAsync(Day);
        var other = await _service.ListAsync(new RecepcionFiltro(Date.AddDays(-1)));
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(
                list.Pendientes,
                Is.EqualTo(new[] { new TuboDto(order.Unico, 1, "SA000001", "Suero [Rojo]", "") }));
            Assert.That(list.Procesados, Is.Empty);
            Assert.That(other.Pendientes, Is.Empty);
            Assert.That(stored!.Peticiones.Select(p => p.Etiquetas), Is.All.Empty);
        });
    }

    [Test]
    public async Task ShouldFilterByCenterAndByGroupOfCenters()
    {
        await InsertCenterAsync("02");
        await InsertCenterAsync("03");
        await InsertAsync("agrupacionesL", new { codigo = "G1", nombre = "Norte", contenido = "02   03   ", numero = 1 });
        var first = await CreateAsync(new Peticion { Examen = "EX1" });
        var second = await CreateAsync("02", new Peticion { Examen = "EX1" });

        var center = await _service.ListAsync(new RecepcionFiltro(Date, AlcanceRecepcion.Centro, "01"));
        var group = await _service.ListAsync(new RecepcionFiltro(Date, AlcanceRecepcion.Agrupacion, "G1"));

        Assert.Multiple(() =>
        {
            Assert.That(center.Pendientes.Select(t => t.Unico), Is.EqualTo(new[] { first.Unico }));
            Assert.That(group.Pendientes.Select(t => t.Unico), Is.EqualTo(new[] { second.Unico }));
        });
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.ListAsync(new RecepcionFiltro(Date, AlcanceRecepcion.Centro)));
    }

    [Test]
    public async Task ShouldRegisterTheReceptionOnceEvenIfRepeated()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1" }, new Peticion { Examen = "EX2" });
        var input = new RecepcionInput([new TuboRecibido(order.Unico, "SA000001", "Recepcionado")]);

        var first = await _service.ReceiveAsync(input);
        var second = await _service.ReceiveAsync(input);
        var stored = await _orders.GetAsync(Period, order.Unico);
        var list = await _service.ListAsync(Day);
        var logs = await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612 WHERE accion = N'Recepción de Muestra'");
        var detail = await ScalarAsync<string>("SELECT TOP (1) detalle FROM logsL202612");

        Assert.Multiple(() =>
        {
            Assert.That((first.Grabados, first.SinCambios), Is.EqualTo((1, 0)));
            Assert.That((second.Grabados, second.SinCambios), Is.EqualTo((0, 1)));
            Assert.That(logs, Is.EqualTo(2), "uno por examen del tubo");
            Assert.That(detail, Is.EqualTo("SA000001   Recepcionado"));
            Assert.That(stored!.Peticiones.Select(p => p.Estado), Is.All.EqualTo("Recepcionado"));
            Assert.That(stored.Peticiones.Select(p => p.Condicion), Is.All.EqualTo("Recepcionado"));
            Assert.That(stored.Peticiones.Select(p => p.Etiquetas.Trim()), Is.All.EqualTo("SA000001"));
            Assert.That(stored.FechasHoras, Is.EqualTo("0800            202612151230"));
            Assert.That(list.Pendientes, Is.Empty);
            Assert.That(list.Procesados.Single().Condicion, Is.EqualTo("Recepcionado"));
        });
    }

    [Test]
    public async Task ShouldAddOneCommentForARejectedSample()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1" }, new Peticion { Examen = "EX2" });
        var input = new RecepcionInput([new TuboRecibido(order.Unico, "SA000001", "Hemolizada")]);

        await _service.ReceiveAsync(input);
        await _service.ReceiveAsync(input);
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(stored!.Peticiones.Take(2).Select(p => p.Estado), Is.All.EqualTo("Rechazado"));
            Assert.That(stored.Peticiones, Has.Count.EqualTo(3));
            Assert.That(stored.Peticiones[2].Examen, Is.EqualTo("COMENT"));
            Assert.That(stored.Peticiones[2].Estado, Is.EqualTo("Digitado"));
            Assert.That(stored.Peticiones[2].Resultados[0].Texto, Is.EqualTo("1|P|COMENT         |Hemolizada|||||| |"));
        });
    }

    [Test]
    public async Task ShouldNotAddTheCommentWhenNotRequested()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1" });

        await _service.ReceiveAsync(
            new RecepcionInput([new TuboRecibido(order.Unico, "SA000001", "Hemolizada")], AgregarComentario: false));
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.That(stored!.Peticiones, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldLeaveAnExamWithSeveralTubesAsIntermediate()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1", Etiquetas = "SA000001    OR000001    " });

        await _service.ReceiveAsync(new RecepcionInput([new TuboRecibido(order.Unico, "SA000001", "Recepcionado")]));
        await _service.ReceiveAsync(
            new RecepcionInput([new TuboRecibido(order.Unico, "OR000001", "Derramada")], AgregarComentario: false));
        var mixed = await _orders.GetAsync(Period, order.Unico);
        await _service.ReceiveAsync(new RecepcionInput([new TuboRecibido(order.Unico, "OR000001", "Recepcionado")]));
        var complete = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(mixed!.Peticiones[0].Estado, Is.EqualTo("Intermedio"));
            Assert.That(complete!.Peticiones[0].Estado, Is.EqualTo("Recepcionado"));
        });
    }

    [Test]
    public async Task ShouldNotTouchValidatedExams()
    {
        var order = await CreateAsync(
            new Peticion { Examen = "EX1", Etiquetas = "SA000001    " },
            new Peticion
            {
                Examen = "EX3", Estado = "Validado", Etiquetas = "OR000001    ", Resultados = [new(1, "resultado")],
            });

        var result = await _service.ReceiveAsync(
            new RecepcionInput([new TuboRecibido(order.Unico, "OR000001", "Hemolizada")]));
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(result.Omitidos, Is.EqualTo(new[] { "OR000001" }));
            Assert.That(result.Grabados, Is.Zero);
            Assert.That(stored!.Peticiones, Has.Count.EqualTo(2));
            Assert.That(stored.Peticiones[1].Estado, Is.EqualTo("Validado"));
            Assert.That(stored.Peticiones[1].Resultados[0].Texto, Is.EqualTo("resultado"));
            Assert.That(stored.FechasHoras, Is.EqualTo("0800"));
        });
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612"), Is.Zero);
    }

    [Test]
    public async Task ShouldWriteNothingIfAnyBarcodeIsNotOfItsOrder()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1" });
        var other = await CreateAsync(new Peticion { Examen = "EX1" });

        await Assert.ThrowsAsync<ValidationException>(() => _service.ReceiveAsync(new RecepcionInput(
        [
            new TuboRecibido(order.Unico, "SA000001", "Recepcionado"),
            new TuboRecibido(other.Unico, "ZZ000009", "Recepcionado"),
        ])));

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612"), Is.Zero);
    }

    [Test]
    public async Task ShouldRespectTheLegacyLock()
    {
        var order = await CreateAsync(new Peticion { Examen = "EX1" });
        await ExecuteAsync("UPDATE parametrosgloL SET bloqueo = 1");
        var data = new AliquaLab.Infrastructure.Data.Features.Ordenes.OrdenLockOptions(
            TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(50));
        var recepcion = ActivatorUtilities.CreateInstance<AliquaLab.Infrastructure.Data.Features.Ordenes.OrdenData>(
            _services, data);

        await Assert.ThrowsAsync<ConflictException>(() => recepcion.SaveReceptionAsync(
            Period,
            order.Unico,
            "01",
            new GrabacionRecepcion(
                [new TuboAGrabar("SA000001", "Recepcionado", [1])],
                new Dictionary<int, string> { [1] = "SA000001    " },
                false,
                new DateTime(2026, 12, 15, 12, 30, 0),
                "U01",
                "01")));

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612"), Is.Zero);
    }

    [TestCase("", "Recepcionado")]
    [TestCase("SA000001", "")]
    [TestCase("SA000001", "123456789012345678901234567890123456789012345678901")]
    public async Task ShouldRejectIncompleteData(string barcode, string condition)
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.ReceiveAsync(new RecepcionInput([new TuboRecibido(1, barcode, condition)])));
    }

    [Test]
    public async Task ShouldUploadOnlyTheRejectedSamples()
    {
        SignIn(0, Permission.TomaRecepcionMuestras, Permission.WebEnvioResultados);
        var order = await CreateAsync(new Peticion { Examen = "EX1" }, new Peticion { Examen = "EX3" });
        var nothing = await _service.SendRejectionsAsync(Day);
        await _service.ReceiveAsync(new RecepcionInput(
            [
                new TuboRecibido(order.Unico, "SA000001", "Recepcionado"),
                new TuboRecibido(order.Unico, "OR000001", "Derramada; sin tapa"),
            ],
            AgregarComentario: false));

        var sent = await _service.SendRejectionsAsync(Day);

        Assert.Multiple(() =>
        {
            Assert.That(nothing, Is.Zero);
            Assert.That(sent, Is.EqualTo(1));
            Assert.That(_files.Uploads, Is.EqualTo(new[] { "web:data/Rechazos(151226).lab" }));
            Assert.That(
                _files.Content,
                Is.EqualTo(
                    "15.12.2026;1;11.111.111-1;Paciente Ficticio;Tubo OR000001 Orina;Derramada, sin tapa;01\r\n"));
            Assert.That(File.Exists(_files.LocalPath), Is.False);
        });
    }

    [Test]
    public async Task ShouldReportAFailedUploadAndDeleteTheTemporaryFile()
    {
        SignIn(0, Permission.TomaRecepcionMuestras, Permission.WebEnvioResultados);
        var order = await CreateAsync(new Peticion { Examen = "EX1" });
        await _service.ReceiveAsync(
            new RecepcionInput([new TuboRecibido(order.Unico, "SA000001", "Hemolizada")], AgregarComentario: false));
        _files.Failure = new ConflictException("No se pudo subir el archivo.");

        await Assert.ThrowsAsync<ConflictException>(() => _service.SendRejectionsAsync(Day));

        Assert.That(File.Exists(_files.LocalPath), Is.False);
    }

    [Test]
    public async Task ShouldRequireTheWebPermissionAndConnectionToUpload()
    {
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _service.SendRejectionsAsync(Day));
        SignIn(0, Permission.TomaRecepcionMuestras, Permission.WebEnvioResultados);
        await ExecuteAsync("UPDATE parametrosgloL SET web = 0");
        await Assert.ThrowsAsync<ConflictException>(() => _service.SendRejectionsAsync(Day));
        Assert.That(_files.Uploads, Is.Empty);
    }

    [Test]
    public async Task ShouldLetOnlyAnAdministratorMaintainTheConditions()
    {
        var condition = new CondicionDto("H", "Hemolizada");
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _service.SaveConditionAsync(condition, true));
        SignIn(1, Permission.TomaRecepcionMuestras);

        await _service.SaveConditionAsync(condition, true);
        await Assert.ThrowsAsync<ConflictException>(() => _service.SaveConditionAsync(condition, true));
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.SaveConditionAsync(new CondicionDto("X", " "), true));
        await _service.SaveConditionAsync(condition with { Descripcion = "Muestra hemolizada" }, false);
        var saved = await _service.GetConditionsAsync();
        await _service.DeleteConditionAsync("H");

        Assert.That(saved, Is.EqualTo(new[] { new CondicionDto("H", "Muestra hemolizada") }));
        Assert.That(await _service.GetConditionsAsync(), Is.Empty);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteConditionAsync("H"));
    }

    [Test]
    public async Task ShouldRequireAccessToTheModule()
    {
        SignIn(0, Permission.CotizacionesIngreso);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _service.ListAsync(Day));
        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => _service.ReceiveAsync(new RecepcionInput([new TuboRecibido(1, "SA000001", "Recepcionado")])));
    }

    private static Task InsertExamAsync(string code, string category, bool receivable = true, string type = "P")
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = code,
            compacto = code,
            tipo = type,
            seccion = "Q",
            categoria = category,
            recepcionable = receivable ? 1 : 0,
            estadistica = string.Empty,
            restringidosel = 0,
            restringidores = 0,
            restringidoimp = 0,
            restringidoest = 0,
            restringidoweb = 0,
            rango = string.Empty,
            integral = 0,
            seleccion = string.Empty,
        });
    }

    private static async Task ConfigureAsync()
    {
        await InsertAsync("parametrosgloL", new
        {
            orden = "diario",
            tipobloqueo = 1,
            bloqueo = 0,
            origen = 0,
            compuesto = "",
            volumen = 0,
            laboratorio = "",
            critico = 0,
            id = "",
            pendientes = 0,
            acceso = 0,
            exclusiones = "",
            contenido = 0,
            resiguales = 0,
            eliminacion = 0,
            colinf = 0,
            encabezados = "",
            alcance = 0,
            separados = 0,
            externo = 0,
            web = 1,
        });
        await InsertCenterAsync("01");
    }

    private static Task InsertCenterAsync(string code)
    {
        return InsertAsync("elementos1L", new
        {
            codigo = code, bloqueo = 0, inicial = 1, cupo = 0, pendientes = 0, comportamientoweb = "",
        });
    }

    private Task<Orden> CreateAsync(params Peticion[] requests)
    {
        return CreateAsync("01", requests);
    }

    private Task<Orden> CreateAsync(string center, params Peticion[] requests)
    {
        return _orders.CreateAsync(
            new Orden
            {
                FechaAtencion = Date,
                IdPaciente = "500",
                FechasHoras = "0800",
                Elementos = new Dictionary<int, string> { [Orden.ElementoProcedencia] = center },
                Peticiones = requests,
            },
            new SolicitudNumeracion());
    }

    private void SignIn(int level, params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario
        {
            Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile), NivelAdministrador = level,
        };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class FakeFileTransfer : IFileTransfer
    {
        public List<string> Uploads { get; } = [];

        public string Content { get; private set; } = "";

        public string LocalPath { get; private set; } = "";

        public Exception? Failure { get; set; }

        public async Task UploadAsync(
            string destination, string localPath, string remotePath, bool overwrite = true,
            CancellationToken cancellationToken = default)
        {
            LocalPath = localPath;

            if (Failure is not null)
            {
                throw Failure;
            }

            Content = await File.ReadAllTextAsync(localPath, cancellationToken);
            Uploads.Add($"{destination}:{remotePath}");
        }

        public Task<IReadOnlyList<string>> ListAsync(
            string destination, string remoteDirectory, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task DownloadAsync(
            string destination, string remotePath, string localPath, bool overwrite = true,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task DeleteAsync(string destination, string remotePath, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
