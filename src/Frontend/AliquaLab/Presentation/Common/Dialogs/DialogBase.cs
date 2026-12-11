using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>Aspecto y botones comunes de los diálogos de selección.</summary>
public class DialogBase : FormBase
{
    protected DialogBase()
        : this(NullLogger.Instance)
    {
    }

    /// <summary>Para los diálogos que ejecutan operaciones y deben dejar los errores inesperados en la bitácora.</summary>
    protected DialogBase(ILogger logger)
        : base(logger)
    {
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
    }

    /// <summary>Agrega los botones de aceptar y cancelar (Enter y Escape) alineados a la derecha.</summary>
    protected void AddButtons(string acceptText, int top, int right)
    {
        var cancel = new Button
        {
            Name = "_cancelButton",
            Text = "Cancelar",
            Bounds = new Rectangle(right - 90, top, 90, 27),
            DialogResult = DialogResult.Cancel,
            TabIndex = 101,
        };
        cancel.Click += (_, _) => Close();

        var accept = new Button
        {
            Name = "_acceptButton",
            Text = acceptText,
            Bounds = new Rectangle(right - 186, top, 90, 27),
            TabIndex = 100,
        };
        accept.Click += (_, _) => Accept();

        Controls.Add(accept);
        Controls.Add(cancel);
        AcceptButton = accept;
        CancelButton = cancel;
    }

    /// <summary>Valida y guarda la selección; si devuelve <c>false</c> el diálogo sigue abierto.</summary>
    protected virtual bool TryCommit()
    {
        return true;
    }

    protected void Accept()
    {
        if (!TryCommit())
        {
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
