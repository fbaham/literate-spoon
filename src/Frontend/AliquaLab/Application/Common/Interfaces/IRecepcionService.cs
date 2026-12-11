using AliquaLab.Application.Features.Recepcion.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Recepción de muestras. Requiere acceso al módulo.</summary>
public interface IRecepcionService
{
    Task<OpcionesRecepcion> GetOptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Tubos de las órdenes del día. No graba nada.</summary>
    Task<ListadoRecepcion> ListAsync(RecepcionFiltro filter, CancellationToken cancellationToken = default);

    /// <summary>Registra la condición con que llegó cada tubo. Se puede repetir sin duplicar registros.</summary>
    /// <exception cref="Exceptions.ValidationException">Faltan datos o un código no es de la orden.</exception>
    Task<ResultadoRecepcion> ReceiveAsync(RecepcionInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sube por FTP el archivo con las muestras rechazadas de la selección. Devuelve cuántas se enviaron; 0 si no hay
    /// ninguna (no se envía nada). Si la transferencia falla lanza la excepción.
    /// </summary>
    /// <exception cref="Exceptions.ForbiddenAccessException">Falta el atributo de envío a la web.</exception>
    /// <exception cref="Exceptions.ConflictException">La conexión web no está activa o el FTP falló.</exception>
    Task<int> SendRejectionsAsync(RecepcionFiltro filter, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CondicionDto>> GetConditionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica una condición. Solo administradores.</summary>
    Task SaveConditionAsync(CondicionDto condition, bool isNew, CancellationToken cancellationToken = default);

    /// <summary>Solo administradores.</summary>
    Task DeleteConditionAsync(string code, CancellationToken cancellationToken = default);
}
