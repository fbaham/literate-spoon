namespace AliquaLab.Application.Common.Security;

/// <summary>
/// Módulos del menú principal. El valor es el número del formulario legacy (<c>MenuNN_*</c>), que es también el que se
/// guarda en <c>usuariosL.predeterminado</c> (0 = menú principal).
/// </summary>
public enum Modulo
{
    Citaciones = 11,
    Cotizaciones = 12,
    TomaMuestras = 21,
    RecepcionMuestras = 22,
    Atencion = 23,
    Transferencias = 31,
    Respaldos = 32,
    Intercambios = 33,
    AuditoriaSesiones = 35,
    EstadisticaGeneral = 41,
    EstadisticaEspecifica = 42,
    EstadisticaValorizada = 43,
    ControlCalidad = 44,
    ParametrizacionSistema = 51,
    ParametrizacionLocal = 52,

    /// <summary>Soporte técnico (<c>Ventana_Soporte</c>); no tiene número en el legacy, que lo abría desde un botón.</summary>
    Soporte = 53,
    FormatoInformes = 54,
    FormatoPlanillas = 55,
    FormatoListados = 56,
    FormatoEtiquetas = 57,
    FormatoComprobantes = 58,
    DefinicionesBasicas = 61,
    DefinicionesAdicionales = 62,
    DefinicionesConstituyentes = 63,
    DefinicionesCostos = 64,
    DefinicionesComplementarias = 65,
    Usuarios = 66,
    Pacientes = 67,
    PrestacionesDefinicion = 71,
    PrestacionesValorizacion = 72,
    ConexionEquipos = 81,
    ComunicacionEquipos = 82,
    Ayuda = 91,
}
