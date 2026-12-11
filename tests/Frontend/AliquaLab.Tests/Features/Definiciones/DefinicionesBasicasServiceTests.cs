using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Definiciones;

/// <summary>Centros, agrupaciones y órdenes son inventados.</summary>
[TestFixture]
public class DefinicionesBasicasServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private ILookupService _lookups = null!;
    private DefinicionesBasicasService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.Elemento1);

        var data = await WithServiceAsync((IDefinicionesData d) => Task.FromResult(d));
        var tables = await WithServiceAsync((IMonthlyTableResolver r) => Task.FromResult(r));
        _lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        _lookups.Invalidate();
        _service = new DefinicionesBasicasService(
            data,
            tables,
            _lookups,
            _session,
            new AuthorizationService(_session),
            new CentroValidator(),
            new DefinicionElementoValidator(),
            new AgrupacionCentrosValidator(),
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<DefinicionesBasicasService>.Instance);
    }

    [Test]
    public async Task ShouldCreateACenterWithTheLegacyFormats()
    {
        await _service.CreateCentroAsync(new Centro
        {
            Codigo = " C1 ",
            Nombre = "Centro Ficticio",
            Compacto = "Ficticio",
            Habilitado = true,
            SoloIngresoRemoto = true,
            Selecto = true,
            Apartado = true,
            CorrelativoBase = 100,
            Rango = 50,
            Salto = 2,
            Formato = 3,
            PendientesCopia1 = ModoPendientesWeb.UltimaPagina,
            PendientesCopia2 = ModoPendientesWeb.ComoResultado,
            UsaCopia2Web = true,
            Alcance = AlcancePrestaciones.SoloLasMarcadas,
            Examenes = ["EX1", "EX2"],
        });

        Assert.That(
            await ColumnAsync(
                "C1",
                "CONCAT(nombre, '|', sigla, '|', habilitado, '|', selecto, '|', inicial, '|', cupo, '|', alternativa, '|', "
                + "formato, '|', formatoweb, '|', comportamientoweb, '|', grupo, '|', asociado1, '|', asociado2, '|', "
                + "asociado3, '|', asociado50, '|', bloqueo)"),
            Is.EqualTo("Centro Ficticio|1|1|3|100|50|2|3|0|25001|2|EX1|EX2|||0"));
    }

    [Test]
    public async Task ShouldReadBackAndUpdateACenterKeepingOtherColumns()
    {
        await InsertAsync("elementos1L", new
        {
            codigo = "C1", nombre = "Centro Uno", sigla = "0", habilitado = 1, selecto = 2, comportamientoweb = "13010",
            grupo = "1", asociado1 = "EX9", correo = "centro@ejemplo.invalid",
        });

        var center = await _service.GetCentroAsync("C1");

        Assert.Multiple(() =>
        {
            Assert.That(center.Apartado, Is.True);
            Assert.That(center.Selecto, Is.False);
            Assert.That(center.PendientesCopia1, Is.EqualTo(ModoPendientesWeb.PrimeraPagina));
            Assert.That(center.PendientesCopia2, Is.EqualTo(ModoPendientesWeb.ArchivoAparte));
            Assert.That(center.ExcluyeRestrictivos, Is.True);
            Assert.That(center.UsaCopia2Web, Is.False);
            Assert.That(center.Alcance, Is.EqualTo(AlcancePrestaciones.TodasMenosLasMarcadas));
            Assert.That(center.Examenes, Is.EqualTo(new[] { "EX9" }));
        });

        await _service.UpdateCentroAsync(center with { Nombre = "Centro Cambiado", Examenes = [] });

        Assert.That(
            await ColumnAsync("C1", "CONCAT(nombre, '|', comportamientoweb, '|', asociado1, '|', correo)"),
            Is.EqualTo("Centro Cambiado|13010||centro@ejemplo.invalid"));
    }

    [TestCase("", "Nombre", "Falta el código.")]
    [TestCase("123456", "Nombre", "El código admite hasta 5 caracteres.")]
    [TestCase("C1", " ", "Falta el nombre.")]
    public async Task ShouldRejectAnInvalidCenter(string code, string name, string message)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateCentroAsync(new Centro { Codigo = code, Nombre = name }));

        Assert.That(error!.Errors.Select(e => e.Message), Does.Contain(message));
    }

    [Test]
    public async Task ShouldRejectARepeatedCodeOrName()
    {
        await CreateAsync("C1", "Centro Uno");
        await CreateAsync("C2", "Centro Dos");

        await Assert.ThatAsync(
            () => CreateAsync("c1", "Nombre Libre"), Throws.TypeOf<ConflictException>().With.Message.Contains("código"));
        await Assert.ThatAsync(
            () => CreateAsync("C3", "centro uno"), Throws.TypeOf<ConflictException>().With.Message.Contains("nombre"));
        await Assert.ThatAsync(
            () => _service.UpdateCentroAsync(new Centro { Codigo = "C2", Nombre = "Centro Uno" }),
            Throws.TypeOf<ConflictException>().With.Message.Contains("nombre"));
    }

    [Test]
    public async Task ShouldTreatTextAsDataAndNotAsSql()
    {
        const string name = "O'Ficticio'; DELETE FROM elementos1L; --";

        await CreateAsync("C1", name);

        Assert.That((await _service.ListCentrosAsync()).Single().Nombre, Is.EqualTo(name));
    }

    [Test]
    public async Task ShouldDeleteACenterAndFailWhenItDoesNotExist()
    {
        await CreateAsync("C1", "Centro Uno");

        await _service.DeleteCentroAsync("C1");

        Assert.That(await _service.ListCentrosAsync(), Is.Empty);
        await Assert.ThatAsync(() => _service.DeleteCentroAsync("C1"), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldInvalidateTheLookupCacheAfterEachChange()
    {
        await CreateAsync("C1", "Centro Uno");
        Assert.That(await _lookups.GetNameAsync(TipoElemento.Centro, "C1"), Is.EqualTo("Centro Uno"));

        await _service.UpdateCentroAsync(new Centro { Codigo = "C1", Nombre = "Centro Renombrado" });

        Assert.That(await _lookups.GetNameAsync(TipoElemento.Centro, "C1"), Is.EqualTo("Centro Renombrado"));
    }

    [Test]
    public async Task ShouldRenameTheElementAndRefreshItsLabel()
    {
        await InsertAsync("elementosdefL", new { numero = 1, tipo = "E", nombre = "Procedencia", asociados = "Ing" });
        Assert.That(await _lookups.GetElementLabelAsync(1), Is.EqualTo("Procedencia"));

        await _service.UpdateDefinitionAsync(new DefinicionElemento("Centro", "Centros", UsoAsociados.Etiquetas));

        var settings = await _service.GetSettingsAsync();

        Assert.Multiple(async () =>
        {
            Assert.That(
                settings.Definicion,
                Is.EqualTo(new DefinicionElemento("Centro", "Centros", UsoAsociados.Etiquetas)));
            Assert.That(await _lookups.GetElementLabelAsync(1), Is.EqualTo("Centro"));
        });
        await Assert.ThatAsync(
            () => _service.UpdateDefinitionAsync(new DefinicionElemento(" ", "", UsoAsociados.Ingreso)),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldOfferTheReportFormatsAndEnabledExams()
    {
        await InsertAsync("formatosL", new { numero = 0, tipo = "procedencias" });
        await InsertAsync("formatosL", new { numero = 2, tipo = "procedencias" });
        await InsertAsync("formatosL", new { numero = 5, tipo = "otro" });
        await InsertExamAsync("EX1", "Uno", enabled: 1);
        await InsertExamAsync("EX2", "Dos", enabled: 0);

        var settings = await _service.GetSettingsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(settings.Formatos, Is.EqualTo(new[] { 2 }));
            Assert.That(settings.Examenes.Select(e => e.Codigo), Is.EqualTo(new[] { "EX1" }));
        });
    }

    [Test]
    public async Task ShouldChangeTheCodeInOrdersAndGroups()
    {
        await CreateAsync("C1", "Centro Uno");
        await CreateAsync("C2", "Centro Dos");
        await InsertOrderAsync("ordenesL202512", 1, "C1");
        await InsertOrderAsync("ordenesL202607", 2, "C1");
        await InsertOrderAsync("ordenesL202607", 3, "C2");
        await _service.CreateGroupAsync(new AgrupacionCentros { Nombre = "Grupo", Centros = ["C1", "C2"] });

        await _service.ChangeCentroCodeAsync("C1", "C9");

        Assert.Multiple(async () =>
        {
            Assert.That((await _service.GetCentroAsync("C9")).Nombre, Is.EqualTo("Centro Uno"));
            Assert.That(await CenterOfOrderAsync("ordenesL202512", 1), Is.EqualTo("C9"));
            Assert.That(await CenterOfOrderAsync("ordenesL202607", 2), Is.EqualTo("C9"));
            Assert.That(await CenterOfOrderAsync("ordenesL202607", 3), Is.EqualTo("C2"));
            Assert.That((await _service.ListGroupsAsync()).Single().Centros, Is.EqualTo(new[] { "C9", "C2" }));
        });
    }

    [Test]
    public async Task ShouldNotChangeTheCodeToOneInUse()
    {
        await CreateAsync("C1", "Centro Uno");
        await CreateAsync("C2", "Centro Dos");
        await InsertOrderAsync("ordenesL202512", 1, "C1");

        await Assert.ThatAsync(() => _service.ChangeCentroCodeAsync("C1", "C2"), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.ChangeCentroCodeAsync("C1", ""), Throws.TypeOf<ValidationException>());

        Assert.That(await CenterOfOrderAsync("ordenesL202512", 1), Is.EqualTo("C1"));
    }

    [Test]
    public async Task ShouldMergeCentersMovingTheirOrders()
    {
        await CreateAsync("C1", "Centro Uno");
        await CreateAsync("C2", "Centro Dos");
        await CreateAsync("C3", "Centro Tres");
        await InsertOrderAsync("ordenesL202512", 1, "C2");
        await InsertOrderAsync("ordenesL202607", 2, "C3");
        await _service.CreateGroupAsync(new AgrupacionCentros { Nombre = "Grupo", Centros = ["C2", "C1", "C3"] });

        await _service.MergeCentrosAsync("C1", ["C1", "C2", "C3"]);

        Assert.Multiple(async () =>
        {
            Assert.That((await _service.ListCentrosAsync()).Select(c => c.Codigo), Is.EqualTo(new[] { "C1" }));
            Assert.That(await CenterOfOrderAsync("ordenesL202512", 1), Is.EqualTo("C1"));
            Assert.That(await CenterOfOrderAsync("ordenesL202607", 2), Is.EqualTo("C1"));
            Assert.That((await _service.ListGroupsAsync()).Single().Centros, Is.EqualTo(new[] { "C1" }));
        });
    }

    [Test]
    public async Task ShouldNotMergeAMissingCenterOrACenterWithItself()
    {
        await CreateAsync("C1", "Centro Uno");

        await Assert.ThatAsync(() => _service.MergeCentrosAsync("C1", ["C1"]), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.MergeCentrosAsync("C1", ["NO"]), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldManageGroupsWithNumericCodes()
    {
        await InsertAsync("agrupacionesL", new { numero = 1, codigo = "9", nombre = "Nueve", contenido = "A    B    " });
        await InsertAsync("agrupacionesL", new { numero = 1, codigo = "10", nombre = "Diez" });
        await InsertAsync("agrupacionesL", new { numero = 2, codigo = "50", nombre = "De otro tipo" });

        var code = await _service.CreateGroupAsync(
            new AgrupacionCentros { Nombre = "Once", Cupos = "20", Ubicacion = "carpeta", Centros = ["C1", "C2"] });

        Assert.Multiple(async () =>
        {
            Assert.That(code, Is.EqualTo("11"));
            Assert.That(
                await ScalarAsync<string>("SELECT contenido FROM [dbo].[agrupacionesL] WHERE codigo = '11'"),
                Is.EqualTo("C1   C2   "));
            Assert.That(
                (await _service.ListGroupsAsync()).Single(g => g.Codigo == "9").Centros,
                Is.EqualTo(new[] { "A", "B" }));
        });

        await _service.UpdateGroupAsync(new AgrupacionCentros { Codigo = code, Nombre = "Cambiado" });
        await _service.DeleteGroupAsync("9");

        Assert.That((await _service.ListGroupsAsync()).Select(g => g.Nombre), Is.EqualTo(new[] { "Cambiado", "Diez" }));
        await Assert.ThatAsync(() => _service.DeleteGroupAsync("50"), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldRejectAGroupWithTooManyCenters()
    {
        var centers = Enumerable.Range(1, 31).Select(i => $"C{i}").ToList();

        await Assert.ThatAsync(
            () => _service.CreateGroupAsync(new AgrupacionCentros { Nombre = "Grande", Centros = centers }),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldRequireTheElementPermission()
    {
        SignIn(Permission.Usuarios);

        await Assert.ThatAsync(() => _service.ListCentrosAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => CreateAsync("C1", "Centro"), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteGroupAsync("1"), Throws.TypeOf<ForbiddenAccessException>());
    }

    private Task CreateAsync(string code, string name)
    {
        return _service.CreateCentroAsync(new Centro { Codigo = code, Nombre = name, Habilitado = true });
    }

    private static Task<string?> ColumnAsync(string code, string expression)
    {
        return ScalarAsync<string>($"SELECT {expression} FROM [dbo].[elementos1L] WHERE codigo = @code", new { code });
    }

    private static Task InsertExamAsync(string code, string name, int enabled)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code, nombre = name, compacto = name, habilitado = enabled, estadistica = "", rango = "",
            seleccion = "", integral = 0, restringidosel = 0, restringidores = 0, restringidoimp = 0,
            restringidoest = 0, restringidoweb = 0,
        });
    }

    private static Task InsertOrderAsync(string table, long unico, string center)
    {
        return InsertAsync(table, new { orden = unico, unico, elemento1 = center });
    }

    private static Task<string?> CenterOfOrderAsync(string table, long unico)
    {
        return ScalarAsync<string>($"SELECT elemento1 FROM [dbo].[{table}] WHERE unico = @unico", new { unico });
    }

    private void SignIn(Permission permission)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)permission - 1] = '1';

        var user = new Usuario { Codigo = "U1", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
