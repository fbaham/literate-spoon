namespace AliquaLab.Application.Features.Authentication.Dtos;

/// <summary>Datos de ingreso. Es una clase (no record) para que la clave no salga en un ToString.</summary>
public sealed class SignInRequest
{
    /// <summary>Nombre del usuario (<c>usuariosL.nombre</c>).</summary>
    public required string UserName { get; init; }

    public required string Password { get; init; }

    /// <summary>Código de la estación desde la que se ingresa.</summary>
    public required string Station { get; init; }
}
