namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Envío de informes a los servicios web <c>EnvioInformes</c>. El destino es el nombre configurado en
/// <c>Integrations:Reports</c>.
/// </summary>
public interface IReportDeliveryClient
{
    /// <summary>
    /// <c>InformeDesdeLab</c>. Devuelve el código del servidor (<see cref="Delivered"/> = recibido). No se reintenta.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">El destino no está configurado.</exception>
    /// <exception cref="Exceptions.ValidationException">Los datos no se pueden enviar.</exception>
    /// <exception cref="Exceptions.ConflictException">
    /// El servicio no respondió o respondió un error; no se sabe si recibió el informe.
    /// </exception>
    Task<int> SendReportAsync(
        string destination, string subdomain, string fileName, ReadOnlyMemory<byte> content,
        CancellationToken cancellationToken = default);

    const int Delivered = 1;
}
