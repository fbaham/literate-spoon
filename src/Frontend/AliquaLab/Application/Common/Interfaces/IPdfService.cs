namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Tamaño de página en puntos (1/72 de pulgada).</summary>
public sealed record PageSize(double Width, double Height)
{
    public static PageSize Letter { get; } = new(612, 792);

    public static PageSize A4 { get; } = new(595.276, 841.89);

    /// <summary>Oficio (Legal): 8,5 x 14 pulgadas.</summary>
    public static PageSize Legal { get; } = new(612, 1008);

    public PageSize Landscape() => new(Math.Max(Width, Height), Math.Min(Width, Height));
}

/// <summary>Tipo de letra instalado en el equipo; el tamaño va en puntos.</summary>
public sealed record TextFont(string Family, double Size, bool Bold = false, bool Italic = false);

public enum TextAlignment
{
    Left,
    Center,
    Right,
}

/// <summary>
/// Elemento de una página. Las coordenadas van en puntos desde la esquina superior izquierda del papel; todo se
/// dibuja en negro, como en el legacy.
/// </summary>
public abstract record PageElement;

/// <summary>
/// Una línea de texto (no interpreta saltos de línea). <paramref name="Y"/> es el borde superior;
/// <paramref name="X"/> es el inicio, el centro o el final según la alineación.
/// </summary>
public sealed record TextElement(
    double X,
    double Y,
    string Text,
    TextFont Font,
    TextAlignment Alignment = TextAlignment.Left) : PageElement;

public sealed record LineElement(double X1, double Y1, double X2, double Y2, double Thickness = 0.5) : PageElement;

public sealed record RectangleElement(double X, double Y, double Width, double Height, double Thickness = 0.5) : PageElement;

/// <summary>
/// Imagen desde un archivo. Sin ancho ni alto usa su tamaño natural; con solo uno de los dos conserva la proporción.
/// </summary>
public sealed record ImageElement(double X, double Y, string Path, double? Width = null, double? Height = null) : PageElement;

/// <summary>
/// Imagen en memoria, dibujada a un porcentaje como lo hace el legacy: al 100 % usa su tamaño natural y con otro
/// valor, ese porcentaje de sus píxeles tomados como puntos.
/// </summary>
public sealed record ImageDataElement(double X, double Y, byte[] Content, int ScalePercent = 100) : PageElement;

public sealed record DocumentPage(IReadOnlyList<PageElement> Elements);

/// <summary>Documento por páginas, que se puede generar como PDF o enviar a una impresora.</summary>
/// <param name="Title">Título del documento y nombre del trabajo de impresión: no debe llevar datos de pacientes.</param>
public sealed record PrintableDocument(string Title, PageSize PageSize, IReadOnlyList<DocumentPage> Pages);

/// <summary>Generación de documentos PDF.</summary>
public interface IPdfService
{
    /// <summary>
    /// Genera el PDF en la carpeta temporal privada del usuario y devuelve su ruta. El archivo se borra al cerrar la
    /// aplicación.
    /// </summary>
    /// <exception cref="Exceptions.ValidationException">El documento no tiene páginas o una imagen no es válida.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe el archivo de una imagen.</exception>
    /// <exception cref="Exceptions.ConflictException">No se pudo guardar el archivo.</exception>
    Task<string> CreateAsync(PrintableDocument document, CancellationToken cancellationToken = default);
}
