namespace AliquaLab.Application.Common.Time;

/// <summary>
/// Calendario clínico (America/Santiago). Calcula límites de día seguros ante cambios de horario.
/// </summary>
public sealed class ClinicalCalendar
{
    private readonly TimeZoneInfo _zone;

    public ClinicalCalendar()
        : this(ResolveZone())
    {
    }

    public ClinicalCalendar(TimeZoneInfo zone)
    {
        _zone = zone;
    }

    public TimeZoneInfo Zone => _zone;

    public DateOnly Today(TimeProvider timeProvider)
    {
        return DateOnly.FromDateTime(ToClinicalTime(timeProvider.GetUtcNow()).DateTime);
    }

    public DateTimeOffset ToClinicalTime(DateTimeOffset value)
    {
        return TimeZoneInfo.ConvertTime(value, _zone);
    }

    /// <summary>Primer instante válido del día clínico (si medianoche no existe por adelanto de hora, el primer instante posterior).</summary>
    public DateTimeOffset StartOfDay(DateOnly date)
    {
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        while (_zone.IsInvalidTime(local))
        {
            local = local.AddMinutes(30);
        }

        TimeSpan offset;
        if (_zone.IsAmbiguousTime(local))
        {
            // Se toma la primera ocurrencia (el mayor desfase respecto de UTC).
            offset = _zone.GetAmbiguousTimeOffsets(local).Max();
        }
        else
        {
            offset = _zone.GetUtcOffset(local);
        }

        return new DateTimeOffset(local, offset);
    }

    /// <summary>Fin exclusivo del día clínico: inicio del día siguiente.</summary>
    public DateTimeOffset EndOfDay(DateOnly date)
    {
        return StartOfDay(date.AddDays(1));
    }

    /// <summary>Rango [inicio, fin) del día clínico.</summary>
    public (DateTimeOffset Start, DateTimeOffset EndExclusive) DayRange(DateOnly date)
    {
        return (StartOfDay(date), EndOfDay(date));
    }

    private static TimeZoneInfo ResolveZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Pacific SA Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Santiago");
        }
    }
}
