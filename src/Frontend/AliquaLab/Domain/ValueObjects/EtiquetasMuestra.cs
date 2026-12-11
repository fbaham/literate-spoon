using System.Globalization;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>Cómo se arma el código de barras de una muestra (<c>parametrosgloL.contenido</c>).</summary>
public enum ContenidoCodigoBarra
{
    /// <summary>Categoría y número de la orden.</summary>
    Folio = 0,

    /// <summary>Categoría y número interno de la orden.</summary>
    NumeroInterno = 1,

    /// <summary>Categoría, día del año (3 dígitos) y número de la orden.</summary>
    DiaYFolio = 2,
}

/// <summary>
/// Códigos de barras de las muestras de un examen, como los guarda Neolab en <c>etiquetas</c>: hasta cinco bloques de
/// doce caracteres, de los que valen los diez primeros.
/// </summary>
public static class EtiquetasMuestra
{
    public const int Maximo = 5;
    private const int BlockLength = 12;
    private const int CodeLength = 10;

    public static IReadOnlyList<string> Leer(string? texto)
    {
        var value = texto ?? string.Empty;
        var codes = new List<string>(Maximo);

        for (var start = 0; start < value.Length && codes.Count < Maximo; start += BlockLength)
        {
            var code = value.Substring(start, Math.Min(CodeLength, value.Length - start)).Trim();

            // Como el legacy, un bloque vacío termina la lista.
            if (code.Length == 0)
            {
                break;
            }

            codes.Add(code);
        }

        return codes;
    }

    /// <summary>Texto a grabar: los códigos distintos, hasta cinco.</summary>
    public static string Componer(IEnumerable<string> codigos)
    {
        return string.Concat(codigos.Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(Maximo)
            .Select(code => (code.Length > CodeLength ? code[..CodeLength] : code).PadRight(BlockLength)));
    }

    /// <summary>Código de barras de una categoría de muestra.</summary>
    /// <param name="digitos">Largo configurado para la categoría, contando los dos caracteres de esta.</param>
    public static string Codigo(
        string categoria, ContenidoCodigoBarra contenido, int digitos, long folio, long unico, DateOnly fechaAtencion)
    {
        var width = Math.Max(digitos - 2, 1);
        var number = folio.ToString(CultureInfo.InvariantCulture);

        return categoria + contenido switch
        {
            ContenidoCodigoBarra.NumeroInterno => unico.ToString(CultureInfo.InvariantCulture).PadLeft(width, '0'),
            ContenidoCodigoBarra.DiaYFolio => fechaAtencion.DayOfYear.ToString("000", CultureInfo.InvariantCulture)
                + number.PadLeft(3, '0'),
            // Como el legacy, un número más largo que la etiqueta pierde las cifras de la izquierda.
            _ => number.PadLeft(width, '0')[^width..],
        };
    }
}
