using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Cotizaciones.Dtos;

/// <summary>Lo que se quiere cotizar.</summary>
public sealed record CotizacionCalculoRequest
{
    /// <summary>Elementos de costo elegidos (previsión, convenio, etc.): determinan la lista de precios.</summary>
    public IReadOnlyList<CondicionValor> Condiciones { get; init; } = [];

    /// <summary>Lista de precios elegida a mano; sin valor, la que asignen las relaciones.</summary>
    public int? Lista { get; init; }

    /// <summary>Códigos de los exámenes pedidos, en orden. Los adjuntos se agregan solos.</summary>
    public IReadOnlyList<string> Examenes { get; init; } = [];
}

public sealed record CotizacionInput
{
    public string IdPaciente { get; init; } = string.Empty;

    public CotizacionCalculoRequest Detalle { get; init; } = new();

    public string Observacion { get; init; } = string.Empty;
}

public sealed record CotizacionLineaDto(string Codigo, string Nombre, long Valor);

/// <param name="Lista">Número de la lista usada; 0 si ninguna relación asignó una.</param>
public sealed record CotizacionCalculoDto(int Lista, IReadOnlyList<CotizacionLineaDto> Lineas)
{
    public long Total => Lineas.Sum(l => l.Valor);
}

public sealed record CotizacionDto
{
    public required long Numero { get; init; }

    /// <summary>Nulo si el número guardado no es una fecha.</summary>
    public DateOnly? Fecha { get; init; }

    public string Hora { get; init; } = string.Empty;

    public required string IdPaciente { get; init; }

    public string Documento { get; init; } = string.Empty;

    public string NombrePaciente { get; init; } = string.Empty;

    public string Observacion { get; init; } = string.Empty;

    public bool Anulada { get; init; }

    public IReadOnlyList<CotizacionLineaDto> Lineas { get; init; } = [];

    public long Total => Lineas.Sum(l => l.Valor);
}

public sealed record CotizacionListItemDto(
    long Numero, DateOnly? Fecha, string Hora, string Documento, int Examenes, long Total, bool Anulada);

/// <summary>Maestros que necesita la pantalla.</summary>
public sealed record CotizacionOpcionesDto(
    IReadOnlyList<ListaPrecios> Listas,
    IReadOnlyList<CondicionPreciosDto> Condiciones,
    IReadOnlyList<OpcionDto> Examenes);
