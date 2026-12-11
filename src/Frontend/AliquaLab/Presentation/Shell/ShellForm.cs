using System.Globalization;
using System.Net;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Shell;

/// <summary>
/// Ventana principal (reemplaza <c>Menu00_Base</c>): menú de módulos según el perfil y barra de estado. Cerrarla, por
/// cualquier vía, registra la salida de la sesión.
/// </summary>
public partial class ShellForm : Form
{
    private const string PendingText = "Pendiente de migración";
    private const string ForbiddenText = "Sin permiso";

    /// <summary>Grupos y módulos del menú, con los rótulos del legacy.</summary>
    private static readonly (string Title, (Modulo Module, string Title)[] Modules)[] MenuGroups =
    [
        ("Operaciones",
        [
            (Modulo.Citaciones, "Citaciones (Agendamiento)"),
            (Modulo.Cotizaciones, "Cotizaciones"),
            (Modulo.TomaMuestras, "Toma de Muestras"),
            (Modulo.RecepcionMuestras, "Recepción de Muestras"),
            (Modulo.Atencion, "Atención de Rutina"),
        ]),
        ("Procesos",
        [
            (Modulo.Transferencias, "Transferencias"),
            (Modulo.Respaldos, "Respaldos"),
            (Modulo.Intercambios, "Intercambios"),
            (Modulo.AuditoriaSesiones, "Registro de Sesiones"),
        ]),
        ("Estadísticas",
        [
            (Modulo.EstadisticaGeneral, "Estadística General"),
            (Modulo.EstadisticaEspecifica, "Estadística Específica"),
            (Modulo.EstadisticaValorizada, "Estadística Valorizada"),
            (Modulo.ControlCalidad, "Control de Calidad"),
        ]),
        ("Parametrización",
        [
            (Modulo.ParametrizacionSistema, "Configuración Global"),
            (Modulo.ParametrizacionLocal, "Configuración Local"),
            (Modulo.Soporte, "Soporte"),
        ]),
        ("Formatos",
        [
            (Modulo.FormatoInformes, "Formato de Informes"),
            (Modulo.FormatoPlanillas, "Formato de Planillas"),
            (Modulo.FormatoListados, "Formato de Listados"),
            (Modulo.FormatoEtiquetas, "Formato de Etiquetas"),
            (Modulo.FormatoComprobantes, "Formato de Recibos"),
        ]),
        ("Definiciones",
        [
            (Modulo.DefinicionesBasicas, "Definiciones Básicas"),
            (Modulo.DefinicionesConstituyentes, "Definiciones Constituyentes"),
            (Modulo.DefinicionesAdicionales, "Definiciones Adicionales"),
            (Modulo.DefinicionesComplementarias, "Definiciones Complementarias"),
            (Modulo.DefinicionesCostos, "Definiciones de Elementos de Costos"),
            (Modulo.Usuarios, "Definición de Usuarios"),
            (Modulo.Pacientes, "Definición de Pacientes"),
        ]),
        ("Prestaciones",
        [
            (Modulo.PrestacionesDefinicion, "Definición de Prestaciones"),
            (Modulo.PrestacionesValorizacion, "Valorización de Prestaciones"),
        ]),
        ("Equipos",
        [
            (Modulo.ConexionEquipos, "Configuración de AutoAnalizadores"),
            (Modulo.ComunicacionEquipos, "Registro de Comunicaciones"),
        ]),
        ("Ayuda",
        [
            (Modulo.Ayuda, "Ayuda"),
        ]),
    ];

    private readonly IAuthenticationService _authentication;
    private readonly IAuthorizationService _authorization;
    private readonly IWorkstationService _workstation;
    private readonly ICurrentSession _session;
    private readonly IFormFactory _forms;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<ShellForm> _logger;
    private readonly Dictionary<Modulo, Type> _moduleForms;
    private readonly Dictionary<Modulo, Form> _openModules = [];

    private bool _signingOut;
    private bool _signedOut;

    public ShellForm(
        IAuthenticationService authentication,
        IAuthorizationService authorization,
        IWorkstationService workstation,
        ICurrentSession session,
        IFormFactory forms,
        IEnumerable<ModuleRegistration> modules,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<ShellForm> logger)
    {
        _authentication = authentication;
        _authorization = authorization;
        _workstation = workstation;
        _session = session;
        _forms = forms;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
        _moduleForms = modules.ToDictionary(m => m.Module, m => m.FormType);

        InitializeComponent();
        BuildModuleMenu();

        _userStatusLabel.Text = "Usuario: " + (_session.Current?.User.Nombre ?? string.Empty);
        ShowDate();
    }

    /// <summary>La ventana se cerró con "Cerrar sesión": corresponde volver a pedir el ingreso.</summary>
    public bool SignOutRequested { get; private set; }

    /// <summary>
    /// Abre el módulo o, si ya está abierto, lo trae al frente: hay a lo más una ventana por módulo.
    /// Devuelve <c>null</c> si el módulo aún no está migrado.
    /// </summary>
    /// <exception cref="Application.Common.Exceptions.ForbiddenAccessException">El usuario no puede abrirlo.</exception>
    public Form? OpenModule(Modulo module)
    {
        _authorization.EnsureCanAccess(module);

        if (_openModules.TryGetValue(module, out var open))
        {
            if (open.WindowState == FormWindowState.Minimized)
            {
                open.WindowState = FormWindowState.Normal;
            }

            open.Activate();
            return open;
        }

        if (!_moduleForms.TryGetValue(module, out var formType))
        {
            return null;
        }

        var form = _forms.Create(formType);
        _openModules.Add(module, form);
        form.FormClosed += (_, _) => _openModules.Remove(module);
        form.Show(this);

        return form;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _dateTimer.Start();
        await LoadWorkstationAsync();
        await OpenStartupModuleAsync();
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);

        if (_signedOut)
        {
            return;
        }

        // Un módulo abierto puede impedir el cierre.
        if (e.Cancel)
        {
            SignOutRequested = false;
            return;
        }

        if (e.CloseReason == CloseReason.WindowsShutDown)
        {
            // Windows no espera: se registra la salida antes de devolver el control, con un plazo corto.
            SignOutBeforeShutdown();
            return;
        }

        e.Cancel = true;

        if (_signingOut)
        {
            return;
        }

        _signingOut = true;
        Enabled = false;

        // Garantiza que Close() no se llame desde dentro de este mismo cierre.
        await Task.Yield();

        try
        {
            await _authentication.SignOutAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo registrar el cierre de sesión.");

            if (SignOutRequested)
            {
                // La sesión sigue abierta: no se puede pedir otro ingreso.
                SignOutRequested = false;
                _signingOut = false;
                Enabled = true;
                ShowError("No se pudo cerrar la sesión. Revise la conexión con el servidor e intente de nuevo.");
                return;
            }

            ShowError("No se pudo registrar el cierre de sesión. La aplicación se cerrará de todos modos.");
        }

        _signedOut = true;
        Close();
    }

    private void BuildModuleMenu()
    {
        foreach (var (groupTitle, modules) in MenuGroups)
        {
            var group = new ToolStripMenuItem(groupTitle);

            foreach (var (module, title) in modules)
            {
                group.DropDownItems.Add(CreateModuleItem(module, title));
            }

            _menu.Items.Add(group);
        }
    }

    private ToolStripMenuItem CreateModuleItem(Modulo module, string title)
    {
        var reason = !_authorization.CanAccess(module) ? ForbiddenText
            : !_moduleForms.ContainsKey(module) ? PendingText
            : null;

        var item = new ToolStripMenuItem(reason is null ? title : $"{title} - {reason}")
        {
            Name = "module" + module,
            Enabled = reason is null,
        };
        item.Click += (_, _) => OpenModule(module);

        return item;
    }

    private async Task LoadWorkstationAsync()
    {
        try
        {
            var info = await _workstation.GetWorkstationAsync(Dns.GetHostName());

            if (IsDisposed)
            {
                return;
            }

            var station = _session.Current?.Station ?? info.StationCode;
            _stationStatusLabel.Text = "Estación: " + station + (info.IsServer ? " (S)" : string.Empty);
            _serverStatusLabel.Text = "Servidor: " + info.ServerName;
            _clientStatusLabel.Text = string.IsNullOrWhiteSpace(info.Client.ClientName)
                ? info.Client.Description
                : $"{info.Client.ClientName} - {info.Client.Description}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudieron leer los datos de la estación.");
        }
    }

    private async Task OpenStartupModuleAsync()
    {
        try
        {
            var module = await _workstation.GetStartupModuleAsync();

            // El usuario pudo cerrar la ventana mientras se consultaba.
            if (module is { } startup && !IsDisposed && !_signingOut)
            {
                OpenModule(startup);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo abrir el ingreso predeterminado.");
        }
    }

    private void SignOutBeforeShutdown()
    {
        try
        {
            // En otro hilo para que las continuaciones no esperen al de la interfaz, que queda bloqueado.
            if (!Task.Run(() => _authentication.SignOutAsync()).Wait(TimeSpan.FromSeconds(5)))
            {
                _logger.LogWarning("El cierre de sesión no terminó antes del apagado de Windows.");
            }
        }
        catch (AggregateException ex)
        {
            _logger.LogError(ex, "No se pudo registrar el cierre de sesión.");
        }
    }

    private void ShowDate()
    {
        _dateStatusLabel.Text = "Fecha: "
            + _calendar.Today(_timeProvider).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "AliquaLab", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void DateTimer_Tick(object? sender, EventArgs e)
    {
        ShowDate();
    }

    private void SignOutMenuItem_Click(object? sender, EventArgs e)
    {
        SignOutRequested = true;
        Close();
    }

    private void ExitMenuItem_Click(object? sender, EventArgs e)
    {
        SignOutRequested = false;
        Close();
    }
}
