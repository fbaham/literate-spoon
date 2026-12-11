using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace AliquaLab.Infrastructure.Documents.Pdf;

/// <summary>PDF con PDFsharp (variante GDI+, que usa cualquier tipo de letra instalado en Windows).</summary>
public sealed class PdfSharpService(TemporaryDocumentStore temporaryFiles) : IPdfService
{
    public Task<string> CreateAsync(PrintableDocument document, CancellationToken cancellationToken = default)
    {
        DocumentChecks.EnsureValid(document);

        return Task.Run(() => Create(document, cancellationToken), cancellationToken);
    }

    private string Create(PrintableDocument document, CancellationToken cancellationToken)
    {
        using var pdf = new PdfDocument();
        pdf.Info.Title = document.Title;

        foreach (var content in document.Pages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var page = pdf.AddPage();
            page.Width = XUnit.FromPoint(document.PageSize.Width);
            page.Height = XUnit.FromPoint(document.PageSize.Height);

            using var graphics = XGraphics.FromPdfPage(page);

            foreach (var element in content.Elements)
            {
                Draw(graphics, element);
            }
        }

        try
        {
            var path = temporaryFiles.CreatePath(".pdf");
            pdf.Save(path);
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ConflictException("No se pudo guardar el documento PDF.", ex);
        }
    }

    private static void Draw(XGraphics graphics, PageElement element)
    {
        switch (element)
        {
            case TextElement text:
                var style = (text.Font.Bold, text.Font.Italic) switch
                {
                    (true, true) => XFontStyleEx.BoldItalic,
                    (true, false) => XFontStyleEx.Bold,
                    (false, true) => XFontStyleEx.Italic,
                    _ => XFontStyleEx.Regular,
                };
                var format = text.Alignment switch
                {
                    TextAlignment.Center => XStringFormats.TopCenter,
                    TextAlignment.Right => XStringFormats.TopRight,
                    _ => XStringFormats.TopLeft,
                };
                var font = new XFont(text.Font.Family, text.Font.Size, style);
                graphics.DrawString(text.Text, font, XBrushes.Black, new XPoint(text.X, text.Y), format);
                break;
            case LineElement line:
                graphics.DrawLine(new XPen(XColors.Black, line.Thickness), line.X1, line.Y1, line.X2, line.Y2);
                break;
            case RectangleElement box:
                graphics.DrawRectangle(new XPen(XColors.Black, box.Thickness), box.X, box.Y, box.Width, box.Height);
                break;
            case ImageElement image:
                using (var picture = LoadImage(image))
                {
                    var (width, height) = DocumentChecks.SizeOf(image, picture.PointWidth, picture.PointHeight);
                    graphics.DrawImage(picture, image.X, image.Y, width, height);
                }

                break;
            case ImageDataElement data:
                using (var stream = new MemoryStream(data.Content))
                using (var picture = LoadImage(stream))
                {
                    var (width, height) = data.ScalePercent == 100
                        ? (picture.PointWidth, picture.PointHeight)
                        : (picture.PixelWidth * data.ScalePercent / 100d, picture.PixelHeight * data.ScalePercent / 100d);
                    graphics.DrawImage(picture, data.X, data.Y, width, height);
                }

                break;
            default:
                throw new NotSupportedException($"Elemento no soportado: {element.GetType().Name}.");
        }
    }

    private static XImage LoadImage(Stream content)
    {
        try
        {
            return XImage.FromStream(content);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw DocumentChecks.Invalid("Una de las imágenes guardadas no es válida.");
        }
    }

    private static XImage LoadImage(ImageElement image)
    {
        try
        {
            return XImage.FromFile(image.Path);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            // La librería lanza tipos distintos según cómo esté dañado el archivo.
            throw DocumentChecks.InvalidImage(image);
        }
    }
}
