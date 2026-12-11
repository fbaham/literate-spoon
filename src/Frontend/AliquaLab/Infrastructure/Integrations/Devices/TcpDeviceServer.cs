using System.Net;
using System.Net.Sockets;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Servidor TCP para equipos y estaciones (reemplaza <c>Servidor.cs</c>). Solo escucha tras abrirlo.</summary>
public sealed class TcpDeviceServer(int port, DeviceOptions options, ILogger logger) : IDeviceServer
{
    private readonly Lock _sync = new();
    private readonly Dictionary<IPEndPoint, TcpDeviceConnection> _connections = [];
    private TcpListener? _listener;
    private Task _accepting = Task.CompletedTask;
    private volatile bool _disposed;

    public event EventHandler<DeviceConnectionEventArgs>? Connected;

    public event EventHandler<DeviceDataEventArgs>? DataReceived;

    public event EventHandler<DeviceConnectionEventArgs>? Disconnected;

    public bool IsOpen
    {
        get
        {
            lock (_sync)
            {
                return _listener is not null;
            }
        }
    }

    public int Port
    {
        get
        {
            lock (_sync)
            {
                return _listener is null ? 0 : ((IPEndPoint)_listener.LocalEndpoint).Port;
            }
        }
    }

    public IReadOnlyCollection<IPEndPoint> Connections
    {
        get
        {
            lock (_sync)
            {
                return [.. _connections.Keys];
            }
        }
    }

    public Task OpenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!IPAddress.TryParse(options.BindAddress, out var address))
        {
            throw new InvalidOperationException("Integrations:Devices:BindAddress no es una dirección IP.");
        }

        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_listener is not null)
            {
                throw new InvalidOperationException("El servidor ya está escuchando.");
            }

            var listener = new TcpListener(address, port);
            try
            {
                listener.Start();
            }
            catch (SocketException ex)
            {
                listener.Dispose();
                throw new IOException($"No se pudo escuchar en el puerto {port}; puede estar en uso.", ex);
            }

            _listener = listener;
            _accepting = Task.Run(() => AcceptAsync(listener), CancellationToken.None);
            logger.LogInformation("Servidor de equipos escuchando en {EndPoint}", listener.LocalEndpoint);
        }

        return Task.CompletedTask;
    }

    public async Task SendAsync(string data, CancellationToken cancellationToken = default)
    {
        var payload = TcpDeviceConnection.Encode(data, options);
        List<TcpDeviceConnection> targets;
        lock (_sync)
        {
            if (_listener is null)
            {
                throw new InvalidOperationException("El servidor no está escuchando.");
            }

            targets = [.. _connections.Values];
        }

        // En paralelo: un cliente lento o caído no retrasa ni impide el envío a los demás.
        await Task.WhenAll(targets.Select(c => c.SendAsync(payload, cancellationToken))).ConfigureAwait(false);
    }

    public Task SendAsync(IPEndPoint connection, string data, CancellationToken cancellationToken = default)
    {
        var payload = TcpDeviceConnection.Encode(data, options);
        return Find(connection) is { } target
            ? target.SendAsync(payload, cancellationToken)
            : Task.FromException(new IOException("El equipo ya no está conectado."));
    }

    public void Disconnect(IPEndPoint connection) => Find(connection)?.Close();

    public async Task CloseAsync()
    {
        var (accepting, connections) = Shutdown();
        await accepting.ConfigureAwait(false);
        await Task.WhenAll(connections.Select(c => c.WaitAsync())).ConfigureAwait(false);
    }

    public void Dispose()
    {
        _disposed = true;
        Shutdown();
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        await CloseAsync().ConfigureAwait(false);
    }

    private (Task Accepting, List<TcpDeviceConnection> Connections) Shutdown()
    {
        lock (_sync)
        {
            _listener?.Dispose();
            _listener = null;
            List<TcpDeviceConnection> connections = [.. _connections.Values];
            connections.ForEach(c => c.Close());
            return (_accepting, connections);
        }
    }

    private TcpDeviceConnection? Find(IPEndPoint remote)
    {
        lock (_sync)
        {
            return _connections.GetValueOrDefault(remote);
        }
    }

    private bool IsCurrent(TcpListener listener)
    {
        lock (_sync)
        {
            return ReferenceEquals(_listener, listener);
        }
    }

    private async Task AcceptAsync(TcpListener listener)
    {
        while (IsCurrent(listener))
        {
            try
            {
                Accept(listener, await listener.AcceptTcpClientAsync().ConfigureAwait(false));
            }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException or InvalidOperationException or IOException)
            {
                if (IsCurrent(listener))
                {
                    logger.LogWarning("No se pudo aceptar una conexión de equipo ({ExceptionType})", ex.GetType().Name);
                    await Task.Delay(100).ConfigureAwait(false);
                }
            }
        }
    }

    private void Accept(TcpListener listener, TcpClient client)
    {
        TcpDeviceConnection connection;
        try
        {
            connection = new TcpDeviceConnection(client, options, logger);
        }
        catch
        {
            client.Dispose();
            throw;
        }

        var remote = connection.RemoteEndPoint;
        lock (_sync)
        {
            if (!ReferenceEquals(_listener, listener))
            {
                connection.Close();
                return;
            }

            if (_connections.Count >= options.MaxConnections)
            {
                logger.LogWarning(
                    "Conexión de {RemoteEndPoint} rechazada: ya hay {MaxConnections} equipos conectados",
                    remote, options.MaxConnections);
                connection.Close();
                return;
            }

            _connections[remote] = connection;
            connection.Start(
                () => Raise(Connected, new DeviceConnectionEventArgs(remote)),
                data => Raise(DataReceived, new DeviceDataEventArgs(remote, data)),
                () =>
                {
                    Remove(connection);
                    Raise(Disconnected, new DeviceConnectionEventArgs(remote));
                });
        }
    }

    private void Remove(TcpDeviceConnection connection)
    {
        lock (_sync)
        {
            if (_connections.GetValueOrDefault(connection.RemoteEndPoint) == connection)
            {
                _connections.Remove(connection.RemoteEndPoint);
            }
        }
    }

    private void Raise<T>(EventHandler<T>? handler, T args)
    {
        if (!_disposed)
        {
            handler?.Invoke(this, args);
        }
    }
}
