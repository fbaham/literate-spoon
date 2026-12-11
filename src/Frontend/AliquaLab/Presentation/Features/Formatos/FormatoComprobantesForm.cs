using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>Formatos de comprobantes (reemplaza <c>Menu58_FormatoComprobantes</c>).</summary>
public class FormatoComprobantesForm : FormatoElementosFormBase<ElementoComprobante>
{
    private readonly IFormatoComprobanteService _service;
    private readonly IFileDialogService _files;
    private readonly Panel _settingsHost;
    private readonly PictureBox _picture;
    private FieldPanel<ConfiguracionComprobante>? _settings;
    private ConfiguracionComprobante? _storedSettings;
    private OrigenesHoja _sources = new([], []);
    private byte[]? _newLogo;

    public FormatoComprobantesForm(
        IFormatoComprobanteService service, IFileDialogService files, ILogger<FormatoComprobantesForm> logger)
        : base(
            "FormatoComprobantesForm", "Formato de comprobantes",
            [("N°", 30), ("Nombre", 80), ("Visible", 50), ("Col.", 35), ("Fila", 35), ("Texto", 130)], logger)
    {
        _service = service;
        _files = files;
        _settingsHost = new Panel { Name = "_settingsHost", Bounds = new Rectangle(0, 0, 480, 66) };
        var logoButton = CreateButton("_logoButton", "Elegir logo...", ChooseLogoAsync);
        logoButton.Location = new Point(3, 72);
        _picture = new PictureBox
        {
            Name = "_picture", Bounds = new Rectangle(142, 72, 200, 68), SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle,
        };
        Footer.Controls.AddRange([_settingsHost, logoButton, _picture]);
    }

    protected override bool HasOtherChanges =>
        _newLogo is not null || (_settings is not null && !Equals(_settings.Read(), _storedSettings));

    private protected override async Task<IReadOnlyList<int>> LoadOptionsAsync(CancellationToken cancellationToken)
    {
        _sources = await _service.GetSourcesAsync(cancellationToken);

        return [0, 1];
    }

    private protected override async Task<IReadOnlyList<ElementoComprobante>> GetElementsAsync(
        int format, CancellationToken cancellationToken)
    {
        var value = await _service.GetAsync(format, cancellationToken);
        var logo = value.Elementos.FirstOrDefault(e => e.EsImagen)?.ImagenId is { } id
            ? await _service.GetImageAsync(id, cancellationToken)
            : null;
        cancellationToken.ThrowIfCancellationRequested();

        ShowSettings(value.Configuracion);
        SetPicture(logo);

        return value.Elementos;
    }

    private protected override async Task SaveElementsAsync(
        int format, IReadOnlyList<ElementoComprobante> elements, CancellationToken cancellationToken)
    {
        if (_settings is null)
        {
            return;
        }

        await _service.SaveAsync(
            format, new FormatoComprobante(elements, _settings.Read()), _newLogo, cancellationToken);
    }

    private protected override void ClearOtherChanges()
    {
        _newLogo = null;
        _settings = null;
        _storedSettings = null;

        foreach (var old in _settingsHost.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }

        SetPicture(null);
    }

    private protected override object[] Describe(ElementoComprobante element)
    {
        var visible = (element.EsDato, element.Habilitado) switch
        {
            (_, 0) => "No",
            (true, 1) => "Rótulo",
            (true, 2) => "Valor",
            (true, _) => "Ambos",
            _ => "Sí",
        };

        return [element.Elemento, element.Nombre, visible, element.PosicionX, element.PosicionY, element.Contenido];
    }

    private protected override (Control Panel, Func<ElementoComprobante> Read) BuildEditor(ElementoComprobante element)
    {
        var panel = new FieldPanel<ElementoComprobante>("_elementPanel");
        panel.AddHeader($"Elemento {element.Elemento} - {element.Nombre}");
        panel.AddCheck(
            "_visible", element.EsDato ? "Mostrar rótulo" : "Visible", e => (e.Habilitado & 1) != 0,
            (e, v) => e with { Habilitado = v ? e.Habilitado | 1 : e.Habilitado & ~1 });

        if (element.EsDato)
        {
            panel.AddCheck(
                "_value", "Mostrar valor", e => (e.Habilitado & 2) != 0,
                (e, v) => e with { Habilitado = v ? e.Habilitado | 2 : e.Habilitado & ~2 });
        }

        panel.AddNumber(
            "_column", $"Columna (1 a {ElementoComprobante.Columnas})", e => e.PosicionX,
            (e, v) => e with { PosicionX = v }, 1, ElementoComprobante.Columnas);
        panel.AddNumber(
            "_row", $"Fila (1 a {ElementoComprobante.Filas})", e => e.PosicionY,
            (e, v) => e with { PosicionY = v }, 1, ElementoComprobante.Filas);
        panel.AddNumber("_adjustX", "Ajuste horizontal", e => e.AjusteX, (e, v) => e with { AjusteX = v }, 0, 9);
        panel.AddNumber("_adjustY", "Ajuste vertical", e => e.AjusteY, (e, v) => e with { AjusteY = v }, 0, 9);

        switch (element.Tipo)
        {
            case "I":
                AddContent(panel, "Nombre", 50);
                panel.AddNumber("_scale", "Tamaño (%)", e => e.Escala, (e, v) => e with { Escala = v }, 0, 255);
                break;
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
                    "_separation", "Separación", e => e.Separacion, (e, v) => e with { Separacion = v }, 0, 99);
                panel.AddChoice(
                    "_valuePlace", "Ubicación del valor", e => e.UbicacionValor,
                    (e, v) => e with { UbicacionValor = v }, ("H", "Al lado"), ("V", "Abajo"));

                if (element.Tipo == "D")
                {
                    panel.AddNumber(
                        "_maxLines", "Líneas máximas por columna", e => e.Lineas, (e, v) => e with { Lineas = v },
                        0, 99);
                }

                break;
            case "L":
                panel.AddNumber("_width", "Ancho", e => e.Ancho, (e, v) => e with { Ancho = v }, 0, 999);
                panel.AddChoice(
                    "_thickness", "Grosor", e => e.Grosor, (e, v) => e with { Grosor = v },
                    ("0.5", "0.5"), ("1.0", "1.0"), ("1.5", "1.5"), ("2.0", "2.0"));
                panel.AddCheck("_dotted", "Punteada", e => e.Punteada, (e, v) => e with { Punteada = v });
                break;
        }

        return Bound(panel, element);
    }

    // Si no se tocó, se conserva el texto guardado con sus espacios.
    private static void AddContent(FieldPanel<ElementoComprobante> panel, string label, int maxLength)
    {
        panel.AddText(
            "_content", label, e => e.Contenido,
            (e, v) => v == e.Contenido.Trim() ? e : e with { Contenido = v }, maxLength);
    }

    // El legacy guardó nombres con otras mayúsculas ("verdana"): se muestran sin reescribirlos.
    private static void AddName(
        FieldPanel<ElementoComprobante> panel, string name, string label, Func<ElementoComprobante, string> get,
        Func<ElementoComprobante, string, ElementoComprobante> set, params (string Value, string Title)[] options)
    {
        panel.AddChoice(
            name, label,
            e => options.FirstOrDefault(o => string.Equals(o.Value, get(e), StringComparison.OrdinalIgnoreCase)).Value
                ?? get(e),
            (e, v) => string.Equals(v, get(e), StringComparison.OrdinalIgnoreCase) ? e : set(e, v),
            options);
    }

    private static void AddFont(
        FieldPanel<ElementoComprobante> panel, string suffix, Func<ElementoComprobante, EstiloTexto> get,
        Func<ElementoComprobante, EstiloTexto, ElementoComprobante> set)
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

    private void ShowSettings(ConfiguracionComprobante settings)
    {
        var panel = new FieldPanel<ConfiguracionComprobante>("_settingsPanel") { Dock = DockStyle.Fill };
        panel.AddNumber(
            "_lines", "Líneas por página", s => s.LineasPorPagina, (s, v) => s with { LineasPorPagina = v }, 1, 999);
        panel.AddNumber(
            "_secondCopy", "Posición de la 2ª copia", s => s.PosicionSegundaCopia,
            (s, v) => s with { PosicionSegundaCopia = v }, 0, 999);
        panel.Bind(settings);
        _settingsHost.Controls.Add(panel);
        _settings = panel;
        _storedSettings = settings;
    }

    private void SetPicture(byte[]? content)
    {
        _picture.Image?.Dispose();
        _picture.Image = null;

        if (content is null)
        {
            return;
        }

        try
        {
            using var stream = new MemoryStream(content);
            using var image = Image.FromStream(stream);
            _picture.Image = new Bitmap(image);
        }
        catch (ArgumentException)
        {
            ShowError("La imagen guardada no se puede mostrar.");
        }
    }

    private Task ChooseLogoAsync()
    {
        if (_files.OpenFile(this, FileTypeFilter.Images) is not { } path)
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            byte[] content;

            try
            {
                content = await File.ReadAllBytesAsync(path, cancellationToken);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowError("No se pudo leer el archivo de imagen.");
                return;
            }

            _newLogo = content;
            SetPicture(content);
            Inform("Logo elegido; se grabará al guardar. Es el mismo para los dos comprobantes.");
        });
    }
}
