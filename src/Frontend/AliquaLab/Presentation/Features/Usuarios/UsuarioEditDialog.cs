using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Usuarios;

/// <summary>
/// Alta o modificación de un usuario. Las claves nunca se cargan: al modificar, un campo vacío las conserva.
/// </summary>
public class UsuarioEditDialog : DialogBase
{
    public const string PasswordMismatchMessage = "Las dos claves no coinciden.";

    private const int MaxSignatureBytes = 2 * 1024 * 1024;

    private static readonly (string Value, string Title)[] Roles =
    [
        ("", "(ninguna)"), ("A", "Asistente"), ("TM", "Tecnólogo"), ("QF", "Químico farmacéutico"),
        ("E", "Especialista"), ("DT", "Director"), ("CT", "Consultor"), ("S", "Supervisor"),
    ];

    private static readonly (FormatoSeleccion Value, string Title)[] SelectionFormats =
    [
        (FormatoSeleccion.CompletarNombre, "Completar nombre"), (FormatoSeleccion.PrimeraLetra, "Sólo primera letra"),
        (FormatoSeleccion.Planilla, "Planilla de selección"), (FormatoSeleccion.Dictado, "Dictado"),
    ];

    private static readonly (ModoIngreso Value, string Title)[] EntryModes =
    [
        (ModoIngreso.SinDefinir, "(sin definir)"), (ModoIngreso.Integrados, "Integrados"),
        (ModoIngreso.Separados, "Separados"),
    ];

    private static readonly (Modulo? Value, string Title)[] StartupModules =
    [
        (null, "Menú principal"), (Modulo.Atencion, "Rutina atención"), (Modulo.Citaciones, "Citaciones"),
        (Modulo.TomaMuestras, "Toma de muestras"), (Modulo.RecepcionMuestras, "Recepción de muestras"),
        (Modulo.EstadisticaGeneral, "Estadística general"), (Modulo.EstadisticaEspecifica, "Estadística específica"),
        (Modulo.EstadisticaValorizada, "Estadística valorizada"), (Modulo.ControlCalidad, "Control de calidad"),
    ];

    private readonly IUsuarioService _users;
    private readonly IFileDialogService _fileDialogs;
    private readonly Panel _content;
    private readonly TextBox _codeTextBox;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly TextBox _confirmTextBox;
    private readonly CheckBox _enabledCheck;
    private readonly CheckBox _adminCheck;
    private readonly ComboBox _roleCombo;
    private readonly TextBox _mailTextBox;
    private readonly TextBox _mailPasswordTextBox;
    private readonly CheckBox _clearMailPasswordCheck;
    private readonly TextBox _id1TextBox;
    private readonly TextBox _id2TextBox;
    private readonly TextBox _id3TextBox;
    private readonly ComboBox _formatCombo;
    private readonly ComboBox _entryCombo;
    private readonly ComboBox _startupCombo;
    private readonly PictureBox _signaturePicture;
    private readonly ComboBox _signatureSizeCombo;
    private readonly CheckedListBox _permissionList;
    private readonly Button _pasteButton;
    private readonly Label _messageLabel;
    private readonly Permission[] _permissions = Enum.GetValues<Permission>();
    private byte[]? _newSignature;
    private bool _removeSignature;
    private bool _loaded;

    public UsuarioEditDialog(IUsuarioService users, IFileDialogService fileDialogs, ILogger<UsuarioEditDialog> logger)
        : base(logger)
    {
        _users = users;
        _fileDialogs = fileDialogs;

        SuspendLayout();
        Name = "UsuarioEditDialog";
        ClientSize = new Size(860, 590);
        _content = new Panel { Name = "_content", Bounds = new Rectangle(0, 0, 860, 520), TabIndex = 0 };

        var top = 12;
        _codeTextBox = AddText("_codeTextBox", "Código", ref top, 5, width: 80);
        _nameTextBox = AddText("_nameTextBox", "Nombre", ref top, 50);
        _passwordTextBox = AddText("_passwordTextBox", "Clave", ref top, 10, width: 140);
        _confirmTextBox = AddText("_confirmTextBox", "Repetir clave", ref top, 10, width: 140);
        _passwordTextBox.UseSystemPasswordChar = true;
        _confirmTextBox.UseSystemPasswordChar = true;
        _enabledCheck = AddCheck("_enabledCheck", "Habilitado", 130, top, 110);
        _adminCheck = AddCheck("_adminCheck", "Administrador", 250, top, 140);
        top += 28;
        _roleCombo = AddCombo("_roleCombo", "Función", ref top, Roles.Select(r => r.Title));
        _mailTextBox = AddText("_mailTextBox", "Correo", ref top, 50);
        _mailPasswordTextBox = AddText("_mailPasswordTextBox", "Clave de correo", ref top, 25, width: 180);
        _mailPasswordTextBox.UseSystemPasswordChar = true;
        _clearMailPasswordCheck = AddCheck("_clearMailPasswordCheck", "Borrar", 320, top - 28, 90);
        _id1TextBox = AddText("_id1TextBox", "Identificación 1", ref top, 50);
        _id2TextBox = AddText("_id2TextBox", "Identificación 2", ref top, 50);
        _id3TextBox = AddText("_id3TextBox", "Identificación 3", ref top, 50);
        _formatCombo = AddCombo("_formatCombo", "Selección exámenes", ref top, SelectionFormats.Select(f => f.Title));
        _entryCombo = AddCombo("_entryCombo", "Ingresos", ref top, EntryModes.Select(f => f.Title));
        _startupCombo = AddCombo("_startupCombo", "Ingreso predet.", ref top, StartupModules.Select(f => f.Title));

        AddLabel("Firma", 12, top);
        _signaturePicture = new PictureBox
        {
            Name = "_signaturePicture",
            Bounds = new Rectangle(130, top, 190, 80),
            BorderStyle = BorderStyle.FixedSingle,
            SizeMode = PictureBoxSizeMode.Zoom,
        };
        var load = new Button { Name = "_loadSignatureButton", Text = "Cargar...", Bounds = new Rectangle(328, top, 82, 25) };
        var remove = new Button { Name = "_removeSignatureButton", Text = "Quitar", Bounds = new Rectangle(328, top + 28, 82, 25) };
        _signatureSizeCombo = new ComboBox
        {
            Name = "_signatureSizeCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(328, top + 56, 58, 23),
        };
        // De 100 a 5 por ciento, de 5 en 5, como el legacy.
        _signatureSizeCombo.Items.AddRange([.. Enumerable.Range(0, 20).Select(i => (object)(100 - (i * 5)).ToString())]);
        _content.Controls.AddRange([_signaturePicture, load, remove, _signatureSizeCombo]);
        AddLabel("%", 390, top + 56, 20);

        AddLabel("Atributos", 430, 12);
        _permissionList = new CheckedListBox
        {
            Name = "_permissionList",
            Bounds = new Rectangle(430, 40, 418, 436),
            CheckOnClick = true,
            IntegralHeight = false,
            HorizontalScrollbar = true,
        };
        var all = new Button { Name = "_allButton", Text = "Todos", Bounds = new Rectangle(430, 482, 80, 27) };
        var none = new Button { Name = "_noneButton", Text = "Ninguno", Bounds = new Rectangle(516, 482, 80, 27) };
        var copy = new Button { Name = "_copyButton", Text = "Copiar", Bounds = new Rectangle(682, 482, 80, 27) };
        _pasteButton = new Button { Name = "_pasteButton", Text = "Pegar", Bounds = new Rectangle(768, 482, 80, 27) };
        _content.Controls.AddRange([_permissionList, all, none, copy, _pasteButton]);

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 524, 648, 60) };
        Controls.Add(_content);
        Controls.Add(_messageLabel);
        AddButtons("Guardar", 552, 848);

        all.Click += (_, _) => SetPermissions(_permissions);
        none.Click += (_, _) => SetPermissions([]);
        copy.Click += (_, _) =>
        {
            CopiedPermissions = CheckedPermissions();
            _pasteButton.Enabled = true;
        };
        _pasteButton.Click += (_, _) => SetPermissions(CopiedPermissions ?? []);
        load.Click += (_, _) => LoadSignature();
        remove.Click += (_, _) =>
        {
            _newSignature = null;
            _removeSignature = true;
            ShowSignature(null);
        };

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Usuario a modificar; <c>null</c> para crear uno.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? UserCode { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public UsuarioFormSettings Settings { get; set; } = new(new Dictionary<int, string>(), false);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyCollection<Permission>? CopiedPermissions { get; set; }

    /// <summary>Código del usuario grabado.</summary>
    public string? SavedCode { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        Text = UserCode is null ? "Nuevo usuario" : "Modificar usuario";
        _permissionList.Items.Clear();
        _permissionList.Items.AddRange(
            [.. _permissions.Select(p => (object)PermissionNames.Describe(p, Settings.NombresDeElementos))]);
        _pasteButton.Enabled = CopiedPermissions is not null;

        var user = UserCode is null ? null : await _users.GetAsync(UserCode, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _codeTextBox.Text = user?.Codigo ?? string.Empty;
        _codeTextBox.ReadOnly = user is not null;
        _nameTextBox.Text = user?.Nombre ?? string.Empty;
        _enabledCheck.Checked = user?.Habilitado ?? true;
        _adminCheck.Checked = user?.EsAdministrador ?? false;
        _enabledCheck.Enabled = _adminCheck.Enabled = user?.EsUsuarioActual != true;
        Select(_roleCombo, Roles, user?.Funcion ?? string.Empty);
        _mailTextBox.Text = user?.Correo ?? string.Empty;
        _clearMailPasswordCheck.Enabled = user?.TieneClaveCorreo == true;
        _id1TextBox.Text = user?.Identificacion1 ?? string.Empty;
        _id2TextBox.Text = user?.Identificacion2 ?? string.Empty;
        _id3TextBox.Text = user?.Identificacion3 ?? string.Empty;
        Select(_formatCombo, SelectionFormats, user?.FormatoSeleccion ?? FormatoSeleccion.CompletarNombre);
        Select(_entryCombo, EntryModes, user?.ModoIngreso ?? ModoIngreso.Integrados);
        Select(_startupCombo, StartupModules, user?.IngresoPredeterminado);

        var size = user?.TamanoFirma ?? string.Empty;

        // Un tamaño guardado fuera de la lista se conserva.
        if (size.Length > 0 && !_signatureSizeCombo.Items.Contains(size))
        {
            _signatureSizeCombo.Items.Add(size);
        }

        _signatureSizeCombo.SelectedItem = size.Length > 0 ? size : "100";
        SetPermissions(user?.Permisos.ToList() ?? []);
        ShowSignature(user?.Firma);

        if (user is not null)
        {
            _messageLabel.Text = "Deje las claves en blanco para conservar las actuales.";
        }

        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(_loaded && !busy);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SetEnabled(false);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override bool TryCommit()
    {
        if (_passwordTextBox.Text != _confirmTextBox.Text)
        {
            ShowError(PasswordMismatchMessage);
            return false;
        }

        _ = SaveAsync();

        // El diálogo se cierra cuando la grabación termina bien.
        return false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _signaturePicture.Image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static void Select<T>(ComboBox combo, (T Value, string Title)[] options, T value)
    {
        combo.SelectedIndex = Math.Max(
            0, Array.FindIndex(options, o => EqualityComparer<T>.Default.Equals(o.Value, value)));
    }

    private void SetEnabled(bool enabled)
    {
        _content.Enabled = enabled;

        if (Controls["_acceptButton"] is { } accept)
        {
            accept.Enabled = enabled;
        }
    }

    private async Task SaveAsync()
    {
        var input = new UsuarioInput
        {
            Codigo = _codeTextBox.Text.Trim(),
            Nombre = _nameTextBox.Text.Trim(),
            Clave = _passwordTextBox.Text,
            ClaveCorreo = _mailPasswordTextBox.Text,
            BorrarClaveCorreo = _clearMailPasswordCheck.Checked,
            Permisos = CheckedPermissions(),
            EsAdministrador = _adminCheck.Checked,
            Habilitado = _enabledCheck.Checked,
            Funcion = Roles[_roleCombo.SelectedIndex].Value,
            Correo = _mailTextBox.Text.Trim(),
            Identificacion1 = _id1TextBox.Text,
            Identificacion2 = _id2TextBox.Text,
            Identificacion3 = _id3TextBox.Text,
            TamanoFirma = (string?)_signatureSizeCombo.SelectedItem ?? string.Empty,
            FormatoSeleccion = SelectionFormats[_formatCombo.SelectedIndex].Value,
            ModoIngreso = EntryModes[_entryCombo.SelectedIndex].Value,
            IngresoPredeterminado = StartupModules[_startupCombo.SelectedIndex].Value,
            NuevaFirma = _newSignature,
            QuitarFirma = _removeSignature,
        };

        var saved = await RunAsync(cancellationToken => UserCode is null
            ? _users.CreateAsync(input, cancellationToken)
            : _users.UpdateAsync(input, cancellationToken));

        if (saved)
        {
            SavedCode = input.Codigo;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private List<Permission> CheckedPermissions()
    {
        return _permissionList.CheckedIndices.Cast<int>().Select(i => _permissions[i]).ToList();
    }

    private void SetPermissions(IReadOnlyCollection<Permission> permissions)
    {
        for (var i = 0; i < _permissionList.Items.Count; i++)
        {
            _permissionList.SetItemChecked(i, permissions.Contains(_permissions[i]));
        }
    }

    private void LoadSignature()
    {
        if (_fileDialogs.OpenFile(this, FileTypeFilter.Images) is not { } path)
        {
            return;
        }

        try
        {
            if (new FileInfo(path).Length > MaxSignatureBytes)
            {
                ShowError("La imagen de la firma supera los 2 MB.");
                return;
            }

            var content = File.ReadAllBytes(path);

            if (!ShowSignature(content))
            {
                ShowError("El archivo no es una imagen válida.");
                return;
            }

            _newSignature = content;
            _removeSignature = false;
            _messageLabel.Text = string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("No se pudo leer el archivo.");
        }
    }

    /// <summary>Devuelve <c>false</c> si el contenido no se puede mostrar como imagen.</summary>
    private bool ShowSignature(byte[]? content)
    {
        Bitmap? image = null;

        if (content is not null)
        {
            try
            {
                using var stream = new MemoryStream(content);
                using var source = Image.FromStream(stream);
                image = new Bitmap(source);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        var previous = _signaturePicture.Image;
        _signaturePicture.Image = image;
        previous?.Dispose();

        return true;
    }

    private void AddLabel(string text, int left, int top, int width = 115)
    {
        _content.Controls.Add(new Label { Text = text, Bounds = new Rectangle(left, top + 3, width, 20) });
    }

    private TextBox AddText(string name, string label, ref int top, int maxLength, int width = 280)
    {
        AddLabel(label, 12, top);
        var box = new TextBox { Name = name, Bounds = new Rectangle(130, top, width, 23), MaxLength = maxLength };
        _content.Controls.Add(box);
        top += 28;

        return box;
    }

    private CheckBox AddCheck(string name, string text, int left, int top, int width)
    {
        var check = new CheckBox { Name = name, Text = text, Bounds = new Rectangle(left, top, width, 23) };
        _content.Controls.Add(check);

        return check;
    }

    private ComboBox AddCombo(string name, string label, ref int top, IEnumerable<string> items)
    {
        AddLabel(label, 12, top);
        var combo = new ComboBox
        {
            Name = name,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(130, top, 280, 23),
        };
        combo.Items.AddRange([.. items]);
        _content.Controls.Add(combo);
        top += 28;

        return combo;
    }
}
