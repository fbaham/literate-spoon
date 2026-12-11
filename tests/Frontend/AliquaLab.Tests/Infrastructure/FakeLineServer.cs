using System.Collections.Concurrent;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Base de los servidores falsos de FTP y SMTP en 127.0.0.1: protocolo de líneas, con TLS opcional.</summary>
internal abstract class FakeLineServer : IDisposable
{
    private static readonly Lazy<X509Certificate2> UntrustedCertificate = new(CreateCertificate);

    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    protected FakeLineServer()
    {
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
    }

    public int Port { get; }

    public ConcurrentQueue<string> Commands { get; } = new();

    /// <summary>TLS desde el inicio de la conexión.</summary>
    public bool ImplicitTls { get; init; }

    /// <summary>Ofrece pasar a TLS, con un certificado autofirmado.</summary>
    public bool OffersTls { get; init; }

    public void Start() => _ = AcceptAsync();

    public void Dispose() => _listener.Stop();

    protected abstract Task ServeAsync(Connection connection);

    private async Task AcceptAsync()
    {
        try
        {
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _ = HandleAsync(client);
            }
        }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException)
        {
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                var connection = new Connection(client.GetStream(), Commands);
                if (ImplicitTls)
                {
                    await connection.StartTlsAsync(UntrustedCertificate.Value);
                }

                await ServeAsync(connection);
            }
            catch (Exception ex) when (ex is IOException or System.Security.Authentication.AuthenticationException
                or SocketException or ObjectDisposedException)
            {
                // El cliente cortó, por ejemplo al rechazar el certificado.
            }
        }
    }

    private static X509Certificate2 CreateCertificate()
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=127.0.0.1", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
        return X509CertificateLoader.LoadPkcs12(certificate.Export(X509ContentType.Pfx), null);
    }

    protected sealed class Connection(Stream stream, ConcurrentQueue<string> commands)
    {
        private Stream _stream = stream;

        public async Task StartTlsAsync(X509Certificate2? certificate = null)
        {
            var secure = new SslStream(_stream);
            await secure.AuthenticateAsServerAsync(certificate ?? UntrustedCertificate.Value);
            _stream = secure;
        }

        public async Task<string?> ReadLineAsync(bool record = true)
        {
            // Byte a byte para no consumir el inicio de la negociación TLS.
            var bytes = new List<byte>();
            var buffer = new byte[1];
            while (await _stream.ReadAsync(buffer) == 1)
            {
                if (buffer[0] == '\n')
                {
                    var line = Encoding.UTF8.GetString([.. bytes]).TrimEnd('\r');
                    if (record)
                    {
                        commands.Enqueue(line);
                    }

                    return line;
                }

                bytes.Add(buffer[0]);
            }

            return null;
        }

        public async Task WriteLineAsync(string line)
        {
            await _stream.WriteAsync(Encoding.UTF8.GetBytes(line + "\r\n"));
            await _stream.FlushAsync();
        }
    }
}
