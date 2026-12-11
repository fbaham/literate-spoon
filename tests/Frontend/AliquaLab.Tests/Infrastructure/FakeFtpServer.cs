using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Servidor FTP falso en modo pasivo, con los archivos en memoria.</summary>
internal sealed class FakeFtpServer : FakeLineServer
{
    public ConcurrentDictionary<string, byte[]> Files { get; } = new();

    public List<string> Listing { get; } = [];

    protected override async Task ServeAsync(Connection connection)
    {
        TcpListener? data = null;
        await connection.WriteLineAsync("220 listo");

        while (await connection.ReadLineAsync() is { } line)
        {
            var space = line.IndexOf(' ');
            var command = (space < 0 ? line : line[..space]).ToUpperInvariant();
            var argument = space < 0 ? "" : line[(space + 1)..];
            var path = argument.TrimStart('/');

            switch (command)
            {
                case "AUTH" when OffersTls:
                    await connection.WriteLineAsync("234 adelante");
                    await connection.StartTlsAsync();
                    break;
                case "USER":
                    await connection.WriteLineAsync("331 clave");
                    break;
                case "PASS":
                    await connection.WriteLineAsync("230 ok");
                    break;
                case "PWD":
                    await connection.WriteLineAsync("257 \"/\"");
                    break;
                case "TYPE" or "OPTS" or "NOOP" or "CWD":
                    await connection.WriteLineAsync(command == "CWD" ? "250 ok" : "200 ok");
                    break;
                case "EPSV":
                case "PASV":
                    data?.Stop();
                    data = new TcpListener(IPAddress.Loopback, 0);
                    data.Start();
                    var port = ((IPEndPoint)data.LocalEndpoint).Port;
                    await connection.WriteLineAsync(command == "EPSV"
                        ? $"229 pasivo (|||{port}|)"
                        : $"227 pasivo (127,0,0,1,{port / 256},{port % 256})");
                    break;
                case "SIZE":
                    await connection.WriteLineAsync(
                        Files.TryGetValue(path, out var sized) ? $"213 {sized.Length}" : "550 no existe");
                    break;
                case "NLST":
                    await TransferAsync(connection, data!, stream =>
                        stream.WriteAsync(Encoding.UTF8.GetBytes(string.Concat(Listing.Select(n => n + "\r\n")))).AsTask());
                    break;
                case "RETR" when Files.TryGetValue(path, out var content):
                    await TransferAsync(connection, data!, stream => stream.WriteAsync(content).AsTask());
                    break;
                case "STOR":
                    await TransferAsync(connection, data!, async stream =>
                    {
                        var received = new MemoryStream();
                        await stream.CopyToAsync(received);
                        Files[path] = received.ToArray();
                    });
                    break;
                case "DELE":
                    await connection.WriteLineAsync(Files.TryRemove(path, out _) ? "250 borrado" : "550 no existe");
                    break;
                case "RETR":
                    await connection.WriteLineAsync("550 no existe");
                    break;
                case "QUIT":
                    await connection.WriteLineAsync("221 adios");
                    return;
                default:
                    await connection.WriteLineAsync("502 no implementado");
                    break;
            }
        }
    }

    private static async Task TransferAsync(Connection connection, TcpListener data, Func<Stream, Task> transfer)
    {
        await connection.WriteLineAsync("150 abriendo");
        using (var client = await data.AcceptTcpClientAsync())
        {
            await transfer(client.GetStream());
        }

        data.Stop();
        await connection.WriteLineAsync("226 listo");
    }
}
