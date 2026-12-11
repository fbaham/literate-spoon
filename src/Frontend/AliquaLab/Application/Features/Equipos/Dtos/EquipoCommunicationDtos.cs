namespace AliquaLab.Application.Features.Equipos.Dtos;

/// <summary>
/// Trozo recibido de un equipo que todavía no está grabado en la base. Es una clase (no record) para que los datos,
/// que pueden ser de pacientes, no salgan en un <c>ToString</c>.
/// </summary>
public sealed class TramaPendiente
{
    public required Guid Id { get; init; }

    public required int Instancia { get; init; }

    /// <summary>Hora de recepción en el calendario clínico.</summary>
    public required DateTime Recibida { get; init; }

    /// <summary>Orden de llegada dentro del día (<c>secuencia</c>); la primera de las filas que ocupa.</summary>
    public required int Secuencia { get; init; }

    public required string Datos { get; init; }
}

/// <summary>Fila de <c>instanciaslogLAAAAMM</c>.</summary>
/// <param name="Fecha"><c>AAAAMMDDhhmmss</c>.</param>
/// <param name="Agente">Quién la grabó; <see cref="AgentePropio"/> si fue AliquaLab.</param>
public sealed record EntradaRegistro(string Fecha, int Secuencia, string Agente, string Registro)
{
    public const string AgentePropio = "ALQ";

    public override string ToString() => $"{Fecha} #{Secuencia}";
}

/// <summary>Línea de <c>instanciasdetL</c> como se usa para cargar resultados.</summary>
/// <param name="Codigo">Los 20 caracteres con que comienza el resultado en la petición.</param>
public sealed record MapeoEquipo(
    int Linea, string IdTecnica, string Codigo, string Examen, string Formato, string Categoria, bool Habilitado);

/// <summary>Orden encontrada por el número que envía el equipo.</summary>
/// <param name="Tabla">Período <c>AAAAMM</c> de sus peticiones.</param>
public sealed record OrdenEncontrada(long Unico, string Tabla);

/// <summary>Línea de <c>peticionesLAAAAMM</c> con sus resultados (el primero es <c>resultado1</c>).</summary>
/// <param name="Cerrada">Validada, impresa o transmitida según sus otras columnas.</param>
public sealed record PeticionEquipo(
    int Linea, string Examen, string Sigla, string Estado, bool Cerrada, bool Comunicable,
    IReadOnlyList<string> Resultados);

/// <summary>Cambio de un resultado. Solo se aplica si la petición sigue abierta y el texto anterior no cambió.</summary>
/// <param name="Posicion">Número de la columna <c>resultadoN</c>.</param>
public sealed record CambioResultado(
    string Tabla, long Unico, int Linea, int Posicion, string Anterior, string Nuevo);

/// <summary>Auditoría que se graba en <c>logsLAAAAMM</c> junto con el cambio.</summary>
public sealed record AuditoriaCarga(string Fecha, string Detalle, string Usuario, string Estacion);

public enum SituacionResultado
{
    /// <summary>Se puede incorporar.</summary>
    Listo,

    /// <summary>Acaba de incorporarse.</summary>
    Cargado,

    /// <summary>La petición ya tiene ese mismo valor.</summary>
    SinCambios,

    NoCargado,
}

/// <summary>Resultado interpretado de las tramas y qué pasa (o pasaría) con él.</summary>
public sealed record ResultadoEquipo
{
    public string Orden { get; init; } = string.Empty;

    public string Item { get; init; } = string.Empty;

    public string Examen { get; init; } = string.Empty;

    public string Valor { get; init; } = string.Empty;

    public string ValorActual { get; init; } = string.Empty;

    public SituacionResultado Situacion { get; init; } = SituacionResultado.NoCargado;

    public string Motivo { get; init; } = string.Empty;

    public override string ToString() => $"{Examen}: {Situacion}";
}

public sealed record InformeCarga(IReadOnlyList<ResultadoEquipo> Resultados, IReadOnlyList<string> Avisos);

/// <summary>Qué interpretar: filas del registro, en orden, y la fecha con que se buscan las órdenes.</summary>
public sealed record SolicitudCarga
{
    public required int Instancia { get; init; }

    public required DateOnly Fecha { get; init; }

    public required IReadOnlyList<EntradaRegistro> Entradas { get; init; }

    /// <summary>Casilla "Fecha compacta" del legacy; cambia la posición del valor en el H9.</summary>
    public bool FechaCompacta { get; init; }
}

/// <param name="Detalle">Texto para el usuario.</param>
public sealed record EstadoRecepcion(bool Activa, string Detalle, DateTimeOffset? UltimaRecepcion);
