using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Serilog;

namespace AliquaLab.Infrastructure.Configuration;

/// <summary>
/// Guarda la cadena de conexión y las claves de integraciones, cifradas con DPAPI (usuario actual) en %LOCALAPPDATA%\AliquaLab.
/// Prioridad de configuración: archivo protegido, luego configuración (user secrets / variables de entorno).
/// </summary>
public sealed class ProtectedSettingsStore : IProtectedSettingsStore, IProtectedCredentialStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("AliquaLab.ConnectionString.v1");

    private static readonly byte[] CredentialsEntropy = Encoding.UTF8.GetBytes("AliquaLab.Credentials.v1");

    private readonly string _filePath;
    private readonly string _credentialsPath;
    private readonly Lock _credentialsLock = new();

    public ProtectedSettingsStore()
        : this(DefaultFilePath)
    {
    }

    public ProtectedSettingsStore(string filePath)
    {
        _filePath = filePath;
        _credentialsPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(filePath))!, "credentials.dat");
    }

    public static string DefaultFilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AliquaLab",
        "connection.dat");

    public string? ReadConnectionString()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        try
        {
            var protectedBytes = File.ReadAllBytes(_filePath);
            var bytes = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);
            var value = Encoding.UTF8.GetString(bytes);
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            // Solo se registra el tipo de error; nunca el contenido.
            Log.Warning("No se pudo leer el archivo de configuración protegido ({ErrorType})", ex.GetType().Name);
            return null;
        }
    }

    public void SaveConnectionString(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var bytes = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(connectionString),
            Entropy,
            DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_filePath, bytes);
    }

    public void Clear()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    public ProtectedCredential? ReadCredential(string name)
    {
        lock (_credentialsLock)
        {
            return ReadCredentials().GetValueOrDefault(name);
        }
    }

    public void SaveCredential(string name, ProtectedCredential credential)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(credential);

        lock (_credentialsLock)
        {
            var credentials = ReadCredentials();
            credentials[name] = credential;
            WriteCredentials(credentials);
        }
    }

    public void DeleteCredential(string name)
    {
        lock (_credentialsLock)
        {
            var credentials = ReadCredentials();
            if (credentials.Remove(name))
            {
                WriteCredentials(credentials);
            }
        }
    }

    private Dictionary<string, ProtectedCredential> ReadCredentials()
    {
        var result = new Dictionary<string, ProtectedCredential>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(_credentialsPath))
        {
            return result;
        }

        try
        {
            var bytes = ProtectedData.Unprotect(
                File.ReadAllBytes(_credentialsPath), CredentialsEntropy, DataProtectionScope.CurrentUser);
            foreach (var (name, credential) in JsonSerializer.Deserialize<Dictionary<string, ProtectedCredential>>(bytes)!)
            {
                result[name] = credential;
            }
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException or JsonException)
        {
            Log.Warning("No se pudo leer el archivo de claves protegido ({ErrorType})", ex.GetType().Name);
        }

        return result;
    }

    private void WriteCredentials(Dictionary<string, ProtectedCredential> credentials)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_credentialsPath)!);
        var bytes = ProtectedData.Protect(
            JsonSerializer.SerializeToUtf8Bytes(credentials), CredentialsEntropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_credentialsPath, bytes);
    }
}
