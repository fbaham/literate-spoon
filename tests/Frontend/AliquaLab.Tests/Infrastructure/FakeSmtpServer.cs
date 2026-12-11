using System.Text;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Servidor SMTP falso: guarda los mensajes en memoria y no entrega nada.</summary>
internal sealed class FakeSmtpServer : FakeLineServer
{
    public List<string> Messages { get; } = [];

    public bool RejectsRecipients { get; init; }

    protected override async Task ServeAsync(Connection connection)
    {
        await connection.WriteLineAsync("220 localhost");

        while (await connection.ReadLineAsync() is { } line)
        {
            var command = line.Split(' ', ':')[0].ToUpperInvariant();
            switch (command)
            {
                case "EHLO":
                    await connection.WriteLineAsync("250-localhost");
                    if (OffersTls)
                    {
                        await connection.WriteLineAsync("250-STARTTLS");
                    }

                    await connection.WriteLineAsync("250 AUTH PLAIN LOGIN");
                    break;
                case "STARTTLS" when OffersTls:
                    await connection.WriteLineAsync("220 adelante");
                    await connection.StartTlsAsync();
                    break;
                case "RCPT" when RejectsRecipients:
                    await connection.WriteLineAsync($"550 rechazado {line}");
                    break;
                case "MAIL" or "RCPT" or "RSET":
                    await connection.WriteLineAsync("250 ok");
                    break;
                case "DATA":
                    await connection.WriteLineAsync("354 siga");
                    var message = new StringBuilder();
                    while (await connection.ReadLineAsync(record: false) is { } data && data != ".")
                    {
                        message.AppendLine(data);
                    }

                    Messages.Add(message.ToString());
                    await connection.WriteLineAsync("250 aceptado");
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
}
