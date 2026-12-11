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

/// <summary>Formato del listado resumen, inventado sobre la base efímera.</summary>
[TestFixture]
public class FormatoListadoServiceTests : LabDatabaseFixture
{
    private const string DataFormat = "cursiva   verdana   100|normal    verdana   10010H";

    private CurrentSession _session = null!;
    private FormatoListadoService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.FormatosListados);

        var data = await WithServiceAsync((IFormatoHojaData d) => Task.FromResult(d));
        _service = new FormatoListadoService(
            data, new AuthorizationService(_session), _session, new ElementoHojaValidator(),
            new ConfiguracionListadoValidator(), NullLogger<FormatoListadoService>.Instance);

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0, hoja1 = "54|2|C", listado1 = "54|1",
        });
    }

    [Test]
    public async Task ShouldRequireModulePermission()
    {
        SignIn(Permission.FormatosPlanillas);

        await Assert.ThatAsync(() => _service.GetSourcesAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(new FormatoListado([], new())), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldReadOnlyListElementsAndDefaultMissingSettings()
    {
        await InsertElementAsync("L", 21);
        await InsertElementAsync("H", 1);

        var format = await _service.GetAsync();

        Assert.That(format.Elementos.Select(e => e.Elemento), Is.EqualTo(new[] { 21 }));
        Assert.That(
            format.Configuracion,
            Is.EqualTo(new ConfiguracionListado { LineasPorPagina = 54, SeparacionPacientes = 1, AltoLinea = 12 }));
    }

    [Test]
    public async Task ShouldSaveElementsAndSettings()
    {
        await InsertElementAsync("L", 21);
        await InsertElementAsync("H", 21);
        var format = await _service.GetAsync();

        await _service.SaveAsync(new FormatoListado(
            [format.Elementos[0] with { Habilitado = 3, Contenido = "Nombre:", Numero = 5, PosicionX = 2 }],
            format.Configuracion with { Titulo = "Listado de O'Prueba", AltoLinea = 14 }));

        Assert.That(
            await ScalarAsync<string>("SELECT listado1 FROM parametrosgloL"),
            Is.EqualTo("54|1|14|Listado de O'Prueba"));
        Assert.That(await ScalarAsync<string>("SELECT hoja1 FROM parametrosgloL"), Is.EqualTo("54|2|C"));
        var saved = (await _service.GetAsync()).Elementos.Single();
        Assert.That((saved.Habilitado, saved.Contenido, saved.Numero, saved.PosicionX),
            Is.EqualTo((3, "Nombre:", 5, 2)));
        Assert.That(
            await ScalarAsync<int>("SELECT habilitado FROM elementosinfL WHERE seccion = 'H'"), Is.Zero);
    }

    [TestCase("Con | separador", 12)]
    [TestCase("", 0)]
    public async Task ShouldRejectInvalidSettings(string title, int lineHeight)
    {
        var format = await _service.GetAsync();

        await Assert.ThatAsync(
            () => _service.SaveAsync(
                format with { Configuracion = format.Configuracion with { Titulo = title, AltoLinea = lineHeight } }),
            Throws.TypeOf<ValidationException>());

        Assert.That(await ScalarAsync<string>("SELECT listado1 FROM parametrosgloL"), Is.EqualTo("54|1"));
    }

    [Test]
    public async Task ShouldRejectLongLabelsAndDetailAboveItsZone()
    {
        await InsertElementAsync("L", 38);
        var format = await _service.GetAsync();
        var element = format.Elementos[0];

        await Assert.ThatAsync(
            () => _service.SaveAsync(format with { Elementos = [element with { Contenido = new string('x', 51) }] }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(format with { Elementos = [element with { PosicionY = 3 }] }),
            Throws.TypeOf<ValidationException>());
    }

    private static Task InsertElementAsync(string section, int element)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = 0, seccion = section, elemento = element, tipo = "R", nombre = "elemento" + element,
            posicionx = 1, posiciony = 1, ajustex = 0, ajustey = 0, habilitado = 0, formato = DataFormat,
            contenido = "", numero = 0,
        });
    }

    private void SignIn(Permission permission)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)permission - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
