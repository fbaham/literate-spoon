using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Documents.Printing;
using PdfSharp.Pdf.IO;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Las pruebas automáticas nunca envían trabajos de impresión.</summary>
[TestFixture]
public class PrinterServiceTests
{
    private const string VirtualPrinter = "Microsoft Print to PDF";
    private const string OutputVariable = "ALIQUALAB_PRINT_OUTPUT";

    private readonly WinFormsPrinterService _service = new();

    [Test]
    public void ShouldRejectUnknownPrinter()
    {
        var options = new PrintOptions("Impresora que no existe " + Guid.NewGuid());

        Assert.That(() => _service.PrintAsync(Sample(), options), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public void ShouldRejectDocumentWithoutPages()
    {
        Assert.That(
            () => _service.PrintAsync(new PrintableDocument("Vacío", PageSize.Letter, [])),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ShouldRejectZeroCopies()
    {
        Assert.That(() => _service.PrintAsync(Sample(), new PrintOptions(Copies: 0)), Throws.TypeOf<ValidationException>());
    }

    /// <summary>
    /// Manual: imprime en la impresora virtual hacia el archivo indicado en ALIQUALAB_PRINT_OUTPUT.
    /// <c>dotnet test tests/Frontend/AliquaLab.Tests --filter "Name=ShouldPrintToMicrosoftPrintToPdf"</c>
    /// </summary>
    [Test]
    [Explicit("Envía un trabajo a la impresora virtual de Windows.")]
    public async Task ShouldPrintToMicrosoftPrintToPdf()
    {
        var output = Environment.GetEnvironmentVariable(OutputVariable);

        if (string.IsNullOrWhiteSpace(output))
        {
            Assert.Ignore($"Defina {OutputVariable} con la ruta del PDF de salida.");
        }

        Assume.That(_service.GetPrinters(), Does.Contain(VirtualPrinter));
        File.Delete(output!);

        await _service.PrintAsync(Sample(), new PrintOptions(VirtualPrinter, OutputFile: output));

        // El spooler termina de escribir el archivo después de que Print retorna.
        var length = -1L;

        for (var i = 0; i < 60; i++)
        {
            await Task.Delay(500);
            var current = File.Exists(output) ? new FileInfo(output).Length : 0;

            if (current > 0 && current == length)
            {
                break;
            }

            length = current;
        }

        using var pdf = PdfReader.Open(output!, PdfDocumentOpenMode.Import);
        Assert.Multiple(() =>
        {
            Assert.That(pdf.PageCount, Is.EqualTo(2));
            Assert.That(pdf.Pages[0].MediaBox.Width, Is.EqualTo(612).Within(1));
            Assert.That(pdf.Pages[0].MediaBox.Height, Is.EqualTo(792).Within(1));
        });
    }

    private static PrintableDocument Sample()
    {
        var title = new TextFont("Verdana", 18, Bold: true);
        var body = new TextFont("Tahoma", 10, Bold: true);

        var lines = Enumerable.Range(1, 10)
            .Select(i => (PageElement)new TextElement(36, 60 + (i * 20), $"Ejemplo de línea: {i}", body));

        return new PrintableDocument(
            "Prueba de impresión AliquaLab",
            PageSize.Letter,
            [
                new DocumentPage(
                [
                    new TextElement(36, 36, "Prueba de impresión (datos sintéticos)", title),
                    .. lines,
                    new LineElement(36, 290, 576, 290, 1),
                    new TextElement(306, 300, "Centrado", body, TextAlignment.Center),
                    new TextElement(576, 320, "Derecha", body, TextAlignment.Right),
                    new RectangleElement(18, 18, 576, 756),
                ]),
                new DocumentPage([new TextElement(36, 36, "Página 2", title)]),
            ]);
    }
}
