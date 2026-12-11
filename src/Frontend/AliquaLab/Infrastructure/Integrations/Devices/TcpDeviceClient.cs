using System.Net.Sockets;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Cliente TCP hacia un equipo o estación (reemplaza <c>Cliente.cs</c>).</summary>
public sealed class TcpDeviceClient(string host, int port, DeviceOptions options, ILogger logger) : IDeviceChannel
{
    private readonly SemaphoreSlim _openLock = new(1, 1);
    private readonly CancellationTokenSource _disposing = new();
    private volatile TcpDeviceConnection? _connection;
    private volatile bool _disposed;

    public event EventHandler<DeviceConnectionEventArgs>? Connected;

    public event EventHandler<DeviceDataEventArgs>? DataReceived;

    public event EventHandler<DeviceConnectionEventArgs>? Disconnected;

    public bool IsOpen => _connection is { IsClosed: false };

    public async Task OpenAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await _openLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (IsOpen)
            {
                throw new InvalidOperationException("El canal ya está conectado.");
            }

            var client = new TcpClient();
            TcpDeviceConnection connection;
            try
            {
                using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposing.Token);
                limit.CancelAfter(TimeSpan.FromSeconds(options.TimeoutSeconds));
                await client.ConnectAsync(host, port, limit.Token).ConfigureAwait(false);
                connection = new TcpDeviceConnection(client, options, logger);
            }
            catch (Exception ex)
            {
                client.Dispose();
                cancellationToken.ThrowIfCancellationRequested();
                ObjectDisposedException.ThrowIf(_disposed, this);
                if (ex is SocketException or OperationCanceledException)
                {
                    throw new IOException("No se pudo conectar con el equipo.", ex);
                }

                throw;
            }

            _connection = connection;
            if (_disposed)
            {
                connection.Close();
                throw new ObjectDisposedException(nameof(TcpDeviceClient));
            }

            var remote = connection.RemoteEndPoint;
            connection.Start(
                () => Raise(Connected, new DeviceConnectionEventArgs(remote)),
                data => Raise(DataReceived, new DeviceDataEventArgs(remote, data)),
                () => Raise(Disconnected, new DeviceConnectionEventArgs(remote)));
        }
        finally
        {
            _openLock.Release();
        }
    }

    public Task SendAsync(string data, CancellationToken cancellationToken = default)
    {
        var connection = _connection;
        return connection is { IsClosed: false }
            ? connection.SendAsync(TcpDeviceConnection.Encode(data, options), cancellationToken)
            : Task.FromException(new InvalidOperationException("El canal no está conectado."));
    }

    public async Task CloseAsync()
    {
        var connection = _connection;
        if (connection is not null)
        {
            connection.Close();
            await connection.WaitAsync().ConfigureAwait(false);
        }
    }

    public void Dispose()
    {
        _disposed = true;
        _disposing.Cancel();
        _connection?.Close();
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return new ValueTask(_connection?.WaitAsync() ?? Task.CompletedTask);
    }

    private void Raise<T>(EventHandler<T>? handler, T args)
    {
        if (!_disposed)
        {
            handler?.Invoke(this, args);
        }
    }
}
