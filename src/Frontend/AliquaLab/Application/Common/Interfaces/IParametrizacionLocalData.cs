using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Configuración por estación: <c>parametroslocL</c> (solo estaciones en red) e <c>impresorasL</c>. Cada
/// actualización toca solo las columnas de su grupo y devuelve <c>false</c> si la estación no existe.
/// </summary>
public interface IParametrizacionLocalData
{
    Task<IReadOnlyList<LookupItem>> GetLocalStationsAsync(CancellationToken cancellationToken = default);

    Task<EstacionLocal?> FindLocalStationAsync(string station, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupItem>> GetOriginsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<int>> GetLabelFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si el número de estación ya existe.</summary>
    Task<bool> CreateStationAsync(NuevaEstacion station, CancellationToken cancellationToken = default);

    Task<bool> UpdateRegistrationAsync(
        string station, RegistroEstacion registration, CancellationToken cancellationToken = default);

    Task<bool> UpdateLabelPortAsync(
        string station, PuertoEtiquetas labels, CancellationToken cancellationToken = default);

    Task<bool> UpdateReceiptPortAsync(
        string station, PuertoRecibos receipts, CancellationToken cancellationToken = default);

    Task<bool> UpdateBehaviorAsync(
        string station, ComportamientoEstacion behavior, CancellationToken cancellationToken = default);

    Task<bool> UpdateStartupModuleAsync(string station, int module, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AsignacionImpresora>> GetPrinterAssignmentsAsync(
        string station, CancellationToken cancellationToken = default);

    /// <summary>Actualiza o crea las asignaciones indicadas; las demás no se tocan. Atómico.</summary>
    Task SavePrinterAssignmentsAsync(
        string station, IReadOnlyList<AsignacionImpresora> assignments, CancellationToken cancellationToken = default);
}
