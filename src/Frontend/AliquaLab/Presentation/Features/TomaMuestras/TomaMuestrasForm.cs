using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.TomaMuestras;

/// <summary>
/// Toma de muestras (reemplaza <c>Menu21_TomadeMuestras</c>): leer las etiquetas de los tubos de un paciente y
/// registrar la fecha y hora de la toma.
/// </summary>
public class TomaMuestrasForm : FormBase
{
    private const string Taken = "tomando";

    private readonly ITomaMuestrasService _service;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;

    private readonly DateTimePicker _attentionDate;
    private readonly TextBox _barcodeText;
    private readonly Label _orderLabel;
    private readonly Label _patientLabel;
    private readonly Label _detailLabel;
    private readonly DataGridView _samplesGrid;
    private readonly DataGridView _examsGrid;
    private readonly TextBox _noteText;
    private readonly DateTimePicker _takenDate;
    private readonly DateTimePicker _takenTime;
    private readonly Button _saveButton;
    private readonly Button _cancelButton;
    private readonly Label _messageLabel;

    private TomaOrdenDto? _order;

    public TomaMuestrasForm(
        ITomaMuestrasService service,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<TomaMuestrasForm> logger)
        : base(logger)
    {
        _service = service;
        _timeProvider = timeProvider;
        _calendar = calendar;

        SuspendLayout();
        Name = "TomaMuestrasForm";
        Text = "AliquaLab - Toma de Muestras";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var attentionLabel = new Label { Text = "Fecha de atención:", Bounds = new Rectangle(12, 15, 110, 20) };
        _attentionDate = new DateTimePicker
        {
            Name = "_attentionDate",
            Format = DateTimePickerFormat.Short,
            Value = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue),
            Bounds = new Rectangle(124, 12, 120, 23),
        };
        var barcodeLabel = new Label { Text = "Código de barras:", Bounds = new Rectangle(266, 15, 105, 20) };
        _barcodeText = new TextBox { Name = "_barcodeText", MaxLength = 20, Bounds = new Rectangle(372, 12, 200, 23) };

        _orderLabel = new Label { Name = "_orderLabel", Bounds = new Rectangle(12, 46, 836, 20) };
        _patientLabel = new Label
        {
            Name = "_patientLabel",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Bounds = new Rectangle(12, 68, 836, 24),
        };
        _detailLabel = new Label { Name = "_detailLabel", Bounds = new Rectangle(12, 94, 836, 52) };

        var samplesLabel = new Label { Text = "Muestras", Bounds = new Rectangle(12, 150, 200, 18) };
        _samplesGrid = CreateGrid("_samplesGrid", new Rectangle(12, 170, 420, 230));
        AddColumn(_samplesGrid, "Código de barras", 110);
        AddColumn(_samplesGrid, "Contenido", 205);
        AddColumn(_samplesGrid, "Estado", 80);
        var examsLabel = new Label { Text = "Exámenes", Bounds = new Rectangle(444, 150, 200, 18) };
        _examsGrid = CreateGrid("_examsGrid", new Rectangle(444, 170, 404, 230));
        AddColumn(_examsGrid, "#", 35);
        AddColumn(_examsGrid, "Examen", 210);
        AddColumn(_examsGrid, "Sección", 135);

        var noteLabel = new Label { Text = "Observación:", Bounds = new Rectangle(12, 413, 90, 20) };
        _noteText = new TextBox { Name = "_noteText", ReadOnly = true, Bounds = new Rectangle(108, 410, 740, 23) };

        var takenLabel = new Label { Text = "Toma:", Bounds = new Rectangle(12, 449, 90, 20) };
        _takenDate = new DateTimePicker
        {
            Name = "_takenDate",
            Format = DateTimePickerFormat.Short,
            Bounds = new Rectangle(108, 446, 120, 23),
        };
        _takenTime = new DateTimePicker
        {
            Name = "_takenTime",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Bounds = new Rectangle(236, 446, 70, 23),
        };
        _saveButton = new Button { Name = "_saveButton", Text = "Grabar", Bounds = new Rectangle(662, 444, 90, 27) };
        _cancelButton = new Button { Name = "_cancelButton", Text = "Cancelar", Bounds = new Rectangle(758, 444, 90, 27) };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 484, 836, 60) };

        Controls.AddRange(
        [
            attentionLabel, _attentionDate, barcodeLabel, _barcodeText, _orderLabel, _patientLabel, _detailLabel,
            samplesLabel, _samplesGrid, examsLabel, _examsGrid, noteLabel, _noteText, takenLabel, _takenDate,
            _takenTime, _saveButton, _cancelButton, _messageLabel,
        ]);

        // El lector de códigos termina cada lectura con Enter.
        _barcodeText.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ReadBarcodeAsync();
            }
        };
        _saveButton.Click += async (_, _) => await SaveAsync();
        _cancelButton.Click += (_, _) =>
        {
            Clear();
            ShowMessage(string.Empty);
            _barcodeText.Focus();
        };

        Clear();
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>
    /// Lee el código escrito: si no hay orden en pantalla la busca; luego marca la muestra. Un código de otra orden no
    /// cambia la que está en pantalla.
    /// </summary>
    protected async Task ReadBarcodeAsync()
    {
        var code = _barcodeText.Text.Trim();

        if (code.Length == 0 || IsBusy)
        {
            return;
        }

        _barcodeText.Clear();

        await RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);

            if (_order is null)
            {
                var order = await _service.FindByBarcodeAsync(
                    code, DateOnly.FromDateTime(_attentionDate.Value), cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                Display(order);
            }

            if (!Mark(code))
            {
                ShowError("Este código no corresponde a las muestras de la orden en pantalla.");
            }
        });

        if (!IsDisposed)
        {
            _barcodeText.Focus();
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _barcodeText.Focus();
    }

    protected override void OnBusyChanged(bool busy)
    {
        _barcodeText.ReadOnly = busy;
        UpdateButtons();
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static DataGridView CreateGrid(string name, Rectangle bounds)
    {
        return new DataGridView
        {
            Name = name,
            Bounds = bounds,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        };
    }

    private static void AddColumn(DataGridView grid, string header, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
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

    private bool Mark(string code)
    {
        foreach (DataGridViewRow row in _samplesGrid.Rows)
        {
            if (string.Equals((string?)row.Cells[0].Value, code, StringComparison.OrdinalIgnoreCase))
            {
                row.Cells[2].Value = Taken;
                return true;
            }
        }

        return false;
    }

    private void Display(TomaOrdenDto order)
    {
        _order = order;

        var culture = CultureInfo.InvariantCulture;
        var registered = order.TomaRegistrada is { } taken
            ? "   Toma ya registrada: " + taken.ToString("dd.MM.yyyy HH:mm", culture)
            : string.Empty;
        _orderLabel.Text = $"Orden N° {order.Numero}   Atención: {order.FechaAtencion.ToString("dd.MM.yyyy", culture)}"
            + (order.Urgente ? "   URGENTE" : string.Empty) + registered;
        _patientLabel.Text = order.Paciente;
        _detailLabel.Text = $"{order.Documento}   {order.Sexo}   {order.Edad}" + Environment.NewLine
            + string.Join("   ", order.Datos.Select(d => $"{d.Etiqueta}: {d.Valor}"));
        _noteText.Text = order.Observacion;

        foreach (var sample in order.Muestras)
        {
            _samplesGrid.Rows.Add(sample.CodigoBarras, sample.Contenido, string.Empty);
        }

        foreach (var exam in order.Examenes)
        {
            _examsGrid.Rows.Add(exam.Linea, exam.Nombre, exam.Seccion);
        }

        var now = _calendar.ToClinicalTime(_timeProvider.GetUtcNow()).DateTime;
        _takenDate.Value = now.Date;
        _takenTime.Value = now;
        UpdateButtons();
    }

    private void Clear()
    {
        _order = null;
        _orderLabel.Text = "Lea la etiqueta de una muestra.";
        _patientLabel.Text = string.Empty;
        _detailLabel.Text = string.Empty;
        _noteText.Clear();
        _samplesGrid.Rows.Clear();
        _examsGrid.Rows.Clear();
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var ready = _order is not null && !IsBusy;
        _saveButton.Enabled = ready;
        _cancelButton.Enabled = ready;
        _takenDate.Enabled = ready;
        _takenTime.Enabled = ready;
        _attentionDate.Enabled = _order is null && !IsBusy;
    }

    private async Task SaveAsync()
    {
        if (_order is not { } order)
        {
            return;
        }

        var taken = _takenDate.Value.Date + new TimeSpan(_takenTime.Value.Hour, _takenTime.Value.Minute, 0);

        await RunAsync(async cancellationToken =>
        {
            await _service.RegisterAsync(new RegistroTomaInput(order.Unico, taken), cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Clear();
            ShowMessage($"Toma de muestra de la orden N° {order.Numero} grabada.");
        });

        if (!IsDisposed)
        {
            _barcodeText.Focus();
        }
    }
}
