using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Soap;
using AliquaLab.Infrastructure.Integrations.Soap.EnvioInformes;
using AliquaLab.Infrastructure.Integrations.Soap.IntercambiosLocales;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Clientes SOAP contra un servidor falso local; los datos son sintéticos.</summary>
public class SoapClientTests
{
    private const string Ns = "http://www.examenesenlinea.cl/";
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";

    private FakeSoapServer _server = null!;
    private SoapTransport _transport = null!;
    private IntercambiosLocalesClient _exchanges = null!;
    private EnvioInformesClient _reports = null!;
    private IntegrationOptions _options = null!;
    private ListLogger _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _server = new FakeSoapServer();
        _options = new IntegrationOptions { TimeoutSeconds = 10, MaxRetries = 2, RetryDelayMilliseconds = 0 };
        _options.Exchanges["con"] = new() { Url = _server.Url, Namespace = Ns, SendsSubdomain = true };
        _options.Exchanges["sin"] = new() { Url = _server.Url, Namespace = "http://sin.example/" };
        _options.Reports["informes"] = new() { Url = _server.Url, Namespace = Ns };

        _logger = new ListLogger();
        var options = Options.Create(_options);
        _transport = new SoapTransport(options, _logger);
        _exchanges = new IntercambiosLocalesClient(_transport, options);
        _reports = new EnvioInformesClient(_transport, options);
    }

    [TearDown]
    public void TearDown()
    {
        _transport.Dispose();
        _server.Dispose();
    }

    [Test]
    public async Task ShouldSendData()
    {
        _server.Enqueue(Response("EnviarDatosLab", "<EnviarDatosLabResult>1</EnviarDatosLabResult>"));

        var result = await _exchanges.SendDataAsync("con", "dato <sintético> & más\r\nlínea");

        Assert.That(result, Is.EqualTo(1));
        var operation = AssertRequest("EnviarDatosLab", Ns, "contenidos");
        Assert.That(operation.Element(XName.Get("contenidos", Ns))!.Value, Is.EqualTo("dato <sintético> & más\r\nlínea"));
    }

    [Test]
    public async Task ShouldFetchData()
    {
        _server.Enqueue(Response("TraerDatosLab", "<TraerDatosLabResult>a;b\\c</TraerDatosLabResult>"));

        var result = await _exchanges.FetchDataAsync("con", "demo_7");

        Assert.That(result, Is.EqualTo("a;b\\c"));
        var operation = AssertRequest("TraerDatosLab", Ns, "contenidos");
        Assert.That(operation.Value, Is.EqualTo("demo_7"));
    }

    [TestCase("")]
    [TestCase("<TraerDatosLabResult />")]
    public async Task ShouldReturnEmptyWhenThereIsNoPendingData(string inner)
    {
        _server.Enqueue(Response("TraerDatosLab", inner));

        Assert.That(await _exchanges.FetchDataAsync("con", "7"), Is.Empty);
    }

    [Test]
    public async Task ShouldSendFileWithSubdomain()
    {
        _server.Enqueue(Response("EnviarDesdeLab", "<EnviarDesdeLabResult>1</EnviarDesdeLabResult>"));

        var result = await _exchanges.SendFileAsync("con", "demo", "a.txt", ["uno", "", "dos"]);

        Assert.That(result, Is.EqualTo(1));
        var operation = AssertRequest("EnviarDesdeLab", Ns, "subdominio", "archivo", "contenido");
        var items = operation.Element(XName.Get("contenido", Ns))!.Elements(XName.Get("string", Ns));
        Assert.That(items.Select(e => e.Value), Is.EqualTo(new[] { "uno", "", "dos" }));
    }

    [Test]
    public async Task ShouldSendFileWithoutSubdomainWhenDestinationDoesNotTakeIt()
    {
        const string ns = "http://sin.example/";
        _server.Enqueue(Response("EnviarDesdeLab", "<EnviarDesdeLabResult>0</EnviarDesdeLabResult>", ns));

        var result = await _exchanges.SendFileAsync("sin", "ignorado", "a.txt", ["uno"]);

        Assert.That(result, Is.Zero);
        AssertRequest("EnviarDesdeLab", ns, "archivo", "contenido");
    }

    [Test]
    public async Task ShouldFetchFile()
    {
        _server.Enqueue(Response(
            "TraerDesdeLab", "<TraerDesdeLabResult><string>uno</string><string /><string>  </string></TraerDesdeLabResult>"));

        var result = await _exchanges.FetchFileAsync("con", "data", "exclusiones.txt");

        Assert.That(result, Is.EqualTo(new[] { "uno", "", "  " }));
        AssertRequest("TraerDesdeLab", Ns, "subdominio", "archivo");
    }

    [Test]
    public async Task ShouldSendReport()
    {
        byte[] content = [0x25, 0x50, 0x44, 0x46, 0x00, 0xFF];
        _server.Enqueue(Response("InformeDesdeLab", "<InformeDesdeLabResult>1</InformeDesdeLabResult>"));

        var result = await _reports.SendReportAsync("informes", "demo", "informe.pdf", content);

        Assert.That(result, Is.EqualTo(1));
        var operation = AssertRequest("InformeDesdeLab", Ns, "subdominio", "archivo", "contenido");
        Assert.That(
            Convert.FromBase64String(operation.Element(XName.Get("contenido", Ns))!.Value), Is.EqualTo(content));
    }

    [Test]
    public async Task ShouldRetryFileDownload()
    {
        _server.Enqueue("", 503);
        _server.Enqueue("", 502);
        _server.Enqueue(Response("TraerDesdeLab", "<TraerDesdeLabResult><string>ok</string></TraerDesdeLabResult>"));

        var result = await _exchanges.FetchFileAsync("con", "data", "a.txt");

        Assert.That(result, Is.EqualTo(new[] { "ok" }));
        Assert.That(_server.Requests, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task ShouldGiveUpAfterMaxRetries()
    {
        for (var i = 0; i < 4; i++)
        {
            _server.Enqueue("", 503);
        }

        await Assert.ThatAsync(
            () => _exchanges.FetchFileAsync("con", "data", "a.txt"), Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(3));
    }

    [TestCase("EnviarDatosLab")]
    [TestCase("TraerDatosLab")]
    [TestCase("EnviarDesdeLab")]
    [TestCase("InformeDesdeLab")]
    public async Task ShouldNotRetryOperationsWithSideEffects(string operation)
    {
        _server.Enqueue("", 503);
        _server.Enqueue("", 503);

        await Assert.ThatAsync(() => Invoke(operation), Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldNotRetrySendAfterTimeout()
    {
        _options.TimeoutSeconds = 1;
        _server.Enqueue("", delay: TimeSpan.FromSeconds(3));

        await Assert.ThatAsync(
            () => Invoke("InformeDesdeLab"),
            Throws.TypeOf<ConflictException>().With.InnerException.TypeOf<TimeoutException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldPropagateCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThatAsync(
            () => _exchanges.FetchFileAsync("con", "data", "a.txt", cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public async Task ShouldReportFaultWithoutExposingServerText()
    {
        _server.Enqueue(
            Envelope($"<soap:Fault xmlns:soap=\"{Soap}\"><faultcode>soap:Server</faultcode>"
                + "<faultstring>SECRETO-PACIENTE</faultstring></soap:Fault>"),
            500);

        var exception = await CatchConflict(() => _exchanges.FetchFileAsync("con", "data", "a.txt"));

        Assert.That(exception.ToString(), Does.Not.Contain("SECRETO-PACIENTE"));
        Assert.That(_logger.Messages, Has.None.Contains("SECRETO-PACIENTE"));
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [TestCase("<!DOCTYPE x [<!ENTITY e SYSTEM \"file:///c:/windows/win.ini\">]>")]
    [TestCase("<!DOCTYPE x [<!ENTITY e \"SECRETO-PACIENTE\">]>")]
    public async Task ShouldRejectDtd(string doctype)
    {
        _server.Enqueue(doctype + Response("TraerDatosLab", "<TraerDatosLabResult>&e;</TraerDatosLabResult>"));

        var exception = await CatchConflict(() => _exchanges.FetchDataAsync("con", "7"));

        Assert.That(exception.InnerException, Is.Null);
        Assert.That(exception.Message, Does.Contain("respuesta no válida"));
    }

    [TestCase("<html>SECRETO-PACIENTE")]
    [TestCase("<html />")]
    [TestCase("")]
    public async Task ShouldRejectInvalidResponse(string body)
    {
        _server.Enqueue(body);

        var exception = await CatchConflict(() => _exchanges.SendDataAsync("con", "x"));

        Assert.That(exception.ToString(), Does.Not.Contain("SECRETO-PACIENTE"));
    }

    [Test]
    public async Task ShouldRejectNonNumericResult()
    {
        _server.Enqueue(Response("EnviarDatosLab", "<EnviarDatosLabResult>x</EnviarDatosLabResult>"));

        await Assert.ThatAsync(() => _exchanges.SendDataAsync("con", "x"), Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldNotFollowRedirects()
    {
        _server.Enqueue("", 307, location: _server.Url);

        await Assert.ThatAsync(() => _exchanges.SendDataAsync("con", "x"), Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldRejectCharactersThatXmlCannotCarry()
    {
        await Assert.ThatAsync(() => _exchanges.SendDataAsync("con", "a\u0001b"), Throws.TypeOf<ValidationException>());
        Assert.That(_server.Requests, Is.Empty);
    }

    [Test]
    public async Task ShouldFailForUnknownDestination()
    {
        await Assert.ThatAsync(() => _exchanges.SendDataAsync("otro", "x"), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _reports.SendReportAsync("con", "s", "a.pdf", new byte[1]), Throws.TypeOf<NotFoundException>());
    }

    [TestCase(null, Ns)]
    [TestCase("ftp://localhost/servicio.asmx", Ns)]
    [TestCase("http://usuario:clave@localhost/servicio.asmx", Ns)]
    [TestCase("http://localhost/servicio.asmx", null)]
    [TestCase("http://localhost/servicio.asmx", "http://sin-barra.example")]
    public async Task ShouldRejectInvalidDestination(string? url, string? ns)
    {
        _options.Exchanges["malo"] = new() { Url = url, Namespace = ns };

        var exception = await CatchConflict(() => _exchanges.SendDataAsync("malo", "x"));

        Assert.That(exception.Message, Does.Not.Contain("clave@"));
    }

    [Test]
    public void ShouldConfigureEveryLegacyDestination()
    {
        var options = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
            .Build()
            .GetSection(IntegrationOptions.SectionName)
            .Get<IntegrationOptions>()!;

        Assert.That(options.Exchanges, Has.Count.EqualTo(12));
        Assert.That(options.Reports, Has.Count.EqualTo(10));
        Assert.That(
            options.Exchanges.Where(e => e.Value.SendsSubdomain).Select(e => e.Key),
            Is.EquivalentTo(new[] { "weblab", "exameneslabplaza" }));
        Assert.That(options.Exchanges["weblab"].Namespace, Is.EqualTo(Ns));
        foreach (var destination in options.Exchanges.Values.Concat(options.Reports.Values))
        {
            Assert.That(new Uri(destination.Url!).UserInfo, Is.Empty);
            Assert.That(destination.Namespace, Does.EndWith("/"));
        }
    }

    private Task Invoke(string operation) => operation switch
    {
        "EnviarDatosLab" => _exchanges.SendDataAsync("con", "x"),
        "TraerDatosLab" => _exchanges.FetchDataAsync("con", "x"),
        "EnviarDesdeLab" => _exchanges.SendFileAsync("con", "s", "a.txt", ["x"]),
        _ => _reports.SendReportAsync("informes", "s", "a.pdf", new byte[] { 1 }),
    };

    private static async Task<ConflictException> CatchConflict(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ConflictException ex)
        {
            return ex;
        }

        throw new AssertionException("Se esperaba ConflictException.");
    }

    /// <summary>Valida cabeceras y sobre de la única petición y devuelve el elemento de la operación.</summary>
    private XElement AssertRequest(string operation, string ns, params string[] parameters)
    {
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
        var request = _server.Requests.Single();
        var envelope = XDocument.Parse(request.Body, LoadOptions.PreserveWhitespace).Root!;
        var element = envelope.Element(Soap + "Body")!.Elements().Single();

        Assert.Multiple(() =>
        {
            Assert.That(request.Method, Is.EqualTo("POST"));
            Assert.That(request.SoapAction, Is.EqualTo($"\"{ns}{operation}\""));
            Assert.That(request.ContentType, Is.EqualTo("text/xml; charset=utf-8"));
            Assert.That(envelope.Name, Is.EqualTo(Soap + "Envelope"));
            Assert.That(element.Name, Is.EqualTo(XName.Get(operation, ns)));
            Assert.That(
                element.Elements().Select(e => e.Name), Is.EqualTo(parameters.Select(p => XName.Get(p, ns))));
        });
        return element;
    }

    private static string Response(string operation, string inner, string ns = Ns) =>
        Envelope($"<{operation}Response xmlns=\"{ns}\">{inner}</{operation}Response>");

    private static string Envelope(string body) =>
        $"<soap:Envelope xmlns:soap=\"{Soap}\"><soap:Body>{body}</soap:Body></soap:Envelope>";

    private sealed class ListLogger : ILogger<SoapTransport>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, exception) + exception);
    }
}
