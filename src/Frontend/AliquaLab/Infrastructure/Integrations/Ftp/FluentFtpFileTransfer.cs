using System.Net;
using System.Security.Authentication;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using FluentFTP;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Ftp;

/// <summary>
/// <see cref="IFileTransfer"/> con FluentFTP: una conexión por operación, en modo pasivo y sin reintentos. Los
/// nombres de archivo llevan datos de pacientes, así que no se registran ni van en las excepciones.
/// </summary>
public sealed class FluentFtpFileTransfer : IFileTransfer
{
    private readonly IntegrationOptions _options;
    private readonly IProtectedCredentialStore _credentials;
    private readonly ILogger<FluentFtpFileTransfer> _logger;

    public FluentFtpFileTransfer(
        IOptions<IntegrationOptions> options, IProtectedCredentialStore credentials,
        ILogger<FluentFtpFileTransfer> logger)
    {
        _options = options.Value;
        _credentials = credentials;
        _logger = logger;
    }

    public async Task<IReadOnlyList<string>> ListAsync(
        string destination, string remoteDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(remoteDirectory);
        var path = remoteDirectory.Length == 0 ? "" : Validate(remoteDirectory.TrimEnd('/'), nameof(remoteDirectory));

        IReadOnlyList<string> names = [];
        await RunAsync(destination, "listar", async (client, baseDirectory) =>
        {
            var listing = await client.GetNameListing(Combine(baseDirectory, path), cancellationToken).ConfigureAwait(false);

            // El servidor no es de confianza: solo se devuelven nombres que sirven como nombre de archivo local.
            names = listing
                .Select(entry => entry[(entry.LastIndexOf('/') + 1)..])
                .Where(IsFileName)
                .ToList();
        }, cancellationToken).ConfigureAwait(false);

        return names;
    }

    public async Task UploadAsync(
        string destination, string localPath, string remotePath, bool overwrite = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localPath);
        var path = Validate(remotePath, nameof(remotePath));

        if (!File.Exists(localPath))
        {
            throw new NotFoundException("No existe el archivo local que se quiere enviar.");
        }

        await RunAsync(destination, "subir", async (client, baseDirectory) =>
        {
            var status = await client.UploadFile(
                localPath, Combine(baseDirectory, path),
                overwrite ? FtpRemoteExists.NoCheck : FtpRemoteExists.Skip,
                token: cancellationToken).ConfigureAwait(false);

            if (status == FtpStatus.Skipped)
            {
                throw new ConflictException("El archivo ya existe en el servidor FTP.");
            }

            if (status != FtpStatus.Success)
            {
                throw new ConflictException("El servidor FTP no recibió el archivo.");
            }
        }, cancellationToken).ConfigureAwait(false);
    }

    public async Task DownloadAsync(
        string destination, string remotePath, string localPath, bool overwrite = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localPath);
        var path = Validate(remotePath, nameof(remotePath));

        if (!overwrite && File.Exists(localPath))
        {
            throw new ConflictException("El archivo local ya existe.");
        }

        var temporaryPath = $"{localPath}.{Guid.NewGuid():N}.part";
        try
        {
            await RunAsync(destination, "descargar", async (client, baseDirectory) =>
            {
                var status = await client.DownloadFile(
                    temporaryPath, Combine(baseDirectory, path), FtpLocalExists.Overwrite,
                    token: cancellationToken).ConfigureAwait(false);

                if (status != FtpStatus.Success)
                {
                    throw new ConflictException("No se pudo descargar el archivo del servidor FTP.");
                }
            }, cancellationToken).ConfigureAwait(false);

            File.Move(temporaryPath, localPath, overwrite);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    public async Task DeleteAsync(string destination, string remotePath, CancellationToken cancellationToken = default)
    {
        var path = Validate(remotePath, nameof(remotePath));

        await RunAsync(
            destination, "eliminar",
            (client, baseDirectory) => client.DeleteFile(Combine(baseDirectory, path), cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    private static string Validate(string? path, string parameter)
    {
        if (string.IsNullOrEmpty(path) || !path.Split('/').All(IsFileName))
        {
            throw new ValidationException([new ValidationError(parameter, "La ruta remota no es válida.")]);
        }

        return path;
    }

    // Excluye separadores, comodines, saltos de línea (inyección de comandos FTP) y los segmentos "." y "..".
    private static bool IsFileName(string name) =>
        !string.IsNullOrWhiteSpace(name)
        && name is not ("." or "..")
        && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    private static string Combine(string baseDirectory, string path) =>
        baseDirectory.Length == 0 ? path : path.Length == 0 ? baseDirectory : $"{baseDirectory}/{path}";

    private async Task RunAsync(
        string destination, string operation, Func<AsyncFtpClient, string, Task> action,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        if (!_options.Ftp.TryGetValue(destination, out var server))
        {
            throw new NotFoundException($"No está configurado el servidor FTP \"{destination}\".");
        }

        var section = $"{IntegrationOptions.SectionName}:Ftp:{destination}";
        if (Uri.CheckHostName(server.Host) == UriHostNameType.Unknown || server.Port is < 1 or > 65535)
        {
            throw new ConflictException($"{section} debe indicar Host (sin esquema ni usuario) y un Port válido.");
        }

        var baseDirectory = server.BaseDirectory.Trim('/');
        if (baseDirectory.Length > 0 && !baseDirectory.Split('/').All(IsFileName))
        {
            throw new ConflictException($"{section}:BaseDirectory no es una ruta válida.");
        }

        var credential = _credentials.ReadCredential($"Ftp:{destination}")
            ?? (string.IsNullOrEmpty(server.UserName) || string.IsNullOrEmpty(server.Password)
                ? null
                : new ProtectedCredential(server.UserName, server.Password));

        if (credential is null || HasControlCharacters(credential.UserName) || HasControlCharacters(credential.Password))
        {
            throw new ConflictException($"No hay un usuario y una clave válidos para el servidor FTP \"{destination}\".");
        }

        var timeout = (int)TimeSpan.FromSeconds(_options.TimeoutSeconds).TotalMilliseconds;
        var config = new FtpConfig
        {
            EncryptionMode = server.Security switch
            {
                TransportSecurity.RequireTls => FtpEncryptionMode.Explicit,
                TransportSecurity.ImplicitTls => FtpEncryptionMode.Implicit,
                _ => FtpEncryptionMode.Auto,
            },
            ValidateAnyCertificate = false,
            ConnectTimeout = timeout,
            ReadTimeout = timeout,
            DataConnectionConnectTimeout = timeout,
            DataConnectionReadTimeout = timeout,
            RetryAttempts = 1,
        };

        try
        {
            using var client = new AsyncFtpClient(
                server.Host, new NetworkCredential(credential.UserName, credential.Password), server.Port, config);
            await client.Connect(cancellationToken).ConfigureAwait(false);

            if (!client.IsEncrypted)
            {
                _logger.LogWarning("El servidor FTP {Destination} no admite TLS: la conexión va sin cifrar", destination);
            }

            await action(client, baseDirectory).ConfigureAwait(false);
            await client.Disconnect(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not ConflictException && !cancellationToken.IsCancellationRequested)
        {
            // Sin excepción interna: el texto del servidor puede incluir nombres de archivos.
            _logger.LogWarning(
                "Falló la operación FTP {Operation} en {Destination}: {Cause}", operation, destination, ex.GetType().Name);

            throw new ConflictException(ex is AuthenticationException
                ? $"No se pudo establecer una conexión segura con el servidor FTP \"{destination}\"."
                : $"No fue posible {operation} en el servidor FTP \"{destination}\".");
        }
    }

    private static bool HasControlCharacters(string value) => value.Any(char.IsControl);
}
