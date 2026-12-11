namespace AliquaLab.Infrastructure.Documents;

/// <summary>
/// Archivos temporales con datos sensibles, en <c>%LOCALAPPDATA%\AliquaLab\tmp</c> (privada del usuario). Cada
/// instancia de la aplicación usa su propia subcarpeta, protegida por un archivo <c>.lock</c> abierto mientras vive:
/// así al limpiar no se borran los documentos de otra instancia en ejecución. Lo que no se pueda borrar al salir
/// (p. ej. un PDF abierto en el visor) se borra en una limpieza posterior.
/// </summary>
public sealed class TemporaryDocumentStore : IDisposable
{
    private const string LockExtension = ".lock";

    private readonly object _sync = new();
    private readonly string _root;
    private FileStream? _lock;
    private string? _folder;

    public TemporaryDocumentStore()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AliquaLab",
            "tmp"))
    {
    }

    public TemporaryDocumentStore(string root)
    {
        _root = Path.GetFullPath(root);
    }

    /// <summary>Ruta para un archivo nuevo. El nombre es aleatorio para que nunca contenga datos de pacientes.</summary>
    public string CreatePath(string extension)
    {
        lock (_sync)
        {
            if (_folder is null)
            {
                Directory.CreateDirectory(_root);
                var folder = Path.Combine(_root, Guid.NewGuid().ToString("N"));

                // El bloqueo se crea antes que la carpeta: otra instancia nunca la ve sin proteger.
                _lock = new FileStream(folder + LockExtension, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                _folder = folder;
            }

            Directory.CreateDirectory(_folder);
            return Path.Combine(_folder, Guid.NewGuid().ToString("N") + extension);
        }
    }

    /// <summary>Borra las carpetas que quedaron de ejecuciones anteriores.</summary>
    public void DeleteOrphans()
    {
        TryDelete(() =>
        {
            if (!Directory.Exists(_root))
            {
                return;
            }

            foreach (var folder in Directory.GetDirectories(_root))
            {
                // Si el bloqueo no se puede borrar, la carpeta es de una instancia en ejecución.
                if (TryDelete(() => File.Delete(folder + LockExtension)))
                {
                    DeleteFolder(folder);
                }
            }
        });
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _lock?.Dispose();
            _lock = null;
            _folder = null;
        }

        // Incluye la carpeta propia, que ya no está bloqueada.
        DeleteOrphans();
    }

    /// <summary>Borra archivo por archivo: uno en uso no impide borrar los demás.</summary>
    private static void DeleteFolder(string folder)
    {
        TryDelete(() =>
        {
            foreach (var file in Directory.GetFiles(folder))
            {
                TryDelete(() => File.Delete(file));
            }

            Directory.Delete(folder);
        });
    }

    /// <summary>La limpieza nunca debe impedir que la aplicación arranque o se cierre.</summary>
    private static bool TryDelete(Action delete)
    {
        try
        {
            delete();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
