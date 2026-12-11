using System.Globalization;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// Texto compuesto <c>fh3d</c> de una orden: hora de atención (<c>HHmm</c>), fecha y hora de la toma de muestra
/// (<c>aaaaMMddHHmm</c>) y fecha y hora de la recepción (<c>aaaaMMddHHmm</c>). Los datos antiguos pueden venir
/// incompletos.
/// </summary>
public readonly record struct FechasHorasOrden(string Texto)
{
    private const int TomaStart = 4;
    private const int RecepcionStart = 16;
    private const int Length = 28;

    /// <summary>Fecha y hora de la toma; <c>null</c> si no está registrada o el texto no es válido.</summary>
    public DateTime? TomaDeMuestra =>
        Texto is { Length: >= RecepcionStart }
        && DateTime.TryParseExact(
            Texto.AsSpan(TomaStart, RecepcionStart - TomaStart), "yyyyMMddHHmm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var value)
            ? value
            : null;

    /// <summary>Reemplaza solo la toma de muestra; la hora de atención y la recepción quedan como estaban.</summary>
    public FechasHorasOrden ConTomaDeMuestra(DateTime toma)
    {
        var current = Texto ?? string.Empty;
        var attention = current.Length >= TomaStart ? current[..TomaStart] : current.PadRight(TomaStart);
        var reception = current.Length > RecepcionStart
            ? current[RecepcionStart..Math.Min(current.Length, Length)]
            : string.Empty;

        return new FechasHorasOrden(attention + toma.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture) + reception);
    }

    /// <summary>Reemplaza solo la recepción; si faltan la hora de atención o la toma quedan en blanco.</summary>
    public FechasHorasOrden ConRecepcion(DateTime recepcion)
    {
        var current = Texto ?? string.Empty;
        var previous = current.Length >= RecepcionStart ? current[..RecepcionStart] : current.PadRight(RecepcionStart);

        return new FechasHorasOrden(previous + recepcion.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture));
    }
}
