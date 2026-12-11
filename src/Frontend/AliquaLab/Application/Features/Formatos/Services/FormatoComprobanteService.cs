using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Formatos.Services;

/// <summary>
/// Reglas de <c>Menu58_FormatoComprobantes</c>. Cambios: solo se graba lo modificado, en una transacción, y el logo
/// nuevo conserva su id, así el otro comprobante no queda apuntando a una imagen que ya no existe.
/// </summary>
public sealed class FormatoComprobanteService : IFormatoComprobanteService
{
    private readonly IFormatoComprobanteData _data;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoComprobante> _elementValidator;
    private readonly IValidator<ConfiguracionComprobante> _settingsValidator;
    private readonly ILogger<FormatoComprobanteService> _logger;

    public FormatoComprobanteService(
        IFormatoComprobanteData data,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<ElementoComprobante> elementValidator,
        IValidator<ConfiguracionComprobante> settingsValidator,
        ILogger<FormatoComprobanteService> logger)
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

    public async Task<FormatoComprobante> GetAsync(int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureFormat(format);

        return new FormatoComprobante(
            await _data.GetElementsAsync(format, cancellationToken),
            ConfiguracionComprobante.Leer(format, await _data.GetSettingsAsync(cancellationToken)));
    }

    public async Task SaveAsync(
        int format, FormatoComprobante value, byte[]? newLogo = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureFormat(format);

        var stored = (await _data.GetElementsAsync(format, cancellationToken)).ToDictionary(e => e.Elemento);
        int? logoElement = null;

        if (newLogo is not null)
        {
            logoElement = stored.Values.FirstOrDefault(e => e.EsImagen)?.Elemento
                ?? throw Invalid("El comprobante no tiene un elemento para el logo.");

            if (newLogo.Length > FormatoInformeService.MaxImageBytes)
            {
                throw Invalid("La imagen supera los 2 MB.");
            }

            if (!FormatoInformeService.IsImage(newLogo))
            {
                throw Invalid("El archivo debe ser una imagen JPG, PNG, GIF, BMP o TIFF.");
            }
        }

        var modified = new List<ElementoComprobante>();

        foreach (var element in value.Elementos)
        {
            if (!stored.TryGetValue(element.Elemento, out var current))
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }

            // El elemento del logo se graba siempre que haya imagen nueva, aunque no tenga otros cambios.
            if (element == current && element.Elemento != logoElement)
            {
                continue;
            }

            // La identidad del elemento sale de la base, no de lo que envía la pantalla.
            var changed = element with { Tipo = current.Tipo, Nombre = current.Nombre };

            if (changed != current)
            {
                await _elementValidator.ValidateRequestAsync(changed, cancellationToken);
            }

            // Los elementos sin ubicar traen una posición fuera de la grilla; solo se revisa al moverlos.
            if ((changed.PosicionX != current.PosicionX && changed.PosicionX is < 1 or > ElementoComprobante.Columnas)
                || (changed.PosicionY != current.PosicionY && changed.PosicionY is < 1 or > ElementoComprobante.Filas))
            {
                throw Invalid(
                    $"Elemento {changed.Elemento}: la columna va de 1 a {ElementoComprobante.Columnas} y la fila de 1 a "
                    + $"{ElementoComprobante.Filas}.");
            }

            modified.Add(changed);
        }

        if (logoElement is { } id && modified.All(e => e.Elemento != id))
        {
            modified.Add(stored[id]);
        }

        var text = await _data.GetSettingsAsync(cancellationToken);
        string? settings = null;

        if (value.Configuracion != ConfiguracionComprobante.Leer(format, text))
        {
            await _settingsValidator.ValidateRequestAsync(value.Configuracion, cancellationToken);
            settings = value.Configuracion.ATexto(format, text);

            // La columna admite 15 caracteres; el otro comprobante puede traer valores más largos.
            if (settings.Length > 15)
            {
                throw Invalid("Las opciones guardadas del otro comprobante no son válidas; corríjalas primero.");
            }
        }

        if (modified.Count == 0 && settings is null)
        {
            return;
        }

        await _data.SaveAsync(format, modified, settings, logoElement, newLogo, cancellationToken);
        _logger.LogInformation(
            "Formato de comprobante {Format} modificado por {User}.", format, _session.Current?.User.Codigo);
    }

    public async Task<byte[]?> GetImageAsync(long id, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.FindImageAsync(id, cancellationToken);
    }

    private static void EnsureFormat(int format)
    {
        if (format is not (0 or 1))
        {
            throw Invalid("El comprobante no es válido.");
        }
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("comprobante", message)]);
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.FormatoComprobantes);
    }
}
