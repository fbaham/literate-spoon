using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>Alta, modificación y eliminación comunes a los elementos complementarios y de costos.</summary>
public abstract class ElementosServiceBase : IElementosService
{
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoDetalleRequest> _elementValidator;

    protected ElementosServiceBase(
        IDefinicionesData data,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ElementoDetalleRequest> elementValidator,
        ILogger logger)
    {
        Data = data;
        Lookups = lookups;
        _session = session;
        Authorization = authorization;
        _elementValidator = elementValidator;
        Logger = logger;
    }

    protected IDefinicionesData Data { get; }

    protected ILookupService Lookups { get; }

    protected IAuthorizationService Authorization { get; }

    protected ILogger Logger { get; }

    public async Task<IReadOnlyList<ElementoDetalle>> ListAsync(
        GrupoElemento group, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        return await Data.ListElementsAsync(group, cancellationToken);
    }

    public async Task<ElementoDetalle> GetAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        return await FindRequiredAsync(group, codigo, cancellationToken);
    }

    public async Task CreateAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default)
    {
        var prepared = await ValidateAsync(group, element, cancellationToken);

        await Data.CreateElementAsync(group, prepared, cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation("Elemento {Number}/{Code} creado por {Actor}.", (int)group, prepared.Codigo, ActorCode());
    }

    public async Task UpdateAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default)
    {
        var prepared = await ValidateAsync(group, element, cancellationToken);

        await Data.UpdateElementAsync(group, prepared, cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation(
            "Elemento {Number}/{Code} modificado por {Actor}.", (int)group, prepared.Codigo, ActorCode());
    }

    public async Task DeleteAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        var element = await FindRequiredAsync(group, codigo, cancellationToken);
        await Data.DeleteElementAsync(group, element.Codigo, cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation(
            "Elemento {Number}/{Code} eliminado por {Actor}.", (int)group, element.Codigo, ActorCode());
    }

    /// <summary>Falla si el usuario no puede editar ese elemento o el grupo no es de este servicio.</summary>
    protected abstract void EnsureAccess(GrupoElemento group);

    /// <summary>Ajustes propios del elemento antes de grabar.</summary>
    protected virtual Task<ElementoDetalle> PrepareAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken)
    {
        return Task.FromResult(element);
    }

    protected async Task<ElementoDetalle> FindRequiredAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken)
    {
        var element = string.IsNullOrWhiteSpace(codigo)
            ? null
            : await Data.FindElementAsync(group, codigo.Trim(), cancellationToken);

        return element ?? throw new NotFoundException("No se encontró el registro.");
    }

    protected string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private async Task<ElementoDetalle> ValidateAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken)
    {
        EnsureAccess(group);
        await _elementValidator.ValidateRequestAsync(new ElementoDetalleRequest(group, element), cancellationToken);

        return await PrepareAsync(
            group,
            element with
            {
                Codigo = element.Codigo.Trim(),
                Nombre = element.Nombre.Trim(),
                Compacto = element.Compacto.Trim(),
            },
            cancellationToken);
    }
}
