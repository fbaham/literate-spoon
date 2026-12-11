using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Soap;

/// <summary>
/// SOAP 1.1 document/literal "wrapped", como los proxies ASMX del legacy. Nunca registra ni incluye en excepciones los
/// cuerpos, los parámetros ni el texto devuelto por el servidor: llevan datos de pacientes.
/// </summary>
public sealed class SoapTransport : IDisposable
{
    private const string EnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";
    private const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";
    private const string XsdNamespace = "http://www.w3.org/2001/XMLSchema";
    private const int MaxResponseBytes = 64 * 1024 * 1024;

    private readonly IntegrationOptions _options;
    private readonly ILogger<SoapTransport> _logger;

    // Sin redirecciones: los datos solo van a la dirección configurada.
    private readonly HttpClient _http = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    })
    {
        Timeout = Timeout.InfiniteTimeSpan,
        MaxResponseContentBufferSize = MaxResponseBytes,
    };

    public SoapTransport(IOptions<IntegrationOptions> options, ILogger<SoapTransport> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public void Dispose() => _http.Dispose();

    /// <summary>Destino configurado y validado.</summary>
    internal static SoapDestination Resolve(
        IReadOnlyDictionary<string, SoapDestinationOptions> destinations, string section, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!destinations.TryGetValue(name, out var options))
        {
            throw new NotFoundException($"No está configurado el destino \"{name}\" en {section}.");
        }

        if (!Uri.TryCreate(options.Url, UriKind.Absolute, out var url)
            || (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps)
            || url.UserInfo.Length > 0)
        {
            throw new ConflictException($"{section}:{name}:Url debe ser una dirección http o https sin usuario ni clave.");
        }

        if (!Uri.TryCreate(options.Namespace, UriKind.Absolute, out _) || !options.Namespace.EndsWith('/'))
        {
            throw new ConflictException($"{section}:{name}:Namespace debe ser una URI terminada en \"/\".");
        }

        return new SoapDestination(name, url, options.Namespace, options.SendsSubdomain);
    }

    /// <summary>Invoca la operación y devuelve el elemento <c>…Result</c>, o null si la respuesta no lo trae.</summary>
    /// <param name="retry">Solo para operaciones que se pueden repetir sin efectos.</param>
    internal async Task<XElement?> InvokeAsync(
        SoapDestination destination, string operation, IReadOnlyList<SoapParameter> parameters, bool retry,
        CancellationToken cancellationToken)
    {
        var envelope = BuildEnvelope(destination.Namespace, operation, parameters);
        var attempts = retry ? 1 + Math.Max(0, _options.MaxRetries) : 1;

        for (var attempt = 1; ; attempt++)
        {
            Exception? cause = null;
            HttpStatusCode? status = null;

            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

                using var request = CreateRequest(destination, operation, envelope);
                using var response = await _http.SendAsync(request, timeout.Token).ConfigureAwait(false);
                status = response.StatusCode;

                if (!IsTransient(response.StatusCode))
                {
                    var body = await response.Content.ReadAsByteArrayAsync(timeout.Token).ConfigureAwait(false);
                    return ReadResult(destination, operation, response.StatusCode, body);
                }
            }
            catch (HttpRequestException ex)
            {
                cause = ex;
            }
            catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                cause = new TimeoutException("Se agotó el tiempo de espera.", ex);
            }

            _logger.LogWarning(
                "Falló {Operation} en {Destination}: intento {Attempt} de {Attempts}, estado {Status}, causa {Cause}",
                operation, destination.Name, attempt, attempts, (int?)status, cause?.GetType().Name);

            if (attempt >= attempts)
            {
                var message = $"No fue posible comunicarse con el servicio \"{destination.Name}\".";
                throw cause is null ? new ConflictException(message) : new ConflictException(message, cause);
            }

            await Task.Delay(_options.RetryDelayMilliseconds, cancellationToken).ConfigureAwait(false);
        }
    }

    private static bool IsTransient(HttpStatusCode status) => status is
        HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or HttpStatusCode.BadGateway
        or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;

    private static HttpRequestMessage CreateRequest(SoapDestination destination, string operation, byte[] envelope)
    {
        var content = new ByteArrayContent(envelope);
        content.Headers.ContentType = new MediaTypeHeaderValue("text/xml") { CharSet = "utf-8" };

        var request = new HttpRequestMessage(HttpMethod.Post, destination.Url) { Content = content };
        request.Headers.Add("SOAPAction", $"\"{destination.ActionPrefix ?? destination.Namespace}{operation}\"");
        return request;
    }

    private static byte[] BuildEnvelope(string ns, string operation, IReadOnlyList<SoapParameter> parameters)
    {
        var buffer = new MemoryStream();
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            // Conserva los saltos de línea del contenido tal como vienen.
            NewLineHandling = NewLineHandling.Entitize,
        };

        try
        {
            using var writer = XmlWriter.Create(buffer, settings);
            writer.WriteStartElement("soap", "Envelope", EnvelopeNamespace);
            writer.WriteAttributeString("xmlns", "xsi", null, XsiNamespace);
            writer.WriteAttributeString("xmlns", "xsd", null, XsdNamespace);
            writer.WriteStartElement("soap", "Body", EnvelopeNamespace);
            writer.WriteStartElement(operation, ns);

            foreach (var parameter in parameters)
            {
                writer.WriteStartElement(parameter.Name, ns);
                switch (parameter.Value)
                {
                    case string text:
                        writer.WriteString(text);
                        break;
                    case IReadOnlyList<string> items:
                        foreach (var item in items)
                        {
                            writer.WriteElementString("string", ns, item);
                        }

                        break;
                    case ReadOnlyMemory<byte> bytes:
                        var array = bytes.ToArray();
                        writer.WriteBase64(array, 0, array.Length);
                        break;
                    case XElement element:
                        // Parámetro complejo: se copian sus atributos y su contenido.
                        foreach (var attribute in element.Attributes())
                        {
                            writer.WriteAttributeString(
                                attribute.Name.LocalName, attribute.Name.NamespaceName, attribute.Value);
                        }

                        foreach (var node in element.Nodes())
                        {
                            node.WriteTo(writer);
                        }

                        break;
                    default:
                        throw new InvalidOperationException($"Tipo de parámetro SOAP no admitido: {parameter.Name}.");
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndElement();
        }
        catch (ArgumentException)
        {
            // Sin excepción interna: su mensaje puede citar el contenido.
            throw new ValidationException(
                [new ValidationError(operation, "Los datos contienen caracteres que no se pueden enviar.")]);
        }

        return buffer.ToArray();
    }

    private XElement? ReadResult(SoapDestination destination, string operation, HttpStatusCode status, byte[] body)
    {
        XNamespace soap = EnvelopeNamespace;
        XNamespace ns = destination.Namespace;
        XElement? content = null;

        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(new MemoryStream(body), settings);
            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            content = document.Root?.Name == soap + "Envelope" ? document.Root.Element(soap + "Body") : null;
        }
        catch (XmlException)
        {
            // Sin excepción interna: su mensaje puede citar la respuesta. Se informa abajo como respuesta inválida.
        }

        if (content?.Element(soap + "Fault") is not null)
        {
            _logger.LogWarning(
                "SOAP Fault en {Operation} de {Destination}, estado {Status}", operation, destination.Name, (int)status);
            throw new ConflictException($"El servicio \"{destination.Name}\" rechazó la operación {operation}.");
        }

        var response = content?.Element(ns + (operation + "Response"));
        if (status != HttpStatusCode.OK || response is null)
        {
            _logger.LogWarning(
                "Respuesta no válida en {Operation} de {Destination}, estado {Status}",
                operation, destination.Name, (int)status);
            throw InvalidResponse(destination);
        }

        return response.Element(ns + (operation + "Result"));
    }

    internal static ConflictException InvalidResponse(SoapDestination destination) =>
        new($"El servicio \"{destination.Name}\" entregó una respuesta no válida.");

    internal static int ToInt(SoapDestination destination, XElement? result) =>
        int.TryParse(result?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw InvalidResponse(destination);
}

internal sealed record SoapDestination(string Name, Uri Url, string Namespace, bool SendsSubdomain)
{
    /// <summary>Prefijo de <c>SOAPAction</c> cuando no es el namespace (servicios WCF).</summary>
    public string? ActionPrefix { get; init; }
}

/// <param name="Name">Nombre del elemento.</param>
/// <param name="Value">string, lista de string, bytes (base64Binary) o XElement (tipo complejo).</param>
internal sealed record SoapParameter(string Name, object Value);
