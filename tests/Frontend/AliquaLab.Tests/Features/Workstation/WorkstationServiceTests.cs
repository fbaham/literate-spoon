using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Workstation.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;

namespace AliquaLab.Tests.Features.Workstation;

[TestFixture]
public class WorkstationServiceTests : LabDatabaseFixture
{
    private const string HostName = "EQUIPO-PRUEBA";
    private const string Station = "01";

    private CurrentSession _session = null!;
    private WorkstationService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();

        var data = await WithServiceAsync((IWorkstationData d) => Task.FromResult(d));
        _service = new WorkstationService(data, _session, new AuthorizationService(_session));
    }

    [Test]
    public async Task ShouldDescribeTheWorkstation()
    {
        await InsertStationAsync(Station, HostName);
        await InsertGlobalAsync(server: Station);

        var info = await _service.GetWorkstationAsync(HostName);

        Assert.Multiple(() =>
        {
            Assert.That(info.HostName, Is.EqualTo(HostName));
            Assert.That(info.StationCode, Is.EqualTo(Station));
            Assert.That(info.IsServer, Is.True);
            Assert.That(info.ServerName, Is.Not.Empty);
            Assert.That(info.ServerName, Does.Not.Contain("Password").IgnoreCase);
            Assert.That(info.Client.ClientName, Is.EqualTo("Laboratorio Sintetico"));
            Assert.That(info.Client.ConsultationOnly, Is.False);
            Assert.That(info.Client.Description, Is.EqualTo("Operación Completa"));
        });
    }

    [Test]
    public async Task ShouldDescribeAnUnregisteredComputerWithoutParameters()
    {
        var info = await _service.GetWorkstationAsync(HostName);

        Assert.Multiple(() =>
        {
            Assert.That(info.StationCode, Is.Null);
            Assert.That(info.IsServer, Is.False);
            Assert.That(info.Client.ClientName, Is.Empty);
            Assert.That(info.Client.ConsultationOnly, Is.False);
        });
    }

    [Test]
    public async Task ShouldFindTheStationByHostNameIgnoringCase()
    {
        await InsertStationAsync("02", "OTRO-EQUIPO");
        await InsertStationAsync(Station, HostName);

        Assert.That(await _service.FindStationCodeAsync(HostName.ToLowerInvariant()), Is.EqualTo(Station));
    }

    [Test]
    public async Task ShouldIgnoreStationsOutOfTheNetwork()
    {
        await InsertStationAsync(Station, HostName, network: 0);

        Assert.That(await _service.FindStationCodeAsync(HostName), Is.Null);
    }

    [TestCase("")]
    [TestCase("  ")]
    [TestCase("DESCONOCIDO")]
    [TestCase("' OR '1'='1")]
    public async Task ShouldNotFindAStationForABlankOrUnknownHostName(string hostName)
    {
        await InsertStationAsync(Station, string.Empty);
        await InsertStationAsync("02", HostName);

        Assert.That(await _service.FindStationCodeAsync(hostName), Is.Null);
    }

    [TestCase("01", true)]
    [TestCase("02", false)]
    [TestCase("", false)]
    public async Task ShouldKnowWhetherTheStationIsTheServer(string station, bool expected)
    {
        await InsertGlobalAsync(server: Station);

        Assert.That(await _service.IsServerAsync(station), Is.EqualTo(expected));
    }

    [Test]
    public async Task ShouldReadTheInteractionOfTheStation()
    {
        await InsertStationAsync(Station, HostName, interaction: "1010");

        Assert.That(await _service.GetInteractionAsync(Station), Is.EqualTo("1010"));
        Assert.That(await _service.GetInteractionAsync("99"), Is.Empty);
        Assert.That(await _service.GetInteractionAsync(string.Empty), Is.Empty);
    }

    [TestCase((short)0, false, "Operación Completa")]
    [TestCase((short)1, true, "Solo Consultas")]
    public async Task ShouldReadTheConsultationModeWithoutChangingIt(short scope, bool expected, string description)
    {
        await InsertGlobalAsync(scope: scope);

        var state = await _service.GetClientStateAsync();

        Assert.That(state.ConsultationOnly, Is.EqualTo(expected));
        Assert.That(state.Description, Is.EqualTo(description));
        Assert.That(await ScalarAsync<short>("SELECT alcance FROM parametrosgloL"), Is.EqualTo(scope));
    }

    [TestCase((short)11, Modulo.Citaciones)]
    [TestCase((short)23, Modulo.Atencion)]
    [TestCase((short)44, Modulo.ControlCalidad)]
    public async Task ShouldReturnTheStartupModuleOfTheUser(short stored, Modulo expected)
    {
        await InsertUserAsync(stored);
        StartSession(profile: new string('1', 100));

        Assert.That(await _service.GetStartupModuleAsync(), Is.EqualTo(expected));
    }

    [TestCase((short)0)]
    [TestCase((short)31)]
    [TestCase((short)66)]
    [TestCase((short)99)]
    public async Task ShouldStayInTheMainMenuForOtherStartupValues(short stored)
    {
        await InsertUserAsync(stored);
        StartSession(profile: new string('1', 100));

        Assert.That(await _service.GetStartupModuleAsync(), Is.Null);
    }

    [Test]
    public async Task ShouldNotOpenAStartupModuleWithoutPermission()
    {
        await InsertUserAsync(23);
        StartSession(profile: new string('0', 100));

        Assert.That(await _service.GetStartupModuleAsync(), Is.Null);
    }

    [Test]
    public async Task ShouldNotHaveAStartupModuleWithoutSession()
    {
        await InsertUserAsync(23);

        Assert.That(await _service.GetStartupModuleAsync(), Is.Null);
    }

    [Test]
    public async Task ShouldBeRegistered()
    {
        var workstation = await WithServiceAsync((IWorkstationService s) => Task.FromResult(s));
        var authorization = await WithServiceAsync((IAuthorizationService s) => Task.FromResult(s));

        Assert.That(workstation, Is.InstanceOf<WorkstationService>());
        Assert.That(authorization, Is.InstanceOf<AuthorizationService>());
    }

    private void StartSession(string profile)
    {
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = profile, Habilitado = true };
        _session.Start(new SessionInfo(user, Station, 0, DateTimeOffset.UnixEpoch));
    }

    private static Task InsertStationAsync(string station, string hostName, short network = 1, string interaction = "")
    {
        return InsertAsync("parametroslocL", new
        {
            estacion = station,
            nombre = hostName,
            red = network,
            interaccion = interaction,
            puerto2 = string.Empty,
            historico = (short)0,
            @virtual = string.Empty,
        });
    }

    private static Task InsertGlobalAsync(string server = Station, short scope = 0)
    {
        return InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Sintetico",
            servidor = server,
            alcance = scope,
            critico = (short)0,
            id = "0",
            pendientes = (short)0,
            acceso = (short)0,
            exclusiones = string.Empty,
            contenido = (short)0,
            resiguales = (short)0,
            eliminacion = (short)0,
            colinf = (short)0,
            encabezados = string.Empty,
            separados = (short)0,
            externo = (short)0,
        });
    }

    private static Task InsertUserAsync(short startupModule)
    {
        return InsertAsync("usuariosL", new
        {
            codigo = "U01",
            nombre = "Usuario Prueba",
            predeterminado = startupModule,
        });
    }
}

/// <summary>Reglas de permisos del perfil. No usa base de datos.</summary>
[TestFixture]
public class AuthorizationServiceTests
{
    private static readonly Modulo[] AdministratorModules =
    [
        Modulo.ParametrizacionSistema,
        Modulo.ParametrizacionLocal,
        Modulo.Soporte,
        Modulo.ConexionEquipos,
        Modulo.ComunicacionEquipos,
    ];

    [Test]
    public void ShouldGrantNothingWithoutSession()
    {
        var service = new AuthorizationService(new CurrentSession());

        Assert.That(service.GetEnabledModules(), Is.Empty);
        Assert.That(service.HasPermission(Permission.OrdenesIngreso), Is.False);
    }

    [TestCase("")]
    [TestCase("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001")]
    public void ShouldOnlyEnableHelpForAProfileWithoutPermissions(string profile)
    {
        var service = CreateService(profile);

        Assert.That(service.GetEnabledModules(), Is.EquivalentTo(new[] { Modulo.Ayuda }));
    }

    [Test]
    public void ShouldEnableEverythingButAdministrationForAFullProfile()
    {
        var service = CreateService(new string('1', 100));

        Assert.That(
            service.GetEnabledModules(),
            Is.EquivalentTo(Enum.GetValues<Modulo>().Except(AdministratorModules)));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ShouldEnableAdministrationOnlyByAdministratorLevel(int level)
    {
        var service = CreateService(string.Empty, level);

        Assert.That(service.GetEnabledModules(), Is.EquivalentTo(AdministratorModules.Append(Modulo.Ayuda)));
    }

    [TestCase(1, Modulo.Citaciones)]
    [TestCase(2, Modulo.Citaciones)]
    [TestCase(3, Modulo.Cotizaciones)]
    [TestCase(4, Modulo.Cotizaciones)]
    [TestCase(5, Modulo.Atencion)]
    [TestCase(27, Modulo.Atencion)]
    [TestCase(28, Modulo.Transferencias)]
    [TestCase(29, Modulo.Respaldos)]
    [TestCase(30, Modulo.Intercambios)]
    [TestCase(32, Modulo.FormatoInformes)]
    [TestCase(33, Modulo.FormatoPlanillas)]
    [TestCase(34, Modulo.FormatoListados)]
    [TestCase(35, Modulo.FormatoEtiquetas)]
    [TestCase(36, Modulo.DefinicionesBasicas)]
    [TestCase(37, Modulo.DefinicionesConstituyentes)]
    [TestCase(39, Modulo.DefinicionesConstituyentes)]
    [TestCase(40, Modulo.DefinicionesAdicionales)]
    [TestCase(42, Modulo.DefinicionesAdicionales)]
    [TestCase(43, Modulo.DefinicionesComplementarias)]
    [TestCase(46, Modulo.DefinicionesComplementarias)]
    [TestCase(47, Modulo.DefinicionesConstituyentes)]
    [TestCase(48, Modulo.FormatoComprobantes)]
    [TestCase(51, Modulo.DefinicionesCostos)]
    [TestCase(52, Modulo.Usuarios)]
    [TestCase(53, Modulo.Pacientes)]
    [TestCase(54, Modulo.PrestacionesDefinicion)]
    [TestCase(57, Modulo.PrestacionesDefinicion)]
    [TestCase(58, Modulo.PrestacionesValorizacion)]
    [TestCase(59, Modulo.EstadisticaGeneral)]
    [TestCase(60, Modulo.EstadisticaEspecifica)]
    [TestCase(61, Modulo.EstadisticaValorizada)]
    [TestCase(62, Modulo.ControlCalidad)]
    [TestCase(66, Modulo.AuditoriaSesiones)]
    [TestCase(68, Modulo.Respaldos)]
    public void ShouldEnableTheModuleOfEachProfilePosition(int position, Modulo module)
    {
        var service = CreateService(ProfileWith(position));

        Assert.That(service.GetEnabledModules(), Is.EquivalentTo(new[] { module, Modulo.Ayuda }));
        Assert.That(service.HasPermission((Permission)position), Is.True);
    }

    [Test]
    public void ShouldEnableSampleTakingAndReceptionWithTheSamePosition()
    {
        var service = CreateService(ProfileWith(63));

        Assert.That(
            service.GetEnabledModules(),
            Is.EquivalentTo(new[] { Modulo.TomaMuestras, Modulo.RecepcionMuestras, Modulo.Ayuda }));
    }

    [TestCase(31)]
    [TestCase(49)]
    [TestCase(50)]
    [TestCase(64)]
    [TestCase(65)]
    [TestCase(67)]
    [TestCase(99)]
    public void ShouldNotEnableModulesWithPositionsThatOnlyGrantActions(int position)
    {
        var service = CreateService(ProfileWith(position));

        Assert.That(service.GetEnabledModules(), Is.EquivalentTo(new[] { Modulo.Ayuda }));
        Assert.That(service.HasPermission((Permission)position), Is.True);
    }

    [Test]
    public void ShouldThrowWhenTheModuleIsNotAllowed()
    {
        var service = CreateService(ProfileWith(53));

        Assert.DoesNotThrow(() => service.EnsureCanAccess(Modulo.Pacientes));
        Assert.Throws<ForbiddenAccessException>(() => service.EnsureCanAccess(Modulo.Usuarios));
    }

    private static string ProfileWith(int position)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[position - 1] = '1';

        return new string(profile);
    }

    private static AuthorizationService CreateService(string profile, int administratorLevel = 0)
    {
        var session = new CurrentSession();
        var user = new Usuario
        {
            Codigo = "U01",
            Nombre = "Usuario Prueba",
            Perfil = profile,
            NivelAdministrador = administratorLevel,
            Habilitado = true,
        };
        session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        return new AuthorizationService(session);
    }
}
