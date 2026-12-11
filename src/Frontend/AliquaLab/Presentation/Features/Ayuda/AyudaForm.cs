using AliquaLab.Application.Features.Ayuda.Models;
using AliquaLab.Application.Features.Ayuda.Services;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Ayuda;

/// <summary>
/// Ayuda (reemplaza <c>Menu91_Ayuda</c>): lista los manuales PDF de la carpeta configurada y los abre con el visor
/// predeterminado de Windows. Muestra la versión de la aplicación. No hay manuales embebidos.
/// </summary>
public class AyudaForm : FormBase
{
    private readonly IAyudaService _service;

    private readonly Label _versionLabel;
    private readonly Label _folderLabel;
    private readonly ListBox _manuals;
    private readonly Button _openButton;
    private readonly Label _messageLabel;

    public AyudaForm(IAyudaService service, ILogger<AyudaForm> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "AyudaForm";
        Text = "AliquaLab - Ayuda";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(560, 380);
        MinimumSize = new Size(480, 320);
        StartPosition = FormStartPosition.CenterParent;

        _versionLabel = new Label { Name = "_versionLabel", AutoSize = true, Location = new Point(12, 12) };
        _folderLabel = new Label
        {
            Name = "_folderLabel",
            Bounds = new Rectangle(12, 36, 536, 36),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };
        var title = new Label { Text = "Manuales disponibles", AutoSize = true, Location = new Point(12, 80) };
        _manuals = new ListBox
        {
            Name = "_manuals",
            Bounds = new Rectangle(12, 100, 536, 220),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            DisplayMember = nameof(ManualItem.Text),
        };
        _openButton = new Button
        {
            Name = "_openButton",
            Text = "Abrir",
            Bounds = new Rectangle(458, 328, 90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Enabled = false,
        };
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 330, 436, 40),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        _manuals.SelectedIndexChanged += (_, _) => UpdateButtons();
        _manuals.DoubleClick += (_, _) => OpenSelected();
        _openButton.Click += (_, _) => OpenSelected();

        Controls.AddRange([_versionLabel, _folderLabel, title, _manuals, _openButton, _messageLabel]);
        AcceptButton = _openButton;
        ResumeLayout(performLayout: false);
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var info = await Task.Run(_service.GetInfo, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _versionLabel.Text = $"AliquaLab versión {info.Version}";
        _folderLabel.Text = $"Carpeta de manuales: {info.ManualsFolder}";
        _manuals.Items.Clear();
        foreach (var manual in info.Manuals)
        {
            _manuals.Items.Add(new ManualItem(manual));
        }

        if (_manuals.Items.Count > 0)
        {
            _manuals.SelectedIndex = 0;
        }
        else
        {
            ShowError(info.FolderExists
                ? "No hay manuales PDF en la carpeta de ayuda."
                : "No existe la carpeta de manuales. Configure Help:ManualsPath o copie los manuales PDF a esa carpeta.");
        }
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

    private void UpdateButtons()
    {
        _openButton.Enabled = !IsBusy && _manuals.SelectedItem is not null;
    }

    private void OpenSelected()
    {
        if (_manuals.SelectedItem is not ManualItem item)
        {
            return;
        }

        try
        {
            _service.Open(item.Manual.FullPath);
            _messageLabel.ForeColor = SystemColors.ControlText;
            _messageLabel.Text = string.Empty;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ShowError(DescribeError(ex));
        }
    }

    private sealed record ManualItem(ManualInfo Manual)
    {
        public string Text => $"{Manual.Name}  ({Manual.SizeBytes / 1024} KB)";
    }
}
