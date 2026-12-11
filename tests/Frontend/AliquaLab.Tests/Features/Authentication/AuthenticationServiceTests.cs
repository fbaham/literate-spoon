using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Authentication.Validation;
using AliquaLab.Infrastructure.Data.Features.Authentication;
using AliquaLab.Infrastructure.Security;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Authentication;

[TestFixture]
public class AuthenticationServiceTests : LabDatabaseFixture
{
    private const string UserName = "Usuario Prueba";
    private const string Station = "01";
    private const string Password = "Sintetica1";

    private CurrentSession _session = null!;
    private AuthenticationService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();

        var factory = await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f));
        _service = new AuthenticationService(
            new AuthenticationData(factory),
            new LegacyPasswordHasher(),
            _session,
            new SignInRequestValidator(),
            // 15:30 UTC de julio son las 11:30 en Santiago.
            new FixedTimeProvider(new DateTimeOffset(2026, 7, 15, 15, 30, 45, TimeSpan.Zero)),
            new ClinicalCalendar(),
            NullLogger<AuthenticationService>.Instance);
    }

    [Test]
    public async Task ShouldSignInAndExposeTheCurrentSession()
    {
        await InsertUserAsync(role: "E");

        var session = await SignInAsync();

        Assert.Multiple(() =>
        {
            Assert.That(_session.Current, Is.SameAs(session));
            Assert.That(session.Station, Is.EqualTo(Station));
            Assert.That(session.Number, Is.Zero);
            Assert.That(session.User.Codigo, Is.EqualTo("U01"));
            Assert.That(session.User.Nombre, Is.EqualTo(UserName));
            Assert.That(session.User.Correo, Is.EqualTo("prueba@example.test"));
            Assert.That(session.User.Perfil, Is.EqualTo("1010"));
            Assert.That(session.User.EsAdmin, Is.False);
            Assert.That(session.User.EsSoporte, Is.False);
            Assert.That(session.User.EsEspecialista, Is.True);
        });
    }

    [Test]
    public async Task ShouldRecordTheSignInInIngresosL()
    {
        await InsertUserAsync();

        await SignInAsync();

        var row = await ScalarAsync<string>(
            """
            SELECT CONCAT(fechahora, '|', estacion, '|', usuario, '|', sesion, '|', condicion, '|', estado, '|', cierre)
            FROM ingresosL
            """);
        var version = await ScalarAsync<string>("SELECT version FROM ingresosL");

        Assert.That(row, Is.EqualTo("2607151130|01|U01|0|1|0|0"));
        Assert.That(version, Is.Not.Empty);
    }

    [Test]
    public async Task ShouldNumberSessionsPerStation()
    {
        await InsertUserAsync();
        await InsertSignInAsync("2607010800", Station, "OTRO", session: 7);
        await InsertSignInAsync("2607010800", "02", "OTRO", session: 40);

        var session = await SignInAsync();

        Assert.That(session.Number, Is.EqualTo(8));
    }

    [Test]
    public async Task ShouldNotRepeatSessionNumbersWhenSigningInConcurrently()
    {
        var data = new AuthenticationData(await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f)));

        var numbers = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(_ => data.RegisterSignInAsync("2607151130", Station, "U01", "1.0.0")));

        Assert.That(numbers.Order(), Is.EqualTo(Enumerable.Range(0, 10).Select(i => (long)i)));
    }

    [Test]
    public async Task ShouldIgnoreCaseInThePasswordAsTheLegacyDoes()
    {
        await InsertUserAsync();

        var session = await SignInAsync(password: Password.ToUpperInvariant());

        Assert.That(session.User.Codigo, Is.EqualTo("U01"));
    }

    [TestCase(UserName, "incorrecta")]
    [TestCase(UserName, "Sintetica")]
    [TestCase("No Existe", Password)]
    [TestCase("No Existe", "????")]
    [TestCase("' OR '1'='1", Password)]
    public async Task ShouldRejectInvalidCredentialsWithAGenericMessage(string userName, string password)
    {
        await InsertUserAsync();

        await AssertRejectedAsync(userName, password);
    }

    [TestCase((short)0)]
    [TestCase((short)2)]
    [TestCase(null)]
    public async Task ShouldRejectDisabledUser(short? enabled)
    {
        await InsertUserAsync(enabled: enabled);

        await AssertRejectedAsync(UserName, Password);
    }

    [Test]
    public async Task ShouldRejectSupportAccounts()
    {
        await InsertUserAsync(admin: 2);

        await AssertRejectedAsync(UserName, Password);
    }

    [Test]
    public async Task ShouldRejectAdministratorWithAShortStoredPassword()
    {
        await InsertUserAsync(admin: 1, password: "abc");

        await AssertRejectedAsync(UserName, "abc");
    }

    [Test]
    public async Task ShouldSignInAdministrator()
    {
        await InsertUserAsync(admin: 1);

        var session = await SignInAsync();

        Assert.That(session.User.EsAdmin, Is.True);
        Assert.That(session.User.EsSoporte, Is.False);
    }

    [Test]
    public async Task ShouldRejectAmbiguousUserName()
    {
        await InsertUserAsync();
        await InsertUserAsync();

        await AssertRejectedAsync(UserName, Password);
    }

    [TestCase("", Password, Station)]
    [TestCase(UserName, "", Station)]
    [TestCase(UserName, "claveDemasiadoLarga", Station)]
    [TestCase(UserName, Password, "")]
    [TestCase(UserName, Password, "123456")]
    public async Task ShouldValidateTheRequest(string userName, string password, string station)
    {
        await Assert.ThrowsAsync<ValidationException>(() => SignInAsync(userName, password, station));

        Assert.That(_session.Current, Is.Null);
    }

    [Test]
    public async Task ShouldNotSignInTwice()
    {
        await InsertUserAsync();
        await SignInAsync();

        await Assert.ThrowsAsync<ConflictException>(() => SignInAsync());

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ingresosL"), Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldMarkOnlyTheCurrentSessionAsClosedOnSignOut()
    {
        await InsertUserAsync();
        await InsertSignInAsync("2607010800", Station, "OTRO", session: 3);
        await InsertSignInAsync("2607010800", "02", "OTRO", session: 4);
        await SignInAsync();

        await _service.SignOutAsync();

        Assert.That(_session.Current, Is.Null);
        Assert.That(
            await ScalarAsync<string>(
                """
                SELECT STRING_AGG(CONCAT(estacion, ':', sesion, ':', condicion), ',') WITHIN GROUP (ORDER BY estacion, sesion)
                FROM ingresosL
                """),
            Is.EqualTo("01:3:1,01:4:2,02:4:1"));
    }

    [Test]
    public async Task ShouldDoNothingWhenSigningOutWithoutSession()
    {
        await InsertSignInAsync("2607010800", Station, "OTRO", session: 0);

        await _service.SignOutAsync();

        Assert.That(await ScalarAsync<short>("SELECT condicion FROM ingresosL"), Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldDetectAClosureRequestedForTheCurrentSession()
    {
        await InsertUserAsync();
        Assert.That(await _service.IsClosureRequestedAsync(), Is.False);

        await SignInAsync();
        Assert.That(await _service.IsClosureRequestedAsync(), Is.False);

        await ExecuteAsync("UPDATE ingresosL SET cierre = 1");
        Assert.That(await _service.IsClosureRequestedAsync(), Is.True);

        await ExecuteAsync("UPDATE ingresosL SET condicion = 2");
        Assert.That(await _service.IsClosureRequestedAsync(), Is.False);
    }

    [Test]
    public async Task ShouldReturnTheTimeSinceTheLastSignInOfTheUser()
    {
        await InsertUserAsync();
        await InsertSignInAsync("2607100900", Station, "U01", session: 0);
        await InsertSignInAsync("2607130945", Station, "U01", session: 1);
        await InsertSignInAsync("2607151100", Station, "OTRO", session: 2);

        var elapsed = await _service.GetTimeSinceLastSignInAsync(Station, UserName);

        Assert.That(elapsed, Is.EqualTo(new TimeSpan(2, 1, 45, 0)));
    }

    [Test]
    public async Task ShouldReturnZeroWhenThereIsNoPreviousSignIn()
    {
        await InsertUserAsync();

        Assert.That(await _service.GetTimeSinceLastSignInAsync(Station, UserName), Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public async Task ShouldBeRegisteredSharingTheCurrentSession()
    {
        var service = await WithServiceAsync((IAuthenticationService s) => Task.FromResult(s));
        var current = await WithServiceAsync((ICurrentSession s) => Task.FromResult(s));
        var concrete = await WithServiceAsync((CurrentSession s) => Task.FromResult(s));

        Assert.That(service, Is.InstanceOf<AuthenticationService>());
        Assert.That(current, Is.SameAs(concrete));
    }

    private Task<SessionInfo> SignInAsync(
        string userName = UserName, string password = Password, string station = Station)
    {
        return _service.SignInAsync(new SignInRequest { UserName = userName, Password = password, Station = station });
    }

    private async Task AssertRejectedAsync(string userName, string password)
    {
        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => SignInAsync(userName, password));

        Assert.That(exception!.Message, Is.EqualTo(AuthenticationService.InvalidCredentialsMessage));
        Assert.That(_session.Current, Is.Null);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ingresosL"), Is.Zero);
    }

    private static Task InsertUserAsync(
        string password = Password, short admin = 0, short? enabled = 1, string role = "TM")
    {
        return InsertAsync("usuariosL", new
        {
            codigo = "U01",
            nombre = UserName,
            acceso = password,
            admin,
            perfil = "1010",
            habilitado = enabled,
            funcion = role,
            correo = "prueba@example.test",
            predeterminado = (short)0,
        });
    }

    private static Task InsertSignInAsync(string timestamp, string station, string userCode, long session)
    {
        return InsertAsync("ingresosL", new
        {
            fechahora = timestamp,
            estacion = station,
            usuario = userCode,
            version = "1.0.0",
            sesion = session,
            estado = (short)0,
            condicion = (short)1,
            cierre = (short)0,
        });
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
