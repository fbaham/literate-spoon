using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Authentication.Dtos;

/// <summary>Sesión iniciada.</summary>
/// <param name="User">Usuario que ingresó.</param>
/// <param name="Station">Estación del ingreso.</param>
/// <param name="Number">Número correlativo de sesión de la estación (<c>ingresosL.sesion</c>).</param>
/// <param name="StartedAt">Hora del ingreso en el calendario clínico.</param>
public sealed record SessionInfo(Usuario User, string Station, long Number, DateTimeOffset StartedAt);
