using System.Globalization;

namespace AliquaLab.Application.Features.Formatos.Dtos;

/// <summary>
/// Un elemento de un comprobante (<c>elementosinfL</c>, sección R, 41 a 75). <c>Tipo</c>: <c>I</c> logo, <c>R</c> dato
/// de la orden, <c>T</c> texto fijo, <c>D</c> dato del detalle y <c>L</c> línea.
/// </summary>
public sealed record ElementoComprobante
{
    public const int Columnas = 10;
    public const int Filas = 23;

    public int Elemento { get; init; }

    public string Tipo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>En un dato, el elemento (<c>elementosdefL.numero</c>) que lo llena.</summary>
    public int Numero { get; init; }

    public int PosicionX { get; init; }

    public int PosicionY { get; init; }

    public int AjusteX { get; init; }

    public int AjusteY { get; init; }

    /// <summary>0 oculto, 1 visible. En un dato, 1 es el rótulo, 2 el valor y 3 ambos.</summary>
    public int Habilitado { get; init; }

    public string Contenido { get; init; } = string.Empty;

    /// <summary>Letra del texto o del rótulo.</summary>
    public EstiloTexto Letra { get; init; } = new();

    /// <summary>Letra del valor de un dato.</summary>
    public EstiloTexto LetraValor { get; init; } = new();

    /// <summary>Separación entre rótulo y valor.</summary>
    public int Separacion { get; init; }

    /// <summary>Ubicación del valor respecto del rótulo: <c>H</c> al lado, <c>V</c> abajo.</summary>
    public string UbicacionValor { get; init; } = string.Empty;

    /// <summary>En un dato del detalle, máximo de líneas por columna.</summary>
    public int Lineas { get; init; }

    public int Ancho { get; init; }

    /// <summary>Grosor de una línea: <c>0.5</c>, <c>1.0</c>, <c>1.5</c> o <c>2.0</c>.</summary>
    public string Grosor { get; init; } = string.Empty;

    public bool Punteada { get; init; }

    /// <summary>Tamaño del logo en porcentaje.</summary>
    public int Escala { get; init; }

    /// <summary><c>#id</c> del logo en <c>imagenesL</c>; vacío sin imagen.</summary>
    public string Ubicacion { get; init; } = string.Empty;

    public bool EsDato => Tipo is "R" or "D";

    public bool EsImagen => Tipo == "I";

    public long? ImagenId =>
        Ubicacion.Length > 1 && long.TryParse(Ubicacion.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;
}

/// <summary>
/// Opciones de un comprobante. Las de los dos comparten <c>parametrosgloL.recibo1</c>:
/// <c>líneas0|copia0|líneas1|copia1</c>.
/// </summary>
public sealed record ConfiguracionComprobante
{
    public int LineasPorPagina { get; init; } = 50;

    public int PosicionSegundaCopia { get; init; }

    /// <summary>Como el legacy, si solo hay un par de valores sirve para los dos comprobantes.</summary>
    public static ConfiguracionComprobante Leer(int comprobante, string? texto)
    {
        var parts = (texto ?? string.Empty).Split('|');
        var start = comprobante == 1 && parts.Length > 2 ? 2 : 0;

        return new ConfiguracionComprobante
        {
            LineasPorPagina = TextoHoja.Numero(parts, start, 50),
            PosicionSegundaCopia = TextoHoja.Numero(parts, start + 1, 0),
        };
    }

    /// <summary>La cadena completa con estas opciones en <paramref name="comprobante"/> y las otras como estaban.</summary>
    public string ATexto(int comprobante, string? guardado)
    {
        var first = comprobante == 0 ? this : Leer(0, guardado);
        var second = comprobante == 1 ? this : Leer(1, guardado);

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{first.LineasPorPagina}|{first.PosicionSegundaCopia}|{second.LineasPorPagina}|{second.PosicionSegundaCopia}");
    }
}

public sealed record FormatoComprobante(
    IReadOnlyList<ElementoComprobante> Elementos, ConfiguracionComprobante Configuracion);
