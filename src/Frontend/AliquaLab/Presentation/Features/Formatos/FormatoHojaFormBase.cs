using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>
/// Editor de una hoja impresa: la lista de elementos, el panel del elemento elegido y las opciones de la hoja. En
/// lugar de arrastrar botones, la posición se escribe como columna y fila.
/// </summary>
public abstract class FormatoHojaFormBase<TSettings> : FormBase
    where TSettings : class
{
    private readonly ComboBox _sheetCombo;
    private readonly DataGridView _grid;
    private readonly Panel _editor;
    private readonly Panel _settingsHost;
    private readonly Label _messageLabel;
    private readonly Button _saveButton;
    private readonly Button _discardButton;
    private readonly (HojaImpresa Sheet, string Title)[] _sheets;
    private FieldPanel<TSettings>? _settingsFields;
    private FieldPanel<ElementoHoja>? _fields;
    private List<ElementoHoja> _elements = [];
    private List<ElementoHoja> _stored = [];
    private TSettings? _storedSettings;
    private OrigenesHoja _sources = new([], []);
    private HojaImpresa _sheet;
    private int _current = -1;
    private bool _loaded;
    private bool _filling;

    private protected FormatoHojaFormBase(
        string name, string title, (HojaImpresa Sheet, string Title)[] sheets, ILogger logger)
        : base(logger)
    {
        _sheets = sheets;
        _sheet = sheets[0].Sheet;

        SuspendLayout();
        Name = name;
        Text = "AliquaLab - " + title;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1040, 640);
        MinimumSize = new Size(1056, 600);
        StartPosition = FormStartPosition.CenterParent;

        _sheetCombo = new ComboBox
        {
            Name = "_sheetCombo", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(72, 11, 420, 23),
        };
        _sheetCombo.Items.AddRange([.. sheets.Select(s => (object)s.Title)]);
        _sheetCombo.SelectedIndex = 0;

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 44, 480, 356),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
        AddColumn("N°", 30);
        AddColumn("Nombre", 80);
        AddColumn("Visible", 50);
        AddColumn("Col.", 35);
        AddColumn("Fila", 35);
        AddColumn("Texto", 140);

        _settingsHost = new Panel
        {
            Name = "_settingsHost",
            Bounds = new Rectangle(12, 408, 480, 142),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };

        _editor = new Panel
        {
            Name = "_editor",
            Bounds = new Rectangle(504, 44, 524, 506),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        var bottom = new FlowLayoutPanel
        {
            Bounds = new Rectangle(9, 556, 1019, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            WrapContents = false,
        };
        _saveButton = CreateButton("_saveButton", "Guardar", SaveAsync);
        _discardButton = CreateButton("_discardButton", "Descartar cambios", () => RunAsync(LoadSheetAsync));
        bottom.Controls.AddRange([_saveButton, _discardButton]);

        _messageLabel = new Label
        {
            Name = "_messageLabel", Bounds = new Rectangle(12, 592, 1016, 44),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.Add(new Label { Text = "Hoja", AutoSize = true, Location = new Point(12, 15) });
        Controls.AddRange([_sheetCombo, _grid, _settingsHost, _editor, bottom, _messageLabel]);

        _sheetCombo.SelectedIndexChanged += async (_, _) => await ChangeSheetAsync();
        // CurrentCellChanged y no SelectionChanged: al cambiar de fila por código, esta última llega con la anterior.
        _grid.CurrentCellChanged += (_, _) =>
        {
            if (!_filling && _grid.CurrentRow is { } row && row.Index != _current)
            {
                CommitEditor();
                ShowEditor(row.Index);
            }
        };

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private bool IsModified =>
        !_elements.SequenceEqual(_stored)
        || (_settingsFields is not null && !Equals(_settingsFields.Read(), _storedSettings));

    /// <summary>Pregunta antes de perder cambios; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    private protected abstract Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken);

    private protected abstract Task<(IReadOnlyList<ElementoHoja> Elements, TSettings Settings)> GetFormatAsync(
        HojaImpresa sheet, CancellationToken cancellationToken);

    private protected abstract Task SaveFormatAsync(
        HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, TSettings settings,
        CancellationToken cancellationToken);

    private protected abstract void BuildSettings(FieldPanel<TSettings> panel);

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        _sources = await GetSourcesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        await LoadSheetAsync(cancellationToken);
        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(!busy && _loaded);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CommitEditor();

        if (e.CloseReason == CloseReason.UserClosing && IsModified
            && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Cerrar y descartarlos?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    private static string DescribeVisibility(ElementoHoja element)
    {
        return (element.EsDato, element.Habilitado) switch
        {
            (_, 0) => "No",
            (true, 1) => "Rótulo",
            (true, 2) => "Valor",
            (true, _) => "Ambos",
            _ => "Sí",
        };
    }

    private static void FillRow(DataGridViewRow row, ElementoHoja element)
    {
        row.SetValues(
            element.Elemento, element.Nombre, DescribeVisibility(element), element.PosicionX, element.PosicionY,
            element.Contenido);
    }

    private static int WithBit(int value, int bit, bool on)
    {
        return on ? value | bit : value & ~bit;
    }

    // El legacy guardó nombres con otras mayúsculas ("verdana"): se muestran sin reescribirlos.
    private static void AddName(
        FieldPanel<ElementoHoja> panel, string name, string label, Func<ElementoHoja, string> get,
        Func<ElementoHoja, string, ElementoHoja> set, params (string Value, string Title)[] options)
    {
        panel.AddChoice(
            name, label,
            e => options.FirstOrDefault(o => string.Equals(o.Value, get(e), StringComparison.OrdinalIgnoreCase)).Value
                ?? get(e),
            (e, v) => string.Equals(v, get(e), StringComparison.OrdinalIgnoreCase) ? e : set(e, v),
            options);
    }

    private static void AddFont(
        FieldPanel<ElementoHoja> panel, string suffix, Func<ElementoHoja, EstiloTexto> get,
        Func<ElementoHoja, EstiloTexto, ElementoHoja> set)
    {
        AddName(
            panel, "_font" + suffix, "Tipo de letra", e => get(e).Fuente, (e, v) => set(e, get(e) with { Fuente = v }),
            ("", "(sin definir)"), ("Verdana", "Verdana"), ("New Roman", "Times New Roman"), ("Arial", "Arial"),
            ("Sans Serif", "Sans Serif"));
        AddName(
            panel, "_style" + suffix, "Estilo", e => get(e).Estilo, (e, v) => set(e, get(e) with { Estilo = v }),
            ("", "(sin definir)"), ("normal", "Normal"), ("negrita", "Negrita"), ("cursiva", "Cursiva"));
        panel.AddChoice(
            "_size" + suffix, "Tamaño", e => get(e).Tamano, (e, v) => set(e, get(e) with { Tamano = v }),
            (0, "(sin definir)"), (8, "8"), (9, "9"), (10, "10"), (11, "11"), (12, "12"), (14, "14"), (18, "18"),
            (24, "24"));
        panel.AddCheck(
            "_underline" + suffix, "Subrayado", e => get(e).Subrayado,
            (e, v) => set(e, get(e) with { Subrayado = v }));
    }

    private static void AddContent(FieldPanel<ElementoHoja> panel, string label, int maxLength)
    {
        // Si no se tocó, se conserva el texto guardado con sus espacios.
        panel.AddText(
            "_content", label, e => e.Contenido,
            (e, v) => v == e.Contenido.Trim() ? e : e with { Contenido = v }, maxLength);
    }

    private void AddColumn(string title, float weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    private Button CreateButton(string name, string text, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(130, 27) };
        button.Click += async (_, _) =>
        {
            _messageLabel.Text = string.Empty;
            await action();
        };

        return button;
    }

    private void SetEnabled(bool enabled)
    {
        _sheetCombo.Enabled = enabled && _sheets.Length > 1;
        _grid.Enabled = enabled;
        _editor.Enabled = enabled;
        _settingsHost.Enabled = enabled;
        _saveButton.Enabled = enabled;
        _discardButton.Enabled = enabled;
    }

    private async Task ChangeSheetAsync()
    {
        var sheet = _sheets[_sheetCombo.SelectedIndex].Sheet;

        if (_filling || sheet == _sheet)
        {
            return;
        }

        CommitEditor();

        if (IsModified && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?"))
        {
            _filling = true;
            _sheetCombo.SelectedIndex = Array.FindIndex(_sheets, s => s.Sheet == _sheet);
            _filling = false;
            return;
        }

        _messageLabel.Text = string.Empty;
        await RunAsync(LoadSheetAsync);
    }

    private async Task LoadSheetAsync(CancellationToken cancellationToken)
    {
        var sheet = _sheets[_sheetCombo.SelectedIndex].Sheet;

        // Se vacía antes de leer: si falla, no quedan elementos de otra hoja listos para guardar.
        Show(sheet, [], null);

        var (elements, settings) = await GetFormatAsync(sheet, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Show(sheet, elements, settings);

        if (elements.Count == 0)
        {
            ShowError("La hoja no tiene elementos definidos en la base de datos.");
        }
    }

    private void Show(HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, TSettings? settings)
    {
        _sheet = sheet;
        _stored = [.. elements];
        _elements = [.. elements];
        _current = -1;
        ShowSettings(settings);

        _filling = true;
        _grid.Rows.Clear();

        foreach (var element in _elements)
        {
            FillRow(_grid.Rows[_grid.Rows.Add()], element);
        }

        _filling = false;
        ShowEditor(_elements.Count > 0 ? 0 : -1);
    }

    private void ShowSettings(TSettings? settings)
    {
        _settingsFields = null;

        foreach (var old in _settingsHost.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }

        _storedSettings = settings;

        if (settings is null)
        {
            return;
        }

        var panel = new FieldPanel<TSettings>("_settingsPanel") { Dock = DockStyle.Fill };
        BuildSettings(panel);
        panel.Bind(settings);
        _settingsHost.Controls.Add(panel);
        _settingsFields = panel;
    }

    private void CommitEditor()
    {
        if (_fields is null || _current < 0 || _current >= _elements.Count)
        {
            return;
        }

        _elements[_current] = _fields.Read();
        FillRow(_grid.Rows[_current], _elements[_current]);
    }

    private void ShowEditor(int index)
    {
        _current = index;
        _fields = null;

        foreach (var old in _editor.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }

        if (index < 0 || index >= _elements.Count)
        {
            return;
        }

        var element = _elements[index];
        _fields = BuildFields(element);
        _fields.Dock = DockStyle.Fill;
        _fields.Bind(element);
        _editor.Controls.Add(_fields);
    }

    private FieldPanel<ElementoHoja> BuildFields(ElementoHoja element)
    {
        var panel = new FieldPanel<ElementoHoja>("_elementPanel");
        var zone = ZonaHoja.De(_sheet, element.Elemento);
        panel.AddHeader($"Elemento {element.Elemento} - {element.Nombre}");
        panel.AddCheck(
            "_visible", element.EsDato ? "Mostrar rótulo" : "Visible", e => (e.Habilitado & 1) != 0,
            (e, v) => e with { Habilitado = WithBit(e.Habilitado, 1, v) });

        if (element.EsDato)
        {
            panel.AddCheck(
                "_value", "Mostrar valor", e => (e.Habilitado & 2) != 0,
                (e, v) => e with { Habilitado = WithBit(e.Habilitado, 2, v) });
        }

        panel.AddNumber(
            "_column", $"Columna ({zone.ColumnaMinima} a {zone.ColumnaMaxima})", e => e.PosicionX,
            (e, v) => e with { PosicionX = v }, zone.ColumnaMinima, zone.ColumnaMaxima);
        panel.AddNumber(
            "_row", $"Fila ({zone.FilaMinima} a {zone.FilaMaxima})", e => e.PosicionY,
            (e, v) => e with { PosicionY = v }, zone.FilaMinima, zone.FilaMaxima);
        panel.AddNumber("_adjustX", "Ajuste horizontal", e => e.AjusteX, (e, v) => e with { AjusteX = v }, 0, 9);
        panel.AddNumber("_adjustY", "Ajuste vertical", e => e.AjusteY, (e, v) => e with { AjusteY = v }, 0, 9);

        switch (element.Tipo)
        {
            case "T":
                AddContent(panel, "Texto", 250);
                AddFont(panel, string.Empty, e => e.Letra, (e, f) => e with { Letra = f });
                panel.AddCheck(
                    "_centered", "Centrado", e => e.Letra.Centrado,
                    (e, v) => e with { Letra = e.Letra with { Centrado = v } });
                break;
            case "R" or "D":
                var sources = element.Tipo == "D" ? _sources.Examen : _sources.Orden;
                panel.AddChoice(
                    "_source", "Dato que muestra", e => e.Numero, (e, v) => e with { Numero = v },
                    [.. sources.Select(s => (s.Numero, s.Nombre))]);
                AddContent(panel, "Rótulo", 50);
                AddFont(panel, string.Empty, e => e.Letra, (e, f) => e with { Letra = f });
                panel.AddHeader("Valor");
                AddFont(panel, "Value", e => e.LetraValor, (e, f) => e with { LetraValor = f });
                panel.AddNumber(
                    "_separation", "Separación", e => e.Separacion, (e, v) => e with { Separacion = v }, 0, 15);
                panel.AddChoice(
                    "_valuePlace", "Ubicación del valor", e => e.UbicacionValor,
                    (e, v) => e with { UbicacionValor = v }, ("H", "Al lado"), ("V", "Abajo"));
                break;
            case "L":
                AddName(
                    panel, "_lineType", "Tipo de línea", e => e.TipoLinea, (e, v) => e with { TipoLinea = v },
                    ("", "(sin definir)"), ("Continua", "Continua"), ("Punteada", "Punteada"));
                panel.AddNumber("_width", "Ancho", e => e.Ancho, (e, v) => e with { Ancho = v }, 0, 999);
                panel.AddNumber(
                    "_height", "Alto (1: línea; más: marco)", e => e.Alto, (e, v) => e with { Alto = v }, 0, 999);
                break;
        }

        return panel;
    }

    private Task SaveAsync()
    {
        CommitEditor();

        if (_settingsFields is null)
        {
            return Task.CompletedTask;
        }

        var settings = _settingsFields.Read();

        return RunAsync(async cancellationToken =>
        {
            var selected = _current;
            await SaveFormatAsync(_sheet, _elements, settings, cancellationToken);
            await LoadSheetAsync(cancellationToken);

            if (selected >= 0 && selected < _grid.Rows.Count)
            {
                _grid.CurrentCell = _grid.Rows[selected].Cells[0];
            }

            _messageLabel.ForeColor = SystemColors.ControlText;
            _messageLabel.Text = "Formato guardado.";
        });
    }
}
