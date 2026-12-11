using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Services;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Control de calidad (reemplaza <c>Menu44_ControldeCalidad</c>): estadística de las series de controles por sección,
/// por lote o de un examen y un lote, con reglas de Westgard, CuSum, coeficientes de variación, error total y gráfico
/// de Levey-Jennings, exportable a una planilla de Excel y a PDF. Desde aquí se abren los lotes, controles, perfiles,
/// límites, sesgos, números de controles y reglas.
/// </summary>
public class ControlCalidadForm : FormBase
{
    private const int SectionMode = 0;
    private const int LoteMode = 1;
    private const int ExamMode = 2;

    private readonly IControlCalidadService _service;
    private readonly ISpreadsheetService _spreadsheets;
    private readonly IPdfService _pdf;
    private readonly IDocumentViewer _viewer;
    private readonly IFileDialogService _fileDialogs;
    private readonly IFormFactory _forms;

    private readonly ComboBox _mode;
    private readonly ComboBox _section;
    private readonly ComboBox _alias;
    private readonly ComboBox _exam;
    private readonly ComboBox _lote;
    private readonly Label _examLabel;
    private readonly Label _loteLabel;
    private readonly Button _prepare;
    private readonly DateTimePicker _from;
    private readonly DateTimePicker _to;
    private readonly Button _findDates;
    private readonly ComboBox _series;
    private readonly Label _seriesLabel;
    private readonly RadioButton _refProvider;
    private readonly RadioButton _refLimit;
    private readonly RadioButton _refMeasured;
    private readonly ComboBox _limit;
    private readonly ComboBox _grouping;
    private readonly Button _analyze;
    private readonly DataGridView _limitsGrid;
    private readonly DataGridView _summaryGrid;
    private readonly DataGridView _rowsGrid;
    private readonly LeveyJenningsChart _chart;
    private readonly Button _reviewButton;
    private readonly Button _excelButton;
    private readonly Button _pdfButton;
    private readonly Label _messageLabel;
    private readonly List<Button> _openButtons = [];

    private IReadOnlyList<SerieDto> _seriesList = [];
    private ControlReport? _report;

    public ControlCalidadForm(
        IControlCalidadService service,
        ISpreadsheetService spreadsheets,
        IPdfService pdf,
        IDocumentViewer viewer,
        IFileDialogService fileDialogs,
        IFormFactory forms,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<ControlCalidadForm> logger)
        : base(logger)
    {
        _service = service;
        _spreadsheets = spreadsheets;
        _pdf = pdf;
        _viewer = viewer;
        _fileDialogs = fileDialogs;
        _forms = forms;

        SuspendLayout();
        Name = "ControlCalidadForm";
        Text = "AliquaLab - Control de Calidad";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1100, 760);
        MinimumSize = new Size(1000, 700);
        StartPosition = FormStartPosition.CenterParent;

        var today = calendar.Today(timeProvider);

        AddOpenButton("_lotesButton", "Lotes", 12, OpenDialog<LotesDialog>);
        AddOpenButton("_controlesButton", "Controles", 108, OpenDialog<ControlesDialog>);
        AddOpenButton("_perfilesButton", "Perfiles", 204, OpenDialog<PerfilesDialog>);
        AddOpenButton("_limitesButton", "Límites", 300, OpenDialog<LimitesDialog>);
        AddOpenButton("_sesgosButton", "Sesgos", 396, OpenDialog<SesgosDialog>);
        AddOpenButton("_numerosButton", "N° de controles", 492, OpenDialog<NumerosControlesDialog>, 110);
        AddOpenButton("_reglasButton", "Reglas", 608, OpenDialog<ReglasDialog>);

        var selection = new GroupBox { Name = "_selection", Text = "Selección", Bounds = new Rectangle(12, 44, 1076, 156) };
        Controls.Add(selection);

        CalidadUi.AddLabel(selection, "Origen", 10, 20, 50);
        _mode = new ComboBox { Name = "_mode", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(64, 20, 130, 23) };
        _mode.Items.AddRange(["Por sección", "Por lote", "Examen y lote"]);
        selection.Controls.Add(_mode);
        _section = CalidadUi.AddCombo(selection, "_section", 210, 20, 300);
        _alias = CalidadUi.AddCombo(selection, "_alias", 210, 20, 300);
        _exam = CalidadUi.AddCombo(selection, "_exam", 210, 20, 330);
        _examLabel = CalidadUi.AddLabel(selection, "Examen", 150, 20, 55);
        _loteLabel = CalidadUi.AddLabel(selection, "Lote", 552, 20, 35);
        _lote = CalidadUi.AddCombo(selection, "_lote", 590, 20, 120);
        _prepare = CalidadUi.AddButton(selection, "_prepare", "Preparar", 740, 17);

        CalidadUi.AddLabel(selection, "Desde", 10, 54, 50);
        _from = CalidadUi.AddDate(selection, "_from", 64, 54, today.AddMonths(-1));
        CalidadUi.AddLabel(selection, "Hasta", 186, 54, 45);
        _to = CalidadUi.AddDate(selection, "_to", 236, 54, today);
        _findDates = CalidadUi.AddButton(selection, "_findDates", "Buscar fechas", 360, 51, 110);

        _seriesLabel = CalidadUi.AddLabel(selection, "Serie", 10, 88, 50);
        _series = CalidadUi.AddCombo(selection, "_series", 64, 88, 646);

        _refProvider = new RadioButton { Name = "_refProvider", Text = "Proveedor", Checked = true, Bounds = new Rectangle(10, 122, 100, 22) };
        _refLimit = new RadioButton { Name = "_refLimit", Text = "Límite fijo", Bounds = new Rectangle(116, 122, 100, 22) };
        _limit = CalidadUi.AddCombo(selection, "_limit", 218, 121, 230);
        _refMeasured = new RadioButton { Name = "_refMeasured", Text = "Variables", Bounds = new Rectangle(462, 122, 90, 22) };
        selection.Controls.AddRange([_refProvider, _refLimit, _refMeasured]);
        CalidadUi.AddLabel(selection, "Agrupar", 566, 122, 55);
        _grouping = new ComboBox { Name = "_grouping", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(624, 121, 140, 23) };
        _grouping.Items.AddRange(["Todas", "Primera del día", "Última del día", "Promedio del día"]);
        _grouping.SelectedIndex = 0;
        selection.Controls.Add(_grouping);
        _analyze = CalidadUi.AddButton(selection, "_analyze", "Analizar", 790, 119, 100);

        _limitsGrid = CalidadUi.AddGrid(this, "_limitsGrid", new Rectangle(12, 208, 520, 200));
        _limitsGrid.RowTemplate.Height = 21;
        CalidadUi.AddColumn(_limitsGrid, "Límites", 120);
        CalidadUi.AddColumn(_limitsGrid, "Proveedor", 120);
        CalidadUi.AddColumn(_limitsGrid, "Límite fijo", 120);
        CalidadUi.AddColumn(_limitsGrid, "Variables", 120);
        _limitsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

        _summaryGrid = CalidadUi.AddGrid(this, "_summaryGrid", new Rectangle(544, 208, 544, 200));
        _summaryGrid.RowTemplate.Height = 19;
        CalidadUi.AddColumn(_summaryGrid, "Precisión y exactitud", 200);
        CalidadUi.AddColumn(_summaryGrid, "Valor", 150);
        CalidadUi.AddColumn(_summaryGrid, "Estado", 150);

        _rowsGrid = CalidadUi.AddGrid(this, "_rowsGrid", new Rectangle(12, 416, 660, 288));
        _rowsGrid.ReadOnly = false;
        _rowsGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        CalidadUi.AddColumn(_rowsGrid, "N°", 40);
        CalidadUi.AddColumn(_rowsGrid, "Fecha", 80);
        CalidadUi.AddColumn(_rowsGrid, "Valor", 70);
        CalidadUi.AddColumn(_rowsGrid, "Obs.", 80);
        CalidadUi.AddColumn(_rowsGrid, "Línea", 45);
        CalidadUi.AddColumn(_rowsGrid, "Westgard", 130);
        CalidadUi.AddColumn(_rowsGrid, "CuSum", 150);
        CalidadUi.AddCheckColumn(_rowsGrid, "Deshab.", 55);
        CalidadUi.AddCheckColumn(_rowsGrid, "Elim.", 45);

        _chart = new LeveyJenningsChart
        {
            Name = "_chart",
            Bounds = new Rectangle(684, 416, 404, 288),
        };
        Controls.Add(_chart);

        _reviewButton = CalidadUi.AddButton(this, "_reviewButton", "Aplicar revisión", 12, 712, 120);
        _excelButton = CalidadUi.AddButton(this, "_excelButton", "Exportar a Excel", 140, 712, 120);
        _pdfButton = CalidadUi.AddButton(this, "_pdfButton", "Informe PDF", 268, 712, 110);
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(392, 712, 696, 40) };
        Controls.Add(_messageLabel);

        foreach (var control in new Control[] { _limitsGrid, _summaryGrid, _rowsGrid, _chart })
        {
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        }

        _rowsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        _chart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _reviewButton.Anchor = _excelButton.Anchor = _pdfButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _messageLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        _mode.SelectedIndex = SectionMode;
        ApplyMode();
        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();

        _mode.SelectedIndexChanged += async (_, _) =>
        {
            ApplyMode();
            await RunAsync(LoadLimitNamesAsync);
        };
        _prepare.Click += async (_, _) => await PrepareAsync();
        _findDates.Click += async (_, _) => await FindDatesAsync();
        _analyze.Click += async (_, _) => await AnalyzeAsync();
        _series.SelectionChangeCommitted += async (_, _) => await RunAsync(LoadLimitNamesAsync);
        _exam.SelectionChangeCommitted += async (_, _) => await RunAsync(LoadLimitNamesAsync);
        _lote.SelectionChangeCommitted += async (_, _) => await RunAsync(LoadLimitNamesAsync);
        _reviewButton.Click += async (_, _) => await ReviewAsync();
        _excelButton.Click += async (_, _) => await ExportExcelAsync();
        _pdfButton.Click += async (_, _) => await ExportPdfAsync();
    }

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await LoadCatalogsAsync(cancellationToken);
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

    private void AddOpenButton(string name, string text, int x, Action<Form> open, int width = 90)
    {
        var button = CalidadUi.AddButton(this, name, text, x, 8, width);
        button.Click += async (_, _) => await OpenAsync(open);
        _openButtons.Add(button);
    }

    private void OpenDialog<TDialog>(Form owner)
        where TDialog : Form
    {
        using var dialog = _forms.Create<TDialog>();
        dialog.ShowDialog(owner);
    }

    private async Task OpenAsync(Action<Form> open)
    {
        if (IsBusy)
        {
            return;
        }

        open(this);

        // Lotes, controles y límites pueden haber cambiado lo que se ofrece para elegir.
        await RunAsync(LoadCatalogsAsync);
    }

    private async Task LoadCatalogsAsync(CancellationToken cancellationToken)
    {
        var sections = await _service.GetSectionsAsync(cancellationToken);
        var aliases = await _service.GetLoteAliasesAsync(null, cancellationToken);
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        var lotes = await _service.GetLotesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        CalidadUi.Fill(_section, sections);
        CalidadUi.Fill(
            _alias, aliases.Select(a => a.Alias).Distinct(StringComparer.Ordinal).Select(a => new LookupItem(a, a)));
        CalidadUi.Fill(_exam, exams.Select(e => CalidadUi.ExamItem(e.Codigo, e.Nombre)));
        CalidadUi.Fill(_lote, lotes.Select(l => new LookupItem(l, l)));
        ShowMessage($"Secciones: {sections.Count}. Lotes con alias: {_alias.Items.Count}. Exámenes controlables: {exams.Count}.");

        await LoadLimitNamesAsync(cancellationToken);
    }

    private void ApplyMode()
    {
        var mode = _mode.SelectedIndex;
        _section.Visible = mode == SectionMode;
        _alias.Visible = mode == LoteMode;
        _exam.Visible = _examLabel.Visible = _lote.Visible = _loteLabel.Visible = mode == ExamMode;
        _prepare.Visible = _series.Visible = _seriesLabel.Visible = mode != ExamMode;
        _seriesList = [];
        _series.Items.Clear();
    }

    private void UpdateButtons()
    {
        var idle = !IsBusy;

        foreach (var button in _openButtons)
        {
            button.Enabled = idle;
        }

        _prepare.Enabled = _analyze.Enabled = _findDates.Enabled = idle;
        _excelButton.Enabled = _pdfButton.Enabled = idle && _report is not null;
        _reviewButton.Enabled = idle && _report is { Grouping: AgrupacionDiaria.Todas } && _rowsGrid.Rows.Count > 0;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    /// <summary>Examen y lote elegidos; nulos si aún no hay serie.</summary>
    private (string Exam, string Lote)? CurrentSeries()
    {
        if (_mode.SelectedIndex == ExamMode)
        {
            var exam = CalidadUi.Code(_exam);
            var lote = CalidadUi.Code(_lote);

            return exam.Length > 0 && lote.Length > 0 ? (exam, lote) : null;
        }

        return _series.SelectedIndex >= 0 && _series.SelectedIndex < _seriesList.Count
            ? (_seriesList[_series.SelectedIndex].Examen, _seriesList[_series.SelectedIndex].Lote)
            : null;
    }

    private async Task PrepareAsync()
    {
        var mode = _mode.SelectedIndex;
        var from = CalidadUi.Date(_from);
        var to = CalidadUi.Date(_to);
        var key = mode == SectionMode ? CalidadUi.Code(_section) : CalidadUi.Code(_alias);

        if (key.Length == 0)
        {
            ShowMessage(mode == SectionMode ? "Elija la sección." : "Elija el lote.");
            return;
        }

        await RunAsync(async token =>
        {
            var series = mode == SectionMode
                ? await _service.GetSeriesBySectionAsync(key, from, to, token)
                : await _service.GetSeriesByLoteAsync(key, from, to, token);
            token.ThrowIfCancellationRequested();

            _seriesList = series;
            _series.Items.Clear();

            foreach (var serie in series)
            {
                _series.Items.Add(new LookupItem(serie.Lote, $"{serie.Examen} - {serie.ExamenNombre} | {serie.Nivel} | lote {serie.Lote}"));
            }

            ShowMessage(series.Count == 0
                ? "No hay mediciones en el período para esa selección."
                : $"Series con mediciones: {series.Count}.");

            if (series.Count > 0)
            {
                _series.SelectedIndex = 0;
                await LoadLimitNamesAsync(token);
            }
        });
    }

    private async Task LoadLimitNamesAsync(CancellationToken cancellationToken)
    {
        _limit.Items.Clear();

        if (CurrentSeries() is not { } serie)
        {
            return;
        }

        var names = await _service.GetLimitNamesAsync(serie.Exam, serie.Lote, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        CalidadUi.Fill(_limit, names.Select(n => new LookupItem(n, n)), "(predeterminado)");
    }

    private async Task FindDatesAsync()
    {
        if (CurrentSeries() is not { } serie)
        {
            ShowMessage("Elija el examen y el lote.");
            return;
        }

        await RunAsync(async token =>
        {
            var range = await _service.GetMeasurementRangeAsync(serie.Exam, serie.Lote, token);
            token.ThrowIfCancellationRequested();

            if (range.Primera is { } first && range.Ultima is { } last)
            {
                CalidadUi.SetDate(_from, first);
                CalidadUi.SetDate(_to, last);
                ShowMessage($"Mediciones entre el {CalidadUi.Date(first)} y el {CalidadUi.Date(last)}.");
            }
            else
            {
                ShowMessage("La serie no tiene mediciones.");
            }
        });
    }

    private ReferenciaEstadistica SelectedReference()
    {
        return _refLimit.Checked
            ? ReferenciaEstadistica.Limite
            : _refMeasured.Checked ? ReferenciaEstadistica.Medidas : ReferenciaEstadistica.Proveedor;
    }

    private AgrupacionDiaria SelectedGrouping()
    {
        return (AgrupacionDiaria)Math.Max(_grouping.SelectedIndex, 0);
    }

    private async Task AnalyzeAsync()
    {
        if (CurrentSeries() is not { } serie)
        {
            ShowMessage(_mode.SelectedIndex == ExamMode ? "Elija el examen y el lote." : "Prepare las series y elija una.");
            return;
        }

        var reference = SelectedReference();
        var grouping = SelectedGrouping();
        var from = CalidadUi.Date(_from);
        var to = CalidadUi.Date(_to);
        var request = new AnalisisRequest
        {
            Examen = serie.Exam,
            Lote = serie.Lote,
            Desde = from,
            Hasta = to,
            Agrupacion = grouping,
            Referencia = reference,
            Limite = reference == ReferenciaEstadistica.Limite ? CalidadUi.Code(_limit) : null,
        };

        await RunAsync(async token =>
        {
            var analysis = await _service.AnalyzeAsync(request, token);
            token.ThrowIfCancellationRequested();

            _report = new ControlReport(analysis, from, to, reference, grouping);
            ShowResult(_report);
        });
        UpdateButtons();
    }

    private void ShowResult(ControlReport report)
    {
        var statistics = report.Analysis.Estadistica;

        _limitsGrid.Rows.Clear();
        string[] labels = ["Media (X)", "Desviación (S)", "Sup. X+S", "Inf. X-S", "Sup. X+2S", "Inf. X-2S", "Sup. X+3S", "Inf. X-3S"];
        var columns = new[] { statistics.Proveedor, statistics.Limite, statistics.Medidas };

        for (var i = 0; i < labels.Length; i++)
        {
            _limitsGrid.Rows.Add(labels[i], Limit(columns[0], i), Limit(columns[1], i), Limit(columns[2], i));
        }

        var selected = (int)report.Reference + 1;

        foreach (DataGridViewRow row in _limitsGrid.Rows)
        {
            row.Cells[selected].Style.BackColor = Color.LightYellow;
        }

        _limitsGrid.Columns[2].HeaderText = report.Reference == ReferenciaEstadistica.Limite && !string.IsNullOrEmpty(report.Analysis.Limite)
            ? report.Analysis.Limite
            : "Límite fijo";

        _summaryGrid.Rows.Clear();

        foreach (var (label, value) in ControlCalidadReports.Summary(report))
        {
            _summaryGrid.Rows.Add(label, value, string.Empty);
        }

        var errorRow = _summaryGrid.Rows[7];
        errorRow.Cells[2].Value = statistics.EstadoErrorTotal switch
        {
            EstadoErrorTotal.Excede => "Excede el máximo",
            EstadoErrorTotal.Igual => "Igual al máximo",
            EstadoErrorTotal.Dentro => "Dentro del máximo",
            _ => string.Empty,
        };
        errorRow.DefaultCellStyle.BackColor = statistics.EstadoErrorTotal switch
        {
            EstadoErrorTotal.Excede => Color.Orange,
            EstadoErrorTotal.Igual => Color.Yellow,
            EstadoErrorTotal.Dentro => Color.LightGreen,
            _ => _summaryGrid.DefaultCellStyle.BackColor,
        };

        _rowsGrid.Rows.Clear();

        foreach (var row in statistics.Filas)
        {
            var index = _rowsGrid.Rows.Add(
                row.Numero, ControlCalidadReports.FormatDate(row.Fecha), row.Valor, row.Obs, row.Linea, row.Westgard.Trim(), row.CuSum,
                false, false);

            if (row.Westgard.StartsWith("excede", StringComparison.Ordinal))
            {
                _rowsGrid.Rows[index].Cells[5].Style.BackColor = Color.MistyRose;
            }
        }

        // Solo se puede revisar una medición real: con el resumen del día las filas no son mediciones.
        _rowsGrid.Columns[7].Visible = _rowsGrid.Columns[8].Visible = report.Grouping == AgrupacionDiaria.Todas;
        _chart.Data = ChartData.From(report.Analysis, report.Reference);

        ShowMessage(statistics.N == 0
            ? $"{report.Title}: sin mediciones en el período."
            : $"{report.Title}, {report.Subtitle}: {statistics.N} filas.");
    }

    private static string Limit(LimitesReferencia? limits, int index)
    {
        if (limits is null)
        {
            return string.Empty;
        }

        string[] values =
        [
            limits.Media, limits.Desviacion, limits.Superior1, limits.Inferior1, limits.Superior2, limits.Inferior2, limits.Superior3,
            limits.Inferior3,
        ];

        return values[index];
    }

    private async Task ReviewAsync()
    {
        if (_report is not { Grouping: AgrupacionDiaria.Todas } report)
        {
            return;
        }

        var changes = new List<RevisionMedicionInput>();

        foreach (DataGridViewRow row in _rowsGrid.Rows)
        {
            var delete = row.Cells[8].Value is true;
            var disable = row.Cells[7].Value is true;

            if (!delete && !disable)
            {
                continue;
            }

            var date = report.Analysis.Estadistica.Filas[row.Index].Fecha;

            if (DateOnly.TryParseExact(date.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
                && int.TryParse(Convert.ToString(row.Cells[4].Value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var line))
            {
                changes.Add(new RevisionMedicionInput(day, line, delete, disable));
            }
        }

        if (changes.Count == 0)
        {
            ShowMessage("Marque las mediciones que se deshabilitan o eliminan.");
            return;
        }

        var deletions = changes.Count(c => c.Eliminar);

        if (!Confirm(
            "Revisar mediciones",
            $"Se deshabilitan {changes.Count - deletions} y se eliminan {deletions} mediciones de {report.Analysis.ExamenNombre} (lote {report.Analysis.Lote}). Eliminar no se puede deshacer."))
        {
            return;
        }

        var saved = await RunAsync(async token =>
        {
            await _service.ReviewAsync(report.Analysis.Examen, report.Analysis.Lote, changes, token);

            var request = new AnalisisRequest
            {
                Examen = report.Analysis.Examen,
                Lote = report.Analysis.Lote,
                Desde = report.From,
                Hasta = report.To,
                Agrupacion = report.Grouping,
                Referencia = report.Reference,
                Limite = report.Reference == ReferenciaEstadistica.Limite ? report.Analysis.Limite : null,
            };
            var analysis = await _service.AnalyzeAsync(request, token);
            token.ThrowIfCancellationRequested();

            _report = report with { Analysis = analysis };
            ShowResult(_report);
        });

        if (saved)
        {
            ShowMessage($"Revisión aplicada: {changes.Count - deletions} deshabilitadas, {deletions} eliminadas.");
        }

        UpdateButtons();
    }

    private async Task ExportExcelAsync()
    {
        if (IsBusy || _report is not { } report || _fileDialogs.SelectFolder(this) is not { } folder)
        {
            return;
        }

        var path = Path.Combine(folder, report.FileName + ".xlsx");

        if (File.Exists(path) && !Confirm("Exportar a Excel", $"Ya existe {Path.GetFileName(path)} en la carpeta. ¿Reemplazarlo?"))
        {
            return;
        }

        var exported = await RunAsync(token => _spreadsheets.ExportAsync(
            path, ControlCalidadReports.BuildTable(report), ControlCalidadReports.SheetName, token));

        if (exported)
        {
            ShowMessage($"Planilla generada en {path}");
        }
    }

    private async Task ExportPdfAsync()
    {
        if (IsBusy || _report is not { } report)
        {
            return;
        }

        var shown = await RunAsync(async token =>
        {
            var path = await _pdf.CreateAsync(ControlCalidadReports.BuildDocument(report), token);
            token.ThrowIfCancellationRequested();
            _viewer.Open(path);
        });

        if (shown)
        {
            ShowMessage("Informe PDF generado.");
        }
    }
}
