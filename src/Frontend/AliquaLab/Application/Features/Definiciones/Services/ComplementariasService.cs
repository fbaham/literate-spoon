using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>
/// Reglas de <c>Menu65_DefinicionesComplementarias</c> (elementos 8, 9, 10 y 16). No se portan el borrado masivo ni el
/// acceso web de cada registro (columna <c>base</c> y tablas <c>elementosNL</c> de la base web).
/// </summary>
public sealed class ComplementariasService : ElementosServiceBase, IComplementariasService
{
    private static readonly (GrupoElemento Group, Permission Permission)[] Groups =
    [
        (GrupoElemento.Complementario8, Permission.Elemento8),
        (GrupoElemento.Complementario9, Permission.Elemento9),
        (GrupoElemento.Complementario10, Permission.Elemento10),
        (GrupoElemento.Complementario16, Permission.Elemento16),
    ];

    // Antes de este año no hay tablas mensuales de órdenes.
    private static readonly PeriodoMensual FirstPeriod = new(1990, 1);

    private readonly IMonthlyTableResolver _tables;
    private readonly IValidator<DefinicionComplementaria> _definitionValidator;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;

    public ComplementariasService(
        IDefinicionesData data,
        IMonthlyTableResolver tables,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<ElementoDetalleRequest> elementValidator,
        IValidator<DefinicionComplementaria> definitionValidator,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<ComplementariasService> logger)
        : base(data, lookups, session, authorization, elementValidator, logger)
    {
        _tables = tables;
        _definitionValidator = definitionValidator;
        _timeProvider = timeProvider;
        _calendar = calendar;
    }

    public async Task<ComplementariasSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        Authorization.EnsureCanAccess(Modulo.DefinicionesComplementarias);

        var elements = new List<ElementoComplementarioDto>();

        foreach (var (group, permission) in Groups)
        {
            if (!Authorization.HasPermission(permission))
            {
                continue;
            }

            var definition = await Data.FindComplementaryDefinitionAsync(group, cancellationToken)
                ?? new DefinicionComplementaria(string.Empty, string.Empty, string.Empty);
            elements.Add(new ElementoComplementarioDto(group, definition));
        }

        var exams = await Data.GetAssignableExamsAsync(cancellationToken);

        return new ComplementariasSettings(
            elements, exams.OrderBy(e => e.Compacto, StringComparer.CurrentCultureIgnoreCase).ToList());
    }

    public async Task UpdateDefinitionAsync(
        GrupoElemento group, DefinicionComplementaria definition, CancellationToken cancellationToken = default)
    {
        EnsureAccess(group);
        await _definitionValidator.ValidateRequestAsync(definition, cancellationToken);

        await Data.UpdateComplementaryDefinitionAsync(
            group,
            new DefinicionComplementaria(
                definition.Nombre.Trim(), definition.Plural.Trim(), definition.ExamenObligatorio.Trim()),
            cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation("Nombre del elemento {Number} modificado por {Actor}.", (int)group, ActorCode());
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

        await Data.ChangeElementCodeAsync(
            group, element.Codigo, code, await OrderTablesAsync(cancellationToken), cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation(
            "Elemento {Number}/{Code} cambiado al código {NewCode} por {Actor}.",
            (int)group, element.Codigo, code, ActorCode());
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

        await Data.MergeElementsAsync(
            group, destination, merged, await OrderTablesAsync(cancellationToken), cancellationToken);
        Lookups.Invalidate();
        Logger.LogInformation(
            "Elementos {Number}: {Sources} fusionados en {Target} por {Actor}.",
            (int)group, string.Join(", ", merged), destination, ActorCode());
    }

    protected override void EnsureAccess(GrupoElemento group)
    {
        Authorization.EnsureCanAccess(Modulo.DefinicionesComplementarias);

        if (!Groups.Any(g => g.Group == group && Authorization.HasPermission(g.Permission)))
        {
            throw new ForbiddenAccessException("No tiene permiso para este elemento.");
        }
    }

    /// <summary>
    /// Si el elemento es obligatorio para un examen, la identificación es su posición: un texto que no es un número
    /// entero queda en 0, como en el legacy.
    /// </summary>
    protected override async Task<ElementoDetalle> PrepareAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken)
    {
        var definition = await Data.FindComplementaryDefinitionAsync(group, cancellationToken);

        if (string.IsNullOrEmpty(definition?.ExamenObligatorio))
        {
            return element with { Posicion = null };
        }

        var position = long.TryParse(
            element.Compacto, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
            ? number
            : 0;

        return element with { Compacto = position.ToString(CultureInfo.InvariantCulture), Posicion = position };
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private Task<IReadOnlyList<MonthlyTable>> OrderTablesAsync(CancellationToken cancellationToken)
    {
        var lastPeriod = PeriodoMensual.From(_calendar.Today(_timeProvider)).AddMonths(12);

        return _tables.ResolveRangeAsync(TablaMensual.Ordenes, FirstPeriod, lastPeriod, cancellationToken);
    }
}
