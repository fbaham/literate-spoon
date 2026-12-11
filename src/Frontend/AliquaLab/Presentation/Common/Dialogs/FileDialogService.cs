namespace AliquaLab.Presentation.Common.Dialogs;

public class FileDialogService : IFileDialogService
{
    public const string OpenFileTitle = "AliquaLab - Seleccionar archivo";
    public const string SelectFolderTitle = "AliquaLab - Seleccionar carpeta";

    public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null)
    {
        using var dialog = new OpenFileDialog
        {
            Title = OpenFileTitle,
            Filter = $"{filter.Description} ({filter.Pattern})|{filter.Pattern}",
            InitialDirectory = initialDirectory ?? string.Empty,
            CheckFileExists = true,
            RestoreDirectory = true,
        };

        return Show(dialog, owner) == DialogResult.OK ? dialog.FileName : null;
    }

    public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = SelectFolderTitle,
            UseDescriptionForTitle = true,
            InitialDirectory = initialDirectory ?? string.Empty,
        };

        return Show(dialog, owner) == DialogResult.OK ? dialog.SelectedPath : null;
    }

    /// <summary>Punto de sustitución para las pruebas.</summary>
    protected virtual DialogResult Show(CommonDialog dialog, IWin32Window? owner)
    {
        return dialog.ShowDialog(owner);
    }
}
