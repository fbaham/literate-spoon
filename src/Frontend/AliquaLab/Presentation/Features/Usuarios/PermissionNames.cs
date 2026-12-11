using AliquaLab.Application.Common.Security;

namespace AliquaLab.Presentation.Features.Usuarios;

/// <summary>Textos de los atributos, como los de las casillas de <c>Menu66_Usuarios</c>.</summary>
internal static class PermissionNames
{
    /// <param name="permission">Atributo a describir.</param>
    /// <param name="elements">Nombre que el laboratorio dio a los elementos 1 a 10 y 16.</param>
    public static string Describe(Permission permission, IReadOnlyDictionary<int, string> elements)
    {
        if (permission is >= Permission.Elemento1 and <= Permission.Elemento16)
        {
            var number = permission == Permission.Elemento16 ? 16 : permission - Permission.Elemento1 + 1;
            var name = elements.TryGetValue(number, out var label) && label.Length > 0 ? label : $"elemento {number}";

            return $"Mantención de {name}" + (number == 1 ? " y agrupaciones" : string.Empty);
        }

        return permission switch
        {
            Permission.CitacionesIngreso => "Ingreso y modificación de citaciones",
            Permission.CitacionesEliminacion => "Eliminación de citaciones",
            Permission.CotizacionesIngreso => "Ingreso y modificación de cotizaciones",
            Permission.CotizacionesEliminacion => "Eliminación de cotizaciones",
            Permission.OrdenesIngreso => "Ingreso de órdenes de exámenes y pacientes",
            Permission.OrdenesModificacionPaciente => "Modificación de pacientes en órdenes de exámenes",
            Permission.OrdenesModificacion => "Modificación de órdenes de exámenes",
            Permission.OrdenesEliminacion => "Eliminación de órdenes de exámenes",
            Permission.ResultadosPorOrden => "Ingreso de resultados de exámenes por orden",
            Permission.ResultadosPorPaciente => "Ingreso de resultados de exámenes por paciente",
            Permission.ResultadosGrupalesPorFilas => "Ingreso de resultados grupal por filas",
            Permission.ResultadosGrupalesPorColumnas => "Ingreso de resultados grupal por columnas",
            Permission.ResultadosValidacion => "Validación de resultados de exámenes",
            Permission.ResultadosDesvalidacion => "Desvalidación de resultados de exámenes",
            Permission.HistorialOrdenes => "Revisión de historial de órdenes y exámenes",
            Permission.HistoricoPaciente => "Revisión de histórico de paciente",
            Permission.HistorialComentarios => "Inclusión de comentarios a historial",
            Permission.ExamenesRestringidos => "Operación con exámenes restringidos",
            Permission.EtiquetasImpresion => "Impresión de etiquetas de códigos de barra",
            Permission.ComprobantesImpresion => "Impresión de comprobantes",
            Permission.ListadosImpresion => "Impresión de listados resumen y hojas de trabajo",
            Permission.InformesImpresion => "Impresión de informes de resultados de exámenes",
            Permission.InformesEnCarpeta => "Generación de informes en carpeta",
            Permission.WebEnvioResultados => "Envío de resultados a web",
            Permission.WebIncorporacion => "Incorporación desde web",
            Permission.WebActualizacion => "Actualización desde y hacia web",
            Permission.Pagos => "Ingreso y modificación de datos de pagos",
            Permission.Transferencias => "Transferencias de datos",
            Permission.RespaldosGeneracion => "Generación de respaldos",
            Permission.PeriodosCreacion => "Creación automática de períodos mensuales",
            Permission.Personalizacion => "Personalización de fondos y colores",
            Permission.FormatosInformes => "Modificación de formatos de impresión",
            Permission.FormatosPlanillas => "Modificación de formatos de hojas de trabajo",
            Permission.FormatosListados => "Modificación de formatos de listados",
            Permission.FormatosEtiquetas => "Modificación de formatos de etiquetas",
            Permission.TiposMuestra => "Mantención de tipos de muestra",
            Permission.FormatosRecibos => "Modificación de formatos de recibos",
            Permission.Antibioticos => "Mantención de antibióticos",
            Permission.Bacterias => "Mantención de bacterias",
            Permission.ElementosCostos => "Mantención de elementos de costos",
            Permission.Usuarios => "Mantención de usuarios del laboratorio",
            Permission.Pacientes => "Mantención de pacientes",
            Permission.PrestacionesDefinicion => "Mantención de definición de prestaciones",
            Permission.PrestacionesFormatoInforme => "Mantención de formato de informe",
            Permission.PrestacionesFormatoIngreso => "Mantención de formato de ingreso de resultados",
            Permission.PrestacionesFormatoPlanilla => "Mantención de formatos de planillas",
            Permission.PrestacionesValorizacion => "Mantención de valorización de exámenes",
            Permission.EstadisticaGeneral => "Generación de informes estadísticos generales",
            Permission.EstadisticaEspecifica => "Generación de informes estadísticos específicos",
            Permission.EstadisticaValorizada => "Generación de informes estadísticos valorizados",
            Permission.ControlCalidad => "Estadística de control de calidad",
            Permission.TomaRecepcionMuestras => "Toma y recepción de muestras",
            Permission.CitacionesConfiguracion => "Configuración de citaciones",
            Permission.EstadisticaCriterios => "Actualización de criterios para estadística",
            Permission.AuditoriaSesiones => "Revisión de registro de sesiones y acciones",
            Permission.UsuariosWeb => "Usuarios web",
            Permission.RespaldosRecuperacion => "Recuperación de respaldos",
            Permission.ActualizacionesAutomaticas => "Instalación de actualizaciones automáticas",
            _ => permission.ToString(),
        };
    }
}
