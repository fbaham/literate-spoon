using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Auditoria.Dtos;

namespace AliquaLab.Application.Features.Auditoria.Services;

public sealed partial class AuditoriaService
{
    private const double Left = 40;
    private const double LineHeight = 15;
    private const double BottomLimit = 800;
    private const int ShortDetailLength = 32;
    private const int DetailChunk = 100;

    private static readonly TextFont TitleFont = new("Verdana", 10);
    private static readonly TextFont HeaderFont = new("Verdana", 8, Italic: true);
    private static readonly TextFont BodyFont = new("Verdana", 8);

    public async Task<string> CreateReportAsync(
        IReadOnlyList<RegistroAccion> records, bool includeDetail, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(records);

        if (records.Count == 0)
        {
            throw new ValidationException([new ValidationError(nameof(records), "No hay registros para imprimir.")]);
        }

        var pages = new List<DocumentPage>();
        var elements = StartPage(pages.Count == 0);
        var y = HeaderBottom(first: true);

        foreach (var record in records)
        {
            var lines = new List<string>();
            var detail = Sanitize(record.Detalle);

            if (includeDetail && detail.Length >= ShortDetailLength)
            {
                for (var start = 0; start < detail.Length; start += DetailChunk)
                {
                    lines.Add(detail.Substring(start, Math.Min(DetailChunk, detail.Length - start)));
                }
            }

            var needed = LineHeight * (1 + lines.Count);

            if (y + needed > BottomLimit)
            {
                pages.Add(new DocumentPage(elements));
                elements = StartPage(first: false);
                y = HeaderBottom(first: false);
            }

            elements.Add(new TextElement(Left, y, record.Fecha?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? string.Empty, BodyFont));
            elements.Add(new TextElement(100, y, record.Hora, BodyFont));
            elements.Add(new TextElement(140, y, Truncate(Sanitize(record.Accion), 34), BodyFont));
            elements.Add(new TextElement(300, y, lines.Count == 0 ? Shorten(detail) : string.Empty, BodyFont));
            elements.Add(new TextElement(462, y, Truncate(Sanitize(record.Usuario), 16), BodyFont));
            elements.Add(new TextElement(548, y, Truncate(Sanitize(record.Estacion), 5), BodyFont));

            foreach (var line in lines)
            {
                y += LineHeight;
                elements.Add(new TextElement(Left, y, line, BodyFont));
            }

            y += LineHeight;
            elements.Add(new LineElement(Left, y - 1, 570, y - 1));
        }

        pages.Add(new DocumentPage(elements));

        return await _pdf.CreateAsync(
            new PrintableDocument("Historial de acciones", PageSize.A4, pages), cancellationToken);
    }

    private static List<PageElement> StartPage(bool first)
    {
        var elements = new List<PageElement>();
        var y = 20.0;

        if (first)
        {
            elements.Add(new TextElement(Left + 265, y, "Historial de Acciones", TitleFont, TextAlignment.Center));
            elements.Add(new LineElement(Left, y + LineHeight, 570, y + LineHeight));
            y += 25;
        }
        else
        {
            y = 25;
        }

        elements.Add(new TextElement(Left, y, "Fecha", HeaderFont));
        elements.Add(new TextElement(100, y, "Hora", HeaderFont));
        elements.Add(new TextElement(140, y, "Acción", HeaderFont));
        elements.Add(new TextElement(300, y, "Detalle", HeaderFont));
        elements.Add(new TextElement(462, y, "Usuario", HeaderFont));
        elements.Add(new TextElement(548, y, "Est.", HeaderFont));
        elements.Add(new LineElement(Left, y + LineHeight, 570, y + LineHeight));

        return elements;
    }

    private static double HeaderBottom(bool first)
    {
        return (first ? 45.0 : 25.0) + LineHeight + 2;
    }

    private static string Shorten(string text)
    {
        return Truncate(text, ShortDetailLength);
    }

    private static string Truncate(string text, int length)
    {
        return text.Length <= length ? text : text[..length];
    }

    // El PDF dibuja una línea por texto: los saltos de línea y tabulaciones del detalle se vuelven espacios.
    private static string Sanitize(string? text)
    {
        return string.Join(' ', (text ?? string.Empty).Split(['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries)).Trim();
    }
}
