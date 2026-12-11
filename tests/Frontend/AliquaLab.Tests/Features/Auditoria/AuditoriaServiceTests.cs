using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Auditoria.Dtos;
using AliquaLab.Application.Features.Auditoria.Services;
using AliquaLab.Tests.Features.Intercambios;
using AliquaLab.Tests.Infrastructure;

namespace AliquaLab.Tests.Features.Auditoria;

/// <summary>Registro de sesiones y acciones contra el esquema de referencia, con datos inventados.</summary>
[TestFixture]
public class AuditoriaServiceTests : LabDatabaseFixture
{
    private static readonly DateOnly Day = new(2026, 12, 11);

    private CapturingPdf _pdf = null!;

    [SetUp]
    public async Task SeedAsync()
    {
        _pdf = new CapturingPdf();
        Resolve<ILookupService>().Invalidate();
        await InsertUserAsync("U01", "Ana Prueba", habilitado: 1);
        await InsertUserAsync("U02", "Beto Prueba", habilitado: 1);
        await InsertUserAsync("U03", "Carla Inactiva", habilitado: 0);
        await InsertStationAsync("01", "Recepción", red: 1);
        await InsertStationAsync("02", "Laboratorio", red: 1);
        await InsertStationAsync("99", "Fuera de red", red: 0);
    }

    [Test]
    public async Task ShouldOfferEnabledUsersNetworkStationsAndKnownActions()
    {
        var options = await Service().GetOptionsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(options.Usuarios.Select(u => u.Code), Is.EqualTo(new[] { "U01", "U02" }));
            Assert.That(options.Estaciones.Select(s => s.Code), Is.EqualTo(new[] { "01", "02" }));
            Assert.That(options.Acciones, Does.Contain("Validación de Resultado"));
        });
    }

    [Test]
    public async Task ShouldGroupSessionsOfTheDayByStationAndFlagTheirCondition()
    {
        await InsertSessionAsync("2612110910", "02", "U02", 5, condicion: 1);
        await InsertSessionAsync("2612110800", "02", "U01", 4, condicion: 2, cierre: 1);
        await InsertSessionAsync("2612111500", "01", "U01", 0, condicion: 1);
        await InsertSessionAsync("2612120800", "01", "U01", 1, condicion: 1);
        await InsertSessionAsync("2612102359", "01", "U01", 2, condicion: 2);

        var stations = await Service().GetSessionsAsync(Day);

        Assert.Multiple(() =>
        {
            Assert.That(stations.Select(s => s.Estacion), Is.EqualTo(new[] { "01", "02" }));
            Assert.That(stations[0].Ingresos.Select(i => (i.Sesion, i.Momento)),
                Is.EqualTo(new[] { (0L, (DateTime?)new DateTime(2026, 12, 11, 15, 0, 0)) }));
            Assert.That(stations[1].Ingresos.Select(i => (i.Usuario, i.Condicion, i.CierreSolicitado)),
                Is.EqualTo(new[]
                {
                    ("Ana Prueba", CondicionSesion.Cerrada, true),
                    ("Beto Prueba", CondicionSesion.Activa, false),
                }));
        });
    }

    [Test]
    public async Task ShouldListActionsAcrossMonthsInOrderAndSkipMissingTables()
    {
        await InsertLogAsync("202611302330", "Ingreso de Orden", "uno", "U01", "01", 1);
        await InsertLogAsync("202612010800", "Ingreso de Examen", "dos", "U02", "02", 2);
        await InsertLogAsync("202612050800", "Ingreso de Examen", "fuera", "U02", "02", 3);

        // 202610 no tiene tabla: se omite sin error.
        var result = await Service().GetActionsAsync(new FiltroAcciones(new DateOnly(2026, 10, 15), new DateOnly(2026, 12, 2)));

        Assert.Multiple(() =>
        {
            Assert.That(result.Truncado, Is.False);
            Assert.That(result.Registros.Select(r => (r.Fecha, r.Hora, r.Usuario, r.Detalle)), Is.EqualTo(new[]
            {
                ((DateOnly?)new DateOnly(2026, 11, 30), "23:30", "Ana Prueba", "uno"),
                ((DateOnly?)new DateOnly(2026, 12, 1), "08:00", "Beto Prueba", "dos"),
            }));
        });
    }

    [Test]
    public async Task ShouldFilterActionsByUserStationAndActionIncludingTheLastMinuteOfTheDay()
    {
        await InsertLogAsync("202612112359", "Validación de Resultado", "a", "U01", "01", 1);
        await InsertLogAsync("202612110800", "Validación de Resultado", "b", "U02", "01", 2);
        await InsertLogAsync("202612110801", "Ingreso de Orden", "c", "U01", "01", 3);
        await InsertLogAsync("202612110802", "Validación de Resultado", "d", "U01", "02", 4);
        var service = Service();
        var range = (From: Day, To: Day);

        var all = await service.GetActionsAsync(new FiltroAcciones(range.From, range.To));
        var filtered = await service.GetActionsAsync(
            new FiltroAcciones(range.From, range.To, "U01", "01", "Validación de Resultado"));

        Assert.Multiple(() =>
        {
            Assert.That(all.Registros, Has.Count.EqualTo(4));
            Assert.That(filtered.Registros.Select(r => r.Detalle), Is.EqualTo(new[] { "a" }));
        });
    }

    [Test]
    public async Task ShouldTreatFilterTextAsDataNeverAsSql()
    {
        await InsertLogAsync("202612110800", "Ingreso de Orden", "uno", "U01", "01", 1);

        var result = await Service().GetActionsAsync(
            new FiltroAcciones(Day, Day, Accion: "x' OR 1=1; DROP TABLE logsL202612; --"));

        Assert.Multiple(async () =>
        {
            Assert.That(result.Registros, Is.Empty);
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM logsL202612"), Is.EqualTo(1));
        });
    }

    [Test]
    public async Task ShouldRejectInvertedAndTooLongRanges()
    {
        var service = Service();

        var inverted = await Assert.ThrowsAsync<ValidationException>(
            () => service.GetActionsAsync(new FiltroAcciones(Day, Day.AddDays(-1))));
        var tooLong = await Assert.ThrowsAsync<ValidationException>(
            () => service.GetActionsAsync(new FiltroAcciones(Day, Day.AddDays(AuditoriaService.MaxDays))));
        var limit = await service.GetActionsAsync(new FiltroAcciones(Day, Day.AddDays(AuditoriaService.MaxDays - 1)));

        Assert.Multiple(() =>
        {
            Assert.That(inverted!.Errors, Has.Count.EqualTo(1));
            Assert.That(tooLong!.Errors[0].Message, Does.Contain("92"));
            Assert.That(limit.Registros, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldCapTheResultAndSayItWasTruncated()
    {
        await ExecuteAsync(
            """
            INSERT INTO logsL202612 (fecha, accion, detalle, usuario, estacion, secuencia)
            SELECT TOP (@rows) '202612110800', N'Ingreso de Orden', N'x', 'U01', '01', ROW_NUMBER() OVER (ORDER BY (SELECT 1))
            FROM sys.all_objects a CROSS JOIN sys.all_objects b
            """,
            new { rows = AuditoriaService.MaxRows + 1 });

        var result = await Service().GetActionsAsync(new FiltroAcciones(Day, Day));

        Assert.Multiple(() =>
        {
            Assert.That(result.Registros, Has.Count.EqualTo(AuditoriaService.MaxRows));
            Assert.That(result.Truncado, Is.True);
        });
    }

    [Test]
    public async Task ShouldNotTouchTheAuditTablesWhenReading()
    {
        await InsertSessionAsync("2612110910", "01", "U01", 5, condicion: 1, cierre: 0);
        await InsertLogAsync("202612110800", "Ingreso de Orden", "uno", "U01", "01", 1);
        var before = await Snapshot();
        var service = Service();

        await service.GetOptionsAsync();
        await service.GetSessionsAsync(Day);
        var actions = await service.GetActionsAsync(new FiltroAcciones(Day, Day));
        await service.CreateReportAsync(actions.Registros, includeDetail: true);

        Assert.That(await Snapshot(), Is.EqualTo(before));

        Task<string?> Snapshot() => ScalarAsync<string>(
            """
            SELECT CONCAT((SELECT COUNT(*) FROM ingresosL), '|', (SELECT SUM(CAST(condicion AS int) + cierre) FROM ingresosL),
                '|', (SELECT COUNT(*) FROM logsL202612), '|', (SELECT MAX(detalle) FROM logsL202612))
            """);
    }

    [Test]
    public async Task ShouldRequireAccessToTheAuditModule()
    {
        var service = Service(Permission.Usuarios);
        var records = new[] { new RegistroAccion(Day, "08:00", "Ingreso de Orden", "x", "U01", "Ana", "01", 1) };

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.GetOptionsAsync());
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.GetSessionsAsync(Day));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.GetActionsAsync(new FiltroAcciones(Day, Day)));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.CreateReportAsync(records, includeDetail: false));
        Assert.That(_pdf.Document, Is.Null);
    }

    [Test]
    public async Task ShouldRejectAReportWithoutRecords()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Service().CreateReportAsync([], includeDetail: false));

        Assert.That(error!.Errors[0].Message, Does.Contain("No hay registros"));
        Assert.That(_pdf.Document, Is.Null);
    }

    [Test]
    public async Task ShouldCreateAPaginatedReportWithShortOrFullDetail()
    {
        var detail = new string('d', 250);
        var records = Enumerable.Range(1, 120)
            .Select(i => new RegistroAccion(Day, "08:00", "Ingreso de Orden", detail, "U01", "Ana Prueba", "01", i))
            .ToList();
        var service = Service();

        var path = await service.CreateReportAsync(records, includeDetail: false);
        var shortDocument = _pdf.Document!;
        await service.CreateReportAsync(records, includeDetail: true);
        var fullDocument = _pdf.Document!;

        Assert.Multiple(() =>
        {
            Assert.That(path, Is.EqualTo("reporte.pdf"));
            Assert.That(shortDocument.Pages.Count, Is.GreaterThan(1));
            Assert.That(fullDocument.Pages.Count, Is.GreaterThan(shortDocument.Pages.Count));
            Assert.That(Texts(shortDocument).Where(t => t.StartsWith("ddd", StringComparison.Ordinal)).All(t => t.Length == 32), Is.True);
            Assert.That(Texts(fullDocument).Count(t => t == new string('d', 100)), Is.EqualTo(240));
            Assert.That(Texts(shortDocument).Count(t => t == "Fecha"), Is.EqualTo(shortDocument.Pages.Count));
            Assert.That(shortDocument.Title, Is.EqualTo("Historial de acciones"));
        });
    }

    private static IEnumerable<string> Texts(PrintableDocument document)
    {
        return document.Pages.SelectMany(p => p.Elements).OfType<TextElement>().Select(t => t.Text);
    }

    private static T Resolve<T>()
        where T : class
    {
        return (T)LabDatabase.Services.GetService(typeof(T))!;
    }

    private AuditoriaService Service(Permission permission = Permission.AuditoriaSesiones)
    {
        return new AuditoriaService(
            Resolve<IAuditoriaData>(),
            Resolve<IMonthlyTableResolver>(),
            Resolve<IUsuarioData>(),
            Resolve<IParametrizacionLocalData>(),
            Resolve<ILookupService>(),
            _pdf,
            new AuthorizationService(TransferenciaServiceTests.SignedIn(permission)));
    }

    private static Task InsertUserAsync(string code, string name, short habilitado)
    {
        return InsertAsync("usuariosL", new
        {
            codigo = code,
            nombre = name,
            acceso = "prueba",
            admin = (short)0,
            perfil = "1010",
            habilitado,
            funcion = "TM",
            correo = "prueba@example.test",
            predeterminado = (short)0,
        });
    }

    private static Task InsertStationAsync(string code, string description, short red)
    {
        return InsertAsync("parametroslocL", new
        {
            estacion = code, descripcion = description, nombre = "EQUIPO-" + code, version = "2.0", serie = "S",
            red, puerto = "COM3", formato = 2, ancho = 5, margen1 = 10, separacion = 4, puerto2 = "LPT2",
            historico = 0, @virtual = "", interaccion = "00000100000000000000000000000000", reservas = "",
            modo = "M",
        });
    }

    private static Task InsertSessionAsync(
        string timestamp, string station, string userCode, long session, short condicion, short cierre = 0)
    {
        return InsertAsync("ingresosL", new
        {
            fechahora = timestamp,
            estacion = station,
            usuario = userCode,
            version = "2.0",
            sesion = session,
            estado = (short)0,
            condicion,
            cierre,
        });
    }

    private static Task InsertLogAsync(
        string stamp, string action, string detail, string userCode, string station, int sequence)
    {
        var table = "logsL" + stamp[..6];

        return ExecuteAsync(
            $"INSERT INTO {table} (fecha, accion, detalle, usuario, estacion, secuencia) "
            + "VALUES (@stamp, @action, @detail, @userCode, @station, @sequence)",
            new { stamp, action, detail, userCode, station, sequence });
    }

    private sealed class CapturingPdf : IPdfService
    {
        public PrintableDocument? Document { get; private set; }

        public Task<string> CreateAsync(PrintableDocument document, CancellationToken cancellationToken = default)
        {
            Document = document;
            return Task.FromResult("reporte.pdf");
        }
    }
}
