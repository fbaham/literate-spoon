using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary><c>instanciasdefL</c>, <c>instanciasdetL</c>, <c>analizadoresL</c> y <c>equivalenciasL</c>.</summary>
public interface IEquipoConfigData
{
    Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default);

    Task<InstanciaEquipo?> FindInstanceAsync(int instance, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserta o actualiza la definición y reemplaza sus líneas en una transacción. Las columnas que este módulo no
    /// edita se conservan.
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">El número de instancia ya está asignado.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe la instancia original o el analizador.</exception>
    Task SaveInstanceAsync(InstanciaEquipo value, int? original, CancellationToken cancellationToken = default);

    Task<bool> DeleteInstanceAsync(int instance, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExamenComunicable>> GetExamsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Analizador>> GetAnalyzersAsync(CancellationToken cancellationToken = default);

    /// <summary>Al cambiar el nombre, actualiza también las instancias que lo usan.</summary>
    /// <exception cref="Exceptions.ConflictException">Ya hay un analizador con ese nombre.</exception>
    /// <exception cref="Exceptions.NotFoundException">El analizador original ya no existe.</exception>
    Task SaveAnalyzerAsync(Analizador value, string? originalName, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">Tiene instancias definidas.</exception>
    Task<bool> DeleteAnalyzerAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Equivalencia>> GetEquivalencesAsync(CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">La línea a modificar ya no existe.</exception>
    Task<int> SaveEquivalenceAsync(Equivalencia value, CancellationToken cancellationToken = default);

    Task<bool> DeleteEquivalenceAsync(string code, int line, CancellationToken cancellationToken = default);
}
