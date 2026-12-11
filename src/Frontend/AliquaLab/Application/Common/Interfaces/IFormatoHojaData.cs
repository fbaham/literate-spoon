using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Hojas de trabajo y listado resumen: <c>elementosinfL</c> (secciones H y L) y las columnas <c>hoja1</c>,
/// <c>hoja2</c> y <c>listado1</c> de <c>parametrosgloL</c>.
/// </summary>
public interface IFormatoHojaData
{
    /// <summary>Elementos de <c>elementosdefL</c> con <c>listado</c> 10 (orden) y 11 (examen).</summary>
    Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ElementoHoja>> GetElementsAsync(HojaImpresa sheet, CancellationToken cancellationToken = default);

    /// <summary>Texto de las opciones de la hoja; <c>null</c> si no hay parámetros generales.</summary>
    Task<string?> GetSettingsAsync(HojaImpresa sheet, CancellationToken cancellationToken = default);

    /// <summary>Graba esos elementos y, si no son <c>null</c>, las opciones, en una sola transacción.</summary>
    /// <exception cref="Exceptions.NotFoundException">Algún elemento ya no existe o no hay parámetros.</exception>
    Task SaveAsync(
        HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, string? settings,
        CancellationToken cancellationToken = default);
}
