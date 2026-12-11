using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Ingreso y revisión de los resultados de los controles (reemplaza <c>Ventana_Controles</c>): por lote y día, con todos
/// los exámenes del lote, o uno por uno. Eliminar es de una medición a la vez; el borrado masivo de un lote y fecha del
/// legacy no se migró.
/// </summary>
public class ControlesDialog : CalidadDialogBase
{
    private readonly IControlCalidadService _service;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;

    private readonly ComboBox _dayLote;
    private readonly DateTimePicker _dayDate;
    private readonly DateTimePicker _dayTime;
    private readonly TextBox _dayLevel;
    private readonly DataGridView _dayGrid;
    private DiaControlDto? _day;

    private readonly DateTimePicker _from;
    private readonly DateTimePicker _to;
    private readonly ComboBox _filter;
    private readonly ComboBox _filterExam;
    private readonly ComboBox _filterLote;
    private readonly DataGridView _listGrid;
    private readonly DateTimePicker _editDate;
    private readonly ComboBox _editLote;
    private readonly ComboBox _editExam;
    private readonly TextBox _editValue;
    private readonly TextBox _editObs;
    private readonly CheckBox _editEnabled;
    private IReadOnlyList<MedicionDto> _measurements = [];
    private MedicionClave? _key;

    public ControlesDialog(
        IControlCalidadService service, TimeProvider timeProvider, ClinicalCalendar calendar, ILogger<ControlesDialog> logger)
        : base(logger, "ControlesDialog", "Control de Calidad - Controles", new Size(960, 640))
    {
        _service = service;
        _timeProvider = timeProvider;
        _calendar = calendar;
        var today = calendar.Today(timeProvider);

        SuspendLayout();
        var tabs = new TabControl { Name = "_tabs", Bounds = new Rectangle(8, 8, 944, 588) };
        var dayPage = new TabPage("Por lote");
        var singlePage = new TabPage("Individual");
        tabs.TabPages.AddRange([dayPage, singlePage]);
        Controls.Add(tabs);

        CalidadUi.AddLabel(dayPage, "N° de lote", 10, 12, 70);
        _dayLote = CalidadUi.AddCombo(dayPage, "_dayLote", 86, 12, 160);
        CalidadUi.AddLabel(dayPage, "Fecha", 262, 12, 40);
        _dayDate = CalidadUi.AddDate(dayPage, "_dayDate", 306, 12, today);
        CalidadUi.AddLabel(dayPage, "Hora", 430, 12, 36);
        _dayTime = new DateTimePicker
        {
            Name = "_dayTime",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Bounds = new Rectangle(470, 12, 70, 23),
        };
        dayPage.Controls.Add(_dayTime);
        CalidadUi.AddLabel(dayPage, "Nivel", 556, 12, 40);
        _dayLevel = CalidadUi.AddText(dayPage, "_dayLevel", 598, 12, 140, 20);
        CalidadUi.AddButton(dayPage, "_loadDayButton", "Cargar", 750, 9);
        CalidadUi.AddButton(dayPage, "_saveDayButton", "Guardar", 846, 9);

        _dayGrid = CalidadUi.AddGrid(dayPage, "_dayGrid", new Rectangle(10, 48, 916, 480));
        _dayGrid.ReadOnly = false;
        _dayGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        CalidadUi.AddColumn(_dayGrid, "Examen", 90);
        CalidadUi.AddColumn(_dayGrid, "Nombre", 260);
        CalidadUi.AddColumn(_dayGrid, "Línea", 50);
        CalidadUi.AddColumn(_dayGrid, "Valor", 130, readOnly: false);
        CalidadUi.AddColumn(_dayGrid, "Observación", 210, readOnly: false);
        CalidadUi.AddCheckColumn(_dayGrid, "Habilitado", 70);
        CalidadUi.AddCheckColumn(_dayGrid, "Eliminar", 60);

        CalidadUi.AddLabel(singlePage, "Desde", 10, 12, 45);
        _from = CalidadUi.AddDate(singlePage, "_from", 58, 12, today.AddDays(-30));
        CalidadUi.AddLabel(singlePage, "Hasta", 176, 12, 45);
        _to = CalidadUi.AddDate(singlePage, "_to", 224, 12, today);
        CalidadUi.AddLabel(singlePage, "Mostrar", 346, 12, 50);
        _filter = new ComboBox
        {
            Name = "_filter",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(400, 12, 90, 23),
        };
        _filter.Items.AddRange(["Todas", "Por examen", "Por lote"]);
        _filter.SelectedIndex = 0;
        singlePage.Controls.Add(_filter);
        _filterExam = CalidadUi.AddCombo(singlePage, "_filterExam", 500, 12, 200);
        _filterLote = CalidadUi.AddCombo(singlePage, "_filterLote", 710, 12, 120);
        CalidadUi.AddButton(singlePage, "_listButton", "Listar", 840, 9);

        _listGrid = CalidadUi.AddGrid(singlePage, "_listGrid", new Rectangle(10, 48, 916, 330));
        CalidadUi.AddColumn(_listGrid, "Fecha", 80);
        CalidadUi.AddColumn(_listGrid, "Lote", 100);
        CalidadUi.AddColumn(_listGrid, "Examen", 230);
        CalidadUi.AddColumn(_listGrid, "Nivel", 100);
        CalidadUi.AddColumn(_listGrid, "Línea", 50);
        CalidadUi.AddColumn(_listGrid, "Valor", 110);
        CalidadUi.AddColumn(_listGrid, "Observación", 170);
        CalidadUi.AddColumn(_listGrid, "Habilitado", 60);

        CalidadUi.AddLabel(singlePage, "Fecha", 10, 392, 45);
        _editDate = CalidadUi.AddDate(singlePage, "_editDate", 58, 392, today);
        CalidadUi.AddLabel(singlePage, "Lote", 176, 392, 35);
        _editLote = CalidadUi.AddCombo(singlePage, "_editLote", 214, 392, 120);
        CalidadUi.AddLabel(singlePage, "Examen", 346, 392, 55);
        _editExam = CalidadUi.AddCombo(singlePage, "_editExam", 404, 392, 280);
        CalidadUi.AddLabel(singlePage, "Valor", 10, 426, 45);
        _editValue = CalidadUi.AddText(singlePage, "_editValue", 58, 426, 110, 20);
        CalidadUi.AddLabel(singlePage, "Observación", 180, 426, 80);
        _editObs = CalidadUi.AddText(singlePage, "_editObs", 264, 426, 300, 40);
        _editEnabled = new CheckBox { Name = "_editEnabled", Text = "Habilitado", Checked = true, Bounds = new Rectangle(580, 427, 100, 22) };
        singlePage.Controls.Add(_editEnabled);
        CalidadUi.AddButton(singlePage, "_newButton", "Nuevo", 10, 470);
        CalidadUi.AddButton(singlePage, "_saveButton", "Guardar", 106, 470);
        CalidadUi.AddButton(singlePage, "_deleteButton", "Eliminar", 202, 470);
        CalidadUi.AddLabel(singlePage, "Se elimina una medición a la vez; deshabilitarla la saca de la estadística sin borrarla.", 306, 474, 600);

        ResumeLayout(false);
        PerformLayout();

        Find<Button>("_loadDayButton").Click += async (_, _) => await LoadDayAsync();
        Find<Button>("_saveDayButton").Click += async (_, _) => await SaveDayAsync();
        Find<Button>("_listButton").Click += async (_, _) => await ListAsync();
        Find<Button>("_newButton").Click += (_, _) => NewMeasurement();
        Find<Button>("_saveButton").Click += async (_, _) => await SaveMeasurementAsync();
        Find<Button>("_deleteButton").Click += async (_, _) => await DeleteMeasurementAsync();
        _listGrid.SelectionChanged += (_, _) => ShowSelected();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var lotes = await _service.GetLotesAsync(cancellationToken);
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var loteItems = lotes.Select(l => new LookupItem(l, l)).ToList();
        var examItems = exams.Select(e => CalidadUi.ExamItem(e.Codigo, e.Nombre)).ToList();
        CalidadUi.Fill(_dayLote, loteItems);
        CalidadUi.Fill(_filterLote, loteItems);
        CalidadUi.Fill(_editLote, loteItems);
        CalidadUi.Fill(_filterExam, examItems);
        CalidadUi.Fill(_editExam, examItems);
        _dayTime.Value = _calendar.ToClinicalTime(_timeProvider.GetUtcNow()).DateTime;
        ShowMessage($"Lotes: {lotes.Count}.");
    }

    private T Find<T>(string name)
        where T : Control
    {
        return (T)Controls.Find(name, true)[0];
    }

    private async Task LoadDayAsync()
    {
        var lote = CalidadUi.Code(_dayLote);
        var date = CalidadUi.Date(_dayDate);

        await RunAsync(async token =>
        {
            var day = await _service.GetDayAsync(lote, date, token);
            token.ThrowIfCancellationRequested();

            _day = day;
            _dayLevel.Text = day.Nivel;
            _dayGrid.Rows.Clear();

            foreach (var row in day.Filas)
            {
                _dayGrid.Rows.Add(row.Examen, row.ExamenNombre, row.Linea, row.Valor, row.Obs, row.Habilitado, false);
            }

            ShowMessage(day.Existente
                ? $"Resultados del lote {lote} el {CalidadUi.Date(date)}: {day.Filas.Count}."
                : $"El lote {lote} no tiene resultados el {CalidadUi.Date(date)}: ingréselos y guarde.");
        });
    }

    private async Task SaveDayAsync()
    {
        if (_day is null)
        {
            ShowMessage("Cargue primero los exámenes del lote.");
            return;
        }

        var rows = new List<DiaControlFilaInput>();

        foreach (DataGridViewRow row in _dayGrid.Rows)
        {
            rows.Add(new DiaControlFilaInput(
                CellText(row, 0),
                int.TryParse(CellText(row, 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out var line) ? line : 0,
                CellText(row, 3),
                CellText(row, 4),
                row.Cells[5].Value is true,
                row.Cells[6].Value is true));
        }

        var input = new DiaControlInput
        {
            Lote = _day.Lote,
            Fecha = _day.Fecha,
            Hora = TimeOnly.FromDateTime(_dayTime.Value),
            Nivel = _dayLevel.Text,
            Seccion = _day.Seccion,
            Nuevo = !_day.Existente,
            Filas = rows,
        };

        if (await RunAsync(async token => await _service.SaveDayAsync(input, token)))
        {
            await LoadDayAsync();
            ShowMessage($"Resultados del lote {input.Lote} guardados.");
        }
    }

    private async Task ListAsync()
    {
        var filter = (MedicionFiltro)Math.Max(_filter.SelectedIndex, 0);
        var exam = filter == MedicionFiltro.PorExamen ? CalidadUi.Code(_filterExam) : null;
        var lote = filter == MedicionFiltro.PorLote ? CalidadUi.Code(_filterLote) : null;
        var from = CalidadUi.Date(_from);
        var to = CalidadUi.Date(_to);

        await RunAsync(async token =>
        {
            var rows = await _service.GetMeasurementsAsync(from, to, filter, exam, lote, token);
            token.ThrowIfCancellationRequested();

            _measurements = rows;
            _listGrid.Rows.Clear();

            foreach (var row in rows)
            {
                _listGrid.Rows.Add(
                    CalidadUi.Date(row.Fecha), row.Lote, $"{row.Examen} - {row.ExamenNombre}", row.Nivel, row.Linea, row.Valor, row.Obs,
                    row.Habilitado ? "Sí" : "No");
            }

            ShowMessage($"Mediciones: {rows.Count}.");
        });
    }

    private void ShowSelected()
    {
        if (_listGrid.SelectedRows.Count == 0 || _listGrid.SelectedRows[0].Index >= _measurements.Count)
        {
            return;
        }

        var row = _measurements[_listGrid.SelectedRows[0].Index];
        _key = new MedicionClave(row.Fecha, row.Lote, row.Examen, row.Linea);
        CalidadUi.SetDate(_editDate, row.Fecha);
        CalidadUi.Select(_editLote, row.Lote);
        CalidadUi.Select(_editExam, row.Examen);
        _editValue.Text = row.Valor;
        _editObs.Text = row.Obs;
        _editEnabled.Checked = row.Habilitado;
    }

    private void NewMeasurement()
    {
        _key = null;
        _listGrid.ClearSelection();
        _editValue.Text = string.Empty;
        _editObs.Text = string.Empty;
        _editEnabled.Checked = true;
        ShowMessage("Complete la medición y guarde: se le asigna la línea siguiente del día.");
    }

    private async Task SaveMeasurementAsync()
    {
        var key = _key;
        var input = new MedicionInput
        {
            Fecha = CalidadUi.Date(_editDate),
            Lote = CalidadUi.Code(_editLote),
            Examen = CalidadUi.Code(_editExam),
            Linea = key?.Linea,
            Valor = _editValue.Text,
            Obs = _editObs.Text,
            Habilitado = _editEnabled.Checked,
        };
        var line = 0;

        if (await RunAsync(async token => line = await _service.SaveMeasurementAsync(input, token)))
        {
            _key = null;
            await ListAsync();
            ShowMessage($"Medición guardada (línea {line}).");
        }
    }

    private async Task DeleteMeasurementAsync()
    {
        if (_key is not { } key)
        {
            ShowMessage("Elija la medición que se elimina.");
            return;
        }

        if (!Confirm("Eliminar medición", $"Se elimina la medición {key.Examen} del lote {key.Lote} (línea {key.Linea}). No se puede deshacer."))
        {
            return;
        }

        if (await RunAsync(async token => await _service.DeleteMeasurementAsync(key, token)))
        {
            _key = null;
            await ListAsync();
            ShowMessage("Medición eliminada.");
        }
    }

    private static string CellText(DataGridViewRow row, int index)
    {
        return Convert.ToString(row.Cells[index].Value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
    }
}
