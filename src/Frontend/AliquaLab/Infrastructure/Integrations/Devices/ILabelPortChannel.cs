namespace AliquaLab.Infrastructure.Integrations.Devices;

/// <summary>Acceso de escritura a un dispositivo identificado por su nombre de puerto.</summary>
public interface ILabelPortChannel
{
    bool Handles(string portName);

    /// <summary>
    /// Abre el dispositivo. Bloquea mientras abre; quien llama lo ejecuta fuera del hilo de UI y cierra el stream.
    /// </summary>
    /// <exception cref="IOException">No se pudo abrir.</exception>
    /// <exception cref="UnauthorizedAccessException">El puerto está en uso o sin permiso.</exception>
    Stream Open(string portName, TimeSpan writeTimeout);
}
