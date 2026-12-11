using System.Drawing.Imaging;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Documents;
using AliquaLab.Infrastructure.Documents.Pdf;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PdfSharp.Pdf.IO;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>PDF sintéticos en una carpeta temporal; no requiere Docker ni un visor.</summary>
[TestFixture]
public class PdfServiceTests
{
    private string _folder = null!;
    private TemporaryDocumentStore _store = null!;
    private PdfSharpService _service = null!;

    [SetUp]
    public void CreateService()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-pdf-").FullName;
        _store = new TemporaryDocumentStore(Path.Combine(_folder, "tmp"));
        _service = new PdfSharpService(_store);
    }

    [TearDown]
    public void DeleteFolder()
    {
        _store.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    [Test]
    public async Task ShouldCreatePdfWithRequestedPagesAndSize()
    {
        var logo = Path.Combine(_folder, "logo.png");
        using (var bitmap = new Bitmap(40, 20))
        {
            bitmap.Save(logo, ImageFormat.Png);
        }

        var font = new TextFont("Verdana", 10, Bold: true, Italic: true);
        var document = new PrintableDocument(
            "Informe sintético",
            PageSize.Letter,
            [
                new DocumentPage(
                [
                    new TextElement(40, 40, "Examen de prueba ñandú", font),
                    new TextElement(306, 60, "Centrado", new TextFont("Arial", 12), TextAlignment.Center),
                    new TextElement(570, 80, "Derecha", new TextFont("Arial", 12), TextAlignment.Right),
                    new LineElement(40, 100, 570, 100),
                    new RectangleElement(40, 110, 200, 50, 1.8),
                    new ImageElement(40, 170, logo, Width: 80),
                ]),
                new DocumentPage([new TextElement(40, 40, "Segunda página", font)]),
                new DocumentPage([]),
            ]);

        var path = await _service.CreateAsync(document);

        using var pdf = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        Assert.Multiple(() =>
        {
            Assert.That(path, Does.StartWith(Path.Combine(_folder, "tmp")).And.EndWith(".pdf"));
            Assert.That(pdf.PageCount, Is.EqualTo(3));
            Assert.That(pdf.Info.Title, Is.EqualTo("Informe sintético"));

            foreach (var page in pdf.Pages)
            {
                Assert.That(page.MediaBox.Width, Is.EqualTo(612).Within(0.01));
                Assert.That(page.MediaBox.Height, Is.EqualTo(792).Within(0.01));
            }
        });
    }

    [Test]
    public async Task ShouldCreateLandscapePage()
    {
        var path = await _service.CreateAsync(
            new PrintableDocument("Planilla", PageSize.A4.Landscape(), [new DocumentPage([])]));

        using var pdf = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        var box = pdf.Pages[0].MediaBox;
        Assert.Multiple(() =>
        {
            Assert.That(box.Width, Is.EqualTo(841.89).Within(0.01));
            Assert.That(box.Height, Is.EqualTo(595.276).Within(0.01));
        });
    }

    [Test]
    public void ShouldRejectDocumentWithoutPages()
    {
        Assert.That(
            () => _service.CreateAsync(new PrintableDocument("Vacío", PageSize.Letter, [])),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ShouldReportMissingImage()
    {
        var document = WithImage(Path.Combine(_folder, "no-existe.png"));

        Assert.That(() => _service.CreateAsync(document), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldRejectInvalidImage()
    {
        var path = Path.Combine(_folder, "rota.png");
        File.WriteAllText(path, "esto no es una imagen");

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(WithImage(path)));
    }

    [Test]
    public void ShouldResolveDocumentServicesFromTheContainer()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.AddInfrastructure();
        using var provider = builder.Services.BuildServiceProvider();

        Assert.Multiple(() =>
        {
            Assert.That(provider.GetRequiredService<IPdfService>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IDocumentViewer>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IPrinterService>(), Is.Not.Null);
        });
    }

    private static PrintableDocument WithImage(string path)
    {
        return new PrintableDocument("Imagen", PageSize.Letter, [new DocumentPage([new ImageElement(0, 0, path)])]);
    }
}
