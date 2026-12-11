using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Prestaciones.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Lectura de la definición de exámenes y prestaciones. La usan Prestaciones, Citaciones, Cotizaciones, Atención y
/// la toma y recepción de muestras: basta con poder abrir uno de esos módulos.
/// </summary>
public interface IPrestacionService
{
    /// <exception cref="Exceptions.NotFoundException">No existe un examen con ese código.</exception>
    Task<ExamenDto> GetAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>Exámenes ordenados por nombre, de a páginas.</summary>
    Task<PaginatedList<ExamenListItemDto>> ListAsync(
        ExamenListRequest request, CancellationToken cancellationToken = default);
}
