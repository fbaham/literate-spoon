using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>
/// Serie: el puerto configurado. TCP: con dirección, se conecta al equipo; sin dirección, escucha en ese puerto (en la
/// interfaz configurada, 127.0.0.1 por defecto) y acepta un solo equipo a la vez para no mezclar sus datos.
/// </summary>
public sealed class EquipoChannelProvider(IDeviceChannelFactory tcp) : IEquipoChannelProvider
{
    public IDeviceChannel Create(ConexionEquipo connection)
    {
        switch (connection.Tipo)
        {
            case TipoConexion.Serie:
                return new SerialDeviceChannel(connection);
            case TipoConexion.Tcp when !string.IsNullOrWhiteSpace(connection.Direccion):
                return tcp.CreateClient(connection.Direccion, connection.Puerto);
            case TipoConexion.Tcp:
                ArgumentOutOfRangeException.ThrowIfLessThan(connection.Puerto, 1);
                var server = tcp.CreateServer(connection.Puerto);
                server.Connected += (_, e) =>
                {
                    if (server.Connections.Count > 1)
                    {
                        server.Disconnect(e.RemoteEndPoint);
                    }
                };
                return server;
            default:
                throw new NotSupportedException("Solo se puede recibir por puerto serie o TCP.");
        }
    }
}
