using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu22_Recepcion : Form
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

	[AccessedThroughProperty("TSMICertificados")]
	private ToolStripMenuItem _TSMICertificados;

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

	[AccessedThroughProperty("TSMIEstadistica")]
	private ToolStripMenuItem _TSMIEstadistica;

	[AccessedThroughProperty("TSMIGeneral")]
	private ToolStripMenuItem _TSMIGeneral;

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

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("GBCodBar")]
	private GroupBox _GBCodBar;

	[AccessedThroughProperty("TBCodBar")]
	private TextBox _TBCodBar;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BProcesar")]
	private Button _BProcesar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("GBCondicion")]
	private GroupBox _GBCondicion;

	[AccessedThroughProperty("CBCondiciones")]
	private ComboBox _CBCondiciones;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBDesc")]
	private TextBox _TBDesc;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("BModificarG")]
	private Button _BModificarG;

	[AccessedThroughProperty("DGVCondiciones")]
	private DataGridView _DGVCondiciones;

	[AccessedThroughProperty("BCrearG")]
	private Button _BCrearG;

	[AccessedThroughProperty("BEliminarG")]
	private Button _BEliminarG;

	[AccessedThroughProperty("BCancelarG")]
	private Button _BCancelarG;

	[AccessedThroughProperty("BAceptarG")]
	private Button _BAceptarG;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("DGVProceso")]
	private DataGridView _DGVProceso;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("RBAlcTod")]
	private RadioButton _RBAlcTod;

	[AccessedThroughProperty("CBElemento1")]
	private ComboBox _CBElemento1;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("RBEle1")]
	private RadioButton _RBEle1;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("DGVRecepcion")]
	private DataGridView _DGVRecepcion;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("DGVMuestras")]
	private DataGridView _DGVMuestras;

	[AccessedThroughProperty("CHNoR")]
	private CheckBox _CHNoR;

	[AccessedThroughProperty("BListar")]
	private Button _BListar;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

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

	[AccessedThroughProperty("BBajar")]
	private Button _BBajar;

	[AccessedThroughProperty("BBorrar")]
	private Button _BBorrar;

	[AccessedThroughProperty("CHAcR")]
	private CheckBox _CHAcR;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("LC1")]
	private Label _LC1;

	[AccessedThroughProperty("LC2")]
	private Label _LC2;

	[AccessedThroughProperty("LC3")]
	private Label _LC3;

	[AccessedThroughProperty("CBElemento1G")]
	private ComboBox _CBElemento1G;

	[AccessedThroughProperty("RBEle1G")]
	private RadioButton _RBEle1G;

	[AccessedThroughProperty("BSubir")]
	private Button _BSubir;

	[AccessedThroughProperty("CHAuto")]
	private CheckBox _CHAuto;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("RBSW")]
	private RadioButton _RBSW;

	[AccessedThroughProperty("RBFtp")]
	private RadioButton _RBFtp;

	[AccessedThroughProperty("RBBD")]
	private RadioButton _RBBD;

	[AccessedThroughProperty("TSMICitaciones")]
	private ToolStripMenuItem _TSMICitaciones;

	private string servidorlab;

	private string servidorweb;

	private string version;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string sel;

	private string id;

	private string frecuencia4;

	private string ipftp;

	private string usuarioftp;

	private string claveftp;

	private string subdominioftp;

	private int modo;

	private int contenido;

	private bool admin;

	private bool nuevo;

	private bool proceso;

	private bool volumen;

	private bool dual;

	private bool webok;

	private int minutos4;

	private const int indiceexa = 16;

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

	internal virtual ToolStripMenuItem TSMICertificados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICertificados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMICertificados = value;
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
				_TSMIUsuarios.Click -= TSMIUsuarios_Click;
			}
			_TSMIUsuarios = value;
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click += TSMIUsuarios_Click;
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

	internal virtual GroupBox GBCodBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCodBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCodBar = value;
		}
	}

	internal virtual TextBox TBCodBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCodBar != null)
			{
				_TBCodBar.KeyPress -= TBCodBar_KeyPress;
			}
			_TBCodBar = value;
			if (_TBCodBar != null)
			{
				_TBCodBar.KeyPress += TBCodBar_KeyPress;
			}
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

	internal virtual Button BProcesar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BProcesar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BProcesar != null)
			{
				_BProcesar.Click -= BProcesar_Click;
			}
			_BProcesar = value;
			if (_BProcesar != null)
			{
				_BProcesar.Click += BProcesar_Click;
			}
		}
	}

	internal virtual Button BAceptar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptar != null)
			{
				_BAceptar.Click -= BAceptar_Click;
			}
			_BAceptar = value;
			if (_BAceptar != null)
			{
				_BAceptar.Click += BAceptar_Click;
			}
		}
	}

	internal virtual Button BCancelar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelar != null)
			{
				_BCancelar.Click -= BCancelar_Click;
			}
			_BCancelar = value;
			if (_BCancelar != null)
			{
				_BCancelar.Click += BCancelar_Click;
			}
		}
	}

	internal virtual GroupBox GBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCondicion = value;
		}
	}

	internal virtual ComboBox CBCondiciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondiciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCondiciones != null)
			{
				_CBCondiciones.SelectedValueChanged -= CBCondiciones_SelectedValueChanged;
			}
			_CBCondiciones = value;
			if (_CBCondiciones != null)
			{
				_CBCondiciones.SelectedValueChanged += CBCondiciones_SelectedValueChanged;
			}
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

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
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

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox TBDesc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDesc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDesc = value;
		}
	}

	internal virtual TextBox TBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo = value;
		}
	}

	internal virtual Button BModificarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarG != null)
			{
				_BModificarG.Click -= BModificar_Click;
			}
			_BModificarG = value;
			if (_BModificarG != null)
			{
				_BModificarG.Click += BModificar_Click;
			}
		}
	}

	internal virtual DataGridView DGVCondiciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCondiciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVCondiciones = value;
		}
	}

	internal virtual Button BCrearG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearG != null)
			{
				_BCrearG.Click -= BCrear_Click;
			}
			_BCrearG = value;
			if (_BCrearG != null)
			{
				_BCrearG.Click += BCrear_Click;
			}
		}
	}

	internal virtual Button BEliminarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarG != null)
			{
				_BEliminarG.Click -= BEliminar_Click;
			}
			_BEliminarG = value;
			if (_BEliminarG != null)
			{
				_BEliminarG.Click += BEliminar_Click;
			}
		}
	}

	internal virtual Button BCancelarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarG != null)
			{
				_BCancelarG.Click -= BCancelarC_Click;
			}
			_BCancelarG = value;
			if (_BCancelarG != null)
			{
				_BCancelarG.Click += BCancelarC_Click;
			}
		}
	}

	internal virtual Button BAceptarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarG != null)
			{
				_BAceptarG.Click -= BAceptarC_Click;
			}
			_BAceptarG = value;
			if (_BAceptarG != null)
			{
				_BAceptarG.Click += BAceptarC_Click;
			}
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

	internal virtual DataGridView DGVProceso
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVProceso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVProceso != null)
			{
				_DGVProceso.CellContentClick -= DGVProceso_CellContentClick;
			}
			_DGVProceso = value;
			if (_DGVProceso != null)
			{
				_DGVProceso.CellContentClick += DGVProceso_CellContentClick;
			}
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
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

	internal virtual RadioButton RBAlcTod
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAlcTod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAlcTod = value;
		}
	}

	internal virtual ComboBox CBElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBElemento1 != null)
			{
				_CBElemento1.SelectedValueChanged -= CBElemento1_SelectedValueChanged;
			}
			_CBElemento1 = value;
			if (_CBElemento1 != null)
			{
				_CBElemento1.SelectedValueChanged += CBElemento1_SelectedValueChanged;
			}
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

	internal virtual RadioButton RBEle1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEle1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEle1 = value;
		}
	}

	internal virtual Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
			}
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

	internal virtual DataGridView DGVRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVRecepcion != null)
			{
				_DGVRecepcion.CellContentClick -= DGVRecepcion_CellContentClick;
			}
			_DGVRecepcion = value;
			if (_DGVRecepcion != null)
			{
				_DGVRecepcion.CellContentClick += DGVRecepcion_CellContentClick;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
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

	internal virtual DataGridView DGVMuestras
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVMuestras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVMuestras != null)
			{
				_DGVMuestras.CellContentClick -= DGVMuestras_CellContentClick;
			}
			_DGVMuestras = value;
			if (_DGVMuestras != null)
			{
				_DGVMuestras.CellContentClick += DGVMuestras_CellContentClick;
			}
		}
	}

	internal virtual CheckBox CHNoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoR != null)
			{
				_CHNoR.CheckedChanged -= CHNoR_CheckedChanged;
			}
			_CHNoR = value;
			if (_CHNoR != null)
			{
				_CHNoR.CheckedChanged += CHNoR_CheckedChanged;
			}
		}
	}

	internal virtual Button BListar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListar != null)
			{
				_BListar.Click -= BListar_Click;
			}
			_BListar = value;
			if (_BListar != null)
			{
				_BListar.Click += BListar_Click;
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

	internal virtual Button BBajar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBajar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBajar != null)
			{
				_BBajar.Click -= BBajar_Click;
			}
			_BBajar = value;
			if (_BBajar != null)
			{
				_BBajar.Click += BBajar_Click;
			}
		}
	}

	internal virtual Button BBorrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrar != null)
			{
				_BBorrar.Click -= BBorrar_Click;
			}
			_BBorrar = value;
			if (_BBorrar != null)
			{
				_BBorrar.Click += BBorrar_Click;
			}
		}
	}

	internal virtual CheckBox CHAcR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAcR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAcR = value;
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

	internal virtual Label LC1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LC1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LC1 = value;
		}
	}

	internal virtual Label LC2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LC2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LC2 = value;
		}
	}

	internal virtual Label LC3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LC3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LC3 = value;
		}
	}

	internal virtual ComboBox CBElemento1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBElemento1G != null)
			{
				_CBElemento1G.SelectedValueChanged -= CBElemento1G_SelectedValueChanged;
			}
			_CBElemento1G = value;
			if (_CBElemento1G != null)
			{
				_CBElemento1G.SelectedValueChanged += CBElemento1G_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBEle1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEle1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEle1G = value;
		}
	}

	internal virtual Button BSubir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSubir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSubir != null)
			{
				_BSubir.Click -= BSubir_Click;
			}
			_BSubir = value;
			if (_BSubir != null)
			{
				_BSubir.Click += BSubir_Click;
			}
		}
	}

	internal virtual CheckBox CHAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAuto = value;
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

	internal virtual RadioButton RBSW
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSW = value;
		}
	}

	internal virtual RadioButton RBFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFtp = value;
		}
	}

	internal virtual RadioButton RBBD
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBBD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBBD = value;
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

	public Menu22_Recepcion()
	{
		FormClosing += Me_FormClosing;
		Activated += Recepcion_Activated;
		Load += RecepciondeMuestras_Load;
		__ENCList.Add(new WeakReference(this));
		minutos4 = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu22_Recepcion));
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones.Click += new System.EventHandler(this.TSMICotizaciones_Click);
		this.TSMICertificados = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIRutina = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones.Click += new System.EventHandler(this.TSMICitaciones_Click);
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
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click);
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
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.GBCodBar = new System.Windows.Forms.GroupBox();
		this._BBajar = new System.Windows.Forms.Button();
		this._BBajar.Click += new System.EventHandler(this.BBajar_Click);
		this._TBCodBar = new System.Windows.Forms.TextBox();
		this._TBCodBar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCodBar_KeyPress);
		this.Label2 = new System.Windows.Forms.Label();
		this._BProcesar = new System.Windows.Forms.Button();
		this._BProcesar.Click += new System.EventHandler(this.BProcesar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this.GBCondicion = new System.Windows.Forms.GroupBox();
		this._CBCondiciones = new System.Windows.Forms.ComboBox();
		this._CBCondiciones.SelectedValueChanged += new System.EventHandler(this.CBCondiciones_SelectedValueChanged);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigo = new System.Windows.Forms.TextBox();
		this._BModificarG = new System.Windows.Forms.Button();
		this._BModificarG.Click += new System.EventHandler(this.BModificar_Click);
		this.DGVCondiciones = new System.Windows.Forms.DataGridView();
		this._BCrearG = new System.Windows.Forms.Button();
		this._BCrearG.Click += new System.EventHandler(this.BCrear_Click);
		this._BEliminarG = new System.Windows.Forms.Button();
		this._BEliminarG.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCancelarG = new System.Windows.Forms.Button();
		this._BCancelarG.Click += new System.EventHandler(this.BCancelarC_Click);
		this._BAceptarG = new System.Windows.Forms.Button();
		this._BAceptarG.Click += new System.EventHandler(this.BAceptarC_Click);
		this.TBDesc = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.CHAcR = new System.Windows.Forms.CheckBox();
		this._DGVProceso = new System.Windows.Forms.DataGridView();
		this._DGVProceso.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVProceso_CellContentClick);
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this._CBElemento1G = new System.Windows.Forms.ComboBox();
		this._CBElemento1G.SelectedValueChanged += new System.EventHandler(this.CBElemento1G_SelectedValueChanged);
		this.RBEle1G = new System.Windows.Forms.RadioButton();
		this.Label3 = new System.Windows.Forms.Label();
		this.RBAlcTod = new System.Windows.Forms.RadioButton();
		this._CBElemento1 = new System.Windows.Forms.ComboBox();
		this._CBElemento1.SelectedValueChanged += new System.EventHandler(this.CBElemento1_SelectedValueChanged);
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this.RBEle1 = new System.Windows.Forms.RadioButton();
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this._CHNoR = new System.Windows.Forms.CheckBox();
		this._CHNoR.CheckedChanged += new System.EventHandler(this.CHNoR_CheckedChanged);
		this._DGVRecepcion = new System.Windows.Forms.DataGridView();
		this._DGVRecepcion.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVRecepcion_CellContentClick);
		this.Label10 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this._DGVMuestras = new System.Windows.Forms.DataGridView();
		this._DGVMuestras.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVMuestras_CellContentClick);
		this._BListar = new System.Windows.Forms.Button();
		this._BListar.Click += new System.EventHandler(this.BListar_Click);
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
		this._BBorrar = new System.Windows.Forms.Button();
		this._BBorrar.Click += new System.EventHandler(this.BBorrar_Click);
		this.LC1 = new System.Windows.Forms.Label();
		this.LC2 = new System.Windows.Forms.Label();
		this.LC3 = new System.Windows.Forms.Label();
		this._BSubir = new System.Windows.Forms.Button();
		this._BSubir.Click += new System.EventHandler(this.BSubir_Click);
		this.CHAuto = new System.Windows.Forms.CheckBox();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this.RBSW = new System.Windows.Forms.RadioButton();
		this.RBFtp = new System.Windows.Forms.RadioButton();
		this.RBBD = new System.Windows.Forms.RadioButton();
		this.MSPrincipal.SuspendLayout();
		this.GBCodBar.SuspendLayout();
		this.GBCondicion.SuspendLayout();
		this.Panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVCondiciones).BeginInit();
		this.Panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVProceso).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVRecepcion).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVMuestras).BeginInit();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		System.Drawing.Size size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 48;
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
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICotizaciones, this.TSMICertificados });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMICertificados.Name = "TSMICertificados";
		System.Windows.Forms.ToolStripMenuItem tSMICertificados = this.TSMICertificados;
		size = new System.Drawing.Size(153, 22);
		tSMICertificados.Size = size;
		this.TSMICertificados.Text = "Certificados";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMICitaciones, this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(221, 22);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones de Pacientes";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(221, 22);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(221, 22);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(221, 22);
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
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.GBCodBar.BackColor = System.Drawing.Color.Transparent;
		this.GBCodBar.Controls.Add(this._BBajar);
		this.GBCodBar.Controls.Add(this._TBCodBar);
		this.GBCodBar.Controls.Add(this.Label2);
		this.GBCodBar.Enabled = false;
		System.Windows.Forms.GroupBox gBCodBar = this.GBCodBar;
		location = new System.Drawing.Point(560, 292);
		gBCodBar.Location = location;
		this.GBCodBar.Name = "GBCodBar";
		System.Windows.Forms.GroupBox gBCodBar2 = this.GBCodBar;
		size = new System.Drawing.Size(403, 65);
		gBCodBar2.Size = size;
		this.GBCodBar.TabIndex = 109;
		this.GBCodBar.TabStop = false;
		this._BBajar.BackColor = System.Drawing.Color.LightYellow;
		this._BBajar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBajar = this._BBajar;
		location = new System.Drawing.Point(360, 23);
		bBajar.Location = location;
		this._BBajar.Name = "BBajar";
		System.Windows.Forms.Button bBajar2 = this._BBajar;
		size = new System.Drawing.Size(25, 27);
		bBajar2.Size = size;
		this._BBajar.TabIndex = 91;
		this._BBajar.Text = "V";
		this._BBajar.UseVisualStyleBackColor = false;
		this._TBCodBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodBar.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodBar = this._TBCodBar;
		location = new System.Drawing.Point(149, 23);
		tBCodBar.Location = location;
		this._TBCodBar.MaxLength = 12;
		this._TBCodBar.Name = "TBCodBar";
		System.Windows.Forms.TextBox tBCodBar2 = this._TBCodBar;
		size = new System.Drawing.Size(201, 27);
		tBCodBar2.Size = size;
		this._TBCodBar.TabIndex = 8;
		this._TBCodBar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(16, 30);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(107, 13);
		label2.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Código de Barras";
		System.Windows.Forms.Button bProcesar = this._BProcesar;
		location = new System.Drawing.Point(578, 648);
		bProcesar.Location = location;
		this._BProcesar.Name = "BProcesar";
		System.Windows.Forms.Button bProcesar2 = this._BProcesar;
		size = new System.Drawing.Size(77, 24);
		bProcesar2.Size = size;
		this._BProcesar.TabIndex = 110;
		this._BProcesar.Text = "Procesar";
		this._BProcesar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(773, 648);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(77, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 113;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(856, 648);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(77, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 114;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		this.GBCondicion.BackColor = System.Drawing.Color.Transparent;
		this.GBCondicion.Controls.Add(this._CBCondiciones);
		this.GBCondicion.Controls.Add(this.Label4);
		this.GBCondicion.Enabled = false;
		System.Windows.Forms.GroupBox gBCondicion = this.GBCondicion;
		location = new System.Drawing.Point(560, 259);
		gBCondicion.Location = location;
		this.GBCondicion.Name = "GBCondicion";
		System.Windows.Forms.GroupBox gBCondicion2 = this.GBCondicion;
		size = new System.Drawing.Size(403, 41);
		gBCondicion2.Size = size;
		this.GBCondicion.TabIndex = 116;
		this.GBCondicion.TabStop = false;
		this._CBCondiciones.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCondiciones.FormattingEnabled = true;
		this._CBCondiciones.Items.AddRange(new object[2] { "Recepcionar", "Rechazar por " });
		System.Windows.Forms.ComboBox cBCondiciones = this._CBCondiciones;
		location = new System.Drawing.Point(149, 13);
		cBCondiciones.Location = location;
		this._CBCondiciones.Name = "CBCondiciones";
		System.Windows.Forms.ComboBox cBCondiciones2 = this._CBCondiciones;
		size = new System.Drawing.Size(201, 21);
		cBCondiciones2.Size = size;
		this._CBCondiciones.TabIndex = 22;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(16, 16);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(128, 13);
		label4.Size = size;
		this.Label4.TabIndex = 7;
		this.Label4.Text = "Asignar Condición de";
		this.Label18.AutoSize = true;
		this.Label18.BackColor = System.Drawing.Color.Transparent;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label18;
		location = new System.Drawing.Point(668, 34);
		label5.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label6 = this.Label18;
		size = new System.Drawing.Size(252, 13);
		label6.Size = size;
		this.Label18.TabIndex = 125;
		this.Label18.Text = "Condiciones de Recepción y Rechazos";
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Label6);
		this.Panel3.Controls.Add(this.Label7);
		this.Panel3.Controls.Add(this.TBCodigo);
		this.Panel3.Controls.Add(this._BModificarG);
		this.Panel3.Controls.Add(this.DGVCondiciones);
		this.Panel3.Controls.Add(this._BCrearG);
		this.Panel3.Controls.Add(this._BEliminarG);
		this.Panel3.Controls.Add(this._BCancelarG);
		this.Panel3.Controls.Add(this._BAceptarG);
		this.Panel3.Controls.Add(this.TBDesc);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(654, 41);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(331, 191);
		panel2.Size = size;
		this.Panel3.TabIndex = 124;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(18, 16);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(47, 13);
		label8.Size = size;
		this.Label6.TabIndex = 68;
		this.Label6.Text = "Código";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(18, 40);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(73, 13);
		label10.Size = size;
		this.Label7.TabIndex = 67;
		this.Label7.Text = "Descripción";
		this.TBCodigo.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo;
		location = new System.Drawing.Point(103, 10);
		tBCodigo.Location = location;
		this.TBCodigo.MaxLength = 5;
		this.TBCodigo.Name = "TBCodigo";
		this.TBCodigo.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo;
		size = new System.Drawing.Size(57, 23);
		tBCodigo2.Size = size;
		this.TBCodigo.TabIndex = 64;
		System.Windows.Forms.Button bModificarG = this._BModificarG;
		location = new System.Drawing.Point(95, 160);
		bModificarG.Location = location;
		this._BModificarG.Name = "BModificarG";
		System.Windows.Forms.Button bModificarG2 = this._BModificarG;
		size = new System.Drawing.Size(67, 24);
		bModificarG2.Size = size;
		this._BModificarG.TabIndex = 61;
		this._BModificarG.Text = "Modificar";
		this._BModificarG.UseVisualStyleBackColor = true;
		this.DGVCondiciones.AllowUserToAddRows = false;
		this.DGVCondiciones.AllowUserToDeleteRows = false;
		this.DGVCondiciones.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVCondiciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCondiciones = this.DGVCondiciones;
		location = new System.Drawing.Point(21, 65);
		dGVCondiciones.Location = location;
		this.DGVCondiciones.Name = "DGVCondiciones";
		this.DGVCondiciones.ReadOnly = true;
		this.DGVCondiciones.RowHeadersWidth = 24;
		this.DGVCondiciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVCondiciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVCondiciones2 = this.DGVCondiciones;
		size = new System.Drawing.Size(287, 89);
		dGVCondiciones2.Size = size;
		this.DGVCondiciones.TabIndex = 59;
		System.Windows.Forms.Button bCrearG = this._BCrearG;
		location = new System.Drawing.Point(22, 160);
		bCrearG.Location = location;
		this._BCrearG.Name = "BCrearG";
		System.Windows.Forms.Button bCrearG2 = this._BCrearG;
		size = new System.Drawing.Size(67, 24);
		bCrearG2.Size = size;
		this._BCrearG.TabIndex = 58;
		this._BCrearG.Text = "Crear";
		this._BCrearG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarG = this._BEliminarG;
		location = new System.Drawing.Point(168, 160);
		bEliminarG.Location = location;
		this._BEliminarG.Name = "BEliminarG";
		System.Windows.Forms.Button bEliminarG2 = this._BEliminarG;
		size = new System.Drawing.Size(67, 24);
		bEliminarG2.Size = size;
		this._BEliminarG.TabIndex = 62;
		this._BEliminarG.Text = "Eliminar";
		this._BEliminarG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarG = this._BCancelarG;
		location = new System.Drawing.Point(241, 160);
		bCancelarG.Location = location;
		this._BCancelarG.Name = "BCancelarG";
		System.Windows.Forms.Button bCancelarG2 = this._BCancelarG;
		size = new System.Drawing.Size(67, 24);
		bCancelarG2.Size = size;
		this._BCancelarG.TabIndex = 57;
		this._BCancelarG.Text = "Cancelar";
		this._BCancelarG.UseVisualStyleBackColor = true;
		this._BCancelarG.Visible = false;
		System.Windows.Forms.Button bAceptarG = this._BAceptarG;
		location = new System.Drawing.Point(168, 160);
		bAceptarG.Location = location;
		this._BAceptarG.Name = "BAceptarG";
		System.Windows.Forms.Button bAceptarG2 = this._BAceptarG;
		size = new System.Drawing.Size(67, 24);
		bAceptarG2.Size = size;
		this._BAceptarG.TabIndex = 56;
		this._BAceptarG.Text = "Aceptar";
		this._BAceptarG.UseVisualStyleBackColor = true;
		this._BAceptarG.Visible = false;
		this.TBDesc.BackColor = System.Drawing.SystemColors.Control;
		this.TBDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDesc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDesc = this.TBDesc;
		location = new System.Drawing.Point(103, 36);
		tBDesc.Location = location;
		this.TBDesc.MaxLength = 50;
		this.TBDesc.Name = "TBDesc";
		this.TBDesc.ReadOnly = true;
		System.Windows.Forms.TextBox tBDesc2 = this.TBDesc;
		size = new System.Drawing.Size(205, 23);
		tBDesc2.Size = size;
		this.TBDesc.TabIndex = 66;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(574, 365);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(142, 13);
		label12.Size = size;
		this.Label5.TabIndex = 127;
		this.Label5.Text = "Muestras en proceso";
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.CHAcR);
		this.Panel4.Controls.Add(this._DGVProceso);
		System.Windows.Forms.Panel panel3 = this.Panel4;
		location = new System.Drawing.Point(560, 373);
		panel3.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel4 = this.Panel4;
		size = new System.Drawing.Size(403, 269);
		panel4.Size = size;
		this.Panel4.TabIndex = 126;
		this.CHAcR.AutoSize = true;
		this.CHAcR.Checked = true;
		this.CHAcR.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHAcR = this.CHAcR;
		location = new System.Drawing.Point(44, 247);
		cHAcR.Location = location;
		this.CHAcR.Name = "CHAcR";
		System.Windows.Forms.CheckBox cHAcR2 = this.CHAcR;
		size = new System.Drawing.Size(293, 17);
		cHAcR2.Size = size;
		this.CHAcR.TabIndex = 61;
		this.CHAcR.Text = "Agregar Comentario por Muestras Rechazadas";
		this.CHAcR.UseVisualStyleBackColor = true;
		this._DGVProceso.AllowUserToAddRows = false;
		this._DGVProceso.AllowUserToDeleteRows = false;
		this._DGVProceso.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVProceso.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVProceso = this._DGVProceso;
		location = new System.Drawing.Point(19, 14);
		dGVProceso.Location = location;
		this._DGVProceso.Name = "DGVProceso";
		this._DGVProceso.ReadOnly = true;
		this._DGVProceso.RowHeadersWidth = 24;
		this._DGVProceso.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVProceso2 = this._DGVProceso;
		size = new System.Drawing.Size(363, 228);
		dGVProceso2.Size = size;
		this._DGVProceso.TabIndex = 59;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this._CBElemento1G);
		this.GroupBox3.Controls.Add(this.RBEle1G);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.RBAlcTod);
		this.GroupBox3.Controls.Add(this._CBElemento1);
		this.GroupBox3.Controls.Add(this.DTPFecha);
		this.GroupBox3.Controls.Add(this.RBEle1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(97, 32);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(302, 110);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 133;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Selección";
		this._CBElemento1G.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBElemento1G.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento1G = this._CBElemento1G;
		location = new System.Drawing.Point(113, 80);
		cBElemento1G.Location = location;
		this._CBElemento1G.Name = "CBElemento1G";
		System.Windows.Forms.ComboBox cBElemento1G2 = this._CBElemento1G;
		size = new System.Drawing.Size(172, 21);
		cBElemento1G2.Size = size;
		this._CBElemento1G.TabIndex = 90;
		this.RBEle1G.AutoSize = true;
		System.Windows.Forms.RadioButton rBEle1G = this.RBEle1G;
		location = new System.Drawing.Point(16, 82);
		rBEle1G.Location = location;
		this.RBEle1G.Name = "RBEle1G";
		System.Windows.Forms.RadioButton rBEle1G2 = this.RBEle1G;
		size = new System.Drawing.Size(89, 17);
		rBEle1G2.Size = size;
		this.RBEle1G.TabIndex = 89;
		this.RBEle1G.Text = "Agrupación";
		this.RBEle1G.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(42, 18);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(111, 13);
		label14.Size = size;
		this.Label3.TabIndex = 88;
		this.Label3.Text = "Fecha de Atención";
		this.RBAlcTod.AutoSize = true;
		this.RBAlcTod.Checked = true;
		System.Windows.Forms.RadioButton rBAlcTod = this.RBAlcTod;
		location = new System.Drawing.Point(16, 36);
		rBAlcTod.Location = location;
		this.RBAlcTod.Name = "RBAlcTod";
		System.Windows.Forms.RadioButton rBAlcTod2 = this.RBAlcTod;
		size = new System.Drawing.Size(58, 17);
		rBAlcTod2.Size = size;
		this.RBAlcTod.TabIndex = 22;
		this.RBAlcTod.TabStop = true;
		this.RBAlcTod.Text = "Todos";
		this.RBAlcTod.UseVisualStyleBackColor = true;
		this._CBElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento = this._CBElemento1;
		location = new System.Drawing.Point(113, 56);
		cBElemento.Location = location;
		this._CBElemento1.Name = "CBElemento1";
		System.Windows.Forms.ComboBox cBElemento2 = this._CBElemento1;
		size = new System.Drawing.Size(172, 21);
		cBElemento2.Size = size;
		this._CBElemento1.TabIndex = 21;
		this.DTPFecha.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(161, 14);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(124, 23);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 87;
		this.RBEle1.AutoSize = true;
		System.Windows.Forms.RadioButton rBEle = this.RBEle1;
		location = new System.Drawing.Point(16, 58);
		rBEle.Location = location;
		this.RBEle1.Name = "RBEle1";
		System.Windows.Forms.RadioButton rBEle2 = this.RBEle1;
		size = new System.Drawing.Size(64, 17);
		rBEle2.Size = size;
		this.RBEle1.TabIndex = 0;
		this.RBEle1.Text = "Centro";
		this.RBEle1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(425, 110);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(77, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 132;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(35, 417);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(145, 13);
		label16.Size = size;
		this.Label1.TabIndex = 131;
		this.Label1.Text = "Muestras procesadas";
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this._CHNoR);
		this.Panel1.Controls.Add(this._DGVRecepcion);
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(21, 425);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(499, 217);
		panel6.Size = size;
		this.Panel1.TabIndex = 130;
		this._CHNoR.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoR = this._CHNoR;
		location = new System.Drawing.Point(37, 195);
		cHNoR.Location = location;
		this._CHNoR.Name = "CHNoR";
		System.Windows.Forms.CheckBox cHNoR2 = this._CHNoR;
		size = new System.Drawing.Size(254, 17);
		cHNoR2.Size = size;
		this._CHNoR.TabIndex = 60;
		this._CHNoR.Text = "Incluir Sólo Muestras No Recepcionadas";
		this._CHNoR.UseVisualStyleBackColor = true;
		this._DGVRecepcion.AllowUserToAddRows = false;
		this._DGVRecepcion.AllowUserToDeleteRows = false;
		this._DGVRecepcion.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVRecepcion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRecepcion = this._DGVRecepcion;
		location = new System.Drawing.Point(16, 13);
		dGVRecepcion.Location = location;
		this._DGVRecepcion.Name = "DGVRecepcion";
		this._DGVRecepcion.ReadOnly = true;
		this._DGVRecepcion.RowHeadersWidth = 24;
		this._DGVRecepcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVRecepcion2 = this._DGVRecepcion;
		size = new System.Drawing.Size(464, 177);
		dGVRecepcion2.Size = size;
		this._DGVRecepcion.TabIndex = 59;
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(35, 151);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(174, 13);
		label18.Size = size;
		this.Label10.TabIndex = 129;
		this.Label10.Text = "Muestras por recepcionar";
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this._DGVMuestras);
		System.Windows.Forms.Panel panel7 = this.Panel2;
		location = new System.Drawing.Point(21, 159);
		panel7.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel8 = this.Panel2;
		size = new System.Drawing.Size(499, 248);
		panel8.Size = size;
		this.Panel2.TabIndex = 128;
		this._DGVMuestras.AllowUserToAddRows = false;
		this._DGVMuestras.AllowUserToDeleteRows = false;
		this._DGVMuestras.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVMuestras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVMuestras = this._DGVMuestras;
		location = new System.Drawing.Point(17, 13);
		dGVMuestras.Location = location;
		this._DGVMuestras.Name = "DGVMuestras";
		this._DGVMuestras.ReadOnly = true;
		this._DGVMuestras.RowHeadersWidth = 24;
		this._DGVMuestras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVMuestras2 = this._DGVMuestras;
		size = new System.Drawing.Size(463, 221);
		dGVMuestras2.Size = size;
		this._DGVMuestras.TabIndex = 59;
		System.Windows.Forms.Button bListar = this._BListar;
		location = new System.Drawing.Point(69, 648);
		bListar.Location = location;
		this._BListar.Name = "BListar";
		System.Windows.Forms.Button bListar2 = this._BListar;
		size = new System.Drawing.Size(77, 24);
		bListar2.Size = size;
		this._BListar.TabIndex = 134;
		this._BListar.Text = "Listar";
		this._BListar.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button bBorrar = this._BBorrar;
		location = new System.Drawing.Point(669, 648);
		bBorrar.Location = location;
		this._BBorrar.Name = "BBorrar";
		System.Windows.Forms.Button bBorrar2 = this._BBorrar;
		size = new System.Drawing.Size(77, 24);
		bBorrar2.Size = size;
		this._BBorrar.TabIndex = 184;
		this._BBorrar.Text = "Borrar";
		this._BBorrar.UseVisualStyleBackColor = true;
		this.LC1.AutoSize = true;
		this.LC1.BackColor = System.Drawing.Color.Transparent;
		this.LC1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lC = this.LC1;
		location = new System.Drawing.Point(463, 152);
		lC.Location = location;
		this.LC1.Name = "LC1";
		System.Windows.Forms.Label lC2 = this.LC1;
		size = new System.Drawing.Size(14, 13);
		lC2.Size = size;
		this.LC1.TabIndex = 185;
		this.LC1.Text = "?";
		this.LC2.AutoSize = true;
		this.LC2.BackColor = System.Drawing.Color.Transparent;
		this.LC2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lC3 = this.LC2;
		location = new System.Drawing.Point(463, 418);
		lC3.Location = location;
		this.LC2.Name = "LC2";
		System.Windows.Forms.Label lC4 = this.LC2;
		size = new System.Drawing.Size(14, 13);
		lC4.Size = size;
		this.LC2.TabIndex = 186;
		this.LC2.Text = "?";
		this.LC3.AutoSize = true;
		this.LC3.BackColor = System.Drawing.Color.Transparent;
		this.LC3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lC5 = this.LC3;
		location = new System.Drawing.Point(906, 366);
		lC5.Location = location;
		this.LC3.Name = "LC3";
		System.Windows.Forms.Label lC6 = this.LC3;
		size = new System.Drawing.Size(14, 13);
		lC6.Size = size;
		this.LC3.TabIndex = 187;
		this.LC3.Text = "?";
		this._BSubir.Enabled = false;
		System.Windows.Forms.Button bSubir = this._BSubir;
		location = new System.Drawing.Point(238, 648);
		bSubir.Location = location;
		this._BSubir.Name = "BSubir";
		System.Windows.Forms.Button bSubir2 = this._BSubir;
		size = new System.Drawing.Size(77, 24);
		bSubir2.Size = size;
		this._BSubir.TabIndex = 188;
		this._BSubir.Text = "Subir";
		this._BSubir.UseVisualStyleBackColor = true;
		this.CHAuto.AutoSize = true;
		this.CHAuto.BackColor = System.Drawing.Color.Transparent;
		this.CHAuto.Enabled = false;
		System.Windows.Forms.CheckBox cHAuto = this.CHAuto;
		location = new System.Drawing.Point(321, 652);
		cHAuto.Location = location;
		this.CHAuto.Name = "CHAuto";
		System.Windows.Forms.CheckBox cHAuto2 = this.CHAuto;
		size = new System.Drawing.Size(52, 17);
		cHAuto2.Size = size;
		this.CHAuto.TabIndex = 224;
		this.CHAuto.Text = "Auto";
		this.CHAuto.UseVisualStyleBackColor = false;
		this._BMenuP.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 225;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
		this.RBSW.AutoSize = true;
		this.RBSW.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBSW = this.RBSW;
		location = new System.Drawing.Point(474, 651);
		rBSW.Location = location;
		this.RBSW.Name = "RBSW";
		System.Windows.Forms.RadioButton rBSW2 = this.RBSW;
		size = new System.Drawing.Size(51, 17);
		rBSW2.Size = size;
		this.RBSW.TabIndex = 227;
		this.RBSW.TabStop = true;
		this.RBSW.Text = "S.W.";
		this.RBSW.UseVisualStyleBackColor = false;
		this.RBFtp.AutoSize = true;
		this.RBFtp.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBFtp = this.RBFtp;
		location = new System.Drawing.Point(427, 651);
		rBFtp.Location = location;
		this.RBFtp.Name = "RBFtp";
		System.Windows.Forms.RadioButton rBFtp2 = this.RBFtp;
		size = new System.Drawing.Size(45, 17);
		rBFtp2.Size = size;
		this.RBFtp.TabIndex = 226;
		this.RBFtp.TabStop = true;
		this.RBFtp.Text = "FTP";
		this.RBFtp.UseVisualStyleBackColor = false;
		this.RBBD.AutoSize = true;
		this.RBBD.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBBD = this.RBBD;
		location = new System.Drawing.Point(376, 651);
		rBBD.Location = location;
		this.RBBD.Name = "RBBD";
		System.Windows.Forms.RadioButton rBBD2 = this.RBBD;
		size = new System.Drawing.Size(50, 17);
		rBBD2.Size = size;
		this.RBBD.TabIndex = 228;
		this.RBBD.TabStop = true;
		this.RBBD.Text = "B.D.";
		this.RBBD.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GBCondicion);
		this.Controls.Add(this.RBBD);
		this.Controls.Add(this.RBSW);
		this.Controls.Add(this.RBFtp);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.CHAuto);
		this.Controls.Add(this._BSubir);
		this.Controls.Add(this.LC3);
		this.Controls.Add(this.LC2);
		this.Controls.Add(this.LC1);
		this.Controls.Add(this._BBorrar);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BListar);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.GBCodBar);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BProcesar);
		this.Controls.Add(this.MSPrincipal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu22_Recepcion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Recepción de Muestras]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GBCodBar.ResumeLayout(false);
		this.GBCodBar.PerformLayout();
		this.GBCondicion.ResumeLayout(false);
		this.GBCondicion.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVCondiciones).EndInit();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVProceso).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVRecepcion).EndInit();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVMuestras).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void RecepciondeMuestras_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Recepción de Muestras]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Recepción de Muestras]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		id = MyProject.Forms.Menu00_Base.LId.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		LeerParametrizacion();
		LeerCondiciones();
		if (admin)
		{
			BCrearG.Visible = true;
			BModificarG.Visible = true;
			BEliminarG.Visible = true;
		}
		else
		{
			BCrearG.Visible = false;
			BModificarG.Visible = false;
			BEliminarG.Visible = false;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
		modo = 0;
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

	private void Recepcion_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void LeerAtributos(string atributo)
	{
		if ((Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 64, 1), "0", TextCompare: false) == 0))
		{
			TSMIPre.Enabled = false;
		}
		else
		{
			TSMIPre.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
			{
				TSMICotizaciones.Enabled = false;
			}
			else
			{
				TSMICotizaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 64, 1), "0", TextCompare: false) == 0)
			{
				TSMICertificados.Enabled = false;
			}
			else
			{
				TSMICertificados.Enabled = true;
			}
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0))
		{
			TSMIRutina.Enabled = false;
		}
		else
		{
			TSMIRutina.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
			{
				TSMICitaciones.Enabled = false;
			}
			else
			{
				TSMICitaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIToma.Enabled = false;
			}
			else
			{
				TSMIToma.Enabled = true;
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
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIConexion.Enabled = true;
			TSMIConfiguracion.Enabled = true;
			TSMIRegistro.Enabled = true;
		}
		else
		{
			TSMIConexion.Enabled = false;
			TSMIConfiguracion.Enabled = false;
			TSMIRegistro.Enabled = false;
		}
		TSMIAyuda.Enabled = true;
	}

	public void FijarColumnas()
	{
		DataGridView dGVCondiciones = DGVCondiciones;
		dGVCondiciones.Columns.Clear();
		dGVCondiciones.Columns.Add("Descripcion", "Descripcion");
		dGVCondiciones.Columns.Add("Codigo", "Codigo");
		dGVCondiciones.Columns.Add("", "");
		dGVCondiciones.Columns[0].Width = 240;
		dGVCondiciones.Columns[1].Visible = false;
		dGVCondiciones.Columns[2].Width = 20;
		dGVCondiciones = null;
		DataGridView dGVMuestras = DGVMuestras;
		dGVMuestras.Columns.Clear();
		dGVMuestras.Columns.Add("Fecha", "Fecha");
		dGVMuestras.Columns.Add("Orden", "Orden");
		dGVMuestras.Columns.Add("C. Barra", "C. Barra");
		dGVMuestras.Columns.Add("Contenido", "Contenido");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = ">";
		dataGridViewButtonColumn.HeaderText = ">";
		dGVMuestras.Columns.Add(dataGridViewButtonColumn);
		dGVMuestras.Columns[0].Width = 80;
		dGVMuestras.Columns[1].Width = 60;
		dGVMuestras.Columns[2].Width = 82;
		dGVMuestras.Columns[3].Width = 170;
		dGVMuestras.Columns[4].Width = 25;
		dGVMuestras.Columns.Add("tabla", "tabla");
		dGVMuestras.Columns.Add("interno", "interno");
		dGVMuestras.Columns.Add("linea", "linea");
		dGVMuestras.Columns.Add("", "");
		dGVMuestras.Columns[5].Visible = false;
		dGVMuestras.Columns[6].Visible = false;
		dGVMuestras.Columns[7].Visible = false;
		dGVMuestras.Columns[8].Width = 20;
		dGVMuestras = null;
		DataGridView dGVRecepcion = DGVRecepcion;
		dGVRecepcion.Columns.Clear();
		dGVRecepcion.Columns.Add("Fecha", "Fecha");
		dGVRecepcion.Columns.Add("Orden", "Orden");
		dGVRecepcion.Columns.Add("C. Barra", "C. Barra");
		dGVRecepcion.Columns.Add("Condicion", "Condicion");
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = ">";
		dataGridViewButtonColumn2.HeaderText = ">";
		dGVRecepcion.Columns.Add(dataGridViewButtonColumn2);
		dGVRecepcion.Columns[0].Width = 80;
		dGVRecepcion.Columns[1].Width = 60;
		dGVRecepcion.Columns[2].Width = 82;
		dGVRecepcion.Columns[3].Width = 170;
		dGVRecepcion.Columns[4].Width = 25;
		dGVRecepcion.Columns.Add("tabla", "tabla");
		dGVRecepcion.Columns.Add("interno", "interno");
		dGVRecepcion.Columns.Add("linea", "linea");
		dGVRecepcion.Columns.Add("", "");
		dGVRecepcion.Columns[5].Visible = false;
		dGVRecepcion.Columns[6].Visible = false;
		dGVRecepcion.Columns[7].Visible = false;
		dGVRecepcion.Columns[8].Width = 20;
		dGVRecepcion = null;
		DataGridView dGVProceso = DGVProceso;
		dGVProceso.Columns.Add("C. Barra", "C. Barra");
		dGVProceso.Columns.Add("Condicion", "Condicion");
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "-";
		dataGridViewButtonColumn3.HeaderText = "-";
		dGVProceso.Columns.Add(dataGridViewButtonColumn3);
		dGVProceso.Columns[0].Width = 100;
		dGVProceso.Columns[1].Width = 190;
		dGVProceso.Columns[2].Width = 25;
		dGVProceso.Columns.Add("tabla", "tabla");
		dGVProceso.Columns.Add("interno", "interno");
		dGVProceso.Columns.Add("linea", "linea");
		dGVProceso.Columns.Add("", "");
		dGVProceso.Columns[3].Visible = false;
		dGVProceso.Columns[4].Visible = false;
		dGVProceso.Columns[5].Visible = false;
		dGVProceso.Columns[6].Width = 20;
		dGVProceso.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVProceso = null;
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		RepararEtiquetas();
		LeerSeleccion();
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones();
		nuevo = true;
		HabilitarTextos();
		TBCodigo.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones();
		nuevo = false;
		HabilitarTextos();
		TBDesc.Text = Conversions.ToString(DGVCondiciones.Rows[DGVCondiciones.CurrentRow.Index].Cells[0].Value);
		TBCodigo.Text = Conversions.ToString(DGVCondiciones.Rows[DGVCondiciones.CurrentRow.Index].Cells[1].Value);
		TBDesc.Focus();
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVCondiciones.Rows[DGVCondiciones.CurrentRow.Index].Cells[0].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM condicionesL WHERE codigo= '", DGVCondiciones.Rows[DGVCondiciones.CurrentRow.Index].Cells[1].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerCondiciones();
		}
	}

	private void BAceptarC_Click(object sender, EventArgs e)
	{
		if (nuevo & (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (Operators.CompareString(TBDesc.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("la Condición no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBDesc.Focus();
			return;
		}
		if (nuevo & ExisteCodigo(TBCodigo.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (nuevo)
		{
			sel = "INSERT INTO condicionesL (codigo, descripcion) VALUES ('" + TBCodigo.Text + "', '" + TBDesc.Text + "')";
		}
		else
		{
			sel = "UPDATE condicionesL SET descripcion= '" + TBDesc.Text + "' WHERE codigo= '" + TBCodigo.Text + "'";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		TBCodigo.Text = "";
		TBDesc.Text = "";
		DesHabilitarTextos();
		HabilitarBotones();
		LeerCondiciones();
	}

	private void BCancelarC_Click(object sender, EventArgs e)
	{
		TBCodigo.Text = "";
		TBDesc.Text = "";
		DesHabilitarTextos();
		HabilitarBotones();
	}

	private void BProcesar_Click(object sender, EventArgs e)
	{
		modo = 1;
		GBCodBar.Enabled = true;
		GBCondicion.Enabled = true;
		BProcesar.Visible = false;
		BBorrar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
		BAplicar.Enabled = false;
		TBCodBar.Focus();
	}

	private void BBorrar_Click(object sender, EventArgs e)
	{
		DGVProceso.Rows.Clear();
		LC3.Text = DGVProceso.Rows.Count.ToString();
	}

	private void BBajar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBCondiciones.Text, "", TextCompare: false) == 0)
		{
			CBCondiciones.Text = "Recepcionado";
		}
		if (Operators.CompareString(TBCodBar.Text, "", TextCompare: false) == 0)
		{
			return;
		}
		bool flag = false;
		checked
		{
			int num = DGVMuestras.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVMuestras.Rows[num2].Cells[2].Value, TBCodBar.Text, TextCompare: false))
				{
					DGVMuestras.Rows[num2].Visible = false;
					DGVMuestras.Rows[num2].Dispose();
					LC1.Text = DGVMuestras.Rows.Count.ToString();
					DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[7].Value));
					LC3.Text = DGVProceso.Rows.Count.ToString();
					flag = true;
					break;
				}
				num2++;
			}
			if (!flag)
			{
				int num5 = DGVRecepcion.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVRecepcion.Rows[num6].Cells[2].Value, TBCodBar.Text, TextCompare: false))
					{
						DGVRecepcion.Rows[num6].Visible = false;
						DGVRecepcion.Rows[num6].Dispose();
						LC2.Text = DGVRecepcion.Rows.Count.ToString();
						DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[7].Value));
						LC3.Text = DGVProceso.Rows.Count.ToString();
						flag = true;
						break;
					}
					num6++;
				}
			}
			if (!flag)
			{
				MessageBox.Show("el código de barras " + TBCodBar.Text + " no está incluido en las muestras seleccionadas!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			TBCodBar.Text = "";
			TBCodBar.Focus();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DGVProceso.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (DGVProceso.Rows[num2].Visible)
				{
					string text = Conversions.ToString(DGVProceso.Rows[num2].Cells[3].Value);
					int interno = Conversions.ToInteger(DGVProceso.Rows[num2].Cells[4].Value);
					string text2 = Conversions.ToString(DGVProceso.Rows[num2].Cells[5].Value);
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						string text3 = Conversions.ToString(DGVProceso.Rows[num2].Cells[0].Value);
						string text4 = Conversions.ToString(DGVProceso.Rows[num2].Cells[1].Value);
						text3 = Strings.Left(text3 + "          ", 10);
						text3 = text3 + " " + text4;
						int length = text2.Length;
						int num5 = 1;
						while (true)
						{
							int num6 = num5;
							num4 = length;
							if (num6 > num4)
							{
								break;
							}
							int linea = Conversions.ToInteger(Strings.Mid(text2, num5, 2));
							GrabarLogPeticiones(text, interno, linea, "", "Recepción de Muestra", text3);
							ActualizarCondicion(linea, "", interno, text, text4);
							if (CHAcR.Checked)
							{
								AgregarComentario(text, interno, linea, text4);
							}
							num5 += 2;
						}
					}
				}
				num2++;
			}
			modo = 0;
			GBCodBar.Enabled = false;
			GBCondicion.Enabled = false;
			BProcesar.Visible = true;
			BBorrar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			BAplicar.Enabled = true;
			TBCodBar.Text = "";
			LeerSeleccion();
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		modo = 0;
		GBCodBar.Enabled = false;
		GBCondicion.Enabled = false;
		BProcesar.Visible = true;
		BBorrar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		BAplicar.Enabled = true;
		TBCodBar.Text = "";
	}

	private void BListar_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Opción en preparación!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BSubir_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("enviar a servidor web muestras rechazadas?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			if (RBFtp.Checked)
			{
				SubirRechazosFtp();
			}
			if (RBSW.Checked)
			{
				SubirRechazosSw();
			}
			if (RBBD.Checked)
			{
				SubirRechazosBd();
			}
		}
	}

	private void CHNoR_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerSeleccion();
			if (CHNoR.Checked)
			{
				BSubir.Enabled = true;
				CHAuto.Visible = true;
				RBBD.Visible = true;
				RBFtp.Visible = true;
				RBSW.Visible = true;
			}
			else
			{
				BSubir.Enabled = false;
				CHAuto.Visible = false;
				RBBD.Visible = false;
				RBFtp.Visible = false;
				RBSW.Visible = false;
			}
		}
	}

	private void DGVMuestras_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (modo != 0 && e.ColumnIndex == 4)
		{
			TBCodBar.Text = Conversions.ToString(DGVMuestras.Rows[e.RowIndex].Cells[2].Value);
			if (Operators.CompareString(CBCondiciones.Text, "", TextCompare: false) != 0)
			{
				DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[e.RowIndex].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[e.RowIndex].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[e.RowIndex].Cells[7].Value));
				LC3.Text = DGVProceso.Rows.Count.ToString();
				DGVMuestras.Rows[e.RowIndex].Visible = false;
				DGVMuestras.Rows[e.RowIndex].Dispose();
				LC1.Text = DGVMuestras.Rows.Count.ToString();
				DGVProceso.CurrentCell = DGVProceso.Rows[checked(DGVProceso.RowCount - 1)].Cells[0];
				TBCodBar.Text = "";
			}
			TBCodBar.Focus();
		}
	}

	private void DGVRecepcion_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (modo != 0 && e.ColumnIndex == 4)
		{
			TBCodBar.Text = Conversions.ToString(DGVRecepcion.Rows[e.RowIndex].Cells[2].Value);
			if (Operators.CompareString(CBCondiciones.Text, "", TextCompare: false) != 0)
			{
				DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[e.RowIndex].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[e.RowIndex].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[e.RowIndex].Cells[7].Value));
				LC3.Text = DGVProceso.Rows.Count.ToString();
				DGVRecepcion.Rows[e.RowIndex].Visible = false;
				DGVRecepcion.Rows[e.RowIndex].Dispose();
				LC2.Text = DGVRecepcion.Rows.Count.ToString();
				DGVProceso.CurrentCell = DGVProceso.Rows[checked(DGVProceso.RowCount - 1)].Cells[0];
				TBCodBar.Text = "";
			}
			TBCodBar.Focus();
		}
	}

	private void DGVProceso_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (modo != 0 && e.ColumnIndex == 2)
		{
			DGVProceso.Rows[e.RowIndex].Visible = false;
			DGVProceso.Rows[e.RowIndex].Dispose();
			LC3.Text = DGVProceso.Rows.Count.ToString();
			TBCodBar.Focus();
		}
	}

	private void CBElemento1_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBEle1.Checked = true;
		}
	}

	private void CBElemento1G_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBEle1G.Checked = true;
		}
	}

	private void CBCondiciones_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso & GBCodBar.Enabled)
		{
			TBCodBar.Focus();
		}
	}

	private void TBCodBar_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(CBCondiciones.Text, "", TextCompare: false) == 0)
		{
			CBCondiciones.Text = "Recepcionado";
		}
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) != 0)
		{
			return;
		}
		bool flag = false;
		checked
		{
			int num = DGVMuestras.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVMuestras.Rows[num2].Cells[2].Value, TBCodBar.Text, TextCompare: false))
				{
					DGVMuestras.Rows[num2].Visible = false;
					DGVMuestras.Rows[num2].Dispose();
					LC1.Text = DGVMuestras.Rows.Count.ToString();
					DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVMuestras.Rows[num2].Cells[7].Value));
					LC3.Text = DGVProceso.Rows.Count.ToString();
					DGVProceso.CurrentCell = DGVProceso.Rows[DGVProceso.RowCount - 1].Cells[0];
					flag = true;
					break;
				}
				num2++;
			}
			if (!flag)
			{
				int num5 = DGVRecepcion.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVRecepcion.Rows[num6].Cells[2].Value, TBCodBar.Text, TextCompare: false))
					{
						DGVRecepcion.Rows[num6].Visible = false;
						DGVRecepcion.Rows[num6].Dispose();
						LC2.Text = DGVRecepcion.Rows.Count.ToString();
						DGVProceso.Rows.Add(TBCodBar.Text, CBCondiciones.Text, "-", RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[5].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[6].Value), RuntimeHelpers.GetObjectValue(DGVRecepcion.Rows[num6].Cells[7].Value));
						LC3.Text = DGVProceso.Rows.Count.ToString();
						DGVProceso.CurrentCell = DGVProceso.Rows[DGVProceso.RowCount - 1].Cells[0];
						flag = true;
						break;
					}
					num6++;
				}
			}
			if (!flag)
			{
				MessageBox.Show("el código de barras " + TBCodBar.Text + " no está incluido en las muestras seleccionadas!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			TBCodBar.Text = "";
			TBCodBar.Focus();
		}
	}

	public void ProcesarWeb()
	{
		proceso = true;
		CHNoR.Checked = true;
		string value = DateTime.Now.Day.ToString("00") + "." + DateTime.Now.Month.ToString("00") + "." + DateTime.Now.Year;
		DTPFecha.Value = Conversions.ToDate(value);
		RBAlcTod.Checked = true;
		LeerSeleccion();
		if (RBFtp.Checked)
		{
			SubirRechazosFtp();
		}
		if (RBSW.Checked)
		{
			SubirRechazosSw(auto: true);
		}
		if (RBBD.Checked)
		{
			SubirRechazosBd();
		}
		proceso = false;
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
				numeracion = oleDbDataReader["numeracion"].ToString();
				ncorrel = oleDbDataReader["orden"].ToString();
				frecuencia4 = Strings.Mid(oleDbDataReader["frecuencias"].ToString(), 16, 5);
				string[] array = oleDbDataReader["bdweb"].ToString().Split(';');
				if (Operators.CompareString(array[0], "", TextCompare: false) != 0)
				{
					servidorweb = "Provider=SQLOLEDB;data source=" + array[0] + "; initial catalog=" + array[1] + "; user id=" + array[2] + "; password=" + array[3] + ";";
				}
				string[] array2 = oleDbDataReader["ftpweb"].ToString().Split(';');
				if (Operators.CompareString(array2[0], "", TextCompare: false) != 0)
				{
					ipftp = array2[0];
					subdominioftp = array2[1];
					usuarioftp = array2[2];
					claveftp = array2[3];
				}
				if (Conversions.ToInteger(oleDbDataReader["volumen"]) == 0)
				{
					volumen = false;
				}
				else
				{
					volumen = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["volumen"]) == 2)
				{
					dual = true;
				}
				else
				{
					dual = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["web"]) == 1)
				{
					webok = true;
				}
				else
				{
					webok = false;
				}
				contenido = Conversions.ToInteger(oleDbDataReader["contenido"]);
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + TSSLEstacion.Text + "' AND red= 1", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				string str = oleDbDataReader2["comportamiento"].ToString();
				CHAuto.Enabled = true;
				RBFtp.Enabled = false;
				RBSW.Enabled = false;
				if (Operators.CompareString(Strings.Mid(perfil, 24, 1), "1", TextCompare: false) == 0)
				{
					if (webok)
					{
						RBFtp.Enabled = true;
						RBBD.Enabled = true;
					}
					RBSW.Enabled = true;
					if (Operators.CompareString(Strings.Mid(str, 4, 1), "1", TextCompare: false) == 0)
					{
						CHAuto.Checked = true;
					}
					if ((Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0) & webok)
					{
						RBBD.Checked = true;
					}
					if ((Operators.CompareString(Strings.Mid(str, 5, 1), "2", TextCompare: false) == 0) & webok)
					{
						RBFtp.Checked = true;
					}
					if (Operators.CompareString(Strings.Mid(str, 5, 1), "3", TextCompare: false) == 0)
					{
						RBSW.Checked = true;
					}
				}
			}
		}
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 1", oleDbConnection3);
		using (oleDbConnection3)
		{
			oleDbConnection3.Open();
			OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
			if (oleDbDataReader3.HasRows)
			{
				oleDbDataReader3.Read();
				RBEle1.Text = oleDbDataReader3["nombre"].ToString();
			}
		}
		CBElemento1.Items.Clear();
		OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM elementos1L ORDER BY nombre", oleDbConnection4);
		using (oleDbConnection4)
		{
			oleDbConnection4.Open();
			OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
			if (oleDbDataReader4.HasRows)
			{
				while (oleDbDataReader4.Read())
				{
					CBElemento1.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
			}
		}
		CBElemento1G.Items.Clear();
		OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM agrupacionesL WHERE numero= 1 ORDER BY nombre", oleDbConnection5);
		using (oleDbConnection5)
		{
			oleDbConnection5.Open();
			OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
			if (oleDbDataReader5.HasRows)
			{
				while (oleDbDataReader5.Read())
				{
					CBElemento1G.Items.Add(oleDbDataReader5["nombre"].ToString());
				}
			}
		}
	}

	public void LeerCondiciones()
	{
		DGVCondiciones.Rows.Clear();
		CBCondiciones.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM condicionesL ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVCondiciones.Rows.Add(oleDbDataReader["descripcion"].ToString(), oleDbDataReader["codigo"].ToString());
					CBCondiciones.Items.Add(oleDbDataReader["descripcion"].ToString());
				}
			}
		}
	}

	public void LeerSeleccion()
	{
		string proc = Class4.CodigoDe("E1", CBElemento1.Text);
		string agrup = "";
		if (RBEle1G.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE numero= 1 AND nombre= '" + CBElemento1G.Text + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					agrup = oleDbDataReader["contenido"].ToString();
				}
			}
		}
		DGVMuestras.Rows.Clear();
		DGVRecepcion.Rows.Clear();
		DGVProceso.Rows.Clear();
		LC3.Text = DGVProceso.Rows.Count.ToString();
		string text = DTPFecha.Value.Year.ToString();
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(DTPFecha.Value.Day) + " AND mm= " + Conversions.ToString(DTPFecha.Value.Month) + " AND aa= " + Conversions.ToString(DTPFecha.Value.Year) + " ORDER BY unico", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					int num2 = default;
					string[] array2 = default;
					string[] array3 = default;
					string[] array4 = default;
					string[] array5 = default;
					while (oleDbDataReader2.Read())
					{
						string text2 = oleDbDataReader2["tabla"].ToString();
						int num = Conversions.ToInteger(oleDbDataReader2["unico"]);
						bool flag = false;
						if (RBAlcTod.Checked)
						{
							flag = true;
						}
						if (RBEle1.Checked && EsProc(num, text2, proc))
						{
							flag = true;
						}
						if (RBEle1G.Checked && EsAgrup(num, text2, agrup))
						{
							flag = true;
						}
						if (!flag)
						{
							continue;
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT linea, examen, etiquetas FROM peticionesL" + text2 + " WHERE unico= " + Conversions.ToString(num) + " AND (estado<> 'Validado' AND estado<> 'Eliminado') ORDER BY linea", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (!oleDbDataReader3.HasRows)
							{
								continue;
							}
							string[] array = new string[25];
							string text3 = Conversions.ToInteger(oleDbDataReader2["dd"]).ToString("00") + "." + Conversions.ToInteger(oleDbDataReader2["mm"]).ToString("00") + "." + oleDbDataReader2["aa"].ToString();
							switch (ncorrel)
							{
							case "diario":
								num2 = Conversions.ToInteger(oleDbDataReader2["diario"]);
								break;
							case "mensual":
								num2 = Conversions.ToInteger(oleDbDataReader2["mensual"]);
								break;
							case "anual":
								num2 = Conversions.ToInteger(oleDbDataReader2["anual"]);
								break;
							case "unico":
								num2 = Conversions.ToInteger(oleDbDataReader2["interno"]);
								break;
							case "gdiario":
								num2 = Conversions.ToInteger(oleDbDataReader2["gdiario"]);
								break;
							case "gmensual":
								num2 = Conversions.ToInteger(oleDbDataReader2["gmensual"]);
								break;
							case "ganual":
								num2 = Conversions.ToInteger(oleDbDataReader2["ganual"]);
								break;
							case "gunico":
								num2 = Conversions.ToInteger(oleDbDataReader2["gunico"]);
								break;
							}
							int num3 = 0;
							array2 = (string[])Utils.CopyArray(array2, new string[1]);
							array3 = (string[])Utils.CopyArray(array3, new string[1]);
							array4 = (string[])Utils.CopyArray(array4, new string[1]);
							array5 = (string[])Utils.CopyArray(array5, new string[1]);
							array2[0] = "";
							array3[0] = "";
							array4[0] = "";
							array5[0] = "";
							while (oleDbDataReader3.Read())
							{
								int linea = Conversions.ToInteger(oleDbDataReader3["linea"]);
								if (!EsRecepcionable(oleDbDataReader3["examen"].ToString()))
								{
									continue;
								}
								string[] array6 = new string[5];
								string str = oleDbDataReader3["etiquetas"].ToString();
								array6[0] = Strings.Mid(str, 1, 10).Trim();
								array6[1] = Strings.Mid(str, 13, 10).Trim();
								array6[2] = Strings.Mid(str, 25, 10).Trim();
								array6[3] = Strings.Mid(str, 37, 10).Trim();
								array6[4] = Strings.Mid(str, 49, 10).Trim();
								int num4 = 0;
								while (Operators.CompareString(array6[num4], "", TextCompare: false) != 0)
								{
									int num5 = Array.IndexOf(array2, array6[num4]);
									if (num5 == -1)
									{
										num3++;
										array2 = (string[])Utils.CopyArray(array2, new string[num3 + 1]);
										array3 = (string[])Utils.CopyArray(array3, new string[num3 + 1]);
										array4 = (string[])Utils.CopyArray(array4, new string[num3 + 1]);
										array5 = (string[])Utils.CopyArray(array5, new string[num3 + 1]);
										array2[num3] = array6[num4];
										array3[num3] = linea.ToString("00");
										array4[num3] = RecepcionDe(text2, num, linea, array6[num4], compacto: false);
										string categoria = Strings.Left(array6[num4], 2);
										array5[num3] = DescripcionDe(categoria);
										num5 = num3;
									}
									else
									{
										string[] array7 = array3;
										int num6 = num5;
										array7[num6] = array3[num6] + linea.ToString("00");
									}
									num4++;
									int num7 = num4;
									int num8 = 4;
									if (num7 > num8)
									{
										break;
									}
								}
							}
							int num9 = num3;
							int num10 = 1;
							while (true)
							{
								int num11 = num10;
								int num8 = num9;
								if (num11 > num8)
								{
									break;
								}
								if ((Operators.CompareString(array4[num10], "", TextCompare: false) == 0) | (Operators.CompareString(array4[num10], "Ingresado", TextCompare: false) == 0))
								{
									DGVMuestras.Rows.Add(text3, num2, array2[num10], array5[num10], ">", text2, num, array3[num10]);
								}
								else if (CHNoR.Checked)
								{
									if (Operators.CompareString(Strings.Mid(array4[num10], 1, 12), "Recepcionado", TextCompare: false) != 0)
									{
										DGVRecepcion.Rows.Add(text3, num2, array2[num10], array4[num10], ">", text2, num, array3[num10]);
									}
								}
								else
								{
									DGVRecepcion.Rows.Add(text3, num2, array2[num10], array4[num10], ">", text2, num, array3[num10]);
								}
								num10++;
							}
						}
					}
				}
			}
			LC1.Text = DGVMuestras.Rows.Count.ToString();
			LC2.Text = DGVRecepcion.Rows.Count.ToString();
			int num12 = 0;
			int num13 = 0;
			int num14 = DGVMuestras.Rows.Count - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num8 = num14;
				if (num16 > num8)
				{
					break;
				}
				int num17 = Conversions.ToInteger(DGVMuestras.Rows[num15].Cells[6].Value);
				if (num12 != num17)
				{
					num12 = num17;
					num13++;
					if (num13 == 6)
					{
						num13 = 1;
					}
				}
				switch (num13)
				{
				case 1:
					DGVMuestras.Rows[num15].DefaultCellStyle.BackColor = Color.AliceBlue;
					break;
				case 2:
					DGVMuestras.Rows[num15].DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
					break;
				case 3:
					DGVMuestras.Rows[num15].DefaultCellStyle.BackColor = Color.OldLace;
					break;
				case 4:
					DGVMuestras.Rows[num15].DefaultCellStyle.BackColor = Color.Honeydew;
					break;
				case 5:
					DGVMuestras.Rows[num15].DefaultCellStyle.BackColor = Color.AntiqueWhite;
					break;
				}
				num15++;
			}
			num12 = 0;
			num13 = 0;
			int num18 = DGVRecepcion.Rows.Count - 1;
			int num19 = 0;
			while (true)
			{
				int num20 = num19;
				int num8 = num18;
				if (num20 > num8)
				{
					break;
				}
				int num21 = Conversions.ToInteger(DGVRecepcion.Rows[num19].Cells[6].Value);
				if (num12 != num21)
				{
					num12 = num21;
					num13++;
					if (num13 == 6)
					{
						num13 = 1;
					}
				}
				switch (num13)
				{
				case 1:
					DGVRecepcion.Rows[num19].DefaultCellStyle.BackColor = Color.AliceBlue;
					break;
				case 2:
					DGVRecepcion.Rows[num19].DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
					break;
				case 3:
					DGVRecepcion.Rows[num19].DefaultCellStyle.BackColor = Color.OldLace;
					break;
				case 4:
					DGVRecepcion.Rows[num19].DefaultCellStyle.BackColor = Color.Honeydew;
					break;
				case 5:
					DGVRecepcion.Rows[num19].DefaultCellStyle.BackColor = Color.AntiqueWhite;
					break;
				}
				num19++;
			}
		}
	}

	public void RepararEtiquetas()
	{
		int conjunto = 1;
		int dig = DigitosDe(conjunto);
		string proc = Class4.CodigoDe("E1", CBElemento1.Text);
		string agrup = "";
		if (RBEle1G.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE numero= 1 AND nombre= '" + CBElemento1G.Text + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					agrup = oleDbDataReader["contenido"].ToString();
				}
			}
		}
		string text = DTPFecha.Value.Day.ToString();
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(DTPFecha.Value.Day) + " AND mm= " + Conversions.ToString(DTPFecha.Value.Month) + " AND aa= " + Conversions.ToString(DTPFecha.Value.Year) + " ORDER BY unico", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (!oleDbDataReader2.HasRows)
			{
				return;
			}
			int folio = default;
			while (oleDbDataReader2.Read())
			{
				string tabla = oleDbDataReader2["tabla"].ToString();
				int interno = Conversions.ToInteger(oleDbDataReader2["unico"]);
				bool flag = false;
				if (RBAlcTod.Checked)
				{
					flag = true;
				}
				if (RBEle1.Checked && EsProc(interno, tabla, proc))
				{
					flag = true;
				}
				if (RBEle1G.Checked && EsAgrup(interno, tabla, agrup))
				{
					flag = true;
				}
				if (flag)
				{
					switch (ncorrel)
					{
					case "diario":
						folio = Conversions.ToInteger(oleDbDataReader2["diario"]);
						break;
					case "mensual":
						folio = Conversions.ToInteger(oleDbDataReader2["mensual"]);
						break;
					case "anual":
						folio = Conversions.ToInteger(oleDbDataReader2["anual"]);
						break;
					case "unico":
						folio = Conversions.ToInteger(oleDbDataReader2["interno"]);
						break;
					case "gdiario":
						folio = Conversions.ToInteger(oleDbDataReader2["gdiario"]);
						break;
					case "gmensual":
						folio = Conversions.ToInteger(oleDbDataReader2["gmensual"]);
						break;
					case "ganual":
						folio = Conversions.ToInteger(oleDbDataReader2["ganual"]);
						break;
					case "gunico":
						folio = Conversions.ToInteger(oleDbDataReader2["gunico"]);
						break;
					}
					GenerarEtiquetas(tabla, interno, folio, dig, nuevo: true);
				}
			}
		}
	}

	public void GenerarEtiquetas(string tabla, int interno, int folio, int dig, bool nuevo, int linea = 0)
	{
		checked
		{
			try
			{
				string[] array = new string[11];
				object[] array2 = new object[16];
				int num = 0;
				string cmdText = ((linea != 0) ? ("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea) + " AND estado<> 'Eliminado'") : ("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND estado<> 'Eliminado'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						return;
					}
					string barra = default;
					string fecha = default;
					string barra2 = default;
					string barra3 = default;
					string barra4 = default;
					while (oleDbDataReader.Read())
					{
						string text = oleDbDataReader["examen"].ToString();
						int linea2 = Conversions.ToInteger(oleDbDataReader["linea"]);
						bool flag = false;
						BorrarEtiquetas(tabla, interno, linea2);
						string text2 = CategoriaDe(text);
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							bool flag2 = true;
							int num2 = 0;
							int num3;
							int num4;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(array2[num2], text2, TextCompare: false))
								{
									flag2 = false;
									break;
								}
								num2++;
								num3 = num2;
								num4 = 14;
							}
							while (num3 <= num4);
							if (flag2)
							{
								array2[num] = text2;
								num++;
								if (contenido == 0)
								{
									barra = text2 + Strings.Right("0000000000000000" + folio, dig - 2);
								}
								if (contenido == 1)
								{
									if (dig - 2 == 6)
									{
										barra = text2 + interno.ToString("000000");
									}
									if (dig - 2 == 8)
									{
										barra = text2 + interno.ToString("00000000");
									}
								}
								if (contenido == 2)
								{
									barra = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
								}
								GrabarEtiqueta(tabla, interno, linea2, barra);
								flag = true;
							}
							else
							{
								if (contenido == 0)
								{
									barra2 = text2 + Strings.Right("0000000000000000" + folio, dig - 2);
								}
								if (contenido == 1)
								{
									if (dig - 2 == 6)
									{
										barra2 = text2 + interno.ToString("000000");
									}
									if (dig - 2 == 8)
									{
										barra2 = text2 + interno.ToString("00000000");
									}
								}
								if (contenido == 2)
								{
									barra2 = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
								}
								GrabarEtiqueta(tabla, interno, linea2, barra2);
							}
						}
						if (flag)
						{
							continue;
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND tipo= 'Prestación'", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								continue;
							}
							while (oleDbDataReader2.Read())
							{
								text2 = CategoriaDe(oleDbDataReader2["texto1"].ToString());
								if (Operators.CompareString(text2, "", TextCompare: false) == 0)
								{
									continue;
								}
								bool flag3 = true;
								int num5 = 0;
								int num6;
								int num4;
								do
								{
									if (Operators.ConditionalCompareObjectEqual(array2[num5], text2, TextCompare: false))
									{
										flag3 = false;
										break;
									}
									num5++;
									num6 = num5;
									num4 = 14;
								}
								while (num6 <= num4);
								if (flag3)
								{
									array2[num] = text2;
									num++;
									if (contenido == 0)
									{
										barra3 = text2 + Strings.Right("0000000000000000" + folio, dig - 2);
									}
									if (contenido == 1)
									{
										if (dig - 2 == 6)
										{
											barra3 = text2 + interno.ToString("000000");
										}
										if (dig - 2 == 8)
										{
											barra3 = text2 + interno.ToString("00000000");
										}
									}
									if (contenido == 2)
									{
										barra3 = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
									}
									GrabarEtiqueta(tabla, interno, linea2, barra3);
									continue;
								}
								if (contenido == 0)
								{
									barra4 = text2 + Strings.Right("0000000000000000" + folio, dig - 2);
								}
								if (contenido == 1)
								{
									if (dig - 2 == 6)
									{
										barra4 = text2 + interno.ToString("000000");
									}
									if (dig - 2 == 8)
									{
										barra4 = text2 + interno.ToString("00000000");
									}
								}
								if (contenido == 2)
								{
									barra4 = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
								}
								GrabarEtiqueta(tabla, interno, linea2, barra4);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Reparar Generación de Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GrabarEtiqueta(string tabla, int interno, int linea, string barra)
	{
		try
		{
			bool flag = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					string[] array = new string[5];
					string str = oleDbDataReader["etiquetas"].ToString();
					array[0] = Strings.Mid(str, 1, 10).Trim();
					array[1] = Strings.Mid(str, 13, 10).Trim();
					array[2] = Strings.Mid(str, 25, 10).Trim();
					array[3] = Strings.Mid(str, 37, 10).Trim();
					array[4] = Strings.Mid(str, 49, 10).Trim();
					if ((Operators.CompareString(array[0], barra, TextCompare: false) == 0) | (Operators.CompareString(array[1], barra, TextCompare: false) == 0) | (Operators.CompareString(array[2], barra, TextCompare: false) == 0) | (Operators.CompareString(array[3], barra, TextCompare: false) == 0) | (Operators.CompareString(array[4], barra, TextCompare: false) == 0))
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				barra = Strings.Left(barra + "            ", 12);
				string cmdText = "UPDATE peticionesL" + tabla + " SET etiquetas= etiquetas + '" + barra + "' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea);
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void BorrarEtiquetas(string tabla, int interno, int linea)
	{
		string cmdText = "UPDATE peticionesL" + tabla + " SET etiquetas= '' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	public void GenerarEstados(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea, etiquetas FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND recepcion= ''", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			while (oleDbDataReader.Read())
			{
				string sDest = oleDbDataReader["etiquetas"].ToString();
				int num = Conversions.ToInteger(oleDbDataReader["linea"]);
				int num2 = 0;
				num2 = checked((int)Math.Round((double)sDest.Length / 12.0));
				if (num2 <= 0)
				{
					continue;
				}
				string[] array = new string[5];
				string[] array2 = new string[5];
				array[0] = Strings.Mid(sDest, 1, 10).Trim();
				array2[0] = "P";
				array[1] = Strings.Mid(sDest, 13, 10).Trim();
				array2[1] = "P";
				array[2] = Strings.Mid(sDest, 25, 10).Trim();
				array2[2] = "P";
				array[3] = Strings.Mid(sDest, 37, 10).Trim();
				array2[3] = "P";
				array[4] = Strings.Mid(sDest, 49, 10).Trim();
				array2[4] = "P";
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM logsL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(num) + " AND accion= 'Recepción de Muestra'", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							string left = Strings.Mid(oleDbDataReader["detalle"].ToString(), 1, 10).Trim();
							string str = Strings.Mid(oleDbDataReader["detalle"].ToString(), 12);
							str = ((Operators.CompareString(Strings.Mid(str, 1, 12), "Recepcionado", TextCompare: false) != 0) ? "X" : "R");
							if (Operators.CompareString(left, array[0], TextCompare: false) == 0)
							{
								array2[0] = str;
							}
							else if (Operators.CompareString(left, array[1], TextCompare: false) == 0)
							{
								array2[1] = str;
							}
							else if (Operators.CompareString(left, array[2], TextCompare: false) == 0)
							{
								array2[2] = str;
							}
							else if (Operators.CompareString(left, array[3], TextCompare: false) == 0)
							{
								array2[3] = str;
							}
							else if (Operators.CompareString(left, array[4], TextCompare: false) == 0)
							{
								array2[4] = str;
							}
						}
					}
				}
				switch (num2)
				{
				case 1:
					StringType.MidStmtStr(ref sDest, 11, 1, array2[0]);
					break;
				case 2:
					StringType.MidStmtStr(ref sDest, 11, 1, array2[0]);
					StringType.MidStmtStr(ref sDest, 23, 1, array2[1]);
					break;
				case 3:
					StringType.MidStmtStr(ref sDest, 11, 1, array2[0]);
					StringType.MidStmtStr(ref sDest, 23, 1, array2[1]);
					StringType.MidStmtStr(ref sDest, 35, 1, array2[2]);
					break;
				case 4:
					StringType.MidStmtStr(ref sDest, 11, 1, array2[0]);
					StringType.MidStmtStr(ref sDest, 23, 1, array2[1]);
					StringType.MidStmtStr(ref sDest, 35, 1, array2[2]);
					StringType.MidStmtStr(ref sDest, 47, 1, array2[3]);
					break;
				}
				string cmdText = "UPDATE peticionesL" + tabla + " SET etiquetas= '" + sDest + "' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(num);
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection2);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			}
			oleDbConnection2.Close();
		}
	}

	public void GrabarLogPeticiones(string tabla, int interno, int linea, string codigo, string contenido, string detalle)
	{
		try
		{
			string text = Class4.CodigoDeUsuario(TSSLUsuario.Text);
			contenido = Strings.Left(contenido, 100);
			detalle = Strings.Left(detalle, 250);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text2 = "INSERT INTO logsL" + tabla + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			text2 = text2 + "VALUES ('" + Strings.Format(DateAndTime.Now.Year) + Strings.Format(DateAndTime.Now.Month, "00") + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + "', '" + contenido + "', '" + detalle + "', " + Conversions.ToString(interno) + ", " + Conversions.ToString(linea) + ", '" + text + "', '" + TSSLEstacion.Text + "', '" + version + "', " + Conversions.ToString(SgteSec(interno, tabla, linea)) + ")";
			OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Histórico", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void ActualizarCondicion(int linea, string codigo, int interno, string tabla, string actual)
	{
		try
		{
			string text = ((Operators.CompareString(Strings.Left(actual, 12), "Recepcionado", TextCompare: false) != 0) ? "Rechazado" : "Recepcionado");
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT estado, condicion, etiquetas FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				oleDbDataReader.Read();
				string text2 = oleDbDataReader["etiquetas"].ToString();
				int num = checked((int)Math.Round((double)text2.Length / 10.0));
				if (num > 1)
				{
					string[] array = new string[5];
					string[] array2 = new string[5];
					array[0] = Strings.Mid(text2, 1, 10).Trim();
					array[1] = Strings.Mid(text2, 13, 10).Trim();
					array[2] = Strings.Mid(text2, 25, 10).Trim();
					array[3] = Strings.Mid(text2, 37, 10).Trim();
					array[4] = Strings.Mid(text2, 49, 10).Trim();
					if (Operators.CompareString(array[0], "", TextCompare: false) != 0)
					{
						array2[0] = RecepcionDe(tabla, interno, linea, array[0], compacto: true);
					}
					if (Operators.CompareString(array[1], "", TextCompare: false) != 0)
					{
						array2[1] = RecepcionDe(tabla, interno, linea, array[1], compacto: true);
					}
					if (Operators.CompareString(array[2], "", TextCompare: false) != 0)
					{
						array2[2] = RecepcionDe(tabla, interno, linea, array[2], compacto: true);
					}
					if (Operators.CompareString(array[3], "", TextCompare: false) != 0)
					{
						array2[3] = RecepcionDe(tabla, interno, linea, array[3], compacto: true);
					}
					if (Operators.CompareString(array[4], "", TextCompare: false) != 0)
					{
						array2[4] = RecepcionDe(tabla, interno, linea, array[4], compacto: true);
					}
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					if ((Operators.CompareString(array2[0], "R", TextCompare: false) == 0) | (Operators.CompareString(array2[1], "R", TextCompare: false) == 0) | (Operators.CompareString(array2[2], "R", TextCompare: false) == 0) | (Operators.CompareString(array2[3], "R", TextCompare: false) == 0) | (Operators.CompareString(array2[4], "R", TextCompare: false) == 0))
					{
						flag = true;
					}
					if ((Operators.CompareString(array2[0], "X", TextCompare: false) == 0) | (Operators.CompareString(array2[1], "X", TextCompare: false) == 0) | (Operators.CompareString(array2[2], "X", TextCompare: false) == 0) | (Operators.CompareString(array2[3], "X", TextCompare: false) == 0) | (Operators.CompareString(array2[4], "X", TextCompare: false) == 0))
					{
						flag2 = true;
					}
					if ((Operators.CompareString(array2[0], "I", TextCompare: false) == 0) | (Operators.CompareString(array2[1], "I", TextCompare: false) == 0) | (Operators.CompareString(array2[2], "I", TextCompare: false) == 0) | (Operators.CompareString(array2[3], "I", TextCompare: false) == 0) | (Operators.CompareString(array2[4], "I", TextCompare: false) == 0))
					{
						flag3 = true;
					}
					if (flag3 & flag)
					{
						text = "Intermedio";
					}
					if (flag3 & flag2)
					{
						text = "Intermedio";
					}
					if (flag & flag2)
					{
						text = "Intermedio";
					}
					if (flag & !flag2 & !flag3)
					{
						text = "Recepcionado";
					}
					if (flag2 & !flag & !flag3)
					{
						text = "Rechazado";
					}
				}
				if ((Operators.CompareString(oleDbDataReader["estado"].ToString(), "Validado", TextCompare: false) != 0) & (Operators.CompareString(oleDbDataReader["estado"].ToString(), "Revisado", TextCompare: false) != 0))
				{
					string cmdText = "UPDATE peticionesL" + tabla + " SET estado= '" + text + "', condicion= '" + text + "' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					string sInsert = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
					string sDest = Fh3dDe(tabla, interno);
					StringType.MidStmtStr(ref sDest, 17, 12, sInsert);
					cmdText = "UPDATE ordenesL" + tabla + " SET fh3d= '" + sDest + "' WHERE unico= " + Conversions.ToString(interno);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Actualizar Condición", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void AgregarComentario(string tabla, int interno, int linea, string condicion)
	{
		if (Operators.CompareString(Strings.Left(condicion, 12), "Recepcionado", TextCompare: false) == 0)
		{
			return;
		}
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT examen FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT seccion FROM examenesdefL WHERE codigo= '" + oleDbDataReader["examen"].ToString() + "'", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						oleDbDataReader2.Read();
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE seccion= '" + oleDbDataReader2["seccion"].ToString() + "' AND tipo= 'R'", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader3.HasRows)
							{
								oleDbDataReader3.Read();
								text = oleDbDataReader3["codigo"].ToString();
							}
						}
					}
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			int num = 1;
			string text2 = "1|P|" + Strings.Left(text + "               ", 15) + "|" + condicion + "|||||| |";
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			string text3 = "INSERT INTO peticionesL" + tabla + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, resultado1, registro, etiquetas, condicion) ";
			text3 = text3 + "VALUES (" + Conversions.ToString(interno) + ", " + Conversions.ToString(SgteLinea(tabla, interno)) + ", '" + text + "', '', '0', 'Digitado', 0, 0, 0, 0, '', '', '', '', 0, " + num + ", '" + text2 + "', '', '')";
			OleDbCommand oleDbCommand4 = new OleDbCommand(text3, oleDbConnection4);
			oleDbConnection4.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
			oleDbConnection4.Close();
			GrabarLogPeticiones(tabla, interno, linea, text, "Ingreso de Examen/Comentario", "");
		}
	}

	public void SubirRechazosBd()
	{
		if (DGVRecepcion.Rows.Count <= 0)
		{
			return;
		}
		BSubir.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
		oleDbConnection.Open();
		checked
		{
			int num = DGVRecepcion.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = Class4.FAbsoluta(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[0].Value));
				int num6 = Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[1].Value);
				int codigo = PacienteDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				string text = CedulaDe(codigo);
				string text2 = NombreDe(codigo);
				string text3 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[2].Value);
				string categoria = Strings.Left(text3, 2);
				text3 = "Tubo " + text3 + " " + DescripcionDe(categoria);
				string text4 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[3].Value);
				string text5 = ProcedenciaDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				if (!ExisteRechazoDe(num5, num6, text3))
				{
					sel = "INSERT INTO rechazosL (fecha, orden, cedula, paciente, detalle, condicion, procedencia) VALUES (";
					sel = sel + Conversions.ToString(num5) + ", " + Conversions.ToString(num6) + ", '" + text + "', '" + text2 + "', '" + text3 + "', '" + text4 + "', '" + text5 + "')";
				}
				else
				{
					sel = "UPDATE rechazosL SET condicion= '" + text4 + "' WHERE fecha= " + Conversions.ToString(num5) + " AND orden= " + Conversions.ToString(num6) + " AND detalle= '" + text3 + "'";
				}
				OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num2++;
			}
			oleDbConnection.Close();
			BSubir.Enabled = true;
		}
	}

	public void SubirRechazosFtp()
	{
		if (DGVRecepcion.Rows.Count <= 0)
		{
			return;
		}
		BSubir.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "C:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "C:\\neolab2.0\\data\\";
		}
		checked
		{
			string text2 = DTPFecha.Value.Day.ToString("00") + DTPFecha.Value.Month.ToString("00") + (DTPFecha.Value.Year - 2000).ToString("00");
			string text3 = "Rechazos(" + text2 + ").lab";
			StreamWriter streamWriter = new StreamWriter(text + text3);
			int num = DGVRecepcion.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text4 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[0].Value);
				string text5 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[1].Value);
				int codigo = PacienteDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				string text6 = CedulaDe(codigo);
				string text7 = NombreDe(codigo);
				string text8 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[2].Value);
				string categoria = Strings.Left(text8, 2);
				text8 = "Tubo " + text8 + " " + DescripcionDe(categoria);
				string text9 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[3].Value);
				string text10 = ProcedenciaDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				string value = text4 + ";" + text5 + ";" + text6 + ";" + text7 + ";" + text8 + ";" + text9 + ";" + text10;
				streamWriter.WriteLine(value);
				num2++;
			}
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			((ServerComputer)MyProject.Computer).Network.UploadFile(text + text3, "ftp://" + ipftp + "/" + subdominioftp + "/data/" + text3, usuarioftp, claveftp, false, 5000, UICancelOption.DoNothing);
			BSubir.Enabled = true;
		}
	}

	public void SubirRechazosSw(bool auto = false)
	{
		if (DGVRecepcion.Rows.Count <= 0)
		{
			return;
		}
		BSubir.Enabled = false;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			string text = "C:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			string text = "C:\\neolab2.0\\data\\";
		}
		checked
		{
			string text2 = DTPFecha.Value.Day.ToString("00") + DTPFecha.Value.Month.ToString("00") + (DTPFecha.Value.Year - 2000).ToString("00");
			string text3 = "Rechazos(" + text2 + ").lab";
			int num = DGVRecepcion.Rows.Count - 1;
			int num2 = 0;
			string[] array = default;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text4 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[0].Value);
				string text5 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[1].Value);
				int codigo = PacienteDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				string text6 = CedulaDe(codigo);
				string text7 = NombreDe(codigo);
				string text8 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[2].Value);
				string categoria = Strings.Left(text8, 2);
				text8 = "Tubo " + text8 + " " + DescripcionDe(categoria);
				string text9 = Conversions.ToString(DGVRecepcion.Rows[num2].Cells[3].Value);
				string text10 = ProcedenciaDe(Conversions.ToString(DGVRecepcion.Rows[num2].Cells[5].Value), Conversions.ToInteger(DGVRecepcion.Rows[num2].Cells[6].Value));
				string text11 = text4 + ";" + text5 + ";" + text6 + ";" + text7 + ";" + text8 + ";" + text9 + ";" + text10;
				array = (string[])Utils.CopyArray(array, new string[1]);
				array[num2] = text11;
				num2++;
			}
			BSubir.Enabled = true;
		}
	}

	private void DesHabilitarBotones()
	{
		BCrearG.Visible = false;
		BModificarG.Visible = false;
		BEliminarG.Visible = false;
		BAceptarG.Visible = true;
		BCancelarG.Visible = true;
	}

	private void HabilitarBotones()
	{
		BCrearG.Visible = true;
		BModificarG.Visible = true;
		BEliminarG.Visible = true;
		BAceptarG.Visible = false;
		BCancelarG.Visible = false;
	}

	private void DesHabilitarTextos()
	{
		TBCodigo.ReadOnly = true;
		TBDesc.ReadOnly = true;
		DGVCondiciones.Enabled = true;
	}

	private void HabilitarTextos()
	{
		if (nuevo)
		{
			TBCodigo.ReadOnly = false;
		}
		TBDesc.ReadOnly = false;
		DGVCondiciones.Enabled = false;
	}

	public string RecepcionDe(string tabla, int interno, int linea, string etiqueta, bool compacto)
	{
		string result = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea) + " AND accion= 'Ingreso de Examen'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				result = ((!compacto) ? "Ingresado" : "I");
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM logsL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea) + " AND accion= 'Recepción de Muestra' ORDER BY fecha DESC", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					string str = oleDbDataReader2["detalle"].ToString();
					if (Operators.CompareString(Strings.Mid(str, 1, 10).Trim(), etiqueta, TextCompare: false) != 0)
					{
						continue;
					}
					if (compacto)
					{
						if (Operators.CompareString(Strings.Mid(str, 12, 12), "Recepcionado", TextCompare: false) == 0)
						{
							return "R";
						}
						return "X";
					}
					return Strings.Mid(str, 12);
				}
			}
			return result;
		}
	}

	public bool EsProc(int interno, string tabla, string proc)
	{
		string text = " AND elemento1= '" + proc + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + text, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool EsAgrup(int interno, string tabla, string agrup)
	{
		string text = " AND (";
		int length = agrup.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (num > 1)
			{
				text += " OR ";
			}
			text = text + "ordenesL" + tabla + ".elemento1= '" + Strings.Mid(agrup, num, 5).Trim() + "'";
			num = checked(num + 5);
		}
		text += ")";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + text, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool EsRecepcionable(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT recepcionable FROM examenesdefL WHERE codigo= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Conversions.ToInteger(oleDbDataReader["recepcionable"]) == 1)
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	public bool ExisteCodigo(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM condicionesL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgteLinea(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " ORDER BY linea DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["linea"]) + 1);
			}
			return 1;
		}
	}

	public string CategoriaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT categoria FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["categoria"].ToString();
			}
			return string.Empty;
		}
	}

	public string DescripcionDe(string categoria)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4 AND codigo= '" + categoria + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = oleDbDataReader["nombre"].ToString();
				string text2 = oleDbDataReader["compacto"].ToString();
				if (Operators.CompareString(text2, "", TextCompare: false) == 0)
				{
					result = text;
					return result;
				}
				result = text + " [" + text2 + "]";
				return result;
			}
		}
		return result;
	}

	public int DigitosDe(int conjunto)
	{
		int result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(conjunto) + " AND numero= 0 AND tipo= 'C'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(Strings.Mid(oleDbDataReader["formato"].ToString(), 6, 2));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(id, "07", TextCompare: false) == 0)
			{
				result = 8;
				ProjectData.ClearProjectError();
			}
			else
			{
				result = 6;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public int SgteSec(int interno, string tabla, int linea)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT secuencia FROM logsL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea) + " ORDER BY secuencia DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["secuencia"])))
				{
					return 1;
				}
				return checked(Conversions.ToInteger(oleDbDataReader["secuencia"]) + 1);
			}
			return 1;
		}
	}

	public int PacienteDe(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT idpaciente FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["idpaciente"]);
			}
			return 0;
		}
	}

	public string CedulaDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["cedula"].ToString();
			}
			return string.Empty;
		}
	}

	public string NombreDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return string.Empty;
		}
	}

	public string ProcedenciaDe(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT elemento1 FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["elemento1"].ToString();
			}
			return string.Empty;
		}
	}

	public bool ExisteRechazoDe(int fecha, int orden, string detalle)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM rechazosL WHERE fecha= " + Conversions.ToString(fecha) + " AND orden= " + Conversions.ToString(orden) + " AND detalle= '" + detalle + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string Fh3dDe(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fh3d FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["fh3d"].ToString();
			}
			return string.Empty;
		}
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
			if (CHAuto.Checked)
			{
				minutos4++;
				if (Versioned.IsNumeric(frecuencia4) & (Operators.CompareString(frecuencia4, "00000", TextCompare: false) != 0))
				{
					if (minutos4 == Conversions.ToInteger(frecuencia4))
					{
						Timer.Enabled = false;
						ProcesarWeb();
						minutos4 = 0;
						Timer.Enabled = true;
					}
				}
				else if (Information.IsDate(frecuencia4) && ((DateAndTime.Now.Hour == Conversions.ToInteger(Strings.Mid(frecuencia4, 1, 2))) & (DateAndTime.Now.Minute == Conversions.ToInteger(Strings.Mid(frecuencia4, 4, 2)))))
				{
					Timer.Enabled = false;
					ProcesarWeb();
					minutos4 = 0;
					Timer.Enabled = true;
				}
			}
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

	private void TSMIUsuarios_Click(object sender, EventArgs e)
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
		MyProject.Forms.Menu82_ComunicacionEquipos.Show();
		Hide();
	}

	private void TSMIAyuda_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu91_Ayuda.Show();
		Hide();
	}

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}
}
