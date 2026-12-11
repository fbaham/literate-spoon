using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Crea los canales TCP y los cierra todos cuando se libera el host (salida de la aplicación).</summary>
public sealed class TcpDeviceChannelFactory(IOptions<IntegrationOptions> options, ILoggerFactory loggers)
    : IDeviceChannelFactory, IDisposable
{
    private readonly Lock _sync = new();
    private readonly List<IDeviceChannel> _channels = [];
    private bool _disposed;

    public IDeviceServer CreateServer(int port)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(port);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);
        return Track(new TcpDeviceServer(port, options.Value.Devices, loggers.CreateLogger<TcpDeviceServer>()));
    }

    public IDeviceChannel CreateClient(string host, int port)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        ArgumentOutOfRangeException.ThrowIfLessThan(port, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);
        return Track(new TcpDeviceClient(host.Trim(), port, options.Value.Devices, loggers.CreateLogger<TcpDeviceClient>()));
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _disposed = true;
            _channels.ForEach(c => c.Dispose());
            _channels.Clear();
        }
    }

    private T Track<T>(T channel)
        where T : IDeviceChannel
    {
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            _channels.Add(channel);
        }

        return channel;
    }
}
