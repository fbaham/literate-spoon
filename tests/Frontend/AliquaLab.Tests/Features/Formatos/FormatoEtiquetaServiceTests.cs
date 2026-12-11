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

/// <summary>Formatos de etiquetas, inventados sobre la base efímera.</summary>
[TestFixture]
public class FormatoEtiquetaServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private FormatoEtiquetaService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.FormatosEtiquetas);

        var data = await WithServiceAsync((IFormatoEtiquetaData d) => Task.FromResult(d));
        _service = new FormatoEtiquetaService(
            data, new AuthorizationService(_session), _session, new ElementoEtiquetaValidator(),
            NullLogger<FormatoEtiquetaService>.Instance);
    }

    [Test]
    public async Task ShouldRequireModulePermission()
    {
        SignIn(Permission.FormatosRecibos);

        await Assert.ThatAsync(() => _service.GetOptionsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetAsync(1), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.CreateAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.CopyAsync(1, 2), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(4), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.SaveAsync(1, []), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetStationsAsync(1), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldCreateFormatWithTenHiddenElements()
    {
        var first = await _service.CreateAsync();
        var second = await _service.CreateAsync();

        Assert.That((first, second), Is.EqualTo((1, 2)));
        var elements = await _service.GetAsync(second);
        Assert.That(elements.Select(e => e.Elemento), Is.EqualTo(Enumerable.Range(10, 10)));
        Assert.That(elements.Select(e => e.Tipo), Is.EqualTo(new[] { "C" }.Concat(Enumerable.Repeat("T", 9))));
        Assert.That(elements.Any(e => e.Visible), Is.False);
        Assert.That(
            (elements[0].GrosorX, elements[0].Legible, elements[0].Altura, elements[0].Largo),
            Is.EqualTo((2, true, 80, 8)));
        Assert.That((elements[1].GrosorX, elements[1].GrosorY, elements[1].Largo), Is.EqualTo((2, 1, 20)));
        Assert.That((await _service.GetOptionsAsync()).Formatos, Is.EqualTo(new[] { 1, 2 }));
    }

    [Test]
    public async Task ShouldSaveWithTheStringsThePrinterReads()
    {
        var format = await _service.CreateAsync();
        var elements = await _service.GetAsync(format);

        await _service.SaveAsync(format,
        [
            elements[0] with { Visible = true, PosicionX = 30, PosicionY = 40, GrosorX = 3, Altura = 60, Largo = 10 },
            elements[1] with { Visible = true, Dato = 31, Orientacion = 3, GrosorX = 1, GrosorY = 2, Largo = 5 },
            elements[2],
        ]);

        Assert.That(
            await ScalarAsync<string>("SELECT formato FROM elementosinfL WHERE elemento = 0"), Is.EqualTo("3106010"));
        Assert.That(
            await ScalarAsync<string>("SELECT formato FROM elementosinfL WHERE elemento = 1"), Is.EqualTo("31205"));
        var printed = await WithServiceAsync((ILabelData d) => d.GetElementsAsync(format));
        Assert.That(printed[0], Is.EqualTo(new LabelElement(0, 0, true, "C", "3106010", 30, 40)));
        Assert.That((printed[1].Number, printed[1].Enabled), Is.EqualTo((31, true)));
    }

    [Test]
    public async Task ShouldRejectInvalidElementsWithoutSaving()
    {
        var format = await _service.CreateAsync();
        var elements = await _service.GetAsync(format);

        ElementoEtiqueta[] invalid =
        [
            elements[0] with { Altura = 0 },
            elements[1] with { Orientacion = 2 },
            elements[1] with { Largo = 100 },
            elements[1] with { PosicionX = 901 },
            elements[1] with { PosicionY = 311 },
        ];

        foreach (var element in invalid)
        {
            await Assert.ThatAsync(
                () => _service.SaveAsync(format, [elements[2] with { Visible = true }, element]),
                Throws.TypeOf<ValidationException>());
        }

        await Assert.ThatAsync(
            () => _service.SaveAsync(format, [elements[1] with { Elemento = 99 }]),
            Throws.TypeOf<NotFoundException>());
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosinfL WHERE habilitado = 1"), Is.Zero);
    }

    [Test]
    public async Task ShouldCopyOneFormatOverAnother()
    {
        var source = await _service.CreateAsync();
        var target = await _service.CreateAsync();
        var elements = await _service.GetAsync(source);
        await _service.SaveAsync(source, [elements[3] with { Visible = true, Dato = 27, PosicionX = 200 }]);

        await _service.CopyAsync(source, target);

        var copied = (await _service.GetAsync(target))[3];
        Assert.That((copied.Elemento, copied.Visible, copied.Dato, copied.PosicionX), Is.EqualTo((13, true, 27, 200)));
        await Assert.ThatAsync(() => _service.CopyAsync(source, source), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.CopyAsync(source, 9), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldDeleteOnlyUnusedAddedFormats()
    {
        for (var i = 0; i < 5; i++)
        {
            await _service.CreateAsync();
        }

        await InsertAsync("parametroslocL", new
        {
            estacion = "07", formato = 4, puerto2 = "", historico = 0, @virtual = "", nombre = "EQUIPO-PRUEBA",
        });

        await Assert.ThatAsync(() => _service.DeleteAsync(3), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(4), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(9), Throws.TypeOf<NotFoundException>());
        Assert.That(await _service.GetStationsAsync(4), Is.EqualTo(new[] { "07" }));

        await _service.DeleteAsync(5);

        Assert.That((await _service.GetOptionsAsync()).Formatos, Is.EqualTo(new[] { 1, 2, 3, 4 }));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosinfL"), Is.EqualTo(40));
    }

    [Test]
    public async Task ShouldOfferOnlyBarcodeSources()
    {
        await InsertAsync("elementosdefL", new { numero = 31, nombre = "Nombre Ficticio", barra = 1 });
        await InsertAsync("elementosdefL", new { numero = 5, nombre = "Otro", barra = 0 });

        Assert.That(
            (await _service.GetOptionsAsync()).Datos, Is.EqualTo(new[] { new OrigenCampo(31, "Nombre Ficticio") }));
    }

    private void SignIn(Permission permission)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)permission - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
