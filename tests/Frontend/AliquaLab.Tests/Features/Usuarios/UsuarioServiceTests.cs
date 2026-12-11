using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Application.Features.Usuarios.Services;
using AliquaLab.Application.Features.Usuarios.Validation;
using AliquaLab.Domain.Entities;

using AliquaLab.Infrastructure.Security;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Usuarios;

/// <summary>Usuarios, claves y procedencias son inventados.</summary>
[TestFixture]
public class UsuarioServiceTests : LabDatabaseFixture
{
    private const string AdminCode = "ADM";
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

    private CurrentSession _session = null!;
    private ILookupService _lookups = null!;
    private FakeFileTransfer _files = null!;
    private UsuarioService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(1, Permission.Usuarios, Permission.UsuariosWeb);

        var data = await WithServiceAsync((IUsuarioData d) => Task.FromResult(d));
        var pdf = await WithServiceAsync((IPdfService p) => Task.FromResult(p));
        _lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        _lookups.Invalidate();
        _files = new FakeFileTransfer();
        _service = new UsuarioService(
            data,
            new LegacyPasswordHasher(),
            _lookups,
            _session,
            new AuthorizationService(_session),
            new UsuarioInputValidator(),
            _files,
            pdf,
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<UsuarioService>.Instance);

        await InsertUserAsync(AdminCode, "Administrador Prueba", "clave-adm", admin: 1);
    }

    [Test]
    public async Task ShouldCreateAUserWithTheLegacyFormats()
    {
        await _service.CreateAsync(Input("U1", "Persona Ficticia", password: "Secreta1", permissions:
            [Permission.CitacionesIngreso, Permission.Pacientes, Permission.ActualizacionesAutomaticas]));

        var profile = new string('0', 100).ToCharArray();
        profile[0] = profile[52] = profile[98] = profile[99] = '1';

        Assert.Multiple(async () =>
        {
            Assert.That(await ColumnAsync("U1", "acceso"), Is.EqualTo("Secreta1"));
            Assert.That(await ColumnAsync("U1", "perfil"), Is.EqualTo(new string(profile)));
            Assert.That(
                await ColumnAsync("U1", "CONCAT(admin, '|', habilitado, '|', ingresos, '|', predeterminado, '|', ubicacion, '|', funcion, '|', clave)"),
                Is.EqualTo("0|1|11|23||TM|"));
        });
    }

    [Test]
    public async Task ShouldNeverReturnPasswordsAndKeepThemWhenLeftEmpty()
    {
        await _service.CreateAsync(Input("U1", "Persona Ficticia", password: "Secreta1", mailPassword: "correo-1"));

        var user = await _service.GetAsync("U1");
        await _service.UpdateAsync(Input("U1", "Persona Cambiada"));

        Assert.Multiple(async () =>
        {
            Assert.That(user.ToString(), Does.Not.Contain("Secreta1").And.Not.Contain("correo-1"));
            Assert.That(user.TieneClaveCorreo, Is.True);
            Assert.That(
                await ColumnAsync("U1", "CONCAT(nombre, '|', acceso, '|', clave)"),
                Is.EqualTo("Persona Cambiada|Secreta1|correo-1"));
        });
    }

    [Test]
    public async Task ShouldChangeOrClearThePasswords()
    {
        await _service.CreateAsync(Input("U1", "Persona Ficticia", password: "Secreta1", mailPassword: "correo-1"));

        await _service.UpdateAsync(new UsuarioInput
        {
            Codigo = "U1", Nombre = "Persona Ficticia", Clave = "Otra2", BorrarClaveCorreo = true,
        });

        Assert.That(await ColumnAsync("U1", "CONCAT(acceso, '|', clave, '|', habilitado)"), Is.EqualTo("Otra2||0"));
    }

    [TestCase("", "Nombre", "clave", "Falta el código.")]
    [TestCase("U1", " ", "clave", "Falta el nombre.")]
    [TestCase("U1", "Nombre", "", "Falta la clave.")]
    [TestCase("U1", "Nombre", "12345678901", "La clave admite hasta 10 caracteres.")]
    [TestCase("CODIGO", "Nombre", "clave", "El código admite hasta 5 caracteres.")]
    public async Task ShouldRejectInvalidData(string code, string name, string password, string message)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(Input(code, name, password: password)));

        Assert.That(error!.Errors.Select(e => e.Message), Does.Contain(message));
    }

    [Test]
    public async Task ShouldRejectASignatureThatIsNotAnImage()
    {
        await Assert.ThatAsync(
            () => _service.CreateAsync(Input("U1", "Persona", password: "clave", signature: [1, 2, 3])),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldRejectARepeatedCodeOrName()
    {
        await _service.CreateAsync(Input("U1", "Persona Ficticia", password: "clave"));
        await _service.CreateAsync(Input("U2", "Otra Persona", password: "clave"));

        await Assert.ThatAsync(
            () => _service.CreateAsync(Input("u1", "Nombre Libre", password: "clave")),
            Throws.TypeOf<ConflictException>().With.Message.Contains("código"));
        await Assert.ThatAsync(
            () => _service.CreateAsync(Input("U3", "persona ficticia", password: "clave")),
            Throws.TypeOf<ConflictException>().With.Message.Contains("nombre"));
        await Assert.ThatAsync(
            () => _service.UpdateAsync(Input("U2", "Persona Ficticia")),
            Throws.TypeOf<ConflictException>().With.Message.Contains("nombre"));
    }

    [Test]
    public async Task ShouldRequireALongPasswordForAdministrators()
    {
        await _service.CreateAsync(Input("U1", "Persona", password: "abc"));

        await Assert.ThatAsync(
            () => _service.UpdateAsync(Input("U1", "Persona", administrator: true)),
            Throws.TypeOf<ValidationException>());
        await _service.UpdateAsync(Input("U1", "Persona", password: "abcd", administrator: true));

        Assert.That(await ColumnAsync("U1", "CONCAT(admin, '|', acceso)"), Is.EqualTo("1|abcd"));
    }

    [Test]
    public async Task ShouldNotLetAnAdministratorLockItselfOut()
    {
        UsuarioInput Self(bool enabled, bool administrator, params Permission[] permissions)
        {
            return new UsuarioInput
            {
                Codigo = AdminCode, Nombre = "Administrador Prueba", Habilitado = enabled,
                EsAdministrador = administrator, Permisos = permissions,
            };
        }

        await Assert.ThatAsync(
            () => _service.UpdateAsync(Self(false, true, Permission.Usuarios)), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.UpdateAsync(Self(true, false, Permission.Usuarios)), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.UpdateAsync(Self(true, true)), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.DeleteAsync("adm"), Throws.TypeOf<ValidationException>());
        await _service.UpdateAsync(Self(true, true, Permission.Usuarios));

        Assert.That(await ColumnAsync(AdminCode, "CONCAT(admin, '|', habilitado)"), Is.EqualTo("1|1"));
    }

    [Test]
    public async Task ShouldHideAndProtectSupportAccounts()
    {
        await InsertUserAsync("SOP", "Soporte Inventado", "clave", admin: 2);

        var users = await _service.ListAsync();

        Assert.That(users.Select(u => u.Codigo), Is.EqualTo(new[] { AdminCode }));
        await Assert.ThatAsync(() => _service.GetAsync("SOP"), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.UpdateAsync(Input("SOP", "Otro")), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.DeleteAsync("SOP"), Throws.TypeOf<NotFoundException>());
    }

    [TestCase(0, true)]
    [TestCase(1, false)]
    public async Task ShouldOnlyAllowAdministratorsWithTheModule(int level, bool withPermission)
    {
        SignIn(level, withPermission ? [Permission.Usuarios] : []);

        await Assert.ThatAsync(() => _service.ListAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.CreateAsync(Input("U1", "Persona", password: "clave")),
            Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteAsync("U1"), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldStoreTheSignatureAsTheLegacyDoes()
    {
        await InsertAsync("correlativosL", new { tipo = "I", correlativo = 7L, elemento = string.Empty });

        await _service.CreateAsync(Input("U1", "Persona", password: "clave", signature: Png));
        var first = await _service.GetAsync("U1");
        byte[] replacement = [.. Png, 9];
        await _service.UpdateAsync(Input("U1", "Persona", signature: replacement));
        var second = await _service.GetAsync("U1");
        await _service.UpdateAsync(Input("U1", "Persona"));

        Assert.Multiple(async () =>
        {
            Assert.That(first.Firma, Is.EqualTo(Png));
            Assert.That(second.Firma, Is.EqualTo(replacement));
            Assert.That(await ColumnAsync("U1", "ubicacion"), Is.EqualTo("#9"));
            Assert.That(
                await ScalarAsync<string>("SELECT STRING_AGG(CONCAT(id, '|', tipo, '|', descripcion), ',') FROM imagenesL"),
                Is.EqualTo("9|usuario|U1"));
            Assert.That(await ScalarAsync<long>("SELECT correlativo FROM correlativosL WHERE tipo = 'I'"), Is.EqualTo(9));
        });

        await _service.UpdateAsync(new UsuarioInput { Codigo = "U1", Nombre = "Persona", QuitarFirma = true });

        Assert.That((await _service.GetAsync("U1")).Firma, Is.Null);
    }

    [Test]
    public async Task ShouldDeleteOnlyTheChosenUser()
    {
        await _service.CreateAsync(Input("U1", "Persona", password: "clave"));

        await _service.DeleteAsync("U1");

        Assert.That((await _service.ListAsync()).Select(u => u.Codigo), Is.EqualTo(new[] { AdminCode }));
    }

    [Test]
    public async Task ShouldNotModifyRepeatedCodes()
    {
        await InsertUserAsync("U1", "Uno", "clave");
        await InsertUserAsync("U1", "Dos", "clave");

        await Assert.ThatAsync(() => _service.DeleteAsync("U1"), Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldInvalidateTheLookupCacheAfterAChange()
    {
        await _service.CreateAsync(Input("U1", "Nombre Antiguo", password: "clave"));
        Assert.That(await _lookups.GetUserNameAsync("U1"), Is.EqualTo("Nombre Antiguo"));

        await _service.UpdateAsync(Input("U1", "Nombre Nuevo"));

        Assert.That(await _lookups.GetUserNameAsync("U1"), Is.EqualTo("Nombre Nuevo"));
    }

    [Test]
    public async Task ShouldRejectTheSelectionSheetWhenPricingIsUsed()
    {
        await ExecuteAsync(
            """
            INSERT INTO parametrosgloL (laboratorio, valor, digito, cedulaobl, sexoobl, edadobl, origen, orden, alcance, critico, id,
                pendientes, acceso, exclusiones, contenido, resiguales, eliminacion, colinf, encabezados, separados, externo)
            VALUES ('Laboratorio Sintetico', 1, 0, 0, 0, 0, 0, '', 0, 0, '0', 0, 0, '', 0, 0, 0, 0, '', 0, 0)
            """);

        await Assert.ThatAsync(
            () => _service.CreateAsync(new UsuarioInput
            {
                Codigo = "U1", Nombre = "Persona", Clave = "clave", FormatoSeleccion = FormatoSeleccion.Planilla,
            }),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldCreateAPdfListing()
    {
        for (var i = 1; i <= 60; i++)
        {
            await InsertUserAsync($"U{i}", $"Sintetico {i:00}", "clave");
        }

        var path = await _service.CreateListingAsync();

        Assert.That(new FileInfo(path).Length, Is.GreaterThan(0));
    }

    [Test]
    public async Task ShouldPublishWebProcedenciasKeepingTheStoredAccess()
    {
        _files.Content = "P1;Clinica Inventada;acceso-1;0\r\nP2;Consulta Ficticia;acceso-2;3\r\n";

        var published = await _service.GetProcedenciasWebAsync();
        await _service.SaveProcedenciasWebAsync(
        [
            new ProcedenciaWebInput { Codigo = "P1", Nombre = "Clinica Renombrada" },
            new ProcedenciaWebInput { Codigo = "P3", Nombre = "Nueva", NuevoAcceso = "acceso-3", Cantidad = "" },
        ]);

        Assert.Multiple(() =>
        {
            Assert.That(published, Has.Count.EqualTo(2));
            Assert.That(string.Join(" ", published), Does.Not.Contain("acceso-"));
            Assert.That(_files.Content, Is.EqualTo("P1;Clinica Renombrada;acceso-1;0\r\nP3;Nueva;acceso-3;0\r\n"));
            Assert.That(_files.Paths, Is.All.EqualTo("web:data/procedencias.lab"));
            Assert.That(_files.LocalFiles.Where(File.Exists), Is.Empty, "El archivo temporal tiene claves.");
        });
    }

    [TestCase("P9", "Nueva", "")]
    [TestCase("P9", "Con;separador", "acceso")]
    [TestCase("", "Sin codigo", "acceso")]
    public async Task ShouldNotPublishInvalidWebProcedencias(string code, string name, string access)
    {
        await Assert.ThatAsync(
            () => _service.SaveProcedenciasWebAsync(
                [new ProcedenciaWebInput { Codigo = code, Nombre = name, NuevoAcceso = access }]),
            Throws.TypeOf<ValidationException>());

        Assert.That(_files.Content, Is.Null);
    }

    [Test]
    public async Task ShouldOfferTheLocalProcedenciasWithoutADefaultAccess()
    {
        await InsertAsync("elementos1L", new { codigo = "P1", nombre = "Clinica Inventada" });

        var local = await _service.GetProcedenciasLocalesAsync();

        Assert.That(local, Is.EqualTo(new[] { new ProcedenciaWebDto("P1", "Clinica Inventada", "0", false) }));
    }

    [Test]
    public async Task ShouldRequireTheWebUsersAttributeForWebProcedencias()
    {
        SignIn(1, Permission.Usuarios);

        await Assert.ThatAsync(() => _service.GetProcedenciasWebAsync(), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldReturnTheElementNamesForTheForm()
    {
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Procedencia", tipo = "P", posicion = 1 });

        var settings = await _service.GetFormSettingsAsync();

        Assert.That(settings.NombresDeElementos[1], Is.EqualTo("Procedencia"));
        Assert.That(settings.PuedeUsarProcedenciasWeb, Is.True);
    }

    private static UsuarioInput Input(
        string code, string name, string password = "", string mailPassword = "", bool administrator = false,
        byte[]? signature = null, Permission[]? permissions = null)
    {
        return new UsuarioInput
        {
            Codigo = code,
            Nombre = name,
            Clave = password,
            ClaveCorreo = mailPassword,
            EsAdministrador = administrator,
            Habilitado = true,
            Funcion = "TM",
            IngresoPredeterminado = Modulo.Atencion,
            NuevaFirma = signature,
            Permisos = permissions ?? [],
        };
    }

    private static Task InsertUserAsync(string code, string name, string password, int admin = 0)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)Permission.Usuarios - 1] = '1';

        return InsertAsync("usuariosL", new
        {
            codigo = code,
            nombre = name,
            acceso = password,
            admin = (short)admin,
            perfil = new string(profile),
            habilitado = (short)1,
            predeterminado = (short)0,
        });
    }

    private static Task<string?> ColumnAsync(string code, string expression)
    {
        return ScalarAsync<string>($"SELECT {expression} FROM usuariosL WHERE codigo = @code", new { code });
    }

    private void SignIn(int level, params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario
        {
            Codigo = AdminCode, Nombre = "Administrador Prueba", Perfil = new string(profile), NivelAdministrador = level,
        };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    /// <summary>Guarda en memoria el único archivo remoto; no abre conexiones.</summary>
    private sealed class FakeFileTransfer : IFileTransfer
    {
        public string? Content { get; set; }

        public List<string> Paths { get; } = [];

        public List<string> LocalFiles { get; } = [];

        public Task<IReadOnlyList<string>> ListAsync(
            string destination, string remoteDirectory, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<string>>(Content is null ? [] : [UsuarioService.WebFileName]);
        }

        public Task UploadAsync(
            string destination, string localPath, string remotePath, bool overwrite = true,
            CancellationToken cancellationToken = default)
        {
            Paths.Add($"{destination}:{remotePath}");
            LocalFiles.Add(localPath);
            Content = File.ReadAllText(localPath);
            return Task.CompletedTask;
        }

        public Task DownloadAsync(
            string destination, string remotePath, string localPath, bool overwrite = true,
            CancellationToken cancellationToken = default)
        {
            Paths.Add($"{destination}:{remotePath}");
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
