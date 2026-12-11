namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>Tipo de archivo que se puede elegir.</summary>
public sealed record FileTypeFilter(string Description, string Pattern)
{
    public static FileTypeFilter Excel { get; } = new("Libros de Excel", "*.xlsx");

    /// <summary>Archivos propios de Neolab (respaldos).</summary>
    public static FileTypeFilter Lab { get; } = new("Archivos de laboratorio", "*.lab");

    public static FileTypeFilter Text { get; } = new("Archivos de texto", "*.txt");

    public static FileTypeFilter Images { get; } = new("Imágenes", "*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tif;*.tiff");
}

/// <summary>Selección de archivos y carpetas con los diálogos de Windows (reemplaza <c>Ventana_Archivos</c>).</summary>
public interface IFileDialogService
{
    /// <summary>Ruta completa del archivo existente elegido, o <c>null</c> si se canceló.</summary>
    string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null);

    /// <summary>Ruta completa de la carpeta elegida, o <c>null</c> si se canceló.</summary>
    string? SelectFolder(IWin32Window? owner, string? initialDirectory = null);
}
