using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Application.Features.Parametrizacion.Services;
using AliquaLab.Application.Features.Parametrizacion.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure.Documents.Labels;
using AliquaLab.Infrastructure.Integrations.Devices;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Parametrizacion;

/// <summary>
/// Estaciones inventadas sobre la base efímera. Las impresoras y los puertos son falsos: nada sale del proceso.
/// </summary>
[TestFixture]
public class ParametrizacionLocalServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private FakePrinters _printers = null!;
    private FakeLabelChannel _channel = null!;
    private ParametrizacionLocalService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(admin: true);
        _printers = new FakePrinters();
        _channel = new FakeLabelChannel();

        var data = await WithServiceAsync((IParametrizacionLocalData d) => Task.FromResult(d));
        var labelData = await WithServiceAsync((ILabelData d) => Task.FromResult(d));
        _service = new ParametrizacionLocalService(
            data,
            _printers,
            new LabelPrinter(labelData, [_channel]),
            new FakeSerialPorts(),
            _session,
            new AuthorizationService(_session),
            new ClinicalCalendar(),
            TimeProvider.System,
            new NuevaEstacionValidator(),
            new RegistroEstacionValidator(),
            new PuertoEtiquetasValidator(),
            new PuertoRecibosValidator(),
            new ComportamientoEstacionValidator(),
            NullLogger<ParametrizacionLocalService>.Instance);

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", servidor = "01", serie = "", licencia = "X", acceso = 7, colinf = 3,
            encabezados = "", alcance = 2, critico = 0, id = "A", pendientes = 0, exclusiones = "", contenido = 0,
            resiguales = 0, eliminacion = 0, separados = 0, externo = 0,
        });

        foreach (var (code, description) in new[] { ("01", "Servidor"), ("02", "Recepción") })
        {
            await InsertAsync("parametroslocL", new
            {
                estacion = code, descripcion = description, nombre = "EQUIPO-" + code, version = "2.0", serie = "S",
                red = 1, puerto = "COM3", formato = 2, ancho = 5, margen1 = 10, separacion = 4, puerto2 = "LPT2",
                historico = 0, @virtual = "", interaccion = "00000100000000000000000000000000", reservas = "NO-TOCAR",
                modo = "M",
            });
        }
    }

    [Test]
    public async Task ShouldRequireAdministrator()
    {
        SignIn(admin: false);

        await Assert.ThatAsync(() => _service.GetOptionsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveReceiptPortAsync("01", new PuertoRecibos()), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.PrintTestPageAsync("PDF falsa", null), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.PrintTestLabelAsync("01", "1", false), Throws.TypeOf<ForbiddenAccessException>());
        Assert.That(_printers.Jobs, Is.Empty);
        Assert.That(_channel.Ports, Is.Empty);
    }

    [Test]
    public async Task ShouldListStationsOriginsAndFormats()
    {
        await InsertAsync("elementos1L", new { codigo = "P1", nombre = "Procedencia Ficticia" });
        await InsertAsync("formatosL", new { tipo = "etiquetas", numero = 2 });
        await InsertAsync("formatosL", new { tipo = "informes", numero = 7 });

        var options = await _service.GetOptionsAsync();

        Assert.That(options.EstacionActual, Is.EqualTo("01"));
        Assert.That(options.Estaciones.Select(s => s.Code), Is.EqualTo(new[] { "01", "02" }));
        Assert.That(options.Procedencias.Single().Code, Is.EqualTo("P1"));
        Assert.That(options.Formatos, Is.EqualTo(new[] { 2 }));
        Assert.That(options.PuertosSerie, Is.EqualTo(new[] { "COM9" }));
    }

    [Test]
    public async Task ShouldCreateStationOnceWithLegacyDefaults()
    {
        await _service.CreateStationAsync(new NuevaEstacion("3", " EQUIPO-NUEVO ", "Toma"));

        var station = await _service.GetStationAsync("3");
        Assert.That(station.Nombre, Is.EqualTo("EQUIPO-NUEVO"));
        Assert.That(station.EsServidor, Is.False);
        Assert.That(station.Etiquetas, Is.EqualTo(new PuertoEtiquetas { Puerto = "R", Formato = 1 }));
        Assert.That(station.Comportamiento.SeleccionMultiple, Is.EqualTo(1));
        await Assert.ThatAsync(
            () => _service.CreateStationAsync(new NuevaEstacion("3", "OTRO", "")), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(
            () => _service.CreateStationAsync(new NuevaEstacion("A1", "OTRO", "")),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.CreateStationAsync(new NuevaEstacion("4", "", "")), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldSaveRegistrationOnlyOnTheChosenStation()
    {
        var registration = new RegistroEstacion { Descripcion = "Toma", Dedicado = "P1", Parcial = 1, Propio = "C1" };

        await _service.SaveRegistrationAsync("02", registration);

        Assert.That((await _service.GetStationAsync("02")).Registro, Is.EqualTo(registration));
        Assert.That((await _service.GetStationAsync("01")).Registro.Descripcion, Is.EqualTo("Servidor"));
        Assert.That(await UntouchedAsync("02"), Is.EqualTo("EQUIPO-02|2.0|S|COM3|LPT2|4|NO-TOCAR|M"));

        await _service.SaveRegistrationAsync("02", registration with { Dedicado = "" });
        Assert.That((await _service.GetStationAsync("02")).Registro.Parcial, Is.Zero);
    }

    [Test]
    public async Task ShouldSavePortsAndMargins()
    {
        var labels = new PuertoEtiquetas
        {
            Puerto = @"\\equipo\etiquetas", Virtual = "V1", Formato = 3, Ancho = 12, Margen = 8,
        };

        await _service.SaveLabelPortAsync("01", labels);
        await _service.SaveReceiptPortAsync("01", new PuertoRecibos { Puerto = "COM2" });

        var station = await _service.GetStationAsync("01");
        Assert.That(station.Etiquetas, Is.EqualTo(labels));
        Assert.That(station.Recibos.Puerto, Is.EqualTo("COM2"));
        Assert.That(await UntouchedAsync("01"), Is.EqualTo("EQUIPO-01|2.0|S|\\\\equipo\\etiquetas|COM2|4|NO-TOCAR|M"));
    }

    [TestCase("")]
    [TestCase("COM1")]
    [TestCase("com12")]
    [TestCase("LPT1")]
    [TestCase("USB001")]
    [TestCase("R")]
    [TestCase("R1")]
    [TestCase(@"\\equipo\impresora")]
    public async Task ShouldAcceptLabelPort(string port)
    {
        await _service.SaveLabelPortAsync("01", new PuertoEtiquetas { Puerto = port });

        Assert.That((await _service.GetStationAsync("01")).Etiquetas.Puerto, Is.EqualTo(port));
    }

    [TestCase(@"C:\datos\salida.txt")]
    [TestCase(@"\\.\PhysicalDrive0")]
    [TestCase("COM0")]
    [TestCase("R123456")]
    [TestCase("archivo.txt")]
    public async Task ShouldRejectPortThatIsNotADevice(string port)
    {
        await Assert.ThatAsync(
            () => _service.SaveLabelPortAsync("01", new PuertoEtiquetas { Puerto = port }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveReceiptPortAsync("01", new PuertoRecibos { Puerto = port }),
            Throws.TypeOf<ValidationException>());
        Assert.That((await _service.GetStationAsync("01")).Etiquetas.Puerto, Is.EqualTo("COM3"));
    }

    [Test]
    public async Task ShouldSaveBehaviorKeepingHiddenMarks()
    {
        var current = (await _service.GetStationAsync("01")).Comportamiento;
        var behavior = (current with
        {
            ImpresoraEtiquetas = 11, SeleccionMultiple = 1, Recibo = 52, SiguientePaciente = 5, Ingreso = 2,
            Externo = @"E:\externo", Recepcion = 1, SinSiguienteOrden = 1, CitacionesWeb = 1, Historico = 3,
        }).ConMarca(1, true).ConMarca(31, true);

        await _service.SaveBehaviorAsync("01", behavior);

        var saved = (await _service.GetStationAsync("01")).Comportamiento;
        Assert.That(saved, Is.EqualTo(behavior));
        // La posición 6 no se muestra en pantalla y se conserva.
        Assert.That(saved.Interaccion, Is.EqualTo("10000100000000000000000000000010"));
        Assert.That(await UntouchedAsync("01"), Is.EqualTo("EQUIPO-01|2.0|S|COM3|LPT2|4|NO-TOCAR|M"));
    }

    [TestCase(2, 3)]
    [TestCase(4, 5)]
    [TestCase(12, 14)]
    [TestCase(23, 24)]
    public async Task ShouldRejectExclusiveMarks(int first, int second)
    {
        var behavior = new ComportamientoEstacion().ConMarca(first, true).ConMarca(second, true);

        await Assert.ThatAsync(
            () => _service.SaveBehaviorAsync("01", behavior), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldSaveStartupModule()
    {
        await _service.SaveStartupModuleAsync("02", 23);

        Assert.That((await _service.GetStationAsync("02")).Predeterminado, Is.EqualTo(23));
        await Assert.ThatAsync(
            () => _service.SaveStartupModuleAsync("02", 51), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldReportMissingStation()
    {
        await Assert.ThatAsync(() => _service.GetStationAsync("99"), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.SaveBehaviorAsync("99", new ComportamientoEstacion()), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.SavePrintersAsync("99", [new AsignacionImpresora("PDF falsa", "vouchers", "")]),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldSaveOnlyChangedPrinters()
    {
        await InsertAsync("impresorasL", new { estacion = "01", nombre = "PDF falsa", funcion = "vouchers", puerto = "" });
        await InsertAsync("impresorasL", new { estacion = "02", nombre = "PDF falsa", funcion = "otra", puerto = "" });

        var printers = await _service.GetPrintersAsync("01");
        Assert.That(printers, Is.EqualTo(new[]
        {
            new ImpresoraEstacion("PDF falsa", "vouchers", "", true),
            new ImpresoraEstacion("Etiquetas falsa", "", "", false),
        }));

        await _service.SavePrintersAsync(
            "01",
            [new AsignacionImpresora("PDF falsa", "vouchers", "P1"), new AsignacionImpresora("Etiquetas falsa", "", "")]);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM impresorasL"), Is.EqualTo(2));

        await _service.SavePrintersAsync("01", [new AsignacionImpresora("Etiquetas falsa", " DT ", "")]);

        Assert.That(
            await ScalarAsync<string>(
                "SELECT STRING_AGG(CONCAT(estacion, ':', nombre, ':', funcion, ':', puerto), ';') WITHIN GROUP (ORDER BY estacion, nombre) FROM impresorasL"),
            Is.EqualTo("01:Etiquetas falsa:DT:;01:PDF falsa:vouchers:P1;02:PDF falsa:otra:"));
        await Assert.ThatAsync(
            () => _service.SavePrintersAsync("01", [new AsignacionImpresora("PDF falsa", "demasiado larga", "")]),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldPrintTestPageOnTheChosenPrinter()
    {
        await _service.PrintTestPageAsync("PDF falsa", "  ");

        var (document, options) = _printers.Jobs.Single();
        Assert.That(options, Is.EqualTo(new PrintOptions("PDF falsa")));
        Assert.That(document.Pages, Has.Count.EqualTo(1));
        await Assert.ThatAsync(() => _service.PrintTestPageAsync("", null), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldPrintTestLabelWithSavedSettings()
    {
        await InsertAsync("elementosinfL", new
        {
            conjunto = 2, elemento = 310, numero = 31, seccion = "B", tipo = "T", habilitado = 1,
            formato = "01130", posicionx = 5, posiciony = 100,
        });
        await InsertAsync("elementosinfL", new
        {
            conjunto = 2, elemento = 10, numero = 0, seccion = "B", tipo = "C", habilitado = 1,
            formato = "2108015", posicionx = 20, posiciony = 10,
        });

        await _service.PrintTestLabelAsync("01", "20001001", barcodeOnly: false);

        Assert.That(_channel.Ports, Is.EqualTo(new[] { "COM3" }));
        Assert.That(_channel.Text, Does.Contain("\"20001001\"").And.Contain("NOMBRE DE PACIENTE"));
        // Márgenes: margen1 = 10 en horizontal y ancho = 5 en vertical.
        Assert.That(_channel.Text, Does.Contain("B30,15,"));

        _channel.Clear();
        await _service.PrintTestLabelAsync("01", "20001001", barcodeOnly: true);
        Assert.That(_channel.Text, Does.Contain("\"20001001\"").And.Not.Contain("PACIENTE"));

        await Assert.ThatAsync(
            () => _service.PrintTestLabelAsync("01", "12a", false), Throws.TypeOf<ValidationException>());
    }

    private static async Task<string?> UntouchedAsync(string station) => await ScalarAsync<string>(
        """
        SELECT CONCAT(nombre, '|', version, '|', serie, '|', puerto, '|', puerto2, '|', separacion, '|', reservas, '|', modo)
        FROM parametroslocL WHERE estacion = @station
        """,
        new { station });

    private void SignIn(bool admin)
    {
        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", NivelAdministrador = admin ? 1 : 0 };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}

internal sealed class FakePrinters : IPrinterService
{
    public List<(PrintableDocument Document, PrintOptions Options)> Jobs { get; } = [];

    public IReadOnlyList<string> GetPrinters() => ["PDF falsa", "Etiquetas falsa"];

    public string? GetDefaultPrinter() => "PDF falsa";

    public Task PrintAsync(
        PrintableDocument document, PrintOptions? options = null, CancellationToken cancellationToken = default)
    {
        Jobs.Add((document, options!));
        return Task.CompletedTask;
    }
}

internal sealed class FakeSerialPorts : ISerialPortCatalog
{
    public IReadOnlyList<string> GetPortNames() => ["COM9"];
}

/// <summary>Canal que guarda en memoria lo que se enviaría al puerto.</summary>
internal sealed class FakeLabelChannel : ILabelPortChannel
{
    private readonly List<byte> _written = [];

    public List<string> Ports { get; } = [];

    public string Text => Encoding.ASCII.GetString([.. _written]);

    public void Clear() => _written.Clear();

    public bool Handles(string portName) => true;

    public Stream Open(string portName, TimeSpan writeTimeout)
    {
        Ports.Add(portName);
        return new CapturingStream(_written);
    }

    private sealed class CapturingStream(List<byte> target) : MemoryStream
    {
        public override void Write(ReadOnlySpan<byte> buffer) => target.AddRange(buffer);
    }
}
