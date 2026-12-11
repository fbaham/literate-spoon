using System.ComponentModel;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Documents.Spreadsheets;
using ClosedXML.Excel;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Planillas sintéticas en una carpeta temporal; no requiere Docker ni Office.</summary>
[TestFixture]
public class SpreadsheetServiceTests
{
    private readonly ClosedXmlSpreadsheetService _service = new();
    private string _folder = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-xlsx-").FullName;
    }

    [TearDown]
    public void DeleteFolder()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [Test]
    public async Task ShouldRoundTripTypedValues()
    {
        var path = PathFor("ida-y-vuelta.xlsx");
        var table = new SpreadsheetTable(
            ["Nombre", "Cantidad", "Precio", "Fecha", "Fecha y hora", "Vigente", "Vacío"],
            [
                ["Examen de prueba ñandú", 3, 1234.5m, new DateOnly(2026, 3, 15), new DateTime(2026, 3, 15, 8, 30, 0), true, null],
                ["Otro", 0, -2.25, new DateOnly(2025, 1, 1), new DateTime(2025, 1, 1, 23, 59, 59), false, null],
            ]);

        await _service.ExportAsync(path, table, "Datos");
        var read = await _service.ImportAsync(path, "Datos");

        Assert.Multiple(() =>
        {
            Assert.That(read.Headers, Is.EqualTo(table.Headers));
            Assert.That(read.HeaderRowNumber, Is.EqualTo(1));
            Assert.That(read.Rows, Has.Count.EqualTo(2));
            Assert.That(
                read.Rows[0],
                Is.EqualTo(new object?[] { "Examen de prueba ñandú", 3d, 1234.5d, new DateTime(2026, 3, 15), new DateTime(2026, 3, 15, 8, 30, 0), true, null }));
            Assert.That(read.GetText(0, 1), Is.EqualTo("3"));
            Assert.That(read.GetText(0, 2), Is.EqualTo("1234.5"));
            Assert.That(read.GetText(0, 3), Is.EqualTo("2026-03-15"));
            Assert.That(read.GetText(0, 4), Is.EqualTo("2026-03-15 08:30:00"));
            Assert.That(read.GetText(0, 6), Is.Empty);
            Assert.That(read.GetText(1, 2), Is.EqualTo("-2.25"));
        });
    }

    [TestCase("=1+1")]
    [TestCase("=HYPERLINK(\"http://ejemplo.invalid\",\"clic\")")]
    [TestCase("+56 9 0000 0000")]
    [TestCase("-2+3")]
    [TestCase("@SUM(A1:A2)")]
    [TestCase("\t=1+1")]
    public async Task ShouldKeepFormulaLikeTextAsText(string text)
    {
        var path = PathFor("formulas.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable([text], [[text]]));

        using (var workbook = new XLWorkbook(path))
        {
            Assert.Multiple(() =>
            {
                foreach (var cell in new[] { workbook.Worksheet(1).Cell("A1"), workbook.Worksheet(1).Cell("A2") })
                {
                    Assert.That(cell.HasFormula, Is.False);
                    Assert.That(cell.DataType, Is.EqualTo(XLDataType.Text));
                    Assert.That(cell.GetString(), Is.EqualTo(text));
                    Assert.That(cell.Style.IncludeQuotePrefix, Is.True);
                }
            });
        }

        var read = await _service.ImportAsync(path);
        Assert.That(read.GetText(0, 0), Is.EqualTo(text));
    }

    [TestCase("0012345678")]
    [TestCase("00.123.456-K")]
    [TestCase("007")]
    [TestCase("1E5")]
    [TestCase("12-03")]
    [TestCase("TRUE")]
    [TestCase("'comillas'")]
    [TestCase("  con espacios  ")]
    [TestCase("línea 1\nlínea 2")]
    [TestCase("_x0041_")]
    public async Task ShouldPreserveTextExactly(string text)
    {
        var path = PathFor("texto.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable(["Código"], [[text]]));
        var read = await _service.ImportAsync(path);

        Assert.That(read.Rows[0][0], Is.EqualTo(text));
    }

    [Test]
    public async Task ShouldFormatTextCellsAsTextSoLeadingZerosSurviveEditing()
    {
        var path = PathFor("codigos.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable(["Código"], [["007"]]));

        using var workbook = new XLWorkbook(path);
        Assert.That(workbook.Worksheet(1).Cell("A2").Style.NumberFormat.NumberFormatId, Is.EqualTo(49));
    }

    [Test]
    public async Task ShouldNotLoseDigitsOfLongNumbers()
    {
        var path = PathFor("largos.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable(["Corto", "Largo"], [[123456789012L, 1234567890123456789L]]));
        var read = await _service.ImportAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(read.GetText(0, 0), Is.EqualTo("123456789012"));
            Assert.That(read.GetText(0, 1), Is.EqualTo("1234567890123456789"));
        });
    }

    [Test]
    public async Task ShouldExportObjectsUsingDisplayNamesAsHeaders()
    {
        var path = PathFor("objetos.xlsx");
        ExportRow[] rows = [new("0001", "Hemograma", 4500), new("0002", "Glicemia", 2000)];

        await _service.ExportAsync(path, rows);
        var read = await _service.ImportAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(read.Headers, Is.EqualTo(new[] { "Código", "Name", "Price" }));
            Assert.That(read.Rows, Has.Count.EqualTo(2));
            Assert.That(read.Rows[0], Is.EqualTo(new object?[] { "0001", "Hemograma", 4500d }));
            Assert.That(read.GetText(1, read.IndexOf(" código ")), Is.EqualTo("0002"));
            Assert.That(read.IndexOf("No existe"), Is.EqualTo(-1));
        });
    }

    [Test]
    public async Task ShouldExportOnlyHeadersWhenThereAreNoRows()
    {
        var path = PathFor("sin-filas.xlsx");

        await _service.ExportAsync(path, Array.Empty<ExportRow>());
        var read = await _service.ImportAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(read.Headers, Has.Count.EqualTo(3));
            Assert.That(read.Rows, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldImportWorkbookCreatedOutsideTheService()
    {
        var path = PathFor("externa.xlsx");

        using (var workbook = new XLWorkbook())
        {
            workbook.Worksheets.Add("Portada");
            var sheet = workbook.Worksheets.Add("hoja1");
            sheet.Cell("B3").Value = "cédula";
            sheet.Cell("D3").Value = "total";
            sheet.Cell("B4").Value = 123;
            sheet.Cell("B4").Style.NumberFormat.Format = "000000";
            sheet.Cell("C4").Value = "sin encabezado";
            sheet.Cell("D4").FormulaA1 = "B4*2";
            sheet.Cell("B6").Value = 456;
            workbook.SaveAs(path, new SaveOptions { EvaluateFormulasBeforeSaving = true });
        }

        var read = await _service.ImportAsync(path, "HOJA1");

        Assert.Multiple(() =>
        {
            Assert.That(read.Headers, Is.EqualTo(new[] { "cédula", "F2", "total" }));
            Assert.That(read.HeaderRowNumber, Is.EqualTo(3));
            Assert.That(read.Rows, Has.Count.EqualTo(3));
            Assert.That(read.Rows[0], Is.EqualTo(new object?[] { "000123", "sin encabezado", 246d }));
            Assert.That(read.Rows[1], Is.All.Null);
            Assert.That(read.Rows[2][0], Is.EqualTo(456d));
        });
    }

    [Test]
    public async Task ShouldReturnEmptyTableForEmptySheet()
    {
        var path = PathFor("vacia.xlsx");

        using (var workbook = new XLWorkbook())
        {
            workbook.Worksheets.Add("Hoja1");
            workbook.SaveAs(path);
        }

        var read = await _service.ImportAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(read.Headers, Is.Empty);
            Assert.That(read.Rows, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldReplaceExistingFileAndLeaveNoTemporaryFiles()
    {
        var path = PathFor("reemplazo.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable(["A"], [["primero"]]));
        await _service.ExportAsync(path, new SpreadsheetTable(["A"], [["segundo"]]));
        var read = await _service.ImportAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(read.GetText(0, 0), Is.EqualTo("segundo"));
            Assert.That(Directory.GetFiles(_folder), Is.EqualTo(new[] { path }));
        });
    }

    [Test]
    public async Task ShouldCleanInvalidSheetNames()
    {
        var path = PathFor("nombre-hoja.xlsx");

        await _service.ExportAsync(path, new SpreadsheetTable(["A"], []), "Resumen 01/2026: [todas las secciones del laboratorio]");

        using var workbook = new XLWorkbook(path);
        Assert.That(workbook.Worksheet(1).Name, Is.EqualTo("Resumen 01 2026   todas las sec"));
    }

    [Test]
    public async Task ShouldFailWhenFileIsOpenByAnotherProgram()
    {
        var path = PathFor("abierto.xlsx");
        await _service.ExportAsync(path, new SpreadsheetTable(["A"], [["original"]]));

        using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            await Assert.ThrowsAsync<ConflictException>(() => _service.ExportAsync(path, new SpreadsheetTable(["A"], [])));
            await Assert.ThrowsAsync<ConflictException>(() => _service.ImportAsync(path));
        }

        Assert.That(Directory.GetFiles(_folder), Is.EqualTo(new[] { path }));
    }

    [Test]
    public async Task ShouldFailWhenTextExceedsExcelLimit()
    {
        var table = new SpreadsheetTable(["A"], [[new string('x', 32_768)]]);

        await Assert.ThrowsAsync<ValidationException>(() => _service.ExportAsync(PathFor("largo.xlsx"), table));
    }

    [TestCase("antigua.xls")]
    [TestCase("datos.csv")]
    public async Task ShouldRejectFormatsOtherThanXlsx(string name)
    {
        await Assert.ThrowsAsync<ValidationException>(() => _service.ImportAsync(PathFor(name)));
        await Assert.ThrowsAsync<ValidationException>(() => _service.ExportAsync(PathFor(name), new SpreadsheetTable(["A"], [])));
    }

    [Test]
    public async Task ShouldFailWhenFileDoesNotExist()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.ImportAsync(PathFor("no-existe.xlsx")));
    }

    [Test]
    public async Task ShouldFailWhenSheetDoesNotExist()
    {
        var path = PathFor("una-hoja.xlsx");
        await _service.ExportAsync(path, new SpreadsheetTable(["A"], []));

        var error = await Assert.ThrowsAsync<NotFoundException>(() => _service.ImportAsync(path, "otra"));

        Assert.That(error!.Message, Does.Contain("Hoja1"));
    }

    [Test]
    public async Task ShouldFailWhenFileIsNotAWorkbook()
    {
        var path = PathFor("corrupta.xlsx");
        await File.WriteAllTextAsync(path, "esto no es una planilla");

        await Assert.ThrowsAsync<ValidationException>(() => _service.ImportAsync(path));
    }

    private string PathFor(string name)
    {
        return Path.Combine(_folder, name);
    }

    private sealed record ExportRow([property: DisplayName("Código")] string Code, string Name, int Price);
}
