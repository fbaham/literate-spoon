using System.Globalization;

namespace AliquaLab.Domain.Entities;

/// <summary>Clase de registro de <c>examenesdefL.tipo</c>.</summary>
public enum TipoExamen
{
    Desconocido,
    Prestacion,
    Caracteristica,
    Insumo,
    Antibiotico,
    Comentario,
}

/// <summary>Canales marcados como restringidos (<c>restringidoweb</c> es la suma de los bits).</summary>
[Flags]
public enum RestriccionWeb
{
    Ninguna = 0,
    Web = 1,
    Web2 = 2,
    Correo = 4,
}

/// <summary>Prestación que se cuenta en la estadística de otra, con su cantidad.</summary>
public sealed record ExamenEstadistica(int Cantidad, string Codigo);

/// <summary>
/// Definición de un examen o prestación (<c>examenesdefL</c>). Contiene las columnas que edita
/// <c>Menu71_PrestacionesDefinicion</c>; las demás de la tabla no se leen.
/// </summary>
public sealed class Examen
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Compacto { get; init; } = string.Empty;

    public string Sigla { get; init; } = string.Empty;

    public string Generico { get; init; } = string.Empty;

    public string Letra { get; init; } = string.Empty;

    /// <summary>Letra guardada en la base; ver <see cref="Tipo"/>.</summary>
    public string CodigoTipo { get; init; } = string.Empty;

    public TipoExamen Tipo => ParseTipo(CodigoTipo);

    public string Seccion { get; init; } = string.Empty;

    public string SubSeccion { get; init; } = string.Empty;

    public string Categoria { get; init; } = string.Empty;

    public string Muestra { get; init; } = string.Empty;

    /// <summary>Código del grupo de exámenes (columna <c>seleccion</c>).</summary>
    public string Grupo { get; init; } = string.Empty;

    public string SubGrupo { get; init; } = string.Empty;

    /// <summary>Código del examen adjunto.</summary>
    public string Adjunto { get; init; } = string.Empty;

    public string Asociado1 { get; init; } = string.Empty;

    public string Asociado2 { get; init; } = string.Empty;

    public bool Habilitado { get; init; }

    public bool Valorizado { get; init; }

    public bool Urgente { get; init; }

    /// <summary>Casilla "derivable" (columna <c>externalizable</c>).</summary>
    public bool Derivable { get; init; }

    /// <summary>Casilla "sin costo" (<c>costoadj = 0</c>).</summary>
    public bool SinCosto { get; init; }

    public bool Controlable { get; init; }

    public bool Recepcionable { get; init; }

    public bool Desvalidable { get; init; }

    public bool Integral { get; init; }

    public bool Planilla { get; init; }

    public bool ConEstructura { get; init; }

    /// <summary>Mayor que cero: el examen aparece en el filtro de restringidos.</summary>
    public int Excluido { get; init; }

    public bool RestringidoSeleccion { get; init; }

    public bool RestringidoResultados { get; init; }

    public bool RestringidoImpresion { get; init; }

    public bool RestringidoEstadistica { get; init; }

    public int RestringidoWeb { get; init; }

    public RestriccionWeb RestriccionesWeb => (RestriccionWeb)(RestringidoWeb & 7);

    /// <summary>0 no; 1 y 2 son las dos variantes de "desglosable".</summary>
    public int Desglosable { get; init; }

    /// <summary>0 no; 1 y 2 son las dos variantes de "repetible".</summary>
    public int Repetible { get; init; }

    /// <summary>0 no comunicable; 1 Hematología, 2 Química, 3 Hormonas, 9 Orina.</summary>
    public int Comunicable { get; init; }

    /// <summary>0 sin definir; 1 único, 2 por sección, 3 cualquiera, 4 extendido, 5 y 6 con pie propio (1F, 2F).</summary>
    public int Informe { get; init; }

    /// <summary>Plazo de entrega; un valor negativo indica que la casilla que lo acompaña está marcada.</summary>
    public int Entrega { get; init; }

    /// <summary>Plazo de aviso; el signo funciona igual que en <see cref="Entrega"/>.</summary>
    public int Aviso { get; init; }

    public string Plazo { get; init; } = string.Empty;

    public string Rango { get; init; } = string.Empty;

    public string Indicaciones { get; init; } = string.Empty;

    public int Factor { get; init; }

    public int Cupos { get; init; }

    public int Replicas { get; init; }

    public int Columnas { get; init; }

    /// <summary>Orden de impresión; 0 sin definir.</summary>
    public int Prioridad { get; init; }

    public int Parametros { get; init; }

    public int Elementos { get; init; }

    /// <summary>Texto <c>cantidad;código;cantidad;código</c>; ver <see cref="PrestacionesEstadistica"/>.</summary>
    public string Estadistica { get; init; } = string.Empty;

    public IReadOnlyList<ExamenEstadistica> PrestacionesEstadistica => ParseEstadistica(Estadistica);

    public static TipoExamen ParseTipo(string? code)
    {
        return code switch
        {
            "P" => TipoExamen.Prestacion,
            "C" => TipoExamen.Caracteristica,
            "I" => TipoExamen.Insumo,
            "A" => TipoExamen.Antibiotico,
            "R" => TipoExamen.Comentario,
            _ => TipoExamen.Desconocido,
        };
    }

    /// <summary>
    /// Lee los pares como el legacy: una cantidad que no es número vale 1. Un par incompleto (el legacy recorta el
    /// texto a 250 caracteres) se ignora.
    /// </summary>
    public static IReadOnlyList<ExamenEstadistica> ParseEstadistica(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [];
        }

        var parts = text.Split(';');
        var items = new List<ExamenEstadistica>(parts.Length / 2);

        for (var i = 0; i + 1 < parts.Length; i += 2)
        {
            var count = int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                ? value
                : 1;
            items.Add(new ExamenEstadistica(count, parts[i + 1]));
        }

        return items;
    }
}
