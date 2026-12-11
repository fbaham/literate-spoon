using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Formatos.Services;

/// <summary>Reglas de <c>Menu56_FormatoListados</c>. Cambios: solo se graba lo modificado, en una transacción.</summary>
public sealed class FormatoListadoService : IFormatoListadoService
{
    private readonly IFormatoHojaData _data;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoHoja> _elementValidator;
    private readonly IValidator<ConfiguracionListado> _settingsValidator;
    private readonly ILogger<FormatoListadoService> _logger;

    public FormatoListadoService(
        IFormatoHojaData data,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<ElementoHoja> elementValidator,
        IValidator<ConfiguracionListado> settingsValidator,
        ILogger<FormatoListadoService> logger)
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

    public async Task<FormatoListado> GetAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return new FormatoListado(
            await _data.GetElementsAsync(HojaImpresa.Listado, cancellationToken),
            ConfiguracionListado.Leer(await _data.GetSettingsAsync(HojaImpresa.Listado, cancellationToken)));
    }

    public async Task SaveAsync(FormatoListado format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var modified = await CambiosHoja.GetModifiedAsync(
            _data, _elementValidator, HojaImpresa.Listado, format.Elementos, cancellationToken);
        var stored = ConfiguracionListado.Leer(
            await _data.GetSettingsAsync(HojaImpresa.Listado, cancellationToken));
        string? settings = null;

        if (format.Configuracion != stored)
        {
            await _settingsValidator.ValidateRequestAsync(format.Configuracion, cancellationToken);
            settings = format.Configuracion.ATexto();
        }

        if (modified.Count == 0 && settings is null)
        {
            return;
        }

        await _data.SaveAsync(HojaImpresa.Listado, modified, settings, cancellationToken);
        _logger.LogInformation("Formato de listados modificado por {User}.", _session.Current?.User.Codigo);
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.FormatoListados);
    }
}
