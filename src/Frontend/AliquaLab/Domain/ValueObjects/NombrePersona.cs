using System.Text;

namespace AliquaLab.Domain.ValueObjects;

/// <summary>
/// Nombre de persona tal como se guarda (texto libre; nulo se normaliza a vacío) con las transformaciones de
/// <c>Class4</c> para mostrarlo y para armar consultas.
/// </summary>
public sealed record NombrePersona
{
    public NombrePersona(string? value)
    {
        Value = value ?? string.Empty;
    }

    public string Value { get; }

    /// <summary>Nombre sin tildes ni eñes (<see cref="ToReadable(string?)"/>).</summary>
    public string ToReadable()
    {
        return ToReadable(Value);
    }

    /// <summary>Nombre con el apóstrofe reemplazado (<see cref="ToFiltered(string?)"/>).</summary>
    public string ToFiltered()
    {
        return ToFiltered(Value);
    }

    /// <summary>
    /// <c>Class4.NombreLegible</c>: reemplaza una a una (solo caracteres precompuestos) Ñ/ñ, Á/á, É/é, Í/í, Ó/ó, Ú/ú
    /// por su letra sin marca y Ü por U. Bug legacy conservado: la "ü" minúscula NO se reemplaza. Nulo se trata
    /// como vacío (el legacy lanzaba).
    /// </summary>
    public static string ToReadable(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(text.Length);

        foreach (char c in text)
        {
            builder.Append(c switch
            {
                'Ñ' => 'N',
                'ñ' => 'n',
                'Á' => 'A',
                'á' => 'a',
                'É' => 'E',
                'é' => 'e',
                'Í' => 'I',
                'í' => 'i',
                'Ó' => 'O',
                'ó' => 'o',
                'Ú' => 'U',
                'ú' => 'u',
                'Ü' => 'U',
                _ => c,
            });
        }

        return builder.ToString();
    }

    /// <summary>
    /// <c>Class4.NombreFiltrado</c>: reemplaza cada apóstrofe (') por '^' (el legacy lo usa para no romper el SQL
    /// armado por concatenación; con consultas parametrizadas no hace falta, pero hay que conservarlo para leer y
    /// escribir los mismos datos). Nulo se trata como vacío.
    /// </summary>
    public static string ToFiltered(string? text)
    {
        return string.IsNullOrEmpty(text) ? string.Empty : text.Replace('\'', '^');
    }

    public override string ToString()
    {
        return Value;
    }
}
