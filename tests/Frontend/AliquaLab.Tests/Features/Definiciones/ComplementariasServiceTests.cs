using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Definiciones;

/// <summary>Registros, exámenes y órdenes inventados sobre la base efímera.</summary>
[TestFixture]
public class ComplementariasServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private ComplementariasService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.Elemento8, Permission.Elemento9, Permission.Elemento10, Permission.Elemento16);

        var data = await WithServiceAsync((IDefinicionesData d) => Task.FromResult(d));
        var tables = await WithServiceAsync((IMonthlyTableResolver r) => Task.FromResult(r));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();
        _service = new ComplementariasService(
            data,
            tables,
            lookups,
            _session,
            new AuthorizationService(_session),
            new ElementoDetalleValidator(),
            new DefinicionComplementariaValidator(),
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<ComplementariasService>.Instance);
    }

    [Test]
    public async Task ShouldStoreTheDefinitionWithItsMandatoryExam()
    {
        await InsertAsync("elementosdefL", new { numero = 8, nombre = "Origen" });
        await InsertExamAsync("EX2", "Beta", "B");
        await InsertExamAsync("EX1", "Zeta", "A");

        await _service.UpdateDefinitionAsync(
            GrupoElemento.Complementario8, new DefinicionComplementaria(" Procedencia ", "Procedencias", "EX1"));

        var settings = await _service.GetSettingsAsync();
        Assert.Multiple(async () =>
        {
            Assert.That(
                settings.Elementos[0].Definicion,
                Is.EqualTo(new DefinicionComplementaria("Procedencia", "Procedencias", "EX1")));
            Assert.That(settings.Examenes.Select(e => e.Codigo), Is.EqualTo(new[] { "EX1", "EX2" }));
            Assert.That(
                await ScalarAsync<string>("SELECT CONCAT(nombre, '|', plural, '|', asociados) FROM elementosdefL WHERE numero = 8"),
                Is.EqualTo("Procedencia|Procedencias|EX1"));
        });
        await Assert.ThatAsync(
            () => _service.UpdateDefinitionAsync(
                GrupoElemento.Complementario9, new DefinicionComplementaria("X", "", "")),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldNotWriteTheWebAccessAndKeepTheExistingOne()
    {
        await _service.CreateAsync(
            GrupoElemento.Complementario9,
            new ElementoDetalle { Codigo = "A1", Nombre = "Uno", Compacto = "texto", Habilitado = true });
        Assert.That(await ColumnAsync(9, "CONCAT(sigla, '|', compacto, '|', base, '|', ISNULL(posicion, -1))"), Is.EqualTo("|texto||-1"));

        await ExecuteAsync("UPDATE elementosdetL SET base = 'ficticio' WHERE numero = 9");
        var element = await _service.GetAsync(GrupoElemento.Complementario9, "A1");
        await _service.UpdateAsync(GrupoElemento.Complementario9, element with { Nombre = "Dos" });

        Assert.That(await ColumnAsync(9, "CONCAT(nombre, '|', base)"), Is.EqualTo("Dos|ficticio"));
    }

    [TestCase("7", "7|7")]
    [TestCase("texto", "0|0")]
    [TestCase("1,5", "0|0")]
    public async Task ShouldUseTheIdentificationAsPositionWhenMandatory(string identification, string stored)
    {
        await InsertAsync("elementosdefL", new { numero = 10, nombre = "Dato", asociados = "EX1" });

        await _service.CreateAsync(
            GrupoElemento.Complementario10,
            new ElementoDetalle { Codigo = "A1", Nombre = "Uno", Compacto = identification });

        Assert.That(await ColumnAsync(10, "CONCAT(compacto, '|', posicion)"), Is.EqualTo(stored));
    }

    [Test]
    public async Task ShouldChangeTheCodeInTheOrdersOfEveryMonth()
    {
        await CreateAsync(GrupoElemento.Complementario16, "V1", "Uno");
        await CreateAsync(GrupoElemento.Complementario16, "V2", "Dos");
        await InsertAsync("ordenesL202512", new { orden = 1L, unico = 1L, elemento16 = "V1", elemento8 = "V1" });
        await InsertAsync("ordenesL202607", new { orden = 2L, unico = 2L, elemento16 = "V1" });

        await Assert.ThatAsync(
            () => _service.ChangeCodeAsync(GrupoElemento.Complementario16, "V1", "V2"),
            Throws.TypeOf<ConflictException>());
        await _service.ChangeCodeAsync(GrupoElemento.Complementario16, "V1", "V9");

        Assert.Multiple(async () =>
        {
            Assert.That(await ScalarAsync<string>("SELECT CONCAT(elemento8, '|', elemento16) FROM ordenesL202512"), Is.EqualTo("V1|V9"));
            Assert.That(await ScalarAsync<string>("SELECT elemento16 FROM ordenesL202607"), Is.EqualTo("V9"));
        });
    }

    [TestCase(GrupoElemento.Complementario8, "elemento8")]
    [TestCase(GrupoElemento.Complementario9, "elemento9")]
    [TestCase(GrupoElemento.Complementario10, "elemento10")]
    public async Task ShouldMergeElementsMovingTheirOrders(GrupoElemento group, string column)
    {
        await CreateAsync(group, "M1", "Uno");
        await CreateAsync(group, "M2", "Dos");
        await ExecuteAsync($"INSERT INTO ordenesL202512 (orden, unico, {column}) VALUES (1, 1, 'M2')");

        await Assert.ThatAsync(() => _service.MergeAsync(group, "M1", ["M1"]), Throws.TypeOf<ValidationException>());
        await _service.MergeAsync(group, "M1", ["M1", "M2"]);

        Assert.That((await _service.ListAsync(group)).Select(e => e.Codigo), Is.EqualTo(new[] { "M1" }));
        Assert.That(await ScalarAsync<string>($"SELECT {column} FROM ordenesL202512"), Is.EqualTo("M1"));
    }

    [Test]
    public async Task ShouldRequireThePermissionOfEachElement()
    {
        SignIn(Permission.Elemento9);

        Assert.That(
            (await _service.GetSettingsAsync()).Elementos.Select(e => e.Grupo),
            Is.EqualTo(new[] { GrupoElemento.Complementario9 }));
        await Assert.ThatAsync(
            () => _service.ListAsync(GrupoElemento.Complementario8), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => CreateAsync(GrupoElemento.Costo21, "A", "Uno"), Throws.TypeOf<ForbiddenAccessException>());

        SignIn(Permission.Usuarios);
        await Assert.ThatAsync(() => _service.GetSettingsAsync(), Throws.TypeOf<ForbiddenAccessException>());
    }

    private static Task InsertExamAsync(string code, string name, string compact)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code, nombre = name, compacto = compact, habilitado = 1, estadistica = "", restringidosel = 0, restringidores = 0, restringidoimp = 0, restringidoest = 0, restringidoweb = 0, rango = "", integral = 0, seleccion = "",
        });
    }

    private Task CreateAsync(GrupoElemento group, string code, string name)
    {
        return _service.CreateAsync(group, new ElementoDetalle { Codigo = code, Nombre = name, Habilitado = true });
    }

    private static Task<string?> ColumnAsync(int number, string expression)
    {
        return ScalarAsync<string>(
            $"SELECT {expression} FROM [dbo].[elementosdetL] WHERE numero = @number", new { number });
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
