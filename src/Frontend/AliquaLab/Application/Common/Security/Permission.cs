namespace AliquaLab.Application.Common.Security;

/// <summary>
/// Atributo de un usuario. El valor numérico es la posición (base 1) del carácter que lo representa en
/// <c>usuariosL.perfil</c>.
/// </summary>
/// <remarks>
/// <para>
/// Formato de <c>perfil</c> (<c>nvarchar(100)</c>), tal como lo escribe <c>Menu66_Usuarios</c>: una cadena de 100
/// caracteres, cada uno <c>'1'</c> (concedido) o <c>'0'</c> (denegado), sin separadores. El carácter N corresponde a la
/// casilla <c>CHFn</c> de esa ventana:
/// </para>
/// <code>
///  1 Ingreso y modificación de citaciones       35 Formatos de etiquetas
///  2 Eliminación de citaciones                  36 Elemento 1 y agrupaciones
///  3 Ingreso y modificación de cotizaciones     37 Elemento 2
///  4 Eliminación de cotizaciones                38 Elemento 3
///  5 Ingreso de órdenes y pacientes             39 Elemento 4
///  6 Modificación de pacientes en órdenes       40 Elemento 5
///  7 Modificación de órdenes                    41 Elemento 6
///  8 Eliminación de órdenes                     42 Elemento 7
///  9 Resultados por orden                       43 Elemento 8
/// 10 Resultados por paciente                    44 Elemento 9
/// 11 Resultados grupales por filas              45 Elemento 10
/// 12 Resultados grupales por columnas           46 Elemento 16
/// 13 Validación de resultados                   47 Tipos de muestra
/// 14 Desvalidación de resultados                48 Formatos de recibos
/// 15 Historial de órdenes y exámenes            49 Antibióticos
/// 16 Histórico del paciente                     50 Bacterias
/// 17 Comentarios en el historial                51 Elementos de costos
/// 18 Exámenes restringidos                      52 Usuarios del laboratorio
/// 19 Etiquetas de código de barras              53 Pacientes
/// 20 Impresión de comprobantes                  54 Definición de prestaciones
/// 21 Listados resumen y hojas de trabajo        55 Formato de informe
/// 22 Impresión de informes de resultados        56 Formato de ingreso de resultados
/// 23 Generación de informes en carpeta          57 Formatos de planillas
/// 24 Envío de resultados a la web               58 Valorización de exámenes
/// 25 Incorporación desde la web                 59 Estadísticas generales
/// 26 Actualización desde y hacia la web         60 Estadísticas específicas
/// 27 Ingreso y modificación de pagos            61 Estadísticas valorizadas
/// 28 Transferencias de datos                    62 Estadística de control de calidad
/// 29 Generación de respaldos                    63 Toma y recepción de muestras
/// 30 Creación automática de períodos mensuales  64 Configuración de citaciones
///    (en el menú también habilita Intercambios) 65 Criterios para estadística
/// 31 Personalización de fondos y colores        66 Registro de sesiones y acciones
/// 32 Formatos de impresión (informes)           67 Usuarios web
/// 33 Formatos de hojas de trabajo               68 Recuperación de respaldos
/// 34 Formatos de listados
///
/// 69 a 98: reservados, siempre '0'.
/// 99: instalación de actualizaciones automáticas.
/// 100: siempre '1'; no representa ningún atributo.
/// </code>
/// <para>
/// Los nombres de los elementos 36 a 46 los define cada laboratorio (<c>elementosdefL</c>). El nivel de administrador
/// no está en el perfil sino en <c>usuariosL.admin</c> (0 usuario, 1 administrador, 2 soporte). Pese a su nombre,
/// <c>usuariosL.acceso</c> es la clave de ingreso y no participa en los permisos.
/// </para>
/// </remarks>
public enum Permission
{
    CitacionesIngreso = 1,
    CitacionesEliminacion = 2,
    CotizacionesIngreso = 3,
    CotizacionesEliminacion = 4,
    OrdenesIngreso = 5,
    OrdenesModificacionPaciente = 6,
    OrdenesModificacion = 7,
    OrdenesEliminacion = 8,
    ResultadosPorOrden = 9,
    ResultadosPorPaciente = 10,
    ResultadosGrupalesPorFilas = 11,
    ResultadosGrupalesPorColumnas = 12,
    ResultadosValidacion = 13,
    ResultadosDesvalidacion = 14,
    HistorialOrdenes = 15,
    HistoricoPaciente = 16,
    HistorialComentarios = 17,
    ExamenesRestringidos = 18,
    EtiquetasImpresion = 19,
    ComprobantesImpresion = 20,
    ListadosImpresion = 21,
    InformesImpresion = 22,
    InformesEnCarpeta = 23,
    WebEnvioResultados = 24,
    WebIncorporacion = 25,
    WebActualizacion = 26,
    Pagos = 27,
    Transferencias = 28,
    RespaldosGeneracion = 29,

    /// <summary>Creación de períodos mensuales. El menú usa esta misma posición para habilitar Intercambios.</summary>
    PeriodosCreacion = 30,

    Personalizacion = 31,
    FormatosInformes = 32,
    FormatosPlanillas = 33,
    FormatosListados = 34,
    FormatosEtiquetas = 35,
    Elemento1 = 36,
    Elemento2 = 37,
    Elemento3 = 38,
    Elemento4 = 39,
    Elemento5 = 40,
    Elemento6 = 41,
    Elemento7 = 42,
    Elemento8 = 43,
    Elemento9 = 44,
    Elemento10 = 45,
    Elemento16 = 46,
    TiposMuestra = 47,
    FormatosRecibos = 48,
    Antibioticos = 49,
    Bacterias = 50,
    ElementosCostos = 51,
    Usuarios = 52,
    Pacientes = 53,
    PrestacionesDefinicion = 54,
    PrestacionesFormatoInforme = 55,
    PrestacionesFormatoIngreso = 56,
    PrestacionesFormatoPlanilla = 57,
    PrestacionesValorizacion = 58,
    EstadisticaGeneral = 59,
    EstadisticaEspecifica = 60,
    EstadisticaValorizada = 61,
    ControlCalidad = 62,
    TomaRecepcionMuestras = 63,
    CitacionesConfiguracion = 64,
    EstadisticaCriterios = 65,
    AuditoriaSesiones = 66,
    UsuariosWeb = 67,
    RespaldosRecuperacion = 68,
    ActualizacionesAutomaticas = 99,
}
