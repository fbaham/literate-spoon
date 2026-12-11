using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Definiciones de costos (reemplaza <c>Menu64_DefinicionesdeCostos</c>): elementos 21 a 23.</summary>
public class CostosForm : ElementosForm
{
    private readonly ICostosService _costs;
    private IReadOnlyList<ElementoCostoDto> _items = [];

    public CostosForm(ICostosService costs, IFormFactory forms, ILogger<CostosForm> logger)
        : base(costs, forms, logger)
    {
        _costs = costs;
        Name = "CostosForm";
        Text = "AliquaLab - Definiciones de elementos de costos";
    }

    protected override async Task<IReadOnlyList<(GrupoElemento Group, string Title)>> LoadGroupsAsync(
        CancellationToken cancellationToken)
    {
        _items = await _costs.GetElementsAsync(cancellationToken);

        return _items
            .Select(i => (i.Grupo, i.Nombre.Trim().Length > 0 ? i.Nombre.Trim() : $"Elemento {(int)i.Grupo}"))
            .ToList();
    }

    protected override void ShowDefinition(GrupoElemento group)
    {
        NameTextBox.Text = _items.FirstOrDefault(i => i.Grupo == group)?.Nombre ?? string.Empty;
    }

    protected override Task SaveDefinitionAsync(GrupoElemento group, CancellationToken cancellationToken)
    {
        return _costs.RenameAsync(group, NameTextBox.Text, cancellationToken);
    }
}
