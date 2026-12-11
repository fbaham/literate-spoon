using System.Security.Cryptography;
using System.Text;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Security;

/// <summary>
/// Formato de clave del legacy: <c>usuariosL.acceso</c> guarda la clave tal como se escribió y el ingreso la compara
/// sin distinguir mayúsculas. <c>Class4.Codif</c> no interviene (el legacy solo la usa en archivos de configuración).
/// Se mantiene así para convivir con Neolab sin cambiar el esquema.
/// </summary>
public sealed class LegacyPasswordHasher : IPasswordHasher
{
    public bool Verify(string password, string storedValue)
    {
        // Se comparan resúmenes de largo fijo para que el tiempo no dependa del contenido ni del largo de la clave.
        var matches = CryptographicOperations.FixedTimeEquals(Digest(password), Digest(storedValue));

        return matches && !string.IsNullOrEmpty(password);
    }

    /// <summary>El formato legacy es la clave tal como se escribió (Neolab la lee de la misma columna).</summary>
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        return password;
    }

    private static byte[] Digest(string value)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(value.ToLowerInvariant()));
    }
}
