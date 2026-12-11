using System.Net;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Shell;

/// <summary>
/// Ingreso al sistema. Se cierra con <see cref="DialogResult.OK"/> cuando queda una sesión iniciada. Un equipo que no
/// está registrado como estación no puede ingresar.
/// </summary>
public partial class LoginForm : Form
{
    private const string UnexpectedErrorMessage =
        "No se pudo completar la operación. Revise la conexión con el servidor; los detalles quedaron en la bitácora.";

    private readonly IAuthenticationService _authentication;
    private readonly IWorkstationService _workstation;
    private readonly ILogger<LoginForm> _logger;

    private string? _station;
    private bool _signingIn;

    public LoginForm(IAuthenticationService authentication, IWorkstationService workstation, ILogger<LoginForm> logger)
    {
        _authentication = authentication;
        _workstation = workstation;
        _logger = logger;

        InitializeComponent();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadWorkstationAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Cerrar a mitad del ingreso dejaría una sesión registrada que nadie cierra.
        e.Cancel = _signingIn;
        base.OnFormClosing(e);
    }

    private async Task LoadWorkstationAsync()
    {
        ShowMessage("Comprobando la estación...", isError: false);

        try
        {
            var hostName = Dns.GetHostName();
            var info = await _workstation.GetWorkstationAsync(hostName);

            if (IsDisposed)
            {
                return;
            }

            _clientLabel.Text = info.Client.ClientName;

            if (info.StationCode is null)
            {
                _stationLabel.Text = "Estación: no registrada";
                ShowMessage(
                    $"El equipo \"{hostName}\" no está registrado como estación de trabajo. "
                    + "Pida a un administrador que lo registre y vuelva a abrir AliquaLab.",
                    isError: true);
                return;
            }

            _station = info.StationCode;
            _stationLabel.Text = "Estación: " + info.StationCode + (info.IsServer ? " (S)" : string.Empty);
            ShowMessage(string.Empty, isError: false);
            SetInputEnabled(true);
            _userTextBox.Focus();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudieron leer los datos de la estación.");

            if (!IsDisposed)
            {
                ShowMessage(UnexpectedErrorMessage, isError: true);
            }
        }
    }

    private async void SignInButton_Click(object? sender, EventArgs e)
    {
        if (_station is null || _signingIn)
        {
            return;
        }

        _signingIn = true;
        SetInputEnabled(false);
        ShowMessage("Ingresando...", isError: false);
        UseWaitCursor = true;

        try
        {
            await _authentication.SignInAsync(new SignInRequest
            {
                UserName = _userTextBox.Text.Trim(),
                Password = _passwordTextBox.Text,
                Station = _station,
            });

            _signingIn = false;
            _passwordTextBox.Clear();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ValidationException ex)
        {
            ShowFailure(string.Join(Environment.NewLine, ex.Errors.Select(error => error.Message)));
        }
        catch (Exception ex) when (ex is ForbiddenAccessException or ConflictException)
        {
            ShowFailure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falló el ingreso.");
            ShowFailure(UnexpectedErrorMessage);
        }
        finally
        {
            _signingIn = false;

            if (!IsDisposed)
            {
                UseWaitCursor = false;
            }
        }
    }

    private void ExitButton_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void ShowFailure(string message)
    {
        ShowMessage(message, isError: true);
        SetInputEnabled(true);
        _passwordTextBox.Clear();
        _passwordTextBox.Focus();
    }

    private void ShowMessage(string message, bool isError)
    {
        _messageLabel.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void SetInputEnabled(bool enabled)
    {
        _userTextBox.Enabled = enabled;
        _passwordTextBox.Enabled = enabled;
        _signInButton.Enabled = enabled;
    }
}
