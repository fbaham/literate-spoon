using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Infrastructure.Documents;

/// <summary>Validaciones comunes de PDF e impresión, antes de empezar a generar.</summary>
internal static class DocumentChecks
{
    public static void EnsureValid(PrintableDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (document.Pages.Count == 0)
        {
            throw Invalid("El documento no tiene páginas.");
        }

        if (!(document.PageSize.Width > 0 && document.PageSize.Height > 0))
        {
            throw Invalid("El tamaño de página no es válido.");
        }

        foreach (var image in document.Pages.SelectMany(p => p.Elements).OfType<ImageElement>())
        {
            if (!File.Exists(image.Path))
            {
                throw new NotFoundException($"No se encontró la imagen \"{Path.GetFileName(image.Path)}\".");
            }
        }
    }

    /// <summary>Tamaño en puntos con que se dibuja una imagen, a partir de su tamaño natural.</summary>
    public static (double Width, double Height) SizeOf(ImageElement image, double naturalWidth, double naturalHeight)
    {
        return (image.Width, image.Height) switch
        {
            ({ } width, { } height) => (width, height),
            ({ } width, null) => (width, width * naturalHeight / naturalWidth),
            (null, { } height) => (height * naturalWidth / naturalHeight, height),
            _ => (naturalWidth, naturalHeight),
        };
    }

    public static ValidationException InvalidImage(ImageElement image)
    {
        return Invalid($"El archivo \"{Path.GetFileName(image.Path)}\" no es una imagen válida.");
    }

    public static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("document", message)]);
    }
}
