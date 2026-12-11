using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Lotes de control y los exámenes que cada uno controla (reemplaza <c>Ventana_Lotes</c>). Crea y modifica un lote con
/// todos sus exámenes en una operación, quita un examen y corrige el número de un lote. No elimina lotes completos: el
/// borrado masivo del legacy no se migró.
/// </summary>
public class LotesDialog : CalidadDialogBase
{
    private static readonly string[] Levels = ["Normal", "Patológico", "Patológico Bajo", "Patológico Alto"];

    private readonly IControlCalidadService _service;
    private readonly CheckBox _onlyEnabled;
    private readonly DataGridView _loteGrid;
    private readonly TextBox _loteBox;
    private readonly TextBox _aliasBox;
    private readonly ComboBox _levelBox;
    private readonly ComboBox _sectionBox;
    private readonly CheckBox _hasExpiry;
    private readonly DateTimePicker _expiry;
    private readonly CheckBox _enabledBox;
    private readonly DataGridView _examsGrid;
    private readonly DataGridViewComboBoxColumn _examColumn;
    private readonly TextBox _newNumberBox;
    private readonly List<string> _originalExams = [];
    private IReadOnlyList<LoteDto> _definitions = [];
    private bool _isNew = true;
    private bool _filling;

    public LotesDialog(IControlCalidadService service, ILogger<LotesDialog> logger)
        : base(logger, "LotesDialog", "Control de Calidad - Lotes", new Size(960, 640))
    {
        _service = service;
        SuspendLayout();

        _onlyEnabled = new CheckBox { Name = "_onlyEnabled", Text = "Solo habilitados", Bounds = new Rectangle(12, 8, 140, 22) };
        Controls.Add(_onlyEnabled);

        _loteGrid = CalidadUi.AddGrid(this, "_loteGrid", new Rectangle(12, 34, 936, 170));
        CalidadUi.AddColumn(_loteGrid, "Lote", 110);
        CalidadUi.AddColumn(_loteGrid, "Alias", 110);
        CalidadUi.AddColumn(_loteGrid, "Examen", 190);
        CalidadUi.AddColumn(_loteGrid, "Nivel", 100);
        CalidadUi.AddColumn(_loteGrid, "Habilitado", 70);
        CalidadUi.AddColumn(_loteGrid, "Vencimiento", 85);
        CalidadUi.AddColumn(_loteGrid, "Media", 70);
        CalidadUi.AddColumn(_loteGrid, "Desviación", 70);
        CalidadUi.AddColumn(_loteGrid, "Sección", 110);

        CalidadUi.AddLabel(this, "N° de lote", 12, 214, 70);
        _loteBox = CalidadUi.AddText(this, "_loteBox", 88, 214, 130, 25);
        CalidadUi.AddLabel(this, "Alias", 232, 214, 40);
        _aliasBox = CalidadUi.AddText(this, "_aliasBox", 276, 214, 130, 25);
        CalidadUi.AddLabel(this, "Nivel", 420, 214, 40);
        _levelBox = new ComboBox
        {
            Name = "_levelBox",
            DropDownStyle = ComboBoxStyle.DropDown,
            Bounds = new Rectangle(462, 214, 130, 23),
        };
        _levelBox.Items.AddRange(Levels);
        Controls.Add(_levelBox);
        CalidadUi.AddLabel(this, "Sección", 606, 214, 55);
        _sectionBox = CalidadUi.AddCombo(this, "_sectionBox", 664, 214, 170);
        _enabledBox = new CheckBox { Name = "_enabledBox", Text = "Habilitado", Checked = true, Bounds = new Rectangle(850, 215, 98, 22) };
        Controls.Add(_enabledBox);

        _hasExpiry = new CheckBox { Name = "_hasExpiry", Text = "Vencimiento", Bounds = new Rectangle(12, 247, 100, 22) };
        Controls.Add(_hasExpiry);
        _expiry = CalidadUi.AddDate(this, "_expiry", 118, 246, DateOnly.FromDateTime(DateTime.Today));
        _expiry.Enabled = false;
        _hasExpiry.CheckedChanged += (_, _) => _expiry.Enabled = _hasExpiry.Checked;

        _examsGrid = CalidadUi.AddGrid(this, "_examsGrid", new Rectangle(12, 278, 936, 250));
        _examsGrid.ReadOnly = false;
        _examsGrid.AllowUserToAddRows = true;
        _examsGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _examColumn = new DataGridViewComboBoxColumn
        {
            HeaderText = "Examen",
            Width = 280,
            DisplayMember = nameof(LookupItem.Name),
            ValueMember = nameof(LookupItem.Code),
            FlatStyle = FlatStyle.Flat,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
        _examsGrid.Columns.Add(_examColumn);
        CalidadUi.AddColumn(_examsGrid, "Técnica", 80, readOnly: false);
        CalidadUi.AddColumn(_examsGrid, "Inferior", 110, readOnly: false);
        CalidadUi.AddColumn(_examsGrid, "Superior", 110, readOnly: false);
        CalidadUi.AddColumn(_examsGrid, "Media", 110, readOnly: false);
        CalidadUi.AddColumn(_examsGrid, "Desviación", 110, readOnly: false);
        _examsGrid.DataError += (_, e) => e.ThrowException = false;

        CalidadUi.AddButton(this, "_newButton", "Nuevo lote", 12, 536, 100);
        CalidadUi.AddButton(this, "_saveButton", "Guardar", 118, 536, 100);
        CalidadUi.AddButton(this, "_removeButton", "Quitar examen", 224, 536, 110);
        CalidadUi.AddLabel(this, "Corregir N° de lote a", 440, 536, 140);
        _newNumberBox = CalidadUi.AddText(this, "_newNumberBox", 584, 536, 130, 25);
        CalidadUi.AddButton(this, "_renameButton", "Corregir", 722, 536, 90);
        CalidadUi.AddLabel(this, "Al guardar un lote se graban todos sus exámenes; las mediciones no se tocan.", 12, 572, 700);

        ResumeLayout(false);
        PerformLayout();

        _onlyEnabled.CheckedChanged += async (_, _) => await RunAsync(token => ReloadAsync(null, token));
        _loteGrid.SelectionChanged += async (_, _) => await ShowSelectedAsync();
        Controls.Find("_newButton", true)[0].Click += (_, _) => NewLote();
        Controls.Find("_saveButton", true)[0].Click += async (_, _) => await SaveAsync();
        Controls.Find("_removeButton", true)[0].Click += (_, _) => RemoveExam();
        Controls.Find("_renameButton", true)[0].Click += async (_, _) => await RenameAsync();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var sections = await _service.GetSectionsAsync(cancellationToken);
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        CalidadUi.Fill(_sectionBox, sections);
        _examColumn.DataSource = exams.Select(e => CalidadUi.ExamItem(e.Codigo, e.Nombre)).ToList();
        NewLote();
        await ReloadAsync(null, cancellationToken);
    }

    private async Task ReloadAsync(string? select, CancellationToken cancellationToken)
    {
        var filter = _onlyEnabled.Checked ? LoteFiltro.Habilitados : LoteFiltro.Todos;
        _definitions = await _service.GetLoteDefinitionsAsync(filter, null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _loteGrid.Rows.Clear();

        foreach (var row in _definitions)
        {
            _loteGrid.Rows.Add(
                row.Lote, row.Alias, $"{row.Examen} - {row.ExamenNombre}", row.Nivel, row.Habilitado ? "Sí" : "No",
                CalidadUi.StoredDate(row.Vencimiento), row.Media, row.Desviacion, row.SeccionNombre);
        }

        _filling = false;
        _loteGrid.ClearSelection();

        if (select is not null)
        {
            var index = _definitions.ToList().FindIndex(d => string.Equals(d.Lote, select, StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
            {
                _loteGrid.Rows[index].Selected = true;
                _loteGrid.CurrentCell = _loteGrid.Rows[index].Cells[0];
            }
        }

        ShowMessage($"Definiciones: {_definitions.Count}.");
    }

    private async Task ShowSelectedAsync()
    {
        if (_filling || IsBusy || _loteGrid.SelectedRows.Count == 0)
        {
            return;
        }

        var lote = _definitions[_loteGrid.SelectedRows[0].Index].Lote;

        await RunAsync(async token =>
        {
            var rows = await _service.GetLoteExamsAsync(lote, token);
            token.ThrowIfCancellationRequested();

            if (rows.Count == 0)
            {
                return;
            }

            var first = rows[0];
            _isNew = false;
            _loteBox.Text = first.Lote;
            _loteBox.ReadOnly = true;
            _aliasBox.Text = first.Alias;
            _levelBox.Text = first.Nivel;
            CalidadUi.Select(_sectionBox, first.Seccion);
            _enabledBox.Checked = first.Habilitado;
            var expiry = DateOnly.TryParseExact(first.Vencimiento, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
            _hasExpiry.Checked = expiry;

            if (expiry)
            {
                CalidadUi.SetDate(_expiry, date);
            }

            _originalExams.Clear();
            _examsGrid.Rows.Clear();

            foreach (var row in rows)
            {
                _originalExams.Add(row.Examen);
                _examsGrid.Rows.Add(row.Examen, row.Tecnica, row.Inferior, row.Superior, row.Media, row.Desviacion);
            }
        });
    }

    private void NewLote()
    {
        _isNew = true;
        _originalExams.Clear();
        _loteBox.ReadOnly = false;
        _loteBox.Text = string.Empty;
        _aliasBox.Text = string.Empty;
        _levelBox.Text = Levels[0];
        _enabledBox.Checked = true;
        _hasExpiry.Checked = false;
        _examsGrid.Rows.Clear();
        _newNumberBox.Text = string.Empty;
    }

    private void RemoveExam()
    {
        if (_examsGrid.CurrentRow is { IsNewRow: false } row)
        {
            _examsGrid.Rows.Remove(row);
            ShowMessage("El examen se quita al guardar el lote.");
        }
    }

    private async Task SaveAsync()
    {
        var exams = new List<LoteGrupoExamen>();

        foreach (DataGridViewRow row in _examsGrid.Rows)
        {
            if (row.IsNewRow || string.IsNullOrWhiteSpace(Cell(row, 0)))
            {
                continue;
            }

            exams.Add(new LoteGrupoExamen(Cell(row, 0), Cell(row, 1), Cell(row, 2), Cell(row, 3), Cell(row, 4), Cell(row, 5)));
        }

        var input = new LoteGrupoInput
        {
            Lote = _loteBox.Text,
            Alias = _aliasBox.Text,
            Nivel = _levelBox.Text,
            Seccion = CalidadUi.Code(_sectionBox),
            Vencimiento = _hasExpiry.Checked ? CalidadUi.Date(_expiry) : null,
            Habilitado = _enabledBox.Checked,
            Nuevo = _isNew,
            Examenes = exams,
            Quitar = _isNew
                ? []
                : _originalExams.Where(o => !exams.Any(e => string.Equals(e.Examen, o, StringComparison.OrdinalIgnoreCase))).ToList(),
        };
        var saved = input.Lote.Trim();

        if (await RunAsync(async token =>
            {
                await _service.SaveLoteGroupAsync(input, token);
                await ReloadAsync(saved, token);
            }))
        {
            _isNew = false;
            _loteBox.ReadOnly = true;
            _loteBox.Text = saved;
            _originalExams.Clear();
            _originalExams.AddRange(exams.Select(e => e.Examen));
            ShowMessage($"Lote {saved} guardado.");
        }
    }

    private async Task RenameAsync()
    {
        if (_isNew || string.IsNullOrWhiteSpace(_loteBox.Text))
        {
            ShowMessage("Elija el lote que se corrige.");
            return;
        }

        var current = _loteBox.Text.Trim();
        var number = _newNumberBox.Text.Trim();

        if (!Confirm("Corregir número de lote", $"Se cambia el número del lote {current} a {number} en sus definiciones y mediciones."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.RenameLoteAsync(current, number, token);
                await ReloadAsync(number, token);
            }))
        {
            _loteBox.Text = number;
            _newNumberBox.Text = string.Empty;
            ShowMessage($"Lote {current} corregido a {number}.");
        }
    }

    private static string Cell(DataGridViewRow row, int index)
    {
        return Convert.ToString(row.Cells[index].Value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
    }
}
