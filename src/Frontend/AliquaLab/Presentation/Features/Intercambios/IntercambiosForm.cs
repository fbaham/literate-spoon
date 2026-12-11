using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Intercambios;

/// <summary>
/// Intercambios (reemplaza <c>Menu33_Intercambios</c>): exportar definiciones a una carpeta e importar desde planillas.
/// </summary>
public class IntercambiosForm : FormBase
{
    // En el orden de CategoriaExportacion.
    private static readonly string[] ExportNames =
    [
        "Prestaciones", "Centros", "Elementos 2 y 3", "Elemento 4", "Elementos adicionales y complementarios",
        "Formatos de etiqueta",
    ];

    // En el orden de CategoriaImportacion, con la estructura que debe tener la hoja.
    private static readonly (string Name, string Layout)[] ImportKinds =
    [
        ("Prestaciones", "Columnas: A código de prestación (7 dígitos), B nombre."),
        ("Pacientes", "Columnas: B cédula, C nombre completo, D fono, E fecha de nacimiento, F edad, I dirección."),
        ("Elemento 2", "Columnas: A código, B nombre."),
        ("Elemento 7", "Columnas: A código, B nombre."),
    ];

    private readonly IIntercambioService _service;
    private readonly IFileDialogService _dialogs;

    private readonly CheckedListBox _categories;
    private readonly TextBox _exportFolder;
    private readonly Button _exportButton;
    private readonly ComboBox _kind;
    private readonly Label _layoutLabel;
    private readonly TextBox _importFile;
    private readonly Button _importButton;
    private readonly ListBox _log;
    private readonly Label _messageLabel;

    public IntercambiosForm(
        IIntercambioService service, IFileDialogService dialogs, ILogger<IntercambiosForm> logger)
        : base(logger)
    {
        _service = service;
        _dialogs = dialogs;

        SuspendLayout();
        Name = "IntercambiosForm";
        Text = "AliquaLab - Importación y Exportación de Definiciones";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 470);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var exportGroup = new GroupBox { Text = "Exportación", Bounds = new Rectangle(12, 8, 360, 270) };
        _categories = new CheckedListBox
        {
            Name = "_categories",
            CheckOnClick = true,
            Bounds = new Rectangle(12, 24, 336, 130),
        };
        _categories.Items.AddRange(ExportNames);
        var exportLabel = new Label { Text = "Carpeta de destino:", Bounds = new Rectangle(12, 164, 200, 18) };
        _exportFolder = new TextBox { Name = "_exportFolder", Bounds = new Rectangle(12, 186, 290, 23) };
        var folderButton = new Button { Text = "...", Bounds = new Rectangle(308, 184, 40, 27) };
        _exportButton = new Button { Name = "_exportButton", Text = "Exportar", Bounds = new Rectangle(258, 226, 90, 27) };
        exportGroup.Controls.AddRange([_categories, exportLabel, _exportFolder, folderButton, _exportButton]);

        var importGroup = new GroupBox { Text = "Importación desde Excel", Bounds = new Rectangle(388, 8, 360, 270) };
        _kind = new ComboBox
        {
            Name = "_kind",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(12, 24, 336, 23),
        };
        _kind.Items.AddRange([.. ImportKinds.Select(k => k.Name)]);
        _layoutLabel = new Label { Name = "_layoutLabel", Bounds = new Rectangle(12, 58, 336, 90) };
        var importLabel = new Label { Text = "Planilla (.xlsx, hoja Hoja1):", Bounds = new Rectangle(12, 164, 220, 18) };
        _importFile = new TextBox { Name = "_importFile", Bounds = new Rectangle(12, 186, 290, 23) };
        var fileButton = new Button { Text = "...", Bounds = new Rectangle(308, 184, 40, 27) };
        _importButton = new Button { Name = "_importButton", Text = "Importar", Bounds = new Rectangle(258, 226, 90, 27) };
        importGroup.Controls.AddRange([_kind, _layoutLabel, importLabel, _importFile, fileButton, _importButton]);

        _log = new ListBox { Name = "_log", Bounds = new Rectangle(12, 290, 736, 124) };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 422, 736, 40) };

        Controls.AddRange([exportGroup, importGroup, _log, _messageLabel]);

        _kind.SelectedIndexChanged += (_, _) => _layoutLabel.Text = ImportKinds[_kind.SelectedIndex].Layout;
        _kind.SelectedIndex = 0;
        folderButton.Click += (_, _) =>
        {
            if (_dialogs.SelectFolder(this, _exportFolder.Text) is { } folder)
            {
                _exportFolder.Text = folder;
            }
        };
        fileButton.Click += (_, _) =>
        {
            if (_dialogs.OpenFile(this, FileTypeFilter.Excel) is { } file)
            {
                _importFile.Text = file;
            }
        };
        _exportButton.Click += async (_, _) => await ExportAsync();
        _importButton.Click += async (_, _) => await ImportAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void OnBusyChanged(bool busy)
    {
        UpdateButtons();
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected virtual bool Confirm(string question)
    {
        return MessageBox.Show(
            this, question, "AliquaLab", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        _exportButton.Enabled = !IsBusy;
        _importButton.Enabled = !IsBusy && _service.CanImport;
    }

    private async Task ExportAsync()
    {
        var categories = _categories.CheckedIndices.Cast<int>().Select(i => (CategoriaExportacion)i).ToList();
        var folder = _exportFolder.Text.Trim();

        if (categories.Count > 0
            && !Confirm("¿Exportar las definiciones marcadas? Se reemplazan los archivos .lab de la carpeta."))
        {
            return;
        }

        _log.Items.Clear();

        await RunAsync(async token =>
        {
            var files = await _service.ExportAsync(categories, folder, token);
            token.ThrowIfCancellationRequested();

            foreach (var file in files)
            {
                _log.Items.Add($"{file} exportado");
            }

            ShowMessage($"Archivos exportados: {files.Count}.");
        });
    }

    private async Task ImportAsync()
    {
        var kind = (CategoriaImportacion)_kind.SelectedIndex;
        var file = _importFile.Text.Trim();

        if (!Confirm($"¿Importar {ImportKinds[_kind.SelectedIndex].Name} desde la planilla? Lo existente no cambia."))
        {
            return;
        }

        _log.Items.Clear();

        await RunAsync(async token =>
        {
            var result = await _service.ImportAsync(kind, file, token);
            token.ThrowIfCancellationRequested();

            foreach (var row in result.Invalidos)
            {
                _log.Items.Add($"Fila {row}: datos no válidos");
            }

            ShowMessage(
                $"Incorporados: {result.Incorporados}. Ya existían: {result.Existentes}. "
                + $"Filas no válidas: {result.Invalidos.Count}.");
        });
    }
}
