using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Alta y modificación de un elemento adicional (5 a 7).</summary>
public class ElementoAdicionalEditDialog : DialogBase
{
    private readonly IDefinicionesAdicionalesService _definitions;
    private readonly Panel _content;
    private readonly TextBox _codeTextBox;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _compactTextBox;
    private readonly CheckBox _enabledCheck;
    private readonly CheckBox _selectCheck;
    private readonly Label _associatedLabel;
    private readonly CheckedListBox _associatedList;
    private readonly Label _messageLabel;
    private readonly List<string> _associatedCodes = [];
    private IReadOnlyList<string> _originalAssociated = [];
    private bool _loaded;

    public ElementoAdicionalEditDialog(
        IDefinicionesAdicionalesService definitions, ILogger<ElementoAdicionalEditDialog> logger)
        : base(logger)
    {
        _definitions = definitions;

        SuspendLayout();
        Name = "ElementoAdicionalEditDialog";
        ClientSize = new Size(440, 470);

        _content = new Panel { Bounds = new Rectangle(0, 0, 440, 372) };
        AddLabel("Código", 15);
        _codeTextBox = AddText("_codeTextBox", 12, 80, ElementoDetalleValidator.MaxCodeLength);
        AddLabel("Nombre", 45);
        _nameTextBox = AddText("_nameTextBox", 42, 306, ElementoDetalleValidator.MaxNameLength);
        AddLabel("Id/Desc.", 75);
        _compactTextBox = AddText("_compactTextBox", 72, 306, ElementoDetalleValidator.MaxCompactLength);
        _enabledCheck = new CheckBox { Name = "_enabledCheck", Text = "Habilitado", Bounds = new Rectangle(122, 102, 110, 22) };
        _selectCheck = new CheckBox { Name = "_selectCheck", Text = "Selecto", Bounds = new Rectangle(240, 102, 110, 22) };
        _associatedLabel = new Label { Name = "_associatedLabel", Bounds = new Rectangle(12, 132, 416, 20) };
        _associatedList = new CheckedListBox
        {
            Name = "_associatedList",
            Bounds = new Rectangle(12, 154, 416, 212),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _content.Controls.AddRange([_enabledCheck, _selectCheck, _associatedLabel, _associatedList]);

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 376, 416, 52) };
        Controls.Add(_content);
        Controls.Add(_messageLabel);
        AddButtons("Guardar", 434, 428);

        ResumeLayout(false);
        PerformLayout();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GrupoElemento Group { get; set; } = GrupoElemento.Programa;

    /// <summary>Registro a modificar; <c>null</c> para crear uno.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? ElementCode { get; set; }

    /// <summary>Nombre del elemento, para el título.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ElementName { get; set; } = string.Empty;

    /// <summary>Registros que se pueden asociar; vacío si el elemento no se asocia.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<(string Code, string Title)> Options { get; set; } = [];

    /// <summary>Código del registro grabado.</summary>
    public string? SavedCode { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        Text = $"{(ElementCode is null ? "Nuevo" : "Modificar")}: {ElementName}";
        var element = ElementCode is null
            ? new ElementoDetalle { Habilitado = true }
            : await _definitions.GetAsync(Group, ElementCode, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _codeTextBox.Text = element.Codigo;
        _codeTextBox.ReadOnly = ElementCode is not null;
        _nameTextBox.Text = element.Nombre;
        _compactTextBox.Text = element.Compacto;
        _enabledCheck.Checked = element.Habilitado;
        _selectCheck.Checked = element.Selecto;
        FillAssociated(element.Asociados);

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
        _ = SaveAsync();

        // El diálogo se cierra cuando la grabación termina bien.
        return false;
    }

    private void AddLabel(string text, int top)
    {
        _content.Controls.Add(new Label { Text = text, Bounds = new Rectangle(12, top, 106, 20) });
    }

    private TextBox AddText(string name, int top, int width, int maxLength)
    {
        var box = new TextBox { Name = name, Bounds = new Rectangle(122, top, width, 23), MaxLength = maxLength };
        _content.Controls.Add(box);

        return box;
    }

    private void FillAssociated(IReadOnlyList<string> selected)
    {
        _originalAssociated = selected;
        _associatedCodes.Clear();
        _associatedList.Items.Clear();
        var marked = selected.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (code, title) in Options)
        {
            _associatedCodes.Add(code);
            _associatedList.Items.Add($"{code} - {title}", marked.Contains(code));
        }

        // Los asociados que no están en la lista se muestran para no perderlos al grabar.
        foreach (var code in selected.Where(c => !_associatedCodes.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList())
        {
            _associatedCodes.Add(code);
            _associatedList.Items.Add($"{code} - (no disponible)", true);
        }

        _associatedLabel.Text = _associatedCodes.Count > 0
            ? "Asociados (hasta 50)"
            : "Este elemento no tiene asociación.";
    }

    /// <summary>Los marcados, conservando el orden en que estaban guardados.</summary>
    private List<string> CheckedAssociated()
    {
        var marked = _associatedList.CheckedIndices.Cast<int>().Select(i => _associatedCodes[i]).ToList();
        var kept = _originalAssociated.Where(c => marked.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();

        return [.. kept, .. marked.Where(c => !kept.Contains(c, StringComparer.OrdinalIgnoreCase))];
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
        _messageLabel.Text = string.Empty;
        var element = new ElementoDetalle
        {
            Codigo = _codeTextBox.Text.Trim(),
            Nombre = _nameTextBox.Text.Trim(),
            Compacto = _compactTextBox.Text.Trim(),
            Habilitado = _enabledCheck.Checked,
            Selecto = _selectCheck.Checked,
            Asociados = CheckedAssociated(),
        };

        if (await RunAsync(token => ElementCode is null
                ? _definitions.CreateAsync(Group, element, token)
                : _definitions.UpdateAsync(Group, element, token)))
        {
            SavedCode = element.Codigo;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
