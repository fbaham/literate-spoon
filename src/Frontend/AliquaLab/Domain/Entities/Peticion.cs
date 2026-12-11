using AliquaLab.Domain.Enums;

namespace AliquaLab.Domain.Entities;

/// <summary>Examen pedido en una orden (fila de <c>peticionesLAAAAMM</c>, identificada por orden y línea).</summary>
public sealed record Peticion
{
    /// <summary>Número interno de la orden.</summary>
    public long Unico { get; init; }

    /// <summary>Línea dentro de la orden, desde 1. En una orden nueva, 0 significa "asignar".</summary>
    public int Linea { get; init; }

    public string Examen { get; init; } = string.Empty;

    public string Observacion { get; init; } = string.Empty;

    public string Muestra { get; init; } = string.Empty;

    /// <summary>Texto del estado tal como está grabado.</summary>
    public string Estado { get; init; } = nameof(EstadoOrden.Ingresado);

    public EstadoOrden Situacion => EstadosOrden.Parse(Estado);

    public int Impreso { get; init; }

    public int Transmitido { get; init; }

    public long Costo { get; init; }

    public long Pago { get; init; }

    public string Forma { get; init; } = string.Empty;

    public string Prestador { get; init; } = string.Empty;

    public string Documento { get; init; } = string.Empty;

    public string FechaPago { get; init; } = string.Empty;

    public int Alterado { get; init; }

    public string Registro { get; init; } = string.Empty;

    public string Etiquetas { get; init; } = string.Empty;

    public string Condicion { get; init; } = string.Empty;

    public string FechaValidacion { get; init; } = string.Empty;

    public string Validador { get; init; } = string.Empty;

    /// <summary>Líneas de resultado en orden de <see cref="ResultadoExamen.Numero"/>.</summary>
    public IReadOnlyList<ResultadoExamen> Resultados { get; init; } = [];
}
