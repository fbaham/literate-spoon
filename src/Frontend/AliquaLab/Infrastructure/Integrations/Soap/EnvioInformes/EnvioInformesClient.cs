using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Soap.EnvioInformes;

/// <summary>Reemplaza a los proxies <c>Nobel.cl.*.ei</c> del legacy.</summary>
public sealed class EnvioInformesClient : IReportDeliveryClient
{
    private const string Section = "Integrations:Reports";

    private readonly SoapTransport _transport;
    private readonly IntegrationOptions _options;

    public EnvioInformesClient(SoapTransport transport, IOptions<IntegrationOptions> options)
    {
        _transport = transport;
        _options = options.Value;
    }

    public async Task<int> SendReportAsync(
        string destination, string subdomain, string fileName, ReadOnlyMemory<byte> content,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(subdomain);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        var target = SoapTransport.Resolve(_options.Reports, Section, destination);

        var result = await _transport.InvokeAsync(
            target, "InformeDesdeLab",
            [new("subdominio", subdomain), new("archivo", fileName), new("contenido", content)],
            retry: false, cancellationToken);
        return SoapTransport.ToInt(target, result);
    }
}
