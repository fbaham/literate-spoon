using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>
/// Cola en disco, un archivo por trama, cifrado con DPAPI para el usuario de Windows (contiene datos de pacientes).
/// </summary>
public sealed class FileEquipoInbox(string directory, ILogger<FileEquipoInbox> logger) : IEquipoInbox
{
    private const string Extension = ".trama";

    public int Count => Directory.Exists(directory) ? Files("*").Length : 0;

    public void Add(TramaPendiente frame)
    {
        Directory.CreateDirectory(directory);

        var bytes = ProtectedData.Protect(
            JsonSerializer.SerializeToUtf8Bytes(frame), null, DataProtectionScope.CurrentUser);
        var name = string.Create(
            CultureInfo.InvariantCulture, $"{frame.Recibida:yyyyMMddHHmmssfff}-{frame.Secuencia:D10}-{frame.Id:N}");
        var temporary = Path.Combine(directory, name + ".tmp");

        // Primero a un temporal y luego se renombra: nunca queda un archivo a medias en la cola.
        using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write))
        {
            stream.Write(bytes);
            stream.Flush(flushToDisk: true);
        }

        File.Move(temporary, Path.Combine(directory, name + Extension), overwrite: true);
    }

    public IReadOnlyList<TramaPendiente> GetPending()
    {
        var pending = new List<TramaPendiente>();

        if (!Directory.Exists(directory))
        {
            return pending;
        }

        foreach (var file in Files("*").Order(StringComparer.Ordinal))
        {
            try
            {
                var bytes = ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser);
                pending.Add(JsonSerializer.Deserialize<TramaPendiente>(bytes)!);
            }
            catch (Exception ex) when (ex is CryptographicException or JsonException)
            {
                // Se aparta sin borrarlo.
                logger.LogError("Un archivo de la cola de equipos no se puede leer y se apartó ({Error}).",
                    ex.GetType().Name);
                File.Move(file, file + ".error", overwrite: true);
            }
            catch (FileNotFoundException)
            {
                // Lo sacó otra instancia de la aplicación.
            }
        }

        return pending;
    }

    public void Remove(Guid id)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }

        foreach (var file in Files("*-" + id.ToString("N")))
        {
            File.Delete(file);
        }
    }

    private string[] Files(string pattern) => Directory.GetFiles(directory, pattern + Extension);
}
