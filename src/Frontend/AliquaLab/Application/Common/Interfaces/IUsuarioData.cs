namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Fila de <c>usuariosL</c> sin las claves.</summary>
public sealed record UsuarioRecord
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Perfil { get; init; } = string.Empty;

    public int NivelAdministrador { get; init; }

    public bool Habilitado { get; init; }

    public string Funcion { get; init; } = string.Empty;

    public string Correo { get; init; } = string.Empty;

    public string Registro1 { get; init; } = string.Empty;

    public string Registro2 { get; init; } = string.Empty;

    public string Registro3 { get; init; } = string.Empty;

    public string Formato { get; init; } = string.Empty;

    public int Ingresos { get; init; }

    public int Predeterminado { get; init; }

    /// <summary><c>ubicacion</c>: <c>#id</c> apunta a la firma guardada en <c>imagenesL</c>.</summary>
    public string Ubicacion { get; init; } = string.Empty;

    /// <summary>Largo de la clave de ingreso guardada (la clave no sale de la base).</summary>
    public int LargoClave { get; init; }

    public bool TieneClaveCorreo { get; init; }
}

/// <summary>
/// Lo que se graba de un usuario. <see cref="UsuarioRecord.Ubicacion"/>, <see cref="UsuarioRecord.LargoClave"/> y
/// <see cref="UsuarioRecord.TieneClaveCorreo"/> se ignoran. Clase y no record para que las claves no aparezcan al
/// convertirla en texto.
/// </summary>
public sealed class UsuarioWrite
{
    public required UsuarioRecord User { get; init; }

    /// <summary>Valor a guardar en <c>acceso</c>; <c>null</c> no lo cambia.</summary>
    public string? StoredPassword { get; init; }

    /// <summary>Valor a guardar en <c>clave</c> (correo); <c>null</c> no lo cambia.</summary>
    public string? MailPassword { get; init; }

    /// <summary>Firma nueva; <c>null</c> no la cambia.</summary>
    public byte[]? Signature { get; init; }

    public bool RemoveSignature { get; init; }
}

/// <summary>Datos de usuarios.</summary>
public interface IUsuarioData
{
    /// <summary>Usuarios que no son de soporte, ordenados por nombre.</summary>
    Task<IReadOnlyList<UsuarioRecord>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Usuario con ese código, incluidos los de soporte; <c>null</c> si no existe.</summary>
    Task<UsuarioRecord?> FindAsync(string codigo, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El código o el nombre ya están asignados.</exception>
    Task CreateAsync(UsuarioWrite user, CancellationToken cancellationToken = default);

    /// <summary>Modifica el usuario; nunca toca uno de soporte.</summary>
    /// <exception cref="Exceptions.ConflictException">El nombre es de otro usuario o el código está repetido.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task UpdateAsync(UsuarioWrite user, CancellationToken cancellationToken = default);

    /// <summary>Elimina el usuario; nunca uno de soporte. La imagen de firma se conserva, como en el legacy.</summary>
    Task DeleteAsync(string codigo, CancellationToken cancellationToken = default);

    Task<byte[]?> FindSignatureAsync(long imageId, CancellationToken cancellationToken = default);

    /// <summary>El laboratorio usa valorización de prestaciones (<c>parametrosgloL.valor = 1</c>).</summary>
    Task<bool> UsesPricingAsync(CancellationToken cancellationToken = default);

    /// <summary>Código y nombre de las procedencias (<c>elementos1L</c>), por nombre.</summary>
    Task<IReadOnlyList<(string Codigo, string Nombre)>> GetProcedenciasAsync(
        CancellationToken cancellationToken = default);
}
