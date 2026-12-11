using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Ayuda.Models;
using AliquaLab.Application.Features.Ayuda.Services;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Features.Ayuda;

[TestFixture]
public class AyudaServiceTests
{
    private string _folder = null!;

    [SetUp]
    public void SetUp()
    {
        _folder = Path.Combine(Path.GetTempPath(), "aliqualab-ayuda-" + Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Test]
    public void ShouldListOnlyPdfManualsInTheConfiguredFolder()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllBytes(Path.Combine(_folder, "b manual.PDF"), new byte[2048]);
        File.WriteAllBytes(Path.Combine(_folder, "a guia.pdf"), new byte[10]);
        File.WriteAllText(Path.Combine(_folder, "notas.txt"), "x");

        var info = Create(out _).GetInfo();

        Assert.Multiple(() =>
        {
            Assert.That(info.FolderExists, Is.True);
            Assert.That(info.Version, Is.Not.Empty);
            Assert.That(info.Manuals.Select(m => m.Name), Is.EqualTo(new[] { "a guia", "b manual" }));
            Assert.That(info.Manuals[1].SizeBytes, Is.EqualTo(2048));
        });
    }

    [Test]
    public void ShouldReportMissingFolderWithoutFailing()
    {
        var info = Create(out _).GetInfo();

        Assert.Multiple(() =>
        {
            Assert.That(info.FolderExists, Is.False);
            Assert.That(info.Manuals, Is.Empty);
            Assert.That(info.ManualsFolder, Is.EqualTo(_folder));
        });
    }

    [Test]
    public void ShouldUseTheManualsFolderNextToTheExecutableByDefault()
    {
        var service = new AyudaService(Options.Create(new AyudaOptions()), new FakeViewer());

        Assert.That(
            service.GetInfo().ManualsFolder,
            Is.EqualTo(Path.GetFullPath(AyudaService.DefaultFolderName, AppContext.BaseDirectory)));
    }

    [Test]
    public void ShouldOpenManualsThroughTheViewerAndRejectFilesOutsideTheFolder()
    {
        Directory.CreateDirectory(_folder);
        var manual = Path.Combine(_folder, "manual.pdf");
        File.WriteAllBytes(manual, new byte[1]);
        var service = Create(out var viewer);

        service.Open(manual);
        Assert.That(viewer.Opened, Is.EqualTo(manual));

        viewer.Opened = null;
        Assert.Throws<ValidationException>(() => service.Open(Path.Combine(_folder, "..", "otro.pdf")));
        Assert.Throws<ValidationException>(() => service.Open(Path.Combine(_folder, "sub", "otro.pdf")));
        Assert.That(viewer.Opened, Is.Null);
    }

    private AyudaService Create(out FakeViewer viewer)
    {
        viewer = new FakeViewer();

        return new AyudaService(Options.Create(new AyudaOptions { ManualsPath = _folder }), viewer);
    }

    private sealed class FakeViewer : IDocumentViewer
    {
        public string? Opened { get; set; }

        public void Open(string path) => Opened = path;
    }
}
