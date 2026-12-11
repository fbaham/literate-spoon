using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Elementos constituyentes (reemplaza <c>Menu63_DefinicionesConstituyentes</c>): tipos de muestra, secciones,
/// subsecciones y categorías, un grupo a la vez.
/// </summary>
public class ConstituyentesForm : FormBase
{
    private readonly IConstituyentesService _definitions;
    private readonly IFormFactory _forms;
    private readonly ComboBox _groupCombo;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _pluralTextBox;
    private readonly Button _renameButton;
    private readonly DataGridView _grid;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _examsButton;
    private readonly Label _messageLabel;
    private ConstituyentesSettings? _settings;
    private bool _filling;

    public ConstituyentesForm(
        IConstituyentesService definitions, IFormFactory forms, ILogger<ConstituyentesForm> logger)
        : base(logger)
    {
        _definitions = definitions;
        _forms = forms;

        SuspendLayout();
        Name = "ConstituyentesForm";
        Text = "AliquaLab - Elementos constituyentes";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(700, 500);
        MinimumSize = new Size(716, 420);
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
        _nameTextBox = new TextBox { Name = "_elementNameTextBox", Bounds = new Rectangle(76, 44, 180, 23), MaxLength = 50, TabIndex = 1 };
        var pluralLabel = new Label { Text = "Plural", Bounds = new Rectangle(266, 47, 42, 20) };
        _pluralTextBox = new TextBox { Name = "_pluralTextBox", Bounds = new Rectangle(310, 44, 180, 23), MaxLength = 50, TabIndex = 2 };
        _renameButton = CreateButton("_renameButton", "Guardar", 92);
        _renameButton.Location = new Point(500, 42);
        _renameButton.TabIndex = 3;

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 76, 676, 330),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            TabIndex = 4,
        };
        AddColumn("Código", 50);
        AddColumn("Nombre", 220);
        AddColumn("Id/Desc.", 120);
        AddColumn("Habilitado", 55);

        _newButton = CreateButton("_newButton", "Nuevo", 80);
        _editButton = CreateButton("_editButton", "Modificar", 80);
        _deleteButton = CreateButton("_deleteButton", "Eliminar", 80);
        _examsButton = CreateButton("_examsButton", "Exámenes...", 100);
        var bar = new FlowLayoutPanel
        {
            Bounds = new Rectangle(12, 412, 676, 30),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 5,
        };
        bar.Controls.AddRange([_newButton, _editButton, _deleteButton, _examsButton]);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 446, 676, 46),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange(
            [groupLabel, _groupCombo, nameLabel, _nameTextBox, pluralLabel, _pluralTextBox, _renameButton, _grid, bar, _messageLabel]);

        _groupCombo.SelectedIndexChanged += async (_, _) => await ChangeGroupAsync();
        _grid.SelectionChanged += (_, _) => UpdateButtons();
        _grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && Selected is { } element)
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
        _examsButton.Click += async (_, _) => await ShowExamsAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    private ElementoDetalle? Selected =>
        _grid.SelectedRows.Count > 0 ? (ElementoDetalle?)_grid.SelectedRows[0].Tag : null;

    private GrupoConstituyenteDto? Current =>
        _settings is { } settings && _groupCombo.SelectedIndex >= 0 && _groupCombo.SelectedIndex < settings.Grupos.Count
            ? settings.Grupos[_groupCombo.SelectedIndex]
            : null;

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected virtual void Inform(string title, string message)
    {
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await _definitions.GetSettingsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _settings = settings;
        FillGroups(0);

        if (Current is { } current)
        {
            ShowGroup(current);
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

    private static string Title(GrupoConstituyenteDto group)
    {
        return group.Plural.Trim().Length > 0 ? group.Plural.Trim() : $"Elemento {(int)group.Grupo}";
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

    private void FillGroups(int selected)
    {
        _filling = true;
        _groupCombo.Items.Clear();
        _groupCombo.Items.AddRange([.. _settings!.Grupos.Select(g => (object)Title(g))]);

        if (_groupCombo.Items.Count > 0)
        {
            _groupCombo.SelectedIndex = Math.Clamp(selected, 0, _groupCombo.Items.Count - 1);
        }

        _filling = false;
    }

    private void ShowGroup(GrupoConstituyenteDto group)
    {
        var sample = group.Grupo == GrupoElemento.TipoMuestra;
        _nameTextBox.Text = group.Nombre;
        _pluralTextBox.Text = group.Plural;
        _grid.Columns[2].HeaderText = sample ? "Sigla" : "Id/Desc.";
        _grid.Columns[3].Visible = !sample;
    }

    private void UpdateButtons()
    {
        // Sin la configuración (p. ej. sin permiso) no hay nada que hacer en la ventana.
        var current = Current;
        var ready = !IsBusy && current is not null;
        var selected = ready && Selected is not null;

        _groupCombo.Enabled = _newButton.Enabled = ready;
        _nameTextBox.Enabled = _pluralTextBox.Enabled = _renameButton.Enabled =
            ready && current!.Grupo != GrupoElemento.TipoMuestra;
        _editButton.Enabled = _deleteButton.Enabled = selected;
        _examsButton.Visible = current?.Grupo == GrupoElemento.Categoria;
        _examsButton.Enabled = selected;
    }

    private async Task ChangeGroupAsync()
    {
        if (_filling || Current is not { } current)
        {
            return;
        }

        // Si la carga falla no deben quedar filas del grupo anterior.
        _grid.Rows.Clear();
        ShowGroup(current);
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
                element.Codigo, element.Nombre,
                group == GrupoElemento.TipoMuestra ? element.Sigla : element.Compacto,
                element.Habilitado ? "Sí" : "No");
            _grid.Rows[index].Tag = element;
        }

        if (_grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as ElementoDetalle)?.Codigo == code) is { } row)
        {
            _grid.CurrentCell = row.Cells[0];
        }

        UpdateButtons();
    }

    private async Task RenameAsync()
    {
        if (Current is not { } current)
        {
            return;
        }

        var name = _nameTextBox.Text;
        var plural = _pluralTextBox.Text;

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await _definitions.RenameGroupAsync(current.Grupo, name, plural, cancellationToken);
                var settings = await _definitions.GetSettingsAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                var selected = _groupCombo.SelectedIndex;
                _settings = settings;
                FillGroups(selected);

                if (Current is { } saved)
                {
                    ShowGroup(saved);
                }
            }))
        {
            ShowMessage("Nombre del elemento guardado.");
        }
    }

    /// <summary>Abre el editor; sin código, crea un registro.</summary>
    private async Task EditAsync(string? code)
    {
        if (IsBusy || Current is not { } current)
        {
            return;
        }

        string? saved;

        using (var dialog = _forms.Create<ConstituyenteEditDialog>())
        {
            dialog.Group = current.Grupo;
            dialog.ElementCode = code;
            dialog.GroupName = current.Nombre;
            dialog.Formats = _settings!.Formatos;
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

        if (await RunAsync(async cancellationToken =>
            {
                ShowMessage(string.Empty);
                await _definitions.DeleteAsync(current.Grupo, element.Codigo, cancellationToken);
                await ReloadAsync(current.Grupo, null, cancellationToken);
            }))
        {
            ShowMessage("Registro eliminado.");
        }
    }

    private async Task ShowExamsAsync()
    {
        if (Selected is not { } category)
        {
            return;
        }

        IReadOnlyList<string> exams = [];

        if (await RunAsync(async token => exams = await _definitions.GetExamsOfCategoryAsync(category.Codigo, token)))
        {
            Inform(
                "Exámenes asociados",
                exams.Count == 0
                    ? $"{category.Codigo} no está asociada con ningún examen."
                    : $"{category.Codigo} está asociada con: {string.Join("; ", exams)}");
        }
    }
}
