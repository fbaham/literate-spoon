using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Application.Features.Formatos.Services;
using AliquaLab.Application.Features.Formatos.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Formatos;

/// <summary>Formatos de hojas de trabajo inventados sobre la base efímera.</summary>
[TestFixture]
public class FormatoPlanillaServiceTests : LabDatabaseFixture
{
    private const string DataFormat = "cursiva   verdana   100|normal    verdana   10110V";
    private const string TextFormat = "negrita   Arial     1210";
    private const string LineFormat = "Punteada300001";

    private CurrentSession _session = null!;
    private FormatoPlanillaService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.FormatosPlanillas);

        var data = await WithServiceAsync((IFormatoHojaData d) => Task.FromResult(d));
        _service = new FormatoPlanillaService(
            data, new AuthorizationService(_session), _session, new ElementoHojaValidator(),
            new ConfiguracionPlanillaValidator(), NullLogger<FormatoPlanillaService>.Instance);

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0, hoja1 = "54|2|C|H", hoja2 = "50|1|A", listado1 = "54|1|12",
        });
    }

    [Test]
    public async Task ShouldRequireModulePermission()
    {
        SignIn(Permission.FormatosListados);

        await Assert.ThatAsync(() => _service.GetSourcesAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.GetAsync(HojaImpresa.PlanillaFormato1), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(HojaImpresa.PlanillaFormato1, new FormatoPlanilla([], new())),
            Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldReadEachSheetFromItsSetAndSettingsColumn()
    {
        await InsertElementAsync(1, 1, "R", DataFormat);
        await InsertElementAsync(0, 14, "T", TextFormat);
        await InsertElementAsync(0, 16, "L", LineFormat);
        await InsertAsync("elementosdefL", new { numero = 5, nombre = "Médico Ficticio", listado = 10 });
        await InsertAsync("elementosdefL", new { numero = 38, nombre = "Examen Ficticio", listado = 11 });
        await InsertAsync("elementosdefL", new { numero = 7, nombre = "Oculto", listado = 0 });

        var first = await _service.GetAsync(HojaImpresa.PlanillaFormato1);
        var second = await _service.GetAsync(HojaImpresa.PlanillaFormato2);
        var sources = await _service.GetSourcesAsync();

        Assert.That(sources.Orden, Is.EqualTo(new[] { new OrigenCampo(5, "Médico Ficticio") }));
        Assert.That(sources.Examen, Is.EqualTo(new[] { new OrigenCampo(38, "Examen Ficticio") }));
        var field = first.Elementos.Single();
        Assert.That(field.Letra, Is.EqualTo(new EstiloTexto { Estilo = "cursiva", Fuente = "verdana", Tamano = 10 }));
        Assert.That(field.LetraValor.Subrayado, Is.True);
        Assert.That((field.Separacion, field.UbicacionValor), Is.EqualTo((10, "V")));
        Assert.That(second.Elementos.Select(e => e.Elemento), Is.EqualTo(new[] { 14, 16 }));
        Assert.That(second.Elementos[0].Letra.Centrado, Is.True);
        var line = second.Elementos[1];
        Assert.That((line.TipoLinea, line.Ancho, line.Alto), Is.EqualTo(("Punteada", 300, 1)));
        Assert.That(
            first.Configuracion,
            Is.EqualTo(new ConfiguracionPlanilla { LineasPorPagina = 54, SeparacionOrdenes = 2, FormatoPropio = true }));
        Assert.That(
            second.Configuracion,
            Is.EqualTo(new ConfiguracionPlanilla { PosicionesContinuas = false }));
    }

    [Test]
    public async Task ShouldWriteLegacyFormatsOnlyOnTheChosenSheet()
    {
        await InsertElementAsync(1, 1, "R", DataFormat);
        await InsertElementAsync(1, 14, "T", TextFormat);
        await InsertElementAsync(1, 16, "L", LineFormat);
        await InsertElementAsync(0, 1, "R", DataFormat);
        var format = await _service.GetAsync(HojaImpresa.PlanillaFormato1);

        await _service.SaveAsync(
            HojaImpresa.PlanillaFormato1,
            new FormatoPlanilla(
                [.. format.Elementos.Select(e => e with { AjusteX = 3 })],
                format.Configuracion with { LineasPorPagina = 40 }));

        Assert.That(await FormatOfAsync(1, 1), Is.EqualTo(DataFormat));
        Assert.That(await FormatOfAsync(1, 14), Is.EqualTo(TextFormat));
        Assert.That(await FormatOfAsync(1, 16), Is.EqualTo(LineFormat));
        Assert.That(
            await ScalarAsync<int>("SELECT SUM(ajustex) FROM elementosinfL WHERE conjunto = 0"), Is.Zero);
        Assert.That(await ScalarAsync<string>("SELECT hoja1 FROM parametrosgloL"), Is.EqualTo("40|2|C|H"));
        Assert.That(await ScalarAsync<string>("SELECT hoja2 FROM parametrosgloL"), Is.EqualTo("50|1|A"));
    }

    [Test]
    public async Task ShouldNotRewriteWhatDidNotChange()
    {
        await InsertElementAsync(0, 1, "R", "");

        await _service.SaveAsync(
            HojaImpresa.PlanillaFormato2, await _service.GetAsync(HojaImpresa.PlanillaFormato2));

        Assert.That(await FormatOfAsync(0, 1), Is.Empty);
        Assert.That(await ScalarAsync<string>("SELECT hoja2 FROM parametrosgloL"), Is.EqualTo("50|1|A"));
    }

    [TestCase(HojaImpresa.PlanillaFormato1, 1, 10, 3, true)]
    [TestCase(HojaImpresa.PlanillaFormato1, 1, 1, 4, false)]
    [TestCase(HojaImpresa.PlanillaFormato1, 18, 1, 3, false)]
    [TestCase(HojaImpresa.PlanillaFormato1, 14, 10, 9, true)]
    [TestCase(HojaImpresa.PlanillaFormato2, 1, 3, 9, true)]
    [TestCase(HojaImpresa.PlanillaFormato2, 1, 4, 1, false)]
    [TestCase(HojaImpresa.PlanillaFormato2, 17, 3, 1, false)]
    [TestCase(HojaImpresa.PlanillaFormato2, 17, 4, 1, true)]
    public async Task ShouldKeepMovedElementsInTheirZone(
        HojaImpresa sheet, int element, int column, int row, bool accepted)
    {
        await InsertElementAsync(sheet == HojaImpresa.PlanillaFormato1 ? 1 : 0, element, "R", DataFormat);
        var format = await _service.GetAsync(sheet);
        var moved = format with { Elementos = [format.Elementos[0] with { PosicionX = column, PosicionY = row }] };

        await Assert.ThatAsync(
            () => _service.SaveAsync(sheet, moved),
            accepted ? Throws.Nothing : Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldAllowEditingAnElementThatWasNeverPlaced()
    {
        // Posición inicial del legacy (8, 9), fuera de la zona del elemento.
        await InsertElementAsync(0, 1, "R", DataFormat, column: 8, row: 9);
        var format = await _service.GetAsync(HojaImpresa.PlanillaFormato2);

        await _service.SaveAsync(
            HojaImpresa.PlanillaFormato2, format with { Elementos = [format.Elementos[0] with { Habilitado = 3 }] });

        Assert.That(await ScalarAsync<int>("SELECT habilitado FROM elementosinfL"), Is.EqualTo(3));
    }

    [Test]
    public async Task ShouldRejectInvalidChangesWithoutSavingAny()
    {
        await InsertElementAsync(1, 1, "R", DataFormat);
        await InsertElementAsync(1, 14, "T", TextFormat);
        var format = await _service.GetAsync(HojaImpresa.PlanillaFormato1);
        var changed = format.Elementos[0] with { AjusteX = 1 };

        await Assert.ThatAsync(
            () => _service.SaveAsync(
                HojaImpresa.PlanillaFormato1,
                format with { Elementos = [changed, format.Elementos[1] with { Habilitado = 2 }] }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(
                HojaImpresa.PlanillaFormato1,
                new FormatoPlanilla([changed], format.Configuracion with { LineasPorPagina = 0 })),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(
                HojaImpresa.PlanillaFormato1, format with { Elementos = [changed with { Elemento = 99 }] }),
            Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.GetAsync(HojaImpresa.Listado), Throws.TypeOf<ValidationException>());

        Assert.That(await ScalarAsync<int>("SELECT SUM(ajustex) FROM elementosinfL"), Is.Zero);
        Assert.That(await ScalarAsync<string>("SELECT hoja1 FROM parametrosgloL"), Is.EqualTo("54|2|C|H"));
    }

    [Test]
    public async Task ShouldRollBackElementsWhenThereAreNoGlobalSettings()
    {
        await ExecuteAsync("DELETE FROM parametrosgloL");
        await InsertElementAsync(1, 1, "R", DataFormat);
        var format = await _service.GetAsync(HojaImpresa.PlanillaFormato1);

        await Assert.ThatAsync(
            () => _service.SaveAsync(
                HojaImpresa.PlanillaFormato1,
                new FormatoPlanilla(
                    [format.Elementos[0] with { AjusteX = 1 }],
                    format.Configuracion with { LineasPorPagina = 40 })),
            Throws.TypeOf<NotFoundException>());

        Assert.That(await ScalarAsync<int>("SELECT ajustex FROM elementosinfL"), Is.Zero);
    }

    private static Task InsertElementAsync(
        int set, int element, string type, string format, int column = 1, int row = 1)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = set, seccion = "H", elemento = element, tipo = type, nombre = "elemento" + element,
            posicionx = column, posiciony = row, ajustex = 0, ajustey = 0, habilitado = 0, formato = format,
            contenido = "", numero = 0,
        });
    }

    private static Task<string?> FormatOfAsync(int set, int element)
    {
        return ScalarAsync<string>(
            "SELECT formato FROM elementosinfL WHERE conjunto = @set AND elemento = @element", new { set, element });
    }

    private void SignIn(Permission permission)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)permission - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
