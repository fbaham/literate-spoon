namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Envío de correo por SMTP, con TLS cuando el servidor lo admite.</summary>
public interface IMailSender
{
    Task SendAsync(OutgoingMail mail, CancellationToken cancellationToken = default);
}

/// <summary>Correo de texto plano. El remitente sale de la configuración.</summary>
/// <param name="To">Una dirección por elemento.</param>
/// <param name="AttachmentPaths">Rutas de archivos locales existentes.</param>
public sealed record OutgoingMail(
    IReadOnlyList<string> To, string Subject, string Body, IReadOnlyList<string>? AttachmentPaths = null)
{
    /// <summary>Sin contenido: destinatarios, cuerpo y adjuntos no deben llegar a las bitácoras.</summary>
    public override string ToString() => nameof(OutgoingMail);
}
