using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>Formatos de etiquetas (reemplaza <c>Menu57_FormatoEtiquetas</c>).</summary>
public class FormatoEtiquetasForm : FormatoElementosFormBase<ElementoEtiqueta>
{
    private readonly IFormatoEtiquetaService _service;
    private IReadOnlyList<OrigenCampo> _sources = [];
    private int? _copied;

    public FormatoEtiquetasForm(IFormatoEtiquetaService service, ILogger<FormatoEtiquetasForm> logger)
        : base(
            "FormatoEtiquetasForm", "Formato de etiquetas",
            [("Nombre", 70), ("Visible", 45), ("X", 35), ("Y", 35), ("Contenido", 140)], logger)
    {
        _service = service;
        AddFormatAction("_createButton", "Crear formato", CreateAsync);
        AddFormatAction("_deleteButton", "Eliminar", DeleteAsync);
        AddFormatAction("_copyButton", "Copiar", CopyAsync);
        AddFormatAction("_pasteButton", "Pegar", PasteAsync);
        AddFormatAction("_usageButton", "¿Quién lo usa?", ShowUsageAsync);

        Footer.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(470, 0),
            Text = "Posiciones en puntos de la impresora. Cada estación elige su formato en la parametrización local, "
                + "donde también se imprime una etiqueta de prueba.",
        });
    }

    private protected override async Task<IReadOnlyList<int>> LoadOptionsAsync(CancellationToken cancellationToken)
    {
        var options = await _service.GetOptionsAsync(cancellationToken);
        _sources = options.Datos;

        return options.Formatos;
    }

    private protected override Task<IReadOnlyList<ElementoEtiqueta>> GetElementsAsync(
        int format, CancellationToken cancellationToken)
    {
        return _service.GetAsync(format, cancellationToken);
    }

    private protected override Task SaveElementsAsync(
        int format, IReadOnlyList<ElementoEtiqueta> elements, CancellationToken cancellationToken)
    {
        return _service.SaveAsync(format, elements, cancellationToken);
    }

    private protected override object[] Describe(ElementoEtiqueta element)
    {
        var content = element.EsCodigo
            ? "Código de barras"
            : _sources.FirstOrDefault(s => s.Numero == element.Dato)?.Nombre ?? string.Empty;

        return [element.Nombre, element.Visible ? "Sí" : "No", element.PosicionX, element.PosicionY, content];
    }

    private protected override (Control Panel, Func<ElementoEtiqueta> Read) BuildEditor(ElementoEtiqueta element)
    {
        var panel = new FieldPanel<ElementoEtiqueta>("_elementPanel");
        panel.AddHeader($"Elemento {element.Elemento} - {element.Nombre}");
        panel.AddCheck("_visible", "Visible", e => e.Visible, (e, v) => e with { Visible = v });
        panel.AddNumber(
            "_x", "Posición horizontal", e => e.PosicionX, (e, v) => e with { PosicionX = v }, 0,
            ElementoEtiqueta.ColumnaMaxima);
        panel.AddNumber(
            "_y", "Posición vertical", e => e.PosicionY, (e, v) => e with { PosicionY = v }, 0,
            ElementoEtiqueta.FilaMaxima);

        if (element.EsCodigo)
        {
            panel.AddNumber("_scaleX", "Ancho de barra", e => e.GrosorX, (e, v) => e with { GrosorX = v }, 1, 9);
            panel.AddNumber("_height", "Altura", e => e.Altura, (e, v) => e with { Altura = v }, 1, 999);
            panel.AddNumber("_length", "Largo máximo", e => e.Largo, (e, v) => e with { Largo = v }, 1, 99);
            panel.AddCheck("_readable", "Número legible", e => e.Legible, (e, v) => e with { Legible = v });
        }
        else
        {
            panel.AddChoice(
                "_source", "Dato que imprime", e => e.Dato, (e, v) => e with { Dato = v },
                [(0, "(ninguno)"), .. _sources.Select(s => (s.Numero, s.Nombre))]);
            panel.AddChoice(
                "_orientation", "Orientación", e => e.Orientacion, (e, v) => e with { Orientacion = v },
                (0, "Horizontal"), (1, "Vertical de arriba abajo"), (3, "Vertical de abajo arriba"));
            panel.AddNumber("_scaleX", "Grosor horizontal", e => e.GrosorX, (e, v) => e with { GrosorX = v }, 1, 9);
            panel.AddNumber("_scaleY", "Grosor vertical", e => e.GrosorY, (e, v) => e with { GrosorY = v }, 1, 9);
            panel.AddNumber("_length", "Máximo de caracteres", e => e.Largo, (e, v) => e with { Largo = v }, 1, 99);
        }

        return Bound(panel, element);
    }

    private Task CreateAsync()
    {
        if (!ConfirmDiscard() || !Confirm("Crear formato", "¿Crear un nuevo formato de etiquetas?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            var format = await _service.CreateAsync(cancellationToken);
            await ReloadFormatsAsync(format, cancellationToken);
            Inform($"Formato {format} creado.");
        });
    }

    private Task DeleteAsync()
    {
        var format = Format;

        if (format < 0 || !Confirm("Eliminar formato", $"¿Eliminar el formato {format}? No se puede deshacer."))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.DeleteAsync(format, cancellationToken);
            await ReloadFormatsAsync(-1, cancellationToken);
            Inform($"Formato {format} eliminado.");
        });
    }

    private Task CopyAsync()
    {
        if (Format >= 0)
        {
            _copied = Format;
            Inform($"Formato {Format} copiado; elija otro y presione Pegar.");
        }

        return Task.CompletedTask;
    }

    private Task PasteAsync()
    {
        if (_copied is not { } source)
        {
            ShowError("Primero copie un formato.");
            return Task.CompletedTask;
        }

        var target = Format;

        if (!ConfirmDiscard()
            || !Confirm("Pegar formato", $"¿Reemplazar el formato {target} por una copia del {source}?"))
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            await _service.CopyAsync(source, target, cancellationToken);
            await ReloadFormatsAsync(target, cancellationToken);
            Inform($"Formato {source} pegado sobre el {target}.");
        });
    }

    private Task ShowUsageAsync()
    {
        var format = Format;

        return RunAsync(async cancellationToken =>
        {
            var stations = await _service.GetStationsAsync(format, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Inform(stations.Count == 0
                ? "Ninguna estación usa este formato."
                : "Lo usan las estaciones: " + string.Join(", ", stations));
        });
    }
}
