using System.Globalization;

namespace AliquaLab.Application.Features.Formatos.Dtos;

/// <summary>
/// Hoja impresa que se configura con una grilla de 20 elementos: las dos hojas de trabajo (<c>elementosinfL</c>,
/// sección H, conjunto 1 y 0) y el listado resumen (sección L, elementos 21 a 40).
/// </summary>
public enum HojaImpresa
{
    /// <summary>Datos de la orden arriba y exámenes abajo (conjunto 1, <c>parametrosgloL.hoja1</c>).</summary>
    PlanillaFormato1,

    /// <summary>Datos de la orden a la izquierda y exámenes a la derecha (conjunto 0, <c>hoja2</c>).</summary>
    PlanillaFormato2,

    /// <summary>Listado resumen (<c>listado1</c>).</summary>
    Listado,
}

/// <summary>Celdas de la grilla de 10 por 9 en que puede quedar un elemento.</summary>
public sealed record ZonaHoja(int ColumnaMinima, int ColumnaMaxima, int FilaMinima, int FilaMaxima)
{
    /// <summary>
    /// Como al arrastrar en el legacy: los datos de la orden (1 a 13) y la primera línea (16) van en las tres primeras
    /// columnas o filas; la segunda línea (17) y el detalle (18 a 20), en el resto; los textos 14 y 15, en cualquiera.
    /// </summary>
    public static ZonaHoja De(HojaImpresa hoja, int elemento)
    {
        var position = hoja == HojaImpresa.Listado ? elemento - 20 : elemento;
        var all = new ZonaHoja(1, 10, 1, 9);

        if (position is 14 or 15)
        {
            return all;
        }

        var isHeader = position <= 13 || position == 16;

        if (hoja == HojaImpresa.PlanillaFormato2)
        {
            return isHeader ? all with { ColumnaMaxima = 3 } : all with { ColumnaMinima = 4 };
        }

        return isHeader ? all with { FilaMaxima = 3 } : all with { FilaMinima = 4 };
    }
}

/// <summary>
/// Un elemento de la hoja. <c>Tipo</c>: <c>R</c> dato de la orden y <c>D</c> dato del examen (rótulo y valor),
/// <c>T</c> texto fijo y <c>L</c> línea o marco.
/// </summary>
public sealed record ElementoHoja
{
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

    /// <summary><c>Continua</c> o <c>Punteada</c>.</summary>
    public string TipoLinea { get; init; } = string.Empty;

    public int Ancho { get; init; }

    /// <summary>1 dibuja una línea; más, un marco.</summary>
    public int Alto { get; init; }

    public bool EsDato => Tipo is "R" or "D";
}

/// <summary>Opciones de una hoja de trabajo, guardadas como <c>líneas|separación|C o A|H, V o HV</c>.</summary>
public sealed record ConfiguracionPlanilla
{
    public int LineasPorPagina { get; init; } = 50;

    public int SeparacionOrdenes { get; init; } = 1;

    /// <summary>Posiciones continuas; si no, absolutas.</summary>
    public bool PosicionesContinuas { get; init; } = true;

    /// <summary>La hoja usa su propio formato.</summary>
    public bool FormatoPropio { get; init; }

    public static ConfiguracionPlanilla Leer(HojaImpresa hoja, string? texto)
    {
        var parts = (texto ?? string.Empty).Split('|');
        var initial = new ConfiguracionPlanilla();

        return new ConfiguracionPlanilla
        {
            LineasPorPagina = TextoHoja.Numero(parts, 0, initial.LineasPorPagina),
            SeparacionOrdenes = TextoHoja.Numero(parts, 1, initial.SeparacionOrdenes),
            PosicionesContinuas = parts.Length < 3 || parts[2] == "C",
            FormatoPropio = parts.Length > 3 && parts[3] == Marca(hoja),
        };
    }

    public string ATexto(HojaImpresa hoja)
    {
        var positions = PosicionesContinuas ? "C" : "A";
        var own = FormatoPropio ? Marca(hoja) : "HV";

        return string.Create(CultureInfo.InvariantCulture, $"{LineasPorPagina}|{SeparacionOrdenes}|{positions}|{own}");
    }

    private static string Marca(HojaImpresa hoja) => hoja == HojaImpresa.PlanillaFormato1 ? "H" : "V";
}

/// <summary>Opciones del listado resumen, guardadas como <c>líneas|separación|alto de línea|título</c>.</summary>
public sealed record ConfiguracionListado
{
    public int LineasPorPagina { get; init; } = 50;

    public int SeparacionPacientes { get; init; } = 1;

    public int AltoLinea { get; init; } = 12;

    public string Titulo { get; init; } = string.Empty;

    public static ConfiguracionListado Leer(string? texto)
    {
        var parts = (texto ?? string.Empty).Split('|');
        var initial = new ConfiguracionListado();

        return new ConfiguracionListado
        {
            LineasPorPagina = TextoHoja.Numero(parts, 0, initial.LineasPorPagina),
            SeparacionPacientes = TextoHoja.Numero(parts, 1, initial.SeparacionPacientes),
            AltoLinea = TextoHoja.Numero(parts, 2, initial.AltoLinea),
            Titulo = parts.Length > 3 ? parts[3] : string.Empty,
        };
    }

    public string ATexto()
    {
        return string.Create(
            CultureInfo.InvariantCulture, $"{LineasPorPagina}|{SeparacionPacientes}|{AltoLinea}|{Titulo}");
    }
}

/// <summary>Datos que pueden llenar los elementos: de la orden (<c>R</c>) y del examen (<c>D</c>).</summary>
public sealed record OrigenesHoja(IReadOnlyList<OrigenCampo> Orden, IReadOnlyList<OrigenCampo> Examen);

public sealed record FormatoPlanilla(IReadOnlyList<ElementoHoja> Elementos, ConfiguracionPlanilla Configuracion);

public sealed record FormatoListado(IReadOnlyList<ElementoHoja> Elementos, ConfiguracionListado Configuracion);

internal static class TextoHoja
{
    public static int Numero(string[] parts, int index, int fallback)
    {
        return index < parts.Length
            && int.TryParse(parts[index].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                ? n
                : fallback;
    }
}
