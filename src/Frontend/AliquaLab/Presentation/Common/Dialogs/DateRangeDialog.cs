using System.ComponentModel;
using AliquaLab.Application.Common.Time;

namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>
/// Selección de un rango de fechas, ambas inclusive. Parte con el día clínico de hoy. Los valores de
/// <see cref="From"/> y <see cref="To"/> son válidos cuando se cierra con <see cref="DialogResult.OK"/>.
/// </summary>
public sealed class DateRangeDialog : DialogBase
{
    public const string InvalidRangeMessage = "La fecha inicial no puede ser posterior a la fecha final.";

    private readonly DateTimePicker _fromPicker;
    private readonly DateTimePicker _toPicker;
    private readonly Label _messageLabel;

    public DateRangeDialog(TimeProvider timeProvider, ClinicalCalendar calendar)
    {
        Name = "DateRangeDialog";
        Text = "Rango de fechas";
        ClientSize = new Size(300, 148);

        var today = calendar.Today(timeProvider);
        _fromPicker = CreatePicker("_fromPicker", 16, 0);
        _toPicker = CreatePicker("_toPicker", 48, 1);
        From = today;
        To = today;

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            ForeColor = Color.Firebrick,
            Bounds = new Rectangle(16, 72, 268, 34),
        };

        Controls.Add(new Label { Text = "Desde", AutoSize = true, Location = new Point(16, 20) });
        Controls.Add(_fromPicker);
        Controls.Add(new Label { Text = "Hasta", AutoSize = true, Location = new Point(16, 52) });
        Controls.Add(_toPicker);
        Controls.Add(_messageLabel);
        AddButtons("Aceptar", top: 108, right: 284);

        _fromPicker.ValueChanged += (_, _) => _messageLabel.Text = string.Empty;
        _toPicker.ValueChanged += (_, _) => _messageLabel.Text = string.Empty;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateOnly From
    {
        get => DateOnly.FromDateTime(_fromPicker.Value);
        set => _fromPicker.Value = value.ToDateTime(TimeOnly.MinValue);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateOnly To
    {
        get => DateOnly.FromDateTime(_toPicker.Value);
        set => _toPicker.Value = value.ToDateTime(TimeOnly.MinValue);
    }

    protected override bool TryCommit()
    {
        if (From <= To)
        {
            return true;
        }

        _messageLabel.Text = InvalidRangeMessage;
        return false;
    }

    private static DateTimePicker CreatePicker(string name, int top, int tabIndex)
    {
        return new DateTimePicker
        {
            Name = name,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd'-'MM'-'yyyy",
            Bounds = new Rectangle(80, top, 130, 23),
            TabIndex = tabIndex,
        };
    }
}
