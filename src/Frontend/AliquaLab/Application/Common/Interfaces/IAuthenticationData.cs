using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Usuario y valor de su clave guardada. Es una clase (no record) para que la clave no salga en un ToString.</summary>
public sealed class UserCredentials
{
    public required Usuario User { get; init; }

    public required string StoredPassword { get; init; }
}

/// <summary>Consultas y comandos de autenticación sobre <c>usuariosL</c> e <c>ingresosL</c>.</summary>
public interface IAuthenticationData
{
    /// <summary>Usuario con ese nombre, o <c>null</c> si no hay ninguno o hay más de uno.</summary>
    Task<UserCredentials?> FindUserByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<string?> FindUserCodeAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>Inserta el ingreso con el siguiente número de sesión de la estación y devuelve ese número.</summary>
    Task<long> RegisterSignInAsync(
        string timestamp, string station, string userCode, string version, CancellationToken cancellationToken = default);

    Task CloseSessionAsync(string station, long session, CancellationToken cancellationToken = default);

    Task<bool> IsClosureRequestedAsync(string station, long session, CancellationToken cancellationToken = default);

    /// <summary>Marca <c>fechahora</c> (<c>yyMMddHHmm</c>) del último ingreso, o <c>null</c>.</summary>
    Task<string?> FindLastSignInAsync(string station, string userCode, CancellationToken cancellationToken = default);
}
