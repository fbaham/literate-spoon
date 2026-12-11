using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Usuarios;

/// <summary>
/// Usuarios del laboratorio (reemplaza <c>Menu66_Usuarios</c>): alta, modificación, eliminación, listado PDF y
/// procedencias web.
/// </summary>
public class UsuariosForm : FormBase
{
    private readonly IUsuarioService _users;
    private readonly IDocumentViewer _viewer;
    private readonly IFormFactory _forms;
    private readonly DataGridView _grid;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _listingButton;
    private readonly Button _webButton;
    private readonly Label _messageLabel;
    private UsuarioFormSettings? _settings;

    /// <summary>Atributos copiados de un usuario para pegarlos en otro.</summary>
    private IReadOnlyCollection<Permission>? _copiedPermissions;

    public UsuariosForm(IUsuarioService users, IDocumentViewer viewer, IFormFactory forms, ILogger<UsuariosForm> logger)
        : base(logger)
    {
        _users = users;
        _viewer = viewer;
        _forms = forms;

        SuspendLayout();
        Name = "UsuariosForm";
        Text = "AliquaLab - Usuarios";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 480);
        MinimumSize = new Size(776, 400);
        StartPosition = FormStartPosition.CenterParent;

        _grid = new DataGridView
        {
            Name = "_usersGrid",
            Bounds = new Rectangle(12, 12, 736, 368),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            TabIndex = 0,
        };
        AddColumn("Código", 60);
        AddColumn("Nombre", 220);
        AddColumn("Función", 60);
        AddColumn("Administrador", 85);
        AddColumn("Habilitado", 70);
        AddColumn("Correo", 180);

        _newButton = CreateButton("_newButton", "Nuevo", 12, 90, 1);
        _editButton = CreateButton("_editButton", "Modificar", 108, 90, 2);
        _deleteButton = CreateButton("_deleteButton", "Eliminar", 204, 90, 3);
        _listingButton = CreateButton("_listingButton", "Listado PDF", 300, 100, 4);
        _webButton = CreateButton("_webButton", "Procedencias web...", 608, 140, 5);
        _webButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 424, 736, 48),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange([_grid, _newButton, _editButton, _deleteButton, _listingButton, _webButton, _messageLabel]);

        _grid.SelectionChanged += (_, _) => UpdateButtons();
        _grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && SelectedUser is { } user)
            {
                await EditAsync(user);
            }
        };
        _newButton.Click += async (_, _) => await EditAsync(null);
        _editButton.Click += async (_, _) =>
        {
            if (SelectedUser is { } user)
            {
                await EditAsync(user);
            }
        };
        _deleteButton.Click += async (_, _) => await DeleteAsync();
        _listingButton.Click += async (_, _) => await ShowListingAsync();
        _webButton.Click += (_, _) => ShowWebProcedencias();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    private UsuarioListItemDto? SelectedUser =>
        _grid.SelectedRows.Count > 0 ? (UsuarioListItemDto?)_grid.SelectedRows[0].Tag : null;

    protected virtual bool ConfirmDelete(string name)
    {
        return MessageBox.Show(
            this, $"¿Eliminar el usuario {name}? No se puede deshacer.", "Eliminar usuario",
            MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await _users.GetFormSettingsAsync(cancellationToken);
        await ReloadAsync(null, cancellationToken);
        _settings = settings;
        UpdateButtons();
    }

    protected override void OnBusyChanged(bool busy)
    {
        UpdateButtons();
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static Button CreateButton(string name, string text, int left, int width, int tabIndex)
    {
        return new Button
        {
            Name = name,
            Text = text,
            Bounds = new Rectangle(left, 388, width, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            TabIndex = tabIndex,
        };
    }

    private void AddColumn(string title, int weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, FillWeight = weight });
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        // Sin la configuración (p. ej. sin ser administrador) no hay nada que hacer en la ventana.
        var ready = !IsBusy && _settings is not null;
        _newButton.Enabled = ready;
        _editButton.Enabled = ready && SelectedUser is not null;
        _deleteButton.Enabled = ready && SelectedUser is not null;
        _listingButton.Enabled = ready;
        _webButton.Enabled = ready && _settings!.PuedeUsarProcedenciasWeb;
    }

    private async Task ReloadAsync(string? selectedCode, CancellationToken cancellationToken)
    {
        var users = await _users.ListAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _grid.Rows.Clear();

        foreach (var user in users)
        {
            var index = _grid.Rows.Add(
                user.Codigo, user.Nombre, user.Funcion, user.EsAdministrador ? "Sí" : "No",
                user.Habilitado ? "Sí" : "No", user.Correo);
            _grid.Rows[index].Tag = user;

            if (string.Equals(user.Codigo, selectedCode, StringComparison.OrdinalIgnoreCase))
            {
                _grid.CurrentCell = _grid.Rows[index].Cells[0];
            }
        }

        UpdateButtons();
    }

    /// <summary>Abre el editor; sin usuario, crea uno.</summary>
    private async Task EditAsync(UsuarioListItemDto? user)
    {
        if (IsBusy || _settings is null)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<UsuarioEditDialog>())
        {
            dialog.UserCode = user?.Codigo;
            dialog.Settings = _settings;
            dialog.CopiedPermissions = _copiedPermissions;
            saved = dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedCode : null;
            _copiedPermissions = dialog.CopiedPermissions;
        }

        if (saved is not null && await RunAsync(token => ReloadAsync(saved, token)))
        {
            ShowMessage(user is null ? "Usuario creado." : "Usuario actualizado.");
        }
    }

    private async Task DeleteAsync()
    {
        if (IsBusy || SelectedUser is not { } user || !ConfirmDelete(user.Nombre))
        {
            return;
        }

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await _users.DeleteAsync(user.Codigo, cancellationToken);
                await ReloadAsync(null, cancellationToken);
            }))
        {
            ShowMessage("Usuario eliminado.");
        }
    }

    private async Task ShowListingAsync()
    {
        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                _viewer.Open(await _users.CreateListingAsync(cancellationToken));
            }))
        {
            ShowMessage("Listado generado.");
        }
    }

    private void ShowWebProcedencias()
    {
        using var dialog = _forms.Create<ProcedenciasWebDialog>();

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ShowMessage("Procedencias web publicadas.");
        }
    }
}
