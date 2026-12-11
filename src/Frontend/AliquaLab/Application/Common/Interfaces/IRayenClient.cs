using AliquaLab.Application.Common.Models;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Servicio <c>Laboratorio</c> de Rayen / Salud en Red. El ambiente (producción o pruebas) es el configurado en
/// <c>Integrations:Rayen:Environment</c>.
/// </summary>
/// <remarks>
/// Todas las operaciones lanzan <see cref="Exceptions.NotFoundException"/> si el ambiente no está configurado,
/// <see cref="Exceptions.ValidationException"/> si los datos no se pueden enviar y
/// <see cref="Exceptions.ConflictException"/> si el servicio no responde o responde un error. Un rechazo de negocio no
/// lanza: viene en <c>RespuestaBase.Estatus</c> distinto de 0. Las consultas se reintentan; las notificaciones no, y
/// tras un <see cref="Exceptions.ConflictException"/> no se sabe si el servidor las recibió. La plataforma de
/// integraciones no publica aceptación, rechazo ni preinforme.
/// </remarks>
public interface IRayenClient
{
    /// <summary><c>ObtenerOrdenExamenPorNumero</c>.</summary>
    Task<RespuestaObtenerOrdenPorNumero> GetOrderByNumberAsync(
        ParametroObtenerOrdenPorNumero parameter, CancellationToken cancellationToken = default);

    /// <summary><c>ObtenerOrdenExamenPorPaciente</c>.</summary>
    Task<RespuestaObtenerOrdenPorPaciente> GetOrdersByPatientAsync(
        ParametroObtenerOrdenPorPaciente parameter, CancellationToken cancellationToken = default);

    /// <summary><c>ObtenerOrdenesXFecha</c>.</summary>
    Task<RespuestaObtenerOrdenesXFecha> GetOrderNumbersByDateAsync(
        ParametroObtenerOrdenesXFecha parameter, CancellationToken cancellationToken = default);

    /// <summary><c>NotificarAceptacionOrden</c>.</summary>
    Task<RespuestaNotificarAceptacionOrden> NotifyOrderAcceptedAsync(
        ParametroNotificarAceptacionOrden parameter, CancellationToken cancellationToken = default);

    /// <summary><c>NotificarRechazoOrden</c>.</summary>
    Task<RespuestaNotificarRechazoOrden> NotifyOrderRejectedAsync(
        ParametroNotificarRechazoOrden parameter, CancellationToken cancellationToken = default);

    /// <summary><c>NotificarPreInforme</c>.</summary>
    Task<RespuestaNotificarPreInforme> NotifyPreliminaryReportAsync(
        ParametroNotificarPreInforme parameter, CancellationToken cancellationToken = default);

    /// <summary><c>NotificarResultados</c>.</summary>
    Task<RespuestaNotificarResultados> NotifyResultsAsync(
        ParametroNotificarResultados parameter, CancellationToken cancellationToken = default);
}
