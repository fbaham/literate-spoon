using System.Reflection;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Ayuda.Models;
using Microsoft.Extensions.Options;

namespace AliquaLab.Application.Features.Ayuda.Services;

public interface IAyudaService
{
    /// <summary>Versión de la aplicación y manuales PDF disponibles en la carpeta configurada.</summary>
    AyudaInfo GetInfo();

    /// <summary>Abre un manual con el visor predeterminado. Solo acepta archivos de la lista de <see cref="GetInfo"/>.</summary>
    void Open(string fullPath);
}

/// <summary>
/// Reglas de <c>Menu91_Ayuda</c>. A diferencia del legacy (un único <c>c:\neolab2.0\manual.PDF</c> fijo en el código
/// y un visor ActiveX de Acrobat), lista los PDF de una carpeta configurable y los abre con el visor del sistema; si
/// no hay manuales lo informa en lugar de mostrar un error. El legacy no mostraba versión ni datos de soporte en esta
/// pantalla (solo la versión en el título), por lo que no se inventan datos de contacto.
/// </summary>
public sealed class AyudaService(IOptions<AyudaOptions> options, IDocumentViewer viewer) : IAyudaService
{
    public const string DefaultFolderName = "Manuales";

    public AyudaInfo GetInfo()
    {
        var folder = ResolveFolder();
        var version = typeof(AyudaService).Assembly.GetName().Version?.ToString(3) ?? string.Empty;

        if (!Directory.Exists(folder))
        {
            return new AyudaInfo(version, folder, false, []);
        }

        IReadOnlyList<ManualInfo> manuals;
        try
        {
            manuals = new DirectoryInfo(folder)
                .EnumerateFiles("*.pdf", SearchOption.TopDirectoryOnly)
                .Where(file => string.Equals(file.Extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
                .Select(file => new ManualInfo(Path.GetFileNameWithoutExtension(file.Name), file.FullName, file.Length))
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            manuals = [];
        }

        return new AyudaInfo(version, folder, true, manuals);
    }

    public void Open(string fullPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);

        // Solo se abre lo que está dentro de la carpeta de manuales configurada.
        var folder = Path.TrimEndingDirectorySeparator(ResolveFolder());
        var file = Path.GetFullPath(fullPath);
        var parent = Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(file) ?? string.Empty);
        if (!string.Equals(parent, folder, StringComparison.OrdinalIgnoreCase))
        {
            throw new Common.Exceptions.ValidationException(
                [new Common.Exceptions.ValidationError(nameof(fullPath), "El manual no está en la carpeta de ayuda configurada.")]);
        }

        viewer.Open(file);
    }

    private string ResolveFolder()
    {
        var configured = options.Value.ManualsPath?.Trim();
        var path = string.IsNullOrEmpty(configured) ? DefaultFolderName : configured;

        return Path.GetFullPath(path, AppContext.BaseDirectory);
    }
}
