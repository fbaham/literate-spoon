using AliquaLab.Application.Features.Soporte.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Soporte técnico (reemplaza <c>Ventana_Soporte</c> y <c>Ventana_Servidor</c>): diagnóstico y cambio de la conexión a
/// la base. Solo administradores. No ejecuta SQL libre, no cambia el esquema ni modifica datos del laboratorio.
/// </summary>
public interface ISoporteService
{
    /// <summary>Conexión en uso, sin clave.</summary>
    ConexionActual GetConnection();

    /// <summary>Estado de la conexión, del servidor y de las tablas que usa la aplicación.</summary>
    Task<DiagnosticoSistema> DiagnoseAsync(CancellationToken cancellationToken = default);

    /// <summary>Prueba una conexión sin guardarla.</summary>
    /// <exception cref="Exceptions.ValidationException">Los datos no son válidos.</exception>
    Task<ResultadoPruebaConexion> TestConnectionAsync(
        ConexionPropuesta connection, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prueba la conexión y, si es la base del laboratorio y el usuario confirmó, la guarda cifrada. El cambio se aplica
    /// al reiniciar la aplicación.
    /// </summary>
    /// <exception cref="Exceptions.ValidationException">Datos inválidos, sin confirmar o conexión que no responde.</exception>
    Task<ResultadoConexionGuardada> SaveConnectionAsync(
        ConexionPropuesta connection, bool confirmed, CancellationToken cancellationToken = default);

    /// <summary>Elimina la conexión guardada; al reiniciar se usa la configuración de la aplicación.</summary>
    /// <exception cref="Exceptions.ValidationException">Sin confirmar.</exception>
    ResultadoConexionGuardada ClearSavedConnection(bool confirmed);
}
