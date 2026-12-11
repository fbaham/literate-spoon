using System.ComponentModel;
using System.Globalization;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Services;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>Punto del gráfico: el valor de una fila y si rompió alguna regla de Westgard.</summary>
public sealed record ChartPoint(double Value, bool Flagged);

/// <summary>Datos del gráfico de Levey-Jennings: los valores y la media y desviación de la referencia elegida.</summary>
public sealed record ChartData(IReadOnlyList<ChartPoint> Points, double Mean, double Deviation, int HighlightedSigmas)
{
    /// <summary>
    /// Arma el gráfico de una estadística con la referencia elegida; nulo si no hay filas o la referencia no tiene
    /// valores (p. ej. sin mediciones no hay límites "variables").
    /// </summary>
    public static ChartData? From(AnalisisDto analysis, ReferenciaEstadistica reference)
    {
        var limits = Limits(analysis.Estadistica, reference);

        if (limits is null || analysis.Estadistica.Filas.Count == 0)
        {
            return null;
        }

        var points = analysis.Estadistica.Filas
            .Select(row => new ChartPoint(
                ControlCalidadEstadistica.Val(row.Valor),
                row.Westgard.StartsWith("excede", StringComparison.Ordinal)))
            .ToList();

        return new ChartData(
            points, ControlCalidadEstadistica.Val(limits.Media), ControlCalidadEstadistica.Val(limits.Desviacion), analysis.Preferencia.Sigmas);
    }

    /// <summary>Límites de la referencia elegida; nulos si no existen.</summary>
    public static LimitesReferencia? Limits(EstadisticaControl statistics, ReferenciaEstadistica reference)
    {
        return reference switch
        {
            ReferenciaEstadistica.Proveedor => statistics.Proveedor,
            ReferenciaEstadistica.Limite => statistics.Limite,
            _ => statistics.Medidas,
        };
    }
}

/// <summary>Escala del gráfico: la misma para la pantalla y para el PDF.</summary>
public static class ChartScale
{
    /// <summary>Etiquetas de las líneas de referencia, de arriba hacia abajo, con su múltiplo de la desviación.</summary>
    public static IReadOnlyList<(string Label, int Multiple)> Lines { get; } =
    [
        ("X+3S", 3), ("X+2S", 2), ("X+S", 1), ("X", 0), ("X-S", -1), ("X-2S", -2), ("X-3S", -3),
    ];

    /// <summary>Rango vertical: contiene las líneas de ±3 desviaciones y todos los valores, con un margen.</summary>
    public static (double Min, double Max) Range(ChartData data)
    {
        var min = data.Mean - (3 * data.Deviation);
        var max = data.Mean + (3 * data.Deviation);

        foreach (var point in data.Points)
        {
            min = Math.Min(min, point.Value);
            max = Math.Max(max, point.Value);
        }

        if (max - min < 1e-9)
        {
            min -= 1;
            max += 1;
        }

        var margin = (max - min) * 0.05;

        return (min - margin, max + margin);
    }

    /// <summary>Posición vertical de un valor; el máximo queda arriba.</summary>
    public static double ToY(double value, (double Min, double Max) range, double top, double height)
    {
        return top + (height * (range.Max - value) / (range.Max - range.Min));
    }

    /// <summary>Posición horizontal del punto <paramref name="index"/>; los puntos se reparten a partes iguales.</summary>
    public static double ToX(int index, int count, double left, double width)
    {
        return left + (width * (index + 0.5) / Math.Max(count, 1));
    }

    /// <summary>Valor de la línea de referencia.</summary>
    public static double LineValue(ChartData data, int multiple)
    {
        return data.Mean + (multiple * data.Deviation);
    }

    public static string Format(double value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// Gráfico de control de Levey-Jennings dibujado con GDI+: la media, las líneas de ±1, ±2 y ±3 desviaciones y los
/// valores en el orden de las filas; los que rompen una regla de Westgard van en rojo. Sin dependencias externas.
/// </summary>
public class LeveyJenningsChart : Control
{
    private ChartData? _data;

    public LeveyJenningsChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ChartData? Data
    {
        get => _data;
        set
        {
            _data = value;
            Invalidate();
        }
    }

    /// <summary>Dibuja el gráfico (o un aviso si no hay datos) en el rectángulo indicado.</summary>
    public static void Draw(Graphics graphics, Rectangle bounds, ChartData? data, Font font)
    {
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        graphics.Clear(Color.White);

        if (data is null)
        {
            TextRenderer.DrawText(
                graphics, "Sin datos para graficar.", font, bounds, Color.DimGray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        var left = bounds.Left + 50;
        var right = bounds.Right - 10;
        var top = bounds.Top + 10;
        var bottom = bounds.Bottom - 10;
        var width = right - left;
        var height = bottom - top;

        if (width <= 10 || height <= 10)
        {
            return;
        }

        var range = ChartScale.Range(data);

        foreach (var (label, multiple) in ChartScale.Lines)
        {
            var y = (float)ChartScale.ToY(ChartScale.LineValue(data, multiple), range, top, height);
            using var pen = LinePen(multiple, data.HighlightedSigmas);
            graphics.DrawLine(pen, left, y, right, y);
            TextRenderer.DrawText(graphics, label, font, new Point(bounds.Left + 2, (int)y - (font.Height / 2)), Color.DimGray);
        }

        using var axis = new Pen(Color.Black);
        graphics.DrawRectangle(axis, left, top, width, height);

        var count = data.Points.Count;
        PointF? previous = null;
        using var linePen = new Pen(Color.SteelBlue, 1.5F);
        using var normal = new SolidBrush(Color.SteelBlue);
        using var flagged = new SolidBrush(Color.Red);

        for (var i = 0; i < count; i++)
        {
            var point = new PointF(
                (float)ChartScale.ToX(i, count, left, width), (float)ChartScale.ToY(data.Points[i].Value, range, top, height));

            if (previous is { } last)
            {
                graphics.DrawLine(linePen, last, point);
            }

            var size = data.Points[i].Flagged ? 9 : 6;
            graphics.FillEllipse(data.Points[i].Flagged ? flagged : normal, point.X - (size / 2F), point.Y - (size / 2F), size, size);
            previous = point;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Draw(e.Graphics, ClientRectangle, _data, Font);
    }

    private static Pen LinePen(int multiple, int highlighted)
    {
        var magnitude = Math.Abs(multiple);
        var color = magnitude switch
        {
            0 => Color.Black,
            1 => Color.ForestGreen,
            2 => Color.DarkOrange,
            _ => Color.Red,
        };
        var pen = new Pen(color, magnitude != 0 && magnitude == highlighted ? 2F : 1F);

        if (magnitude != 0)
        {
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
        }

        return pen;
    }
}
