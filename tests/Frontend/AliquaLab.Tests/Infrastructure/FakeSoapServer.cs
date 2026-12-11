using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Servidor SOAP falso en localhost. Responde en orden lo que se le encole.</summary>
internal sealed class FakeSoapServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly ConcurrentQueue<Reply> _replies = new();

    public FakeSoapServer()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();

        Url = $"http://localhost:{port}/servicio.asmx";
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();
        _ = ServeAsync();
    }

    public string Url { get; }

    public ConcurrentQueue<Received> Requests { get; } = new();

    public void Enqueue(string body, int status = 200, TimeSpan delay = default, string? location = null) =>
        _replies.Enqueue(new Reply(body, status, delay, location));

    public void Dispose() => _listener.Close();

    private async Task ServeAsync()
    {
        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                return;
            }

            _ = RespondAsync(context);
        }
    }

    private async Task RespondAsync(HttpListenerContext context)
    {
        try
        {
            using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
            Requests.Enqueue(new Received(
                context.Request.HttpMethod,
                context.Request.Headers["SOAPAction"],
                context.Request.ContentType,
                await reader.ReadToEndAsync()));

            if (!_replies.TryDequeue(out var reply))
            {
                reply = new Reply(string.Empty, 404, default, null);
            }

            await Task.Delay(reply.Delay);
            context.Response.StatusCode = reply.Status;
            context.Response.ContentType = "text/xml; charset=utf-8";
            if (reply.Location is not null)
            {
                context.Response.RedirectLocation = reply.Location;
            }

            var bytes = Encoding.UTF8.GetBytes(reply.Body);
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes);
            context.Response.Close();
        }
        catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException or IOException)
        {
            // El cliente cortó la conexión (pruebas de tiempo agotado) o el servidor se está cerrando.
        }
    }

    public sealed record Received(string Method, string? SoapAction, string? ContentType, string Body);

    private sealed record Reply(string Body, int Status, TimeSpan Delay, string? Location);
}
