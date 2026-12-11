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

/// <summary>Formatos de comprobantes, inventados sobre la base efímera.</summary>
[TestFixture]
public class FormatoComprobanteServiceTests : LabDatabaseFixture
{
    private const string DataFormat = "cursiva   verdana   100|normal    verdana   10010H";
    private const string TextFormat = "negrita   Arial     1210";

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

    private CurrentSession _session = null!;
    private FormatoComprobanteService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.FormatosRecibos);

        var data = await WithServiceAsync((IFormatoComprobanteData d) => Task.FromResult(d));
        _service = new FormatoComprobanteService(
            data, new AuthorizationService(_session), _session, new ElementoComprobanteValidator(),
            new ConfiguracionComprobanteValidator(), NullLogger<FormatoComprobanteService>.Instance);

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0, recibo1 = "50|0",
        });

        foreach (var set in new[] { 0, 1 })
        {
            await InsertElementAsync(set, 41, "I", "50");
            await InsertElementAsync(set, 42, "R", DataFormat);
            await InsertElementAsync(set, 56, "T", TextFormat);
            await InsertElementAsync(set, 66, "D", DataFormat);
            await InsertElementAsync(set, 71, "L", "3000.5C");
        }
    }

    [Test]
    public async Task ShouldRequireModulePermission()
    {
        SignIn(Permission.FormatosEtiquetas);

        await Assert.ThatAsync(() => _service.GetSourcesAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetAsync(0), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveAsync(0, new FormatoComprobante([], new())), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetImageAsync(1), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldReadEveryKindOfElement()
    {
        var format = await _service.GetAsync(1);

        Assert.That(format.Elementos.Select(e => e.Tipo), Is.EqualTo(new[] { "I", "R", "T", "D", "L" }));
        Assert.That(format.Elementos[0].Escala, Is.EqualTo(50));
        Assert.That(format.Elementos[2].Letra.Centrado, Is.True);
        Assert.That(format.Elementos[3].Lineas, Is.EqualTo(5));
        Assert.That(
            (format.Elementos[4].Ancho, format.Elementos[4].Grosor, format.Elementos[4].Punteada),
            Is.EqualTo((300, "0.5", false)));
        Assert.That(format.Configuracion, Is.EqualTo(new ConfiguracionComprobante { LineasPorPagina = 50 }));
    }

    [Test]
    public async Task ShouldSaveOnlyTheChosenReceiptWithTheLegacyStrings()
    {
        var format = await _service.GetAsync(1);

        await _service.SaveAsync(1, new FormatoComprobante(
            [
                format.Elementos[3] with { Habilitado = 3, Numero = 7, Lineas = 12, Contenido = "O'Prueba" },
                format.Elementos[4] with { Habilitado = 1, Ancho = 45, Grosor = "1.5", Punteada = true },
            ],
            new ConfiguracionComprobante { LineasPorPagina = 40, PosicionSegundaCopia = 420 }));

        Assert.That(await TextAsync("formato", 1, 71), Is.EqualTo("0451.5P"));
        Assert.That(await TextAsync("formato", 1, 66), Is.EqualTo(DataFormat));
        Assert.That(await TextAsync("contenido", 1, 66), Is.EqualTo("O'Prueba"));
        Assert.That(
            await ScalarAsync<int>("SELECT lineas * 100 + numero FROM elementosinfL WHERE conjunto = 1 AND elemento = 66"),
            Is.EqualTo(1207));
        Assert.That(await TextAsync("formato", 0, 71), Is.EqualTo("3000.5C"));
        Assert.That(await ScalarAsync<string>("SELECT recibo1 FROM parametrosgloL"), Is.EqualTo("50|0|40|420"));
    }

    [Test]
    public async Task ShouldRejectInvalidChangesWithoutSaving()
    {
        var format = await _service.GetAsync(0);
        var line = format.Elementos[4];

        ElementoComprobante[] invalid =
        [
            line with { Grosor = "9.9" },
            line with { PosicionX = 11 },
            line with { PosicionY = 24 },
            format.Elementos[1] with { Contenido = new string('x', 51) },
        ];

        foreach (var element in invalid)
        {
            await Assert.ThatAsync(
                () => _service.SaveAsync(0, format with { Elementos = [element] }),
                Throws.TypeOf<ValidationException>());
        }

        await Assert.ThatAsync(
            () => _service.SaveAsync(
                0, new FormatoComprobante([], new ConfiguracionComprobante { LineasPorPagina = 1000 })),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.GetAsync(2), Throws.TypeOf<ValidationException>());
        Assert.That(await TextAsync("formato", 0, 71), Is.EqualTo("3000.5C"));
        Assert.That(await ScalarAsync<string>("SELECT recibo1 FROM parametrosgloL"), Is.EqualTo("50|0"));
    }

    [Test]
    public async Task ShouldKeepASingleLogoAndItsId()
    {
        var format = await _service.GetAsync(0);

        await _service.SaveAsync(0, format, Png);

        var location = await TextAsync("ubicacion", 0, 41);
        var id = (await _service.GetAsync(0)).Elementos[0].ImagenId;
        Assert.That(location, Is.EqualTo("#1"));
        Assert.That(await _service.GetImageAsync(id!.Value), Is.EqualTo(Png));

        byte[] replacement = [.. Png, 4];
        await _service.SaveAsync(1, await _service.GetAsync(1), replacement);

        Assert.That(await TextAsync("ubicacion", 1, 41), Is.EqualTo(location));
        Assert.That(await _service.GetImageAsync(id.Value), Is.EqualTo(replacement));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM imagenesL WHERE tipo = 'recibo'"), Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldRejectFilesThatAreNotImages()
    {
        var format = await _service.GetAsync(0);

        await Assert.ThatAsync(
            () => _service.SaveAsync(0, format, [1, 2, 3]), Throws.TypeOf<ValidationException>());

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM imagenesL"), Is.Zero);
    }

    [Test]
    public async Task ShouldSeparateOrderAndDetailSources()
    {
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Orden", listado = 10 });
        await InsertAsync("elementosdefL", new { numero = 2, nombre = "Examen", listado = 11 });
        await InsertAsync("elementosdefL", new { numero = 3, nombre = "Valor", listado = 12 });

        var sources = await _service.GetSourcesAsync();

        Assert.That(sources.Orden.Select(s => s.Numero), Is.EqualTo(new[] { 1 }));
        Assert.That(sources.Examen.Select(s => s.Numero), Is.EqualTo(new[] { 2, 3 }));
    }

    [TestCase(0, "50|0", 50, 0)]
    [TestCase(1, "45|7", 45, 7)]
    [TestCase(1, "45|7|60|300", 60, 300)]
    [TestCase(0, null, 50, 0)]
    public void ShouldReadReceiptSettings(int receipt, string? text, int lines, int secondCopy)
    {
        Assert.That(
            ConfiguracionComprobante.Leer(receipt, text),
            Is.EqualTo(new ConfiguracionComprobante { LineasPorPagina = lines, PosicionSegundaCopia = secondCopy }));
    }

    private static Task<string?> TextAsync(string column, int set, int element)
    {
        return ScalarAsync<string>(
            $"SELECT {column} FROM elementosinfL WHERE seccion = 'R' AND conjunto = @set AND elemento = @element",
            new { set, element });
    }

    private static Task InsertElementAsync(int set, int element, string type, string format)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = set, seccion = "R", elemento = element, tipo = type, nombre = "elemento" + element,
            posicionx = 1, posiciony = 1, ajustex = 0, ajustey = 0, habilitado = 0, formato = format,
            contenido = "", numero = 0, ubicacion = "", lineas = 5,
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
