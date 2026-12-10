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
public class Menu81_ConexionEquipos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBTipo")]
	private ComboBox _CBTipo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CBEquipo")]
	private ComboBox _CBEquipo;

	[AccessedThroughProperty("CBParada")]
	private ComboBox _CBParada;

	[AccessedThroughProperty("CBBits")]
	private ComboBox _CBBits;

	[AccessedThroughProperty("CBParidad")]
	private ComboBox _CBParidad;

	[AccessedThroughProperty("CBVelocidad")]
	private ComboBox _CBVelocidad;

	[AccessedThroughProperty("LBitsP")]
	private Label _LBitsP;

	[AccessedThroughProperty("LBitsD")]
	private Label _LBitsD;

	[AccessedThroughProperty("LPar")]
	private Label _LPar;

	[AccessedThroughProperty("LVelocidad")]
	private Label _LVelocidad;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("BCancelarE")]
	private Button _BCancelarE;

	[AccessedThroughProperty("BAceptarE")]
	private Button _BAceptarE;

	[AccessedThroughProperty("DGVEquivalencias")]
	private DataGridView _DGVEquivalencias;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("DGVParametros")]
	private DataGridView _DGVParametros;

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

	[AccessedThroughProperty("LPuerto")]
	private Label _LPuerto;

	[AccessedThroughProperty("TBPuerto")]
	private TextBox _TBPuerto;

	[AccessedThroughProperty("LBExamenes")]
	private ListBox _LBExamenes;

	[AccessedThroughProperty("CBInstancia")]
	private ComboBox _CBInstancia;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("CBNumero")]
	private ComboBox _CBNumero;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("CBDigitos")]
	private ComboBox _CBDigitos;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("CBRegistro")]
	private ComboBox _CBRegistro;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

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

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("BAgregarI")]
	private Button _BAgregarI;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("DGVEquipos")]
	private DataGridView _DGVEquipos;

	[AccessedThroughProperty("BEquipar")]
	private Button _BEquipar;

	[AccessedThroughProperty("BModificarE")]
	private Button _BModificarE;

	[AccessedThroughProperty("BAgregarE")]
	private Button _BAgregarE;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBInterpretacionE")]
	private TextBox _TBInterpretacionE;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TBNumeroE")]
	private TextBox _TBNumeroE;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("TBRecepcionE")]
	private TextBox _TBRecepcionE;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBCodigoE")]
	private TextBox _TBCodigoE;

	[AccessedThroughProperty("BEnviar")]
	private Button _BEnviar;

	[AccessedThroughProperty("BIncorporar")]
	private Button _BIncorporar;

	[AccessedThroughProperty("GBDef")]
	private GroupBox _GBDef;

	[AccessedThroughProperty("BIncorporarE")]
	private Button _BIncorporarE;

	[AccessedThroughProperty("BEnviarE")]
	private Button _BEnviarE;

	[AccessedThroughProperty("BEliminarI")]
	private Button _BEliminarI;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CBCarga")]
	private ComboBox _CBCarga;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("LDir")]
	private Label _LDir;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TBDigitos")]
	private TextBox _TBDigitos;

	[AccessedThroughProperty("TBInicio")]
	private TextBox _TBInicio;

	[AccessedThroughProperty("TBDireccion")]
	private TextBox _TBDireccion;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TBControl1")]
	private TextBox _TBControl1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBControl3")]
	private TextBox _TBControl3;

	[AccessedThroughProperty("TBControl2")]
	private TextBox _TBControl2;

	private const int indice = 16;

	private string servidorlab;

	private string servidorweb0;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string registro;

	private string entrada;

	private string salida;

	private int fila;

	private int ninstancia;

	private bool admin;

	private bool soporte;

	private bool procesoI;

	private bool procesoE;

	private bool nuevoI;

	private bool nuevoE;

	private bool monitor;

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

	internal virtual ComboBox CBTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo = value;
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

	internal virtual ComboBox CBEquipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEquipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEquipo = value;
		}
	}

	internal virtual ComboBox CBParada
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBParada;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBParada = value;
		}
	}

	internal virtual ComboBox CBBits
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBBits;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBBits = value;
		}
	}

	internal virtual ComboBox CBParidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBParidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBParidad = value;
		}
	}

	internal virtual ComboBox CBVelocidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBVelocidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBVelocidad = value;
		}
	}

	internal virtual Label LBitsP
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBitsP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBitsP = value;
		}
	}

	internal virtual Label LBitsD
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBitsD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBitsD = value;
		}
	}

	internal virtual Label LPar
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPar = value;
		}
	}

	internal virtual Label LVelocidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _LVelocidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LVelocidad = value;
		}
	}

	internal virtual Button BModificarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarI != null)
			{
				_BModificarI.Click -= BModificarI_Click;
			}
			_BModificarI = value;
			if (_BModificarI != null)
			{
				_BModificarI.Click += BModificarI_Click;
			}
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

	internal virtual Button BCancelarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE != null)
			{
				_BCancelarE.Click -= BCancelarE_Click;
			}
			_BCancelarE = value;
			if (_BCancelarE != null)
			{
				_BCancelarE.Click += BCancelarE_Click;
			}
		}
	}

	internal virtual Button BAceptarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE != null)
			{
				_BAceptarE.Click -= BAceptarE_Click;
			}
			_BAceptarE = value;
			if (_BAceptarE != null)
			{
				_BAceptarE.Click += BAceptarE_Click;
			}
		}
	}

	internal virtual DataGridView DGVEquivalencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEquivalencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEquivalencias != null)
			{
				_DGVEquivalencias.CellContentClick -= DGVEquivalencias_CellContentClick;
				_DGVEquivalencias.CurrentCellChanged -= DGVEquivalencias_CurrentCellChanged;
			}
			_DGVEquivalencias = value;
			if (_DGVEquivalencias != null)
			{
				_DGVEquivalencias.CellContentClick += DGVEquivalencias_CellContentClick;
				_DGVEquivalencias.CurrentCellChanged += DGVEquivalencias_CurrentCellChanged;
			}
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

	internal virtual Button BCancelarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarI != null)
			{
				_BCancelarI.Click -= BCancelarI_Click;
			}
			_BCancelarI = value;
			if (_BCancelarI != null)
			{
				_BCancelarI.Click += BCancelarI_Click;
			}
		}
	}

	internal virtual Button BAceptarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarI != null)
			{
				_BAceptarI.Click -= BAceptarI_Click;
			}
			_BAceptarI = value;
			if (_BAceptarI != null)
			{
				_BAceptarI.Click += BAceptarI_Click;
			}
		}
	}

	internal virtual DataGridView DGVParametros
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVParametros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVParametros != null)
			{
				_DGVParametros.CellContentClick -= DGVParametros_CellContentClick;
				_DGVParametros.CellBeginEdit -= DGVParametros_CellBeginEdit;
			}
			_DGVParametros = value;
			if (_DGVParametros != null)
			{
				_DGVParametros.CellContentClick += DGVParametros_CellContentClick;
				_DGVParametros.CellBeginEdit += DGVParametros_CellBeginEdit;
			}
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

	internal virtual Label LPuerto
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPuerto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPuerto = value;
		}
	}

	internal virtual TextBox TBPuerto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPuerto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPuerto = value;
		}
	}

	internal virtual ListBox LBExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBExamenes != null)
			{
				_LBExamenes.LostFocus -= LBExamenes_LostFocus;
				_LBExamenes.KeyPress -= LBExamenes_KeyPress;
				_LBExamenes.Click -= LBExamenes_Click;
			}
			_LBExamenes = value;
			if (_LBExamenes != null)
			{
				_LBExamenes.LostFocus += LBExamenes_LostFocus;
				_LBExamenes.KeyPress += LBExamenes_KeyPress;
				_LBExamenes.Click += LBExamenes_Click;
			}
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

	internal virtual FolderBrowserDialog FolderBrowserDialog
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog = value;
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

	internal virtual ComboBox CBNumero
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNumero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNumero = value;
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

	internal virtual ComboBox CBDigitos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDigitos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBDigitos = value;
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

	internal virtual ComboBox CBRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBRegistro = value;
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

	internal virtual Button BPegar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPegar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPegar != null)
			{
				_BPegar.Click -= BPegar_Click;
			}
			_BPegar = value;
			if (_BPegar != null)
			{
				_BPegar.Click += BPegar_Click;
			}
		}
	}

	internal virtual Button BCopiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCopiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCopiar != null)
			{
				_BCopiar.Click -= BCopiar_Click;
			}
			_BCopiar = value;
			if (_BCopiar != null)
			{
				_BCopiar.Click += BCopiar_Click;
			}
		}
	}

	internal virtual Button BAgregarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgregarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgregarI != null)
			{
				_BAgregarI.Click -= BAgregarI_Click;
			}
			_BAgregarI = value;
			if (_BAgregarI != null)
			{
				_BAgregarI.Click += BAgregarI_Click;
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

	internal virtual Panel Panel9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel9 = value;
		}
	}

	internal virtual DataGridView DGVEquipos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEquipos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CurrentCellChanged -= DGVEquipos_CurrentCellChanged;
				_DGVEquipos.CellContentClick -= DGVEquipos_CellContentClick;
			}
			_DGVEquipos = value;
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CurrentCellChanged += DGVEquipos_CurrentCellChanged;
				_DGVEquipos.CellContentClick += DGVEquipos_CellContentClick;
			}
		}
	}

	internal virtual Button BEquipar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEquipar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEquipar != null)
			{
				_BEquipar.Click -= BEquipar_Click;
			}
			_BEquipar = value;
			if (_BEquipar != null)
			{
				_BEquipar.Click += BEquipar_Click;
			}
		}
	}

	internal virtual Button BModificarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE != null)
			{
				_BModificarE.Click -= BModificarE_Click;
			}
			_BModificarE = value;
			if (_BModificarE != null)
			{
				_BModificarE.Click += BModificarE_Click;
			}
		}
	}

	internal virtual Button BAgregarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgregarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgregarE != null)
			{
				_BAgregarE.Click -= BAgregarE_Click;
			}
			_BAgregarE = value;
			if (_BAgregarE != null)
			{
				_BAgregarE.Click += BAgregarE_Click;
			}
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

	internal virtual TextBox TBInterpretacionE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInterpretacionE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInterpretacionE = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual TextBox TBNumeroE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNumeroE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNumeroE = value;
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

	internal virtual TextBox TBRecepcionE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRecepcionE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRecepcionE = value;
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

	internal virtual TextBox TBCodigoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE = value;
		}
	}

	internal virtual Button BEnviar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEnviar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEnviar != null)
			{
				_BEnviar.Click -= BEnviar_Click;
			}
			_BEnviar = value;
			if (_BEnviar != null)
			{
				_BEnviar.Click += BEnviar_Click;
			}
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

	internal virtual GroupBox GBDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBDef = value;
		}
	}

	internal virtual Button BIncorporarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIncorporarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIncorporarE != null)
			{
				_BIncorporarE.Click -= BIncorporarE_Click;
			}
			_BIncorporarE = value;
			if (_BIncorporarE != null)
			{
				_BIncorporarE.Click += BIncorporarE_Click;
			}
		}
	}

	internal virtual Button BEnviarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEnviarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEnviarE != null)
			{
				_BEnviarE.Click -= BEnviarE_Click;
			}
			_BEnviarE = value;
			if (_BEnviarE != null)
			{
				_BEnviarE.Click += BEnviarE_Click;
			}
		}
	}

	internal virtual Button BEliminarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarI != null)
			{
				_BEliminarI.Click -= BEliminarI_Click;
			}
			_BEliminarI = value;
			if (_BEliminarI != null)
			{
				_BEliminarI.Click += BEliminarI_Click;
			}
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

	internal virtual ComboBox CBCarga
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCarga;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCarga = value;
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

	internal virtual Button BRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRefresco != null)
			{
				_BRefresco.Click -= BRefresco_Click;
			}
			_BRefresco = value;
			if (_BRefresco != null)
			{
				_BRefresco.Click += BRefresco_Click;
			}
		}
	}

	internal virtual Label LDir
	{
		[DebuggerNonUserCode]
		get
		{
			return _LDir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LDir = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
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

	internal virtual TextBox TBDigitos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDigitos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDigitos = value;
		}
	}

	internal virtual TextBox TBInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInicio = value;
		}
	}

	internal virtual TextBox TBDireccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDireccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDireccion = value;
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

	internal virtual TextBox TBControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl1 != null)
			{
				_TBControl1.KeyPress -= TBControl1_KeyPress;
			}
			_TBControl1 = value;
			if (_TBControl1 != null)
			{
				_TBControl1.KeyPress += TBControl1_KeyPress;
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

	internal virtual TextBox TBControl3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl3 != null)
			{
				_TBControl3.KeyPress -= TBControl3_KeyPress;
			}
			_TBControl3 = value;
			if (_TBControl3 != null)
			{
				_TBControl3.KeyPress += TBControl3_KeyPress;
			}
		}
	}

	internal virtual TextBox TBControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl2 != null)
			{
				_TBControl2.KeyPress -= TBControl2_KeyPress;
			}
			_TBControl2 = value;
			if (_TBControl2 != null)
			{
				_TBControl2.KeyPress += TBControl2_KeyPress;
			}
		}
	}

	public Menu81_ConexionEquipos()
	{
		Load += Conexion_Load;
		FormClosing += Me_FormClosing;
		KeyUp += Conexion_KeyUp;
		Activated += Conexion_Activated;
		__ENCList.Add(new WeakReference(this));
		monitor = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu81_ConexionEquipos));
		this.CBParada = new System.Windows.Forms.ComboBox();
		this.CBNumero = new System.Windows.Forms.ComboBox();
		this.LBitsP = new System.Windows.Forms.Label();
		this.CBBits = new System.Windows.Forms.ComboBox();
		this.CBRegistro = new System.Windows.Forms.ComboBox();
		this.CBParidad = new System.Windows.Forms.ComboBox();
		this.LBitsD = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.CBVelocidad = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.LPar = new System.Windows.Forms.Label();
		this.CBDigitos = new System.Windows.Forms.ComboBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.CBEquipo = new System.Windows.Forms.ComboBox();
		this.LVelocidad = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.CBInstancia = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.LPuerto = new System.Windows.Forms.Label();
		this.TBPuerto = new System.Windows.Forms.TextBox();
		this.CBTipo = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._BAgregarI = new System.Windows.Forms.Button();
		this._BAgregarI.Click += new System.EventHandler(this.BAgregarI_Click);
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label19 = new System.Windows.Forms.Label();
		this.TBInterpretacionE = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.TBNumeroE = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.TBRecepcionE = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBCodigoE = new System.Windows.Forms.TextBox();
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this._BAgregarE = new System.Windows.Forms.Button();
		this._BAgregarE.Click += new System.EventHandler(this.BAgregarE_Click);
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this._DGVEquivalencias = new System.Windows.Forms.DataGridView();
		this._DGVEquivalencias.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVEquivalencias_CellContentClick);
		this._DGVEquivalencias.CurrentCellChanged += new System.EventHandler(this.DGVEquivalencias_CurrentCellChanged);
		this._BEnviarE = new System.Windows.Forms.Button();
		this._BEnviarE.Click += new System.EventHandler(this.BEnviarE_Click);
		this._BIncorporarE = new System.Windows.Forms.Button();
		this._BIncorporarE.Click += new System.EventHandler(this.BIncorporarE_Click);
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GBDef = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._TBControl3 = new System.Windows.Forms.TextBox();
		this._TBControl3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl3_KeyPress);
		this._TBControl2 = new System.Windows.Forms.TextBox();
		this._TBControl2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl2_KeyPress);
		this._TBControl1 = new System.Windows.Forms.TextBox();
		this._TBControl1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl1_KeyPress);
		this.TBDireccion = new System.Windows.Forms.TextBox();
		this.LDir = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBDigitos = new System.Windows.Forms.TextBox();
		this.TBInicio = new System.Windows.Forms.TextBox();
		this.CBCarga = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this._BEnviar = new System.Windows.Forms.Button();
		this._BEnviar.Click += new System.EventHandler(this.BEnviar_Click);
		this._BIncorporar = new System.Windows.Forms.Button();
		this._BIncorporar.Click += new System.EventHandler(this.BIncorporar_Click);
		this._LBExamenes = new System.Windows.Forms.ListBox();
		this._LBExamenes.LostFocus += new System.EventHandler(this.LBExamenes_LostFocus);
		this._LBExamenes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBExamenes_KeyPress);
		this._LBExamenes.Click += new System.EventHandler(this.LBExamenes_Click);
		this._BEquipar = new System.Windows.Forms.Button();
		this._BEquipar.Click += new System.EventHandler(this.BEquipar_Click);
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._DGVParametros = new System.Windows.Forms.DataGridView();
		this._DGVParametros.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVParametros_CellContentClick);
		this._DGVParametros.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVParametros_CellBeginEdit);
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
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
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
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
		this.Label13 = new System.Windows.Forms.Label();
		this.Panel9 = new System.Windows.Forms.Panel();
		this._BEliminarI = new System.Windows.Forms.Button();
		this._BEliminarI.Click += new System.EventHandler(this.BEliminarI_Click);
		this._DGVEquipos = new System.Windows.Forms.DataGridView();
		this._DGVEquipos.CurrentCellChanged += new System.EventHandler(this.DGVEquipos_CurrentCellChanged);
		this._DGVEquipos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVEquipos_CellContentClick);
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEquivalencias).BeginInit();
		this.Panel3.SuspendLayout();
		this.GBDef.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVParametros).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.Panel9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).BeginInit();
		this.SuspendLayout();
		this.CBParada.BackColor = System.Drawing.SystemColors.Window;
		this.CBParada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBParada.FormattingEnabled = true;
		this.CBParada.Items.AddRange(new object[3] { "", "1", "2" });
		System.Windows.Forms.ComboBox cBParada = this.CBParada;
		System.Drawing.Point location = new System.Drawing.Point(517, 61);
		cBParada.Location = location;
		this.CBParada.Name = "CBParada";
		System.Windows.Forms.ComboBox cBParada2 = this.CBParada;
		System.Drawing.Size size = new System.Drawing.Size(45, 21);
		cBParada2.Size = size;
		this.CBParada.TabIndex = 24;
		this.CBNumero.BackColor = System.Drawing.SystemColors.Window;
		this.CBNumero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNumero.Enabled = false;
		this.CBNumero.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBNumero.FormattingEnabled = true;
		this.CBNumero.Items.AddRange(new object[4] { "", "1", "2", "3" });
		System.Windows.Forms.ComboBox cBNumero = this.CBNumero;
		location = new System.Drawing.Point(175, 24);
		cBNumero.Location = location;
		this.CBNumero.Name = "CBNumero";
		System.Windows.Forms.ComboBox cBNumero2 = this.CBNumero;
		size = new System.Drawing.Size(39, 21);
		cBNumero2.Size = size;
		this.CBNumero.TabIndex = 65;
		System.Windows.Forms.Label lBitsP = this.LBitsP;
		location = new System.Drawing.Point(499, 47);
		lBitsP.Location = location;
		this.LBitsP.Name = "LBitsP";
		System.Windows.Forms.Label lBitsP2 = this.LBitsP;
		size = new System.Drawing.Size(97, 17);
		lBitsP2.Size = size;
		this.LBitsP.TabIndex = 3;
		this.LBitsP.Text = "Bits de Parada";
		this.CBBits.BackColor = System.Drawing.SystemColors.Window;
		this.CBBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBBits.FormattingEnabled = true;
		this.CBBits.Items.AddRange(new object[3] { "", "7", "8" });
		System.Windows.Forms.ComboBox cBBits = this.CBBits;
		location = new System.Drawing.Point(437, 61);
		cBBits.Location = location;
		this.CBBits.Name = "CBBits";
		System.Windows.Forms.ComboBox cBBits2 = this.CBBits;
		size = new System.Drawing.Size(45, 21);
		cBBits2.Size = size;
		this.CBBits.TabIndex = 23;
		this.CBRegistro.BackColor = System.Drawing.SystemColors.Window;
		this.CBRegistro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBRegistro.FormattingEnabled = true;
		this.CBRegistro.Items.AddRange(new object[3] { "", "local (txt)", "global (b.d.)" });
		System.Windows.Forms.ComboBox cBRegistro = this.CBRegistro;
		location = new System.Drawing.Point(695, 24);
		cBRegistro.Location = location;
		this.CBRegistro.Name = "CBRegistro";
		System.Windows.Forms.ComboBox cBRegistro2 = this.CBRegistro;
		size = new System.Drawing.Size(93, 21);
		cBRegistro2.Size = size;
		this.CBRegistro.TabIndex = 67;
		this.CBParidad.BackColor = System.Drawing.SystemColors.Window;
		this.CBParidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBParidad.FormattingEnabled = true;
		this.CBParidad.Items.AddRange(new object[4] { "", "sin (n)", "par (e)", "impar (o)" });
		System.Windows.Forms.ComboBox cBParidad = this.CBParidad;
		location = new System.Drawing.Point(319, 61);
		cBParidad.Location = location;
		this.CBParidad.Name = "CBParidad";
		System.Windows.Forms.ComboBox cBParidad2 = this.CBParidad;
		size = new System.Drawing.Size(87, 21);
		cBParidad2.Size = size;
		this.CBParidad.TabIndex = 22;
		this.LBitsD.AutoSize = true;
		System.Windows.Forms.Label lBitsD = this.LBitsD;
		location = new System.Drawing.Point(417, 47);
		lBitsD.Location = location;
		this.LBitsD.Name = "LBitsD";
		System.Windows.Forms.Label lBitsD2 = this.LBitsD;
		size = new System.Drawing.Size(83, 13);
		lBitsD2.Size = size;
		this.LBitsD.TabIndex = 2;
		this.LBitsD.Text = "Bits de Datos";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label = this.Label18;
		location = new System.Drawing.Point(188, 9);
		label.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label2 = this.Label18;
		size = new System.Drawing.Size(16, 13);
		label2.Size = size;
		this.Label18.TabIndex = 64;
		this.Label18.Text = "#";
		this.CBVelocidad.BackColor = System.Drawing.SystemColors.Window;
		this.CBVelocidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBVelocidad.FormattingEnabled = true;
		this.CBVelocidad.Items.AddRange(new object[9] { "", "115200", "57600", "38400", "19200", "9600", "4800", "2400", "1200" });
		System.Windows.Forms.ComboBox cBVelocidad = this.CBVelocidad;
		location = new System.Drawing.Point(225, 61);
		cBVelocidad.Location = location;
		this.CBVelocidad.Name = "CBVelocidad";
		System.Windows.Forms.ComboBox cBVelocidad2 = this.CBVelocidad;
		size = new System.Drawing.Size(78, 21);
		cBVelocidad2.Size = size;
		this.CBVelocidad.TabIndex = 21;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label12;
		location = new System.Drawing.Point(692, 9);
		label3.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label4 = this.Label12;
		size = new System.Drawing.Size(54, 13);
		label4.Size = size;
		this.Label12.TabIndex = 66;
		this.Label12.Text = "Registro";
		this.LPar.AutoSize = true;
		System.Windows.Forms.Label lPar = this.LPar;
		location = new System.Drawing.Point(316, 47);
		lPar.Location = location;
		this.LPar.Name = "LPar";
		System.Windows.Forms.Label lPar2 = this.LPar;
		size = new System.Drawing.Size(50, 13);
		lPar2.Size = size;
		this.LPar.TabIndex = 1;
		this.LPar.Text = "Paridad";
		this.CBDigitos.BackColor = System.Drawing.SystemColors.Window;
		this.CBDigitos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBDigitos.Enabled = false;
		this.CBDigitos.FormattingEnabled = true;
		this.CBDigitos.Items.AddRange(new object[7] { "", "3", "4", "5", "6", "7", "8" });
		System.Windows.Forms.ComboBox cBDigitos = this.CBDigitos;
		location = new System.Drawing.Point(361, 24);
		cBDigitos.Location = location;
		this.CBDigitos.Name = "CBDigitos";
		System.Windows.Forms.ComboBox cBDigitos2 = this.CBDigitos;
		size = new System.Drawing.Size(45, 21);
		cBDigitos2.Size = size;
		this.CBDigitos.TabIndex = 65;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label14;
		location = new System.Drawing.Point(339, 9);
		label5.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label6 = this.Label14;
		size = new System.Drawing.Size(85, 13);
		label6.Size = size;
		this.Label14.TabIndex = 64;
		this.Label14.Text = "Dígitos Orden";
		this.CBEquipo.BackColor = System.Drawing.SystemColors.Window;
		this.CBEquipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEquipo.Enabled = false;
		this.CBEquipo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEquipo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEquipo = this.CBEquipo;
		location = new System.Drawing.Point(12, 24);
		cBEquipo.Location = location;
		this.CBEquipo.Name = "CBEquipo";
		System.Windows.Forms.ComboBox cBEquipo2 = this.CBEquipo;
		size = new System.Drawing.Size(160, 21);
		cBEquipo2.Size = size;
		this.CBEquipo.TabIndex = 21;
		this.LVelocidad.AutoSize = true;
		System.Windows.Forms.Label lVelocidad = this.LVelocidad;
		location = new System.Drawing.Point(223, 47);
		lVelocidad.Location = location;
		this.LVelocidad.Name = "LVelocidad";
		System.Windows.Forms.Label lVelocidad2 = this.LVelocidad;
		size = new System.Drawing.Size(61, 13);
		lVelocidad2.Size = size;
		this.LVelocidad.TabIndex = 0;
		this.LVelocidad.Text = "Velocidad";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(9, 9);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(67, 13);
		label8.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Analizador";
		this.CBInstancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBInstancia.Enabled = false;
		this.CBInstancia.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBInstancia.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBInstancia.FormattingEnabled = true;
		this.CBInstancia.Items.AddRange(new object[16]
		{
			"", "Segunda", "Tercera", "Cuarta", "Quinta", "Sexta", "Séptima", "Octava", "Novena", "Décima",
			"Décimo Primera", "Décimo Segunda", "Décimo Tercera", "Décimo Cuarta", "Décimo Quinta", "Décimo Sexta"
		});
		System.Windows.Forms.ComboBox cBInstancia = this.CBInstancia;
		location = new System.Drawing.Point(225, 24);
		cBInstancia.Location = location;
		this.CBInstancia.Name = "CBInstancia";
		System.Windows.Forms.ComboBox cBInstancia2 = this.CBInstancia;
		size = new System.Drawing.Size(124, 21);
		cBInstancia2.Size = size;
		this.CBInstancia.TabIndex = 60;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(222, 9);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(59, 13);
		label10.Size = size;
		this.Label7.TabIndex = 52;
		this.Label7.Text = "Instancia";
		this.LPuerto.AutoSize = true;
		System.Windows.Forms.Label lPuerto = this.LPuerto;
		location = new System.Drawing.Point(163, 47);
		lPuerto.Location = location;
		this.LPuerto.Name = "LPuerto";
		System.Windows.Forms.Label lPuerto2 = this.LPuerto;
		size = new System.Drawing.Size(44, 13);
		lPuerto2.Size = size;
		this.LPuerto.TabIndex = 56;
		this.LPuerto.Text = "Puerto";
		this.TBPuerto.BackColor = System.Drawing.SystemColors.Window;
		this.TBPuerto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPuerto.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPuerto = this.TBPuerto;
		location = new System.Drawing.Point(155, 61);
		tBPuerto.Location = location;
		this.TBPuerto.MaxLength = 5;
		this.TBPuerto.Name = "TBPuerto";
		this.TBPuerto.ReadOnly = true;
		System.Windows.Forms.TextBox tBPuerto2 = this.TBPuerto;
		size = new System.Drawing.Size(59, 22);
		tBPuerto2.Size = size;
		this.TBPuerto.TabIndex = 55;
		this.TBPuerto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBTipo.BackColor = System.Drawing.SystemColors.Window;
		this.CBTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo.FormattingEnabled = true;
		this.CBTipo.Items.AddRange(new object[5] { "", "Puerto Serial", "Archivo de Texto", "Planilla Excel", "Puerto TCP/IP" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo;
		location = new System.Drawing.Point(13, 61);
		cBTipo.Location = location;
		this.CBTipo.Name = "CBTipo";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo;
		size = new System.Drawing.Size(126, 21);
		cBTipo2.Size = size;
		this.CBTipo.TabIndex = 23;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(9, 47);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(61, 13);
		label12.Size = size;
		this.Label2.TabIndex = 22;
		this.Label2.Text = "Conexión";
		System.Windows.Forms.Button bAgregarI = this._BAgregarI;
		location = new System.Drawing.Point(23, 194);
		bAgregarI.Location = location;
		this._BAgregarI.Name = "BAgregarI";
		System.Windows.Forms.Button bAgregarI2 = this._BAgregarI;
		size = new System.Drawing.Size(69, 24);
		bAgregarI2.Size = size;
		this._BAgregarI.TabIndex = 68;
		this._BAgregarI.Text = "Agregar";
		this._BAgregarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(100, 194);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(69, 24);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 51;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.Label19);
		this.Panel2.Controls.Add(this.TBInterpretacionE);
		this.Panel2.Controls.Add(this.Label20);
		this.Panel2.Controls.Add(this.TBNumeroE);
		this.Panel2.Controls.Add(this.Label17);
		this.Panel2.Controls.Add(this.TBRecepcionE);
		this.Panel2.Controls.Add(this.Label8);
		this.Panel2.Controls.Add(this.TBCodigoE);
		this.Panel2.Controls.Add(this._BModificarE);
		this.Panel2.Controls.Add(this._BAgregarE);
		this.Panel2.Controls.Add(this._BCancelarE);
		this.Panel2.Controls.Add(this._BAceptarE);
		this.Panel2.Controls.Add(this._DGVEquivalencias);
		this.Panel2.Controls.Add(this._BEnviarE);
		this.Panel2.Controls.Add(this._BIncorporarE);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(522, 445);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(459, 224);
		panel2.Size = size;
		this.Panel2.TabIndex = 98;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label19;
		location = new System.Drawing.Point(143, 34);
		label13.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label14 = this.Label19;
		size = new System.Drawing.Size(88, 13);
		label14.Size = size;
		this.Label19.TabIndex = 80;
		this.Label19.Text = "Interpretación";
		this.TBInterpretacionE.BackColor = System.Drawing.SystemColors.Window;
		this.TBInterpretacionE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBInterpretacionE.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInterpretacionE = this.TBInterpretacionE;
		location = new System.Drawing.Point(236, 31);
		tBInterpretacionE.Location = location;
		this.TBInterpretacionE.MaxLength = 50;
		this.TBInterpretacionE.Name = "TBInterpretacionE";
		this.TBInterpretacionE.ReadOnly = true;
		System.Windows.Forms.TextBox tBInterpretacionE2 = this.TBInterpretacionE;
		size = new System.Drawing.Size(174, 22);
		tBInterpretacionE2.Size = size;
		this.TBInterpretacionE.TabIndex = 79;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label20;
		location = new System.Drawing.Point(66, 34);
		label15.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label16 = this.Label20;
		size = new System.Drawing.Size(16, 13);
		label16.Size = size;
		this.Label20.TabIndex = 78;
		this.Label20.Text = "#";
		this.TBNumeroE.BackColor = System.Drawing.SystemColors.MenuBar;
		this.TBNumeroE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNumeroE.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNumeroE = this.TBNumeroE;
		location = new System.Drawing.Point(87, 31);
		tBNumeroE.Location = location;
		this.TBNumeroE.MaxLength = 5;
		this.TBNumeroE.Name = "TBNumeroE";
		this.TBNumeroE.ReadOnly = true;
		System.Windows.Forms.TextBox tBNumeroE2 = this.TBNumeroE;
		size = new System.Drawing.Size(41, 22);
		tBNumeroE2.Size = size;
		this.TBNumeroE.TabIndex = 77;
		this.TBNumeroE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label17;
		location = new System.Drawing.Point(143, 9);
		label17.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label18 = this.Label17;
		size = new System.Drawing.Size(65, 13);
		label18.Size = size;
		this.Label17.TabIndex = 76;
		this.Label17.Text = "Recepción";
		this.TBRecepcionE.BackColor = System.Drawing.SystemColors.Window;
		this.TBRecepcionE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRecepcionE.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRecepcionE = this.TBRecepcionE;
		location = new System.Drawing.Point(236, 6);
		tBRecepcionE.Location = location;
		this.TBRecepcionE.MaxLength = 50;
		this.TBRecepcionE.Name = "TBRecepcionE";
		this.TBRecepcionE.ReadOnly = true;
		System.Windows.Forms.TextBox tBRecepcionE2 = this.TBRecepcionE;
		size = new System.Drawing.Size(174, 22);
		tBRecepcionE2.Size = size;
		this.TBRecepcionE.TabIndex = 75;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label8;
		location = new System.Drawing.Point(35, 9);
		label19.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label20 = this.Label8;
		size = new System.Drawing.Size(47, 13);
		label20.Size = size;
		this.Label8.TabIndex = 74;
		this.Label8.Text = "Código";
		this.TBCodigoE.BackColor = System.Drawing.SystemColors.Window;
		this.TBCodigoE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE;
		location = new System.Drawing.Point(87, 6);
		tBCodigoE.Location = location;
		this.TBCodigoE.MaxLength = 5;
		this.TBCodigoE.Name = "TBCodigoE";
		this.TBCodigoE.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE;
		size = new System.Drawing.Size(41, 22);
		tBCodigoE2.Size = size;
		this.TBCodigoE.TabIndex = 73;
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(109, 194);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(76, 24);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 70;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAgregarE = this._BAgregarE;
		location = new System.Drawing.Point(28, 194);
		bAgregarE.Location = location;
		this._BAgregarE.Name = "BAgregarE";
		System.Windows.Forms.Button bAgregarE2 = this._BAgregarE;
		size = new System.Drawing.Size(76, 24);
		bAgregarE2.Size = size;
		this._BAgregarE.TabIndex = 71;
		this._BAgregarE.Text = "Agregar";
		this._BAgregarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(350, 194);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(76, 24);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 56;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(270, 194);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(76, 24);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 55;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		this._DGVEquivalencias.AllowUserToAddRows = false;
		this._DGVEquivalencias.AllowUserToDeleteRows = false;
		this._DGVEquivalencias.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEquivalencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEquivalencias = this._DGVEquivalencias;
		location = new System.Drawing.Point(19, 57);
		dGVEquivalencias.Location = location;
		this._DGVEquivalencias.Name = "DGVEquivalencias";
		this._DGVEquivalencias.ReadOnly = true;
		this._DGVEquivalencias.RowHeadersWidth = 24;
		this._DGVEquivalencias.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEquivalencias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVEquivalencias2 = this._DGVEquivalencias;
		size = new System.Drawing.Size(419, 133);
		dGVEquivalencias2.Size = size;
		this._DGVEquivalencias.TabIndex = 0;
		System.Windows.Forms.Button bEnviarE = this._BEnviarE;
		location = new System.Drawing.Point(271, 194);
		bEnviarE.Location = location;
		this._BEnviarE.Name = "BEnviarE";
		System.Windows.Forms.Button bEnviarE2 = this._BEnviarE;
		size = new System.Drawing.Size(76, 24);
		bEnviarE2.Size = size;
		this._BEnviarE.TabIndex = 81;
		this._BEnviarE.Text = "Enviar";
		this._BEnviarE.UseVisualStyleBackColor = true;
		this._BEnviarE.Visible = false;
		System.Windows.Forms.Button bIncorporarE = this._BIncorporarE;
		location = new System.Drawing.Point(350, 194);
		bIncorporarE.Location = location;
		this._BIncorporarE.Name = "BIncorporarE";
		System.Windows.Forms.Button bIncorporarE2 = this._BIncorporarE;
		size = new System.Drawing.Size(76, 24);
		bIncorporarE2.Size = size;
		this._BIncorporarE.TabIndex = 82;
		this._BIncorporarE.Text = "Incorporar";
		this._BIncorporarE.UseVisualStyleBackColor = true;
		this._BIncorporarE.Visible = false;
		this.Label9.AutoSize = true;
		this.Label9.BackColor = System.Drawing.Color.Transparent;
		this.Label9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(24, 27);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(72, 13);
		label22.Size = size;
		this.Label9.TabIndex = 99;
		this.Label9.Text = "Definición";
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label10;
		location = new System.Drawing.Point(540, 437);
		label23.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label24 = this.Label10;
		size = new System.Drawing.Size(97, 13);
		label24.Size = size;
		this.Label10.TabIndex = 100;
		this.Label10.Text = "Equivalencias";
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.GBDef);
		this.Panel3.Controls.Add(this._BEnviar);
		this.Panel3.Controls.Add(this._BIncorporar);
		this.Panel3.Controls.Add(this._LBExamenes);
		this.Panel3.Controls.Add(this._BEquipar);
		this.Panel3.Controls.Add(this._BPegar);
		this.Panel3.Controls.Add(this._BCopiar);
		this.Panel3.Controls.Add(this._DGVParametros);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(12, 34);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(986, 398);
		panel4.Size = size;
		this.Panel3.TabIndex = 101;
		this.GBDef.Controls.Add(this.GroupBox1);
		this.GBDef.Controls.Add(this.TBDireccion);
		this.GBDef.Controls.Add(this.LDir);
		this.GBDef.Controls.Add(this.Label21);
		this.GBDef.Controls.Add(this.Label16);
		this.GBDef.Controls.Add(this.TBDigitos);
		this.GBDef.Controls.Add(this.TBInicio);
		this.GBDef.Controls.Add(this.CBCarga);
		this.GBDef.Controls.Add(this.Label11);
		this.GBDef.Controls.Add(this.CBParada);
		this.GBDef.Controls.Add(this.CBRegistro);
		this.GBDef.Controls.Add(this.CBNumero);
		this.GBDef.Controls.Add(this.Label2);
		this.GBDef.Controls.Add(this.LBitsP);
		this.GBDef.Controls.Add(this.CBTipo);
		this.GBDef.Controls.Add(this.CBBits);
		this.GBDef.Controls.Add(this.TBPuerto);
		this.GBDef.Controls.Add(this.LPuerto);
		this.GBDef.Controls.Add(this.CBParidad);
		this.GBDef.Controls.Add(this.Label7);
		this.GBDef.Controls.Add(this.LBitsD);
		this.GBDef.Controls.Add(this.CBInstancia);
		this.GBDef.Controls.Add(this.Label18);
		this.GBDef.Controls.Add(this.Label1);
		this.GBDef.Controls.Add(this.CBVelocidad);
		this.GBDef.Controls.Add(this.LVelocidad);
		this.GBDef.Controls.Add(this.CBEquipo);
		this.GBDef.Controls.Add(this.Label12);
		this.GBDef.Controls.Add(this.Label14);
		this.GBDef.Controls.Add(this.LPar);
		this.GBDef.Controls.Add(this.CBDigitos);
		System.Windows.Forms.GroupBox gBDef = this.GBDef;
		location = new System.Drawing.Point(7, 0);
		gBDef.Location = location;
		this.GBDef.Name = "GBDef";
		System.Windows.Forms.GroupBox gBDef2 = this.GBDef;
		size = new System.Drawing.Size(970, 89);
		gBDef2.Size = size;
		this.GBDef.TabIndex = 118;
		this.GBDef.TabStop = false;
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this._TBControl3);
		this.GroupBox1.Controls.Add(this._TBControl2);
		this.GroupBox1.Controls.Add(this._TBControl1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(801, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(169, 89);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 76;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Controles";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(11, 64);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(46, 13);
		label26.Size = size;
		this.Label5.TabIndex = 61;
		this.Label5.Text = "Nivel 3";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(11, 41);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(46, 13);
		label28.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Nivel 2";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label3;
		location = new System.Drawing.Point(11, 18);
		label29.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label30 = this.Label3;
		size = new System.Drawing.Size(46, 13);
		label30.Size = size;
		this.Label3.TabIndex = 59;
		this.Label3.Text = "Nivel 1";
		this._TBControl3.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl = this._TBControl3;
		location = new System.Drawing.Point(60, 61);
		tBControl.Location = location;
		this._TBControl3.MaxLength = 10;
		this._TBControl3.Name = "TBControl3";
		this._TBControl3.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl2 = this._TBControl3;
		size = new System.Drawing.Size(98, 22);
		tBControl2.Size = size;
		this._TBControl3.TabIndex = 58;
		this._TBControl3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBControl2.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl3 = this._TBControl2;
		location = new System.Drawing.Point(60, 38);
		tBControl3.Location = location;
		this._TBControl2.MaxLength = 10;
		this._TBControl2.Name = "TBControl2";
		this._TBControl2.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl4 = this._TBControl2;
		size = new System.Drawing.Size(98, 22);
		tBControl4.Size = size;
		this._TBControl2.TabIndex = 57;
		this._TBControl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBControl1.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl5 = this._TBControl1;
		location = new System.Drawing.Point(60, 15);
		tBControl5.Location = location;
		this._TBControl1.MaxLength = 10;
		this._TBControl1.Name = "TBControl1";
		this._TBControl1.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl6 = this._TBControl1;
		size = new System.Drawing.Size(98, 22);
		tBControl6.Size = size;
		this._TBControl1.TabIndex = 56;
		this._TBControl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBDireccion.BackColor = System.Drawing.SystemColors.Window;
		this.TBDireccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDireccion.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDireccion = this.TBDireccion;
		location = new System.Drawing.Point(594, 60);
		tBDireccion.Location = location;
		this.TBDireccion.MaxLength = 15;
		this.TBDireccion.Name = "TBDireccion";
		this.TBDireccion.ReadOnly = true;
		System.Windows.Forms.TextBox tBDireccion2 = this.TBDireccion;
		size = new System.Drawing.Size(128, 22);
		tBDireccion2.Size = size;
		this.TBDireccion.TabIndex = 75;
		this.TBDireccion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LDir.AutoSize = true;
		System.Windows.Forms.Label lDir = this.LDir;
		location = new System.Drawing.Point(590, 47);
		lDir.Location = location;
		this.LDir.Name = "LDir";
		System.Windows.Forms.Label lDir2 = this.LDir;
		size = new System.Drawing.Size(60, 13);
		lDir2.Size = size;
		this.LDir.TabIndex = 74;
		this.LDir.Text = "Dirección";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label21;
		location = new System.Drawing.Point(500, 9);
		label31.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label32 = this.Label21;
		size = new System.Drawing.Size(80, 13);
		label32.Size = size;
		this.Label21.TabIndex = 73;
		this.Label21.Text = "Dígitos de Id";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label16;
		location = new System.Drawing.Point(426, 9);
		label33.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label34 = this.Label16;
		size = new System.Drawing.Size(72, 13);
		label34.Size = size;
		this.Label16.TabIndex = 72;
		this.Label16.Text = "Inicio de Id";
		this.TBDigitos.BackColor = System.Drawing.SystemColors.Window;
		this.TBDigitos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDigitos.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDigitos = this.TBDigitos;
		location = new System.Drawing.Point(516, 24);
		tBDigitos.Location = location;
		this.TBDigitos.MaxLength = 5;
		this.TBDigitos.Name = "TBDigitos";
		this.TBDigitos.ReadOnly = true;
		System.Windows.Forms.TextBox tBDigitos2 = this.TBDigitos;
		size = new System.Drawing.Size(45, 22);
		tBDigitos2.Size = size;
		this.TBDigitos.TabIndex = 71;
		this.TBDigitos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBInicio.BackColor = System.Drawing.SystemColors.Window;
		this.TBInicio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBInicio.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInicio = this.TBInicio;
		location = new System.Drawing.Point(438, 24);
		tBInicio.Location = location;
		this.TBInicio.MaxLength = 5;
		this.TBInicio.Name = "TBInicio";
		this.TBInicio.ReadOnly = true;
		System.Windows.Forms.TextBox tBInicio2 = this.TBInicio;
		size = new System.Drawing.Size(45, 22);
		tBInicio2.Size = size;
		this.TBInicio.TabIndex = 70;
		this.TBInicio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBCarga.BackColor = System.Drawing.SystemColors.Window;
		this.CBCarga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCarga.FormattingEnabled = true;
		this.CBCarga.Items.AddRange(new object[3] { "", "automática", "manual" });
		System.Windows.Forms.ComboBox cBCarga = this.CBCarga;
		location = new System.Drawing.Point(595, 24);
		cBCarga.Location = location;
		this.CBCarga.Name = "CBCarga";
		System.Windows.Forms.ComboBox cBCarga2 = this.CBCarga;
		size = new System.Drawing.Size(93, 21);
		cBCarga2.Size = size;
		this.CBCarga.TabIndex = 69;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label11;
		location = new System.Drawing.Point(591, 9);
		label35.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label36 = this.Label11;
		size = new System.Drawing.Size(42, 13);
		label36.Size = size;
		this.Label11.TabIndex = 68;
		this.Label11.Text = "Carga";
		System.Windows.Forms.Button bEnviar = this._BEnviar;
		location = new System.Drawing.Point(199, 366);
		bEnviar.Location = location;
		this._BEnviar.Name = "BEnviar";
		System.Windows.Forms.Button bEnviar2 = this._BEnviar;
		size = new System.Drawing.Size(76, 24);
		bEnviar2.Size = size;
		this._BEnviar.TabIndex = 117;
		this._BEnviar.Text = "Enviar";
		this._BEnviar.UseVisualStyleBackColor = true;
		this._BEnviar.Visible = false;
		System.Windows.Forms.Button bIncorporar = this._BIncorporar;
		location = new System.Drawing.Point(115, 366);
		bIncorporar.Location = location;
		this._BIncorporar.Name = "BIncorporar";
		System.Windows.Forms.Button bIncorporar2 = this._BIncorporar;
		size = new System.Drawing.Size(76, 24);
		bIncorporar2.Size = size;
		this._BIncorporar.TabIndex = 116;
		this._BIncorporar.Text = "Incorporar";
		this._BIncorporar.UseVisualStyleBackColor = true;
		this._BIncorporar.Visible = false;
		this._LBExamenes.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._LBExamenes.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBExamenes.FormattingEnabled = true;
		this._LBExamenes.IntegralHeight = false;
		this._LBExamenes.ItemHeight = 16;
		System.Windows.Forms.ListBox lBExamenes = this._LBExamenes;
		location = new System.Drawing.Point(139, 116);
		lBExamenes.Location = location;
		this._LBExamenes.Name = "LBExamenes";
		System.Windows.Forms.ListBox lBExamenes2 = this._LBExamenes;
		size = new System.Drawing.Size(199, 243);
		lBExamenes2.Size = size;
		this._LBExamenes.Sorted = true;
		this._LBExamenes.TabIndex = 110;
		this._LBExamenes.Visible = false;
		System.Windows.Forms.Button bEquipar = this._BEquipar;
		location = new System.Drawing.Point(31, 366);
		bEquipar.Location = location;
		this._BEquipar.Name = "BEquipar";
		System.Windows.Forms.Button bEquipar2 = this._BEquipar;
		size = new System.Drawing.Size(76, 24);
		bEquipar2.Size = size;
		this._BEquipar.TabIndex = 115;
		this._BEquipar.Text = "Configurar";
		this._BEquipar.UseVisualStyleBackColor = true;
		this._BEquipar.Visible = false;
		System.Windows.Forms.Button bPegar = this._BPegar;
		location = new System.Drawing.Point(873, 366);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		size = new System.Drawing.Size(76, 24);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 113;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = true;
		this._BPegar.Visible = false;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(789, 366);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(76, 24);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 112;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = true;
		this._DGVParametros.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVParametros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVParametros = this._DGVParametros;
		location = new System.Drawing.Point(7, 95);
		dGVParametros.Location = location;
		this._DGVParametros.Name = "DGVParametros";
		this._DGVParametros.ReadOnly = true;
		this._DGVParametros.RowHeadersWidth = 24;
		this._DGVParametros.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVParametros2 = this._DGVParametros;
		size = new System.Drawing.Size(970, 265);
		dGVParametros2.Size = size;
		this._DGVParametros.TabIndex = 0;
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(326, 194);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(69, 24);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 56;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(251, 194);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(69, 24);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 55;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda,
			this._TSMIRefresco
		});
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 107;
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
		this._TSMIConfiguracion.Enabled = false;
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
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Interval = 60000;
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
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
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.Color.Transparent;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label13;
		location = new System.Drawing.Point(65, 438);
		label37.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label38 = this.Label13;
		size = new System.Drawing.Size(170, 13);
		label38.Size = size;
		this.Label13.TabIndex = 184;
		this.Label13.Text = "Analizadores conectados";
		this.Panel9.BackColor = System.Drawing.Color.Transparent;
		this.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel9.Controls.Add(this._BEliminarI);
		this.Panel9.Controls.Add(this._DGVEquipos);
		this.Panel9.Controls.Add(this._BModificarI);
		this.Panel9.Controls.Add(this._BAgregarI);
		this.Panel9.Controls.Add(this._BCancelarI);
		this.Panel9.Controls.Add(this._BAceptarI);
		System.Windows.Forms.Panel panel5 = this.Panel9;
		location = new System.Drawing.Point(50, 445);
		panel5.Location = location;
		this.Panel9.Name = "Panel9";
		System.Windows.Forms.Panel panel6 = this.Panel9;
		size = new System.Drawing.Size(420, 224);
		panel6.Size = size;
		this.Panel9.TabIndex = 185;
		System.Windows.Forms.Button bEliminarI = this._BEliminarI;
		location = new System.Drawing.Point(178, 194);
		bEliminarI.Location = location;
		this._BEliminarI.Name = "BEliminarI";
		System.Windows.Forms.Button bEliminarI2 = this._BEliminarI;
		size = new System.Drawing.Size(69, 24);
		bEliminarI2.Size = size;
		this._BEliminarI.TabIndex = 69;
		this._BEliminarI.Text = "Eliminar";
		this._BEliminarI.UseVisualStyleBackColor = true;
		this._DGVEquipos.AllowUserToAddRows = false;
		this._DGVEquipos.AllowUserToDeleteRows = false;
		this._DGVEquipos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEquipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEquipos = this._DGVEquipos;
		location = new System.Drawing.Point(42, 12);
		dGVEquipos.Location = location;
		this._DGVEquipos.Name = "DGVEquipos";
		this._DGVEquipos.ReadOnly = true;
		this._DGVEquipos.RowHeadersVisible = false;
		this._DGVEquipos.RowHeadersWidth = 24;
		this._DGVEquipos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEquipos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVEquipos2 = this._DGVEquipos;
		size = new System.Drawing.Size(334, 178);
		dGVEquipos2.Size = size;
		this._DGVEquipos.TabIndex = 57;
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
		this._BRefresco.BackColor = System.Drawing.Color.Honeydew;
		this._BRefresco.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRefresco = this._BRefresco;
		location = new System.Drawing.Point(942, 2);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 223;
		this._BRefresco.Tag = "";
		this._BRefresco.Text = "@";
		this._BRefresco.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BRefresco.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Panel9);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Panel2);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.Name = "Menu81_ConexionEquipos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Conexión de Equipos AutoAnalizadores]";
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEquivalencias).EndInit();
		this.Panel3.ResumeLayout(false);
		this.GBDef.ResumeLayout(false);
		this.GBDef.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVParametros).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.Panel9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Conexion_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de AutoAnalizdores]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de AutoAnalizadores]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		servidorweb0 = MyProject.Forms.Menu00_Base.LWeb0.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		InHabilitarTextosI();
		LeerParametrizacion();
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarEquipos();
		FijarColumnas();
		LeerExamenes();
		LeerEquivalencias();
		LeerEquipos();
		if (DGVEquipos.CurrentRow.Index >= 0)
		{
			LeerInstancia(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
			LeerParametros(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
		}
		if (soporte)
		{
			BEquipar.Visible = true;
			BIncorporar.Visible = true;
			BEnviar.Visible = true;
			BAgregarI.Enabled = true;
			BIncorporarE.Visible = true;
			BEnviarE.Visible = true;
		}
		else
		{
			BEquipar.Visible = false;
			BIncorporar.Visible = false;
			BEnviar.Visible = false;
			BAgregarI.Enabled = false;
			BIncorporarE.Visible = false;
			BEnviarE.Visible = false;
		}
		if (admin | soporte)
		{
			BModificarI.Enabled = true;
			BEliminarI.Enabled = true;
		}
		else
		{
			BModificarI.Enabled = false;
			BEliminarI.Enabled = false;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
	}

	private void Conexion_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape && LBExamenes.Visible)
		{
			LBExamenes.Visible = false;
		}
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
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
	}

	public void Refrescar()
	{
		LeerExamenes();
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
			TSMIConfiguracion.Enabled = false;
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

	private void BAgregarI_Click(object sender, EventArgs e)
	{
		CBEquipo.Text = "";
		CBNumero.Text = "";
		CBInstancia.Text = "";
		CBTipo.Text = "";
		TBPuerto.Text = "";
		CBTipo.Text = "";
		CBVelocidad.Text = "";
		CBBits.Text = "";
		CBParada.Text = "";
		CBDigitos.Text = "";
		CBRegistro.Text = "";
		CBCarga.Text = "";
		TBControl1.Text = "";
		TBControl2.Text = "";
		TBControl3.Text = "";
		DGVParametros.Rows.Clear();
		ninstancia = 0;
		nuevoI = true;
		DesHabilitarBotonesI();
		HabilitarTextosI();
		procesoI = true;
	}

	private void BAgregarE_Click(object sender, EventArgs e)
	{
		LimpiarTextosE();
		nuevoE = true;
		DesHabilitarBotonesE();
		HabilitarTextosE();
		procesoE = true;
		TBCodigoE.Focus();
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEquipo.Text, "", TextCompare: false) != 0)
		{
			ninstancia = NumeroDe(CBInstancia.Text);
			DesHabilitarBotonesI();
			HabilitarTextosI();
			procesoI = true;
			nuevoI = false;
		}
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCodigoE.Text, "", TextCompare: false) != 0)
		{
			nuevoE = false;
			DesHabilitarBotonesE();
			HabilitarTextosE();
			procesoE = true;
			TBRecepcionE.Focus();
		}
	}

	private void BEliminarI_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEquipo.Text, "", TextCompare: false) != 0 && MessageBox.Show("eliminar definición de " + CBEquipo.Text + " #" + CBNumero.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			procesoI = true;
			int num = NumeroDe(CBInstancia.Text);
			string cmdText = "DELETE FROM instanciasdefL WHERE instancia= " + Conversions.ToString(num);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			cmdText = "DELETE FROM instanciasdetL WHERE instancia= " + Conversions.ToString(num);
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerEquipos();
			if (DGVEquipos.CurrentRow.Index >= 0)
			{
				LeerInstancia(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
				LeerParametros(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
			}
			procesoI = false;
		}
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBNumero.Text, "", TextCompare: false) == 0)
		{
			CBNumero.Text = "1";
		}
		if (Operators.CompareString(CBDigitos.Text, "", TextCompare: false) == 0)
		{
			CBDigitos.Text = "6";
		}
		int num = NumeroDe(CBInstancia.Text);
		string cmdText = "SELECT * FROM instanciasdefL WHERE instancia= " + Conversions.ToString(num);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			bool flag = false;
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				if (nuevoI)
				{
					flag = true;
				}
				else if (num != ninstancia)
				{
					oleDbDataReader.Read();
					if ((Operators.CompareString(oleDbDataReader["analizador"].ToString(), CBEquipo.Text, TextCompare: false) != 0) | (Conversions.ToInteger(oleDbDataReader["numero"]) != Conversions.ToInteger(CBNumero.Text)))
					{
						flag = true;
					}
				}
				if (flag)
				{
					MessageBox.Show("Instancia " + CBInstancia.Text + " ya está asignada!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					CBInstancia.Focus();
					return;
				}
			}
		}
		if (!nuevoI)
		{
			cmdText = "DELETE FROM instanciasdetL WHERE instancia= " + Conversions.ToString(ninstancia);
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
		}
		if (Operators.CompareString(CBTipo.Text, "", TextCompare: false) == 0)
		{
			CBTipo.Text = "Puerto Serial";
		}
		if (Operators.CompareString(TBPuerto.Text, "", TextCompare: false) == 0)
		{
			TBPuerto.Text = "1";
		}
		if (Operators.CompareString(CBVelocidad.Text, "", TextCompare: false) == 0)
		{
			CBVelocidad.Text = "9600";
		}
		if (Operators.CompareString(CBParidad.Text, "", TextCompare: false) == 0)
		{
			CBParidad.Text = "sin (n)";
		}
		if (Operators.CompareString(CBBits.Text, "", TextCompare: false) == 0)
		{
			CBBits.Text = "8";
		}
		if (Operators.CompareString(CBParada.Text, "", TextCompare: false) == 0)
		{
			CBParada.Text = "1";
		}
		string text = TBInicio.Text + ";" + TBDigitos.Text;
		int num2 = 0;
		int num3 = 0;
		if (Versioned.IsNumeric(TBPuerto.Text))
		{
			num3 = Conversions.ToInteger(TBPuerto.Text);
		}
		string text2 = TBDireccion.Text;
		string text3 = "";
		string text4 = "";
		switch (CBTipo.Text)
		{
		case "Puerto Serial":
			num2 = 1;
			text4 = "1";
			text4 += Strings.Right(TBPuerto.Text, 1);
			text4 += Strings.Mid(Strings.Format(Conversions.ToInteger(CBVelocidad.Text), "00000"), 1, 5);
			text3 = CBVelocidad.Text + ",";
			switch (CBParidad.Text)
			{
			case "sin (n)":
				text4 += "s";
				text3 += "n,";
				break;
			case "par (e)":
				text4 += "e";
				text3 += "e,";
				break;
			case "impar (o)":
				text4 += "o";
				text3 += "o,";
				break;
			}
			text4 += CBBits.Text;
			text3 = text3 + CBBits.Text + ",";
			text4 += CBParada.Text;
			text3 += CBParada.Text;
			break;
		case "Archivo de Texto":
			num2 = 2;
			text4 = "2";
			break;
		case "Planilla Excel":
			num2 = 3;
			text4 = "3";
			break;
		case "Puerto TCP/IP":
			num2 = 4;
			text4 = "4";
			text4 += TBPuerto.Text;
			break;
		}
		int num4 = 0;
		int num5 = 0;
		if (Operators.CompareString(CBRegistro.Text, "desactivado", TextCompare: false) == 0)
		{
			num4 = 0;
		}
		if (Operators.CompareString(CBRegistro.Text, "local parcial", TextCompare: false) == 0)
		{
			num4 = 1;
		}
		if (Operators.CompareString(CBRegistro.Text, "local completo", TextCompare: false) == 0)
		{
			num4 = 2;
		}
		if (Operators.CompareString(CBRegistro.Text, "global parcial", TextCompare: false) == 0)
		{
			num4 = 3;
		}
		if (Operators.CompareString(CBRegistro.Text, "global completo", TextCompare: false) == 0)
		{
			num4 = 4;
		}
		if (Operators.CompareString(CBRegistro.Text, "local y global parcial", TextCompare: false) == 0)
		{
			num4 = 1;
		}
		if (Operators.CompareString(CBRegistro.Text, "local y global completo", TextCompare: false) == 0)
		{
			num4 = 2;
		}
		if (Operators.CompareString(CBCarga.Text, "", TextCompare: false) == 0)
		{
			num5 = 0;
		}
		if (Operators.CompareString(CBCarga.Text, "automática", TextCompare: false) == 0)
		{
			num5 = 1;
		}
		if (Operators.CompareString(CBCarga.Text, "manual", TextCompare: false) == 0)
		{
			num5 = 2;
		}
		if (nuevoI)
		{
			cmdText = "INSERT INTO instanciasdefL (instancia, estacion, analizador, numero, conexion, digitos, registro, carga, protocolo, puerto, parametros, ubicacion, posicion, control1, control2, control3, adicional) VALUES(";
			cmdText = cmdText + Conversions.ToString(num) + ", '00', '" + CBEquipo.Text + "', " + CBNumero.Text + ", '" + text4 + "', " + CBDigitos.Text + ", " + Conversions.ToString(num4) + ", " + Conversions.ToString(num5) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(num3) + ", '" + text3 + "', '" + text2 + "', '" + text + "', '" + TBControl1.Text + "', '" + TBControl2.Text + "', '" + TBControl3.Text + "', '')";
		}
		else
		{
			cmdText = "UPDATE instanciasdefL SET numero= " + CBNumero.Text + ", instancia= " + Conversions.ToString(num) + ", estacion= '00', conexion= '" + text4 + "', digitos= " + Conversions.ToString(Conversions.ToInteger(CBDigitos.Text)) + ", registro= " + Conversions.ToString(num4) + ", carga= " + Conversions.ToString(num5) + ", protocolo= " + Conversions.ToString(num2) + ", puerto= " + Conversions.ToString(num3) + ", parametros= '" + text3 + "', ubicacion= '" + text2 + "', posicion= '" + text + "', control1= '" + TBControl1.Text + "', control2= '" + TBControl2.Text + "', control3= '" + TBControl3.Text + "'";
			cmdText = cmdText + " WHERE instancia= " + Conversions.ToString(ninstancia);
		}
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection3);
		oleDbConnection3.Open();
		object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
		oleDbConnection3.Close();
		OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
		oleDbConnection4.Open();
		checked
		{
			int num6 = DGVParametros.Rows.Count - 2;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num9 = num6;
				if (num8 > num9)
				{
					break;
				}
				if (DGVParametros.Rows[num7].Visible)
				{
					string text5 = Conversions.ToString(DGVParametros.Rows[num7].Cells[4].Value);
					string right = CodigoEnteroDe(text5);
					int num10 = Conversions.ToInteger(DGVParametros.Rows[num7].Cells[5].Value);
					int num11 = Conversions.ToInteger(DGVParametros.Rows[num7].Cells[6].Value);
					string text6 = Conversions.ToString(DGVParametros.Rows[num7].Cells[7].Value);
					string text7 = Conversions.ToString(DGVParametros.Rows[num7].Cells[8].Value);
					string text8 = Conversions.ToString(DGVParametros.Rows[num7].Cells[9].Value);
					string text9 = Conversions.ToString(DGVParametros.Rows[num7].Cells[10].Value);
					string text10 = Conversions.ToString(DGVParametros.Rows[num7].Cells[11].Value);
					string text11 = Conversions.ToString(DGVParametros.Rows[num7].Cells[12].Value);
					int num12 = 1;
					int num13 = 1;
					if (Operators.ConditionalCompareObjectEqual(DGVParametros.Rows[num7].Cells[13].Value, false, TextCompare: false))
					{
						num13 = 0;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVParametros.Rows[num7].Cells[14].Value, false, TextCompare: false))
					{
						num12 = 0;
					}
					int num14 = 1;
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVParametros.Rows[num7].Cells[0].Value)))
					{
						num14 = Conversions.ToInteger(DGVParametros.Rows[num7].Cells[0].Value);
					}
					cmdText = "INSERT INTO instanciasdetL (instancia, estacion, linea, parametro, codigo, posicion, caracteres, idtec, carga, resultado, formato, tipo, categoria, habilitado, examen, validable) VALUES (";
					cmdText = Conversions.ToString(Operators.AddObject(cmdText, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(Conversions.ToString(num) + ", '00', ", Conversions.ToString(num14)), ", '"), DGVParametros.Rows[num7].Cells[1].Value), "', '"), right), "', ")));
					cmdText = cmdText + Conversions.ToString(num10) + ", " + Conversions.ToString(num11) + ", '" + text6 + "', '" + text7 + "', '" + text8 + "', '" + text9 + "', '" + text10 + "', '" + text11 + "', " + Conversions.ToString(num12) + ", '" + text5 + "', " + Conversions.ToString(num13) + ")";
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection4);
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				}
				num7++;
			}
			oleDbConnection4.Close();
			HabilitarBotonesI();
			InHabilitarTextosI();
			if (nuevoI)
			{
				LeerEquipos();
				if (DGVEquipos.CurrentRow.Index >= 0)
				{
					LeerInstancia(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
					LeerParametros(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
				}
			}
			else
			{
				DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[1].Value = CBNumero.Text;
				DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value = CBInstancia.Text;
			}
			procesoI = false;
		}
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		string text;
		if (nuevoE)
		{
			if (Operators.CompareString(TBCodigoE.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE.Focus();
				return;
			}
			TBNumeroE.Text = Conversions.ToString(SgteNumero(TBCodigoE.Text));
			text = "INSERT INTO equivalenciasL (codigo, linea, recepcion, interpretacion) VALUES ('";
			text = text + TBCodigoE.Text + "', " + Conversions.ToString(Conversions.ToInteger(TBNumeroE.Text)) + ", '" + TBRecepcionE.Text + "', '" + TBInterpretacionE.Text + "')";
		}
		else
		{
			text = "UPDATE equivalenciasL SET recepcion= '" + TBRecepcionE.Text + "', interpretacion= '" + TBInterpretacionE.Text + "' ";
			text = text + "WHERE codigo= '" + TBCodigoE.Text + "' AND linea= " + Conversions.ToString(Conversions.ToInteger(TBNumeroE.Text));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		HabilitarBotonesE();
		InHabilitarTextosE();
		LeerEquivalencias();
		LimpiarTextosE();
		procesoE = false;
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		LeerInstancia(ninstancia);
		LeerParametros(ninstancia);
		HabilitarBotonesI();
		InHabilitarTextosI();
		procesoI = false;
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		LimpiarTextosE();
		HabilitarBotonesE();
		InHabilitarTextosE();
		procesoE = false;
	}

	private void BEliminarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCodigoE.Text, "", TextCompare: false) != 0 && MessageBox.Show("eliminar línea " + TBNumeroE.Text + " del código " + TBCodigoE.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			procesoE = true;
			string cmdText = "DELETE FROM equivalenciasL WHERE codigo= '" + TBCodigoE.Text + "' AND linea= " + Conversions.ToString(Conversions.ToInteger(TBNumeroE.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerEquivalencias();
			TBCodigoE.Text = "";
			TBNumeroE.Text = "";
			TBRecepcionE.Text = "";
			TBInterpretacionE.Text = "";
			procesoE = false;
		}
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		if (DGVParametros.Rows.Count == 0)
		{
			return;
		}
		BCopiar.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM instanciastmpL", oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		int num = NumeroDe(CBInstancia.Text);
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(num) + " AND habilitado= 1 ORDER BY linea", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				oleDbConnection3.Open();
				while (oleDbDataReader.Read())
				{
					string text = "INSERT INTO instanciastmpL (linea, parametro, codigo, examen, posicion, caracteres, idtec, carga, resultado, formato, categoria, tipo, habilitado, validable) VALUES (";
					text = text + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"])) + ", '" + oleDbDataReader["parametro"].ToString() + "', '" + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["examen"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["posicion"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["caracteres"])) + ", '" + oleDbDataReader["idtec"].ToString() + "', '" + oleDbDataReader["carga"].ToString() + "', '" + oleDbDataReader["resultado"].ToString() + "', '" + oleDbDataReader["formato"].ToString() + "', '" + oleDbDataReader["categoria"].ToString() + "', '" + oleDbDataReader["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["habilitado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["validable"])) + ")";
					OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				}
				oleDbConnection3.Close();
			}
		}
		BCopiar.Enabled = true;
		MessageBox.Show("Parámetros memorizados!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		BPegar.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciastmpL ORDER BY linea", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				while (oleDbDataReader.Read())
				{
					string text = oleDbDataReader["examen"].ToString();
					string text2 = NombreDe(text);
					bool flag = true;
					bool flag2 = true;
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 0)
					{
						flag = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["validable"]) == 0)
					{
						flag2 = false;
					}
					DGVParametros.Rows.Add(oleDbDataReader["linea"].ToString(), oleDbDataReader["parametro"].ToString(), text2, "+", text, oleDbDataReader["posicion"].ToString(), oleDbDataReader["caracteres"].ToString(), oleDbDataReader["idtec"].ToString(), oleDbDataReader["carga"].ToString(), oleDbDataReader["resultado"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["tipo"].ToString(), CategoriaDe(text), flag2, flag);
				}
				oleDbConnection2.Close();
			}
		}
		BPegar.Enabled = true;
	}

	private void BEquipar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Equipos.ShowDialog();
		string text = CBEquipo.Text;
		FijarEquipos();
		CBEquipo.Text = text;
		LeerEquipos();
	}

	private void BEnviar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEquipo.Text, "", TextCompare: false) == 0 || Operators.CompareString(servidorweb0, "", TextCompare: false) == 0)
		{
			return;
		}
		checked
		{
			try
			{
				if (MessageBox.Show("enviar a web definición de " + CBEquipo.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					return;
				}
				BEnviar.Enabled = false;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM analizadoresL WHERE nombre= '" + CBEquipo.Text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb0);
						OleDbCommand oleDbCommand2 = new OleDbCommand("INSERT INTO analizadoresL (nombre) VALUES ('" + CBEquipo.Text + "')", oleDbConnection2);
						oleDbConnection2.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
					}
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb0);
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand("DELETE FROM instanciasdefL WHERE analizador= '" + CBEquipo.Text + "'", oleDbConnection3);
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbCommand3 = new OleDbCommand("DELETE FROM instanciasdetL WHERE analizador= '" + CBEquipo.Text + "'", oleDbConnection3);
				objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
				string text = "";
				switch (CBTipo.Text)
				{
				case "Puerto Serial":
					text = "1";
					text += Strings.Right(TBPuerto.Text, 1);
					text += Strings.Mid(Strings.Format(Conversions.ToInteger(CBVelocidad.Text), "00000"), 1, 5);
					switch (CBParidad.Text)
					{
					case "sin (n)":
						text += "s";
						break;
					case "par (e)":
						text += "e";
						break;
					case "impar (o)":
						text += "o";
						break;
					}
					text += CBBits.Text;
					text += CBParada.Text;
					break;
				case "Archivo de Texto":
					text = "2";
					break;
				case "Planilla Excel":
					text = "3";
					break;
				case "Puerto TCP/IP":
					text = "4";
					text += TBPuerto.Text;
					break;
				}
				int num = 0;
				if (Operators.CompareString(CBRegistro.Text, "desactivado", TextCompare: false) == 0)
				{
					num = 0;
				}
				if (Operators.CompareString(CBRegistro.Text, "local parcial", TextCompare: false) == 0)
				{
					num = 1;
				}
				if (Operators.CompareString(CBRegistro.Text, "local completo", TextCompare: false) == 0)
				{
					num = 2;
				}
				if (Operators.CompareString(CBRegistro.Text, "global parcial", TextCompare: false) == 0)
				{
					num = 3;
				}
				if (Operators.CompareString(CBRegistro.Text, "global completo", TextCompare: false) == 0)
				{
					num = 4;
				}
				if (Operators.CompareString(CBRegistro.Text, "local y global parcial", TextCompare: false) == 0)
				{
					num = 1;
				}
				if (Operators.CompareString(CBRegistro.Text, "local y global completo", TextCompare: false) == 0)
				{
					num = 2;
				}
				string text2 = "INSERT INTO instanciasdefL (analizador, numero, conexion, digitos, registro) VALUES ('";
				text2 = text2 + CBEquipo.Text + "', " + CBNumero.Text + ", '" + text + "', " + CBDigitos.Text + ", " + Conversions.ToString(num) + ")";
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand4 = new OleDbCommand(text2, oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorweb0);
				oleDbConnection5.Open();
				int num2 = DGVParametros.Rows.Count - 2;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (DGVParametros.Rows[num3].Visible)
					{
						int num6 = Conversions.ToInteger(DGVParametros.Rows[num3].Cells[5].Value);
						int num7 = Conversions.ToInteger(DGVParametros.Rows[num3].Cells[6].Value);
						string text3 = Conversions.ToString(DGVParametros.Rows[num3].Cells[7].Value);
						string text4 = Conversions.ToString(DGVParametros.Rows[num3].Cells[8].Value);
						string text5 = Conversions.ToString(DGVParametros.Rows[num3].Cells[9].Value);
						string text6 = Conversions.ToString(DGVParametros.Rows[num3].Cells[10].Value);
						string text7 = Conversions.ToString(DGVParametros.Rows[num3].Cells[11].Value);
						int num8 = 1;
						if (Operators.ConditionalCompareObjectEqual(DGVParametros.Rows[num3].Cells[12].Value, false, TextCompare: false))
						{
							num8 = 0;
						}
						int num9 = 1;
						if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVParametros.Rows[num3].Cells[0].Value)))
						{
							num9 = Conversions.ToInteger(DGVParametros.Rows[num3].Cells[0].Value);
						}
						text2 = "INSERT INTO instanciasdetL (analizador, linea, parametro, codigo, posicion, caracteres, idtec, carga, resultado, formato, categoria, habilitado) VALUES ('";
						text2 = Conversions.ToString(Operators.AddObject(text2, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(CBEquipo.Text + "', ", Conversions.ToString(num9)), ", '"), DGVParametros.Rows[num3].Cells[1].Value), "', '"), DGVParametros.Rows[num3].Cells[4].Value), "', ")));
						text2 = text2 + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + text3 + "', '" + text4 + "', '" + text5 + "', '" + text6 + "', '" + text7 + "', " + Conversions.ToString(num8) + ")";
						OleDbCommand oleDbCommand5 = new OleDbCommand(text2, oleDbConnection5);
						object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
					}
					num3++;
				}
				oleDbConnection5.Close();
				BEnviar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al enviar definiciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				BEnviar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BIncorporar_Click(object sender, EventArgs e)
	{
		BIncorporar.Enabled = false;
		MyProject.Forms.Ventana_EquiposWeb.TBOk.Text = "";
		MyProject.Forms.Ventana_EquiposWeb.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_EquiposWeb.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			string text = MyProject.Forms.Ventana_EquiposWeb.TBId.Text;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT instancia FROM instanciasdefL ORDER BY instancia DESC", oleDbConnection);
			int num;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = checked(Conversions.ToInteger(oleDbDataReader["instancia"]) + 1);
				}
				else
				{
					num = 2;
				}
			}
			if (MessageBox.Show("el equipo será incorporado como instancia " + InstanciaDe(num), "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM analizadoresL WHERE nombre= '" + text + "'", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("INSERT INTO analizadoresL (nombre) VALUES ('" + text + "')", oleDbConnection3);
						oleDbConnection3.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						oleDbConnection3.Close();
					}
				}
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM instanciasdefL WHERE analizador= '" + text + "'", oleDbConnection4);
				using (oleDbConnection4)
				{
					oleDbConnection4.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand4.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						oleDbDataReader3.Read();
						string text2 = "INSERT INTO instanciasdefL (instancia, estacion, analizador, numero, conexion, digitos, registro) VALUES (";
						text2 = text2 + Conversions.ToString(num) + ", '00', '" + oleDbDataReader3["analizador"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero"])) + ", '" + oleDbDataReader3["conexion"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["digitos"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["registro"])) + ")";
						OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand5 = new OleDbCommand(text2, oleDbConnection5);
						oleDbConnection5.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
						oleDbConnection5.Close();
					}
				}
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE analizador= '" + text + "'", oleDbConnection6);
				using (oleDbConnection6)
				{
					oleDbConnection6.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand6.ExecuteReader();
					if (oleDbDataReader4.HasRows)
					{
						OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
						oleDbConnection7.Open();
						while (oleDbDataReader4.Read())
						{
							string text2 = "INSERT INTO instanciasdetL (instancia, estacion, linea, parametro, codigo, posicion, caracteres, idtec, carga, resultado, formato, categoria, habilitado) VALUES (";
							text2 = text2 + Conversions.ToString(num) + ", '00', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["linea"])) + ", '" + oleDbDataReader4["parametro"].ToString() + "', '" + oleDbDataReader4["codigo"].ToString() + "', ";
							text2 = text2 + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["posicion"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["caracteres"])) + ", '" + oleDbDataReader4["idtec"].ToString() + "', '" + oleDbDataReader4["carga"].ToString() + "', '" + oleDbDataReader4["resultado"].ToString() + "', '" + oleDbDataReader4["formato"].ToString() + "', '" + oleDbDataReader4["categoria"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["habilitado"])) + ")";
							OleDbCommand oleDbCommand7 = new OleDbCommand(text2, oleDbConnection7);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
						}
						oleDbConnection7.Close();
					}
				}
				LeerEquipos();
				if (DGVEquipos.CurrentRow.Index >= 0)
				{
					LeerInstancia(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
					LeerParametros(NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value)));
				}
			}
		}
		BIncorporar.Enabled = true;
	}

	private void BEnviarE_Click(object sender, EventArgs e)
	{
		if (DGVEquivalencias.Rows.Count == 0 || Operators.CompareString(servidorweb0, "", TextCompare: false) == 0)
		{
			return;
		}
		checked
		{
			try
			{
				if (MessageBox.Show("enviar a web definición de Equivalencias?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					return;
				}
				BEnviarE.Enabled = false;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM equivalenciasL", oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb0);
				oleDbConnection2.Open();
				int num = DGVEquivalencias.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string left = "INSERT INTO equivalenciasL (codigo, linea, recepcion, interpretacion) VALUES ('";
					left = Conversions.ToString(Operators.AddObject(left, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVEquivalencias.Rows[num2].Cells[0].Value, "', "), DGVEquivalencias.Rows[num2].Cells[1].Value), ", '"), DGVEquivalencias.Rows[num2].Cells[2].Value), "', '"), DGVEquivalencias.Rows[num2].Cells[3].Value), "')")));
					OleDbCommand oleDbCommand2 = new OleDbCommand(left, oleDbConnection2);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					num2++;
				}
				oleDbConnection2.Close();
				BEnviarE.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al enviar definiciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				BEnviarE.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BIncorporarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(servidorweb0, "", TextCompare: false) == 0)
		{
			return;
		}
		try
		{
			if (MessageBox.Show("traer desde web definición de Equivalencias?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
			{
				return;
			}
			BIncorporarE.Enabled = false;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM equivalenciasL", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM equivalenciasL ORDER BY codigo, linea", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					oleDbConnection3.Open();
					while (oleDbDataReader.Read())
					{
						string text = "INSERT INTO equivalenciasL (codigo, linea, recepcion, interpretacion) VALUES ('";
						text = text + oleDbDataReader["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["linea"])) + ", '" + oleDbDataReader["recepcion"].ToString() + "', '" + oleDbDataReader["interpretacion"].ToString() + "')";
						OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					}
					oleDbConnection3.Close();
				}
			}
			procesoE = true;
			LeerEquivalencias();
			procesoE = false;
			BIncorporarE.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Interrupción al traer definiciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			BIncorporarE.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void FijarEquipos()
	{
		CBEquipo.Items.Clear();
		CBEquipo.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM analizadoresL ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBEquipo.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVEquipos = DGVEquipos;
		dGVEquipos.Columns.Clear();
		dGVEquipos.Columns.Add("Equipo", "Equipo");
		dGVEquipos.Columns[0].Width = 150;
		dGVEquipos.Columns.Add("#", "#");
		dGVEquipos.Columns[1].Width = 30;
		dGVEquipos.Columns.Add("Instancia", "Instancia");
		dGVEquipos.Columns[2].Width = 130;
		dGVEquipos.Columns.Add("", "");
		dGVEquipos.Columns[3].Width = 20;
		dGVEquipos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVEquipos.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVEquipos = null;
		DataGridView dGVEquivalencias = DGVEquivalencias;
		dGVEquivalencias.Columns.Clear();
		dGVEquivalencias.Columns.Add("Codigo", "Codigo");
		dGVEquivalencias.Columns.Add("#", "#");
		dGVEquivalencias.Columns.Add("Recepcion", "Recepcion");
		dGVEquivalencias.Columns.Add("Interpretacion", "Interpretacion");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Quitar";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVEquivalencias.Columns.Add(dataGridViewButtonColumn);
		dGVEquivalencias.Columns[4].Width = 20;
		dGVEquivalencias.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVEquivalencias.Columns.Add("", "");
		dGVEquivalencias.Columns[0].Width = 50;
		dGVEquivalencias.Columns[1].Width = 25;
		dGVEquivalencias.Columns[2].Width = 141;
		dGVEquivalencias.Columns[3].Width = 141;
		dGVEquivalencias.Columns[5].Width = 18;
		dGVEquivalencias.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVEquivalencias.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVEquivalencias = null;
		DataGridView dGVParametros = DGVParametros;
		dGVParametros.Columns.Clear();
		dGVParametros.Columns.Add("#", "#");
		dGVParametros.Columns[0].Width = 32;
		dGVParametros.Columns.Add("Item", "Item");
		dGVParametros.Columns[1].Width = 65;
		dGVParametros.Columns.Add("Parametro", "Parametro");
		dGVParametros.Columns[2].Width = 160;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "Agregar";
		dataGridViewButtonColumn2.HeaderText = " ";
		dGVParametros.Columns.Add(dataGridViewButtonColumn2);
		dGVParametros.Columns[3].Width = 20;
		dGVParametros.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVParametros.Columns.Add("Codigo", "Codigo");
		dGVParametros.Columns[4].Width = 80;
		dGVParametros.Columns.Add("Pos.", "Pos.");
		dGVParametros.Columns[5].Width = 50;
		dGVParametros.Columns.Add("Dig.", "Dig.");
		dGVParametros.Columns[6].Width = 50;
		dGVParametros.Columns.Add("Tecnica", "Tecnica");
		dGVParametros.Columns[7].Width = 70;
		dGVParametros.Columns.Add("Salida", "Salida");
		dGVParametros.Columns[8].Width = 70;
		dGVParametros.Columns.Add("Llegada", "Llegada");
		dGVParametros.Columns[9].Width = 70;
		dGVParametros.Columns.Add("Formato", "Formato");
		dGVParametros.Columns[10].Width = 70;
		dGVParametros.Columns.Add("Muestra", "Muestra");
		dGVParametros.Columns[11].Width = 60;
		dGVParametros.Columns.Add("IdTubo", "IdTubo");
		dGVParametros.Columns[12].Width = 50;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "V-N";
		dataGridViewCheckBoxColumn.HeaderText = "V-N";
		dGVParametros.Columns.Add(dataGridViewCheckBoxColumn);
		dGVParametros.Columns[13].Width = 30;
		dGVParametros.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "S/N";
		dataGridViewCheckBoxColumn2.HeaderText = "S/N";
		dGVParametros.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVParametros.Columns[14].Width = 30;
		dGVParametros.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "-";
		dataGridViewButtonColumn3.HeaderText = "-";
		dGVParametros.Columns.Add(dataGridViewButtonColumn3);
		dGVParametros.Columns[15].Width = 20;
		dGVParametros.Columns.Add("", "");
		dGVParametros.Columns[16].Width = 18;
		dGVParametros.RowsDefaultCellStyle.BackColor = Color.White;
		dGVParametros.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVParametros = null;
	}

	public void FijarColumnas(string formato)
	{
		DataGridView dGVParametros = DGVParametros;
		dGVParametros.Columns.Clear();
		dGVParametros.Columns.Add("#", "#");
		dGVParametros.Columns[0].Width = 30;
		dGVParametros.Columns.Add("Item", "Item");
		dGVParametros.Columns[1].Width = 60;
		dGVParametros.Columns.Add("Parametro", "Parametro");
		dGVParametros.Columns[2].Width = 145;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Agregar";
		dataGridViewButtonColumn.HeaderText = " ";
		dGVParametros.Columns.Add(dataGridViewButtonColumn);
		dGVParametros.Columns[3].Width = 20;
		dGVParametros.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVParametros.Columns.Add("codigo", "codigo");
		dGVParametros.Columns[4].Visible = false;
		dGVParametros.Columns.Add("Posicion", "Posicion");
		dGVParametros.Columns[5].Width = 60;
		dGVParametros.Columns.Add("Digitos", "Digitos");
		dGVParametros.Columns[6].Width = 60;
		dGVParametros.Columns.Add("Tecnica", "Tecnica");
		dGVParametros.Columns[7].Width = 60;
		dGVParametros.Columns.Add("Salida", "Salida");
		dGVParametros.Columns[8].Width = 60;
		dGVParametros.Columns.Add("Llegada", "Llegada");
		dGVParametros.Columns[9].Width = 60;
		dGVParametros.Columns.Add("Formato", "Formato");
		dGVParametros.Columns[10].Width = 60;
		dGVParametros.Columns.Add("IdTubo", "IdTubo");
		dGVParametros.Columns[11].Width = 60;
		if (Operators.CompareString(Strings.Mid(formato, 1, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[5].Visible = true;
		}
		else
		{
			dGVParametros.Columns[5].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 2, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[6].Visible = true;
		}
		else
		{
			dGVParametros.Columns[6].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 3, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[7].Visible = true;
		}
		else
		{
			dGVParametros.Columns[7].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 4, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[8].Visible = true;
		}
		else
		{
			dGVParametros.Columns[8].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 5, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[9].Visible = true;
		}
		else
		{
			dGVParametros.Columns[9].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 6, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[10].Visible = true;
		}
		else
		{
			dGVParametros.Columns[10].Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(formato, 7, 1), "1", TextCompare: false) == 0)
		{
			dGVParametros.Columns[11].Visible = true;
		}
		else
		{
			dGVParametros.Columns[11].Visible = false;
		}
		switch (formato)
		{
		case "0010011":
			dGVParametros.Columns[7].Width = 120;
			break;
		case "1001100":
			dGVParametros.Columns[8].Width = 70;
			dGVParametros.Columns[9].Width = 110;
			break;
		case "0011111":
			dGVParametros.Columns[7].Width = 40;
			dGVParametros.Columns[8].Width = 40;
			dGVParametros.Columns[9].Width = 40;
			break;
		}
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "S/N";
		dataGridViewCheckBoxColumn.HeaderText = "S/N";
		dGVParametros.Columns.Add(dataGridViewCheckBoxColumn);
		dGVParametros.Columns[12].Width = 30;
		dGVParametros.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "-";
		dataGridViewButtonColumn2.HeaderText = "-";
		dGVParametros.Columns.Add(dataGridViewButtonColumn2);
		dGVParametros.Columns[13].Width = 20;
		dGVParametros.Columns.Add("", "");
		dGVParametros.Columns[14].Width = 20;
		dGVParametros.RowsDefaultCellStyle.BackColor = Color.White;
		dGVParametros.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVParametros = null;
	}

	public void LeerExamenes()
	{
		LBExamenes.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE comunicable> 0", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					LBExamenes.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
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
			}
		}
	}

	public void LeerEquivalencias()
	{
		DGVEquivalencias.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM equivalenciasL ORDER BY codigo, linea", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEquivalencias.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["linea"].ToString(), oleDbDataReader["recepcion"].ToString(), oleDbDataReader["interpretacion"].ToString());
				}
			}
		}
	}

	public void LeerEquipos()
	{
		procesoI = true;
		DGVEquipos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdefL ORDER BY instancia", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEquipos.Rows.Add(oleDbDataReader["analizador"].ToString(), oleDbDataReader["numero"].ToString(), InstanciaDe(Conversions.ToInteger(oleDbDataReader["instancia"].ToString())));
				}
			}
		}
		procesoI = false;
	}

	public void LeerInstancia(int instancia)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdefL WHERE instancia= " + Conversions.ToString(instancia), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				CBEquipo.Text = oleDbDataReader["analizador"].ToString();
				CBNumero.Text = oleDbDataReader["numero"].ToString();
				switch (Conversions.ToInteger(oleDbDataReader["instancia"]))
				{
				case 2:
					CBInstancia.Text = "Segunda";
					break;
				case 3:
					CBInstancia.Text = "Tercera";
					break;
				case 4:
					CBInstancia.Text = "Cuarta";
					break;
				case 5:
					CBInstancia.Text = "Quinta";
					break;
				case 6:
					CBInstancia.Text = "Sexta";
					break;
				case 7:
					CBInstancia.Text = "Séptima";
					break;
				case 8:
					CBInstancia.Text = "Octava";
					break;
				case 9:
					CBInstancia.Text = "Novena";
					break;
				case 10:
					CBInstancia.Text = "Décima";
					break;
				case 11:
					CBInstancia.Text = "Décimo Primera";
					break;
				case 12:
					CBInstancia.Text = "Décimo Segunda";
					break;
				case 13:
					CBInstancia.Text = "Décimo Tercera";
					break;
				case 14:
					CBInstancia.Text = "Décimo Cuarta";
					break;
				case 15:
					CBInstancia.Text = "Décimo Quinta";
					break;
				case 16:
					CBInstancia.Text = "Décimo Sexta";
					break;
				}
				int num = Conversions.ToInteger(oleDbDataReader["protocolo"]);
				TBPuerto.Text = oleDbDataReader["puerto"].ToString();
				string[] array = oleDbDataReader["parametros"].ToString().Split(',');
				string text = oleDbDataReader["ubicacion"].ToString();
				switch (num)
				{
				case 0:
					LPuerto.Visible = true;
					TBPuerto.Visible = true;
					LVelocidad.Visible = true;
					CBVelocidad.Visible = true;
					LPar.Visible = true;
					CBParidad.Visible = true;
					LBitsD.Visible = true;
					CBBits.Visible = true;
					LBitsP.Visible = true;
					CBParada.Visible = true;
					LDir.Visible = true;
					TBDireccion.Visible = true;
					break;
				case 1:
					CBTipo.Text = "Puerto Serial";
					CBVelocidad.Text = array[0];
					if ((Information.UBound(array) >= 1 && Operators.CompareString(array[1], "n", TextCompare: false) == 0) ? true : false)
					{
						CBParidad.Text = "sin (n)";
					}
					if ((Information.UBound(array) >= 1 && Operators.CompareString(array[1], "e", TextCompare: false) == 0) ? true : false)
					{
						CBParidad.Text = "par (e)";
					}
					if ((Information.UBound(array) >= 1 && Operators.CompareString(array[1], "o", TextCompare: false) == 0) ? true : false)
					{
						CBParidad.Text = "impar (o)";
					}
					if (Information.UBound(array) >= 2)
					{
						CBBits.Text = array[2];
					}
					if (Information.UBound(array) >= 3)
					{
						CBParada.Text = array[3];
					}
					LPuerto.Visible = true;
					TBPuerto.Visible = true;
					LVelocidad.Visible = true;
					CBVelocidad.Visible = true;
					LPar.Visible = true;
					CBParidad.Visible = true;
					LBitsD.Visible = true;
					CBBits.Visible = true;
					LBitsP.Visible = true;
					CBParada.Visible = true;
					LDir.Visible = false;
					TBDireccion.Visible = false;
					break;
				case 2:
					CBTipo.Text = "Archivo de Texto";
					TBDireccion.Text = text;
					LPuerto.Visible = false;
					TBPuerto.Visible = false;
					LVelocidad.Visible = false;
					CBVelocidad.Visible = false;
					LPar.Visible = false;
					CBParidad.Visible = false;
					LBitsD.Visible = false;
					CBBits.Visible = false;
					LBitsP.Visible = false;
					CBParada.Visible = false;
					LDir.Visible = true;
					TBDireccion.Visible = true;
					break;
				case 3:
					CBTipo.Text = "Planilla Excel";
					TBDireccion.Text = text;
					LPuerto.Visible = false;
					TBPuerto.Visible = false;
					LVelocidad.Visible = false;
					CBVelocidad.Visible = false;
					LPar.Visible = false;
					CBParidad.Visible = false;
					LBitsD.Visible = false;
					CBBits.Visible = false;
					LBitsP.Visible = false;
					CBParada.Visible = false;
					LDir.Visible = true;
					TBDireccion.Visible = true;
					break;
				case 4:
					CBTipo.Text = "Puerto TCP/IP";
					TBDireccion.Text = text;
					LPuerto.Visible = true;
					TBPuerto.Visible = true;
					LVelocidad.Visible = false;
					CBVelocidad.Visible = false;
					LPar.Visible = false;
					CBParidad.Visible = false;
					LBitsD.Visible = false;
					CBBits.Visible = false;
					LBitsP.Visible = false;
					CBParada.Visible = false;
					LDir.Visible = true;
					TBDireccion.Visible = true;
					break;
				}
				CBDigitos.Text = oleDbDataReader["digitos"].ToString();
				string[] array2 = oleDbDataReader["posicion"].ToString().Split(';');
				TBInicio.Text = array2[0];
				TBDigitos.Text = array2[1];
				switch (Conversions.ToInteger(oleDbDataReader["registro"]))
				{
				case 0:
					CBRegistro.Text = "desactivado";
					break;
				case 1:
					CBRegistro.Text = "local parcial";
					break;
				case 2:
					CBRegistro.Text = "local completo";
					break;
				case 3:
					CBRegistro.Text = "global parcial";
					break;
				case 4:
					CBRegistro.Text = "global completo";
					break;
				case 5:
					CBRegistro.Text = "local y global parcial";
					break;
				case 6:
					CBRegistro.Text = "local y global completo";
					break;
				}
				switch (Conversions.ToInteger(oleDbDataReader["carga"]))
				{
				case 0:
					CBCarga.Text = "automática";
					break;
				case 1:
					CBCarga.Text = "manual";
					break;
				}
				TBControl1.Text = oleDbDataReader["control1"].ToString();
				TBControl2.Text = oleDbDataReader["control2"].ToString();
				TBControl3.Text = oleDbDataReader["control3"].ToString();
			}
			else
			{
				LimpiarInstancia();
			}
		}
	}

	public void LeerParametros(int instancia)
	{
		DGVParametros.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(instancia) + " ORDER BY linea", oleDbConnection);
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
				string text = oleDbDataReader["examen"].ToString();
				string text2 = NombreDe(text);
				bool flag = true;
				bool flag2 = true;
				if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 0)
				{
					flag = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["validable"]) == 0)
				{
					flag2 = false;
				}
				DGVParametros.Rows.Add(oleDbDataReader["linea"].ToString(), oleDbDataReader["parametro"].ToString(), text2, "+", text, oleDbDataReader["posicion"].ToString(), oleDbDataReader["caracteres"].ToString(), oleDbDataReader["idtec"].ToString(), oleDbDataReader["carga"].ToString(), oleDbDataReader["resultado"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["tipo"].ToString(), oleDbDataReader["categoria"].ToString(), flag2, flag, "-");
			}
		}
	}

	public void HabilitarBotonesI()
	{
		if (soporte)
		{
			BEquipar.Visible = true;
			BIncorporar.Visible = true;
			BEnviar.Visible = true;
		}
		BAgregarI.Visible = true;
		BModificarI.Visible = true;
		BEliminarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		BCopiar.Visible = true;
		BPegar.Visible = false;
		DGVParametros.ReadOnly = true;
		DGVEquipos.Enabled = true;
	}

	public void DesHabilitarBotonesI()
	{
		BEquipar.Visible = false;
		BIncorporar.Visible = false;
		BEnviar.Visible = false;
		BAgregarI.Visible = false;
		BModificarI.Visible = false;
		BEliminarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
		BCopiar.Visible = false;
		BPegar.Visible = true;
		DGVParametros.ReadOnly = false;
		DGVEquipos.Enabled = false;
	}

	public void HabilitarBotonesE()
	{
		if (soporte)
		{
			BIncorporarE.Visible = true;
			BEnviarE.Visible = true;
		}
		BAgregarE.Visible = true;
		BModificarE.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
	}

	public void DesHabilitarBotonesE()
	{
		BIncorporarE.Visible = false;
		BEnviarE.Visible = false;
		BAgregarE.Visible = false;
		BModificarE.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
	}

	public void InHabilitarTextosI()
	{
		CBEquipo.Enabled = false;
		CBNumero.Enabled = false;
		CBInstancia.Enabled = false;
		TBInicio.ReadOnly = true;
		TBDigitos.ReadOnly = true;
		CBTipo.Enabled = false;
		TBPuerto.ReadOnly = true;
		CBVelocidad.Enabled = false;
		CBParidad.Enabled = false;
		CBBits.Enabled = false;
		CBParada.Enabled = false;
		CBDigitos.Enabled = false;
		CBRegistro.Enabled = false;
		CBCarga.Enabled = false;
		TBControl1.ReadOnly = true;
		TBControl2.ReadOnly = true;
		TBControl3.ReadOnly = true;
	}

	public void HabilitarTextosI()
	{
		if (nuevoI)
		{
			CBEquipo.Enabled = true;
		}
		else
		{
			CBEquipo.Enabled = false;
		}
		CBNumero.Enabled = true;
		CBInstancia.Enabled = true;
		TBInicio.ReadOnly = false;
		TBDigitos.ReadOnly = false;
		CBTipo.Enabled = true;
		TBPuerto.ReadOnly = false;
		CBVelocidad.Enabled = true;
		CBParidad.Enabled = true;
		CBBits.Enabled = true;
		CBParada.Enabled = true;
		CBDigitos.Enabled = true;
		CBRegistro.Enabled = true;
		CBCarga.Enabled = true;
		TBControl1.ReadOnly = false;
		TBControl2.ReadOnly = false;
		TBControl3.ReadOnly = false;
	}

	public void InHabilitarTextosE()
	{
		TBCodigoE.ReadOnly = true;
		TBNumeroE.ReadOnly = true;
		TBRecepcionE.ReadOnly = true;
		TBInterpretacionE.ReadOnly = true;
		DGVEquivalencias.Enabled = true;
	}

	public void HabilitarTextosE()
	{
		if (nuevoE)
		{
			TBCodigoE.ReadOnly = false;
		}
		TBRecepcionE.ReadOnly = false;
		TBInterpretacionE.ReadOnly = false;
		DGVEquivalencias.Enabled = false;
	}

	public void LimpiarInstancia()
	{
		CBEquipo.Text = "";
		CBNumero.Text = "";
		CBInstancia.Text = "";
		CBTipo.Text = "";
		TBPuerto.Text = "";
		CBVelocidad.Text = "";
		CBParidad.Text = "";
		CBBits.Text = "";
		CBParada.Text = "";
		TBControl1.Text = "";
		TBControl2.Text = "";
		TBControl3.Text = "";
	}

	public void LimpiarTextosE()
	{
		TBCodigoE.Text = "";
		TBNumeroE.Text = "";
		TBRecepcionE.Text = "";
		TBInterpretacionE.Text = "";
	}

	private void DGVEquivalencias_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoE)
		{
			TBCodigoE.Text = Conversions.ToString(DGVEquivalencias.Rows[DGVEquivalencias.CurrentRow.Index].Cells[0].Value);
			TBNumeroE.Text = Conversions.ToString(DGVEquivalencias.Rows[DGVEquivalencias.CurrentRow.Index].Cells[1].Value);
			TBRecepcionE.Text = Conversions.ToString(DGVEquivalencias.Rows[DGVEquivalencias.CurrentRow.Index].Cells[2].Value);
			TBInterpretacionE.Text = Conversions.ToString(DGVEquivalencias.Rows[DGVEquivalencias.CurrentRow.Index].Cells[3].Value);
		}
	}

	private void DGVEquivalencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex != -1 && e.ColumnIndex == 4 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("quitar definición de ", DGVEquivalencias.Rows[e.RowIndex].Cells[0].Value), " línea "), DGVEquivalencias.Rows[e.RowIndex].Cells[1].Value), " ?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			procesoE = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM equivalenciasL WHERE codigo= '", DGVEquivalencias.Rows[e.RowIndex].Cells[0].Value), "' AND linea= "), DGVEquivalencias.Rows[e.RowIndex].Cells[1].Value));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerEquivalencias();
			procesoE = false;
		}
	}

	private void DGVEquipos_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoI)
		{
			int instancia = NumeroDe(Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[2].Value));
			LeerInstancia(instancia);
			LeerParametros(instancia);
		}
	}

	private void DGVEquipos_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void DGVParametros_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 2) | (e.ColumnIndex == 12))
		{
			e.Cancel = true;
		}
	}

	private void DGVParametros_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (DGVParametros.ReadOnly)
		{
			return;
		}
		if (e.ColumnIndex == 3)
		{
			if (Operators.ConditionalCompareObjectEqual(DGVParametros.Rows[e.RowIndex].Cells[1].Value, "", TextCompare: false))
			{
				return;
			}
			fila = e.RowIndex;
			LBExamenes.Visible = true;
			LBExamenes.Focus();
		}
		if (e.ColumnIndex == 15)
		{
			DGVParametros.Rows[e.RowIndex].Visible = false;
		}
	}

	private void LBExamenes_Click(object sender, EventArgs e)
	{
		if (LBExamenes.SelectedIndex != -1)
		{
			string text = CodigoDe(LBExamenes.Text);
			DGVParametros.Rows[fila].Cells[2].Value = LBExamenes.Text;
			DGVParametros.Rows[fila].Cells[4].Value = text;
			DGVParametros.Rows[fila].Cells[12].Value = CategoriaDe(text);
			LBExamenes.Visible = false;
		}
	}

	private void LBExamenes_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBExamenes.SelectedIndex != -1)
		{
			string text = CodigoDe(LBExamenes.Text);
			DGVParametros.Rows[fila].Cells[2].Value = LBExamenes.Text;
			DGVParametros.Rows[fila].Cells[4].Value = text;
			DGVParametros.Rows[fila].Cells[12].Value = CategoriaDe(text);
			LBExamenes.Visible = false;
		}
	}

	private void LBExamenes_LostFocus(object sender, EventArgs e)
	{
		LBExamenes.Visible = false;
	}

	private void TBControl1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBControl2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBControl3_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	public string CodigoDe(string nombre)
	{
		string cmdText = "SELECT codigo, tipo FROM examenesdefL WHERE compacto= '" + nombre + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string CodigoEnteroDe(string codigo)
	{
		string cmdText = "SELECT codigo, tipo FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return "1|" + oleDbDataReader["tipo"].ToString() + "|" + Strings.Left(oleDbDataReader["codigo"].ToString() + "               ", 15) + "|";
			}
			return string.Empty;
		}
	}

	public string NombreDe(string codigo)
	{
		string cmdText = "SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["compacto"].ToString();
			}
			return string.Empty;
		}
	}

	public string CategoriaDe(string nombre)
	{
		string cmdText = "SELECT categoria FROM examenesdefL WHERE codigo= '" + nombre + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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

	public bool ExisteParametros(int instancia, string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdetL WHERE instancia= " + Conversions.ToString(instancia) + " AND estacion= '" + estacion + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int TipoDe(string equipo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT tipo FROM analizadoresL WHERE nombre= '" + equipo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["tipo"]);
			}
			return 0;
		}
	}

	public string FormatoDe(string equipo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT formato FROM analizadoresL WHERE nombre= '" + equipo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["formato"].ToString();
			}
			return string.Empty;
		}
	}

	public int SgteNumero(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM equivalenciasL WHERE codigo= '" + codigo + "' ORDER BY linea DESC", oleDbConnection);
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

	public int NumeroDe(string einstancia)
	{
		int num = default;
		return einstancia switch
		{
			"Segunda" => 2, 
			"Tercera" => 3, 
			"Cuarta" => 4, 
			"Quinta" => 5, 
			"Sexta" => 6, 
			"Séptima" => 7, 
			"Octava" => 8, 
			"Novena" => 9, 
			"Décima" => 10, 
			"Décimo Primera" => 11, 
			"Décimo Segunda" => 12, 
			"Décimo Tercera" => 13, 
			"Décimo Cuarta" => 14, 
			"Décimo Quinta" => 15, 
			"Décimo Sexta" => 16, 
			_ => num, 
		};
	}

	public string InstanciaDe(int einstancia)
	{
		string text = default;
		return einstancia switch
		{
			2 => "Segunda", 
			3 => "Tercera", 
			4 => "Cuarta", 
			5 => "Quinta", 
			6 => "Sexta", 
			7 => "Séptima", 
			8 => "Octava", 
			9 => "Novena", 
			10 => "Décima", 
			11 => "Décimo Primera", 
			12 => "Décimo Segunda", 
			13 => "Décimo Tercera", 
			14 => "Décimo Cuarta", 
			15 => "Décimo Quinta", 
			16 => "Décimo Sexta", 
			_ => text, 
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

	private void TSMIRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}

	private void BRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}
}
