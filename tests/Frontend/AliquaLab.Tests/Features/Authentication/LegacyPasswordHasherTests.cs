using AliquaLab.Infrastructure.Security;

namespace AliquaLab.Tests.Features.Authentication;

[TestFixture]
public class LegacyPasswordHasherTests
{
    private readonly LegacyPasswordHasher _hasher = new();

    [TestCase("abc123", "abc123")]
    [TestCase("ABC123", "abc123")]
    [TestCase("clave ñ", "CLAVE Ñ")]
    public void ShouldAcceptTheStoredPasswordIgnoringCase(string password, string stored)
    {
        Assert.That(_hasher.Verify(password, stored), Is.True);
    }

    [TestCase("abc124", "abc123")]
    [TestCase("abc12", "abc123")]
    [TestCase("abc1234", "abc123")]
    [TestCase("abc123 ", "abc123")]
    [TestCase("", "abc123")]
    [TestCase("abc123", "")]
    [TestCase("", "")]
    public void ShouldRejectAnyOtherValue(string password, string stored)
    {
        Assert.That(_hasher.Verify(password, stored), Is.False);
    }

    [Test]
    public void ShouldStoreThePasswordAsTypedSoNeolabCanReadIt()
    {
        Assert.That(_hasher.Hash("Clave ñ1"), Is.EqualTo("Clave ñ1"));
    }
}
