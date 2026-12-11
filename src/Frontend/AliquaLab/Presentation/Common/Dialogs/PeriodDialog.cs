using System.ComponentModel;
using System.Globalization;
using AliquaLab.Application.Common.Time;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>Alcance del período: un mes (tablas <c>AAAAMM</c>) o un año completo (tablas <c>AAAA</c>).</summary>
public enum PeriodScope
{
    Monthly,
    Annual,
}

/// <summary>
/// Selección de un período mensual o anual (reemplaza <c>Ventana_Periodos</c>). Parte en el mes clínico actual y no
/// admite años anteriores a 2000.
/// </summary>
public sealed class PeriodDialog : DialogBase
{
    public const int MinYear = 2000;
    public const string InvalidYearMessage = "Indique un año de 4 dígitos, desde 2000.";

    private static readonly string[] MonthNames =
    [
        "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
        "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre",
    ];

    private readonly Label _monthLabel;
    private readonly ComboBox _monthCombo;
    private readonly TextBox _yearTextBox;
    private readonly Label _messageLabel;
    private PeriodScope _scope = PeriodScope.Monthly;

    public PeriodDialog(TimeProvider timeProvider, ClinicalCalendar calendar)
    {
        Name = "PeriodDialog";
        Text = "Período";
        ClientSize = new Size(300, 148);

        var today = calendar.Today(timeProvider);

        _monthLabel = new Label { Name = "_monthLabel", Text = "Mes", AutoSize = true, Location = new Point(16, 20) };
        _monthCombo = new ComboBox
        {
            Name = "_monthCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(64, 16, 130, 23),
            TabIndex = 0,
        };
        _monthCombo.Items.AddRange(MonthNames);
        _monthCombo.SelectedIndex = today.Month - 1;

        _yearTextBox = new TextBox
        {
            Name = "_yearTextBox",
            MaxLength = 4,
            Bounds = new Rectangle(64, 48, 60, 23),
            Text = today.Year.ToString(CultureInfo.InvariantCulture),
            TabIndex = 1,
        };
        _yearTextBox.TextChanged += (_, _) => _messageLabel!.Text = string.Empty;

        var previous = new Button { Name = "_previousButton", Text = "<", Bounds = new Rectangle(208, 15, 36, 25), TabIndex = 2 };
        previous.Click += (_, _) => StepPeriod(-1);
        var next = new Button { Name = "_nextButton", Text = ">", Bounds = new Rectangle(248, 15, 36, 25), TabIndex = 3 };
        next.Click += (_, _) => StepPeriod(1);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            ForeColor = Color.Firebrick,
            Bounds = new Rectangle(16, 78, 268, 20),
        };

        Controls.Add(_monthLabel);
        Controls.Add(_monthCombo);
        Controls.Add(new Label { Text = "Año", AutoSize = true, Location = new Point(16, 52) });
        Controls.Add(_yearTextBox);
        Controls.Add(previous);
        Controls.Add(next);
        Controls.Add(_messageLabel);
        AddButtons("Seleccionar", top: 108, right: 284);
    }

    /// <summary>Se fija antes de mostrar el diálogo. En alcance anual no se pide el mes.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PeriodScope Scope
    {
        get => _scope;
        set
        {
            _scope = value;
            _monthLabel.Visible = value == PeriodScope.Monthly;
            _monthCombo.Visible = value == PeriodScope.Monthly;
        }
    }

    /// <summary>Año elegido; válido cuando se cierra con <see cref="DialogResult.OK"/>.</summary>
    public int SelectedYear { get; private set; }

    /// <summary>Mes elegido; <c>null</c> en alcance anual. Válido cuando se cierra con <see cref="DialogResult.OK"/>.</summary>
    public PeriodoMensual? SelectedPeriod { get; private set; }

    protected override bool TryCommit()
    {
        if (!TryReadYear(out var year))
        {
            _messageLabel.Text = InvalidYearMessage;
            return false;
        }

        SelectedYear = year;
        SelectedPeriod = _scope == PeriodScope.Monthly ? new PeriodoMensual(year, _monthCombo.SelectedIndex + 1) : null;
        return true;
    }

    private bool TryReadYear(out int year)
    {
        return int.TryParse(_yearTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out year)
            && year is >= MinYear and <= PeriodoMensual.MaxYear;
    }

    /// <summary>Avanza o retrocede un mes (o un año, en alcance anual) sin salir del rango admitido.</summary>
    private void StepPeriod(int step)
    {
        if (!TryReadYear(out var year))
        {
            _messageLabel.Text = InvalidYearMessage;
            return;
        }

        var month = _monthCombo.SelectedIndex + 1;
        var months = _scope == PeriodScope.Monthly ? step : step * 12;
        var index = (year * 12) + (month - 1) + months;

        if (index < MinYear * 12 || index >= (PeriodoMensual.MaxYear + 1) * 12)
        {
            return;
        }

        _monthCombo.SelectedIndex = index % 12;
        _yearTextBox.Text = (index / 12).ToString(CultureInfo.InvariantCulture);
    }
}
