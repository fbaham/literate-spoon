using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Definiciones.Dtos;

/// <summary>Grupo constituyente que el usuario puede editar. Los tipos de muestra no se renombran.</summary>
public sealed record GrupoConstituyenteDto(GrupoElemento Grupo, string Nombre, string Plural);

/// <param name="Grupos">Solo los que el perfil permite.</param>
/// <param name="Formatos">Formatos propios que puede elegir una sección (además del global, 0).</param>
public sealed record ConstituyentesSettings(
    IReadOnlyList<GrupoConstituyenteDto> Grupos, IReadOnlyList<int> Formatos);
