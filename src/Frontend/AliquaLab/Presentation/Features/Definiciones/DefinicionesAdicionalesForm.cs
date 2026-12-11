using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Definiciones adicionales (reemplaza <c>Menu62_DefinicionesAdicionales</c>): elementos 5 a 7, uno a la vez, con
/// alta, modificación, eliminación, cambio de código, fusión y médicos en web.
/// </summary>
public class DefinicionesAdicionalesForm : FormBase
{
    private const int MergeColumn = 0;

    private static readonly (AsociacionElemento Value, string Title)[] Associations =
    [
        (AsociacionElemento.Ninguna, "(ninguna)"), (AsociacionElemento.Prestaciones, "Prestaciones"),
        (AsociacionElemento.Centros, "Centros"),
    ];

    private readonly IDefinicionesAdicionalesService _definitions;
    private readonly IFormFactory _forms;
    private readonly ComboBox _groupCombo;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _pluralTextBox;
    private readonly ComboBox _associationCombo;
    private readonly CheckBox _completeCheck;
    private readonly Button _renameButton;
    private readonly DataGridView _grid;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _changeCodeButton;
    private readonly Button _mergeButton;
    private readonly Button _webButton;
    private readonly Label _messageLabel;
    private DefinicionesAdicionalesSettings? _settings;
    private bool _filling;

    public DefinicionesAdicionalesForm(
        IDefinicionesAdicionalesService definitions, IFormFactory forms, ILogger<DefinicionesAdicionalesForm> logger)
        : base(logger)
    {
        _definitions = definitions;
        _forms = forms;

        SuspendLayout();
        Name = "DefinicionesAdicionalesForm";
        Text = "AliquaLab - Definiciones adicionales";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(776, 440);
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
        _nameTextBox = new TextBox { Name = "_elementNameTextBox", Bounds = new Rectangle(76, 44, 150, 23), MaxLength = 50, TabIndex = 1 };
        var pluralLabel = new Label { Text = "Plural", Bounds = new Rectangle(236, 47, 42, 20) };
        _pluralTextBox = new TextBox { Name = "_pluralTextBox", Bounds = new Rectangle(280, 44, 150, 23), MaxLength = 50, TabIndex = 2 };
        var associationLabel = new Label { Text = "Asociación", Bounds = new Rectangle(440, 47, 70, 20) };
        _associationCombo = new ComboBox
        {
            Name = "_associationCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(512, 44, 134, 23),
            TabIndex = 3,
        };
        _associationCombo.Items.AddRange([.. Associations.Select(a => (object)a.Title)]);
        _completeCheck = new CheckBox
        {
            Name = "_completeCheck",
            Text = "Al ingresar órdenes, completar el nombre (si no, por la primera letra)",
            Bounds = new Rectangle(76, 74, 500, 22),
            TabIndex = 4,
        };
        _renameButton = CreateButton("_renameButton", "Guardar", 92);
        _renameButton.Location = new Point(656, 42);
        _renameButton.TabIndex = 5;

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 104, 736, 322),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            TabIndex = 6,
        };
        _grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Fusionar", FillWeight = 45 });
        AddColumn("Código", 50);
        AddColumn("Nombre", 220);
        AddColumn("Id/Desc.", 120);
        AddColumn("Habilitado", 55);
        AddColumn("Selecto", 50);

        _newButton = CreateButton("_newButton", "Nuevo", 80);
        _editButton = CreateButton("_editButton", "Modificar", 80);
        _deleteButton = CreateButton("_deleteButton", "Eliminar", 80);
        _changeCodeButton = CreateButton("_changeCodeButton", "Cambiar código...", 120);
        _mergeButton = CreateButton("_mergeButton", "Fusionar...", 90);
        _webButton = CreateButton("_webButton", "Web...", 80);
        var bar = new FlowLayoutPanel
        {
            Bounds = new Rectangle(12, 432, 736, 30),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 7,
        };
        bar.Controls.AddRange([_newButton, _editButton, _deleteButton, _changeCodeButton, _mergeButton, _webButton]);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 466, 736, 46),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange(
        [
            groupLabel, _groupCombo, nameLabel, _nameTextBox, pluralLabel, _pluralTextBox, associationLabel,
            _associationCombo, _completeCheck, _renameButton, _grid, bar, _messageLabel,
        ]);

        _groupCombo.SelectedIndexChanged += async (_, _) => await ChangeGroupAsync();
        _grid.SelectionChanged += (_, _) => UpdateButtons();
        // La marca de fusión cuenta apenas se hace clic, sin salir de la celda.
        _grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_grid.IsCurrentCellDirty)
            {
                _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        };
        _grid.CellValueChanged += (_, _) => UpdateButtons();
        _grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex != MergeColumn && Selected is { } element)
            {
                await EditAsync(element.Codigo);
            }
        };
        _renameButton.Click += async (_, _) => await RenameAsync();
        _newButton.Click += async (_, _) => await EditAsync(null);
        _editButton.Click += async (_, _) =>
        {
            if (Selected is { } element)
            {
                await EditAsync(element.Codigo);
            }
        };
        _deleteButton.Click += async (_, _) => await DeleteAsync();
        _changeCodeButton.Click += async (_, _) => await ChangeCodeAsync();
        _mergeButton.Click += async (_, _) => await MergeAsync();
        _webButton.Click += (_, _) => ShowWebDoctors();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    private ElementoDetalle? Selected =>
        _grid.SelectedRows.Count > 0 ? (ElementoDetalle?)_grid.SelectedRows[0].Tag : null;

    private ElementoAdicionalDto? Current =>
        _settings is { } settings && _groupCombo.SelectedIndex >= 0 && _groupCombo.SelectedIndex < settings.Elementos.Count
            ? settings.Elementos[_groupCombo.SelectedIndex]
            : null;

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
        cancellationToken.ThrowIfCancellationRequested();
        _settings = settings;
        FillGroups(0);

        if (Current is { } current)
        {
            ShowDefinition(current.Definicion);
            await ReloadAsync(current.Grupo, null, cancellationToken);
        }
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

    private static string Title(ElementoAdicionalDto element)
    {
        return element.Definicion.Plural.Trim().Length > 0
            ? element.Definicion.Plural.Trim()
            : $"Elemento {(int)element.Grupo}";
    }

    private void AddColumn(string title, int weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, FillWeight = weight, ReadOnly = true });
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void FillGroups(int selected)
    {
        _filling = true;
        _groupCombo.Items.Clear();
        _groupCombo.Items.AddRange([.. _settings!.Elementos.Select(e => (object)Title(e))]);

        if (_groupCombo.Items.Count > 0)
        {
            _groupCombo.SelectedIndex = Math.Clamp(selected, 0, _groupCombo.Items.Count - 1);
        }

        _filling = false;
    }

    private void ShowDefinition(DefinicionAdicional definition)
    {
        _nameTextBox.Text = definition.Nombre;
        _pluralTextBox.Text = definition.Plural;
        _associationCombo.SelectedIndex = Math.Max(
            0, Array.FindIndex(Associations, a => a.Value == definition.Asociacion));
        _completeCheck.Checked = definition.CompletaNombre;
    }

    /// <summary>Códigos marcados para fusionar en <paramref name="target"/>.</summary>
    private List<string> MarkedSources(string target)
    {
        return _grid.Rows.Cast<DataGridViewRow>()
            .Where(r => r.Cells[MergeColumn].Value is true)
            .Select(r => ((ElementoDetalle)r.Tag!).Codigo)
            .Where(code => code != target)
            .ToList();
    }

    private void UpdateButtons()
    {
        // Sin la configuración (p. ej. sin permiso) no hay nada que hacer en la ventana.
        var current = Current;
        var ready = !IsBusy && current is not null;
        var element = ready ? Selected : null;

        _groupCombo.Enabled = _nameTextBox.Enabled = _pluralTextBox.Enabled = ready;
        _associationCombo.Enabled = _completeCheck.Enabled = _renameButton.Enabled = _newButton.Enabled = ready;
        _editButton.Enabled = _deleteButton.Enabled = _changeCodeButton.Enabled = element is not null;
        _mergeButton.Enabled = element is not null && MarkedSources(element.Codigo).Count > 0;
        _webButton.Visible = current?.Grupo == GrupoElemento.Medico && _settings!.PuedeUsarMedicosWeb;
        _webButton.Enabled = ready;
    }

    private async Task ChangeGroupAsync()
    {
        if (_filling || Current is not { } current)
        {
            return;
        }

        ShowDefinition(current.Definicion);
        // Si la carga falla no deben quedar filas del elemento anterior.
        _grid.Rows.Clear();
        ShowMessage(string.Empty);
        await RunAsync(token => ReloadAsync(current.Grupo, null, token));
    }

    private async Task ReloadAsync(GrupoElemento group, string? code, CancellationToken cancellationToken)
    {
        code ??= Selected?.Codigo;
        var elements = await _definitions.ListAsync(group, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _grid.Rows.Clear();

        foreach (var element in elements)
        {
            var index = _grid.Rows.Add(
                false, element.Codigo, element.Nombre, element.Compacto, element.Habilitado ? "Sí" : "No",
                element.Selecto ? "Sí" : "No");
            _grid.Rows[index].Tag = element;
        }

        if (_grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as ElementoDetalle)?.Codigo == code) is { } row)
        {
            // La celda actual no puede ser la casilla de fusión: quedaría en edición.
            _grid.CurrentCell = row.Cells[1];
        }

        UpdateButtons();
    }

    private async Task RenameAsync()
    {
        if (Current is not { } current)
        {
            return;
        }

        var definition = new DefinicionAdicional(
            _nameTextBox.Text, _pluralTextBox.Text, Associations[Math.Max(0, _associationCombo.SelectedIndex)].Value,
            _completeCheck.Checked);

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await _definitions.UpdateDefinitionAsync(current.Grupo, definition, cancellationToken);
                var settings = await _definitions.GetSettingsAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                var selected = _groupCombo.SelectedIndex;
                _settings = settings;
                FillGroups(selected);

                if (Current is { } saved)
                {
                    ShowDefinition(saved.Definicion);
                }
            }))
        {
            ShowMessage("Nombre del elemento guardado.");
        }
    }

    private IReadOnlyList<(string, string)> Options(AsociacionElemento association)
    {
        return association switch
        {
            AsociacionElemento.Prestaciones => _settings!.Examenes.Select(e => (e.Codigo, e.Compacto)).ToList(),
            AsociacionElemento.Centros => _settings!.Centros.Select(c => (c.Codigo, c.Nombre)).ToList(),
            _ => [],
        };
    }

    /// <summary>Abre el editor; sin código, crea un registro.</summary>
    private async Task EditAsync(string? code)
    {
        if (IsBusy || Current is not { } current)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<ElementoAdicionalEditDialog>())
        {
            dialog.Group = current.Grupo;
            dialog.ElementCode = code;
            dialog.ElementName = current.Definicion.Nombre;
            dialog.Options = Options(current.Definicion.Asociacion);
            saved = dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedCode : null;
        }

        if (saved is not null && await RunAsync(token => ReloadAsync(current.Grupo, saved, token)))
        {
            ShowMessage(code is null ? "Registro creado." : "Registro actualizado.");
        }
    }

    private async Task DeleteAsync()
    {
        if (IsBusy || Current is not { } current || Selected is not { } element
            || !Confirm("Eliminar", $"¿Eliminar {element.Codigo} - {element.Nombre}? No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(
            current.Grupo, token => _definitions.DeleteAsync(current.Grupo, element.Codigo, token), null,
            "Registro eliminado.");
    }

    private async Task ChangeCodeAsync()
    {
        if (IsBusy || Current is not { } current || Selected is not { } element)
        {
            return;
        }

        string replacement;

        using (var dialog = _forms.Create<CambiarCodigoDialog>())
        {
            dialog.CurrentCode = element.Codigo;

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            replacement = dialog.NewCode;
        }

        if (replacement == element.Codigo
            || !Confirm(
                "Cambiar código",
                $"¿Cambiar el código {element.Codigo} por {replacement} en {element.Nombre}? " +
                "El cambio es permanente y también modifica las órdenes ya ingresadas."))
        {
            return;
        }

        await ApplyAsync(
            current.Grupo,
            token => _definitions.ChangeCodeAsync(current.Grupo, element.Codigo, replacement, token), replacement,
            "Código cambiado.");
    }

    private async Task MergeAsync()
    {
        if (IsBusy || Current is not { } current || Selected is not { } target)
        {
            return;
        }

        var sources = MarkedSources(target.Codigo);

        if (sources.Count == 0
            || !Confirm(
                "Fusionar",
                $"¿Fusionar {(sources.Count == 1 ? "el código" : "los códigos")} {string.Join(", ", sources)} " +
                $"en el código {target.Codigo} - {target.Nombre}? Sus órdenes pasan a {target.Codigo} y los registros " +
                "fusionados se eliminan. No se puede deshacer."))
        {
            return;
        }

        await ApplyAsync(
            current.Grupo, token => _definitions.MergeAsync(current.Grupo, target.Codigo, sources, token),
            target.Codigo, "Registros fusionados.");
    }

    private async Task ApplyAsync(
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

    private void ShowWebDoctors()
    {
        using var dialog = _forms.Create<MedicosWebDialog>();

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ShowMessage("Médicos web publicados.");
        }
    }
}
