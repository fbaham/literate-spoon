using System.ComponentModel;
using System.Diagnostics;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Documents;

/// <summary>Abre un PDF con el visor predeterminado de Windows (no requiere Acrobat).</summary>
public sealed class ShellDocumentViewer : IDocumentViewer
{
    private readonly Action<ProcessStartInfo> _start;

    public ShellDocumentViewer()
        : this(info => Process.Start(info)?.Dispose())
    {
    }

    /// <summary>Permite probar sin abrir el visor real.</summary>
    public ShellDocumentViewer(Action<ProcessStartInfo> start)
    {
        _start = start;
    }

    public void Open(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        // ShellExecute ejecuta cualquier cosa: solo se le pasa la ruta completa de un archivo .pdf que exista.
        var fullPath = Path.GetFullPath(path);

        if (!string.Equals(Path.GetExtension(fullPath), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException([new ValidationError(nameof(path), "Solo se pueden abrir documentos PDF.")]);
        }

        if (!File.Exists(fullPath))
        {
            throw new NotFoundException($"No se encontró el archivo \"{Path.GetFileName(fullPath)}\".");
        }

        try
        {
            _start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
        }
        catch (Win32Exception ex)
        {
            throw new ConflictException("No se pudo abrir el PDF. Verifique que haya un visor de PDF instalado.", ex);
        }
    }
}
