using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Features.Ordenes;
using AliquaLab.Infrastructure.Data.Legacy;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Ordenes;

/// <summary>Órdenes contra el esquema de referencia, solo con datos inventados.</summary>
[TestFixture]
public class OrdenDataTests : LabDatabaseFixture
{
    private static readonly DateOnly Date = new(2026, 12, 15);
    private static readonly PeriodoMensual Period = new(2026, 12);

    [Test]
    public async Task ShouldCreateAndReadOrderWithRequestsAndResults()
    {
        await ConfigureAsync("diario");
        var order = NewOrder() with
        {
            Cedula = "11.111.111-1",
            Cuenta = "A-1",
            Observacion = "Prueba",
            Urgente = true,
            FechasHoras = "0800",
            Peticiones =
            [
                new Peticion { Examen = "0000001", Costo = 1500, Resultados = [new(1, "uno"), new(100, "cien")] },
                new Peticion { Examen = "0000002", Estado = "Solicitado" },
            ],
        };

        var created = await CreateAsync(order);
        var read = await WithServiceAsync((IOrdenData data) => data.GetAsync(Period, created.Unico));

        Assert.That(read, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(created.Numero, Is.EqualTo(1));
            Assert.That(created.Unico, Is.EqualTo(1));
            Assert.That(read!.FechaAtencion, Is.EqualTo(Date));
            Assert.That(read.IdPaciente, Is.EqualTo("500"));
            Assert.That(read.Cedula, Is.EqualTo("11.111.111-1"));
            Assert.That(read.Procedencia, Is.EqualTo("01"));
            Assert.That(read.Cuenta, Is.EqualTo("A-1"));
            Assert.That(read.Urgente, Is.True);
            Assert.That(read.Situacion, Is.EqualTo(EstadoOrden.Procesado));
            Assert.That(read.Examenes, Is.EqualTo(2));
            Assert.That(read.Peticiones.Select(p => p.Linea), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(read.Peticiones[0].Costo, Is.EqualTo(1500));
            Assert.That(read.Peticiones[0].Resultados, Has.Count.EqualTo(100));
            Assert.That(read.Peticiones[0].Resultados[0].Texto, Is.EqualTo("uno"));
            Assert.That(read.Peticiones[0].Resultados[99].Texto, Is.EqualTo("cien"));
            Assert.That(read.Peticiones[1].Resultados, Is.Empty);
            Assert.That(read.Peticiones[1].Situacion, Is.EqualTo(EstadoOrden.Solicitado));
        });
        Assert.That(
            await ScalarAsync<int>(
                "SELECT COUNT(*) FROM ordenesL WHERE unico = 1 AND diario = 1 AND mensual = 0 AND tabla = N'202612' "
                + "AND dd = 15 AND mm = 12 AND aa = 2026 AND fabsoluta = 20261215 AND idpaciente = N'500'"),
            Is.EqualTo(1));
        Assert.That(
            await WithServiceAsync((IOrdenData data) => data.FindPeriodAsync(created.Unico)), Is.EqualTo(Period));
    }

    [Test]
    public async Task ShouldWriteAndReadAnOlderMonthWithDifferentColumns()
    {
        await ConfigureAsync("mensual");
        var date = new DateOnly(2023, 12, 5);
        var order = NewOrder() with
        {
            FechaAtencion = date,
            Cedula = "11.111.111-1",
            Peticiones = [new Peticion { Examen = "0000001", Resultados = [new(50, "ultimo")] }],
        };

        var created = await CreateAsync(order);
        var read = await WithServiceAsync((IOrdenData data) => data.GetAsync(PeriodoMensual.From(date), created.Unico));

        Assert.Multiple(() =>
        {
            Assert.That(read!.IdPaciente, Is.EqualTo("500"));
            // Ese mes no tiene columna cedula.
            Assert.That(read.Cedula, Is.Empty);
            Assert.That(read.Peticiones[0].Resultados[^1].Texto, Is.EqualTo("ultimo"));
        });
    }

    [Test]
    public async Task ShouldWriteNothingWhenTheMonthCannotHoldAResult()
    {
        await ConfigureAsync("diario", lockType: 1);
        var order = NewOrder() with
        {
            FechaAtencion = new DateOnly(2023, 12, 5),
            Peticiones = [new Peticion { Examen = "0000001", Resultados = [new(51, "no cabe")] }],
        };

        await Assert.ThrowsAsync<ConflictException>(() => CreateAsync(order));

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.Zero);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL202312"), Is.Zero);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM peticionesL202312"), Is.Zero);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM correlativosL"), Is.Zero);
        Assert.That(await ScalarAsync<int>("SELECT CAST(bloqueo AS int) FROM parametrosgloL"), Is.Zero);
    }

    [TestCase("diario", 0)]
    [TestCase("diario", 1)]
    [TestCase("gmensual", 2)]
    [TestCase("unico", 1)]
    public async Task ShouldNotRepeatNumbersUnderConcurrency(string numbering, int lockType)
    {
        await ConfigureAsync(numbering, lockType);
        const int count = 20;

        var created = await Task.WhenAll(Enumerable.Range(0, count).Select(_ => Task.Run(() => CreateAsync(NewOrder()))));

        Assert.Multiple(() =>
        {
            Assert.That(created.Select(o => o.Numero).Distinct().Count(), Is.EqualTo(count));
            Assert.That(created.Select(o => o.Unico).Distinct().Count(), Is.EqualTo(count));
        });
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.EqualTo(count));
        Assert.That(await ScalarAsync<int>("SELECT CAST(bloqueo AS int) FROM parametrosgloL"), Is.Zero);
        Assert.That(await ScalarAsync<int>("SELECT CAST(bloqueo AS int) FROM elementos1L"), Is.Zero);
    }

    [TestCase(null)]
    [TestCase(1L)]
    public async Task ShouldSkipNumbersAlreadyUsed(long? stored)
    {
        await ConfigureAsync("diario");

        if (stored is not null)
        {
            await InsertSequenceAsync("D", stored.Value, dd: 15, mm: 12, aa: 2026);
        }

        await InsertAsync("ordenesL", new { unico = 1L, diario = 1L, dd = 15, mm = 12, aa = 2026 });
        await InsertAsync("ordenesL", new { unico = 2L, diario = 2L, dd = 15, mm = 12, aa = 2026 });
        // El mismo número en otro día no cuenta.
        await InsertAsync("ordenesL", new { unico = 3L, diario = 3L, dd = 14, mm = 12, aa = 2026 });

        var created = await CreateAsync(NewOrder());

        Assert.Multiple(() =>
        {
            Assert.That(created.Numero, Is.EqualTo(3));
            Assert.That(created.Unico, Is.EqualTo(4));
        });
        Assert.That(await ScalarAsync<long>("SELECT correlativo FROM correlativosL WHERE tipo = N'D'"), Is.EqualTo(3));
    }

    [Test]
    public async Task ShouldNotRestartTheMonthlyGroupSequence()
    {
        await ConfigureAsync("gmensual");
        // Filas como las graba el legacy: con mes y semana en 0.
        await InsertSequenceAsync("GM", 900, mm: 11, aa: 2026, elemento: "01");
        await InsertSequenceAsync("GM", 40, mm: 12, aa: 2026, elemento: "01");

        var first = await CreateAsync(NewOrder());
        var second = await CreateAsync(NewOrder());

        Assert.That(new[] { first.Numero, second.Numero }, Is.EqualTo(new[] { 41L, 42L }));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM correlativosL WHERE tipo = N'GM'"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldJumpToTheAlternativeRangeWhenTheQuotaIsExhausted()
    {
        await ConfigureAsync("gunico");
        await ExecuteAsync("UPDATE elementos1L SET inicial = 100, cupo = 2, alternativa = 500");

        var numbers = new List<long>();

        for (var i = 0; i < 4; i++)
        {
            numbers.Add((await CreateAsync(NewOrder())).Numero);
        }

        Assert.That(numbers, Is.EqualTo(new[] { 100L, 101L, 500L, 501L }));
    }

    [Test]
    public async Task ShouldNumberByStation()
    {
        await ConfigureAsync("unico", byStation: true, compound: "700");

        var created = await CreateAsync(NewOrder(), new SolicitudNumeracion("3"));

        Assert.Multiple(() =>
        {
            Assert.That(created.Numero, Is.EqualTo(700));
            Assert.That(created.Unico, Is.EqualTo(3_000_001));
        });
        Assert.That(
            await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL WHERE interno = 700 AND unico = 3000001"),
            Is.EqualTo(1));
    }

    [TestCase(1)]
    [TestCase(2)]
    public async Task ShouldGiveUpWithoutForcingAMarkHeldByAnotherStation(int lockType)
    {
        await ConfigureAsync("diario", lockType);
        var table = lockType == 1 ? "parametrosgloL" : "elementos1L";
        await ExecuteAsync($"UPDATE {table} SET bloqueo = 1");
        var data = await NewDataAsync(new OrdenLockOptions(TimeSpan.FromMilliseconds(300), TimeSpan.FromMilliseconds(50)));

        await Assert.ThrowsAsync<ConflictException>(() => data.CreateAsync(NewOrder(), new SolicitudNumeracion()));

        Assert.That(await ScalarAsync<int>($"SELECT CAST(bloqueo AS int) FROM {table}"), Is.EqualTo(1));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.Zero);
    }

    [Test]
    public async Task ShouldWaitUntilTheMarkIsReleased()
    {
        await ConfigureAsync("diario", lockType: 1);
        await ExecuteAsync("UPDATE parametrosgloL SET bloqueo = 1");

        var creating = Task.Run(() => CreateAsync(NewOrder()));
        await Task.Delay(500);
        Assert.That(creating.IsCompleted, Is.False);
        await ExecuteAsync("UPDATE parametrosgloL SET bloqueo = 0");

        Assert.That((await creating).Numero, Is.EqualTo(1));
        Assert.That(await ScalarAsync<int>("SELECT CAST(bloqueo AS int) FROM parametrosgloL"), Is.Zero);
    }

    [Test]
    public async Task ShouldRejectAnnualIndexes()
    {
        await ConfigureAsync("diario");
        await ExecuteAsync("UPDATE parametrosgloL SET volumen = 1");

        await Assert.ThrowsAsync<ConflictException>(() => CreateAsync(NewOrder()));
    }

    [Test]
    public async Task ShouldUpdateOnlyMappedOrderColumns()
    {
        await ConfigureAsync("diario", lockType: 1);
        var created = await CreateAsync(NewOrder() with { Elementos = new Dictionary<int, string> { [1] = "01", [5] = "AA" } });
        await ExecuteAsync("UPDATE ordenesL202612 SET informelab = N'intacto', indiceweb2 = 7, validados = 1");

        await WithServiceAsync((IOrdenData data) => data.UpdateAsync(created with
        {
            Observacion = "cambiada",
            Numero = 999,
            Estado = "Eliminado",
            Elementos = new Dictionary<int, string> { [1] = "01", [6] = "BB" },
        }));

        Assert.That(
            await ScalarAsync<int>(
                "SELECT COUNT(*) FROM ordenesL202612 WHERE obs = N'cambiada' AND orden = 1 AND estado = N'Procesado' "
                + "AND elemento5 = N'AA' AND elemento6 = N'BB' AND informelab = N'intacto' AND indiceweb2 = 7 "
                + "AND validados = 1"),
            Is.EqualTo(1));
        Assert.That(await ScalarAsync<int>("SELECT CAST(bloqueo AS int) FROM parametrosgloL"), Is.Zero);
    }

    [Test]
    public async Task ShouldFailToUpdateAMissingOrder()
    {
        await ConfigureAsync("diario");

        await Assert.ThrowsAsync<NotFoundException>(
            () => WithServiceAsync((IOrdenData data) => data.UpdateAsync(NewOrder() with { Unico = 99, Periodo = Period })));
    }

    [Test]
    public async Task ShouldUpdateRequestDataWithoutTouchingStateOrResults()
    {
        await ConfigureAsync("diario");
        var created = await CreateAsync(NewOrder() with
        {
            Peticiones = [new Peticion { Examen = "0000001", Estado = "Validado", Resultados = [new(1, "5,4")] }],
        });
        await ExecuteAsync("UPDATE peticionesL202612 SET entrega = N'intacta'");

        await WithServiceAsync((IOrdenData data) => data.UpdatePeticionAsync(
            Period, created.Peticiones[0] with { Observacion = "nota", Estado = "Ingresado", Resultados = [] }));

        Assert.That(
            await ScalarAsync<int>(
                "SELECT COUNT(*) FROM peticionesL202612 WHERE obs = N'nota' AND estado = N'Validado' "
                + "AND resultado1 = N'5,4' AND lineas = 1 AND entrega = N'intacta'"),
            Is.EqualTo(1));
    }

    [Test]
    public async Task ShouldProtectValidatedResultsUnlessRequested()
    {
        await ConfigureAsync("diario");
        var created = await CreateAsync(NewOrder() with
        {
            Peticiones = [new Peticion { Examen = "0000001", Resultados = [new(1, "a"), new(2, "b")] }],
        });

        await SaveAsync(created.Unico, new GrabacionResultados([new(1, "x")], "Validado", "V1", "151220261200"));
        await Assert.ThrowsAsync<ConflictException>(
            () => SaveAsync(created.Unico, new GrabacionResultados([new(1, "pisado")])));

        var validated = await WithServiceAsync((IOrdenData data) => data.GetAsync(Period, created.Unico));
        Assert.Multiple(() =>
        {
            Assert.That(validated!.Validados, Is.EqualTo(1));
            Assert.That(validated.Peticiones[0].Validador, Is.EqualTo("V1"));
            Assert.That(validated.Peticiones[0].Resultados.Select(r => r.Texto), Is.EqualTo(new[] { "x", "b" }));
        });

        await SaveAsync(
            created.Unico, new GrabacionResultados([new(3, "c")], "Digitado", PermitirValidados: true));

        var corrected = await WithServiceAsync((IOrdenData data) => data.GetAsync(Period, created.Unico));
        Assert.Multiple(() =>
        {
            Assert.That(corrected!.Validados, Is.Zero);
            Assert.That(corrected.Peticiones[0].Validador, Is.EqualTo("V1"));
            Assert.That(corrected.Peticiones[0].Resultados.Select(r => r.Texto), Is.EqualTo(new[] { "x", "b", "c" }));
        });
    }

    [Test]
    public async Task ShouldReturnNullForAMissingOrder()
    {
        var read = await WithServiceAsync((IOrdenData data) => data.GetAsync(Period, 99));

        Assert.That(read, Is.Null);
    }

    [TestCase("Validado", EstadoOrden.Validado)]
    [TestCase(" eliminado ", EstadoOrden.Eliminado)]
    [TestCase("P", EstadoOrden.Desconocido)]
    [TestCase("8", EstadoOrden.Desconocido)]
    [TestCase(null, EstadoOrden.Desconocido)]
    public void ShouldParseOrderState(string? text, EstadoOrden expected)
    {
        Assert.That(EstadosOrden.Parse(text), Is.EqualTo(expected));
    }

    private static Orden NewOrder()
    {
        return new Orden
        {
            FechaAtencion = Date,
            IdPaciente = "500",
            Elementos = new Dictionary<int, string> { [Orden.ElementoProcedencia] = "01" },
        };
    }

    private static async Task ConfigureAsync(
        string numbering, int lockType = 0, bool byStation = false, string compound = "")
    {
        await InsertAsync("parametrosgloL", new
        {
            orden = numbering,
            tipobloqueo = lockType,
            bloqueo = 0,
            origen = byStation ? 1 : 0,
            compuesto = compound,
            volumen = 0,
            // Columnas obligatorias sin valor por defecto.
            laboratorio = "",
            critico = 0,
            id = "",
            pendientes = 0,
            acceso = 0,
            exclusiones = "",
            contenido = 0,
            resiguales = 0,
            eliminacion = 0,
            colinf = 0,
            encabezados = "",
            alcance = 0,
            separados = 0,
            externo = 0,
        });
        await InsertAsync("elementos1L", new
        {
            codigo = "01",
            bloqueo = 0,
            inicial = 1,
            cupo = 0,
            pendientes = 0,
            comportamientoweb = "",
        });
    }

    private static Task InsertSequenceAsync(
        string tipo, long correlativo, int dd = 0, int mm = 0, int aa = 0, string elemento = "")
    {
        return InsertAsync("correlativosL", new { tipo, correlativo, dd, mm, aa, ss = 0, elemento });
    }

    private static Task<Orden> CreateAsync(Orden order, SolicitudNumeracion? numbering = null)
    {
        return WithServiceAsync((IOrdenData data) => data.CreateAsync(order, numbering ?? new SolicitudNumeracion()));
    }

    private static Task SaveAsync(long unico, GrabacionResultados results)
    {
        return WithServiceAsync((IOrdenData data) => data.SaveResultadosAsync(Period, unico, 1, results));
    }

    private static async Task<OrdenData> NewDataAsync(OrdenLockOptions options)
    {
        var factory = await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f));

        return new OrdenData(
            factory, new MonthlyTableResolver(factory), new LegacySchemaCatalog(factory), new ClinicalCalendar(),
            TimeProvider.System, NullLogger<OrdenData>.Instance, options);
    }
}
