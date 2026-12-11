using System.Globalization;
using System.Text;
using AliquaLab.Domain.Common;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// RUT chileno válido (número 1..99.999.999 y dígito verificador). Además expone, como funciones
/// estáticas, las rutinas de texto de <c>Class4</c> con su semántica legacy exacta.
/// <c>default(Rut)</c> no es un RUT válido.
/// </summary>
public readonly record struct Rut
{
    /// <summary>Mayor número representable en el formato legacy <c>NN.NNN.NNN-D</c>.</summary>
    public const int MaxNumber = 99_999_999;

    private Rut(int number, char checkDigit)
    {
        Number = number;
        CheckDigit = checkDigit;
    }

    /// <summary>Número del RUT sin dígito verificador.</summary>
    public int Number { get; }

    /// <summary>Dígito verificador: '0'..'9' o 'K'.</summary>
    public char CheckDigit { get; }

    /// <summary>
    /// Interpreta un RUT escrito con o sin puntos y guion (<c>12.345.678-5</c>, <c>123456785</c>,
    /// ceros a la izquierda permitidos). Exige que el dígito verificador sea correcto; rechaza
    /// pasaportes (terminan en 'P') y caracteres ajenos al formato.
    /// </summary>
    public static bool TryParse(string? text, out Rut rut)
    {
        rut = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string trimmed = text.Trim();
        var digits = new StringBuilder(trimmed.Length);
        char checkDigit = '\0';

        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];

            if (c is '.' or '-')
            {
                continue;
            }

            if (LegacyText.IsAsciiDigit(c))
            {
                digits.Append(c);
            }
            else if ((c is 'k' or 'K') && i == trimmed.Length - 1)
            {
                digits.Append('K');
            }
            else
            {
                return false;
            }
        }

        if (digits.Length < 2)
        {
            return false;
        }

        checkDigit = digits[^1];
        string body = digits.ToString(0, digits.Length - 1).TrimStart('0');

        if (body.Length is 0 or > 8 || !LegacyText.AllAsciiDigits(body))
        {
            return false;
        }

        int number = int.Parse(body, NumberStyles.None, CultureInfo.InvariantCulture);

        if (ComputeCheckDigit(number) != checkDigit)
        {
            return false;
        }

        rut = new Rut(number, checkDigit);
        return true;
    }

    /// <summary>Igual que <see cref="TryParse"/> pero lanza <see cref="FormatException"/> si el RUT no es válido.</summary>
    public static Rut Parse(string? text)
    {
        if (!TryParse(text, out Rut rut))
        {
            throw new FormatException("El RUT no es válido.");
        }

        return rut;
    }

    /// <summary>Crea un RUT desde su número calculando el dígito verificador.</summary>
    public static Rut FromNumber(int number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, MaxNumber);

        return new Rut(number, ComputeCheckDigit(number));
    }

    /// <summary>
    /// <c>Class4.DigitoVerificador</c>. Espera el texto <c>NN.NNN.NNN</c> (10 caracteres, con puntos en las
    /// posiciones 3 y 7; lo que haya después se ignora). Pondera las posiciones 10, 9, 8, 6, 5, 4, 2, 1 con
    /// 2..7, 2, 3 (módulo 11); "11" da "0" y "10" da "K". Entrada vacía o nula, un texto de menos de 10
    /// caracteres o un carácter no numérico en una posición leída devuelve vacío.
    /// </summary>
    public static string CalculateCheckDigit(string? formatted)
    {
        if (string.IsNullOrEmpty(formatted))
        {
            return string.Empty;
        }

        int weight = 2;
        int sum = 0;
        int position = 10;

        do
        {
            // Legacy: las posiciones 7 y 3 (los puntos) se saltan.
            if (position == 7)
            {
                position = 6;
            }

            if (position == 3)
            {
                position = 2;
            }

            string character = LegacyText.Mid(formatted, position, 1);

            if (character.Length == 0 || !LegacyText.IsAsciiDigit(character[0]))
            {
                // Legacy: Conversions.ToInteger lanza (también con "") y el catch devuelve vacío.
                return string.Empty;
            }

            sum += (character[0] - '0') * weight;
            weight++;

            if (weight == 8)
            {
                weight = 2;
            }

            position--;
        }
        while (position >= 1);

        int result = 11 - (sum % 11);

        return result switch
        {
            11 => "0",
            10 => "K",
            _ => result.ToString(CultureInfo.InvariantCulture),
        };
    }

    /// <summary><c>Class4.RutsinPuntos</c>: quita todos los puntos. Nulo se trata como vacío (el legacy lanzaba).</summary>
    public static string RemoveDots(string? text)
    {
        return string.IsNullOrEmpty(text) ? string.Empty : text.Replace(".", string.Empty, StringComparison.Ordinal);
    }

    /// <summary>
    /// <c>Class4.RutsinFormato</c>: conserva solo dígitos y 'K'/'k' (sin pasar a mayúscula; una 'P' de pasaporte
    /// se pierde).
    /// </summary>
    public static string RemoveFormat(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(text.Length);

        foreach (char c in text)
        {
            if (LegacyText.IsAsciiDigit(c) || c is 'K' or 'k')
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// <c>Class4.RutconFormato</c>: vacío da vacío; si termina en 'P' (pasaporte) o no empieza con un dígito se
    /// devuelve igual. Si no, se rellena con ceros a la izquierda a 12 caracteres (se descarta lo que sobre por la
    /// izquierda), se quitan '.' y '-', se vuelve a rellenar a 12 y se arma <c>NN.NNN.NNN-D</c> con las posiciones
    /// 4-5, 6-8, 9-11 y 12 (dígito en mayúscula). No valida el dígito verificador.
    /// </summary>
    public static string ToLegacyFormat(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        if (LegacyText.Right(text, 1).ToUpperInvariant() == "P")
        {
            return text;
        }

        if (!LegacyText.IsAsciiDigit(text[0]))
        {
            return text;
        }

        string padded = LegacyText.Right("000000000000" + text, 12);
        string stripped = padded.Replace(".", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal);
        stripped = LegacyText.Right("000000000000" + stripped, 12);

        return LegacyText.Mid(stripped, 4, 2) + "." + LegacyText.Mid(stripped, 6, 3) + "." + LegacyText.Mid(stripped, 9, 3)
            + "-" + LegacyText.Mid(stripped, 12, 1).ToUpperInvariant();
    }

    /// <summary>
    /// <c>Class4.SoloNumeros</c>: concatena los dígitos de las posiciones 1..(largo-2) (excluye el dígito verificador
    /// y el guion) y los convierte a entero; una entrada vacía o nula da 0. Si no queda ningún dígito lanza
    /// <see cref="FormatException"/> y un valor mayor que <see cref="int.MaxValue"/> lanza
    /// <see cref="OverflowException"/>, como el legacy.
    /// </summary>
    public static int ExtractNumber(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        var builder = new StringBuilder();

        for (int i = 1; i <= text.Length - 2; i++)
        {
            char c = text[i - 1];

            if (LegacyText.IsAsciiDigit(c))
            {
                builder.Append(c);
            }
        }

        if (builder.Length == 0)
        {
            // Legacy: Conversions.ToInteger("") lanza y SoloNumeros no lo captura.
            throw new FormatException("El texto no contiene dígitos que extraer.");
        }

        return LegacyText.ToInteger(builder.ToString());
    }

    /// <summary>Formato legacy <c>NN.NNN.NNN-D</c> con ceros a la izquierda (el que guarda Neolab).</summary>
    public override string ToString()
    {
        return ToLegacyFormat(Number.ToString("00000000", CultureInfo.InvariantCulture) + CheckDigit);
    }

    /// <summary>Formato compacto sin ceros ni puntos: <c>12345678-5</c>.</summary>
    public string ToCompactString()
    {
        return Number.ToString(CultureInfo.InvariantCulture) + "-" + CheckDigit;
    }

    private static char ComputeCheckDigit(int number)
    {
        string padded = number.ToString("00000000", CultureInfo.InvariantCulture);
        string formatted = padded[..2] + "." + padded[2..5] + "." + padded[5..];

        return CalculateCheckDigit(formatted)[0];
    }
}
