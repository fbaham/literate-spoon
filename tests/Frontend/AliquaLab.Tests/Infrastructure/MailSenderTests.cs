using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Mail;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

[TestFixture]
public class MailSenderTests
{
    private const string Recipient = "destino@ejemplo.test";

    private FakeCredentialStore _credentials = null!;
    private RecordingLogger<MailKitMailSender> _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _credentials = new FakeCredentialStore();
        _logger = new RecordingLogger<MailKitMailSender>();
    }

    [Test]
    public async Task ShouldSendMessageWithAttachment()
    {
        using var server = Started(new FakeSmtpServer());
        var attachment = Path.Combine(Path.GetTempPath(), $"adjunto-{Guid.NewGuid():N}.txt");
        File.WriteAllText(attachment, "sintetico");

        try
        {
            await Sender(server).SendAsync(new OutgoingMail([Recipient], "Asunto", "Cuerpo", [attachment]));
        }
        finally
        {
            File.Delete(attachment);
        }

        Assert.That(server.Messages, Has.Count.EqualTo(1));
        Assert.That(server.Messages[0], Does.Contain("Subject: Asunto").And.Contain(Path.GetFileName(attachment)[..8]));
        Assert.That(server.Commands, Has.Some.Contains(Recipient));
    }

    [Test]
    public async Task ShouldNotSendPasswordWithoutTls()
    {
        using var server = Started(new FakeSmtpServer());
        _credentials.SaveCredential("Mail", new ProtectedCredential("usuario@ejemplo.test", "sintetica"));

        await Assert.ThrowsAsync<ConflictException>(() => Sender(server).SendAsync(Mail()));

        Assert.That(server.Commands, Has.None.StartsWith("AUTH").And.None.StartsWith("MAIL"));
    }

    [TestCase(TransportSecurity.Auto, true, false)]
    [TestCase(TransportSecurity.RequireTls, true, false)]
    [TestCase(TransportSecurity.ImplicitTls, false, true)]
    public async Task ShouldRejectUntrustedCertificate(TransportSecurity security, bool offersTls, bool implicitTls)
    {
        using var server = Started(new FakeSmtpServer { OffersTls = offersTls, ImplicitTls = implicitTls });

        var error = await Assert.ThrowsAsync<ConflictException>(() => Sender(server, security).SendAsync(Mail()));

        Assert.That(error!.Message, Does.Contain("conexión segura"));
        Assert.That(server.Messages, Is.Empty);
    }

    [Test]
    public async Task ShouldFailWhenTlsIsRequiredAndMissing()
    {
        using var server = Started(new FakeSmtpServer());

        await Assert.ThrowsAsync<ConflictException>(
            () => Sender(server, TransportSecurity.RequireTls).SendAsync(Mail()));

        Assert.That(server.Messages, Is.Empty);
    }

    [TestCase("destino@ejemplo.test\r\nBcc: otro@ejemplo.test")]
    [TestCase("destino@ejemplo.test, otro@ejemplo.test")]
    [TestCase("Nombre <destino@ejemplo.test>")]
    [TestCase("sin-arroba")]
    [TestCase("@ejemplo.test")]
    [TestCase("")]
    public async Task ShouldRejectInvalidRecipient(string recipient)
    {
        using var server = Started(new FakeSmtpServer());

        await Assert.ThrowsAsync<ValidationException>(
            () => Sender(server).SendAsync(new OutgoingMail([recipient], "Asunto", "Cuerpo")));

        Assert.That(server.Commands, Is.Empty);
    }

    [Test]
    public async Task ShouldRejectHeaderInjectionInSubject()
    {
        using var server = Started(new FakeSmtpServer());

        await Assert.ThrowsAsync<ValidationException>(() => Sender(server)
            .SendAsync(new OutgoingMail([Recipient], "Asunto\r\nBcc: otro@ejemplo.test", "Cuerpo")));

        Assert.That(server.Commands, Is.Empty);
    }

    [Test]
    public async Task ShouldRejectMissingRecipientAndAttachment()
    {
        using var server = Started(new FakeSmtpServer());

        var error = await Assert.ThrowsAsync<ValidationException>(() => Sender(server)
            .SendAsync(new OutgoingMail([], "Asunto", "Cuerpo", [@"Z:\no-existe.pdf"])));

        Assert.That(error!.Errors, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldNotExposeRecipientWhenServerRejectsIt()
    {
        using var server = Started(new FakeSmtpServer { RejectsRecipients = true });

        var error = await Assert.ThrowsAsync<ConflictException>(() => Sender(server).SendAsync(Mail()));

        Assert.That(error!.ToString(), Does.Not.Contain(Recipient));
        Assert.That(_logger.Entries, Is.Not.Empty.And.None.Contains(Recipient));
    }

    private static OutgoingMail Mail() => new([Recipient], "Asunto", "Cuerpo");

    private static FakeSmtpServer Started(FakeSmtpServer server)
    {
        server.Start();
        return server;
    }

    private MailKitMailSender Sender(FakeSmtpServer server, TransportSecurity security = TransportSecurity.Auto)
    {
        var options = new IntegrationOptions
        {
            TimeoutSeconds = 10,
            Mail = new MailOptions
            {
                Host = "127.0.0.1",
                Port = server.Port,
                Security = security,
                FromAddress = "laboratorio@ejemplo.test",
            },
        };

        return new MailKitMailSender(Options.Create(options), _credentials, _logger);
    }
}
