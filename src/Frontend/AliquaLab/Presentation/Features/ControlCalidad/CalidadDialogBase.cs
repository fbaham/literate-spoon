using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Base de las ventanas de mantenimiento del control de calidad: mensajes en una línea de estado (sin cuadros
/// emergentes), botones deshabilitados mientras hay una operación en curso y confirmación antes de eliminar.
/// </summary>
public abstract class CalidadDialogBase : DialogBase
{
    public const string CloseButtonName = "_closeButton";

    private readonly Label _messageLabel;

    protected CalidadDialogBase(ILogger logger, string name, string title, Size clientSize)
        : base(logger)
    {
        Name = name;
        Text = title;
        ClientSize = clientSize;
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, clientSize.Height - 36, clientSize.Width - 120, 30),
        };
        Controls.Add(_messageLabel);

        var close = new Button
        {
            Name = CloseButtonName,
            Text = "Cerrar",
            Bounds = new Rectangle(clientSize.Width - 102, clientSize.Height - 38, 90, 27),
        };
        close.Click += (_, _) => Close();
        Controls.Add(close);
        CancelButton = close;
    }

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetButtonsEnabled(this, !busy);
    }

    private static void SetButtonsEnabled(Control root, bool enabled)
    {
        foreach (Control child in root.Controls)
        {
            if (child is Button { Name: not CloseButtonName } button)
            {
                button.Enabled = enabled;
            }

            SetButtonsEnabled(child, enabled);
        }
    }
}
