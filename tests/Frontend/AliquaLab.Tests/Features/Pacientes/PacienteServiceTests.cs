using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Application.Features.Pacientes.Services;
using AliquaLab.Application.Features.Pacientes.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Tests.Infrastructure;

namespace AliquaLab.Tests.Features.Pacientes;

/// <summary>Todos los pacientes, RUT y nombres son inventados.</summary>
[TestFixture]
public class PacienteServiceTests : LabDatabaseFixture
{
    private const string Station = "02";

    private static readonly string FirstRut = Rut.FromNumber(11_111_111).ToString();
    private static readonly string SecondRut = Rut.FromNumber(2_222_222).ToString();

    private CurrentSession _session = null!;
    private PacienteService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(
            Permission.Pacientes,
            Permission.OrdenesIngreso,
            Permission.OrdenesModificacionPaciente,
            Permission.HistoricoPaciente);

        var data = await WithServiceAsync((IPacienteData d) => Task.FromResult(d));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();

        var calendar = new ClinicalCalendar();
        _service = new PacienteService(
            data,
            lookups,
            _session,
            new AuthorizationService(_session),
            new PacienteInputValidator(TimeProvider.System, calendar),
            new PacienteSearchRequestValidator(),
            TimeProvider.System,
            calendar);
    }

    [Test]
    public async Task ShouldCreateAPatientWithTheLegacyFormats()
    {
        await InsertSequenceAsync(100);

        var id = await _service.CreateAsync(new PacienteInput
        {
            Cedula = "111111111",
            Nombre = "  PERSONA O'FICTICIA ",
            Sexo = "Femenino",
            FechaNacimiento = new DateOnly(1980, 3, 5),
            Elemento15 = "dato de prueba",
        });

        var patient = await _service.GetAsync(id);

        Assert.Multiple(async () =>
        {
            Assert.That(id, Is.EqualTo("101"));
            Assert.That(patient.Cedula, Is.EqualTo(FirstRut));
            Assert.That(patient.Nombre, Is.EqualTo("PERSONA O'FICTICIA"));
            Assert.That(patient.FechaNacimiento, Is.EqualTo(new DateOnly(1980, 3, 5)));
            Assert.That(patient.Edad, Does.Contain("años"));
            Assert.That(patient.Elemento15, Is.EqualTo("dato de prueba"));
            Assert.That(
                await ScalarAsync<string>("SELECT fnacimiento + '|' + propio FROM pacientesL WHERE id = '101'"),
                Is.EqualTo("05.03.1980|"));
            Assert.That(await SequenceAsync(string.Empty), Is.EqualTo(101));
        });
    }

    [Test]
    public async Task ShouldStartTheSequenceAfterTheHighestIdAndSkipUsedNumbers()
    {
        await InsertPatientAsync("9", "UNO PRUEBA");
        await InsertPatientAsync("40", "DOS PRUEBA");

        var first = await _service.CreateAsync(new PacienteInput { Nombre = "TRES PRUEBA" });
        await InsertPatientAsync("42", "INGRESADO POR OTRO SISTEMA");
        var second = await _service.CreateAsync(new PacienteInput { Nombre = "CUATRO PRUEBA" });
        var third = await _service.CreateAsync(new PacienteInput { Nombre = "CINCO PRUEBA" });

        Assert.That(new[] { first, second, third }, Is.EqualTo(new[] { "41", "43", "44" }));
    }

    [Test]
    public async Task ShouldUseTheSequenceOfTheStationWhenTheLabNumbersByStation()
    {
        await InsertParametersAsync(byStation: 1);
        await InsertSequenceAsync(100);

        var id = await _service.CreateAsync(new PacienteInput { Nombre = "PERSONA PRUEBA" });

        Assert.Multiple(async () =>
        {
            Assert.That(id, Is.EqualTo("2000001"));
            Assert.That(await SequenceAsync(Station), Is.EqualTo(2_000_001));
            Assert.That(await SequenceAsync(string.Empty), Is.EqualTo(100));
        });
    }

    [Test]
    public async Task ShouldNotRepeatIdsWhenCreatingAtTheSameTime()
    {
        await InsertSequenceAsync(0);

        var ids = await Task.WhenAll(
            Enumerable.Range(1, 8).Select(n => _service.CreateAsync(new PacienteInput { Nombre = $"PRUEBA {n}" })));

        Assert.That(ids, Is.Unique);
    }

    [Test]
    public async Task ShouldRejectAnInvalidRutWithoutRepeatingIt()
    {
        var input = new PacienteInput { Cedula = "11.111.111-2", Nombre = "PERSONA PRUEBA" };

        var error = await ThrowsAsync<ValidationException>(() => _service.CreateAsync(input));

        Assert.Multiple(async () =>
        {
            Assert.That(error.Errors.Single().PropertyName, Is.EqualTo(nameof(PacienteInput.Cedula)));
            Assert.That(error.Errors.Single().Message, Does.Not.Contain("111"));
            Assert.That(await CountPatientsAsync(), Is.Zero);
        });
    }

    [Test]
    public async Task ShouldAcceptAnyDocumentWhenTheLabDoesNotCheckTheDigit()
    {
        await InsertParametersAsync(checkDigit: 0);

        var id = await _service.CreateAsync(new PacienteInput { Cedula = "ab-123", Nombre = "PERSONA PRUEBA" });

        Assert.That((await _service.GetAsync(id)).Cedula, Is.EqualTo("AB-123"));
    }

    [Test]
    public async Task ShouldStoreAPassportDocumentWithItsSuffix()
    {
        var id = await _service.CreateAsync(new PacienteInput { Cedula = "x98765p", Nombre = "PERSONA PRUEBA" });

        Assert.That((await _service.GetAsync(id)).Cedula, Is.EqualTo("X98765-P"));
    }

    [Test]
    public async Task ShouldNotCreateTwoPatientsWithTheSameDocument()
    {
        await _service.CreateAsync(new PacienteInput { Cedula = FirstRut, Nombre = "PERSONA PRUEBA" });

        await ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(new PacienteInput { Cedula = "11111111-1", Nombre = "OTRA PRUEBA" }));

        Assert.That(await CountPatientsAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldRequireTheNameAndTheFieldsTheLabDemands()
    {
        var missingName = await ThrowsAsync<ValidationException>(() => _service.CreateAsync(new PacienteInput()));

        await InsertParametersAsync(required: 1);
        var missingFields = await ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(new PacienteInput { Nombre = "PERSONA PRUEBA" }));

        Assert.Multiple(() =>
        {
            Assert.That(missingName.ToDictionary().Keys, Does.Contain(nameof(PacienteInput.Nombre)));
            Assert.That(
                missingFields.ToDictionary().Keys,
                Is.EquivalentTo(new[] { "Cedula", "Sexo", "Edad" }));
        });
    }

    [Test]
    public async Task ShouldRejectAFutureBirthDate()
    {
        var input = new PacienteInput { Nombre = "PERSONA PRUEBA", FechaNacimiento = new DateOnly(2999, 1, 1) };

        await ThrowsAsync<ValidationException>(() => _service.CreateAsync(input));
    }

    [Test]
    public async Task ShouldAssignTheAgeGroup()
    {
        await InsertAsync("elementosdetL", new { numero = 45, codigo = "NIN", inicial = 0, cupo = 14, compacto = "años" });
        await InsertAsync("elementosdetL", new { numero = 45, codigo = "ADU", inicial = 15, cupo = 200, compacto = "años" });

        var id = await _service.CreateAsync(
            new PacienteInput { Nombre = "PERSONA PRUEBA", FechaNacimiento = new DateOnly(1970, 1, 1) });

        Assert.That((await _service.GetAsync(id)).GrupoEtario, Is.EqualTo("ADU"));
    }

    [Test]
    public async Task ShouldUpdateAPatientKeepingTheEntryDate()
    {
        await InsertPatientAsync("7", "NOMBRE ANTERIOR", FirstRut, entry: "01.02.2020");

        await _service.UpdateAsync("7", new PacienteInput { Cedula = SecondRut, Nombre = "NOMBRE NUEVO" });

        var patient = await _service.GetAsync("7");

        Assert.Multiple(() =>
        {
            Assert.That(patient.Nombre, Is.EqualTo("NOMBRE NUEVO"));
            Assert.That(patient.Cedula, Is.EqualTo(SecondRut));
            Assert.That(patient.FechaIngreso, Is.EqualTo("01.02.2020"));
        });
    }

    [Test]
    public async Task ShouldKeepAnUnreadableBirthDateWhenEditingOtherFields()
    {
        await InsertAsync(
            "pacientesL", new { id = "7", nombre = "NOMBRE ANTERIOR", fnacimiento = "sin dato", propio = string.Empty });

        await _service.UpdateAsync("7", new PacienteInput { Nombre = "NOMBRE NUEVO" });

        Assert.That(
            await ScalarAsync<string>("SELECT fnacimiento FROM pacientesL WHERE id = '7'"), Is.EqualTo("sin dato"));
    }

    [Test]
    public async Task ShouldAllowCorrectingAnOldRecordWithAnInvalidRut()
    {
        await InsertPatientAsync("7", "NOMBRE ANTERIOR", "11.111.111-9");

        await _service.UpdateAsync("7", new PacienteInput { Cedula = "11.111.111-9", Nombre = "NOMBRE NUEVO" });

        Assert.That((await _service.GetAsync("7")).Cedula, Is.EqualTo("11.111.111-9"));
        await ThrowsAsync<ValidationException>(
            () => _service.UpdateAsync("7", new PacienteInput { Cedula = "11.111.111-8", Nombre = "NOMBRE NUEVO" }));
    }

    [Test]
    public async Task ShouldNotUpdateToTheDocumentOfAnotherPatient()
    {
        await InsertPatientAsync("1", "UNO PRUEBA", FirstRut);
        await InsertPatientAsync("2", "DOS PRUEBA", SecondRut);

        await ThrowsAsync<ConflictException>(
            () => _service.UpdateAsync("2", new PacienteInput { Cedula = FirstRut, Nombre = "DOS PRUEBA" }));
        await ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync("99", new PacienteInput { Nombre = "NADIE" }));
    }

    [TestCase("111111111")]
    [TestCase("11111111-1")]
    [TestCase("11.111.111-1")]
    [TestCase("11.1??.111-1")]
    public async Task ShouldSearchByRutInAnyFormat(string text)
    {
        await InsertPatientAsync("1", "UNO PRUEBA", FirstRut);
        await InsertPatientAsync("2", "DOS PRUEBA", SecondRut);

        var page = await _service.SearchAsync(new PacienteSearchRequest { Documento = text });

        Assert.That(page.Items.Select(p => p.Id), Is.EqualTo(new[] { "1" }));
    }

    [Test]
    public async Task ShouldSearchByNameWordsInAnyOrder()
    {
        await InsertPatientAsync("1", "ANA MARIA ROJAS INVENTADA");
        await InsertPatientAsync("2", "ROJAS SOTO ANA");
        await InsertPatientAsync("3", "PEDRO ROJAS");

        var contains = await _service.SearchAsync(new PacienteSearchRequest { Nombre = "ana  rojas" });
        var prefix = await _service.SearchAsync(
            new PacienteSearchRequest { Nombre = "rojas", NombreDesdeElInicio = true });

        Assert.Multiple(() =>
        {
            Assert.That(contains.Items.Select(p => p.Id), Is.EqualTo(new[] { "1", "2" }));
            Assert.That(prefix.Items.Select(p => p.Id), Is.EqualTo(new[] { "2" }));
        });
    }

    [Test]
    public async Task ShouldSearchByPassportInEitherColumn()
    {
        await InsertPatientAsync("1", "UNO PRUEBA", passport: "AB123");
        await InsertPatientAsync("2", "DOS PRUEBA", "AB123-P");
        await InsertPatientAsync("3", "TRES PRUEBA", passport: "ZZ999");

        var page = await _service.SearchAsync(new PacienteSearchRequest { Pasaporte = "AB123" });

        Assert.That(page.Items.Select(p => p.Id), Is.EquivalentTo(new[] { "1", "2" }));
    }

    [Test]
    public async Task ShouldPaginateTheSearch()
    {
        for (var n = 1; n <= 5; n++)
        {
            await InsertPatientAsync($"{n}", $"PRUEBA {n}");
        }

        var second = await _service.SearchAsync(
            new PacienteSearchRequest { Nombre = "PRUEBA", PageNumber = 2, PageSize = 2 });
        var beyond = await _service.SearchAsync(
            new PacienteSearchRequest { Nombre = "PRUEBA", PageNumber = 9, PageSize = 2 });

        Assert.Multiple(() =>
        {
            Assert.That(second.Items.Select(p => p.Id), Is.EqualTo(new[] { "3", "4" }));
            Assert.That(second.TotalCount, Is.EqualTo(5));
            Assert.That(second.TotalPages, Is.EqualTo(3));
            Assert.That(beyond.Items, Is.Empty);
            Assert.That(beyond.TotalCount, Is.EqualTo(5));
        });
    }

    [TestCase("%%%")]
    [TestCase("___")]
    [TestCase("' OR 1=1 --")]
    public async Task ShouldTreatWildcardsAndQuotesAsText(string name)
    {
        await InsertPatientAsync("1", "UNO PRUEBA");

        var page = await _service.SearchAsync(new PacienteSearchRequest { Nombre = name });

        Assert.That(page.Items, Is.Empty);
    }

    [TestCase(null, null)]
    [TestCase("ab", null)]
    [TestCase(null, "1??")]
    public async Task ShouldRejectASearchThatIsTooBroad(string? name, string? document)
    {
        await ThrowsAsync<ValidationException>(
            () => _service.SearchAsync(new PacienteSearchRequest { Nombre = name, Documento = document }));
    }

    [Test]
    public async Task ShouldFindByDocument()
    {
        await InsertPatientAsync("9", "UNO PRUEBA", FirstRut);
        await InsertPatientAsync("10", "UNO PRUEBA REPETIDO", FirstRut);

        Assert.That((await _service.FindByDocumentAsync("111111111"))?.Id, Is.EqualTo("10"));
        Assert.That(await _service.FindByDocumentAsync(SecondRut), Is.Null);
        Assert.That(await _service.FindByDocumentAsync(" "), Is.Null);
    }

    [Test]
    public async Task ShouldImportASpreadsheetSkippingExistingAndInvalidRows()
    {
        await InsertPatientAsync("1", "YA EXISTE", FirstRut);
        var table = new SpreadsheetTable(
            ["cedula", "dv", "nombres", "paterno", "materno", "sexo", "nacimiento"],
            [
                ["11111111", "1", "ya", "existe", "", "1", ""],
                ["2222222", SecondRut[^1..], "luis", "d'prueba", "soto", "hombre", new DateTime(1990, 5, 4)],
                ["2222222", SecondRut[^1..], "luis", "repetido", "", "", ""],
                ["", "", "sin", "documento", "", "mujer", "04-05-1990"],
                ["33333333", "0", "rut", "malo", "", "", ""],
                ["", "", "", "", "", "", ""],
                ["", "", "", "", "", "1", ""],
            ]);

        var result = await _service.ImportAsync(table, FormatoNombre.ApellidosComaNombres);

        var imported = await _service.FindByDocumentAsync(SecondRut);

        Assert.Multiple(async () =>
        {
            Assert.That(result.Leidos, Is.EqualTo(6));
            Assert.That(result.Incorporados, Is.EqualTo(2));
            Assert.That(result.Existentes, Is.EqualTo(2));
            Assert.That(result.Rechazados.Select(r => r.Fila), Is.EqualTo(new[] { 6, 8 }));
            Assert.That(imported?.Nombre, Is.EqualTo("D PRUEBA SOTO, LUIS"));
            Assert.That(imported?.Sexo, Is.EqualTo("Masculino"));
            Assert.That(imported?.FechaNacimiento, Is.EqualTo(new DateOnly(1990, 5, 4)));
            Assert.That(await CountPatientsAsync(), Is.EqualTo(3));
        });
    }

    [Test]
    public async Task ShouldRejectASpreadsheetWithMissingColumns()
    {
        var table = new SpreadsheetTable(["cedula"], []);

        await ThrowsAsync<ValidationException>(() => _service.ImportAsync(table, FormatoNombre.NombreCompleto));
    }

    [Test]
    public async Task ShouldReadTheHistoryOfAPatient()
    {
        await InsertPatientAsync("1", "UNO PRUEBA");
        await InsertOrderAsync(unico: 10, patient: "1", date: new DateOnly(2024, 2, 3), table: "202402");
        await InsertOrderAsync(unico: 11, patient: "1", date: new DateOnly(2024, 2, 9), table: "202402");
        await InsertOrderAsync(unico: 5, patient: "1", date: new DateOnly(2001, 1, 1), table: "200101");
        await InsertOrderAsync(unico: 12, patient: "2", date: new DateOnly(2024, 2, 9), table: "202402");
        await InsertAsync("ordenesL202402", new { unico = 11L, orden = 1L, cuenta = "CTA-1" });
        await InsertRequestAsync(11, 1, "EX1", "Validado", "a|b|PAR|7,5");
        await InsertRequestAsync(11, 2, "EX2", "Eliminado", "a|b|PAR|0");

        var history = await _service.GetHistoryAsync("1");

        Assert.That(history.Items.Select(o => o.Unico), Is.EqualTo(new long[] { 11, 10, 5 }));
        var latest = history.Items.First();
        Assert.Multiple(() =>
        {
            Assert.That(history.TotalCount, Is.EqualTo(3));
            Assert.That(latest.Fecha, Is.EqualTo(new DateOnly(2024, 2, 9)));
            Assert.That(latest.Cuenta, Is.EqualTo("CTA-1"));
            Assert.That(latest.Examenes.Select(e => e.Codigo), Is.EqualTo(new[] { "EX1" }));
            Assert.That(latest.Examenes[0].Resultados.Single().Codigo, Is.EqualTo("PAR"));
            Assert.That(latest.Examenes[0].Resultados.Single().Valor, Is.EqualTo("7,5"));
            Assert.That(history.Items.Last().Examenes, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldShowTheVisibleNumberRatherThanTheKeyWithUniqueNumbering()
    {
        await InsertPatientAsync("1", "UNO PRUEBA");
        await InsertAsync(
            "ordenesL",
            new { unico = 500L, interno = 7L, idpaciente = "1", dd = 3, mm = 2, aa = 2024, tabla = "202402" });

        var history = await _service.GetHistoryAsync("1");

        Assert.That(history.Items.Single().Numero, Is.EqualTo(7));
    }

    [Test]
    public async Task ShouldRequireASessionAndPermissions()
    {
        await InsertPatientAsync("1", "UNO PRUEBA");

        SignIn();
        await ThrowsAsync<ForbiddenAccessException>(
            () => _service.CreateAsync(new PacienteInput { Nombre = "PERSONA PRUEBA" }));
        await ThrowsAsync<ForbiddenAccessException>(
            () => _service.UpdateAsync("1", new PacienteInput { Nombre = "PERSONA PRUEBA" }));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetHistoryAsync("1"));

        _session.Clear();
        await ThrowsAsync<ForbiddenAccessException>(
            () => _service.SearchAsync(new PacienteSearchRequest { Nombre = "PRUEBA" }));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetAsync("1"));
    }

    [Test]
    public async Task ShouldDescribeTheFormRules()
    {
        await InsertParametersAsync(required: 1);
        await InsertAsync("elementosdefL", new { numero = 12, nombre = "Segundo", tipo = "P", posicion = 2 });
        await InsertAsync("elementosdefL", new { numero = 11, nombre = "Primero", tipo = "P", posicion = 1 });
        await InsertAsync("elementosdefL", new { numero = 13, nombre = "De otro tipo", tipo = "O", posicion = 3 });

        var settings = await _service.GetFormSettingsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(settings.ValidaRut, Is.True);
            Assert.That(settings.CedulaObligatoria, Is.True);
            Assert.That(settings.CamposAdicionales.Select(c => c.Numero), Is.EqualTo(new[] { 11, 12 }));
        });
    }

    private static async Task<TException> ThrowsAsync<TException>(Func<Task> action)
        where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException exception)
        {
            return exception;
        }

        Assert.Fail($"Se esperaba {typeof(TException).Name}.");
        throw new InvalidOperationException();
    }

    private static Task InsertPatientAsync(
        string id, string name, string document = "", string passport = "", string entry = "")
    {
        return InsertAsync("pacientesL", new
        {
            id,
            nombre = name,
            cedula = document,
            pasaporte = passport,
            fingreso = entry,
            propio = string.Empty,
        });
    }

    private static Task InsertSequenceAsync(long value)
    {
        return InsertAsync("correlativosL", new { tipo = "P", correlativo = value, elemento = string.Empty });
    }

    private static Task<long> SequenceAsync(string station)
    {
        return ScalarAsync<long>(
            "SELECT correlativo FROM correlativosL WHERE tipo = 'P' AND elemento = @station", new { station });
    }

    private static Task<int> CountPatientsAsync()
    {
        return ScalarAsync<int>("SELECT COUNT(*) FROM pacientesL");
    }

    private static Task InsertParametersAsync(short checkDigit = 1, short required = 0, short byStation = 0)
    {
        return InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Sintetico",
            digito = checkDigit,
            cedulaobl = required,
            sexoobl = required,
            edadobl = required,
            origen = byStation,
            orden = "unico",
            alcance = (short)0,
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

    private static Task InsertOrderAsync(long unico, string patient, DateOnly date, string table)
    {
        return InsertAsync("ordenesL", new
        {
            unico,
            idpaciente = patient,
            dd = date.Day,
            mm = date.Month,
            aa = date.Year,
            tabla = table,
            fabsoluta = FechaLegacy.ToAbsoluteDate(date),
        });
    }

    private static Task InsertRequestAsync(long unico, short line, string exam, string status, string result)
    {
        // La tabla mensual de referencia tiene columnas obligatorias que aquí no importan.
        return ExecuteAsync(
            """
            DECLARE @columns nvarchar(max) = N'', @values nvarchar(max) = N'';
            SELECT @columns += N', ' + QUOTENAME(c.name),
                   @values += CASE WHEN TYPE_NAME(c.system_type_id) LIKE '%char' THEN N', N''''' ELSE N', 0' END
            FROM sys.columns c
            WHERE c.object_id = OBJECT_ID(N'dbo.peticionesL202402') AND c.is_nullable = 0 AND c.default_object_id = 0
              AND c.name NOT IN ('unico', 'linea', 'examen', 'estado', 'lineas', 'resultado1');
            DECLARE @sql nvarchar(max) =
                N'INSERT INTO dbo.peticionesL202402 (unico, linea, examen, estado, lineas, resultado1' + @columns
                + N') VALUES (@unico, @line, @exam, @status, 1, @result' + @values + N')';
            EXEC sp_executesql @sql,
                N'@unico bigint, @line smallint, @exam nvarchar(50), @status nvarchar(50), @result nvarchar(250)',
                @unico, @line, @exam, @status, @result;
            """,
            new { unico, line, exam, status, result });
    }

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, Station, 0, DateTimeOffset.UnixEpoch));
    }
}
