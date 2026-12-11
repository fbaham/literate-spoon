using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Sesgos aceptados por examen y fecha de inicio, y las variaciones aceptadas (CVA máximo, error total máximo y rango
/// de variación biológica) que la estadística usa para clasificar (reemplaza <c>Ventana_Sesgos</c>).
/// </summary>
public class SesgosDialog : CalidadDialogBase
{
    private readonly IControlCalidadService _service;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;

    private readonly DataGridView _biasGrid;
    private readonly ComboBox _biasExam;
    private readonly DateTimePicker _biasStart;
    private readonly TextBox _biasValue;
    private readonly TextBox _biasObs;
    private IReadOnlyList<SesgoDto> _biases = [];
    private DateOnly? _previousStart;

    private readonly DataGridView _refGrid;
    private readonly ComboBox _refExam;
    private readonly TextBox _cvaMax;
    private readonly TextBox _errorMax;
    private readonly TextBox _cvbMin;
    private readonly TextBox _cvbMax;
    private IReadOnlyList<ReferenciaDto> _references = [];

    public SesgosDialog(
        IControlCalidadService service, TimeProvider timeProvider, ClinicalCalendar calendar, ILogger<SesgosDialog> logger)
        : base(logger, "SesgosDialog", "Control de Calidad - Sesgos", new Size(860, 560))
    {
        _service = service;
        _timeProvider = timeProvider;
        _calendar = calendar;

        SuspendLayout();
        var tabs = new TabControl { Name = "_tabs", Bounds = new Rectangle(8, 8, 844, 506) };
        var biasPage = new TabPage("Sesgos");
        var refPage = new TabPage("Variaciones aceptadas");
        tabs.TabPages.AddRange([biasPage, refPage]);
        Controls.Add(tabs);

        _biasGrid = CalidadUi.AddGrid(biasPage, "_biasGrid", new Rectangle(10, 10, 816, 260));
        CalidadUi.AddColumn(_biasGrid, "Examen", 280);
        CalidadUi.AddColumn(_biasGrid, "Desde", 90);
        CalidadUi.AddColumn(_biasGrid, "Sesgo", 100);
        CalidadUi.AddColumn(_biasGrid, "Observación", 300);
        CalidadUi.AddLabel(biasPage, "Examen", 10, 286, 55);
        _biasExam = CalidadUi.AddCombo(biasPage, "_biasExam", 68, 286, 300);
        CalidadUi.AddLabel(biasPage, "Vigente desde", 384, 286, 90);
        _biasStart = CalidadUi.AddDate(biasPage, "_biasStart", 478, 286, DateOnly.FromDateTime(DateTime.Today));
        CalidadUi.AddLabel(biasPage, "Sesgo", 10, 322, 55);
        _biasValue = CalidadUi.AddText(biasPage, "_biasValue", 68, 322, 100, 10);
        CalidadUi.AddLabel(biasPage, "Observación", 184, 322, 80);
        _biasObs = CalidadUi.AddText(biasPage, "_biasObs", 268, 322, 400, 40);
        CalidadUi.AddButton(biasPage, "_biasNewButton", "Nuevo", 10, 362);
        CalidadUi.AddButton(biasPage, "_biasSaveButton", "Guardar", 106, 362);
        CalidadUi.AddButton(biasPage, "_biasDeleteButton", "Eliminar", 202, 362);
        CalidadUi.AddLabel(biasPage, "Rige el sesgo de mayor fecha no posterior al inicio del período analizado.", 10, 402, 700);

        _refGrid = CalidadUi.AddGrid(refPage, "_refGrid", new Rectangle(10, 10, 816, 260));
        CalidadUi.AddColumn(_refGrid, "Examen", 280);
        CalidadUi.AddColumn(_refGrid, "CVA máx.", 100);
        CalidadUi.AddColumn(_refGrid, "Error máx.", 100);
        CalidadUi.AddColumn(_refGrid, "CVB mín.", 100);
        CalidadUi.AddColumn(_refGrid, "CVB máx.", 100);
        CalidadUi.AddLabel(refPage, "Examen", 10, 286, 55);
        _refExam = CalidadUi.AddCombo(refPage, "_refExam", 68, 286, 300);
        CalidadUi.AddLabel(refPage, "CVA máx.", 10, 322, 65);
        _cvaMax = CalidadUi.AddText(refPage, "_cvaMax", 78, 322, 80, 10);
        CalidadUi.AddLabel(refPage, "Error máx.", 174, 322, 70);
        _errorMax = CalidadUi.AddText(refPage, "_errorMax", 248, 322, 80, 10);
        CalidadUi.AddLabel(refPage, "CVB mín.", 344, 322, 65);
        _cvbMin = CalidadUi.AddText(refPage, "_cvbMin", 412, 322, 80, 10);
        CalidadUi.AddLabel(refPage, "CVB máx.", 508, 322, 65);
        _cvbMax = CalidadUi.AddText(refPage, "_cvbMax", 576, 322, 80, 10);
        CalidadUi.AddButton(refPage, "_refSaveButton", "Guardar", 10, 362);
        CalidadUi.AddButton(refPage, "_refDeleteButton", "Eliminar", 106, 362);

        ResumeLayout(false);
        PerformLayout();

        Find<Button>("_biasNewButton").Click += (_, _) => NewBias();
        Find<Button>("_biasSaveButton").Click += async (_, _) => await SaveBiasAsync();
        Find<Button>("_biasDeleteButton").Click += async (_, _) => await DeleteBiasAsync();
        Find<Button>("_refSaveButton").Click += async (_, _) => await SaveReferenceAsync();
        Find<Button>("_refDeleteButton").Click += async (_, _) => await DeleteReferenceAsync();
        _biasGrid.SelectionChanged += (_, _) => ShowBias();
        _refGrid.SelectionChanged += (_, _) => ShowReference();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var items = exams.Select(e => CalidadUi.ExamItem(e.Codigo, e.Nombre)).ToList();
        CalidadUi.Fill(_biasExam, items);
        CalidadUi.Fill(_refExam, items);
        CalidadUi.SetDate(_biasStart, _calendar.Today(_timeProvider));
        await ReloadAsync(cancellationToken);
    }

    private T Find<T>(string name)
        where T : Control
    {
        return (T)Controls.Find(name, true)[0];
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        _biases = await _service.GetBiasesAsync(null, cancellationToken);
        _references = await _service.GetReferencesAsync(null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _biasGrid.Rows.Clear();

        foreach (var row in _biases)
        {
            _biasGrid.Rows.Add($"{row.Examen} - {row.ExamenNombre}", CalidadUi.Date(row.FechaInicio), row.Valor, row.Obs);
        }

        _refGrid.Rows.Clear();

        foreach (var row in _references)
        {
            _refGrid.Rows.Add($"{row.Examen} - {row.ExamenNombre}", row.CvaMax, row.ErrorMax, row.CvbMin, row.CvbMax);
        }

        ShowMessage($"Sesgos: {_biases.Count}. Variaciones aceptadas: {_references.Count}.");
    }

    private void ShowBias()
    {
        if (_biasGrid.SelectedRows.Count == 0 || _biasGrid.SelectedRows[0].Index >= _biases.Count)
        {
            return;
        }

        var bias = _biases[_biasGrid.SelectedRows[0].Index];
        CalidadUi.Select(_biasExam, bias.Examen);
        CalidadUi.SetDate(_biasStart, bias.FechaInicio);
        _biasValue.Text = bias.Valor;
        _biasObs.Text = bias.Obs;
        _previousStart = bias.FechaInicio;
    }

    private void NewBias()
    {
        _previousStart = null;
        _biasGrid.ClearSelection();
        _biasValue.Text = string.Empty;
        _biasObs.Text = string.Empty;
    }

    private async Task SaveBiasAsync()
    {
        var input = new SesgoInput(CalidadUi.Code(_biasExam), CalidadUi.Date(_biasStart), _biasValue.Text, _biasObs.Text);
        var previous = _previousStart;

        if (await RunAsync(async token =>
            {
                await _service.SaveBiasAsync(input, previous, token);
                await ReloadAsync(token);
            }))
        {
            _previousStart = null;
            ShowMessage("Sesgo guardado.");
        }
    }

    private async Task DeleteBiasAsync()
    {
        var exam = CalidadUi.Code(_biasExam);
        var start = CalidadUi.Date(_biasStart);

        if (_previousStart is null)
        {
            ShowMessage("Elija el sesgo que se elimina.");
            return;
        }

        if (!Confirm("Eliminar sesgo", $"Se elimina el sesgo de {exam} desde el {CalidadUi.Date(start)}."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.DeleteBiasAsync(exam, start, token);
                await ReloadAsync(token);
            }))
        {
            _previousStart = null;
            ShowMessage("Sesgo eliminado.");
        }
    }

    private void ShowReference()
    {
        if (_refGrid.SelectedRows.Count == 0 || _refGrid.SelectedRows[0].Index >= _references.Count)
        {
            return;
        }

        var reference = _references[_refGrid.SelectedRows[0].Index];
        CalidadUi.Select(_refExam, reference.Examen);
        _cvaMax.Text = reference.CvaMax;
        _errorMax.Text = reference.ErrorMax;
        _cvbMin.Text = reference.CvbMin;
        _cvbMax.Text = reference.CvbMax;
    }

    private async Task SaveReferenceAsync()
    {
        var reference = new ReferenciaVariacion
        {
            Examen = CalidadUi.Code(_refExam),
            CvaMax = _cvaMax.Text,
            ErrorMax = _errorMax.Text,
            CvbMin = _cvbMin.Text,
            CvbMax = _cvbMax.Text,
        };

        if (await RunAsync(async token =>
            {
                await _service.SaveReferenceAsync(reference, token);
                await ReloadAsync(token);
            }))
        {
            ShowMessage("Variación aceptada guardada.");
        }
    }

    private async Task DeleteReferenceAsync()
    {
        var exam = CalidadUi.Code(_refExam);

        if (!Confirm("Eliminar variación", $"Se elimina la variación aceptada del examen {exam}."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.DeleteReferenceAsync(exam, token);
                await ReloadAsync(token);
            }))
        {
            ShowMessage("Variación aceptada eliminada.");
        }
    }
}
