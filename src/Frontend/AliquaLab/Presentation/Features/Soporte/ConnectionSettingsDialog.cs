using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Soporte;

/// <summary>
/// Cambio de la conexión a la base (reemplaza <c>Ventana_Servidor</c>). La clave se escribe enmascarada, no se muestra
/// ni se registra y solo se guarda cifrada con DPAPI después de probar la conexión y de confirmar el cambio. Surte
/// efecto al reiniciar la aplicación.
/// </summary>
public class ConnectionSettingsDialog : DialogBase
{
    private readonly ISoporteService _service;
    private readonly Label _currentLabel;
    private readonly TextBox _serverText;
    private readonly TextBox _databaseText;
    private readonly CheckBox _integratedCheck;
    private readonly TextBox _userText;
    private readonly TextBox _passwordText;
    private readonly CheckBox _encryptCheck;
    private readonly CheckBox _trustCheck;
    private readonly Button _testButton;
    private readonly Button _clearButton;
    private readonly Label _messageLabel;

    public ConnectionSettingsDialog(ISoporteService service, ILogger<ConnectionSettingsDialog> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "ConnectionSettingsDialog";
        Text = "Cambiar conexión a la base de datos";
        ClientSize = new Size(480, 420);

        _currentLabel = new Label { Name = "_currentLabel", Bounds = new Rectangle(12, 10, 456, 52), AutoEllipsis = true };
        _serverText = new TextBox { Name = "_serverText", MaxLength = 128, Bounds = new Rectangle(130, 70, 338, 23), TabIndex = 0 };
        _databaseText = new TextBox { Name = "_databaseText", MaxLength = 128, Bounds = new Rectangle(130, 100, 338, 23), TabIndex = 1 };
        _integratedCheck = new CheckBox
        {
            Name = "_integratedCheck", Text = "Autenticación de Windows", AutoSize = true,
            Location = new Point(130, 130), TabIndex = 2,
        };
        _userText = new TextBox { Name = "_userText", MaxLength = 128, Bounds = new Rectangle(130, 158, 338, 23), TabIndex = 3 };
        _passwordText = new TextBox
        {
            Name = "_passwordText", MaxLength = 128, UseSystemPasswordChar = true, Bounds = new Rectangle(130, 188, 338, 23),
            TabIndex = 4,
        };
        _encryptCheck = new CheckBox
        {
            Name = "_encryptCheck", Text = "Cifrar la conexión", AutoSize = true, Checked = true,
            Location = new Point(130, 220), TabIndex = 5,
        };
        _trustCheck = new CheckBox
        {
            Name = "_trustCheck", Text = "Confiar en el certificado del servidor", AutoSize = true,
            Location = new Point(130, 244), TabIndex = 6,
        };
        _testButton = new Button
        {
            Name = "_testButton", Text = "Probar conexión", Bounds = new Rectangle(130, 276, 120, 27), TabIndex = 7,
        };
        _clearButton = new Button
        {
            Name = "_clearButton", Text = "Quitar la guardada", Bounds = new Rectangle(258, 276, 130, 27), TabIndex = 8,
        };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 314, 456, 60) };

        _integratedCheck.CheckedChanged += (_, _) => UpdateAuthentication();
        _testButton.Click += async (_, _) => await TestAsync();
        _clearButton.Click += async (_, _) => await ClearAsync();

        Controls.AddRange(
        [
            _currentLabel,
            new Label { Text = "Servidor", Bounds = new Rectangle(12, 73, 110, 20) },
            _serverText,
            new Label { Text = "Base de datos", Bounds = new Rectangle(12, 103, 110, 20) },
            _databaseText,
            _integratedCheck,
            new Label { Text = "Usuario", Bounds = new Rectangle(12, 161, 110, 20) },
            _userText,
            new Label { Text = "Clave", Bounds = new Rectangle(12, 191, 110, 20) },
            _passwordText,
            _encryptCheck,
            _trustCheck,
            _testButton,
            _clearButton,
            _messageLabel,
        ]);
        AddButtons("Guardar", top: 382, right: 468);
        Controls["_cancelButton"]!.Text = "Cerrar";
        UpdateAuthentication();

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Pregunta antes de cambiar la conexión; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override Task LoadAsync(CancellationToken cancellationToken)
    {
        var current = _service.GetConnection();
        _currentLabel.Text = "En uso: " + current.Servidor + " / " + current.BaseDatos
            + (current.SeguridadIntegrada ? " (autenticación de Windows)" : " (usuario " + current.Usuario + ")")
            + Environment.NewLine
            + (current.HayArchivoProtegido ? "Hay una conexión guardada (cifrada con DPAPI)." : "No hay conexión guardada.")
            + (current.CambioPendiente ? " Reinicie la aplicación para aplicar el cambio." : string.Empty);
        _serverText.Text = current.Servidor;
        _databaseText.Text = current.BaseDatos;
        _integratedCheck.Checked = current.SeguridadIntegrada;
        _userText.Text = current.Usuario;
        _encryptCheck.Checked = current.Cifrar;
        _trustCheck.Checked = current.ConfiarCertificado;
        // La clave nunca se muestra: hay que escribirla de nuevo.
        _passwordText.Clear();

        return Task.CompletedTask;
    }

    protected override void OnBusyChanged(bool busy)
    {
        foreach (var control in new Control[]
        {
            _serverText, _databaseText, _integratedCheck, _userText, _passwordText, _encryptCheck, _trustCheck,
            _testButton, _clearButton, Controls["_acceptButton"]!,
        })
        {
            control.Enabled = !busy;
        }

        if (!busy)
        {
            UpdateAuthentication();
        }
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override bool TryCommit()
    {
        _ = SaveAsync();

        // El diálogo queda abierto para ver el resultado.
        return false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _passwordText?.Clear();
        }

        base.Dispose(disposing);
    }

    private void UpdateAuthentication()
    {
        _userText.Enabled = _passwordText.Enabled = !_integratedCheck.Checked;
    }

    private void ShowMessage(string message, bool ok)
    {
        _messageLabel.ForeColor = ok ? Color.DarkGreen : Color.Firebrick;
        _messageLabel.Text = message;
    }

    private ConexionPropuesta ReadForm() => new(
        _serverText.Text, _databaseText.Text, _integratedCheck.Checked, _userText.Text, _passwordText.Text,
        _encryptCheck.Checked, _trustCheck.Checked);

    private async Task TestAsync()
    {
        ShowMessage(string.Empty, true);
        var connection = ReadForm();

        await RunAsync(async cancellationToken =>
        {
            var result = await _service.TestConnectionAsync(connection, cancellationToken);
            ShowMessage(
                result.Exito ? result.Mensaje + $" (SQL Server {result.VersionServidor})" : result.Mensaje,
                result.Exito && result.EsBaseDeLaboratorio);
        });
    }

    private async Task SaveAsync()
    {
        ShowMessage(string.Empty, true);

        if (!Confirm(
            "Cambiar conexión",
            "Se probará la conexión y, si responde, se guardará cifrada para este usuario de Windows. "
            + "El cambio se aplica al reiniciar AliquaLab. ¿Continuar?"))
        {
            return;
        }

        var connection = ReadForm();

        await RunAsync(async cancellationToken =>
        {
            var result = await _service.SaveConnectionAsync(connection, true, cancellationToken);
            _passwordText.Clear();
            ShowMessage(result.Mensaje, true);
        });
    }

    private async Task ClearAsync()
    {
        ShowMessage(string.Empty, true);

        if (!Confirm(
            "Quitar conexión guardada",
            "Se eliminará la conexión guardada; al reiniciar se usará la configuración de la aplicación. ¿Continuar?"))
        {
            return;
        }

        await RunAsync(cancellationToken =>
        {
            var result = _service.ClearSavedConnection(true);
            ShowMessage(result.Mensaje, true);

            return Task.CompletedTask;
        });
    }
}
