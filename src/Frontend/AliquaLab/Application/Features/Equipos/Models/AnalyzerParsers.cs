using System.Globalization;
using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Features.Equipos.Models;

/// <summary>Dato leído de una trama.</summary>
/// <param name="Item">Identificador con que se busca el mapeo (<c>idtec</c>).</param>
/// <param name="Linea">Línea del mapeo, cuando la lectura ya la determina (Advia 560).</param>
/// <param name="Categoria">Identificador de tubo que además debe coincidir (Vitros 250).</param>
public sealed record ValorLeido(string Item, string Valor, int? Linea = null, string? Categoria = null);

/// <summary>Muestra de paciente leída de una trama.</summary>
public sealed record MuestraLeida(string Orden, IReadOnlyList<ValorLeido> Valores);

public sealed record Lectura(IReadOnlyList<MuestraLeida> Muestras, IReadOnlyList<string> Avisos);

/// <summary>
/// Interpretación de tramas, portada de <c>Capturar*</c> en <c>Menu82_ComunicacionEquipos</c>. Solo los cuatro equipos
/// que el legacy incorpora. A diferencia del legacy, un dato truncado o no encontrado se informa y no se carga, y
/// los controles de calidad se omiten.
/// </summary>
public static class AnalyzerParsers
{
    public const string Bf6800 = "BF-68";
    public const string Advia560 = "Ad560";
    public const string H9 = "H9";
    public const string Vitros250 = "Vs250";

    public static bool IsSupported(string code) => code is Bf6800 or Advia560 or H9 or Vitros250;

    /// <param name="code">Sigla del analizador.</param>
    /// <param name="rows">Filas del registro seleccionadas, en orden.</param>
    public static Lectura Parse(
        string code, IReadOnlyList<string> rows, InstanciaEquipo instance, IReadOnlyList<MapeoEquipo> mappings,
        bool compactDate)
    {
        var samples = new List<MuestraLeida>();
        var notes = new List<string>();

        switch (code)
        {
            case Bf6800:
                foreach (var message in string.Concat(rows).Split('\u0004'))
                {
                    ReadBf6800(message, instance, samples, notes);
                }

                break;
            case Advia560:
                foreach (var message in string.Concat(rows).Split('\u0004'))
                {
                    ReadAdvia560(message, instance, mappings, samples, notes);
                }

                break;
            case H9:
                foreach (var message in string.Concat(rows).Split('\u0003', StringSplitOptions.RemoveEmptyEntries))
                {
                    ReadH9(message, instance, compactDate, samples, notes);
                }

                break;
            case Vitros250:
                foreach (var message in JoinVitros(rows).Split('\\', StringSplitOptions.RemoveEmptyEntries))
                {
                    ReadVitros(message, instance, samples, notes);
                }

                break;
            default:
                notes.Add("El sistema no tiene un intérprete para este analizador; no se carga nada.");
                break;
        }

        return new Lectura(samples, notes.Distinct().ToList());
    }

    private static void ReadBf6800(
        string text, InstanciaEquipo instance, List<MuestraLeida> samples, List<string> notes)
    {
        var header = text.IndexOf("MSH", StringComparison.Ordinal);

        if (header < 0)
        {
            return;
        }

        var result = text.IndexOf("ORU^R01", header, StringComparison.Ordinal);
        var control = text.IndexOf("OUL^R21", header, StringComparison.Ordinal);

        if (control >= 0 && (result < 0 || control < result))
        {
            notes.Add(ControlNote);
            return;
        }

        var obr = result < 0 ? -1 : text.IndexOf("OBR", result, StringComparison.Ordinal);

        // Posiciones base 1, como en el legacy.
        var i = obr + 1 + 5;

        if (obr < 0 || !SkipTo(text, ref i, '|'))
        {
            notes.Add(IncompleteNote);
            return;
        }

        i++;

        if (!ReadUntil(text, ref i, '|', out var id))
        {
            notes.Add(IncompleteNote);
            return;
        }

        if (IsControl(id, instance, "01", "02", "03"))
        {
            notes.Add(ControlNote);
            return;
        }

        var count = IndexOf(text, "Count Results", i);

        if (count == 0)
        {
            notes.Add(IncompleteNote);
            return;
        }

        i = count + 16;
        var values = new List<ValorLeido>();

        while (IndexOf(text, "^V_", i) is var mark and > 0)
        {
            i = mark + 3;

            if (!ReadUntil(text, ref i, '|', out var item))
            {
                notes.Add(IncompleteNote);
                break;
            }

            i += 2;

            if (!ReadUntil(text, ref i, '|', out var value))
            {
                notes.Add($"El dato \"{item}\" llegó incompleto y no se carga.");
                break;
            }

            values.Add(new ValorLeido(item, value));
            i++;
        }

        samples.Add(new MuestraLeida(Right(id, instance.DigitosOrden), values));
    }

    private static void ReadAdvia560(
        string text, InstanciaEquipo instance, IReadOnlyList<MapeoEquipo> mappings, List<MuestraLeida> samples,
        List<string> notes)
    {
        var mark = IndexOf(text, "Sample ID:", 10);

        if (mark == 0)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                notes.Add(IncompleteNote);
            }

            return;
        }

        var i = mark + 11;

        if (!ReadUntil(text, ref i, '~', out var id))
        {
            notes.Add(IncompleteNote);
            return;
        }

        if (IsControl(id, instance, "01", "02", "03", "QC_"))
        {
            notes.Add(ControlNote);
            return;
        }

        var values = new List<ValorLeido>();

        // El legacy recorre todas las líneas (también las inactivas) avanzando siempre hacia adelante.
        foreach (var mapping in mappings.OrderBy(m => m.Linea))
        {
            var item = mapping.IdTecnica;

            if (item.Length == 0)
            {
                continue;
            }

            var found = IndexOf(text, item, i);

            if (found == 0)
            {
                notes.Add($"No se encontró \"{item}\" en la trama; desde ese dato no se carga nada.");
                break;
            }

            i = found;

            if (!mapping.Habilitado)
            {
                continue;
            }

            i += item.Length + 1;

            if (!SkipTo(text, ref i, '|'))
            {
                notes.Add($"El dato \"{item}\" llegó incompleto y no se carga.");
                break;
            }

            i++;

            if (!ReadUntil(text, ref i, '|', out var value))
            {
                notes.Add($"El dato \"{item}\" llegó incompleto y no se carga.");
                break;
            }

            values.Add(new ValorLeido(item, value, mapping.Linea));
        }

        samples.Add(new MuestraLeida(Right(id, instance.DigitosOrden), values));
    }

    private static void ReadH9(
        string text, InstanciaEquipo instance, bool compactDate, List<MuestraLeida> samples, List<string> notes)
    {
        var kind = Mid(text, 2, 1);

        if (kind == "Q")
        {
            notes.Add(ControlNote);
            return;
        }

        if (kind != "S")
        {
            return;
        }

        var tagged = Mid(text, 11, instance.DigitosOrden + 2);

        if (tagged.StartsWith("01", StringComparison.Ordinal) || tagged.StartsWith("02", StringComparison.Ordinal))
        {
            notes.Add(ControlNote);
            return;
        }

        var start = compactDate ? 144 : 142;

        if (text.Length < start + 3)
        {
            notes.Add(IncompleteNote);
            return;
        }

        var value = Mid(text, start, 4);

        if (value.StartsWith('0'))
        {
            value = value[1..];
        }

        samples.Add(new MuestraLeida(Mid(text, 13, instance.DigitosOrden), [new ValorLeido("HBA1C", value)]));
    }

    /// <summary>Une las filas de datos (4.º carácter "D") y separa los registros en las de fin ("Z").</summary>
    private static string JoinVitros(IReadOnlyList<string> rows)
    {
        var joined = new System.Text.StringBuilder();

        foreach (var row in rows)
        {
            var kind = Mid(row, 4, 1);

            if (kind == "D" && row.Length >= 5)
            {
                joined.Append(Mid(row, 5, row.Length - 5));
            }
            else if (kind == "Z")
            {
                joined.Append('\\');
            }
        }

        return joined.ToString();
    }

    private static void ReadVitros(
        string message, InstanciaEquipo instance, List<MuestraLeida> samples, List<string> notes)
    {
        // De cada "##" el legacy quita un "#".
        var clean = new System.Text.StringBuilder(message.Length);

        for (var n = 1; n <= message.Length; n++)
        {
            if (Mid(message, n, 2) != "##")
            {
                clean.Append(message[n - 1]);
            }
        }

        var text = clean.ToString();
        var id = Mid(text, 26, 15).Trim();
        var digits = instance.DigitosOrden;
        string category;

        if (id.Length == digits + 2)
        {
            category = id[..2];
            id = id[2..];
        }
        else if (id.Length < digits + 2)
        {
            category = "20";
        }
        else
        {
            notes.Add("Una muestra trae un identificador más largo que lo configurado; no se carga.");
            return;
        }

        var values = new List<ValorLeido>();

        for (var i = 50; i < text.Length; i++)
        {
            var item = ((int)text[i - 1]).ToString(CultureInfo.InvariantCulture);
            var end = text.IndexOf('}', i - 1) + 1;

            if (i + 9 > text.Length || end == 0)
            {
                notes.Add($"El dato \"{item}\" llegó incompleto y no se carga.");
                break;
            }

            var value = Mid(text, i + 1, 9).Trim();

            if (value.EndsWith('.'))
            {
                value = value[..^1];
            }

            if (value.StartsWith('.'))
            {
                value = "0" + value;
            }

            values.Add(new ValorLeido(item, value, Categoria: category));
            i = end;
        }

        samples.Add(new MuestraLeida(id, values));
    }

    private const string ControlNote = "Hay controles de calidad en la selección: no se incorporan desde esta ventana.";

    private const string IncompleteNote = "Hay una trama incompleta o no reconocida que no se carga.";

    private static bool IsControl(string id, InstanciaEquipo instance, params string[] prefixes)
    {
        string[] controls = [instance.Control1, instance.Control2, instance.Control3];

        return controls.Any(c => c.Length > 0 && string.Equals(c, id, StringComparison.Ordinal))
            || prefixes.Any(p => id.StartsWith(p, StringComparison.Ordinal));
    }

    /// <summary><c>Strings.Mid</c>: base 1; fuera de rango devuelve vacío.</summary>
    internal static string Mid(string text, int start, int length)
    {
        return start < 1 || start > text.Length || length <= 0
            ? string.Empty
            : text.Substring(start - 1, Math.Min(length, text.Length - start + 1));
    }

    private static string Right(string text, int length)
    {
        return length <= 0 ? string.Empty : text.Length <= length ? text : text[^length..];
    }

    /// <summary>Posición base 1 desde <paramref name="start"/> (base 1), o 0.</summary>
    private static int IndexOf(string text, string value, int start)
    {
        return start > text.Length ? 0 : text.IndexOf(value, start - 1, StringComparison.Ordinal) + 1;
    }

    private static bool SkipTo(string text, ref int position, char delimiter)
    {
        var found = IndexOf(text, delimiter.ToString(), position);

        if (found == 0)
        {
            return false;
        }

        position = found;
        return true;
    }

    /// <summary>Lee hasta el delimitador; falla si no está (dato truncado).</summary>
    private static bool ReadUntil(string text, ref int position, char delimiter, out string value)
    {
        var start = position;

        if (!SkipTo(text, ref position, delimiter))
        {
            value = string.Empty;
            return false;
        }

        value = text[(start - 1)..(position - 1)];
        return true;
    }
}
