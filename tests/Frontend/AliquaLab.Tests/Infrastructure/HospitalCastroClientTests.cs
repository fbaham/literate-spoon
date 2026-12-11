using System.Security;
using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Soap;
using AliquaLab.Infrastructure.Integrations.Soap.HospitalCastro;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Cliente del Hospital de Castro contra un servidor falso local; los datos son sintéticos.</summary>
public class HospitalCastroClientTests
{
    private const string Ns = "http://tempuri.org/";
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";

    private FakeSoapServer _server = null!;
    private SoapTransport _transport = null!;
    private IntegrationOptions _options = null!;
    private HospitalCastroClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _server = new FakeSoapServer();
        _options = new IntegrationOptions { TimeoutSeconds = 10, MaxRetries = 2, RetryDelayMilliseconds = 0 };
        _options.HospitalCastro.AdmissionUser = "usuario-prueba";
        foreach (var service in new[] { "Admission", "BkLab", "Fonasa" })
        {
            _options.HospitalCastro.Services[service] = new() { Url = _server.Url, Namespace = Ns };
        }

        var options = Options.Create(_options);
        _transport = new SoapTransport(options, NullLogger<SoapTransport>.Instance);
        _client = new HospitalCastroClient(_transport, options);
    }

    [TearDown]
    public void TearDown()
    {
        _transport.Dispose();
        _server.Dispose();
    }

    [Test]
    public async Task ShouldReadCurrentAccount()
    {
        _server.Enqueue(Response("cuentacorriente", DataSet(
            "<Table><nfichaclinica>100</nfichaclinica><rutpaciente>1</rutpaciente><digpaciente>9</digpaciente></Table>")));

        var rows = await _client.GetCurrentAccountAsync("555");

        Assert.That(rows, Has.Count.EqualTo(1));
        Assert.That(rows[0]["NFichaClinica"], Is.EqualTo("100"));
        Assert.That(
            Operation("cuentacorriente").Elements().Select(e => (e.Name.LocalName, e.Value)),
            Is.EqualTo(new[]
            {
                ("vcuentacorriente", "555"), ("vusuario", "usuario-prueba"), ("vipdireccion", "0.0.0.0"),
                ("vsistema", "Laboratorio"),
            }));
    }

    [Test]
    public async Task ShouldReadExamFiles()
    {
        _server.Enqueue(Response(
            "recibearchivoexamen", DataSet("<Table><archivo>MSH|a</archivo></Table><Table><archivo>MSH|b</archivo></Table>")));

        var rows = await _client.FetchExamFilesAsync("", "01-01-2026");

        Assert.That(rows.Select(r => r["archivo"]), Is.EqualTo(new[] { "MSH|a", "MSH|b" }));
    }

    [Test]
    public async Task ShouldReturnNoRowsForAnEmptyDataSet()
    {
        _server.Enqueue(Response(
            "recibearchivoexamen", "<diffgr:diffgram xmlns:diffgr=\"urn:schemas-microsoft-com:xml-diffgram-v1\" />"));

        Assert.That(await _client.FetchExamFilesAsync("", "01-01-2026"), Is.Empty);
    }

    [Test]
    public async Task ShouldRejectAResponseWithoutDataSet()
    {
        _server.Enqueue(Response("cuentacorriente", ""));

        await Assert.ThatAsync(() => _client.GetCurrentAccountAsync("555"), Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldSendExamFile()
    {
        _server.Enqueue(Response("enviararchivoexamen", "OK"));

        var result = await _client.SendExamFileAsync("a.txt", "contenido");

        Assert.That(result, Is.EqualTo("OK"));
        Assert.That(
            Operation("enviararchivoexamen").Elements().Select(e => e.Name.LocalName),
            Is.EqualTo(new[] { "xdenominacionarchivo", "archivotexto" }));
    }

    [Test]
    public async Task ShouldReadFonasaCertificateByBlock()
    {
        const string certificate =
            "<?xml version=\"1.0\" encoding=\"utf-16\"?><certificado>"
            + "<replyTO><errorM> </errorM></replyTO>"
            + "<beneficiarioTO><nombres> Paciente </nombres><apell1>Sintético</apell1></beneficiarioTO>"
            + "<afiliadoTO><nombres>Titular</nombres><tramo>B</tramo></afiliadoTO></certificado>";
        _server.Enqueue(Response("ServicioCertificadorFonasaHC", SecurityElement.Escape(certificate)));

        var result = await _client.CertifyFonasaAsync(1, "9");

        Assert.Multiple(() =>
        {
            Assert.That(result.Beneficiary["nombres"], Is.EqualTo("Paciente"));
            Assert.That(result.Beneficiary["apell1"], Is.EqualTo("Sintético"));
            Assert.That(result.Affiliate["nombres"], Is.EqualTo("Titular"));
            Assert.That(result.Affiliate["tramo"], Is.EqualTo("B"));
            Assert.That(result.Reply["errorM"], Is.Empty);
        });
        Assert.That(
            Operation("ServicioCertificadorFonasaHC").Elements().Select(e => e.Value),
            Is.EqualTo(new[] { "1", "9" }));
    }

    [TestCase("")]
    [TestCase("no es xml")]
    [TestCase("<!DOCTYPE a [<!ENTITY b \"c\">]><a>&b;</a>")]
    public async Task ShouldRejectAnInvalidCertificate(string certificate)
    {
        _server.Enqueue(Response("ServicioCertificadorFonasaHC", SecurityElement.Escape(certificate)));

        await Assert.ThatAsync(() => _client.CertifyFonasaAsync(1, "9"), Throws.TypeOf<ConflictException>());
    }

    [TestCase("send")]
    [TestCase("fetch")]
    [TestCase("certify")]
    public async Task ShouldNotRetryOperationsThatMayHaveEffects(string operation)
    {
        _server.Enqueue("", 503);
        _server.Enqueue("", 503);

        Task Invoke() => operation switch
        {
            "send" => _client.SendExamFileAsync("a.txt", "x"),
            "fetch" => _client.FetchExamFilesAsync("", "01-01-2026"),
            _ => _client.CertifyFonasaAsync(1, "9"),
        };

        await Assert.ThatAsync(Invoke, Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldNotQueryAdmissionWithoutUser()
    {
        _options.HospitalCastro.AdmissionUser = null;

        await Assert.ThatAsync(() => _client.GetCurrentAccountAsync("555"), Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Is.Empty);
    }

    private XElement Operation(string operation)
    {
        var request = _server.Requests.Single();
        Assert.That(request.SoapAction, Is.EqualTo($"\"{Ns}{operation}\""));
        return XDocument.Parse(request.Body).Root!.Element(Soap + "Body")!.Element(XName.Get(operation, Ns))!;
    }

    private static string DataSet(string rows) =>
        "<xs:schema id=\"NewDataSet\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" />"
        + "<diffgr:diffgram xmlns:diffgr=\"urn:schemas-microsoft-com:xml-diffgram-v1\">"
        + $"<NewDataSet xmlns=\"\">{rows}</NewDataSet></diffgr:diffgram>";

    private static string Response(string operation, string inner) =>
        $"<soap:Envelope xmlns:soap=\"{Soap}\"><soap:Body><{operation}Response xmlns=\"{Ns}\">"
        + $"<{operation}Result>{inner}</{operation}Result></{operation}Response></soap:Body></soap:Envelope>";
}
