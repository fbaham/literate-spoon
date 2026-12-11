using AliquaLab.Application.Features.Authentication.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Inicio y cierre de sesión, con su registro en <c>ingresosL</c>.</summary>
public interface IAuthenticationService
{
    /// <summary>Valida las credenciales, registra el ingreso y deja la sesión como actual.</summary>
    /// <exception cref="Exceptions.ValidationException">Faltan datos o exceden el largo permitido.</exception>
    /// <exception cref="Exceptions.ForbiddenAccessException">
    /// El usuario no existe, la clave no coincide o la cuenta no puede ingresar. El mensaje es siempre el mismo.
    /// </exception>
    /// <exception cref="Exceptions.ConflictException">Ya hay una sesión iniciada.</exception>
    Task<SessionInfo> SignInAsync(SignInRequest request, CancellationToken cancellationToken = default);

    /// <summary>Marca la sesión actual como cerrada (<c>Class4.CerrarSesion</c>). Sin sesión no hace nada.</summary>
    Task SignOutAsync(CancellationToken cancellationToken = default);

    /// <summary>Indica si se pidió cerrar la sesión actual desde la auditoría (<c>Class4.CierrePara</c>).</summary>
    Task<bool> IsClosureRequestedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Tiempo transcurrido desde el último ingreso del usuario en la estación (<c>Class4.IngresoDe</c>), con
    /// precisión de minutos. Cero si no hay ingresos.
    /// </summary>
    Task<TimeSpan> GetTimeSinceLastSignInAsync(string station, string userName, CancellationToken cancellationToken = default);
}
