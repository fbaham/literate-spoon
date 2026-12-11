using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Parametrizacion;

/// <summary>Meses con tablas de órdenes y creación de uno nuevo (la pestaña "Mensuales" de <c>Menu51</c>).</summary>
public class PeriodosDialog : DialogBase
{
    private readonly IParametrizacionSistemaService _parameters;
    private readonly ListBox _periodList;
    private readonly NumericUpDown _monthNumber;
    private readonly NumericUpDown _yearNumber;
    private readonly Label _messageLabel;
    private bool _loaded;

    public PeriodosDialog(IParametrizacionSistemaService parameters, ILogger<PeriodosDialog> logger)
        : base(logger)
    {
        _parameters = parameters;

        SuspendLayout();
        Name = "PeriodosDialog";
        Text = "Períodos mensuales";
        ClientSize = new Size(320, 380);

        _periodList = new ListBox { Name = "_periodList", Bounds = new Rectangle(12, 32, 296, 214), TabIndex = 0 };
        _monthNumber = new NumericUpDown { Name = "_monthNumber", Minimum = 1, Maximum = 12, Bounds = new Rectangle(52, 258, 55, 23), TabIndex = 1 };
        _yearNumber = new NumericUpDown { Name = "_yearNumber", Minimum = 2000, Maximum = 2099, Bounds = new Rectangle(160, 258, 70, 23), TabIndex = 2 };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 290, 296, 48) };
        Controls.AddRange(
        [
            new Label { Text = "Períodos creados", Bounds = new Rectangle(12, 10, 200, 20) },
            _periodList,
            new Label { Text = "Mes", Bounds = new Rectangle(12, 261, 36, 20) },
            _monthNumber,
            new Label { Text = "Año", Bounds = new Rectangle(122, 261, 36, 20) },
            _yearNumber,
            _messageLabel,
        ]);
        AddButtons("Crear", top: 344, right: 308);
        Controls["_cancelButton"]!.Text = "Cerrar";
        // Enter no crea tablas.
        AcceptButton = null;
        SetEnabled(false);

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Pregunta antes de crear las tablas; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await ReloadAsync(cancellationToken);
        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(_loaded && !busy);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override bool TryCommit()
    {
        _ = CreateAsync();

        // El diálogo queda abierto para ver el resultado.
        return false;
    }

    private static string Title(PeriodoMensual period)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{period.Month:00}-{period.Year}");
    }

    private void SetEnabled(bool enabled)
    {
        _monthNumber.Enabled = _yearNumber.Enabled = enabled;
        Controls["_acceptButton"]!.Enabled = enabled;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    /// <summary>Lista los períodos, el más reciente primero, y propone el que sigue.</summary>
    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        var periods = await _parameters.GetPeriodsAsync(cancellationToken);
        var next = await _parameters.GetNextPeriodAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _periodList.Items.Clear();
        _periodList.Items.AddRange([.. periods.Reverse().Select(p => (object)Title(p))]);
        _yearNumber.Value = Math.Clamp(next.Year, (int)_yearNumber.Minimum, (int)_yearNumber.Maximum);
        _monthNumber.Value = next.Month;
    }

    private async Task CreateAsync()
    {
        var period = new PeriodoMensual((int)_yearNumber.Value, (int)_monthNumber.Value);

        if (!Confirm("Crear período", $"Se crearán las tablas del período {Title(period)}. ¿Continuar?"))
        {
            return;
        }

        ShowMessage(string.Empty);

        await RunAsync(async cancellationToken =>
        {
            var created = await _parameters.CreatePeriodAsync(period, cancellationToken);
            await ReloadAsync(cancellationToken);
            ShowMessage(created ? $"Período {Title(period)} creado." : $"El período {Title(period)} ya existía.");
        });
    }
}
