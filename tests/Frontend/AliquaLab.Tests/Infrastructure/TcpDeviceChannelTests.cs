using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Devices;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Servidor y cliente reales, solo en 127.0.0.1 con puertos efímeros y datos sintéticos.</summary>
[TestFixture]
public class TcpDeviceChannelTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private IntegrationOptions _options = null!;
    private TcpDeviceChannelFactory _factory = null!;

    [SetUp]
    public void CreateFactory()
    {
        _options = new IntegrationOptions();
        _factory = new TcpDeviceChannelFactory(Options.Create(_options), NullLoggerFactory.Instance);
    }

    [TearDown]
    public void DisposeFactory() => _factory.Dispose();

    [Test]
    public async Task ShouldRoundTripBetweenServerAndClient()
    {
        var server = _factory.CreateServer(0);
        var serverEvents = Record(server);
        await server.OpenAsync();
        var client = _factory.CreateClient("127.0.0.1", server.Port);
        var clientEvents = Record(client);

        await client.OpenAsync();
        Assert.That(await Next(serverEvents), Is.EqualTo("conectado"));
        Assert.That(await Next(clientEvents), Is.EqualTo("conectado"));

        await client.SendAsync("MSH|^~\\&|PRUEBA\rNTE|1\r");
        Assert.That(await Next(serverEvents), Is.EqualTo("datos:MSH|^~\\&|PRUEBA\rNTE|1\r"));

        await server.SendAsync(server.Connections.Single(), "MSA|OK|1||||0|\r");
        Assert.That(await Next(clientEvents), Is.EqualTo("datos:MSA|OK|1||||0|\r"));

        await client.CloseAsync();
        Assert.That(await Next(clientEvents), Is.EqualTo("cerrado"));
        Assert.That(await Next(serverEvents), Is.EqualTo("cerrado"));
        Assert.That(client.IsOpen, Is.False);
        Assert.That(server.Connections, Is.Empty);
    }

    [Test]
    public async Task ShouldSendPlainAsciiWithoutFraming()
    {
        var server = _factory.CreateServer(0);
        var events = Record(server);
        await server.OpenAsync();
        using var raw = new TcpClient();
        await raw.ConnectAsync(IPAddress.Loopback, server.Port);
        Assert.That(await Next(events), Is.EqualTo("conectado"));

        await server.SendAsync("AÑO\r");
        var received = new byte[4];
        await raw.GetStream().ReadExactlyAsync(received).AsTask().WaitAsync(Wait);
        await raw.GetStream().WriteAsync(Encoding.ASCII.GetBytes("OK"));

        Assert.That(received, Is.EqualTo(new byte[] { (byte)'A', (byte)'?', (byte)'O', 13 }));
        Assert.That(await Next(events), Is.EqualTo("datos:OK"), "Sin el relleno de nulos del legacy.");
    }

    [Test]
    public async Task ShouldBroadcastToAllClients()
    {
        var server = _factory.CreateServer(0);
        var serverEvents = Record(server);
        await server.OpenAsync();
        var first = _factory.CreateClient("127.0.0.1", server.Port);
        var second = _factory.CreateClient("127.0.0.1", server.Port);
        var firstEvents = Record(first);
        var secondEvents = Record(second);
        await first.OpenAsync();
        await second.OpenAsync();
        await Next(serverEvents);
        await Next(serverEvents);
        await Next(firstEvents);
        await Next(secondEvents);

        await server.SendAsync("HOLA");

        Assert.That(await Next(firstEvents), Is.EqualTo("datos:HOLA"));
        Assert.That(await Next(secondEvents), Is.EqualTo("datos:HOLA"));
    }

    [Test]
    public async Task ShouldRejectConnectionsOverLimit()
    {
        _options.Devices.MaxConnections = 1;
        var server = _factory.CreateServer(0);
        var serverEvents = Record(server);
        await server.OpenAsync();
        await _factory.CreateClient("127.0.0.1", server.Port).OpenAsync();
        await Next(serverEvents);

        var extra = _factory.CreateClient("127.0.0.1", server.Port);
        var extraEvents = Record(extra);
        await extra.OpenAsync();

        Assert.That(await Next(extraEvents), Is.EqualTo("conectado"));
        Assert.That(await Next(extraEvents), Is.EqualTo("cerrado"));
        Assert.That(server.Connections, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldEnforceMessageSizeLimit()
    {
        _options.Devices.MaxMessageBytes = 8;
        var server = _factory.CreateServer(0);
        var events = Record(server);
        await server.OpenAsync();
        using var raw = new TcpClient();
        await raw.ConnectAsync(IPAddress.Loopback, server.Port);
        await Next(events);

        await Assert.ThatAsync(() => server.SendAsync("123456789"), Throws.ArgumentException);
        await raw.GetStream().WriteAsync(new byte[9]);

        Assert.That(await Next(events), Is.EqualTo("cerrado"));
    }

    [Test]
    public async Task ShouldCloseCleanlyWhenFactoryIsDisposed()
    {
        var server = _factory.CreateServer(0);
        var serverEvents = Record(server);
        await server.OpenAsync();
        var port = server.Port;
        using var raw = new TcpClient();
        await raw.ConnectAsync(IPAddress.Loopback, port);
        await Next(serverEvents);

        _factory.Dispose();

        Assert.That(await raw.GetStream().ReadAsync(new byte[1]).AsTask().WaitAsync(Wait), Is.Zero);
        Assert.That(server.IsOpen, Is.False);
        using var probe = new TcpClient();
        await Assert.ThatAsync(
            () => probe.ConnectAsync(IPAddress.Loopback, port), Throws.InstanceOf<SocketException>());
    }

    [Test]
    public async Task ShouldAllowClosingFromEventHandlerAndReopening()
    {
        var server = _factory.CreateServer(0);
        var closed = new TaskCompletionSource();
        server.DataReceived += (_, _) =>
        {
            server.CloseAsync().GetAwaiter().GetResult();
            closed.SetResult();
        };
        await server.OpenAsync();
        var client = _factory.CreateClient("127.0.0.1", server.Port);
        await client.OpenAsync();

        await client.SendAsync("FIN");
        await closed.Task.WaitAsync(Wait);
        await server.OpenAsync();

        Assert.That(server.IsOpen, Is.True);
    }

    [Test]
    public async Task ShouldListenOnlyOnLoopbackByDefault()
    {
        Assert.That(new DeviceOptions().BindAddress, Is.EqualTo("127.0.0.1"));
        var server = _factory.CreateServer(0);

        Assert.That(server.IsOpen, Is.False, "Crear no abre el puerto.");
        await server.OpenAsync();
        Assert.That(server.Port, Is.GreaterThan(0));
    }

    [Test]
    public async Task ShouldFailWhenNobodyListensOrChannelIsClosed()
    {
        var server = _factory.CreateServer(0);
        await server.OpenAsync();
        var port = server.Port;
        await server.CloseAsync();
        var client = _factory.CreateClient("127.0.0.1", port);

        await Assert.ThatAsync(() => client.OpenAsync(), Throws.InstanceOf<IOException>());
        await Assert.ThatAsync(() => client.SendAsync("X"), Throws.InvalidOperationException);
    }

    private static Channel<string> Record(IDeviceChannel channel)
    {
        var events = Channel.CreateUnbounded<string>();
        channel.Connected += (_, _) => events.Writer.TryWrite("conectado");
        channel.DataReceived += (_, e) => events.Writer.TryWrite("datos:" + e.Data);
        channel.Disconnected += (_, _) => events.Writer.TryWrite("cerrado");
        return events;
    }

    private static async Task<string> Next(Channel<string> events) =>
        await events.Reader.ReadAsync().AsTask().WaitAsync(Wait);
}
