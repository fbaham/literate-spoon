using System.IO.Ports;
using System.Net;
using System.Text;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Recepción por puerto serie con los parámetros del equipo. No abre el puerto hasta <see cref="OpenAsync"/>.</summary>
public sealed class SerialDeviceChannel(ConexionEquipo settings) : IDeviceChannel
{
    // El contrato identifica al remitente por dirección IP; un puerto serie no tiene.
    private static readonly IPEndPoint NoEndPoint = new(IPAddress.None, 0);

    private readonly Lock _sync = new();
    private SerialPort? _port;

    public event EventHandler<DeviceConnectionEventArgs>? Connected;

    public event EventHandler<DeviceDataEventArgs>? DataReceived;

    public event EventHandler<DeviceConnectionEventArgs>? Disconnected;

    public bool IsOpen => _port?.IsOpen == true;

    public Task OpenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_port is not null)
        {
            throw new InvalidOperationException("El puerto ya está abierto.");
        }

        var port = new SerialPort(
            settings.NombrePuertoSerie,
            settings.Velocidad,
            settings.Paridad switch { Paridad.Par => Parity.Even, Paridad.Impar => Parity.Odd, _ => Parity.None },
            settings.BitsDatos,
            settings.BitsParada == 2 ? StopBits.Two : StopBits.One)
        {
            Encoding = Encoding.ASCII,
        };
        port.DataReceived += OnData;

        try
        {
            port.Open();
        }
        catch (Exception ex)
        {
            port.Dispose();

            if (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                throw new IOException("No se pudo abrir el puerto serie.", ex);
            }

            throw;
        }

        _port = port;
        Connected?.Invoke(this, new DeviceConnectionEventArgs(NoEndPoint));
        return Task.CompletedTask;
    }

    public Task SendAsync(string data, CancellationToken cancellationToken = default)
    {
        var port = _port ?? throw new InvalidOperationException("El puerto no está abierto.");
        port.Write(data);
        return Task.CompletedTask;
    }

    public Task CloseAsync()
    {
        Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        var port = Interlocked.Exchange(ref _port, null);

        if (port is not null)
        {
            port.DataReceived -= OnData;
            port.Dispose();
        }
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }

    private void OnData(object sender, SerialDataReceivedEventArgs e)
    {
        string data;

        // Mantiene el orden entre avisos consecutivos del puerto.
        lock (_sync)
        {
            try
            {
                data = ((SerialPort)sender).ReadExisting();
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or UnauthorizedAccessException)
            {
                Dispose();
                Disconnected?.Invoke(this, new DeviceConnectionEventArgs(NoEndPoint));
                return;
            }

            if (data.Length > 0)
            {
                DataReceived?.Invoke(this, new DeviceDataEventArgs(NoEndPoint, data));
            }
        }
    }
}
