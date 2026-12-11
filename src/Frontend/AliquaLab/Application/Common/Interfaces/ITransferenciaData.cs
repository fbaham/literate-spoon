using AliquaLab.Application.Features.Intercambios.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Lectura y alta de órdenes completas para transferirlas entre bases.</summary>
public interface ITransferenciaData
{
    /// <summary>Órdenes que cumplen el filtro, ordenadas por número visible.</summary>
    /// <exception cref="Exceptions.ConflictException">La base usa índices anuales de órdenes.</exception>
    Task<IReadOnlyList<OrdenTransferible>> ListAsync(
        TransferenciaFiltro filter, CancellationToken cancellationToken = default);

    /// <summary>Datos completos de las órdenes, en el mismo orden. Las que ya no existen se omiten.</summary>
    Task<IReadOnlyList<OrdenTransferida>> ReadAsync(
        IReadOnlyList<OrdenTransferible> orders, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ya hay una orden con el mismo número visible en su período (y centro, si la numeración es por centro).
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">La orden no trae el número que usa esta base.</exception>
    Task<bool> ExistsAsync(OrdenTransferida order, CancellationToken cancellationToken = default);

    /// <summary>Paciente sin documento con ese nombre y fecha de nacimiento; <c>null</c> si no hay.</summary>
    Task<string?> FindUndocumentedPatientAsync(
        string name, string birthDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba índice, orden y peticiones en una sola transacción, con un número interno nuevo y respetando la marca de
    /// bloqueo del legacy. Devuelve <c>false</c>, sin tocar nada, si la orden ya existe.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">No existen las tablas del mes de la orden.</exception>
    Task<bool> InsertAsync(
        OrdenTransferida order, string patientId, string station, CancellationToken cancellationToken = default);
}
