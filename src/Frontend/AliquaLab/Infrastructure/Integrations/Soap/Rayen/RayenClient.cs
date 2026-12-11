using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Soap.Rayen;

/// <summary>
/// Un solo cliente para las seis copias legacy (<c>RayenWebReference*</c> y <c>saludenred.*</c>). Entre ellas solo
/// cambian la dirección, el namespace de los datos, si existe <c>FechaHoraTomaExamen</c> y qué operaciones publica.
/// </summary>
public sealed class RayenClient : IRayenClient
{
    private const string Section = "Integrations:Rayen:Environments";
    private const string ServiceNamespace = "http://tempuri.org/";
    private const string ActionPrefix = "http://tempuri.org/ILaboratorio/";

    private readonly SoapTransport _transport;
    private readonly RayenOptions _options;

    public RayenClient(SoapTransport transport, IOptions<IntegrationOptions> options)
    {
        _transport = transport;
        _options = options.Value.Rayen;
    }

    public Task<RespuestaObtenerOrdenPorNumero> GetOrderByNumberAsync(
        ParametroObtenerOrdenPorNumero parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaObtenerOrdenPorNumero>(
            "ObtenerOrdenExamenPorNumero", parameter, retry: true, cancellationToken);

    public Task<RespuestaObtenerOrdenPorPaciente> GetOrdersByPatientAsync(
        ParametroObtenerOrdenPorPaciente parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaObtenerOrdenPorPaciente>(
            "ObtenerOrdenExamenPorPaciente", parameter, retry: true, cancellationToken);

    public Task<RespuestaObtenerOrdenesXFecha> GetOrderNumbersByDateAsync(
        ParametroObtenerOrdenesXFecha parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaObtenerOrdenesXFecha>("ObtenerOrdenesXFecha", parameter, retry: true, cancellationToken);

    public Task<RespuestaNotificarAceptacionOrden> NotifyOrderAcceptedAsync(
        ParametroNotificarAceptacionOrden parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaNotificarAceptacionOrden>(
            "NotificarAceptacionOrden", parameter, retry: false, cancellationToken);

    public Task<RespuestaNotificarRechazoOrden> NotifyOrderRejectedAsync(
        ParametroNotificarRechazoOrden parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaNotificarRechazoOrden>("NotificarRechazoOrden", parameter, retry: false, cancellationToken);

    public Task<RespuestaNotificarPreInforme> NotifyPreliminaryReportAsync(
        ParametroNotificarPreInforme parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaNotificarPreInforme>("NotificarPreInforme", parameter, retry: false, cancellationToken);

    public Task<RespuestaNotificarResultados> NotifyResultsAsync(
        ParametroNotificarResultados parameter, CancellationToken cancellationToken = default) =>
        InvokeAsync<RespuestaNotificarResultados>("NotificarResultados", parameter, retry: false, cancellationToken);

    private async Task<T> InvokeAsync<T>(
        string operation, object parameter, bool retry, CancellationToken cancellationToken)
        where T : class, new()
    {
        ArgumentNullException.ThrowIfNull(parameter);

        var name = _options.Environment;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ConflictException("Falta configurar el ambiente de Rayen en Integrations:Rayen:Environment.");
        }

        if (!_options.Environments.TryGetValue(name, out var environment))
        {
            throw new NotFoundException($"No está configurado el destino \"{name}\" en {Section}.");
        }

        if (!Uri.TryCreate(environment.DataNamespace, UriKind.Absolute, out _))
        {
            throw new ConflictException($"{Section}:{name}:DataNamespace debe ser una URI.");
        }

        var endpoint = new Dictionary<string, SoapDestinationOptions>
        {
            [name] = new() { Url = environment.Url, Namespace = ServiceNamespace },
        };
        var destination = SoapTransport.Resolve(endpoint, Section, name) with { ActionPrefix = ActionPrefix };

        XNamespace data = environment.DataNamespace;
        var omit = environment.SendsSampleDateTime ? null : nameof(TypeResultadoExamen.FechaHoraTomaExamen);
        var body = new SoapParameter("parametro", RayenXml.Write("parametro", parameter, data, omit));

        var result = await _transport.InvokeAsync(destination, operation, [body], retry, cancellationToken)
            .ConfigureAwait(false);

        // Sin estado explícito no se puede asumir éxito: Estatus 0 significa "aceptado".
        if (result?.Element(data + "RespuestaBase")?.Element(data + "Estatus") is null)
        {
            throw SoapTransport.InvalidResponse(destination);
        }

        try
        {
            return RayenXml.Read<T>(result, data);
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            // Sin excepción interna: su mensaje puede citar la respuesta.
            throw SoapTransport.InvalidResponse(destination);
        }
    }
}
