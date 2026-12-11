using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Cotizaciones.Dtos;
using AliquaLab.Application.Features.Cotizaciones.Services;
using AliquaLab.Application.Features.Cotizaciones.Validation;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Pacientes;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Cotizaciones;

/// <summary>
/// Cotizaciones (reemplaza <c>Menu12_Cotizaciones</c>): armar un presupuesto para un paciente, grabarlo, y ver en PDF
/// o anular los emitidos.
/// </summary>
public class CotizacionesForm : FormBase
{
    private readonly ICotizacionService _quotes;
    private readonly IDocumentViewer _viewer;
    private readonly IFormFactory _forms;
    private readonly bool _canCreate;
    private readonly bool _canAnnul;

    private readonly TabControl _tabs;
    private readonly Button _patientButton;
    private readonly Label _patientLabel;
    private readonly FlowLayoutPanel _conditions;
    private readonly ComboBox _listCombo;
    private readonly ComboBox _examCombo;
    private readonly Button _addButton;
    private readonly Button _removeButton;
    private readonly DataGridView _linesGrid;
    private readonly TextBox _noteText;
    private readonly Label _totalLabel;
    private readonly Button _saveButton;
    private readonly DateTimePicker _fromDate;
    private readonly DateTimePicker _toDate;
    private readonly Button _searchButton;
    private readonly DataGridView _quotesGrid;
    private readonly Button _pdfButton;
    private readonly Button _annulButton;
    private readonly Label _messageLabel;

    private readonly List<string> _exams = [];
    private PacienteListItemDto? _patient;
    private bool _ready;

    public CotizacionesForm(
        ICotizacionService quotes,
        IDocumentViewer viewer,
        IAuthorizationService authorization,
        IFormFactory forms,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<CotizacionesForm> logger)
        : base(logger)
    {
        _quotes = quotes;
        _viewer = viewer;
        _forms = forms;
        _canCreate = authorization.HasPermission(Permission.CotizacionesIngreso);
        _canAnnul = authorization.HasPermission(Permission.CotizacionesEliminacion);

        SuspendLayout();
        Name = "CotizacionesForm";
        Text = "AliquaLab - Cotizaciones";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(860, 600);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _tabs = new TabControl { Name = "_tabs", Bounds = new Rectangle(8, 8, 844, 530) };
        var newPage = new TabPage("Nuevo presupuesto");
        var issuedPage = new TabPage("Emitidos");
        _tabs.TabPages.AddRange([newPage, issuedPage]);

        _patientButton = CreateButton("_patientButton", "Paciente...", 8, 10);
        _patientLabel = new Label
        {
            Name = "_patientLabel",
            Text = "Sin paciente",
            Bounds = new Rectangle(108, 15, 720, 20),
        };
        _conditions = new FlowLayoutPanel
        {
            Name = "_conditions",
            Bounds = new Rectangle(8, 44, 820, 84),
            AutoScroll = true,
        };
        var listLabel = new Label { Text = "Lista de precios:", Bounds = new Rectangle(8, 137, 100, 20) };
        _listCombo = CreateCombo("_listCombo", new Rectangle(108, 134, 260, 23));
        var examLabel = new Label { Text = "Examen:", Bounds = new Rectangle(8, 171, 100, 20) };
        _examCombo = CreateCombo("_examCombo", new Rectangle(108, 168, 520, 23));
        _addButton = CreateButton("_addButton", "Agregar", 636, 166);
        _removeButton = CreateButton("_removeButton", "Quitar", 732, 166);
        _linesGrid = CreateGrid("_linesGrid", new Rectangle(8, 200, 820, 230));
        AddColumn(_linesGrid, "Código", 100);
        AddColumn(_linesGrid, "Examen", 560);
        AddColumn(_linesGrid, "Valor", 130, alignRight: true);
        var noteLabel = new Label { Text = "Observación:", Bounds = new Rectangle(8, 442, 100, 20) };
        _noteText = new TextBox
        {
            Name = "_noteText",
            MaxLength = CotizacionInputValidator.MaxObservation,
            Bounds = new Rectangle(108, 439, 520, 23),
        };
        _totalLabel = new Label
        {
            Name = "_totalLabel",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            Bounds = new Rectangle(636, 438, 192, 25),
        };
        _saveButton = CreateButton("_saveButton", "Grabar", 738, 470);
        newPage.Controls.AddRange(
        [
            _patientButton, _patientLabel, _conditions, listLabel, _listCombo, examLabel, _examCombo, _addButton,
            _removeButton, _linesGrid, noteLabel, _noteText, _totalLabel, _saveButton,
        ]);

        var today = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue);
        var fromLabel = new Label { Text = "Desde:", Bounds = new Rectangle(8, 15, 50, 20) };
        _fromDate = CreateDate("_fromDate", today.AddDays(-30), 60);
        var toLabel = new Label { Text = "Hasta:", Bounds = new Rectangle(190, 15, 45, 20) };
        _toDate = CreateDate("_toDate", today, 238);
        _searchButton = CreateButton("_searchButton", "Buscar", 372, 10);
        _quotesGrid = CreateGrid("_quotesGrid", new Rectangle(8, 44, 820, 418));
        AddColumn(_quotesGrid, "Número", 90, alignRight: true);
        AddColumn(_quotesGrid, "Fecha", 130);
        AddColumn(_quotesGrid, "Documento", 150);
        AddColumn(_quotesGrid, "Exámenes", 90, alignRight: true);
        AddColumn(_quotesGrid, "Total", 150, alignRight: true);
        AddColumn(_quotesGrid, "Estado", 170);
        _pdfButton = CreateButton("_pdfButton", "Ver PDF", 8, 470);
        _annulButton = CreateButton("_annulButton", "Anular", 104, 470);
        issuedPage.Controls.AddRange(
            [fromLabel, _fromDate, toLabel, _toDate, _searchButton, _quotesGrid, _pdfButton, _annulButton]);

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 544, 836, 48) };
        Controls.AddRange([_tabs, _messageLabel]);

        _patientButton.Click += (_, _) => ChoosePatient();
        _listCombo.SelectedIndexChanged += async (_, _) => await RecalculateAsync();
        _addButton.Click += async (_, _) => await AddExamAsync();
        _removeButton.Click += async (_, _) => await RemoveExamAsync();
        _linesGrid.SelectionChanged += (_, _) => UpdateButtons();
        _saveButton.Click += async (_, _) => await SaveAsync();
        _searchButton.Click += async (_, _) => await RunAsync(SearchAsync);
        _quotesGrid.SelectionChanged += (_, _) => UpdateButtons();
        _pdfButton.Click += async (_, _) => await ShowSelectedPdfAsync();
        _annulButton.Click += async (_, _) => await AnnulSelectedAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Abre la búsqueda de pacientes; nulo si se cancela.</summary>
    protected virtual PacienteListItemDto? SelectPatient()
    {
        using var dialog = _forms.Create<PacienteSearchDialog>();
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.SelectedPatient : null;
    }

    protected virtual bool ConfirmViewPdf(long number)
    {
        return MessageBox.Show(
            this, $"Presupuesto N° {number} grabado. ¿Ver el PDF?", "Cotizaciones", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    protected virtual bool ConfirmAnnul(long number)
    {
        return MessageBox.Show(
            this, $"¿Anular el presupuesto N° {number}?", "Cotizaciones", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var options = await _quotes.GetOptionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _listCombo.Items.Add(new ListChoice(null, "Automática, según las condiciones"));
        _listCombo.Items.AddRange(
            [.. options.Listas.Select(l => new ListChoice(l.Numero, $"{l.Numero} - {l.Nombre}"))]);
        _listCombo.SelectedIndex = 0;

        foreach (var condition in options.Condiciones)
        {
            var label = new Label
            {
                Text = condition.Nombre + ":",
                Size = new Size(95, 23),
                TextAlign = ContentAlignment.MiddleRight,
            };
            var combo = CreateCombo($"_condition{condition.Numero}", new Rectangle(0, 0, 160, 23));
            combo.Tag = condition.Numero;
            combo.Items.Add(new Choice(string.Empty, string.Empty));
            combo.Items.AddRange([.. condition.Valores.Select(v => new Choice(v.Codigo, v.Nombre))]);
            combo.SelectedIndex = 0;
            combo.SelectedIndexChanged += async (_, _) => await RecalculateAsync();
            _conditions.Controls.Add(label);
            _conditions.Controls.Add(combo);
        }

        _examCombo.Items.AddRange([.. options.Examenes.Select(e => new Choice(e.Codigo, $"{e.Nombre} ({e.Codigo})"))]);
        _ready = true;

        await SearchAsync(cancellationToken);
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

    private static Button CreateButton(string name, string text, int left, int top)
    {
        return new Button { Name = name, Text = text, Bounds = new Rectangle(left, top, 90, 27) };
    }

    private static ComboBox CreateCombo(string name, Rectangle bounds)
    {
        return new ComboBox { Name = name, DropDownStyle = ComboBoxStyle.DropDownList, Bounds = bounds };
    }

    private static DateTimePicker CreateDate(string name, DateTime value, int left)
    {
        return new DateTimePicker
        {
            Name = name,
            Format = DateTimePickerFormat.Short,
            Value = value,
            Bounds = new Rectangle(left, 12, 120, 23),
        };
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
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        };
    }

    private static void AddColumn(DataGridView grid, string title, int width, bool alignRight = false)
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = title,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };

        if (alignRight)
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        grid.Columns.Add(column);
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        var idle = !IsBusy && _ready;
        _patientButton.Enabled = idle;
        _conditions.Enabled = idle;
        _listCombo.Enabled = idle;
        _examCombo.Enabled = idle;
        _addButton.Enabled = idle;
        _removeButton.Enabled = idle && _linesGrid.SelectedRows.Count > 0;
        _saveButton.Enabled = idle && _canCreate && _patient is not null && _linesGrid.Rows.Count > 0;
        _searchButton.Enabled = idle;
        var selected = idle && SelectedQuote is { Anulada: false };
        _pdfButton.Enabled = selected;
        _annulButton.Enabled = selected && _canAnnul;
    }

    private CotizacionListItemDto? SelectedQuote =>
        _quotesGrid.SelectedRows.Count > 0 ? _quotesGrid.SelectedRows[0].Tag as CotizacionListItemDto : null;

    private CotizacionCalculoRequest CreateRequest(IReadOnlyList<string> exams)
    {
        return new CotizacionCalculoRequest
        {
            Examenes = exams,
            Lista = (_listCombo.SelectedItem as ListChoice)?.Number,
            Condiciones = _conditions.Controls
                .OfType<ComboBox>()
                .Where(c => c.SelectedItem is Choice { Code.Length: > 0 })
                .Select(c => new CondicionValor((int)c.Tag!, ((Choice)c.SelectedItem!).Code))
                .ToList(),
        };
    }

    private void ChoosePatient()
    {
        if (IsBusy || SelectPatient() is not { } patient)
        {
            return;
        }

        _patient = patient;
        _patientLabel.Text = $"{patient.Nombre}   {patient.Cedula}";
        ShowMessage(string.Empty);
        UpdateButtons();
    }

    private async Task AddExamAsync()
    {
        if (_examCombo.SelectedItem is not Choice exam)
        {
            ShowError("Seleccione un examen.");
            return;
        }

        if (_exams.Contains(exam.Code))
        {
            ShowError("El examen ya está en el presupuesto.");
            return;
        }

        List<string> exams = [.. _exams, exam.Code];

        // Se agrega solo si se pudo valorizar.
        await RunAsync(async cancellationToken =>
        {
            await ShowCalculationAsync(exams, cancellationToken);
            _exams.Add(exam.Code);
        });
        UpdateButtons();
    }

    private async Task RemoveExamAsync()
    {
        if (_linesGrid.SelectedRows.Count == 0 || _linesGrid.SelectedRows[0].Tag is not string code)
        {
            return;
        }

        // Un adjunto no se pidió: sale al quitar el examen que lo trae.
        if (!_exams.Remove(code))
        {
            ShowError("Es un examen adjunto: quite el examen que lo incluye.");
            return;
        }

        await RecalculateAsync();
    }

    private async Task RecalculateAsync()
    {
        if (!_ready)
        {
            return;
        }

        if (_exams.Count == 0)
        {
            _linesGrid.Rows.Clear();
            _totalLabel.Text = string.Empty;
            UpdateButtons();
            return;
        }

        // Si falla no deben quedar a la vista montos de otra lista.
        _linesGrid.Rows.Clear();
        _totalLabel.Text = string.Empty;
        await RunAsync(cancellationToken => ShowCalculationAsync(_exams, cancellationToken));
        UpdateButtons();
    }

    private async Task ShowCalculationAsync(IReadOnlyList<string> exams, CancellationToken cancellationToken)
    {
        var result = await _quotes.CalculateAsync(CreateRequest(exams), cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _linesGrid.Rows.Clear();

        foreach (var line in result.Lineas)
        {
            var index = _linesGrid.Rows.Add(line.Codigo, line.Nombre, CotizacionService.FormatAmount(line.Valor));
            _linesGrid.Rows[index].Tag = line.Codigo;
        }

        _totalLabel.Text = "Total: " + CotizacionService.FormatAmount(result.Total);
        ShowMessage(
            result.Lista == 0
                ? "Ninguna relación asigna una lista de precios a estas condiciones: elija la lista."
                : $"Precios de la lista {result.Lista}.");
    }

    private async Task SaveAsync()
    {
        if (_patient is not { } patient)
        {
            return;
        }

        long? number = null;

        await RunAsync(async cancellationToken =>
        {
            number = await _quotes.CreateAsync(
                new CotizacionInput
                {
                    IdPaciente = patient.Id,
                    Detalle = CreateRequest(_exams),
                    Observacion = _noteText.Text,
                },
                cancellationToken);
        });

        if (number is not { } saved || IsDisposed)
        {
            return;
        }

        Clear();
        ShowMessage($"Presupuesto N° {saved} grabado.");

        if (await RunAsync(SearchAsync) && ConfirmViewPdf(saved))
        {
            await RunAsync(cancellationToken => OpenPdfAsync(saved, cancellationToken));
        }
    }

    private void Clear()
    {
        _exams.Clear();
        _patient = null;
        _patientLabel.Text = "Sin paciente";
        _noteText.Clear();
        _linesGrid.Rows.Clear();
        _totalLabel.Text = string.Empty;
        UpdateButtons();
    }

    private async Task SearchAsync(CancellationToken cancellationToken)
    {
        _quotesGrid.Rows.Clear();
        var quotes = await _quotes.ListAsync(
            DateOnly.FromDateTime(_fromDate.Value), DateOnly.FromDateTime(_toDate.Value), cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var quote in quotes)
        {
            var date = quote.Fecha?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            var index = _quotesGrid.Rows.Add(
                quote.Numero,
                $"{date} {quote.Hora}".Trim(),
                quote.Documento,
                quote.Examenes,
                CotizacionService.FormatAmount(quote.Total),
                quote.Anulada ? "Anulado" : "Vigente");
            _quotesGrid.Rows[index].Tag = quote;
        }

        UpdateButtons();
    }

    private async Task OpenPdfAsync(long number, CancellationToken cancellationToken)
    {
        var path = await _quotes.CreatePdfAsync(number, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _viewer.Open(path);
    }

    private async Task ShowSelectedPdfAsync()
    {
        if (SelectedQuote is { } quote)
        {
            await RunAsync(cancellationToken => OpenPdfAsync(quote.Numero, cancellationToken));
        }
    }

    private async Task AnnulSelectedAsync()
    {
        if (IsBusy || SelectedQuote is not { } quote || !ConfirmAnnul(quote.Numero))
        {
            return;
        }

        await RunAsync(async cancellationToken =>
        {
            await _quotes.AnnulAsync(quote.Numero, cancellationToken);
            await SearchAsync(cancellationToken);
            ShowMessage($"Presupuesto N° {quote.Numero} anulado.");
        });
    }

    private sealed record Choice(string Code, string Title)
    {
        public override string ToString() => Title;
    }

    private sealed record ListChoice(int? Number, string Title)
    {
        public override string ToString() => Title;
    }
}
