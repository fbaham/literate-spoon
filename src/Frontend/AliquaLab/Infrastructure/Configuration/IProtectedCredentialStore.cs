namespace AliquaLab.Infrastructure.Configuration;

/// <summary>Usuario y clave de una integración externa.</summary>
public sealed record ProtectedCredential(string UserName, string Password)
{
    public override string ToString() => nameof(ProtectedCredential);
}

/// <summary>Almacén local protegido de claves de integraciones, por nombre (<c>Ftp:&lt;servidor&gt;</c>, <c>Mail</c>).</summary>
public interface IProtectedCredentialStore
{
    /// <summary>Devuelve la clave guardada, o null si no existe o no se puede leer.</summary>
    ProtectedCredential? ReadCredential(string name);

    void SaveCredential(string name, ProtectedCredential credential);

    void DeleteCredential(string name);
}
