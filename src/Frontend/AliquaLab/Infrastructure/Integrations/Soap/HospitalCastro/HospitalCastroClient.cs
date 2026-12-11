using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Soap.HospitalCastro;

/// <summary>Reemplaza los proxies <c>swconsultaadmision</c>, <c>procesosbklab</c> y <c>ServicioCertificadoFonasa</c>.</summary>
public sealed class HospitalCastroClient : IHospitalCastroClient
{
    private const string Section = "Integrations:HospitalCastro:Services";
    private static readonly XNamespace Diffgram = "urn:schemas-microsoft-com:xml-diffgram-v1";

    private readonly SoapTransport _transport;
    private readonly HospitalCastroOptions _options;

    public HospitalCastroClient(SoapTransport transport, IOptions<IntegrationOptions> options)
    {
        _transport = transport;
        _options = options.Value.HospitalCastro;
    }

    public async Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> GetCurrentAccountAsync(
        string accountNumber, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accountNumber);
        var destination = Resolve("Admission");

        if (string.IsNullOrWhiteSpace(_options.AdmissionUser))
        {
            throw new ConflictException("Falta configurar Integrations:HospitalCastro:AdmissionUser.");
        }

        var result = await _transport.InvokeAsync(
            destination, "cuentacorriente",
            [
                new SoapParameter("vcuentacorriente", accountNumber),
                new SoapParameter("vusuario", _options.AdmissionUser),
                new SoapParameter("vipdireccion", _options.AdmissionIpAddress),
                new SoapParameter("vsistema", _options.AdmissionSystem),
            ],
            retry: true, cancellationToken).ConfigureAwait(false);

        return ReadDataSet(destination, result);
    }

    public async Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> FetchExamFilesAsync(
        string fileName, string date, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(date);
        var destination = Resolve("BkLab");

        var result = await _transport.InvokeAsync(
            destination, "recibearchivoexamen",
            [new SoapParameter("xdenominacionarchivo", fileName), new SoapParameter("xfecha", date)],
            retry: false, cancellationToken).ConfigureAwait(false);

        return ReadDataSet(destination, result);
    }

    public async Task<string> SendExamFileAsync(
        string fileName, string contents, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(contents);

        var result = await _transport.InvokeAsync(
            Resolve("BkLab"), "enviararchivoexamen",
            [new SoapParameter("xdenominacionarchivo", fileName), new SoapParameter("archivotexto", contents)],
            retry: false, cancellationToken).ConfigureAwait(false);

        return result?.Value ?? string.Empty;
    }

    public async Task<FonasaCertificate> CertifyFonasaAsync(
        int rut, string checkDigit, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(checkDigit);
        var destination = Resolve("Fonasa");

        var result = await _transport.InvokeAsync(
            destination, "ServicioCertificadorFonasaHC",
            [new SoapParameter("rut", rut.ToString(CultureInfo.InvariantCulture)), new SoapParameter("dv", checkDigit)],
            retry: false, cancellationToken).ConfigureAwait(false);

        return ReadCertificate(destination, result?.Value);
    }

    private SoapDestination Resolve(string service) => SoapTransport.Resolve(_options.Services, Section, service);

    /// <summary>Filas de la primera tabla de un <c>DataSet</c> serializado (diffgram), que es lo que usa el legacy.</summary>
    private static List<IReadOnlyDictionary<string, string>> ReadDataSet(SoapDestination destination, XElement? result)
    {
        var diffgram = result?.Element(Diffgram + "diffgram") ?? throw SoapTransport.InvalidResponse(destination);
        var rows = diffgram.Elements().FirstOrDefault(e => e.Name.Namespace != Diffgram)?.Elements().ToList() ?? [];

        return rows
            .Where(row => row.Name == rows[0].Name)
            .Select(IReadOnlyDictionary<string, string> (row) =>
                row.Elements().ToDictionary(c => c.Name.LocalName, c => c.Value, StringComparer.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// El certificado es un XML dentro del texto del resultado. Igual que el legacy, cada campo pertenece al último
    /// bloque abierto.
    /// </summary>
    private static FonasaCertificate ReadCertificate(SoapDestination destination, string? text)
    {
        XElement root;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(new StringReader(text?.Trim() ?? string.Empty), settings);
            root = XDocument.Load(reader).Root!;
        }
        catch (XmlException)
        {
            // Sin excepción interna: su mensaje puede citar la respuesta.
            throw SoapTransport.InvalidResponse(destination);
        }

        var beneficiary = new Dictionary<string, string>(StringComparer.Ordinal);
        var affiliate = new Dictionary<string, string>(StringComparer.Ordinal);
        var reply = new Dictionary<string, string>(StringComparer.Ordinal);
        var other = new Dictionary<string, string>(StringComparer.Ordinal);
        var current = other;

        foreach (var element in root.DescendantsAndSelf())
        {
            switch (element.Name.LocalName)
            {
                case "beneficiarioTO":
                    current = beneficiary;
                    break;
                case "afiliadoTO":
                    current = affiliate;
                    break;
                case "replyTO":
                    current = reply;
                    break;
                case var name when !element.HasElements:
                    current[name] = element.Value.Trim();
                    break;
            }
        }

        return new FonasaCertificate
        {
            Beneficiary = beneficiary,
            Affiliate = affiliate,
            Reply = reply,
            Other = other,
        };
    }
}
