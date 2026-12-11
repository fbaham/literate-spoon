using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Parametrizacion;

/// <summary>
/// Configuración local (reemplaza <c>Menu52_ParametrizacionLocal</c>): se elige la estación y cada pestaña se guarda
/// por separado. Las impresoras son las instaladas en este equipo, así que se asignan a la estación de la sesión.
/// </summary>
public class ParametrizacionLocalForm : FormBase
{
    private readonly IParametrizacionLocalService _service;
    private readonly ComboBox _stationCombo;
    private readonly TabControl _tabs;
    private readonly Label _messageLabel;
    private readonly Label _infoLabel;
    private readonly Label _serialPortsLabel;
    private readonly Label _printersLabel;
    private readonly FieldPanel<RegistroEstacion> _registration = new("_registrationPanel");
    private readonly FieldPanel<PuertoEtiquetas> _labelPort = new("_labelPanel");
    private readonly FieldPanel<PuertoRecibos> _receiptPort = new("_receiptPanel");
    private readonly FieldPanel<ComportamientoEstacion> _behavior = new("_behaviorPanel");
    private readonly FieldPanel<Startup> _startup = new("_startupPanel");
    private readonly Action<IReadOnlyList<(string Code, string Title)>> _setOrigins;
    private readonly TextBox _newCodeText = new() { Name = "_newCodeText", MaxLength = 5, Width = 60 };
    private readonly TextBox _newNameText = new() { Name = "_newNameText", MaxLength = 50, Width = 180 };
    private readonly TextBox _testNumberText = new()
    {
        Name = "_testNumberText", MaxLength = 15, Width = 130, Text = "20001001",
    };

    private readonly CheckBox _barcodeOnlyCheck = new()
    {
        Name = "_barcodeOnlyCheck", Text = "Sólo código de barras", AutoSize = true,
    };

    private readonly TextBox _outputFileText = new() { Name = "_outputFileText", Width = 300 };
    private readonly DataGridView _printersGrid;
    private OpcionesLocales? _options;
    private string _station = string.Empty;
    private string _sessionStation = string.Empty;
    private bool _loaded;
    private bool _filling;

    public ParametrizacionLocalForm(IParametrizacionLocalService service, ILogger<ParametrizacionLocalForm> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "ParametrizacionLocalForm";
        Text = "AliquaLab - Configuración local";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 600);
        MinimumSize = new Size(776, 560);
        StartPosition = FormStartPosition.CenterParent;

        _stationCombo = new ComboBox
        {
            Name = "_stationCombo", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(80, 10, 300, 23),
        };
        _infoLabel = new Label { Name = "_infoLabel", Bounds = new Rectangle(392, 6, 356, 34), AutoEllipsis = true };
        _serialPortsLabel = new Label { Name = "_serialPortsLabel", AutoSize = true, Margin = new Padding(3, 8, 3, 3) };
        _printersLabel = new Label { Name = "_printersLabel", Dock = DockStyle.Top, Height = 22 };

        _setOrigins = BuildRegistration();
        BuildLabelPort();
        BuildReceiptPort();
        BuildBehavior();
        BuildStartup();
        _printersGrid = CreateGrid();

        _tabs = new TabControl
        {
            Name = "_tabs",
            Bounds = new Rectangle(12, 44, 736, 492),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        _tabs.TabPages.AddRange(
        [
            CreatePage(
                "Estación", _registration,
                CreateAction("_saveRegistrationButton", "Guardar", 90, SaveRegistrationAsync),
                CreateCaption("Nueva: número"), _newCodeText, CreateCaption("equipo"), _newNameText,
                CreateAction("_createStationButton", "Crear", 70, CreateStationAsync)),
            CreatePage(
                "Etiquetas", _labelPort,
                CreateAction("_saveLabelButton", "Guardar", 90, SaveLabelPortAsync),
                CreateCaption("Prueba"), _testNumberText, _barcodeOnlyCheck,
                CreateAction("_testLabelButton", "Imprimir etiqueta", 120, PrintTestLabelAsync)),
            CreatePage(
                "Recibos", _receiptPort,
                CreateAction("_saveReceiptButton", "Guardar", 90, SaveReceiptPortAsync)),
            CreatePage(
                "Comportamiento", _behavior,
                CreateAction("_saveBehaviorButton", "Guardar", 90, SaveBehaviorAsync)),
            CreatePage(
                "Ingreso predeterminado", _startup,
                CreateAction("_saveStartupButton", "Guardar", 90, SaveStartupAsync)),
            CreatePage(
                "Impresoras", _printersGrid,
                CreateAction("_savePrintersButton", "Guardar", 90, SavePrintersAsync),
                CreateAction("_testPageButton", "Página de prueba", 120, PrintTestPageAsync),
                CreateCaption("a archivo (opcional)"), _outputFileText),
        ]);
        _tabs.TabPages[^1].Controls.Add(_printersLabel);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 544, 736, 48),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        Controls.Add(new Label { Text = "Estación", AutoSize = true, Location = new Point(12, 14) });
        Controls.AddRange([_stationCombo, _infoLabel, _tabs, _messageLabel]);

        _stationCombo.SelectedIndexChanged += async (_, _) => await SelectStationAsync();

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        _options = await _service.GetOptionsAsync(cancellationToken);
        _sessionStation = _options.EstacionActual;
        _setOrigins([(string.Empty, "(ninguna)"), .. _options.Procedencias.Select(p => (p.Code, p.Name))]);
        _serialPortsLabel.Text = "Puertos serie de este equipo: "
            + (_options.PuertosSerie.Count == 0 ? "(no hay)" : string.Join(", ", _options.PuertosSerie))
            + Environment.NewLine + "Formatos de etiquetas definidos: "
            + (_options.Formatos.Count == 0 ? "(no hay)" : string.Join(", ", _options.Formatos));

        var current = _options.Estaciones.Any(s => s.Code == _sessionStation)
            ? _sessionStation
            : _options.Estaciones.Count > 0 ? _options.Estaciones[0].Code : string.Empty;
        FillStations(current);

        if (current.Length > 0)
        {
            await LoadStationAsync(current, cancellationToken);
        }

        await LoadPrintersAsync(cancellationToken);
        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        // Sin la carga completa no se guarda: los campos vacíos pisarían los valores de la base.
        SetEnabled(_loaded && !busy);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static Label CreateCaption(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(6, 6, 3, 0) };

    private static Button CreateAction(string name, string text, int width, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(width, 27), Margin = new Padding(0, 0, 6, 0) };
        button.Click += async (_, _) => await action();

        return button;
    }

    private static TabPage CreatePage(string title, Control content, params Control[] actions)
    {
        var page = new TabPage(title) { Padding = new Padding(8), UseVisualStyleBackColor = true };
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);

        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 5, 0, 0),
        };
        bar.Controls.AddRange(actions);
        page.Controls.Add(bar);

        return page;
    }

    private static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Name = "_printersGrid",
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };

        foreach (var (title, weight, readOnly, length) in new[]
        {
            ("Impresora", 50, true, 0), ("Predeterminada", 18, true, 0), ("Función", 16, false, 10),
            ("Puerto", 16, false, 50),
        })
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title,
                FillWeight = weight,
                ReadOnly = readOnly,
                MaxInputLength = length > 0 ? length : 32767,
                SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }

        return grid;
    }

    /// <summary>Casilla sobre un bit de un número, sin tocar el resto.</summary>
    private void AddBit(
        string name, string label, Func<ComportamientoEstacion, int> get,
        Func<ComportamientoEstacion, int, ComportamientoEstacion> set, int unit, int bit)
    {
        bool Has(ComportamientoEstacion value) => (get(value) / unit % 10 & bit) != 0;

        _behavior.AddCheck(name, label, Has, (value, active) =>
            Has(value) == active ? value : set(value, get(value) + (active ? bit : -bit) * unit));
    }

    private void AddMark(int position, string label) => _behavior.AddCheck(
        "_mark" + position, label, v => v.Marca(position), (v, active) => v.ConMarca(position, active));

    private Action<IReadOnlyList<(string Code, string Title)>> BuildRegistration()
    {
        _registration.AddText("_description", "Descripción", v => v.Descripcion, (v, x) => v with { Descripcion = x }, 50);
        var setOrigins = _registration.AddLookup(
            "_dedicated", "Dedicada a la procedencia", v => v.Dedicado, (v, x) => v with { Dedicado = x });
        _registration.AddCheck(
            "_partial", "Dedicación parcial", v => v.Parcial == 1, (v, x) => v with { Parcial = x ? 1 : 0 });
        _registration.AddText("_own", "Cliente propio", v => v.Propio, (v, x) => v with { Propio = x }, 10);

        return setOrigins;
    }

    private void BuildLabelPort()
    {
        _labelPort.AddText("_labelPort", "Puerto", v => v.Puerto, (v, x) => v with { Puerto = x }, 50);
        _labelPort.AddHeader(@"COM1, LPT1, USB1, \\equipo\impresora, o R1 (en red)");
        _labelPort.AddText("_virtualPort", "Puerto virtual en red", v => v.Virtual, (v, x) => v with { Virtual = x }, 50);
        _labelPort.AddNumber("_labelFormat", "Formato", v => v.Formato, (v, x) => v with { Formato = x }, 0, short.MaxValue);
        _labelPort.AddNumber("_topMargin", "Margen superior", v => v.Ancho, (v, x) => v with { Ancho = x }, 0, 9999);
        _labelPort.AddNumber("_leftMargin", "Margen izquierdo", v => v.Margen, (v, x) => v with { Margen = x }, 0, 9999);
        _labelPort.Controls.Add(_serialPortsLabel);
        _labelPort.SetColumnSpan(_serialPortsLabel, 2);
    }

    private void BuildReceiptPort()
    {
        _receiptPort.AddText("_receiptPort", "Impresora de recibos", v => v.Puerto, (v, x) => v with { Puerto = x }, 50);
        _receiptPort.AddHeader(@"COM2, LPT2, USB2 o \\equipo\impresora");
    }

    private void BuildBehavior()
    {
        _behavior.AddHeader("Ingresos");
        _behavior.AddChoice(
            "_dates", "Ingresos de", v => v.Ingreso, (v, x) => v with { Ingreso = x },
            (0, "Cualquier fecha"), (1, "Sólo hoy"), (2, "Fechas posteriores"));
        _behavior.AddCheck(
            "_nextOrder", "Siguiente número de orden al ingresar",
            v => v.SinSiguienteOrden == 0, (v, x) => (v.SinSiguienteOrden == 0) == x ? v : v with { SinSiguienteOrden = x ? 0 : 1 });
        _behavior.AddCheck(
            "_autoSearch", "Búsqueda automática del siguiente paciente",
            v => v.SeleccionMultiple == 1, (v, x) => (v.SeleccionMultiple == 1) == x ? v : v with { SeleccionMultiple = x ? 1 : 0 });
        AddBit("_nextAdmission", "Siguiente paciente al grabar ingresos", v => v.SiguientePaciente, (v, x) => v with { SiguientePaciente = x }, 1, 1);
        AddBit("_nextAppointment", "Siguiente paciente al grabar citaciones", v => v.SiguientePaciente, (v, x) => v with { SiguientePaciente = x }, 1, 2);
        AddBit("_nextConfirmation", "Siguiente paciente al grabar confirmaciones", v => v.SiguientePaciente, (v, x) => v with { SiguientePaciente = x }, 1, 4);
        _behavior.AddCheck(
            "_receiveOnSave", "Recepcionar exámenes al grabar el ingreso",
            v => v.Recepcion == 1, (v, x) => (v.Recepcion == 1) == x ? v : v with { Recepcion = x ? 1 : 0 });
        _behavior.AddChoice(
            "_history", "Histórico", v => v.Historico, (v, x) => v with { Historico = x },
            (0, "En filas"), (1, "En columnas"), (2, "En filas, con resultados"), (3, "En columnas, con resultados"));
        _behavior.AddChoice(
            "_appointments", "Citaciones en", v => v.CitacionesWeb, (v, x) => v with { CitacionesWeb = x },
            (0, "Base de red o local"), (1, "Base web"));

        _behavior.AddHeader("Impresión al grabar");
        _behavior.AddChoice(
            "_printLabels", "Etiquetas", v => v.ImpresoraEtiquetas, (v, x) => v with { ImpresoraEtiquetas = x },
            (0, "No imprimir"), (10, "Imprimir"), (11, "Imprimir con resumen"), (12, "Con resumen adicional"));
        AddBit("_receiptPrint", "Recibo del paciente: imprimir", v => v.Recibo, (v, x) => v with { Recibo = x }, 1, 4);
        AddBit("_receiptPreview", "Recibo del paciente: vista previa", v => v.Recibo, (v, x) => v with { Recibo = x }, 1, 2);
        AddBit("_receiptPdf", "Recibo del paciente: PDF", v => v.Recibo, (v, x) => v with { Recibo = x }, 1, 1);
        AddBit("_appointmentPrint", "Recibo de citación: imprimir", v => v.Recibo, (v, x) => v with { Recibo = x }, 10, 4);
        AddBit("_appointmentPreview", "Recibo de citación: vista previa", v => v.Recibo, (v, x) => v with { Recibo = x }, 10, 2);
        AddBit("_appointmentPdf", "Recibo de citación: PDF", v => v.Recibo, (v, x) => v with { Recibo = x }, 10, 1);

        _behavior.AddHeader("Enviar informes a web");
        AddMark(1, "Enviar informes a web");
        AddMark(2, "Destino 1 por FTP");
        AddMark(3, "Destino 1 por servicio web");
        AddMark(4, "Destino 2 por FTP");
        AddMark(5, "Destino 2 por servicio web");
        AddMark(10, "Automático");
        AddMark(31, "Dual");
        _behavior.AddHeader("Incorporar desde web");
        AddMark(11, "Incorporar desde web");
        AddMark(12, "Base de datos 1");
        AddMark(14, "Base de datos 2");
        AddMark(20, "Automático");
        _behavior.AddHeader("Laboratorio y sucursales");
        AddMark(21, "Enlazar laboratorio y sucursales");
        AddMark(22, "Destino 1 por FTP");
        AddMark(23, "Destino 1 por servicio web");
        AddMark(24, "Destino 2 por FTP");
        AddMark(25, "Destino 2 por servicio web");
        AddMark(29, "FTP automático");
        AddMark(30, "Servicio web automático");
        AddMark(26, "Enviar pacientes al grabar");
        AddMark(27, "Enviar resultados al grabar");

        _behavior.AddHeader("Medio externo");
        _behavior.AddText("_externalPath", "Carpeta", v => v.Externo, (v, x) => v with { Externo = x }, 50);
    }

    private void BuildStartup()
    {
        _startup.AddChoice(
            "_startupModule", "Abrir al ingresar", v => v.Module, (_, x) => new Startup(x),
            (0, "Menú principal"), (11, "Citaciones"), (12, "Cotizaciones"), (21, "Toma de muestras"),
            (22, "Recepción de muestras"), (23, "Atención (rutina)"), (41, "Estadística general"),
            (42, "Estadística específica"), (43, "Estadística valorizada"), (44, "Control de calidad"));
    }

    private void FillStations(string selected)
    {
        _filling = true;
        _stationCombo.Items.Clear();
        _stationCombo.Items.AddRange([.. _options!.Estaciones.Select(s => (object)$"{s.Code} - {s.Name}")]);
        _stationCombo.SelectedIndex = _options.Estaciones.ToList().FindIndex(s => s.Code == selected);
        _filling = false;
    }

    private async Task SelectStationAsync()
    {
        if (_filling || _stationCombo.SelectedIndex < 0)
        {
            return;
        }

        var code = _options!.Estaciones[_stationCombo.SelectedIndex].Code;
        ShowMessage(string.Empty);
        await RunAsync(cancellationToken => LoadStationAsync(code, cancellationToken));
    }

    private async Task LoadStationAsync(string code, CancellationToken cancellationToken)
    {
        // Si la lectura falla no queda una estación a medias a la que guardarle los datos de otra.
        _station = string.Empty;
        var station = await _service.GetStationAsync(code, cancellationToken);

        _registration.Bind(station.Registro);
        _labelPort.Bind(station.Etiquetas);
        _receiptPort.Bind(station.Recibos);
        _behavior.Bind(station.Comportamiento);
        _startup.Bind(new Startup(station.Predeterminado));
        _infoLabel.Text = $"Equipo: {station.Nombre}{(station.EsServidor ? " (servidor)" : string.Empty)}"
            + Environment.NewLine + $"Versión: {station.Version}  Serie: {station.Serie}";
        _station = station.Codigo;
    }

    private async Task LoadPrintersAsync(CancellationToken cancellationToken)
    {
        _printersGrid.Rows.Clear();

        foreach (var printer in await _service.GetPrintersAsync(_sessionStation, cancellationToken))
        {
            _printersGrid.Rows.Add(
                printer.Nombre, printer.Predeterminada ? "Sí" : string.Empty, printer.Funcion, printer.Puerto);
        }

        _printersLabel.Text = $"Impresoras de este equipo, asignadas a la estación {_sessionStation}.";
    }

    private async Task SaveAsync(Func<string, CancellationToken, Task> save, string done)
    {
        ShowMessage(string.Empty);

        if (_station.Length == 0)
        {
            ShowError("Seleccione una estación.");
            return;
        }

        var station = _station;
        await RunAsync(async cancellationToken =>
        {
            await save(station, cancellationToken);
            await LoadStationAsync(station, cancellationToken);
            ShowMessage(done);
        });
    }

    private Task SaveRegistrationAsync() => SaveAsync(
        async (station, cancellationToken) =>
        {
            await _service.SaveRegistrationAsync(station, _registration.Read(), cancellationToken);
            _options = await _service.GetOptionsAsync(cancellationToken);
            FillStations(station);
        },
        "Registro de la estación guardado.");

    private Task SaveLabelPortAsync() => SaveAsync(
        (station, cancellationToken) => _service.SaveLabelPortAsync(station, _labelPort.Read(), cancellationToken),
        "Impresora de etiquetas guardada.");

    private Task SaveReceiptPortAsync() => SaveAsync(
        (station, cancellationToken) => _service.SaveReceiptPortAsync(station, _receiptPort.Read(), cancellationToken),
        "Impresora de recibos guardada.");

    private Task SaveBehaviorAsync() => SaveAsync(
        (station, cancellationToken) => _service.SaveBehaviorAsync(station, _behavior.Read(), cancellationToken),
        "Comportamiento guardado.");

    private Task SaveStartupAsync() => SaveAsync(
        (station, cancellationToken) =>
            _service.SaveStartupModuleAsync(station, _startup.Read().Module, cancellationToken),
        "Ingreso predeterminado guardado.");

    private async Task CreateStationAsync()
    {
        ShowMessage(string.Empty);
        var station = new NuevaEstacion(_newCodeText.Text.Trim(), _newNameText.Text.Trim(), string.Empty);

        await RunAsync(async cancellationToken =>
        {
            await _service.CreateStationAsync(station, cancellationToken);
            _options = await _service.GetOptionsAsync(cancellationToken);
            FillStations(station.Codigo);
            await LoadStationAsync(station.Codigo, cancellationToken);
            _newCodeText.Clear();
            _newNameText.Clear();
            ShowMessage("Estación creada.");
        });
    }

    private async Task PrintTestLabelAsync()
    {
        ShowMessage(string.Empty);

        if (_station.Length == 0)
        {
            ShowError("Seleccione una estación.");
            return;
        }

        await RunAsync(async cancellationToken =>
        {
            await _service.PrintTestLabelAsync(
                _station, _testNumberText.Text, _barcodeOnlyCheck.Checked, cancellationToken);
            ShowMessage("Etiqueta de prueba enviada con la configuración guardada.");
        });
    }

    private async Task SavePrintersAsync()
    {
        ShowMessage(string.Empty);
        _printersGrid.EndEdit();
        var printers = _printersGrid.Rows.Cast<DataGridViewRow>()
            .Select(row => new AsignacionImpresora(
                Convert.ToString(row.Cells[0].Value) ?? string.Empty,
                Convert.ToString(row.Cells[2].Value) ?? string.Empty,
                Convert.ToString(row.Cells[3].Value) ?? string.Empty))
            .ToList();

        await RunAsync(async cancellationToken =>
        {
            await _service.SavePrintersAsync(_sessionStation, printers, cancellationToken);
            await LoadPrintersAsync(cancellationToken);
            ShowMessage("Impresoras guardadas.");
        });
    }

    private async Task PrintTestPageAsync()
    {
        ShowMessage(string.Empty);
        var printer = Convert.ToString(_printersGrid.CurrentRow?.Cells[0].Value) ?? string.Empty;
        var outputFile = _outputFileText.Text;

        await RunAsync(async cancellationToken =>
        {
            await _service.PrintTestPageAsync(printer, outputFile, cancellationToken);
            ShowMessage("Página de prueba enviada.");
        });
    }

    private void SetEnabled(bool enabled)
    {
        _tabs.Enabled = _stationCombo.Enabled = enabled;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private sealed record Startup(int Module);
}
