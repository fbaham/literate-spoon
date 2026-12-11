using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Parametrizacion;

/// <summary>Imágenes propias (reemplaza <c>Ventana_ImagenesPropias</c>): vista previa, uso y eliminación.</summary>
public class ImagenesDialog : DialogBase
{
    private readonly IParametrizacionSistemaService _parameters;
    private readonly DataGridView _grid;
    private readonly PictureBox _preview;
    private readonly Label _usageLabel;
    private readonly Button _deleteButton;
    private readonly Label _messageLabel;
    private bool _canDelete;
    private bool _filling;

    public ImagenesDialog(IParametrizacionSistemaService parameters, ILogger<ImagenesDialog> logger)
        : base(logger)
    {
        _parameters = parameters;

        SuspendLayout();
        Name = "ImagenesDialog";
        Text = "Imágenes propias";
        ClientSize = new Size(640, 420);

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 12, 320, 360),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "N°", FillWeight = 35 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tipo", FillWeight = 50 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descripción", FillWeight = 140 });
        _preview = new PictureBox
        {
            Name = "_preview",
            Bounds = new Rectangle(344, 12, 284, 230),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle,
        };
        _usageLabel = new Label { Name = "_usageLabel", Bounds = new Rectangle(344, 250, 284, 82) };
        _deleteButton = new Button { Name = "_deleteButton", Text = "Eliminar", Bounds = new Rectangle(344, 345, 90, 27), Enabled = false };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 382, 500, 34) };
        var close = new Button { Name = "_closeButton", Text = "Cerrar", Bounds = new Rectangle(538, 385, 90, 27), DialogResult = DialogResult.Cancel };
        close.Click += (_, _) => Close();
        CancelButton = close;
        Controls.AddRange([_grid, _preview, _usageLabel, _deleteButton, _messageLabel, close]);

        _grid.SelectionChanged += async (_, _) =>
        {
            if (!_filling)
            {
                await RunAsync(ShowSelectedAsync);
            }
        };
        _deleteButton.Click += async (_, _) => await DeleteAsync();

        ResumeLayout(false);
        PerformLayout();
    }

    private ImagenPropia? Selected =>
        _grid.SelectedRows.Count > 0 ? (ImagenPropia?)_grid.SelectedRows[0].Tag : null;

    /// <summary>Pregunta antes de eliminar; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await ReloadAsync(cancellationToken);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _grid.Enabled = !busy;
        _deleteButton.Enabled = !busy && _canDelete;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _preview.Image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static string Describe(UsoImagen usage)
    {
        if (!usage.EnUso)
        {
            return "La imagen no está en uso.";
        }

        var lines = new List<string> { "En uso; no se puede eliminar." };

        if (usage.Formatos.Count > 0)
        {
            lines.Add("Formatos de informe: " + string.Join(", ", usage.Formatos));
        }

        if (usage.Usuarios.Count > 0)
        {
            lines.Add("Firma de: " + string.Join(", ", usage.Usuarios));
        }

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>Copia de la imagen, independiente de los bytes; <c>null</c> si no se puede leer.</summary>
    private static Image? Decode(byte[] content)
    {
        if (content.Length == 0)
        {
            return null;
        }

        try
        {
            using var stream = new MemoryStream(content);
            using var image = Image.FromStream(stream);

            return new Bitmap(image);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        var images = await _parameters.GetImagesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _grid.Rows.Clear();

        foreach (var image in images)
        {
            var index = _grid.Rows.Add(image.Id, image.Tipo, image.Descripcion);
            _grid.Rows[index].Tag = image;
        }

        _filling = false;
        await ShowSelectedAsync(cancellationToken);
    }

    private async Task ShowSelectedAsync(CancellationToken cancellationToken)
    {
        _canDelete = false;
        _preview.Image?.Dispose();
        _preview.Image = null;
        _usageLabel.Text = string.Empty;

        if (Selected is not { } selected)
        {
            return;
        }

        var content = await _parameters.GetImageContentAsync(selected.Id, cancellationToken);
        var usage = await _parameters.GetImageUsageAsync(selected.Id, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _preview.Image = Decode(content);
        _usageLabel.Text = Describe(usage)
            + (_preview.Image is null ? Environment.NewLine + "Sin vista previa." : string.Empty);
        _canDelete = !usage.EnUso;
    }

    private async Task DeleteAsync()
    {
        if (Selected is not { } selected || !Confirm(
            "Eliminar imagen", $"Se eliminará la imagen {selected.Id}. No se puede deshacer. ¿Continuar?"))
        {
            return;
        }

        _messageLabel.Text = string.Empty;

        await RunAsync(async cancellationToken =>
        {
            await _parameters.DeleteImageAsync(selected.Id, cancellationToken);
            await ReloadAsync(cancellationToken);
            _messageLabel.ForeColor = SystemColors.ControlText;
            _messageLabel.Text = "Imagen eliminada.";
        });
    }
}
