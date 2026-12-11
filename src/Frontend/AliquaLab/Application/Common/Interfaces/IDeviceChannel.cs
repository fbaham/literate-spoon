using System.Net;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Canal de texto por TCP con equipos y estaciones, con el protocolo del legacy: bytes ASCII sin delimitadores ni
/// cabeceras. Cada <see cref="DataReceived"/> entrega un trozo tal como llegó (un mensaje puede venir partido o
/// pegado a otro); armarlo es tarea de quien consume.
/// <para>
/// Los eventos se disparan fuera del hilo de UI, en orden por conexión (conexión, datos, cierre). La interfaz debe
/// usar <c>BeginInvoke</c> para actualizar controles. <c>Dispose</c> cierra sin disparar más eventos.
/// </para>
/// </summary>
public interface IDeviceChannel : IDisposable, IAsyncDisposable
{
    event EventHandler<DeviceConnectionEventArgs>? Connected;

    event EventHandler<DeviceDataEventArgs>? DataReceived;

    event EventHandler<DeviceConnectionEventArgs>? Disconnected;

    /// <summary>Cliente: hay conexión. Servidor: está escuchando.</summary>
    bool IsOpen { get; }

    /// <summary>Cliente: conecta. Servidor: empieza a escuchar.</summary>
    /// <exception cref="IOException">No se pudo conectar o escuchar.</exception>
    /// <exception cref="InvalidOperationException">Ya está abierto.</exception>
    Task OpenAsync(CancellationToken cancellationToken = default);

    /// <summary>Envía el texto en ASCII. En el servidor, a todos los clientes conectados.</summary>
    /// <exception cref="IOException">No se pudo enviar.</exception>
    /// <exception cref="InvalidOperationException">El canal no está abierto.</exception>
    /// <exception cref="ArgumentException">Excede el tamaño máximo.</exception>
    Task SendAsync(string data, CancellationToken cancellationToken = default);

    /// <summary>Cierra conexiones y deja de escuchar. Se puede volver a abrir.</summary>
    Task CloseAsync();
}

/// <summary>Lado que escucha; cada cliente se identifica por su dirección remota.</summary>
public interface IDeviceServer : IDeviceChannel
{
    /// <summary>Puerto en que escucha (el asignado, si se pidió el 0); 0 si está cerrado.</summary>
    int Port { get; }

    IReadOnlyCollection<IPEndPoint> Connections { get; }

    /// <summary>Envía a un solo cliente.</summary>
    /// <exception cref="IOException">El cliente ya no está conectado o falló el envío.</exception>
    Task SendAsync(IPEndPoint connection, string data, CancellationToken cancellationToken = default);

    /// <summary>Cierra la conexión de un cliente; no hace nada si ya no existe.</summary>
    void Disconnect(IPEndPoint connection);
}

/// <summary>Crea canales a pedido; todos se cierran al salir de la aplicación.</summary>
public interface IDeviceChannelFactory
{
    IDeviceServer CreateServer(int port);

    IDeviceChannel CreateClient(string host, int port);
}

public class DeviceConnectionEventArgs(IPEndPoint remoteEndPoint) : EventArgs
{
    public IPEndPoint RemoteEndPoint { get; } = remoteEndPoint;
}

public sealed class DeviceDataEventArgs(IPEndPoint remoteEndPoint, string data) : DeviceConnectionEventArgs(remoteEndPoint)
{
    /// <summary>Puede contener datos de pacientes: no registrar en logs.</summary>
    public string Data { get; } = data;
}
