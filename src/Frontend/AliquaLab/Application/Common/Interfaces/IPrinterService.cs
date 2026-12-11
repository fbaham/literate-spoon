namespace AliquaLab.Application.Common.Interfaces;

/// <param name="PrinterName">Impresora a usar; null para la predeterminada de Windows.</param>
/// <param name="Copies">Número de copias.</param>
/// <param name="OutputFile">Si se indica, el trabajo se guarda en ese archivo en vez de enviarse al puerto.</param>
public sealed record PrintOptions(string? PrinterName = null, short Copies = 1, string? OutputFile = null);

/// <summary>Impresión en las impresoras instaladas en Windows, sin cuadros de diálogo.</summary>
public interface IPrinterService
{
    IReadOnlyList<string> GetPrinters();

    /// <summary>Impresora predeterminada, o null si no hay una.</summary>
    string? GetDefaultPrinter();

    /// <exception cref="Exceptions.ValidationException">El documento o las opciones no son válidos.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe la impresora o el archivo de una imagen.</exception>
    /// <exception cref="Exceptions.ConflictException">No se pudo imprimir.</exception>
    Task PrintAsync(
        PrintableDocument document,
        PrintOptions? options = null,
        CancellationToken cancellationToken = default);
}
