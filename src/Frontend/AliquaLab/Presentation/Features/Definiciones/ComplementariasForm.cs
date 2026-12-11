using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Definiciones complementarias (reemplaza <c>Menu65_DefinicionesComplementarias</c>): elementos 8, 9, 10 y 16, con
/// cambio de código y fusión.
/// </summary>
public class ComplementariasForm : ElementosForm
{
    private const int MergeColumn = 0;

    private readonly IComplementariasService _complementary;
    private readonly IFormFactory _forms;
    private readonly TextBox _pluralTextBox;
    private readonly ComboBox _examCombo;
    private readonly Button _changeCodeButton;
    private readonly Button _mergeButton;
    private readonly List<string> _examCodes = [];
    private ComplementariasSettings? _settings;

    public ComplementariasForm(
        IComplementariasService complementary, IFormFactory forms, ILogger<ComplementariasForm> logger)
        : base(complementary, forms, logger)
    {
        _complementary = complementary;
        _forms = forms;
        Name = "ComplementariasForm";
        Text = "AliquaLab - Definiciones complementarias";

        var pluralLabel = new Label { Text = "Plural", Bounds = new Rectangle(236, 47, 42, 20) };
        _pluralTextBox = new TextBox
        {
            Name = "_pluralTextBox", Bounds = new Rectangle(280, 44, 130, 23), MaxLength = 50, TabIndex = 2,
        };
        var examLabel = new Label { Text = "Obligatorio para", Bounds = new Rectangle(418, 47, 100, 20) };
        _examCombo = new ComboBox
        {
            Name = "_examCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(520, 44, 126, 23),
            TabIndex = 3,
        };
        Controls.AddRange([pluralLabel, _pluralTextBox, examLabel, _examCombo]);

        Grid.Columns.Insert(MergeColumn, new DataGridViewCheckBoxColumn { HeaderText = "Fusionar", FillWeight = 45 });
        // La marca de fusión cuenta apenas se hace clic, sin salir de la celda.
        Grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (Grid.IsCurrentCellDirty)
            {
                Grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        };
        Grid.CellValueChanged += (_, _) => UpdateButtons();

        _changeCodeButton = CreateButton("_changeCodeButton", "Cambiar código...", 120);
        _mergeButton = CreateButton("_mergeButton", "Fusionar...", 90);
        AddBarButton(_changeCodeButton);
        AddBarButton(_mergeButton);
        _changeCodeButton.Click += async (_, _) => await ChangeCodeAsync();
        _mergeButton.Click += async (_, _) => await MergeAsync();
    }

    protected override async Task<IReadOnlyList<(GrupoElemento Group, string Title)>> LoadGroupsAsync(
        CancellationToken cancellationToken)
    {
        _settings = await _complementary.GetSettingsAsync(cancellationToken);

        return _settings.Elementos
            .Select(e => (e.Grupo, e.Definicion.Plural.Trim().Length > 0
                ? e.Definicion.Plural.Trim()
                : $"Elemento {(int)e.Grupo}"))
            .ToList();
    }

    protected override void ShowDefinition(GrupoElemento group)
    {
        if (_settings?.Elementos.FirstOrDefault(e => e.Grupo == group)?.Definicion is not { } definition)
        {
            return;
        }

        NameTextBox.Text = definition.Nombre;
        _pluralTextBox.Text = definition.Plural;

        _examCodes.Clear();
        _examCombo.Items.Clear();
        AddExam(string.Empty, "(ninguno)");

        foreach (var exam in _settings.Examenes)
        {
            AddExam(exam.Codigo, exam.Compacto);
        }

        var selected = _examCodes.FindIndex(
            c => string.Equals(c, definition.ExamenObligatorio, StringComparison.OrdinalIgnoreCase));

        // Un examen que ya no está habilitado se muestra para no perderlo al grabar.
        if (selected < 0)
        {
            AddExam(definition.ExamenObligatorio, $"{definition.ExamenObligatorio} (no disponible)");
            selected = _examCodes.Count - 1;
        }

        _examCombo.SelectedIndex = selected;
    }

    protected override Task SaveDefinitionAsync(GrupoElemento group, CancellationToken cancellationToken)
    {
        var exam = _examCombo.SelectedIndex >= 0 ? _examCodes[_examCombo.SelectedIndex] : string.Empty;

        return _complementary.UpdateDefinitionAsync(
            group, new DefinicionComplementaria(NameTextBox.Text, _pluralTextBox.Text, exam), cancellationToken);
    }

    protected override void UpdateButtons()
    {
        base.UpdateButtons();

        // La grilla puede avisar cambios mientras se construye, antes de que existan estos controles.
        if (_mergeButton is null)
        {
            return;
        }

        var element = !IsBusy && CurrentGroup is not null ? Selected : null;
        _pluralTextBox.Enabled = _examCombo.Enabled = RenameButton.Enabled;
        _changeCodeButton.Enabled = element is not null;
        _mergeButton.Enabled = element is not null && MarkedSources(element.Codigo).Count > 0;
    }

    private void AddExam(string code, string title)
    {
        _examCodes.Add(code);
        _examCombo.Items.Add(title);
    }

    /// <summary>Códigos marcados para fusionar en <paramref name="target"/>.</summary>
    private List<string> MarkedSources(string target)
    {
        return Grid.Rows.Cast<DataGridViewRow>()
            .Where(r => r.Cells[MergeColumn].Value is true && r.Tag is ElementoDetalle)
            .Select(r => ((ElementoDetalle)r.Tag!).Codigo)
            .Where(code => code != target)
            .ToList();
    }

    private async Task ChangeCodeAsync()
    {
        if (IsBusy || CurrentGroup is not { } group || Selected is not { } element)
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
            group, token => _complementary.ChangeCodeAsync(group, element.Codigo, replacement, token), replacement,
            "Código cambiado.");
    }

    private async Task MergeAsync()
    {
        if (IsBusy || CurrentGroup is not { } group || Selected is not { } target)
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
            group, token => _complementary.MergeAsync(group, target.Codigo, sources, token), target.Codigo,
            "Registros fusionados.");
    }
}
