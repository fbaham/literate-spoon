using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Features.Intercambios.Dtos;

namespace AliquaLab.Application.Features.Intercambios.Services;

/// <summary>
/// Formato de <c>ordenes.txt</c> de Neolab: por cada orden una línea <c>Ps:</c> (paciente), <c>Os:</c> (índice),
/// <c>Ot:</c> (orden del mes) y una <c>Pt:</c> por examen; los campos terminan en <c>~</c>.
/// </summary>
/// <remarks>
/// Al final de <c>Os:</c> se agregan las numeraciones semanal e interna, que el legacy no exportaba; Neolab ignora los
/// campos sobrantes al importar.
/// </remarks>
public static class TransferenciaArchivo
{
    public const string FileName = "ordenes.txt";

    private const char Separator = '~';
    private const int MaxResults = 100;

    private static readonly string[] PatientFields =
    [
        "id", "cedula", "nombre", "sexo", "fnacimiento", "edad", "elemento11", "elemento12", "elemento13",
        "elemento14", "elemento15", "fingreso",
    ];

    private static readonly string[] IndexFields =
    [
        "diario", "mensual", "anual", "unico", "gdiario", "gmensual", "ganual", "gunico", "externo", "manual", "dd",
        "mm", "aa", "idpaciente", "tabla", "fabsoluta",
    ];

    private static readonly string[] ExtraIndexFields = ["semanal", "gsemanal", "interno", "ss"];

    private static readonly string[] OrderFields =
    [
        "idpaciente", "fatencion", "fh3d", "fecha", "unico", "elemento1", "elemento5", "elemento6", "elemento7",
        "elemento8", "elemento9", "elemento10", "elemento16", "obs", "urgente", "estado", "examenes", "transmitidos",
        "validados", "indiceweb",
    ];

    private static readonly string[] RequestFields =
    [
        "unico", "linea", "examen", "obs", "muestra", "estado", "impreso", "transmitido", "costo", "pago", "forma",
        "prestador", "documento", "fpago", "registro", "alterado", "lineas",
    ];

    private static readonly string[] RequestTail = ["etiquetas", "condicion"];

    /// <summary>Columnas numéricas: vacías se escriben como 0 y al leer deben ser enteros.</summary>
    public static readonly IReadOnlySet<string> NumericFields = new HashSet<string>(StringComparer.Ordinal)
    {
        "diario", "semanal", "mensual", "anual", "unico", "gdiario", "gsemanal", "gmensual", "ganual", "gunico",
        "interno", "externo", "manual", "dd", "mm", "aa", "ss", "fabsoluta", "fatencion", "urgente", "examenes",
        "transmitidos", "validados", "indiceweb", "linea", "impreso", "transmitido", "costo", "pago", "alterado", "lineas",
    };

    public static IReadOnlyList<string> Write(IEnumerable<OrdenTransferida> orders)
    {
        var lines = new List<string>();

        foreach (var order in orders)
        {
            lines.Add(Line("Ps:", order.Paciente, PatientFields));
            lines.Add(Line("Os:", order.Indice, [.. IndexFields, .. ExtraIndexFields]));
            lines.Add(Line("Ot:", order.Orden, OrderFields));

            foreach (var request in order.Peticiones)
            {
                var results = int.TryParse(Value(request, "lineas"), CultureInfo.InvariantCulture, out var count)
                    ? Math.Clamp(count, 0, MaxResults)
                    : 0;

                lines.Add(Line(
                    "Pt:",
                    request,
                    [.. RequestFields, .. Enumerable.Range(1, results).Select(ResultField), .. RequestTail]));
            }
        }

        return lines;
    }

    /// <summary>Lee el archivo completo; una línea mal formada lo rechaza entero.</summary>
    /// <exception cref="ValidationException">El texto no tiene el formato esperado.</exception>
    public static IReadOnlyList<OrdenTransferida> Read(IReadOnlyList<string> lines)
    {
        var orders = new List<OrdenTransferida>();
        Dictionary<string, string>? patient = null;
        Dictionary<string, string>? index = null;
        Dictionary<string, string>? order = null;
        var requests = new List<IReadOnlyDictionary<string, string>>();
        var number = 0;

        void Close()
        {
            if (patient is null && index is null && order is null)
            {
                return;
            }

            if (patient is null || index is null || order is null)
            {
                throw Invalid(number);
            }

            orders.Add(new OrdenTransferida(patient, index, order, requests.ToList()));
            patient = index = order = null;
            requests.Clear();
        }

        foreach (var line in lines)
        {
            number++;

            if (line.Length == 0)
            {
                continue;
            }

            // Cada campo termina en el separador: el último trozo siempre queda vacío.
            if (line.Length <= 3 || line[^1] != Separator)
            {
                throw Invalid(number);
            }

            var values = line[3..^1].Split(Separator);

            switch (line[..3])
            {
                case "Ps:":
                    Close();
                    patient = Fields(values, PatientFields, number);
                    break;
                case "Os:" when patient is not null && index is null:
                    index = Fields(values, IndexFields, number);

                    for (var i = 0; i < ExtraIndexFields.Length; i++)
                    {
                        var position = IndexFields.Length + i;
                        index[ExtraIndexFields[i]] = position < values.Length ? values[position] : "0";
                        EnsureNumber(ExtraIndexFields[i], index[ExtraIndexFields[i]], number);
                    }

                    break;
                case "Ot:" when index is not null && order is null:
                    order = Fields(values, OrderFields, number);
                    break;
                case "Pt:" when order is not null:
                    requests.Add(Request(values, number));
                    break;
                default:
                    throw Invalid(number);
            }
        }

        Close();

        return orders;
    }

    private static string ResultField(int number)
    {
        return "resultado" + number.ToString(CultureInfo.InvariantCulture);
    }

    private static string Value(IReadOnlyDictionary<string, string> row, string field)
    {
        return row.TryGetValue(field, out var value) ? value : string.Empty;
    }

    private static string Line(string prefix, IReadOnlyDictionary<string, string> row, IReadOnlyList<string> fields)
    {
        var values = fields.Select(field =>
        {
            var value = Value(row, field);

            if (value.AsSpan().IndexOfAny(Separator, '\r', '\n') >= 0)
            {
                throw new ConflictException(
                    $"El campo \"{field}\" de una orden contiene '~' o saltos de línea y no se puede exportar "
                    + $"(registro interno {Value(row, "unico")}).");
            }

            return value.Length == 0 && NumericFields.Contains(field) ? "0" : value;
        });

        return prefix + string.Join(Separator, values) + Separator;
    }

    private static Dictionary<string, string> Fields(string[] values, string[] fields, int line)
    {
        if (values.Length < fields.Length)
        {
            throw Invalid(line);
        }

        var row = new Dictionary<string, string>(StringComparer.Ordinal);

        for (var i = 0; i < fields.Length; i++)
        {
            EnsureNumber(fields[i], values[i], line);
            row[fields[i]] = values[i];
        }

        return row;
    }

    private static Dictionary<string, string> Request(string[] values, int line)
    {
        var row = Fields(values, RequestFields, line);
        var results = int.TryParse(row["lineas"], CultureInfo.InvariantCulture, out var count) ? count : 0;

        if (results is < 0 or > MaxResults || values.Length < RequestFields.Length + results + RequestTail.Length)
        {
            throw Invalid(line);
        }

        for (var i = 0; i < results; i++)
        {
            row[ResultField(i + 1)] = values[RequestFields.Length + i];
        }

        for (var i = 0; i < RequestTail.Length; i++)
        {
            row[RequestTail[i]] = values[RequestFields.Length + results + i];
        }

        return row;
    }

    private static void EnsureNumber(string field, string value, int line)
    {
        if (NumericFields.Contains(field) && value.Length > 0
            && !long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
        {
            throw Invalid(line);
        }
    }

    private static ValidationException Invalid(int line)
    {
        // Sin el contenido de la línea: trae datos de pacientes.
        return new ValidationException(
            [new ValidationError(FileName, $"El archivo no es válido en la línea {line}.")]);
    }
}
