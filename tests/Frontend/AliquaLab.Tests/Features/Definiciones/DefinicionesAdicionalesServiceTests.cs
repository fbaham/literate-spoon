using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Definiciones;

/// <summary>Registros, órdenes y accesos son inventados; el FTP es un doble en memoria.</summary>
[TestFixture]
public class DefinicionesAdicionalesServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private MemoryFileTransfer _files = null!;
    private DefinicionesAdicionalesService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        _files = new MemoryFileTransfer();
        SignIn(false, Permission.Elemento5, Permission.Elemento6, Permission.Elemento7);

        var data = await WithServiceAsync((IDefinicionesData d) => Task.FromResult(d));
        var tables = await WithServiceAsync((IMonthlyTableResolver r) => Task.FromResult(r));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();
        _service = new DefinicionesAdicionalesService(
            data,
            tables,
            _files,
            lookups,
            _session,
            new AuthorizationService(_session),
            new ElementoDetalleValidator(),
            new DefinicionAdicionalValidator(),
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<DefinicionesAdicionalesService>.Instance);
    }

    [Test]
    public async Task ShouldCreateReadAndUpdateAnElementKeepingOtherColumns()
    {
        await _service.CreateAsync(
            GrupoElemento.Medico,
            new ElementoDetalle
            {
                Codigo = " M1 ", Nombre = "Medico Ficticio", Compacto = "Ficticio", Habilitado = true, Selecto = true,
                Asociados = ["EX1", "EX2"],
            });

        Assert.That(
            await ColumnAsync(7, "M1", "CONCAT(nombre, '|', sigla, '|', compacto, '|', habilitado, '|', selecto, '|', asociado1, '|', asociado2, '|', asociado50)"),
            Is.EqualTo("Medico Ficticio||Ficticio|1|1|EX1|EX2|"));

        await ExecuteAsync("UPDATE elementosdetL SET externo = 1 WHERE numero = 7 AND codigo = 'M1'");
        var element = await _service.GetAsync(GrupoElemento.Medico, "M1");
        Assert.That(element.Asociados, Is.EqualTo(new[] { "EX1", "EX2" }));

        await _service.UpdateAsync(GrupoElemento.Medico, element with { Nombre = "Otro Nombre", Asociados = [] });

        Assert.That(
            await ColumnAsync(7, "M1", "CONCAT(nombre, '|', asociado1, '|', externo)"), Is.EqualTo("Otro Nombre||1"));
    }

    [TestCase("", "Nombre", "Falta el código.")]
    [TestCase("123456", "Nombre", "El código admite hasta 5 caracteres.")]
    [TestCase("P1", " ", "Falta el nombre.")]
    public async Task ShouldRejectAnInvalidElement(string code, string name, string message)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(GrupoElemento.Programa, new ElementoDetalle { Codigo = code, Nombre = name }));

        Assert.That(error!.Errors.Select(e => e.Message), Does.Contain(message));
    }

    [Test]
    public async Task ShouldRejectARepeatedCodeOrNameOnlyWithinTheElement()
    {
        await CreateAsync(GrupoElemento.Programa, "P1", "Uno");
        await CreateAsync(GrupoElemento.Prevision, "P1", "Uno");

        await Assert.ThatAsync(() => CreateAsync(GrupoElemento.Programa, "P1", "Dos"), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => CreateAsync(GrupoElemento.Programa, "P2", "Uno"), Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldStoreTheDefinitionWithTheLegacyTexts()
    {
        await InsertAsync("elementosdefL", new { numero = 1, tipo = "E", nombre = "Procedencia" });
        await InsertAsync("elementosdefL", new { numero = 5, tipo = "E", nombre = "Programa", asociados = "Prestación", ingreso = 1 });

        var before = (await _service.GetSettingsAsync()).Elementos[0].Definicion;
        Assert.That(before, Is.EqualTo(new DefinicionAdicional("Programa", "", AsociacionElemento.Prestaciones, true)));

        await _service.UpdateDefinitionAsync(
            GrupoElemento.Programa,
            new DefinicionAdicional("Plan", "Planes", AsociacionElemento.Centros, false));

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(nombre, '|', plural, '|', asociados, '|', ingreso) FROM elementosdefL WHERE numero = 5"),
            Is.EqualTo("Plan|Planes|Procedencia|0"));
        Assert.That(
            (await _service.GetSettingsAsync()).Elementos[0].Definicion.Asociacion, Is.EqualTo(AsociacionElemento.Centros));
        await Assert.ThatAsync(
            () => _service.UpdateDefinitionAsync(
                GrupoElemento.Prevision, new DefinicionAdicional("X", "", AsociacionElemento.Ninguna, false)),
            Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldChangeTheCodeInTheOrdersOfEveryMonth()
    {
        await CreateAsync(GrupoElemento.Prevision, "V1", "Uno");
        await CreateAsync(GrupoElemento.Prevision, "V2", "Dos");
        await InsertAsync("ordenesL202512", new { orden = 1L, unico = 1L, elemento6 = "V1", elemento5 = "V1" });
        await InsertAsync("ordenesL202607", new { orden = 2L, unico = 2L, elemento6 = "V1" });

        await Assert.ThatAsync(
            () => _service.ChangeCodeAsync(GrupoElemento.Prevision, "V1", "V2"), Throws.TypeOf<ConflictException>());
        await _service.ChangeCodeAsync(GrupoElemento.Prevision, "V1", "V9");

        Assert.Multiple(async () =>
        {
            Assert.That(
                (await _service.ListAsync(GrupoElemento.Prevision)).Select(e => e.Codigo), Is.EquivalentTo(new[] { "V2", "V9" }));
            Assert.That(await ScalarAsync<string>("SELECT CONCAT(elemento5, '|', elemento6) FROM ordenesL202512"), Is.EqualTo("V1|V9"));
            Assert.That(await ScalarAsync<string>("SELECT elemento6 FROM ordenesL202607"), Is.EqualTo("V9"));
        });
    }

    [Test]
    public async Task ShouldMergeElementsMovingTheirOrders()
    {
        await CreateAsync(GrupoElemento.Medico, "M1", "Uno");
        await CreateAsync(GrupoElemento.Medico, "M2", "Dos");
        await CreateAsync(GrupoElemento.Medico, "M3", "Tres");
        await CreateAsync(GrupoElemento.Programa, "M2", "De otro elemento");
        await InsertAsync("ordenesL202512", new { orden = 1L, unico = 1L, elemento7 = "M2" });
        await InsertAsync("ordenesL202607", new { orden = 2L, unico = 2L, elemento7 = "M3" });

        await Assert.ThatAsync(
            () => _service.MergeAsync(GrupoElemento.Medico, "M1", ["M1"]), Throws.TypeOf<ValidationException>());
        await _service.MergeAsync(GrupoElemento.Medico, "M1", ["M1", "M2", "M3"]);

        Assert.Multiple(async () =>
        {
            Assert.That((await _service.ListAsync(GrupoElemento.Medico)).Select(e => e.Codigo), Is.EqualTo(new[] { "M1" }));
            Assert.That(await _service.ListAsync(GrupoElemento.Programa), Has.Count.EqualTo(1));
            Assert.That(await ScalarAsync<string>("SELECT elemento7 FROM ordenesL202512"), Is.EqualTo("M1"));
            Assert.That(await ScalarAsync<string>("SELECT elemento7 FROM ordenesL202607"), Is.EqualTo("M1"));
        });
    }

    [Test]
    public async Task ShouldDeleteOnlyTheRequestedElement()
    {
        await CreateAsync(GrupoElemento.Programa, "A", "Uno");
        await CreateAsync(GrupoElemento.Prevision, "A", "Uno");

        await _service.DeleteAsync(GrupoElemento.Programa, "A");

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL"), Is.EqualTo(1));
        await Assert.ThatAsync(() => _service.DeleteAsync(GrupoElemento.Programa, "A"), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldRequireThePermissionOfEachElement()
    {
        SignIn(false, Permission.Elemento6);

        Assert.That(
            (await _service.GetSettingsAsync()).Elementos.Select(e => e.Grupo), Is.EqualTo(new[] { GrupoElemento.Prevision }));
        await Assert.ThatAsync(() => _service.ListAsync(GrupoElemento.Medico), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => CreateAsync(GrupoElemento.Seccion, "S1", "Sección"), Throws.TypeOf<ForbiddenAccessException>());

        SignIn(false, Permission.Usuarios);
        await Assert.ThatAsync(() => _service.GetSettingsAsync(), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldPublishDoctorsKeepingTheirAccessWithoutRevealingIt()
    {
        SignIn(true, Permission.Elemento7, Permission.UsuariosWeb);
        _files.Content = "M1;Medico Uno;clave-ficticia;3\r\n";

        var published = await _service.GetMedicosWebAsync();
        Assert.That(published, Is.EqualTo(new[] { new ProcedenciaWebDto("M1", "Medico Uno", "3", true) }));

        await _service.SaveMedicosWebAsync(
        [
            new ProcedenciaWebInput { Codigo = "M1", Nombre = "Medico Uno", Cantidad = "3" },
            new ProcedenciaWebInput { Codigo = "M2", Nombre = "Medico Dos", NuevoAcceso = "otra-ficticia" },
        ]);

        Assert.That(_files.Content, Is.EqualTo("M1;Medico Uno;clave-ficticia;3\r\nM2;Medico Dos;otra-ficticia;0\r\n"));
        Assert.That(_files.Uploads, Is.EqualTo(new[] { "web:data/medicos.lab" }));
        Assert.That(_files.LocalFiles.Where(File.Exists), Is.Empty);

        var error = await Assert.ThrowsAsync<ValidationException>(
            () => _service.SaveMedicosWebAsync([new ProcedenciaWebInput { Codigo = "M3", Nombre = "Sin acceso" }]));
        Assert.That(error!.Errors.Single().Message, Is.EqualTo("Falta el acceso del médico M3."));
    }

    [Test]
    public async Task ShouldOfferLocalDoctorsWithoutSeedingAccess()
    {
        SignIn(true, Permission.Elemento7, Permission.UsuariosWeb);
        await CreateAsync(GrupoElemento.Medico, "M1", "Medico Uno");

        Assert.That(
            await _service.GetMedicosLocalesAsync(),
            Is.EqualTo(new[] { new ProcedenciaWebDto("M1", "Medico Uno", "0", false) }));
    }

    [TestCase(false, true)]
    [TestCase(true, false)]
    public async Task ShouldRequireAnAdministratorWithWebUsers(bool administrator, bool webUsers)
    {
        SignIn(administrator, webUsers ? [Permission.Elemento7, Permission.UsuariosWeb] : [Permission.Elemento7]);

        Assert.That((await _service.GetSettingsAsync()).PuedeUsarMedicosWeb, Is.False);
        await Assert.ThatAsync(() => _service.GetMedicosWebAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.SaveMedicosWebAsync([]), Throws.TypeOf<ForbiddenAccessException>());
        Assert.That(_files.Uploads, Is.Empty);
    }

    private Task CreateAsync(GrupoElemento group, string code, string name)
    {
        return _service.CreateAsync(group, new ElementoDetalle { Codigo = code, Nombre = name, Habilitado = true });
    }

    private static Task<string?> ColumnAsync(int number, string code, string expression)
    {
        return ScalarAsync<string>(
            $"SELECT {expression} FROM [dbo].[elementosdetL] WHERE numero = @number AND codigo = @code",
            new { number, code });
    }

    private void SignIn(bool administrator, params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario
        {
            Codigo = "U1", Nombre = "Usuario Prueba", Perfil = new string(profile),
            NivelAdministrador = administrator ? 1 : 0,
        };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class MemoryFileTransfer : IFileTransfer
    {
        public string? Content { get; set; }

        public List<string> Uploads { get; } = [];

        public List<string> LocalFiles { get; } = [];

        public Task<IReadOnlyList<string>> ListAsync(
            string destination, string remoteDirectory, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<string>>(
                Content is null ? [] : [DefinicionesAdicionalesService.WebFileName]);
        }

        public Task UploadAsync(
            string destination, string localPath, string remotePath, bool overwrite = true,
            CancellationToken cancellationToken = default)
        {
            Uploads.Add($"{destination}:{remotePath}");
            LocalFiles.Add(localPath);
            Content = File.ReadAllText(localPath);
            return Task.CompletedTask;
        }

        public Task DownloadAsync(
            string destination, string remotePath, string localPath, bool overwrite = true,
            CancellationToken cancellationToken = default)
        {
            LocalFiles.Add(localPath);
            File.WriteAllText(localPath, Content);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string destination, string remotePath, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
