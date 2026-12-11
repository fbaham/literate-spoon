using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Services;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>Qué estadística se exporta y con qué parámetros se calculó.</summary>
public sealed record ControlReport(
    AnalisisDto Analysis, DateOnly From, DateOnly To, ReferenciaEstadistica Reference, AgrupacionDiaria Grouping)
{
    /// <summary>Nombre de la referencia en pantalla y en los informes.</summary>
    public string ReferenceName => Reference switch
    {
        ReferenciaEstadistica.Proveedor => "Proveedor",
        ReferenciaEstadistica.Limite => string.IsNullOrWhiteSpace(Analysis.Limite) ? "Límite fijo" : Analysis.Limite,
        _ => "Variables",
    };

    public string Title => $"Análisis Estadístico de {Analysis.ExamenNombre} Control {Analysis.Nivel}";

    public string Subtitle => $"de Lote {Analysis.Lote} entre el {Date(From)} y el {Date(To)}";

    /// <summary>Nombre de archivo sugerido, sin caracteres no válidos.</summary>
    public string FileName
    {
        get
        {
            var raw = $"control_{Analysis.Examen}_{Analysis.Lote}_{From:yyyyMMdd}_{To:yyyyMMdd}";

            return string.Concat(raw.Select(c => char.IsLetterOrDigit(c) || c is '_' or '-' ? c : '_'));
        }
    }

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}

/// <summary>
/// Planilla y PDF de la estadística de control (reemplazan <c>GenerarPlanilla</c>, que usaba Excel por Interop, y la
/// impresión del legacy). Se arman en memoria; no abren programas externos ni imprimen.
/// </summary>
public static class ControlCalidadReports
{
    public const string SheetName = "Control de calidad";

    private const double Margin = 40;
    private const double RowHeight = 12;
    private static readonly TextFont Bold = new("Arial", 9, Bold: true);
    private static readonly TextFont Body = new("Arial", 8);
    private static readonly TextFont Title = new("Arial", 12, Bold: true);

    /// <summary>Fecha <c>AAAAMMDD</c> como <c>dd.MM.yyyy</c>; el texto original si no es una fecha.</summary>
    public static string FormatDate(int date)
    {
        return DateOnly.TryParseExact(date.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? ControlReport.Date(parsed)
            : date.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Líneas "etiqueta, valor" del resumen estadístico, en el orden de la pantalla.</summary>
    public static IReadOnlyList<(string Label, string Value)> Summary(ControlReport report)
    {
        var s = report.Analysis.Estadistica;

        return
        [
            ("Muestras (N)", s.N.ToString(CultureInfo.InvariantCulture)),
            ("C. V. A.", s.CvAnalitico ?? string.Empty),
            ("C. V. B.", s.CvBiologico ?? string.Empty),
            ("C. V. R.", s.CvRelativo ?? string.Empty),
            ("Sigma", s.Sigma),
            ("(CVA) a.", s.CvAnaliticoMaximo),
            ("Sesgo a.", s.SesgoAceptado),
            ("E. T. calc.", s.ErrorTotal ?? string.Empty),
            ("E. T. a.", s.ErrorTotalMaximo),
        ];
    }

    /// <summary>Filas "etiqueta, valor, marca" de la media y los límites de la referencia elegida.</summary>
    public static IReadOnlyList<(string Label, string Value, string Mark)> LimitRows(ControlReport report)
    {
        var limits = ChartData.Limits(report.Analysis.Estadistica, report.Reference);
        var highlighted = report.Analysis.Preferencia.Sigmas;

        if (limits is null)
        {
            return [];
        }

        string Upper(int multiple) => multiple == highlighted ? "(superior)" : string.Empty;
        string Lower(int multiple) => multiple == highlighted ? "(inferior)" : string.Empty;

        return
        [
            ("Media (X)", limits.Media, string.Empty),
            ("Desviación (S)", limits.Desviacion, string.Empty),
            ("X+S", limits.Superior1, Upper(1)),
            ("X-S", limits.Inferior1, Lower(1)),
            ("X+2S", limits.Superior2, Upper(2)),
            ("X-2S", limits.Inferior2, Lower(2)),
            ("X+3S", limits.Superior3, Upper(3)),
            ("X-3S", limits.Inferior3, Lower(3)),
        ];
    }

    /// <summary>Tabla para <see cref="ISpreadsheetService"/>: título, resumen, límites y las filas de la estadística.</summary>
    public static SpreadsheetTable BuildTable(ControlReport report)
    {
        const int Columns = 7;
        var rows = new List<IReadOnlyList<object?>>
        {
            Row(report.Subtitle),
            Row(),
        };

        rows.Add(Row("Referencia", report.ReferenceName));

        foreach (var (label, value) in Summary(report).Take(1))
        {
            rows.Add(Row(label, Number(value)));
        }

        foreach (var (label, value, mark) in LimitRows(report))
        {
            rows.Add(Row(label, Number(value), mark));
        }

        foreach (var (label, value) in Summary(report).Skip(1))
        {
            rows.Add(Row(label, Number(value)));
        }

        rows.Add(Row());
        rows.Add(Row("N°", "Fecha", "Valor", "Observación", "Línea", "Westgard", "CuSum"));

        foreach (var row in report.Analysis.Estadistica.Filas)
        {
            rows.Add(
            [
                row.Numero,
                FormatDate(row.Fecha),
                Number(row.Valor),
                row.Obs,
                row.Linea,
                row.Westgard.Trim(),
                row.CuSum,
            ]);
        }

        var headers = new List<string> { report.Title };
        headers.AddRange(Enumerable.Repeat(string.Empty, Columns - 1));

        return new SpreadsheetTable(headers, rows);
    }

    /// <summary>Documento PDF A4: encabezado, resumen, gráfico y la tabla de filas en las páginas que hagan falta.</summary>
    public static PrintableDocument BuildDocument(ControlReport report)
    {
        var pages = new List<DocumentPage>();
        var elements = new List<PageElement>();
        var size = PageSize.A4;
        var y = Margin;

        elements.Add(new TextElement(Margin, y, report.Title, Title));
        y += 18;
        elements.Add(new TextElement(Margin, y, report.Subtitle, Bold));
        y += 14;
        elements.Add(new TextElement(Margin, y, $"Referencia: {report.ReferenceName}", Body));
        y += 20;

        var top = y;

        foreach (var (label, value, mark) in LimitRows(report))
        {
            elements.Add(new TextElement(Margin, y, label, Body));
            elements.Add(new TextElement(Margin + 90, y, value, Body));
            elements.Add(new TextElement(Margin + 130, y, mark, Body));
            y += RowHeight;
        }

        var summaryY = top;

        foreach (var (label, value) in Summary(report))
        {
            elements.Add(new TextElement(300, summaryY, label, Body));
            elements.Add(new TextElement(380, summaryY, value, Body));
            summaryY += RowHeight;
        }

        y = Math.Max(y, summaryY) + 10;

        var chart = ChartData.From(report.Analysis, report.Reference);

        if (chart is not null)
        {
            AddChart(elements, chart, new RectangleF((float)Margin + 40, (float)y, (float)(size.Width - (2 * Margin) - 40), 190));
            y += 200;
        }

        y += 8;
        string[] headers = ["N°", "Fecha", "Valor", "Línea", "Observación", "Westgard", "CuSum"];
        double[] columns = [Margin, Margin + 30, Margin + 85, Margin + 135, Margin + 165, Margin + 285, Margin + 405];
        int[] widths = [4, 10, 10, 6, 24, 26, 26];
        var bottom = size.Height - Margin;

        void AddHeader()
        {
            for (var i = 0; i < headers.Length; i++)
            {
                elements.Add(new TextElement(columns[i], y, headers[i], Bold));
            }

            y += RowHeight + 2;
            elements.Add(new LineElement(Margin, y - 2, size.Width - Margin, y - 2));
        }

        AddHeader();

        foreach (var row in report.Analysis.Estadistica.Filas)
        {
            if (y + RowHeight > bottom)
            {
                pages.Add(new DocumentPage(elements));
                elements = [];
                y = Margin;
                elements.Add(new TextElement(Margin, y, $"{report.Title} - {report.Subtitle}", Bold));
                y += 18;
                AddHeader();
            }

            string[] values =
            [
                row.Numero.ToString(CultureInfo.InvariantCulture),
                FormatDate(row.Fecha),
                row.Valor,
                row.Linea,
                row.Obs,
                row.Westgard.Trim(),
                row.CuSum,
            ];

            for (var i = 0; i < values.Length; i++)
            {
                elements.Add(new TextElement(columns[i], y, Truncate(values[i], widths[i]), Body));
            }

            y += RowHeight;
        }

        pages.Add(new DocumentPage(elements));

        return new PrintableDocument($"Control de calidad {report.Analysis.Examen} lote {report.Analysis.Lote}", size, pages);
    }

    /// <summary>Gráfico de Levey-Jennings como líneas, rectángulos y texto del PDF (vectorial).</summary>
    public static void AddChart(List<PageElement> elements, ChartData data, RectangleF area)
    {
        var range = ChartScale.Range(data);
        elements.Add(new RectangleElement(area.Left, area.Top, area.Width, area.Height));

        foreach (var (label, multiple) in ChartScale.Lines)
        {
            var y = ChartScale.ToY(ChartScale.LineValue(data, multiple), range, area.Top, area.Height);
            elements.Add(new LineElement(area.Left, y, area.Right, y, multiple == 0 ? 0.8 : 0.3));
            elements.Add(new TextElement(area.Left - 4, y - 4, label, new TextFont("Arial", 7), TextAlignment.Right));
        }

        var count = data.Points.Count;
        (double X, double Y)? previous = null;

        for (var i = 0; i < count; i++)
        {
            var x = ChartScale.ToX(i, count, area.Left, area.Width);
            var y = ChartScale.ToY(data.Points[i].Value, range, area.Top, area.Height);

            if (previous is { } last)
            {
                elements.Add(new LineElement(last.X, last.Y, x, y, 0.6));
            }

            // Un punto que rompe una regla lleva un marco más grande (el PDF es en negro, como el legacy).
            var radius = data.Points[i].Flagged ? 3.0 : 1.5;
            elements.Add(new RectangleElement(x - radius, y - radius, 2 * radius, 2 * radius, data.Points[i].Flagged ? 1 : 0.5));
            previous = (x, y);
        }
    }

    private static List<object?> Row(params object?[] values) => [.. values];

    /// <summary>El número como tal si el texto lo es (con punto decimal); si no, el texto.</summary>
    private static object? Number(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : text;
    }

    private static string Truncate(string text, int length)
    {
        return text.Length <= length ? text : text[..length];
    }
}
