using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Formatos.Services;

/// <summary>Reglas de <c>Menu55_FormatoPlanillas</c>. Cambios: solo se graba lo modificado, en una transacción.</summary>
public sealed class FormatoPlanillaService : IFormatoPlanillaService
{
    private readonly IFormatoHojaData _data;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoHoja> _elementValidator;
    private readonly IValidator<ConfiguracionPlanilla> _settingsValidator;
    private readonly ILogger<FormatoPlanillaService> _logger;

    public FormatoPlanillaService(
        IFormatoHojaData data,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<ElementoHoja> elementValidator,
        IValidator<ConfiguracionPlanilla> settingsValidator,
        ILogger<FormatoPlanillaService> logger)
    {
        _data = data;
        _authorization = authorization;
        _session = session;
        _elementValidator = elementValidator;
        _settingsValidator = settingsValidator;
        _logger = logger;
    }

    public async Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetSourcesAsync(cancellationToken);
    }

    public async Task<FormatoPlanilla> GetAsync(HojaImpresa sheet, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSheet(sheet);

        return new FormatoPlanilla(
            await _data.GetElementsAsync(sheet, cancellationToken),
            ConfiguracionPlanilla.Leer(sheet, await _data.GetSettingsAsync(sheet, cancellationToken)));
    }

    public async Task SaveAsync(
        HojaImpresa sheet, FormatoPlanilla format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSheet(sheet);

        var modified = await CambiosHoja.GetModifiedAsync(
            _data, _elementValidator, sheet, format.Elementos, cancellationToken);
        var stored = ConfiguracionPlanilla.Leer(sheet, await _data.GetSettingsAsync(sheet, cancellationToken));
        string? settings = null;

        if (format.Configuracion != stored)
        {
            await _settingsValidator.ValidateRequestAsync(format.Configuracion, cancellationToken);
            settings = format.Configuracion.ATexto(sheet);
        }

        if (modified.Count == 0 && settings is null)
        {
            return;
        }

        await _data.SaveAsync(sheet, modified, settings, cancellationToken);
        _logger.LogInformation(
            "Formato de planilla {Sheet} modificado por {User}.", sheet, _session.Current?.User.Codigo);
    }

    private static void EnsureSheet(HojaImpresa sheet)
    {
        if (sheet is not (HojaImpresa.PlanillaFormato1 or HojaImpresa.PlanillaFormato2))
        {
            throw new ValidationException([new ValidationError("hoja", "La hoja de trabajo no es válida.")]);
        }
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.FormatoPlanillas);
    }
}
