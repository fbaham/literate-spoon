using AliquaLab.Infrastructure.Documents;

namespace AliquaLab.Tests.Infrastructure;

[TestFixture]
public class TemporaryDocumentStoreTests
{
    private string _root = null!;

    [SetUp]
    public void CreateRoot()
    {
        _root = Directory.CreateTempSubdirectory("aliqualab-tmp-").FullName;
    }

    [TearDown]
    public void DeleteRoot()
    {
        Directory.Delete(_root, recursive: true);
    }

    [Test]
    public void ShouldUseTheUserLocalFolderByDefault()
    {
        using var store = new TemporaryDocumentStore();

        var expected = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AliquaLab", "tmp");

        Assert.That(store.CreatePath(".pdf"), Does.StartWith(expected + Path.DirectorySeparatorChar));
    }

    [Test]
    public void ShouldDeleteItsFilesOnDispose()
    {
        var store = new TemporaryDocumentStore(_root);
        File.WriteAllText(store.CreatePath(".pdf"), "x");

        store.Dispose();

        Assert.That(Directory.GetFileSystemEntries(_root), Is.Empty);
    }

    [Test]
    public void ShouldNotDeleteFilesOfAnotherRunningInstance()
    {
        using var running = new TemporaryDocumentStore(_root);
        var path = running.CreatePath(".pdf");
        File.WriteAllText(path, "x");

        using (var other = new TemporaryDocumentStore(_root))
        {
            other.DeleteOrphans();
        }

        Assert.That(File.Exists(path), Is.True);
    }

    [Test]
    public void ShouldDeleteLeftoversOfPreviousRuns()
    {
        var leftover = Directory.CreateDirectory(Path.Combine(_root, "anterior")).FullName;
        File.WriteAllText(Path.Combine(leftover, "documento.pdf"), "x");
        File.WriteAllText(leftover + ".lock", string.Empty);

        using var store = new TemporaryDocumentStore(_root);
        store.DeleteOrphans();

        Assert.That(Directory.GetFileSystemEntries(_root), Is.Empty);
    }

    [Test]
    public void ShouldDeleteAFileInUseInALaterCleanup()
    {
        var store = new TemporaryDocumentStore(_root);
        var open = store.CreatePath(".pdf");
        var closed = store.CreatePath(".pdf");
        File.WriteAllText(closed, "x");

        // Simula un visor que mantiene el PDF abierto al salir.
        using (new FileStream(open, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            store.Dispose();

            Assert.Multiple(() =>
            {
                Assert.That(File.Exists(open), Is.True);
                Assert.That(File.Exists(closed), Is.False);
            });
        }

        using var next = new TemporaryDocumentStore(_root);
        next.DeleteOrphans();

        Assert.That(Directory.GetFileSystemEntries(_root), Is.Empty);
    }
}
