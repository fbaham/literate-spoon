using System.Globalization;

namespace AliquaLab.Domain.Common;

/// <summary>
/// Equivalentes puros de las funciones de cadena de Visual Basic que usa el legacy
/// (<c>Strings.Mid/Left/Right</c>, <c>Conversions.ToInteger</c>, <c>Versioned.IsNumeric</c>).
/// Todas las posiciones son de base 1, como en VB.
/// </summary>
internal static class LegacyText
{
    /// <summary>
    /// <c>Strings.Mid(text, start, length)</c>: base 1; una entrada nula o vacía, o un inicio
    /// mayor que el largo, devuelve vacío; un largo que excede el texto se recorta.
    /// </summary>
    public static string Mid(string? text, int start, int length)
    {
        if (start <= 0)
        {
            throw new ArgumentException("La posición inicial debe ser mayor que cero (base 1).", nameof(start));
        }

        if (length < 0)
        {
            throw new ArgumentException("El largo no puede ser negativo.", nameof(length));
        }

        if (string.IsNullOrEmpty(text) || start > text.Length)
        {
            return string.Empty;
        }

        return text.Substring(start - 1, Math.Min(length, text.Length - start + 1));
    }

    /// <summary><c>Strings.Left</c>: los primeros <paramref name="length"/> caracteres (o todo el texto).</summary>
    public static string Left(string? text, int length)
    {
        if (length < 0)
        {
            throw new ArgumentException("El largo no puede ser negativo.", nameof(length));
        }

        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        return length >= text.Length ? text : text[..length];
    }

    /// <summary><c>Strings.Right</c>: los últimos <paramref name="length"/> caracteres (o todo el texto).</summary>
    public static string Right(string? text, int length)
    {
        if (length < 0)
        {
            throw new ArgumentException("El largo no puede ser negativo.", nameof(length));
        }

        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        return length >= text.Length ? text : text[^length..];
    }

    /// <summary>
    /// <c>Conversions.ToInteger(string)</c> acotado: vacío o nulo es 0; un entero con signo opcional
    /// (antes o después, como admite VB: "5-" es -5) se convierte; cualquier otra cosa lanza <see cref="FormatException"/> (el legacy lanza
    /// <c>InvalidCastException</c>) y un valor fuera de rango lanza <see cref="OverflowException"/>.
    /// </summary>
    public static int ToInteger(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        return int.Parse(text, NumberStyles.Integer | NumberStyles.AllowTrailingSign, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// <c>Versioned.IsNumeric</c> + <c>Conversions.ToDouble</c> acotados a cultura invariante
    /// (el legacy usa la cultura del sistema: con coma decimal en es-CL).
    /// </summary>
    public static bool TryParseNumeric(string? text, out double value)
    {
        value = 0;

        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
            || !double.IsFinite(parsed))
        {
            return false;
        }

        value = parsed;
        return true;
    }

    /// <summary>Indica si el carácter es un dígito decimal ASCII.</summary>
    public static bool IsAsciiDigit(char value)
    {
        return value is >= '0' and <= '9';
    }

    /// <summary>Indica si el texto no está vacío y todos sus caracteres son dígitos ASCII.</summary>
    public static bool AllAsciiDigits(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        foreach (char c in text)
        {
            if (!IsAsciiDigit(c))
            {
                return false;
            }
        }

        return true;
    }
}
