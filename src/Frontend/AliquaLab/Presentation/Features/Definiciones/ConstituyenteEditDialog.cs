using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>
/// Alta y modificación de un tipo de muestra, sección, subsección o categoría; muestra solo los datos del grupo.
/// </summary>
public class ConstituyenteEditDialog : DialogBase
{
    private static readonly (TamanoEtiqueta Value, string Title)[] Sizes =
        [(TamanoEtiqueta.Compacto, "Compacto"), (TamanoEtiqueta.Extendido, "Extendido")];

    private static readonly (PosicionValorId Value, string Title)[] Positions =
        [(PosicionValorId.Prefijo, "Prefijo"), (PosicionValorId.Sufijo, "Sufijo")];

    private static readonly (CodificacionTubo Value, string Title)[] Barcodes =
    [
        (CodificacionTubo.Code128, "Code 128"), (CodificacionTubo.Code39, "Code 39"),
        (CodificacionTubo.SinCodigoDeBarras, "Sin C.B."),
    ];

    private static readonly (ContenidoEspecifico Value, string Title)[] Specifics =
    [
        (ContenidoEspecifico.Ninguno, "(ninguno)"), (ContenidoEspecifico.SiglasDeExamenes, "Mostrar siglas de exámenes"),
        (ContenidoEspecifico.NombreCodificado, "Codificar nombre"),
    ];

    private static readonly (MaterialTubo Value, string Title)[] Materials =
        [(MaterialTubo.Suero, "Suero"), (MaterialTubo.Orina, "Orina"), (MaterialTubo.Otro, "Otro")];

    private readonly IConstituyentesService _definitions;
    private readonly Panel _content;
    private readonly Label _codeLabel;
    private readonly TextBox _codeTextBox;
    private readonly Label _nameLabel;
    private readonly TextBox _nameTextBox;
    private readonly Label _compactLabel;
    private readonly TextBox _compactTextBox;
    private readonly Label _siglaLabel;
    private readonly TextBox _siglaTextBox;
    private readonly CheckBox _enabledCheck;
    private readonly CheckBox _selectCheck;
    private readonly Label _formatLabel;
    private readonly ComboBox _formatCombo;
    private readonly Panel _tubePanel;
    private readonly ComboBox _sizeCombo;
    private readonly NumericUpDown _labelsNumber;
    private readonly ComboBox _positionCombo;
    private readonly ComboBox _barcodeCombo;
    private readonly NumericUpDown _digitsNumber;
    private readonly ComboBox _specificCombo;
    private readonly ComboBox _materialCombo;
    private readonly Label _messageLabel;
    private readonly List<int> _formatValues = [];
    private bool _loaded;

    public ConstituyenteEditDialog(IConstituyentesService definitions, ILogger<ConstituyenteEditDialog> logger)
        : base(logger)
    {
        _definitions = definitions;

        SuspendLayout();
        Name = "ConstituyenteEditDialog";
        ClientSize = new Size(440, 440);

        _content = new Panel { Bounds = new Rectangle(0, 0, 440, 344) };
        _codeLabel = AddLabel(_content, "Código", 15);
        _codeTextBox = AddText("_codeTextBox", 12, 80, ElementoDetalleValidator.MaxCodeLength);
        _nameLabel = AddLabel(_content, "Nombre", 45);
        _nameTextBox = AddText("_nameTextBox", 42, 306, ElementoDetalleValidator.MaxNameLength);
        _compactLabel = AddLabel(_content, "Id/Desc.", 75);
        _compactTextBox = AddText("_compactTextBox", 72, 306, ElementoDetalleValidator.MaxCompactLength);
        _siglaLabel = AddLabel(_content, "Sigla", 105);
        _siglaTextBox = AddText("_siglaTextBox", 102, 80, ElementoDetalleValidator.MaxSiglaLength);
        _enabledCheck = new CheckBox { Name = "_enabledCheck", Text = "Habilitado", Bounds = new Rectangle(122, 102, 110, 22) };
        _selectCheck = new CheckBox { Name = "_selectCheck", Bounds = new Rectangle(240, 102, 130, 22) };
        _formatLabel = AddLabel(_content, "Formato", 135);
        _formatCombo = new ComboBox
        {
            Name = "_formatCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(122, 132, 150, 23),
        };

        _tubePanel = new Panel { Name = "_tubePanel", Bounds = new Rectangle(0, 130, 440, 212) };
        AddLabel(_tubePanel, "Tamaño", 5);
        _sizeCombo = AddCombo("_sizeCombo", 2, Sizes.Select(s => s.Title));
        AddLabel(_tubePanel, "Etiquetas", 35);
        _labelsNumber = AddNumber("_labelsNumber", 32, 0, ElementoDetalleValidator.MaxLabels);
        AddLabel(_tubePanel, "Posición del valor", 65);
        _positionCombo = AddCombo("_positionCombo", 62, Positions.Select(s => s.Title));
        AddLabel(_tubePanel, "Codificación", 95);
        _barcodeCombo = AddCombo("_barcodeCombo", 92, Barcodes.Select(s => s.Title));
        AddLabel(_tubePanel, "Dígitos", 125);
        _digitsNumber = AddNumber(
            "_digitsNumber", 122, ElementoDetalleValidator.MinDigits, ElementoDetalleValidator.MaxDigits);
        AddLabel(_tubePanel, "Específico", 155);
        _specificCombo = AddCombo("_specificCombo", 152, Specifics.Select(s => s.Title));
        AddLabel(_tubePanel, "Tipo", 185);
        _materialCombo = AddCombo("_materialCombo", 182, Materials.Select(s => s.Title));
        _content.Controls.AddRange([_enabledCheck, _selectCheck, _formatCombo, _tubePanel]);

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 348, 416, 52) };
        Controls.Add(_content);
        Controls.Add(_messageLabel);
        AddButtons("Guardar", 404, 428);

        ResumeLayout(false);
        PerformLayout();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GrupoElemento Group { get; set; } = GrupoElemento.TipoMuestra;

    /// <summary>Registro a modificar; <c>null</c> para crear uno.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? ElementCode { get; set; }

    /// <summary>Nombre del grupo, para el título.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string GroupName { get; set; } = string.Empty;

    /// <summary>Formatos propios que puede elegir una sección.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<int> Formats { get; set; } = [];

    /// <summary>Código del registro grabado.</summary>
    public string? SavedCode { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var element = ElementCode is null
            ? new ElementoDetalle { Habilitado = true }
            : await _definitions.GetAsync(Group, ElementCode, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _codeTextBox.Text = element.Codigo;
        _codeTextBox.ReadOnly = ElementCode is not null;
        _nameTextBox.Text = element.Nombre;
        _compactTextBox.Text = element.Compacto;
        _siglaTextBox.Text = element.Sigla;
        _enabledCheck.Checked = element.Habilitado;
        _selectCheck.Checked = element.Selecto;
        FillFormats(element.Formato);

        var tube = element.Rotulacion;
        Select(_sizeCombo, Sizes, tube.Tamano);
        _labelsNumber.Value = Math.Clamp(tube.Etiquetas, 0, ElementoDetalleValidator.MaxLabels);
        Select(_positionCombo, Positions, tube.Posicion);
        Select(_barcodeCombo, Barcodes, tube.Codificacion);
        _digitsNumber.Value = Math.Clamp(
            tube.Digitos, ElementoDetalleValidator.MinDigits, ElementoDetalleValidator.MaxDigits);
        Select(_specificCombo, Specifics, tube.Especifico);
        Select(_materialCombo, Materials, tube.Tipo);

        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(_loaded && !busy);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ArrangeForGroup();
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

    private static Label AddLabel(Control parent, string text, int top)
    {
        var label = new Label { Text = text, Bounds = new Rectangle(12, top, 108, 20) };
        parent.Controls.Add(label);

        return label;
    }

    private static void Select<T>(ComboBox combo, (T Value, string Title)[] options, T value)
    {
        combo.SelectedIndex = Math.Max(
            0, Array.FindIndex(options, o => EqualityComparer<T>.Default.Equals(o.Value, value)));
    }

    private static T Chosen<T>(ComboBox combo, (T Value, string Title)[] options)
    {
        return options[Math.Max(0, combo.SelectedIndex)].Value;
    }

    private TextBox AddText(string name, int top, int width, int maxLength)
    {
        var box = new TextBox { Name = name, Bounds = new Rectangle(122, top, width, 23), MaxLength = maxLength };
        _content.Controls.Add(box);

        return box;
    }

    private ComboBox AddCombo(string name, int top, IEnumerable<string> titles)
    {
        var combo = new ComboBox
        {
            Name = name,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(122, top, 200, 23),
        };
        combo.Items.AddRange([.. titles]);
        _tubePanel.Controls.Add(combo);

        return combo;
    }

    private NumericUpDown AddNumber(string name, int top, int minimum, int maximum)
    {
        var number = new NumericUpDown
        {
            Name = name,
            Bounds = new Rectangle(122, top, 70, 23),
            Minimum = minimum,
            Maximum = maximum,
        };
        _tubePanel.Controls.Add(number);

        return number;
    }

    private void ArrangeForGroup()
    {
        Text = $"{(ElementCode is null ? "Nuevo" : "Modificar")}: {GroupName}";
        var sample = Group == GrupoElemento.TipoMuestra;
        var category = Group == GrupoElemento.Categoria;

        _codeLabel.Text = category ? "Valor Id" : "Código";
        _codeTextBox.MaxLength = category && ElementCode is null
            ? ElementoDetalleValidator.MaxCategoryCodeLength
            : ElementoDetalleValidator.MaxCodeLength;
        _nameLabel.Text = category ? "Descripción" : "Nombre";
        _compactLabel.Text = category ? "Subdescripción" : sample ? "Compacto" : "Id/Desc.";
        _siglaLabel.Visible = _siglaTextBox.Visible = sample;
        _enabledCheck.Visible = _selectCheck.Visible = !sample;
        _selectCheck.Text = Group switch
        {
            GrupoElemento.Seccion => "Controlable",
            GrupoElemento.Categoria => "No visible",
            _ => "Selecto",
        };
        _formatLabel.Visible = _formatCombo.Visible = Group == GrupoElemento.Seccion;
        _tubePanel.Visible = category;
    }

    private void FillFormats(int current)
    {
        _formatValues.Clear();
        _formatValues.Add(0);
        _formatValues.AddRange(Formats);

        // Un formato guardado que ya no existe se conserva.
        if (!_formatValues.Contains(current))
        {
            _formatValues.Add(current);
        }

        _formatCombo.Items.Clear();
        _formatCombo.Items.AddRange([.. _formatValues.Select(v => (object)(v == 0 ? "Global" : $"Propio {v}"))]);
        _formatCombo.SelectedIndex = _formatValues.IndexOf(current);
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
            Sigla = _siglaTextBox.Text.Trim(),
            Habilitado = _enabledCheck.Checked,
            Selecto = _selectCheck.Checked,
            Formato = _formatValues[Math.Max(0, _formatCombo.SelectedIndex)],
            Rotulacion = new RotulacionTubo
            {
                Tamano = Chosen(_sizeCombo, Sizes),
                Etiquetas = (int)_labelsNumber.Value,
                Posicion = Chosen(_positionCombo, Positions),
                Codificacion = Chosen(_barcodeCombo, Barcodes),
                Digitos = (int)_digitsNumber.Value,
                Especifico = Chosen(_specificCombo, Specifics),
                Tipo = Chosen(_materialCombo, Materials),
            },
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
