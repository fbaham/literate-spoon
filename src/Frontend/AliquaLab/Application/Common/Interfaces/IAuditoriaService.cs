using AliquaLab.Application.Features.Auditoria.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Registro de sesiones y acciones (<c>Menu35_AuditoriaSesiones</c>). Es de solo lectura: ningún método modifica
/// <c>ingresosL</c> ni <c>logsLAAAAMM</c>. Exige acceso al módulo de auditoría.
/// </summary>
public interface IAuditoriaService
{
    /// <summary>Usuarios habilitados, estaciones en red y acciones conocidas para los filtros.</summary>
    Task<AuditoriaOpciones> GetOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Ingresos del día agrupados por estación (de la A a la Z) y ordenados por hora.</summary>
    Task<IReadOnlyList<IngresosEstacion>> GetSessionsAsync(DateOnly day, CancellationToken cancellationToken = default);

    /// <summary>
    /// Historial de acciones del rango. Acepta como máximo <see cref="Services.AuditoriaService.MaxDays"/> días y
    /// devuelve a lo más <see cref="Services.AuditoriaService.MaxRows"/> registros.
    /// </summary>
    Task<ResultadoAcciones> GetActionsAsync(FiltroAcciones filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Genera el PDF de los registros mostrados y devuelve su ruta. Con <paramref name="includeDetail"/> el detalle va
    /// completo, en líneas aparte; sin él se recorta a 32 caracteres.
    /// </summary>
    Task<string> CreateReportAsync(
        IReadOnlyList<RegistroAccion> records, bool includeDetail, CancellationToken cancellationToken = default);
}
