using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Intercambios.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Transferencia de órdenes por archivo de texto (<c>Menu31_Transferencias</c>).</summary>
public interface ITransferenciaService
{
    Task<IReadOnlyList<LookupItem>> GetCentersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTransferible>> ListAsync(
        TransferenciaFiltro filter, CancellationToken cancellationToken = default);

    /// <summary>Escribe <c>ordenes.txt</c> en la carpeta y devuelve cuántas órdenes incluyó.</summary>
    Task<int> ExportAsync(
        IReadOnlyList<OrdenTransferible> orders, string folder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Incorpora las órdenes de <c>ordenes.txt</c>. Repetirlo no duplica ni modifica órdenes que ya existen.
    /// </summary>
    Task<ResultadoTransferencia> ImportAsync(string folder, CancellationToken cancellationToken = default);
}
