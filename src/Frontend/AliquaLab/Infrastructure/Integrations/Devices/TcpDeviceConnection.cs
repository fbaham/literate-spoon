using System.Net;
using System.Net.Sockets;
using System.Text;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Una conexión TCP abierta: lectura en segundo plano y envíos de a uno. Nunca registra el contenido.</summary>
internal sealed class TcpDeviceConnection(TcpClient client, DeviceOptions options, ILogger logger)
{
    private static readonly AsyncLocal<bool> InCallback = new();

    private readonly NetworkStream _stream = client.GetStream();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly CancellationTokenSource _closing = new();
    private long _unansweredBytes;
    private int _closed;
    private Task _completion = Task.CompletedTask;

    public IPEndPoint RemoteEndPoint { get; } = (IPEndPoint)client.Client.RemoteEndPoint!;

    public bool IsClosed => Volatile.Read(ref _closed) != 0;

    public static byte[] Encode(string data, DeviceOptions options)
    {
        ArgumentNullException.ThrowIfNull(data);
        var payload = Encoding.ASCII.GetBytes(data);
        return payload.Length <= options.MaxMessageBytes
            ? payload
            : throw new ArgumentException($"El mensaje excede el máximo de {options.MaxMessageBytes} bytes.", nameof(data));
    }

    public void Start(Action connected, Action<string> received, Action closed)
    {
        _completion = Task.Run(() => ReadAsync(connected, received, closed));
    }

    /// <summary>
    /// Espera el fin de la lectura. Desde un manejador de eventos no espera, porque se bloquearía a sí misma.
    /// </summary>
    public Task WaitAsync() => InCallback.Value ? Task.CompletedTask : _completion;

    public async Task SendAsync(byte[] payload, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _closing.Token);
        limit.CancelAfter(TimeSpan.FromSeconds(options.TimeoutSeconds));

        try
        {
            await _sendLock.WaitAsync(limit.Token).ConfigureAwait(false);
            try
            {
                Interlocked.Exchange(ref _unansweredBytes, 0);
                await _stream.WriteAsync(payload, limit.Token).ConfigureAwait(false);
            }
            finally
            {
                _sendLock.Release();
            }
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or OperationCanceledException)
        {
            // Un envío a medias deja el flujo inservible.
            Close();
            cancellationToken.ThrowIfCancellationRequested();
            throw new IOException("No se pudo enviar al equipo: la conexión se cerró o no respondió a tiempo.", ex);
        }
    }

    public void Close()
    {
        if (Interlocked.Exchange(ref _closed, 1) != 0)
        {
            return;
        }

        _closing.Cancel();
        client.Dispose();
    }

    private async Task ReadAsync(Action connected, Action<string> received, Action closed)
    {
        var buffer = new byte[4096];
        try
        {
            Notify(connected);
            while (!IsClosed)
            {
                var count = await _stream.ReadAsync(buffer, _closing.Token).ConfigureAwait(false);
                if (count == 0)
                {
                    break;
                }

                if (Interlocked.Add(ref _unansweredBytes, count) > options.MaxMessageBytes)
                {
                    logger.LogWarning(
                        "Conexión con {RemoteEndPoint} cerrada: se excedió el máximo de {MaxBytes} bytes",
                        RemoteEndPoint, options.MaxMessageBytes);
                    break;
                }

                var text = Encoding.ASCII.GetString(buffer, 0, count);
                Notify(() => received(text));
            }
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or OperationCanceledException)
        {
            // Cierre local o corte del otro extremo: se informa como cierre.
        }
        finally
        {
            Close();
            Notify(closed);
        }
    }

    /// <summary>Un manejador que falla no debe cortar la lectura.</summary>
    private void Notify(Action callback)
    {
        InCallback.Value = true;
        try
        {
            callback();
        }
        catch (Exception ex)
        {
            // Solo el tipo: el mensaje podría incluir datos recibidos.
            logger.LogError("Falló un manejador de eventos del canal de equipos ({ExceptionType})", ex.GetType().Name);
        }
        finally
        {
            InCallback.Value = false;
        }
    }
}
