using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Definiciones.Dtos;

/// <summary>Elemento adicional que el usuario puede editar.</summary>
public sealed record ElementoAdicionalDto(GrupoElemento Grupo, DefinicionAdicional Definicion);

/// <param name="Elementos">Solo los que el perfil permite.</param>
/// <param name="NombreCentro">Nombre configurado del elemento 1.</param>
/// <param name="Examenes">Prestaciones que se pueden asociar.</param>
/// <param name="Centros">Centros que se pueden asociar.</param>
/// <param name="PuedeUsarMedicosWeb">Administrador con el atributo de usuarios web.</param>
public sealed record DefinicionesAdicionalesSettings(
    IReadOnlyList<ElementoAdicionalDto> Elementos,
    string NombreCentro,
    IReadOnlyList<ExamenAsociableDto> Examenes,
    IReadOnlyList<CentroListItemDto> Centros,
    bool PuedeUsarMedicosWeb);
