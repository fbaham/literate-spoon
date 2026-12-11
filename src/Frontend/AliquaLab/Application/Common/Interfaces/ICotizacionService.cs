using AliquaLab.Application.Features.Cotizaciones.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Cotizaciones (presupuestos) de atenciones. Todo exige el módulo; grabar y anular, además, su permiso. Los mensajes
/// de error no incluyen datos de pacientes.
/// </summary>
/// <remarks>
/// Lanza <see cref="Exceptions.ForbiddenAccessException"/>, <see cref="Exceptions.ValidationException"/>,
/// <see cref="Exceptions.NotFoundException"/> o <see cref="Exceptions.ConflictException"/>.
/// </remarks>
public interface ICotizacionService
{
    Task<CotizacionOpcionesDto> GetOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Valoriza sin grabar.</summary>
    Task<CotizacionCalculoDto> CalculateAsync(
        CotizacionCalculoRequest request, CancellationToken cancellationToken = default);

    /// <summary>Valoriza y graba; devuelve el número del presupuesto.</summary>
    Task<long> CreateAsync(CotizacionInput input, CancellationToken cancellationToken = default);

    Task<CotizacionDto> GetAsync(long number, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CotizacionListItemDto>> ListAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    Task AnnulAsync(long number, CancellationToken cancellationToken = default);

    /// <summary>Genera el PDF de un presupuesto vigente y devuelve su ruta.</summary>
    Task<string> CreatePdfAsync(long number, CancellationToken cancellationToken = default);
}
