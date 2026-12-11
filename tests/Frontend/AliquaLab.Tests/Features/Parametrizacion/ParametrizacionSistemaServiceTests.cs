using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Application.Features.Parametrizacion.Services;
using AliquaLab.Application.Features.Parametrizacion.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Data.Features.Parametrizacion;
using AliquaLab.Infrastructure.Data.Legacy;
using AliquaLab.Tests.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Parametrizacion;

/// <summary>Parámetros inventados sobre la base efímera; las claves van a un almacén en una carpeta temporal.</summary>
[TestFixture]
public class ParametrizacionSistemaServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private ProtectedSettingsStore _store = null!;
    private ParametrizacionSistemaService _service = null!;
    private HashSet<string> _originalTables = [];
    private string _directory = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(admin: true);
        _directory = Directory.CreateTempSubdirectory("aliqualab-").FullName;
        _store = new ProtectedSettingsStore(Path.Combine(_directory, "connection.dat"));

        var factory = await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        _service = new ParametrizacionSistemaService(
            new ParametrizacionData(factory, _store),
            new MonthlyTableResolver(factory),
            lookups,
            _session,
            new AuthorizationService(_session),
            new ClinicalCalendar(),
            TimeProvider.System,
            new NumeracionOrdenesValidator(),
            new OpcionesSistemaValidator(),
            new ConexionWebValidator(),
            new ConfiguracionRemotaValidator(),
            new ConfiguracionEstacionValidator(),
            NullLogger<ParametrizacionSistemaService>.Instance);
        _originalTables = await TableNamesAsync();

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio",
            licencia = "NO-TOCAR",
            serie = "S1",
            servidor = "01",
            critico = 0,
            id = "A",
            pendientes = 0,
            acceso = 7,
            exclusiones = "",
            contenido = 0,
            resiguales = 0,
            eliminacion = 0,
            colinf = 3,
            encabezados = "encabezado",
            alcance = 2,
            separados = 0,
            externo = 0,
            bdweb = "db.invalid;webbd;usuario;clave-vieja",
            ftpweb = "ftp.invalid;sub;usuarioftp;clave-ftp",
            frecuencias = "0001508:300000000000",
        });
    }

    [TearDown]
    public async Task CleanUpAsync()
    {
        foreach (var table in (await TableNamesAsync()).Except(_originalTables))
        {
            await ExecuteAsync($"DROP TABLE [dbo].[{table}]");
        }

        Directory.Delete(_directory, recursive: true);
    }

    [Test]
    public async Task ShouldSaveNumberingWithoutTouchingOtherColumns()
    {
        var numbering = new NumeracionOrdenes
        {
            Numeracion = "manual", Orden = "gmensual", Inicial = "", Bloqueo = BloqueoOrdenes.Grupal,
        };

        await _service.SaveNumberingAsync(numbering);

        Assert.That(await _service.GetNumberingAsync(), Is.EqualTo(numbering with { Inicial = "1" }));
        Assert.That(await UntouchedAsync(), Is.EqualTo("Laboratorio Ficticio|NO-TOCAR|S1|7|3|encabezado|2"));
        await Assert.ThatAsync(
            () => _service.SaveNumberingAsync(numbering with { Orden = "quincenal" }),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldRoundTripAllOptions()
    {
        var options = new OpcionesSistema
        {
            Generico = "Examen",
            Prestacion = "Prestación",
            DocPago = "Bono",
            DocIngreso = "Orden",
            Confirmado = "Confirmado",
            Exclusiones = "X",
            Digito = DigitoVerificador.PermitirInvalido,
            Valor = ModoValor.Dual,
            PagoDirecto = true,
            Revision = OpcionesRevision.Revision | OpcionesRevision.Digitado,
            Mayusculas = true,
            Iniciales = OpcionesIniciales.Iniciales | OpcionesIniciales.Pab,
            Alternativo = IdentificadorAlternativo.IdAlternativo,
            NoPagos = true,
            Redundantes = Redundantes.DescartarPorPrestacion,
            SinExamenes = true,
            Acumulativo = OpcionesAcumulativo.SeleccionPorCodigo,
            Posiciones = OpcionesPosiciones.UltimoIngreso,
            MarcaSeparador = "*",
            MarcaPosicion = "D",
            MarcaAlteradoInferior = "<",
            MarcaAlteradoSuperior = ">",
            MarcaCriticoInferior = "<<",
            MarcaCriticoSuperior = ">>",
            Contenido = ContenidoInforme.Dividido,
            Automatico = true,
            Central = OpcionesCentral.Extendido,
            Subcarpetas = Subcarpetas.Mes,
            Incorporacion = Incorporacion.OS,
            Vih = 5,
            Origen = true,
            Modo = true,
            Criticos = true,
            Pendientes = InformePendientes.Aparte,
            Recepcion = true,
            ResultadosIguales = true,
            EliminacionDefinitiva = true,
            NombresSeparados = true,
            Pre = true,
        };

        await _service.SaveOptionsAsync(options);

        Assert.That(await _service.GetOptionsAsync(), Is.EqualTo(options));
        Assert.That(await ScalarAsync<string>("SELECT marcas FROM parametrosgloL"), Is.EqualTo("*|D|<|>|<<|>>"));
        Assert.That(await UntouchedAsync(), Is.EqualTo("Laboratorio Ficticio|NO-TOCAR|S1|7|3|encabezado|2"));
        await Assert.ThatAsync(
            () => _service.SaveOptionsAsync(options with { DocPago = "" }), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveOptionsAsync(options with { MarcaSeparador = "|" }),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldSaveWebConnectionAndDisableItWithoutDatabase()
    {
        await _service.SaveWebConnectionAsync(new ConexionWeb
        {
            IdWeb = "W1", IdRed = 3, Id = "B", Integracion = 14, Multiple = 2, ConBaseDatos = false, Activa = true,
            AccesoWebAlternativo = true, Destino = 4,
        });

        var saved = await _service.GetWebConnectionAsync();
        Assert.That(saved.Activa, Is.False);
        Assert.That(saved.AccesoWebAlternativo, Is.True);
        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(idweb, '|', instancia2, '|', integracion, '|', sinbd, '|', accesowebalt, '|', externo) FROM parametrosgloL"),
            Is.EqualTo("W1|3|14|1|+|4"));
    }

    [Test]
    public async Task ShouldSaveValidityInLegacyFormat()
    {
        var validity = new VigenciaSistema(new DateOnly(2026, 3, 5), null);

        await _service.SaveValidityAsync(validity);

        Assert.That(await _service.GetValidityAsync(), Is.EqualTo(validity));
        Assert.That(await ScalarAsync<string>("SELECT finicio FROM parametrosgloL"), Is.EqualTo("05.03.2026"));
        await Assert.ThatAsync(
            () => _service.SaveValidityAsync(validity with { Termino = new DateOnly(2026, 1, 1) }),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldReadLegacyRemoteSettingsWithoutExposingPasswords()
    {
        var settings = await _service.GetRemoteSettingsAsync();

        Assert.That(
            settings.Accesos.Single(a => a is { Tipo: TipoAccesoRemoto.Ftp, Destino: DestinoRemoto.Principal }),
            Is.EqualTo(new AccesoRemoto(
                TipoAccesoRemoto.Ftp, DestinoRemoto.Principal, "ftp.invalid", "sub", "usuarioftp",
                OrigenClave.ColumnaLegacy)));
        Assert.That(settings.Accesos, Has.Count.EqualTo(6));
        Assert.That(settings.Frecuencias, Is.EqualTo(new[] { "15", "08:30", "", "" }));
    }

    [Test]
    public async Task ShouldKeepNewPasswordsOnlyInTheProtectedStore()
    {
        await _service.SaveRemoteSettingsAsync(new ConfiguracionRemotaInput(
            [
                new(TipoAccesoRemoto.Ftp, DestinoRemoto.Principal, "nuevo.invalid", "sub", "otro", "clave-nueva"),
                new(TipoAccesoRemoto.Ftp, DestinoRemoto.Secundario, "dos.invalid", "", "u2", "clave-dos"),
            ],
            ["", "5", "23:15", ""]));

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(ftpweb, '#', ftpweb2, '#', bdweb, '#', frecuencias) FROM parametrosgloL"),
            Is.EqualTo("nuevo.invalid;sub;otro;clave-ftp#dos.invalid;;u2;#db.invalid;webbd;usuario;clave-vieja#000000000523:1500000"));
        Assert.That(_store.ReadCredential("Ftp:web")!.Password, Is.EqualTo("clave-nueva"));
        Assert.That(_store.ReadCredential("Ftp:web2")!.UserName, Is.EqualTo("u2"));
        Assert.That(
            (await _service.GetRemoteSettingsAsync()).Accesos.Where(a => a.Clave == OrigenClave.Protegida).ToList(),
            Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldRemoveAClearedAccessAndRejectSeparators()
    {
        _store.SaveCredential("Ftp:web", new ProtectedCredential("usuarioftp", "clave-ftp"));
        string[] frequencies = ["", "", "", ""];

        await _service.SaveRemoteSettingsAsync(new ConfiguracionRemotaInput(
            [new(TipoAccesoRemoto.Ftp, DestinoRemoto.Principal, "", "", "")], frequencies));

        Assert.That(await ScalarAsync<string>("SELECT ftpweb FROM parametrosgloL"), Is.EqualTo(";;;"));
        Assert.That(_store.ReadCredential("Ftp:web"), Is.Null);
        await Assert.ThatAsync(
            () => _service.SaveRemoteSettingsAsync(new ConfiguracionRemotaInput(
                [new(TipoAccesoRemoto.Ftp, DestinoRemoto.Principal, "a;b", "", "u")], frequencies)),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveRemoteSettingsAsync(new ConfiguracionRemotaInput([], ["25:00", "", "", ""])),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldReorderPatientFields()
    {
        foreach (var number in new[] { 32, 26, 25, 24 })
        {
            await InsertAsync("elementosdefL", new { numero = number, nombre = $"Fijo {number}", obligatorio = 0 });
        }

        await InsertAsync("elementosdefL", new { numero = 41, tipo = "P", nombre = "Uno", posicion = 1, activo = 1, obligatorio = 0 });
        await InsertAsync("elementosdefL", new { numero = 42, tipo = "P", nombre = "Dos", posicion = 2, activo = 0, obligatorio = 0 });

        var fields = (await _service.GetPatientFieldsAsync()).ToList();
        Assert.That(fields.Select(f => f.Numero), Is.EqualTo(new[] { 32, 26, 25, 24, 41, 42 }));

        fields[1] = fields[1] with { Nombre = "Ignorado", Obligatorio = true };
        (fields[4], fields[5]) = (fields[5] with { Obligatorio = true }, fields[4]);
        await _service.SavePatientFieldsAsync(fields);

        var saved = await _service.GetPatientFieldsAsync();
        Assert.That(saved.Select(f => f.Numero), Is.EqualTo(new[] { 32, 26, 25, 24, 42, 41 }));
        Assert.That(saved[1].Nombre, Is.EqualTo("Fijo 26"));
        Assert.That(saved[1].Obligatorio, Is.True);
        Assert.That(saved[4].Activo, Is.True);
        await Assert.ThatAsync(
            () => _service.SavePatientFieldsAsync(saved.Skip(1).ToList()), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldRequireTheGroupFieldWithGroupedNumbering()
    {
        await _service.SaveNumberingAsync(new NumeracionOrdenes { Orden = "gdiario" });
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Centro", obligatorio = 0 });
        await InsertAsync("elementosdefL", new { numero = 5, tipo = "O", nombre = "Programa", posicion = 1, activo = 0 });

        var fields = (await _service.GetOrderFieldsAsync()).ToList();
        fields[1] = fields[1] with { EnResultados = true, EnIngresos = true };
        await _service.SaveOrderFieldsAsync(fields);

        var saved = await _service.GetOrderFieldsAsync();
        Assert.That(saved[0].Obligatorio, Is.True);
        Assert.That(saved[1], Is.EqualTo(new DatoSistema(5, "Programa", false, false, false, true, true)));
    }

    [Test]
    public async Task ShouldUpdateOnlyTheChosenCounter()
    {
        await InsertAsync("correlativosL", new { tipo = "D", correlativo = 10, dd = 1, mm = 3, aa = 2026 });
        await InsertAsync("correlativosL", new { tipo = "D", correlativo = 10, dd = 2, mm = 3, aa = 2026 });
        var counter = (await _service.GetCountersAsync()).Single(c => c.Dia == 2);

        await _service.UpdateCounterAsync(counter, 25);

        Assert.That((await _service.GetCountersAsync()).Select(c => c.Valor), Is.EqualTo(new[] { 25L, 10L }));
        await Assert.ThatAsync(() => _service.UpdateCounterAsync(counter, 30), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.UpdateCounterAsync(counter, -1), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldManageNetworkStations()
    {
        await InsertStationAsync("01");
        await InsertStationAsync("02");
        await InsertStationAsync("03");
        await InsertAsync("ingresosL", new { fechahora = "2603051200", estacion = "02", version = "9.9", sesion = 1, estado = 0, condicion = 0, cierre = 0 });
        var configuration = new ConfiguracionEstacion
        {
            Dedicado = "A", ImpresoraEtiquetas = 1, Puerto = "COM1", Formato = 2, Ancho = 3, Margen = 4,
            Separacion = 5, IngresoUnico = 1, Ingreso = 1,
        };

        await _service.RenameStationAsync("02", "Recepción");
        await _service.SaveStationAsync("02", configuration);

        var station = (await _service.GetStationsAsync()).Single(s => s.Codigo == "02");
        Assert.That(
            station,
            Is.EqualTo(new Estacion("02", "Recepción", false, "9.9", "05.03.2026", configuration)));

        // La 01 es el servidor y también la estación de la sesión.
        await Assert.ThatAsync(() => _service.DeleteStationAsync("01"), Throws.TypeOf<ConflictException>());
        await _service.SetServerStationAsync("02");
        await Assert.ThatAsync(() => _service.DeleteStationAsync("02"), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.DeleteStationAsync("01"), Throws.TypeOf<ConflictException>());
        await _service.DeleteStationAsync("03");

        Assert.That((await _service.GetStationsAsync()).Select(s => s.Codigo), Is.EqualTo(new[] { "01", "02" }));
        Assert.That(await ScalarAsync<string>("SELECT CONCAT(servidor, '|', serie) FROM parametrosgloL"), Is.EqualTo("02|"));
        await Assert.ThatAsync(() => _service.RenameStationAsync("99", "x"), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldCreateTheNextPeriod()
    {
        var next = await _service.GetNextPeriodAsync();
        Assert.That(next, Is.EqualTo((await _service.GetPeriodsAsync())[^1].Next()));

        Assert.That(await _service.CreatePeriodAsync(next), Is.True);
        Assert.That(await _service.CreatePeriodAsync(next), Is.False);

        Assert.That((await _service.GetPeriodsAsync())[^1], Is.EqualTo(next));
        await Assert.ThatAsync(
            () => _service.CreatePeriodAsync(new PeriodoMensual(1999, 1)), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldDeleteOnlyUnusedImages()
    {
        await ExecuteAsync("INSERT INTO imagenesL (id, tipo, descripcion, imagen) VALUES (1, N'formato', N'a', 0x010203), (2, N'usuario', N'b', NULL)");
        await InsertAsync("elementosinfL", new { conjunto = 4, ubicacion = "#1" });

        Assert.That((await _service.GetImagesAsync()).Select(i => i.Id), Is.EqualTo(new[] { 1L, 2L }));
        Assert.That(await _service.GetImageContentAsync(1), Is.EqualTo(new byte[] { 1, 2, 3 }));
        Assert.That(await _service.GetImageContentAsync(2), Is.Empty);
        Assert.That((await _service.GetImageUsageAsync(1)).Formatos, Is.EqualTo(new[] { 4 }));
        await Assert.ThatAsync(() => _service.DeleteImageAsync(1), Throws.TypeOf<ConflictException>());

        await _service.DeleteImageAsync(2);

        Assert.That((await _service.GetImagesAsync()).Select(i => i.Id), Is.EqualTo(new[] { 1L }));
        await Assert.ThatAsync(() => _service.DeleteImageAsync(2), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldRequireAnAdministrator()
    {
        SignIn(admin: false);

        await Assert.ThatAsync(() => _service.GetOptionsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveNumberingAsync(new NumeracionOrdenes()), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteImageAsync(1), Throws.TypeOf<ForbiddenAccessException>());
    }

    private static Task InsertStationAsync(string code) =>
        InsertAsync("parametroslocL", new { estacion = code, red = 1, puerto2 = "", historico = 0, @virtual = "", nombre = "" });

    private static Task<string?> UntouchedAsync() =>
        ScalarAsync<string>("SELECT CONCAT(laboratorio, '|', licencia, '|', serie, '|', acceso, '|', colinf, '|', encabezados, '|', alcance) FROM parametrosgloL");

    private static async Task<HashSet<string>> TableNamesAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        return [.. await connection.QueryAsync<string>("SELECT name FROM sys.tables")];
    }

    private void SignIn(bool admin)
    {
        var user = new Usuario { Codigo = "U1", Nombre = "Usuario Prueba", NivelAdministrador = admin ? 1 : 0 };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
