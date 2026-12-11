using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formato del listado resumen. Requiere acceso al módulo.</summary>
public interface IFormatoListadoService
{
    Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<FormatoListado> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Graba solo lo que cambió.</summary>
    Task SaveAsync(FormatoListado format, CancellationToken cancellationToken = default);
}
