using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Base de las definiciones complementarias y de costos: un elemento a la vez, con su nombre arriba y la lista de
/// registros con alta, modificación y eliminación.
/// </summary>
public abstract class ElementosForm : FormBase
{
    private readonly IElementosService _elements;
    private readonly IFormFactory _forms;
    private readonly ComboBox _groupCombo;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly FlowLayoutPanel _bar;
    private readonly Label _messageLabel;
    private IReadOnlyList<(GrupoElemento Group, string Title)> _groups = [];
    private bool _filling;

    protected ElementosForm(IElementosService elements, IFormFactory forms, ILogger logger)
        : base(logger)
    {
        _elements = elements;
        _forms = forms;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 500);
        MinimumSize = new Size(776, 420);
        StartPosition = FormStartPosition.CenterParent;

        var groupLabel = new Label { Text = "Definición", Bounds = new Rectangle(12, 15, 62, 20) };
        _groupCombo = new ComboBox
        {
            Name = "_groupCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(76, 12, 220, 23),
            TabIndex = 0,
        };
        var nameLabel = new Label { Text = "Elemento", Bounds = new Rectangle(12, 47, 62, 20) };
        NameTextBox = new TextBox
        {
            Name = "_elementNameTextBox",
            Bounds = new Rectangle(76, 44, 150, 23),
            MaxLength = 50,
            TabIndex = 1,
        };
        RenameButton = CreateButton("_renameButton", "Guardar", 92);
        RenameButton.Location = new Point(656, 42);
        RenameButton.TabIndex = 4;

        Grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 80, 736, 326),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            TabIndex = 5,
        };
        AddColumn("Código", 50);
        AddColumn("Nombre", 220);
        AddColumn("Id/Desc.", 120);
        AddColumn("Habilitado", 55);
        AddColumn("Selecto", 50);

        _newButton = CreateButton("_newButton", "Nuevo", 80);
        _editButton = CreateButton("_editButton", "Modificar", 80);
        _deleteButton = CreateButton("_deleteButton", "Eliminar", 80);
        _bar = new FlowLayoutPanel
        {
            Bounds = new Rectangle(12, 412, 736, 30),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 6,
        };
        _bar.Controls.AddRange([_newButton, _editButton, _deleteButton]);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 446, 736, 46),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange([groupLabel, _groupCombo, nameLabel, NameTextBox, RenameButton, Grid, _bar, _messageLabel]);

        _groupCombo.SelectedIndexChanged += async (_, _) => await ChangeGroupAsync();
        Grid.SelectionChanged += (_, _) => UpdateButtons();
        Grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && Grid.Columns[e.ColumnIndex] is not DataGridViewCheckBoxColumn
                && Selected is { } element)
            {
                await EditAsync(element.Codigo);
            }
        };
        RenameButton.Click += async (_, _) => await RenameAsync();
        _newButton.Click += async (_, _) => await EditAsync(null);
        _editButton.Click += async (_, _) =>
        {
            if (Selected is { } element)
            {
                await EditAsync(element.Codigo);
            }
        };
        _deleteButton.Click += async (_, _) => await DeleteAsync();

        ResumeLayout(false);
    }

    protected DataGridView Grid { get; }

    protected TextBox NameTextBox { get; }

    protected Button RenameButton { get; }

    protected ElementoDetalle? Selected =>
        Grid.SelectedRows.Count > 0 ? (ElementoDetalle?)Grid.SelectedRows[0].Tag : null;

    protected GrupoElemento? CurrentGroup =>
        _groupCombo.SelectedIndex >= 0 && _groupCombo.SelectedIndex < _groups.Count
            ? _groups[_groupCombo.SelectedIndex].Group
            : null;

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    /// <summary>Elementos que el usuario puede editar, con el título que se muestra en la lista.</summary>
    protected abstract Task<IReadOnlyList<(GrupoElemento Group, string Title)>> LoadGroupsAsync(
        CancellationToken cancellationToken);

    /// <summary>Muestra la configuración del elemento elegido.</summary>
    protected abstract void ShowDefinition(GrupoElemento group);

    protected abstract Task SaveDefinitionAsync(GrupoElemento group, CancellationToken cancellationToken);

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var groups = await LoadGroupsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        FillGroups(groups, 0);

        if (CurrentGroup is { } group)
        {
            ShowDefinition(group);
            await ReloadAsync(group, null, cancellationToken);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        UpdateButtons();
        base.OnLoad(e);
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

    protected static Button CreateButton(string name, string text, int width)
    {
        return new Button { Name = name, Text = text, Size = new Size(width, 27), Margin = new Padding(0, 0, 6, 0) };
    }

    protected void AddBarButton(Button button)
    {
        _bar.Controls.Add(button);
    }

    protected virtual void UpdateButtons()
    {
        // Sin la configuración (p. ej. sin permiso) no hay nada que hacer en la ventana.
        var ready = !IsBusy && CurrentGroup is not null;

        _groupCombo.Enabled = NameTextBox.Enabled = RenameButton.Enabled = _newButton.Enabled = ready;
        _editButton.Enabled = _deleteButton.Enabled = ready && Selected is not null;
    }

    /// <summary>Ejecuta un cambio, vuelve a leer la lista y muestra el resultado.</summary>
    protected async Task ApplyAsync(
        GrupoElemento group, Func<CancellationToken, Task> change, string? selectedCode, string done)
    {
        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await change(cancellationToken);
                await ReloadAsync(group, selectedCode, cancellationToken);
            }))
        {
            ShowMessage(done);
        }
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void AddColumn(string title, int weight)
    {
        Grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = title, HeaderText = title, FillWeight = weight, ReadOnly = true,
        });
    }

    private void FillGroups(IReadOnlyList<(GrupoElemento Group, string Title)> groups, int selected)
    {
        _filling = true;
        _groups = groups;
        _groupCombo.Items.Clear();
        _groupCombo.Items.AddRange([.. groups.Select(g => (object)g.Title)]);

        if (_groupCombo.Items.Count > 0)
        {
            _groupCombo.SelectedIndex = Math.Clamp(selected, 0, _groupCombo.Items.Count - 1);
        }

        _filling = false;
    }

    private async Task ChangeGroupAsync()
    {
        if (_filling || CurrentGroup is not { } group)
        {
            return;
        }

        ShowDefinition(group);
        // Si la carga falla no deben quedar filas del elemento anterior.
        Grid.Rows.Clear();
        ShowMessage(string.Empty);
        await RunAsync(token => ReloadAsync(group, null, token));
    }

    private async Task ReloadAsync(GrupoElemento group, string? code, CancellationToken cancellationToken)
    {
        code ??= Selected?.Codigo;
        var elements = await _elements.ListAsync(group, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Grid.Rows.Clear();

        foreach (var element in elements)
        {
            var row = Grid.Rows[Grid.Rows.Add()];
            row.Cells["Código"].Value = element.Codigo;
            row.Cells["Nombre"].Value = element.Nombre;
            row.Cells["Id/Desc."].Value = element.Compacto;
            row.Cells["Habilitado"].Value = element.Habilitado ? "Sí" : "No";
            row.Cells["Selecto"].Value = element.Selecto ? "Sí" : "No";
            row.Tag = element;
        }

        if (Grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as ElementoDetalle)?.Codigo == code) is { } found)
        {
            // La celda actual no puede ser la casilla de fusión: quedaría en edición.
            Grid.CurrentCell = found.Cells["Código"];
        }

        UpdateButtons();
    }

    private async Task RenameAsync()
    {
        if (CurrentGroup is not { } group)
        {
            return;
        }

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await SaveDefinitionAsync(group, cancellationToken);
                var groups = await LoadGroupsAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                FillGroups(groups, _groupCombo.SelectedIndex);
                ShowDefinition(group);
            }))
        {
            ShowMessage("Nombre del elemento guardado.");
        }
    }

    /// <summary>Abre el editor; sin código, crea un registro.</summary>
    private async Task EditAsync(string? code)
    {
        if (IsBusy || CurrentGroup is not { } group)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<ElementoEditDialog>())
        {
            dialog.Elements = _elements;
            dialog.Group = group;
            dialog.ElementCode = code;
            dialog.ElementName = NameTextBox.Text;
            saved = dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedCode : null;
        }

        if (saved is not null && await RunAsync(token => ReloadAsync(group, saved, token)))
        {
            ShowMessage(code is null ? "Registro creado." : "Registro actualizado.");
        }
    }

    private async Task DeleteAsync()
    {
        if (IsBusy || CurrentGroup is not { } group || Selected is not { } element
            || !Confirm("Eliminar", $"¿Eliminar {element.Codigo} - {element.Nombre}? No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(
            group, token => _elements.DeleteAsync(group, element.Codigo, token), null, "Registro eliminado.");
    }
}
