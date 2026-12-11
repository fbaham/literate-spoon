using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;

namespace AliquaLab.Application.Features.Formatos.Services;

/// <summary>
/// Vista previa de cada sección con las coordenadas de los botones "Mostrar" del legacy (puntos sobre A4). Como allí,
/// no dibuja el subrayado ni el centrado, y la línea de ambas firmas depende de "Línea para Firma 1".
/// </summary>
public sealed partial class FormatoInformeService
{
    private const double ColumnWidth = 108;
    private const double RowHeight = 20;
    private const double LineStart = 18;
    private const double LineEnd = 585;

    public async Task<string> CreatePreviewAsync(
        int format, string section, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSection(section);

        var stored = await _data.GetLayoutAsync(format, cancellationToken);

        if (string.IsNullOrWhiteSpace(stored))
        {
            stored = await _data.GetLayoutAsync(null, cancellationToken);
        }

        var layout = DistribucionInforme.Leer(stored);
        var elements = await _data.GetElementsAsync(format, section, cancellationToken);
        var page = new List<PageElement>();

        switch (section)
        {
            case SeccionInforme.Membrete:
                await DrawLetterheadAsync(page, elements, layout, cancellationToken);
                break;
            case SeccionInforme.Encabezado:
                DrawHeader(page, elements, layout);
                break;
            default:
                await DrawFooterAsync(page, elements, layout, cancellationToken);
                break;
        }

        return await _pdf.CreateAsync(
            new PrintableDocument($"Formato de informe {format}", PageSize.A4, [new DocumentPage(page)]),
            cancellationToken);
    }

    private async Task DrawLetterheadAsync(
        List<PageElement> page, IReadOnlyList<ElementoInforme> elements, DistribucionInforme layout,
        CancellationToken cancellationToken)
    {
        foreach (var element in elements.Where(e => e.Habilitado == 1))
        {
            var x = Offset((element.PosicionX - 1) * ColumnWidth, ColumnWidth, element.AjusteX);
            var y = Offset(element.PosicionY * RowHeight, RowHeight, element.AjusteY);

            if (element.Tipo == "I")
            {
                await AddImageAsync(page, x, y, element.ImagenId, element.Escala, cancellationToken);
            }
            else if (element.Tipo == "T")
            {
                AddText(page, x, y, element.Contenido, element.Letra);
            }
        }

        AddDoubleLine(page, layout);
    }

    private static void DrawHeader(
        List<PageElement> page, IReadOnlyList<ElementoInforme> elements, DistribucionInforme layout)
    {
        AddDoubleLine(page, layout);

        foreach (var element in elements.Where(e => e.Habilitado > 0))
        {
            var x = Offset((element.PosicionX - 1) * ColumnWidth, ColumnWidth, element.AjusteX);
            var y = Offset(element.PosicionY * RowHeight / 1.5 + layout.PosicionEncabezado, RowHeight, element.AjusteY);

            switch (element.Tipo)
            {
                case "T":
                    AddText(page, x, y, element.Contenido, element.Letra);
                    break;
                case "R":
                    if ((element.Habilitado & 1) != 0)
                    {
                        AddText(page, x, y, element.Contenido, element.Letra);
                    }

                    if ((element.Habilitado & 2) != 0)
                    {
                        const string Sample = "???";
                        var value = element.MaxCaracteres > 0 && element.MaxCaracteres < Sample.Length
                            ? Sample[..element.MaxCaracteres]
                            : Sample;
                        // Sin tamaño propio, el valor usa el del rótulo.
                        var font = element.LetraValor.Tamano > 0
                            ? element.LetraValor
                            : element.LetraValor with { Tamano = element.Letra.Tamano };
                        AddText(page, x + (element.Separacion > 0 ? element.Separacion * 10 : 100), y, value, font);
                    }

                    break;
                case "L":
                    page.Add(new RectangleElement(x, y, element.Ancho, element.Alto));
                    break;
            }
        }

        if (layout.LineaEncabezado)
        {
            page.Add(new LineElement(
                LineStart, layout.PosicionLineaEncabezado, LineEnd, layout.PosicionLineaEncabezado, 1));
        }
    }

    private async Task DrawFooterAsync(
        List<PageElement> page, IReadOnlyList<ElementoInforme> elements, DistribucionInforme layout,
        CancellationToken cancellationToken)
    {
        var director = await _data.FindDirectorSignatureAsync(cancellationToken);

        foreach (var element in elements.Where(e => e.Habilitado > 0))
        {
            var x = Offset((element.PosicionX - 1) * ColumnWidth, ColumnWidth, element.AjusteX);

            if (element.EsImagen)
            {
                var y = Offset(element.PosicionY * RowHeight + layout.PosicionPie - 30, RowHeight, element.AjusteY);
                var id = element.ImagenId;
                var scale = element.Escala;

                // La segunda firma es la del director técnico cuando existe.
                if (element is { Tipo: "F", Elemento: 40, Habilitado: 1 } && director is not null)
                {
                    id = (element with { Ubicacion = director.Ubicacion }).ImagenId ?? id;
                    scale = int.TryParse(director.Formato, NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                        ? n
                        : scale;
                }

                await AddImageAsync(page, x, y, id, scale, cancellationToken);

                if (element.Tipo == "F" && layout.LineaFirma1)
                {
                    page.Add(new LineElement(
                        x, layout.PosicionLineaFirma, x + layout.AnchoLineaFirma, layout.PosicionLineaFirma));
                }

                continue;
            }

            if (element.Tipo is not ("T" or "D"))
            {
                continue;
            }

            var top = Offset(
                RowHeight * (element.PosicionY + 3) / 2 + layout.PosicionPie, RowHeight, element.AjusteY);
            var text = element.Contenido;

            // "[Página #]": sin corchetes y con una numeración de ejemplo.
            if (element.Tipo == "T" && text.StartsWith('['))
            {
                text = text.Length > 2 ? text[1..^1].Replace("#", "1 de 1", StringComparison.Ordinal) : string.Empty;
            }

            if (element is { Tipo: "D", Habilitado: 1, Elemento: >= 37 and <= 39 } && director is not null)
            {
                var record = element.Numero switch
                {
                    1 => director.Registro1,
                    2 => director.Registro2,
                    3 => director.Registro3,
                    _ => string.Empty,
                };
                text = record.Length > 0 ? record : text;
            }

            AddText(page, x, top, text, element.Letra);
        }

        if (layout.LineaPie)
        {
            page.Add(new LineElement(LineStart, layout.PosicionLineaPie, LineEnd, layout.PosicionLineaPie, 1));
        }
    }

    private static double Offset(double position, double cell, int adjust)
    {
        return Math.Round(position) + Math.Round(cell * adjust / 10);
    }

    private static void AddDoubleLine(List<PageElement> page, DistribucionInforme layout)
    {
        if (!layout.LineaMembrete)
        {
            return;
        }

        var y = layout.PosicionLineaMembrete;
        page.Add(new LineElement(LineStart, y, LineEnd, y, 1.8));
        page.Add(new LineElement(LineStart, y + 3, LineEnd, y + 3, 1));
    }

    private static void AddText(List<PageElement> page, double x, double y, string text, EstiloTexto style)
    {
        if (text.Length == 0)
        {
            return;
        }

        // Algunos nombres de la lista del legacy no son tipos de letra instalados.
        var family = style.Fuente switch
        {
            "" => "Verdana",
            "New Roman" => "Times New Roman",
            "Sans Serif" => "Microsoft Sans Serif",
            var other => other,
        };

        page.Add(new TextElement(
            x, y, text,
            new TextFont(
                family,
                style.Tamano > 0 ? style.Tamano : 10,
                style.Estilo is "negrita" or "cursiva+n",
                style.Estilo is "cursiva" or "cursiva+n")));
    }

    private async Task AddImageAsync(
        List<PageElement> page, double x, double y, long? id, int scale, CancellationToken cancellationToken)
    {
        if (id is { } value && await _data.FindImageAsync(value, cancellationToken) is { Length: > 0 } content)
        {
            page.Add(new ImageDataElement(x, y, content, scale > 0 ? scale : 100));
        }
    }
}
