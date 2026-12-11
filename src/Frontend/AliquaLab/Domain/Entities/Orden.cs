using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Domain.Entities;

/// <summary>Orden de atención (fila de <c>ordenesLAAAAMM</c>) con sus peticiones.</summary>
public sealed record Orden
{
    /// <summary>Número del elemento que guarda la procedencia.</summary>
    public const int ElementoProcedencia = 1;

    /// <summary>Números de <c>elementoN</c> que tiene una orden.</summary>
    public static readonly IReadOnlyList<int> NumerosDeElemento = [ElementoProcedencia, 5, 6, 7, 8, 9, 10, 16];

    /// <summary>Número interno, único entre todas las órdenes. 0 en una orden sin grabar.</summary>
    public long Unico { get; init; }

    /// <summary>Número visible, según la numeración configurada. 0 en una orden sin grabar.</summary>
    public long Numero { get; init; }

    public DateOnly FechaAtencion { get; init; }

    /// <summary>Mes de las tablas donde está la orden.</summary>
    public PeriodoMensual Periodo { get; init; }

    public string IdPaciente { get; init; } = string.Empty;

    public string Cedula { get; init; } = string.Empty;

    /// <summary>Horas y fechas de atención, toma de muestra y recepción en el texto compuesto del legacy (<c>fh3d</c>).</summary>
    public string FechasHoras { get; init; } = string.Empty;

    /// <summary>Códigos de los elementos de la orden, por número (ver <see cref="NumerosDeElemento"/>).</summary>
    public IReadOnlyDictionary<int, string> Elementos { get; init; } = new Dictionary<int, string>();

    public string Procedencia => Elementos.GetValueOrDefault(ElementoProcedencia, string.Empty);

    public string Cuenta { get; init; } = string.Empty;

    public string Observacion { get; init; } = string.Empty;

    public bool Urgente { get; init; }

    /// <summary>Texto del estado tal como está grabado.</summary>
    public string Estado { get; init; } = nameof(EstadoOrden.Procesado);

    public EstadoOrden Situacion => EstadosOrden.Parse(Estado);

    public int Examenes { get; init; }

    public int Validados { get; init; }

    public int Transmitidos { get; init; }

    public int IndiceWeb { get; init; }

    public IReadOnlyList<Peticion> Peticiones { get; init; } = [];
}
