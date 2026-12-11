using System.ComponentModel;
using System.Drawing.Printing;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Documents.Printing;

/// <summary>
/// Impresión con <see cref="PrintDocument"/>. Port de <c>impresion.cs</c> (texto dibujado por coordenadas en la
/// impresora elegida). Los comandos de etiquetas de ese formulario corresponden a la impresión de etiquetas.
/// </summary>
public sealed class WinFormsPrinterService : IPrinterService
{
    /// <summary>Diferencia máxima, en centésimas de pulgada, para usar un papel que la impresora ya conoce.</summary>
    private const int PaperTolerance = 2;

    public IReadOnlyList<string> GetPrinters()
    {
        try
        {
            return PrinterSettings.InstalledPrinters.Cast<string>().ToList();
        }
        catch (Win32Exception ex)
        {
            throw new ConflictException("No se pudo consultar las impresoras. Verifique el servicio de impresión de Windows.", ex);
        }
    }

    public string? GetDefaultPrinter()
    {
        var settings = new PrinterSettings();
        return settings.IsDefaultPrinter && settings.IsValid ? settings.PrinterName : null;
    }

    public Task PrintAsync(
        PrintableDocument document,
        PrintOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        DocumentChecks.EnsureValid(document);
        options ??= new PrintOptions();

        if (options.Copies < 1)
        {
            throw DocumentChecks.Invalid("El número de copias debe ser al menos 1.");
        }

        var printer = options.PrinterName ?? GetDefaultPrinter()
            ?? throw new NotFoundException("No hay una impresora predeterminada en este equipo.");

        if (!GetPrinters().Contains(printer, StringComparer.OrdinalIgnoreCase))
        {
            throw new NotFoundException($"No se encontró la impresora \"{printer}\".");
        }

        return Task.Run(() => Print(document, printer, options, cancellationToken), cancellationToken);
    }

    private static void Print(PrintableDocument document, string printer, PrintOptions options, CancellationToken cancellationToken)
    {
        using var job = new PrintDocument();
        job.DocumentName = document.Title;
        // Sin la ventana de progreso que muestra PrintDocument por defecto.
        job.PrintController = new StandardPrintController();
        job.PrinterSettings.PrinterName = printer;
        job.PrinterSettings.Copies = options.Copies;

        if (options.OutputFile is not null)
        {
            job.PrinterSettings.PrintToFile = true;
            job.PrinterSettings.PrintFileName = Path.GetFullPath(options.OutputFile);
        }

        var index = 0;

        job.PrintPage += (_, e) =>
        {
            if (cancellationToken.IsCancellationRequested)
            {
                e.Cancel = true;
                return;
            }

            var graphics = e.Graphics!;
            graphics.PageUnit = GraphicsUnit.Point;
            // El origen de la impresora es el área imprimible; las coordenadas del documento son desde el borde del
            // papel. Los márgenes vienen en centésimas de pulgada (1 = 0,72 puntos).
            graphics.TranslateTransform(-e.PageSettings.HardMarginX * 0.72f, -e.PageSettings.HardMarginY * 0.72f);

            foreach (var element in document.Pages[index].Elements)
            {
                Draw(graphics, element);
            }

            e.HasMorePages = ++index < document.Pages.Count;
        };

        try
        {
            SetPaper(job, document.PageSize);
            job.Print();
        }
        catch (Exception ex) when (ex is InvalidPrinterException or Win32Exception)
        {
            throw new ConflictException($"No se pudo imprimir en \"{printer}\".", ex);
        }

        cancellationToken.ThrowIfCancellationRequested();
    }

    private static void SetPaper(PrintDocument job, PageSize size)
    {
        var shortSide = ToHundredthsOfInch(Math.Min(size.Width, size.Height));
        var longSide = ToHundredthsOfInch(Math.Max(size.Width, size.Height));

        var paper = job.PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p =>
                Math.Abs(p.Width - shortSide) <= PaperTolerance && Math.Abs(p.Height - longSide) <= PaperTolerance)
            ?? new PaperSize("AliquaLab", shortSide, longSide);

        job.DefaultPageSettings.PaperSize = paper;
        job.DefaultPageSettings.Landscape = size.Width > size.Height;
    }

    private static int ToHundredthsOfInch(double points) => (int)Math.Round(points * 100 / 72);

    private static void Draw(Graphics graphics, PageElement element)
    {
        switch (element)
        {
            case TextElement text:
                var style = (text.Font.Bold ? FontStyle.Bold : FontStyle.Regular)
                    | (text.Font.Italic ? FontStyle.Italic : FontStyle.Regular);

                using (var font = new Font(text.Font.Family, (float)text.Font.Size, style, GraphicsUnit.Point))
                using (var format = new StringFormat(StringFormat.GenericTypographic))
                {
                    format.FormatFlags |= StringFormatFlags.NoWrap;
                    format.Alignment = text.Alignment switch
                    {
                        TextAlignment.Center => StringAlignment.Center,
                        TextAlignment.Right => StringAlignment.Far,
                        _ => StringAlignment.Near,
                    };
                    graphics.DrawString(text.Text, font, Brushes.Black, (float)text.X, (float)text.Y, format);
                }

                break;
            case LineElement line:
                using (var pen = new Pen(Color.Black, (float)line.Thickness))
                {
                    graphics.DrawLine(pen, (float)line.X1, (float)line.Y1, (float)line.X2, (float)line.Y2);
                }

                break;
            case RectangleElement box:
                using (var pen = new Pen(Color.Black, (float)box.Thickness))
                {
                    graphics.DrawRectangle(pen, (float)box.X, (float)box.Y, (float)box.Width, (float)box.Height);
                }

                break;
            case ImageElement image:
                using (var picture = LoadImage(image))
                {
                    var (width, height) = DocumentChecks.SizeOf(
                        image,
                        picture.Width * 72d / picture.HorizontalResolution,
                        picture.Height * 72d / picture.VerticalResolution);
                    graphics.DrawImage(picture, (float)image.X, (float)image.Y, (float)width, (float)height);
                }

                break;
            case ImageDataElement data:
                using (var stream = new MemoryStream(data.Content))
                using (var picture = LoadImage(stream))
                {
                    var natural = data.ScalePercent == 100;
                    var width = natural
                        ? picture.Width * 72d / picture.HorizontalResolution
                        : picture.Width * data.ScalePercent / 100d;
                    var height = natural
                        ? picture.Height * 72d / picture.VerticalResolution
                        : picture.Height * data.ScalePercent / 100d;
                    graphics.DrawImage(picture, (float)data.X, (float)data.Y, (float)width, (float)height);
                }

                break;
            default:
                throw new NotSupportedException($"Elemento no soportado: {element.GetType().Name}.");
        }
    }

    private static Image LoadImage(Stream content)
    {
        try
        {
            return Image.FromStream(content);
        }
        catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException or IOException)
        {
            throw DocumentChecks.Invalid("Una de las imágenes guardadas no es válida.");
        }
    }

    private static Image LoadImage(ImageElement image)
    {
        try
        {
            return Image.FromFile(image.Path);
        }
        catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException or IOException)
        {
            // GDI+ informa un formato inválido como OutOfMemoryException.
            throw DocumentChecks.InvalidImage(image);
        }
    }
}
