using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.RayenWebReference;
using Nobel.RayenWebReferencePruebas;
using Nobel.cl.bioreval.www.il;
using Nobel.cl.examenes_laboratorio.www.ei;
using Nobel.cl.examenesaltobiobio.www.ei;
using Nobel.cl.examenesbioanalysis.www.il;
using Nobel.cl.examenesbiolab.www.il;
using Nobel.cl.examenesbiomaas.www.il;
using Nobel.cl.examenescopiapo.www.ei;
using Nobel.cl.exameneshchanco.www.ei;
using Nobel.cl.exameneshmulchen.www.ei;
using Nobel.cl.exameneshmulchen.www.il;
using Nobel.cl.exameneshsantabarbara.www.ei;
using Nobel.cl.exameneshualpen.www.ei;
using Nobel.cl.exameneshyumbel.www.ei;
using Nobel.cl.exameneslabplaza.www.il;
using Nobel.cl.examenesplaza.www.il;
using Nobel.cl.examenessanignacio.www.ei;
using Nobel.cl.examenessanvicente.www.ei;
using Nobel.cl.examenestecmed.www.il;
using Nobel.cl.gov.hospitalcastro.serviciowebadmision;
using Nobel.cl.gov.hospitalcastro.serviciowebbklab;
using Nobel.cl.gov.hospitalcastro.serviciowf;
using Nobel.cl.laboratorioenlinea.www.il;
using Nobel.cl.saludenred.prepplataformadeintegraciones;
using Nobel.cl.saludenred.prepwsintegraciones;
using Nobel.cl.saludenred.prepwsintegraciones2;
using Nobel.cl.saludenred.wsintegraciones;
using Nobel.cl.torrejonlab.www.il;
using Nobel.cl.weblab.biodiagnostico.il;
using Nobel.cl.weblab.www.il;

namespace Nobel.My;

[HideModuleName]
[StandardModule]
[GeneratedCode("MyTemplate", "8.0.0.0")]
internal sealed class MyProject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class MyForms
	{
		public Form1C m_Form1C;

		public Form1S m_Form1S;

		public impresion m_impresion;

		public Menu00_Base m_Menu00_Base;

		public Menu11_Citaciones m_Menu11_Citaciones;

		public Menu12_Cotizaciones m_Menu12_Cotizaciones;

		public Menu21_TomadeMuestras m_Menu21_TomadeMuestras;

		public Menu22_Recepcion m_Menu22_Recepcion;

		public Menu23_Atencion m_Menu23_Atencion;

		public Menu31_Transferencias m_Menu31_Transferencias;

		public Menu32_Respaldos m_Menu32_Respaldos;

		public Menu33_Intercambios m_Menu33_Intercambios;

		public Menu35_AuditoriaSesiones m_Menu35_AuditoriaSesiones;

		public Menu41_EstadisticaGeneral m_Menu41_EstadisticaGeneral;

		public Menu42_EstadisticaEspecifica m_Menu42_EstadisticaEspecifica;

		public Menu43_EstadisticaValorizada m_Menu43_EstadisticaValorizada;

		public Menu44_ControldeCalidad m_Menu44_ControldeCalidad;

		public Menu51_ParametrizacionSistema m_Menu51_ParametrizacionSistema;

		public Menu52_ParametrizacionLocal m_Menu52_ParametrizacionLocal;

		public Menu54_FormatoInformes m_Menu54_FormatoInformes;

		public Menu55_FormatoPlanillas m_Menu55_FormatoPlanillas;

		public Menu56_FormatoListados m_Menu56_FormatoListados;

		public Menu57_FormatoEtiquetas m_Menu57_FormatoEtiquetas;

		public Menu58_FormatoComprobantes m_Menu58_FormatoComprobantes;

		public Menu61_DefinicionesBasicas m_Menu61_DefinicionesBasicas;

		public Menu62_DefinicionesAdicionales m_Menu62_DefinicionesAdicionales;

		public Menu63_DefinicionesConstituyentes m_Menu63_DefinicionesConstituyentes;

		public Menu64_DefinicionesdeCostos m_Menu64_DefinicionesdeCostos;

		public Menu65_DefinicionesComplementarias m_Menu65_DefinicionesComplementarias;

		public Menu66_Usuarios m_Menu66_Usuarios;

		public Menu67_Pacientes m_Menu67_Pacientes;

		public Menu71_PrestacionesDefinicion m_Menu71_PrestacionesDefinicion;

		public Menu72_PrestacionesValorizacion m_Menu72_PrestacionesValorizacion;

		public Menu81_ConexionEquipos m_Menu81_ConexionEquipos;

		public Menu82_ComunicacionEquipos m_Menu82_ComunicacionEquipos;

		public Menu91_Ayuda m_Menu91_Ayuda;

		public Ventana_ActualizarPaciente m_Ventana_ActualizarPaciente;

		public Ventana_Archivos m_Ventana_Archivos;

		public Ventana_ArchivosWeb m_Ventana_ArchivosWeb;

		public Ventana_BK m_Ventana_BK;

		public Ventana_BusquedaC m_Ventana_BusquedaC;

		public Ventana_BusquedaCit m_Ventana_BusquedaCit;

		public Ventana_BusquedaS m_Ventana_BusquedaS;

		public Ventana_Calendario m_Ventana_Calendario;

		public Ventana_Colores m_Ventana_Colores;

		public Ventana_Configuracion m_Ventana_Configuracion;

		public Ventana_ConfiguracionWebFtp m_Ventana_ConfiguracionWebFtp;

		public Ventana_Controles m_Ventana_Controles;

		public Ventana_CorreoE m_Ventana_CorreoE;

		public Ventana_Creacion m_Ventana_Creacion;

		public Ventana_Distribucion m_Ventana_Distribucion;

		public Ventana_Eliminados m_Ventana_Eliminados;

		public Ventana_Equipos m_Ventana_Equipos;

		public Ventana_EquiposWeb m_Ventana_EquiposWeb;

		public Ventana_Estaciones m_Ventana_Estaciones;

		public Ventana_EstadisticaSel m_Ventana_EstadisticaSel;

		public Ventana_Estructuras m_Ventana_Estructuras;

		public Ventana_EstructurasPre m_Ventana_EstructurasPre;

		public Ventana_Etiquetas m_Ventana_Etiquetas;

		public Ventana_Exclusiones m_Ventana_Exclusiones;

		public Ventana_Fechas m_Ventana_Fechas;

		public Ventana_FechasconDetalle m_Ventana_FechasconDetalle;

		public Ventana_FormatoEG2 m_Ventana_FormatoEG2;

		public Ventana_FormatoInformeCE m_Ventana_FormatoInformeCE;

		public Ventana_FormatoInformeSE m_Ventana_FormatoInformeSE;

		public Ventana_FormatoIngreso m_Ventana_FormatoIngreso;

		public Ventana_FormatoPlanilla m_Ventana_FormatoPlanilla;

		public Ventana_Grupos m_Ventana_Grupos;

		public Ventana_Historico m_Ventana_Historico;

		public Ventana_HistoricoP m_Ventana_HistoricoP;

		public Ventana_HistoricoPaciente m_Ventana_HistoricoPaciente;

		public Ventana_Imagenes m_Ventana_Imagenes;

		public Ventana_ImagenesPropias m_Ventana_ImagenesPropias;

		public Ventana_ImagenesRes m_Ventana_ImagenesRes;

		public Ventana_Limites m_Ventana_Limites;

		public Ventana_Lotes m_Ventana_Lotes;

		public Ventana_MantencionCitaciones m_Ventana_MantencionCitaciones;

		public Ventana_MantencionWeb m_Ventana_MantencionWeb;

		public Ventana_MedicosWeb m_Ventana_MedicosWeb;

		public Ventana_NumerosdeControles m_Ventana_NumerosdeControles;

		public Ventana_NumerosdeOrden m_Ventana_NumerosdeOrden;

		public Ventana_Ordenes m_Ventana_Ordenes;

		public Ventana_OrdenImpresion m_Ventana_OrdenImpresion;

		public Ventana_PdfsBK m_Ventana_PdfsBK;

		public Ventana_Perfiles m_Ventana_Perfiles;

		public Ventana_Periodos m_Ventana_Periodos;

		public Ventana_PlanillaLocal m_Ventana_PlanillaLocal;

		public Ventana_ProcedenciasWeb m_Ventana_ProcedenciasWeb;

		public Ventana_Rayen m_Ventana_Rayen;

		public Ventana_Reglas m_Ventana_Reglas;

		public Ventana_RelacionesEst m_Ventana_RelacionesEst;

		public Ventana_Rutas m_Ventana_Rutas;

		public Ventana_Servidor m_Ventana_Servidor;

		public Ventana_Sesgos m_Ventana_Sesgos;

		public Ventana_Similes m_Ventana_Similes;

		public Ventana_Soporte m_Ventana_Soporte;

		public Ventana_SubGrupos m_Ventana_SubGrupos;

		public Ventana_TomadeMuestras m_Ventana_TomadeMuestras;

		public Ventana_TrazasHistorico m_Ventana_TrazasHistorico;

		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		public Form1C Form1C
		{
			[DebuggerNonUserCode]
			get
			{
				m_Form1C = Create__Instance__(m_Form1C);
				return m_Form1C;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Form1C)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Form1C);
				}
			}
		}

		public Form1S Form1S
		{
			[DebuggerNonUserCode]
			get
			{
				m_Form1S = Create__Instance__(m_Form1S);
				return m_Form1S;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Form1S)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Form1S);
				}
			}
		}

		public impresion impresion
		{
			[DebuggerNonUserCode]
			get
			{
				m_impresion = Create__Instance__(m_impresion);
				return m_impresion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_impresion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_impresion);
				}
			}
		}

		public Menu00_Base Menu00_Base
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu00_Base = Create__Instance__(m_Menu00_Base);
				return m_Menu00_Base;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu00_Base)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu00_Base);
				}
			}
		}

		public Menu11_Citaciones Menu11_Citaciones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu11_Citaciones = Create__Instance__(m_Menu11_Citaciones);
				return m_Menu11_Citaciones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu11_Citaciones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu11_Citaciones);
				}
			}
		}

		public Menu12_Cotizaciones Menu12_Cotizaciones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu12_Cotizaciones = Create__Instance__(m_Menu12_Cotizaciones);
				return m_Menu12_Cotizaciones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu12_Cotizaciones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu12_Cotizaciones);
				}
			}
		}

		public Menu21_TomadeMuestras Menu21_TomadeMuestras
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu21_TomadeMuestras = Create__Instance__(m_Menu21_TomadeMuestras);
				return m_Menu21_TomadeMuestras;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu21_TomadeMuestras)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu21_TomadeMuestras);
				}
			}
		}

		public Menu22_Recepcion Menu22_Recepcion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu22_Recepcion = Create__Instance__(m_Menu22_Recepcion);
				return m_Menu22_Recepcion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu22_Recepcion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu22_Recepcion);
				}
			}
		}

		public Menu23_Atencion Menu23_Atencion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu23_Atencion = Create__Instance__(m_Menu23_Atencion);
				return m_Menu23_Atencion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu23_Atencion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu23_Atencion);
				}
			}
		}

		public Menu31_Transferencias Menu31_Transferencias
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu31_Transferencias = Create__Instance__(m_Menu31_Transferencias);
				return m_Menu31_Transferencias;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu31_Transferencias)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu31_Transferencias);
				}
			}
		}

		public Menu32_Respaldos Menu32_Respaldos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu32_Respaldos = Create__Instance__(m_Menu32_Respaldos);
				return m_Menu32_Respaldos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu32_Respaldos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu32_Respaldos);
				}
			}
		}

		public Menu33_Intercambios Menu33_Intercambios
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu33_Intercambios = Create__Instance__(m_Menu33_Intercambios);
				return m_Menu33_Intercambios;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu33_Intercambios)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu33_Intercambios);
				}
			}
		}

		public Menu35_AuditoriaSesiones Menu35_AuditoriaSesiones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu35_AuditoriaSesiones = Create__Instance__(m_Menu35_AuditoriaSesiones);
				return m_Menu35_AuditoriaSesiones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu35_AuditoriaSesiones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu35_AuditoriaSesiones);
				}
			}
		}

		public Menu41_EstadisticaGeneral Menu41_EstadisticaGeneral
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu41_EstadisticaGeneral = Create__Instance__(m_Menu41_EstadisticaGeneral);
				return m_Menu41_EstadisticaGeneral;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu41_EstadisticaGeneral)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu41_EstadisticaGeneral);
				}
			}
		}

		public Menu42_EstadisticaEspecifica Menu42_EstadisticaEspecifica
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu42_EstadisticaEspecifica = Create__Instance__(m_Menu42_EstadisticaEspecifica);
				return m_Menu42_EstadisticaEspecifica;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu42_EstadisticaEspecifica)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu42_EstadisticaEspecifica);
				}
			}
		}

		public Menu43_EstadisticaValorizada Menu43_EstadisticaValorizada
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu43_EstadisticaValorizada = Create__Instance__(m_Menu43_EstadisticaValorizada);
				return m_Menu43_EstadisticaValorizada;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu43_EstadisticaValorizada)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu43_EstadisticaValorizada);
				}
			}
		}

		public Menu44_ControldeCalidad Menu44_ControldeCalidad
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu44_ControldeCalidad = Create__Instance__(m_Menu44_ControldeCalidad);
				return m_Menu44_ControldeCalidad;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu44_ControldeCalidad)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu44_ControldeCalidad);
				}
			}
		}

		public Menu51_ParametrizacionSistema Menu51_ParametrizacionSistema
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu51_ParametrizacionSistema = Create__Instance__(m_Menu51_ParametrizacionSistema);
				return m_Menu51_ParametrizacionSistema;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu51_ParametrizacionSistema)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu51_ParametrizacionSistema);
				}
			}
		}

		public Menu52_ParametrizacionLocal Menu52_ParametrizacionLocal
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu52_ParametrizacionLocal = Create__Instance__(m_Menu52_ParametrizacionLocal);
				return m_Menu52_ParametrizacionLocal;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu52_ParametrizacionLocal)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu52_ParametrizacionLocal);
				}
			}
		}

		public Menu54_FormatoInformes Menu54_FormatoInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu54_FormatoInformes = Create__Instance__(m_Menu54_FormatoInformes);
				return m_Menu54_FormatoInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu54_FormatoInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu54_FormatoInformes);
				}
			}
		}

		public Menu55_FormatoPlanillas Menu55_FormatoPlanillas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu55_FormatoPlanillas = Create__Instance__(m_Menu55_FormatoPlanillas);
				return m_Menu55_FormatoPlanillas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu55_FormatoPlanillas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu55_FormatoPlanillas);
				}
			}
		}

		public Menu56_FormatoListados Menu56_FormatoListados
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu56_FormatoListados = Create__Instance__(m_Menu56_FormatoListados);
				return m_Menu56_FormatoListados;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu56_FormatoListados)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu56_FormatoListados);
				}
			}
		}

		public Menu57_FormatoEtiquetas Menu57_FormatoEtiquetas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu57_FormatoEtiquetas = Create__Instance__(m_Menu57_FormatoEtiquetas);
				return m_Menu57_FormatoEtiquetas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu57_FormatoEtiquetas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu57_FormatoEtiquetas);
				}
			}
		}

		public Menu58_FormatoComprobantes Menu58_FormatoComprobantes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu58_FormatoComprobantes = Create__Instance__(m_Menu58_FormatoComprobantes);
				return m_Menu58_FormatoComprobantes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu58_FormatoComprobantes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu58_FormatoComprobantes);
				}
			}
		}

		public Menu61_DefinicionesBasicas Menu61_DefinicionesBasicas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu61_DefinicionesBasicas = Create__Instance__(m_Menu61_DefinicionesBasicas);
				return m_Menu61_DefinicionesBasicas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu61_DefinicionesBasicas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu61_DefinicionesBasicas);
				}
			}
		}

		public Menu62_DefinicionesAdicionales Menu62_DefinicionesAdicionales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu62_DefinicionesAdicionales = Create__Instance__(m_Menu62_DefinicionesAdicionales);
				return m_Menu62_DefinicionesAdicionales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu62_DefinicionesAdicionales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu62_DefinicionesAdicionales);
				}
			}
		}

		public Menu63_DefinicionesConstituyentes Menu63_DefinicionesConstituyentes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu63_DefinicionesConstituyentes = Create__Instance__(m_Menu63_DefinicionesConstituyentes);
				return m_Menu63_DefinicionesConstituyentes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu63_DefinicionesConstituyentes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu63_DefinicionesConstituyentes);
				}
			}
		}

		public Menu64_DefinicionesdeCostos Menu64_DefinicionesdeCostos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu64_DefinicionesdeCostos = Create__Instance__(m_Menu64_DefinicionesdeCostos);
				return m_Menu64_DefinicionesdeCostos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu64_DefinicionesdeCostos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu64_DefinicionesdeCostos);
				}
			}
		}

		public Menu65_DefinicionesComplementarias Menu65_DefinicionesComplementarias
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu65_DefinicionesComplementarias = Create__Instance__(m_Menu65_DefinicionesComplementarias);
				return m_Menu65_DefinicionesComplementarias;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu65_DefinicionesComplementarias)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu65_DefinicionesComplementarias);
				}
			}
		}

		public Menu66_Usuarios Menu66_Usuarios
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu66_Usuarios = Create__Instance__(m_Menu66_Usuarios);
				return m_Menu66_Usuarios;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu66_Usuarios)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu66_Usuarios);
				}
			}
		}

		public Menu67_Pacientes Menu67_Pacientes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu67_Pacientes = Create__Instance__(m_Menu67_Pacientes);
				return m_Menu67_Pacientes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu67_Pacientes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu67_Pacientes);
				}
			}
		}

		public Menu71_PrestacionesDefinicion Menu71_PrestacionesDefinicion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu71_PrestacionesDefinicion = Create__Instance__(m_Menu71_PrestacionesDefinicion);
				return m_Menu71_PrestacionesDefinicion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu71_PrestacionesDefinicion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu71_PrestacionesDefinicion);
				}
			}
		}

		public Menu72_PrestacionesValorizacion Menu72_PrestacionesValorizacion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu72_PrestacionesValorizacion = Create__Instance__(m_Menu72_PrestacionesValorizacion);
				return m_Menu72_PrestacionesValorizacion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu72_PrestacionesValorizacion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu72_PrestacionesValorizacion);
				}
			}
		}

		public Menu81_ConexionEquipos Menu81_ConexionEquipos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu81_ConexionEquipos = Create__Instance__(m_Menu81_ConexionEquipos);
				return m_Menu81_ConexionEquipos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu81_ConexionEquipos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu81_ConexionEquipos);
				}
			}
		}

		public Menu82_ComunicacionEquipos Menu82_ComunicacionEquipos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu82_ComunicacionEquipos = Create__Instance__(m_Menu82_ComunicacionEquipos);
				return m_Menu82_ComunicacionEquipos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu82_ComunicacionEquipos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu82_ComunicacionEquipos);
				}
			}
		}

		public Menu91_Ayuda Menu91_Ayuda
		{
			[DebuggerNonUserCode]
			get
			{
				m_Menu91_Ayuda = Create__Instance__(m_Menu91_Ayuda);
				return m_Menu91_Ayuda;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Menu91_Ayuda)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Menu91_Ayuda);
				}
			}
		}

		public Ventana_ActualizarPaciente Ventana_ActualizarPaciente
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ActualizarPaciente = Create__Instance__(m_Ventana_ActualizarPaciente);
				return m_Ventana_ActualizarPaciente;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ActualizarPaciente)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ActualizarPaciente);
				}
			}
		}

		public Ventana_Archivos Ventana_Archivos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Archivos = Create__Instance__(m_Ventana_Archivos);
				return m_Ventana_Archivos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Archivos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Archivos);
				}
			}
		}

		public Ventana_ArchivosWeb Ventana_ArchivosWeb
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ArchivosWeb = Create__Instance__(m_Ventana_ArchivosWeb);
				return m_Ventana_ArchivosWeb;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ArchivosWeb)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ArchivosWeb);
				}
			}
		}

		public Ventana_BK Ventana_BK
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_BK = Create__Instance__(m_Ventana_BK);
				return m_Ventana_BK;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_BK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_BK);
				}
			}
		}

		public Ventana_BusquedaC Ventana_BusquedaC
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_BusquedaC = Create__Instance__(m_Ventana_BusquedaC);
				return m_Ventana_BusquedaC;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_BusquedaC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_BusquedaC);
				}
			}
		}

		public Ventana_BusquedaCit Ventana_BusquedaCit
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_BusquedaCit = Create__Instance__(m_Ventana_BusquedaCit);
				return m_Ventana_BusquedaCit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_BusquedaCit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_BusquedaCit);
				}
			}
		}

		public Ventana_BusquedaS Ventana_BusquedaS
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_BusquedaS = Create__Instance__(m_Ventana_BusquedaS);
				return m_Ventana_BusquedaS;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_BusquedaS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_BusquedaS);
				}
			}
		}

		public Ventana_Calendario Ventana_Calendario
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Calendario = Create__Instance__(m_Ventana_Calendario);
				return m_Ventana_Calendario;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Calendario)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Calendario);
				}
			}
		}

		public Ventana_Colores Ventana_Colores
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Colores = Create__Instance__(m_Ventana_Colores);
				return m_Ventana_Colores;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Colores)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Colores);
				}
			}
		}

		public Ventana_Configuracion Ventana_Configuracion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Configuracion = Create__Instance__(m_Ventana_Configuracion);
				return m_Ventana_Configuracion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Configuracion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Configuracion);
				}
			}
		}

		public Ventana_ConfiguracionWebFtp Ventana_ConfiguracionWebFtp
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ConfiguracionWebFtp = Create__Instance__(m_Ventana_ConfiguracionWebFtp);
				return m_Ventana_ConfiguracionWebFtp;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ConfiguracionWebFtp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ConfiguracionWebFtp);
				}
			}
		}

		public Ventana_Controles Ventana_Controles
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Controles = Create__Instance__(m_Ventana_Controles);
				return m_Ventana_Controles;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Controles)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Controles);
				}
			}
		}

		public Ventana_CorreoE Ventana_CorreoE
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_CorreoE = Create__Instance__(m_Ventana_CorreoE);
				return m_Ventana_CorreoE;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_CorreoE)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_CorreoE);
				}
			}
		}

		public Ventana_Creacion Ventana_Creacion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Creacion = Create__Instance__(m_Ventana_Creacion);
				return m_Ventana_Creacion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Creacion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Creacion);
				}
			}
		}

		public Ventana_Distribucion Ventana_Distribucion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Distribucion = Create__Instance__(m_Ventana_Distribucion);
				return m_Ventana_Distribucion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Distribucion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Distribucion);
				}
			}
		}

		public Ventana_Eliminados Ventana_Eliminados
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Eliminados = Create__Instance__(m_Ventana_Eliminados);
				return m_Ventana_Eliminados;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Eliminados)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Eliminados);
				}
			}
		}

		public Ventana_Equipos Ventana_Equipos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Equipos = Create__Instance__(m_Ventana_Equipos);
				return m_Ventana_Equipos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Equipos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Equipos);
				}
			}
		}

		public Ventana_EquiposWeb Ventana_EquiposWeb
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_EquiposWeb = Create__Instance__(m_Ventana_EquiposWeb);
				return m_Ventana_EquiposWeb;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_EquiposWeb)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_EquiposWeb);
				}
			}
		}

		public Ventana_Estaciones Ventana_Estaciones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Estaciones = Create__Instance__(m_Ventana_Estaciones);
				return m_Ventana_Estaciones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Estaciones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Estaciones);
				}
			}
		}

		public Ventana_EstadisticaSel Ventana_EstadisticaSel
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_EstadisticaSel = Create__Instance__(m_Ventana_EstadisticaSel);
				return m_Ventana_EstadisticaSel;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_EstadisticaSel)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_EstadisticaSel);
				}
			}
		}

		public Ventana_Estructuras Ventana_Estructuras
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Estructuras = Create__Instance__(m_Ventana_Estructuras);
				return m_Ventana_Estructuras;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Estructuras)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Estructuras);
				}
			}
		}

		public Ventana_EstructurasPre Ventana_EstructurasPre
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_EstructurasPre = Create__Instance__(m_Ventana_EstructurasPre);
				return m_Ventana_EstructurasPre;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_EstructurasPre)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_EstructurasPre);
				}
			}
		}

		public Ventana_Etiquetas Ventana_Etiquetas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Etiquetas = Create__Instance__(m_Ventana_Etiquetas);
				return m_Ventana_Etiquetas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Etiquetas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Etiquetas);
				}
			}
		}

		public Ventana_Exclusiones Ventana_Exclusiones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Exclusiones = Create__Instance__(m_Ventana_Exclusiones);
				return m_Ventana_Exclusiones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Exclusiones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Exclusiones);
				}
			}
		}

		public Ventana_Fechas Ventana_Fechas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Fechas = Create__Instance__(m_Ventana_Fechas);
				return m_Ventana_Fechas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Fechas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Fechas);
				}
			}
		}

		public Ventana_FechasconDetalle Ventana_FechasconDetalle
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FechasconDetalle = Create__Instance__(m_Ventana_FechasconDetalle);
				return m_Ventana_FechasconDetalle;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FechasconDetalle)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FechasconDetalle);
				}
			}
		}

		public Ventana_FormatoEG2 Ventana_FormatoEG2
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FormatoEG2 = Create__Instance__(m_Ventana_FormatoEG2);
				return m_Ventana_FormatoEG2;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FormatoEG2)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FormatoEG2);
				}
			}
		}

		public Ventana_FormatoInformeCE Ventana_FormatoInformeCE
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FormatoInformeCE = Create__Instance__(m_Ventana_FormatoInformeCE);
				return m_Ventana_FormatoInformeCE;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FormatoInformeCE)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FormatoInformeCE);
				}
			}
		}

		public Ventana_FormatoInformeSE Ventana_FormatoInformeSE
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FormatoInformeSE = Create__Instance__(m_Ventana_FormatoInformeSE);
				return m_Ventana_FormatoInformeSE;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FormatoInformeSE)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FormatoInformeSE);
				}
			}
		}

		public Ventana_FormatoIngreso Ventana_FormatoIngreso
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FormatoIngreso = Create__Instance__(m_Ventana_FormatoIngreso);
				return m_Ventana_FormatoIngreso;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FormatoIngreso)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FormatoIngreso);
				}
			}
		}

		public Ventana_FormatoPlanilla Ventana_FormatoPlanilla
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_FormatoPlanilla = Create__Instance__(m_Ventana_FormatoPlanilla);
				return m_Ventana_FormatoPlanilla;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_FormatoPlanilla)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_FormatoPlanilla);
				}
			}
		}

		public Ventana_Grupos Ventana_Grupos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Grupos = Create__Instance__(m_Ventana_Grupos);
				return m_Ventana_Grupos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Grupos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Grupos);
				}
			}
		}

		public Ventana_Historico Ventana_Historico
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Historico = Create__Instance__(m_Ventana_Historico);
				return m_Ventana_Historico;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Historico)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Historico);
				}
			}
		}

		public Ventana_HistoricoP Ventana_HistoricoP
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_HistoricoP = Create__Instance__(m_Ventana_HistoricoP);
				return m_Ventana_HistoricoP;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_HistoricoP)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_HistoricoP);
				}
			}
		}

		public Ventana_HistoricoPaciente Ventana_HistoricoPaciente
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_HistoricoPaciente = Create__Instance__(m_Ventana_HistoricoPaciente);
				return m_Ventana_HistoricoPaciente;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_HistoricoPaciente)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_HistoricoPaciente);
				}
			}
		}

		public Ventana_Imagenes Ventana_Imagenes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Imagenes = Create__Instance__(m_Ventana_Imagenes);
				return m_Ventana_Imagenes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Imagenes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Imagenes);
				}
			}
		}

		public Ventana_ImagenesPropias Ventana_ImagenesPropias
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ImagenesPropias = Create__Instance__(m_Ventana_ImagenesPropias);
				return m_Ventana_ImagenesPropias;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ImagenesPropias)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ImagenesPropias);
				}
			}
		}

		public Ventana_ImagenesRes Ventana_ImagenesRes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ImagenesRes = Create__Instance__(m_Ventana_ImagenesRes);
				return m_Ventana_ImagenesRes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ImagenesRes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ImagenesRes);
				}
			}
		}

		public Ventana_Limites Ventana_Limites
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Limites = Create__Instance__(m_Ventana_Limites);
				return m_Ventana_Limites;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Limites)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Limites);
				}
			}
		}

		public Ventana_Lotes Ventana_Lotes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Lotes = Create__Instance__(m_Ventana_Lotes);
				return m_Ventana_Lotes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Lotes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Lotes);
				}
			}
		}

		public Ventana_MantencionCitaciones Ventana_MantencionCitaciones
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_MantencionCitaciones = Create__Instance__(m_Ventana_MantencionCitaciones);
				return m_Ventana_MantencionCitaciones;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_MantencionCitaciones)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_MantencionCitaciones);
				}
			}
		}

		public Ventana_MantencionWeb Ventana_MantencionWeb
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_MantencionWeb = Create__Instance__(m_Ventana_MantencionWeb);
				return m_Ventana_MantencionWeb;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_MantencionWeb)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_MantencionWeb);
				}
			}
		}

		public Ventana_MedicosWeb Ventana_MedicosWeb
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_MedicosWeb = Create__Instance__(m_Ventana_MedicosWeb);
				return m_Ventana_MedicosWeb;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_MedicosWeb)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_MedicosWeb);
				}
			}
		}

		public Ventana_NumerosdeControles Ventana_NumerosdeControles
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_NumerosdeControles = Create__Instance__(m_Ventana_NumerosdeControles);
				return m_Ventana_NumerosdeControles;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_NumerosdeControles)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_NumerosdeControles);
				}
			}
		}

		public Ventana_NumerosdeOrden Ventana_NumerosdeOrden
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_NumerosdeOrden = Create__Instance__(m_Ventana_NumerosdeOrden);
				return m_Ventana_NumerosdeOrden;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_NumerosdeOrden)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_NumerosdeOrden);
				}
			}
		}

		public Ventana_Ordenes Ventana_Ordenes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Ordenes = Create__Instance__(m_Ventana_Ordenes);
				return m_Ventana_Ordenes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Ordenes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Ordenes);
				}
			}
		}

		public Ventana_OrdenImpresion Ventana_OrdenImpresion
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_OrdenImpresion = Create__Instance__(m_Ventana_OrdenImpresion);
				return m_Ventana_OrdenImpresion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_OrdenImpresion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_OrdenImpresion);
				}
			}
		}

		public Ventana_PdfsBK Ventana_PdfsBK
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_PdfsBK = Create__Instance__(m_Ventana_PdfsBK);
				return m_Ventana_PdfsBK;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_PdfsBK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_PdfsBK);
				}
			}
		}

		public Ventana_Perfiles Ventana_Perfiles
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Perfiles = Create__Instance__(m_Ventana_Perfiles);
				return m_Ventana_Perfiles;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Perfiles)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Perfiles);
				}
			}
		}

		public Ventana_Periodos Ventana_Periodos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Periodos = Create__Instance__(m_Ventana_Periodos);
				return m_Ventana_Periodos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Periodos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Periodos);
				}
			}
		}

		public Ventana_PlanillaLocal Ventana_PlanillaLocal
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_PlanillaLocal = Create__Instance__(m_Ventana_PlanillaLocal);
				return m_Ventana_PlanillaLocal;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_PlanillaLocal)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_PlanillaLocal);
				}
			}
		}

		public Ventana_ProcedenciasWeb Ventana_ProcedenciasWeb
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_ProcedenciasWeb = Create__Instance__(m_Ventana_ProcedenciasWeb);
				return m_Ventana_ProcedenciasWeb;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_ProcedenciasWeb)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_ProcedenciasWeb);
				}
			}
		}

		public Ventana_Rayen Ventana_Rayen
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Rayen = Create__Instance__(m_Ventana_Rayen);
				return m_Ventana_Rayen;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Rayen)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Rayen);
				}
			}
		}

		public Ventana_Reglas Ventana_Reglas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Reglas = Create__Instance__(m_Ventana_Reglas);
				return m_Ventana_Reglas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Reglas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Reglas);
				}
			}
		}

		public Ventana_RelacionesEst Ventana_RelacionesEst
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_RelacionesEst = Create__Instance__(m_Ventana_RelacionesEst);
				return m_Ventana_RelacionesEst;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_RelacionesEst)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_RelacionesEst);
				}
			}
		}

		public Ventana_Rutas Ventana_Rutas
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Rutas = Create__Instance__(m_Ventana_Rutas);
				return m_Ventana_Rutas;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Rutas)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Rutas);
				}
			}
		}

		public Ventana_Servidor Ventana_Servidor
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Servidor = Create__Instance__(m_Ventana_Servidor);
				return m_Ventana_Servidor;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Servidor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Servidor);
				}
			}
		}

		public Ventana_Sesgos Ventana_Sesgos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Sesgos = Create__Instance__(m_Ventana_Sesgos);
				return m_Ventana_Sesgos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Sesgos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Sesgos);
				}
			}
		}

		public Ventana_Similes Ventana_Similes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Similes = Create__Instance__(m_Ventana_Similes);
				return m_Ventana_Similes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Similes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Similes);
				}
			}
		}

		public Ventana_Soporte Ventana_Soporte
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_Soporte = Create__Instance__(m_Ventana_Soporte);
				return m_Ventana_Soporte;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_Soporte)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_Soporte);
				}
			}
		}

		public Ventana_SubGrupos Ventana_SubGrupos
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_SubGrupos = Create__Instance__(m_Ventana_SubGrupos);
				return m_Ventana_SubGrupos;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_SubGrupos)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_SubGrupos);
				}
			}
		}

		public Ventana_TomadeMuestras Ventana_TomadeMuestras
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_TomadeMuestras = Create__Instance__(m_Ventana_TomadeMuestras);
				return m_Ventana_TomadeMuestras;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_TomadeMuestras)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_TomadeMuestras);
				}
			}
		}

		public Ventana_TrazasHistorico Ventana_TrazasHistorico
		{
			[DebuggerNonUserCode]
			get
			{
				m_Ventana_TrazasHistorico = Create__Instance__(m_Ventana_TrazasHistorico);
				return m_Ventana_TrazasHistorico;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Ventana_TrazasHistorico)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Ventana_TrazasHistorico);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || (Instance.IsDisposed ? true : false))
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError(ex);
					return ex.InnerException != null;
				}).Invoke())
				{
					string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", ex.InnerException.Message);
					throw new InvalidOperationException(resourceString, ex.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			instance.Dispose();
			instance = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class MyWebServices
	{
		public Nobel.cl.bioreval.www.il.IntercambiosLocales m_Nobel_cl_bioreval_www_il_IntercambiosLocales;

		public Nobel.cl.examenes_laboratorio.www.ei.EnvioInformes m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes;

		public Nobel.cl.examenesaltobiobio.www.ei.EnvioInformes m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes;

		public Nobel.cl.examenesbioanalysis.www.il.IntercambiosLocales m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales;

		public Nobel.cl.examenesbiolab.www.il.IntercambiosLocales m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales;

		public Nobel.cl.examenesbiomaas.www.il.IntercambiosLocales m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales;

		public Nobel.cl.examenescopiapo.www.ei.EnvioInformes m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes;

		public Nobel.cl.exameneshchanco.www.ei.EnvioInformes m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes;

		public Nobel.cl.exameneshmulchen.www.ei.EnvioInformes m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes;

		public Nobel.cl.exameneshmulchen.www.il.IntercambiosLocales m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales;

		public Nobel.cl.exameneshsantabarbara.www.ei.EnvioInformes m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes;

		public Nobel.cl.exameneshualpen.www.ei.EnvioInformes m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes;

		public Nobel.cl.exameneshyumbel.www.ei.EnvioInformes m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes;

		public Nobel.cl.exameneslabplaza.www.il.IntercambiosLocales m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales;

		public Nobel.cl.examenesplaza.www.il.IntercambiosLocales m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales;

		public Nobel.cl.examenessanignacio.www.ei.EnvioInformes m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes;

		public Nobel.cl.examenessanvicente.www.ei.EnvioInformes m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes;

		public Nobel.cl.examenestecmed.www.il.IntercambiosLocales m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales;

		public Nobel.cl.laboratorioenlinea.www.il.IntercambiosLocales m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales;

		public Nobel.cl.saludenred.prepplataformadeintegraciones.Laboratorio m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio;

		public Nobel.cl.saludenred.prepwsintegraciones2.Laboratorio m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio;

		public Nobel.cl.saludenred.prepwsintegraciones.Laboratorio m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio;

		public Nobel.cl.saludenred.wsintegraciones.Laboratorio m_Nobel_cl_saludenred_wsintegraciones_Laboratorio;

		public Nobel.cl.torrejonlab.www.il.IntercambiosLocales m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales;

		public Nobel.cl.weblab.biodiagnostico.il.IntercambiosLocales m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales;

		public Nobel.cl.weblab.www.il.IntercambiosLocales m_Nobel_cl_weblab_www_il_IntercambiosLocales;

		public Nobel.RayenWebReference.Laboratorio m_Nobel_RayenWebReference_Laboratorio;

		public Nobel.RayenWebReferencePruebas.Laboratorio m_Nobel_RayenWebReferencePruebas_Laboratorio;

		public procesosbklab m_procesosbklab;

		public ServicioCertificadoFonasa m_ServicioCertificadoFonasa;

		public swconsultaadmision m_swconsultaadmision;

		public Nobel.cl.bioreval.www.il.IntercambiosLocales Nobel_cl_bioreval_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_bioreval_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_bioreval_www_il_IntercambiosLocales);
				return m_Nobel_cl_bioreval_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_bioreval_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_bioreval_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenes_laboratorio.www.ei.EnvioInformes Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes);
				return m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenes_laboratorio_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.examenesaltobiobio.www.ei.EnvioInformes Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes);
				return m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenesaltobiobio_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.examenesbioanalysis.www.il.IntercambiosLocales Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales);
				return m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenesbioanalysis_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenesbiolab.www.il.IntercambiosLocales Nobel_cl_examenesbiolab_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales);
				return m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenesbiolab_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenesbiomaas.www.il.IntercambiosLocales Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales);
				return m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenesbiomaas_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenescopiapo.www.ei.EnvioInformes Nobel_cl_examenescopiapo_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes);
				return m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenescopiapo_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneshchanco.www.ei.EnvioInformes Nobel_cl_exameneshchanco_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes);
				return m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshchanco_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneshmulchen.www.ei.EnvioInformes Nobel_cl_exameneshmulchen_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes);
				return m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshmulchen_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneshmulchen.www.il.IntercambiosLocales Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales);
				return m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshmulchen_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.exameneshsantabarbara.www.ei.EnvioInformes Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes);
				return m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneshualpen.www.ei.EnvioInformes Nobel_cl_exameneshualpen_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes);
				return m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshualpen_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneshyumbel.www.ei.EnvioInformes Nobel_cl_exameneshyumbel_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes);
				return m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneshyumbel_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.exameneslabplaza.www.il.IntercambiosLocales Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales);
				return m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenesplaza.www.il.IntercambiosLocales Nobel_cl_examenesplaza_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales);
				return m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenesplaza_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.examenessanignacio.www.ei.EnvioInformes Nobel_cl_examenessanignacio_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes);
				return m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenessanignacio_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.examenessanvicente.www.ei.EnvioInformes Nobel_cl_examenessanvicente_www_ei_EnvioInformes
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes = Create__Instance__(m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes);
				return m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenessanvicente_www_ei_EnvioInformes);
				}
			}
		}

		public Nobel.cl.examenestecmed.www.il.IntercambiosLocales Nobel_cl_examenestecmed_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales);
				return m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_examenestecmed_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.laboratorioenlinea.www.il.IntercambiosLocales Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales);
				return m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_laboratorioenlinea_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.saludenred.prepplataformadeintegraciones.Laboratorio Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio = Create__Instance__(m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio);
				return m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio);
				}
			}
		}

		public Nobel.cl.saludenred.prepwsintegraciones2.Laboratorio Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio = Create__Instance__(m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio);
				return m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_saludenred_prepwsintegraciones2_Laboratorio);
				}
			}
		}

		public Nobel.cl.saludenred.prepwsintegraciones.Laboratorio Nobel_cl_saludenred_prepwsintegraciones_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio = Create__Instance__(m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio);
				return m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_saludenred_prepwsintegraciones_Laboratorio);
				}
			}
		}

		public Nobel.cl.saludenred.wsintegraciones.Laboratorio Nobel_cl_saludenred_wsintegraciones_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_saludenred_wsintegraciones_Laboratorio = Create__Instance__(m_Nobel_cl_saludenred_wsintegraciones_Laboratorio);
				return m_Nobel_cl_saludenred_wsintegraciones_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_saludenred_wsintegraciones_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_saludenred_wsintegraciones_Laboratorio);
				}
			}
		}

		public Nobel.cl.torrejonlab.www.il.IntercambiosLocales Nobel_cl_torrejonlab_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales);
				return m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_torrejonlab_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.weblab.biodiagnostico.il.IntercambiosLocales Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales);
				return m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_weblab_biodiagnostico_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.cl.weblab.www.il.IntercambiosLocales Nobel_cl_weblab_www_il_IntercambiosLocales
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_cl_weblab_www_il_IntercambiosLocales = Create__Instance__(m_Nobel_cl_weblab_www_il_IntercambiosLocales);
				return m_Nobel_cl_weblab_www_il_IntercambiosLocales;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_cl_weblab_www_il_IntercambiosLocales)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_cl_weblab_www_il_IntercambiosLocales);
				}
			}
		}

		public Nobel.RayenWebReference.Laboratorio Nobel_RayenWebReference_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_RayenWebReference_Laboratorio = Create__Instance__(m_Nobel_RayenWebReference_Laboratorio);
				return m_Nobel_RayenWebReference_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_RayenWebReference_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_RayenWebReference_Laboratorio);
				}
			}
		}

		public Nobel.RayenWebReferencePruebas.Laboratorio Nobel_RayenWebReferencePruebas_Laboratorio
		{
			[DebuggerNonUserCode]
			get
			{
				m_Nobel_RayenWebReferencePruebas_Laboratorio = Create__Instance__(m_Nobel_RayenWebReferencePruebas_Laboratorio);
				return m_Nobel_RayenWebReferencePruebas_Laboratorio;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Nobel_RayenWebReferencePruebas_Laboratorio)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Nobel_RayenWebReferencePruebas_Laboratorio);
				}
			}
		}

		public procesosbklab procesosbklab
		{
			[DebuggerNonUserCode]
			get
			{
				m_procesosbklab = Create__Instance__(m_procesosbklab);
				return m_procesosbklab;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_procesosbklab)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_procesosbklab);
				}
			}
		}

		public ServicioCertificadoFonasa ServicioCertificadoFonasa
		{
			[DebuggerNonUserCode]
			get
			{
				m_ServicioCertificadoFonasa = Create__Instance__(m_ServicioCertificadoFonasa);
				return m_ServicioCertificadoFonasa;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_ServicioCertificadoFonasa)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_ServicioCertificadoFonasa);
				}
			}
		}

		public swconsultaadmision swconsultaadmision
		{
			[DebuggerNonUserCode]
			get
			{
				m_swconsultaadmision = Create__Instance__(m_swconsultaadmision);
				return m_swconsultaadmision;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_swconsultaadmision)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_swconsultaadmision);
				}
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[ThreadStatic]
		[CompilerGenerated]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
