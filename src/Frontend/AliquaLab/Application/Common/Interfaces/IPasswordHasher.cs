namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Claves de usuario: cómo se guardan en la base y cómo se verifican.</summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Indica si <paramref name="password"/> corresponde a <paramref name="storedValue"/>. Una clave o un valor
    /// guardado vacíos nunca coinciden.
    /// </summary>
    bool Verify(string password, string storedValue);

    /// <summary>Valor que se guarda en la base para <paramref name="password"/>.</summary>
    string Hash(string password);
}
