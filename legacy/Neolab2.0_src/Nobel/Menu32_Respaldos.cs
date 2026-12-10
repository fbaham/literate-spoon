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
public class Menu32_Respaldos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("DGVRespaldos")]
	private DataGridView _DGVRespaldos;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("DTPIHasta")]
	private DateTimePicker _DTPIHasta;

	[AccessedThroughProperty("DTPIDesde")]
	private DateTimePicker _DTPIDesde;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("BRespaldarD")]
	private Button _BRespaldarD;

	[AccessedThroughProperty("BRespaldarI")]
	private Button _BRespaldarI;

	[AccessedThroughProperty("BRecuperarD")]
	private Button _BRecuperarD;

	[AccessedThroughProperty("BRecuperarI")]
	private Button _BRecuperarI;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBWebIdA")]
	private TextBox _TBWebIdA;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBHora")]
	private TextBox _TBHora;

	[AccessedThroughProperty("GBExportar")]
	private GroupBox _GBExportar;

	[AccessedThroughProperty("TBWebId")]
	private TextBox _TBWebId;

	[AccessedThroughProperty("LNombreD")]
	private Label _LNombreD;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBDestino")]
	private ComboBox _CBDestino;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("BRespaldarC")]
	private Button _BRespaldarC;

	[AccessedThroughProperty("BRecuperarC")]
	private Button _BRecuperarC;

	[AccessedThroughProperty("CHAuto")]
	private CheckBox _CHAuto;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("TBArchivo")]
	private TextBox _TBArchivo;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CHBorrar")]
	private CheckBox _CHBorrar;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("BRecuperarIngresos")]
	private Button _BRecuperarIngresos;

	[AccessedThroughProperty("BRespaldarIngresos")]
	private Button _BRespaldarIngresos;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("BRecuperarCostos")]
	private Button _BRecuperarCostos;

	[AccessedThroughProperty("BRespaldarCostos")]
	private Button _BRespaldarCostos;

	[AccessedThroughProperty("RBFtp")]
	private RadioButton _RBFtp;

	[AccessedThroughProperty("RBSw")]
	private RadioButton _RBSw;

	private const int indice = 17;

	private const string sep = "~";

	private const string eol = "!";

	private string servidorlab;

	private string servidorweb;

	private string servidorwebA;

	private string servidorwebB;

	private string servidormdb;

	private string perfil;

	private string ubicacion;

	private string ipftp;

	private string subdominioftp;

	private string usuarioftp;

	private string claveftp;

	private string hora;

	private string dias;

	private string estado;

	private bool admin;

	private bool volumen;

	private bool dual;

	private DateTime finicio;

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

	internal virtual DataGridView DGVRespaldos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRespaldos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVRespaldos = value;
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

	internal virtual DateTimePicker DTPIHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPIHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPIHasta = value;
		}
	}

	internal virtual DateTimePicker DTPIDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPIDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPIDesde = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Button BRespaldarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRespaldarD != null)
			{
				_BRespaldarD.Click -= BRespaldarD_Click;
			}
			_BRespaldarD = value;
			if (_BRespaldarD != null)
			{
				_BRespaldarD.Click += BRespaldarD_Click;
			}
		}
	}

	internal virtual Button BRespaldarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRespaldarI != null)
			{
				_BRespaldarI.Click -= BRespaldarI_Click;
			}
			_BRespaldarI = value;
			if (_BRespaldarI != null)
			{
				_BRespaldarI.Click += BRespaldarI_Click;
			}
		}
	}

	internal virtual Button BRecuperarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecuperarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecuperarD != null)
			{
				_BRecuperarD.Click -= BRecuperarD_Click;
			}
			_BRecuperarD = value;
			if (_BRecuperarD != null)
			{
				_BRecuperarD.Click += BRecuperarD_Click;
			}
		}
	}

	internal virtual Button BRecuperarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecuperarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecuperarI != null)
			{
				_BRecuperarI.Click -= BRecuperarI_Click;
			}
			_BRecuperarI = value;
			if (_BRecuperarI != null)
			{
				_BRecuperarI.Click += BRecuperarI_Click;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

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

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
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

	internal virtual TextBox TBWebIdA
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWebIdA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWebIdA = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual TextBox TBHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHora = value;
		}
	}

	internal virtual GroupBox GBExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBExportar = value;
		}
	}

	internal virtual TextBox TBWebId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWebId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWebId = value;
		}
	}

	internal virtual Label LNombreD
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNombreD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNombreD = value;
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

	internal virtual ComboBox CBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBDestino = value;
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

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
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

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual Button BRespaldarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BRespaldarC = value;
		}
	}

	internal virtual Button BRecuperarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecuperarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BRecuperarC = value;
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

	internal virtual TextBox TBArchivo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBArchivo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBArchivo = value;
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

	internal virtual CheckBox CHBorrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBorrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBorrar = value;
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

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Button BRecuperarIngresos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecuperarIngresos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecuperarIngresos != null)
			{
				_BRecuperarIngresos.Click -= BRecuperarIngresos_Click;
			}
			_BRecuperarIngresos = value;
			if (_BRecuperarIngresos != null)
			{
				_BRecuperarIngresos.Click += BRecuperarIngresos_Click;
			}
		}
	}

	internal virtual Button BRespaldarIngresos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldarIngresos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRespaldarIngresos != null)
			{
				_BRespaldarIngresos.Click -= BRespaldarIngresos_Click;
			}
			_BRespaldarIngresos = value;
			if (_BRespaldarIngresos != null)
			{
				_BRespaldarIngresos.Click += BRespaldarIngresos_Click;
			}
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual DateTimePicker DTPFechaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaI = value;
		}
	}

	internal virtual DateTimePicker DTPFechaT
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaT = value;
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

	internal virtual Button BRecuperarCostos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecuperarCostos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecuperarCostos != null)
			{
				_BRecuperarCostos.Click -= BRecuperarCostos_Click;
			}
			_BRecuperarCostos = value;
			if (_BRecuperarCostos != null)
			{
				_BRecuperarCostos.Click += BRecuperarCostos_Click;
			}
		}
	}

	internal virtual Button BRespaldarCostos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldarCostos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRespaldarCostos != null)
			{
				_BRespaldarCostos.Click -= BRespaldarCostos_Click;
			}
			_BRespaldarCostos = value;
			if (_BRespaldarCostos != null)
			{
				_BRespaldarCostos.Click += BRespaldarCostos_Click;
			}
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

	internal virtual RadioButton RBSw
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSw;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSw = value;
		}
	}

	[DebuggerNonUserCode]
	public Menu32_Respaldos()
	{
		Load += FlujoRes_Load;
		Activated += Respaldos_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu32_Respaldos));
		this.Label10 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.DGVRespaldos = new System.Windows.Forms.DataGridView();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.BRespaldarC = new System.Windows.Forms.Button();
		this.BRecuperarC = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TBArchivo = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.DTPIDesde = new System.Windows.Forms.DateTimePicker();
		this.DTPIHasta = new System.Windows.Forms.DateTimePicker();
		this._BRespaldarI = new System.Windows.Forms.Button();
		this._BRespaldarI.Click += new System.EventHandler(this.BRespaldarI_Click);
		this._BRecuperarI = new System.Windows.Forms.Button();
		this._BRecuperarI.Click += new System.EventHandler(this.BRecuperarI_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CHBorrar = new System.Windows.Forms.CheckBox();
		this._BRespaldarD = new System.Windows.Forms.Button();
		this._BRespaldarD.Click += new System.EventHandler(this.BRespaldarD_Click);
		this._BRecuperarD = new System.Windows.Forms.Button();
		this._BRecuperarD.Click += new System.EventHandler(this.BRecuperarD_Click);
		this.GBExportar = new System.Windows.Forms.GroupBox();
		this.TBWebId = new System.Windows.Forms.TextBox();
		this.LNombreD = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.CBDestino = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.TBHora = new System.Windows.Forms.TextBox();
		this.TBWebIdA = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.CHAuto = new System.Windows.Forms.CheckBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.Panel4 = new System.Windows.Forms.Panel();
		this._BRecuperarCostos = new System.Windows.Forms.Button();
		this._BRecuperarCostos.Click += new System.EventHandler(this.BRecuperarCostos_Click);
		this._BRespaldarCostos = new System.Windows.Forms.Button();
		this._BRespaldarCostos.Click += new System.EventHandler(this.BRespaldarCostos_Click);
		this._BRecuperarIngresos = new System.Windows.Forms.Button();
		this._BRecuperarIngresos.Click += new System.EventHandler(this.BRecuperarIngresos_Click);
		this._BRespaldarIngresos = new System.Windows.Forms.Button();
		this._BRespaldarIngresos.Click += new System.EventHandler(this.BRespaldarIngresos_Click);
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.RBFtp = new System.Windows.Forms.RadioButton();
		this.RBSw = new System.Windows.Forms.RadioButton();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVRespaldos).BeginInit();
		this.Panel3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GBExportar.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.SuspendLayout();
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label10;
		System.Drawing.Point location = new System.Drawing.Point(526, 66);
		label.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label2 = this.Label10;
		System.Drawing.Size size = new System.Drawing.Size(62, 13);
		label2.Size = size;
		this.Label10.TabIndex = 104;
		this.Label10.Text = "Historial";
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.DGVRespaldos);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(515, 74);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(467, 366);
		panel2.Size = size;
		this.Panel2.TabIndex = 103;
		this.DGVRespaldos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRespaldos = this.DGVRespaldos;
		location = new System.Drawing.Point(16, 33);
		dGVRespaldos.Location = location;
		this.DGVRespaldos.Name = "DGVRespaldos";
		this.DGVRespaldos.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVRespaldos2 = this.DGVRespaldos;
		size = new System.Drawing.Size(432, 294);
		dGVRespaldos2.Size = size;
		this.DGVRespaldos.TabIndex = 59;
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.GroupBox4);
		this.Panel3.Controls.Add(this.GroupBox3);
		this.Panel3.Controls.Add(this.GroupBox1);
		this.Panel3.Controls.Add(this.GBExportar);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(26, 51);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(464, 389);
		panel4.Size = size;
		this.Panel3.TabIndex = 106;
		this.GroupBox4.Controls.Add(this.BRespaldarC);
		this.GroupBox4.Controls.Add(this.BRecuperarC);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(42, 321);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(380, 49);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 102;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Controles";
		this.BRespaldarC.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldarC = this.BRespaldarC;
		location = new System.Drawing.Point(75, 16);
		bRespaldarC.Location = location;
		this.BRespaldarC.Name = "BRespaldarC";
		System.Windows.Forms.Button bRespaldarC2 = this.BRespaldarC;
		size = new System.Drawing.Size(100, 24);
		bRespaldarC2.Size = size;
		this.BRespaldarC.TabIndex = 90;
		this.BRespaldarC.Text = "Respaldar";
		this.BRespaldarC.UseVisualStyleBackColor = true;
		this.BRecuperarC.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecuperarC = this.BRecuperarC;
		location = new System.Drawing.Point(235, 16);
		bRecuperarC.Location = location;
		this.BRecuperarC.Name = "BRecuperarC";
		System.Windows.Forms.Button bRecuperarC2 = this.BRecuperarC;
		size = new System.Drawing.Size(100, 24);
		bRecuperarC2.Size = size;
		this.BRecuperarC.TabIndex = 95;
		this.BRecuperarC.Text = "Recuperar";
		this.BRecuperarC.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.TBArchivo);
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.GroupBox2);
		this.GroupBox3.Controls.Add(this._BRespaldarI);
		this.GroupBox3.Controls.Add(this._BRecuperarI);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(41, 150);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(381, 169);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 101;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Ingresos";
		this.TBArchivo.BackColor = System.Drawing.SystemColors.Control;
		this.TBArchivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBArchivo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBArchivo = this.TBArchivo;
		location = new System.Drawing.Point(14, 108);
		tBArchivo.Location = location;
		this.TBArchivo.MaxLength = 50;
		this.TBArchivo.Name = "TBArchivo";
		this.TBArchivo.ReadOnly = true;
		System.Windows.Forms.TextBox tBArchivo2 = this.TBArchivo;
		size = new System.Drawing.Size(352, 23);
		tBArchivo2.Size = size;
		this.TBArchivo.TabIndex = 66;
		this.TBArchivo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(11, 92);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label7.TabIndex = 96;
		this.Label7.Text = "Archivo";
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.Label25);
		this.GroupBox2.Controls.Add(this.DTPIDesde);
		this.GroupBox2.Controls.Add(this.DTPIHasta);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(69, 11);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(275, 83);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 8;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Periodo";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(21, 51);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(109, 13);
		label6.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Fecha de Término";
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label25;
		location = new System.Drawing.Point(22, 26);
		label7.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label8 = this.Label25;
		size = new System.Drawing.Size(93, 13);
		label8.Size = size;
		this.Label25.TabIndex = 7;
		this.Label25.Text = "Fecha de Inicio";
		this.DTPIDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPIDesde = this.DTPIDesde;
		location = new System.Drawing.Point(146, 22);
		dTPIDesde.Location = location;
		this.DTPIDesde.Name = "DTPIDesde";
		System.Windows.Forms.DateTimePicker dTPIDesde2 = this.DTPIDesde;
		size = new System.Drawing.Size(105, 21);
		dTPIDesde2.Size = size;
		this.DTPIDesde.TabIndex = 5;
		this.DTPIHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPIHasta = this.DTPIHasta;
		location = new System.Drawing.Point(146, 47);
		dTPIHasta.Location = location;
		this.DTPIHasta.Name = "DTPIHasta";
		System.Windows.Forms.DateTimePicker dTPIHasta2 = this.DTPIHasta;
		size = new System.Drawing.Size(105, 21);
		dTPIHasta2.Size = size;
		this.DTPIHasta.TabIndex = 6;
		this._BRespaldarI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldarI = this._BRespaldarI;
		location = new System.Drawing.Point(76, 139);
		bRespaldarI.Location = location;
		this._BRespaldarI.Name = "BRespaldarI";
		System.Windows.Forms.Button bRespaldarI2 = this._BRespaldarI;
		size = new System.Drawing.Size(100, 24);
		bRespaldarI2.Size = size;
		this._BRespaldarI.TabIndex = 90;
		this._BRespaldarI.Text = "Respaldar";
		this._BRespaldarI.UseVisualStyleBackColor = true;
		this._BRecuperarI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecuperarI = this._BRecuperarI;
		location = new System.Drawing.Point(236, 137);
		bRecuperarI.Location = location;
		this._BRecuperarI.Name = "BRecuperarI";
		System.Windows.Forms.Button bRecuperarI2 = this._BRecuperarI;
		size = new System.Drawing.Size(100, 24);
		bRecuperarI2.Size = size;
		this._BRecuperarI.TabIndex = 95;
		this._BRecuperarI.Text = "Recuperar";
		this._BRecuperarI.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.CHBorrar);
		this.GroupBox1.Controls.Add(this._BRespaldarD);
		this.GroupBox1.Controls.Add(this._BRecuperarD);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(41, 80);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(380, 68);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 100;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Definiciones";
		this.CHBorrar.AutoSize = true;
		System.Windows.Forms.CheckBox cHBorrar = this.CHBorrar;
		location = new System.Drawing.Point(137, 47);
		cHBorrar.Location = location;
		this.CHBorrar.Name = "CHBorrar";
		System.Windows.Forms.CheckBox cHBorrar2 = this.CHBorrar;
		size = new System.Drawing.Size(143, 17);
		cHBorrar2.Size = size;
		this.CHBorrar.TabIndex = 98;
		this.CHBorrar.Text = "Borrar contenido 1° ";
		this.CHBorrar.UseVisualStyleBackColor = true;
		this._BRespaldarD.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldarD = this._BRespaldarD;
		location = new System.Drawing.Point(76, 20);
		bRespaldarD.Location = location;
		this._BRespaldarD.Name = "BRespaldarD";
		System.Windows.Forms.Button bRespaldarD2 = this._BRespaldarD;
		size = new System.Drawing.Size(100, 24);
		bRespaldarD2.Size = size;
		this._BRespaldarD.TabIndex = 92;
		this._BRespaldarD.Text = "Respaldar";
		this._BRespaldarD.UseVisualStyleBackColor = true;
		this._BRecuperarD.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecuperarD = this._BRecuperarD;
		location = new System.Drawing.Point(236, 20);
		bRecuperarD.Location = location;
		this._BRecuperarD.Name = "BRecuperarD";
		System.Windows.Forms.Button bRecuperarD2 = this._BRecuperarD;
		size = new System.Drawing.Size(100, 24);
		bRecuperarD2.Size = size;
		this._BRecuperarD.TabIndex = 97;
		this._BRecuperarD.Text = "Recuperar";
		this._BRecuperarD.UseVisualStyleBackColor = true;
		this.GBExportar.Controls.Add(this.TBWebId);
		this.GBExportar.Controls.Add(this.LNombreD);
		this.GBExportar.Controls.Add(this.Label1);
		this.GBExportar.Controls.Add(this.CBDestino);
		System.Windows.Forms.GroupBox gBExportar = this.GBExportar;
		location = new System.Drawing.Point(41, 4);
		gBExportar.Location = location;
		this.GBExportar.Name = "GBExportar";
		System.Windows.Forms.GroupBox gBExportar2 = this.GBExportar;
		size = new System.Drawing.Size(381, 75);
		gBExportar2.Size = size;
		this.GBExportar.TabIndex = 99;
		this.GBExportar.TabStop = false;
		this.TBWebId.BackColor = System.Drawing.SystemColors.Control;
		this.TBWebId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBWebId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBWebId = this.TBWebId;
		location = new System.Drawing.Point(76, 42);
		tBWebId.Location = location;
		this.TBWebId.MaxLength = 2;
		this.TBWebId.Name = "TBWebId";
		this.TBWebId.ReadOnly = true;
		System.Windows.Forms.TextBox tBWebId2 = this.TBWebId;
		size = new System.Drawing.Size(43, 23);
		tBWebId2.Size = size;
		this.TBWebId.TabIndex = 65;
		this.TBWebId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBWebId.Visible = false;
		this.LNombreD.AutoSize = true;
		System.Windows.Forms.Label lNombreD = this.LNombreD;
		location = new System.Drawing.Point(11, 46);
		lNombreD.Location = location;
		this.LNombreD.Name = "LNombreD";
		System.Windows.Forms.Label lNombreD2 = this.LNombreD;
		size = new System.Drawing.Size(47, 13);
		lNombreD2.Size = size;
		this.LNombreD.TabIndex = 47;
		this.LNombreD.Text = "Id Web";
		this.LNombreD.Visible = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(11, 21);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label10.Size = size;
		this.Label1.TabIndex = 23;
		this.Label1.Text = "Destino";
		this.CBDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBDestino.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBDestino.FormattingEnabled = true;
		this.CBDestino.Items.AddRange(new object[6] { "", "Base de datos web", "Base de datos SQL", "Base de datos Access", "Archivo de texto", "Planilla Excel" });
		System.Windows.Forms.ComboBox cBDestino = this.CBDestino;
		location = new System.Drawing.Point(76, 17);
		cBDestino.Location = location;
		this.CBDestino.Name = "CBDestino";
		System.Windows.Forms.ComboBox cBDestino2 = this.CBDestino;
		size = new System.Drawing.Size(159, 22);
		cBDestino2.Size = size;
		this.CBDestino.TabIndex = 22;
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.Color.Transparent;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label13;
		location = new System.Drawing.Point(40, 43);
		label11.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label12 = this.Label13;
		size = new System.Drawing.Size(130, 13);
		label12.Size = size;
		this.Label13.TabIndex = 108;
		this.Label13.Text = "Respaldo completo";
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 109;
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
		this._TSMIRespaldos.Enabled = false;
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
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.Label11);
		this.Panel1.Controls.Add(this.Label19);
		this.Panel1.Controls.Add(this.TBHora);
		this.Panel1.Controls.Add(this.TBWebIdA);
		this.Panel1.Controls.Add(this.Label16);
		this.Panel1.Controls.Add(this.CHAuto);
		this.Panel1.Controls.Add(this.Label12);
		this.Panel1.Controls.Add(this.Label14);
		this.Panel1.Controls.Add(this.Label5);
		this.Panel1.Controls.Add(this.Label9);
		this.Panel1.Controls.Add(this.Label4);
		this.Panel1.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(565, 475);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(368, 154);
		panel6.Size = size;
		this.Panel1.TabIndex = 111;
		this.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label13 = this.Label11;
		location = new System.Drawing.Point(110, 98);
		label13.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label14 = this.Label11;
		size = new System.Drawing.Size(154, 23);
		label14.Size = size;
		this.Label11.TabIndex = 73;
		this.Label11.Text = "semana actual";
		this.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label19;
		location = new System.Drawing.Point(320, 75);
		label15.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label16 = this.Label19;
		size = new System.Drawing.Size(29, 13);
		label16.Size = size;
		this.Label19.TabIndex = 72;
		this.Label19.Text = "hrs.";
		this.TBHora.BackColor = System.Drawing.SystemColors.Control;
		this.TBHora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHora.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHora = this.TBHora;
		location = new System.Drawing.Point(270, 71);
		tBHora.Location = location;
		this.TBHora.MaxLength = 5;
		this.TBHora.Name = "TBHora";
		System.Windows.Forms.TextBox tBHora2 = this.TBHora;
		size = new System.Drawing.Size(44, 23);
		tBHora2.Size = size;
		this.TBHora.TabIndex = 71;
		this.TBHora.Text = "23:00";
		this.TBWebIdA.BackColor = System.Drawing.SystemColors.Control;
		this.TBWebIdA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBWebIdA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBWebIdA = this.TBWebIdA;
		location = new System.Drawing.Point(270, 44);
		tBWebIdA.Location = location;
		this.TBWebIdA.MaxLength = 2;
		this.TBWebIdA.Name = "TBWebIdA";
		this.TBWebIdA.ReadOnly = true;
		System.Windows.Forms.TextBox tBWebIdA2 = this.TBWebIdA;
		size = new System.Drawing.Size(44, 23);
		tBWebIdA2.Size = size;
		this.TBWebIdA.TabIndex = 67;
		this.TBWebIdA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label16;
		location = new System.Drawing.Point(30, 103);
		label17.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label18 = this.Label16;
		size = new System.Drawing.Size(51, 13);
		label18.Size = size;
		this.Label16.TabIndex = 65;
		this.Label16.Text = "Alcance";
		this.CHAuto.AutoSize = true;
		this.CHAuto.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHAuto = this.CHAuto;
		location = new System.Drawing.Point(110, 129);
		cHAuto.Location = location;
		this.CHAuto.Name = "CHAuto";
		System.Windows.Forms.CheckBox cHAuto2 = this.CHAuto;
		size = new System.Drawing.Size(51, 17);
		cHAuto2.Size = size;
		this.CHAuto.TabIndex = 184;
		this.CHAuto.Text = "auto";
		this.CHAuto.UseVisualStyleBackColor = false;
		this.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label19 = this.Label12;
		location = new System.Drawing.Point(110, 71);
		label19.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label20 = this.Label12;
		size = new System.Drawing.Size(154, 23);
		label20.Size = size;
		this.Label12.TabIndex = 64;
		this.Label12.Text = "diaria";
		this.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label14;
		location = new System.Drawing.Point(30, 76);
		label21.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label22 = this.Label14;
		size = new System.Drawing.Size(68, 13);
		label22.Size = size;
		this.Label14.TabIndex = 63;
		this.Label14.Text = "Frecuencia";
		this.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label23 = this.Label5;
		location = new System.Drawing.Point(110, 44);
		label23.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label24 = this.Label5;
		size = new System.Drawing.Size(154, 23);
		label24.Size = size;
		this.Label5.TabIndex = 62;
		this.Label5.Text = "Base de datos Web";
		this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label9;
		location = new System.Drawing.Point(30, 49);
		label25.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label26 = this.Label9;
		size = new System.Drawing.Size(50, 13);
		label26.Size = size;
		this.Label9.TabIndex = 61;
		this.Label9.Text = "Destino";
		this.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(110, 17);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(154, 23);
		label28.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Respaldo de Ingresos";
		this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label3;
		location = new System.Drawing.Point(30, 22);
		label29.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label30 = this.Label3;
		size = new System.Drawing.Size(31, 13);
		label30.Size = size;
		this.Label3.TabIndex = 59;
		this.Label3.Text = "Tipo";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label2;
		location = new System.Drawing.Point(574, 468);
		label31.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label32 = this.Label2;
		size = new System.Drawing.Size(129, 13);
		label32.Size = size;
		this.Label2.TabIndex = 112;
		this.Label2.Text = "Tarea Programada";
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
		this._BMenuP.BackColor = System.Drawing.Color.WhiteSmoke;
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
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this._BRecuperarCostos);
		this.Panel4.Controls.Add(this._BRespaldarCostos);
		this.Panel4.Controls.Add(this._BRecuperarIngresos);
		this.Panel4.Controls.Add(this._BRespaldarIngresos);
		this.Panel4.Controls.Add(this.GroupBox5);
		System.Windows.Forms.Panel panel7 = this.Panel4;
		location = new System.Drawing.Point(26, 475);
		panel7.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel8 = this.Panel4;
		size = new System.Drawing.Size(464, 154);
		panel8.Size = size;
		this.Panel4.TabIndex = 221;
		this._BRecuperarCostos.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecuperarCostos = this._BRecuperarCostos;
		location = new System.Drawing.Point(307, 87);
		bRecuperarCostos.Location = location;
		this._BRecuperarCostos.Name = "BRecuperarCostos";
		System.Windows.Forms.Button bRecuperarCostos2 = this._BRecuperarCostos;
		size = new System.Drawing.Size(136, 24);
		bRecuperarCostos2.Size = size;
		this._BRecuperarCostos.TabIndex = 100;
		this._BRecuperarCostos.Text = "Recuperar Costos";
		this._BRecuperarCostos.UseVisualStyleBackColor = true;
		this._BRespaldarCostos.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldarCostos = this._BRespaldarCostos;
		location = new System.Drawing.Point(307, 13);
		bRespaldarCostos.Location = location;
		this._BRespaldarCostos.Name = "BRespaldarCostos";
		System.Windows.Forms.Button bRespaldarCostos2 = this._BRespaldarCostos;
		size = new System.Drawing.Size(136, 24);
		bRespaldarCostos2.Size = size;
		this._BRespaldarCostos.TabIndex = 99;
		this._BRespaldarCostos.Text = "Respaldar Costos";
		this._BRespaldarCostos.UseVisualStyleBackColor = true;
		this._BRecuperarIngresos.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecuperarIngresos = this._BRecuperarIngresos;
		location = new System.Drawing.Point(307, 117);
		bRecuperarIngresos.Location = location;
		this._BRecuperarIngresos.Name = "BRecuperarIngresos";
		System.Windows.Forms.Button bRecuperarIngresos2 = this._BRecuperarIngresos;
		size = new System.Drawing.Size(136, 24);
		bRecuperarIngresos2.Size = size;
		this._BRecuperarIngresos.TabIndex = 98;
		this._BRecuperarIngresos.Text = "Recuperar Ingresos";
		this._BRecuperarIngresos.UseVisualStyleBackColor = true;
		this._BRespaldarIngresos.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldarIngresos = this._BRespaldarIngresos;
		location = new System.Drawing.Point(307, 42);
		bRespaldarIngresos.Location = location;
		this._BRespaldarIngresos.Name = "BRespaldarIngresos";
		System.Windows.Forms.Button bRespaldarIngresos2 = this._BRespaldarIngresos;
		size = new System.Drawing.Size(136, 24);
		bRespaldarIngresos2.Size = size;
		this._BRespaldarIngresos.TabIndex = 91;
		this._BRespaldarIngresos.Text = "Respaldar Ingresos";
		this._BRespaldarIngresos.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.Label15);
		this.GroupBox5.Controls.Add(this.Label17);
		this.GroupBox5.Controls.Add(this.DTPFechaI);
		this.GroupBox5.Controls.Add(this.DTPFechaT);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(20, 7);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(275, 83);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 9;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Periodo";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label15;
		location = new System.Drawing.Point(21, 51);
		label33.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label34 = this.Label15;
		size = new System.Drawing.Size(109, 13);
		label34.Size = size;
		this.Label15.TabIndex = 8;
		this.Label15.Text = "Fecha de Término";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label17;
		location = new System.Drawing.Point(22, 26);
		label35.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label36 = this.Label17;
		size = new System.Drawing.Size(93, 13);
		label36.Size = size;
		this.Label17.TabIndex = 7;
		this.Label17.Text = "Fecha de Inicio";
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(146, 22);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(105, 21);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 5;
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(146, 47);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(105, 21);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 6;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label8;
		location = new System.Drawing.Point(40, 467);
		label37.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label38 = this.Label8;
		size = new System.Drawing.Size(133, 13);
		label38.Size = size;
		this.Label8.TabIndex = 222;
		this.Label8.Text = "Respaldo compacto";
		this.RBFtp.AutoSize = true;
		this.RBFtp.BackColor = System.Drawing.Color.Transparent;
		this.RBFtp.Checked = true;
		System.Windows.Forms.RadioButton rBFtp = this.RBFtp;
		location = new System.Drawing.Point(334, 635);
		rBFtp.Location = location;
		this.RBFtp.Name = "RBFtp";
		System.Windows.Forms.RadioButton rBFtp2 = this.RBFtp;
		size = new System.Drawing.Size(45, 17);
		rBFtp2.Size = size;
		this.RBFtp.TabIndex = 260;
		this.RBFtp.TabStop = true;
		this.RBFtp.Text = "FTP";
		this.RBFtp.UseVisualStyleBackColor = false;
		this.RBFtp.Visible = false;
		this.RBSw.AutoSize = true;
		this.RBSw.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBSw = this.RBSw;
		location = new System.Drawing.Point(334, 652);
		rBSw.Location = location;
		this.RBSw.Name = "RBSw";
		System.Windows.Forms.RadioButton rBSw2 = this.RBSw;
		size = new System.Drawing.Size(44, 17);
		rBSw2.Size = size;
		this.RBSw.TabIndex = 261;
		this.RBSw.Text = "SW";
		this.RBSw.UseVisualStyleBackColor = false;
		this.RBSw.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.RBSw);
		this.Controls.Add(this.RBFtp);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Panel2);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu32_Respaldos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Respaldos]";
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVRespaldos).EndInit();
		this.Panel3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GBExportar.ResumeLayout(false);
		this.GBExportar.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void FlujoRes_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Respaldo de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Respaldo de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorwebA = MyProject.Forms.Menu00_Base.LWeb0.Text;
		servidorwebB = MyProject.Forms.Menu00_Base.LWeb.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		TBWebId.Text = BuscarIdWeb();
		TBWebIdA.Text = TBWebId.Text;
		servidorweb = servidorwebA + TBWebId.Text + servidorwebB;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			ubicacion = "c:\\nobel1.0\\laboratorio.mdb";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			ubicacion = "c:\\neolab2.0\\laboratorio.mdb";
		}
		servidormdb = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ubicacion;
		CBDestino.Text = "Archivo de texto";
		if (Operators.CompareString(Strings.Mid(perfil, 29, 1), "1", TextCompare: false) == 0)
		{
			BRespaldarD.Enabled = true;
			BRespaldarI.Enabled = true;
			BRespaldarC.Enabled = true;
			BRespaldarCostos.Enabled = true;
			BRespaldarIngresos.Enabled = true;
			CHAuto.Enabled = true;
		}
		else
		{
			BRespaldarD.Enabled = false;
			BRespaldarI.Enabled = false;
			BRespaldarC.Enabled = false;
			BRespaldarCostos.Enabled = false;
			BRespaldarIngresos.Enabled = false;
			CHAuto.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 68, 1), "1", TextCompare: false) == 0)
		{
			BRecuperarD.Enabled = true;
			BRecuperarI.Enabled = true;
			BRecuperarC.Enabled = true;
			BRecuperarCostos.Enabled = true;
			BRecuperarIngresos.Enabled = true;
		}
		else
		{
			BRecuperarD.Enabled = false;
			BRecuperarI.Enabled = false;
			BRecuperarC.Enabled = false;
			BRecuperarCostos.Enabled = false;
			BRecuperarIngresos.Enabled = false;
		}
		FijarColumnas();
		LeerParametrizacion();
		LeerRespaldos();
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

	private void Respaldos_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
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

	private void BRespaldarI_Click(object sender, EventArgs e)
	{
		BRespaldarI.Enabled = false;
		if (MessageBox.Show("respaldar rango de fechas seleccionado en " + CBDestino.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			bool flag = false;
			if ((Operators.CompareString(CBDestino.Text, "Base de datos web", TextCompare: false) == 0) & Versioned.IsNumeric(TBWebId.Text))
			{
				RespaldarIngresosWeb(DTPIDesde.Value, DTPIHasta.Value);
				flag = true;
			}
			if (Operators.CompareString(CBDestino.Text, "Archivo de texto", TextCompare: false) == 0)
			{
				RespaldarIngresosTxt(DTPIDesde.Value, DTPIHasta.Value);
				flag = true;
			}
			if (Operators.CompareString(CBDestino.Text, "Base de datos Access", TextCompare: false) == 0)
			{
				RespaldarIngresosAcc(DTPIDesde.Value, DTPIHasta.Value);
				flag = true;
			}
			if (flag)
			{
				string text = Strings.Format(DateAndTime.Now.Year) + Strings.Format(DateAndTime.Now.Month, "00") + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00");
				string text2 = "Ingresos de " + Strings.Format(DTPIDesde.Value.Day, "00") + "." + Strings.Format(DTPIDesde.Value.Month, "00") + "." + Strings.Format(DTPIDesde.Value.Year) + " a " + Strings.Format(DTPIHasta.Value.Day, "00") + "." + Strings.Format(DTPIHasta.Value.Month, "00") + "." + Strings.Format(DTPIHasta.Value.Year);
				string cmdText = "INSERT INTO respaldosL (fechahora, usuario, respaldo) VALUES ('" + text + "', '" + Class4.CodigoDe("usuariosL", TSSLUsuario.Text) + "', '" + text2 + "')";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LeerRespaldos();
			}
		}
		BRespaldarI.Enabled = true;
	}

	private void BRespaldarD_Click(object sender, EventArgs e)
	{
		BRespaldarD.Enabled = false;
		if (MessageBox.Show("respaldar configuración del sistema en " + CBDestino.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			bool flag = false;
			if ((Operators.CompareString(CBDestino.Text, "Base de datos web", TextCompare: false) == 0) & Versioned.IsNumeric(TBWebId.Text))
			{
				RespaldarConfiguracionWeb();
				flag = true;
			}
			if (Operators.CompareString(CBDestino.Text, "Archivo de texto", TextCompare: false) == 0)
			{
				RespaldarConfiguracionTxt();
				flag = true;
			}
			if (Operators.CompareString(CBDestino.Text, "Base de datos Access", TextCompare: false) == 0)
			{
				RespaldarConfiguracionAcc();
				flag = true;
			}
			if (flag)
			{
				string text = Strings.Format(DateAndTime.Now.Year) + Strings.Format(DateAndTime.Now.Month, "00") + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00");
				string text2 = "Definiciones del Sistema";
				string cmdText = "INSERT INTO respaldosL (fechahora, usuario, respaldo) VALUES ('" + text + "', '" + Class4.CodigoDe("usuariosL", TSSLUsuario.Text) + "', '" + text2 + "')";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LeerRespaldos();
			}
		}
		BRespaldarD.Enabled = true;
	}

	private void BRespaldarCostos_Click(object sender, EventArgs e)
	{
		BRespaldarCostos.Enabled = false;
		if (MessageBox.Show("respaldar elementos relacionados con costos?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			RespaldarCostosTxtWeb();
		}
		BRespaldarCostos.Enabled = true;
	}

	private void BRespaldarIngresos_Click(object sender, EventArgs e)
	{
		BRespaldarIngresos.Enabled = false;
		if (MessageBox.Show("respaldar rango de fechas seleccionado?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			RespaldarIngresosTxtWeb(DTPFechaI.Value, DTPFechaT.Value);
			string text = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string text2 = "Ingresos de " + DTPFechaI.Value.Day.ToString("00") + "." + DTPFechaI.Value.Month.ToString("00") + "." + DTPFechaI.Value.Year + " a " + DTPFechaT.Value.Day.ToString("00") + "." + DTPFechaT.Value.Month.ToString("00") + "." + DTPFechaT.Value.Year;
			string cmdText = "INSERT INTO respaldosL (fechahora, usuario, respaldo) VALUES ('" + text + "', '" + Class4.CodigoDe("usuariosL", TSSLUsuario.Text) + "', '" + text2 + "')";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerRespaldos();
		}
		BRespaldarIngresos.Enabled = true;
	}

	private void BRecuperarD_Click(object sender, EventArgs e)
	{
		BRecuperarD.Enabled = false;
		if (Operators.CompareString(CBDestino.Text, "Archivo de texto", TextCompare: false) == 0)
		{
			RecuperarConfiguracionTxt();
		}
		if (Operators.CompareString(CBDestino.Text, "Base de datos Access", TextCompare: false) == 0)
		{
			RecuperarConfiguracionAcc();
		}
		BRecuperarD.Enabled = true;
	}

	private void BRecuperarI_Click(object sender, EventArgs e)
	{
		BRecuperarI.Enabled = false;
		if (Operators.CompareString(CBDestino.Text, "Archivo de texto", TextCompare: false) == 0)
		{
			RecuperarIngresosTxt();
		}
		if (Operators.CompareString(CBDestino.Text, "Base de datos Access", TextCompare: false) == 0)
		{
			RecuperarIngresosAcc();
		}
		BRecuperarI.Enabled = true;
	}

	private void BRecuperarCostos_Click(object sender, EventArgs e)
	{
		BRecuperarCostos.Enabled = false;
		RecuperarCostosTxtWeb();
		BRecuperarCostos.Enabled = true;
		MessageBox.Show("costos recuperados!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BRecuperarIngresos_Click(object sender, EventArgs e)
	{
		BRecuperarIngresos.Enabled = false;
		RecuperarIngresosTxtWeb();
		BRecuperarIngresos.Enabled = true;
		MessageBox.Show("ingresos recuperados!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	public void FijarColumnas()
	{
		DataGridView dGVRespaldos = DGVRespaldos;
		dGVRespaldos.Columns.Add("Fecha", "Fecha");
		dGVRespaldos.Columns.Add("Hora", "Hora");
		dGVRespaldos.Columns.Add("Usuario", "Usuario");
		dGVRespaldos.Columns.Add("Alcance", "Alcance");
		dGVRespaldos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVRespaldos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVRespaldos.Columns[0].Width = 70;
		dGVRespaldos.Columns[1].Width = 50;
		dGVRespaldos.Columns[2].Width = 60;
		dGVRespaldos.Columns[3].Width = 150;
		dGVRespaldos.Columns.Add("", "");
		dGVRespaldos.Columns[4].Width = 20;
		dGVRespaldos = null;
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
				finicio = Conversions.ToDate(Class4.FechaInicio());
				string[] array = oleDbDataReader["ftpweb"].ToString().Split(';');
				ipftp = array[0];
				subdominioftp = array[1];
				usuarioftp = array[2];
				claveftp = array[3];
			}
		}
	}

	public void LeerRespaldos()
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM respaldosL ORDER BY fechahora DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string str = oleDbDataReader["fechahora"].ToString();
						string text = Strings.Mid(str, 9, 2) + ":" + Strings.Mid(str, 11, 2);
						str = Strings.Mid(str, 7, 2) + "." + Strings.Mid(str, 5, 2) + "." + Strings.Mid(str, 1, 4);
						DGVRespaldos.Rows.Add(str, text, Class4.NombreDe("usuariosL", oleDbDataReader["usuario"].ToString()), oleDbDataReader["respaldo"].ToString());
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al mostrar rspaldos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void RespaldarConfiguracionWeb()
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
				string cmdText = "DELETE FROM parametrosgloL";
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorwebB);
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
				string text = "INSERT INTO parametrosgloL (laboratorio, licencia, serie, servidor, instancia1, instancia2, instancia3, ayuda, bloqueo, digito, cedulaobl, centroobl, sexoobl, edadobl, idpac, prestacion, generico, docpago, docingreso, numeracion, orden, enter, valor, recepcion, planillah, mayusculas, iniciales, compuesto, satelite, subcarpetas, alternativo, nopagos, alterados, tipobloqueo, distribucion, redundantes, sinexs, vih, logo, frecuencias, alterI, alterS, criticoI, criticoS, marca, pagodirecto, acumulativo, version, actualizada, revision, finicio, multiple, integracion, auto, ";
				text += "maxht1, maxht2, maxhl1, maxhc2, ipweb, usuarioweb, accesoweb, idweb, subdominioweb, ipftp, usuarioftp, accesoftp) VALUES ('";
				text = text + oleDbDataReader["laboratorio"].ToString() + "', '" + oleDbDataReader["licencia"].ToString() + "', '" + oleDbDataReader["serie"].ToString() + "', '" + oleDbDataReader["servidor"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["instancia1"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["instancia2"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["instancia3"])) + ", '" + oleDbDataReader["ayuda"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["bloqueo"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["digito"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["cedulaobl"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["centroobl"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["sexoobl"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["edadobl"])) + ", '" + oleDbDataReader["idpac"].ToString() + "', '" + oleDbDataReader["prestacion"].ToString() + "', '" + oleDbDataReader["generico"].ToString() + "', '" + oleDbDataReader["docpago"].ToString() + "', '";
				text = text + oleDbDataReader["docingreso"].ToString() + "', '" + oleDbDataReader["numeracion"].ToString() + "', '" + oleDbDataReader["orden"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["enter"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["valor"])) + ", '" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["recepcion"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["planillah"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["mayusculas"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["iniciales"])) + ", '" + oleDbDataReader["compuesto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["satelite"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["subcarpetas"])) + ", " + Conversions.ToString(Conversions.ToInteger("alternativo")) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["nopagos"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["alterados"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["tipobloqueo"])) + ", '" + oleDbDataReader["distribucion"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["redundantes"])) + ", ";
				text = text + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["sinexs"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["vih"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["logo"])) + ", '" + oleDbDataReader["frecuencias"].ToString() + "', '" + oleDbDataReader["alterI"].ToString() + "', '" + oleDbDataReader["alterS"].ToString() + "', '" + oleDbDataReader["criticoI"].ToString() + "', '" + oleDbDataReader["criticoS"].ToString() + "', '" + oleDbDataReader["marca"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["pagodirecto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["acumulativo"])) + ", '" + oleDbDataReader["version"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["actualizada"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["revision"])) + ", '" + oleDbDataReader["finicio"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["multiple"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["integracion"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["auto"]));
				text = text + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["maxht1"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["maxht2"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["maxhl1"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["maxhc2"])) + ", '" + oleDbDataReader["ipweb"].ToString() + "', '" + oleDbDataReader["usuarioweb"].ToString() + "', '" + oleDbDataReader["accesoweb"].ToString() + "', '" + oleDbDataReader["idweb"].ToString() + "', '" + Conversions.ToInteger("subdominioweb") + "', '" + oleDbDataReader["ipftp"].ToString() + "', '" + oleDbDataReader["usuarioftp"].ToString() + "', '" + oleDbDataReader["accesoftp"].ToString() + "')";
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb);
				OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
			}
		}
	}

	public void RespaldarConfiguracionTxt()
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + "EXADEF~" + oleDbDataReader["codigo"].ToString() + "~" + oleDbDataReader["nombre"].ToString() + "~" + oleDbDataReader["letra"].ToString() + "~" + oleDbDataReader["sigla"].ToString() + "~" + oleDbDataReader["compacto"].ToString() + "~" + oleDbDataReader["generico"].ToString() + "~" + oleDbDataReader["seccion"].ToString() + "~" + oleDbDataReader["subseccion"].ToString() + "~" + oleDbDataReader["categoria"].ToString() + "~" + oleDbDataReader["adjunto"].ToString() + "~";
					text = text + oleDbDataReader["informe"].ToString() + "~" + oleDbDataReader["asociado1"].ToString() + "~" + oleDbDataReader["asociado2"].ToString() + "~" + oleDbDataReader["muestra"].ToString() + "~" + oleDbDataReader["habilitado"].ToString() + "~" + oleDbDataReader["derivado"].ToString() + "~" + oleDbDataReader["valorizado"].ToString() + "~" + oleDbDataReader["restringidosel"].ToString() + "~" + oleDbDataReader["restringidores"].ToString() + "~" + oleDbDataReader["restringidoimp"].ToString() + "~" + oleDbDataReader["restringidoest"].ToString() + "~" + oleDbDataReader["restringidoweb"].ToString() + "~" + oleDbDataReader["desglosable"].ToString() + "~" + oleDbDataReader["comunicable"].ToString() + "~";
					text = text + oleDbDataReader["entrega"].ToString() + "~" + oleDbDataReader["plazo"].ToString() + "~" + oleDbDataReader["aviso"].ToString() + "~" + oleDbDataReader["costoadj"].ToString() + "~" + oleDbDataReader["parametros"].ToString() + "~" + oleDbDataReader["elementos"].ToString() + "~" + oleDbDataReader["tipo"].ToString() + "~" + oleDbDataReader["prioridad"].ToString() + "~" + oleDbDataReader["repetible"].ToString() + "~";
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(oleDbDataReader["columnas"].ToString() + "~", oleDbDataReader["externalizable"].ToString()), "~"), oleDbDataReader["controlable"].ToString()), "~"), oleDbDataReader["recepcionable"].ToString()), "~"), oleDbDataReader["desvalidable"].ToString()), "~"), oleDbDataReader["factor"].ToString()), "~"), oleDbDataReader["replicas"].ToString()), "~"), oleDbDataReader["indicaciones"].ToString()), "~"), oleDbDataReader["urgente"].ToString()), "~"), oleDbDataReader["excluido"].ToString()), "~"), oleDbDataReader["cupos"].ToString()), "~"), oleDbDataReader["subgrupo"].ToString()), "~"), oleDbDataReader["estadistica"].ToString()), "~"), oleDbDataReader["seleccion"].ToString()), "~"), oleDbDataReader["rango"].ToString()), "~"), oleDbDataReader["integral"]), "!")));
				}
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL ORDER BY codigo", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					text = text + "EXADET~" + oleDbDataReader2["codigo"].ToString() + "~" + oleDbDataReader2["elemento"].ToString() + "~" + oleDbDataReader2["tipo"].ToString() + "~" + oleDbDataReader2["posicionx"].ToString() + "~" + oleDbDataReader2["posiciony"].ToString() + "~" + oleDbDataReader2["ingresox"].ToString() + "~" + oleDbDataReader2["ingresoy"].ToString() + "~";
					text = text + oleDbDataReader2["pertenencia"].ToString() + "~" + oleDbDataReader2["texto1"].ToString() + "~" + oleDbDataReader2["texto2"].ToString() + "~" + oleDbDataReader2["texto3"].ToString() + "~" + oleDbDataReader2["numero1"].ToString() + "~" + oleDbDataReader2["numero2"].ToString() + "~" + oleDbDataReader2["numero3"].ToString() + "~" + oleDbDataReader2["linea"].ToString() + "~";
					text = text + oleDbDataReader2["txt1"].ToString() + "~" + oleDbDataReader2["txt2"].ToString() + "~" + oleDbDataReader2["txt3"].ToString() + "~" + oleDbDataReader2["txt4"].ToString() + "~" + oleDbDataReader2["num1"].ToString() + "~" + oleDbDataReader2["num2"].ToString() + "~" + oleDbDataReader2["texto4"].ToString() + "~" + oleDbDataReader2["texto5"].ToString() + "~";
					text = text + oleDbDataReader2["predef1"].ToString() + "~" + oleDbDataReader2["predef2"].ToString() + "~" + oleDbDataReader2["predef3"].ToString() + "~" + oleDbDataReader2["predef4"].ToString() + "~" + oleDbDataReader2["predef5"].ToString() + "~" + oleDbDataReader2["predef6"].ToString() + "~" + oleDbDataReader2["predef7"].ToString() + "~" + oleDbDataReader2["predef8"].ToString() + "~" + oleDbDataReader2["predef9"].ToString() + "~" + oleDbDataReader2["predef10"].ToString() + "~";
					text = text + oleDbDataReader2["predef11"].ToString() + "~" + oleDbDataReader2["predef12"].ToString() + "~" + oleDbDataReader2["predef13"].ToString() + "~" + oleDbDataReader2["predef14"].ToString() + "~" + oleDbDataReader2["predef15"].ToString() + "~" + oleDbDataReader2["predef16"].ToString() + "~" + oleDbDataReader2["predef17"].ToString() + "~" + oleDbDataReader2["predef18"].ToString() + "~" + oleDbDataReader2["predef19"].ToString() + "~" + oleDbDataReader2["predef20"].ToString() + "~";
					text = text + oleDbDataReader2["predef21"].ToString() + "~" + oleDbDataReader2["predef22"].ToString() + "~" + oleDbDataReader2["predef23"].ToString() + "~" + oleDbDataReader2["predef24"].ToString() + "~" + oleDbDataReader2["predef25"].ToString() + "~" + oleDbDataReader2["predef26"].ToString() + "~" + oleDbDataReader2["predef27"].ToString() + "~" + oleDbDataReader2["predef28"].ToString() + "~" + oleDbDataReader2["predef29"].ToString() + "~" + oleDbDataReader2["predef30"].ToString() + "~";
					text = text + oleDbDataReader2["predef31"].ToString() + "~" + oleDbDataReader2["predef32"].ToString() + "~" + oleDbDataReader2["predef33"].ToString() + "~" + oleDbDataReader2["predef34"].ToString() + "~" + oleDbDataReader2["predef35"].ToString() + "~" + oleDbDataReader2["predef36"].ToString() + "~" + oleDbDataReader2["predef37"].ToString() + "~" + oleDbDataReader2["predef38"].ToString() + "~" + oleDbDataReader2["predef39"].ToString() + "~" + oleDbDataReader2["predef40"].ToString() + "~";
					text = text + oleDbDataReader2["predef41"].ToString() + "~" + oleDbDataReader2["predef42"].ToString() + "~" + oleDbDataReader2["predef43"].ToString() + "~" + oleDbDataReader2["predef44"].ToString() + "~" + oleDbDataReader2["predef45"].ToString() + "~" + oleDbDataReader2["predef46"].ToString() + "~" + oleDbDataReader2["predef47"].ToString() + "~" + oleDbDataReader2["predef48"].ToString() + "~" + oleDbDataReader2["predef49"].ToString() + "~" + oleDbDataReader2["predef50"].ToString() + "~";
					text = text + oleDbDataReader2["num3"].ToString() + "~" + oleDbDataReader2["num4"].ToString() + "~" + oleDbDataReader2["col"].ToString() + "~" + oleDbDataReader2["ajustex"].ToString() + "~" + oleDbDataReader2["ajustey"].ToString() + "~" + oleDbDataReader2["texto6"].ToString() + "~" + oleDbDataReader2["texto7"].ToString() + "~" + oleDbDataReader2["numero4"].ToString() + "~" + oleDbDataReader2["num5"].ToString() + "~" + oleDbDataReader2["num6"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenescosL ORDER BY codigo", oleDbConnection3);
		using (oleDbConnection3)
		{
			oleDbConnection3.Open();
			OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
			if (oleDbDataReader3.HasRows)
			{
				while (oleDbDataReader3.Read())
				{
					text = text + "EXACOS~" + oleDbDataReader3["codigo"].ToString() + "~" + oleDbDataReader3["lista"].ToString() + "~" + oleDbDataReader3["valor"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM elementosinfL ORDER BY seccion, conjunto, elemento", oleDbConnection4);
		using (oleDbConnection4)
		{
			oleDbConnection4.Open();
			OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
			if (oleDbDataReader4.HasRows)
			{
				while (oleDbDataReader4.Read())
				{
					text = text + "ELEINF~" + oleDbDataReader4["conjunto"].ToString() + "~" + oleDbDataReader4["elemento"].ToString() + "~" + oleDbDataReader4["numero"].ToString() + "~" + oleDbDataReader4["nombre"].ToString() + "~" + oleDbDataReader4["tipo"].ToString() + "~" + oleDbDataReader4["seccion"].ToString() + "~" + oleDbDataReader4["posicionx"].ToString() + "~" + oleDbDataReader4["posiciony"].ToString() + "~" + oleDbDataReader4["ajustex"].ToString() + "~" + oleDbDataReader4["ajustey"].ToString() + "~" + oleDbDataReader4["formato"].ToString() + "~" + oleDbDataReader4["contenido"].ToString() + "~" + oleDbDataReader4["ubicacion"].ToString() + "~" + oleDbDataReader4["habilitado"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM elementos1L ORDER BY codigo", oleDbConnection5);
		using (oleDbConnection5)
		{
			oleDbConnection5.Open();
			OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
			if (oleDbDataReader5.HasRows)
			{
				while (oleDbDataReader5.Read())
				{
					text = text + "ELE1~" + oleDbDataReader5["codigo"].ToString() + "~" + oleDbDataReader5["nombre"].ToString() + "~" + oleDbDataReader5["sigla"].ToString() + "~" + oleDbDataReader5["compacto"].ToString() + "~" + oleDbDataReader5["habilitado"].ToString() + "~" + oleDbDataReader5["selecto"].ToString() + "~" + oleDbDataReader5["inicial"].ToString() + "~" + oleDbDataReader5["cupo"].ToString() + "~" + oleDbDataReader5["alternativa"].ToString() + "~" + oleDbDataReader5["comportamientoweb"].ToString() + "~" + oleDbDataReader5["formato"].ToString() + "~" + oleDbDataReader5["formatoweb"].ToString() + "~" + oleDbDataReader5["base"].ToString() + "~" + oleDbDataReader5["bloqueo"].ToString() + "~" + oleDbDataReader5["grupo"].ToString() + "~";
					text = text + oleDbDataReader5["asociado1"].ToString() + "~" + oleDbDataReader5["asociado2"].ToString() + "~" + oleDbDataReader5["asociado3"].ToString() + "~" + oleDbDataReader5["asociado4"].ToString() + "~" + oleDbDataReader5["asociado5"].ToString() + "~" + oleDbDataReader5["asociado6"].ToString() + "~" + oleDbDataReader5["asociado7"].ToString() + "~" + oleDbDataReader5["asociado8"].ToString() + "~" + oleDbDataReader5["asociado9"].ToString() + "~" + oleDbDataReader5["asociado10"].ToString() + "~";
					text = text + oleDbDataReader5["asociado11"].ToString() + "~" + oleDbDataReader5["asociado12"].ToString() + "~" + oleDbDataReader5["asociado13"].ToString() + "~" + oleDbDataReader5["asociado14"].ToString() + "~" + oleDbDataReader5["asociado15"].ToString() + "~" + oleDbDataReader5["asociado16"].ToString() + "~" + oleDbDataReader5["asociado17"].ToString() + "~" + oleDbDataReader5["asociado18"].ToString() + "~" + oleDbDataReader5["asociado19"].ToString() + "~" + oleDbDataReader5["asociado20"].ToString() + "~";
					text = text + oleDbDataReader5["asociado21"].ToString() + "~" + oleDbDataReader5["asociado22"].ToString() + "~" + oleDbDataReader5["asociado23"].ToString() + "~" + oleDbDataReader5["asociado24"].ToString() + "~" + oleDbDataReader5["asociado25"].ToString() + "~" + oleDbDataReader5["asociado26"].ToString() + "~" + oleDbDataReader5["asociado27"].ToString() + "~" + oleDbDataReader5["asociado28"].ToString() + "~" + oleDbDataReader5["asociado29"].ToString() + "~" + oleDbDataReader5["asociado30"].ToString() + "~";
					text = text + oleDbDataReader5["asociado31"].ToString() + "~" + oleDbDataReader5["asociado32"].ToString() + "~" + oleDbDataReader5["asociado33"].ToString() + "~" + oleDbDataReader5["asociado34"].ToString() + "~" + oleDbDataReader5["asociado35"].ToString() + "~" + oleDbDataReader5["asociado36"].ToString() + "~" + oleDbDataReader5["asociado37"].ToString() + "~" + oleDbDataReader5["asociado38"].ToString() + "~" + oleDbDataReader5["asociado39"].ToString() + "~" + oleDbDataReader5["asociado40"].ToString() + "~";
					text = text + oleDbDataReader5["asociado41"].ToString() + "~" + oleDbDataReader5["asociado42"].ToString() + "~" + oleDbDataReader5["asociado43"].ToString() + "~" + oleDbDataReader5["asociado44"].ToString() + "~" + oleDbDataReader5["asociado45"].ToString() + "~" + oleDbDataReader5["asociado46"].ToString() + "~" + oleDbDataReader5["asociado47"].ToString() + "~" + oleDbDataReader5["asociado48"].ToString() + "~" + oleDbDataReader5["asociado49"].ToString() + "~" + oleDbDataReader5["asociado50"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM elementosdetL ORDER BY numero, codigo", oleDbConnection6);
		using (oleDbConnection6)
		{
			oleDbConnection6.Open();
			OleDbDataReader oleDbDataReader6 = oleDbCommand6.ExecuteReader();
			if (oleDbDataReader6.HasRows)
			{
				while (oleDbDataReader6.Read())
				{
					text = text + "ELEDET~" + oleDbDataReader6["numero"].ToString() + "~" + oleDbDataReader6["codigo"].ToString() + "~" + oleDbDataReader6["nombre"].ToString() + "~" + oleDbDataReader6["sigla"].ToString() + "~" + oleDbDataReader6["compacto"].ToString() + "~" + oleDbDataReader6["habilitado"].ToString() + "~" + oleDbDataReader6["selecto"].ToString() + "~" + oleDbDataReader6["inicial"].ToString() + "~" + oleDbDataReader6["cupo"].ToString() + "~" + oleDbDataReader6["alternativa"].ToString() + "~" + oleDbDataReader6["formato"].ToString() + "~" + oleDbDataReader6["base"].ToString() + "~" + oleDbDataReader6["grupo"].ToString() + "~" + oleDbDataReader6["posicion"].ToString() + "~";
					text = text + oleDbDataReader6["asociado1"].ToString() + "~" + oleDbDataReader6["asociado2"].ToString() + "~" + oleDbDataReader6["asociado3"].ToString() + "~" + oleDbDataReader6["asociado4"].ToString() + "~" + oleDbDataReader6["asociado5"].ToString() + "~" + oleDbDataReader6["asociado6"].ToString() + "~" + oleDbDataReader6["asociado7"].ToString() + "~" + oleDbDataReader6["asociado8"].ToString() + "~" + oleDbDataReader6["asociado9"].ToString() + "~" + oleDbDataReader6["asociado10"].ToString() + "~";
					text = text + oleDbDataReader6["asociado11"].ToString() + "~" + oleDbDataReader6["asociado12"].ToString() + "~" + oleDbDataReader6["asociado13"].ToString() + "~" + oleDbDataReader6["asociado14"].ToString() + "~" + oleDbDataReader6["asociado15"].ToString() + "~" + oleDbDataReader6["asociado16"].ToString() + "~" + oleDbDataReader6["asociado17"].ToString() + "~" + oleDbDataReader6["asociado18"].ToString() + "~" + oleDbDataReader6["asociado19"].ToString() + "~" + oleDbDataReader6["asociado20"].ToString() + "~";
					text = text + oleDbDataReader6["asociado21"].ToString() + "~" + oleDbDataReader6["asociado22"].ToString() + "~" + oleDbDataReader6["asociado23"].ToString() + "~" + oleDbDataReader6["asociado24"].ToString() + "~" + oleDbDataReader6["asociado25"].ToString() + "~" + oleDbDataReader6["asociado26"].ToString() + "~" + oleDbDataReader6["asociado27"].ToString() + "~" + oleDbDataReader6["asociado28"].ToString() + "~" + oleDbDataReader6["asociado29"].ToString() + "~" + oleDbDataReader6["asociado30"].ToString() + "~";
					text = text + oleDbDataReader6["asociado31"].ToString() + "~" + oleDbDataReader6["asociado32"].ToString() + "~" + oleDbDataReader6["asociado33"].ToString() + "~" + oleDbDataReader6["asociado34"].ToString() + "~" + oleDbDataReader6["asociado35"].ToString() + "~" + oleDbDataReader6["asociado36"].ToString() + "~" + oleDbDataReader6["asociado37"].ToString() + "~" + oleDbDataReader6["asociado38"].ToString() + "~" + oleDbDataReader6["asociado39"].ToString() + "~" + oleDbDataReader6["asociado40"].ToString() + "~";
					text = text + oleDbDataReader6["asociado41"].ToString() + "~" + oleDbDataReader6["asociado42"].ToString() + "~" + oleDbDataReader6["asociado43"].ToString() + "~" + oleDbDataReader6["asociado44"].ToString() + "~" + oleDbDataReader6["asociado45"].ToString() + "~" + oleDbDataReader6["asociado46"].ToString() + "~" + oleDbDataReader6["asociado47"].ToString() + "~" + oleDbDataReader6["asociado48"].ToString() + "~" + oleDbDataReader6["asociado49"].ToString() + "~" + oleDbDataReader6["asociado50"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM elementosdefL ORDER BY numero", oleDbConnection7);
		using (oleDbConnection7)
		{
			oleDbConnection7.Open();
			OleDbDataReader oleDbDataReader7 = oleDbCommand7.ExecuteReader();
			if (oleDbDataReader7.HasRows)
			{
				while (oleDbDataReader7.Read())
				{
					text = text + "ELEDEF~" + oleDbDataReader7["numero"].ToString() + "~" + oleDbDataReader7["nombre"].ToString() + "~" + oleDbDataReader7["tipo"].ToString() + "~" + oleDbDataReader7["posicion"].ToString() + "~" + oleDbDataReader7["activo"].ToString() + "~" + oleDbDataReader7["obligatorio"].ToString() + "~" + oleDbDataReader7["informe"].ToString() + "~" + oleDbDataReader7["costo"].ToString() + "~" + oleDbDataReader7["barra"].ToString() + "~" + oleDbDataReader7["listado"].ToString() + oleDbDataReader7["columna"].ToString() + "~" + oleDbDataReader7["estadistica"].ToString() + "~" + oleDbDataReader7["asociados"].ToString() + "~" + oleDbDataReader7["resultados"].ToString() + "~" + oleDbDataReader7["ingreso"].ToString() + "~" + oleDbDataReader7["plural"].ToString() + "~" + oleDbDataReader7["ingresos"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM analizadoresL", oleDbConnection8);
		using (oleDbConnection8)
		{
			oleDbConnection8.Open();
			OleDbDataReader oleDbDataReader8 = oleDbCommand8.ExecuteReader();
			if (oleDbDataReader8.HasRows)
			{
				while (oleDbDataReader8.Read())
				{
					text = text + "AADEF~" + oleDbDataReader8["nombre"].ToString() + "~" + oleDbDataReader8["sigla"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM instanciasdefL ORDER BY instancia", oleDbConnection9);
		using (oleDbConnection9)
		{
			oleDbConnection9.Open();
			OleDbDataReader oleDbDataReader9 = oleDbCommand9.ExecuteReader();
			if (oleDbDataReader9.HasRows)
			{
				while (oleDbDataReader9.Read())
				{
					text = text + "INSDEF~" + oleDbDataReader9["instancia"].ToString() + "~" + oleDbDataReader9["estacion"].ToString() + "~" + oleDbDataReader9["analizador"].ToString() + "~" + oleDbDataReader9["numero"].ToString() + "~" + oleDbDataReader9["conexion"].ToString() + "~" + oleDbDataReader9["registro"].ToString() + "~" + oleDbDataReader9["digitos"].ToString() + "~" + oleDbDataReader9["carga"].ToString() + "~" + oleDbDataReader9["protocolo"].ToString() + "~" + oleDbDataReader9["puerto"].ToString() + "~" + oleDbDataReader9["parametros"].ToString() + "~" + oleDbDataReader9["ubicacion"].ToString() + "~" + oleDbDataReader9["posicion"].ToString() + "~" + oleDbDataReader9["adicional"].ToString() + "~" + oleDbDataReader9["control1"].ToString() + "~" + oleDbDataReader9["control2"].ToString() + "~" + oleDbDataReader9["control3"].ToString() + "~" + oleDbDataReader9["perfil"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand10 = new OleDbCommand("SELECT * FROM instanciasdetL ORDER BY instancia, linea", oleDbConnection10);
		using (oleDbConnection10)
		{
			oleDbConnection10.Open();
			OleDbDataReader oleDbDataReader10 = oleDbCommand10.ExecuteReader();
			if (oleDbDataReader10.HasRows)
			{
				while (oleDbDataReader10.Read())
				{
					text = text + "INSDET~" + oleDbDataReader10["instancia"].ToString() + "~" + oleDbDataReader10["estacion"].ToString() + "~" + oleDbDataReader10["linea"].ToString() + "~" + oleDbDataReader10["parametro"].ToString() + "~" + oleDbDataReader10["codigo"].ToString() + "~" + oleDbDataReader10["posicion"].ToString() + "~" + oleDbDataReader10["caracteres"].ToString() + "~" + oleDbDataReader10["idtec"].ToString() + "~" + oleDbDataReader10["carga"].ToString() + "~" + oleDbDataReader10["resultado"].ToString() + "~" + oleDbDataReader10["formato"].ToString() + "~" + oleDbDataReader10["habilitado"].ToString() + "~" + oleDbDataReader10["categoria"].ToString() + "~" + oleDbDataReader10["tipo"].ToString() + "~" + oleDbDataReader10["examen"].ToString() + "~" + oleDbDataReader10["validable"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM usuariosL ORDER BY codigo", oleDbConnection11);
		using (oleDbConnection11)
		{
			oleDbConnection11.Open();
			OleDbDataReader oleDbDataReader11 = oleDbCommand11.ExecuteReader();
			if (oleDbDataReader11.HasRows)
			{
				while (oleDbDataReader11.Read())
				{
					text = text + "USUDEF~" + oleDbDataReader11["codigo"].ToString() + "~" + oleDbDataReader11["nombre"].ToString() + "~" + oleDbDataReader11["acceso"].ToString() + "~" + oleDbDataReader11["perfil"].ToString() + "~" + oleDbDataReader11["registro1"].ToString() + "~" + oleDbDataReader11["registro2"].ToString() + "~" + oleDbDataReader11["registro3"].ToString() + "~" + oleDbDataReader11["formato"].ToString() + "~" + oleDbDataReader11["admin"].ToString() + "~" + oleDbDataReader11["ingresos"].ToString() + "~";
					text = text + oleDbDataReader11["habilitado"].ToString() + "~" + oleDbDataReader11["ubicacion"].ToString() + "~" + oleDbDataReader11["funcion"].ToString() + "~" + oleDbDataReader11["correo"].ToString() + "~" + oleDbDataReader11["clave"].ToString() + "~" + oleDbDataReader11["predeterminado"].ToString() + "!";
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			string text2 = "configuracion.lab";
			string text3 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text3 = "C:\\Nobel1.0\\data";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text3 = "C:\\Neolab2.0\\data";
			}
			StreamWriter streamWriter = new StreamWriter(text3 + "\\" + text2);
			streamWriter.WriteLine(text);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			MessageBox.Show("archivo generado: " + text3 + "\\" + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public void RespaldarConfiguracionAcc()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidormdb);
		oleDbConnection.Open();
		if (CHBorrar.Checked)
		{
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE * FROM imagenesL", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM imagenesL ORDER BY id", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "";
					string text2 = "INSERT INTO imagenesL (id, tipo, descripcion, imagen) VALUES (" + oleDbDataReader["id"].ToString() + ", '" + oleDbDataReader["tipo"].ToString() + "', '" + oleDbDataReader["descripcion"].ToString() + "', '";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
					{
						byte[] array = (byte[])oleDbDataReader["imagen"];
						int num = Information.UBound(array);
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							text = text + array[num2] + ";";
							num2 = checked(num2 + 1);
						}
					}
					text2 = text2 + text + "')";
					OleDbCommand oleDbCommand3 = new OleDbCommand(text2, oleDbConnection);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				}
			}
		}
		oleDbConnection.Close();
	}

	public void RespaldarIngresosWeb(DateTime fdesde, DateTime fhasta)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE fabsoluta>=" + Conversions.ToString(Class4.FAbsolutaF(fdesde)) + " AND fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(fhasta)), oleDbConnection);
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
					string text = oleDbDataReader["tabla"].ToString();
					int num2 = Conversions.ToInteger(oleDbDataReader["unico"]);
					int num3 = Conversions.ToInteger(oleDbDataReader["idpaciente"]);
					string cmdText = "DELETE FROM ordenesL WHERE unico= " + Conversions.ToString(num2);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(num2);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num2);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(num3);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					string text2 = "INSERT INTO ordenesL (unico, diario, mensual, anual, gunico, gdiario, gmensual, ganual, manual, dd, mm, aa, tabla, idpaciente) VALUES(";
					text2 = text2 + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["diario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["mensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["anual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gunico"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gdiario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gmensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["ganual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["manual"])) + ", ";
					text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["dd"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["mm"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["aa"])) + ", '" + oleDbDataReader["tabla"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"])) + ")";
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand3 = new OleDbCommand(text2, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(num2), oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand4.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							text2 = "INSERT INTO ordenesL" + text + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, obs, urgente, estado, examenes) VALUES (";
							text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["idpaciente"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["fatencion"])) + ", '" + oleDbDataReader2["fh3d"].ToString() + "', '" + oleDbDataReader2["fecha"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"])) + ", '" + oleDbDataReader2["elemento1"].ToString() + "', '" + oleDbDataReader2["elemento5"].ToString() + "', '" + oleDbDataReader2["elemento6"].ToString() + "', '" + oleDbDataReader2["elemento7"].ToString() + "', '" + oleDbDataReader2["elemento8"].ToString() + "', '" + oleDbDataReader2["elemento9"].ToString() + "', '" + oleDbDataReader2["elemento10"].ToString() + "', '";
							text2 = text2 + oleDbDataReader2["obs"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["urgente"])) + ", '" + oleDbDataReader2["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["examenes"])) + ")";
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorweb);
							OleDbCommand oleDbCommand5 = new OleDbCommand(text2, oleDbConnection5);
							oleDbConnection5.Open();
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
							oleDbConnection5.Close();
							OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num2), oleDbConnection6);
							using (oleDbConnection6)
							{
								oleDbConnection6.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand6.ExecuteReader();
								if (oleDbDataReader3.HasRows)
								{
									while (oleDbDataReader3.Read())
									{
										int num4 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
										text2 = "INSERT INTO peticionesL" + text + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, ";
										int num5 = num4;
										int num6 = 1;
										while (true)
										{
											int num7 = num6;
											int num8 = num5;
											if (num7 > num8)
											{
												break;
											}
											text2 = text2 + "resultado" + num6 + ", ";
											num6++;
										}
										text2 = text2 + "registro VALUES(" + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])) + ", '" + oleDbDataReader3["examen"].ToString() + "', '" + oleDbDataReader3["obs"].ToString() + "', '" + oleDbDataReader3["muestra"].ToString() + "', '" + oleDbDataReader3["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["impreso"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["transmitido"])) + ", ";
										text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["costo"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["pago"])) + ", '" + oleDbDataReader3["forma"].ToString() + "', '" + oleDbDataReader3["prestador"].ToString() + "', '" + oleDbDataReader3["documento"].ToString() + "', '" + oleDbDataReader3["fpago"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["alterado"])) + ", " + Conversions.ToString(num4) + ", '";
										int num9 = num4;
										int num10 = 1;
										while (true)
										{
											int num11 = num10;
											int num8 = num9;
											if (num11 > num8)
											{
												break;
											}
											text2 = text2 + oleDbDataReader3[num10 - 1 + 17].ToString() + "', '";
											num10++;
										}
										text2 = text2 + oleDbDataReader3["registro"].ToString() + "')";
										OleDbConnection oleDbConnection7 = new OleDbConnection(servidorweb);
										OleDbCommand oleDbCommand7 = new OleDbCommand(text2, oleDbConnection7);
										oleDbConnection7.Open();
										object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
										oleDbConnection7.Close();
									}
								}
							}
						}
					}
					OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(num3), oleDbConnection8);
					using (oleDbConnection8)
					{
						oleDbConnection8.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand8.ExecuteReader();
						if (oleDbDataReader4.HasRows)
						{
							oleDbDataReader4.Read();
							text2 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) VALUES(";
							text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["id"])) + ", '" + oleDbDataReader4["cedula"].ToString() + "', '" + oleDbDataReader4["nombre"].ToString() + "', '" + oleDbDataReader4["sexo"].ToString() + "', '" + oleDbDataReader4["fnacimiento"].ToString() + "', '" + oleDbDataReader4["edad"].ToString() + "', '" + oleDbDataReader4["getario"].ToString() + "', '" + oleDbDataReader4["alternativo"].ToString() + "', '";
							text2 = text2 + oleDbDataReader4["elemento11"].ToString() + "', '" + oleDbDataReader4["elemento12"].ToString() + "', '" + oleDbDataReader4["elemento13"].ToString() + "', '" + oleDbDataReader4["elemento14"].ToString() + "', '" + oleDbDataReader4["elemento15"].ToString() + "', '" + oleDbDataReader4["fingreso"].ToString() + "')";
							OleDbConnection oleDbConnection9 = new OleDbConnection(servidorweb);
							OleDbCommand oleDbCommand9 = new OleDbCommand(text2, oleDbConnection9);
							oleDbConnection9.Open();
							object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand9.ExecuteScalar());
							oleDbConnection9.Close();
						}
					}
					num += 10;
					if (num == 110)
					{
						num = 10;
					}
					TSPB.Value = num;
				}
			}
		}
	}

	public void RespaldarIngresosWebAA(DateTime fdesde, DateTime fhasta)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE fabsoluta>=" + Conversions.ToString(Class4.FAbsolutaF(fdesde)) + " AND fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(fhasta)), oleDbConnection);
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
					string text = oleDbDataReader["tabla"].ToString();
					int num2 = Conversions.ToInteger(oleDbDataReader["unico"]);
					int num3 = Conversions.ToInteger(oleDbDataReader["idpaciente"]);
					string cmdText = "DELETE FROM ordenesL WHERE unico= " + Conversions.ToString(num2);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(num2);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num2);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					cmdText = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(num3);
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					string text2 = "INSERT INTO ordenesL (unico, diario, mensual, anual, gunico, gdiario, gmensual, ganual, manual, dd, mm, aa, tabla, idpaciente) VALUES(";
					text2 = text2 + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["diario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["mensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["anual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gunico"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gdiario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["gmensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["ganual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["manual"])) + ", ";
					text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["dd"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["mm"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["aa"])) + ", '" + oleDbDataReader["tabla"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"])) + ")";
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand3 = new OleDbCommand(text2, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(num2), oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand4.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							text2 = "INSERT INTO ordenesL" + text + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, obs, urgente, estado, examenes) VALUES (";
							text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["idpaciente"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["fatencion"])) + ", '" + oleDbDataReader2["fh3d"].ToString() + "', '" + oleDbDataReader2["fecha"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"])) + ", '" + oleDbDataReader2["elemento1"].ToString() + "', '" + oleDbDataReader2["elemento5"].ToString() + "', '" + oleDbDataReader2["elemento6"].ToString() + "', '" + oleDbDataReader2["elemento7"].ToString() + "', '" + oleDbDataReader2["elemento8"].ToString() + "', '" + oleDbDataReader2["elemento9"].ToString() + "', '" + oleDbDataReader2["elemento10"].ToString() + "', '";
							text2 = text2 + oleDbDataReader2["obs"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["urgente"])) + ", '" + oleDbDataReader2["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["examenes"])) + ")";
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorweb);
							OleDbCommand oleDbCommand5 = new OleDbCommand(text2, oleDbConnection5);
							oleDbConnection5.Open();
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
							oleDbConnection5.Close();
							OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(num2), oleDbConnection6);
							using (oleDbConnection6)
							{
								oleDbConnection6.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand6.ExecuteReader();
								if (oleDbDataReader3.HasRows)
								{
									while (oleDbDataReader3.Read())
									{
										int num4 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
										text2 = "INSERT INTO peticionesL" + text + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, ";
										int num5 = num4;
										int num6 = 1;
										while (true)
										{
											int num7 = num6;
											int num8 = num5;
											if (num7 > num8)
											{
												break;
											}
											text2 = text2 + "resultado" + num6 + ", ";
											num6++;
										}
										text2 = text2 + "registro VALUES(" + Conversions.ToString(num2) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])) + ", '" + oleDbDataReader3["examen"].ToString() + "', '" + oleDbDataReader3["obs"].ToString() + "', '" + oleDbDataReader3["muestra"].ToString() + "', '" + oleDbDataReader3["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["impreso"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["transmitido"])) + ", ";
										text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["costo"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["pago"])) + ", '" + oleDbDataReader3["forma"].ToString() + "', '" + oleDbDataReader3["prestador"].ToString() + "', '" + oleDbDataReader3["documento"].ToString() + "', '" + oleDbDataReader3["fpago"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["alterado"])) + ", " + Conversions.ToString(num4) + ", '";
										int num9 = num4;
										int num10 = 1;
										while (true)
										{
											int num11 = num10;
											int num8 = num9;
											if (num11 > num8)
											{
												break;
											}
											text2 = text2 + oleDbDataReader3[num10 - 1 + 17].ToString() + "', '";
											num10++;
										}
										text2 = text2 + oleDbDataReader3["registro"].ToString() + "')";
										OleDbConnection oleDbConnection7 = new OleDbConnection(servidorweb);
										OleDbCommand oleDbCommand7 = new OleDbCommand(text2, oleDbConnection7);
										oleDbConnection7.Open();
										object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
										oleDbConnection7.Close();
									}
								}
							}
						}
					}
					OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(num3), oleDbConnection8);
					using (oleDbConnection8)
					{
						oleDbConnection8.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand8.ExecuteReader();
						if (oleDbDataReader4.HasRows)
						{
							oleDbDataReader4.Read();
							text2 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) VALUES(";
							text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["id"])) + ", '" + oleDbDataReader4["cedula"].ToString() + "', '" + oleDbDataReader4["nombre"].ToString() + "', '" + oleDbDataReader4["sexo"].ToString() + "', '" + oleDbDataReader4["fnacimiento"].ToString() + "', '" + oleDbDataReader4["edad"].ToString() + "', '" + oleDbDataReader4["getario"].ToString() + "', '" + oleDbDataReader4["alternativo"].ToString() + "', '";
							text2 = text2 + oleDbDataReader4["elemento11"].ToString() + "', '" + oleDbDataReader4["elemento12"].ToString() + "', '" + oleDbDataReader4["elemento13"].ToString() + "', '" + oleDbDataReader4["elemento14"].ToString() + "', '" + oleDbDataReader4["elemento15"].ToString() + "', '" + oleDbDataReader4["fingreso"].ToString() + "')";
							OleDbConnection oleDbConnection9 = new OleDbConnection(servidorweb);
							OleDbCommand oleDbCommand9 = new OleDbCommand(text2, oleDbConnection9);
							oleDbConnection9.Open();
							object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand9.ExecuteScalar());
							oleDbConnection9.Close();
						}
					}
					num += 10;
					if (num == 110)
					{
						num = 10;
					}
					TSPB.Value = num;
				}
			}
		}
	}

	public void RespaldarIngresosTxt(DateTime desde, DateTime hasta)
	{
		string text = "";
		checked
		{
			int num = desde.Year * 10000 + desde.Month * 100 + desde.Day;
			int num2 = hasta.Year * 10000 + hasta.Month * 100 + hasta.Day;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE fabsoluta>= " + Conversions.ToString(num) + " AND fabsoluta<= " + Conversions.ToString(num2) + " ORDER BY fabsoluta, unico", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						text = text + "ORD~" + oleDbDataReader["diario"].ToString() + "~" + oleDbDataReader["mensual"].ToString() + "~" + oleDbDataReader["semanal"].ToString() + "~" + oleDbDataReader["anual"].ToString() + "~" + oleDbDataReader["unico"].ToString() + "~";
						text = text + oleDbDataReader["gdiario"].ToString() + "~" + oleDbDataReader["gmensual"].ToString() + "~" + oleDbDataReader["gsemanal"].ToString() + "~" + oleDbDataReader["ganual"].ToString() + "~" + oleDbDataReader["gunico"].ToString() + "~";
						text = text + oleDbDataReader["externo"].ToString() + "~" + oleDbDataReader["manual"].ToString() + "~" + oleDbDataReader["dd"].ToString() + "~" + oleDbDataReader["ss"].ToString() + "~" + oleDbDataReader["mm"].ToString() + "~" + oleDbDataReader["aa"].ToString() + "~" + oleDbDataReader["idpaciente"].ToString() + "~" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader["fabsoluta"].ToString() + "~" + oleDbDataReader["interno"].ToString() + "!";
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString(), oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									text = text + "ORD" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader2["idpaciente"].ToString() + "~" + oleDbDataReader2["fatencion"].ToString() + "~" + oleDbDataReader2["fh3d"].ToString() + "~" + oleDbDataReader2["fecha"].ToString() + "~" + oleDbDataReader2["unico"].ToString() + "~" + oleDbDataReader2["orden"].ToString() + "~" + oleDbDataReader2["elemento1"].ToString() + "~" + oleDbDataReader2["elemento5"].ToString() + "~" + oleDbDataReader2["elemento6"].ToString() + "~" + oleDbDataReader2["elemento7"].ToString() + "~" + oleDbDataReader2["elemento8"].ToString() + "~" + oleDbDataReader2["elemento9"].ToString() + "~" + oleDbDataReader2["elemento10"].ToString() + "~" + oleDbDataReader2["elemento16"].ToString() + "~" + oleDbDataReader2["cuenta"].ToString() + "~" + oleDbDataReader2["estado"].ToString() + "~" + oleDbDataReader2["obs"].ToString() + "~" + oleDbDataReader2["urgente"].ToString() + "~" + oleDbDataReader2["examenes"].ToString() + "~" + oleDbDataReader2["validados"].ToString() + "~" + oleDbDataReader2["transmitidos"].ToString() + "~" + oleDbDataReader2["indiceweb"].ToString() + "!";
								}
							}
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString() + " ORDER BY linea", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader3.HasRows)
							{
								while (oleDbDataReader3.Read())
								{
									text = text + "PET" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader3["unico"].ToString() + "~" + oleDbDataReader3["linea"].ToString() + "~" + oleDbDataReader3["examen"].ToString() + "~" + oleDbDataReader3["obs"].ToString() + "~" + oleDbDataReader3["muestra"].ToString() + "~" + oleDbDataReader3["estado"].ToString() + "~" + oleDbDataReader3["impreso"].ToString() + "~" + oleDbDataReader3["transmitido"].ToString() + "~" + oleDbDataReader3["costo"].ToString() + "~" + oleDbDataReader3["pago"].ToString() + "~" + oleDbDataReader3["forma"].ToString() + "~" + oleDbDataReader3["prestador"].ToString() + "~" + oleDbDataReader3["documento"].ToString() + "~" + oleDbDataReader3["fpago"].ToString() + "~" + oleDbDataReader3["registro"].ToString() + "~" + oleDbDataReader3["alterado"].ToString() + "~" + oleDbDataReader3["etiquetas"].ToString() + "~" + oleDbDataReader3["condicion"].ToString() + "~" + oleDbDataReader3["lineas"].ToString() + "~";
									text = text + oleDbDataReader3["resultado1"].ToString() + "~" + oleDbDataReader3["resultado2"].ToString() + "~" + oleDbDataReader3["resultado3"].ToString() + "~" + oleDbDataReader3["resultado4"].ToString() + "~" + oleDbDataReader3["resultado5"].ToString() + "~" + oleDbDataReader3["resultado6"].ToString() + "~" + oleDbDataReader3["resultado7"].ToString() + "~" + oleDbDataReader3["resultado8"].ToString() + "~" + oleDbDataReader3["resultado9"].ToString() + "~" + oleDbDataReader3["resultado10"].ToString() + "~";
									text = text + oleDbDataReader3["resultado11"].ToString() + "~" + oleDbDataReader3["resultado12"].ToString() + "~" + oleDbDataReader3["resultado13"].ToString() + "~" + oleDbDataReader3["resultado14"].ToString() + "~" + oleDbDataReader3["resultado15"].ToString() + "~" + oleDbDataReader3["resultado16"].ToString() + "~" + oleDbDataReader3["resultado17"].ToString() + "~" + oleDbDataReader3["resultado18"].ToString() + "~" + oleDbDataReader3["resultado19"].ToString() + "~" + oleDbDataReader3["resultado20"].ToString() + "~";
									text = text + oleDbDataReader3["resultado21"].ToString() + "~" + oleDbDataReader3["resultado22"].ToString() + "~" + oleDbDataReader3["resultado23"].ToString() + "~" + oleDbDataReader3["resultado24"].ToString() + "~" + oleDbDataReader3["resultado25"].ToString() + "~" + oleDbDataReader3["resultado26"].ToString() + "~" + oleDbDataReader3["resultado27"].ToString() + "~" + oleDbDataReader3["resultado28"].ToString() + "~" + oleDbDataReader3["resultado29"].ToString() + "~" + oleDbDataReader3["resultado30"].ToString() + "~";
									text = text + oleDbDataReader3["resultado31"].ToString() + "~" + oleDbDataReader3["resultado32"].ToString() + "~" + oleDbDataReader3["resultado33"].ToString() + "~" + oleDbDataReader3["resultado34"].ToString() + "~" + oleDbDataReader3["resultado35"].ToString() + "~" + oleDbDataReader3["resultado36"].ToString() + "~" + oleDbDataReader3["resultado37"].ToString() + "~" + oleDbDataReader3["resultado38"].ToString() + "~" + oleDbDataReader3["resultado39"].ToString() + "~" + oleDbDataReader3["resultado40"].ToString() + "~";
									text = text + oleDbDataReader3["resultado41"].ToString() + "~" + oleDbDataReader3["resultado42"].ToString() + "~" + oleDbDataReader3["resultado43"].ToString() + "~" + oleDbDataReader3["resultado44"].ToString() + "~" + oleDbDataReader3["resultado45"].ToString() + "~" + oleDbDataReader3["resultado46"].ToString() + "~" + oleDbDataReader3["resultado47"].ToString() + "~" + oleDbDataReader3["resultado48"].ToString() + "~" + oleDbDataReader3["resultado49"].ToString() + "~" + oleDbDataReader3["resultado50"].ToString() + "!";
								}
							}
						}
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM logsL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString(), oleDbConnection4);
						using (oleDbConnection4)
						{
							oleDbConnection4.Open();
							OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
							if (oleDbDataReader4.HasRows)
							{
								while (oleDbDataReader4.Read())
								{
									text = text + "LOG" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader4["fecha"].ToString() + "~" + oleDbDataReader4["accion"].ToString() + "~" + oleDbDataReader4["detalle"].ToString() + "~" + oleDbDataReader4["unico"].ToString() + "~" + oleDbDataReader4["linea"].ToString() + "~" + oleDbDataReader4["usuario"].ToString() + "~" + oleDbDataReader4["estacion"].ToString() + "~" + oleDbDataReader4["secuencia"].ToString() + "!";
								}
							}
						}
					}
				}
			}
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				string text2 = "C:\\Nobel1.0\\data";
				string text3 = "atenciones(" + num + "-" + num2 + ").lab";
				StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text3);
				streamWriter.WriteLine(text);
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter.Dispose();
				MessageBox.Show("archivo generado: " + text2 + "\\" + text3, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void RespaldarIngresosAcc(DateTime desde, DateTime hasta)
	{
	}

	public void RespaldarIngresosTxtWeb(DateTime desde, DateTime hasta, bool auto = false)
	{
		string text = "";
		checked
		{
			int num = desde.Year * 10000 + desde.Month * 100 + desde.Day;
			int num2 = hasta.Year * 10000 + hasta.Month * 100 + hasta.Day;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE fabsoluta>= " + Conversions.ToString(num) + " AND fabsoluta<= " + Conversions.ToString(num2) + " ORDER BY fabsoluta, unico", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"])), oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									text = text + "PAC~" + oleDbDataReader2["id"].ToString() + "~" + oleDbDataReader2["nombre"].ToString() + "~" + oleDbDataReader2["cedula"].ToString() + "~" + oleDbDataReader2["fnacimiento"].ToString() + "~" + oleDbDataReader2["edad"].ToString() + "~" + oleDbDataReader2["sexo"].ToString() + "~" + oleDbDataReader2["elemento11"].ToString() + "~" + oleDbDataReader2["elemento12"].ToString() + "~" + oleDbDataReader2["elemento13"].ToString() + "~" + oleDbDataReader2["elemento14"].ToString() + "~" + oleDbDataReader2["elemento15"].ToString() + "!";
								}
							}
						}
						text = text + "ORD~" + oleDbDataReader["diario"].ToString() + "~" + oleDbDataReader["mensual"].ToString() + "~" + oleDbDataReader["semanal"].ToString() + "~" + oleDbDataReader["anual"].ToString() + "~" + oleDbDataReader["unico"].ToString() + "~";
						text = text + oleDbDataReader["gdiario"].ToString() + "~" + oleDbDataReader["gmensual"].ToString() + "~" + oleDbDataReader["gsemanal"].ToString() + "~" + oleDbDataReader["ganual"].ToString() + "~" + oleDbDataReader["gunico"].ToString() + "~";
						text = text + oleDbDataReader["externo"].ToString() + "~" + oleDbDataReader["manual"].ToString() + "~" + oleDbDataReader["dd"].ToString() + "~" + oleDbDataReader["ss"].ToString() + "~" + oleDbDataReader["mm"].ToString() + "~" + oleDbDataReader["aa"].ToString() + "~" + oleDbDataReader["idpaciente"].ToString() + "~" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader["fabsoluta"].ToString() + "~" + oleDbDataReader["interno"].ToString() + "!";
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString(), oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader3.HasRows)
							{
								while (oleDbDataReader3.Read())
								{
									text = text + "ORD" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader3["idpaciente"].ToString() + "~" + oleDbDataReader3["fatencion"].ToString() + "~" + oleDbDataReader3["fh3d"].ToString() + "~" + oleDbDataReader3["fecha"].ToString() + "~" + oleDbDataReader3["unico"].ToString() + "~" + oleDbDataReader3["orden"].ToString() + "~" + oleDbDataReader3["elemento1"].ToString() + "~" + oleDbDataReader3["elemento5"].ToString() + "~" + oleDbDataReader3["elemento6"].ToString() + "~" + oleDbDataReader3["elemento7"].ToString() + "~" + oleDbDataReader3["elemento8"].ToString() + "~" + oleDbDataReader3["elemento9"].ToString() + "~" + oleDbDataReader3["elemento10"].ToString() + "~" + oleDbDataReader3["elemento16"].ToString() + "~" + oleDbDataReader3["cuenta"].ToString() + "~" + oleDbDataReader3["estado"].ToString() + "~" + oleDbDataReader3["obs"].ToString() + "~" + oleDbDataReader3["urgente"].ToString() + "~" + oleDbDataReader3["examenes"].ToString() + "~" + oleDbDataReader3["validados"].ToString() + "~" + oleDbDataReader3["transmitidos"].ToString() + "~" + oleDbDataReader3["indiceweb"].ToString() + "~" + oleDbDataReader3["lista"].ToString() + "!";
								}
							}
						}
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString() + " ORDER BY linea", oleDbConnection4);
						using (oleDbConnection4)
						{
							oleDbConnection4.Open();
							OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
							if (oleDbDataReader4.HasRows)
							{
								while (oleDbDataReader4.Read())
								{
									text = text + "PET" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader4["unico"].ToString() + "~" + oleDbDataReader4["linea"].ToString() + "~" + oleDbDataReader4["examen"].ToString() + "~" + oleDbDataReader4["obs"].ToString() + "~" + oleDbDataReader4["muestra"].ToString() + "~" + oleDbDataReader4["estado"].ToString() + "~" + oleDbDataReader4["impreso"].ToString() + "~" + oleDbDataReader4["transmitido"].ToString() + "~" + oleDbDataReader4["costo"].ToString() + "~" + oleDbDataReader4["pago"].ToString() + "~" + oleDbDataReader4["forma"].ToString() + "~" + oleDbDataReader4["prestador"].ToString() + "~" + oleDbDataReader4["documento"].ToString() + "~" + oleDbDataReader4["fpago"].ToString() + "~" + oleDbDataReader4["registro"].ToString() + "~" + oleDbDataReader4["alterado"].ToString() + "~" + oleDbDataReader4["etiquetas"].ToString() + "~" + oleDbDataReader4["condicion"].ToString() + "~" + oleDbDataReader4["lineas"].ToString() + "~";
									text = text + oleDbDataReader4["resultado1"].ToString() + "~" + oleDbDataReader4["resultado2"].ToString() + "~" + oleDbDataReader4["resultado3"].ToString() + "~" + oleDbDataReader4["resultado4"].ToString() + "~" + oleDbDataReader4["resultado5"].ToString() + "~" + oleDbDataReader4["resultado6"].ToString() + "~" + oleDbDataReader4["resultado7"].ToString() + "~" + oleDbDataReader4["resultado8"].ToString() + "~" + oleDbDataReader4["resultado9"].ToString() + "~" + oleDbDataReader4["resultado10"].ToString() + "~";
									text = text + oleDbDataReader4["resultado11"].ToString() + "~" + oleDbDataReader4["resultado12"].ToString() + "~" + oleDbDataReader4["resultado13"].ToString() + "~" + oleDbDataReader4["resultado14"].ToString() + "~" + oleDbDataReader4["resultado15"].ToString() + "~" + oleDbDataReader4["resultado16"].ToString() + "~" + oleDbDataReader4["resultado17"].ToString() + "~" + oleDbDataReader4["resultado18"].ToString() + "~" + oleDbDataReader4["resultado19"].ToString() + "~" + oleDbDataReader4["resultado20"].ToString() + "~";
									text = text + oleDbDataReader4["resultado21"].ToString() + "~" + oleDbDataReader4["resultado22"].ToString() + "~" + oleDbDataReader4["resultado23"].ToString() + "~" + oleDbDataReader4["resultado24"].ToString() + "~" + oleDbDataReader4["resultado25"].ToString() + "~" + oleDbDataReader4["resultado26"].ToString() + "~" + oleDbDataReader4["resultado27"].ToString() + "~" + oleDbDataReader4["resultado28"].ToString() + "~" + oleDbDataReader4["resultado29"].ToString() + "~" + oleDbDataReader4["resultado30"].ToString() + "~";
									text = text + oleDbDataReader4["resultado31"].ToString() + "~" + oleDbDataReader4["resultado32"].ToString() + "~" + oleDbDataReader4["resultado33"].ToString() + "~" + oleDbDataReader4["resultado34"].ToString() + "~" + oleDbDataReader4["resultado35"].ToString() + "~" + oleDbDataReader4["resultado36"].ToString() + "~" + oleDbDataReader4["resultado37"].ToString() + "~" + oleDbDataReader4["resultado38"].ToString() + "~" + oleDbDataReader4["resultado39"].ToString() + "~" + oleDbDataReader4["resultado40"].ToString() + "~";
									text = text + oleDbDataReader4["resultado41"].ToString() + "~" + oleDbDataReader4["resultado42"].ToString() + "~" + oleDbDataReader4["resultado43"].ToString() + "~" + oleDbDataReader4["resultado44"].ToString() + "~" + oleDbDataReader4["resultado45"].ToString() + "~" + oleDbDataReader4["resultado46"].ToString() + "~" + oleDbDataReader4["resultado47"].ToString() + "~" + oleDbDataReader4["resultado48"].ToString() + "~" + oleDbDataReader4["resultado49"].ToString() + "~" + oleDbDataReader4["resultado50"].ToString() + "!";
								}
							}
						}
						OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM logsL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + oleDbDataReader["unico"].ToString(), oleDbConnection5);
						using (oleDbConnection5)
						{
							oleDbConnection5.Open();
							OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
							if (oleDbDataReader5.HasRows)
							{
								while (oleDbDataReader5.Read())
								{
									text = text + "LOG" + oleDbDataReader["tabla"].ToString() + "~" + oleDbDataReader5["fecha"].ToString() + "~" + oleDbDataReader5["accion"].ToString() + "~" + oleDbDataReader5["detalle"].ToString() + "~" + oleDbDataReader5["unico"].ToString() + "~" + oleDbDataReader5["linea"].ToString() + "~" + oleDbDataReader5["usuario"].ToString() + "~" + oleDbDataReader5["estacion"].ToString() + "~" + oleDbDataReader5["secuencia"].ToString() + "!";
								}
							}
						}
					}
				}
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text2 = "ingresos.lab";
			string text3 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text3 = "c:\\nobel1.0\\data\\";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text3 = "c:\\neolab2.0\\data\\";
			}
			File.WriteAllText(text3 + text2, text);
			if (!RBFtp.Checked)
			{
				return;
			}
			try
			{
				((ServerComputer)MyProject.Computer).Network.UploadFile(text3 + text2, "ftp://" + ipftp + "/" + subdominioftp + "/data/" + text2, usuarioftp, claveftp, false, 5000, UICancelOption.DoNothing);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (!auto)
				{
					MessageBox.Show(ex2.Message, "Interrupción al enviar archivo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				ProjectData.ClearProjectError();
			}
			if (!auto)
			{
				MessageBox.Show("archivo enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void RespaldarCostosTxtWeb(bool auto = false)
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + "EXADEF~" + oleDbDataReader["codigo"].ToString() + "~" + oleDbDataReader["nombre"].ToString() + "~" + oleDbDataReader["letra"].ToString() + "~" + oleDbDataReader["sigla"].ToString() + "~" + oleDbDataReader["compacto"].ToString() + "~" + oleDbDataReader["generico"].ToString() + "~" + oleDbDataReader["seccion"].ToString() + "~" + oleDbDataReader["subseccion"].ToString() + "~" + oleDbDataReader["categoria"].ToString() + "~" + oleDbDataReader["adjunto"].ToString() + "~";
					text = text + oleDbDataReader["informe"].ToString() + "~" + oleDbDataReader["asociado1"].ToString() + "~" + oleDbDataReader["asociado2"].ToString() + "~" + oleDbDataReader["muestra"].ToString() + "~" + oleDbDataReader["habilitado"].ToString() + "~" + oleDbDataReader["derivado"].ToString() + "~" + oleDbDataReader["valorizado"].ToString() + "~" + oleDbDataReader["restringidosel"].ToString() + "~" + oleDbDataReader["restringidores"].ToString() + "~" + oleDbDataReader["restringidoimp"].ToString() + "~" + oleDbDataReader["restringidoest"].ToString() + "~" + oleDbDataReader["restringidoweb"].ToString() + "~" + oleDbDataReader["desglosable"].ToString() + "~" + oleDbDataReader["comunicable"].ToString() + "~";
					text = text + oleDbDataReader["entrega"].ToString() + "~" + oleDbDataReader["plazo"].ToString() + "~" + oleDbDataReader["aviso"].ToString() + "~" + oleDbDataReader["costoadj"].ToString() + "~" + oleDbDataReader["parametros"].ToString() + "~" + oleDbDataReader["elementos"].ToString() + "~" + oleDbDataReader["tipo"].ToString() + "~" + oleDbDataReader["prioridad"].ToString() + "~" + oleDbDataReader["repetible"].ToString() + "~";
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(oleDbDataReader["columnas"].ToString() + "~", oleDbDataReader["externalizable"].ToString()), "~"), oleDbDataReader["controlable"].ToString()), "~"), oleDbDataReader["recepcionable"].ToString()), "~"), oleDbDataReader["desvalidable"].ToString()), "~"), oleDbDataReader["factor"].ToString()), "~"), oleDbDataReader["replicas"].ToString()), "~"), oleDbDataReader["indicaciones"].ToString()), "~"), oleDbDataReader["urgente"].ToString()), "~"), oleDbDataReader["excluido"].ToString()), "~"), oleDbDataReader["cupos"].ToString()), "~"), oleDbDataReader["subgrupo"].ToString()), "~"), oleDbDataReader["estadistica"].ToString()), "~"), oleDbDataReader["seleccion"].ToString()), "~"), oleDbDataReader["rango"].ToString()), "~"), oleDbDataReader["integral"]), "!")));
				}
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL ORDER BY codigo", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					text = text + "EXADET~" + oleDbDataReader2["codigo"].ToString() + "~" + oleDbDataReader2["elemento"].ToString() + "~" + oleDbDataReader2["tipo"].ToString() + "~" + oleDbDataReader2["posicionx"].ToString() + "~" + oleDbDataReader2["posiciony"].ToString() + "~" + oleDbDataReader2["ingresox"].ToString() + "~" + oleDbDataReader2["ingresoy"].ToString() + "~";
					text = text + oleDbDataReader2["pertenencia"].ToString() + "~" + oleDbDataReader2["texto1"].ToString() + "~" + oleDbDataReader2["texto2"].ToString() + "~" + oleDbDataReader2["texto3"].ToString() + "~" + oleDbDataReader2["numero1"].ToString() + "~" + oleDbDataReader2["numero2"].ToString() + "~" + oleDbDataReader2["numero3"].ToString() + "~" + oleDbDataReader2["linea"].ToString() + "~";
					text = text + oleDbDataReader2["txt1"].ToString() + "~" + oleDbDataReader2["txt2"].ToString() + "~" + oleDbDataReader2["txt3"].ToString() + "~" + oleDbDataReader2["txt4"].ToString() + "~" + oleDbDataReader2["num1"].ToString() + "~" + oleDbDataReader2["num2"].ToString() + "~" + oleDbDataReader2["texto4"].ToString() + "~" + oleDbDataReader2["texto5"].ToString() + "~";
					text = text + oleDbDataReader2["predef1"].ToString() + "~" + oleDbDataReader2["predef2"].ToString() + "~" + oleDbDataReader2["predef3"].ToString() + "~" + oleDbDataReader2["predef4"].ToString() + "~" + oleDbDataReader2["predef5"].ToString() + "~" + oleDbDataReader2["predef6"].ToString() + "~" + oleDbDataReader2["predef7"].ToString() + "~" + oleDbDataReader2["predef8"].ToString() + "~" + oleDbDataReader2["predef9"].ToString() + "~" + oleDbDataReader2["predef10"].ToString() + "~";
					text = text + oleDbDataReader2["predef11"].ToString() + "~" + oleDbDataReader2["predef12"].ToString() + "~" + oleDbDataReader2["predef13"].ToString() + "~" + oleDbDataReader2["predef14"].ToString() + "~" + oleDbDataReader2["predef15"].ToString() + "~" + oleDbDataReader2["predef16"].ToString() + "~" + oleDbDataReader2["predef17"].ToString() + "~" + oleDbDataReader2["predef18"].ToString() + "~" + oleDbDataReader2["predef19"].ToString() + "~" + oleDbDataReader2["predef20"].ToString() + "~";
					text = text + oleDbDataReader2["predef21"].ToString() + "~" + oleDbDataReader2["predef22"].ToString() + "~" + oleDbDataReader2["predef23"].ToString() + "~" + oleDbDataReader2["predef24"].ToString() + "~" + oleDbDataReader2["predef25"].ToString() + "~" + oleDbDataReader2["predef26"].ToString() + "~" + oleDbDataReader2["predef27"].ToString() + "~" + oleDbDataReader2["predef28"].ToString() + "~" + oleDbDataReader2["predef29"].ToString() + "~" + oleDbDataReader2["predef30"].ToString() + "~";
					text = text + oleDbDataReader2["predef31"].ToString() + "~" + oleDbDataReader2["predef32"].ToString() + "~" + oleDbDataReader2["predef33"].ToString() + "~" + oleDbDataReader2["predef34"].ToString() + "~" + oleDbDataReader2["predef35"].ToString() + "~" + oleDbDataReader2["predef36"].ToString() + "~" + oleDbDataReader2["predef37"].ToString() + "~" + oleDbDataReader2["predef38"].ToString() + "~" + oleDbDataReader2["predef39"].ToString() + "~" + oleDbDataReader2["predef40"].ToString() + "~";
					text = text + oleDbDataReader2["predef41"].ToString() + "~" + oleDbDataReader2["predef42"].ToString() + "~" + oleDbDataReader2["predef43"].ToString() + "~" + oleDbDataReader2["predef44"].ToString() + "~" + oleDbDataReader2["predef45"].ToString() + "~" + oleDbDataReader2["predef46"].ToString() + "~" + oleDbDataReader2["predef47"].ToString() + "~" + oleDbDataReader2["predef48"].ToString() + "~" + oleDbDataReader2["predef49"].ToString() + "~" + oleDbDataReader2["predef50"].ToString() + "~";
					text = text + oleDbDataReader2["num3"].ToString() + "~" + oleDbDataReader2["num4"].ToString() + "~" + oleDbDataReader2["col"].ToString() + "~" + oleDbDataReader2["ajustex"].ToString() + "~" + oleDbDataReader2["ajustey"].ToString() + "~" + oleDbDataReader2["texto6"].ToString() + "~" + oleDbDataReader2["texto7"].ToString() + "~" + oleDbDataReader2["numero4"].ToString() + "~" + oleDbDataReader2["num5"].ToString() + "~" + oleDbDataReader2["num6"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenescosL ORDER BY codigo", oleDbConnection3);
		using (oleDbConnection3)
		{
			oleDbConnection3.Open();
			OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
			if (oleDbDataReader3.HasRows)
			{
				while (oleDbDataReader3.Read())
				{
					text = text + "EXACOS~" + oleDbDataReader3["codigo"].ToString() + "~" + oleDbDataReader3["lista"].ToString() + "~" + oleDbDataReader3["valor"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM elementos1L ORDER BY codigo", oleDbConnection4);
		using (oleDbConnection4)
		{
			oleDbConnection4.Open();
			OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
			if (oleDbDataReader4.HasRows)
			{
				while (oleDbDataReader4.Read())
				{
					text = text + "ELE1~" + oleDbDataReader4["codigo"].ToString() + "~" + oleDbDataReader4["nombre"].ToString() + "~" + oleDbDataReader4["sigla"].ToString() + "~" + oleDbDataReader4["compacto"].ToString() + "~" + oleDbDataReader4["habilitado"].ToString() + "~" + oleDbDataReader4["selecto"].ToString() + "~" + oleDbDataReader4["inicial"].ToString() + "~" + oleDbDataReader4["cupo"].ToString() + "~" + oleDbDataReader4["alternativa"].ToString() + "~" + oleDbDataReader4["comportamientoweb"].ToString() + "~" + oleDbDataReader4["formato"].ToString() + "~" + oleDbDataReader4["formatoweb"].ToString() + "~" + oleDbDataReader4["base"].ToString() + "~" + oleDbDataReader4["bloqueo"].ToString() + "~" + oleDbDataReader4["grupo"].ToString() + "~";
					text = text + oleDbDataReader4["asociado1"].ToString() + "~" + oleDbDataReader4["asociado2"].ToString() + "~" + oleDbDataReader4["asociado3"].ToString() + "~" + oleDbDataReader4["asociado4"].ToString() + "~" + oleDbDataReader4["asociado5"].ToString() + "~" + oleDbDataReader4["asociado6"].ToString() + "~" + oleDbDataReader4["asociado7"].ToString() + "~" + oleDbDataReader4["asociado8"].ToString() + "~" + oleDbDataReader4["asociado9"].ToString() + "~" + oleDbDataReader4["asociado10"].ToString() + "~";
					text = text + oleDbDataReader4["asociado11"].ToString() + "~" + oleDbDataReader4["asociado12"].ToString() + "~" + oleDbDataReader4["asociado13"].ToString() + "~" + oleDbDataReader4["asociado14"].ToString() + "~" + oleDbDataReader4["asociado15"].ToString() + "~" + oleDbDataReader4["asociado16"].ToString() + "~" + oleDbDataReader4["asociado17"].ToString() + "~" + oleDbDataReader4["asociado18"].ToString() + "~" + oleDbDataReader4["asociado19"].ToString() + "~" + oleDbDataReader4["asociado20"].ToString() + "~";
					text = text + oleDbDataReader4["asociado21"].ToString() + "~" + oleDbDataReader4["asociado22"].ToString() + "~" + oleDbDataReader4["asociado23"].ToString() + "~" + oleDbDataReader4["asociado24"].ToString() + "~" + oleDbDataReader4["asociado25"].ToString() + "~" + oleDbDataReader4["asociado26"].ToString() + "~" + oleDbDataReader4["asociado27"].ToString() + "~" + oleDbDataReader4["asociado28"].ToString() + "~" + oleDbDataReader4["asociado29"].ToString() + "~" + oleDbDataReader4["asociado30"].ToString() + "~";
					text = text + oleDbDataReader4["asociado31"].ToString() + "~" + oleDbDataReader4["asociado32"].ToString() + "~" + oleDbDataReader4["asociado33"].ToString() + "~" + oleDbDataReader4["asociado34"].ToString() + "~" + oleDbDataReader4["asociado35"].ToString() + "~" + oleDbDataReader4["asociado36"].ToString() + "~" + oleDbDataReader4["asociado37"].ToString() + "~" + oleDbDataReader4["asociado38"].ToString() + "~" + oleDbDataReader4["asociado39"].ToString() + "~" + oleDbDataReader4["asociado40"].ToString() + "~";
					text = text + oleDbDataReader4["asociado41"].ToString() + "~" + oleDbDataReader4["asociado42"].ToString() + "~" + oleDbDataReader4["asociado43"].ToString() + "~" + oleDbDataReader4["asociado44"].ToString() + "~" + oleDbDataReader4["asociado45"].ToString() + "~" + oleDbDataReader4["asociado46"].ToString() + "~" + oleDbDataReader4["asociado47"].ToString() + "~" + oleDbDataReader4["asociado48"].ToString() + "~" + oleDbDataReader4["asociado49"].ToString() + "~" + oleDbDataReader4["asociado50"].ToString() + "!";
				}
			}
		}
		OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 6 ORDER BY codigo", oleDbConnection5);
		using (oleDbConnection5)
		{
			oleDbConnection5.Open();
			OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
			if (oleDbDataReader5.HasRows)
			{
				while (oleDbDataReader5.Read())
				{
					text = text + "ELE6~" + oleDbDataReader5["numero"].ToString() + "~" + oleDbDataReader5["codigo"].ToString() + "~" + oleDbDataReader5["nombre"].ToString() + "~" + oleDbDataReader5["sigla"].ToString() + "~" + oleDbDataReader5["compacto"].ToString() + "~" + oleDbDataReader5["habilitado"].ToString() + "~" + oleDbDataReader5["selecto"].ToString() + "~" + oleDbDataReader5["inicial"].ToString() + "~" + oleDbDataReader5["cupo"].ToString() + "~" + oleDbDataReader5["alternativa"].ToString() + "~" + oleDbDataReader5["formato"].ToString() + "~" + oleDbDataReader5["base"].ToString() + "~" + oleDbDataReader5["grupo"].ToString() + "~" + oleDbDataReader5["posicion"].ToString() + "~";
					text = text + oleDbDataReader5["asociado1"].ToString() + "~" + oleDbDataReader5["asociado2"].ToString() + "~" + oleDbDataReader5["asociado3"].ToString() + "~" + oleDbDataReader5["asociado4"].ToString() + "~" + oleDbDataReader5["asociado5"].ToString() + "~" + oleDbDataReader5["asociado6"].ToString() + "~" + oleDbDataReader5["asociado7"].ToString() + "~" + oleDbDataReader5["asociado8"].ToString() + "~" + oleDbDataReader5["asociado9"].ToString() + "~" + oleDbDataReader5["asociado10"].ToString() + "~";
					text = text + oleDbDataReader5["asociado11"].ToString() + "~" + oleDbDataReader5["asociado12"].ToString() + "~" + oleDbDataReader5["asociado13"].ToString() + "~" + oleDbDataReader5["asociado14"].ToString() + "~" + oleDbDataReader5["asociado15"].ToString() + "~" + oleDbDataReader5["asociado16"].ToString() + "~" + oleDbDataReader5["asociado17"].ToString() + "~" + oleDbDataReader5["asociado18"].ToString() + "~" + oleDbDataReader5["asociado19"].ToString() + "~" + oleDbDataReader5["asociado20"].ToString() + "~";
					text = text + oleDbDataReader5["asociado21"].ToString() + "~" + oleDbDataReader5["asociado22"].ToString() + "~" + oleDbDataReader5["asociado23"].ToString() + "~" + oleDbDataReader5["asociado24"].ToString() + "~" + oleDbDataReader5["asociado25"].ToString() + "~" + oleDbDataReader5["asociado26"].ToString() + "~" + oleDbDataReader5["asociado27"].ToString() + "~" + oleDbDataReader5["asociado28"].ToString() + "~" + oleDbDataReader5["asociado29"].ToString() + "~" + oleDbDataReader5["asociado30"].ToString() + "~";
					text = text + oleDbDataReader5["asociado31"].ToString() + "~" + oleDbDataReader5["asociado32"].ToString() + "~" + oleDbDataReader5["asociado33"].ToString() + "~" + oleDbDataReader5["asociado34"].ToString() + "~" + oleDbDataReader5["asociado35"].ToString() + "~" + oleDbDataReader5["asociado36"].ToString() + "~" + oleDbDataReader5["asociado37"].ToString() + "~" + oleDbDataReader5["asociado38"].ToString() + "~" + oleDbDataReader5["asociado39"].ToString() + "~" + oleDbDataReader5["asociado40"].ToString() + "~";
					text = text + oleDbDataReader5["asociado41"].ToString() + "~" + oleDbDataReader5["asociado42"].ToString() + "~" + oleDbDataReader5["asociado43"].ToString() + "~" + oleDbDataReader5["asociado44"].ToString() + "~" + oleDbDataReader5["asociado45"].ToString() + "~" + oleDbDataReader5["asociado46"].ToString() + "~" + oleDbDataReader5["asociado47"].ToString() + "~" + oleDbDataReader5["asociado48"].ToString() + "~" + oleDbDataReader5["asociado49"].ToString() + "~" + oleDbDataReader5["asociado50"].ToString() + "!";
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			return;
		}
		string text2 = "costos.lab";
		string text3 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text3 = "c:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text3 = "c:\\neolab2.0\\data\\";
		}
		File.WriteAllText(text3 + text2, text);
		if (!RBFtp.Checked)
		{
			return;
		}
		try
		{
			((ServerComputer)MyProject.Computer).Network.UploadFile(text3 + text2, "ftp://" + ipftp + "/" + subdominioftp + "/data/" + text2, usuarioftp, claveftp, false, 5000, UICancelOption.DoNothing);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (!auto)
			{
				MessageBox.Show(ex2.Message, "Interrupción al enviar archivo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			ProjectData.ClearProjectError();
		}
		if (!auto)
		{
			MessageBox.Show("archivo enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public void RecuperarConfiguracionTxt()
	{
		string text = "configuracion.lab";
		string text2 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text2 = "C:\\Nobel1.0\\data";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text2 = "C:\\Neolab2.0\\data";
		}
		StreamReader streamReader = new StreamReader(text2 + "\\" + text);
		string text3 = streamReader.ReadToEnd();
		streamReader.Close();
		streamReader.Dispose();
		string cmdText = default;
		if (CHBorrar.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			cmdText = "DELETE FROM examenesdefL";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenesdetL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM examenescosL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM elementosinfL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM elementosdetL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM elementos1L";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM elementosdefL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM analizadoresL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM instanciasdefL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM instanciasdetL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM usuariosL";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		string[] array = text3.Split('!');
		int num = Information.UBound(array);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string[] array2 = array[num2].Split('~');
			try
			{
				switch (array2[0])
				{
				case "EXADEF":
				{
					int num7 = (Versioned.IsNumeric(array2[11]) ? Conversions.ToInteger(array2[11]) : 0);
					int num8 = (Versioned.IsNumeric(array2[15]) ? Conversions.ToInteger(array2[15]) : 0);
					int num9 = (Versioned.IsNumeric(array2[16]) ? Conversions.ToInteger(array2[16]) : 0);
					int num10 = (Versioned.IsNumeric(array2[17]) ? Conversions.ToInteger(array2[17]) : 0);
					int num11 = (Versioned.IsNumeric(array2[18]) ? Conversions.ToInteger(array2[18]) : 0);
					int num12 = (Versioned.IsNumeric(array2[19]) ? Conversions.ToInteger(array2[19]) : 0);
					int num13 = (Versioned.IsNumeric(array2[20]) ? Conversions.ToInteger(array2[20]) : 0);
					int num14 = (Versioned.IsNumeric(array2[21]) ? Conversions.ToInteger(array2[21]) : 0);
					int num15 = (Versioned.IsNumeric(array2[22]) ? Conversions.ToInteger(array2[22]) : 0);
					int num16 = (Versioned.IsNumeric(array2[23]) ? Conversions.ToInteger(array2[23]) : 0);
					int num17 = (Versioned.IsNumeric(array2[24]) ? Conversions.ToInteger(array2[24]) : 0);
					int num18 = (Versioned.IsNumeric(array2[25]) ? Conversions.ToInteger(array2[25]) : 0);
					if (Versioned.IsNumeric(array2[26]))
					{
						int num19 = Conversions.ToInteger(array2[26]);
					}
					else
					{
						int num19 = 0;
					}
					int num20 = (Versioned.IsNumeric(array2[27]) ? Conversions.ToInteger(array2[27]) : 0);
					int num21 = (Versioned.IsNumeric(array2[28]) ? Conversions.ToInteger(array2[28]) : 0);
					int num22 = (Versioned.IsNumeric(array2[29]) ? Conversions.ToInteger(array2[29]) : 0);
					int num23 = (Versioned.IsNumeric(array2[30]) ? Conversions.ToInteger(array2[30]) : 0);
					int num24 = (Versioned.IsNumeric(array2[32]) ? Conversions.ToInteger(array2[32]) : 0);
					int num25 = (Versioned.IsNumeric(array2[33]) ? Conversions.ToInteger(array2[33]) : 0);
					int num26 = (Versioned.IsNumeric(array2[34]) ? Conversions.ToInteger(array2[34]) : 0);
					int num27 = (Versioned.IsNumeric(array2[35]) ? Conversions.ToInteger(array2[35]) : 0);
					int num28 = (Versioned.IsNumeric(array2[36]) ? Conversions.ToInteger(array2[36]) : 0);
					int num29 = (Versioned.IsNumeric(array2[37]) ? Conversions.ToInteger(array2[37]) : 0);
					int num30 = (Versioned.IsNumeric(array2[38]) ? Conversions.ToInteger(array2[38]) : 0);
					int num31 = (Versioned.IsNumeric(array2[39]) ? Conversions.ToInteger(array2[39]) : 0);
					int num32 = (Versioned.IsNumeric(array2[40]) ? Conversions.ToInteger(array2[40]) : 0);
					int num33 = (Versioned.IsNumeric(array2[42]) ? Conversions.ToInteger(array2[42]) : 0);
					int num34 = (Versioned.IsNumeric(array2[43]) ? Conversions.ToInteger(array2[43]) : 0);
					int num35 = (Versioned.IsNumeric(array2[44]) ? Conversions.ToInteger(array2[44]) : 0);
					int num36 = (Versioned.IsNumeric(array2[49]) ? Conversions.ToInteger(array2[49]) : 0);
					cmdText = "INSERT INTO examenesdefL (codigo, nombre, letra, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, tipo, prioridad, repetible, columnas, externalizable, controlable, recepcionable, desvalidable, factor, replicas, indicaciones, urgente, excluido, cupos, subgrupo, estadistica, seleccion, rango, integral) ";
					cmdText = cmdText + "VALUES ('" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', " + Conversions.ToString(num7) + ", '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', " + Conversions.ToString(num8) + ", " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ", " + Conversions.ToString(num11) + ", " + Conversions.ToString(num12) + ", " + Conversions.ToString(num13) + ", " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num17) + ", ";
					cmdText = cmdText + Conversions.ToString(num18) + ", '" + array2[26] + "', " + Conversions.ToString(num20) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num22) + ", " + Conversions.ToString(num23) + ", '" + array2[31] + "', " + Conversions.ToString(num24) + ", " + Conversions.ToString(num25) + ", ";
					cmdText = cmdText + Conversions.ToString(num26) + ", " + Conversions.ToString(num27) + ", " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", " + Conversions.ToString(num30) + ", " + Conversions.ToString(num31) + ", " + Conversions.ToString(num32) + ", '" + array2[41] + "', " + Conversions.ToString(num33) + ", " + Conversions.ToString(num34) + ", " + Conversions.ToString(num35) + ", '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', " + Conversions.ToString(num36) + ")";
					break;
				}
				case "EXADET":
					cmdText = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, ";
					cmdText += "txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, ";
					cmdText += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
					cmdText += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
					cmdText += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
					cmdText += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
					cmdText += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50, ";
					cmdText += "num3, num4, col, ajustex, ajustey, texto6, texto7, numero4, num5, num6) VALUES ('";
					cmdText = cmdText + array2[1] + "', " + array2[2] + ", '" + array2[3] + "', " + array2[4] + ", " + array2[5] + ", " + array2[6] + ", " + array2[7] + ", " + array2[8] + ", '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', " + array2[15] + ", '";
					cmdText = cmdText + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '";
					cmdText = cmdText + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '";
					cmdText = cmdText + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '";
					cmdText = cmdText + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '";
					cmdText = cmdText + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '";
					cmdText = cmdText + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "', '" + array2[70] + "', '" + array2[71] + "', '" + array2[72] + "', '" + array2[73] + "', '";
					cmdText = cmdText + array2[74] + "', '" + array2[75] + "', 1, " + array2[77] + ", " + array2[78] + ", '" + array2[79] + "', '" + array2[80] + "', '" + array2[81] + "', '" + array2[82] + "', '" + array2[83] + "')";
					break;
				case "EXACOS":
					cmdText = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + array2[1] + "', " + array2[2] + ", " + array2[3] + ")";
					break;
				case "ELEINF":
					cmdText = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, tipo, seccion, posicionx, posiciony, ajustex, ajustey, formato, contenido, ubicacion, habilitado) VALUES (";
					cmdText = cmdText + array2[1] + ", " + array2[2] + ", " + array2[3] + ", '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', " + array2[7] + ", " + array2[8] + ", " + array2[9] + ", " + array2[10] + ", '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', " + array2[14] + ")";
					break;
				case "ELE1":
				{
					int num44 = (Versioned.IsNumeric(array2[5]) ? Conversions.ToInteger(array2[5]) : 0);
					int num45 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
					int num46 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
					int num47 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
					int num48 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
					int num49 = (Versioned.IsNumeric(array2[11]) ? Conversions.ToInteger(array2[11]) : 0);
					int num50 = (Versioned.IsNumeric(array2[12]) ? Conversions.ToInteger(array2[12]) : 0);
					int num51 = (Versioned.IsNumeric(array2[14]) ? Conversions.ToInteger(array2[14]) : 0);
					cmdText = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, comportamientoweb, formato, formatoweb, base, bloqueo, grupo, ";
					cmdText += "asociado1, asociado2, asociado3, asociado4, asociado5, asociado6, asociado7, asociado8, asociado9, asociado10, ";
					cmdText += "asociado11, asociado12, asociado13, asociado14, asociado15, asociado16, asociado17, asociado18, asociado19, asociado20, ";
					cmdText += "asociado21, asociado22, asociado23, asociado24, asociado25, asociado26, asociado27, asociado28, asociado29, asociado30, ";
					cmdText += "asociado31, asociado32, asociado33, asociado34, asociado35, asociado36, asociado37, asociado38, asociado39, asociado40, ";
					cmdText += "asociado41, asociado42, asociado43, asociado44, asociado45, asociado46, asociado47, asociado48, asociado49, asociado50) VALUES (";
					cmdText = cmdText + "'" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', " + Conversions.ToString(num44) + ", " + Conversions.ToString(num45) + ", " + Conversions.ToString(num46) + ", " + Conversions.ToString(num47) + ", " + Conversions.ToString(num48) + ", '" + array2[10] + "', " + Conversions.ToString(num49) + ", " + Conversions.ToString(num50) + ", '" + array2[13] + "', " + Conversions.ToString(num51) + ", '" + array2[15] + "', '";
					cmdText = cmdText + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '" + array2[25] + "', '";
					cmdText = cmdText + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '" + array2[35] + "', '";
					cmdText = cmdText + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '" + array2[45] + "', '";
					cmdText = cmdText + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '" + array2[55] + "', '";
					cmdText = cmdText + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '" + array2[64] + "', '" + array2[65] + "')";
					break;
				}
				case "ELEDET":
				{
					int num37 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
					int num38 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
					int num39 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
					int num40 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
					int num41 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
					int num42 = (Versioned.IsNumeric(array2[14]) ? Conversions.ToInteger(array2[14]) : 0);
					cmdText = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, formato, base, grupo, posicion, ";
					cmdText += "asociado1, asociado2, asociado3, asociado4, asociado5, asociado6, asociado7, asociado8, asociado9, asociado10, ";
					cmdText += "asociado11, asociado12, asociado13, asociado14, asociado15, asociado16, asociado17, asociado18, asociado19, asociado20, ";
					cmdText += "asociado21, asociado22, asociado23, asociado24, asociado25, asociado26, asociado27, asociado28, asociado29, asociado30, ";
					cmdText += "asociado31, asociado32, asociado33, asociado34, asociado35, asociado36, asociado37, asociado38, asociado39, asociado40, ";
					cmdText += "asociado41, asociado42, asociado43, asociado44, asociado45, asociado46, asociado47, asociado48, asociado49, asociado50) VALUES (";
					cmdText = cmdText + Conversions.ToString(num37) + ", '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', " + Conversions.ToString(num38) + ", " + Conversions.ToString(num39) + ", " + Conversions.ToString(num40) + ", " + Conversions.ToString(num41) + ", '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', " + Conversions.ToString(num42) + ", '";
					cmdText = cmdText + array2[15] + "', '" + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '";
					cmdText = cmdText + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '";
					cmdText = cmdText + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '";
					cmdText = cmdText + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '";
					cmdText = cmdText + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '')";
					break;
				}
				case "ELEDEF":
					cmdText = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados, ingreso, plural, ingresos) VALUES (";
					cmdText = cmdText + array2[1] + ", '" + array2[2] + "', '" + array2[3] + "', " + array2[4] + ", " + array2[5] + ", " + array2[6] + ", " + array2[7] + ", " + array2[8] + ", " + array2[9] + ", " + array2[10] + ", " + array2[11] + ", 0, '0', 0, 0, '', 0)";
					break;
				case "AADEF":
					cmdText = "INSERT INTO analizadoresL (nombre, sigla) VALUES ('" + array2[1] + "', '" + array2[2] + "')";
					break;
				case "INSDEF":
				{
					int num43 = (Versioned.IsNumeric(array2[10]) ? Conversions.ToInteger(array2[10]) : 0);
					string text4 = ((Information.UBound(array2) < 15) ? "" : array2[15]);
					string text5 = ((Information.UBound(array2) < 16) ? "" : array2[16]);
					string text6 = ((Information.UBound(array2) < 17) ? "" : array2[17]);
					string text7 = ((Information.UBound(array2) < 18) ? "" : array2[18]);
					cmdText = "INSERT INTO instanciasdefL (instancia, estacion, analizador, numero, conexion, registro, digitos, carga, protocolo, puerto, parametros, ubicacion, posicion, adicional, control1, control2, control3, perfil) VALUES (";
					cmdText = cmdText + array2[1] + ", '" + array2[2] + "', '" + array2[3] + "', " + array2[4] + ", '" + array2[5] + "', '" + array2[6] + "', " + array2[7] + ", '" + array2[8] + "', '" + array2[9] + "', " + Conversions.ToString(num43) + ", '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + text4 + "', '" + text5 + "', '" + text6 + "', '" + text7 + "')";
					break;
				}
				case "INSDET":
				{
					int num5 = (Versioned.IsNumeric(array2[12]) ? Conversions.ToInteger(array2[12]) : 0);
					int num6 = (Versioned.IsNumeric(array2[16]) ? Conversions.ToInteger(array2[16]) : 0);
					cmdText = "INSERT INTO instanciasdetL (instancia, estacion, linea, parametro, codigo, posicion, caracteres, idtec, carga, resultado, formato, habilitado, categoria, tipo, examen, validable) VALUES (";
					cmdText = cmdText + array2[1] + ", '" + array2[2] + "', " + array2[3] + ", '" + array2[4] + "', '" + array2[5] + "', " + array2[6] + ", " + array2[7] + ", '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', " + Conversions.ToString(num5) + ", '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', " + Conversions.ToString(num6) + ")";
					break;
				}
				case "USUDEF":
					cmdText = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, registro1, registro2, registro3, formato, admin, ingresos, habilitado, ubicacion, funcion, correo, clave, predeterminado) VALUES ('";
					cmdText = cmdText + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', '" + array2[8] + "', " + array2[9] + ", " + array2[10] + ", " + array2[11] + ", '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', " + array2[16] + ")";
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al recuperar registro " + array2[0] + " de respaldo: " + cmdText, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			if (Operators.CompareString(cmdText, "", TextCompare: false) != 0)
			{
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			}
			num2 = checked(num2 + 1);
		}
		oleDbConnection2.Close();
	}

	public void RecuperarConfiguracionAcc()
	{
	}

	public void RecuperarIngresosTxt()
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBTipo.Text = "lab";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBArchivo.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text + "\\" + MyProject.Forms.Ventana_Archivos.TBImagen.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
		if (Operators.CompareString(TBArchivo.Text, "", TextCompare: false) == 0)
		{
			return;
		}
		StreamReader streamReader = new StreamReader(TBArchivo.Text);
		string text = streamReader.ReadToEnd();
		streamReader.Close();
		streamReader.Dispose();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		string[] array = text.Split('!');
		int num = Information.UBound(array);
		int num2 = 0;
		string text2 = default;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string[] array2 = array[num2].Split('~');
			string left = array2[0];
			if (Operators.CompareString(left, "ORD", TextCompare: false) == 0)
			{
				text2 = "INSERT INTO ordenesL (diario, mensual, semanal, anual, unico, gdiario, gmensual, gsemanal, ganual, gunico, externo, manual, dd, ss, mm, aa, idpaciente, tabla, fabsoluta, interno) VALUES (";
				text2 = text2 + array2[1] + ", " + array2[2] + ", " + array2[3] + ", " + array2[4] + ", " + array2[5] + ", " + array2[6] + ", " + array2[7] + ", " + array2[8] + ", " + array2[9] + ", " + array2[10] + ", " + array2[11] + ", " + array2[12] + ", " + array2[13] + ", ";
				text2 = text2 + array2[14] + ", " + array2[15] + ", " + array2[16] + ", " + array2[17] + ", '" + array2[18] + "', " + array2[19] + ", " + array2[5] + ")";
			}
			else
			{
				string text3 = Strings.Mid(array2[0], 4);
				if (Operators.CompareString(Strings.Mid(array2[0], 1, 3), "ORD", TextCompare: false) == 0)
				{
					text2 = "INSERT INTO ordenesL" + text3 + " (idpaciente, fatencion, fh3d, fecha, unico, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, estado, obs, urgente, examenes, validados, transmitidos, indiceweb) VALUES (";
					text2 = text2 + array2[1] + ", " + array2[2] + ", '" + array2[3] + "', '" + array2[4] + "', " + array2[5] + ", " + array2[6] + ", '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', '";
					text2 = text2 + array2[16] + "', '" + array2[17] + "', " + array2[18] + ", " + array2[19] + ", " + array2[20] + ", " + array2[21] + ", " + array2[22] + ")";
				}
				if (Operators.CompareString(Strings.Mid(array2[0], 1, 3), "PET", TextCompare: false) == 0)
				{
					text2 = "INSERT INTO peticionesL" + text3 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, etiquetas, condicion, lineas, ";
					text2 += "resultado1, resultado2, resultado3, resultado4, resultado5, resultado6, resultado7, resultado8, resultado9, resultado10, ";
					text2 += "resultado11, resultado12, resultado13, resultado14, resultado15, resultado16, resultado17, resultado18, resultado19, resultado20, ";
					text2 += "resultado21, resultado22, resultado23, resultado24, resultado25, resultado26, resultado27, resultado28, resultado29, resultado30, ";
					text2 += "resultado31, resultado32, resultado33, resultado34, resultado35, resultado36, resultado37, resultado38, resultado39, resultado40, ";
					text2 += "resultado41, resultado42, resultado43, resultado44, resultado45, resultado46, resultado47, resultado48, resultado49, resultado50) VALUES (";
					text2 = text2 + array2[1] + ", " + array2[2] + ", '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', " + array2[7] + ", " + array2[8] + ", " + array2[9] + ", " + array2[10] + ", '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', ";
					text2 = text2 + array2[16] + ", '" + array2[17] + "', '" + array2[18] + "', " + array2[19] + ", '";
					text2 = text2 + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '";
					text2 = text2 + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '";
					text2 = text2 + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '";
					text2 = text2 + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '";
					text2 = text2 + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '" + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "')";
				}
				if (Operators.CompareString(Strings.Mid(array2[0], 1, 3), "LOG", TextCompare: false) == 0)
				{
					text2 = "INSERT INTO logsL" + text3 + " (fecha, accion, detalle, unico, linea, usuario, estacion, secuencia) VALUES ('";
					text2 = text2 + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', " + array2[4] + ", " + array2[5] + ", '" + array2[6] + "', '" + array2[7] + "', 1)";
				}
			}
			OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			num2 = checked(num2 + 1);
		}
		oleDbConnection.Close();
	}

	public void RecuperarIngresosAcc()
	{
	}

	public void RecuperarIngresosTxtWeb()
	{
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\data\\";
		}
		string text2 = "ingresos.lab";
		string text6 = default;
		if (RBFtp.Checked)
		{
			string text3 = "ftp://" + ipftp + "/" + subdominioftp + "/data/" + text2;
			string text4 = usuarioftp;
			string text5 = claveftp;
			((ServerComputer)MyProject.Computer).Network.DownloadFile(text3, text + text2, text4, text5, true, 5000, true);
			text6 = File.ReadAllText(text + text2);
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		string[] array = text6.Split('!');
		int num = Information.UBound(array);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string text7 = "";
			string[] array2 = array[num2].Split('~');
			string left = array2[0];
			if (Operators.CompareString(left, "PAC", TextCompare: false) == 0)
			{
				if (Information.UBound(array2) == 11)
				{
					int num5 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(num5), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (!oleDbDataReader.HasRows)
						{
							text7 = "INSERT INTO pacientesL (id, nombre, cedula, fnacimiento, edad, sexo, elemento11, elemento12, elemento13, elemento14, elemento15) VALUES (";
							text7 = text7 + Conversions.ToString(num5) + ", '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "')";
						}
						else
						{
							text7 = "UPDATE pacientesL SET nombre= '" + array2[2] + "', cedula= '" + array2[3] + "', fnacimiento= '" + array2[4] + "', edad= '" + array2[5] + "', sexo= '" + array2[6] + "', elemento11= '" + array2[7] + "', elemento12= '" + array2[8] + "', elemento13= '" + array2[9] + "', elemento14= '" + array2[10] + "', elemento15= '" + array2[11] + "' ";
							text7 = text7 + " WHERE id= " + Conversions.ToString(num5);
						}
					}
				}
			}
			else if (Operators.CompareString(left, "ORD", TextCompare: false) == 0)
			{
				if (Information.UBound(array2) == 20)
				{
					int num6 = (Versioned.IsNumeric(array2[5]) ? Conversions.ToInteger(array2[5]) : 0);
					int num7 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
					int num8 = (Versioned.IsNumeric(array2[2]) ? Conversions.ToInteger(array2[2]) : 0);
					int num9 = (Versioned.IsNumeric(array2[3]) ? Conversions.ToInteger(array2[3]) : 0);
					int num10 = (Versioned.IsNumeric(array2[4]) ? Conversions.ToInteger(array2[4]) : 0);
					int num11 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
					int num12 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
					int num13 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
					int num14 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
					int num15 = (Versioned.IsNumeric(array2[10]) ? Conversions.ToInteger(array2[10]) : 0);
					int num16 = (Versioned.IsNumeric(array2[11]) ? Conversions.ToInteger(array2[11]) : 0);
					int num17 = (Versioned.IsNumeric(array2[12]) ? Conversions.ToInteger(array2[12]) : 0);
					int num18 = (Versioned.IsNumeric(array2[13]) ? Conversions.ToInteger(array2[13]) : 0);
					int num19 = (Versioned.IsNumeric(array2[14]) ? Conversions.ToInteger(array2[14]) : 0);
					int num20 = (Versioned.IsNumeric(array2[15]) ? Conversions.ToInteger(array2[15]) : 0);
					int num21 = (Versioned.IsNumeric(array2[16]) ? Conversions.ToInteger(array2[16]) : 0);
					int num22 = (Versioned.IsNumeric(array2[17]) ? Conversions.ToInteger(array2[17]) : 0);
					int num23 = (Versioned.IsNumeric(array2[19]) ? Conversions.ToInteger(array2[19]) : 0);
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(num6), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (!oleDbDataReader2.HasRows)
						{
							text7 = "INSERT INTO ordenesL (diario, mensual, semanal, anual, unico, gdiario, gmensual, gsemanal, ganual, gunico, externo, manual, dd, ss, mm, aa, idpaciente, tabla, fabsoluta, interno) VALUES (";
							text7 = text7 + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ", " + Conversions.ToString(num6) + ", " + Conversions.ToString(num11) + ", " + Conversions.ToString(num12) + ", " + Conversions.ToString(num13) + ", " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num17) + ", " + Conversions.ToString(num18) + ", ";
							text7 = text7 + Conversions.ToString(num19) + ", " + Conversions.ToString(num20) + ", " + Conversions.ToString(num21) + ", " + Conversions.ToString(num22) + ", '" + array2[18] + "', " + Conversions.ToString(num23) + ", " + Conversions.ToString(num6) + ")";
						}
						else
						{
							text7 = "UPDATE ordenesL SET diario= " + Conversions.ToString(num7) + ", mensual= " + Conversions.ToString(num8) + ", semanal= " + Conversions.ToString(num9) + ", anual= " + Conversions.ToString(num10) + ", gdiario= " + Conversions.ToString(num11) + ", gmensual= " + Conversions.ToString(num12) + ", gsemanal= " + Conversions.ToString(num13) + ", ganual= " + Conversions.ToString(num14) + ", gunico= " + Conversions.ToString(num15);
							text7 = text7 + ", externo= " + Conversions.ToString(num16) + ", manual= " + Conversions.ToString(num17) + ", dd= " + Conversions.ToString(num18) + ", ss= " + Conversions.ToString(num19) + ", mm= " + Conversions.ToString(num20) + ", aa= " + Conversions.ToString(num21) + ", idpaciente= " + Conversions.ToString(num22) + ", tabla= '" + array2[18] + "', fabsoluta= " + Conversions.ToString(num23) + ", interno= " + Conversions.ToString(num6);
							text7 = text7 + " WHERE unico= " + Conversions.ToString(num6);
						}
					}
				}
			}
			else
			{
				string text8 = Strings.Mid(array2[0], 4);
				if (Operators.CompareString(Strings.Mid(array2[0], 1, 3), "ORD", TextCompare: false) == 0 && Information.UBound(array2) == 23)
				{
					int num24 = (Versioned.IsNumeric(array2[5]) ? Conversions.ToInteger(array2[5]) : 0);
					int num25 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
					int num26 = (Versioned.IsNumeric(array2[2]) ? Conversions.ToInteger(array2[2]) : 0);
					int num27 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
					int num28 = (Versioned.IsNumeric(array2[18]) ? Conversions.ToInteger(array2[18]) : 0);
					int num29 = (Versioned.IsNumeric(array2[19]) ? Conversions.ToInteger(array2[19]) : 0);
					int num30 = (Versioned.IsNumeric(array2[20]) ? Conversions.ToInteger(array2[20]) : 0);
					int num31 = (Versioned.IsNumeric(array2[21]) ? Conversions.ToInteger(array2[21]) : 0);
					int num32 = (Versioned.IsNumeric(array2[22]) ? Conversions.ToInteger(array2[22]) : 0);
					int num33 = (Versioned.IsNumeric(array2[23]) ? Conversions.ToInteger(array2[23]) : 0);
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text8 + " WHERE unico= " + Conversions.ToString(num24), oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (!oleDbDataReader3.HasRows)
						{
							text7 = "INSERT INTO ordenesL" + text8 + " (idpaciente, fatencion, fh3d, fecha, unico, orden, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, estado, obs, urgente, examenes, validados, transmitidos, indiceweb, lista) VALUES (";
							text7 = text7 + Conversions.ToString(num25) + ", " + Conversions.ToString(num26) + ", '" + array2[3] + "', '" + array2[4] + "', " + Conversions.ToString(num24) + ", " + Conversions.ToString(num27) + ", '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', '";
							text7 = text7 + array2[16] + "', '" + array2[17] + "', " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", " + Conversions.ToString(num30) + ", " + Conversions.ToString(num31) + ", " + Conversions.ToString(num32) + ", " + Conversions.ToString(num33) + ")";
						}
						else
						{
							text7 = "UPDATE ordenesL" + text8 + " SET idpaciente= " + Conversions.ToString(num25) + ", fatencion= " + Conversions.ToString(num26) + ", fh3d= '" + array2[3] + "', fecha= '" + array2[4] + "', orden= " + array2[6] + ", elemento1= '" + array2[7] + "', elemento5= '" + array2[8] + "', elemento6= '" + array2[9] + "', elemento7= '" + array2[10];
							text7 = text7 + "', elemento8= '" + array2[11] + "', elemento9= '" + array2[12] + "', elemento10= '" + array2[13] + "', elemento16= '" + array2[14] + "', cuenta= '" + array2[15] + "', estado= '" + array2[16] + "', obs= '" + array2[17] + "', urgente= " + Conversions.ToString(num28) + ", examenes= " + Conversions.ToString(num29) + ", validados= " + Conversions.ToString(num30);
							text7 = text7 + ", transmitidos= " + Conversions.ToString(num31) + ", indiceweb= " + Conversions.ToString(num32) + ", lista= " + Conversions.ToString(num33) + " WHERE unico= " + Conversions.ToString(num24);
						}
					}
				}
				if (Operators.CompareString(Strings.Mid(array2[0], 1, 3), "PET", TextCompare: false) == 0 && Information.UBound(array2) == 69)
				{
					int num34 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
					int num35 = (Versioned.IsNumeric(array2[2]) ? Conversions.ToInteger(array2[2]) : 0);
					int num36 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
					int num37 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
					int num38 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
					int num39 = (Versioned.IsNumeric(array2[10]) ? Conversions.ToInteger(array2[10]) : 0);
					int num40 = (Versioned.IsNumeric(array2[16]) ? Conversions.ToInteger(array2[16]) : 0);
					int num41 = (Versioned.IsNumeric(array2[19]) ? Conversions.ToInteger(array2[19]) : 0);
					OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + text8 + " WHERE unico= " + Conversions.ToString(num34) + " AND linea= " + Conversions.ToString(num35), oleDbConnection5);
					using (oleDbConnection5)
					{
						oleDbConnection5.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
						if (!oleDbDataReader4.HasRows)
						{
							text7 = "INSERT INTO peticionesL" + text8 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, etiquetas, condicion, lineas, ";
							text7 += "resultado1, resultado2, resultado3, resultado4, resultado5, resultado6, resultado7, resultado8, resultado9, resultado10, ";
							text7 += "resultado11, resultado12, resultado13, resultado14, resultado15, resultado16, resultado17, resultado18, resultado19, resultado20, ";
							text7 += "resultado21, resultado22, resultado23, resultado24, resultado25, resultado26, resultado27, resultado28, resultado29, resultado30, ";
							text7 += "resultado31, resultado32, resultado33, resultado34, resultado35, resultado36, resultado37, resultado38, resultado39, resultado40, ";
							text7 += "resultado41, resultado42, resultado43, resultado44, resultado45, resultado46, resultado47, resultado48, resultado49, resultado50) VALUES (";
							text7 = text7 + Conversions.ToString(num34) + ", " + Conversions.ToString(num35) + ", '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', " + Conversions.ToString(num36) + ", " + Conversions.ToString(num37) + ", " + Conversions.ToString(num38) + ", " + Conversions.ToString(num39) + ", '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', '" + array2[15] + "', ";
							text7 = text7 + Conversions.ToString(num40) + ", '" + array2[17] + "', '" + array2[18] + "', " + Conversions.ToString(num41) + ", '";
							text7 = text7 + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '";
							text7 = text7 + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '";
							text7 = text7 + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '";
							text7 = text7 + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '";
							text7 = text7 + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '" + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "')";
						}
						else
						{
							text7 = "UPDATE peticionesL" + text8 + " SET examen= '" + array2[3] + "', obs= '" + array2[4] + "', muestra= '" + array2[5] + "', estado= '" + array2[6] + "', impreso= " + Conversions.ToString(num36) + ", transmitido= " + Conversions.ToString(num37) + ", costo= " + Conversions.ToString(num38) + ", pago= " + Conversions.ToString(num39) + ", forma= '" + array2[11];
							text7 = text7 + "', prestador= '" + array2[12] + "', documento= '" + array2[13] + "', fpago= '" + array2[14] + "', registro= '" + array2[15] + "', alterado= " + Conversions.ToString(num40) + ", etiquetas= '" + array2[17] + "', condicion= '" + array2[18] + "', lineas= " + Conversions.ToString(num41);
							text7 = text7 + ", resultado1= '" + array2[20] + "', resultado2= '" + array2[21] + "', resultado3= '" + array2[22] + "', resultado4= '" + array2[23] + "', resultado5= '" + array2[24] + "', resultado6= '" + array2[25] + "', resultado7= '" + array2[26] + "', resultado8= '" + array2[27] + "', resultado9= '" + array2[28] + "', resultado10= '" + array2[29];
							text7 = text7 + "', resultado11= '" + array2[30] + "', resultado12= '" + array2[31] + "', resultado13= '" + array2[32] + "', resultado14= '" + array2[33] + "', resultado15= '" + array2[34] + "', resultado16= '" + array2[35] + "', resultado17= '" + array2[36] + "', resultado18= '" + array2[37] + "', resultado19= '" + array2[38] + "', resultado20= '" + array2[39];
							text7 = text7 + "', resultado21= '" + array2[40] + "', resultado22= '" + array2[41] + "', resultado23= '" + array2[42] + "', resultado24= '" + array2[43] + "', resultado25= '" + array2[44] + "', resultado26= '" + array2[45] + "', resultado27= '" + array2[46] + "', resultado28= '" + array2[47] + "', resultado29= '" + array2[48] + "', resultado30= '" + array2[49];
							text7 = text7 + "', resultado31= '" + array2[50] + "', resultado32= '" + array2[51] + "', resultado33= '" + array2[52] + "', resultado34= '" + array2[53] + "', resultado35= '" + array2[54] + "', resultado36= '" + array2[55] + "', resultado37= '" + array2[56] + "', resultado38= '" + array2[57] + "', resultado39= '" + array2[58] + "', resultado40= '" + array2[59];
							text7 = text7 + "', resultado41= '" + array2[60] + "', resultado42= '" + array2[61] + "', resultado43= '" + array2[62] + "', resultado44= '" + array2[63] + "', resultado45= '" + array2[64] + "', resultado46= '" + array2[65] + "', resultado47= '" + array2[66] + "', resultado48= '" + array2[67] + "', resultado49= '" + array2[68] + "', resultado50= '" + array2[69];
							text7 = text7 + "' WHERE unico= " + Conversions.ToString(num34) + " AND linea= " + Conversions.ToString(num35);
						}
					}
				}
			}
			if (Operators.CompareString(text7, "", TextCompare: false) != 0)
			{
				OleDbCommand oleDbCommand5 = new OleDbCommand(text7, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
			}
			num2 = checked(num2 + 1);
		}
		oleDbConnection.Close();
	}

	public void RecuperarCostosTxtWeb()
	{
		string text = "";
		string text2 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text2 = "c:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text2 = "c:\\neolab2.0\\data\\";
		}
		string text3 = "costos.lab";
		if (RBFtp.Checked)
		{
			string text4 = "ftp://" + ipftp + "/" + subdominioftp + "/data/" + text3;
			string text5 = usuarioftp;
			string text6 = claveftp;
			((ServerComputer)MyProject.Computer).Network.DownloadFile(text4, text2 + text3, text5, text6, true, 5000, true);
			text = File.ReadAllText(text2 + text3);
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		string cmdText = "DELETE FROM examenesdefL";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		cmdText = "DELETE FROM examenesdetL";
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		cmdText = "DELETE FROM examenescosL";
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		cmdText = "DELETE FROM elementosdetL WHERE numero= 6";
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		cmdText = "DELETE FROM elementos1L";
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		string[] array = text.Split('!');
		int num = Information.UBound(array);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			cmdText = "";
			string[] array2 = array[num2].Split('~');
			switch (array2[0])
			{
			case "EXADEF":
			{
				int num11 = (Versioned.IsNumeric(array2[11]) ? Conversions.ToInteger(array2[11]) : 0);
				int num12 = (Versioned.IsNumeric(array2[15]) ? Conversions.ToInteger(array2[15]) : 0);
				int num13 = (Versioned.IsNumeric(array2[16]) ? Conversions.ToInteger(array2[16]) : 0);
				int num14 = (Versioned.IsNumeric(array2[17]) ? Conversions.ToInteger(array2[17]) : 0);
				int num15 = (Versioned.IsNumeric(array2[18]) ? Conversions.ToInteger(array2[18]) : 0);
				int num16 = (Versioned.IsNumeric(array2[19]) ? Conversions.ToInteger(array2[19]) : 0);
				int num17 = (Versioned.IsNumeric(array2[20]) ? Conversions.ToInteger(array2[20]) : 0);
				int num18 = (Versioned.IsNumeric(array2[21]) ? Conversions.ToInteger(array2[21]) : 0);
				int num19 = (Versioned.IsNumeric(array2[22]) ? Conversions.ToInteger(array2[22]) : 0);
				int num20 = (Versioned.IsNumeric(array2[23]) ? Conversions.ToInteger(array2[23]) : 0);
				int num21 = (Versioned.IsNumeric(array2[24]) ? Conversions.ToInteger(array2[24]) : 0);
				int num22 = (Versioned.IsNumeric(array2[25]) ? Conversions.ToInteger(array2[25]) : 0);
				if (Versioned.IsNumeric(array2[26]))
				{
					int num23 = Conversions.ToInteger(array2[26]);
				}
				else
				{
					int num23 = 0;
				}
				int num24 = (Versioned.IsNumeric(array2[27]) ? Conversions.ToInteger(array2[27]) : 0);
				int num25 = (Versioned.IsNumeric(array2[28]) ? Conversions.ToInteger(array2[28]) : 0);
				int num26 = (Versioned.IsNumeric(array2[29]) ? Conversions.ToInteger(array2[29]) : 0);
				int num27 = (Versioned.IsNumeric(array2[30]) ? Conversions.ToInteger(array2[30]) : 0);
				int num28 = (Versioned.IsNumeric(array2[32]) ? Conversions.ToInteger(array2[32]) : 0);
				int num29 = (Versioned.IsNumeric(array2[33]) ? Conversions.ToInteger(array2[33]) : 0);
				int num30 = (Versioned.IsNumeric(array2[34]) ? Conversions.ToInteger(array2[34]) : 0);
				int num31 = (Versioned.IsNumeric(array2[35]) ? Conversions.ToInteger(array2[35]) : 0);
				int num32 = (Versioned.IsNumeric(array2[36]) ? Conversions.ToInteger(array2[36]) : 0);
				int num33 = (Versioned.IsNumeric(array2[37]) ? Conversions.ToInteger(array2[37]) : 0);
				int num34 = (Versioned.IsNumeric(array2[38]) ? Conversions.ToInteger(array2[38]) : 0);
				int num35 = (Versioned.IsNumeric(array2[39]) ? Conversions.ToInteger(array2[39]) : 0);
				int num36 = (Versioned.IsNumeric(array2[40]) ? Conversions.ToInteger(array2[40]) : 0);
				int num37 = (Versioned.IsNumeric(array2[42]) ? Conversions.ToInteger(array2[42]) : 0);
				int num38 = (Versioned.IsNumeric(array2[43]) ? Conversions.ToInteger(array2[43]) : 0);
				int num39 = (Versioned.IsNumeric(array2[44]) ? Conversions.ToInteger(array2[44]) : 0);
				int num40 = (Versioned.IsNumeric(array2[49]) ? Conversions.ToInteger(array2[49]) : 0);
				cmdText = "INSERT INTO examenesdefL (codigo, nombre, letra, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, tipo, prioridad, repetible, columnas, externalizable, controlable, recepcionable, desvalidable, factor, replicas, indicaciones, urgente, excluido, cupos, subgrupo, estadistica, seleccion, rango, integral) ";
				cmdText = cmdText + "VALUES ('" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', '" + array2[8] + "', '" + array2[9] + "', '" + array2[10] + "', " + Conversions.ToString(num11) + ", '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', " + Conversions.ToString(num12) + ", " + Conversions.ToString(num13) + ", " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num17) + ", " + Conversions.ToString(num18) + ", " + Conversions.ToString(num19) + ", " + Conversions.ToString(num20) + ", " + Conversions.ToString(num21) + ", ";
				cmdText = cmdText + Conversions.ToString(num22) + ", '" + array2[26] + "', " + Conversions.ToString(num24) + ", " + Conversions.ToString(num25) + ", " + Conversions.ToString(num26) + ", " + Conversions.ToString(num27) + ", '" + array2[31] + "', " + Conversions.ToString(num28) + ", " + Conversions.ToString(num29) + ", ";
				cmdText = cmdText + Conversions.ToString(num30) + ", " + Conversions.ToString(num31) + ", " + Conversions.ToString(num32) + ", " + Conversions.ToString(num33) + ", " + Conversions.ToString(num34) + ", " + Conversions.ToString(num35) + ", " + Conversions.ToString(num36) + ", '" + array2[41] + "', " + Conversions.ToString(num37) + ", " + Conversions.ToString(num38) + ", " + Conversions.ToString(num39) + ", '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', " + Conversions.ToString(num40) + ")";
				break;
			}
			case "EXADET":
				cmdText = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, ";
				cmdText += "txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, ";
				cmdText += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
				cmdText += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
				cmdText += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
				cmdText += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
				cmdText += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50, ";
				cmdText += "num3, num4, col, ajustex, ajustey, texto6, texto7, numero4, num5, num6) VALUES ('";
				cmdText = cmdText + array2[1] + "', " + array2[2] + ", '" + array2[3] + "', " + array2[4] + ", " + array2[5] + ", " + array2[6] + ", " + array2[7] + ", " + array2[8] + ", '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', '" + array2[14] + "', " + array2[15] + ", '";
				cmdText = cmdText + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '";
				cmdText = cmdText + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '";
				cmdText = cmdText + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '";
				cmdText = cmdText + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '";
				cmdText = cmdText + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '";
				cmdText = cmdText + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "', '" + array2[70] + "', '" + array2[71] + "', '" + array2[72] + "', '" + array2[73] + "', '";
				cmdText = cmdText + array2[74] + "', '" + array2[75] + "', 1, " + array2[77] + ", " + array2[78] + ", '" + array2[79] + "', '" + array2[80] + "', '" + array2[81] + "', '" + array2[82] + "', '" + array2[83] + "')";
				break;
			case "EXACOS":
				cmdText = "INSERT INTO examenescosL (codigo, lista, valor) VALUES ('" + array2[1] + "', " + array2[2] + ", " + array2[3] + ")";
				break;
			case "ELE1":
			{
				int num41 = (Versioned.IsNumeric(array2[5]) ? Conversions.ToInteger(array2[5]) : 0);
				int num42 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
				int num43 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
				int num44 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
				int num45 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
				int num46 = (Versioned.IsNumeric(array2[11]) ? Conversions.ToInteger(array2[11]) : 0);
				int num47 = (Versioned.IsNumeric(array2[12]) ? Conversions.ToInteger(array2[12]) : 0);
				int num48 = (Versioned.IsNumeric(array2[14]) ? Conversions.ToInteger(array2[14]) : 0);
				cmdText = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, comportamientoweb, formato, formatoweb, base, bloqueo, grupo, ";
				cmdText += "asociado1, asociado2, asociado3, asociado4, asociado5, asociado6, asociado7, asociado8, asociado9, asociado10, ";
				cmdText += "asociado11, asociado12, asociado13, asociado14, asociado15, asociado16, asociado17, asociado18, asociado19, asociado20, ";
				cmdText += "asociado21, asociado22, asociado23, asociado24, asociado25, asociado26, asociado27, asociado28, asociado29, asociado30, ";
				cmdText += "asociado31, asociado32, asociado33, asociado34, asociado35, asociado36, asociado37, asociado38, asociado39, asociado40, ";
				cmdText += "asociado41, asociado42, asociado43, asociado44, asociado45, asociado46, asociado47, asociado48, asociado49, asociado50) VALUES (";
				cmdText = cmdText + "'" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', " + Conversions.ToString(num41) + ", " + Conversions.ToString(num42) + ", " + Conversions.ToString(num43) + ", " + Conversions.ToString(num44) + ", " + Conversions.ToString(num45) + ", '" + array2[10] + "', " + Conversions.ToString(num46) + ", " + Conversions.ToString(num47) + ", '" + array2[13] + "', " + Conversions.ToString(num48) + ", '" + array2[15] + "', '";
				cmdText = cmdText + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '" + array2[25] + "', '";
				cmdText = cmdText + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '" + array2[35] + "', '";
				cmdText = cmdText + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '" + array2[45] + "', '";
				cmdText = cmdText + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '" + array2[55] + "', '";
				cmdText = cmdText + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '" + array2[64] + "', '" + array2[65] + "')";
				break;
			}
			case "ELE6":
			{
				int num5 = (Versioned.IsNumeric(array2[1]) ? Conversions.ToInteger(array2[1]) : 0);
				int num6 = (Versioned.IsNumeric(array2[6]) ? Conversions.ToInteger(array2[6]) : 0);
				int num7 = (Versioned.IsNumeric(array2[7]) ? Conversions.ToInteger(array2[7]) : 0);
				int num8 = (Versioned.IsNumeric(array2[8]) ? Conversions.ToInteger(array2[8]) : 0);
				int num9 = (Versioned.IsNumeric(array2[9]) ? Conversions.ToInteger(array2[9]) : 0);
				int num10 = (Versioned.IsNumeric(array2[14]) ? Conversions.ToInteger(array2[14]) : 0);
				cmdText = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, formato, base, grupo, posicion, ";
				cmdText += "asociado1, asociado2, asociado3, asociado4, asociado5, asociado6, asociado7, asociado8, asociado9, asociado10, ";
				cmdText += "asociado11, asociado12, asociado13, asociado14, asociado15, asociado16, asociado17, asociado18, asociado19, asociado20, ";
				cmdText += "asociado21, asociado22, asociado23, asociado24, asociado25, asociado26, asociado27, asociado28, asociado29, asociado30, ";
				cmdText += "asociado31, asociado32, asociado33, asociado34, asociado35, asociado36, asociado37, asociado38, asociado39, asociado40, ";
				cmdText += "asociado41, asociado42, asociado43, asociado44, asociado45, asociado46, asociado47, asociado48, asociado49, asociado50) VALUES (";
				cmdText = cmdText + Conversions.ToString(num5) + ", '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num9) + ", '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', " + Conversions.ToString(num10) + ", '";
				cmdText = cmdText + array2[15] + "', '" + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '" + array2[24] + "', '";
				cmdText = cmdText + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '" + array2[34] + "', '";
				cmdText = cmdText + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '" + array2[44] + "', '";
				cmdText = cmdText + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '" + array2[54] + "', '";
				cmdText = cmdText + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '')";
				break;
			}
			}
			if (Operators.CompareString(cmdText, "", TextCompare: false) != 0)
			{
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			}
			num2 = checked(num2 + 1);
		}
		oleDbConnection2.Close();
	}

	public string BuscarIdWeb()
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
				return oleDbDataReader["idweb"].ToString();
			}
			return string.Empty;
		}
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		string right = TSSLFecha.Text;
		TSSLFecha.Text = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year;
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
				int num4 = Conversions.ToInteger(Strings.Left(TBHora.Text, 2));
				int num5 = Conversions.ToInteger(Strings.Right(TBHora.Text, 2));
				if ((DateAndTime.Now.Hour == num4) & (DateAndTime.Now.Minute == num5))
				{
					DateTime now = DateTime.Now;
					DateTime now2 = DateTime.Now;
					now = DateAndTime.DateAdd(DateInterval.Day, 0 - DateTime.Now.DayOfWeek, now2);
					RespaldarIngresosTxtWeb(now, now2, auto: true);
					string text2 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
					string text3 = "Ingresos de " + now.Day.ToString("00") + "." + now.Month.ToString("00") + "." + now.Year + " a " + now2.Day.ToString("00") + "." + now2.Month.ToString("00") + "." + now2.Year;
					string cmdText = "INSERT INTO respaldosL (fechahora, usuario, respaldo) VALUES ('" + text2 + "', '" + Class4.CodigoDe("usuariosL", TSSLUsuario.Text) + "', '" + text3 + "')";
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					oleDbConnection.Close();
					LeerRespaldos();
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
