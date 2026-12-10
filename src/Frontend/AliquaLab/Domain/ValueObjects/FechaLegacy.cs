using System.Globalization;
using AliquaLab.Domain.Common;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// Conversión entre los formatos de texto de fecha y hora del legacy (<c>Class4</c>) y
/// <see cref="DateOnly"/>/<see cref="TimeOnly"/>. Las funciones de texto a texto conservan la semántica
/// exacta del legacy (posiciones de base 1, sin validar); las tipadas validan.
/// </summary>
public static class FechaLegacy
{
    private static readonly char[] DateSeparators = ['-', '.', '/'];

    /// <summary>
    /// Interpreta <c>dd-MM-aaaa</c>, <c>dd.MM.aaaa</c> o <c>dd/MM/aaaa</c> (día y mes de 1 o 2 dígitos, año de
    /// 4 dígitos, un solo tipo de separador). El legacy usaba <c>IsDate/ToDate</c> con la cultura del sistema;
    /// aquí el reconocimiento es independiente de la cultura y más estricto (no admite año de 2 dígitos ni hora).
    /// </summary>
    public static bool TryParse(string? text, out DateOnly date)
    {
        date = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string trimmed = text.Trim();
        int separatorIndex = trimmed.IndexOfAny(DateSeparators);

        if (separatorIndex < 0)
        {
            return false;
        }

        string[] parts = trimmed.Split(trimmed[separatorIndex]);

        if (parts.Length != 3
            || parts[0].Length is < 1 or > 2
            || parts[1].Length is < 1 or > 2
            || parts[2].Length != 4
            || !LegacyText.AllAsciiDigits(parts[0])
            || !LegacyText.AllAsciiDigits(parts[1])
            || !LegacyText.AllAsciiDigits(parts[2]))
        {
            return false;
        }

        int day = int.Parse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture);
        int month = int.Parse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture);
        int year = int.Parse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture);

        return TryCreate(year, month, day, out date);
    }

    /// <summary>Texto <c>dd-MM-aaaa</c> (el formato de fecha guardado en las tablas).</summary>
    public static string ToDashedText(DateOnly date)
    {
        return date.ToString("dd'-'MM'-'yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>Texto <c>dd.MM.aaaa</c> (el formato legible en pantalla).</summary>
    public static string ToReadable(DateOnly date)
    {
        return date.ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>Texto <c>dd.MM.aaaa  HH:mm</c> (dos espacios entre fecha y hora, como el legacy).</summary>
    public static string ToReadable(DateOnly date, TimeOnly time)
    {
        return ToReadable(date) + "  " + time.ToString("HH':'mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// <c>Class4.FechaconFormato</c>: vacío da vacío; si no, toma los primeros 10 caracteres (rellenando con '0') y
    /// arma <c>pos1-2 "-" pos3-4 "-" pos5-8</c>, esperando <c>ddMMaaaa</c> sin separadores. Bug legacy conservado: el
    /// filtro que dejaba solo dígitos se calcula y se descarta, así que un texto que ya trae separadores
    /// (<c>15-03-2024</c>) sale corrupto (<c>15--0-3-20</c>).
    /// </summary>
    public static string FormatCompact(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string padded = LegacyText.Left(text + "0000000000", 10);

        return LegacyText.Mid(padded, 1, 2) + "-" + LegacyText.Mid(padded, 3, 2) + "-" + LegacyText.Mid(padded, 5, 4);
    }

    /// <summary>Interpreta <c>ddMMaaaa</c> (8 dígitos, sin separadores) validando la fecha.</summary>
    public static bool TryParseCompact(string? text, out DateOnly date)
    {
        date = default;

        if (text is not { Length: 8 } || !LegacyText.AllAsciiDigits(text))
        {
            return false;
        }

        return TryCreate(
            int.Parse(text.AsSpan(4, 4), NumberStyles.None, CultureInfo.InvariantCulture),
            int.Parse(text.AsSpan(2, 2), NumberStyles.None, CultureInfo.InvariantCulture),
            int.Parse(text.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture),
            out date);
    }

    /// <summary>Texto <c>ddMMaaaa</c> (entrada de <see cref="FormatCompact"/>).</summary>
    public static string ToCompact(DateOnly date)
    {
        return date.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// <c>Class4.FechaCompleta</c>: cada parte vacía vale "0"; se formatea día y mes con 2 dígitos y año con 4,
    /// sin validar la fecha (<c>"5","3","24"</c> da <c>05-03-0024</c>; <c>"0","0","0"</c> da <c>00-00-0000</c>).
    /// Una parte no entera lanza <see cref="FormatException"/> (el legacy lanzaba <c>InvalidCastException</c>).
    /// </summary>
    public static string FromParts(string? day, string? month, string? year)
    {
        int d = LegacyText.ToInteger(day);
        int m = LegacyText.ToInteger(month);
        int y = LegacyText.ToInteger(year);

        return d.ToString("00", CultureInfo.InvariantCulture) + "-" + m.ToString("00", CultureInfo.InvariantCulture)
            + "-" + y.ToString("0000", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// <c>Class4.FechaLarga</c>: de <c>dd-MM-aa</c> a <c>dd.MM.20aa</c> usando posiciones 1-2, 4-5 y 7-8. Bug
    /// legacy conservado: el siglo "20" está fijo; con un año de 4 dígitos (<c>15-03-2024</c>) da <c>15.03.2020</c>.
    /// </summary>
    public static string ToLongDate(string? text)
    {
        return LegacyText.Mid(text, 1, 2) + "." + LegacyText.Mid(text, 4, 2) + ".20" + LegacyText.Mid(text, 7, 2);
    }

    /// <summary><c>Class4.FAbsolutaF</c>: <c>año*10000 + mes*100 + día</c> (20240315).</summary>
    public static int ToAbsoluteDate(DateOnly date)
    {
        return (date.Year * 10000) + (date.Month * 100) + date.Day;
    }

    /// <summary>
    /// <c>Class4.FAbsoluta</c>: lo que no se reconoce como fecha da 0 (también vacío o nulo); si no, el entero
    /// <c>aaaaMMdd</c>.
    /// </summary>
    public static int ToAbsoluteDate(string? text)
    {
        return TryParse(text, out DateOnly date) ? ToAbsoluteDate(date) : 0;
    }

    /// <summary>Inversa de <see cref="ToAbsoluteDate(DateOnly)"/>; falla si no es una fecha real.</summary>
    public static bool TryParseAbsoluteDate(int value, out DateOnly date)
    {
        date = default;

        if (value <= 0)
        {
            return false;
        }

        return TryCreate(value / 10000, (value / 100) % 100, value % 100, out date);
    }

    /// <summary>
    /// <c>Class4.HAbsoluta</c>: devuelve siempre 1200 sin mirar la entrada (rutina sin implementar en el legacy).
    /// </summary>
    public static int LegacyAbsoluteTime(string? text)
    {
        return 1200;
    }

    /// <summary>Hora como entero <c>HHmm</c> (1530 para 15:30).</summary>
    public static int ToAbsoluteTime(TimeOnly time)
    {
        return (time.Hour * 100) + time.Minute;
    }

    /// <summary>Inversa de <see cref="ToAbsoluteTime"/>; falla si no es una hora real.</summary>
    public static bool TryParseAbsoluteTime(int value, out TimeOnly time)
    {
        time = default;

        if (value is < 0 or > 2359 || value % 100 > 59)
        {
            return false;
        }

        time = new TimeOnly(value / 100, value % 100);
        return true;
    }

    /// <summary>Texto <c>aaaaMMdd</c> (8 dígitos) que el legacy usa como fecha absoluta.</summary>
    public static string ToAbsoluteDateText(DateOnly date)
    {
        return date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    }

    /// <summary>Texto <c>aaaaMMddHHmm</c> (12 dígitos) que el legacy usa como fecha y hora absolutas.</summary>
    public static string ToAbsoluteStampText(DateOnly date, TimeOnly time)
    {
        return ToAbsoluteDateText(date) + time.ToString("HHmm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Interpreta <c>aaaaMMdd</c> (8 dígitos; <paramref name="time"/> queda nulo) o <c>aaaaMMddHHmm</c> (12 dígitos).
    /// </summary>
    public static bool TryParseAbsoluteText(string? text, out DateOnly date, out TimeOnly? time)
    {
        date = default;
        time = null;

        if (text is not ({ Length: 8 } or { Length: 12 }) || !LegacyText.AllAsciiDigits(text))
        {
            return false;
        }

        if (!TryCreate(
            int.Parse(text.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture),
            int.Parse(text.AsSpan(4, 2), NumberStyles.None, CultureInfo.InvariantCulture),
            int.Parse(text.AsSpan(6, 2), NumberStyles.None, CultureInfo.InvariantCulture),
            out date))
        {
            return false;
        }

        if (text.Length == 12)
        {
            int hour = int.Parse(text.AsSpan(8, 2), NumberStyles.None, CultureInfo.InvariantCulture);
            int minute = int.Parse(text.AsSpan(10, 2), NumberStyles.None, CultureInfo.InvariantCulture);

            if (hour > 23 || minute > 59)
            {
                date = default;
                return false;
            }

            time = new TimeOnly(hour, minute);
        }

        return true;
    }

    /// <summary>
    /// <c>Class4.FechaLegible</c>: vacío, nulo o "0" da vacío; 8 caracteres (<c>aaaaMMdd</c>) da <c>dd.MM.aaaa</c>;
    /// 12 (<c>aaaaMMddHHmm</c>) da <c>dd.MM.aaaa  HH:mm</c>; cualquier otro largo devuelve <c>null</c> (el legacy
    /// devolvía <c>default(string)</c>). No valida que sean dígitos ni una fecha real.
    /// </summary>
    public static string? ToReadable(string? text)
    {
        if (string.IsNullOrEmpty(text) || text == "0")
        {
            return string.Empty;
        }

        if (text.Length == 8)
        {
            return LegacyText.Mid(text, 7, 2) + "." + LegacyText.Mid(text, 5, 2) + "." + LegacyText.Mid(text, 1, 4);
        }

        if (text.Length == 12)
        {
            return LegacyText.Mid(text, 7, 2) + "." + LegacyText.Mid(text, 5, 2) + "." + LegacyText.Mid(text, 1, 4)
                + "  " + LegacyText.Mid(text, 9, 2) + ":" + LegacyText.Mid(text, 11, 2);
        }

        return null;
    }

    /// <summary>
    /// <c>Class4.HoraLegible</c>: <c>HHmm</c> a <c>HH:mm</c> por posiciones (1-2 y 3-4), sin validar; vacío da ":".
    /// </summary>
    public static string ToReadableTime(string? text)
    {
        return LegacyText.Mid(text, 1, 2) + ":" + LegacyText.Mid(text, 3, 2);
    }

    /// <summary>Texto <c>HH:mm</c>.</summary>
    public static string ToReadableTime(TimeOnly time)
    {
        return time.ToString("HH':'mm", CultureInfo.InvariantCulture);
    }

    /// <summary>Interpreta <c>HHmm</c> (4 dígitos) validando la hora.</summary>
    public static bool TryParseTime(string? text, out TimeOnly time)
    {
        time = default;

        if (text is not { Length: 4 } || !LegacyText.AllAsciiDigits(text))
        {
            return false;
        }

        return TryParseAbsoluteTime(int.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture), out time);
    }

    /// <summary><c>Class4.NumeroDeDiaDe</c>: día del año con 3 dígitos (<c>"001"</c>..<c>"366"</c>).</summary>
    public static string DayOfYearText(DateOnly date)
    {
        return date.DayOfYear.ToString("000", CultureInfo.InvariantCulture);
    }

    /// <summary><c>Class4.DiaDeSemanaDe</c>: "1" lunes a "7" domingo (el domingo de .NET, 0, pasa a "7").</summary>
    public static string IsoDayOfWeekText(DateOnly date)
    {
        int dayOfWeek = (int)date.DayOfWeek;

        return dayOfWeek > 0 ? dayOfWeek.ToString(CultureInfo.InvariantCulture) : "7";
    }

    /// <summary>
    /// <c>Class4.SemanaDe</c>. No es semana ISO: la semana 1 son los días anteriores al primer lunes del año;
    /// desde el primer lunes la semana es <c>(díaDelAño - díaDelPrimerLunes) / 7 + 2</c>. Bug legacy conservado:
    /// si el 1 de enero es lunes no existe la semana 1 y el año parte en la 2; un año bisiesto puede llegar a la 54.
    /// </summary>
    public static int WeekOf(DateOnly date)
    {
        int jan1DayOfWeek = (int)new DateOnly(date.Year, 1, 1).DayOfWeek;
        int firstMondayDay = 1 + ((((int)DayOfWeek.Monday - jan1DayOfWeek) + 7) % 7);
        int offset = date.DayOfYear - firstMondayDay;

        return offset < 0 ? 1 : (offset / 7) + 2;
    }

    private static bool TryCreate(int year, int month, int day, out DateOnly date)
    {
        date = default;

        if (year < 1 || year > 9999 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            return false;
        }

        date = new DateOnly(year, month, day);
        return true;
    }
}
