using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using ClosedXML.Excel;

namespace AliquaLab.Infrastructure.Documents.Spreadsheets;

/// <summary>Planillas <c>.xlsx</c> con ClosedXML. Reemplaza Office Interop y la lectura Jet/ACE del legacy.</summary>
public sealed class ClosedXmlSpreadsheetService : ISpreadsheetService
{
    private const string Extension = ".xlsx";
    private const int TextFormatId = 49;
    private const int MaxRows = 1_048_576;
    private const int MaxColumns = 16_384;
    private const int MaxTextLength = 32_767;
    private const int MaxSheetNameLength = 31;

    /// <summary>Excel guarda los números como double: sobre 15 dígitos pierde precisión.</summary>
    private const long MaxExactInteger = 999_999_999_999_999;

    /// <summary>Filas que se miden para ajustar el ancho de las columnas.</summary>
    private const int RowsMeasuredForWidth = 200;

    /// <summary>Antes de esta fecha el número de serie de Excel no coincide con el calendario.</summary>
    private static readonly DateTime FirstExcelDate = new(1900, 3, 1);

    public Task ExportAsync(
        string path,
        SpreadsheetTable table,
        string sheetName = "Hoja1",
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        EnsureXlsx(path);

        return Task.Run(() => Export(path, table, sheetName, cancellationToken), cancellationToken);
    }

    public Task ExportAsync<T>(
        string path,
        IEnumerable<T> rows,
        string sheetName = "Hoja1",
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rows);

        var properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetMethod is { IsPublic: true } && p.GetIndexParameters().Length == 0)
            .ToArray();

        if (typeof(T) == typeof(string) || properties.Length == 0)
        {
            throw new ArgumentException($"El tipo {typeof(T).Name} no tiene propiedades que exportar.", nameof(rows));
        }

        // Se materializa en el hilo que llama: la secuencia puede depender de él (p. ej. filas de una grilla).
        var table = new SpreadsheetTable(
            properties.Select(p => p.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? p.Name).ToArray(),
            rows.Select(row => (IReadOnlyList<object?>)properties.Select(p => p.GetValue(row)).ToArray()).ToList());

        return ExportAsync(path, table, sheetName, cancellationToken);
    }

    public Task<SpreadsheetTable> ImportAsync(
        string path,
        string? sheetName = null,
        CancellationToken cancellationToken = default)
    {
        EnsureXlsx(path);

        return Task.Run(() => Import(path, sheetName, cancellationToken), cancellationToken);
    }

    private static void Export(string path, SpreadsheetTable table, string sheetName, CancellationToken cancellationToken)
    {
        var columns = table.Rows.Select(r => r.Count).Append(table.Headers.Count).Max();

        if (table.Rows.Count >= MaxRows || columns > MaxColumns)
        {
            throw Invalid($"Los datos superan el máximo de una hoja de Excel ({MaxRows - 1} filas y {MaxColumns} columnas).");
        }

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(CleanSheetName(sheetName));

        for (var column = 0; column < table.Headers.Count; column++)
        {
            var cell = sheet.Cell(1, column + 1);
            SetText(cell, table.Headers[column]);
            cell.Style.Font.Bold = true;
        }

        for (var row = 0; row < table.Rows.Count; row++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var values = table.Rows[row];

            for (var column = 0; column < values.Count; column++)
            {
                SetValue(sheet.Cell(row + 2, column + 1), values[column]);
            }
        }

        if (table.Headers.Count > 0)
        {
            sheet.SheetView.FreezeRows(1);
            sheet.Columns(1, columns).AdjustToContents(1, Math.Min(table.Rows.Count + 1, RowsMeasuredForWidth), 8, 60);
        }

        cancellationToken.ThrowIfCancellationRequested();
        Save(workbook, path);
    }

    /// <summary>Escribe en un temporal y reemplaza: si algo falla, el archivo anterior queda intacto.</summary>
    private static void Save(XLWorkbook workbook, string path)
    {
        var fullPath = Path.GetFullPath(path);
        var temporary = $"{fullPath}.{Guid.NewGuid():N}.tmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.ReadWrite))
            {
                workbook.SaveAs(stream);
            }

            File.Move(temporary, fullPath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ConflictException(
                $"No se pudo guardar \"{Path.GetFileName(fullPath)}\". Verifique que no esté abierto en otro programa y que tenga permiso en la carpeta.",
                ex);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }

    private static void SetValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null or DBNull:
                break;
            case string text:
                SetText(cell, text);
                break;
            case bool boolean:
                cell.Value = boolean;
                break;
            case byte or sbyte or short or ushort or int or uint:
                cell.Value = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                break;
            case long number when number is >= -MaxExactInteger and <= MaxExactInteger:
                cell.Value = number;
                break;
            case float number when float.IsFinite(number):
                // Pasar por decimal evita que 0.1f quede como 0.100000001490116.
                cell.Value = double.Parse(number.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
                break;
            case double number when double.IsFinite(number):
                cell.Value = number;
                break;
            case decimal number:
                cell.Value = (double)number;
                break;
            case DateTime date when date >= FirstExcelDate:
                SetDate(cell, date);
                break;
            case DateOnly date when date.ToDateTime(TimeOnly.MinValue) >= FirstExcelDate:
                SetDate(cell, date.ToDateTime(TimeOnly.MinValue));
                break;
            case DateTime date:
                SetText(cell, date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                break;
            case DateOnly date:
                SetText(cell, date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                break;
            case TimeOnly time:
                cell.Value = time.ToTimeSpan();
                cell.Style.NumberFormat.Format = "hh:mm:ss";
                break;
            case TimeSpan duration:
                cell.Value = duration;
                cell.Style.NumberFormat.Format = "[h]:mm:ss";
                break;
            default:
                SetText(cell, Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
                break;
        }
    }

    private static void SetDate(IXLCell cell, DateTime date)
    {
        cell.Value = date;
        cell.Style.NumberFormat.Format = date.TimeOfDay == TimeSpan.Zero ? "dd-mm-yyyy" : "dd-mm-yyyy hh:mm:ss";
    }

    /// <summary>
    /// Escribe texto que Excel nunca interpreta: queda como cadena (no como fórmula), con formato Texto para que una
    /// edición no le quite los ceros a la izquierda y, si parece fórmula, con el prefijo de comilla para que tampoco
    /// se evalúe al editar la celda o al guardarla como CSV desde Excel.
    /// </summary>
    private static void SetText(IXLCell cell, string text)
    {
        if (text.Length > MaxTextLength)
        {
            throw Invalid($"La celda {cell.Address} supera los {MaxTextLength} caracteres que admite Excel.");
        }

        // ClosedXML toma una comilla inicial como prefijo y la quita; se duplica para conservar la del dato.
        cell.Value = text.StartsWith('\'') ? "'" + text : text;
        cell.Style.NumberFormat.NumberFormatId = TextFormatId;

        if (text.Length > 0 && text[0] is '=' or '+' or '-' or '@' or '\t' or '\r' or '\'')
        {
            cell.Style.IncludeQuotePrefix = true;
        }
    }

    private static SpreadsheetTable Import(string path, string? sheetName, CancellationToken cancellationToken)
    {
        using var content = ReadFile(path);
        using var workbook = Open(content, path);

        var sheet = FindSheet(workbook, sheetName);
        var used = sheet.RangeUsed(XLCellsUsedOptions.Contents);

        if (used is null)
        {
            return new SpreadsheetTable([], []);
        }

        var firstRow = used.RangeAddress.FirstAddress.RowNumber;
        var lastRow = used.RangeAddress.LastAddress.RowNumber;
        var firstColumn = used.RangeAddress.FirstAddress.ColumnNumber;
        var width = used.RangeAddress.LastAddress.ColumnNumber - firstColumn + 1;

        var headers = new string[width];

        for (var i = 0; i < width; i++)
        {
            var header = Convert.ToString(ReadValue(sheet.Cell(firstRow, firstColumn + i)), CultureInfo.InvariantCulture);
            headers[i] = string.IsNullOrWhiteSpace(header) ? $"F{i + 1}" : header.Trim();
        }

        var rows = new List<IReadOnlyList<object?>>(lastRow - firstRow);

        for (var row = firstRow + 1; row <= lastRow; row++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var values = new object?[width];

            for (var i = 0; i < width; i++)
            {
                values[i] = ReadValue(sheet.Cell(row, firstColumn + i));
            }

            rows.Add(values);
        }

        return new SpreadsheetTable(headers, rows) { HeaderRowNumber = firstRow };
    }

    /// <summary>Copia el archivo a memoria; se puede leer aunque Excel lo tenga abierto.</summary>
    private static MemoryStream ReadFile(string path)
    {
        try
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var content = new MemoryStream();
            file.CopyTo(content);
            content.Position = 0;
            return content;
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new NotFoundException($"No se encontró el archivo \"{Path.GetFileName(path)}\".");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ConflictException($"No se pudo abrir el archivo \"{Path.GetFileName(path)}\".", ex);
        }
    }

    private static XLWorkbook Open(Stream content, string path)
    {
        try
        {
            return new XLWorkbook(content);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            // La librería lanza tipos muy distintos según cómo esté dañado el archivo.
            throw Invalid($"El archivo \"{Path.GetFileName(path)}\" no es una planilla .xlsx válida o está dañado.");
        }
    }

    private static IXLWorksheet FindSheet(XLWorkbook workbook, string? sheetName)
    {
        if (sheetName is null)
        {
            return workbook.Worksheet(1);
        }

        if (workbook.TryGetWorksheet(sheetName, out var sheet))
        {
            return sheet;
        }

        var available = string.Join(", ", workbook.Worksheets.Select(w => w.Name));
        throw new NotFoundException($"La planilla no tiene la hoja \"{sheetName}\". Hojas disponibles: {available}.");
    }

    private static object? ReadValue(IXLCell cell)
    {
        var value = cell.HasFormula ? cell.CachedValue : cell.Value;

        switch (value.Type)
        {
            case XLDataType.Text:
                var text = value.GetText();
                return text.Length == 0 ? null : text;
            case XLDataType.Number:
                var number = value.GetNumber();
                var format = cell.Style.NumberFormat.Format;
                return format.Length > 1 && format.All(c => c == '0') && double.IsInteger(number)
                    ? number.ToString(format, CultureInfo.InvariantCulture)
                    : number;
            case XLDataType.Boolean:
                return value.GetBoolean();
            case XLDataType.DateTime:
                return value.GetDateTime();
            case XLDataType.TimeSpan:
                return value.GetTimeSpan();
            case XLDataType.Error:
                return value.ToString(CultureInfo.InvariantCulture);
            default:
                return null;
        }
    }

    private static void EnsureXlsx(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!string.Equals(Path.GetExtension(path), Extension, StringComparison.OrdinalIgnoreCase))
        {
            throw Invalid("Solo se admiten planillas .xlsx. Si es un archivo .xls, ábralo en Excel y guárdelo como .xlsx.");
        }
    }

    /// <summary>Ajusta el nombre a las reglas de Excel (31 caracteres, sin <c>[ ] : * ? / \</c>).</summary>
    private static string CleanSheetName(string name)
    {
        var clean = new string(name.Select(c => c is '[' or ']' or ':' or '*' or '?' or '/' or '\\' || char.IsControl(c) ? ' ' : c).ToArray());

        if (clean.Length > MaxSheetNameLength)
        {
            clean = clean[..MaxSheetNameLength];
        }

        clean = clean.Trim().Trim('\'').Trim();

        return clean.Length == 0 ? "Hoja1" : clean;
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("path", message)]);
    }
}
