using AliquaLab.Application.Features.Authentication.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Sesión iniciada en esta aplicación. Solo lectura: la abre y la cierra <see cref="IAuthenticationService"/>.</summary>
public interface ICurrentSession
{
    /// <summary>Sesión actual, o <c>null</c> si nadie ha ingresado.</summary>
    SessionInfo? Current { get; }
}
