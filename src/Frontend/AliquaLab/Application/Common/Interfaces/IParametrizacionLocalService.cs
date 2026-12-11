using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Configuración de las estaciones (reemplaza <c>Menu52_ParametrizacionLocal</c>). Solo administradores.</summary>
public interface IParametrizacionLocalService
{
    Task<OpcionesLocales> GetOptionsAsync(CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">La estación no existe.</exception>
    Task<EstacionLocal> GetStationAsync(string station, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">El número de estación ya está definido.</exception>
    Task CreateStationAsync(NuevaEstacion station, CancellationToken cancellationToken = default);

    Task SaveRegistrationAsync(
        string station, RegistroEstacion registration, CancellationToken cancellationToken = default);

    Task SaveLabelPortAsync(string station, PuertoEtiquetas labels, CancellationToken cancellationToken = default);

    Task SaveReceiptPortAsync(string station, PuertoRecibos receipts, CancellationToken cancellationToken = default);

    Task SaveBehaviorAsync(
        string station, ComportamientoEstacion behavior, CancellationToken cancellationToken = default);

    Task SaveStartupModuleAsync(string station, int module, CancellationToken cancellationToken = default);

    /// <summary>Impresoras instaladas en este equipo con lo que la estación les asignó.</summary>
    Task<IReadOnlyList<ImpresoraEstacion>> GetPrintersAsync(
        string station, CancellationToken cancellationToken = default);

    /// <summary>Guarda solo las impresoras cuya función o puerto cambió.</summary>
    Task SavePrintersAsync(
        string station, IReadOnlyList<AsignacionImpresora> printers, CancellationToken cancellationToken = default);

    /// <param name="printer">Impresora instalada.</param>
    /// <param name="outputFile">Si se indica, la página se guarda en ese archivo en vez de imprimirse.</param>
    Task PrintTestPageAsync(string printer, string? outputFile, CancellationToken cancellationToken = default);

    /// <summary>Imprime una etiqueta de prueba con la configuración guardada de la estación.</summary>
    /// <param name="number">Número que va en el código de barras y como folio.</param>
    Task PrintTestLabelAsync(
        string station, string number, bool barcodeOnly, CancellationToken cancellationToken = default);
}
