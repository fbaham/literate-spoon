using System.Globalization;
using AliquaLab.Domain.Common;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// Edad en años, meses y días calculada con la regla del legacy: si los días salen negativos se presta un mes
/// de 30 días, y si los meses salen negativos se presta un año de 12. No se limita a valores positivos: una fecha de
/// nacimiento futura da componentes negativos, como en el legacy. La fecha actual siempre entra como parámetro.
/// </summary>
public readonly record struct Edad(int Years, int Months, int Days)
{
    /// <summary>Edad entre una fecha de nacimiento y <paramref name="today"/> (regla legacy de 30 días por mes).</summary>
    public static Edad Between(DateOnly birth, DateOnly today)
    {
        return FromParts(birth.Year, birth.Month, birth.Day, today);
    }

    /// <summary>Misma regla pero con año, mes y día de nacimiento sueltos (sin validar que formen una fecha).</summary>
    public static Edad FromParts(int birthYear, int birthMonth, int birthDay, DateOnly today)
    {
        int years = today.Year - birthYear;
        int months = today.Month - birthMonth;
        int days = today.Day - birthDay;

        if (days < 0)
        {
            months--;
            days += 30;
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return new Edad(years, months, days);
    }

    /// <summary>
    /// Texto legible del legacy: años (y meses), o meses (y días), o días, o "Recién nacido". Singular "1 año",
    /// "1 mes", "1 día". Con años no se muestran los días; un valor no positivo en un nivel salta al siguiente.
    /// </summary>
    public string Describe()
    {
        if (Years > 0)
        {
            string text = Quantity(Years, "año", "años");

            return Months > 0 ? text + " y " + Quantity(Months, "mes", "meses") : text;
        }

        if (Months > 0)
        {
            string text = Quantity(Months, "mes", "meses");

            return Days > 0 ? text + " y " + Quantity(Days, "día", "días") : text;
        }

        if (Days > 0)
        {
            return Quantity(Days, "día", "días");
        }

        return "Recién nacido";
    }

    /// <summary>
    /// Días estimados como <c>años*365 + meses*30 + días</c> (regla de <c>DiasCumplidos</c>); lanza
    /// <see cref="OverflowException"/> si desborda.
    /// </summary>
    public int ToLegacyDays()
    {
        return checked((Years * 365) + (Months * 30) + Days);
    }

    public override string ToString()
    {
        return Describe();
    }

    /// <summary>
    /// <c>Class4.edad(fecha)</c>, con <paramref name="birthText"/> como <c>dd-MM-aaaa</c>.
    /// Si no es una fecha reconocible lanza <see cref="FormatException"/>: en el legacy el vacío y "---" estaban
    /// pensados para devolver vacío, pero la condición usa <c>Or</c> sin cortocircuito y evalúa
    /// <c>ToDate</c> igualmente, que lanza; se conserva la excepción. Una fecha posterior a <paramref name="today"/>
    /// da vacío. Luego separa el texto por '-' (día, mes, año; segmentos no numéricos valen 0 y los sobrantes se
    /// ignoran) y si los tres suman 0 da vacío. Usa las partes del texto, no la fecha ya interpretada
    /// (un año de 2 dígitos produce una edad de ~2000 años). La rama "no detallada" del legacy era código muerto.
    /// </summary>
    public static string DescribeFromLegacyText(string? birthText, DateOnly today)
    {
        if (!FechaLegacy.TryParse(birthText, out DateOnly birth))
        {
            throw new FormatException("La fecha de nacimiento no es una fecha válida.");
        }

        if (birth > today)
        {
            return string.Empty;
        }

        string[] segments = birthText!.Split('-');
        int day = SegmentValue(segments, 0);
        int month = SegmentValue(segments, 1);
        int year = SegmentValue(segments, 2);

        if (day + month + year == 0)
        {
            return string.Empty;
        }

        return FromParts(year, month, day, today).Describe();
    }

    /// <summary>
    /// <c>Class4.EdadActual</c>: un texto que no es fecha da vacío; si no, la edad con
    /// <see cref="Describe"/>. No comprueba fechas futuras (dan "Recién nacido" o valores raros).
    /// </summary>
    public static string DescribeCurrent(string? birthText, DateOnly today)
    {
        return FechaLegacy.TryParse(birthText, out DateOnly birth) ? Between(birth, today).Describe() : string.Empty;
    }

    /// <summary>
    /// <c>Class4.EdadActualAA</c>: con fecha de nacimiento válida, la diferencia simple de años calendario (puede ser
    /// negativa y no considera mes ni día). Si no, intenta leer el número inicial de <paramref name="ageText"/> hasta
    /// el primer espacio en las posiciones 2, 3 o 4 (1 a 3 dígitos); si no hay espacio ahí, vacío. Bug legacy
    /// conservado: no distingue la unidad ("3 meses" da "3", "Recién nacido" da vacío).
    /// </summary>
    public static string CurrentYearsText(string? birthText, string? ageText, DateOnly today)
    {
        if (FechaLegacy.TryParse(birthText, out DateOnly birth))
        {
            return (today.Year - birth.Year).ToString(CultureInfo.InvariantCulture);
        }

        if (LegacyText.Mid(ageText, 2, 1) == " ")
        {
            return LegacyText.Mid(ageText, 1, 1);
        }

        if (LegacyText.Mid(ageText, 3, 1) == " ")
        {
            return LegacyText.Mid(ageText, 1, 2);
        }

        if (LegacyText.Mid(ageText, 4, 1) == " ")
        {
            return LegacyText.Mid(ageText, 1, 3);
        }

        return string.Empty;
    }

    /// <summary>
    /// <c>Class4.DiasCumplidos</c>. Con fecha de nacimiento válida arma la edad leyendo el TEXTO por posición
    /// (año = últimos 4 caracteres, mes = posiciones 4-5, día = posiciones 1-2; solo es fiable con
    /// <c>dd-MM-aaaa</c>; un texto aceptado como fecha pero con otra forma, p. ej. <c>5-3-2024</c>, lanza
    /// <see cref="FormatException"/>) y devuelve <see cref="ToLegacyDays"/>. Si no es fecha, usa
    /// <paramref name="ageText"/>: si no es numérico toma sus 3 primeros caracteres; si es numérico devuelve
    /// <c>Round(edad*365)</c> (redondeo al par); si no, -1. Bug legacy conservado: "5 años" da -1 (toma "5 a") pero
    /// "12 años" da 4380 (toma "12 ").
    /// </summary>
    public static int DaysLived(string? birthText, string? ageText, DateOnly today)
    {
        if (FechaLegacy.TryParse(birthText, out _))
        {
            int years = today.Year - LegacyText.ToInteger(LegacyText.Right(birthText, 4));
            int months = today.Month - LegacyText.ToInteger(LegacyText.Mid(birthText, 4, 2));
            int days = today.Day - LegacyText.ToInteger(LegacyText.Left(birthText, 2));

            return new Edad(years, months, days).Normalize().ToLegacyDays();
        }

        string age = ageText ?? string.Empty;

        if (!LegacyText.TryParseNumeric(age, out _))
        {
            age = LegacyText.Mid(age, 1, 3);
        }

        if (LegacyText.TryParseNumeric(age, out double value))
        {
            return checked((int)Math.Round(value * 365.0));
        }

        return -1;
    }

    private Edad Normalize()
    {
        int years = Years;
        int months = Months;
        int days = Days;

        if (days < 0)
        {
            months--;
            days += 30;
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return new Edad(years, months, days);
    }

    private static string Quantity(int amount, string singular, string plural)
    {
        return amount == 1 ? "1 " + singular : amount.ToString(CultureInfo.InvariantCulture) + " " + plural;
    }

    private static int SegmentValue(string[] segments, int index)
    {
        if (index < segments.Length
            && int.TryParse(segments[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            return value;
        }

        return 0;
    }
}
