using AliquaLab.Application;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Cotizaciones.Dtos;
using AliquaLab.Application.Features.Cotizaciones.Services;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AliquaLab.Tests.Features.Cotizaciones;

/// <summary>Todos los pacientes, exámenes y precios son inventados.</summary>
[TestFixture]
public class CotizacionServiceTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private ICotizacionService _service = null!;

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
        SignIn(Permission.CotizacionesIngreso, Permission.CotizacionesEliminacion);
        _service = _services.GetRequiredService<ICotizacionService>();

        await InsertAsync("pacientesL", new
        {
            id = "500", nombre = "Paciente Ficticio", cedula = "11.111.111-1", pasaporte = "", fingreso = "", propio = "",
        });
        await InsertListAsync(1);
        await InsertListAsync(2);
        await InsertExamAsync("EX1", "Examen Uno");
        await InsertExamAsync("EX2", "Examen Dos");
        await InsertExamAsync("INS", "Insumo Ficticio", type: "I");
        await InsertExamAsync("CONINS", "Con Insumo", attached: "INS");
        await InsertExamAsync("GRATIS", "Con Insumo Sin Costo", attached: "INS", attachedCost: 0);
        await InsertExamAsync("CONEX2", "Arrastra Dos", attached: "EX2");

        foreach (var (code, price) in new[] { ("EX1", 1000L), ("EX2", 2000L), ("INS", 150L), ("CONINS", 3000L), ("GRATIS", 4000L), ("CONEX2", 500L) })
        {
            await InsertPriceAsync(code, 1, price);
        }

        await InsertPriceAsync("EX1", 2, 800);
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldPriceWithTheListOfTheFirstMatchingRelation()
    {
        await InsertRelationAsync(1, "R", condition: 5, value1: "A", list: 2);
        await InsertRelationAsync(2, "R", condition: 5, value1: "A", list: 1);
        await InsertRelationAsync(3, "R", condition: 1, value1: "01", list: 1);

        var matched = await CalculateAsync(new CotizacionCalculoRequest
        {
            Condiciones = [new CondicionValor(5, "A")], Examenes = ["EX1", "EX2"],
        });
        var none = await CalculateAsync(new CotizacionCalculoRequest
        {
            Condiciones = [new CondicionValor(5, "Z")], Examenes = ["EX1"],
        });
        var chosen = await CalculateAsync(new CotizacionCalculoRequest
        {
            Condiciones = [new CondicionValor(5, "A")], Lista = 1, Examenes = ["EX1"],
        });

        Assert.Multiple(() =>
        {
            Assert.That(matched.Lista, Is.EqualTo(2));
            // EX2 no tiene precio en la lista 2: vale 0.
            Assert.That(matched.Lineas.Select(l => l.Valor), Is.EqualTo(new[] { 800L, 0L }));
            Assert.That(matched.Total, Is.EqualTo(800));
            Assert.That(none.Lista, Is.Zero);
            Assert.That(none.Total, Is.Zero);
            Assert.That(chosen.Total, Is.EqualTo(1000));
        });
    }

    [Test]
    public async Task ShouldApplyTheDiscountOnlyWhenTheOtherExamIsIncluded()
    {
        await InsertRelationAsync(1, "D", value1: "EX1", value2: "EX2", initial: 1000, final: 600);

        var alone = await CalculateAsync(Request("EX1"));
        var together = await CalculateAsync(Request("EX1", "EX2"));

        Assert.Multiple(() =>
        {
            Assert.That(alone.Total, Is.EqualTo(1000));
            Assert.That(together.Lineas.Select(l => l.Valor), Is.EqualTo(new[] { 600L, 2000L }));
        });
    }

    [Test]
    public async Task ShouldAddAttachedExamsLikeTheOrderEntry()
    {
        var supplies = await CalculateAsync(Request("CONINS", "GRATIS"));
        var repeated = await CalculateAsync(Request("CONEX2", "EX2"));
        var attached = await CalculateAsync(Request("CONEX2"));

        Assert.Multiple(() =>
        {
            // El insumo se repite; con "sin costo" va en 0.
            Assert.That(supplies.Lineas.Select(l => l.Codigo), Is.EqualTo(new[] { "CONINS", "INS", "GRATIS", "INS" }));
            Assert.That(supplies.Lineas.Select(l => l.Valor), Is.EqualTo(new[] { 3000L, 150L, 4000L, 0L }));
            Assert.That(repeated.Lineas.Select(l => l.Codigo), Is.EqualTo(new[] { "CONEX2", "EX2" }));
            Assert.That(attached.Total, Is.EqualTo(2500));
        });
    }

    [Test]
    public async Task ShouldCreateAndReadAQuoteKeepingItsAmounts()
    {
        var number = await _service.CreateAsync(new CotizacionInput
        {
            IdPaciente = "500",
            Observacion = " Prueba ",
            Detalle = new CotizacionCalculoRequest
            {
                Condiciones = [new CondicionValor(1, "01")], Lista = 1, Examenes = ["EX1", "EX2"],
            },
        });
        await ExecuteAsync("UPDATE examenescosL SET valor = 9");

        var quote = await _service.GetAsync(number);
        var listed = await _service.ListAsync(new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 15));

        Assert.Multiple(() =>
        {
            Assert.That(number, Is.EqualTo(1));
            Assert.That(quote.Fecha, Is.EqualTo(new DateOnly(2026, 12, 15)));
            Assert.That(quote.Hora, Is.EqualTo("12:30"));
            Assert.That(quote.NombrePaciente, Is.EqualTo("Paciente Ficticio"));
            Assert.That(quote.Documento, Is.EqualTo("11.111.111-1"));
            Assert.That(quote.Observacion, Is.EqualTo("Prueba"));
            Assert.That(quote.Lineas.Select(l => l.Nombre), Is.EqualTo(new[] { "Examen Uno", "Examen Dos" }));
            Assert.That(quote.Total, Is.EqualTo(3000));
            Assert.That(listed.Single().Total, Is.EqualTo(3000));
            Assert.That(listed.Single().Examenes, Is.EqualTo(2));
        });
        Assert.That(
            await ScalarAsync<int>(
                "SELECT COUNT(*) FROM presupuestosL WHERE presupuesto = 1 AND unico = 1 AND idpaciente = N'500' "
                + "AND fpresupuesto = 20261215 AND elemento1 = N'01' AND lineas = 2 AND examen2 = N'EX2' "
                + "AND valor2 = 2000 AND examen3 = N'' AND valor50 = 0 AND estado = N'Vigente'"),
            Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldNotRepeatNumbersUnderConcurrency()
    {
        await InsertAsync("correlativosL", new { tipo = "PRE", correlativo = 40L, elemento = string.Empty });
        var input = new CotizacionInput { IdPaciente = "500", Detalle = Request("EX1") with { Lista = 1 } };

        var numbers = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Task.Run(() => _service.CreateAsync(input))));

        Assert.That(numbers.Order(), Is.EqualTo(Enumerable.Range(41, 10).Select(n => (long)n)));
        Assert.That(await ScalarAsync<long>("SELECT correlativo FROM correlativosL WHERE tipo = N'PRE'"), Is.EqualTo(50));
    }

    [Test]
    public async Task ShouldAnnulWithoutDeleting()
    {
        var input = new CotizacionInput { IdPaciente = "500", Detalle = Request("EX1") with { Lista = 1 } };
        var number = await _service.CreateAsync(input);

        await _service.AnnulAsync(number);

        Assert.That((await _service.GetAsync(number)).Anulada, Is.True);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM presupuestosL"), Is.EqualTo(1));
        await Assert.ThatAsync(() => _service.CreatePdfAsync(number), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.AnnulAsync(999), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldCreateThePdf()
    {
        var number = await _service.CreateAsync(
            new CotizacionInput { IdPaciente = "500", Detalle = Request("EX1", "CONINS") with { Lista = 1 } });

        var path = await _service.CreatePdfAsync(number);

        Assert.That(new FileInfo(path).Length, Is.GreaterThan(500));
        Assert.That(File.ReadAllBytes(path).Take(4), Is.EqualTo("%PDF"u8.ToArray()));
    }

    [Test]
    public void ShouldPaginateTheDocumentAndPutTheTotalOnTheLastPage()
    {
        var quote = new CotizacionDto
        {
            Numero = 7,
            IdPaciente = "500",
            NombrePaciente = "Paciente Ficticio",
            Lineas = Enumerable.Range(1, 50).Select(i => new CotizacionLineaDto($"E{i}", "Examen", 1000)).ToList(),
        };

        var document = CotizacionService.BuildDocument(quote);
        var last = document.Pages[^1].Elements.OfType<TextElement>().Select(t => t.Text).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(document.Pages, Has.Count.EqualTo(2));
            Assert.That(document.Title, Is.EqualTo("Presupuesto N° 7"));
            Assert.That(last, Does.Contain("$ 50.000"));
        });
    }

    [Test]
    public async Task ShouldRejectInvalidQuotes()
    {
        CotizacionInput[] invalid =
        [
            new() { IdPaciente = "", Detalle = Request("EX1") },
            new() { IdPaciente = "500", Detalle = Request() },
            new() { IdPaciente = "500", Detalle = Request("EX1", "ex1") },
            new() { IdPaciente = "500", Detalle = Request("EX1"), Observacion = new string('x', 101) },
            new() { IdPaciente = "500", Detalle = Request("EX1") with { Condiciones = [new CondicionValor(2, "A")] } },
        ];

        foreach (var input in invalid)
        {
            await Assert.ThatAsync(() => _service.CreateAsync(input), Throws.TypeOf<ValidationException>());
        }

        await Assert.ThatAsync(
            () => _service.CreateAsync(new CotizacionInput { IdPaciente = "999", Detalle = Request("EX1") }),
            Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => CalculateAsync(Request("NOEXISTE")), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => CalculateAsync(Request("EX1") with { Lista = 9 }), Throws.TypeOf<NotFoundException>());
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM presupuestosL"), Is.Zero);
    }

    [Test]
    public async Task ShouldRequireThePermissionForEachOperation()
    {
        var input = new CotizacionInput { IdPaciente = "500", Detalle = Request("EX1") };

        SignIn(Permission.CotizacionesEliminacion);
        await Assert.ThatAsync(() => _service.CreateAsync(input), Throws.TypeOf<ForbiddenAccessException>());

        SignIn(Permission.CotizacionesIngreso);
        await Assert.ThatAsync(() => _service.AnnulAsync(1), Throws.TypeOf<ForbiddenAccessException>());

        SignIn(Permission.CitacionesIngreso);
        await Assert.ThatAsync(() => _service.GetOptionsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetAsync(1), Throws.TypeOf<ForbiddenAccessException>());
    }

    private static CotizacionCalculoRequest Request(params string[] exams)
    {
        return new CotizacionCalculoRequest { Examenes = exams };
    }

    private Task<CotizacionCalculoDto> CalculateAsync(CotizacionCalculoRequest request)
    {
        // Sin lista ni relaciones, las pruebas de descuentos y adjuntos usan la lista 1.
        return _service.CalculateAsync(
            request.Lista is null && request.Condiciones.Count == 0 ? request with { Lista = 1 } : request);
    }

    private static Task InsertListAsync(int number)
    {
        return InsertAsync("listasL", new
        {
            numero = number, nombre = $"Lista Ficticia {number}", dependencia = 0, primario = "", secundario = "",
            decenas = 0,
        });
    }

    private static Task InsertPriceAsync(string code, int list, long price)
    {
        return InsertAsync("examenescosL", new { codigo = code, lista = list, valor = price });
    }

    private static Task InsertRelationAsync(
        int index, string type, int condition = 0, string value1 = "", string value2 = "", int list = 0,
        long initial = 0, long final = 0)
    {
        return InsertAsync("relacionesL", new
        {
            indice = index, tipo = type, condicion1 = condition, valor1 = value1, valor2 = value2, lista = list,
            costo1 = initial, costo2 = final,
        });
    }

    private static Task InsertExamAsync(
        string code, string name, string type = "P", string attached = "", int attachedCost = 1)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = name,
            generico = code,
            tipo = type,
            valorizado = 1,
            habilitado = 1,
            adjunto = attached,
            costoadj = attachedCost,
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
