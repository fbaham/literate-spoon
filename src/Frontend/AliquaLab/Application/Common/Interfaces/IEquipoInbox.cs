using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Cola persistente de lo recibido y aún no grabado en la base: sobrevive al cierre de la aplicación.
/// </summary>
public interface IEquipoInbox
{
    /// <summary>Guarda la trama antes de volver; es síncrono para no perderla si la aplicación se cierra.</summary>
    /// <exception cref="IOException">No se pudo guardar.</exception>
    void Add(TramaPendiente frame);

    /// <summary>Pendientes en orden de llegada.</summary>
    IReadOnlyList<TramaPendiente> GetPending();

    int Count { get; }

    void Remove(Guid id);
}

/// <summary>Abre el canal que corresponde a la conexión de un equipo. No abre nada hasta <c>OpenAsync</c>.</summary>
public interface IEquipoChannelProvider
{
    /// <exception cref="NotSupportedException">El medio de conexión no permite recibir.</exception>
    IDeviceChannel Create(Features.Equipos.Dtos.ConexionEquipo connection);
}
