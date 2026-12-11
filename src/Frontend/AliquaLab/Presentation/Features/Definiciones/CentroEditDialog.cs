using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Alta o modificación de un centro. Para cambiar el código existe una operación aparte.</summary>
public class CentroEditDialog : DialogBase
{
    private const int MaxNumber = 99_999_999;

    private static readonly (ModoPendientesWeb Value, string Title)[] PendingModes =
    [
        (ModoPendientesWeb.NoInformar, "No informar pendientes"),
        (ModoPendientesWeb.PrimeraPagina, "Informar en primera página"),
        (ModoPendientesWeb.UltimaPagina, "Informar en última página"),
        (ModoPendientesWeb.ArchivoAparte, "Informar en archivo aparte"),
        (ModoPendientesWeb.EnviarEnCero, "Enviar Pendientes=0"),
        (ModoPendientesWeb.ComoResultado, "Informar como resultado"),
    ];

    private static readonly (AlcancePrestaciones Value, string Title)[] Scopes =
    [
        (AlcancePrestaciones.Todas, "Todas"), (AlcancePrestaciones.TodasMenosLasMarcadas, "Todas menos las marcadas"),
        (AlcancePrestaciones.SoloLasMarcadas, "Sólo las marcadas"),
    ];

    private readonly IDefinicionesBasicasService _definitions;
    private readonly Panel _content;
    private readonly TextBox _codeTextBox;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _compactTextBox;
    private readonly CheckBox _enabledCheck;
    private readonly CheckBox _remoteCheck;
    private readonly CheckBox _selectCheck;
    private readonly CheckBox _asideCheck;
    private readonly NumericUpDown _baseNumber;
    private readonly NumericUpDown _rangeNumber;
    private readonly NumericUpDown _stepNumber;
    private readonly ComboBox _formatCombo;
    private readonly ComboBox _webFormatCombo;
    private readonly ComboBox _copy1Combo;
    private readonly CheckBox _useCopy2Check;
    private readonly ComboBox _copy2Combo;
    private readonly CheckBox _excludeCheck;
    private readonly ComboBox _scopeCombo;
    private readonly CheckedListBox _examList;
    private readonly Label _messageLabel;
    private readonly List<string> _examCodes = [];
    private readonly List<int> _formats = [];
    private readonly List<int> _webFormats = [];
    private IReadOnlyList<string> _originalExams = [];
    private bool _loaded;

    public CentroEditDialog(IDefinicionesBasicasService definitions, ILogger<CentroEditDialog> logger)
        : base(logger)
    {
        _definitions = definitions;

        SuspendLayout();
        Name = "CentroEditDialog";
        ClientSize = new Size(760, 500);
        _content = new Panel { Name = "_content", Bounds = new Rectangle(0, 0, 760, 430), TabIndex = 0 };

        var top = 12;
        _codeTextBox = AddText("_codeTextBox", "Código", ref top, 5, 80);
        _nameTextBox = AddText("_nameTextBox", "Nombre", ref top, 50, 270);
        _compactTextBox = AddText("_compactTextBox", "Id/Desc.", ref top, 25, 200);
        _enabledCheck = AddCheck("_enabledCheck", "Habilitado", 140, top, 110);
        _remoteCheck = AddCheck("_remoteCheck", "Sólo ingreso remoto", 260, top, 160);
        top += 26;
        _selectCheck = AddCheck("_selectCheck", "Selecto", 140, top, 110);
        _asideCheck = AddCheck("_asideCheck", "Apartado", 260, top, 160);
        top += 30;
        _baseNumber = AddNumber("_baseNumber", "Correlativo base", ref top);
        _rangeNumber = AddNumber("_rangeNumber", "Rango", ref top);
        _stepNumber = AddNumber("_stepNumber", "Salto", ref top);
        _formatCombo = AddCombo("_formatCombo", "Formato laboratorio", ref top, []);
        _webFormatCombo = AddCombo("_webFormatCombo", "Formato web", ref top, []);
        _copy1Combo = AddCombo("_copy1Combo", "Copia 1 web", ref top, PendingModes.Select(m => m.Title));
        _useCopy2Check = AddCheck("_useCopy2Check", "Utilizar copia 2 web", 140, top, 270);
        top += 28;
        _copy2Combo = AddCombo("_copy2Combo", "Copia 2 web", ref top, PendingModes.Select(m => m.Title));
        _excludeCheck = AddCheck("_excludeCheck", "Excluir exámenes restrictivos", 140, top, 270);

        AddLabel("Alcance", 440, 12, 60);
        _scopeCombo = new ComboBox
        {
            Name = "_scopeCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(504, 12, 244, 23),
        };
        _scopeCombo.Items.AddRange([.. Scopes.Select(s => (object)s.Title)]);
        AddLabel("Prestaciones asociadas (hasta 50)", 440, 44, 300);
        _examList = new CheckedListBox
        {
            Name = "_examList",
            Bounds = new Rectangle(440, 68, 308, 350),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _content.Controls.AddRange([_scopeCombo, _examList]);

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 434, 540, 60) };
        Controls.Add(_content);
        Controls.Add(_messageLabel);
        AddButtons("Guardar", 462, 748);

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Centro a modificar; <c>null</c> para crear uno.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? CentroCode { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DefinicionesBasicasSettings Settings { get; set; } =
        new(new DefinicionElemento(string.Empty, string.Empty, UsoAsociados.SinDefinir), [], []);

    /// <summary>Código del centro grabado.</summary>
    public string? SavedCode { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        Text = CentroCode is null ? "Nuevo centro" : "Modificar centro";
        var centro = CentroCode is null
            ? new Centro { Habilitado = true }
            : await _definitions.GetCentroAsync(CentroCode, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _codeTextBox.Text = centro.Codigo;
        _codeTextBox.ReadOnly = CentroCode is not null;
        _nameTextBox.Text = centro.Nombre;
        _compactTextBox.Text = centro.Compacto;
        _enabledCheck.Checked = centro.Habilitado;
        _remoteCheck.Checked = centro.SoloIngresoRemoto;
        _selectCheck.Checked = centro.Selecto;
        _asideCheck.Checked = centro.Apartado;
        _baseNumber.Value = Math.Clamp(centro.CorrelativoBase, 0, MaxNumber);
        _rangeNumber.Value = Math.Clamp(centro.Rango, 0, MaxNumber);
        _stepNumber.Value = Math.Clamp(centro.Salto, 0, MaxNumber);
        FillFormats(_formatCombo, _formats, centro.Formato);
        FillFormats(_webFormatCombo, _webFormats, centro.FormatoWeb);
        Select(_copy1Combo, PendingModes, centro.PendientesCopia1);
        _useCopy2Check.Checked = centro.UsaCopia2Web;
        Select(_copy2Combo, PendingModes, centro.PendientesCopia2);
        _excludeCheck.Checked = centro.ExcluyeRestrictivos;
        Select(_scopeCombo, Scopes, centro.Alcance);
        FillExams(centro.Examenes);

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

    private static void Select<T>(ComboBox combo, (T Value, string Title)[] options, T value)
    {
        combo.SelectedIndex = Math.Max(
            0, Array.FindIndex(options, o => EqualityComparer<T>.Default.Equals(o.Value, value)));
    }

    private void FillFormats(ComboBox combo, List<int> values, int current)
    {
        values.Clear();
        values.Add(0);
        values.AddRange(Settings.Formatos);

        // Un formato guardado que ya no existe se conserva.
        if (!values.Contains(current))
        {
            values.Add(current);
        }

        combo.Items.Clear();
        combo.Items.AddRange([.. values.Select(v => (object)(v == 0 ? "Global" : $"Propio {v}"))]);
        combo.SelectedIndex = values.IndexOf(current);
    }

    private void FillExams(IReadOnlyList<string> selected)
    {
        _originalExams = selected;
        _examCodes.Clear();
        _examList.Items.Clear();
        var marked = selected.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var exam in Settings.Examenes)
        {
            _examCodes.Add(exam.Codigo);
            _examList.Items.Add($"{exam.Codigo} - {exam.Compacto}", marked.Contains(exam.Codigo));
        }

        // Las asociadas que ya no están habilitadas se muestran para no perderlas al grabar.
        foreach (var code in selected.Where(c => !_examCodes.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList())
        {
            _examCodes.Add(code);
            _examList.Items.Add($"{code} - (no habilitada)", true);
        }
    }

    /// <summary>Las marcadas, conservando el orden en que estaban guardadas.</summary>
    private List<string> CheckedExams()
    {
        var marked = _examList.CheckedIndices.Cast<int>().Select(i => _examCodes[i]).ToList();
        var kept = _originalExams.Where(c => marked.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();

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
        var centro = new Centro
        {
            Codigo = _codeTextBox.Text.Trim(),
            Nombre = _nameTextBox.Text.Trim(),
            Compacto = _compactTextBox.Text.Trim(),
            Habilitado = _enabledCheck.Checked,
            SoloIngresoRemoto = _remoteCheck.Checked,
            Selecto = _selectCheck.Checked,
            Apartado = _asideCheck.Checked,
            CorrelativoBase = (int)_baseNumber.Value,
            Rango = (int)_rangeNumber.Value,
            Salto = (int)_stepNumber.Value,
            Formato = _formats[_formatCombo.SelectedIndex],
            FormatoWeb = _webFormats[_webFormatCombo.SelectedIndex],
            PendientesCopia1 = PendingModes[_copy1Combo.SelectedIndex].Value,
            UsaCopia2Web = _useCopy2Check.Checked,
            PendientesCopia2 = PendingModes[_copy2Combo.SelectedIndex].Value,
            ExcluyeRestrictivos = _excludeCheck.Checked,
            Alcance = Scopes[_scopeCombo.SelectedIndex].Value,
            Examenes = CheckedExams(),
        };

        var saved = await RunAsync(cancellationToken => CentroCode is null
            ? _definitions.CreateCentroAsync(centro, cancellationToken)
            : _definitions.UpdateCentroAsync(centro, cancellationToken));

        if (saved)
        {
            SavedCode = centro.Codigo;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void AddLabel(string text, int left, int top, int width = 125)
    {
        _content.Controls.Add(new Label { Text = text, Bounds = new Rectangle(left, top + 3, width, 20) });
    }

    private TextBox AddText(string name, string label, ref int top, int maxLength, int width)
    {
        AddLabel(label, 12, top);
        var box = new TextBox { Name = name, Bounds = new Rectangle(140, top, width, 23), MaxLength = maxLength };
        _content.Controls.Add(box);
        top += 28;

        return box;
    }

    private NumericUpDown AddNumber(string name, string label, ref int top)
    {
        AddLabel(label, 12, top);
        var number = new NumericUpDown { Name = name, Bounds = new Rectangle(140, top, 110, 23), Maximum = MaxNumber };
        _content.Controls.Add(number);
        top += 28;

        return number;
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
            Bounds = new Rectangle(140, top, 270, 23),
        };
        combo.Items.AddRange([.. items]);
        _content.Controls.Add(combo);
        top += 28;

        return combo;
    }
}
