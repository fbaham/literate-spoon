using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Application.Features.Intercambios.Services;
using AliquaLab.Infrastructure.Documents.Spreadsheets;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Intercambios;

/// <summary>Exportación de definiciones e importación desde planillas, con datos inventados.</summary>
[TestFixture]
public class IntercambioServiceTests : LabDatabaseFixture
{
    private string _folder = string.Empty;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-exchange-").FullName;
    }

    [TearDown]
    public void DeleteFolder()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [Test]
    public async Task ShouldImportExamsOnceWithTheirBasicLayoutAndExportThem()
    {
        var path = await SheetAsync(
            ["Código", "Nombre"],
            ["0301001", "Química de prueba"],
            ["123", "Código corto"]);

        var first = await ImportAsync(CategoriaImportacion.Prestaciones, path);
        var second = await ImportAsync(CategoriaImportacion.Prestaciones, path);

        Assert.Multiple(async () =>
        {
            Assert.That(first.Incorporados, Is.EqualTo(1));
            Assert.That(first.Invalidos, Is.EqualTo(new[] { 3 }));
            Assert.That((second.Incorporados, second.Existentes), Is.EqualTo((0, 1)));
            Assert.That(await ScalarAsync<string>("SELECT seccion FROM examenesdefL"), Is.EqualTo("1"));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM examenesdetL"), Is.EqualTo(10));
        });

        var files = await ExportAsync(CategoriaExportacion.Prestaciones);
        var definition = (await File.ReadAllLinesAsync(Path.Combine(_folder, "examenesdef.lab"))).Single().Split(';');
        var details = await File.ReadAllLinesAsync(Path.Combine(_folder, "examenesdet.lab"));

        Assert.Multiple(() =>
        {
            // Sin registros de costos ni perfiles no se escriben sus archivos.
            Assert.That(files, Is.EqualTo(new[] { "examenesdef.lab", "examenesdet.lab" }));
            Assert.That(definition, Has.Length.EqualTo(35));
            Assert.That(definition[0], Is.EqualTo("0301001"));
            Assert.That(definition[1], Is.EqualTo("Química de prueba"));
            Assert.That(definition[3], Is.EqualTo("Quimica de prueba"));
            Assert.That(details, Has.Length.EqualTo(10));
            Assert.That(details[0].Split(';'), Has.Length.EqualTo(81));
        });
    }

    [Test]
    public async Task ShouldImportElementsWithoutDuplicatingCodes()
    {
        var path = await SheetAsync(["Código", "Nombre"], ["12", "Médico Uno"], ["ABCDEF", "Código largo"]);

        var first = await ImportAsync(CategoriaImportacion.Elemento7, path);
        var second = await ImportAsync(CategoriaImportacion.Elemento7, path);
        var files = await ExportAsync(CategoriaExportacion.ElementosAdicionales);

        Assert.Multiple(async () =>
        {
            Assert.That(first.Incorporados, Is.EqualTo(1));
            Assert.That(second.Existentes, Is.EqualTo(1));
            Assert.That(
                await ScalarAsync<string>("SELECT codigo FROM elementosdetL WHERE numero = 7"), Is.EqualTo("00012"));
            Assert.That(files, Is.EqualTo(new[] { "elementosdet5.lab" }));
            Assert.That(
                await File.ReadAllTextAsync(Path.Combine(_folder, "elementosdet5.lab")),
                Does.StartWith("7;00012;Médico Uno;"));
        });
    }

    [Test]
    public async Task ShouldExportCentersWithTheirElementNumber()
    {
        await InsertAsync("elementos1L", new
        {
            codigo = "01", nombre = "Central", bloqueo = 0, pendientes = 0, comportamientoweb = "",
        });

        await ExportAsync(CategoriaExportacion.Centros);

        Assert.That(
            await File.ReadAllTextAsync(Path.Combine(_folder, "elementosdet1.lab")),
            Does.StartWith("1;01;Central;"));
    }

    [Test]
    public async Task ShouldImportPatientsOnlyOnce()
    {
        var path = await SheetAsync(
            ["N", "Cédula", "Nombre", "Fono", "Nacimiento", "Edad", "G", "H", "Dirección"],
            ["1", "111111111", "MARIA PRUEBA", "123", "05.03.1980", "46", "", "", "Calle 1"],
            ["2", "", "PEDRO PRUEBA", "", "01.01.1990", "36", "", "", ""],
            ["3", "222222222", "", "", "", "", "", "", ""]);

        var first = await ImportAsync(CategoriaImportacion.Pacientes, path);
        var second = await ImportAsync(CategoriaImportacion.Pacientes, path);

        Assert.Multiple(async () =>
        {
            Assert.That(first.Incorporados, Is.EqualTo(2));
            Assert.That(first.Invalidos, Is.EqualTo(new[] { 4 }));
            Assert.That((second.Incorporados, second.Existentes), Is.EqualTo((0, 2)));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM pacientesL"), Is.EqualTo(2));
            Assert.That(
                await ScalarAsync<string>(
                    "SELECT cedula + '|' + sexo + '|' + fnacimiento + '|' + elemento11 + '|' + elemento12 "
                    + "FROM pacientesL WHERE nombre = N'MARIA PRUEBA'"),
                Is.EqualTo("11.111.111-1|Femenino|05.03.1980|123|Calle 1"));
        });
    }

    [Test]
    public async Task ShouldNotImportWithoutTheImportPermission()
    {
        var path = await SheetAsync(["Código", "Nombre"], ["12", "Médico Uno"]);

        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => ImportAsync(CategoriaImportacion.Elemento7, path, Permission.PeriodosCreacion));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL"), Is.Zero);
    }

    [Test]
    public async Task ShouldRejectAnExportWithoutCategories()
    {
        await Assert.ThrowsAsync<ValidationException>(() => ExportAsync());
    }

    private static IntercambioService Service(
        IIntercambioData data, ITransferenciaData transfers, IPacienteData patients, params Permission[] permissions)
    {
        var session = TransferenciaServiceTests.SignedIn(permissions);

        return new IntercambioService(
            data,
            transfers,
            patients,
            new ClosedXmlSpreadsheetService(),
            new AuthorizationService(session),
            session,
            TimeProvider.System,
            new ClinicalCalendar(),
            NullLogger<IntercambioService>.Instance);
    }

    private static Task<TResult> WithIntercambioAsync<TResult>(
        Func<IntercambioService, Task<TResult>> action, params Permission[] permissions)
    {
        return WithServiceAsync((IIntercambioData data) =>
            WithServiceAsync((ITransferenciaData transfers) =>
                WithServiceAsync((IPacienteData patients) =>
                    action(Service(data, transfers, patients, permissions)))));
    }

    private static Task<ResultadoImportacion> ImportAsync(
        CategoriaImportacion category, string path, params Permission[] permissions)
    {
        return WithIntercambioAsync(
            service => service.ImportAsync(category, path),
            permissions.Length > 0 ? permissions : [Permission.PeriodosCreacion, Permission.RespaldosGeneracion]);
    }

    private Task<IReadOnlyList<string>> ExportAsync(params CategoriaExportacion[] categories)
    {
        return WithIntercambioAsync(
            service => service.ExportAsync(categories, _folder), Permission.PeriodosCreacion);
    }

    private async Task<string> SheetAsync(string[] headers, params string[][] rows)
    {
        var path = Path.Combine(_folder, "origen.xlsx");
        var table = new SpreadsheetTable(
            headers, rows.Select(row => (IReadOnlyList<object?>)row.Cast<object?>().ToList()).ToList());
        await new ClosedXmlSpreadsheetService().ExportAsync(path, table);

        return path;
    }
}
