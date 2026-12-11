using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Intercambios;

/// <summary>
/// Transferencias (reemplaza <c>Menu31_Transferencias</c>): exportar órdenes a <c>ordenes.txt</c> e incorporar ese
/// archivo.
/// </summary>
public class TransferenciasForm : FormBase
{
    private readonly ITransferenciaService _service;
    private readonly IFileDialogService _dialogs;

    private readonly DateTimePicker _from;
    private readonly DateTimePicker _to;
    private readonly TextBox _numberFrom;
    private readonly TextBox _numberTo;
    private readonly ComboBox _center;
    private readonly Button _applyButton;
    private readonly DataGridView _grid;
    private readonly TextBox _exportFolder;
    private readonly Button _exportFolderButton;
    private readonly Button _exportButton;
    private readonly TextBox _importFolder;
    private readonly Button _importFolderButton;
    private readonly Button _importButton;
    private readonly ListBox _rejected;
    private readonly Label _messageLabel;

    private IReadOnlyList<OrdenTransferible> _orders = [];

    public TransferenciasForm(
        ITransferenciaService service,
        IFileDialogService dialogs,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<TransferenciasForm> logger)
        : base(logger)
    {
        _service = service;
        _dialogs = dialogs;

        SuspendLayout();
        Name = "TransferenciasForm";
        Text = "AliquaLab - Transferencias de Datos";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(800, 600);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var today = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue);
        var dateLabel = new Label { Text = "Atención desde / hasta:", Bounds = new Rectangle(12, 15, 140, 20) };
        _from = new DateTimePicker
        {
            Name = "_from",
            Format = DateTimePickerFormat.Short,
            Value = today,
            Bounds = new Rectangle(156, 12, 110, 23),
        };
        _to = new DateTimePicker
        {
            Name = "_to",
            Format = DateTimePickerFormat.Short,
            Value = today,
            Bounds = new Rectangle(272, 12, 110, 23),
        };
        var numberLabel = new Label { Text = "N° de orden:", Bounds = new Rectangle(398, 15, 80, 20) };
        _numberFrom = new TextBox
        {
            Name = "_numberFrom",
            MaxLength = 12,
            PlaceholderText = "Desde",
            Bounds = new Rectangle(480, 12, 80, 23),
        };
        _numberTo = new TextBox
        {
            Name = "_numberTo",
            MaxLength = 12,
            PlaceholderText = "Hasta",
            Bounds = new Rectangle(566, 12, 80, 23),
        };
        var centerLabel = new Label { Text = "Centro:", Bounds = new Rectangle(12, 47, 60, 20) };
        _center = new ComboBox
        {
            Name = "_center",
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(LookupItem.Name),
            Bounds = new Rectangle(156, 44, 226, 23),
        };
        _applyButton = new Button { Name = "_applyButton", Text = "Aplicar", Bounds = new Rectangle(698, 10, 90, 27) };

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 76, 776, 280),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        };
        AddColumn("Fecha", 90);
        AddColumn("Orden", 80);
        AddColumn("Paciente", 480);
        AddColumn("Exámenes", 90);

        var exportLabel = new Label { Text = "Carpeta de destino:", Bounds = new Rectangle(12, 369, 130, 20) };
        _exportFolder = new TextBox { Name = "_exportFolder", Bounds = new Rectangle(144, 366, 500, 23) };
        _exportFolderButton = new Button { Text = "...", Bounds = new Rectangle(650, 364, 40, 27) };
        _exportButton = new Button { Name = "_exportButton", Text = "Exportar", Bounds = new Rectangle(698, 364, 90, 27) };
        var importLabel = new Label { Text = "Carpeta de origen:", Bounds = new Rectangle(12, 405, 130, 20) };
        _importFolder = new TextBox { Name = "_importFolder", Bounds = new Rectangle(144, 402, 500, 23) };
        _importFolderButton = new Button { Text = "...", Bounds = new Rectangle(650, 400, 40, 27) };
        _importButton = new Button { Name = "_importButton", Text = "Importar", Bounds = new Rectangle(698, 400, 90, 27) };
        _rejected = new ListBox
        {
            Name = "_rejected",
            HorizontalScrollbar = true,
            Bounds = new Rectangle(12, 436, 776, 94),
        };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 540, 776, 48) };

        Controls.AddRange(
        [
            dateLabel, _from, _to, numberLabel, _numberFrom, _numberTo, centerLabel, _center, _applyButton, _grid,
            exportLabel, _exportFolder, _exportFolderButton, _exportButton, importLabel, _importFolder,
            _importFolderButton, _importButton, _rejected, _messageLabel,
        ]);

        _applyButton.Click += async (_, _) => await ApplyAsync();
        _exportButton.Click += async (_, _) => await ExportAsync();
        _importButton.Click += async (_, _) => await ImportAsync();
        _exportFolderButton.Click += (_, _) => SelectFolder(_exportFolder);
        _importFolderButton.Click += (_, _) => SelectFolder(_importFolder);

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var centers = await _service.GetCentersAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _center.Items.Clear();
        _center.Items.Add(new LookupItem(string.Empty, "Todos"));

        foreach (var center in centers)
        {
            _center.Items.Add(center);
        }

        _center.SelectedIndex = 0;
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

    private void AddColumn(string header, int width)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        _applyButton.Enabled = !IsBusy;
        _exportButton.Enabled = !IsBusy && _orders.Count > 0;
        _importButton.Enabled = !IsBusy;
    }

    private void SelectFolder(TextBox target)
    {
        if (_dialogs.SelectFolder(this, target.Text) is { } folder)
        {
            target.Text = folder;
        }
    }

    private async Task ApplyAsync()
    {
        long? Number(TextBox box) =>
            long.TryParse(box.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : null;

        if ((_numberFrom.Text.Trim().Length > 0 && Number(_numberFrom) is null)
            || (_numberTo.Text.Trim().Length > 0 && Number(_numberTo) is null))
        {
            ShowError("El número de orden no es válido.");
            return;
        }

        var filter = new TransferenciaFiltro(
            DateOnly.FromDateTime(_from.Value),
            DateOnly.FromDateTime(_to.Value),
            Number(_numberFrom),
            Number(_numberTo),
            (_center.SelectedItem as LookupItem)?.Code);

        await RunAsync(async token =>
        {
            var orders = await _service.ListAsync(filter, token);
            token.ThrowIfCancellationRequested();
            _orders = orders;
            _grid.Rows.Clear();

            foreach (var order in orders)
            {
                _grid.Rows.Add(order.Fecha, order.Numero, order.Paciente, order.Examenes);
            }

            ShowMessage($"Órdenes seleccionadas: {orders.Count}.");
        });
        UpdateButtons();
    }

    private async Task ExportAsync()
    {
        var folder = _exportFolder.Text.Trim();

        if (!Confirm($"¿Exportar {_orders.Count} órdenes? Se reemplaza el archivo ordenes.txt de la carpeta."))
        {
            return;
        }

        await RunAsync(async token =>
        {
            var count = await _service.ExportAsync(_orders, folder, token);
            ShowMessage($"Órdenes exportadas: {count}.");
        });
    }

    private async Task ImportAsync()
    {
        var folder = _importFolder.Text.Trim();

        if (!Confirm("¿Incorporar las órdenes del archivo ordenes.txt? Las que ya existen no se modifican."))
        {
            return;
        }

        _rejected.Items.Clear();

        await RunAsync(async token =>
        {
            var result = await _service.ImportAsync(folder, token);
            token.ThrowIfCancellationRequested();

            foreach (var reason in result.Rechazadas)
            {
                _rejected.Items.Add(reason);
            }

            ShowMessage(
                $"Órdenes importadas: {result.Importadas}. Ya existían: {result.Existentes}. "
                + $"Rechazadas: {result.Rechazadas.Count}.");
        });
    }
}
