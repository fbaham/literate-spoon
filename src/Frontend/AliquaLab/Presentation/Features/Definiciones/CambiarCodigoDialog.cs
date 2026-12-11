using System.ComponentModel;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Presentation.Common.Dialogs;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Pide el código nuevo de un centro; el cambio lo confirma y ejecuta quien abre el diálogo.</summary>
public class CambiarCodigoDialog : DialogBase
{
    private readonly Label _currentLabel;
    private readonly TextBox _codeTextBox;
    private readonly Label _messageLabel;

    public CambiarCodigoDialog()
    {
        SuspendLayout();
        Name = "CambiarCodigoDialog";
        Text = "Cambiar código";
        ClientSize = new Size(300, 140);

        _currentLabel = new Label { Name = "_currentLabel", Bounds = new Rectangle(12, 14, 276, 20) };
        var label = new Label { Text = "Código nuevo", Bounds = new Rectangle(12, 45, 100, 20) };
        _codeTextBox = new TextBox
        {
            Name = "_codeTextBox",
            Bounds = new Rectangle(118, 42, 80, 23),
            MaxLength = CentroValidator.MaxCodeLength,
            TabIndex = 0,
        };
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 74, 276, 20),
            ForeColor = Color.Firebrick,
        };
        Controls.AddRange([_currentLabel, label, _codeTextBox, _messageLabel]);
        AddButtons("Aceptar", 102, 288);

        ResumeLayout(false);
        PerformLayout();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string CurrentCode { get; set; } = string.Empty;

    public string NewCode => _codeTextBox.Text.Trim();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _currentLabel.Text = $"Código actual: {CurrentCode}";
    }

    protected override bool TryCommit()
    {
        if (NewCode.Length == 0)
        {
            _messageLabel.Text = "Escriba el código nuevo.";
            return false;
        }

        return true;
    }
}
