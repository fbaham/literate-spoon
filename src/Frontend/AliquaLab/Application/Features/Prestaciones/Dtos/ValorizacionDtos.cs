using AliquaLab.Application.Features.Pacientes.Dtos;

namespace AliquaLab.Application.Features.Prestaciones.Dtos;

/// <summary>Examen que lleva precio, con sus precios por número de lista.</summary>
public sealed record ExamenValorizadoDto(
    string Codigo, string Nombre, string Compacto, string Generico, IReadOnlyDictionary<int, long> Precios);

/// <summary>Precio nuevo de un examen en una lista; sin valor, se quita ese precio.</summary>
public sealed record PrecioCambio(string Codigo, int Lista, long? Valor);

/// <summary>Resultado de calcular una lista a partir de otra.</summary>
/// <param name="Calculados">Precios grabados.</param>
/// <param name="SinPrecioBase">Exámenes sin precio en la lista base (o que resultan en 0): quedan como estaban.</param>
public sealed record CalculoListaResult(int Calculados, int SinPrecioBase);

public sealed record OpcionDto(string Codigo, string Nombre);

/// <summary>Elemento marcado "de costo", que se puede usar como condición de una relación, y sus valores.</summary>
public sealed record CondicionPreciosDto(int Numero, string Nombre, IReadOnlyList<OpcionDto> Valores);

/// <summary>Condición de una relación: número de elemento y código del valor.</summary>
public sealed record CondicionValor(int Elemento, string Codigo);

/// <summary>Relación entre hasta tres condiciones y la lista de precios que corresponde.</summary>
public sealed record RelacionInput(int? Indice, IReadOnlyList<CondicionValor> Condiciones, int Lista);

public sealed record CondicionRelacionDto(int Elemento, string ElementoNombre, string Codigo, string ValorNombre);

public sealed record RelacionDto(int Indice, IReadOnlyList<CondicionRelacionDto> Condiciones, int Lista);

/// <summary>Descuento entre dos exámenes (<c>relacionesL</c> tipo <c>D</c>).</summary>
public sealed record DescuentoInput(int? Indice, string Codigo1, string Codigo2, long Inicial, long Final);

public sealed record DescuentoDto(
    int Indice, string Codigo1, string Nombre1, string Codigo2, string Nombre2, long Inicial, long Final);

/// <summary>Con qué columna de <c>examenesdefL</c> se compara el código de la planilla.</summary>
public enum CodigoImportacion
{
    /// <summary>Código genérico; un genérico puede corresponder a varios exámenes.</summary>
    Generico,

    Codigo,
}

/// <summary>Forma de la planilla de precios. Las columnas se cuentan desde 1.</summary>
public sealed record ImportacionPreciosOptions
{
    public int Lista { get; init; }

    public CodigoImportacion Codigo { get; init; } = CodigoImportacion.Generico;

    public int ColumnaCodigo { get; init; } = 1;

    public int ColumnaPrecio { get; init; } = 2;

    /// <summary>El código se arma uniendo la columna del código con las columnas 2 y 3.</summary>
    public bool CodigoEnTresColumnas { get; init; }
}

/// <param name="Leidas">Filas con código.</param>
/// <param name="Actualizados">Precios grabados.</param>
public sealed record ImportacionPreciosResult(int Leidas, int Actualizados, IReadOnlyList<FilaRechazada> Rechazadas);
