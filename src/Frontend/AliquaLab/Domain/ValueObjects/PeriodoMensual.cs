using System.Globalization;
using AliquaLab.Domain.Common;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// Período año-mes. Es la unidad de las tablas mensuales del legacy (<c>ordenesLAAAAMM</c>, etc.).
/// <c>default(PeriodoMensual)</c> no es un período válido.
/// </summary>
public readonly record struct PeriodoMensual : IComparable<PeriodoMensual>
{
    /// <summary>Menor año admitido (el sufijo de tabla usa 4 dígitos).</summary>
    public const int MinYear = 1;

    /// <summary>Mayor año admitido (el sufijo de tabla usa 4 dígitos).</summary>
    public const int MaxYear = 9999;

    public PeriodoMensual(int year, int month)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, MinYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, MaxYear);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);

        Year = year;
        Month = month;
    }

    public int Year { get; }

    public int Month { get; }

    /// <summary>Primer día del mes.</summary>
    public DateOnly FirstDay => new(Year, Month, 1);

    /// <summary>Último día del mes.</summary>
    public DateOnly LastDay => new(Year, Month, DateTime.DaysInMonth(Year, Month));

    /// <summary>Período al que pertenece la fecha.</summary>
    public static PeriodoMensual From(DateOnly date)
    {
        return new PeriodoMensual(date.Year, date.Month);
    }

    /// <summary>Interpreta un sufijo de tabla <c>AAAAMM</c> (exactamente seis dígitos, mes 01..12).</summary>
    public static bool TryParseTableSuffix(string? suffix, out PeriodoMensual period)
    {
        period = default;

        if (suffix is not { Length: 6 } || !LegacyText.AllAsciiDigits(suffix))
        {
            return false;
        }

        int year = int.Parse(suffix.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture);
        int month = int.Parse(suffix.AsSpan(4, 2), NumberStyles.None, CultureInfo.InvariantCulture);

        if (year < MinYear || month is < 1 or > 12)
        {
            return false;
        }

        period = new PeriodoMensual(year, month);
        return true;
    }

    /// <summary>Sufijo de las tablas mensuales: <c>AAAAMM</c> (p. ej. <c>202403</c>).</summary>
    public string ToTableSuffix()
    {
        return Year.ToString("0000", CultureInfo.InvariantCulture) + Month.ToString("00", CultureInfo.InvariantCulture);
    }

    /// <summary>Período siguiente. Lanza <see cref="ArgumentOutOfRangeException"/> si excede el año 9999.</summary>
    public PeriodoMensual Next()
    {
        return AddMonths(1);
    }

    /// <summary>Período anterior. Lanza <see cref="ArgumentOutOfRangeException"/> si baja del año 1.</summary>
    public PeriodoMensual Previous()
    {
        return AddMonths(-1);
    }

    /// <summary>Desplaza el período en meses (negativo retrocede).</summary>
    public PeriodoMensual AddMonths(int months)
    {
        long index = ((long)Year * 12) + (Month - 1) + months;
        long year = Math.DivRem(index, 12, out long monthIndex);

        if (year is < MinYear or > MaxYear)
        {
            throw new ArgumentOutOfRangeException(nameof(months), "El período resultante queda fuera del rango admitido.");
        }

        return new PeriodoMensual((int)year, (int)monthIndex + 1);
    }

    /// <summary>
    /// Períodos desde <paramref name="from"/> hasta <paramref name="to"/>, ambos inclusive y en orden ascendente.
    /// Lanza <see cref="ArgumentException"/> si <paramref name="from"/> es posterior a <paramref name="to"/>.
    /// </summary>
    public static IReadOnlyList<PeriodoMensual> Range(PeriodoMensual from, PeriodoMensual to)
    {
        if (from > to)
        {
            throw new ArgumentException("El período inicial no puede ser posterior al final.", nameof(from));
        }

        int count = ((to.Year - from.Year) * 12) + (to.Month - from.Month) + 1;
        var periods = new List<PeriodoMensual>(count);
        PeriodoMensual current = from;

        for (int i = 0; i < count; i++)
        {
            periods.Add(current);

            if (i < count - 1)
            {
                current = current.Next();
            }
        }

        return periods;
    }

    /// <summary>
    /// Puerto de <c>Class4.mensual(fecha)</c>. OJO: no es <c>AAAAMM</c>; es un código de 4 dígitos "revuelto"
    /// (9999 - (últimos 2 dígitos de mes*(año-2000) concatenados con mes+(año-2000)), rotado según el mes).
    /// Ninguna parte del legacy lo invoca; se conserva por compatibilidad. Para años anteriores a 2000 los
    /// valores negativos dan resultados raros que se reproducen tal cual.
    /// </summary>
    public string ToLegacyCode()
    {
        int month = Month;
        int shiftedYear = Year - 2000;

        string product = checked(month * shiftedYear).ToString(CultureInfo.InvariantCulture);
        int tail = LegacyText.ToInteger(LegacyText.Right(product, 2));
        string text = checked(9999 - ((tail * 100) + (month + shiftedYear))).ToString("0000", CultureInfo.InvariantCulture);

        return (month % 4) switch
        {
            2 => LegacyText.Right(text, 3) + LegacyText.Left(text, 1),
            3 => LegacyText.Right(text, 2) + LegacyText.Left(text, 2),
            0 => LegacyText.Right(text, 1) + LegacyText.Left(text, 3),
            _ => text,
        };
    }

    public int CompareTo(PeriodoMensual other)
    {
        int byYear = Year.CompareTo(other.Year);

        return byYear != 0 ? byYear : Month.CompareTo(other.Month);
    }

    public static bool operator <(PeriodoMensual left, PeriodoMensual right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator <=(PeriodoMensual left, PeriodoMensual right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >(PeriodoMensual left, PeriodoMensual right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator >=(PeriodoMensual left, PeriodoMensual right)
    {
        return left.CompareTo(right) >= 0;
    }

    public override string ToString()
    {
        return ToTableSuffix();
    }
}
