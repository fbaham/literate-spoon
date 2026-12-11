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
/// Reglas de <c>Menu61_DefinicionesBasicas</c> sobre la base del laboratorio. No se portan el borrado masivo, la
/// réplica en la base <c>histopatologia</c> ni los datos de acceso y correlativo web (están en otra base).
/// </summary>
public sealed class DefinicionesBasicasService : IDefinicionesBasicasService
{
    // Antes de este año no hay tablas mensuales de órdenes.
    private static readonly PeriodoMensual FirstPeriod = new(1990, 1);

    private readonly IDefinicionesData _data;
    private readonly IMonthlyTableResolver _tables;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<Centro> _centroValidator;
    private readonly IValidator<DefinicionElemento> _definitionValidator;
    private readonly IValidator<AgrupacionCentros> _groupValidator;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<DefinicionesBasicasService> _logger;

    public DefinicionesBasicasService(
        IDefinicionesData data,
        IMonthlyTableResolver tables,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<Centro> centroValidator,
        IValidator<DefinicionElemento> definitionValidator,
        IValidator<AgrupacionCentros> groupValidator,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<DefinicionesBasicasService> logger)
    {
        _data = data;
        _tables = tables;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _centroValidator = centroValidator;
        _definitionValidator = definitionValidator;
        _groupValidator = groupValidator;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<DefinicionesBasicasSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var definition = await _data.FindDefinitionAsync(TipoElemento.Centro, cancellationToken)
            ?? new DefinicionElemento(string.Empty, string.Empty, UsoAsociados.SinDefinir);

        return new DefinicionesBasicasSettings(
            definition,
            await _data.GetReportFormatsAsync(cancellationToken),
            await _data.GetAssignableExamsAsync(cancellationToken));
    }

    public async Task UpdateDefinitionAsync(DefinicionElemento definition, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _definitionValidator.ValidateRequestAsync(definition, cancellationToken);

        await _data.UpdateDefinitionAsync(
            TipoElemento.Centro,
            definition with { Nombre = definition.Nombre.Trim(), Plural = definition.Plural.Trim() },
            cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Nombre del elemento 1 modificado por {Actor}.", ActorCode());
    }

    public Task<IReadOnlyList<CentroListItemDto>> ListCentrosAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return _data.ListCentrosAsync(cancellationToken);
    }

    public async Task<Centro> GetCentroAsync(string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await FindRequiredAsync(codigo, cancellationToken);
    }

    public async Task CreateCentroAsync(Centro centro, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _centroValidator.ValidateRequestAsync(centro, cancellationToken);

        var normalized = Normalize(centro);
        await _data.CreateCentroAsync(normalized, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Centro {Code} creado por {Actor}.", normalized.Codigo, ActorCode());
    }

    public async Task UpdateCentroAsync(Centro centro, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _centroValidator.ValidateRequestAsync(centro, cancellationToken);

        var normalized = Normalize(centro);
        await _data.UpdateCentroAsync(normalized, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Centro {Code} modificado por {Actor}.", normalized.Codigo, ActorCode());
    }

    public async Task ChangeCentroCodeAsync(
        string current, string replacement, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var code = replacement?.Trim() ?? string.Empty;

        if (code.Length is 0 or > CentroValidator.MaxCodeLength)
        {
            throw Invalid(nameof(replacement), "El código nuevo debe tener entre 1 y 5 caracteres.");
        }

        var centro = await FindRequiredAsync(current, cancellationToken);

        if (string.Equals(centro.Codigo, code, StringComparison.Ordinal))
        {
            return;
        }

        await _data.ChangeCentroCodeAsync(
            centro.Codigo, code, await OrderTablesAsync(cancellationToken), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Centro {Code} cambiado al código {NewCode} por {Actor}.", centro.Codigo, code, ActorCode());
    }

    public async Task DeleteCentroAsync(string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var centro = await FindRequiredAsync(codigo, cancellationToken);
        await _data.DeleteCentroAsync(centro.Codigo, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Centro {Code} eliminado por {Actor}.", centro.Codigo, ActorCode());
    }

    public async Task MergeCentrosAsync(
        string target, IReadOnlyCollection<string> sources, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var destination = (await FindRequiredAsync(target, cancellationToken)).Codigo;
        var merged = new List<string>();

        // El destino puede venir marcado junto con los demás, como en el legacy: se ignora.
        foreach (var source in sources)
        {
            var code = (await FindRequiredAsync(source, cancellationToken)).Codigo;

            if (!string.Equals(code, destination, StringComparison.OrdinalIgnoreCase)
                && !merged.Contains(code, StringComparer.OrdinalIgnoreCase))
            {
                merged.Add(code);
            }
        }

        if (merged.Count == 0)
        {
            throw Invalid(nameof(sources), "Marque al menos un centro distinto del que se conserva.");
        }

        await _data.MergeCentrosAsync(
            destination, merged, await OrderTablesAsync(cancellationToken), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation(
            "Centros {Sources} fusionados en {Target} por {Actor}.", string.Join(", ", merged), destination, ActorCode());
    }

    public Task<IReadOnlyList<AgrupacionCentros>> ListGroupsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return _data.ListGroupsAsync(cancellationToken);
    }

    public async Task<string> CreateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _groupValidator.ValidateRequestAsync(group, cancellationToken);

        var code = await _data.CreateGroupAsync(Normalize(group), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Agrupación {Code} creada por {Actor}.", code, ActorCode());

        return code;
    }

    public async Task UpdateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _groupValidator.ValidateRequestAsync(group, cancellationToken);

        await _data.UpdateGroupAsync(Normalize(group), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Agrupación {Code} modificada por {Actor}.", group.Codigo, ActorCode());
    }

    public async Task DeleteGroupAsync(string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        await _data.DeleteGroupAsync(codigo, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Agrupación {Code} eliminada por {Actor}.", codigo, ActorCode());
    }

    private static Centro Normalize(Centro centro)
    {
        return centro with
        {
            Codigo = centro.Codigo.Trim(),
            Nombre = centro.Nombre.Trim(),
            Compacto = centro.Compacto.Trim(),
            Examenes = centro.Examenes.Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
        };
    }

    private static AgrupacionCentros Normalize(AgrupacionCentros group)
    {
        return group with
        {
            Nombre = group.Nombre.Trim(),
            Cupos = group.Cupos.Trim(),
            Ubicacion = group.Ubicacion.Trim(),
            Centros = group.Centros.Select(c => c.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
        };
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private async Task<Centro> FindRequiredAsync(string codigo, CancellationToken cancellationToken)
    {
        var centro = string.IsNullOrWhiteSpace(codigo)
            ? null
            : await _data.FindCentroAsync(codigo.Trim(), cancellationToken);

        return centro ?? throw new NotFoundException("No se encontró el centro.");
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

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.DefinicionesBasicas);
    }
}
