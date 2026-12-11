using System.Text;
using AliquaLab.Infrastructure.Configuration;

namespace AliquaLab.Tests.Infrastructure;

[TestFixture]
public class ProtectedCredentialStoreTests
{
    [Test]
    public void ShouldStoreCredentialsEncrypted()
    {
        var directory = Directory.CreateTempSubdirectory("aliqualab-claves-").FullName;
        try
        {
            var path = Path.Combine(directory, "connection.dat");
            var store = new ProtectedSettingsStore(path);
            store.SaveCredential("Mail", new ProtectedCredential("usuario-sintetico", "clave-sintetica"));
            store.SaveCredential("Ftp:principal", new ProtectedCredential("otro", "otra"));

            var reopened = new ProtectedSettingsStore(path);
            var file = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(directory, "credentials.dat")));

            Assert.That(reopened.ReadCredential("mail")?.Password, Is.EqualTo("clave-sintetica"));
            Assert.That(file, Does.Not.Contain("clave-sintetica").And.Not.Contain("usuario-sintetico"));
            Assert.That(reopened.ReadCredential("Mail")!.ToString(), Does.Not.Contain("clave-sintetica"));

            reopened.DeleteCredential("Mail");

            Assert.That(reopened.ReadCredential("Mail"), Is.Null);
            Assert.That(reopened.ReadCredential("Ftp:principal"), Is.Not.Null);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
