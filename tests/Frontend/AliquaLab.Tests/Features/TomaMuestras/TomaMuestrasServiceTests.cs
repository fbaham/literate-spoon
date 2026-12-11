using AliquaLab.Application;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Tests.Features.TomaMuestras;

/// <summary>Todos los pacientes, órdenes y exámenes son inventados.</summary>
[TestFixture]
public class TomaMuestrasServiceTests : LabDatabaseFixture
{
    private static readonly DateOnly Date = new(2026, 12, 15);
    private static readonly PeriodoMensual Period = new(2026, 12);
    private static readonly DateTime Taken = new(2026, 12, 15, 9, 45, 0);

    private ServiceProvider _services = null!;
    private ITomaMuestrasService _service = null!;
    private IOrdenData _orders = null!;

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
        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        SignIn(Permission.TomaRecepcionMuestras);
        _service = _services.GetRequiredService<ITomaMuestrasService>();
        _orders = _services.GetRequiredService<IOrdenData>();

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
        await InsertExamAsync("EX1", "Examen Uno", "SA");
        await InsertExamAsync("EX2", "Examen Dos", "SA");
        await InsertExamAsync("EX3", "Examen Tres", "OR");
        await InsertExamAsync("PERFIL", "Perfil", "");
        await InsertAsync("examenesdetL", new { codigo = "PERFIL", tipo = "Prestación", texto1 = "EX3" });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldFindTheOrderOfABarcodeWithoutWritingAnything()
    {
        await ConfigureAsync("diario");
        var order = await CreateWithAsync("EX1", "EX2", "PERFIL");

        var found = await _service.FindByBarcodeAsync("SA000001", Date);
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(found.Unico, Is.EqualTo(order.Unico));
            Assert.That(found.Numero, Is.EqualTo(1));
            Assert.That(found.Paciente, Is.EqualTo("Paciente Ficticio"));
            Assert.That(found.TomaRegistrada, Is.Null);
            Assert.That(found.Examenes.Select(e => e.Nombre), Is.EqualTo(new[] { "Examen Uno", "Examen Dos", "Perfil" }));
            Assert.That(found.Muestras.Select(m => m.CodigoBarras), Is.EqualTo(new[] { "SA000001", "OR000001" }));
            Assert.That(found.Muestras.Select(m => m.Contenido), Is.EqualTo(new[] { "Suero [Rojo]", "Orina" }));
            Assert.That(stored!.Peticiones.Select(p => p.Etiquetas), Is.All.Empty);
        });
    }

    [Test]
    public async Task ShouldRegisterTheSamplingAndTheMissingLabels()
    {
        await ConfigureAsync("diario");
        var order = await CreateWithAsync("EX1", "EX2", "EX3");

        await _service.RegisterAsync(new RegistroTomaInput(order.Unico, Taken));
        var stored = await _orders.GetAsync(Period, order.Unico);
        var found = await _service.FindByBarcodeAsync("OR000001", Date);

        Assert.Multiple(() =>
        {
            Assert.That(stored!.FechasHoras, Is.EqualTo("0800202612150945202612151100"));
            Assert.That(
                stored.Peticiones.Select(p => EtiquetasMuestra.Leer(p.Etiquetas).Single()),
                Is.EqualTo(new[] { "SA000001", "SA000001", "OR000001" }));
            Assert.That(found.TomaRegistrada, Is.EqualTo(Taken));
        });
    }

    [Test]
    public async Task ShouldKeepPrintedLabelsAndNotTouchValidatedExams()
    {
        await ConfigureAsync("diario");
        var order = await CreateAsync(
            new Peticion { Examen = "EX1", Etiquetas = "SA999999    " },
            new Peticion { Examen = "EX3", Estado = "Validado", Resultados = [new(1, "resultado")] },
            new Peticion { Examen = "EX2", Estado = "Eliminado" });

        var found = await _service.FindByBarcodeAsync("SA000001", Date);
        await _service.RegisterAsync(new RegistroTomaInput(order.Unico, Taken));
        var stored = await _orders.GetAsync(Period, order.Unico);

        Assert.Multiple(() =>
        {
            Assert.That(found.Muestras.Select(m => m.CodigoBarras), Is.EqualTo(new[] { "SA999999" }));
            Assert.That(found.Examenes.Select(e => e.Linea), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(stored!.Peticiones[0].Etiquetas.Trim(), Is.EqualTo("SA999999"));
            Assert.That(stored.Peticiones[1].Etiquetas, Is.Empty);
            Assert.That(stored.Peticiones[1].Estado, Is.EqualTo("Validado"));
            Assert.That(stored.Peticiones[1].Resultados[0].Texto, Is.EqualTo("resultado"));
            Assert.That(stored.Peticiones[2].Etiquetas, Is.Empty);
        });
    }

    [TestCase(1, "SA000001")]
    [TestCase(2, "SA349001")]
    public async Task ShouldReadTheConfiguredBarcodeContent(int content, string barcode)
    {
        await ConfigureAsync("diario", content);
        var order = await CreateWithAsync("EX1");

        // Con día del año la fecha sale del código; no importa la elegida dentro del mismo año.
        var found = await _service.FindByBarcodeAsync(barcode, content == 2 ? new DateOnly(2026, 1, 1) : Date);

        Assert.Multiple(() =>
        {
            Assert.That(found.Unico, Is.EqualTo(order.Unico));
            Assert.That(found.Muestras.Single().CodigoBarras, Is.EqualTo(barcode));
        });
    }

    [Test]
    public async Task ShouldChooseByLabelWhenSeveralCentersShareTheNumber()
    {
        await ConfigureAsync("gdiario");
        await InsertCenterAsync("02");
        await CreateAsync(new Peticion { Examen = "EX1" });
        var second = await CreateAsync("02", new Peticion { Examen = "EX3" });
        // Neolab numera por centro, así que dos centros pueden repetir el número.
        await ExecuteAsync("UPDATE ordenesL SET gdiario = 1");

        var found = await _service.FindByBarcodeAsync("OR000001", Date);
        var ambiguous = await Assert.ThrowsAsync<ConflictException>(() => _service.FindByBarcodeAsync("ZZ000001", Date));

        Assert.Multiple(() =>
        {
            Assert.That(found.Unico, Is.EqualTo(second.Unico));
            Assert.That(ambiguous, Is.Not.Null);
        });
    }

    [TestCase("")]
    [TestCase("SA")]
    [TestCase("SAABC")]
    [TestCase("SA000000")]
    public async Task ShouldRejectATextThatIsNotALabel(string barcode)
    {
        await ConfigureAsync("diario");

        await Assert.ThrowsAsync<ValidationException>(() => _service.FindByBarcodeAsync(barcode, Date));
    }

    [Test]
    public async Task ShouldReportAnOrderThatDoesNotExist()
    {
        await ConfigureAsync("diario");
        await CreateWithAsync("EX1");

        await Assert.ThrowsAsync<NotFoundException>(() => _service.FindByBarcodeAsync("SA000001", Date.AddDays(-1)));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.RegisterAsync(new RegistroTomaInput(999, Taken)));
    }

    [Test]
    public async Task ShouldRejectAFutureSamplingDate()
    {
        await ConfigureAsync("diario");
        var order = await CreateWithAsync("EX1");

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.RegisterAsync(new RegistroTomaInput(order.Unico, Taken.AddDays(1))));
    }

    [Test]
    public async Task ShouldRequireAccessToTheModule()
    {
        await ConfigureAsync("diario");
        SignIn(Permission.CotizacionesIngreso);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _service.FindByBarcodeAsync("SA000001", Date));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _service.RegisterAsync(new RegistroTomaInput(1, Taken)));
    }

    [TestCase("", "    202612150945")]
    [TestCase("0800", "0800202612150945")]
    [TestCase("0800202001010000202612151100", "0800202612150945202612151100")]
    public void ShouldReplaceOnlyTheSamplingTime(string current, string expected)
    {
        Assert.That(new FechasHorasOrden(current).ConTomaDeMuestra(Taken).Texto, Is.EqualTo(expected));
    }

    private static Task InsertExamAsync(string code, string name, string category)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = name,
            tipo = "P",
            categoria = category,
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

    private static async Task ConfigureAsync(string numbering, int content = 0)
    {
        await InsertAsync("parametrosgloL", new
        {
            orden = numbering,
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
            contenido = content,
            resiguales = 0,
            eliminacion = 0,
            colinf = 0,
            encabezados = "",
            alcance = 0,
            separados = 0,
            externo = 0,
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

    private Task<Orden> CreateWithAsync(params string[] exams)
    {
        return CreateAsync("01", exams.Select(e => new Peticion { Examen = e }).ToArray());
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
                // Hora de atención y de recepción, sin toma registrada.
                FechasHoras = "0800            202612151100",
                Elementos = new Dictionary<int, string> { [Orden.ElementoProcedencia] = center },
                Peticiones = requests,
            },
            new SolicitudNumeracion());
    }

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
