using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Ftp;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

[TestFixture]
public class FileTransferTests
{
    private string _directory = null!;
    private FakeCredentialStore _credentials = null!;
    private RecordingLogger<FluentFtpFileTransfer> _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _directory = Directory.CreateTempSubdirectory("aliqualab-ftp-").FullName;
        _credentials = new FakeCredentialStore();
        _logger = new RecordingLogger<FluentFtpFileTransfer>();
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, recursive: true);

    [Test]
    public async Task ShouldUploadIntoBaseDirectory()
    {
        using var server = Started(new FakeFtpServer());
        var local = LocalFile("contenido sintetico");

        await Transfer(server).UploadAsync("principal", local, "informes/202601/archivo.pdf");

        Assert.That(server.Files["base/informes/202601/archivo.pdf"], Is.EqualTo(File.ReadAllBytes(local)));
    }

    [Test]
    public async Task ShouldDownloadFile()
    {
        using var server = Started(new FakeFtpServer());
        server.Files["base/data/medicos.lab"] = "a;b;c"u8.ToArray();
        var local = Path.Combine(_directory, "medicos.lab");

        await Transfer(server).DownloadAsync("principal", "data/medicos.lab", local);

        Assert.That(File.ReadAllText(local), Is.EqualTo("a;b;c"));
    }

    [Test]
    public async Task ShouldNotLeaveFilesWhenDownloadFails()
    {
        using var server = Started(new FakeFtpServer());
        var local = Path.Combine(_directory, "falta.lab");

        await Assert.ThrowsAsync<ConflictException>(
            () => Transfer(server).DownloadAsync("principal", "data/falta.lab", local));

        Assert.That(Directory.GetFiles(_directory), Is.Empty);
    }

    [Test]
    public async Task ShouldListOnlySafeNames()
    {
        using var server = Started(new FakeFtpServer());
        server.Listing.AddRange(["uno.pdf", "base/informes/dos.pdf", "..", "..\\..\\mal.exe", "c:mal"]);

        var names = await Transfer(server).ListAsync("principal", "informes/");

        Assert.That(names, Is.EqualTo(new[] { "uno.pdf", "dos.pdf" }));
    }

    [Test]
    public async Task ShouldDeleteFile()
    {
        using var server = Started(new FakeFtpServer());
        server.Files["base/informes/viejo.pdf"] = [1];

        await Transfer(server).DeleteAsync("principal", "informes/viejo.pdf");

        Assert.That(server.Files, Is.Empty);
    }

    [TestCase("")]
    [TestCase("/etc/clave")]
    [TestCase("../fuera.pdf")]
    [TestCase("informes/../../fuera.pdf")]
    [TestCase("informes\\fuera.pdf")]
    [TestCase("informes/*")]
    [TestCase("a.pdf\r\nDELE b.pdf")]
    public async Task ShouldRejectUnsafeRemotePaths(string path)
    {
        using var server = Started(new FakeFtpServer());

        await Assert.ThrowsAsync<ValidationException>(() => Transfer(server).DeleteAsync("principal", path));

        Assert.That(server.Commands, Is.Empty);
    }

    [TestCase(TransportSecurity.Auto, true, false)]
    [TestCase(TransportSecurity.ImplicitTls, false, true)]
    public async Task ShouldRejectUntrustedCertificate(TransportSecurity security, bool offersTls, bool implicitTls)
    {
        using var server = Started(new FakeFtpServer { OffersTls = offersTls, ImplicitTls = implicitTls });

        var error = await Assert.ThrowsAsync<ConflictException>(
            () => Transfer(server, security).ListAsync("principal", ""));

        Assert.That(error!.Message, Does.Contain("conexión segura"));

        Assert.That(server.Commands, Has.None.StartsWith("USER").And.None.StartsWith("PASS"));
    }

    [Test]
    public async Task ShouldNotSendPasswordWhenTlsIsRequiredAndMissing()
    {
        using var server = Started(new FakeFtpServer());

        await Assert.ThrowsAsync<ConflictException>(
            () => Transfer(server, TransportSecurity.RequireTls).ListAsync("principal", ""));

        Assert.That(server.Commands, Has.None.StartsWith("USER").And.None.StartsWith("PASS"));
    }

    [Test]
    public async Task ShouldPreferProtectedCredential()
    {
        using var server = Started(new FakeFtpServer());
        _credentials.SaveCredential("Ftp:principal", new ProtectedCredential("protegido", "sintetica"));

        await Transfer(server).ListAsync("principal", "");

        Assert.That(server.Commands, Does.Contain("USER protegido"));
    }

    [Test]
    public async Task ShouldFailWithoutCredential()
    {
        using var server = Started(new FakeFtpServer());

        await Assert.ThrowsAsync<ConflictException>(
            () => Transfer(server, password: null).ListAsync("principal", ""));

        Assert.That(server.Commands, Is.Empty);
    }

    [Test]
    public async Task ShouldFailForUnknownDestination()
    {
        using var server = Started(new FakeFtpServer());

        await Assert.ThrowsAsync<NotFoundException>(() => Transfer(server).ListAsync("otro", ""));
    }

    [Test]
    public async Task ShouldNotLogFileNames()
    {
        using var server = Started(new FakeFtpServer());

        await Assert.ThrowsAsync<ConflictException>(
            () => Transfer(server).DeleteAsync("principal", "informes/nombre_sintetico.pdf"));

        Assert.That(_logger.Entries, Is.Not.Empty.And.None.Contains("nombre_sintetico"));
    }

    private static FakeFtpServer Started(FakeFtpServer server)
    {
        server.Start();
        return server;
    }

    private string LocalFile(string content)
    {
        var path = Path.Combine(_directory, "local.pdf");
        File.WriteAllText(path, content);
        return path;
    }

    private FluentFtpFileTransfer Transfer(
        FakeFtpServer server, TransportSecurity security = TransportSecurity.Auto, string? password = "sintetica")
    {
        var options = new IntegrationOptions { TimeoutSeconds = 10 };
        options.Ftp["principal"] = new FtpDestinationOptions
        {
            Host = "127.0.0.1",
            Port = server.Port,
            BaseDirectory = "base",
            Security = security,
            UserName = "prueba",
            Password = password,
        };

        return new FluentFtpFileTransfer(Options.Create(options), _credentials, _logger);
    }
}
