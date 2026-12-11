namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Intercambio de datos con los servicios web <c>IntercambiosLocales</c>. El destino es el nombre configurado en
/// <c>Integrations:Exchanges</c>.
/// </summary>
/// <remarks>
/// Todas las operaciones lanzan <see cref="Exceptions.NotFoundException"/> si el destino no está configurado,
/// <see cref="Exceptions.ValidationException"/> si los datos no se pueden enviar y
/// <see cref="Exceptions.ConflictException"/> si el servicio no responde o responde un error. Tras un
/// <see cref="Exceptions.ConflictException"/> en un envío no se sabe si el servidor lo recibió.
/// </remarks>
public interface ILabExchangeClient
{
    /// <summary><c>EnviarDatosLab</c>. Devuelve el código del servidor (0 = no recibido). No se reintenta.</summary>
    Task<int> SendDataAsync(string destination, string contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// <c>TraerDatosLab</c>. Devuelve el siguiente mensaje pendiente, o vacío si no quedan. Cada llamada avanza la cola
    /// del servidor, por lo que no se reintenta.
    /// </summary>
    Task<string> FetchDataAsync(string destination, string contents, CancellationToken cancellationToken = default);

    /// <summary><c>EnviarDesdeLab</c>. Devuelve el código del servidor. No se reintenta.</summary>
    /// <param name="subdomain">Solo lo usan los destinos con <c>SendsSubdomain</c>; el resto lo ignora.</param>
    Task<int> SendFileAsync(
        string destination, string subdomain, string fileName, IReadOnlyList<string> lines,
        CancellationToken cancellationToken = default);

    /// <summary><c>TraerDesdeLab</c>. Devuelve las líneas del archivo (vacío si no hay). Es lectura: se reintenta.</summary>
    /// <param name="subdomain">Solo lo usan los destinos con <c>SendsSubdomain</c>; el resto lo ignora.</param>
    Task<IReadOnlyList<string>> FetchFileAsync(
        string destination, string subdomain, string fileName, CancellationToken cancellationToken = default);
}
