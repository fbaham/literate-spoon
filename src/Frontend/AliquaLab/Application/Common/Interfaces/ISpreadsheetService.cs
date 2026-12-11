using System.Globalization;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Tabla de una hoja de cálculo: una fila de encabezados y filas de valores en el mismo orden de columnas. Una fila
/// puede traer menos valores que encabezados; los que faltan son celdas vacías.
/// </summary>
public sealed record SpreadsheetTable(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<object?>> Rows)
{
    /// <summary>
    /// Fila de la hoja donde estaban los encabezados al importar. La fila <c>Rows[i]</c> es la
    /// <c>HeaderRowNumber + 1 + i</c> de la planilla.
    /// </summary>
    public int HeaderRowNumber { get; init; } = 1;

    /// <summary>Posición (base 0) del encabezado, sin distinguir mayúsculas ni espacios de los extremos; -1 si no está.</summary>
    public int IndexOf(string header)
    {
        for (var i = 0; i < Headers.Count; i++)
        {
            if (string.Equals(Headers[i].Trim(), header.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Valor de una celda como texto, independiente de la configuración regional: punto decimal y fechas
    /// <c>yyyy-MM-dd</c> (con hora si la tiene). Una celda vacía o fuera de la fila es cadena vacía.
    /// </summary>
    public string GetText(int row, int column)
    {
        var values = Rows[row];

        if (column < 0 || column >= values.Count)
        {
            return string.Empty;
        }

        return values[column] switch
        {
            null => string.Empty,
            string text => text,
            double number when double.IsInteger(number) && Math.Abs(number) < 1e18 =>
                ((long)number).ToString(CultureInfo.InvariantCulture),
            DateTime date => date.ToString(
                date.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture),
            var other => Convert.ToString(other, CultureInfo.InvariantCulture) ?? string.Empty,
        };
    }
}

/// <summary>Exportación e importación de planillas <c>.xlsx</c>, sin Office instalado.</summary>
public interface ISpreadsheetService
{
    /// <summary>
    /// Crea (o reemplaza) el archivo con una hoja: encabezados y una fila por elemento. El texto se guarda siempre
    /// como texto (nunca como fórmula y conservando ceros a la izquierda); números, fechas y booleanos conservan su
    /// tipo.
    /// </summary>
    Task ExportAsync(
        string path,
        SpreadsheetTable table,
        string sheetName = "Hoja1",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Igual que la exportación de una tabla, con una columna por propiedad pública de <typeparamref name="T"/>.
    /// El encabezado es el <c>[DisplayName]</c> de la propiedad o, si no tiene, su nombre.
    /// </summary>
    Task ExportAsync<T>(
        string path,
        IEnumerable<T> rows,
        string sheetName = "Hoja1",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lee una hoja (la primera si no se indica nombre; el nombre no distingue mayúsculas). La primera fila con datos
    /// son los encabezados; uno vacío se llama <c>F1</c>, <c>F2</c>, ... según su posición. Los valores llegan como
    /// <see cref="string"/>, <see cref="double"/>, <see cref="bool"/>, <see cref="DateTime"/>,
    /// <see cref="TimeSpan"/> o <c>null</c>; un número con formato de ceros a la izquierda (<c>00000</c>) llega como
    /// texto. De las fórmulas se lee el último resultado guardado, sin recalcular.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">No existe el archivo o la hoja.</exception>
    /// <exception cref="Exceptions.ValidationException">El archivo no es un <c>.xlsx</c> legible.</exception>
    /// <exception cref="Exceptions.ConflictException">El archivo no se puede abrir.</exception>
    Task<SpreadsheetTable> ImportAsync(
        string path,
        string? sheetName = null,
        CancellationToken cancellationToken = default);
}
