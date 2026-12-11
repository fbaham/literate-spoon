using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Configuración de los equipos autoanalizadores (<c>Menu81_ConexionEquipos</c>).</summary>
public interface IEquipoConfigService
{
    /// <summary>Soporte: puede crear instancias y administrar la lista de analizadores.</summary>
    bool CanManageEquipment { get; }

    Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default);

    /// <summary>Definición completa, con la conexión interpretada y las líneas de parámetros.</summary>
    /// <exception cref="Exceptions.NotFoundException">La instancia no existe.</exception>
    Task<InstanciaEquipo> GetInstanceAsync(int instance, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba la definición y reemplaza sus líneas, todo junto. <paramref name="original"/> es el número que tenía la
    /// instancia que se edita; <c>null</c> crea una nueva (solo soporte).
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">El número de instancia ya está asignado.</exception>
    Task SaveInstanceAsync(InstanciaEquipo value, int? original, CancellationToken cancellationToken = default);

    Task DeleteInstanceAsync(int instance, CancellationToken cancellationToken = default);

    /// <summary>Exámenes marcados como comunicables.</summary>
    Task<IReadOnlyList<ExamenComunicable>> GetExamsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Analizador>> GetAnalyzersAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea (<paramref name="originalName"/> nulo) o modifica un analizador. Solo soporte.</summary>
    Task SaveAnalyzerAsync(Analizador value, string? originalName, CancellationToken cancellationToken = default);

    /// <summary>Solo soporte; no elimina un analizador con instancias definidas.</summary>
    Task DeleteAnalyzerAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Equivalencia>> GetEquivalencesAsync(CancellationToken cancellationToken = default);

    /// <summary>Con línea 0 agrega la siguiente del código. Devuelve la línea grabada.</summary>
    Task<int> SaveEquivalenceAsync(Equivalencia value, CancellationToken cancellationToken = default);

    Task DeleteEquivalenceAsync(string code, int line, CancellationToken cancellationToken = default);

    /// <summary>Puertos serie de este equipo.</summary>
    IReadOnlyList<string> GetSerialPorts();
}
