using System.Security.Cryptography;
using System.Text;
using Serilog;

namespace AliquaLab.Infrastructure.Configuration;

/// <summary>
/// Guarda la cadena de conexión cifrada con DPAPI (usuario actual) en %LOCALAPPDATA%\AliquaLab.
/// Prioridad de configuración: archivo protegido, luego configuración (user secrets / variables de entorno).
/// </summary>
public sealed class ProtectedSettingsStore : IProtectedSettingsStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("AliquaLab.ConnectionString.v1");

    private readonly string _filePath;

    public ProtectedSettingsStore()
        : this(DefaultFilePath)
    {
    }

    public ProtectedSettingsStore(string filePath)
    {
        _filePath = filePath;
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
}