using System.ComponentModel;
using System.Diagnostics;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Documents;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>El arranque del proceso es falso: nunca se abre el visor real.</summary>
[TestFixture]
public class DocumentViewerTests
{
    private readonly List<ProcessStartInfo> _started = [];
    private string _folder = null!;
    private ShellDocumentViewer _viewer = null!;

    [SetUp]
    public void CreateViewer()
    {
        _started.Clear();
        _folder = Directory.CreateTempSubdirectory("aliqualab-visor-").FullName;
        _viewer = new ShellDocumentViewer(_started.Add);
    }

    [TearDown]
    public void DeleteFolder()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [TestCase("informe.pdf")]
    [TestCase("INFORME.PDF")]
    public void ShouldOpenExistingPdfWithTheShell(string name)
    {
        var path = CreateFile(name);

        _viewer.Open(path);

        Assert.That(_started, Has.Count.EqualTo(1));
        Assert.Multiple(() =>
        {
            Assert.That(_started[0].FileName, Is.EqualTo(path));
            Assert.That(_started[0].UseShellExecute, Is.True);
            Assert.That(_started[0].Arguments, Is.Empty);
        });
    }

    [TestCase("programa.exe")]
    [TestCase("script.bat")]
    [TestCase("informe.pdf.cmd")]
    [TestCase("sin-extension")]
    public void ShouldRejectOtherFileTypes(string name)
    {
        var path = CreateFile(name);

        Assert.That(() => _viewer.Open(path), Throws.TypeOf<ValidationException>());
        Assert.That(_started, Is.Empty);
    }

    [TestCase("no-existe.pdf")]
    [TestCase("https://ejemplo.invalid/informe.pdf")]
    public void ShouldRejectMissingFilesAndAddresses(string path)
    {
        Assert.That(() => _viewer.Open(path), Throws.TypeOf<NotFoundException>());
        Assert.That(_started, Is.Empty);
    }

    [Test]
    public void ShouldExplainWhenWindowsCannotOpenThePdf()
    {
        var viewer = new ShellDocumentViewer(_ => throw new Win32Exception(1155));
        var path = CreateFile("informe.pdf");

        Assert.That(() => viewer.Open(path), Throws.TypeOf<ConflictException>());
    }

    private string CreateFile(string name)
    {
        var path = Path.Combine(_folder, name);
        File.WriteAllText(path, "contenido sintético");
        return path;
    }
}
