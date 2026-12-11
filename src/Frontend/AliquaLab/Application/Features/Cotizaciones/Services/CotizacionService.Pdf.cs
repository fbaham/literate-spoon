using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Cotizaciones.Dtos;

namespace AliquaLab.Application.Features.Cotizaciones.Services;

// PDF del presupuesto. Neolab no tenía uno: el diseño es propio.
public sealed partial class CotizacionService
{
    public const int LinesPerPage = 38;

    private static readonly CultureInfo Chile = CultureInfo.GetCultureInfo("es-CL");

    public async Task<string> CreatePdfAsync(long number, CancellationToken cancellationToken = default)
    {
        var quote = await GetAsync(number, cancellationToken);

        if (quote.Anulada)
        {
            throw new ConflictException("El presupuesto está anulado.");
        }

        return await _pdf.CreateAsync(BuildDocument(quote), cancellationToken);
    }

    public static string FormatAmount(long value)
    {
        return "$ " + value.ToString("N0", Chile);
    }

    public static PrintableDocument BuildDocument(CotizacionDto quote)
    {
        var title = new TextFont("Arial", 14, Bold: true);
        var header = new TextFont("Arial", 10, Bold: true);
        var body = new TextFont("Arial", 10);
        var name = $"Presupuesto N° {quote.Numero}";
        var date = quote.Fecha?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) ?? string.Empty;
        var chunks = quote.Lineas.Chunk(LinesPerPage).DefaultIfEmpty([]).ToList();
        var pages = new List<DocumentPage>();

        foreach (var chunk in chunks)
        {
            var elements = new List<PageElement>
            {
                new TextElement(40, 36, name, title),
                new TextElement(555, 40, $"{date} {quote.Hora}".Trim(), body, TextAlignment.Right),
                new TextElement(40, 66, "Paciente: " + quote.NombrePaciente, body),
                new TextElement(40, 82, "Documento: " + quote.Documento, body),
                new TextElement(555, 82, $"Página {pages.Count + 1} de {chunks.Count}", body, TextAlignment.Right),
                new TextElement(40, 110, "Código", header),
                new TextElement(130, 110, "Examen", header),
                new TextElement(555, 110, "Valor", header, TextAlignment.Right),
                new LineElement(40, 125, 555, 125),
            };
            var y = 132.0;

            foreach (var line in chunk)
            {
                elements.Add(new TextElement(40, y, line.Codigo, body));
                elements.Add(new TextElement(130, y, line.Nombre.Length > 60 ? line.Nombre[..60] : line.Nombre, body));
                elements.Add(new TextElement(555, y, FormatAmount(line.Valor), body, TextAlignment.Right));
                y += 15;
            }

            if (pages.Count == chunks.Count - 1)
            {
                elements.Add(new LineElement(40, y + 4, 555, y + 4));
                elements.Add(new TextElement(420, y + 10, "Total", header));
                elements.Add(new TextElement(555, y + 10, FormatAmount(quote.Total), header, TextAlignment.Right));

                if (quote.Observacion.Length > 0)
                {
                    elements.Add(new TextElement(40, y + 34, "Observación: " + quote.Observacion, body));
                }
            }

            pages.Add(new DocumentPage(elements));
        }

        // El título no lleva datos del paciente.
        return new PrintableDocument(name, PageSize.A4, pages);
    }
}
