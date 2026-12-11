namespace AliquaLab.Application.Features.Auditoria.Dtos;

/// <summary>Estado de una sesión en <c>ingresosL.condicion</c>.</summary>
public enum CondicionSesion
{
    /// <summary>Valor no reconocido.</summary>
    Desconocida = 0,

    /// <summary>La sesión sigue abierta.</summary>
    Activa = 1,

    /// <summary>La sesión se cerró.</summary>
    Cerrada = 2,
}

/// <summary>Ingreso de un usuario a una estación.</summary>
/// <param name="Momento">Fecha y hora del ingreso; <c>null</c> si el dato de la base no tiene el formato esperado.</param>
/// <param name="CierreSolicitado">Alguien pidió cerrarla (<c>ingresosL.cierre</c>); solo informativo.</param>
public sealed record IngresoSesion(
    string Estacion,
    string UsuarioCodigo,
    string Usuario,
    long Sesion,
    DateTime? Momento,
    CondicionSesion Condicion,
    bool CierreSolicitado);

/// <summary>Ingresos de una estación en el día, por hora.</summary>
public sealed record IngresosEstacion(string Estacion, IReadOnlyList<IngresoSesion> Ingresos);

/// <summary>Registro del historial de acciones (<c>logsLAAAAMM</c>).</summary>
/// <param name="Fecha">Día de la acción; <c>null</c> si el dato no tiene el formato esperado.</param>
/// <param name="Hora"><c>HH:mm</c>, o vacío si no se conoce.</param>
public sealed record RegistroAccion(
    DateOnly? Fecha,
    string Hora,
    string Accion,
    string Detalle,
    string UsuarioCodigo,
    string Usuario,
    string Estacion,
    int? Secuencia);

/// <summary>Filtro del historial. <c>null</c> en usuario, estación o acción significa todos.</summary>
public sealed record FiltroAcciones(
    DateOnly Desde, DateOnly Hasta, string? Usuario = null, string? Estacion = null, string? Accion = null);

/// <param name="Truncado">Hay más registros que el máximo; hay que acotar el filtro.</param>
public sealed record ResultadoAcciones(IReadOnlyList<RegistroAccion> Registros, bool Truncado);

/// <summary>Valores de los filtros de la pantalla.</summary>
public sealed record AuditoriaOpciones(
    IReadOnlyList<Common.Models.LookupItem> Usuarios,
    IReadOnlyList<Common.Models.LookupItem> Estaciones,
    IReadOnlyList<string> Acciones);
