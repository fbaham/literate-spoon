using AliquaLab.Application.Features.TomaMuestras.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Toma de muestras. Requiere acceso al módulo.</summary>
public interface ITomaMuestrasService
{
    /// <summary>Orden a la que pertenece el código de barras leído. No graba nada.</summary>
    /// <param name="barcode">Texto de la etiqueta.</param>
    /// <param name="attentionDate">Fecha de atención, para las numeraciones que se repiten.</param>
    /// <param name="cancellationToken">Cancelación.</param>
    /// <exception cref="Exceptions.ValidationException">El código no tiene el formato de una etiqueta.</exception>
    /// <exception cref="Exceptions.NotFoundException">Ninguna orden tiene ese número.</exception>
    /// <exception cref="Exceptions.ConflictException">El código sirve a más de una orden.</exception>
    Task<TomaOrdenDto> FindByBarcodeAsync(
        string barcode, DateOnly attentionDate, CancellationToken cancellationToken = default);

    /// <summary>Registra la fecha y hora de la toma de muestra de una orden.</summary>
    Task RegisterAsync(RegistroTomaInput input, CancellationToken cancellationToken = default);
}
