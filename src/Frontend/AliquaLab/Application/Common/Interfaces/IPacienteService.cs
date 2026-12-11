using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Pacientes.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Pacientes del laboratorio. Todas las operaciones requieren sesión. Los mensajes de error no incluyen datos de
/// pacientes.
/// </summary>
/// <remarks>
/// Los datos inválidos dan <see cref="Exceptions.ValidationException"/> y la falta de permiso
/// <see cref="Exceptions.ForbiddenAccessException"/>.
/// </remarks>
public interface IPacienteService
{
    Task<PacienteFormSettings> GetFormSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Página de pacientes que cumplen los criterios, ordenada por nombre.</summary>
    Task<PaginatedList<PacienteListItemDto>> SearchAsync(
        PacienteSearchRequest request, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe el paciente.</exception>
    Task<PacienteDto> GetAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Paciente que ya tiene ese documento, o <c>null</c>. Si hay varios, el de mayor número.</summary>
    Task<PacienteDto?> FindByDocumentAsync(string? documento, CancellationToken cancellationToken = default);

    /// <summary>Crea el paciente y devuelve su identificador.</summary>
    /// <exception cref="Exceptions.ConflictException">Ya hay un paciente con ese documento.</exception>
    Task<string> CreateAsync(PacienteInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Modifica el paciente. El RUT se valida solo si cambia, para poder corregir otros datos de registros antiguos.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">No existe el paciente.</exception>
    /// <exception cref="Exceptions.ConflictException">
    /// Otro paciente ya tiene ese documento, o el identificador está repetido en la base.
    /// </exception>
    Task UpdateAsync(string id, PacienteInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Incorpora los pacientes de una planilla con las columnas de Neolab, por posición: cédula, dígito
    /// verificador, nombres, apellido paterno, apellido materno, sexo y fecha de nacimiento. Los documentos que ya
    /// existen se omiten. Se graba por lotes: si falla, los lotes anteriores quedan incorporados y repetir la
    /// importación no los duplica (salvo las filas sin documento).
    /// </summary>
    Task<PacienteImportResult> ImportAsync(
        SpreadsheetTable table, FormatoNombre formato, CancellationToken cancellationToken = default);

    /// <summary>Órdenes del paciente, de la más reciente a la más antigua.</summary>
    Task<PaginatedList<HistorialOrdenDto>> GetHistoryAsync(
        string id, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}
