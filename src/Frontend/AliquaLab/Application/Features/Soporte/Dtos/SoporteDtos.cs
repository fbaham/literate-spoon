namespace AliquaLab.Application.Features.Soporte.Dtos;

/// <summary>De dónde sale la cadena de conexión que usa esta instalación.</summary>
public enum OrigenConexion
{
    /// <summary>Archivo protegido con DPAPI (<c>%LOCALAPPDATA%\AliquaLab\connection.dat</c>).</summary>
    ArchivoProtegido,

    /// <summary>Configuración de la aplicación (user secrets o variables de entorno).</summary>
    Configuracion,
}

/// <summary>
/// Conexión que se propone usar. Lleva la clave, así que nunca se escribe en bitácoras ni se muestra:
/// <see cref="ToString"/> no la incluye.
/// </summary>
public sealed record ConexionPropuesta(
    string Servidor,
    string BaseDatos,
    bool SeguridadIntegrada,
    string Usuario,
    string Clave,
    bool Cifrar,
    bool ConfiarCertificado)
{
    public override string ToString() => nameof(ConexionPropuesta);
}

/// <summary>Conexión en uso, sin la clave.</summary>
/// <param name="CambioPendiente">Lo guardado en disco difiere de lo que usa esta ejecución; se aplica al reiniciar.</param>
public sealed record ConexionActual(
    string Servidor,
    string BaseDatos,
    bool SeguridadIntegrada,
    string Usuario,
    bool Cifrar,
    bool ConfiarCertificado,
    OrigenConexion Origen,
    bool HayArchivoProtegido,
    bool CambioPendiente);

/// <summary>Resultado de probar una conexión; <see cref="Mensaje"/> es seguro de mostrar.</summary>
/// <param name="EsBaseDeLaboratorio">La base contiene <c>parametrosgloL</c> (la misma comprobación del legacy).</param>
public sealed record ResultadoPruebaConexion(
    bool Exito,
    string Mensaje,
    string VersionServidor,
    bool EsBaseDeLaboratorio,
    TimeSpan Duracion);

/// <summary>Resultado de guardar o quitar la conexión protegida.</summary>
public sealed record ResultadoConexionGuardada(bool RequiereReinicio, string Mensaje);

/// <summary>Datos del servidor de base de datos conectado.</summary>
public sealed record InformacionServidor(
    string Version,
    string Edicion,
    string BaseDatos,
    string Intercalacion,
    DateTime HoraServidor);

/// <summary>Estado de una tabla de la base: existencia, columnas y filas aproximadas (metadatos, sin leer datos).</summary>
public sealed record EstadoTabla(string Nombre, bool Existe, int Columnas, long Filas);

/// <summary>Diagnóstico de la instalación. Solo contiene información que es seguro mostrar.</summary>
public sealed record DiagnosticoSistema(
    string VersionAplicacion,
    string Equipo,
    string Estacion,
    ConexionActual Conexion,
    bool ConexionActiva,
    string Mensaje,
    InformacionServidor? Servidor,
    IReadOnlyList<EstadoTabla> Tablas,
    IReadOnlyList<EstadoTabla> TablasDelMes)
{
    /// <summary>Tablas (fijas y del mes) que faltan.</summary>
    public IReadOnlyList<string> TablasFaltantes =>
        [.. Tablas.Concat(TablasDelMes).Where(t => !t.Existe).Select(t => t.Nombre)];
}
