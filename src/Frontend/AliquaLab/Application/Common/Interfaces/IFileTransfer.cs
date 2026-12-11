namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Transferencia de archivos por FTP, con TLS cuando el servidor lo admite. <c>destination</c> es el nombre de un
/// servidor configurado. Las rutas remotas son relativas a su carpeta base, separadas por <c>/</c>; no admiten
/// <c>..</c>, comodines ni caracteres de control.
/// </summary>
public interface IFileTransfer
{
    /// <summary>Nombres (sin ruta) de lo que hay en la carpeta. Vacío en <c>remoteDirectory</c> es la carpeta base.</summary>
    Task<IReadOnlyList<string>> ListAsync(
        string destination, string remoteDirectory, CancellationToken cancellationToken = default);

    /// <summary>Sube un archivo local. La carpeta remota debe existir.</summary>
    Task UploadAsync(
        string destination, string localPath, string remotePath, bool overwrite = true,
        CancellationToken cancellationToken = default);

    /// <summary>Descarga a <c>localPath</c>. Si falla, no deja un archivo a medias.</summary>
    Task DownloadAsync(
        string destination, string remotePath, string localPath, bool overwrite = true,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string destination, string remotePath, CancellationToken cancellationToken = default);
}
