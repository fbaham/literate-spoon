using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>
/// Reglas de <c>Menu63_DefinicionesConstituyentes</c>. No se porta el borrado masivo. Como en el legacy, el código de un
/// elemento constituyente no se puede cambiar.
/// </summary>
public sealed class ConstituyentesService : IConstituyentesService
{
    private static readonly (GrupoElemento Group, Permission Permission)[] Groups =
    [
        (GrupoElemento.TipoMuestra, Permission.TiposMuestra),
        (GrupoElemento.Seccion, Permission.Elemento2),
        (GrupoElemento.SubSeccion, Permission.Elemento3),
        (GrupoElemento.Categoria, Permission.Elemento4),
    ];

    private readonly IDefinicionesData _data;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<ElementoDetalleRequest> _elementValidator;
    private readonly IValidator<DefinicionElemento> _definitionValidator;
    private readonly ILogger<ConstituyentesService> _logger;

    public ConstituyentesService(
        IDefinicionesData data,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ElementoDetalleRequest> elementValidator,
        IValidator<DefinicionElemento> definitionValidator,
        ILogger<ConstituyentesService> logger)
    {
        _data = data;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _elementValidator = elementValidator;
        _definitionValidator = definitionValidator;
        _logger = logger;
    }

    public async Task<ConstituyentesSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        _authorization.EnsureCanAccess(Modulo.DefinicionesConstituyentes);

        var groups = new List<GrupoConstituyenteDto>();

        foreach (var (group, permission) in Groups)
        {
            if (!_authorization.HasPermission(permission))
            {
                continue;
            }

            if (group == GrupoElemento.TipoMuestra)
            {
                groups.Add(new GrupoConstituyenteDto(group, "Tipo de muestra", "Tipos de muestra"));
                continue;
            }

            var definition = await _data.FindDefinitionAsync((TipoElemento)(int)group, cancellationToken);
            groups.Add(new GrupoConstituyenteDto(
                group, definition?.Nombre ?? string.Empty, definition?.Plural ?? string.Empty));
        }

        return new ConstituyentesSettings(groups, await _data.GetReportFormatsAsync(cancellationToken));
    }

    public async Task RenameGroupAsync(
        GrupoElemento group, string nombre, string plural, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        if (group == GrupoElemento.TipoMuestra)
        {
            throw Invalid(nameof(group), "Los tipos de muestra no se renombran.");
        }

        // SinDefinir deja la columna "asociados" como está.
        var definition = new DefinicionElemento(nombre, plural, UsoAsociados.SinDefinir);
        await _definitionValidator.ValidateRequestAsync(definition, cancellationToken);

        await _data.UpdateDefinitionAsync(
            (TipoElemento)(int)group,
            definition with { Nombre = nombre.Trim(), Plural = plural.Trim() },
            cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Nombre del elemento {Number} modificado por {Actor}.", (int)group, ActorCode());
    }

    public async Task<IReadOnlyList<ElementoDetalle>> ListAsync(
        GrupoElemento group, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        return await _data.ListElementsAsync(group, cancellationToken);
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
        EnsureAccess(group);
        await _elementValidator.ValidateRequestAsync(new ElementoDetalleRequest(group, element), cancellationToken);

        if (group == GrupoElemento.Categoria
            && element.Codigo.Trim().Length > ElementoDetalleValidator.MaxCategoryCodeLength)
        {
            throw Invalid(nameof(element.Codigo), "El valor de una categoría admite hasta 2 caracteres.");
        }

        var normalized = Normalize(group, element);
        await _data.CreateElementAsync(group, normalized, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elemento {Number}/{Code} creado por {Actor}.", (int)group, normalized.Codigo, ActorCode());
    }

    public async Task UpdateAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);
        await _elementValidator.ValidateRequestAsync(new ElementoDetalleRequest(group, element), cancellationToken);

        var normalized = Normalize(group, element);
        await _data.UpdateElementAsync(group, normalized, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elemento {Number}/{Code} modificado por {Actor}.", (int)group, normalized.Codigo, ActorCode());
    }

    public async Task DeleteAsync(GrupoElemento group, string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        var element = await FindRequiredAsync(group, codigo, cancellationToken);
        await _data.DeleteElementAsync(group, element.Codigo, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elemento {Number}/{Code} eliminado por {Actor}.", (int)group, element.Codigo, ActorCode());
    }

    public async Task<IReadOnlyList<string>> GetExamsOfCategoryAsync(
        string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess(GrupoElemento.Categoria);

        var category = await FindRequiredAsync(GrupoElemento.Categoria, codigo, cancellationToken);

        return await _data.GetExamsOfCategoryAsync(category.Codigo, cancellationToken);
    }

    private static ElementoDetalle Normalize(GrupoElemento group, ElementoDetalle element)
    {
        var name = element.Nombre.Trim();
        var compact = element.Compacto.Trim();

        // Un tipo de muestra sin identificación usa su nombre, como en el legacy.
        if (group == GrupoElemento.TipoMuestra && compact.Length == 0)
        {
            compact = name.Length > ElementoDetalleValidator.MaxCompactLength
                ? name[..ElementoDetalleValidator.MaxCompactLength]
                : name;
        }

        return element with
        {
            Codigo = element.Codigo.Trim(),
            Nombre = name,
            Compacto = compact,
            Sigla = element.Sigla.Trim(),
        };
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private async Task<ElementoDetalle> FindRequiredAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken)
    {
        var element = string.IsNullOrWhiteSpace(codigo)
            ? null
            : await _data.FindElementAsync(group, codigo.Trim(), cancellationToken);

        return element ?? throw new NotFoundException("No se encontró el registro.");
    }

    private string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private void EnsureAccess(GrupoElemento group)
    {
        _authorization.EnsureCanAccess(Modulo.DefinicionesConstituyentes);

        if (!Groups.Any(g => g.Group == group && _authorization.HasPermission(g.Permission)))
        {
            throw new ForbiddenAccessException("No tiene permiso para este elemento.");
        }
    }
}
