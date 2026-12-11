using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Definiciones de costos (<c>Menu64</c>): elementos 21 a 23.</summary>
public interface ICostosService : IElementosService
{
    Task<IReadOnlyList<ElementoCostoDto>> GetElementsAsync(CancellationToken cancellationToken = default);

    Task RenameAsync(GrupoElemento group, string name, CancellationToken cancellationToken = default);
}
