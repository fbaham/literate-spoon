using System.Xml.Linq;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Soap;
using AliquaLab.Infrastructure.Integrations.Soap.Rayen;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Cliente de Rayen contra un servidor falso local; los datos son sintéticos.</summary>
public class RayenClientTests
{
    private const string Data = "http://Laboratorio.Saydex.cl";
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace Service = "http://tempuri.org/";
    private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace Arrays = "http://schemas.microsoft.com/2003/10/Serialization/Arrays";

    private FakeSoapServer _server = null!;
    private SoapTransport _transport = null!;
    private IntegrationOptions _options = null!;
    private RayenClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _server = new FakeSoapServer();
        _options = new IntegrationOptions { TimeoutSeconds = 10, MaxRetries = 2, RetryDelayMilliseconds = 0 };
        _options.Rayen.Environment = "pruebas";
        _options.Rayen.Environments["pruebas"] = new() { Url = _server.Url };

        var options = Options.Create(_options);
        _transport = new SoapTransport(options, NullLogger<SoapTransport>.Instance);
        _client = new RayenClient(_transport, options);
    }

    [TearDown]
    public void TearDown()
    {
        _transport.Dispose();
        _server.Dispose();
    }

    [Test]
    public async Task ShouldSerializeQueryLikeTheLegacyProxy()
    {
        _server.Enqueue(Response("ObtenerOrdenExamenPorNumero", Status(0)));

        await _client.GetOrderByNumberAsync(new()
        {
            NumeroOrden = 15,
            ParametroBaseConsulta = new() { TipoMensaje = "1", CodigoEstablecimientoConsulta = "999" },
        });

        var request = _server.Requests.Single();
        var parameter = Parameter("ObtenerOrdenExamenPorNumero");
        XNamespace data = Data;
        var query = parameter.Element(data + "ParametroBaseConsulta")!;

        Assert.Multiple(() =>
        {
            Assert.That(
                request.SoapAction, Is.EqualTo("\"http://tempuri.org/ILaboratorio/ObtenerOrdenExamenPorNumero\""));
            Assert.That(
                parameter.Elements().Select(e => e.Name),
                Is.EqualTo(new[] { data + "NumeroOrden", data + "ParametroBaseConsulta" }));
            Assert.That(parameter.Element(data + "NumeroOrden")!.Value, Is.EqualTo("15"));
            Assert.That(
                query.Elements().Select(e => e.Name.LocalName),
                Is.EqualTo(new[]
                {
                    "CodigoEstablecimientoConsulta", "FechaHoraMensaje", "IdSitioInforma", "IdSoftwareInforma",
                    "TipoMensaje", "VersionSoftwareInforma",
                }));
            Assert.That((bool?)query.Element(data + "FechaHoraMensaje")!.Attribute(Xsi + "nil"), Is.True);
        });
    }

    [Test]
    public async Task ShouldSerializeStringArrays()
    {
        _server.Enqueue(Response("NotificarAceptacionOrden", Status(0)));

        await _client.NotifyOrderAcceptedAsync(new() { NumeroOrden = 1, ExamenesAceptados = ["a<b", "c"] });

        XNamespace data = Data;
        var accepted = Parameter("NotificarAceptacionOrden").Element(data + "ExamenesAceptados")!;
        Assert.That(accepted.Elements(Arrays + "string").Select(e => e.Value), Is.EqualTo(new[] { "a<b", "c" }));
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task ShouldSendSampleDateTimeOnlyWhenTheContractHasIt(bool sends)
    {
        _options.Rayen.Environments["pruebas"].SendsSampleDateTime = sends;
        _server.Enqueue(Response("NotificarResultados", Status(0)));

        await _client.NotifyResultsAsync(new()
        {
            ResultadosOrden = new()
            {
                NumeroOrden = 1,
                ResultadoExamenes =
                [
                    new()
                    {
                        FechaHoraTomaExamen = "20260101 10:00",
                        ResultadosPruebas = [new() { NombrePrueba = "Prueba", ValorResultado = "1" }],
                    },
                ],
            },
        });

        XNamespace data = Data;
        var exam = Parameter("NotificarResultados").Descendants(data + "TypeResultadoExamen").Single();

        Assert.Multiple(() =>
        {
            Assert.That(exam.Element(data + "FechaHoraTomaExamen") is not null, Is.EqualTo(sends));
            Assert.That(
                exam.Element(data + "ResultadosPruebas")!.Element(data + "TypeResultadoPrueba")!
                    .Element(data + "ValorResultado")!.Value,
                Is.EqualTo("1"));
        });
    }

    [TestCase(Data)]
    [TestCase("http://Laboratorio.RayenSalud.cl")]
    public async Task ShouldReadOrders(string data)
    {
        _options.Rayen.Environments["pruebas"].DataNamespace = data;
        _server.Enqueue(Response(
            "ObtenerOrdenExamenPorPaciente",
            "<Ordenes><TypeOrden><Diagnostico i:nil=\"true\" />"
            + "<Examenes><TypeExamen><NombreExamen>Examen A</NombreExamen><NumeroExamenRayen>7</NumeroExamenRayen>"
            + "<Urgente>true</Urgente></TypeExamen><TypeExamen /></Examenes>"
            + "<NumeroOrden>42</NumeroOrden><Paciente><Nombres>Paciente Sintético</Nombres><Sexo>2</Sexo></Paciente>"
            + "</TypeOrden></Ordenes>" + Status(0),
            data));

        var response = await _client.GetOrdersByPatientAsync(new() { Identificacion = "1-9", TipoIdentificacion = 1 });

        var order = response.Ordenes!.Single();
        Assert.Multiple(() =>
        {
            Assert.That(response.RespuestaBase.Estatus, Is.Zero);
            Assert.That(order.NumeroOrden, Is.EqualTo(42));
            Assert.That(order.Diagnostico, Is.Null);
            Assert.That(order.Paciente!.Nombres, Is.EqualTo("Paciente Sintético"));
            Assert.That(order.Paciente.Sexo, Is.EqualTo(2));
            Assert.That(order.Paciente.InformacionAdicionalPaciente, Is.Empty);
            Assert.That(order.Examenes, Has.Count.EqualTo(2));
            Assert.That(order.Examenes![0].NumeroExamenRayen, Is.EqualTo(7));
            Assert.That(order.Examenes[0].Urgente, Is.True);
            Assert.That(order.Examenes[1].Urgente, Is.Null);
        });
    }

    [Test]
    public async Task ShouldReadOrderNumbers()
    {
        _server.Enqueue(Response(
            "ObtenerOrdenesXFecha",
            $"<NumerosOrden xmlns:a=\"{Arrays}\"><a:int>3</a:int><a:int>5</a:int></NumerosOrden>" + Status(0)));

        var response = await _client.GetOrderNumbersByDateAsync(new() { FechaInicio = "20260101" });

        Assert.That(response.NumerosOrden, Is.EqualTo(new[] { 3, 5 }));
    }

    [Test]
    public async Task ShouldReturnBusinessRejection()
    {
        _server.Enqueue(Response("NotificarRechazoOrden", Status(3, "Orden inexistente")));

        var response = await _client.NotifyOrderRejectedAsync(new() { NumeroOrden = 1 });

        Assert.That(response.RespuestaBase.Estatus, Is.EqualTo(3));
        Assert.That(response.RespuestaBase.Descripcion, Is.EqualTo("Orden inexistente"));
    }

    [TestCase("")]
    [TestCase("<RespuestaBase />")]
    [TestCase("<RespuestaBase><Estatus>x</Estatus></RespuestaBase>")]
    public async Task ShouldNotAssumeSuccessWithoutAValidStatus(string inner)
    {
        _server.Enqueue(Response("NotificarResultados", inner));

        await Assert.ThatAsync(() => _client.NotifyResultsAsync(new()), Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldRejectResponsesWithDtd()
    {
        _server.Enqueue("<!DOCTYPE a [<!ENTITY b \"c\">]>" + Response("NotificarResultados", Status(0)));

        await Assert.ThatAsync(() => _client.NotifyResultsAsync(new()), Throws.TypeOf<ConflictException>());
    }

    [TestCase("accept")]
    [TestCase("reject")]
    [TestCase("preliminary")]
    [TestCase("results")]
    public async Task ShouldNotRetryNotifications(string operation)
    {
        _server.Enqueue("", 503);
        _server.Enqueue("", 503);

        Task Invoke() => operation switch
        {
            "accept" => _client.NotifyOrderAcceptedAsync(new()),
            "reject" => _client.NotifyOrderRejectedAsync(new()),
            "preliminary" => _client.NotifyPreliminaryReportAsync(new()),
            _ => _client.NotifyResultsAsync(new()),
        };

        await Assert.ThatAsync(Invoke, Throws.TypeOf<ConflictException>());
        Assert.That(_server.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldRetryQueries()
    {
        _server.Enqueue("", 503);
        _server.Enqueue(Response("ObtenerOrdenesXFecha", Status(0)));

        await _client.GetOrderNumbersByDateAsync(new());

        Assert.That(_server.Requests, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldNotSendWithoutAConfiguredEnvironment()
    {
        _options.Rayen.Environment = "";
        await Assert.ThatAsync(() => _client.NotifyResultsAsync(new()), Throws.TypeOf<ConflictException>());

        _options.Rayen.Environment = "otro";
        await Assert.ThatAsync(() => _client.NotifyResultsAsync(new()), Throws.TypeOf<NotFoundException>());

        Assert.That(_server.Requests, Is.Empty);
    }

    [Test]
    public void ShouldShipEnvironmentsWithoutSelectingOne()
    {
        var options = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
            .Build()
            .GetSection(IntegrationOptions.SectionName)
            .Get<IntegrationOptions>()!;

        Assert.Multiple(() =>
        {
            Assert.That(options.Rayen.Environment, Is.Null.Or.Empty);
            Assert.That(
                options.Rayen.Environments.Keys,
                Is.EquivalentTo(new[] { "produccion", "pruebas", "pruebas-plataforma" }));
            Assert.That(options.Rayen.Environments.Values.Select(e => e.Url), Has.All.StartsWith("https://"));
            Assert.That(options.HospitalCastro.Services.Keys, Is.EquivalentTo(new[] { "Admission", "BkLab", "Fonasa" }));
            Assert.That(options.HospitalCastro.AdmissionUser, Is.Null);
        });
    }

    /// <summary>El elemento <c>parametro</c> de la única petición enviada.</summary>
    private XElement Parameter(string operation)
    {
        var envelope = XDocument.Parse(_server.Requests.Single().Body).Root!;
        return envelope.Element(Soap + "Body")!.Element(Service + operation)!.Element(Service + "parametro")!;
    }

    private static string Status(int status, string description = "OK") =>
        $"<RespuestaBase><Descripcion>{description}</Descripcion><Estatus>{status}</Estatus></RespuestaBase>";

    private static string Response(string operation, string inner, string data = Data) =>
        $"<soap:Envelope xmlns:soap=\"{Soap}\"><soap:Body><{operation}Response xmlns=\"{Service}\">"
        // Como WCF: el resultado va en el namespace del servicio y su contenido en el de los datos.
        + $"<s:{operation}Result xmlns:s=\"{Service}\" xmlns=\"{data}\" xmlns:i=\"{Xsi}\">{inner}</s:{operation}Result>"
        + $"</{operation}Response></soap:Body></soap:Envelope>";
}
