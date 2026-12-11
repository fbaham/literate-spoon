using AliquaLab.Application.Features.Equipos.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Comunicación con autoanalizadores (<c>Menu82_ComunicacionEquipos</c>): recibe en segundo plano, guarda el registro
/// en <c>instanciaslogLAAAAMM</c> y, a pedido del usuario, incorpora resultados a las peticiones. La recepción no
/// depende de ninguna ventana y nunca incorpora resultados por sí sola.
/// </summary>
public interface IEquipoCommunicationService
{
    /// <summary>Cambió el estado de una recepción o la cola. Se dispara fuera del hilo de UI.</summary>
    event EventHandler? Changed;

    /// <summary>Tramas recibidas que aún no se graban en la base.</summary>
    int PendingCount { get; }

    /// <summary>Mensaje del último problema al grabar la cola, o vacío.</summary>
    string QueueError { get; }

    Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default);

    EstadoRecepcion GetState(int instance);

    /// <summary>Abre el puerto o la conexión de la instancia y comienza a recibir.</summary>
    /// <exception cref="Exceptions.ConflictException">Ya está recibiendo o no se pudo abrir.</exception>
    /// <exception cref="Exceptions.ValidationException">El medio de conexión no permite recibir.</exception>
    Task StartAsync(int instance, CancellationToken cancellationToken = default);

    Task StopAsync(int instance, CancellationToken cancellationToken = default);

    /// <summary>Graba ahora las tramas pendientes. Las que fallan quedan en la cola.</summary>
    Task FlushAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EntradaRegistro>> GetLogAsync(
        int instance, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Interpreta las filas sin grabar nada.</summary>
    Task<InformeCarga> PreviewAsync(SolicitudCarga request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Incorpora a las peticiones lo que se pueda identificar sin ambigüedad. Nunca modifica una petición validada,
    /// revisada o ya entregada. Repetirlo no cambia nada.
    /// </summary>
    Task<InformeCarga> LoadAsync(SolicitudCarga request, CancellationToken cancellationToken = default);
}
