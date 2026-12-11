namespace AliquaLab.Application.Features.Ayuda.Models;

/// <summary>Configuración de la ayuda (sección <c>Help</c>). No contiene secretos.</summary>
public sealed class AyudaOptions
{
    public const string SectionName = "Help";

    /// <summary>
    /// Carpeta con los manuales PDF. Vacía = carpeta <c>Manuales</c> junto al ejecutable. Una ruta relativa se
    /// resuelve desde la carpeta del ejecutable.
    /// </summary>
    public string ManualsPath { get; set; } = string.Empty;
}

/// <summary>Un manual PDF encontrado en la carpeta configurada.</summary>
public sealed record ManualInfo(string Name, string FullPath, long SizeBytes);

/// <summary>Lo que muestra la pantalla de ayuda.</summary>
public sealed record AyudaInfo(string Version, string ManualsFolder, bool FolderExists, IReadOnlyList<ManualInfo> Manuals);
