using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Límites propios del laboratorio por examen y lote, calculados con las mediciones de un período (reemplaza
/// <c>Ventana_Limites</c>), y la preferencia global de la estadística (desviaciones destacadas y decimales).
/// </summary>
public class LimitesDialog : CalidadDialogBase
{
    private readonly IControlCalidadService _service;
    private readonly ComboBox _filterExam;
    private readonly DataGridView _grid;
    private readonly ComboBox _exam;
    private readonly ComboBox _lote;
    private readonly TextBox _sigla;
    private readonly TextBox _index;
    private readonly DateTimePicker _from;
    private readonly DateTimePicker _to;
    private readonly TextBox _samples;
    private readonly TextBox _mean;
    private readonly TextBox _deviation;
    private readonly TextBox _upper;
    private readonly TextBox _lower;
    private readonly CheckBox _default;
    private readonly ComboBox _sigmas;
    private readonly ComboBox _decimals;
    private IReadOnlyList<LimiteDto> _limits = [];
    private int? _calculatedSamples;

    public LimitesDialog(IControlCalidadService service, ILogger<LimitesDialog> logger)
        : base(logger, "LimitesDialog", "Control de Calidad - Límites", new Size(980, 680))
    {
        _service = service;
        var today = DateOnly.FromDateTime(DateTime.Today);

        SuspendLayout();
        CalidadUi.AddLabel(this, "Examen", 12, 10, 55);
        _filterExam = CalidadUi.AddCombo(this, "_filterExam", 70, 10, 300);
        CalidadUi.AddButton(this, "_listButton", "Listar", 380, 7);
        CalidadUi.AddLabel(this, "Desviaciones destacadas", 560, 10, 140);
        _sigmas = new ComboBox { Name = "_sigmas", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(704, 10, 44, 23) };
        _sigmas.Items.AddRange(["1", "2", "3"]);
        Controls.Add(_sigmas);
        CalidadUi.AddLabel(this, "Decimales", 760, 10, 65);
        _decimals = new ComboBox { Name = "_decimals", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(828, 10, 44, 23) };
        _decimals.Items.AddRange(["2", "3"]);
        Controls.Add(_decimals);
        CalidadUi.AddButton(this, "_savePreferenceButton", "Guardar", 878, 7, 90);

        _grid = CalidadUi.AddGrid(this, "_grid", new Rectangle(12, 42, 956, 200));
        CalidadUi.AddColumn(_grid, "Lote", 90);
        CalidadUi.AddColumn(_grid, "Examen", 170);
        CalidadUi.AddColumn(_grid, "Ranura", 50);
        CalidadUi.AddColumn(_grid, "Nombre", 230);
        CalidadUi.AddColumn(_grid, "Media", 70);
        CalidadUi.AddColumn(_grid, "Desviación", 70);
        CalidadUi.AddColumn(_grid, "Inferior", 70);
        CalidadUi.AddColumn(_grid, "Superior", 70);
        CalidadUi.AddColumn(_grid, "Predeterminado", 100);

        CalidadUi.AddLabel(this, "Examen", 12, 256, 55);
        _exam = CalidadUi.AddCombo(this, "_exam", 70, 256, 300);
        CalidadUi.AddLabel(this, "Lote", 384, 256, 35);
        _lote = CalidadUi.AddCombo(this, "_lote", 424, 256, 120);
        CalidadUi.AddLabel(this, "Sigla", 560, 256, 40);
        _sigla = CalidadUi.AddText(this, "_sigla", 604, 256, 70, 5);
        CalidadUi.AddLabel(this, "Ranura (1-10)", 690, 256, 90);
        _index = CalidadUi.AddText(this, "_index", 784, 256, 40, 2);
        _default = new CheckBox { Name = "_default", Text = "Predeterminado", Checked = true, Bounds = new Rectangle(840, 257, 126, 22) };
        Controls.Add(_default);

        CalidadUi.AddLabel(this, "Muestras (días)", 12, 292, 100);
        _samples = CalidadUi.AddText(this, "_samples", 116, 292, 50, 3);
        CalidadUi.AddButton(this, "_startButton", "Primer día", 176, 289, 90);
        _from = CalidadUi.AddDate(this, "_from", 276, 292, today.AddMonths(-1));
        CalidadUi.AddButton(this, "_endButton", "Último día", 394, 289, 90);
        _to = CalidadUi.AddDate(this, "_to", 494, 292, today);
        CalidadUi.AddButton(this, "_calculateButton", "Calcular", 614, 289, 90);
        CalidadUi.AddButton(this, "_calculateMeanButton", "Solo media y desv.", 710, 289, 140);
        CalidadUi.AddButton(this, "_fromMeanButton", "Desde media y desv.", 856, 289, 112);

        CalidadUi.AddLabel(this, "Media (X)", 12, 332, 70);
        _mean = CalidadUi.AddText(this, "_mean", 86, 332, 90, 15);
        CalidadUi.AddLabel(this, "Desviación (S)", 192, 332, 90);
        _deviation = CalidadUi.AddText(this, "_deviation", 286, 332, 90, 15);
        CalidadUi.AddLabel(this, "Superior", 392, 332, 60);
        _upper = CalidadUi.AddText(this, "_upper", 456, 332, 90, 15);
        CalidadUi.AddLabel(this, "Inferior", 562, 332, 60);
        _lower = CalidadUi.AddText(this, "_lower", 626, 332, 90, 15);

        CalidadUi.AddButton(this, "_saveButton", "Guardar límite", 12, 376, 110);
        CalidadUi.AddButton(this, "_deleteButton", "Eliminar límite", 128, 376, 110);
        CalidadUi.AddLabel(
            this,
            "El nombre del límite se arma con las muestras, la sigla y las fechas del cálculo. Borrar un límite no cambia el predeterminado.",
            12, 414, 940);

        ResumeLayout(false);
        PerformLayout();

        Find<Button>("_listButton").Click += async (_, _) => await RunAsync(ReloadAsync);
        Find<Button>("_savePreferenceButton").Click += async (_, _) => await SavePreferenceAsync();
        Find<Button>("_startButton").Click += async (_, _) => await FindStartAsync();
        Find<Button>("_endButton").Click += async (_, _) => await FindEndAsync();
        Find<Button>("_calculateButton").Click += async (_, _) => await CalculateAsync(CalculoLimite.Completo);
        Find<Button>("_calculateMeanButton").Click += async (_, _) => await CalculateAsync(CalculoLimite.MediaDesviacion);
        Find<Button>("_fromMeanButton").Click += async (_, _) => await FromMeanAsync();
        Find<Button>("_saveButton").Click += async (_, _) => await SaveAsync();
        Find<Button>("_deleteButton").Click += async (_, _) => await DeleteAsync();
        _grid.SelectionChanged += (_, _) => ShowSelected();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        var lotes = await _service.GetLotesAsync(cancellationToken);
        var preference = await _service.GetPreferenceAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var items = exams.Select(e => CalidadUi.ExamItem(e.Codigo, e.Nombre)).ToList();
        CalidadUi.Fill(_filterExam, items, "(todos)");
        CalidadUi.Fill(_exam, items);
        CalidadUi.Fill(_lote, lotes.Select(l => new LookupItem(l, l)));
        _sigmas.SelectedItem = preference.Sigmas.ToString(CultureInfo.InvariantCulture);
        _decimals.SelectedItem = preference.Decimales.ToString(CultureInfo.InvariantCulture);
        await ReloadAsync(cancellationToken);
    }

    private T Find<T>(string name)
        where T : Control
    {
        return (T)Controls.Find(name, true)[0];
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        var exam = CalidadUi.Code(_filterExam);
        _limits = await _service.GetLimitsAsync(exam.Length == 0 ? null : exam, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _grid.Rows.Clear();

        foreach (var row in _limits)
        {
            _grid.Rows.Add(
                row.Lote, $"{row.Examen} - {row.ExamenNombre}", row.Indice, row.Nombre, row.Media, row.Desviacion, row.Inferior,
                row.Superior, row.EsPredeterminado ? "Sí" : string.Empty);
        }

        ShowMessage($"Límites: {_limits.Count}.");
    }

    private void ShowSelected()
    {
        if (_grid.SelectedRows.Count == 0 || _grid.SelectedRows[0].Index >= _limits.Count)
        {
            return;
        }

        var limit = _limits[_grid.SelectedRows[0].Index];
        CalidadUi.Select(_exam, limit.Examen);
        CalidadUi.Select(_lote, limit.Lote);
        _sigla.Text = limit.Tecnica;
        _index.Text = limit.Indice.ToString(CultureInfo.InvariantCulture);
        _default.Checked = limit.EsPredeterminado;
        _mean.Text = limit.Media;
        _deviation.Text = limit.Desviacion;
        _upper.Text = limit.Superior;
        _lower.Text = limit.Inferior;

        if (ControlCalidadEstadistica.ParseNombreLimite(limit.Nombre) is { } parts)
        {
            _samples.Text = parts.Muestras;
            _calculatedSamples = null;

            if (DateOnly.TryParseExact(parts.Desde, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from))
            {
                CalidadUi.SetDate(_from, from);
            }

            if (DateOnly.TryParseExact(parts.Hasta, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to))
            {
                CalidadUi.SetDate(_to, to);
            }
        }
    }

    private async Task SavePreferenceAsync()
    {
        if (_sigmas.SelectedItem is not string sigmas || _decimals.SelectedItem is not string decimals)
        {
            return;
        }

        var preference = new PreferenciaControl(
            int.Parse(sigmas, CultureInfo.InvariantCulture), int.Parse(decimals, CultureInfo.InvariantCulture));

        if (await RunAsync(token => _service.SavePreferenceAsync(preference, token)))
        {
            ShowMessage("Preferencia guardada.");
        }
    }

    private async Task FindStartAsync()
    {
        var exam = CalidadUi.Code(_exam);
        var lote = CalidadUi.Code(_lote);

        await RunAsync(async token =>
        {
            var start = await _service.GetLimitStartAsync(exam, lote, token);
            var definitions = await _service.GetLoteExamsAsync(lote, token);
            token.ThrowIfCancellationRequested();

            if (_sigla.Text.Length == 0 && definitions.FirstOrDefault(d => d.Examen == exam) is { } definition)
            {
                _sigla.Text = definition.Tecnica;
            }

            if (start is { } first)
            {
                CalidadUi.SetDate(_from, first);
                ShowMessage($"Primer día con mediciones: {CalidadUi.Date(first)}.");
            }
            else
            {
                ShowMessage("El examen no tiene mediciones en ese lote.");
            }
        });
    }

    private async Task FindEndAsync()
    {
        var exam = CalidadUi.Code(_exam);
        var lote = CalidadUi.Code(_lote);
        var from = CalidadUi.Date(_from);

        if (!int.TryParse(_samples.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var samples) || samples < 1)
        {
            ShowMessage("Indique la cantidad de muestras (días).");
            return;
        }

        await RunAsync(async token =>
        {
            var end = await _service.GetLimitEndAsync(exam, lote, from, samples, token);
            token.ThrowIfCancellationRequested();

            if (DateOnly.TryParseExact(end.Termino.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                CalidadUi.SetDate(_to, date);
            }

            ShowMessage(end.Insuficiente
                ? "Hay menos días con resultados que las muestras pedidas: se usa el último día disponible."
                : $"Último día: {CalidadUi.StoredDate(end.Termino.ToString(CultureInfo.InvariantCulture))}.");
        });
    }

    private async Task CalculateAsync(CalculoLimite mode)
    {
        var exam = CalidadUi.Code(_exam);
        var lote = CalidadUi.Code(_lote);
        var from = CalidadUi.Date(_from);
        var to = CalidadUi.Date(_to);

        await RunAsync(async token =>
        {
            var result = await _service.CalculateLimitAsync(exam, lote, from, to, mode, token);
            token.ThrowIfCancellationRequested();

            if (result.Calculo is not { } calculation)
            {
                ShowMessage("No hay mediciones habilitadas en el período.");
                return;
            }

            _mean.Text = calculation.Media;
            _deviation.Text = calculation.Desviacion;
            _upper.Text = mode == CalculoLimite.Completo ? calculation.Superior : string.Empty;
            _lower.Text = mode == CalculoLimite.Completo ? calculation.Inferior : string.Empty;
            _calculatedSamples = calculation.Muestras;
            _samples.Text = calculation.Muestras.ToString(CultureInfo.InvariantCulture);
            ShowMessage($"Calculado con {calculation.Muestras} mediciones habilitadas.");
        });
    }

    private async Task FromMeanAsync()
    {
        var mean = _mean.Text;
        var deviation = _deviation.Text;

        await RunAsync(async token =>
        {
            var limits = await _service.CalculateLimitsFromMeanAsync(mean, deviation, token);
            token.ThrowIfCancellationRequested();

            if (limits is { } result)
            {
                _upper.Text = result.Superior;
                _lower.Text = result.Inferior;
                _calculatedSamples = null;
                ShowMessage("Límites calculados con la media y la desviación escritas.");
            }
            else
            {
                ShowMessage("Escriba la media y la desviación.");
            }
        });
    }

    private async Task SaveAsync()
    {
        var input = new LimiteInput
        {
            Lote = CalidadUi.Code(_lote),
            Examen = CalidadUi.Code(_exam),
            Indice = int.TryParse(_index.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index) ? index : null,
            Desde = CalidadUi.Date(_from),
            Hasta = CalidadUi.Date(_to),
            Muestras = _calculatedSamples?.ToString(CultureInfo.InvariantCulture) ?? _samples.Text,
            Sigla = _sigla.Text,
            Inferior = _lower.Text,
            Superior = _upper.Text,
            Media = _mean.Text,
            Desviacion = _deviation.Text,
            Predeterminado = _default.Checked,
        };

        if (await RunAsync(async token =>
            {
                await _service.SaveLimitAsync(input, token);
                await ReloadAsync(token);
            }))
        {
            ShowMessage("Límite guardado.");
        }
    }

    private async Task DeleteAsync()
    {
        var exam = CalidadUi.Code(_exam);
        var lote = CalidadUi.Code(_lote);

        if (!int.TryParse(_index.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
        {
            ShowMessage("Elija el límite que se elimina.");
            return;
        }

        if (!Confirm("Eliminar límite", $"Se elimina la ranura {index} del examen {exam} en el lote {lote}."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.DeleteLimitAsync(exam, lote, index, token);
                await ReloadAsync(token);
            }))
        {
            ShowMessage("Límite eliminado.");
        }
    }
}
