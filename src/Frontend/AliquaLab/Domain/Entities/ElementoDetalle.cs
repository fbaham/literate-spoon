namespace AliquaLab.Domain.Entities;

/// <summary>
/// Maestros de <c>elementosdetL</c> que se editan en <c>Menu62</c> a <c>Menu65</c>. El valor es el <c>numero</c> con que
/// se guardan.
/// </summary>
public enum GrupoElemento
{
    Seccion = 2,
    SubSeccion = 3,
    Categoria = 4,
    Programa = 5,
    Prevision = 6,
    Medico = 7,
    Complementario8 = 8,
    Complementario9 = 9,
    Complementario10 = 10,
    Complementario16 = 16,
    TipoMuestra = 17,
    Costo21 = 21,
    Costo22 = 22,
    Costo23 = 23,
}

/// <summary>
/// Fila de <c>elementosdetL</c>. Cada grupo usa solo algunas columnas; al grabar, las demás se conservan.
/// </summary>
public sealed record ElementoDetalle : Elemento
{
    /// <summary>Solo tipos de muestra.</summary>
    public string Sigla { get; init; } = string.Empty;

    /// <summary>
    /// <c>selecto</c>: "Selecto" (3, 5 a 10, 16 y costos), "controlable" (2) o "no visible" (4).
    /// </summary>
    public bool Selecto { get; init; }

    /// <summary>Formato de informe propio de una sección; 0 usa el global.</summary>
    public int Formato { get; init; }

    /// <summary>Solo categorías.</summary>
    public RotulacionTubo Rotulacion { get; init; } = new();

    /// <summary>Elementos 5 a 7: códigos asociados (<c>asociado1</c> a <c>asociado50</c>).</summary>
    public IReadOnlyList<string> Asociados { get; init; } = [];

    /// <summary>
    /// <c>posicion</c> de los elementos 8 a 10 y 16 obligatorios para un examen. <c>null</c> conserva la columna.
    /// </summary>
    public long? Posicion { get; init; }
}

/// <summary>Configuración de un elemento complementario (8 a 10 y 16).</summary>
/// <param name="ExamenObligatorio">Código del examen para el que es obligatorio (<c>asociados</c>); vacío si ninguno.</param>
public sealed record DefinicionComplementaria(string Nombre, string Plural, string ExamenObligatorio);

/// <summary>Rotulación de tubos de una categoría (elemento 4).</summary>
public sealed record RotulacionTubo
{
    /// <summary><c>inicial</c>.</summary>
    public TamanoEtiqueta Tamano { get; init; } = TamanoEtiqueta.Extendido;

    /// <summary>Cantidad de etiquetas (<c>cupo</c>).</summary>
    public int Etiquetas { get; init; } = 1;

    /// <summary><c>formato</c>.</summary>
    public PosicionValorId Posicion { get; init; }

    /// <summary><c>alternativa</c>.</summary>
    public CodificacionTubo Codificacion { get; init; } = CodificacionTubo.Code128;

    /// <summary><c>base</c>.</summary>
    public ContenidoEspecifico Especifico { get; init; }

    /// <summary><c>sigla</c>.</summary>
    public MaterialTubo Tipo { get; init; }

    /// <summary>Dígitos del código de barras (<c>grupo</c>).</summary>
    public int Digitos { get; init; } = 8;
}

public enum TamanoEtiqueta
{
    Compacto = 2,
    Extendido = 3,
}

public enum PosicionValorId
{
    Prefijo = 0,
    Sufijo = 1,
}

public enum CodificacionTubo
{
    SinCodigoDeBarras = 0,
    Code128 = 1,
    Code39 = 3,
}

public enum ContenidoEspecifico
{
    Ninguno = 0,
    SiglasDeExamenes = 2,
    NombreCodificado = 3,
}

public enum MaterialTubo
{
    Suero = 0,
    Orina = 1,
    Otro = 9,
}

/// <summary>Con qué se asocian los elementos 5 a 7 (<c>elementosdefL.asociados</c>).</summary>
public enum AsociacionElemento
{
    Ninguna,
    Prestaciones,

    /// <summary>Con el elemento 1; en la base se guarda su nombre.</summary>
    Centros,
}

/// <summary>Configuración de un elemento adicional.</summary>
/// <param name="CompletaNombre">Al ingresar órdenes se completa el nombre (<c>ingreso = 1</c>); si no, por la primera letra.</param>
public sealed record DefinicionAdicional(
    string Nombre, string Plural, AsociacionElemento Asociacion, bool CompletaNombre);
