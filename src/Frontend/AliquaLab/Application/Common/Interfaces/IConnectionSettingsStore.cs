using AliquaLab.Application.Features.Soporte.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Conexión a la base del laboratorio de esta instalación: lectura sin secretos, prueba y archivo protegido.
/// La clave solo entra por <see cref="ConexionPropuesta"/> y solo sale hacia el almacén cifrado.
/// </summary>
public interface IConnectionSettingsStore
{
    /// <summary>Conexión que usa esta ejecución, sin clave.</summary>
    ConexionActual GetCurrent();

    /// <summary>Abre la conexión propuesta y comprueba que sea la base del laboratorio. No guarda nada.</summary>
    Task<ResultadoPruebaConexion> ProbeAsync(ConexionPropuesta connection, CancellationToken cancellationToken = default);

    /// <summary>Guarda la conexión cifrada (DPAPI, usuario actual). Se usa al reiniciar la aplicación.</summary>
    void Save(ConexionPropuesta connection);

    /// <summary>Elimina el archivo protegido; al reiniciar se usa la configuración de la aplicación.</summary>
    void ClearSaved();
}
