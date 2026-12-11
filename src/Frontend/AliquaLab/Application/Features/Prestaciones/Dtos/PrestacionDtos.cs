using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Prestaciones.Dtos;

/// <summary>Página de la lista de exámenes. Sin tipo trae todos.</summary>
public sealed record ExamenListRequest
{
    public TipoExamen? Tipo { get; init; }

    public bool SoloHabilitados { get; init; } = true;

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 50;
}

public sealed record ExamenListItemDto
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Compacto { get; init; } = string.Empty;

    public string Sigla { get; init; } = string.Empty;

    public TipoExamen Tipo { get; init; }

    public bool Habilitado { get; init; }

    public bool Urgente { get; init; }
}

public sealed record ExamenEstadisticaDto(int Cantidad, string Codigo, string Nombre);

/// <summary>Definición completa de un examen más los nombres de los códigos que referencia.</summary>
public sealed record ExamenDto
{
    public required Examen Definicion { get; init; }

    public string SeccionNombre { get; init; } = string.Empty;

    public string SubSeccionNombre { get; init; } = string.Empty;

    public string CategoriaNombre { get; init; } = string.Empty;

    public string MuestraNombre { get; init; } = string.Empty;

    public string GrupoNombre { get; init; } = string.Empty;

    public string SubGrupoNombre { get; init; } = string.Empty;

    /// <summary>Nombre compacto del examen adjunto.</summary>
    public string AdjuntoNombre { get; init; } = string.Empty;

    public IReadOnlyList<ExamenEstadisticaDto> Estadistica { get; init; } = [];
}
