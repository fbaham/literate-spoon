using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu82_ComunicacionEquipos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("MSPrincipal")]
	private MenuStrip _MSPrincipal;

	[AccessedThroughProperty("TSMISesion")]
	private ToolStripMenuItem _TSMISesion;

	[AccessedThroughProperty("TSMIInicio")]
	private ToolStripMenuItem _TSMIInicio;

	[AccessedThroughProperty("TSMICierre")]
	private ToolStripMenuItem _TSMICierre;

	[AccessedThroughProperty("TSMISalida")]
	private ToolStripMenuItem _TSMISalida;

	[AccessedThroughProperty("TSMIPre")]
	private ToolStripMenuItem _TSMIPre;

	[AccessedThroughProperty("TSMICitaciones")]
	private ToolStripMenuItem _TSMICitaciones;

	[AccessedThroughProperty("TSMICotizaciones")]
	private ToolStripMenuItem _TSMICotizaciones;

	[AccessedThroughProperty("TSMIRutina")]
	private ToolStripMenuItem _TSMIRutina;

	[AccessedThroughProperty("TSMIToma")]
	private ToolStripMenuItem _TSMIToma;

	[AccessedThroughProperty("TSMIRecepcion")]
	private ToolStripMenuItem _TSMIRecepcion;

	[AccessedThroughProperty("TSMIAtencion")]
	private ToolStripMenuItem _TSMIAtencion;

	[AccessedThroughProperty("TSMIFlujo")]
	private ToolStripMenuItem _TSMIFlujo;

	[AccessedThroughProperty("TSMITransferencias")]
	private ToolStripMenuItem _TSMITransferencias;

	[AccessedThroughProperty("TSMIRespaldos")]
	private ToolStripMenuItem _TSMIRespaldos;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("TSMIEstadistica")]
	private ToolStripMenuItem _TSMIEstadistica;

	[AccessedThroughProperty("TSMIGeneral")]
	private ToolStripMenuItem _TSMIGeneral;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TSMIValorizada")]
	private ToolStripMenuItem _TSMIValorizada;

	[AccessedThroughProperty("TSMICalidad")]
	private ToolStripMenuItem _TSMICalidad;

	[AccessedThroughProperty("TSMIParametrizacion")]
	private ToolStripMenuItem _TSMIParametrizacion;

	[AccessedThroughProperty("TSMISistema")]
	private ToolStripMenuItem _TSMISistema;

	[AccessedThroughProperty("TSMIGlobal")]
	private ToolStripMenuItem _TSMIGlobal;

	[AccessedThroughProperty("TSMILocal")]
	private ToolStripMenuItem _TSMILocal;

	[AccessedThroughProperty("TSMIFormatos")]
	private ToolStripMenuItem _TSMIFormatos;

	[AccessedThroughProperty("TSMIFormatosInf")]
	private ToolStripMenuItem _TSMIFormatosInf;

	[AccessedThroughProperty("TSMIPlanillas")]
	private ToolStripMenuItem _TSMIPlanillas;

	[AccessedThroughProperty("TSMIRecibos")]
	private ToolStripMenuItem _TSMIRecibos;

	[AccessedThroughProperty("TSMIEtiquetas")]
	private ToolStripMenuItem _TSMIEtiquetas;

	[AccessedThroughProperty("TSMIDefiniciones")]
	private ToolStripMenuItem _TSMIDefiniciones;

	[AccessedThroughProperty("TSMIBasicos")]
	private ToolStripMenuItem _TSMIBasicos;

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMICostos")]
	private ToolStripMenuItem _TSMICostos;

	[AccessedThroughProperty("TSMIPredefinidos")]
	private ToolStripMenuItem _TSMIPredefinidos;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("TSMIPrestaciones")]
	private ToolStripMenuItem _TSMIPrestaciones;

	[AccessedThroughProperty("TSMIPrestacionesDef")]
	private ToolStripMenuItem _TSMIPrestacionesDef;

	[AccessedThroughProperty("TSMIPrestacionesVal")]
	private ToolStripMenuItem _TSMIPrestacionesVal;

	[AccessedThroughProperty("TSMIConexion")]
	private ToolStripMenuItem _TSMIConexion;

	[AccessedThroughProperty("TSMIAyuda")]
	private ToolStripMenuItem _TSMIAyuda;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("BIncorporar")]
	private Button _BIncorporar;

	[AccessedThroughProperty("DGVHistorial")]
	private DataGridView _DGVHistorial;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("CBInstancia")]
	private ComboBox _CBInstancia;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("STSPrincipal")]
	private StatusStrip _STSPrincipal;

	[AccessedThroughProperty("TSSLEstacionL")]
	private ToolStripStatusLabel _TSSLEstacionL;

	[AccessedThroughProperty("TSSLEstacion")]
	private ToolStripStatusLabel _TSSLEstacion;

	[AccessedThroughProperty("TSSLServidor")]
	private ToolStripStatusLabel _TSSLServidor;

	[AccessedThroughProperty("TSSLUsuarioL")]
	private ToolStripStatusLabel _TSSLUsuarioL;

	[AccessedThroughProperty("TSSLUsuario")]
	private ToolStripStatusLabel _TSSLUsuario;

	[AccessedThroughProperty("TSSLFechaL")]
	private ToolStripStatusLabel _TSSLFechaL;

	[AccessedThroughProperty("TSSLFecha")]
	private ToolStripStatusLabel _TSSLFecha;

	[AccessedThroughProperty("TSSLHoraL")]
	private ToolStripStatusLabel _TSSLHoraL;

	[AccessedThroughProperty("TSSLHora")]
	private ToolStripStatusLabel _TSSLHora;

	[AccessedThroughProperty("TSSLEstadoL")]
	private ToolStripStatusLabel _TSSLEstadoL;

	[AccessedThroughProperty("TSSLEstado")]
	private ToolStripStatusLabel _TSSLEstado;

	[AccessedThroughProperty("TSPB")]
	private ToolStripProgressBar _TSPB;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CHT")]
	private CheckBox _CHT;

	[AccessedThroughProperty("TBMax")]
	private TextBox _TBMax;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("TBCtl3")]
	private TextBox _TBCtl3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBCtl2")]
	private TextBox _TBCtl2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBCtl1")]
	private TextBox _TBCtl1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBDig")]
	private TextBox _TBDig;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("DTPFechaA")]
	private DateTimePicker _DTPFechaA;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CHRep")]
	private CheckBox _CHRep;

	[AccessedThroughProperty("TBIns")]
	private TextBox _TBIns;

	[AccessedThroughProperty("TBSigla")]
	private TextBox _TBSigla;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("BBuscarT")]
	private Button _BBuscarT;

	[AccessedThroughProperty("TBTxt")]
	private TextBox _TBTxt;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CHF")]
	private CheckBox _CHF;

	private const int indice = 16;

	private string servidorlab;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string registro;

	private string entrada;

	private string salida;

	private string estacion;

	private string instancia;

	private int fila;

	private int tipo;

	private bool admin;

	private bool soporte;

	private bool monitor;

	private string[] ordinal;

	internal virtual MenuStrip MSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _MSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MSPrincipal = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISesion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIInicio = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICierre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICierre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICierre != null)
			{
				_TSMICierre.Click -= TSMICierre_Click;
			}
			_TSMICierre = value;
			if (_TSMICierre != null)
			{
				_TSMICierre.Click += TSMICierre_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMISalida
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISalida;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMISalida != null)
			{
				_TSMISalida.Click -= TSMISalida_Click;
			}
			_TSMISalida = value;
			if (_TSMISalida != null)
			{
				_TSMISalida.Click += TSMISalida_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPre = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click -= TSMICitaciones_Click;
			}
			_TSMICitaciones = value;
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click += TSMICitaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICotizaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICotizaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click -= TSMICotizaciones_Click;
			}
			_TSMICotizaciones = value;
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click += TSMICotizaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRutina
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRutina;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIRutina = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIToma
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIToma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIToma != null)
			{
				_TSMIToma.Click -= TSMIToma_Click;
			}
			_TSMIToma = value;
			if (_TSMIToma != null)
			{
				_TSMIToma.Click += TSMIToma_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click -= TSMIRecepcion_Click;
			}
			_TSMIRecepcion = value;
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click += TSMIRecepcion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click -= TSMIAtencion_Click;
			}
			_TSMIAtencion = value;
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click += TSMIAtencion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFlujo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFlujo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFlujo = value;
		}
	}

	internal virtual ToolStripMenuItem TSMITransferencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMITransferencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click -= TSMITransferencias_Click;
			}
			_TSMITransferencias = value;
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click += TSMITransferencias_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRespaldos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRespaldos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click -= TSMIRespaldos_Click;
			}
			_TSMIRespaldos = value;
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click += TSMIRespaldos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIIntercambios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIIntercambios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click -= TSMIIntercambios_Click;
			}
			_TSMIIntercambios = value;
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click += TSMIIntercambios_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEstadistica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEstadistica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIEstadistica = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGeneral
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click -= TSMIGeneral_Click;
			}
			_TSMIGeneral = value;
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click += TSMIGeneral_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEspecifica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEspecifica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click -= TSMIEspecifica_Click;
			}
			_TSMIEspecifica = value;
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click += TSMIEspecifica_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIValorizada
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIValorizada;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click -= TSMIValorizada_Click;
			}
			_TSMIValorizada = value;
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click += TSMIValorizada_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICalidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICalidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click -= TSMICalidad_Click;
			}
			_TSMICalidad = value;
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click += TSMICalidad_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIParametrizacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIParametrizacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIParametrizacion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISistema
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISistema;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISistema = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGlobal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGlobal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click -= TSMIGlobal_Click;
			}
			_TSMIGlobal = value;
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click += TSMIGlobal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMILocal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMILocal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMILocal != null)
			{
				_TSMILocal.Click -= TSMILocal_Click;
			}
			_TSMILocal = value;
			if (_TSMILocal != null)
			{
				_TSMILocal.Click += TSMILocal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFormatos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatosInf
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatosInf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click -= TSMIFormatosInf_Click;
			}
			_TSMIFormatosInf = value;
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click += TSMIFormatosInf_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPlanillas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPlanillas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click -= TSMIPlanillas_Click;
			}
			_TSMIPlanillas = value;
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click += TSMIPlanillas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecibos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecibos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click -= TSMIRecibos_Click;
			}
			_TSMIRecibos = value;
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click += TSMIRecibos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEtiquetas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEtiquetas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click -= TSMIEtiquetas_Click;
			}
			_TSMIEtiquetas = value;
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click += TSMIEtiquetas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIDefiniciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIDefiniciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIDefiniciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIBasicos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIBasicos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click -= TSMIBasicos_Click;
			}
			_TSMIBasicos = value;
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click += TSMIBasicos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAdicionales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAdicionales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click -= TSMIAdicionales_Click;
			}
			_TSMIAdicionales = value;
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click += TSMIAdicionales_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConstituyentes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConstituyentes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click -= TSMIConstituyentes_Click;
			}
			_TSMIConstituyentes = value;
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click += TSMIConstituyentes_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICostos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICostos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICostos != null)
			{
				_TSMICostos.Click -= TSMICostos_Click;
			}
			_TSMICostos = value;
			if (_TSMICostos != null)
			{
				_TSMICostos.Click += TSMICostos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPredefinidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPredefinidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPredefinidos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIUsuarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIUsuarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click -= TSMIUsuarios_Click_1;
			}
			_TSMIUsuarios = value;
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click += TSMIUsuarios_Click_1;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click -= TSMIPacientes_Click;
			}
			_TSMIPacientes = value;
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click += TSMIPacientes_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPrestaciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click -= TSMIPrestacionesDef_Click;
			}
			_TSMIPrestacionesDef = value;
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click += TSMIPrestacionesDef_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click -= TSMIPrestacionesVal_Click;
			}
			_TSMIPrestacionesVal = value;
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click += TSMIPrestacionesVal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConexion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConexion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIConexion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIAyuda
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAyuda;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click -= TSMIAyuda_Click;
			}
			_TSMIAyuda = value;
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click += TSMIAyuda_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click -= TSMIRefresco_Click;
			}
			_TSMIRefresco = value;
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click += TSMIRefresco_Click;
			}
		}
	}

	internal virtual Timer Timer
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Timer != null)
			{
				_Timer.Tick -= Timer_Tick;
			}
			_Timer = value;
			if (_Timer != null)
			{
				_Timer.Tick += Timer_Tick;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConfiguracion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConfiguracion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click -= TSMIConfiguracion_Click;
			}
			_TSMIConfiguracion = value;
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click += TSMIConfiguracion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click -= TSMIRegistro_Click;
			}
			_TSMIRegistro = value;
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click += TSMIRegistro_Click;
			}
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual Button BIncorporar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIncorporar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIncorporar != null)
			{
				_BIncorporar.Click -= BIncorporar_Click;
			}
			_BIncorporar = value;
			if (_BIncorporar != null)
			{
				_BIncorporar.Click += BIncorporar_Click;
			}
		}
	}

	internal virtual DataGridView DGVHistorial
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVHistorial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVHistorial != null)
			{
				_DGVHistorial.CellBeginEdit -= DGVHistorial_CellBeginEdit;
			}
			_DGVHistorial = value;
			if (_DGVHistorial != null)
			{
				_DGVHistorial.CellBeginEdit += DGVHistorial_CellBeginEdit;
			}
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual ComboBox CBInstancia
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBInstancia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBInstancia = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Button BBuscar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscar != null)
			{
				_BBuscar.Click -= BBuscar_Click;
			}
			_BBuscar = value;
			if (_BBuscar != null)
			{
				_BBuscar.Click += BBuscar_Click;
			}
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual StatusStrip STSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _STSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_STSPrincipal = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacionL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacion = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLServidor = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuarioL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuarioL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuarioL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuario = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFechaL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFechaL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFechaL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFecha = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHoraL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHoraL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHoraL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHora = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstadoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstadoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstadoL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstado = value;
		}
	}

	internal virtual ToolStripProgressBar TSPB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSPB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSPB = value;
		}
	}

	internal virtual Button BMenuP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMenuP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMenuP != null)
			{
				_BMenuP.Click -= BMenuP_Click;
			}
			_BMenuP = value;
			if (_BMenuP != null)
			{
				_BMenuP.Click += BMenuP_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIComplementarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIComplementarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click -= TSMIComplementarios_Click;
			}
			_TSMIComplementarios = value;
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click += TSMIComplementarios_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIListados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIListados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIListados != null)
			{
				_TSMIListados.Click -= TSMIListados_Click;
			}
			_TSMIListados = value;
			if (_TSMIListados != null)
			{
				_TSMIListados.Click += TSMIListados_Click;
			}
		}
	}

	internal virtual CheckBox CHT
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHT != null)
			{
				_CHT.CheckedChanged -= CHT_CheckedChanged;
			}
			_CHT = value;
			if (_CHT != null)
			{
				_CHT.CheckedChanged += CHT_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMax = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual TextBox TBCtl3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCtl3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCtl3 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox TBCtl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCtl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCtl2 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox TBCtl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCtl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCtl1 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual TextBox TBDig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDig = value;
		}
	}

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual DateTimePicker DTPFechaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaA = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual CheckBox CHRep
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRep = value;
		}
	}

	internal virtual TextBox TBIns
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIns = value;
		}
	}

	internal virtual TextBox TBSigla
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSigla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSigla = value;
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Button BBuscarT
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscarT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscarT != null)
			{
				_BBuscarT.Click -= BBuscarT_Click;
			}
			_BBuscarT = value;
			if (_BBuscarT != null)
			{
				_BBuscarT.Click += BBuscarT_Click;
			}
		}
	}

	internal virtual TextBox TBTxt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTxt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTxt = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual CheckBox CHF
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF = value;
		}
	}

	public Menu82_ComunicacionEquipos()
	{
		Load += Comunicacion_Load;
		Activated += Conexion_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		monitor = false;
		ordinal = new string[16]
		{
			"", "Primera", "Segunda", "Tercera", "Cuarta", "Quinta", "Sexta", "Séptima", "Octava", "Novena",
			"Décima", "Décimo Primera", "Décimo Segunda", "Décimo Tercera", "Décimo Cuarta", "Décimo Quinta"
		};
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu82_ComunicacionEquipos));
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones.Click += new System.EventHandler(this.TSMICitaciones_Click);
		this._TSMICotizaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones.Click += new System.EventHandler(this.TSMICotizaciones_Click);
		this.TSMIRutina = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma.Click += new System.EventHandler(this.TSMIToma_Click);
		this._TSMIRecepcion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecepcion.Click += new System.EventHandler(this.TSMIRecepcion_Click);
		this._TSMIAtencion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAtencion.Click += new System.EventHandler(this.TSMIAtencion_Click);
		this.TSMIFlujo = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias.Click += new System.EventHandler(this.TSMITransferencias_Click);
		this._TSMIRespaldos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRespaldos.Click += new System.EventHandler(this.TSMIRespaldos_Click);
		this._TSMIIntercambios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIIntercambios.Click += new System.EventHandler(this.TSMIIntercambios_Click);
		this.TSMIEstadistica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral.Click += new System.EventHandler(this.TSMIGeneral_Click);
		this._TSMIEspecifica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEspecifica.Click += new System.EventHandler(this.TSMIEspecifica_Click);
		this._TSMIValorizada = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIValorizada.Click += new System.EventHandler(this.TSMIValorizada_Click);
		this._TSMICalidad = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICalidad.Click += new System.EventHandler(this.TSMICalidad_Click);
		this.TSMIParametrizacion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMISistema = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal.Click += new System.EventHandler(this.TSMIGlobal_Click);
		this._TSMILocal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMILocal.Click += new System.EventHandler(this.TSMILocal_Click);
		this.TSMIFormatos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf.Click += new System.EventHandler(this.TSMIFormatosInf_Click);
		this._TSMIPlanillas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPlanillas.Click += new System.EventHandler(this.TSMIPlanillas_Click);
		this._TSMIListados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIListados.Click += new System.EventHandler(this.TSMIListados_Click);
		this._TSMIRecibos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecibos.Click += new System.EventHandler(this.TSMIRecibos_Click);
		this._TSMIEtiquetas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEtiquetas.Click += new System.EventHandler(this.TSMIEtiquetas_Click);
		this.TSMIDefiniciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos.Click += new System.EventHandler(this.TSMIBasicos_Click);
		this._TSMIConstituyentes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConstituyentes.Click += new System.EventHandler(this.TSMIConstituyentes_Click);
		this._TSMIAdicionales = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAdicionales.Click += new System.EventHandler(this.TSMIAdicionales_Click);
		this._TSMIComplementarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIComplementarios.Click += new System.EventHandler(this.TSMIComplementarios_Click);
		this._TSMICostos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos.Click += new System.EventHandler(this.TSMICostos_Click);
		this.TSMIPredefinidos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click_1);
		this._TSMIPacientes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPacientes.Click += new System.EventHandler(this.TSMIPacientes_Click);
		this.TSMIPrestaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef.Click += new System.EventHandler(this.TSMIPrestacionesDef_Click);
		this._TSMIPrestacionesVal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesVal.Click += new System.EventHandler(this.TSMIPrestacionesVal_Click);
		this.TSMIConexion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion.Click += new System.EventHandler(this.TSMIConfiguracion_Click);
		this._TSMIRegistro = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRegistro.Click += new System.EventHandler(this.TSMIRegistro_Click);
		this._TSMIAyuda = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAyuda.Click += new System.EventHandler(this.TSMIAyuda_Click);
		this._TSMIRefresco = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRefresco.Click += new System.EventHandler(this.TSMIRefresco_Click);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.Label12 = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.CHRep = new System.Windows.Forms.CheckBox();
		this._CHT = new System.Windows.Forms.CheckBox();
		this._CHT.CheckedChanged += new System.EventHandler(this.CHT_CheckedChanged);
		this.Button3 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this._BIncorporar = new System.Windows.Forms.Button();
		this._BIncorporar.Click += new System.EventHandler(this.BIncorporar_Click);
		this._DGVHistorial = new System.Windows.Forms.DataGridView();
		this._DGVHistorial.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVHistorial_CellBeginEdit);
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TBSigla = new System.Windows.Forms.TextBox();
		this.TBIns = new System.Windows.Forms.TextBox();
		this.TBMax = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBDig = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this.CBInstancia = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this.STSPrincipal = new System.Windows.Forms.StatusStrip();
		this.TSSLEstacionL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstacion = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLServidor = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuarioL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuario = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFechaL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFecha = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHoraL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHora = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstadoL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstado = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSPB = new System.Windows.Forms.ToolStripProgressBar();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TBCtl3 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBCtl2 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBCtl1 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.DTPFechaA = new System.Windows.Forms.DateTimePicker();
		this.Label11 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this._BBuscarT = new System.Windows.Forms.Button();
		this._BBuscarT.Click += new System.EventHandler(this.BBuscarT_Click);
		this.TBTxt = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.CHF = new System.Windows.Forms.CheckBox();
		this.MSPrincipal.SuspendLayout();
		this.Panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVHistorial).BeginInit();
		this.Panel1.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda,
			this._TSMIRefresco
		});
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		System.Drawing.Size size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 108;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIInicio, this._TSMICierre, this._TSMISalida });
		this.TSMISesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(62, 20);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this.TSMIInicio.Enabled = false;
		this.TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this.TSMIInicio;
		size = new System.Drawing.Size(115, 22);
		tSMIInicio.Size = size;
		this.TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(115, 22);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(115, 22);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICitaciones, this._TSMICotizaciones });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(219, 22);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(219, 22);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(219, 22);
		tSMIAtencion.Size = size;
		this._TSMIAtencion.Text = "Atención";
		this.TSMIFlujo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMITransferencias, this._TSMIRespaldos, this._TSMIIntercambios });
		this.TSMIFlujo.Name = "TSMIFlujo";
		System.Windows.Forms.ToolStripMenuItem tSMIFlujo = this.TSMIFlujo;
		size = new System.Drawing.Size(89, 20);
		tSMIFlujo.Size = size;
		this.TSMIFlujo.Text = "Movimiento";
		this._TSMITransferencias.Name = "TSMITransferencias";
		System.Windows.Forms.ToolStripMenuItem tSMITransferencias = this._TSMITransferencias;
		size = new System.Drawing.Size(166, 22);
		tSMITransferencias.Size = size;
		this._TSMITransferencias.Text = "Transferencias";
		this._TSMIRespaldos.Name = "TSMIRespaldos";
		System.Windows.Forms.ToolStripMenuItem tSMIRespaldos = this._TSMIRespaldos;
		size = new System.Drawing.Size(166, 22);
		tSMIRespaldos.Size = size;
		this._TSMIRespaldos.Text = "Respaldos";
		this._TSMIIntercambios.Name = "TSMIIntercambios";
		System.Windows.Forms.ToolStripMenuItem tSMIIntercambios = this._TSMIIntercambios;
		size = new System.Drawing.Size(166, 22);
		tSMIIntercambios.Size = size;
		this._TSMIIntercambios.Text = "Intercambios";
		this.TSMIEstadistica.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIGeneral, this._TSMIEspecifica, this._TSMIValorizada, this._TSMICalidad });
		this.TSMIEstadistica.Name = "TSMIEstadistica";
		System.Windows.Forms.ToolStripMenuItem tSMIEstadistica = this.TSMIEstadistica;
		size = new System.Drawing.Size(86, 20);
		tSMIEstadistica.Size = size;
		this.TSMIEstadistica.Text = "Estadística";
		this._TSMIGeneral.Name = "TSMIGeneral";
		System.Windows.Forms.ToolStripMenuItem tSMIGeneral = this._TSMIGeneral;
		size = new System.Drawing.Size(187, 22);
		tSMIGeneral.Size = size;
		this._TSMIGeneral.Text = "General";
		this._TSMIEspecifica.Name = "TSMIEspecifica";
		System.Windows.Forms.ToolStripMenuItem tSMIEspecifica = this._TSMIEspecifica;
		size = new System.Drawing.Size(187, 22);
		tSMIEspecifica.Size = size;
		this._TSMIEspecifica.Text = "Específica";
		this._TSMIValorizada.Name = "TSMIValorizada";
		System.Windows.Forms.ToolStripMenuItem tSMIValorizada = this._TSMIValorizada;
		size = new System.Drawing.Size(187, 22);
		tSMIValorizada.Size = size;
		this._TSMIValorizada.Text = "Valorizada";
		this._TSMICalidad.Name = "TSMICalidad";
		System.Windows.Forms.ToolStripMenuItem tSMICalidad = this._TSMICalidad;
		size = new System.Drawing.Size(187, 22);
		tSMICalidad.Size = size;
		this._TSMICalidad.Text = "Control de Calidad";
		this.TSMIParametrizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.TSMISistema, this.TSMIFormatos });
		this.TSMIParametrizacion.Name = "TSMIParametrizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIParametrizacion = this.TSMIParametrizacion;
		size = new System.Drawing.Size(117, 20);
		tSMIParametrizacion.Size = size;
		this.TSMIParametrizacion.Text = "Parametrización";
		this.TSMISistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIGlobal, this._TSMILocal });
		this.TSMISistema.Name = "TSMISistema";
		System.Windows.Forms.ToolStripMenuItem tSMISistema = this.TSMISistema;
		size = new System.Drawing.Size(133, 22);
		tSMISistema.Size = size;
		this.TSMISistema.Text = "Sistema";
		this._TSMIGlobal.Name = "TSMIGlobal";
		System.Windows.Forms.ToolStripMenuItem tSMIGlobal = this._TSMIGlobal;
		size = new System.Drawing.Size(201, 22);
		tSMIGlobal.Size = size;
		this._TSMIGlobal.Text = "Configuración Global";
		this._TSMILocal.Name = "TSMILocal";
		System.Windows.Forms.ToolStripMenuItem tSMILocal = this._TSMILocal;
		size = new System.Drawing.Size(201, 22);
		tSMILocal.Size = size;
		this._TSMILocal.Text = "Configuración Local";
		this.TSMIFormatos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._TSMIFormatosInf, this._TSMIPlanillas, this._TSMIListados, this._TSMIRecibos, this._TSMIEtiquetas });
		this.TSMIFormatos.Name = "TSMIFormatos";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatos = this.TSMIFormatos;
		size = new System.Drawing.Size(133, 22);
		tSMIFormatos.Size = size;
		this.TSMIFormatos.Text = "Formatos";
		this._TSMIFormatosInf.Name = "TSMIFormatosInf";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatosInf = this._TSMIFormatosInf;
		size = new System.Drawing.Size(218, 22);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(218, 22);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(218, 22);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(218, 22);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(218, 22);
		tSMIEtiquetas.Size = size;
		this._TSMIEtiquetas.Text = "Etiquetas";
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this.TSMIPredefinidos, this._TSMIUsuarios, this._TSMIPacientes });
		this.TSMIDefiniciones.Name = "TSMIDefiniciones";
		System.Windows.Forms.ToolStripMenuItem tSMIDefiniciones = this.TSMIDefiniciones;
		size = new System.Drawing.Size(94, 20);
		tSMIDefiniciones.Size = size;
		this.TSMIDefiniciones.Text = "Definiciones";
		this._TSMIBasicos.Name = "TSMIBasicos";
		System.Windows.Forms.ToolStripMenuItem tSMIBasicos = this._TSMIBasicos;
		size = new System.Drawing.Size(249, 22);
		tSMIBasicos.Size = size;
		this._TSMIBasicos.Text = "Elementos Básicos";
		this._TSMIConstituyentes.Name = "TSMIConstituyentes";
		System.Windows.Forms.ToolStripMenuItem tSMIConstituyentes = this._TSMIConstituyentes;
		size = new System.Drawing.Size(249, 22);
		tSMIConstituyentes.Size = size;
		this._TSMIConstituyentes.Text = "Elementos Constituyentes";
		this._TSMIAdicionales.Name = "TSMIAdicionales";
		System.Windows.Forms.ToolStripMenuItem tSMIAdicionales = this._TSMIAdicionales;
		size = new System.Drawing.Size(249, 22);
		tSMIAdicionales.Size = size;
		this._TSMIAdicionales.Text = "Elementos Adicionales";
		this._TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this._TSMIComplementarios;
		size = new System.Drawing.Size(249, 22);
		tSMIComplementarios.Size = size;
		this._TSMIComplementarios.Text = "Elementos Complementarios";
		this._TSMICostos.Name = "TSMICostos";
		System.Windows.Forms.ToolStripMenuItem tSMICostos = this._TSMICostos;
		size = new System.Drawing.Size(249, 22);
		tSMICostos.Size = size;
		this._TSMICostos.Text = "Elementos de Costos";
		this.TSMIPredefinidos.Name = "TSMIPredefinidos";
		System.Windows.Forms.ToolStripMenuItem tSMIPredefinidos = this.TSMIPredefinidos;
		size = new System.Drawing.Size(249, 22);
		tSMIPredefinidos.Size = size;
		this.TSMIPredefinidos.Text = "Resultados Predefinidos";
		this.TSMIPredefinidos.Visible = false;
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(249, 22);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Name = "TSMIPacientes";
		System.Windows.Forms.ToolStripMenuItem tSMIPacientes = this._TSMIPacientes;
		size = new System.Drawing.Size(249, 22);
		tSMIPacientes.Size = size;
		this._TSMIPacientes.Text = "Pacientes";
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIPrestacionesDef, this._TSMIPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(99, 20);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this._TSMIPrestacionesDef;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesDef.Size = size;
		this._TSMIPrestacionesDef.Text = "Definición";
		this._TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this._TSMIPrestacionesVal;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesVal.Size = size;
		this._TSMIPrestacionesVal.Text = "Valorización";
		this.TSMIConexion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIConfiguracion, this._TSMIRegistro });
		this.TSMIConexion.Name = "TSMIConexion";
		System.Windows.Forms.ToolStripMenuItem tSMIConexion = this.TSMIConexion;
		size = new System.Drawing.Size(126, 20);
		tSMIConexion.Size = size;
		this.TSMIConexion.Text = "AutoAnalizadores";
		this._TSMIConfiguracion.Name = "TSMIConfiguracion";
		System.Windows.Forms.ToolStripMenuItem tSMIConfiguracion = this._TSMIConfiguracion;
		size = new System.Drawing.Size(234, 22);
		tSMIConfiguracion.Size = size;
		this._TSMIConfiguracion.Text = "Configuración";
		this._TSMIRegistro.Enabled = false;
		this._TSMIRegistro.Name = "TSMIRegistro";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistro = this._TSMIRegistro;
		size = new System.Drawing.Size(234, 22);
		tSMIRegistro.Size = size;
		this._TSMIRegistro.Text = "Registro de Comunicación";
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(59, 20);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Interval = 60000;
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.Color.Transparent;
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label12;
		location = new System.Drawing.Point(41, 119);
		label.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label2 = this.Label12;
		size = new System.Drawing.Size(62, 13);
		label2.Size = size;
		this.Label12.TabIndex = 111;
		this.Label12.Text = "Historial";
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.Button4);
		this.Panel4.Controls.Add(this.Button1);
		this.Panel4.Controls.Add(this.CHRep);
		this.Panel4.Controls.Add(this._CHT);
		this.Panel4.Controls.Add(this.Button3);
		this.Panel4.Controls.Add(this.Button2);
		this.Panel4.Controls.Add(this._BIncorporar);
		this.Panel4.Controls.Add(this._DGVHistorial);
		System.Windows.Forms.Panel panel = this.Panel4;
		location = new System.Drawing.Point(27, 126);
		panel.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel2 = this.Panel4;
		size = new System.Drawing.Size(953, 542);
		panel2.Size = size;
		this.Panel4.TabIndex = 110;
		this.Button4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.Button4;
		location = new System.Drawing.Point(436, 511);
		button.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button2 = this.Button4;
		size = new System.Drawing.Size(76, 24);
		button2.Size = size;
		this.Button4.TabIndex = 106;
		this.Button4.Text = "Importar";
		this.Button4.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(341, 511);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(76, 24);
		button4.Size = size;
		this.Button1.TabIndex = 105;
		this.Button1.Text = "Exportar";
		this.Button1.UseVisualStyleBackColor = true;
		this.CHRep.AutoSize = true;
		this.CHRep.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHRep = this.CHRep;
		location = new System.Drawing.Point(712, 516);
		cHRep.Location = location;
		this.CHRep.Name = "CHRep";
		System.Windows.Forms.CheckBox cHRep2 = this.CHRep;
		size = new System.Drawing.Size(71, 17);
		cHRep2.Size = size;
		this.CHRep.TabIndex = 104;
		this.CHRep.Text = "Reporte";
		this.CHRep.UseVisualStyleBackColor = true;
		this._CHT.AutoSize = true;
		this._CHT.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHT = this._CHT;
		location = new System.Drawing.Point(849, 3);
		cHT.Location = location;
		this._CHT.Name = "CHT";
		System.Windows.Forms.CheckBox cHT2 = this._CHT;
		size = new System.Drawing.Size(59, 17);
		cHT2.Size = size;
		this._CHT.TabIndex = 103;
		this._CHT.Text = "Todos";
		this._CHT.UseVisualStyleBackColor = true;
		this.Button3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button3;
		location = new System.Drawing.Point(150, 511);
		button5.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button6 = this.Button3;
		size = new System.Drawing.Size(76, 24);
		button6.Size = size;
		this.Button3.TabIndex = 102;
		this.Button3.Text = "Borrar";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(49, 511);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(76, 24);
		button8.Size = size;
		this.Button2.TabIndex = 101;
		this.Button2.Text = "Respaldar";
		this.Button2.UseVisualStyleBackColor = true;
		this._BIncorporar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bIncorporar = this._BIncorporar;
		location = new System.Drawing.Point(799, 511);
		bIncorporar.Location = location;
		this._BIncorporar.Name = "BIncorporar";
		System.Windows.Forms.Button bIncorporar2 = this._BIncorporar;
		size = new System.Drawing.Size(76, 24);
		bIncorporar2.Size = size;
		this._BIncorporar.TabIndex = 100;
		this._BIncorporar.Text = "ReEnviar";
		this._BIncorporar.UseVisualStyleBackColor = true;
		this._DGVHistorial.AllowUserToAddRows = false;
		this._DGVHistorial.AllowUserToDeleteRows = false;
		this._DGVHistorial.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVHistorial = this._DGVHistorial;
		location = new System.Drawing.Point(18, 22);
		dGVHistorial.Location = location;
		this._DGVHistorial.Name = "DGVHistorial";
		this._DGVHistorial.RowHeadersWidth = 24;
		this._DGVHistorial.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVHistorial2 = this._DGVHistorial;
		size = new System.Drawing.Size(915, 485);
		dGVHistorial2.Size = size;
		this._DGVHistorial.TabIndex = 0;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.TBSigla);
		this.Panel1.Controls.Add(this.TBIns);
		this.Panel1.Controls.Add(this.TBMax);
		this.Panel1.Controls.Add(this.Label2);
		this.Panel1.Controls.Add(this.TBDig);
		this.Panel1.Controls.Add(this.Label25);
		this.Panel1.Controls.Add(this.DTPFecha);
		this.Panel1.Controls.Add(this.CBInstancia);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this._BBuscar);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(12, 41);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(423, 75);
		panel4.Size = size;
		this.Panel1.TabIndex = 115;
		System.Windows.Forms.TextBox tBSigla = this.TBSigla;
		location = new System.Drawing.Point(28, 50);
		tBSigla.Location = location;
		this.TBSigla.MaxLength = 0;
		this.TBSigla.Name = "TBSigla";
		System.Windows.Forms.TextBox tBSigla2 = this.TBSigla;
		size = new System.Drawing.Size(36, 21);
		tBSigla2.Size = size;
		this.TBSigla.TabIndex = 71;
		this.TBSigla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBSigla.Visible = false;
		System.Windows.Forms.TextBox tBIns = this.TBIns;
		location = new System.Drawing.Point(28, 28);
		tBIns.Location = location;
		this.TBIns.MaxLength = 0;
		this.TBIns.Name = "TBIns";
		System.Windows.Forms.TextBox tBIns2 = this.TBIns;
		size = new System.Drawing.Size(36, 21);
		tBIns2.Size = size;
		this.TBIns.TabIndex = 70;
		this.TBIns.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBIns.Visible = false;
		System.Windows.Forms.TextBox tBMax = this.TBMax;
		location = new System.Drawing.Point(372, 17);
		tBMax.Location = location;
		this.TBMax.MaxLength = 3;
		this.TBMax.Name = "TBMax";
		System.Windows.Forms.TextBox tBMax2 = this.TBMax;
		size = new System.Drawing.Size(36, 21);
		tBMax2.Size = size;
		this.TBMax.TabIndex = 69;
		this.TBMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(339, 21);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(32, 13);
		label4.Size = size;
		this.Label2.TabIndex = 68;
		this.Label2.Text = "max";
		System.Windows.Forms.TextBox tBDig = this.TBDig;
		location = new System.Drawing.Point(-1, 39);
		tBDig.Location = location;
		this.TBDig.MaxLength = 10;
		this.TBDig.Name = "TBDig";
		System.Windows.Forms.TextBox tBDig2 = this.TBDig;
		size = new System.Drawing.Size(41, 21);
		tBDig2.Size = size;
		this.TBDig.TabIndex = 71;
		this.TBDig.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBDig.Visible = false;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label25;
		location = new System.Drawing.Point(81, 47);
		label5.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label6 = this.Label25;
		size = new System.Drawing.Size(130, 13);
		label6.Size = size;
		this.Label25.TabIndex = 67;
		this.Label25.Text = "Fecha de Transmisión";
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(215, 43);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(105, 21);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 66;
		this.CBInstancia.BackColor = System.Drawing.SystemColors.Window;
		this.CBInstancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBInstancia.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBInstancia.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBInstancia = this.CBInstancia;
		location = new System.Drawing.Point(84, 11);
		cBInstancia.Location = location;
		this.CBInstancia.Name = "CBInstancia";
		System.Windows.Forms.ComboBox cBInstancia2 = this.CBInstancia;
		size = new System.Drawing.Size(236, 24);
		cBInstancia2.Size = size;
		this.CBInstancia.TabIndex = 21;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(15, 14);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label8.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Instancia";
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(340, 41);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(69, 24);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 63;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = true;
		this.STSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.STSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.STSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.TSSLEstacionL, this.TSSLEstacion, this.TSSLServidor, this.TSSLUsuarioL, this.TSSLUsuario, this.TSSLFechaL, this.TSSLFecha, this.TSSLHoraL, this.TSSLHora, this.TSSLEstadoL,
			this.TSSLEstado, this.TSPB
		});
		System.Windows.Forms.StatusStrip sTSPrincipal = this.STSPrincipal;
		location = new System.Drawing.Point(0, 677);
		sTSPrincipal.Location = location;
		this.STSPrincipal.Name = "STSPrincipal";
		this.STSPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
		System.Windows.Forms.StatusStrip sTSPrincipal2 = this.STSPrincipal;
		size = new System.Drawing.Size(1008, 25);
		sTSPrincipal2.Size = size;
		this.STSPrincipal.Stretch = false;
		this.STSPrincipal.TabIndex = 183;
		this.STSPrincipal.Text = "StatusStrip1";
		this.TSSLEstacionL.AutoSize = false;
		this.TSSLEstacionL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacionL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacionL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacionL.Name = "TSSLEstacionL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacionL = this.TSSLEstacionL;
		size = new System.Drawing.Size(65, 20);
		tSSLEstacionL.Size = size;
		this.TSSLEstacionL.Text = "Estación:";
		this.TSSLEstacionL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstacion.AutoSize = false;
		this.TSSLEstacion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacion.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacion.Name = "TSSLEstacion";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacion = this.TSSLEstacion;
		size = new System.Drawing.Size(30, 20);
		tSSLEstacion.Size = size;
		this.TSSLEstacion.Text = "nn";
		this.TSSLEstacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLServidor.AutoSize = false;
		this.TSSLServidor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLServidor.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLServidor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLServidor.Name = "TSSLServidor";
		System.Windows.Forms.ToolStripStatusLabel tSSLServidor = this.TSSLServidor;
		size = new System.Drawing.Size(35, 20);
		tSSLServidor.Size = size;
		this.TSSLServidor.Text = "?";
		this.TSSLServidor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuarioL.AutoSize = false;
		this.TSSLUsuarioL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuarioL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuarioL.Name = "TSSLUsuarioL";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuarioL = this.TSSLUsuarioL;
		size = new System.Drawing.Size(60, 20);
		tSSLUsuarioL.Size = size;
		this.TSSLUsuarioL.Text = "Usuario:";
		this.TSSLUsuarioL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuario.AutoSize = false;
		this.TSSLUsuario.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuario.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLUsuario.Name = "TSSLUsuario";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuario = this.TSSLUsuario;
		size = new System.Drawing.Size(140, 20);
		tSSLUsuario.Size = size;
		this.TSSLUsuario.Text = "???";
		this.TSSLUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFechaL.AutoSize = false;
		this.TSSLFechaL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFechaL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFechaL.Name = "TSSLFechaL";
		System.Windows.Forms.ToolStripStatusLabel tSSLFechaL = this.TSSLFechaL;
		size = new System.Drawing.Size(50, 20);
		tSSLFechaL.Size = size;
		this.TSSLFechaL.Text = "Fecha:";
		this.TSSLFechaL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFecha.AutoSize = false;
		this.TSSLFecha.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFecha.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLFecha.Name = "TSSLFecha";
		System.Windows.Forms.ToolStripStatusLabel tSSLFecha = this.TSSLFecha;
		size = new System.Drawing.Size(80, 20);
		tSSLFecha.Size = size;
		this.TSSLFecha.Text = "10/10/2012";
		this.TSSLFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHoraL.AutoSize = false;
		this.TSSLHoraL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHoraL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHoraL.Name = "TSSLHoraL";
		System.Windows.Forms.ToolStripStatusLabel tSSLHoraL = this.TSSLHoraL;
		size = new System.Drawing.Size(60, 20);
		tSSLHoraL.Size = size;
		this.TSSLHoraL.Text = "Sesión:";
		this.TSSLHoraL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHora.AutoSize = false;
		this.TSSLHora.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHora.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLHora.Name = "TSSLHora";
		System.Windows.Forms.ToolStripStatusLabel tSSLHora = this.TSSLHora;
		size = new System.Drawing.Size(60, 20);
		tSSLHora.Size = size;
		this.TSSLHora.Text = "0:00:00";
		this.TSSLHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstadoL.AutoSize = false;
		this.TSSLEstadoL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstadoL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstadoL.Name = "TSSLEstadoL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstadoL = this.TSSLEstadoL;
		size = new System.Drawing.Size(60, 20);
		tSSLEstadoL.Size = size;
		this.TSSLEstadoL.Text = "Estado:";
		this.TSSLEstadoL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstado.AutoSize = false;
		this.TSSLEstado.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstado.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstado.Name = "TSSLEstado";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstado = this.TSSLEstado;
		size = new System.Drawing.Size(150, 20);
		tSSLEstado.Size = size;
		this.TSSLEstado.Text = "?";
		this.TSSLEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSPB.AutoSize = false;
		this.TSPB.MarqueeAnimationSpeed = 1;
		this.TSPB.Name = "TSPB";
		System.Windows.Forms.ToolStripProgressBar tSPB = this.TSPB;
		size = new System.Drawing.Size(200, 19);
		tSPB.Size = size;
		this._BMenuP.BackColor = System.Drawing.Color.Beige;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 220;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.TBCtl3);
		this.Panel2.Controls.Add(this.Label5);
		this.Panel2.Controls.Add(this.TBCtl2);
		this.Panel2.Controls.Add(this.Label4);
		this.Panel2.Controls.Add(this.TBCtl1);
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel5 = this.Panel2;
		location = new System.Drawing.Point(777, 41);
		panel5.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel6 = this.Panel2;
		size = new System.Drawing.Size(183, 75);
		panel6.Size = size;
		this.Panel2.TabIndex = 221;
		System.Windows.Forms.TextBox tBCtl = this.TBCtl3;
		location = new System.Drawing.Point(68, 49);
		tBCtl.Location = location;
		this.TBCtl3.MaxLength = 10;
		this.TBCtl3.Name = "TBCtl3";
		System.Windows.Forms.TextBox tBCtl2 = this.TBCtl3;
		size = new System.Drawing.Size(102, 21);
		tBCtl2.Size = size;
		this.TBCtl3.TabIndex = 75;
		this.TBCtl3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(9, 53);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(57, 13);
		label10.Size = size;
		this.Label5.TabIndex = 74;
		this.Label5.Text = "control 3";
		System.Windows.Forms.TextBox tBCtl3 = this.TBCtl2;
		location = new System.Drawing.Point(68, 26);
		tBCtl3.Location = location;
		this.TBCtl2.MaxLength = 10;
		this.TBCtl2.Name = "TBCtl2";
		System.Windows.Forms.TextBox tBCtl4 = this.TBCtl2;
		size = new System.Drawing.Size(102, 21);
		tBCtl4.Size = size;
		this.TBCtl2.TabIndex = 73;
		this.TBCtl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(9, 30);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(57, 13);
		label12.Size = size;
		this.Label4.TabIndex = 72;
		this.Label4.Text = "control 2";
		System.Windows.Forms.TextBox tBCtl5 = this.TBCtl1;
		location = new System.Drawing.Point(68, 3);
		tBCtl5.Location = location;
		this.TBCtl1.MaxLength = 10;
		this.TBCtl1.Name = "TBCtl1";
		System.Windows.Forms.TextBox tBCtl6 = this.TBCtl1;
		size = new System.Drawing.Size(102, 21);
		tBCtl6.Size = size;
		this.TBCtl1.TabIndex = 71;
		this.TBCtl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(9, 7);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(57, 13);
		label14.Size = size;
		this.Label3.TabIndex = 70;
		this.Label3.Text = "control 1";
		this.Panel5.BackColor = System.Drawing.Color.Transparent;
		this.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel5.Controls.Add(this.CHF);
		this.Panel5.Controls.Add(this.DTPFechaA);
		this.Panel5.Controls.Add(this.Label11);
		System.Windows.Forms.Panel panel7 = this.Panel5;
		location = new System.Drawing.Point(636, 41);
		panel7.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel8 = this.Panel5;
		size = new System.Drawing.Size(131, 75);
		panel8.Size = size;
		this.Panel5.TabIndex = 223;
		this.DTPFechaA.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaA = this.DTPFechaA;
		location = new System.Drawing.Point(12, 20);
		dTPFechaA.Location = location;
		this.DTPFechaA.Name = "DTPFechaA";
		System.Windows.Forms.DateTimePicker dTPFechaA2 = this.DTPFechaA;
		size = new System.Drawing.Size(105, 21);
		dTPFechaA2.Size = size;
		this.DTPFechaA.TabIndex = 71;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(9, 3);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(111, 13);
		label16.Size = size;
		this.Label11.TabIndex = 70;
		this.Label11.Text = "Fecha de Atención";
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this._BBuscarT);
		this.Panel3.Controls.Add(this.TBTxt);
		this.Panel3.Controls.Add(this.Label6);
		System.Windows.Forms.Panel panel9 = this.Panel3;
		location = new System.Drawing.Point(445, 41);
		panel9.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel10 = this.Panel3;
		size = new System.Drawing.Size(181, 75);
		panel10.Size = size;
		this.Panel3.TabIndex = 224;
		System.Windows.Forms.Button bBuscarT = this._BBuscarT;
		location = new System.Drawing.Point(99, 41);
		bBuscarT.Location = location;
		this._BBuscarT.Name = "BBuscarT";
		System.Windows.Forms.Button bBuscarT2 = this._BBuscarT;
		size = new System.Drawing.Size(69, 24);
		bBuscarT2.Size = size;
		this._BBuscarT.TabIndex = 77;
		this._BBuscarT.Text = "Buscar";
		this._BBuscarT.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBTxt = this.TBTxt;
		location = new System.Drawing.Point(10, 17);
		tBTxt.Location = location;
		this.TBTxt.MaxLength = 0;
		this.TBTxt.Name = "TBTxt";
		System.Windows.Forms.TextBox tBTxt2 = this.TBTxt;
		size = new System.Drawing.Size(158, 21);
		tBTxt2.Size = size;
		this.TBTxt.TabIndex = 76;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(7, 2);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(38, 13);
		label18.Size = size;
		this.Label6.TabIndex = 70;
		this.Label6.Text = "Texto";
		this.CHF.AutoSize = true;
		System.Windows.Forms.CheckBox cHF = this.CHF;
		location = new System.Drawing.Point(13, 47);
		cHF.Location = location;
		this.CHF.Name = "CHF";
		System.Windows.Forms.CheckBox cHF2 = this.CHF;
		size = new System.Drawing.Size(118, 17);
		cHF2.Size = size;
		this.CHF.TabIndex = 72;
		this.CHF.Text = "Fecha compacta";
		this.CHF.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.MSPrincipal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu82_ComunicacionEquipos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Registro de Comunicación de Equipos AutoAnalizadores]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVHistorial).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Comunicacion_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Registro de Comunicación de AutoAnalizadores]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Registro de Comunicación de AutoAnalizadores]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		LeerParametrizacion();
		LeerInstancias();
		FijarColumnas();
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
	}

	private void Me_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			ProjectData.EndApp();
		}
		e.Cancel = true;
	}

	private void Conexion_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		LeerAtributos(perfil);
	}

	public void Refrescar()
	{
	}

	public void LeerAtributos(string atributo)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 1, 4), "0000", TextCompare: false) == 0)
		{
			TSMIPre.Enabled = false;
		}
		else
		{
			TSMIPre.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
			{
				TSMICitaciones.Enabled = false;
			}
			else
			{
				TSMICitaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
			{
				TSMICotizaciones.Enabled = false;
			}
			else
			{
				TSMICotizaciones.Enabled = true;
			}
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0))
		{
			TSMIRutina.Enabled = false;
		}
		else
		{
			TSMIRutina.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIToma.Enabled = false;
			}
			else
			{
				TSMIToma.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIRecepcion.Enabled = false;
			}
			else
			{
				TSMIRecepcion.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0)
			{
				TSMIAtencion.Enabled = false;
			}
			else
			{
				TSMIAtencion.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 28, 3), "000", TextCompare: false) == 0)
		{
			TSMIFlujo.Enabled = false;
		}
		else
		{
			TSMIFlujo.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 28, 1), "1", TextCompare: false) == 0)
			{
				TSMITransferencias.Enabled = true;
			}
			else
			{
				TSMITransferencias.Enabled = false;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 29, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(atributo, 68, 1), "1", TextCompare: false) == 0))
			{
				TSMIRespaldos.Enabled = true;
			}
			else
			{
				TSMIRespaldos.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 30, 1), "1", TextCompare: false) == 0)
			{
				TSMIIntercambios.Enabled = true;
			}
			else
			{
				TSMIIntercambios.Enabled = false;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 59, 4), "0000", TextCompare: false) == 0)
		{
			TSMIEstadistica.Enabled = false;
		}
		else
		{
			TSMIEstadistica.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 59, 1), "1", TextCompare: false) == 0)
			{
				TSMIGeneral.Enabled = true;
			}
			else
			{
				TSMIGeneral.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 60, 1), "1", TextCompare: false) == 0)
			{
				TSMIEspecifica.Enabled = true;
			}
			else
			{
				TSMIEspecifica.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 61, 1), "1", TextCompare: false) == 0)
			{
				TSMIValorizada.Enabled = true;
			}
			else
			{
				TSMIValorizada.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 62, 1), "1", TextCompare: false) == 0)
			{
				TSMICalidad.Enabled = true;
			}
			else
			{
				TSMICalidad.Enabled = false;
			}
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIParametrizacion.Enabled = true;
			TSMISistema.Enabled = true;
			TSMIGlobal.Enabled = true;
			TSMILocal.Enabled = true;
		}
		else
		{
			TSMISistema.Enabled = false;
			if ((Operators.CompareString(Strings.Mid(atributo, 32, 4), "0000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 48, 1), "0", TextCompare: false) == 0))
			{
				TSMIParametrizacion.Enabled = false;
				TSMIFormatos.Enabled = false;
			}
			else
			{
				if (Operators.CompareString(Strings.Mid(atributo, 32, 1), "1", TextCompare: false) == 0)
				{
					TSMIFormatosInf.Enabled = true;
				}
				else
				{
					TSMIFormatosInf.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 33, 1), "1", TextCompare: false) == 0)
				{
					TSMIPlanillas.Enabled = true;
				}
				else
				{
					TSMIPlanillas.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
				{
					TSMIListados.Enabled = true;
				}
				else
				{
					TSMIListados.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 48, 1), "1", TextCompare: false) == 0)
				{
					TSMIRecibos.Enabled = true;
				}
				else
				{
					TSMIRecibos.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 35, 1), "1", TextCompare: false) == 0)
				{
					TSMIEtiquetas.Enabled = true;
				}
				else
				{
					TSMIEtiquetas.Enabled = false;
				}
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 36, 18), "000000000000000000", TextCompare: false) == 0)
		{
			TSMIDefiniciones.Enabled = false;
		}
		else
		{
			TSMIDefiniciones.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 36, 1), "0", TextCompare: false) == 0)
			{
				TSMIBasicos.Enabled = false;
			}
			else
			{
				TSMIBasicos.Enabled = true;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 37, 3), "000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 47, 1), "0", TextCompare: false) == 0))
			{
				TSMIConstituyentes.Enabled = false;
			}
			else
			{
				TSMIConstituyentes.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 40, 3), "000", TextCompare: false) == 0)
			{
				TSMIAdicionales.Enabled = false;
			}
			else
			{
				TSMIAdicionales.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 43, 4), "0000", TextCompare: false) == 0)
			{
				TSMIComplementarios.Enabled = false;
			}
			else
			{
				TSMIComplementarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 51, 1), "0", TextCompare: false) == 0)
			{
				TSMICostos.Enabled = false;
			}
			else
			{
				TSMICostos.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 52, 1), "0", TextCompare: false) == 0)
			{
				TSMIUsuarios.Enabled = false;
			}
			else
			{
				TSMIUsuarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 53, 1), "0", TextCompare: false) == 0)
			{
				TSMIPacientes.Enabled = false;
			}
			else
			{
				TSMIPacientes.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 54, 5), "00000", TextCompare: false) == 0)
		{
			TSMIPrestaciones.Enabled = false;
		}
		else
		{
			TSMIPrestaciones.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 54, 4), "0000", TextCompare: false) == 0)
			{
				TSMIPrestacionesDef.Enabled = false;
			}
			else
			{
				TSMIPrestacionesDef.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 58, 1), "0", TextCompare: false) == 0)
			{
				TSMIPrestacionesVal.Enabled = false;
			}
			else
			{
				TSMIPrestacionesVal.Enabled = true;
			}
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIConexion.Enabled = true;
			TSMIConfiguracion.Enabled = true;
			TSMIRegistro.Enabled = false;
		}
		else
		{
			TSMIConexion.Enabled = false;
			TSMIConfiguracion.Enabled = false;
			TSMIRegistro.Enabled = false;
		}
		TSMIAyuda.Enabled = true;
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				ncorrel = oleDbDataReader["orden"].ToString();
			}
		}
	}

	public void LeerInstancias()
	{
		CBInstancia.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdefL ORDER BY instancia", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			while (oleDbDataReader.Read())
			{
				string text = "";
				if (Conversions.ToInteger(oleDbDataReader["numero"]) != 1)
				{
					text = " [" + oleDbDataReader["num"].ToString() + "]";
				}
				CBInstancia.Items.Add(ordinal[Conversions.ToInteger(oleDbDataReader["instancia"])] + ": " + oleDbDataReader["analizador"].ToString() + text);
			}
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVHistorial = DGVHistorial;
		dGVHistorial.Columns.Clear();
		dGVHistorial.Columns.Add("Fecha", "Fecha");
		dGVHistorial.Columns[0].Width = 78;
		dGVHistorial.Columns.Add("Hora", "Hora");
		dGVHistorial.Columns[1].Width = 65;
		dGVHistorial.Columns.Add("Registro", "Registro");
		dGVHistorial.Columns[2].Width = 670;
		dGVHistorial.Columns.Add("Sec.", "Sec.");
		dGVHistorial.Columns[3].Width = 33;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = " ";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVHistorial.Columns.Add(dataGridViewCheckBoxColumn);
		dGVHistorial.Columns[4].Width = 25;
		dGVHistorial.Columns.Add("", "");
		dGVHistorial.Columns[5].Width = 20;
		dGVHistorial.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVHistorial = null;
	}

	private void DGVHistorial_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex != 2) & (e.ColumnIndex != 4))
		{
			e.Cancel = true;
		}
	}

	private void CHT_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (CHT.Checked)
					{
						DGVHistorial.Rows[num2].Cells[4].Value = true;
					}
					else
					{
						DGVHistorial.Rows[num2].Cells[4].Value = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		string text = DTPFecha.Value.Year + DTPFecha.Value.Month.ToString("00") + DTPFecha.Value.Day.ToString("00") + "000000";
		string text2 = DTPFecha.Value.Year + DTPFecha.Value.Month.ToString("00") + DTPFecha.Value.Day.ToString("00") + "235959";
		string text3 = DTPFecha.Value.Year + DTPFecha.Value.Month.ToString("00");
		string[] array = CBInstancia.Text.Split(':');
		int num = Array.IndexOf(ordinal, array[0]);
		string text4 = array[1].Trim();
		checked
		{
			if (Operators.CompareString(Strings.Right(text4, 1), "]", TextCompare: false) == 0)
			{
				text4 = Strings.Left(text4, text4.Length - 4);
			}
			TBIns.Text = num.ToString();
			TBSigla.Text = SiglaDe("analizadoresL", text4);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdefL WHERE instancia= " + Conversions.ToString(num), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					TBDig.Text = oleDbDataReader["digitos"].ToString();
					TBCtl1.Text = oleDbDataReader["control1"].ToString();
					TBCtl2.Text = oleDbDataReader["control2"].ToString();
					TBCtl3.Text = oleDbDataReader["control3"].ToString();
				}
			}
			if (!Versioned.IsNumeric(TBDig.Text))
			{
				TBDig.Text = "6";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciaslogL" + text3 + " WHERE instancia= " + Conversions.ToString(num) + " AND fecha>= '" + text + "' AND fecha<= '" + text2 + "' ORDER BY fecha, secuencia", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				DGVHistorial.Rows.Clear();
				while (oleDbDataReader2.Read())
				{
					string str = oleDbDataReader2["fecha"].ToString();
					string text5 = Strings.Mid(str, 9, 2) + ":" + Strings.Mid(str, 11, 2) + ":" + Strings.Mid(str, 13, 2);
					str = Strings.Mid(str, 7, 2) + "." + Strings.Mid(str, 5, 2) + "." + Strings.Mid(str, 1, 4);
					string text6 = oleDbDataReader2["registro"].ToString();
					string text7 = oleDbDataReader2["secuencia"].ToString();
					if (!Versioned.IsNumeric(TBMax.Text))
					{
						DGVHistorial.Rows.Add(str, text5, text6, text7, false);
						continue;
					}
					int length = text6.Length;
					int num2 = Conversions.ToInteger(TBMax.Text);
					int num3 = length;
					int num4 = 1;
					while (true)
					{
						int num5 = (num2 >> 31) ^ num4;
						int num6 = (num2 >> 31) ^ num3;
						if (num5 > num6)
						{
							break;
						}
						DGVHistorial.Rows.Add(str, text5, Strings.Mid(text6, num4, Conversions.ToInteger(TBMax.Text)), text7, false);
						num4 += num2;
					}
				}
			}
		}
	}

	private void BBuscarT_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBTxt.Text, "", TextCompare: false) == 0)
		{
			return;
		}
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					string text = Conversions.ToString(DGVHistorial.Rows[num2].Cells[2].Value);
					if (text.Contains(TBTxt.Text))
					{
						DGVHistorial.Rows[num2].Cells[2].Style.BackColor = Color.LightBlue;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void BIncorporar_Click(object sender, EventArgs e)
	{
		switch (TBSigla.Text)
		{
		case "Ad560":
			IncorporarAdvia560();
			break;
		case "H9":
			IncorporarH9();
			break;
		case "BF-68":
			IncorporarBF6800();
			break;
		case "Vs250":
			IncorporarVitros250();
			break;
		}
	}

	public void IncorporarBF6800()
	{
		string text = "";
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVHistorial.Rows[num2].Cells[4].Value, true, TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, DGVHistorial.Rows[num2].Cells[2].Value));
				}
				num2++;
			}
			string[] array = text.Split('\u0004');
			int num5 = Information.UBound(array);
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 <= num4)
				{
					text = array[num6];
					CapturarBF6800(text);
					num6++;
					continue;
				}
				break;
			}
		}
	}

	public void CapturarBF6800(string lectura)
	{
		checked
		{
			int i;
			for (i = 1; (Operators.CompareString(Strings.Mid(lectura, i, 3), "MSH", TextCompare: false) != 0) & (i < lectura.Length); i++)
			{
			}
			string text7 = default;
			if (i < lectura.Length)
			{
				for (; (Operators.CompareString(Strings.Mid(lectura, i, 7), "ORU^R01", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(lectura, i, 7), "OUL^R21", TextCompare: false) != 0) & (i < lectura.Length); i++)
				{
				}
				if (Operators.CompareString(Strings.Mid(lectura, i, 7), "ORU^R01", TextCompare: false) == 0)
				{
					for (; (Operators.CompareString(Strings.Mid(lectura, i, 3), "OBR", TextCompare: false) != 0) & (i < lectura.Length); i++)
					{
					}
					for (i += 5; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
					{
					}
					i++;
					string text = "";
					for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
					{
						text += Strings.Mid(lectura, i, 1);
					}
					string text2 = text;
					if (((Operators.CompareString(text2, TBCtl1.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl1.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(text2, TBCtl2.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl2.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(text2, TBCtl3.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl3.Text, "", TextCompare: false) != 0)) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "01", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "02", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "03", TextCompare: false) == 0))
					{
						string text3 = "";
						string text4 = "";
						if (Operators.CompareString(Strings.Mid(text2, 1, 2), "01", TextCompare: false) == 0)
						{
							text4 = "Patológico Bajo";
							text3 = Strings.Mid(text2, 3);
						}
						if (Operators.CompareString(Strings.Mid(text2, 1, 2), "02", TextCompare: false) == 0)
						{
							text4 = "Normal";
							text3 = Strings.Mid(text2, 3);
						}
						if (Operators.CompareString(Strings.Mid(text2, 1, 2), "03", TextCompare: false) == 0)
						{
							text4 = "Patológico Alto";
							text3 = Strings.Mid(text2, 3);
						}
						if (Versioned.IsNumeric(text3))
						{
							text3 = Conversions.ToInteger(text3).ToString();
						}
						if (Operators.CompareString(text2, TBCtl1.Text, TextCompare: false) == 0)
						{
							text4 = "Patológico Bajo";
							text3 = text2;
						}
						if (Operators.CompareString(text2, TBCtl2.Text, TextCompare: false) == 0)
						{
							text4 = "Normal";
							text3 = text2;
						}
						if (Operators.CompareString(text2, TBCtl3.Text, TextCompare: false) == 0)
						{
							text4 = "Patológico Alto";
							text3 = text2;
						}
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 13), "Count Results", TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
						}
						i += 10;
						int num = 1;
						while (true)
						{
							if ((Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length))
							{
								i++;
								continue;
							}
							i++;
							num++;
							int num2 = num;
							int num3 = 3;
							if (num2 > num3)
							{
								break;
							}
						}
						string text5 = ((!CHF.Checked) ? Strings.Mid(lectura, i, 8) : (Strings.Mid(lectura, i, 4) + Strings.Mid(lectura, i + 5, 2) + Strings.Mid(lectura, i + 8, 2)));
						string text6 = ((!CHF.Checked) ? Strings.Mid(lectura, i + 8, 4) : Strings.Mid(lectura, i + 10, 4));
						text7 = "Fecha= " + text5 + "  " + text6 + "\r\n";
						text7 = text7 + "Lote= " + text3 + "\r\n";
						text7 = text7 + "Nivel= " + text4 + "\r\n";
						while (i < lectura.Length)
						{
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 3), "^V_", TextCompare: false) != 0) & (i < lectura.Length); i++)
							{
							}
							i += 3;
							text = "";
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
							{
								text += Strings.Mid(lectura, i, 1);
							}
							string text8 = text;
							i += 2;
							text = "";
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
							{
								text += Strings.Mid(lectura, i, 1);
							}
							text7 = text7 + text8 + "= " + text + "\r\n";
							OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text8 + "' AND habilitado= 1", oleDbConnection);
							using (oleDbConnection)
							{
								oleDbConnection.Open();
								OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
								if (oleDbDataReader.HasRows)
								{
									while (oleDbDataReader.Read())
									{
										if (!(!Information.IsDBNull(text3) & !Information.IsDBNull(text4)) || !((Operators.CompareString(text3, "", TextCompare: false) != 0) & (Operators.CompareString(text4, "", TextCompare: false) != 0)))
										{
											continue;
										}
										string text9 = Strings.Trim(Strings.Mid(oleDbDataReader["codigo"].ToString(), 5, 15));
										OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT controlable FROM examenesdefL WHERE codigo= '" + text9 + "'", oleDbConnection2);
										using (oleDbConnection2)
										{
											oleDbConnection2.Open();
											OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
											if (!oleDbDataReader2.HasRows)
											{
												continue;
											}
											oleDbDataReader2.Read();
											if (Conversions.ToInteger(oleDbDataReader2["controlable"]) != 1)
											{
												continue;
											}
											OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + text9 + "' AND lote= '" + text3 + "' AND nivel= '" + text4 + "'", oleDbConnection3);
											string text11;
											using (oleDbConnection3)
											{
												oleDbConnection3.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
												if (!oleDbDataReader3.HasRows)
												{
													string text10 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00");
													text11 = "INSERT INTO controlesdefL (examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, seccion, tecnica, predeterminado) VALUES('";
													text11 = text11 + text9 + "', '" + text3 + "', '" + text4 + "', " + text10 + ", '', '', '', '', '', 1, '1', '" + Strings.Right(text9, 5) + "', 0)";
													OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
													OleDbCommand oleDbCommand4 = new OleDbCommand(text11, oleDbConnection4);
													oleDbConnection4.Open();
													object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
													oleDbConnection4.Close();
												}
											}
											text11 = "";
											int num4 = 0;
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(Conversions.ToInteger(text5)) + " AND lote= '" + text3 + "' AND examen= '" + text9 + "' AND nivel= '" + text4 + "' ORDER BY linea DESC", oleDbConnection5);
											using (oleDbConnection5)
											{
												oleDbConnection5.Open();
												OleDbDataReader oleDbDataReader4 = oleDbCommand5.ExecuteReader();
												if (oleDbDataReader4.HasRows)
												{
													while (oleDbDataReader4.Read())
													{
														if (Conversions.ToInteger(oleDbDataReader4["linea"]) > num4)
														{
															num4 = Conversions.ToInteger(oleDbDataReader4["linea"]);
														}
														if (Operators.CompareString(oleDbDataReader4["valor"].ToString(), text, TextCompare: false) != 0)
														{
															text11 = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
															text11 = text11 + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text9 + "', '" + text4 + "', " + Conversions.ToString(num4 + 1) + ", '" + text + "', '" + TBSigla.Text + "', 1)";
															break;
														}
													}
												}
												else
												{
													text11 = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
													text11 = text11 + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text9 + "', '" + text4 + "', 1, '" + text + "', '" + TBSigla.Text + "', 1)";
												}
												if (Operators.CompareString(text11, "", TextCompare: false) != 0)
												{
													OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
													OleDbCommand oleDbCommand6 = new OleDbCommand(text11, oleDbConnection6);
													oleDbConnection6.Open();
													object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
													oleDbConnection6.Close();
												}
											}
										}
									}
								}
							}
							i++;
						}
					}
					else
					{
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 13), "Count Results", TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
						}
						i += 16;
						string text5 = ((!CHF.Checked) ? Strings.Mid(lectura, i, 8) : (Strings.Mid(lectura, i, 4) + Strings.Mid(lectura, i + 5, 2) + Strings.Mid(lectura, i + 8, 2)));
						text2 = Strings.Right(text2, Conversions.ToInteger(TBDig.Text));
						string text12 = "";
						int num5 = 0;
						int year = DTPFecha.Value.Year;
						int month = DTPFecha.Value.Month;
						int day = DTPFecha.Value.Day;
						string text11 = default;
						switch (ncorrel)
						{
						case "ganual":
							text11 = "SELECT * FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND aa= " + Conversions.ToString(year);
							break;
						case "gmensual":
							text11 = "SELECT * FROM ordenesL WHERE gmensual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
							break;
						case "gdiario":
							text11 = "SELECT * FROM ordenesL WHERE gdiario= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
							break;
						case "gunico":
							text11 = "SELECT * FROM ordenesL WHERE gunico= " + Conversions.ToString(Conversions.ToInteger(text2));
							break;
						case "anual":
							text11 = "SELECT * FROM ordenesL WHERE anual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND aa= " + Conversions.ToString(year);
							break;
						case "mensual":
							text11 = "SELECT * FROM ordenesL WHERE mensual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
							break;
						case "diario":
							text11 = "SELECT * FROM ordenesL WHERE diario= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
							break;
						case "unico":
							text11 = "SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(text2));
							break;
						}
						OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand7 = new OleDbCommand(text11, oleDbConnection7);
						using (oleDbConnection7)
						{
							oleDbConnection7.Open();
							OleDbDataReader oleDbDataReader5 = oleDbCommand7.ExecuteReader();
							if (oleDbDataReader5.HasRows)
							{
								oleDbDataReader5.Read();
								num5 = Conversions.ToInteger(oleDbDataReader5["unico"]);
								text12 = oleDbDataReader5["tabla"].ToString();
								text5 = oleDbDataReader5["dd"].ToString() + "." + oleDbDataReader5["mm"].ToString() + "." + oleDbDataReader5["aa"].ToString();
							}
						}
						text7 = "Fecha= " + text5 + "\r\n";
						text7 = text7 + "Orden= " + text2 + "\r\n";
						text7 = text7 + "(unico= " + num5 + ")\r\n";
						while (i < lectura.Length)
						{
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 3), "^V_", TextCompare: false) != 0) & (i < lectura.Length); i++)
							{
							}
							i += 3;
							text = "";
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i < lectura.Length); i++)
							{
								text += Strings.Mid(lectura, i, 1);
							}
							string text13 = text;
							i += 2;
							text = "";
							for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
							{
								text += Strings.Mid(lectura, i, 1);
							}
							text7 = text7 + text13 + "= " + text + "\r\n";
							if ((num5 > 0) & Versioned.IsNumeric(text12))
							{
								OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text13 + "' AND habilitado= 1", oleDbConnection8);
								using (oleDbConnection8)
								{
									oleDbConnection8.Open();
									OleDbDataReader oleDbDataReader6 = oleDbCommand8.ExecuteReader();
									if (oleDbDataReader6.HasRows)
									{
										while (oleDbDataReader6.Read())
										{
											string str = oleDbDataReader6["formato"].ToString();
											text = Strings.Trim(text);
											if (Operators.CompareString(Strings.Right(str, 2), "x2", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text) * 100.0);
											}
											if (Operators.CompareString(Strings.Right(str, 2), "x3", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text) * 1000.0);
											}
											if (Operators.CompareString(Strings.Right(str, 2), "x6", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text) * 1000000.0);
											}
											if (Operators.CompareString(Strings.Right(str, 3), "nnd", TextCompare: false) == 0)
											{
												text = ((!(Conversion.Val(text) > 99.0)) ? (Strings.Left(text, 1) + "." + Strings.Right(text, 1)) : (Strings.Left(text, 2) + "." + Strings.Right(text, 1)));
											}
											if (Operators.CompareString(Strings.Left(str, 2), "0d", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text), "#####0");
											}
											if (Operators.CompareString(Strings.Left(str, 2), "1d", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text), "#####0.0");
											}
											if (Operators.CompareString(Strings.Left(str, 2), "2d", TextCompare: false) == 0)
											{
												text = Strings.Format(Conversion.Val(text), "#####0.00");
											}
											if (Operators.CompareString(Strings.Left(str, 2).ToUpper(), "+P", TextCompare: false) == 0)
											{
												text = Puntos(text);
											}
											text = PuntoDe(text);
											string text14 = oleDbDataReader6["codigo"].ToString();
											OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM peticionesL" + text12 + " WHERE unico= " + Conversions.ToString(num5) + " AND estado<> 'Eliminado'", oleDbConnection9);
											using (oleDbConnection9)
											{
												oleDbConnection9.Open();
												OleDbDataReader oleDbDataReader7 = oleDbCommand9.ExecuteReader();
												if (!oleDbDataReader7.HasRows)
												{
													continue;
												}
												while (oleDbDataReader7.Read())
												{
													if (Operators.CompareString(oleDbDataReader7["estado"].ToString(), "Validado", TextCompare: false) == 0)
													{
														continue;
													}
													int num6 = Conversions.ToInteger(oleDbDataReader7["linea"]);
													string text15 = "";
													OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
													OleDbCommand oleDbCommand10 = new OleDbCommand("SELECT comunicable FROM examenesdefL WHERE codigo= '" + oleDbDataReader7["examen"].ToString() + "'", oleDbConnection10);
													using (oleDbConnection10)
													{
														oleDbConnection10.Open();
														OleDbDataReader oleDbDataReader8 = oleDbCommand10.ExecuteReader();
														if (oleDbDataReader8.HasRows)
														{
															oleDbDataReader8.Read();
															if (Operators.CompareString(oleDbDataReader8["comunicable"].ToString(), "1", TextCompare: false) == 0)
															{
																int num7 = Conversions.ToInteger(oleDbDataReader7["lineas"]);
																int num8 = 1;
																while (true)
																{
																	int num9 = num8;
																	int num3 = num7;
																	if (num9 > num3)
																	{
																		break;
																	}
																	string text16 = oleDbDataReader7[16 + num8].ToString();
																	string text17 = Strings.Mid(text16, 1, 20);
																	if (Operators.CompareString(text17, text14, TextCompare: false) == 0)
																	{
																		int j;
																		for (j = 21; (Operators.CompareString(Strings.Mid(text16, j, 1), "|", TextCompare: false) != 0) & (j < text16.Length); j++)
																		{
																		}
																		string text18 = text17 + text + Strings.Mid(text16, j);
																		try
																		{
																			OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
																			OleDbCommand oleDbCommand11 = new OleDbCommand("UPDATE peticionesL" + text12 + " SET resultado" + Strings.Format(num8) + "= '" + text18 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader7["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader7["linea"])), oleDbConnection11);
																			oleDbConnection11.Open();
																			object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
																			oleDbConnection11.Close();
																		}
																		catch (Exception ex)
																		{
																			ProjectData.SetProjectError(ex);
																			Exception ex2 = ex;
																			ProjectData.ClearProjectError();
																			goto IL_186d;
																		}
																		break;
																	}
																	num8++;
																	continue;
																	IL_186d:
																	text15 = text15 + SiglaDe("examenesdefL", Strings.Trim(Strings.Mid(text14, 5, 15))) + "= " + text + "; ";
																	break;
																}
															}
														}
													}
													if (Operators.CompareString(text15, "", TextCompare: false) != 0)
													{
														string text19 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
														OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
														OleDbCommand oleDbCommand12 = new OleDbCommand("SELECT * FROM logsL" + text12 + " WHERE unico= " + Conversions.ToString(num5) + " AND linea= " + Conversions.ToString(num6) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text19 + "'", oleDbConnection12);
														using (oleDbConnection12)
														{
															oleDbConnection12.Open();
															OleDbDataReader oleDbDataReader9 = oleDbCommand12.ExecuteReader();
															text11 = (oleDbDataReader9.HasRows ? ("UPDATE logsL" + text12 + " SET detalle= detalle + '" + text15 + "' WHERE unico= " + Conversions.ToString(num5) + " AND linea= " + Conversions.ToString(num6) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text19 + "'") : ("INSERT INTO logsL" + text12 + " (fecha, accion, detalle, unico, linea, usuario, estacion) VALUES('" + text19 + "', 'Reenvío desde Registro', '" + text15 + "', " + Conversions.ToString(num5) + ", " + Conversions.ToString(num6) + "'" + TBSigla.Text + "', '00')"));
															OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
															OleDbCommand oleDbCommand13 = new OleDbCommand(text11, oleDbConnection13);
															oleDbConnection13.Open();
															object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
															oleDbConnection13.Close();
														}
													}
												}
											}
										}
									}
								}
							}
							i++;
						}
					}
				}
				if (Operators.CompareString(Strings.Mid(lectura, i, 7), "OUL^R21", TextCompare: false) == 0)
				{
					for (; (Operators.CompareString(Strings.Mid(lectura, i, 3), "OBR", TextCompare: false) != 0) & (i < lectura.Length); i++)
					{
					}
					i += 5;
					string text4 = Strings.Mid(lectura, i, 1);
					i += 2;
					string text20 = "";
					for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i < lectura.Length); i++)
					{
						text20 += Strings.Mid(lectura, i, 1);
					}
					string text3 = Strings.Trim(text20);
					i++;
					int num10 = 1;
					while (true)
					{
						if ((Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i < lectura.Length))
						{
							i++;
							continue;
						}
						i++;
						num10++;
						int num11 = num10;
						int num3 = 3;
						if (num11 > num3)
						{
							break;
						}
					}
					string text5 = ((!CHF.Checked) ? Strings.Mid(lectura, i, 8) : (Strings.Mid(lectura, i, 4) + Strings.Mid(lectura, i + 5, 2) + Strings.Mid(lectura, i + 8, 2)));
					string text6 = ((!CHF.Checked) ? Strings.Mid(lectura, i + 8, 4) : Strings.Mid(lectura, i + 10, 4));
					for (; (Operators.CompareString(Strings.Mid(lectura, i, 5), "Level", TextCompare: false) != 0) & (i < lectura.Length); i++)
					{
					}
					i += 7;
					text4 = Strings.Mid(lectura, i, 1);
					switch (text4)
					{
					case "0":
						text4 = "Patológico Bajo";
						break;
					case "1":
						text4 = "Normal";
						break;
					case "2":
						text4 = "Patológico Alto";
						break;
					}
					text7 = "Fecha= " + text5 + "  " + text6 + "\r\n";
					text7 = text7 + "Lote= " + text3 + "\r\n";
					text7 = text7 + "Nivel= " + text4 + "\r\n";
					while (i < lectura.Length)
					{
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 3), "^V_", TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
						}
						i += 3;
						text20 = "";
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
						{
							text20 += Strings.Mid(lectura, i, 1);
						}
						string text21 = text20;
						i += 2;
						text20 = "";
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i <= lectura.Length); i++)
						{
							text20 += Strings.Mid(lectura, i, 1);
						}
						text7 = text7 + text21 + "= " + text20 + "\r\n";
						OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand14 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text21 + "' AND habilitado= 1", oleDbConnection14);
						using (oleDbConnection14)
						{
							oleDbConnection14.Open();
							OleDbDataReader oleDbDataReader10 = oleDbCommand14.ExecuteReader();
							if (oleDbDataReader10.HasRows)
							{
								while (oleDbDataReader10.Read())
								{
									if (!(!Information.IsDBNull(text3) & !Information.IsDBNull(text4)) || !((Operators.CompareString(text3, "", TextCompare: false) != 0) & (Operators.CompareString(text4, "", TextCompare: false) != 0)))
									{
										continue;
									}
									string text22 = Strings.Trim(Strings.Mid(oleDbDataReader10["codigo"].ToString(), 5, 15));
									OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand15 = new OleDbCommand("SELECT controlable FROM examenesdefL WHERE codigo= '" + text22 + "'", oleDbConnection15);
									using (oleDbConnection15)
									{
										oleDbConnection15.Open();
										OleDbDataReader oleDbDataReader11 = oleDbCommand15.ExecuteReader();
										if (!oleDbDataReader11.HasRows)
										{
											continue;
										}
										oleDbDataReader11.Read();
										if (Conversions.ToInteger(oleDbDataReader11["controlable"]) != 1)
										{
											continue;
										}
										OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand16 = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + text22 + "' AND lote= '" + text3 + "' AND nivel= '" + text4 + "'", oleDbConnection16);
										string text11;
										using (oleDbConnection16)
										{
											oleDbConnection16.Open();
											OleDbDataReader oleDbDataReader12 = oleDbCommand16.ExecuteReader();
											if (!oleDbDataReader12.HasRows)
											{
												string text23 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00");
												text11 = "INSERT INTO controlesdefL (examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, seccion, tecnica) VALUES('";
												text11 = text11 + text22 + "', '" + text3 + "', '" + text4 + "', " + text23 + ", '', '', '', '', '', 1, '1', '" + Strings.Right(text22, 5) + "')";
												OleDbConnection oleDbConnection17 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand17 = new OleDbCommand(text11, oleDbConnection17);
												oleDbConnection17.Open();
												object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand17.ExecuteScalar());
												oleDbConnection17.Close();
											}
										}
										text11 = "";
										int num12 = 0;
										OleDbConnection oleDbConnection18 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand18 = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(Conversions.ToInteger(text5)) + " AND lote= '" + text3 + "' AND examen= '" + text22 + "' AND nivel= '" + text4 + "' ORDER BY linea DESC", oleDbConnection18);
										using (oleDbConnection18)
										{
											oleDbConnection18.Open();
											OleDbDataReader oleDbDataReader13 = oleDbCommand18.ExecuteReader();
											if (oleDbDataReader13.HasRows)
											{
												while (oleDbDataReader13.Read())
												{
													if (Conversions.ToInteger(oleDbDataReader13["linea"]) > num12)
													{
														num12 = Conversions.ToInteger(oleDbDataReader13["linea"]);
													}
													if (Operators.CompareString(oleDbDataReader13["valor"].ToString(), text20, TextCompare: false) != 0)
													{
														text11 = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
														text11 = text11 + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text22 + "', '" + text4 + "', " + Conversions.ToString(num12 + 1) + ", '" + text20 + "', '" + TBSigla.Text + "', 1)";
														break;
													}
												}
											}
											else
											{
												text11 = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
												text11 = text11 + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text22 + "', '" + text4 + "', 1, '" + text20 + "', '" + TBSigla.Text + "', 1)";
											}
											if (Operators.CompareString(text11, "", TextCompare: false) != 0)
											{
												OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand19 = new OleDbCommand(text11, oleDbConnection19);
												oleDbConnection19.Open();
												object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand19.ExecuteScalar());
												oleDbConnection19.Close();
											}
										}
									}
								}
							}
						}
						i++;
					}
				}
			}
			if (CHRep.Checked)
			{
				MessageBox.Show(text7, "Contenido", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void IncorporarAdvia560()
	{
		string text = "";
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVHistorial.Rows[num2].Cells[4].Value, true, TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, DGVHistorial.Rows[num2].Cells[2].Value));
				}
				num2++;
			}
			string[] array = text.Split('\u0004');
			int num5 = Information.UBound(array);
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 <= num4)
				{
					text = array[num6];
					CapturarAdvia560(text);
					num6++;
					continue;
				}
				break;
			}
		}
	}

	public void CapturarAdvia560(string lectura)
	{
		checked
		{
			int i;
			for (i = 10; (Operators.CompareString(Strings.Mid(lectura, i, 10), "Sample ID:", TextCompare: false) != 0) & (i < lectura.Length); i++)
			{
			}
			i += 11;
			string text = "";
			for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "~", TextCompare: false) != 0) & (i < lectura.Length); i++)
			{
				text += Strings.Mid(lectura, i, 1);
			}
			string text2 = text;
			bool flag;
			string text3 = default;
			string text4 = default;
			string text5;
			string text6 = default;
			string text8 = default;
			int num = default;
			string text7;
			if (((Operators.CompareString(text2, TBCtl1.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl1.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(text2, TBCtl2.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl2.Text, "", TextCompare: false) != 0)) | ((Operators.CompareString(text2, TBCtl3.Text, TextCompare: false) == 0) & (Operators.CompareString(TBCtl3.Text, "", TextCompare: false) != 0)) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "01", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "02", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 1, 2), "03", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 1, 3), "QC_", TextCompare: false) == 0))
			{
				flag = true;
				text3 = "";
				text4 = "";
				if (Operators.CompareString(Strings.Mid(text2, 1, 2), "01", TextCompare: false) == 0)
				{
					text4 = "Patológico Bajo";
					text3 = Strings.Mid(text2, 3);
				}
				if (Operators.CompareString(Strings.Mid(text2, 1, 2), "02", TextCompare: false) == 0)
				{
					text4 = "Normal";
					text3 = Strings.Mid(text2, 3);
				}
				if (Operators.CompareString(Strings.Mid(text2, 1, 2), "03", TextCompare: false) == 0)
				{
					text4 = "Patológico Alto";
					text3 = Strings.Mid(text2, 3);
				}
				if (Operators.CompareString(text2, TBCtl1.Text, TextCompare: false) == 0)
				{
					text4 = "Patológico Bajo";
					text3 = text2;
				}
				if (Operators.CompareString(text2, TBCtl2.Text, TextCompare: false) == 0)
				{
					text4 = "Normal";
					text3 = text2;
				}
				if (Operators.CompareString(text2, TBCtl3.Text, TextCompare: false) == 0)
				{
					text4 = "Patológico Alto";
					text3 = text2;
				}
				if (Operators.CompareString(Strings.Mid(text2, 1, 3), "QC_", TextCompare: false) == 0)
				{
					int j = 4;
					text = "";
					for (; (Operators.CompareString(Strings.Mid(text2, j, 1), "-", TextCompare: false) != 0) & (j < text2.Length); j++)
					{
						text += Strings.Mid(text2, j, 1);
					}
					text3 = text;
					j++;
					if (Operators.CompareString(Strings.Mid(text2, j, 1), "L", TextCompare: false) == 0)
					{
						text4 = "Patológico Bajo";
					}
					if (Operators.CompareString(Strings.Mid(text2, j, 1), "N", TextCompare: false) == 0)
					{
						text4 = "Normal";
					}
					if (Operators.CompareString(Strings.Mid(text2, j, 1), "H", TextCompare: false) == 0)
					{
						text4 = "Patológico Alto";
					}
				}
				for (; (Operators.CompareString(Strings.Mid(lectura, i, 9), "Test date", TextCompare: false) != 0) & (i < lectura.Length); i++)
				{
				}
				i += 16;
				text5 = Strings.Mid(lectura, i, 8);
				for (; (Operators.CompareString(Strings.Mid(lectura, i, 9), "Test time", TextCompare: false) != 0) & (i < lectura.Length); i++)
				{
				}
				i += 15;
				text6 = Strings.Mid(lectura, i, 4);
				text7 = "Fecha= " + text5 + "  " + text6 + "\r\n";
				text7 = text7 + "Lote= " + text3 + "\r\n";
				text7 = text7 + "Nivel= " + text4 + "\r\n";
			}
			else
			{
				flag = false;
				text2 = Strings.Right(text, Conversions.ToInteger(TBDig.Text));
				text8 = "";
				num = 0;
				text5 = "";
				int year = DTPFecha.Value.Year;
				int month = DTPFecha.Value.Month;
				int day = DTPFecha.Value.Day;
				string cmdText = default;
				switch (ncorrel)
				{
				case "ganual":
					cmdText = "SELECT * FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gmensual":
					cmdText = "SELECT * FROM ordenesL WHERE gmensual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gdiario":
					cmdText = "SELECT * FROM ordenesL WHERE gdiario= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gunico":
					cmdText = "SELECT * FROM ordenesL WHERE gunico= " + Conversions.ToString(Conversions.ToInteger(text2));
					break;
				case "anual":
					cmdText = "SELECT * FROM ordenesL WHERE anual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "mensual":
					cmdText = "SELECT * FROM ordenesL WHERE mensual= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "diario":
					cmdText = "SELECT * FROM ordenesL WHERE diario= " + Conversions.ToString(Conversions.ToInteger(text2)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "unico":
					cmdText = "SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(text2));
					break;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						num = Conversions.ToInteger(oleDbDataReader["unico"]);
						text8 = oleDbDataReader["tabla"].ToString();
						text5 = oleDbDataReader["dd"].ToString() + "." + oleDbDataReader["mm"].ToString() + "." + oleDbDataReader["aa"].ToString();
					}
				}
				text7 = "Fecha= " + text5 + "\r\n";
				text7 = text7 + "Orden= " + text2 + "\r\n";
				text7 = text7 + "(unico= " + num + ")\r\n";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " ORDER BY linea", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						string text9;
						for (text9 = oleDbDataReader2["idtec"].ToString(); (Operators.CompareString(Strings.Mid(lectura, i, text9.Length), text9, TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
						}
						if (Conversions.ToInteger(oleDbDataReader2["habilitado"]) != 1)
						{
							continue;
						}
						for (i += text9.Length + 1; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
						}
						i++;
						text = "";
						for (; (Operators.CompareString(Strings.Mid(lectura, i, 1), "|", TextCompare: false) != 0) & (i < lectura.Length); i++)
						{
							text += Strings.Mid(lectura, i, 1);
						}
						text7 = text7 + text9 + "= " + text + "\r\n";
						if (!flag)
						{
							if (!(Versioned.IsNumeric(text8) & (num > 0)))
							{
								continue;
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "0d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text), "##0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "1d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text), "##0.0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "2d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text), "##0.00");
							}
							if ((Operators.CompareString(oleDbDataReader2["formato"].ToString(), "3x", TextCompare: false) == 0) | (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "x3", TextCompare: false) == 0))
							{
								text = Strings.Format(Conversion.Val(text) * 1000.0);
							}
							if ((Operators.CompareString(oleDbDataReader2["formato"].ToString(), "6x", TextCompare: false) == 0) | (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "x6", TextCompare: false) == 0))
							{
								text = Strings.Format(Conversion.Val(text) * 1000000.0);
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/10;0d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 10.0, "###0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/10;1d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 10.0, "###0.0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/10;2d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 10.0, "###0.00");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/100;0d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 100.0, "###0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/100;1d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 100.0, "###0.0");
							}
							if (Operators.CompareString(oleDbDataReader2["formato"].ToString(), "/100;2d", TextCompare: false) == 0)
							{
								text = Strings.Format(Conversion.Val(text) / 100.0, "###0.00");
							}
							text = PuntoDe(text);
							string text10 = oleDbDataReader2["codigo"].ToString();
							OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text8 + " WHERE unico= " + Conversions.ToString(num) + " AND estado<> 'Eliminado'", oleDbConnection3);
							using (oleDbConnection3)
							{
								oleDbConnection3.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
								if (!oleDbDataReader3.HasRows)
								{
									continue;
								}
								while (oleDbDataReader3.Read())
								{
									if (Operators.CompareString(oleDbDataReader3["estado"].ToString(), "Validado", TextCompare: false) == 0)
									{
										continue;
									}
									int num2 = Conversions.ToInteger(oleDbDataReader3["linea"]);
									string text11 = "";
									OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand4 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT comunicable FROM examenesdefL WHERE codigo= '", oleDbDataReader3["examen"]), "'")), oleDbConnection4);
									using (oleDbConnection4)
									{
										oleDbConnection4.Open();
										OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
										if (oleDbDataReader4.HasRows)
										{
											oleDbDataReader4.Read();
											if (Operators.CompareString(oleDbDataReader4["comunicable"].ToString(), "1", TextCompare: false) == 0)
											{
												int num3 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
												int num4 = 1;
												while (true)
												{
													int num5 = num4;
													int num6 = num3;
													if (num5 > num6)
													{
														break;
													}
													string text12 = oleDbDataReader3[16 + num4].ToString();
													string text13 = Strings.Mid(text12, 1, 20);
													if (Operators.CompareString(text13, text10, TextCompare: false) == 0)
													{
														int k;
														for (k = 21; (Operators.CompareString(Strings.Mid(text12, k, 1), "|", TextCompare: false) != 0) & (k < text12.Length); k++)
														{
														}
														string text14 = text13 + text + Strings.Mid(text12, k);
														try
														{
															OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
															OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE peticionesL" + text8 + " SET resultado" + Strings.Format(num4) + "= '" + text14 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])), oleDbConnection5);
															oleDbConnection5.Open();
															object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
															oleDbConnection5.Close();
														}
														catch (Exception ex)
														{
															ProjectData.SetProjectError(ex);
															Exception ex2 = ex;
															ProjectData.ClearProjectError();
															goto IL_10ae;
														}
														break;
													}
													num4++;
													continue;
													IL_10ae:
													text11 = text11 + SiglaDe("examenesdefL", Strings.Trim(Strings.Mid(text10, 5, 15))) + "= " + text + "; ";
													break;
												}
											}
										}
									}
									if (Operators.CompareString(text11, "", TextCompare: false) != 0)
									{
										string text15 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
										OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM logsL" + text8 + " WHERE unico= " + Conversions.ToString(num) + " AND linea= " + Conversions.ToString(num2) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text15 + "'", oleDbConnection6);
										using (oleDbConnection6)
										{
											oleDbConnection6.Open();
											OleDbDataReader oleDbDataReader5 = oleDbCommand6.ExecuteReader();
											string cmdText = (oleDbDataReader5.HasRows ? ("UPDATE logsL" + text8 + " SET detalle= detalle + '" + text11 + "' WHERE unico= " + Conversions.ToString(num) + " AND linea= " + Conversions.ToString(num2) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text15 + "'") : ("INSERT INTO logsL" + text8 + " (fecha, accion, detalle, unico, linea, usuario, estacion) VALUES('" + text15 + "', 'Reenvío desde Registro', '" + text11 + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + "'" + TBSigla.Text + "', '00')"));
											OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection7);
											oleDbConnection7.Open();
											object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
											oleDbConnection7.Close();
										}
									}
								}
							}
						}
						else
						{
							if (!(!Information.IsDBNull(text3) & !Information.IsDBNull(text4)) || !((Operators.CompareString(text3, "", TextCompare: false) != 0) & (Operators.CompareString(text4, "", TextCompare: false) != 0)))
							{
								continue;
							}
							string text16 = Strings.Trim(Strings.Mid(oleDbDataReader2["codigo"].ToString(), 5, 15));
							OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT controlable FROM examenesdefL WHERE codigo= '" + text16 + "'", oleDbConnection8);
							using (oleDbConnection8)
							{
								oleDbConnection8.Open();
								OleDbDataReader oleDbDataReader6 = oleDbCommand8.ExecuteReader();
								if (!oleDbDataReader6.HasRows)
								{
									continue;
								}
								oleDbDataReader6.Read();
								if (Conversions.ToInteger(oleDbDataReader6["controlable"]) != 1)
								{
									continue;
								}
								OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + text16 + "' AND lote= '" + text3 + "' AND nivel= '" + text4 + "'", oleDbConnection9);
								string cmdText;
								using (oleDbConnection9)
								{
									oleDbConnection9.Open();
									OleDbDataReader oleDbDataReader7 = oleDbCommand9.ExecuteReader();
									if (!oleDbDataReader7.HasRows)
									{
										string text17 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00");
										cmdText = "INSERT INTO controlesdefL (examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, seccion, tecnica) VALUES('";
										cmdText = cmdText + text16 + "', '" + text3 + "', '" + text4 + "', " + text17 + ", '', '', '', '', '', 1, '1', '" + Strings.Right(text16, 5) + "')";
										OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText, oleDbConnection10);
										oleDbConnection10.Open();
										object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
										oleDbConnection10.Close();
									}
								}
								cmdText = "";
								int num7 = 0;
								OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(Conversions.ToInteger(text5)) + " AND lote= '" + text3 + "' AND examen= '" + text16 + "' AND nivel= '" + text4 + "' ORDER BY linea DESC", oleDbConnection11);
								using (oleDbConnection11)
								{
									oleDbConnection11.Open();
									OleDbDataReader oleDbDataReader8 = oleDbCommand11.ExecuteReader();
									if (oleDbDataReader8.HasRows)
									{
										while (oleDbDataReader8.Read())
										{
											if (Conversions.ToInteger(oleDbDataReader8["linea"]) > num7)
											{
												num7 = Conversions.ToInteger(oleDbDataReader8["linea"]);
											}
											if (Operators.CompareString(oleDbDataReader8["valor"].ToString(), text, TextCompare: false) != 0)
											{
												cmdText = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
												cmdText = cmdText + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text16 + "', '" + text4 + "', " + Conversions.ToString(num7 + 1) + ", '" + text + "', '" + TBSigla.Text + "', 1)";
												break;
											}
										}
									}
									else
									{
										cmdText = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
										cmdText = cmdText + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text6)) + ", '" + text3 + "', '" + text16 + "', '" + text4 + "', 1, '" + text + "', '" + TBSigla.Text + "', 1)";
									}
									if (Operators.CompareString(cmdText, "", TextCompare: false) != 0)
									{
										OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText, oleDbConnection12);
										oleDbConnection12.Open();
										object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand12.ExecuteScalar());
										oleDbConnection12.Close();
									}
								}
							}
						}
					}
				}
			}
			if (CHRep.Checked)
			{
				MessageBox.Show(text7, "Contenido", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void IncorporarH9()
	{
		string text = "";
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVHistorial.Rows[num2].Cells[4].Value, true, TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, DGVHistorial.Rows[num2].Cells[2].Value));
				}
				num2++;
			}
			string[] array = text.Split('\u0003');
			int num5 = Information.UBound(array);
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 <= num4)
				{
					text = array[num6];
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						CapturarH9(text);
					}
					num6++;
					continue;
				}
				break;
			}
		}
	}

	public void CapturarH9(string lectura)
	{
		int start = ((!CHF.Checked) ? 142 : 144);
		checked
		{
			string text = default;
			bool flag = default;
			string text2 = default;
			string text3 = default;
			if (Operators.CompareString(Strings.Mid(lectura, 2, 1), "S", TextCompare: false) == 0)
			{
				string str = Strings.Mid(lectura, 11, Conversions.ToInteger(TBDig.Text) + 2);
				text = Strings.Mid(lectura, start, 4);
				if (Operators.CompareString(Strings.Mid(text, 1, 1), "0", TextCompare: false) == 0)
				{
					text = Strings.Right(text, text.Length - 1);
				}
				if ((Operators.CompareString(Strings.Mid(str, 1, 2), "01", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(str, 1, 2), "02", TextCompare: false) == 0))
				{
					flag = true;
					text2 = ((Operators.CompareString(Strings.Mid(str, 1, 2), "01", TextCompare: false) != 0) ? "Patológico" : "Normal");
					text3 = Strings.Mid(str, 4);
				}
				else
				{
					flag = false;
				}
			}
			if (Operators.CompareString(Strings.Mid(lectura, 2, 1), "Q", TextCompare: false) == 0)
			{
				flag = true;
				text2 = ((Operators.CompareString(Strings.Mid(lectura, 6, 1), "1", TextCompare: false) != 0) ? "Patológico" : "Normal");
				text3 = Strings.Mid(lectura, 5, 8);
				text3 = Strings.Right(text3, 5);
				text = Strings.Mid(lectura, 23, 4);
				if (Operators.CompareString(Strings.Mid(text, 1, 1), "0", TextCompare: false) == 0)
				{
					text = Strings.Right(text, text.Length - 1);
				}
			}
			string text6;
			if (!flag)
			{
				string str = Strings.Mid(lectura, 13, Conversions.ToInteger(TBDig.Text));
				string text4 = "";
				int num = 0;
				string text5 = "";
				int year = DTPFecha.Value.Year;
				int month = DTPFecha.Value.Month;
				int day = DTPFecha.Value.Day;
				string cmdText = default;
				switch (ncorrel)
				{
				case "ganual":
					cmdText = "SELECT * FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gmensual":
					cmdText = "SELECT * FROM ordenesL WHERE gmensual= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gdiario":
					cmdText = "SELECT * FROM ordenesL WHERE gdiario= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gunico":
					cmdText = "SELECT * FROM ordenesL WHERE gunico= " + Conversions.ToString(Conversions.ToInteger(str));
					break;
				case "anual":
					cmdText = "SELECT * FROM ordenesL WHERE anual= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "mensual":
					cmdText = "SELECT * FROM ordenesL WHERE mensual= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "diario":
					cmdText = "SELECT * FROM ordenesL WHERE diario= " + Conversions.ToString(Conversions.ToInteger(str)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "unico":
					cmdText = "SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(str));
					break;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						num = Conversions.ToInteger(oleDbDataReader["unico"]);
						text4 = oleDbDataReader["tabla"].ToString();
						text5 = oleDbDataReader["dd"].ToString() + "." + oleDbDataReader["mm"].ToString() + "." + oleDbDataReader["aa"].ToString();
					}
				}
				text6 = "Fecha= " + text5 + "\r\n";
				text6 = text6 + "Orden= " + str + "\r\n";
				text6 = text6 + "(unico= " + num + ")\r\n";
				string text7 = "HBA1C";
				text6 = text6 + text7 + "= " + text + "\r\n";
				if ((num > 0) & Versioned.IsNumeric(text4))
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text7 + "' AND habilitado= 1", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								string str2 = oleDbDataReader2["formato"].ToString();
								if (Operators.CompareString(Strings.Left(str2, 2), "0d", TextCompare: false) == 0)
								{
									text = Strings.Format(Conversion.Val(text), "#####0");
								}
								if (Operators.CompareString(Strings.Left(str2, 2), "1d", TextCompare: false) == 0)
								{
									text = Strings.Format(Conversion.Val(text), "#####0.0");
								}
								if (Operators.CompareString(Strings.Left(str2, 2), "2d", TextCompare: false) == 0)
								{
									text = Strings.Format(Conversion.Val(text), "#####0.00");
								}
								text = PuntoDe(text);
								string text8 = oleDbDataReader2["examen"].ToString();
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text4 + " WHERE unico= " + Conversions.ToString(num) + " AND estado<> 'Eliminado'", oleDbConnection3);
								using (oleDbConnection3)
								{
									oleDbConnection3.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
									if (!oleDbDataReader3.HasRows)
									{
										continue;
									}
									while (oleDbDataReader3.Read())
									{
										if (Operators.CompareString(oleDbDataReader3["estado"].ToString(), "Validado", TextCompare: false) == 0)
										{
											continue;
										}
										int num2 = Conversions.ToInteger(oleDbDataReader3["linea"]);
										string text9 = "";
										OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT comunicable FROM examenesdefL WHERE codigo= '" + oleDbDataReader3["examen"].ToString() + "'", oleDbConnection4);
										using (oleDbConnection4)
										{
											oleDbConnection4.Open();
											OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
											if (oleDbDataReader4.HasRows)
											{
												oleDbDataReader4.Read();
												if (Operators.CompareString(oleDbDataReader4["comunicable"].ToString(), "1", TextCompare: false) == 0)
												{
													int num3 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
													int num4 = 1;
													while (true)
													{
														int num5 = num4;
														int num6 = num3;
														if (num5 > num6)
														{
															break;
														}
														string text10 = oleDbDataReader3[16 + num4].ToString();
														string left = Strings.Mid(text10, 5, 15).Trim();
														if (Operators.CompareString(left, text8, TextCompare: false) == 0)
														{
															int i;
															for (i = 21; (Operators.CompareString(Strings.Mid(text10, i, 1), "|", TextCompare: false) != 0) & (i < text10.Length); i++)
															{
															}
															string text11 = Strings.Mid(text10, 1, 20) + text + Strings.Mid(text10, i);
															try
															{
																OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
																OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE peticionesL" + text4 + " SET resultado" + Strings.Format(num4) + "= '" + text11 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])), oleDbConnection5);
																oleDbConnection5.Open();
																object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
																oleDbConnection5.Close();
															}
															catch (Exception ex)
															{
																ProjectData.SetProjectError(ex);
																Exception ex2 = ex;
																ProjectData.ClearProjectError();
																goto IL_0aab;
															}
															break;
														}
														num4++;
														continue;
														IL_0aab:
														text9 = text9 + SiglaDe("examenesdefL", text8) + "= " + text + "; ";
														break;
													}
												}
											}
										}
										if (Operators.CompareString(text9, "", TextCompare: false) != 0)
										{
											string text12 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
											OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM logsL" + text4 + " WHERE unico= " + Conversions.ToString(num) + " AND linea= " + Conversions.ToString(num2) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text12 + "'", oleDbConnection6);
											using (oleDbConnection6)
											{
												oleDbConnection6.Open();
												OleDbDataReader oleDbDataReader5 = oleDbCommand6.ExecuteReader();
												cmdText = (oleDbDataReader5.HasRows ? ("UPDATE logsL" + text4 + " SET detalle= detalle + '" + text9 + "' WHERE unico= " + Conversions.ToString(num) + " AND linea= " + Conversions.ToString(num2) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text12 + "'") : ("INSERT INTO logsL" + text4 + " (fecha, accion, detalle, unico, linea, usuario, estacion) VALUES('" + text12 + "', 'Reenvío desde Registro', '" + text9 + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + "'" + TBSigla.Text + "', '00')"));
												OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection7);
												oleDbConnection7.Open();
												object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
												oleDbConnection7.Close();
											}
										}
									}
								}
							}
						}
					}
				}
			}
			else
			{
				string text5 = DTPFecha.Value.Year + DTPFechaA.Value.Month.ToString("00") + DTPFechaA.Value.Day.ToString("00");
				string text13 = DTPFecha.Value.Hour.ToString("00") + DTPFecha.Value.Minute.ToString("00");
				string text7 = "HBA1C";
				text6 = "Fecha= " + text5 + "  " + text13 + "\r\n";
				text6 = text6 + "Lote= " + text3 + "\r\n";
				text6 = text6 + "Nivel= " + text2 + "\r\n";
				text6 = text6 + text7 + "= " + text + "\r\n";
				OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text7 + "' AND habilitado= 1", oleDbConnection8);
				using (oleDbConnection8)
				{
					oleDbConnection8.Open();
					OleDbDataReader oleDbDataReader6 = oleDbCommand8.ExecuteReader();
					if (oleDbDataReader6.HasRows)
					{
						while (oleDbDataReader6.Read())
						{
							if (!(!Information.IsDBNull(text3) & !Information.IsDBNull(text2)) || !((Operators.CompareString(text3, "", TextCompare: false) != 0) & (Operators.CompareString(text2, "", TextCompare: false) != 0)))
							{
								continue;
							}
							string text14 = Strings.Trim(Strings.Mid(oleDbDataReader6["codigo"].ToString(), 5, 15));
							OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT controlable FROM examenesdefL WHERE codigo= '" + text14 + "'", oleDbConnection9);
							using (oleDbConnection9)
							{
								oleDbConnection9.Open();
								OleDbDataReader oleDbDataReader7 = oleDbCommand9.ExecuteReader();
								if (!oleDbDataReader7.HasRows)
								{
									continue;
								}
								oleDbDataReader7.Read();
								if (Conversions.ToInteger(oleDbDataReader7["controlable"]) != 1)
								{
									continue;
								}
								OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand10 = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + text14 + "' AND lote= '" + text3 + "' AND nivel= '" + text2 + "'", oleDbConnection10);
								string cmdText;
								using (oleDbConnection10)
								{
									oleDbConnection10.Open();
									OleDbDataReader oleDbDataReader8 = oleDbCommand10.ExecuteReader();
									if (!oleDbDataReader8.HasRows)
									{
										string text15 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00");
										cmdText = "INSERT INTO controlesdefL (examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, seccion, tecnica, predeterminado) VALUES('";
										cmdText = cmdText + text14 + "', '" + text3 + "', '" + text2 + "', " + text15 + ", '', '', '', '', '', 1, '1', '" + Strings.Right(text14, 5) + "', 0)";
										OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText, oleDbConnection11);
										oleDbConnection11.Open();
										object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
										oleDbConnection11.Close();
									}
								}
								cmdText = "";
								int num7 = 0;
								OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand12 = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(Conversions.ToInteger(text5)) + " AND lote= '" + text3 + "' AND examen= '" + text14 + "' AND nivel= '" + text2 + "' ORDER BY linea DESC", oleDbConnection12);
								using (oleDbConnection12)
								{
									oleDbConnection12.Open();
									OleDbDataReader oleDbDataReader9 = oleDbCommand12.ExecuteReader();
									if (oleDbDataReader9.HasRows)
									{
										while (oleDbDataReader9.Read())
										{
											if (Conversions.ToInteger(oleDbDataReader9["linea"]) > num7)
											{
												num7 = Conversions.ToInteger(oleDbDataReader9["linea"]);
											}
											if (Operators.CompareString(oleDbDataReader9["valor"].ToString(), text, TextCompare: false) != 0)
											{
												cmdText = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
												cmdText = cmdText + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text13)) + ", '" + text3 + "', '" + text14 + "', '" + text2 + "', " + Conversions.ToString(num7 + 1) + ", '" + text + "', '" + TBSigla.Text + "', 1)";
												break;
											}
										}
									}
									else
									{
										cmdText = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
										cmdText = cmdText + Conversions.ToString(Conversions.ToInteger(text5)) + ", " + Conversions.ToString(Conversions.ToInteger(text13)) + ", '" + text3 + "', '" + text14 + "', '" + text2 + "', 1, '" + text + "', '" + TBSigla.Text + "', 1)";
									}
									if (Operators.CompareString(cmdText, "", TextCompare: false) != 0)
									{
										OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText, oleDbConnection13);
										oleDbConnection13.Open();
										object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
										oleDbConnection13.Close();
									}
								}
							}
						}
					}
				}
			}
			if (CHRep.Checked)
			{
				MessageBox.Show(text6, "Contenido", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void IncorporarVitros250()
	{
		string text = "";
		string text2 = "";
		checked
		{
			int num = DGVHistorial.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVHistorial.Rows[num2].Cells[4].Value, true, TextCompare: false))
				{
					text2 = Conversions.ToString(DGVHistorial.Rows[num2].Cells[3].Value);
					string text3 = Conversions.ToString(DGVHistorial.Rows[num2].Cells[2].Value);
					if (Operators.CompareString(Strings.Mid(text3, 4, 1), "D", TextCompare: false) == 0)
					{
						text += Strings.Mid(text3, 5, text3.Length - 5);
					}
					if (Operators.CompareString(Strings.Mid(text3, 4, 1), "Z", TextCompare: false) == 0)
					{
						text += "\\";
					}
				}
				num2++;
			}
			string[] array = text.Split('\\');
			int num5 = Information.UBound(array);
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 <= num4)
				{
					text = array[num6];
					CapturarVitros250(text, "In");
					num6++;
					continue;
				}
				break;
			}
		}
	}

	public void CapturarVitros250(string parcial, string modo)
	{
		checked
		{
			if (Operators.CompareString(modo, "In", TextCompare: false) == 0)
			{
				string text = "";
				int length = parcial.Length;
				int num = 1;
				while (true)
				{
					int num2 = num;
					int num3 = length;
					if (num2 > num3)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(parcial, num, 2), "##", TextCompare: false) != 0)
					{
						text += Strings.Mid(parcial, num, 1);
					}
					num++;
				}
				string text2 = "";
				int num4 = 0;
				string text3 = "";
				string text4 = Strings.Trim(Strings.Mid(text, 26, 15));
				if (text4.Length == Conversions.ToInteger(TBDig.Text) + 2)
				{
					text3 = Strings.Mid(text4, 1, 2);
					text4 = Strings.Mid(text4, 3);
				}
				else if (text4.Length < Conversions.ToInteger(TBDig.Text) + 2)
				{
					text3 = "20";
				}
				text4 = Strings.Format(Conversion.Val(text4));
				string text5 = "";
				int year = DTPFecha.Value.Year;
				int month = DTPFecha.Value.Month;
				int day = DTPFecha.Value.Day;
				string cmdText = default;
				switch (ncorrel)
				{
				case "ganual":
					cmdText = "SELECT * FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gmensual":
					cmdText = "SELECT * FROM ordenesL WHERE gmensual= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gdiario":
					cmdText = "SELECT * FROM ordenesL WHERE gdiario= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "gunico":
					cmdText = "SELECT * FROM ordenesL WHERE gunico= " + Conversions.ToString(Conversions.ToInteger(text4));
					break;
				case "anual":
					cmdText = "SELECT * FROM ordenesL WHERE anual= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND aa= " + Conversions.ToString(year);
					break;
				case "mensual":
					cmdText = "SELECT * FROM ordenesL WHERE mensual= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "diario":
					cmdText = "SELECT * FROM ordenesL WHERE diario= " + Conversions.ToString(Conversions.ToInteger(text4)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
					break;
				case "unico":
					cmdText = "SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(text4));
					break;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						num4 = Conversions.ToInteger(oleDbDataReader["unico"]);
						text2 = oleDbDataReader["tabla"].ToString();
						text5 = oleDbDataReader["dd"].ToString() + "." + oleDbDataReader["mm"].ToString() + "." + oleDbDataReader["aa"].ToString();
					}
				}
				string text6 = "Fecha= " + text5 + "\r\n";
				text6 = text6 + "Orden= " + text4 + "\r\n";
				text6 = text6 + "(unico= " + num4 + ")\r\n";
				for (int i = 50; i < text.Length; i++)
				{
					string text7 = Strings.Format(Strings.Asc(Strings.Mid(text, i, 1)));
					string text8 = Strings.Trim(Strings.Mid(text, i + 1, 9));
					if (Operators.CompareString(Strings.Mid(text8, text8.Length, 1), ".", TextCompare: false) == 0)
					{
						text8 = Strings.Mid(text8, 1, text8.Length - 1);
					}
					if (Operators.CompareString(Strings.Mid(text8, 1, 1), ".", TextCompare: false) == 0)
					{
						text8 = "0" + text8;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(TBIns.Text)) + " AND idtec= '" + text7 + "' AND categoria= '" + text3 + "' AND habilitado= 1", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								text6 = text6 + oleDbDataReader2["parametro"].ToString() + "[" + text7 + "] = " + text8 + "\r\n";
								string str = oleDbDataReader2["formato"].ToString();
								if (Operators.CompareString(Strings.Left(str, 2), "0d", TextCompare: false) == 0)
								{
									text8 = Strings.Format(Conversion.Val(text8), "#####0");
								}
								if (Operators.CompareString(Strings.Left(str, 2), "1d", TextCompare: false) == 0)
								{
									text8 = Strings.Format(Conversion.Val(text8), "#####0.0");
								}
								if (Operators.CompareString(Strings.Left(str, 2), "2d", TextCompare: false) == 0)
								{
									text8 = Strings.Format(Conversion.Val(text8), "#####0.00");
								}
								text8 = PuntoDe(text8);
								if (CHRep.Checked || !((num4 > 0) & Versioned.IsNumeric(text2)))
								{
									continue;
								}
								string text9 = oleDbDataReader2["examen"].ToString();
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text2 + " WHERE unico= " + Conversions.ToString(num4) + " AND estado<> 'Eliminado'", oleDbConnection3);
								using (oleDbConnection3)
								{
									oleDbConnection3.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
									if (!oleDbDataReader3.HasRows)
									{
										continue;
									}
									while (oleDbDataReader3.Read())
									{
										if (Operators.CompareString(oleDbDataReader3["estado"].ToString(), "Validado", TextCompare: false) == 0)
										{
											continue;
										}
										int num5 = Conversions.ToInteger(oleDbDataReader3["linea"]);
										string text10 = "";
										OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT comunicable FROM examenesdefL WHERE codigo= '" + oleDbDataReader3["examen"].ToString() + "'", oleDbConnection4);
										using (oleDbConnection4)
										{
											oleDbConnection4.Open();
											OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
											if (oleDbDataReader4.HasRows)
											{
												oleDbDataReader4.Read();
												if (Operators.CompareString(oleDbDataReader4["comunicable"].ToString(), "1", TextCompare: false) == 0)
												{
													int num6 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
													int num7 = 1;
													while (true)
													{
														int num8 = num7;
														int num3 = num6;
														if (num8 > num3)
														{
															break;
														}
														string text11 = oleDbDataReader3[16 + num7].ToString();
														string left = Strings.Mid(text11, 5, 15).Trim();
														if (Operators.CompareString(left, text9, TextCompare: false) == 0)
														{
															int j;
															for (j = 21; (Operators.CompareString(Strings.Mid(text11, j, 1), "|", TextCompare: false) != 0) & (j < text11.Length); j++)
															{
															}
															string text12 = Strings.Mid(text11, 1, 20) + text8 + Strings.Mid(text11, j);
															try
															{
																OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
																OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE peticionesL" + text2 + " SET resultado" + Strings.Format(num7) + "= '" + text12 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])), oleDbConnection5);
																oleDbConnection5.Open();
																object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
																oleDbConnection5.Close();
															}
															catch (Exception ex)
															{
																ProjectData.SetProjectError(ex);
																Exception ex2 = ex;
																ProjectData.ClearProjectError();
																goto IL_0ac6;
															}
															break;
														}
														num7++;
														continue;
														IL_0ac6:
														text10 = text10 + SiglaDe("examenesdefL", text9) + "= " + text8 + "; ";
														break;
													}
												}
											}
										}
										if (Operators.CompareString(text10, "", TextCompare: false) != 0)
										{
											string text13 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
											OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM logsL" + text2 + " WHERE unico= " + Conversions.ToString(num4) + " AND linea= " + Conversions.ToString(num5) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text13 + "'", oleDbConnection6);
											using (oleDbConnection6)
											{
												oleDbConnection6.Open();
												OleDbDataReader oleDbDataReader5 = oleDbCommand6.ExecuteReader();
												cmdText = (oleDbDataReader5.HasRows ? ("UPDATE logsL" + text2 + " SET detalle= detalle + '" + text10 + "' WHERE unico= " + Conversions.ToString(num4) + " AND linea= " + Conversions.ToString(num5) + " AND accion= 'Reenvío desde Registro' AND fecha= '" + text13 + "'") : ("INSERT INTO logsL" + text2 + " (fecha, accion, detalle, unico, linea, usuario, estacion) VALUES('" + text13 + "', 'Reenvío desde Registro', '" + text10 + "', " + Conversions.ToString(num4) + ", " + Conversions.ToString(num5) + "'" + TBSigla.Text + "', '00')"));
												OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection7);
												oleDbConnection7.Open();
												object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
												oleDbConnection7.Close();
											}
										}
									}
								}
							}
						}
					}
					for (; (Operators.CompareString(Strings.Mid(text, i, 1), "}", TextCompare: false) != 0) & (i < text.Length); i++)
					{
					}
				}
				if (CHRep.Checked)
				{
					MessageBox.Show(text6, "Contenido", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			if (Operators.CompareString(modo, "Out", TextCompare: false) != 0)
			{
			}
		}
	}

	public void CapturarExcell18()
	{
		int num = 2;
		int num2 = 0;
		int num3 = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(num) + " AND estacion= '" + TSSLEstacion.Text + "' AND habilitado= 1 ORDER BY linea", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				while (oleDbDataReader.Read())
				{
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["parametro"], "Orden", TextCompare: false))
					{
						num2 = Conversions.ToInteger(Strings.Mid(entrada, Conversions.ToInteger(oleDbDataReader["posicion"]), Conversions.ToInteger(oleDbDataReader["caracteres"])));
					}
					string text = Strings.Mid(entrada, Conversions.ToInteger(oleDbDataReader["posicion"]), Conversions.ToInteger(oleDbDataReader["caracteres"]));
					string right = oleDbDataReader["codigo"].ToString();
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL201209 WHERE unico= " + Conversions.ToString(num3), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (!oleDbDataReader2.HasRows)
						{
							continue;
						}
						oleDbDataReader2.Read();
						int num4 = Conversions.ToInteger(oleDbDataReader2["lineas"]);
						int num5 = 1;
						while (true)
						{
							int num6 = num5;
							int num7 = num4;
							if (num6 <= num7)
							{
								string text2 = Strings.Mid(oleDbDataReader2[16 + num5].ToString(), 1, 20);
								if (Operators.CompareString(text2, right, TextCompare: false) == 0)
								{
									text2 = text2 + text + Strings.Mid(oleDbDataReader2[16 + num5].ToString(), 21);
									break;
								}
								num5++;
								continue;
							}
							break;
						}
					}
				}
			}
		}
	}

	public void CapturarHitachi717(string lectura)
	{
		string text = "";
		int num = 0;
		if ((Operators.CompareString(Strings.Mid(lectura, 3, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 3, 1), "E", TextCompare: false) == 0))
		{
			lectura = " " + lectura;
		}
		checked
		{
			if ((Operators.CompareString(Strings.Mid(lectura, 5, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 5, 1), "E", TextCompare: false) == 0))
			{
				lectura = Strings.Right(lectura, Strings.Len(lectura) - 1);
			}
			if (!((Operators.CompareString(Strings.Mid(lectura, 4, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 4, 1), "E", TextCompare: false) == 0)))
			{
				return;
			}
			int num2 = Strings.Len(lectura);
			string text2 = Strings.Trim(Strings.Mid(lectura, 17, 8));
			string text3 = "";
			if (text2.Length == 8)
			{
				text3 = Strings.Left(text2, 2);
				text2 = Strings.Right(text2, 6);
				text2 = Strings.Format(Conversions.ToInteger(text2));
			}
			string cmdText = default;
			switch (ncorrel)
			{
			case "ganual":
				cmdText = "SELECT unico, tabla FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text2));
				break;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["unico"]);
					text = oleDbDataReader["tabla"].ToString();
				}
			}
			if (!(Versioned.IsNumeric(text) & (num > 0)))
			{
				return;
			}
			int num4 = default;
			for (int i = 26; i < num2; i += 9)
			{
				int num3 = Conversions.ToInteger(Strings.Mid(lectura, i, 2));
				string text4 = Strings.Trim(Strings.Mid(lectura, i + 2, 6));
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(num4) + " AND estacion= '" + TSSLEstacion.Text + "' AND resultado= " + Conversions.ToString(num3) + " AND categoria= " + text3 + " AND habilitado= 1", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						continue;
					}
					oleDbDataReader2.Read();
					string right = oleDbDataReader2["codigo"].ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (!oleDbDataReader3.HasRows)
						{
							continue;
						}
						while (oleDbDataReader3.Read())
						{
							if (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(oleDbDataReader3["estado"], "Validado", TextCompare: false))))
							{
								continue;
							}
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT comunicable FROM examenesdefL WHERE codigo= '", oleDbDataReader3["examen"]), "'")), oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (!oleDbDataReader4.HasRows)
								{
									continue;
								}
								oleDbDataReader4.Read();
								if (Operators.CompareString(oleDbDataReader4["comunicable"].ToString(), "2", TextCompare: false) != 0)
								{
									continue;
								}
								int num5 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
								int num6 = 1;
								while (true)
								{
									int num7 = num6;
									int num8 = num5;
									if (num7 > num8)
									{
										break;
									}
									string text5 = oleDbDataReader3[16 + num6].ToString();
									string text6 = Strings.Mid(text5, 1, 20);
									if (Operators.CompareString(text6, right, TextCompare: false) == 0)
									{
										int j;
										for (j = 21; (Operators.CompareString(Strings.Mid(text5, j, 1), "|", TextCompare: false) != 0) & (j < text5.Length); j++)
										{
										}
										string text7 = text6 + text4 + Strings.Mid(text5, j);
										try
										{
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE peticionesL" + text + " SET resultado" + Strings.Format(num6) + "= '" + text7 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])), oleDbConnection5);
											oleDbConnection5.Open();
											object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
											oleDbConnection5.Close();
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											ProjectData.ClearProjectError();
											goto IL_0627;
										}
										break;
									}
									goto IL_0627;
									IL_0627:
									num6++;
								}
							}
						}
					}
				}
			}
			MessageBox.Show("acción realizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public void CapturarHitachi704(string lectura)
	{
		string text = "";
		int num = 0;
		if ((Operators.CompareString(Strings.Mid(lectura, 2, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 2, 1), "E", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 2, 1), "M", TextCompare: false) == 0))
		{
			lectura = "  " + lectura;
		}
		if ((Operators.CompareString(Strings.Mid(lectura, 3, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 3, 1), "E", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 3, 1), "M", TextCompare: false) == 0))
		{
			lectura = " " + lectura;
		}
		checked
		{
			if ((Operators.CompareString(Strings.Mid(lectura, 5, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 5, 1), "E", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 5, 1), "M", TextCompare: false) == 0))
			{
				lectura = Strings.Right(lectura, Strings.Len(lectura) - 1);
			}
			if (!((Operators.CompareString(Strings.Mid(lectura, 4, 1), "N", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 4, 1), "E", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(lectura, 4, 1), "M", TextCompare: false) == 0)))
			{
				return;
			}
			int num2 = Strings.Len(lectura);
			string text2 = Strings.Trim(Strings.Mid(lectura, 13, 8));
			string text3 = "";
			if (text2.Length == 8)
			{
				text3 = Strings.Left(text2, 2);
				text2 = Strings.Right(text2, 6);
				text2 = Strings.Format(Conversions.ToInteger(text2));
			}
			string cmdText = default;
			switch (ncorrel)
			{
			case "ganual":
				cmdText = "SELECT unico, tabla FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text2));
				break;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["unico"]);
					text = oleDbDataReader["tabla"].ToString();
				}
			}
			if (!(Versioned.IsNumeric(text) & (num > 0)))
			{
				return;
			}
			int num4 = default;
			for (int i = 25; i < num2; i += 10)
			{
				int num3 = Conversions.ToInteger(Strings.Mid(lectura, i, 2));
				string text4 = Strings.Trim(Strings.Mid(lectura, i + 2, 8));
				if ((Operators.CompareString(Strings.Left(text4, 1), "$", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text4, 1), "V", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text4, 1), "T", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text4, 1), "Q", TextCompare: false) == 0))
				{
					text4 = Strings.Right(text4, Strings.Len(text4) - 1);
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(num4) + " AND estacion= '" + TSSLEstacion.Text + "' AND resultado= " + Conversions.ToString(num3) + " AND categoria= " + text3 + " AND habilitado= 1", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						continue;
					}
					oleDbDataReader2.Read();
					string right = oleDbDataReader2["codigo"].ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (!oleDbDataReader3.HasRows)
						{
							continue;
						}
						while (oleDbDataReader3.Read())
						{
							if (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(oleDbDataReader3["estado"], "Validado", TextCompare: false))))
							{
								continue;
							}
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT comunicable FROM examenesdefL WHERE codigo= '", oleDbDataReader3["examen"]), "'")), oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (!oleDbDataReader4.HasRows)
								{
									continue;
								}
								oleDbDataReader4.Read();
								if (Operators.CompareString(oleDbDataReader4["comunicable"].ToString(), "2", TextCompare: false) != 0)
								{
									continue;
								}
								int num5 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
								int num6 = 1;
								while (true)
								{
									int num7 = num6;
									int num8 = num5;
									if (num7 > num8)
									{
										break;
									}
									string text5 = oleDbDataReader3[16 + num6].ToString();
									string text6 = Strings.Mid(text5, 1, 20);
									if (Operators.CompareString(text6, right, TextCompare: false) == 0)
									{
										int j;
										for (j = 21; (Operators.CompareString(Strings.Mid(text5, j, 1), "|", TextCompare: false) != 0) & (j < text5.Length); j++)
										{
										}
										string text7 = text6 + text4 + Strings.Mid(text5, j);
										try
										{
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE peticionesL" + text + " SET resultado" + Strings.Format(num6) + "= '" + text7 + "', estado= 'Recibido' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])), oleDbConnection5);
											oleDbConnection5.Open();
											object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
											oleDbConnection5.Close();
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											ProjectData.ClearProjectError();
											goto IL_0736;
										}
										break;
									}
									goto IL_0736;
									IL_0736:
									num6++;
								}
							}
						}
					}
				}
			}
			MessageBox.Show("acción realizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public string SiglaDe(string tabla, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT sigla FROM " + tabla + " WHERE nombre= '" + nombre + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["sigla"].ToString();
				return result;
			}
		}
		return result;
	}

	public string PuntoDe(string valor)
	{
		int length = valor.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(valor, num, 1), ",", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref valor, num, 1, ".");
			}
			num = checked(num + 1);
		}
		return valor;
	}

	public string Puntos(string txt)
	{
		return txt.Length switch
		{
			4 => Strings.Left(txt, 1) + "." + Strings.Right(txt, 3), 
			5 => Strings.Left(txt, 2) + "." + Strings.Right(txt, 3), 
			6 => Strings.Left(txt, 3) + "." + Strings.Right(txt, 3), 
			7 => Strings.Left(txt, 1) + "." + Strings.Mid(txt, 2, 3) + "." + Strings.Right(txt, 3), 
			8 => Strings.Left(txt, 2) + "." + Strings.Mid(txt, 3, 3) + "." + Strings.Right(txt, 3), 
			9 => Strings.Left(txt, 3) + "." + Strings.Mid(txt, 4, 3) + "." + Strings.Right(txt, 3), 
			_ => txt, 
		};
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		string right = TSSLFecha.Text;
		TSSLFecha.Text = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		string text = TSSLHora.Text;
		checked
		{
			int num = Conversions.ToInteger(Strings.Mid(text, text.Length - 1, 2));
			int num2 = Conversions.ToInteger(Strings.Mid(text, text.Length - 4, 2));
			int num3 = Conversions.ToInteger(Strings.Mid(text, 1, text.Length - 6));
			num++;
			if (num == 60)
			{
				num = 0;
				num2++;
			}
			if (num2 == 24)
			{
				num2 = 0;
				num3++;
			}
			TSSLHora.Text = num3 + ":" + num2.ToString("00") + ":" + num.ToString("00");
			if (Visible && ((Operators.CompareString(TSSLFecha.Text, right, TextCompare: false) != 0) | Class4.CierrePara(TSSLEstacion.Text, Conversions.ToInteger(MyProject.Forms.Menu00_Base.LSesion.Text))))
			{
				Class4.CerrarSesion();
				Hide();
				MyProject.Forms.Menu00_Base.LEstado.Text = "N";
				MyProject.Forms.Menu00_Base.Show();
			}
		}
	}

	private void TSMICierre_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión Usuario " + TSSLUsuario.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			Hide();
			MyProject.Forms.Menu00_Base.LEstado.Text = "N";
			MyProject.Forms.Menu00_Base.Show();
		}
	}

	private void TSMISalida_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			ProjectData.EndApp();
		}
	}

	private void TSMICitaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu11_Citaciones.Show();
		Hide();
	}

	private void TSMICotizaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu12_Cotizaciones.Show();
		Hide();
	}

	private void TSMIToma_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu21_TomadeMuestras.Show();
		Hide();
	}

	private void TSMIRecepcion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu22_Recepcion.Show();
		Hide();
	}

	private void TSMIAtencion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu23_Atencion.Show();
		Hide();
	}

	private void TSMITransferencias_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu31_Transferencias.Show();
		Hide();
	}

	private void TSMIRespaldos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu32_Respaldos.Show();
		Hide();
	}

	private void TSMIIntercambios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu33_Intercambios.Show();
		Hide();
	}

	private void TSMIGeneral_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu41_EstadisticaGeneral.Show();
		Hide();
	}

	private void TSMIEspecifica_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu42_EstadisticaEspecifica.Show();
		Hide();
	}

	private void TSMIValorizada_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu43_EstadisticaValorizada.Show();
		Hide();
	}

	private void TSMICalidad_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu44_ControldeCalidad.Show();
		Hide();
	}

	private void TSMIGlobal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu51_ParametrizacionSistema.Show();
		Hide();
	}

	private void TSMILocal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu52_ParametrizacionLocal.Show();
		Hide();
	}

	private void TSMIFormatosInf_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu54_FormatoInformes.Show();
		Hide();
	}

	private void TSMIPlanillas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu55_FormatoPlanillas.Show();
		Hide();
	}

	private void TSMIListados_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu56_FormatoListados.Show();
		Hide();
	}

	private void TSMIRecibos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu58_FormatoComprobantes.Show();
		Hide();
	}

	private void TSMIEtiquetas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu57_FormatoEtiquetas.Show();
		Hide();
	}

	private void TSMIBasicos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu61_DefinicionesBasicas.Show();
		Hide();
	}

	private void TSMIAdicionales_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu62_DefinicionesAdicionales.Show();
		Hide();
	}

	private void TSMIComplementarios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu65_DefinicionesComplementarias.Show();
		Hide();
	}

	private void TSMIConstituyentes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu63_DefinicionesConstituyentes.Show();
		Hide();
	}

	private void TSMICostos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu64_DefinicionesdeCostos.Show();
		Hide();
	}

	private void TSMIUsuarios_Click_1(object sender, EventArgs e)
	{
		MyProject.Forms.Menu66_Usuarios.Show();
		Hide();
	}

	private void TSMIPacientes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu67_Pacientes.Show();
		Hide();
	}

	private void TSMIPrestacionesDef_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu71_PrestacionesDefinicion.Show();
		Hide();
	}

	private void TSMIPrestacionesVal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu72_PrestacionesValorizacion.Show();
		Hide();
	}

	private void TSMIConfiguracion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu81_ConexionEquipos.Show();
		Hide();
	}

	private void TSMIRegistro_Click(object sender, EventArgs e)
	{
	}

	private void TSMIAyuda_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu91_Ayuda.Show();
		Hide();
	}

	private void TSMIRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}
}
