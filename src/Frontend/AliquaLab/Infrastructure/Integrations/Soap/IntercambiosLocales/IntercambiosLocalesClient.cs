using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Soap.IntercambiosLocales;

/// <summary>Reemplaza a los proxies <c>Nobel.cl.*.il</c> del legacy.</summary>
public sealed class IntercambiosLocalesClient : ILabExchangeClient
{
    private const string Section = "Integrations:Exchanges";

    private readonly SoapTransport _transport;
    private readonly IntegrationOptions _options;

    public IntercambiosLocalesClient(SoapTransport transport, IOptions<IntegrationOptions> options)
    {
        _transport = transport;
        _options = options.Value;
    }

    public async Task<int> SendDataAsync(
        string destination, string contents, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contents);
        var target = Resolve(destination);

        var result = await _transport.InvokeAsync(
            target, "EnviarDatosLab", [new("contenidos", contents)], retry: false, cancellationToken);
        return SoapTransport.ToInt(target, result);
    }

    public async Task<string> FetchDataAsync(
        string destination, string contents, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contents);

        // El legacy la llama en bucle con el mismo parámetro hasta recibir vacío: repetirla perdería un mensaje.
        var result = await _transport.InvokeAsync(
            Resolve(destination), "TraerDatosLab", [new("contenidos", contents)], retry: false, cancellationToken);
        return result?.Value ?? string.Empty;
    }

    public async Task<int> SendFileAsync(
        string destination, string subdomain, string fileName, IReadOnlyList<string> lines,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var target = Resolve(destination);

        var result = await _transport.InvokeAsync(
            target, "EnviarDesdeLab", [.. FileParameters(target, subdomain, fileName), new("contenido", lines)],
            retry: false, cancellationToken);
        return SoapTransport.ToInt(target, result);
    }

    public async Task<IReadOnlyList<string>> FetchFileAsync(
        string destination, string subdomain, string fileName, CancellationToken cancellationToken = default)
    {
        var target = Resolve(destination);

        var result = await _transport.InvokeAsync(
            target, "TraerDesdeLab", FileParameters(target, subdomain, fileName), retry: true, cancellationToken);
        return result?.Elements().Select(e => e.Value).ToList() ?? [];
    }

    private SoapDestination Resolve(string destination) =>
        SoapTransport.Resolve(_options.Exchanges, Section, destination);

    private static List<SoapParameter> FileParameters(SoapDestination target, string subdomain, string fileName)
    {
        ArgumentNullException.ThrowIfNull(subdomain);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        List<SoapParameter> parameters = [new("archivo", fileName)];
        if (target.SendsSubdomain)
        {
            parameters.Insert(0, new("subdominio", subdomain));
        }

        return parameters;
    }
}
