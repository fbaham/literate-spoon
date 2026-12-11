using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Definiciones;

/// <summary>Registros y exámenes inventados.</summary>
[TestFixture]
public class ConstituyentesServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private ConstituyentesService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.Elemento2, Permission.Elemento3, Permission.Elemento4, Permission.TiposMuestra);

        var data = await WithServiceAsync((IDefinicionesData d) => Task.FromResult(d));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();
        _service = new ConstituyentesService(
            data,
            lookups,
            _session,
            new AuthorizationService(_session),
            new ElementoDetalleValidator(),
            new DefinicionElementoValidator(),
            NullLogger<ConstituyentesService>.Instance);
    }

    [Test]
    public async Task ShouldStoreASampleTypeUsingTheNameAsCompact()
    {
        await _service.CreateAsync(
            GrupoElemento.TipoMuestra, new ElementoDetalle { Codigo = "S1", Nombre = "Sangre Ficticia", Sigla = "SF" });

        Assert.That(
            await ColumnAsync(17, "S1", "CONCAT(nombre, '|', sigla, '|', compacto, '|', ISNULL(CAST(habilitado AS nvarchar(5)), 'null'))"),
            Is.EqualTo("Sangre Ficticia|SF|Sangre Ficticia|null"));
        Assert.That((await _service.GetAsync(GrupoElemento.TipoMuestra, "S1")).Sigla, Is.EqualTo("SF"));
    }

    [Test]
    public async Task ShouldStoreASectionWithItsFormatKeepingOtherColumns()
    {
        await _service.CreateAsync(
            GrupoElemento.Seccion,
            new ElementoDetalle { Codigo = "H", Nombre = "Hematologia", Habilitado = true, Selecto = true, Formato = 3 });
        await ExecuteAsync("UPDATE elementosdetL SET base = 'conservar' WHERE numero = 2");

        var section = await _service.GetAsync(GrupoElemento.Seccion, "H");
        Assert.That(section.Formato, Is.EqualTo(3));

        await _service.UpdateAsync(GrupoElemento.Seccion, section with { Formato = 0, Selecto = false });

        Assert.That(
            await ColumnAsync(2, "H", "CONCAT(habilitado, '|', selecto, '|', formato, '|', sigla, '|', base)"),
            Is.EqualTo("1|0|0||conservar"));
    }

    [Test]
    public async Task ShouldStoreATubeLabelWithTheLegacyCodes()
    {
        var tube = new RotulacionTubo
        {
            Tamano = TamanoEtiqueta.Compacto,
            Etiquetas = 2,
            Posicion = PosicionValorId.Sufijo,
            Codificacion = CodificacionTubo.Code39,
            Especifico = ContenidoEspecifico.NombreCodificado,
            Tipo = MaterialTubo.Otro,
            Digitos = 10,
        };

        await _service.CreateAsync(
            GrupoElemento.Categoria,
            new ElementoDetalle { Codigo = "7", Nombre = "Tubo", Habilitado = true, Rotulacion = tube });

        Assert.That(
            await ColumnAsync(4, "7", "CONCAT(inicial, '|', cupo, '|', formato, '|', alternativa, '|', base, '|', sigla, '|', grupo)"),
            Is.EqualTo("2|2|1|3|3|9|10"));
        Assert.That((await _service.GetAsync(GrupoElemento.Categoria, "7")).Rotulacion, Is.EqualTo(tube));
    }

    [Test]
    public async Task ShouldReadAnIncompleteCategoryWithDefaults()
    {
        await InsertAsync("elementosdetL", new { numero = 4, codigo = "1", nombre = "Antigua" });

        Assert.That(
            (await _service.GetAsync(GrupoElemento.Categoria, "1")).Rotulacion,
            Is.EqualTo(new RotulacionTubo()));
    }

    [Test]
    public async Task ShouldRejectInvalidData()
    {
        await Assert.ThatAsync(
            () => _service.CreateAsync(GrupoElemento.Categoria, new ElementoDetalle { Codigo = "123", Nombre = "Largo" }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.CreateAsync(
                GrupoElemento.Categoria,
                new ElementoDetalle { Codigo = "1", Nombre = "Tubo", Rotulacion = new RotulacionTubo { Digitos = 5 } }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.CreateAsync(
                GrupoElemento.TipoMuestra, new ElementoDetalle { Codigo = "1", Nombre = "Muestra", Sigla = "LARGA1" }),
            Throws.TypeOf<ValidationException>());
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL"), Is.Zero);
    }

    [Test]
    public async Task ShouldRenameAGroupKeepingItsAssociation()
    {
        await InsertAsync("elementosdefL", new { numero = 2, tipo = "E", nombre = "Seccion", asociados = "Ing" });

        await _service.RenameGroupAsync(GrupoElemento.Seccion, " Area ", "Areas");

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(nombre, '|', plural, '|', asociados) FROM elementosdefL"),
            Is.EqualTo("Area|Areas|Ing"));
        Assert.That(
            (await _service.GetSettingsAsync()).Grupos.Single(g => g.Grupo == GrupoElemento.Seccion).Plural,
            Is.EqualTo("Areas"));
        await Assert.ThatAsync(
            () => _service.RenameGroupAsync(GrupoElemento.TipoMuestra, "Otro", ""), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldDeleteAndListTheExamsOfACategory()
    {
        await _service.CreateAsync(GrupoElemento.Categoria, new ElementoDetalle { Codigo = "1", Nombre = "Tubo" });
        await InsertExamAsync("E2", "Beta", "1");
        await InsertExamAsync("E1", "Alfa", "1");
        await InsertExamAsync("E3", "Otra", "2");

        Assert.That(await _service.GetExamsOfCategoryAsync("1"), Is.EqualTo(new[] { "Alfa", "Beta" }));

        await _service.DeleteAsync(GrupoElemento.Categoria, "1");

        Assert.That(await _service.ListAsync(GrupoElemento.Categoria), Is.Empty);
    }

    [Test]
    public async Task ShouldRequireThePermissionOfEachGroup()
    {
        SignIn(Permission.TiposMuestra);

        Assert.That(
            (await _service.GetSettingsAsync()).Grupos.Select(g => g.Grupo),
            Is.EqualTo(new[] { GrupoElemento.TipoMuestra }));
        await Assert.ThatAsync(() => _service.ListAsync(GrupoElemento.Seccion), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.DeleteAsync(GrupoElemento.Categoria, "1"), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.ListAsync(GrupoElemento.Medico), Throws.TypeOf<ForbiddenAccessException>());
    }

    private static Task<string?> ColumnAsync(int number, string code, string expression)
    {
        return ScalarAsync<string>(
            $"SELECT {expression} FROM [dbo].[elementosdetL] WHERE numero = @number AND codigo = @code",
            new { number, code });
    }

    private static Task InsertExamAsync(string code, string name, string category)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code, nombre = name, compacto = name, categoria = category, estadistica = "", rango = "",
            seleccion = "", integral = 0, restringidosel = 0, restringidores = 0, restringidoimp = 0,
            restringidoest = 0, restringidoweb = 0,
        });
    }

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U1", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
