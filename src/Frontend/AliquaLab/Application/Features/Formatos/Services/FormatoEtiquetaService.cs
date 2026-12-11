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
/// Reglas de <c>Menu57_FormatoEtiquetas</c>. Cambios: solo se graba lo modificado, en una transacción, y no se elimina
/// un formato que use alguna estación.
/// </summary>
public sealed class FormatoEtiquetaService : IFormatoEtiquetaService
{
    /// <summary>Los formatos 1, 2 y 3 vienen con el sistema y no se eliminan.</summary>
    public const int LastBuiltInFormat = 3;

    private readonly IFormatoEtiquetaData _data;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoEtiqueta> _validator;
    private readonly ILogger<FormatoEtiquetaService> _logger;

    public FormatoEtiquetaService(
        IFormatoEtiquetaData data,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<ElementoEtiqueta> validator,
        ILogger<FormatoEtiquetaService> logger)
    {
        _data = data;
        _authorization = authorization;
        _session = session;
        _validator = validator;
        _logger = logger;
    }

    public async Task<OpcionesEtiquetas> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return new OpcionesEtiquetas(
            await _data.GetFormatsAsync(cancellationToken), await _data.GetSourcesAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<ElementoEtiqueta>> GetAsync(
        int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetElementsAsync(format, cancellationToken);
    }

    public async Task<int> CreateAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var format = await _data.CreateAsync(cancellationToken);
        Log("creado", format);

        return format;
    }

    public async Task CopyAsync(int source, int target, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (source == target)
        {
            throw Invalid("Elija un formato distinto del copiado.");
        }

        await _data.CopyAsync(source, target, cancellationToken);
        Log($"copiado desde el {source}", target);
    }

    public async Task DeleteAsync(int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (format <= LastBuiltInFormat)
        {
            throw Invalid("Este formato no puede ser eliminado.");
        }

        await _data.DeleteAsync(format, cancellationToken);
        Log("eliminado", format);
    }

    public async Task SaveAsync(
        int format, IReadOnlyList<ElementoEtiqueta> elements, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var stored = (await _data.GetElementsAsync(format, cancellationToken)).ToDictionary(e => e.Elemento);
        var modified = new List<ElementoEtiqueta>();

        foreach (var element in elements)
        {
            if (!stored.TryGetValue(element.Elemento, out var current))
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }

            if (element == current)
            {
                continue;
            }

            // La identidad del elemento sale de la base, no de lo que envía la pantalla.
            var value = element with { Tipo = current.Tipo, Nombre = current.Nombre };
            await _validator.ValidateRequestAsync(value, cancellationToken);

            // Una posición guardada fuera de la etiqueta no impide cambiar lo demás.
            if ((value.PosicionX != current.PosicionX && value.PosicionX is < 0 or > ElementoEtiqueta.ColumnaMaxima)
                || (value.PosicionY != current.PosicionY && value.PosicionY is < 0 or > ElementoEtiqueta.FilaMaxima))
            {
                throw Invalid(
                    $"{value.Nombre}: la posición horizontal va de 0 a {ElementoEtiqueta.ColumnaMaxima} y la vertical "
                    + $"de 0 a {ElementoEtiqueta.FilaMaxima}.");
            }

            modified.Add(value);
        }

        if (modified.Count == 0)
        {
            return;
        }

        await _data.SaveAsync(format, modified, cancellationToken);
        Log("modificado", format);
    }

    public async Task<IReadOnlyList<string>> GetStationsAsync(int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetStationsAsync(format, cancellationToken);
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("etiqueta", message)]);
    }

    private void Log(string action, int format)
    {
        _logger.LogInformation(
            "Formato de etiquetas {Format} {Action} por {User}.", format, action, _session.Current?.User.Codigo);
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.FormatoEtiquetas);
    }
}
