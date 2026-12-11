using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Usuarios.Dtos;

namespace AliquaLab.Application.Common.Web;

/// <summary>
/// Archivos de acceso web del servidor FTP (<c>procedencias.lab</c>, <c>medicos.lab</c>), con una línea
/// <c>código;nombre;acceso;#</c> por registro. El acceso es una clave: no sale de esta clase.
/// </summary>
internal static class WebAccessFile
{
    /// <summary>Servidor configurado en <c>Integrations:Ftp</c>.</summary>
    public const string Destination = "web";

    public const string Directory = "data";

    private const int MaxFieldLength = 50;

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    /// <summary>Lo publicado, indicando solo si cada registro tiene acceso. Vacío si no existe el archivo.</summary>
    public static async Task<IReadOnlyList<ProcedenciaWebDto>> ReadAsync(
        IFileTransfer files, string fileName, CancellationToken cancellationToken)
    {
        return (await DownloadAsync(files, fileName, cancellationToken))
            .Select(l => new ProcedenciaWebDto(l.Code, l.Name, l.Count, l.Access.Length > 0))
            .ToList();
    }

    /// <summary>Reemplaza el archivo. Un registro sin acceso nuevo conserva el publicado.</summary>
    /// <param name="each">Para los mensajes, p. ej. "Cada procedencia".</param>
    /// <param name="the">Para los mensajes, p. ej. "La procedencia".</param>
    /// <param name="ofThe">Para los mensajes, p. ej. "de la procedencia".</param>
    public static async Task PublishAsync(
        IFileTransfer files, string fileName, IReadOnlyList<ProcedenciaWebInput> items,
        (string Each, string The, string OfThe) wording, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);

        // Si no se puede leer lo publicado no se sube nada: se perderían los accesos.
        var published = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in await DownloadAsync(files, fileName, cancellationToken))
        {
            published.TryAdd(line.Code, line.Access);
        }

        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var content = new StringBuilder();

        foreach (var item in items)
        {
            var code = item.Codigo.Trim();
            var name = item.Nombre.Trim();
            var count = item.Cantidad.Trim();

            if (code.Length == 0 || name.Length == 0)
            {
                throw Invalid(nameof(item.Codigo), $"{wording.Each} necesita código y nombre.");
            }

            if (!codes.Add(code))
            {
                throw Invalid(nameof(item.Codigo), $"El código {code} está repetido.");
            }

            var access = item.NuevoAcceso.Length > 0 ? item.NuevoAcceso : published.GetValueOrDefault(code, string.Empty);

            if (access.Length == 0)
            {
                throw Invalid(nameof(item.NuevoAcceso), $"Falta el acceso {wording.OfThe} {code}.");
            }

            string[] fields = [code, name, access, count.Length > 0 ? count : "0"];

            if (fields.Any(f => f.Length > MaxFieldLength || f.Any(c => c == ';' || char.IsControl(c))))
            {
                throw Invalid(
                    nameof(item.Codigo), $"{wording.The} {code} tiene un campo demasiado largo o con punto y coma.");
            }

            content.Append(string.Join(';', fields)).Append("\r\n");
        }

        await WithTemporaryFileAsync(async path =>
        {
            await File.WriteAllTextAsync(path, content.ToString(), Utf8, cancellationToken);
            await files.UploadAsync(Destination, path, $"{Directory}/{fileName}", cancellationToken: cancellationToken);
            return true;
        });
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    /// <summary>El archivo tiene claves: se borra apenas se usa.</summary>
    private static async Task<T> WithTemporaryFileAsync<T>(Func<string, Task<T>> action)
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        try
        {
            return await action(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static async Task<List<WebLine>> DownloadAsync(
        IFileTransfer files, string fileName, CancellationToken cancellationToken)
    {
        var names = await files.ListAsync(Destination, Directory, cancellationToken);

        if (!names.Contains(fileName))
        {
            return [];
        }

        var text = await WithTemporaryFileAsync(async path =>
        {
            await files.DownloadAsync(
                Destination, $"{Directory}/{fileName}", path, cancellationToken: cancellationToken);
            return await File.ReadAllTextAsync(path, cancellationToken);
        });

        return text
            .Split('\n')
            .Select(line => line.TrimEnd('\r').Split(';'))
            .Where(f => f.Length >= 3)
            .Select(f => new WebLine(f[0], f[1], f[2], f.Length > 3 ? f[3] : "0"))
            .ToList();
    }

    /// <summary>Clase y no record para que el acceso no aparezca al convertirla en texto.</summary>
    private sealed class WebLine(string code, string name, string access, string count)
    {
        public string Code { get; } = code;

        public string Name { get; } = name;

        public string Access { get; } = access;

        public string Count { get; } = count;
    }
}
