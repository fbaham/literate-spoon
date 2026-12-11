using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Formatos de las dos hojas de trabajo. Requiere acceso al módulo.</summary>
public interface IFormatoPlanillaService
{
    Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<FormatoPlanilla> GetAsync(HojaImpresa sheet, CancellationToken cancellationToken = default);

    /// <summary>Graba solo lo que cambió.</summary>
    Task SaveAsync(HojaImpresa sheet, FormatoPlanilla format, CancellationToken cancellationToken = default);
}
