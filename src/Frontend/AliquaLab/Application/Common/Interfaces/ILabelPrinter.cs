namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Campos de texto de una etiqueta. El valor es el número de elemento en <c>elementosinfL</c>.</summary>
public enum LabelField
{
    Procedencia = 1,
    TipoMuestra = 4,
    Elemento5 = 5,
    Sexo = 24,
    Edad = 25,
    Fecha = 27,
    Folio = 30,
    NombrePaciente = 31,
    Cedula = 32,
    SubtipoMuestra = 33,
    Examenes = 39,
}

public enum LabelSymbology
{
    Code128,
    Code39,
}

/// <param name="Value">Contenido del código; solo ASCII imprimible, sin comillas ni barra invertida.</param>
/// <param name="Symbology">Simbología.</param>
/// <param name="NarrowBarWidth">Ancho de la barra angosta (1 a 9) en Code128; null usa el del formato.</param>
public sealed record LabelBarcode(string Value, LabelSymbology Symbology = LabelSymbology.Code128, int? NarrowBarWidth = null);

/// <summary>Datos de una etiqueta. El formato de la estación decide cuáles se imprimen y dónde.</summary>
/// <param name="Fields">Textos por campo.</param>
/// <param name="Barcode">Código de barras, o null para no imprimirlo.</param>
/// <param name="Copies">Copias de esta etiqueta (1 a 99).</param>
public sealed record LabelContent(
    IReadOnlyDictionary<LabelField, string> Fields, LabelBarcode? Barcode = null, int Copies = 1);

/// <summary>Impresión de etiquetas en el puerto y con el formato configurados para la estación.</summary>
public interface ILabelPrinter
{
    /// <summary>
    /// Imprime las etiquetas por el puerto de la estación (serie, paralelo o recurso compartido), o las deja en la
    /// cola <c>etiquetasL</c> si la estación imprime en red.
    /// </summary>
    /// <exception cref="Exceptions.ValidationException">Los datos, el puerto o el formato no son válidos.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe la estación o su formato de etiquetas.</exception>
    /// <exception cref="Exceptions.ConflictException">No se pudo enviar a la impresora.</exception>
    Task PrintAsync(string station, IReadOnlyList<LabelContent> labels, CancellationToken cancellationToken = default);
}
