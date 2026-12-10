namespace AliquaLab.Domain.ValueObjects;

/// <summary>Normalización de números escritos como texto en el legacy (<c>Class4.PuntoDe</c>).</summary>
public static class DecimalLegacy
{
    /// <summary>
    /// <c>Class4.PuntoDe</c>: reemplaza cada coma por punto y, si el resultado empieza con '.', antepone "0"
    /// (<c>",5"</c> da <c>"0.5"</c>). No valida que sea un número ni toca los demás puntos. Nulo o vacío da vacío
    /// (el legacy lanzaba con nulo).
    /// </summary>
    public static string NormalizeDecimalPoint(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string result = text.Replace(',', '.');

        return result[0] == '.' ? "0" + result : result;
    }
}
