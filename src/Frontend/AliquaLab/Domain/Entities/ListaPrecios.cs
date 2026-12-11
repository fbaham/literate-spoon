using System.Globalization;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Domain.Entities;

/// <summary>
/// Lista de precios (<c>listasL</c>). Una lista con <see cref="Dependencia"/> se puede calcular a partir de otra
/// aplicando uno o dos porcentajes.
/// </summary>
public sealed record ListaPrecios
{
    public int Numero { get; init; }

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Número de la lista base; 0 si no depende de otra.</summary>
    public int Dependencia { get; init; }

    /// <summary>Primer porcentaje, como texto (<c>listasL.primario</c>).</summary>
    public string Primario { get; init; } = string.Empty;

    /// <summary>Segundo porcentaje; vacío equivale a 100.</summary>
    public string Secundario { get; init; } = string.Empty;

    /// <summary>Redondea los precios calculados a la decena.</summary>
    public bool Decenas { get; init; }

    public bool Dual { get; init; }

    /// <summary>Porcentaje escrito con punto o coma decimal; no admite negativos.</summary>
    public static bool TryParsePorcentaje(string? text, out decimal value)
    {
        return decimal.TryParse(
            DecimalLegacy.NormalizeDecimalPoint(text?.Trim()),
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    /// <summary>
    /// Precio de esta lista a partir del precio base, redondeado como el legacy (la mitad hacia arriba, y después a la
    /// decena si corresponde).
    /// </summary>
    public static long CalcularPrecio(long precioBase, decimal primario, decimal secundario, bool decenas)
    {
        var price = Math.Round(precioBase * (primario / 100m) * (secundario / 100m), MidpointRounding.AwayFromZero);

        if (decenas)
        {
            price = Math.Round(price / 10m, MidpointRounding.AwayFromZero) * 10m;
        }

        return (long)price;
    }
}
