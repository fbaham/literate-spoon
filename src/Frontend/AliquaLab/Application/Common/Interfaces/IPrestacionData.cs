using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Consultas de la definición de prestaciones.</summary>
public partial interface IPrestacionData
{
    /// <summary>El examen con ese código, o <c>null</c>.</summary>
    Task<Examen?> FindAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>Página de exámenes ordenados por nombre, y el total que cumple el filtro.</summary>
    Task<(IReadOnlyList<Examen> Items, int TotalCount)> ListAsync(
        TipoExamen? type, bool onlyEnabled, int skip, int take, CancellationToken cancellationToken = default);
}
