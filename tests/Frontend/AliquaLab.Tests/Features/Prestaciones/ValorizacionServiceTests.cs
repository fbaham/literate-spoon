using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Application.Features.Prestaciones.Services;
using AliquaLab.Application.Features.Prestaciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Prestaciones;

/// <summary>Todos los exámenes, códigos y precios son inventados.</summary>
[TestFixture]
public class ValorizacionServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private ValorizacionService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.PrestacionesValorizacion);

        var data = await WithServiceAsync((IPrestacionData d) => Task.FromResult(d));
        _service = new ValorizacionService(
            data,
            _session,
            new AuthorizationService(_session),
            new ListaPreciosValidator(),
            NullLogger<ValorizacionService>.Instance);

        await InsertExamAsync("EX1", "Examen Uno", "G1");
        await InsertExamAsync("EX2", "Examen Dos", "G1");
        await InsertExamAsync("EX3", "Examen Tres", "G3");
        await InsertExamAsync("INS", "Insumo Ficticio", "GI", valued: 0, type: "I");
        await InsertExamAsync("NOV", "No Valorizado", "GN", valued: 0);
    }

    [Test]
    public async Task ShouldCreateModifyAndDeleteAPriceList()
    {
        await _service.CreateListAsync(new ListaPrecios { Numero = 1, Nombre = " Base " });
        await _service.CreateListAsync(new ListaPrecios
        {
            Numero = 2, Nombre = "Derivada", Dependencia = 1, Primario = "150", Secundario = "50", Decenas = true,
        });
        await _service.UpdateListAsync(new ListaPrecios { Numero = 1, Nombre = "Base nueva", Dual = true });

        var lists = await _service.GetListsAsync();

        Assert.That(lists, Is.EqualTo(new[]
        {
            new ListaPrecios { Numero = 1, Nombre = "Base nueva", Dual = true },
            new ListaPrecios
            {
                Numero = 2, Nombre = "Derivada", Dependencia = 1, Primario = "150", Secundario = "50", Decenas = true,
            },
        }));

        await InsertPriceAsync("EX1", 2, 100);
        await _service.DeleteListAsync(2);

        Assert.That((await _service.GetListsAsync()).Select(l => l.Numero), Is.EqualTo(new[] { 1 }));
        Assert.That(await PriceAsync("EX1", 2), Is.EqualTo(100), "Los precios se conservan.");
    }

    [Test]
    public async Task ShouldRejectInvalidOrRepeatedLists()
    {
        await _service.CreateListAsync(new ListaPrecios { Numero = 1, Nombre = "Base" });

        await ThrowsAsync<ConflictException>(
            () => _service.CreateListAsync(new ListaPrecios { Numero = 1, Nombre = "Otra" }));

        ListaPrecios[] invalid =
        [
            new() { Numero = 0, Nombre = "x" },
            new() { Numero = 2, Nombre = " " },
            new() { Numero = 2, Nombre = "x", Dependencia = 2, Primario = "10" },
            new() { Numero = 2, Nombre = "x", Dependencia = 9, Primario = "10" },
            new() { Numero = 2, Nombre = "x", Dependencia = 1 },
            new() { Numero = 2, Nombre = "x", Primario = "abc" },
            new() { Numero = 2, Nombre = "x", Secundario = "-5" },
        ];

        foreach (var list in invalid)
        {
            await ThrowsAsync<ValidationException>(() => _service.CreateListAsync(list));
        }

        await ThrowsAsync<NotFoundException>(
            () => _service.UpdateListAsync(new ListaPrecios { Numero = 7, Nombre = "No existe" }));
        Assert.That(await _service.GetListsAsync(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldNotDeleteAListThatIsInUse()
    {
        await _service.CreateListAsync(new ListaPrecios { Numero = 1, Nombre = "Base" });
        await _service.CreateListAsync(new ListaPrecios { Numero = 2, Nombre = "Hija", Dependencia = 1, Primario = "90" });

        await ThrowsAsync<ConflictException>(() => _service.DeleteListAsync(1));

        Assert.That(await _service.GetListsAsync(), Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldListValuedExamsAndSuppliesWithTheirPrices()
    {
        await InsertPriceAsync("EX1", 1, 1000);
        await InsertPriceAsync("EX1", 2, 2000);

        var exams = await _service.GetPricesAsync();

        Assert.That(exams.Select(e => e.Codigo), Is.EquivalentTo(new[] { "EX1", "EX2", "EX3", "INS" }));
        Assert.That(
            exams.Single(e => e.Codigo == "EX1").Precios,
            Is.EquivalentTo(new Dictionary<int, long> { [1] = 1000, [2] = 2000 }));
    }

    [Test]
    public async Task ShouldSaveAndRemoveOnlyTheChangedPrices()
    {
        await SeedListAsync(1);
        await InsertPriceAsync("EX1", 1, 1000);
        await InsertPriceAsync("EX2", 1, 2000);
        await InsertPriceAsync("EX3", 1, 3000);

        await _service.SavePricesAsync(
            [new("EX1", 1, 1500), new("EX2", 1, null), new("INS", 1, 0)]);

        Assert.Multiple(async () =>
        {
            Assert.That(await PriceAsync("EX1", 1), Is.EqualTo(1500));
            Assert.That(await PriceAsync("EX2", 1), Is.Null);
            Assert.That(await PriceAsync("EX3", 1), Is.EqualTo(3000));
            Assert.That(await PriceAsync("INS", 1), Is.Zero);
        });
    }

    [Test]
    public async Task ShouldSaveNothingWhenAnyPriceIsInvalid()
    {
        await SeedListAsync(1);

        var error = await ThrowsAsync<ValidationException>(() => _service.SavePricesAsync(
            [new("EX1", 1, 10), new("NOV", 1, 10), new("EX2", 9, 10), new("EX3", 1, -1)]));

        Assert.That(error.Errors, Has.Count.EqualTo(3));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM examenescosL"), Is.Zero);
    }

    [Test]
    public async Task ShouldCalculateADependentListRoundingLikeTheLegacy()
    {
        await SeedListAsync(1);
        await _service.CreateListAsync(new ListaPrecios
        {
            Numero = 2, Nombre = "Derivada", Dependencia = 1, Primario = "50", Decenas = true,
        });
        await InsertPriceAsync("EX1", 1, 1009);
        await InsertPriceAsync("EX2", 1, 90);
        await InsertPriceAsync("EX3", 2, 777);
        await InsertPriceAsync("INS", 1, 500);

        var result = await _service.CalculateListAsync(2);

        Assert.That(result, Is.EqualTo(new CalculoListaResult(2, 1)));
        Assert.Multiple(async () =>
        {
            // 1009 * 50 % = 504,5 -> 505 -> 510; 45 -> 50.
            Assert.That(await PriceAsync("EX1", 2), Is.EqualTo(510));
            Assert.That(await PriceAsync("EX2", 2), Is.EqualTo(50));
            Assert.That(await PriceAsync("EX3", 2), Is.EqualTo(777), "Sin precio base no se borra.");
            Assert.That(await PriceAsync("INS", 2), Is.Null);
        });
    }

    [TestCase(1000, "110", "50", false, 550)]
    [TestCase(1005, "10", "100", false, 101)]
    [TestCase(1004, "100", "100", true, 1000)]
    [TestCase(1005, "100", "100", true, 1010)]
    public void ShouldApplyBothPercentages(long price, string first, string second, bool tens, long expected)
    {
        Assert.That(
            ListaPrecios.CalcularPrecio(price, decimal.Parse(first), decimal.Parse(second), tens),
            Is.EqualTo(expected));
    }

    [Test]
    public async Task ShouldNotCalculateAListWithoutBase()
    {
        await SeedListAsync(1);

        await ThrowsAsync<ValidationException>(() => _service.CalculateListAsync(1));
        await ThrowsAsync<NotFoundException>(() => _service.CalculateListAsync(5));
    }

    [Test]
    public async Task ShouldManageRelationsBetweenConditionsAndLists()
    {
        await SeedListAsync(1);
        await SeedConditionsAsync();

        await _service.SaveRelationAsync(new RelacionInput(null, [new(6, "P1"), new(1, "C1")], 1));

        var created = (await _service.GetRelationsAsync()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(created.Lista, Is.EqualTo(1));
            Assert.That(
                created.Condiciones.Select(c => $"{c.ElementoNombre}={c.ValorNombre}"),
                Is.EqualTo(new[] { "Previsión=Previsión Ficticia", "Centro=Centro Ficticio" }));
        });

        await ThrowsAsync<ConflictException>(() => _service.DeleteListAsync(1));

        await _service.SaveRelationAsync(new RelacionInput(created.Indice, [new(6, "P2")], 1));
        Assert.That((await _service.GetRelationsAsync()).Single().Condiciones.Single().Codigo, Is.EqualTo("P2"));

        await _service.DeleteRelationAsync(created.Indice);
        Assert.That(await _service.GetRelationsAsync(), Is.Empty);
        await ThrowsAsync<NotFoundException>(() => _service.DeleteRelationAsync(created.Indice));
    }

    [Test]
    public async Task ShouldRejectInvalidRelations()
    {
        await SeedListAsync(1);
        await SeedConditionsAsync();

        RelacionInput[] invalid =
        [
            new(null, [], 1),
            new(null, [new(6, "")], 1),
            new(null, [new(6, "NOEXISTE")], 1),
            new(null, [new(7, "P1")], 1),
            new(null, [new(6, "P1"), new(6, "P2")], 1),
            new(null, [new(6, "P1")], 9),
        ];

        foreach (var relation in invalid)
        {
            await ThrowsAsync<ValidationException>(() => _service.SaveRelationAsync(relation));
        }

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM relacionesL"), Is.Zero);
    }

    [Test]
    public async Task ShouldManageDiscountsWithoutTouchingRelations()
    {
        await SeedListAsync(1);
        await SeedConditionsAsync();
        await _service.SaveRelationAsync(new RelacionInput(null, [new(6, "P1")], 1));

        await _service.SaveDiscountAsync(new DescuentoInput(null, "EX1", "EX3", 500, 300));
        var discount = (await _service.GetDiscountsAsync()).Single();

        Assert.That(discount, Is.EqualTo(new DescuentoDto(2, "EX1", "Examen Uno", "EX3", "Examen Tres", 500, 300)));
        await ThrowsAsync<NotFoundException>(() => _service.DeleteRelationAsync(discount.Indice));

        await _service.SaveDiscountAsync(new DescuentoInput(discount.Indice, "EX1", "EX2", 400, 200));
        Assert.That((await _service.GetDiscountsAsync()).Single().Final, Is.EqualTo(200));

        await _service.DeleteDiscountAsync(discount.Indice);
        Assert.That(await _service.GetDiscountsAsync(), Is.Empty);
        Assert.That(await _service.GetRelationsAsync(), Has.Count.EqualTo(1));

        await ThrowsAsync<ValidationException>(
            () => _service.SaveDiscountAsync(new DescuentoInput(null, "EX1", "NOV", 1, 1)));
        await ThrowsAsync<ValidationException>(
            () => _service.SaveDiscountAsync(new DescuentoInput(null, "EX1", "EX2", -1, 1)));
    }

    [Test]
    public async Task ShouldImportByGenericCodeReportingEachInvalidRow()
    {
        await SeedListAsync(1);
        await InsertPriceAsync("EX3", 1, 10);
        var table = new SpreadsheetTable(
            ["Código", "Precio"],
            [
                ["G1", 1200d],
                ["G9", 100d],
                ["G3", "abc"],
                ["G3", 12.5d],
                ["", 5d],
                ["0", 5d],
                ["G3", "900"],
                ["G3", 901d],
            ]);

        var result = await _service.ImportAsync(table, new ImportacionPreciosOptions { Lista = 1 });

        Assert.Multiple(() =>
        {
            Assert.That(result.Leidas, Is.EqualTo(6));
            Assert.That(result.Actualizados, Is.EqualTo(3));
            Assert.That(result.Rechazadas.Select(r => r.Fila), Is.EqualTo(new[] { 3, 4, 5, 9 }));
        });
        Assert.Multiple(async () =>
        {
            Assert.That(await PriceAsync("EX1", 1), Is.EqualTo(1200));
            Assert.That(await PriceAsync("EX2", 1), Is.EqualTo(1200));
            Assert.That(await PriceAsync("EX3", 1), Is.EqualTo(900));
        });
    }

    [Test]
    public async Task ShouldImportByInternalCodeIncludingAFileWithoutTitles()
    {
        await SeedListAsync(1);
        var table = new SpreadsheetTable(["700", "x", "EX1"], [["800", "x", "EX2"]]);

        var result = await _service.ImportAsync(
            table,
            new ImportacionPreciosOptions
            {
                Lista = 1, Codigo = CodigoImportacion.Codigo, ColumnaCodigo = 3, ColumnaPrecio = 1,
            });

        Assert.That(result.Actualizados, Is.EqualTo(2));
        Assert.That(await PriceAsync("EX1", 1), Is.EqualTo(700));
        Assert.That(await PriceAsync("EX2", 1), Is.EqualTo(800));
    }

    [Test]
    public async Task ShouldJoinThreeColumnsToBuildTheCode()
    {
        await SeedListAsync(1);
        await InsertExamAsync("EX9", "Examen Compuesto", "010203");
        var table = new SpreadsheetTable(["A", "B", "C", "Precio"], [["01", "02", "03", 450d]]);

        await _service.ImportAsync(
            table, new ImportacionPreciosOptions { Lista = 1, ColumnaPrecio = 4, CodigoEnTresColumnas = true });

        Assert.That(await PriceAsync("EX9", 1), Is.EqualTo(450));
    }

    [Test]
    public async Task ShouldRejectAnImportWithoutListOrColumns()
    {
        await SeedListAsync(1);
        var table = new SpreadsheetTable(["Código", "Precio"], [["G1", 1d]]);

        await ThrowsAsync<ValidationException>(
            () => _service.ImportAsync(table, new ImportacionPreciosOptions { Lista = 9 }));
        await ThrowsAsync<ValidationException>(
            () => _service.ImportAsync(table, new ImportacionPreciosOptions { Lista = 1, ColumnaPrecio = 3 }));
    }

    [Test]
    public async Task ShouldBuildAnExportWithTheRequestedLists()
    {
        await InsertPriceAsync("EX1", 2, 2000);

        var table = await _service.BuildExportAsync([1, 2]);
        var row = Enumerable.Range(0, table.Rows.Count).Single(i => table.GetText(i, 0) == "EX1");

        Assert.Multiple(() =>
        {
            Assert.That(table.Headers, Is.EqualTo(new[] { "Código", "Prestación", "Genérico", "Lista 1", "Lista 2" }));
            Assert.That(table.Rows, Has.Count.EqualTo(4));
            Assert.That(table.GetText(row, 3), Is.Empty);
            Assert.That(table.GetText(row, 4), Is.EqualTo("2000"));
        });
    }

    [Test]
    public async Task ShouldDenyEverythingWithoutTheModule()
    {
        SignIn(Permission.PrestacionesDefinicion);

        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetListsAsync());
        await ThrowsAsync<ForbiddenAccessException>(() => _service.GetPricesAsync());
        await ThrowsAsync<ForbiddenAccessException>(() => _service.SavePricesAsync([]));
        await ThrowsAsync<ForbiddenAccessException>(
            () => _service.CreateListAsync(new ListaPrecios { Numero = 1, Nombre = "x" }));
        await ThrowsAsync<ForbiddenAccessException>(() => _service.DeleteDiscountAsync(1));
        await ThrowsAsync<ForbiddenAccessException>(
            () => _service.ImportAsync(new SpreadsheetTable([], []), new ImportacionPreciosOptions { Lista = 1 }));
    }

    private Task SeedListAsync(int number)
    {
        return _service.CreateListAsync(new ListaPrecios { Numero = number, Nombre = $"Lista Ficticia {number}" });
    }

    private static async Task SeedConditionsAsync()
    {
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Centro", costo = 1 });
        await InsertAsync("elementosdefL", new { numero = 6, nombre = "Previsión", costo = 1 });
        await InsertAsync("elementosdefL", new { numero = 7, nombre = "Médico", costo = 0 });
        await InsertAsync("elementos1L", new { codigo = "C1", nombre = "Centro Ficticio" });
        await InsertAsync("elementosdetL", new { numero = 6, codigo = "P1", nombre = "Previsión Ficticia" });
        await InsertAsync("elementosdetL", new { numero = 6, codigo = "P2", nombre = "Otra Previsión" });
        await InsertAsync("elementosdetL", new { numero = 7, codigo = "P1", nombre = "Médico Ficticio" });
    }

    private static Task InsertExamAsync(string code, string name, string generic, int valued = 1, string type = "P")
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = name,
            generico = generic,
            tipo = type,
            valorizado = valued,
            habilitado = 1,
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

    private static Task InsertPriceAsync(string code, int list, long price)
    {
        return InsertAsync("examenescosL", new { codigo = code, lista = list, valor = price });
    }

    private static Task<long?> PriceAsync(string code, int list)
    {
        return ScalarAsync<long?>(
            "SELECT valor FROM examenescosL WHERE codigo = @code AND lista = @list", new { code, list });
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
}
