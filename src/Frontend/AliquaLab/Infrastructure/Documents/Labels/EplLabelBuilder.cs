using System.Globalization;
using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Documents.Labels;

/// <summary>
/// Convierte el formato de etiquetas (<c>elementosinfL</c>, sección B) y los datos en comandos EPL2, como el legacy
/// (<c>Menu23_Atencion</c>): <c>N</c>, un <c>B</c> para el código de barras, un <c>A</c> por texto y <c>P</c>.
/// Cada comando termina en salto de línea, así que ningún dato puede contener uno ni cerrar las comillas.
/// </summary>
internal static class EplLabelBuilder
{
    private const int BarcodeNumber = 0;
    private const int MaxCopies = 99;

    /// <summary>Orden en que el legacy emite los textos.</summary>
    private static readonly LabelField[] FieldOrder =
    [
        LabelField.Procedencia, LabelField.Elemento5, LabelField.Sexo, LabelField.Edad, LabelField.Fecha,
        LabelField.Folio, LabelField.NombrePaciente, LabelField.Cedula, LabelField.TipoMuestra,
        LabelField.SubtipoMuestra, LabelField.Examenes,
    ];

    public static IReadOnlyList<string> Build(
        LabelStationSettings station, IReadOnlyList<LabelElement> elements, LabelContent content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (content.Copies is < 1 or > MaxCopies)
        {
            throw Invalid($"El número de copias debe estar entre 1 y {MaxCopies}.");
        }

        var template = IndexByNumber(elements);
        var commands = new List<string> { "N\n" };

        if (content.Barcode is { } barcode && template.TryGetValue(BarcodeNumber, out var barcodeElement))
        {
            commands.Add(BarcodeCommand(station, barcodeElement, barcode));
        }

        foreach (var field in FieldOrder)
        {
            if (template.TryGetValue((int)field, out var element) && content.Fields.TryGetValue(field, out var value))
            {
                commands.Add(TextCommand(station, element, field, value));
            }
        }

        if (commands.Count == 1)
        {
            throw Invalid("La etiqueta no tiene ningún dato habilitado en su formato.");
        }

        commands.Add(content.Copies == 1 ? "P\n" : Invariant($"P{content.Copies}\n"));
        return commands;
    }

    /// <summary>
    /// Elementos habilitados por número. El número 0 es el código de barras solo en las filas cuyo
    /// <c>elemento</c> termina en 0.
    /// </summary>
    private static Dictionary<int, LabelElement> IndexByNumber(IReadOnlyList<LabelElement> elements)
    {
        var template = new Dictionary<int, LabelElement>();

        foreach (var element in elements.OrderBy(e => e.Element))
        {
            if (element.Number == BarcodeNumber && element.Element % 10 != 0)
            {
                continue;
            }

            if (element.Enabled)
            {
                template[element.Number] = element;
            }
            else
            {
                template.Remove(element.Number);
            }
        }

        return template;
    }

    private static string BarcodeCommand(LabelStationSettings station, LabelElement element, LabelBarcode barcode)
    {
        if (string.IsNullOrEmpty(barcode.Value) || barcode.Value.Any(c => c is < ' ' or > '~' or '"' or '\\'))
        {
            // No se corrige: un código alterado identificaría otra muestra.
            throw Invalid("El contenido del código de barras tiene caracteres no permitidos.");
        }

        if (barcode.NarrowBarWidth is < 1 or > 9)
        {
            throw Invalid("El ancho de barra debe estar entre 1 y 9.");
        }

        // Formato de 7 caracteres: ancho(1), texto legible(1), alto(3), largo máximo(2).
        var narrow = 2;
        var readable = 'B';
        var height = 80;

        if (element.Format.Length == 7)
        {
            narrow = Digits(element.Format, 0, 1);
            readable = element.Format[1] == '1' ? 'B' : 'N';
            height = Digits(element.Format, 2, 3);
        }

        narrow = barcode.NarrowBarWidth ?? narrow;

        var bars = barcode.Symbology == LabelSymbology.Code39 ? "3,2,4" : Invariant($"1,{narrow},{narrow}");

        return Invariant(
            $"B{element.X + station.OffsetX},{element.Y + station.OffsetY},0,{bars},{height},{readable},\"{barcode.Value}\"\n");
    }

    private static string TextCommand(LabelStationSettings station, LabelElement element, LabelField field, string value)
    {
        // Formato de 5 caracteres: rotación(1), multiplicador X(1), multiplicador Y(1), largo máximo(2).
        var rotation = 0;
        var scaleX = 2;
        var scaleY = 1;
        var maxLength = 20;

        if (element.Format.Length == 5)
        {
            rotation = Digits(element.Format, 0, 1);
            scaleX = Digits(element.Format, 1, 1);
            scaleY = Digits(element.Format, 2, 1);
            maxLength = Digits(element.Format, 3, 2);
        }

        var text = Sanitize(value);

        // El folio es el único texto que el legacy no recorta.
        if (field != LabelField.Folio)
        {
            text = text[..Math.Min(text.Length, maxLength)].ToUpperInvariant();
        }

        return Invariant(
            $"A{element.X + station.OffsetX},{element.Y + station.OffsetY},{rotation},1,{scaleX},{scaleY},N,\"{text}\"\n");
    }

    /// <summary>
    /// Deja solo ASCII imprimible: quita tildes, cambia los caracteres de control por espacios y reemplaza la
    /// comilla y la barra invertida, que en EPL delimitan y escapan el texto.
    /// </summary>
    private static string Sanitize(string? value)
    {
        var result = new StringBuilder();

        foreach (var c in (value ?? string.Empty).Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            result.Append(c switch
            {
                '"' => '\'',
                '\\' => '/',
                _ when char.IsControl(c) || char.IsWhiteSpace(c) => ' ',
                > '~' => '?',
                _ => c,
            });
        }

        return result.ToString();
    }

    private static int Digits(string format, int start, int length)
    {
        return int.TryParse(format.AsSpan(start, length), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? number
            : throw Invalid("El formato de etiquetas de la estación tiene un elemento mal definido.");
    }

    private static string Invariant(FormattableString text) => FormattableString.Invariant(text);

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("label", message)]);
    }
}
