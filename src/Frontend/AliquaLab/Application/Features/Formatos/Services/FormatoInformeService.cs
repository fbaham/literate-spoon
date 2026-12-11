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
/// Reglas de <c>Menu54_FormatoInformes</c> y <c>Ventana_Distribucion</c>. Cambios: solo se graba lo modificado, un
/// formato en uso no se elimina y copiar ya no pasa por la tabla compartida <c>elementostmpL</c>.
/// </summary>
public sealed partial class FormatoInformeService : IFormatoInformeService
{
    public const int MaxImageBytes = 2 * 1024 * 1024;

    // Elementos de un formato nuevo: número, sección, tipo, nombre, columna, fila y origen.
    private static readonly (int Elemento, string Section, string Tipo, string Nombre, int X, int Y, int Numero)[]
        Template =
        [
            (0, "I", "I", "logo", 1, 1, 0),
            (1, "I", "T", "linea1", 3, 1, 0),
            (2, "I", "T", "linea2", 3, 2, 0),
            (3, "I", "T", "linea3", 3, 3, 0),
            (4, "I", "T", "linea4", 3, 4, 0),
            (5, "I", "T", "linea5", 3, 5, 0),
            (6, "I", "T", "linea6", 4, 1, 0),
            (7, "I", "T", "linea7", 4, 2, 0),
            (8, "I", "T", "linea8", 4, 3, 0),
            (9, "I", "I", "direccion", 5, 1, 0),
            (10, "E", "T", "subtitA", 1, 1, 0),
            (11, "E", "T", "subtitB", 4, 1, 0),
            (12, "E", "R", "parametro1", 1, 2, 1),
            (13, "E", "R", "parametro2", 1, 3, 5),
            (14, "E", "R", "parametro3", 1, 4, 6),
            (15, "E", "R", "parametro4", 1, 5, 7),
            (16, "E", "R", "parametro5", 1, 6, 8),
            (17, "E", "R", "parametro6", 1, 7, 9),
            (18, "E", "R", "parametro7", 1, 8, 10),
            (19, "E", "R", "parametro8", 4, 2, 30),
            (20, "E", "R", "parametro9", 4, 3, 27),
            (21, "E", "R", "parametro10", 4, 4, 28),
            (22, "E", "R", "parametro11", 4, 5, 29),
            (23, "E", "R", "parametro12", 4, 6, 31),
            (24, "E", "R", "parametro13", 4, 7, 32),
            (25, "E", "R", "parametro14", 4, 8, 34),
            (28, "E", "L", "marco1", 5, 1, 0),
            (29, "E", "L", "marco2", 5, 1, 0),
            (30, "P", "F", "firma", 4, 1, 0),
            (31, "P", "D", "literal1firma", 4, 4, 1),
            (32, "P", "D", "literal2firma", 4, 5, 2),
            (33, "P", "D", "literal3firma", 4, 6, 3),
            (34, "P", "T", "literal1pie", 1, 5, 0),
            (35, "P", "T", "literal2pie", 1, 6, 0),
            (36, "P", "I", "direccion", 5, 1, 0),
            (37, "P", "T", "literal1firma2", 1, 4, 0),
            (38, "P", "T", "literal2firma2", 1, 5, 0),
            (39, "P", "T", "literal3firma2", 1, 6, 0),
            (40, "P", "F", "firma2", 1, 1, 0),
        ];

    private readonly IFormatoInformeData _data;
    private readonly IPdfService _pdf;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<ElementoInforme> _elementValidator;
    private readonly IValidator<DistribucionInforme> _layoutValidator;
    private readonly ILogger<FormatoInformeService> _logger;

    public FormatoInformeService(
        IFormatoInformeData data,
        IPdfService pdf,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<ElementoInforme> elementValidator,
        IValidator<DistribucionInforme> layoutValidator,
        ILogger<FormatoInformeService> logger)
    {
        _data = data;
        _pdf = pdf;
        _authorization = authorization;
        _session = session;
        _elementValidator = elementValidator;
        _layoutValidator = layoutValidator;
        _logger = logger;
    }

    public async Task<OpcionesFormatoInforme> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return new OpcionesFormatoInforme(
            await _data.GetFormatsAsync(cancellationToken),
            await _data.GetFieldSourcesAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<ElementoInforme>> GetElementsAsync(
        int format, string section, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSection(section);

        return await _data.GetElementsAsync(format, section, cancellationToken);
    }

    public async Task<int> CreateAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var elements = Template
            .Select(t => new ElementoInforme
            {
                Elemento = t.Elemento,
                Seccion = t.Section,
                Tipo = t.Tipo,
                Nombre = t.Nombre,
                PosicionX = t.X,
                PosicionY = t.Y,
                Numero = t.Numero,
            })
            .ToList();

        var format = await _data.CreateAsync(elements, cancellationToken);
        Log("Formato de informe creado", format);

        return format;
    }

    public async Task DeleteAsync(int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (format == 0)
        {
            throw new ConflictException("Este formato no puede ser eliminado.");
        }

        await _data.DeleteAsync(format, cancellationToken);
        Log("Formato de informe eliminado", format);
    }

    public async Task CopyAsync(int source, int target, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (source == target)
        {
            throw Invalid("Elija un formato distinto del copiado.");
        }

        await _data.CopyAsync(source, target, cancellationToken);
        Log($"Formato de informe {source} copiado sobre el formato", target);
    }

    public async Task SaveSectionAsync(CambiosSeccion changes, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSection(changes.Seccion);

        var stored = (await _data.GetElementsAsync(changes.Formato, changes.Seccion, cancellationToken))
            .ToDictionary(e => e.Elemento);

        foreach (var image in changes.ImagenesNuevas)
        {
            if (!stored.TryGetValue(image.Key, out var target) || !target.EsImagen)
            {
                throw Invalid("Ese elemento no admite una imagen.");
            }

            if (image.Value.Length > MaxImageBytes)
            {
                throw Invalid("La imagen supera los 2 MB.");
            }

            if (!IsImage(image.Value))
            {
                throw Invalid("El archivo debe ser una imagen JPG, PNG, GIF, BMP o TIFF.");
            }
        }

        var modified = new List<ElementoInforme>();

        foreach (var element in changes.Elementos)
        {
            if (!stored.TryGetValue(element.Elemento, out var current))
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }

            if (element == current && !changes.ImagenesNuevas.ContainsKey(element.Elemento))
            {
                continue;
            }

            // La identidad del elemento sale de la base, no de lo que envía la pantalla.
            var value = element with { Seccion = current.Seccion, Tipo = current.Tipo, Nombre = current.Nombre };
            await _elementValidator.ValidateRequestAsync(value, cancellationToken);
            modified.Add(value);
        }

        if (modified.Count == 0)
        {
            return;
        }

        await _data.SaveElementsAsync(changes with { Elementos = modified }, cancellationToken);
        Log($"Sección {changes.Seccion} modificada en el formato de informe", changes.Formato);
    }

    public async Task<IReadOnlyList<string>> GetUsageAsync(int format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetUsageAsync(format, cancellationToken);
    }

    public async Task<DistribucionInforme> GetLayoutAsync(int? format, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return DistribucionInforme.Leer(await _data.GetLayoutAsync(format, cancellationToken));
    }

    public async Task SaveLayoutAsync(
        int? format, DistribucionInforme layout, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _layoutValidator.ValidateRequestAsync(layout, cancellationToken);
        await _data.SaveLayoutAsync(format, layout.ATexto(), cancellationToken);
        Log("Distribución del informe modificada en el formato", format);
    }

    public async Task<byte[]?> GetImageAsync(long id, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.FindImageAsync(id, cancellationToken);
    }

    internal static bool IsImage(byte[] content)
    {
        ReadOnlySpan<byte> data = content;

        return data.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            || data.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47])
            || data.StartsWith("GIF8"u8)
            || data.StartsWith("BM"u8)
            || data.StartsWith((ReadOnlySpan<byte>)[0x49, 0x49, 0x2A, 0x00])
            || data.StartsWith((ReadOnlySpan<byte>)[0x4D, 0x4D, 0x00, 0x2A]);
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("formato", message)]);
    }

    private static void EnsureSection(string section)
    {
        if (!SeccionInforme.Todas.Contains(section))
        {
            throw Invalid("La sección del informe no es válida.");
        }
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.FormatoInformes);
    }

    private void Log(string action, int? format)
    {
        _logger.LogInformation(
            "{Action} {Format} por {User}.", action, format?.ToString() ?? "general", _session.Current?.User.Codigo);
    }
}
