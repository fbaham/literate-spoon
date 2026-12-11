using System.Globalization;

namespace AliquaLab.Application.Features.Equipos.Models;

/// <summary>
/// Columna <c>formato</c> de <c>instanciasdetL</c>, con las reglas de cada equipo en <c>Menu82</c>. El legacy usa
/// <c>Val</c>, que convierte en 0 (o corta) lo que no es número; aquí ese valor no se carga.
/// </summary>
public static class ResultFormat
{
    /// <summary>Texto a grabar, o <c>null</c> si el valor no se puede cargar.</summary>
    public static string? Apply(string analyzer, string format, string raw)
    {
        var value = analyzer == AnalyzerParsers.Bf6800 ? raw.Trim() : raw;

        // "|" separa los campos del resultado en la petición.
        if (string.IsNullOrWhiteSpace(value) || value.Any(c => c == '|' || char.IsControl(c)))
        {
            return null;
        }

        var result = analyzer switch
        {
            AnalyzerParsers.Bf6800 => Bf6800(format, value),
            AnalyzerParsers.Advia560 => Advia560(format, value),
            _ => Decimals(format, value),
        };

        return result?.Replace(',', '.');
    }

    private static string? Bf6800(string format, string value)
    {
        string? text = value;

        if (format.EndsWith("x2", StringComparison.Ordinal))
        {
            text = Scale(text, 100m);
        }

        if (text is not null && format.EndsWith("x3", StringComparison.Ordinal))
        {
            text = Scale(text, 1000m);
        }

        if (text is not null && format.EndsWith("x6", StringComparison.Ordinal))
        {
            text = Scale(text, 1_000_000m);
        }

        if (text is not null && format.EndsWith("nnd", StringComparison.Ordinal))
        {
            text = Number(text) is { } n && text.Length >= 2
                ? (n > 99 ? text[..2] : text[..1]) + "." + text[^1..]
                : null;
        }

        if (text is not null)
        {
            text = Decimals(format, text);
        }

        if (text is not null && format.StartsWith("+P", StringComparison.OrdinalIgnoreCase))
        {
            text = Thousands(text);
        }

        return text;
    }

    private static string? Advia560(string format, string value)
    {
        return format switch
        {
            "0d" => Round(value, 1m, "##0"),
            "1d" => Round(value, 1m, "##0.0"),
            "2d" => Round(value, 1m, "##0.00"),
            "3x" or "x3" => Scale(value, 1000m),
            "6x" or "x6" => Scale(value, 1_000_000m),
            "/10;0d" => Round(value, 0.1m, "###0"),
            "/10;1d" => Round(value, 0.1m, "###0.0"),
            "/10;2d" => Round(value, 0.1m, "###0.00"),
            "/100;0d" => Round(value, 0.01m, "###0"),
            "/100;1d" => Round(value, 0.01m, "###0.0"),
            "/100;2d" => Round(value, 0.01m, "###0.00"),
            _ => value,
        };
    }

    private static string? Decimals(string format, string value)
    {
        return AnalyzerParsers.Mid(format, 1, 2) switch
        {
            "0d" => Round(value, 1m, "#####0"),
            "1d" => Round(value, 1m, "#####0.0"),
            "2d" => Round(value, 1m, "#####0.00"),
            _ => value,
        };
    }

    private static string? Scale(string value, decimal factor) => Round(value, factor, "0.###############");

    private static string? Round(string value, decimal factor, string pattern)
    {
        if (Number(value) is not { } number || Math.Abs(number) > 1_000_000_000_000m)
        {
            return null;
        }

        return (number * factor).ToString(pattern, CultureInfo.InvariantCulture);
    }

    private static decimal? Number(string value)
    {
        const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint
            | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

        return decimal.TryParse(value, styles, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>Separador de miles (<c>Puntos</c>).</summary>
    private static string Thousands(string text)
    {
        return text.Length switch
        {
            >= 4 and <= 6 => text[..^3] + "." + text[^3..],
            >= 7 and <= 9 => text[..^6] + "." + text[^6..^3] + "." + text[^3..],
            _ => text,
        };
    }
}
