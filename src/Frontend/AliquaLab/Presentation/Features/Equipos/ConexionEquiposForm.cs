using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Equipos;

/// <summary>
/// Configuración de autoanalizadores (reemplaza <c>Menu81_ConexionEquipos</c> y <c>Ventana_Equipos</c>). Copiar y pegar
/// parámetros funciona dentro de la ventana.
/// </summary>
public class ConexionEquiposForm : FormBase
{
    private readonly IEquipoConfigService _service;
    private readonly TabControl _tabs;
    private readonly Label _messageLabel;
    private readonly List<Button> _buttons = [];

    private readonly DataGridView _instanceGrid;
    private readonly Panel _definitionHost;
    private readonly DataGridView _parameterGrid;
    private readonly DataGridViewComboBoxColumn _examColumn;
    private readonly Label _portsLabel;
    private readonly Button _newButton;

    private readonly DataGridView _equivalenceGrid;
    private readonly TextBox _codeBox;
    private readonly TextBox _receivedBox;
    private readonly TextBox _meaningBox;

    private readonly DataGridView _analyzerGrid;
    private readonly TextBox _analyzerName;
    private readonly TextBox _analyzerCode;

    private List<InstanciaResumen> _instances = [];
    private IReadOnlyList<ExamenComunicable> _exams = [];
    private IReadOnlyList<Analizador> _analyzers = [];
    private IReadOnlyList<Equivalencia> _equivalences = [];
    private IReadOnlyList<ParametroEquipo> _clipboard = [];
    private BindingList<ParameterRow> _rows = [];
    private FieldPanel<InstanciaEquipo>? _fields;
    private InstanciaEquipo? _stored;
    private int? _original;
    private Equivalencia? _equivalence;
    private string? _analyzer;
    private bool _loaded;
    private bool _filling;

    public ConexionEquiposForm(IEquipoConfigService service, ILogger<ConexionEquiposForm> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "ConexionEquiposForm";
        Text = "AliquaLab - Configuración de autoanalizadores";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1100, 700);
        MinimumSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterParent;

        _tabs = new TabControl { Name = "_tabs", Dock = DockStyle.Fill };
        _messageLabel = new Label { Name = "_messageLabel", Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(6) };

        // Definición
        _instanceGrid = CreateGrid("_instanceGrid", ("Instancia", 100), ("Analizador", 130), ("#", 30));
        _instanceGrid.Dock = DockStyle.Left;
        _instanceGrid.Width = 300;

        _definitionHost = new Panel { Name = "_definitionHost", Dock = DockStyle.Top, Height = 270 };
        _portsLabel = new Label { Name = "_portsLabel", Dock = DockStyle.Top, Height = 20 };

        _examColumn = new DataGridViewComboBoxColumn
        {
            Name = "_examColumn", HeaderText = "Examen", DataPropertyName = nameof(ParameterRow.Examen),
            ValueMember = nameof(ExamOption.Code), DisplayMember = nameof(ExamOption.Title), FillWeight = 160,
            FlatStyle = FlatStyle.Flat,
        };
        _parameterGrid = new DataGridView
        {
            Name = "_parameterGrid",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
        _parameterGrid.Columns.AddRange(
        [
            TextColumn("#", nameof(ParameterRow.Linea), 40),
            TextColumn("Ítem", nameof(ParameterRow.Parametro), 80),
            _examColumn,
            TextColumn("Posición", nameof(ParameterRow.Posicion), 55),
            TextColumn("Dígitos", nameof(ParameterRow.Caracteres), 50),
            TextColumn("Técnica", nameof(ParameterRow.IdTecnica), 70),
            TextColumn("Salida", nameof(ParameterRow.Salida), 70),
            TextColumn("Llegada", nameof(ParameterRow.Llegada), 70),
            TextColumn("Formato", nameof(ParameterRow.Formato), 70),
            TextColumn("Muestra", nameof(ParameterRow.Muestra), 60),
            TextColumn("Id. tubo", nameof(ParameterRow.Categoria), 50, readOnly: true),
            CheckColumn("V-N", nameof(ParameterRow.Validable)),
            CheckColumn("Activo", nameof(ParameterRow.Habilitado)),
        ]);
        _parameterGrid.DataError += (_, e) =>
        {
            e.ThrowException = false;
            ShowError("El valor ingresado no es válido para esa columna.");
        };

        _newButton = CreateButton("_newButton", "Nueva instancia", NewInstanceAsync);
        var definitionButtons = Bar(
            _newButton,
            CreateButton("_saveButton", "Guardar", SaveInstanceAsync),
            CreateButton("_discardButton", "Descartar cambios", DiscardAsync),
            CreateButton("_deleteButton", "Eliminar instancia", DeleteInstanceAsync),
            CreateButton("_addLineButton", "Agregar línea", Do(AddLine)),
            CreateButton("_removeLineButton", "Quitar línea", Do(RemoveLine)),
            CreateButton("_copyButton", "Copiar líneas", Do(CopyLines)),
            CreateButton("_pasteButton", "Pegar líneas", Do(PasteLines)));

        var detail = new Panel { Dock = DockStyle.Fill };
        // El último agregado se acopla primero.
        detail.Controls.AddRange([_parameterGrid, _portsLabel, _definitionHost]);

        var definition = new TabPage("Definición") { Name = "_definitionTab" };
        definition.Controls.AddRange([detail, _instanceGrid, definitionButtons]);

        // Equivalencias
        _equivalenceGrid = CreateGrid(
            "_equivalenceGrid", ("Código", 60), ("#", 30), ("Recepción", 150), ("Interpretación", 150));
        _codeBox = new TextBox { Name = "_codeBox", MaxLength = 5, Width = 70 };
        _receivedBox = new TextBox { Name = "_receivedBox", MaxLength = 50, Width = 250 };
        _meaningBox = new TextBox { Name = "_meaningBox", MaxLength = 50, Width = 250 };
        var equivalences = new TabPage("Equivalencias") { Name = "_equivalenceTab" };
        equivalences.Controls.AddRange(
        [
            _equivalenceGrid,
            Bar(
                Caption("Código"), _codeBox, Caption("Recepción"), _receivedBox, Caption("Interpretación"),
                _meaningBox),
            Bar(
                CreateButton("_newEquivalenceButton", "Nueva", Do(() => ShowEquivalence(null))),
                CreateButton("_saveEquivalenceButton", "Guardar", SaveEquivalenceAsync),
                CreateButton("_deleteEquivalenceButton", "Eliminar", DeleteEquivalenceAsync)),
        ]);

        // Analizadores
        _analyzerGrid = CreateGrid("_analyzerGrid", ("Nombre", 150), ("Sigla", 50));
        _analyzerName = new TextBox { Name = "_analyzerName", MaxLength = 25, Width = 220 };
        _analyzerCode = new TextBox { Name = "_analyzerCode", MaxLength = 5, Width = 70 };
        var analyzers = new TabPage("Analizadores") { Name = "_analyzerTab" };
        analyzers.Controls.AddRange(
        [
            _analyzerGrid,
            Bar(Caption("Nombre"), _analyzerName, Caption("Sigla"), _analyzerCode),
            Bar(
                CreateButton("_newAnalyzerButton", "Nuevo", Do(() => ShowAnalyzer(null))),
                CreateButton("_saveAnalyzerButton", "Guardar", SaveAnalyzerAsync),
                CreateButton("_deleteAnalyzerButton", "Eliminar", DeleteAnalyzerAsync)),
        ]);

        _tabs.TabPages.AddRange([definition, equivalences]);

        if (service.CanManageEquipment)
        {
            _tabs.TabPages.Add(analyzers);
        }

        Controls.AddRange([_tabs, _messageLabel]);

        _instanceGrid.CurrentCellChanged += async (_, _) => await ChangeInstanceAsync();
        _equivalenceGrid.CurrentCellChanged += (_, _) =>
        {
            if (!_filling && _equivalenceGrid.CurrentRow is { } row && row.Index < _equivalences.Count)
            {
                ShowEquivalence(_equivalences[row.Index]);
            }
        };
        _analyzerGrid.CurrentCellChanged += (_, _) =>
        {
            if (!_filling && _analyzerGrid.CurrentRow is { } row && row.Index < _analyzers.Count)
            {
                ShowAnalyzer(_analyzers[row.Index]);
            }
        };

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private bool IsModified
    {
        get
        {
            if (_fields is null || _stored is null)
            {
                return false;
            }

            var current = ReadDefinition();

            return current with { Parametros = [] } != _stored with { Parametros = [] }
                || !current.Parametros.SequenceEqual(_stored.Parametros);
        }
    }

    /// <summary>Pregunta antes de perder datos; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var ports = _service.GetSerialPorts();
        _portsLabel.Text = "Puertos serie de esta estación: "
            + (ports.Count == 0 ? "ninguno" : string.Join(", ", ports));
        _exams = await _service.GetExamsAsync(cancellationToken);
        await LoadAnalyzersAsync(cancellationToken);
        await LoadEquivalencesAsync(cancellationToken);
        await LoadInstancesAsync(null, cancellationToken);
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
        if (e.CloseReason == CloseReason.UserClosing && IsModified
            && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Cerrar y descartarlos?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    private static DataGridView CreateGrid(string name, params (string Title, float Weight)[] columns)
    {
        var grid = new DataGridView
        {
            Name = name,
            Dock = DockStyle.Fill,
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

        foreach (var (title, weight) in columns)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }

        return grid;
    }

    private static DataGridViewTextBoxColumn TextColumn(
        string title, string property, float weight, bool readOnly = false)
    {
        return new DataGridViewTextBoxColumn
        {
            HeaderText = title, DataPropertyName = property, FillWeight = weight, ReadOnly = readOnly,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
    }

    private static DataGridViewCheckBoxColumn CheckColumn(string title, string property)
    {
        return new DataGridViewCheckBoxColumn { HeaderText = title, DataPropertyName = property, FillWeight = 40 };
    }

    private static FlowLayoutPanel Bar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(3) };
        bar.Controls.AddRange(controls);

        return bar;
    }

    private static Label Caption(string text)
    {
        return new Label { Text = text, AutoSize = true, Margin = new Padding(8, 7, 3, 3) };
    }

    private static Func<Task> Do(Action action)
    {
        return () =>
        {
            action();
            return Task.CompletedTask;
        };
    }

    private Button CreateButton(string name, string text, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(122, 27) };
        button.Click += async (_, _) =>
        {
            _messageLabel.Text = string.Empty;
            await action();
        };
        _buttons.Add(button);

        return button;
    }

    private void Inform(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void SetEnabled(bool enabled)
    {
        _tabs.Enabled = enabled;

        foreach (var button in _buttons)
        {
            button.Enabled = enabled;
        }

        _newButton.Enabled = enabled && _service.CanManageEquipment;
    }

    private async Task LoadInstancesAsync(int? select, CancellationToken cancellationToken)
    {
        var instances = await _service.GetInstancesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _instances = [.. instances];
        _instanceGrid.Rows.Clear();

        foreach (var instance in _instances)
        {
            _instanceGrid.Rows.Add(
                InstanciaEquipo.NombreDe(instance.Instancia), instance.Analizador, instance.Numero);
        }

        var index = Math.Max(0, _instances.FindIndex(i => i.Instancia == select));

        if (_instances.Count > 0)
        {
            _instanceGrid.CurrentCell = _instanceGrid.Rows[index].Cells[0];
        }

        _filling = false;

        // Se vacía antes de leer: si falla, no queda otra definición lista para guardar.
        ClearDefinition();

        if (_instances.Count > 0)
        {
            await LoadInstanceAsync(_instances[index].Instancia, cancellationToken);
        }
    }

    private async Task LoadInstanceAsync(int instance, CancellationToken cancellationToken)
    {
        ClearDefinition();
        var value = await _service.GetInstanceAsync(instance, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        ShowDefinition(value, instance);
    }

    private async Task ChangeInstanceAsync()
    {
        if (_filling || !_loaded || IsBusy || _instanceGrid.CurrentRow is not { } row || row.Index >= _instances.Count)
        {
            return;
        }

        var instance = _instances[row.Index].Instancia;

        if (instance == _original)
        {
            return;
        }

        if (IsModified && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?"))
        {
            return;
        }

        _messageLabel.Text = string.Empty;
        await RunAsync(token => LoadInstanceAsync(instance, token));
    }

    private void ClearDefinition()
    {
        _fields = null;
        _stored = null;
        _original = null;
        _parameterGrid.DataSource = null;
        _rows = [];

        foreach (var old in _definitionHost.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }
    }

    private void ShowDefinition(InstanciaEquipo value, int? original)
    {
        ClearDefinition();

        var panel = BuildFields();
        panel.Bind(value);
        _definitionHost.Controls.Add(panel);

        // Incluye los códigos guardados que ya no son comunicables, para no perderlos.
        List<ExamOption> options =
        [
            new(string.Empty, "(sin asignar)"),
            .. _exams.Select(e => new ExamOption(e.Codigo, e.Nombre.Length == 0 ? e.Codigo : e.Nombre)),
        ];
        options.AddRange(value.Parametros.Select(p => p.Examen)
            .Distinct(StringComparer.Ordinal)
            .Where(code => options.All(o => o.Code != code))
            .Select(code => new ExamOption(code, code))
            .ToList());
        _examColumn.DataSource = options;

        _rows = new BindingList<ParameterRow>([.. value.Parametros.Select(p => new ParameterRow(p, CategoryOf))]);
        _parameterGrid.DataSource = _rows;

        _fields = panel;
        _original = original;
        // Se compara contra lo que la pantalla muestra, no contra lo leído.
        _stored = ReadDefinition();
    }

    private FieldPanel<InstanciaEquipo> BuildFields()
    {
        var panel = new FieldPanel<InstanciaEquipo>("_instancePanel") { Dock = DockStyle.Fill };
        panel.AddChoice(
            "_instance", "Instancia", i => i.Instancia, (i, v) => i with { Instancia = v },
            [
                .. Enumerable.Range(InstanciaEquipo.Primera, InstanciaEquipo.Ultima - InstanciaEquipo.Primera + 1)
                    .Select(n => (n, InstanciaEquipo.NombreDe(n))),
            ]);
        panel.AddLookup("_analyzer", "Analizador", i => i.Analizador, (i, v) => i with { Analizador = v })(
            [.. _analyzers.Select(a => (a.Nombre, a.Nombre))]);
        panel.AddNumber("_number", "Número de equipo", i => i.Numero, (i, v) => i with { Numero = v }, 1, 99);
        panel.AddChoice(
            "_type", "Conexión", i => i.Conexion.Tipo, (i, v) => i with { Conexion = i.Conexion with { Tipo = v } },
            (TipoConexion.Serie, "Puerto Serial"), (TipoConexion.ArchivoTexto, "Archivo de Texto"),
            (TipoConexion.PlanillaExcel, "Planilla Excel"), (TipoConexion.Tcp, "Puerto TCP/IP"));
        panel.AddNumber(
            "_port", "Puerto (serie o TCP)", i => i.Conexion.Puerto,
            (i, v) => i with { Conexion = i.Conexion with { Puerto = v } }, 0, 65535);
        panel.AddChoice(
            "_baud", "Velocidad (serie)", i => i.Conexion.Velocidad,
            (i, v) => i with { Conexion = i.Conexion with { Velocidad = v } },
            [
                .. new[] { 300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 57600, 115200 }
                    .Select(v => (v, v.ToString(System.Globalization.CultureInfo.InvariantCulture))),
            ]);
        panel.AddChoice(
            "_parity", "Paridad (serie)", i => i.Conexion.Paridad,
            (i, v) => i with { Conexion = i.Conexion with { Paridad = v } },
            (Paridad.Ninguna, "sin (n)"), (Paridad.Par, "par (e)"), (Paridad.Impar, "impar (o)"));
        panel.AddNumber(
            "_dataBits", "Bits de datos (serie)", i => i.Conexion.BitsDatos,
            (i, v) => i with { Conexion = i.Conexion with { BitsDatos = v } }, 5, 8);
        panel.AddNumber(
            "_stopBits", "Bits de parada (serie)", i => i.Conexion.BitsParada,
            (i, v) => i with { Conexion = i.Conexion with { BitsParada = v } }, 1, 2);
        panel.AddText(
            "_address", "Dirección TCP o ruta del archivo", i => i.Conexion.Direccion,
            (i, v) => i with { Conexion = i.Conexion with { Direccion = v } }, 50);
        panel.AddNumber(
            "_orderDigits", "Dígitos de la orden", i => i.DigitosOrden, (i, v) => i with { DigitosOrden = v }, 1, 20);
        panel.AddChoice(
            "_log", "Registro", i => i.Registro, (i, v) => i with { Registro = v },
            (NivelRegistro.Desactivado, "desactivado"), (NivelRegistro.LocalParcial, "local parcial"),
            (NivelRegistro.LocalCompleto, "local completo"), (NivelRegistro.GlobalParcial, "global parcial"),
            (NivelRegistro.GlobalCompleto, "global completo"),
            (NivelRegistro.LocalYGlobalParcial, "local y global parcial"),
            (NivelRegistro.LocalYGlobalCompleto, "local y global completo"));
        panel.AddChoice(
            "_load", "Carga", i => i.Carga, (i, v) => i with { Carga = v },
            (ModoCarga.SinDefinir, "(sin definir)"), (ModoCarga.Automatica, "automática"),
            (ModoCarga.Manual, "manual"));
        panel.AddText("_idStart", "Inicio de Id", i => i.InicioId, (i, v) => i with { InicioId = v }, 4);
        panel.AddText("_idDigits", "Dígitos de Id", i => i.DigitosId, (i, v) => i with { DigitosId = v }, 4);
        panel.AddText("_control1", "Control nivel 1", i => i.Control1, (i, v) => i with { Control1 = v }, 10);
        panel.AddText("_control2", "Control nivel 2", i => i.Control2, (i, v) => i with { Control2 = v }, 10);
        panel.AddText("_control3", "Control nivel 3", i => i.Control3, (i, v) => i with { Control3 = v }, 10);

        return panel;
    }

    private string CategoryOf(string exam)
    {
        return _exams.FirstOrDefault(e => e.Codigo == exam)?.Categoria ?? string.Empty;
    }

    private InstanciaEquipo ReadDefinition()
    {
        _parameterGrid.EndEdit();

        return _fields!.Read() with { Parametros = [.. _rows.Select(r => r.Value)] };
    }

    private Task NewInstanceAsync()
    {
        if (IsModified && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?"))
        {
            return Task.CompletedTask;
        }

        var free = Enumerable.Range(InstanciaEquipo.Primera, InstanciaEquipo.Ultima - InstanciaEquipo.Primera + 1)
            .FirstOrDefault(n => _instances.All(i => i.Instancia != n));

        if (free == 0)
        {
            ShowError("No quedan instancias libres.");
            return Task.CompletedTask;
        }

        ShowDefinition(new InstanciaEquipo { Instancia = free }, null);
        Inform("Complete la definición y guarde.");

        return Task.CompletedTask;
    }

    private Task SaveInstanceAsync()
    {
        if (_fields is null)
        {
            return Task.CompletedTask;
        }

        var value = ReadDefinition();
        var original = _original;

        return RunAsync(async cancellationToken =>
        {
            await _service.SaveInstanceAsync(value, original, cancellationToken);
            await LoadInstancesAsync(value.Instancia, cancellationToken);
            Inform("Definición guardada.");
        });
    }

    private Task DiscardAsync()
    {
        var instance = _original;

        return RunAsync(cancellationToken => instance is { } number
            ? LoadInstanceAsync(number, cancellationToken)
            : LoadInstancesAsync(null, cancellationToken));
    }

    private Task DeleteInstanceAsync()
    {
        if (_original is not { } instance || _stored is null
            || !Confirm(
                "Eliminar instancia", $"¿Eliminar la definición de {_stored.Analizador} #{_stored.Numero}?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.DeleteInstanceAsync(instance, cancellationToken);
            await LoadInstancesAsync(null, cancellationToken);
            Inform("Instancia eliminada.");
        });
    }

    private int NextLine()
    {
        return _rows.Count == 0 ? 1 : _rows.Max(r => r.Linea) + 1;
    }

    private void AddLine()
    {
        if (_fields is not null)
        {
            _rows.Add(new ParameterRow(new ParametroEquipo { Linea = NextLine() }, CategoryOf));
        }
    }

    private void RemoveLine()
    {
        if (_parameterGrid.CurrentRow is { } row && row.Index < _rows.Count)
        {
            _parameterGrid.EndEdit();
            _rows.RemoveAt(row.Index);
        }
    }

    private void CopyLines()
    {
        _parameterGrid.EndEdit();
        _clipboard = [.. _rows.Select(r => r.Value).Where(p => p.Habilitado)];
        Inform($"Líneas activas copiadas: {_clipboard.Count}.");
    }

    private void PasteLines()
    {
        if (_fields is null)
        {
            return;
        }

        // Las líneas cuyo examen no está en la lista de esta definición se agregan a las opciones.
        var options = (List<ExamOption>)_examColumn.DataSource!;
        var missing = _clipboard.Select(p => p.Examen).Distinct(StringComparer.Ordinal)
            .Where(code => options.All(o => o.Code != code)).ToList();

        if (missing.Count > 0)
        {
            _parameterGrid.DataSource = null;
            _examColumn.DataSource = options.Concat(missing.Select(code => new ExamOption(code, code))).ToList();
            _parameterGrid.DataSource = _rows;
        }

        foreach (var line in _clipboard)
        {
            var number = _rows.Any(r => r.Linea == line.Linea) ? NextLine() : line.Linea;
            _rows.Add(new ParameterRow(line with { Linea = number }, CategoryOf));
        }
    }

    private async Task LoadEquivalencesAsync(CancellationToken cancellationToken)
    {
        var equivalences = await _service.GetEquivalencesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _equivalences = equivalences;
        _equivalenceGrid.Rows.Clear();

        foreach (var e in equivalences)
        {
            _equivalenceGrid.Rows.Add(e.Codigo, e.Linea, e.Recepcion, e.Interpretacion);
        }

        _equivalenceGrid.ClearSelection();
        _filling = false;
        ShowEquivalence(null);
    }

    private void ShowEquivalence(Equivalencia? value)
    {
        _equivalence = value;
        _codeBox.Text = value?.Codigo ?? string.Empty;
        _codeBox.ReadOnly = value is not null;
        _receivedBox.Text = value?.Recepcion ?? string.Empty;
        _meaningBox.Text = value?.Interpretacion ?? string.Empty;
    }

    private Task SaveEquivalenceAsync()
    {
        var value = new Equivalencia(
            _equivalence?.Codigo ?? _codeBox.Text.Trim(), _equivalence?.Linea ?? 0, _receivedBox.Text,
            _meaningBox.Text);

        return RunAsync(async cancellationToken =>
        {
            await _service.SaveEquivalenceAsync(value, cancellationToken);
            await LoadEquivalencesAsync(cancellationToken);
            Inform("Equivalencia guardada.");
        });
    }

    private Task DeleteEquivalenceAsync()
    {
        if (_equivalence is not { } value
            || !Confirm("Eliminar equivalencia", $"¿Eliminar la línea {value.Linea} del código {value.Codigo}?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.DeleteEquivalenceAsync(value.Codigo, value.Linea, cancellationToken);
            await LoadEquivalencesAsync(cancellationToken);
            Inform("Equivalencia eliminada.");
        });
    }

    private async Task LoadAnalyzersAsync(CancellationToken cancellationToken)
    {
        var analyzers = await _service.GetAnalyzersAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _analyzers = analyzers;
        _analyzerGrid.Rows.Clear();

        foreach (var analyzer in analyzers)
        {
            _analyzerGrid.Rows.Add(analyzer.Nombre, analyzer.Sigla);
        }

        _analyzerGrid.ClearSelection();
        _filling = false;
        ShowAnalyzer(null);
    }

    private void ShowAnalyzer(Analizador? value)
    {
        _analyzer = value?.Nombre;
        _analyzerName.Text = value?.Nombre ?? string.Empty;
        _analyzerCode.Text = value?.Sigla ?? string.Empty;
    }

    private Task SaveAnalyzerAsync()
    {
        var value = new Analizador(_analyzerName.Text, _analyzerCode.Text);
        var original = _analyzer;
        // La lista de analizadores de la definición se vuelve a armar.
        return ChangeAnalyzersAsync(
            token => _service.SaveAnalyzerAsync(value, original, token), "Analizador guardado.");
    }

    private Task DeleteAnalyzerAsync()
    {
        if (_analyzer is not { } name || !Confirm("Eliminar analizador", $"¿Eliminar {name}?"))
        {
            return Task.CompletedTask;
        }

        return ChangeAnalyzersAsync(token => _service.DeleteAnalyzerAsync(name, token), "Analizador eliminado.");
    }

    private Task ChangeAnalyzersAsync(Func<CancellationToken, Task> change, string done)
    {
        if (IsModified && !Confirm(
                "Cambios sin guardar", "La definición en pantalla tiene cambios sin guardar. ¿Descartarlos?"))
        {
            return Task.CompletedTask;
        }

        var instance = _original;

        return RunAsync(async cancellationToken =>
        {
            await change(cancellationToken);
            await LoadAnalyzersAsync(cancellationToken);
            await LoadInstancesAsync(instance, cancellationToken);
            Inform(done);
        });
    }

    private sealed record ExamOption(string Code, string Title);

    /// <summary>Línea editable en la grilla; lo que no se muestra se conserva.</summary>
    private sealed class ParameterRow(ParametroEquipo value, Func<string, string> categoryOf)
    {
        public ParametroEquipo Value { get; private set; } = value;

        public int Linea { get => Value.Linea; set => Value = Value with { Linea = value }; }

        public string? Parametro { get => Value.Parametro; set => Value = Value with { Parametro = value ?? "" }; }

        // Al elegir otro examen cambia el identificador de tubo, como en el legacy.
        public string? Examen
        {
            get => Value.Examen;
            set
            {
                if ((value ?? "") != Value.Examen)
                {
                    Value = Value with { Examen = value ?? "", Categoria = categoryOf(value ?? "") };
                }
            }
        }

        public int Posicion { get => Value.Posicion; set => Value = Value with { Posicion = value }; }

        public int Caracteres { get => Value.Caracteres; set => Value = Value with { Caracteres = value }; }

        public string? IdTecnica { get => Value.IdTecnica; set => Value = Value with { IdTecnica = value ?? "" }; }

        public string? Salida { get => Value.Salida; set => Value = Value with { Salida = value ?? "" }; }

        public string? Llegada { get => Value.Llegada; set => Value = Value with { Llegada = value ?? "" }; }

        public string? Formato { get => Value.Formato; set => Value = Value with { Formato = value ?? "" }; }

        public string? Muestra { get => Value.Muestra; set => Value = Value with { Muestra = value ?? "" }; }

        public string Categoria => Value.Categoria;

        public bool Validable { get => Value.Validable; set => Value = Value with { Validable = value }; }

        public bool Habilitado { get => Value.Habilitado; set => Value = Value with { Habilitado = value }; }
    }
}
