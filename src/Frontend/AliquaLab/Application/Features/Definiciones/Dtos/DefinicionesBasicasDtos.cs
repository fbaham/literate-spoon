using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Features.Definiciones.Dtos;

public sealed record CentroListItemDto(string Codigo, string Nombre, string Compacto, bool Habilitado);

public sealed record ExamenAsociableDto(string Codigo, string Compacto);

/// <param name="Definicion">Nombre configurado del elemento 1.</param>
/// <param name="Formatos">Formatos propios que se pueden elegir (además del global, 0).</param>
/// <param name="Examenes">Prestaciones que se pueden asociar a un centro.</param>
public sealed record DefinicionesBasicasSettings(
    DefinicionElemento Definicion,
    IReadOnlyList<int> Formatos,
    IReadOnlyList<ExamenAsociableDto> Examenes);
