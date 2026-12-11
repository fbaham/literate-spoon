using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Usuarios;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Definiciones básicas (reemplaza <c>Menu61_DefinicionesBasicas</c>): nombre del elemento 1, centros (alta,
/// modificación, eliminación, cambio de código y fusión), agrupaciones y procedencias web.
/// </summary>
public class DefinicionesBasicasForm : FormBase
{
    private const int MergeColumn = 0;

    private static readonly (UsoAsociados Value, string Title)[] Usages =
    [
        (UsoAsociados.SinDefinir, "(sin definir)"), (UsoAsociados.Ingreso, "Ingreso"),
        (UsoAsociados.Etiquetas, "Etiquetas"), (UsoAsociados.Recepcion, "Recepción"),
    ];

    private readonly IDefinicionesBasicasService _definitions;
    private readonly IFormFactory _forms;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _pluralTextBox;
    private readonly ComboBox _usageCombo;
    private readonly Button _renameButton;
    private readonly TabControl _tabs;
    private readonly DataGridView _centrosGrid;
    private readonly DataGridView _groupsGrid;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _changeCodeButton;
    private readonly Button _mergeButton;
    private readonly Button _webButton;
    private readonly Button _newGroupButton;
    private readonly Button _editGroupButton;
    private readonly Button _deleteGroupButton;
    private readonly Label _messageLabel;
    private DefinicionesBasicasSettings? _settings;
    private IReadOnlyList<CentroListItemDto> _centros = [];

    public DefinicionesBasicasForm(
        IDefinicionesBasicasService definitions, IFormFactory forms, ILogger<DefinicionesBasicasForm> logger)
        : base(logger)
    {
        _definitions = definitions;
        _forms = forms;

        SuspendLayout();
        Name = "DefinicionesBasicasForm";
        Text = "AliquaLab - Definiciones básicas";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(776, 440);
        StartPosition = FormStartPosition.CenterParent;

        var nameLabel = new Label { Text = "Elemento", Bounds = new Rectangle(12, 15, 62, 20) };
        _nameTextBox = new TextBox { Name = "_elementNameTextBox", Bounds = new Rectangle(76, 12, 150, 23), MaxLength = 50, TabIndex = 0 };
        var pluralLabel = new Label { Text = "Plural", Bounds = new Rectangle(236, 15, 42, 20) };
        _pluralTextBox = new TextBox { Name = "_pluralTextBox", Bounds = new Rectangle(280, 12, 150, 23), MaxLength = 50, TabIndex = 1 };
        var usageLabel = new Label { Text = "Asociados para", Bounds = new Rectangle(440, 15, 94, 20) };
        _usageCombo = new ComboBox
        {
            Name = "_usageCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(536, 12, 110, 23),
            TabIndex = 2,
        };
        _usageCombo.Items.AddRange([.. Usages.Select(u => (object)u.Title)]);
        _renameButton = CreateButton("_renameButton", "Guardar", 92);
        _renameButton.Location = new Point(656, 10);
        _renameButton.TabIndex = 3;

        _centrosGrid = CreateGrid("_centrosGrid");
        _centrosGrid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Fusionar", FillWeight = 45 });
        AddColumn(_centrosGrid, "Código", 50);
        AddColumn(_centrosGrid, "Nombre", 220);
        AddColumn(_centrosGrid, "Id/Desc.", 120);
        AddColumn(_centrosGrid, "Habilitado", 55);

        _groupsGrid = CreateGrid("_groupsGrid");
        AddColumn(_groupsGrid, "Código", 50);
        AddColumn(_groupsGrid, "Nombre", 220);
        AddColumn(_groupsGrid, "Cupos", 50);
        AddColumn(_groupsGrid, "Ubicación", 90);
        AddColumn(_groupsGrid, "Centros", 150);

        _newButton = CreateButton("_newButton", "Nuevo", 80);
        _editButton = CreateButton("_editButton", "Modificar", 80);
        _deleteButton = CreateButton("_deleteButton", "Eliminar", 80);
        _changeCodeButton = CreateButton("_changeCodeButton", "Cambiar código...", 120);
        _mergeButton = CreateButton("_mergeButton", "Fusionar...", 90);
        _webButton = CreateButton("_webButton", "Web...", 80);
        _newGroupButton = CreateButton("_newGroupButton", "Nueva", 80);
        _editGroupButton = CreateButton("_editGroupButton", "Modificar", 80);
        _deleteGroupButton = CreateButton("_deleteGroupButton", "Eliminar", 80);

        _tabs = new TabControl
        {
            Name = "_tabs",
            Bounds = new Rectangle(12, 46, 736, 416),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 4,
        };
        _tabs.TabPages.Add(CreatePage(
            "_centrosPage", "Centros", _centrosGrid,
            [_newButton, _editButton, _deleteButton, _changeCodeButton, _mergeButton, _webButton]));
        _tabs.TabPages.Add(CreatePage(
            "_groupsPage", "Agrupaciones", _groupsGrid, [_newGroupButton, _editGroupButton, _deleteGroupButton]));

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 466, 736, 46),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange(
            [nameLabel, _nameTextBox, pluralLabel, _pluralTextBox, usageLabel, _usageCombo, _renameButton, _tabs, _messageLabel]);

        _centrosGrid.SelectionChanged += (_, _) => UpdateButtons();
        // La marca de fusión cuenta apenas se hace clic, sin salir de la celda.
        _centrosGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_centrosGrid.IsCurrentCellDirty)
            {
                _centrosGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        };
        _centrosGrid.CellValueChanged += (_, _) => UpdateButtons();
        _centrosGrid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex != MergeColumn && SelectedCentro is { } centro)
            {
                await EditCentroAsync(centro.Codigo);
            }
        };
        _groupsGrid.SelectionChanged += (_, _) => UpdateButtons();
        _groupsGrid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && SelectedGroup is { } group)
            {
                await EditGroupAsync(group);
            }
        };

        _renameButton.Click += async (_, _) => await RenameAsync();
        _newButton.Click += async (_, _) => await EditCentroAsync(null);
        _editButton.Click += async (_, _) =>
        {
            if (SelectedCentro is { } centro)
            {
                await EditCentroAsync(centro.Codigo);
            }
        };
        _deleteButton.Click += async (_, _) => await DeleteCentroAsync();
        _changeCodeButton.Click += async (_, _) => await ChangeCodeAsync();
        _mergeButton.Click += async (_, _) => await MergeAsync();
        _webButton.Click += (_, _) => ShowWebProcedencias();
        _newGroupButton.Click += async (_, _) => await EditGroupAsync(null);
        _editGroupButton.Click += async (_, _) =>
        {
            if (SelectedGroup is { } group)
            {
                await EditGroupAsync(group);
            }
        };
        _deleteGroupButton.Click += async (_, _) => await DeleteGroupAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    private CentroListItemDto? SelectedCentro =>
        _centrosGrid.SelectedRows.Count > 0 ? (CentroListItemDto?)_centrosGrid.SelectedRows[0].Tag : null;

    private AgrupacionCentros? SelectedGroup =>
        _groupsGrid.SelectedRows.Count > 0 ? (AgrupacionCentros?)_groupsGrid.SelectedRows[0].Tag : null;

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await _definitions.GetSettingsAsync(cancellationToken);
        await ReloadAsync(null, null, cancellationToken);
        ShowDefinition(settings.Definicion);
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

    private static Button CreateButton(string name, string text, int width)
    {
        return new Button { Name = name, Text = text, Size = new Size(width, 27), Margin = new Padding(0, 0, 6, 0) };
    }

    private static DataGridView CreateGrid(string name)
    {
        return new DataGridView
        {
            Name = name,
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
    }

    private static void AddColumn(DataGridView grid, string title, int weight)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, FillWeight = weight, ReadOnly = true });
    }

    private static TabPage CreatePage(string name, string title, DataGridView grid, Button[] buttons)
    {
        var page = new TabPage { Name = name, Text = title, Padding = new Padding(6), UseVisualStyleBackColor = true };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(0, 6, 0, 0) };
        bar.Controls.AddRange(buttons);
        // El control con Dock.Fill se agrega primero para que ocupe lo que deja la barra.
        page.Controls.Add(grid);
        page.Controls.Add(bar);

        return page;
    }

    private static void Select(DataGridView grid, Func<DataGridViewRow, bool> match)
    {
        if (grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(match) is { } row)
        {
            // La celda actual no puede ser la casilla de fusión: quedaría en edición.
            grid.CurrentCell = row.Cells[1];
        }
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void ShowDefinition(DefinicionElemento definition)
    {
        _nameTextBox.Text = definition.Nombre;
        _pluralTextBox.Text = definition.Plural;
        _usageCombo.SelectedIndex = Math.Max(0, Array.FindIndex(Usages, u => u.Value == definition.Asociados));
        _tabs.TabPages[0].Text = definition.Plural.Trim().Length > 0 ? definition.Plural.Trim() : "Centros";
    }

    /// <summary>Códigos marcados para fusionar en <paramref name="target"/>.</summary>
    private List<string> MarkedSources(string target)
    {
        return _centrosGrid.Rows.Cast<DataGridViewRow>()
            .Where(r => r.Cells[MergeColumn].Value is true)
            .Select(r => ((CentroListItemDto)r.Tag!).Codigo)
            .Where(code => code != target)
            .ToList();
    }

    private void UpdateButtons()
    {
        // Sin la configuración (p. ej. sin permiso) no hay nada que hacer en la ventana.
        var ready = !IsBusy && _settings is not null;
        var centro = ready ? SelectedCentro : null;
        var group = ready && SelectedGroup is not null;

        _nameTextBox.Enabled = _pluralTextBox.Enabled = _usageCombo.Enabled = _renameButton.Enabled = ready;
        _newButton.Enabled = _webButton.Enabled = _newGroupButton.Enabled = ready;
        _editButton.Enabled = _deleteButton.Enabled = _changeCodeButton.Enabled = centro is not null;
        _mergeButton.Enabled = centro is not null && MarkedSources(centro.Codigo).Count > 0;
        _editGroupButton.Enabled = _deleteGroupButton.Enabled = group;
    }

    private async Task ReloadAsync(string? centroCode, string? groupCode, CancellationToken cancellationToken)
    {
        centroCode ??= SelectedCentro?.Codigo;
        groupCode ??= SelectedGroup?.Codigo;
        var centros = await _definitions.ListCentrosAsync(cancellationToken);
        var groups = await _definitions.ListGroupsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _centros = centros;

        _centrosGrid.Rows.Clear();

        foreach (var centro in centros)
        {
            var index = _centrosGrid.Rows.Add(
                false, centro.Codigo, centro.Nombre, centro.Compacto, centro.Habilitado ? "Sí" : "No");
            _centrosGrid.Rows[index].Tag = centro;
        }

        Select(_centrosGrid, row => (row.Tag as CentroListItemDto)?.Codigo == centroCode);
        _groupsGrid.Rows.Clear();

        foreach (var group in groups)
        {
            var index = _groupsGrid.Rows.Add(
                group.Codigo, group.Nombre, group.Cupos, group.Ubicacion, string.Join(", ", group.Centros));
            _groupsGrid.Rows[index].Tag = group;
        }

        Select(_groupsGrid, row => (row.Tag as AgrupacionCentros)?.Codigo == groupCode);
        UpdateButtons();
    }

    private async Task RenameAsync()
    {
        var definition = new DefinicionElemento(
            _nameTextBox.Text, _pluralTextBox.Text, Usages[Math.Max(0, _usageCombo.SelectedIndex)].Value);

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await _definitions.UpdateDefinitionAsync(definition, cancellationToken);
                var settings = await _definitions.GetSettingsAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                ShowDefinition(settings.Definicion);
                _settings = settings;
            }))
        {
            ShowMessage("Nombre del elemento guardado.");
        }
    }

    /// <summary>Abre el editor; sin código, crea un centro.</summary>
    private async Task EditCentroAsync(string? code)
    {
        if (IsBusy || _settings is null)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<CentroEditDialog>())
        {
            dialog.CentroCode = code;
            dialog.Settings = _settings;
            saved = dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedCode : null;
        }

        if (saved is not null && await RunAsync(token => ReloadAsync(saved, null, token)))
        {
            ShowMessage(code is null ? "Centro creado." : "Centro actualizado.");
        }
    }

    private async Task DeleteCentroAsync()
    {
        if (IsBusy || SelectedCentro is not { } centro
            || !Confirm("Eliminar centro", $"¿Eliminar el centro {centro.Codigo} - {centro.Nombre}? No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(token => _definitions.DeleteCentroAsync(centro.Codigo, token), null, "Centro eliminado.");
    }

    private async Task ChangeCodeAsync()
    {
        if (IsBusy || SelectedCentro is not { } centro)
        {
            return;
        }

        string replacement;

        using (var dialog = _forms.Create<CambiarCodigoDialog>())
        {
            dialog.CurrentCode = centro.Codigo;

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            replacement = dialog.NewCode;
        }

        if (replacement == centro.Codigo
            || !Confirm(
                "Cambiar código",
                $"¿Cambiar el código {centro.Codigo} por {replacement} en el centro {centro.Nombre}? " +
                "El cambio es permanente y también modifica las órdenes ya ingresadas."))
        {
            return;
        }

        await ApplyAsync(
            token => _definitions.ChangeCentroCodeAsync(centro.Codigo, replacement, token), replacement,
            "Código cambiado.");
    }

    private async Task MergeAsync()
    {
        if (IsBusy || SelectedCentro is not { } target)
        {
            return;
        }

        var sources = MarkedSources(target.Codigo);

        if (sources.Count == 0
            || !Confirm(
                "Fusionar centros",
                $"¿Fusionar {(sources.Count == 1 ? "el código" : "los códigos")} {string.Join(", ", sources)} " +
                $"en el código {target.Codigo} - {target.Nombre}? Sus órdenes pasan a {target.Codigo} y los centros " +
                "fusionados se eliminan. No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(
            token => _definitions.MergeCentrosAsync(target.Codigo, sources, token), target.Codigo, "Centros fusionados.");
    }

    private async Task ApplyAsync(Func<CancellationToken, Task> change, string? selectedCode, string done)
    {
        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await change(cancellationToken);
                await ReloadAsync(selectedCode, null, cancellationToken);
            }))
        {
            ShowMessage(done);
        }
    }

    /// <summary>Abre el editor; sin agrupación, crea una.</summary>
    private async Task EditGroupAsync(AgrupacionCentros? group)
    {
        if (IsBusy || _settings is null)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<AgrupacionEditDialog>())
        {
            dialog.Group = group;
            dialog.Centros = _centros;
            saved = dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedCode : null;
        }

        if (saved is not null && await RunAsync(token => ReloadAsync(null, saved, token)))
        {
            ShowMessage(group is null ? "Agrupación creada." : "Agrupación actualizada.");
        }
    }

    private async Task DeleteGroupAsync()
    {
        if (IsBusy || SelectedGroup is not { } group
            || !Confirm("Eliminar agrupación", $"¿Eliminar la agrupación {group.Nombre}? No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(token => _definitions.DeleteGroupAsync(group.Codigo, token), null, "Agrupación eliminada.");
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
