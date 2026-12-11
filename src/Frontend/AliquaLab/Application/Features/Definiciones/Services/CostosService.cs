using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>
/// Reglas de <c>Menu64_DefinicionesdeCostos</c> (elementos 21 a 23). Las órdenes no guardan estos elementos, así que
/// no hay cambio de código ni fusión.
/// </summary>
public sealed class CostosService : ElementosServiceBase, ICostosService
{
    private const int MaxElementNameLength = 50;

    private static readonly GrupoElemento[] Groups =
        [GrupoElemento.Costo21, GrupoElemento.Costo22, GrupoElemento.Costo23];

    public CostosService(
        IDefinicionesData data,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ElementoDetalleRequest> elementValidator,
        ILogger<CostosService> logger)
        : base(data, lookups, session, authorization, elementValidator, logger)
    {
    }

    public async Task<IReadOnlyList<ElementoCostoDto>> GetElementsAsync(CancellationToken cancellationToken = default)
    {
        Authorization.EnsureCanAccess(Modulo.DefinicionesCostos);

        var elements = new List<ElementoCostoDto>();

        foreach (var group in Groups)
        {
            elements.Add(new ElementoCostoDto(
                group, await Data.FindCostNameAsync(group, cancellationToken) ?? string.Empty));
        }

        return elements;
    }

    public async Task RenameAsync(GrupoElemento group, string name, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        var trimmed = name?.Trim() ?? string.Empty;

        if (trimmed.Length is 0 or > MaxElementNameLength)
        {
            throw new ValidationException(
                [new ValidationError(nameof(name), "El nombre debe tener entre 1 y 50 caracteres.")]);
        }

        await Data.UpdateCostNameAsync(group, trimmed, cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation("Nombre del elemento {Number} modificado por {Actor}.", (int)group, ActorCode());
    }

    protected override void EnsureAccess(GrupoElemento group)
    {
        Authorization.EnsureCanAccess(Modulo.DefinicionesCostos);

        if (!Groups.Contains(group))
        {
            throw new ForbiddenAccessException("No tiene permiso para este elemento.");
        }
    }
}
