using System.Net.Security;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AliquaLab.Infrastructure.Integrations.Mail;

/// <summary>
/// <see cref="IMailSender"/> con MailKit, sin reintentos. Nunca registra ni incluye en excepciones destinatarios,
/// asunto, cuerpo, adjuntos ni respuestas del servidor.
/// </summary>
public sealed class MailKitMailSender : IMailSender
{
    private const string CredentialName = "Mail";

    private readonly IntegrationOptions _options;
    private readonly IProtectedCredentialStore _credentials;
    private readonly ILogger<MailKitMailSender> _logger;

    public MailKitMailSender(
        IOptions<IntegrationOptions> options, IProtectedCredentialStore credentials, ILogger<MailKitMailSender> logger)
    {
        _options = options.Value;
        _credentials = credentials;
        _logger = logger;
    }

    public async Task SendAsync(OutgoingMail mail, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mail);

        var server = _options.Mail;
        if (Uri.CheckHostName(server.Host) == UriHostNameType.Unknown || server.Port is < 1 or > 65535)
        {
            throw new ConflictException(
                $"{IntegrationOptions.SectionName}:Mail debe indicar Host (sin esquema ni usuario) y un Port válido.");
        }

        var credential = _credentials.ReadCredential(CredentialName);
        if (credential is null && !string.IsNullOrEmpty(server.UserName))
        {
            credential = string.IsNullOrEmpty(server.Password)
                ? throw new ConflictException("Falta la clave del servidor de correo.")
                : new ProtectedCredential(server.UserName, server.Password);
        }

        var from = string.IsNullOrWhiteSpace(server.FromAddress) ? credential?.UserName : server.FromAddress;
        if (!TryParseAddress(from, out var sender))
        {
            throw new ConflictException("No está configurada una dirección de remitente válida.");
        }

        sender.Name = server.FromName;
        using var message = Build(mail, sender);

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

            using var client = new SmtpClient
            {
                // Estricto: sin las excepciones que MailKit admite por omisión.
                ServerCertificateValidationCallback = (_, _, _, errors) => errors == SslPolicyErrors.None,
            };

            var security = server.Security switch
            {
                TransportSecurity.RequireTls => SecureSocketOptions.StartTls,
                TransportSecurity.ImplicitTls => SecureSocketOptions.SslOnConnect,
                _ => server.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTlsWhenAvailable,
            };

            await client.ConnectAsync(server.Host!, server.Port, security, timeout.Token).ConfigureAwait(false);

            if (credential is not null)
            {
                if (!client.IsSecure)
                {
                    throw new ConflictException(
                        "El servidor de correo no ofrece una conexión cifrada: no se envía la clave.");
                }

                await client.AuthenticateAsync(credential.UserName, credential.Password, timeout.Token).ConfigureAwait(false);
            }

            await client.SendAsync(new SendRequest(message), timeout.Token).ConfigureAwait(false);

            try
            {
                await client.DisconnectAsync(true, timeout.Token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // El correo ya fue aceptado: informar un error haría que se enviara dos veces.
                _logger.LogDebug("No se cerró limpiamente la conexión SMTP: {Cause}", ex.GetType().Name);
            }
        }
        catch (Exception ex) when (ex is not ConflictException && !cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Falló el envío de correo: {Cause}", ex.GetType().Name);

            throw new ConflictException(ex switch
            {
                SslHandshakeException => "No se pudo establecer una conexión segura con el servidor de correo.",
                AuthenticationException => "El servidor de correo rechazó el usuario o la clave.",
                _ => "No fue posible enviar el correo.",
            });
        }
    }

    private static MimeMessage Build(OutgoingMail mail, MailboxAddress sender)
    {
        var errors = new List<ValidationError>();
        var recipients = new List<MailboxAddress>();

        foreach (var address in mail.To ?? [])
        {
            if (TryParseAddress(address, out var recipient))
            {
                recipients.Add(recipient);
            }
            else
            {
                errors.Add(new ValidationError(nameof(mail.To), "Correo no válido."));
            }
        }

        if (mail.To is not { Count: > 0 })
        {
            errors.Add(new ValidationError(nameof(mail.To), "Falta el destinatario."));
        }

        if (mail.Subject is null || mail.Subject.Any(char.IsControl))
        {
            errors.Add(new ValidationError(nameof(mail.Subject), "El asunto no puede tener saltos de línea."));
        }

        var attachments = mail.AttachmentPaths ?? [];
        if (!attachments.All(File.Exists))
        {
            errors.Add(new ValidationError(nameof(mail.AttachmentPaths), "No existe uno de los archivos adjuntos."));
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var body = new BodyBuilder { TextBody = mail.Body ?? "" };
        foreach (var path in attachments)
        {
            body.Attachments.Add(path);
        }

        var message = new MimeMessage { Subject = mail.Subject!, Body = body.ToMessageBody() };
        message.From.Add(sender);
        message.To.AddRange(recipients);
        return message;
    }

    // Solo la dirección "usuario@dominio": sin nombre, sin listas y sin saltos de línea (inyección de cabeceras).
    private static bool TryParseAddress(string? value, out MailboxAddress address)
    {
        address = null!;
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl))
        {
            return false;
        }

        var trimmed = value.Trim();
        var at = trimmed.IndexOf('@');
        if (at <= 0 || at == trimmed.Length - 1
            || !MailboxAddress.TryParse(trimmed, out var parsed) || parsed.Address != trimmed)
        {
            return false;
        }

        address = parsed;
        return true;
    }
}
