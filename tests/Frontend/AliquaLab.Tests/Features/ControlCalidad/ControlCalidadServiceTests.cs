using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Application.Features.ControlCalidad.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.ControlCalidad;

/// <summary>Todos los lotes, exámenes, perfiles y valores son inventados.</summary>
[TestFixture]
public class ControlCalidadServiceTests : LabDatabaseFixture
{
    private static readonly DateOnly Jan1 = new(2026, 1, 1);

    private CurrentSession _session = null!;
    private FakeLabelPrinter _printer = null!;
    private ControlCalidadService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        _printer = new FakeLabelPrinter();
        SignIn(Permission.ControlCalidad);

        var data = await WithServiceAsync((IControlCalidadData d) => Task.FromResult(d));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();

        _service = new ControlCalidadService(
            data,
            lookups,
            _printer,
            _session,
            new AuthorizationService(_session),
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<ControlCalidadService>.Instance);

        await InsertExamAsync("EX1", "Glucosa Ficticia", "Gluc");
        await InsertExamAsync("EX2", "Urea Ficticia", "Urea");
        await InsertExamAsync("NOC", "No Controlable", "NoC", controllable: 0);
        await InsertAsync("elementosdetL", new { numero = 2, codigo = "S1", nombre = "Sección Ficticia", selecto = 1 });
        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = string.Empty,
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = string.Empty, alcance = 0, separados = 0,
            externo = 0, preferencia = 12,
        });
    }

    [Test]
    public async Task ShouldListSectionsAndOnlyControllableExams()
    {
        var sections = await _service.GetSectionsAsync();
        var exams = await _service.GetExamsAsync();
        var bySection = await _service.GetExamsAsync("S9");

        Assert.Multiple(() =>
        {
            Assert.That(sections.Select(s => s.Code), Is.EqualTo(new[] { "S1" }));
            Assert.That(exams.Select(e => e.Codigo), Is.EqualTo(new[] { "EX1", "EX2" }));
            Assert.That(bySection, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldSaveALoteExamWithDerivedMeanAndDeviation()
    {
        await _service.SaveLoteExamAsync(new LoteExamenInput
        {
            Lote = " L100 ",
            Examen = "EX1",
            Seccion = "S1",
            Tecnica = "GLU",
            Inferior = "80",
            Superior = "120",
            Vencimiento = new DateOnly(2027, 5, 31),
        });

        var row = (await _service.GetLoteDefinitionsAsync(LoteFiltro.Todos)).Single();

        Assert.Multiple(() =>
        {
            Assert.That(row.Lote, Is.EqualTo("L100"));
            Assert.That(row.Alias, Is.EqualTo("L100"), "El legacy dejaba el alias vacío al crear un examen suelto.");
            Assert.That(row.Nivel, Is.EqualTo("Normal"));
            Assert.That(row.Media, Is.EqualTo("100.000"));
            Assert.That(row.Desviacion, Is.EqualTo("10.000"));
            Assert.That(row.Vencimiento, Is.EqualTo("20270531"));
            Assert.That(row.ExamenNombre, Is.EqualTo("Gluc"));
            Assert.That(row.SeccionNombre, Is.EqualTo("Sección Ficticia"));
            Assert.That(row.Habilitado, Is.True);
        });
    }

    [Test]
    public async Task ShouldUpdateAnExistingLoteExamWithoutTouchingItsAlias()
    {
        await _service.SaveLoteExamAsync(new LoteExamenInput { Lote = "L100", Examen = "EX1", Media = "90", Desviacion = "5" });
        await ExecuteAsync("UPDATE controlesdefL SET alias = 'Mi lote'");

        await _service.SaveLoteExamAsync(
            new LoteExamenInput { Lote = "L100", Examen = "EX1", Media = "95", Desviacion = "6", Habilitado = false });

        var rows = await _service.GetLoteDefinitionsAsync(LoteFiltro.Todos);

        Assert.Multiple(() =>
        {
            Assert.That(rows, Has.Count.EqualTo(1));
            Assert.That(rows[0].Alias, Is.EqualTo("Mi lote"));
            Assert.That(rows[0].Media, Is.EqualTo("95"));
            Assert.That(rows[0].Habilitado, Is.False);
        });
        Assert.That(await _service.GetLoteDefinitionsAsync(LoteFiltro.Habilitados), Is.Empty);
    }

    [Test]
    public async Task ShouldRejectInvalidLoteExams()
    {
        await ThrowsAsync<ValidationException>(() => _service.SaveLoteExamAsync(new LoteExamenInput { Examen = "EX1" }));
        await ThrowsAsync<ValidationException>(() => _service.SaveLoteExamAsync(new LoteExamenInput { Lote = "L1" }));
        await ThrowsAsync<ValidationException>(
            () => _service.SaveLoteExamAsync(new LoteExamenInput { Lote = new string('9', 26), Examen = "EX1" }));
        await ThrowsAsync<ValidationException>(() => _service.GetLoteDefinitionsAsync(LoteFiltro.PorLote));
    }

    [Test]
    public async Task ShouldSaveALoteGroupAndModifyIt()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1", "EX2"));

        var rows = await _service.GetLoteExamsAsync("L200");
        Assert.That(rows.Select(r => (r.Examen, r.Alias, r.Nivel)), Is.EqualTo(new[] { ("EX1", "Alias200", "Patológico"), ("EX2", "Alias200", "Patológico") }));

        await _service.SaveLoteGroupAsync(
            NewGroup("L200", "EX1") with { Nuevo = false, Nivel = "Normal", Quitar = ["EX2"] });

        rows = await _service.GetLoteExamsAsync("L200");
        Assert.That(rows.Select(r => (r.Examen, r.Nivel)), Is.EqualTo(new[] { ("EX1", "Normal") }));
    }

    [Test]
    public async Task ShouldRejectANewLoteThatExistsOrAnAliasOfAnotherLote()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        await ThrowsAsync<ConflictException>(() => _service.SaveLoteGroupAsync(NewGroup("L200", "EX2")));
        await ThrowsAsync<ConflictException>(() => _service.SaveLoteGroupAsync(NewGroup("L201", "EX1") with { Alias = "Alias200" }));
        await ThrowsAsync<ValidationException>(() => _service.SaveLoteGroupAsync(NewGroup("L202", "EX1", "EX1") with { Alias = "x" }));
        await ThrowsAsync<ValidationException>(() => _service.SaveLoteGroupAsync(new LoteGrupoInput { Lote = "L300", Nuevo = true }));
        Assert.That(await _service.GetLotesAsync(), Is.EqualTo(new[] { "L200" }), "Un grupo rechazado no deja nada a medias.");
    }

    [Test]
    public async Task ShouldRenameALoteInDefinitionsAndMeasurementsButNeverOverwriteAnother()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));
        await _service.SaveLoteGroupAsync(NewGroup("L201", "EX1") with { Alias = "Otro" });
        await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Valor = "10" });

        await ThrowsAsync<ConflictException>(() => _service.RenameLoteAsync("L200", "L201"));
        await ThrowsAsync<NotFoundException>(() => _service.RenameLoteAsync("L999", "L500"));

        await _service.RenameLoteAsync("L200", "L500");

        Assert.Multiple(async () =>
        {
            Assert.That((await _service.GetLoteExamsAsync("L500")).Count, Is.EqualTo(1));
            Assert.That(await _service.GetLoteExamsAsync("L200"), Is.Empty);
            Assert.That((await _service.GetMeasurementsAsync(Jan1, Jan1, MedicionFiltro.PorLote, lote: "L500")).Count, Is.EqualTo(1));
            Assert.That((await _service.GetLoteExamsAsync("L201")).Count, Is.EqualTo(1), "El otro lote no se toca.");
        });
    }

    [Test]
    public async Task ShouldDeleteALoteExamButKeepItsMeasurements()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1", "EX2"));
        await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Valor = "10" });

        await _service.DeleteLoteExamAsync("EX1", "L200");

        Assert.Multiple(async () =>
        {
            Assert.That((await _service.GetLoteExamsAsync("L200")).Select(r => r.Examen), Is.EqualTo(new[] { "EX2" }));
            Assert.That(await _service.GetMeasurementsAsync(Jan1, Jan1, MedicionFiltro.Todas), Has.Count.EqualTo(1));
        });
        await ThrowsAsync<NotFoundException>(() => _service.DeleteLoteExamAsync("EX1", "L200"));
    }

    [Test]
    public async Task ShouldNumberMeasurementsWithinTheDayAndUpdateByKey()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        int first = await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Valor = "100" });
        int second = await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Valor = "101" });
        int otherDay = await _service.SaveMeasurementAsync(
            new MedicionInput { Fecha = Jan1.AddDays(1), Lote = "L200", Examen = "EX1", Valor = "102" });
        await _service.SaveMeasurementAsync(
            new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Linea = 2, Valor = "105", Obs = "revisado", Habilitado = false });

        var rows = await _service.GetMeasurementsAsync(Jan1, Jan1.AddDays(1), MedicionFiltro.PorExamen, exam: "EX1");
        var one = await _service.GetMeasurementAsync(new MedicionClave(Jan1, "L200", "EX1", 2));

        Assert.Multiple(() =>
        {
            Assert.That((first, second, otherDay), Is.EqualTo((1, 2, 1)));
            Assert.That(rows.Select(r => (r.Fecha, r.Linea, r.Valor)), Is.EqualTo(new[] { (Jan1, 1, "100"), (Jan1, 2, "105"), (Jan1.AddDays(1), 1, "102") }));
            Assert.That(rows[0].Nivel, Is.EqualTo("Patológico"), "El nivel sale de la definición.");
            Assert.That((one!.Obs, one.Habilitado), Is.EqualTo(("revisado", false)));
        });
    }

    [Test]
    public async Task ShouldRejectInvalidMeasurementsAndMissingDeletes()
    {
        await ThrowsAsync<ValidationException>(() => _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L1", Examen = "EX1" }));
        await ThrowsAsync<ValidationException>(() => _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L1", Valor = "1" }));
        await ThrowsAsync<ValidationException>(
            () => _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L1", Examen = "EX1", Valor = "12345678901" }));
        await ThrowsAsync<ValidationException>(
            () => _service.GetMeasurementsAsync(Jan1.AddDays(1), Jan1, MedicionFiltro.Todas));
        await ThrowsAsync<NotFoundException>(() => _service.DeleteMeasurementAsync(new MedicionClave(Jan1, "L1", "EX1", 1)));
    }

    [Test]
    public async Task ShouldSaveADayCreatingMissingDefinitionsAndRefuseARepeatedDay()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        await _service.SaveDayAsync(new DiaControlInput
        {
            Lote = "L200",
            Fecha = Jan1,
            Hora = new TimeOnly(9, 30),
            Seccion = "S1",
            Nuevo = true,
            Filas = [new DiaControlFilaInput("EX1", 1, "100", "a", true), new DiaControlFilaInput("EX2", 0, "50", string.Empty, true)],
        });

        var day = await _service.GetDayAsync("L200", Jan1);
        var created = (await _service.GetLoteExamsAsync("L200")).Single(r => r.Examen == "EX2");

        Assert.Multiple(async () =>
        {
            Assert.That(day.Existente, Is.True);
            Assert.That(day.Filas.Select(r => (r.Examen, r.Linea, r.Valor)), Is.EqualTo(new[] { ("EX1", 1, "100"), ("EX2", 1, "50") }));
            Assert.That(created.Tecnica, Is.EqualTo("U"), "La sigla es la primera letra del examen, como en el legacy.");
            Assert.That(created.Nivel, Is.EqualTo("Patológico"), "Sin nivel, usa el del lote.");
            Assert.That(await ScalarAsync<int>("SELECT hora FROM controlesdetL WHERE examen = 'EX1'"), Is.EqualTo(930));
        });

        await ThrowsAsync<ConflictException>(() => _service.SaveDayAsync(new DiaControlInput
        {
            Lote = "L200",
            Fecha = Jan1,
            Nuevo = true,
            Filas = [new DiaControlFilaInput("EX1", 1, "1", string.Empty, true)],
        }));
    }

    [Test]
    public async Task ShouldModifyADayAndDeleteTheMarkedRows()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1", "EX2"));
        await _service.SaveDayAsync(new DiaControlInput
        {
            Lote = "L200",
            Fecha = Jan1,
            Nuevo = true,
            Filas = [new DiaControlFilaInput("EX1", 1, "100", string.Empty, true), new DiaControlFilaInput("EX2", 1, "50", string.Empty, true)],
        });

        await _service.SaveDayAsync(new DiaControlInput
        {
            Lote = "L200",
            Fecha = Jan1,
            Filas = [new DiaControlFilaInput("EX1", 1, "101", "corregido", true), new DiaControlFilaInput("EX2", 1, "50", string.Empty, true, Eliminar: true)],
        });

        var day = await _service.GetDayAsync("L200", Jan1);
        Assert.That(day.Filas.Select(r => (r.Examen, r.Valor, r.Obs)), Is.EqualTo(new[] { ("EX1", "101", "corregido") }));
    }

    [Test]
    public async Task ShouldOfferBlankRowsForADayWithoutResults()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1", "EX2"));

        var day = await _service.GetDayAsync("L200", Jan1);

        Assert.Multiple(() =>
        {
            Assert.That(day.Existente, Is.False);
            Assert.That(day.Filas.Select(r => (r.Examen, r.Valor)), Is.EqualTo(new[] { ("EX1", string.Empty), ("EX2", string.Empty) }));
        });
    }

    [Test]
    public async Task ShouldAnalyzeASeriesAgainstTheProviderValuesAndDefaultLimit()
    {
        await SeedSeriesAsync([100, 125, 126, 98]);
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1, "2", "inicial"));
        await _service.SaveReferenceAsync(new ReferenciaVariacion { Examen = "EX1", CvbMin = "4", CvbMax = "6", ErrorMax = "20" });

        var result = await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor));
        var statistics = result.Estadistica;

        Assert.Multiple(() =>
        {
            Assert.That(statistics.N, Is.EqualTo(4));
            Assert.That(statistics.Filas.Select(f => f.Westgard), Is.EqualTo(new[] { "normal", "normal", "excede 2/2s+ ", "normal" }));
            Assert.That(statistics.CvAnalitico, Is.EqualTo("10.000"));
            Assert.That(statistics.ErrorTotal, Is.EqualTo("18.50"));
            Assert.That(statistics.Sigma, Is.EqualTo("aceptable"));
            Assert.That(result.ExamenNombre, Is.EqualTo("Gluc"));
            Assert.That(result.Preferencia, Is.EqualTo(new PreferenciaControl(1, 2)));
        });
    }

    [Test]
    public async Task ShouldIgnoreDisabledMeasurementsAndReviewTheSeries()
    {
        await SeedSeriesAsync([100, 125, 126, 98]);

        await _service.ReviewAsync(
            "EX1",
            "L200",
            [new RevisionMedicionInput(Jan1.AddDays(1), 1, Eliminar: false, Deshabilitar: true), new RevisionMedicionInput(Jan1.AddDays(2), 1, Eliminar: true, Deshabilitar: true)]);

        var result = (await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor))).Estadistica;
        var all = await _service.GetMeasurementsAsync(Jan1, Jan1.AddDays(3), MedicionFiltro.Todas);

        Assert.Multiple(() =>
        {
            Assert.That(result.Filas.Select(f => f.Valor), Is.EqualTo(new[] { "100", "98" }));
            Assert.That(all, Has.Count.EqualTo(3), "Eliminar quita la fila; deshabilitar la deja.");
            Assert.That(all.Single(m => m.Fecha == Jan1.AddDays(1)).Habilitado, Is.False);
        });
    }

    [Test]
    public async Task ShouldUseTheSelectedFixedLimit()
    {
        await SeedSeriesAsync([100, 131]);
        await _service.SaveLimitAsync(LimitInput(1, media: "100", deviation: "20", makeDefault: false));

        var withLimit = await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Limite) with { Limite = (await _service.GetLimitNamesAsync("EX1", "L200")).Single() });
        var withoutDefault = await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Limite));

        Assert.Multiple(() =>
        {
            Assert.That(withLimit.Estadistica.Filas[1].Westgard, Is.EqualTo("normal"));
            Assert.That(withLimit.Limite, Does.StartWith("N05-GLU("));
            Assert.That(withoutDefault.Limite, Is.Empty, "Sin predeterminado ni nombre no hay límite fijo.");
        });

        await _service.SaveLimitAsync(LimitInput(2, media: "100", deviation: "20", makeDefault: true));
        var viaDefault = await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Limite));
        Assert.That(viaDefault.Estadistica.Filas[1].Westgard, Is.EqualTo("normal"));
    }

    [Test]
    public async Task ShouldSaveAndClearLimitsWithoutResettingTheDefault()
    {
        await SeedSeriesAsync([100]);
        await _service.SaveLimitAsync(LimitInput(3, media: "100", deviation: "10", makeDefault: true));

        var limits = await _service.GetLimitsAsync("EX1");
        Assert.Multiple(() =>
        {
            Assert.That(limits.Select(l => (l.Indice, l.Media, l.EsPredeterminado)), Is.EqualTo(new[] { (3, "100", true) }));
            Assert.That(limits[0].Nombre, Is.EqualTo("N05-GLU(01.01.2026-05.01.2026)"));
        });

        await _service.DeleteLimitAsync("EX1", "L200", 3);

        Assert.Multiple(async () =>
        {
            Assert.That(await _service.GetLimitsAsync("EX1"), Is.Empty);
            Assert.That(
                await ScalarAsync<int>("SELECT predeterminado FROM controlesdefL WHERE examen = 'EX1'"),
                Is.EqualTo(3),
                "El legacy no reinicia el predeterminado al borrar el límite.");
        });

        await ThrowsAsync<ValidationException>(() => _service.SaveLimitAsync(LimitInput(11, "1", "1", true)));
        await ThrowsAsync<NotFoundException>(() => _service.SaveLimitAsync(LimitInput(1, "1", "1", true) with { Lote = "L999" }));
    }

    [Test]
    public async Task ShouldFindTheStartAndEndOfALimitAndCalculateIt()
    {
        await SeedSeriesAsync([98, 100, 102, 104]);
        await _service.ReviewAsync("EX1", "L200", [new RevisionMedicionInput(Jan1, 1, Eliminar: false, Deshabilitar: true)]);

        var start = await _service.GetLimitStartAsync("EX1", "L200");
        var end = await _service.GetLimitEndAsync("EX1", "L200", Jan1.AddDays(1), 2);
        var full = await _service.CalculateLimitAsync("EX1", "L200", Jan1.AddDays(1), Jan1.AddDays(3), CalculoLimite.Completo);
        var viaMean = await _service.CalculateLimitsFromMeanAsync("100", "5");

        Assert.Multiple(() =>
        {
            Assert.That(start, Is.EqualTo(Jan1.AddDays(1)), "El primer día con datos habilitados.");
            Assert.That(end, Is.EqualTo(new TerminoLimite(20260103, false)));
            Assert.That(full.Calculo, Is.EqualTo(new LimiteCalculado("102.00", "1.63", "103.63", "100.37", 3)));
            Assert.That(full.Mediciones, Has.Count.EqualTo(3));
            Assert.That(viaMean, Is.EqualTo(("105.00", "95.00")), "Preferencia 1 sigma y 2 decimales.");
        });

        await ThrowsAsync<ValidationException>(() => _service.GetLimitEndAsync("EX1", "L200", Jan1, 0));
    }

    [Test]
    public async Task ShouldReadAndSaveThePreferenceFallingBackToTheDefault()
    {
        await _service.SavePreferenceAsync(new PreferenciaControl(2, 3));
        Assert.That(await _service.GetPreferenceAsync(), Is.EqualTo(new PreferenciaControl(2, 3)));

        await ExecuteAsync("UPDATE parametrosgloL SET preferencia = 99");
        Assert.That(await _service.GetPreferenceAsync(), Is.EqualTo(PreferenciaControl.Default));

        await ThrowsAsync<ValidationException>(() => _service.SavePreferenceAsync(new PreferenciaControl(4, 2)));
    }

    [Test]
    public async Task ShouldManageBiasesAndRefuseDuplicates()
    {
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1, "1.5", string.Empty));
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddMonths(1), "2.5", "nuevo"));
        await _service.SaveBiasAsync(new SesgoInput("EX2", Jan1, "0.5", string.Empty));

        await ThrowsAsync<ConflictException>(() => _service.SaveBiasAsync(new SesgoInput("EX1", Jan1, "9", string.Empty)));
        await ThrowsAsync<ValidationException>(() => _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddDays(5), " ", string.Empty)));

        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddDays(10), "1.7", "movido"), previousStart: Jan1);
        await ThrowsAsync<NotFoundException>(
            () => _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddDays(11), "1", string.Empty), previousStart: Jan1));

        var all = await _service.GetBiasesAsync("EX1");
        Assert.That(all.Select(b => (b.FechaInicio, b.Valor)), Is.EqualTo(new[] { (Jan1.AddDays(10), "1.7"), (Jan1.AddMonths(1), "2.5") }));

        await _service.DeleteBiasAsync("EX1", Jan1.AddMonths(1));
        await ThrowsAsync<NotFoundException>(() => _service.DeleteBiasAsync("EX1", Jan1.AddMonths(1)));
        Assert.That(await _service.GetBiasesAsync(), Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldUseTheBiasInForceAtTheStartDate()
    {
        await SeedSeriesAsync([100]);
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddMonths(-2), "1", string.Empty));
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddMonths(-1), "3", string.Empty));
        await _service.SaveBiasAsync(new SesgoInput("EX1", Jan1.AddMonths(1), "9", string.Empty));

        var result = await _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor));

        Assert.That(result.Estadistica.SesgoAceptado, Is.EqualTo("3"));
    }

    [Test]
    public async Task ShouldUpsertAndDeleteReferences()
    {
        await _service.SaveReferenceAsync(new ReferenciaVariacion { Examen = "EX1", CvaMax = "5", ErrorMax = "10", CvbMin = "1", CvbMax = "3" });
        await _service.SaveReferenceAsync(new ReferenciaVariacion { Examen = "EX1", CvaMax = "6", ErrorMax = "11", CvbMin = "2", CvbMax = "4" });

        var all = await _service.GetReferencesAsync();
        Assert.That(all.Select(r => (r.Examen, r.CvaMax, r.CvbMax)), Is.EqualTo(new[] { ("EX1", "6", "4") }));

        await ThrowsAsync<ValidationException>(() => _service.SaveReferenceAsync(new ReferenciaVariacion { Examen = "EX1", CvaMax = "123456" }));
        await _service.DeleteReferenceAsync("EX1");
        await ThrowsAsync<NotFoundException>(() => _service.DeleteReferenceAsync("EX1"));
    }

    [Test]
    public async Task ShouldListSeriesBySectionAndByAliasOrLote()
    {
        await SeedSeriesAsync([100]);
        await _service.SaveLoteGroupAsync(NewGroup("L300", "EX2") with { Alias = "Otro", Habilitado = false });
        await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L300", Examen = "EX2", Valor = "5" });

        var bySection = await _service.GetSeriesBySectionAsync("S1", Jan1, Jan1);
        var byAlias = await _service.GetSeriesByLoteAsync("Alias200", Jan1, Jan1);
        var byLote = await _service.GetSeriesByLoteAsync("L200", Jan1, Jan1);
        var outside = await _service.GetSeriesBySectionAsync("S1", Jan1.AddDays(10), Jan1.AddDays(20));
        var range = await _service.GetMeasurementRangeAsync("EX1", "L200");

        Assert.Multiple(() =>
        {
            Assert.That(bySection.Select(s => (s.Examen, s.Lote, s.Alias)), Is.EqualTo(new[] { ("EX1", "L200", "Alias200") }), "Un lote deshabilitado no aparece.");
            Assert.That(byAlias.Select(s => s.Examen), Is.EqualTo(new[] { "EX1" }));
            Assert.That(byLote.Select(s => s.Examen), Is.EqualTo(new[] { "EX1" }));
            Assert.That(outside, Is.Empty);
            Assert.That(range, Is.EqualTo(new RangoMedicionesDto(Jan1, Jan1)));
        });
    }

    [Test]
    public async Task ShouldNumberProfilesAndRefuseRepeatedNames()
    {
        string first = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1", "EX2"]));
        string second = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Dos", ["EX2"]));

        await ThrowsAsync<ConflictException>(() => _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1"])));
        await ThrowsAsync<ValidationException>(() => _service.SaveProfileAsync(new PerfilControlInput(null, "Vacío", [])));
        await ThrowsAsync<ValidationException>(() => _service.SaveProfileAsync(new PerfilControlInput(null, "Repetido", ["EX1", "EX1"])));
        await ThrowsAsync<ValidationException>(() => _service.SaveProfileAsync(new PerfilControlInput(null, " ", ["EX1"])));

        await _service.SaveProfileAsync(new PerfilControlInput(first, "Perfil Uno B", ["EX1"]));
        var profiles = await _service.GetProfilesAsync();

        Assert.Multiple(() =>
        {
            Assert.That((first, second), Is.EqualTo(("PC001", "PC002")));
            Assert.That(profiles.Select(p => (p.Codigo, p.Nombre, p.Examenes.Count)), Is.EqualTo(new[] { ("PC002", "Perfil Dos", 1), ("PC001", "Perfil Uno B", 1) }));
            Assert.That(profiles[0].Examenes[0].Nombre, Is.EqualTo("Urea"));
        });

        await _service.DeleteProfileAsync(second);
        await ThrowsAsync<NotFoundException>(() => _service.DeleteProfileAsync(second));
        Assert.That(await _service.GetProfilesAsync(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldNotMixControlProfilesWithOtherExamGroups()
    {
        await InsertAsync("examenesgruL", new { codigo = "G001", nombre = "Grupo Normal", habilitado = 1 });
        string code = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1"]));

        Assert.Multiple(async () =>
        {
            Assert.That(code, Is.EqualTo("PC001"));
            Assert.That((await _service.GetProfilesAsync()).Select(p => p.Codigo), Is.EqualTo(new[] { "PC001" }));
        });
        await ThrowsAsync<NotFoundException>(() => _service.DeleteProfileAsync("G001"));
    }

    [Test]
    public async Task ShouldSuggestSaveAndPrintAProfileLabel()
    {
        await _service.SaveLoteGroupAsync(NewGroup("123", "EX1") with { Nivel = "Patológico Alto" });
        string profile = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1"]));

        var suggestion = await _service.SuggestLabelAsync("123");
        string code = await _service.SaveLabelAsync(new EtiquetaControlInput(null, profile, suggestion!.Nivel, suggestion.Prefijo + suggestion.Lote));
        string second = await _service.SaveLabelAsync(new EtiquetaControlInput(null, profile, "Normal", "01000124"));
        await _service.PrintLabelAsync("E1", code);
        var labels = await _service.GetLabelsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(suggestion, Is.EqualTo(new SugerenciaEtiquetaDto("Patológico Alto", "03", "000123")));
            Assert.That((code, second), Is.EqualTo(("EC001", "EC002")));
            Assert.That(labels.Select(l => (l.Codigo, l.PerfilNombre, l.CodigoBarra)), Is.EqualTo(new[] { ("EC001", "Perfil Uno", "03000123"), ("EC002", "Perfil Uno", "01000124") }));
            Assert.That(_printer.Printed.Single().Barcode!.Value, Is.EqualTo("03000123"));
            Assert.That(_printer.Printed.Single().Fields[LabelField.NombrePaciente], Is.EqualTo("Perfil Uno 000123"));
        });

        Assert.That(await _service.SuggestLabelAsync("ABC"), Is.Null, "Solo los lotes numéricos tienen código de barras.");
        await ThrowsAsync<ValidationException>(() => _service.SaveLabelAsync(new EtiquetaControlInput(null, profile, "Normal", "ab1")));
        await _service.DeleteLabelAsync(second);
        await ThrowsAsync<NotFoundException>(() => _service.DeleteLabelAsync(second));
        await ThrowsAsync<NotFoundException>(() => _service.PrintLabelAsync("E1", second));
    }

    [Test]
    public async Task ShouldSaveTheNumberingOfAnInstanceAndPrintItsLabel()
    {
        string profile = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1"]));
        await InsertAsync("instanciasdefL", new { instancia = 2, analizador = "Equipo Ficticio", numero = 1, perfil = string.Empty, adicional = string.Empty });

        await _service.SaveNumberingAsync(new NumeracionControlInput(2, "11", "22", "33", profile));
        var rows = await _service.GetNumberingAsync();
        await _service.PrintNumberLabelAsync("E1", 2, "22", rows[0].PerfilNombre);

        Assert.Multiple(() =>
        {
            Assert.That(rows.Single(), Is.EqualTo(new NumeracionControlDto(2, "Segunda", "Equipo Ficticio", 1, "11", "22", "33", profile, "Perfil Uno")));
            Assert.That(_printer.Printed.Single().Barcode!.Value, Is.EqualTo("02000022"));
            Assert.That(_printer.Printed.Single().Fields[LabelField.NombrePaciente], Is.EqualTo("Perfil Uno"));
        });

        await ThrowsAsync<ValidationException>(() => _service.SaveNumberingAsync(new NumeracionControlInput(2, "1", "2", "3", "PC999")));
        await ThrowsAsync<NotFoundException>(() => _service.SaveNumberingAsync(new NumeracionControlInput(9, "1", "2", "3", string.Empty)));
        await ThrowsAsync<ValidationException>(() => _service.PrintNumberLabelAsync("E1", 4, "1", "x"));
        await ThrowsAsync<ValidationException>(() => _service.PrintNumberLabelAsync("E1", 1, "1234567", "x"));
    }

    [Test]
    public async Task ShouldRequireAccessToTheQualityControlModule()
    {
        SignIn(Permission.PrestacionesValorizacion);

        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetSectionsAsync());
        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetLoteDefinitionsAsync(LoteFiltro.Todos));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.SaveLoteExamAsync(new LoteExamenInput { Lote = "L1", Examen = "EX1" }));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L1", Examen = "EX1", Valor = "1" }));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor)));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.SaveProfileAsync(new PerfilControlInput(null, "P", ["EX1"])));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.PrintLabelAsync("E1", "EC001"));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetPreferenceAsync());
    }

    [Test]
    public async Task ShouldFailToAnalyzeAnUndefinedSeries()
    {
        await ThrowsAsync<NotFoundException>(() => _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor)));
        await ThrowsAsync<ValidationException>(() => _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor) with { Lote = " " }));
        await ThrowsAsync<ValidationException>(
            () => _service.AnalyzeAsync(Request(ReferenciaEstadistica.Proveedor) with { Hasta = Jan1.AddDays(-1) }));
    }

    private static LoteGrupoInput NewGroup(string lote, params string[] exams)
    {
        return new LoteGrupoInput
        {
            Lote = lote,
            Alias = "Alias" + lote[1..],
            Nivel = "Patológico",
            Seccion = "S1",
            Nuevo = true,
            Examenes = exams.Select(e => new LoteGrupoExamen(e, e == "EX1" ? "GLU" : "URE", "80", "120", "100", "10")).ToList(),
        };
    }

    private async Task SeedSeriesAsync(double[] values)
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        for (int i = 0; i < values.Length; i++)
        {
            await _service.SaveMeasurementAsync(new MedicionInput
            {
                Fecha = Jan1.AddDays(i),
                Lote = "L200",
                Examen = "EX1",
                Valor = values[i].ToString(System.Globalization.CultureInfo.InvariantCulture),
            });
        }
    }

    private static AnalisisRequest Request(ReferenciaEstadistica reference)
    {
        return new AnalisisRequest { Examen = "EX1", Lote = "L200", Desde = Jan1, Hasta = Jan1.AddDays(30), Referencia = reference };
    }

    private static LimiteInput LimitInput(int index, string media, string deviation, bool makeDefault)
    {
        return new LimiteInput
        {
            Lote = "L200",
            Examen = "EX1",
            Indice = index,
            Desde = Jan1,
            Hasta = Jan1.AddDays(4),
            Muestras = "05",
            Sigla = "GLU",
            Media = media,
            Desviacion = deviation,
            Inferior = "70",
            Superior = "130",
            Predeterminado = makeDefault,
        };
    }

    private static Task InsertExamAsync(string code, string name, string compact, int controllable = 1)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = compact,
            generico = code,
            tipo = "P",
            valorizado = 1,
            habilitado = 1,
            controlable = controllable,
            seccion = "S1",
            estadistica = string.Empty,
            restringidosel = 0,
            restringidores = 0,
            restringidoimp = 0,
            restringidoest = 0,
            restringidoweb = 0,
            rango = string.Empty,
            integral = 0,
            seleccion = string.Empty,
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

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "02", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class FakeLabelPrinter : ILabelPrinter
    {
        public List<LabelContent> Printed { get; } = [];

        public Task PrintAsync(string station, IReadOnlyList<LabelContent> labels, CancellationToken cancellationToken = default)
        {
            Printed.AddRange(labels);
            return Task.CompletedTask;
        }
    }
}
