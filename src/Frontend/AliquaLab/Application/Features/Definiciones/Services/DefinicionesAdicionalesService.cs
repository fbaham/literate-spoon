using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>
/// Reglas de <c>Menu62_DefinicionesAdicionales</c> (elementos 5 a 7) sobre la base del laboratorio. No se portan el
/// borrado masivo ni el acceso que se grababa en la base web.
/// </summary>
public sealed partial class DefinicionesAdicionalesService : IDefinicionesAdicionalesService
{
    private static readonly (GrupoElemento Group, Permission Permission)[] Groups =
    [
        (GrupoElemento.Programa, Permission.Elemento5),
        (GrupoElemento.Prevision, Permission.Elemento6),
        (GrupoElemento.Medico, Permission.Elemento7),
    ];

    // Antes de este año no hay tablas mensuales de órdenes.
    private static readonly PeriodoMensual FirstPeriod = new(1990, 1);

    private readonly IDefinicionesData _data;
    private readonly IMonthlyTableResolver _tables;
    private readonly IFileTransfer _files;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<ElementoDetalleRequest> _elementValidator;
    private readonly IValidator<DefinicionAdicional> _definitionValidator;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<DefinicionesAdicionalesService> _logger;

    public DefinicionesAdicionalesService(
        IDefinicionesData data,
        IMonthlyTableResolver tables,
        IFileTransfer files,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ElementoDetalleRequest> elementValidator,
        IValidator<DefinicionAdicional> definitionValidator,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<DefinicionesAdicionalesService> logger)
    {
        _data = data;
        _tables = tables;
        _files = files;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _elementValidator = elementValidator;
        _definitionValidator = definitionValidator;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<DefinicionesAdicionalesSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        _authorization.EnsureCanAccess(Modulo.DefinicionesAdicionales);

        var elements = new List<ElementoAdicionalDto>();

        foreach (var (group, permission) in Groups)
        {
            if (!_authorization.HasPermission(permission))
            {
                continue;
            }

            var definition = await _data.FindAdditionalDefinitionAsync(group, cancellationToken)
                ?? new DefinicionAdicional(string.Empty, string.Empty, AsociacionElemento.Ninguna, false);
            elements.Add(new ElementoAdicionalDto(group, definition));
        }

        var center = await _data.FindDefinitionAsync(TipoElemento.Centro, cancellationToken);

        return new DefinicionesAdicionalesSettings(
            elements,
            center?.Nombre ?? string.Empty,
            await _data.GetAssignableExamsAsync(cancellationToken),
            await _data.ListCentrosAsync(cancellationToken),
            CanUseWebDoctors());
    }

    public async Task UpdateDefinitionAsync(
        GrupoElemento group, DefinicionAdicional definition, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);
        await _definitionValidator.ValidateRequestAsync(definition, cancellationToken);

        await _data.UpdateAdditionalDefinitionAsync(
            group,
            definition with { Nombre = definition.Nombre.Trim(), Plural = definition.Plural.Trim() },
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

        var normalized = Normalize(element);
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

        var normalized = Normalize(element);
        await _data.UpdateElementAsync(group, normalized, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elemento {Number}/{Code} modificado por {Actor}.", (int)group, normalized.Codigo, ActorCode());
    }

    public async Task ChangeCodeAsync(
        GrupoElemento group, string current, string replacement, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        var code = replacement?.Trim() ?? string.Empty;

        if (code.Length is 0 or > ElementoDetalleValidator.MaxCodeLength)
        {
            throw Invalid(nameof(replacement), "El código nuevo debe tener entre 1 y 5 caracteres.");
        }

        var element = await FindRequiredAsync(group, current, cancellationToken);

        if (string.Equals(element.Codigo, code, StringComparison.Ordinal))
        {
            return;
        }

        await _data.ChangeElementCodeAsync(
            group, element.Codigo, code, await OrderTablesAsync(cancellationToken), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elemento {Number}/{Code} cambiado al código {NewCode} por {Actor}.",
            (int)group, element.Codigo, code, ActorCode());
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

    public async Task MergeAsync(
        GrupoElemento group, string target, IReadOnlyCollection<string> sources,
        CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);

        var destination = (await FindRequiredAsync(group, target, cancellationToken)).Codigo;
        var merged = new List<string>();

        // El destino puede venir marcado junto con los demás, como en el legacy: se ignora.
        foreach (var source in sources)
        {
            var code = (await FindRequiredAsync(group, source, cancellationToken)).Codigo;

            if (!string.Equals(code, destination, StringComparison.OrdinalIgnoreCase)
                && !merged.Contains(code, StringComparer.OrdinalIgnoreCase))
            {
                merged.Add(code);
            }
        }

        if (merged.Count == 0)
        {
            throw Invalid(nameof(sources), "Marque al menos un registro distinto del que se conserva.");
        }

        await _data.MergeElementsAsync(
            group, destination, merged, await OrderTablesAsync(cancellationToken), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Elementos {Number}: {Sources} fusionados en {Target} por {Actor}.",
            (int)group, string.Join(", ", merged), destination, ActorCode());
    }

    private static ElementoDetalle Normalize(ElementoDetalle element)
    {
        return element with
        {
            Codigo = element.Codigo.Trim(),
            Nombre = element.Nombre.Trim(),
            Compacto = element.Compacto.Trim(),
            Asociados = element.Asociados.Select(c => c.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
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

    private Task<IReadOnlyList<MonthlyTable>> OrderTablesAsync(CancellationToken cancellationToken)
    {
        var lastPeriod = PeriodoMensual.From(_calendar.Today(_timeProvider)).AddMonths(12);

        return _tables.ResolveRangeAsync(TablaMensual.Ordenes, FirstPeriod, lastPeriod, cancellationToken);
    }

    private string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private void EnsureAccess(GrupoElemento group)
    {
        _authorization.EnsureCanAccess(Modulo.DefinicionesAdicionales);

        if (!Groups.Any(g => g.Group == group && _authorization.HasPermission(g.Permission)))
        {
            throw new ForbiddenAccessException("No tiene permiso para este elemento.");
        }
    }
}
