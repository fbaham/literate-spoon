using System.ComponentModel;
using AliquaLab.Application.Common.Time;

namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>
/// Selección de una fecha en un calendario (reemplaza <c>Ventana_Calendario</c>). Un clic en un día la elige y cierra;
/// con el teclado se confirma con Aceptar. Parte en el día clínico de hoy.
/// </summary>
public sealed class CalendarDialog : DialogBase
{
    private readonly MonthCalendar _monthCalendar;

    public CalendarDialog(TimeProvider timeProvider, ClinicalCalendar calendar)
    {
        Name = "CalendarDialog";
        Text = "Calendario";

        _monthCalendar = new MonthCalendar
        {
            Name = "_monthCalendar",
            MaxSelectionCount = 1,
            Location = new Point(16, 16),
            TodayDate = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue),
            TabIndex = 0,
        };
        SelectedDate = calendar.Today(timeProvider);
        _monthCalendar.DateSelected += (_, _) => Accept();

        Controls.Add(_monthCalendar);
        ClientSize = new Size(260, 230);
        AddButtons("Aceptar", top: 190, right: 244);
    }

    /// <summary>Fecha marcada; es la elegida cuando se cierra con <see cref="DialogResult.OK"/>.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateOnly SelectedDate
    {
        get => DateOnly.FromDateTime(_monthCalendar.SelectionStart);
        set => _monthCalendar.SetDate(value.ToDateTime(TimeOnly.MinValue));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // El tamaño del calendario depende de la fuente y la escala: la ventana se ajusta a él.
        var gap = LogicalToDeviceUnits(16);
        var buttons = Controls.OfType<Button>().ToList();
        var width = Math.Max(_monthCalendar.Width + (2 * gap), buttons.Sum(b => b.Width) + (3 * gap));
        var top = _monthCalendar.Bottom + gap;

        ClientSize = new Size(width, top + buttons[0].Height + gap);
        _monthCalendar.Left = (width - _monthCalendar.Width) / 2;

        var right = width - gap;

        foreach (var button in new[] { (Button)CancelButton!, (Button)AcceptButton! })
        {
            button.Location = new Point(right - button.Width, top);
            right = button.Left - LogicalToDeviceUnits(6);
        }
    }
}
