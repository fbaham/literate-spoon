using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Registro de comunicación y carga de resultados sobre <c>labocenter</c>.</summary>
public interface IEquipoCommunicationData
{
    /// <summary>Graba la trama en las filas que ocupe. Repetirlo con la misma trama no duplica nada.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe la tabla del mes.</exception>
    Task AppendLogAsync(TramaPendiente frame, CancellationToken cancellationToken = default);

    /// <summary>Filas del día, en orden de llegada. Vacío si no existe la tabla del mes.</summary>
    Task<IReadOnlyList<EntradaRegistro>> GetLogAsync(
        int instance, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Líneas de la instancia, de cualquier estación, ordenadas por línea.</summary>
    Task<IReadOnlyList<MapeoEquipo>> GetMappingsAsync(int instance, CancellationToken cancellationToken = default);

    /// <summary>Correlativo que va en las muestras (<c>parametrosgloL.orden</c>).</summary>
    Task<string> GetOrderNumberingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Hasta dos órdenes con ese número según el correlativo y la fecha; dos significa ambigüedad. Un correlativo
    /// desconocido no encuentra nada.
    /// </summary>
    Task<IReadOnlyList<OrdenEncontrada>> FindOrdersAsync(
        string numbering, long number, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Peticiones no eliminadas de la orden.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe la tabla del período.</exception>
    Task<IReadOnlyList<PeticionEquipo>> GetRequestsAsync(
        string table, long order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba el resultado, deja la petición en "Recibido" y registra la auditoría, todo en una transacción.
    /// Devuelve <c>false</c> si la petición se cerró o el resultado cambió desde que se leyó.
    /// </summary>
    Task<bool> ApplyResultAsync(
        CambioResultado change, AuditoriaCarga audit, CancellationToken cancellationToken = default);
}
