using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Integrations.Devices;

namespace AliquaLab.Infrastructure.Documents.Labels;

/// <param name="OpenAttempts">Intentos de apertura del puerto. La escritura no se reintenta: duplicaría etiquetas.</param>
/// <param name="RetryDelay">Espera entre intentos.</param>
/// <param name="Timeout">Tiempo máximo de cada apertura y de la escritura.</param>
public sealed record LabelPrinterOptions(int OpenAttempts, TimeSpan RetryDelay, TimeSpan Timeout)
{
    public static LabelPrinterOptions Default { get; } = new(3, TimeSpan.FromMilliseconds(500), TimeSpan.FromSeconds(5));
}

/// <summary>
/// Imprime etiquetas según <c>parametroslocL.puerto</c>: puerto serie, paralelo, impresora compartida, o la cola
/// <c>etiquetasL</c> (puerto <c>R…</c>) que atiende otra estación.
/// </summary>
public sealed partial class LabelPrinter : ILabelPrinter
{
    private const int MaxQueuedCommandLength = 100;

    private readonly ILabelData _data;
    private readonly IReadOnlyList<ILabelPortChannel> _channels;
    private readonly LabelPrinterOptions _options;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private long _sequence = -1;

    public LabelPrinter(ILabelData data, IEnumerable<ILabelPortChannel> channels, LabelPrinterOptions? options = null)
    {
        _data = data;
        _channels = channels.ToList();
        _options = options ?? LabelPrinterOptions.Default;
    }

    public async Task PrintAsync(
        string station, IReadOnlyList<LabelContent> labels, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(station);
        ArgumentNullException.ThrowIfNull(labels);

        if (labels.Count == 0)
        {
            throw Invalid("No hay etiquetas para imprimir.");
        }

        var settings = await _data.FindStationSettingsAsync(station, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la estación \"{station}\".");

        var port = settings.Port.Trim();
        var queueName = port.StartsWith('R') ? port[1..] : null;
        var deviceName = queueName is null ? DeviceNameFor(port) : null;

        var elements = await _data.GetElementsAsync(settings.Format, cancellationToken);
        if (elements.Count == 0)
        {
            throw new NotFoundException($"No existe el formato de etiquetas {settings.Format}.");
        }

        // Todo se arma antes de enviar: un dato inválido no deja el lote a medias.
        var batch = labels.Select(label => EplLabelBuilder.Build(settings, elements, label)).ToList();

        if (queueName is not null)
        {
            await EnqueueAsync(station, queueName, batch, cancellationToken);
            return;
        }

        var bytes = Encoding.ASCII.GetBytes(string.Concat(batch.SelectMany(commands => commands)));
        await SendAsync(deviceName!, bytes, cancellationToken);
    }

    /// <summary>
    /// Nombre de dispositivo para el puerto configurado. Solo se aceptan puertos y recursos compartidos: el valor
    /// viene de la base y no debe servir para escribir en un archivo cualquiera.
    /// </summary>
    private static string DeviceNameFor(string port)
    {
        if (SerialOrParallel().IsMatch(port))
        {
            return port.ToUpperInvariant();
        }

        // Como el legacy: USBn se imprime por LPTn.
        if (Usb().Match(port) is { Success: true } usb)
        {
            return "LPT" + usb.Groups[1].Value;
        }

        if (SharedPrinter().IsMatch(port))
        {
            return port;
        }

        throw Invalid(port.Length == 0
            ? "La estación no tiene un puerto de etiquetas configurado."
            : "El puerto de etiquetas de la estación no es válido.");
    }

    private async Task EnqueueAsync(
        string station,
        string queueName,
        IReadOnlyList<IReadOnlyList<string>> batch,
        CancellationToken cancellationToken)
    {
        if (queueName.Length > 5)
        {
            throw Invalid("El nombre de la cola de etiquetas admite hasta 5 caracteres.");
        }

        if (batch.Any(commands => commands.Any(c => c.Length > MaxQueuedCommandLength)))
        {
            throw Invalid("Una línea de la etiqueta es demasiado larga para la cola de impresión.");
        }

        // Correlativo del legacy: estación × 1000 (o 1000) y sube con cada etiqueta de la sesión.
        var start = int.TryParse(station, NumberStyles.None, CultureInfo.InvariantCulture, out var code)
            ? code * 1000L
            : 1000L;

        var queued = batch
            .Select(commands => new QueuedLabel(commands, start + Interlocked.Increment(ref _sequence)))
            .ToList();

        await _data.EnqueueAsync(queued, queueName, cancellationToken);
    }

    private async Task SendAsync(string deviceName, byte[] bytes, CancellationToken cancellationToken)
    {
        var channel = _channels.FirstOrDefault(c => c.Handles(deviceName))
            ?? throw Invalid("El puerto de etiquetas de la estación no es válido.");

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var stream = await OpenWithRetriesAsync(channel, deviceName, cancellationToken);

            // La tarea es dueña del stream: si se agota el tiempo, lo cierra cuando la escritura termine.
            var write = Task.Run(
                () =>
                {
                    using (stream)
                    {
                        stream.Write(bytes);
                        stream.Flush();
                    }
                },
                CancellationToken.None);

            try
            {
                await write.WaitAsync(_options.Timeout, cancellationToken);
            }
            catch (Exception exception) when (IsDeviceFailure(exception))
            {
                throw new ConflictException(
                    $"No se pudo completar el envío a la impresora de etiquetas ({deviceName}). " +
                    "Revise cuántas etiquetas salieron antes de reimprimir.",
                    exception);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<Stream> OpenWithRetriesAsync(
        ILabelPortChannel channel, string deviceName, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            var open = Task.Run(() => channel.Open(deviceName, _options.Timeout), CancellationToken.None);

            try
            {
                return await open.WaitAsync(_options.Timeout, cancellationToken);
            }
            catch (Exception exception)
            {
                // Si la apertura termina después de abandonarla, el puerto no debe quedar tomado.
                _ = open.ContinueWith(
                    t => t.Result.Dispose(),
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnRanToCompletion,
                    TaskScheduler.Default);

                // Una apertura colgada no se reintenta: el dispositivo sigue ocupado por ella.
                if (!IsDeviceFailure(exception))
                {
                    throw;
                }

                if (exception is TimeoutException || attempt >= _options.OpenAttempts)
                {
                    throw new ConflictException(
                        $"No se pudo abrir la impresora de etiquetas ({deviceName}).", exception);
                }
            }

            await Task.Delay(_options.RetryDelay, cancellationToken);
        }
    }

    private static bool IsDeviceFailure(Exception exception)
    {
        return exception is IOException or UnauthorizedAccessException or TimeoutException
            or ArgumentException or InvalidOperationException;
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("label", message)]);
    }

    [GeneratedRegex(@"\A(COM[1-9][0-9]{0,2}|LPT[1-9])\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SerialOrParallel();

    [GeneratedRegex(@"\AUSB[0-9]*([1-9])\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Usb();

    // \\equipo\recurso, sin los espacios de dispositivos de Windows (\\.\ y \\?\) ni rutas más profundas.
    [GeneratedRegex(@"\A\\\\(?![.?]\\)[^\\/:*?""<>|\x00-\x1F]+\\(?!\.{1,2}\z)[^\\/:*?""<>|\x00-\x1F]+\z")]
    private static partial Regex SharedPrinter();
}
