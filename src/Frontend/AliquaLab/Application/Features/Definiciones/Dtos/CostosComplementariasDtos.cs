using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Definiciones.Dtos;

public sealed record ElementoCostoDto(GrupoElemento Grupo, string Nombre);

/// <summary>Elemento complementario que el usuario puede editar.</summary>
public sealed record ElementoComplementarioDto(GrupoElemento Grupo, DefinicionComplementaria Definicion);

/// <param name="Elementos">Solo los que el perfil permite.</param>
/// <param name="Examenes">Exámenes habilitados, ordenados por identificación.</param>
public sealed record ComplementariasSettings(
    IReadOnlyList<ElementoComplementarioDto> Elementos, IReadOnlyList<ExamenAsociableDto> Examenes);
