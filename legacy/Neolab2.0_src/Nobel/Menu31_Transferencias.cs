using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu31_Transferencias : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("DGVSeleccionE")]
	private DataGridView _DGVSeleccionE;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TBHasta")]
	private TextBox _TBHasta;

	[AccessedThroughProperty("TBDesde")]
	private TextBox _TBDesde;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("DTPHasta")]
	private DateTimePicker _DTPHasta;

	[AccessedThroughProperty("DTPDesde")]
	private DateTimePicker _DTPDesde;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("RBTodosE")]
	private RadioButton _RBTodosE;

	[AccessedThroughProperty("CBElemento1")]
	private ComboBox _CBElemento1;

	[AccessedThroughProperty("RBElemento1")]
	private RadioButton _RBElemento1;

	[AccessedThroughProperty("BExportar")]
	private Button _BExportar;

	[AccessedThroughProperty("BAplicarE")]
	private Button _BAplicarE;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CBDestino")]
	private ComboBox _CBDestino;

	[AccessedThroughProperty("BModificarD")]
	private Button _BModificarD;

	[AccessedThroughProperty("TBUbicacionE")]
	private TextBox _TBUbicacionE;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("BRutaE")]
	private Button _BRutaE;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("BRutaR")]
	private Button _BRutaR;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("TBUbicacionR")]
	private TextBox _TBUbicacionR;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CBOrigen")]
	private ComboBox _CBOrigen;

	[AccessedThroughProperty("DGVSeleccionR")]
	private DataGridView _DGVSeleccionR;

	[AccessedThroughProperty("BImportar")]
	private Button _BImportar;

	[AccessedThroughProperty("BAplicarR")]
	private Button _BAplicarR;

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

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("RBResultados")]
	private RadioButton _RBResultados;

	[AccessedThroughProperty("RBOrdenes")]
	private RadioButton _RBOrdenes;

	[AccessedThroughProperty("LPrest")]
	private Label _LPrest;

	[AccessedThroughProperty("LRegistrosE")]
	private Label _LRegistrosE;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("CHAutoE")]
	private CheckBox _CHAutoE;

	[AccessedThroughProperty("CHAutoI")]
	private CheckBox _CHAutoI;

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

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	private const int frecuencia = 15;

	private const int indres = 16;

	private string servidorlab;

	private string servidorweb;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private bool admin;

	private BindingSource BindingSourceSel;

	private int minutos;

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

	internal virtual DataGridView DGVSeleccionE
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccionE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVSeleccionE = value;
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

	internal virtual TextBox TBHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHasta = value;
		}
	}

	internal virtual TextBox TBDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDesde = value;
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

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual DateTimePicker DTPHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHasta = value;
		}
	}

	internal virtual DateTimePicker DTPDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesde = value;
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

	internal virtual RadioButton RBTodosE
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodosE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodosE = value;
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
			_CBElemento1 = value;
		}
	}

	internal virtual RadioButton RBElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBElemento1 = value;
		}
	}

	internal virtual Button BExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExportar != null)
			{
				_BExportar.Click -= BExportar_Click;
			}
			_BExportar = value;
			if (_BExportar != null)
			{
				_BExportar.Click += BExportar_Click;
			}
		}
	}

	internal virtual Button BAplicarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicarE != null)
			{
				_BAplicarE.Click -= BAplicarE_Click;
			}
			_BAplicarE = value;
			if (_BAplicarE != null)
			{
				_BAplicarE.Click += BAplicarE_Click;
			}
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

	internal virtual Button BModificarD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BModificarD = value;
		}
	}

	internal virtual TextBox TBUbicacionE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacionE = value;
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

	internal virtual Button BRutaE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaE != null)
			{
				_BRutaE.Click -= BRutaE_Click;
			}
			_BRutaE = value;
			if (_BRutaE != null)
			{
				_BRutaE.Click += BRutaE_Click;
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

	internal virtual Button BRutaR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaR != null)
			{
				_BRutaR.Click -= BRutaR_Click;
			}
			_BRutaR = value;
			if (_BRutaR != null)
			{
				_BRutaR.Click += BRutaR_Click;
			}
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual TextBox TBUbicacionR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacionR = value;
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

	internal virtual ComboBox CBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBOrigen = value;
		}
	}

	internal virtual DataGridView DGVSeleccionR
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccionR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVSeleccionR = value;
		}
	}

	internal virtual Button BImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImportar != null)
			{
				_BImportar.Click -= BImportar_Click;
			}
			_BImportar = value;
			if (_BImportar != null)
			{
				_BImportar.Click += BImportar_Click;
			}
		}
	}

	internal virtual Button BAplicarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAplicarR = value;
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

	internal virtual RadioButton RBResultados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBResultados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBResultados = value;
		}
	}

	internal virtual RadioButton RBOrdenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBOrdenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBOrdenes = value;
		}
	}

	internal virtual Label LPrest
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPrest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPrest = value;
		}
	}

	internal virtual Label LRegistrosE
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegistrosE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegistrosE = value;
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

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual CheckBox CHAutoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAutoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAutoE = value;
		}
	}

	internal virtual CheckBox CHAutoI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAutoI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAutoI = value;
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

	public Menu31_Transferencias()
	{
		FormClosing += Me_FormClosing;
		Load += FlujoTra_Load;
		Activated += Transferencias_Activated;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
		minutos = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu31_Transferencias));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.LPrest = new System.Windows.Forms.Label();
		this.CHAutoE = new System.Windows.Forms.CheckBox();
		this.LRegistrosE = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.RBResultados = new System.Windows.Forms.RadioButton();
		this.RBOrdenes = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this._BRutaE = new System.Windows.Forms.Button();
		this._BRutaE.Click += new System.EventHandler(this.BRutaE_Click);
		this.BModificarD = new System.Windows.Forms.Button();
		this.TBUbicacionE = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.CBDestino = new System.Windows.Forms.ComboBox();
		this._BExportar = new System.Windows.Forms.Button();
		this._BExportar.Click += new System.EventHandler(this.BExportar_Click);
		this._BAplicarE = new System.Windows.Forms.Button();
		this._BAplicarE.Click += new System.EventHandler(this.BAplicarE_Click);
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.RBTodosE = new System.Windows.Forms.RadioButton();
		this.CBElemento1 = new System.Windows.Forms.ComboBox();
		this.RBElemento1 = new System.Windows.Forms.RadioButton();
		this.DGVSeleccionE = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TBHasta = new System.Windows.Forms.TextBox();
		this.TBDesde = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.DTPHasta = new System.Windows.Forms.DateTimePicker();
		this.DTPDesde = new System.Windows.Forms.DateTimePicker();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.CHAutoI = new System.Windows.Forms.CheckBox();
		this.DGVSeleccionR = new System.Windows.Forms.DataGridView();
		this._BImportar = new System.Windows.Forms.Button();
		this._BImportar.Click += new System.EventHandler(this.BImportar_Click);
		this.BAplicarR = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.Button3 = new System.Windows.Forms.Button();
		this._BRutaR = new System.Windows.Forms.Button();
		this._BRutaR.Click += new System.EventHandler(this.BRutaR_Click);
		this.Button5 = new System.Windows.Forms.Button();
		this.TBUbicacionR = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.CBOrigen = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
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
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._TSMIListados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIListados.Click += new System.EventHandler(this.TSMIListados_Click);
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionE).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.Panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionR).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.LPrest);
		this.Panel1.Controls.Add(this.CHAutoE);
		this.Panel1.Controls.Add(this.LRegistrosE);
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.GroupBox4);
		this.Panel1.Controls.Add(this._BExportar);
		this.Panel1.Controls.Add(this._BAplicarE);
		this.Panel1.Controls.Add(this.GroupBox3);
		this.Panel1.Controls.Add(this.DGVSeleccionE);
		this.Panel1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(21, 47);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(502, 608);
		panel2.Size = size;
		this.Panel1.TabIndex = 103;
		this.LPrest.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPrest = this.LPrest;
		location = new System.Drawing.Point(367, 219);
		lPrest.Location = location;
		this.LPrest.Name = "LPrest";
		System.Windows.Forms.Label lPrest2 = this.LPrest;
		size = new System.Drawing.Size(73, 15);
		lPrest2.Size = size;
		this.LPrest.TabIndex = 212;
		this.LPrest.Text = "Registros";
		this.LPrest.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CHAutoE.AutoSize = true;
		System.Windows.Forms.CheckBox cHAutoE = this.CHAutoE;
		location = new System.Drawing.Point(215, 580);
		cHAutoE.Location = location;
		this.CHAutoE.Name = "CHAutoE";
		System.Windows.Forms.CheckBox cHAutoE2 = this.CHAutoE;
		size = new System.Drawing.Size(52, 17);
		cHAutoE2.Size = size;
		this.CHAutoE.TabIndex = 203;
		this.CHAutoE.Text = "Auto";
		this.CHAutoE.UseVisualStyleBackColor = true;
		this.LRegistrosE.BackColor = System.Drawing.Color.Transparent;
		this.LRegistrosE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LRegistrosE.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lRegistrosE = this.LRegistrosE;
		location = new System.Drawing.Point(443, 223);
		lRegistrosE.Location = location;
		this.LRegistrosE.Name = "LRegistrosE";
		System.Windows.Forms.Label lRegistrosE2 = this.LRegistrosE;
		size = new System.Drawing.Size(42, 23);
		lRegistrosE2.Size = size;
		this.LRegistrosE.TabIndex = 211;
		this.LRegistrosE.Text = "0";
		this.LRegistrosE.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.GroupBox1.Controls.Add(this.RBResultados);
		this.GroupBox1.Controls.Add(this.RBOrdenes);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(273, 157);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(212, 61);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 91;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Contenido";
		this.RBResultados.AutoSize = true;
		System.Windows.Forms.RadioButton rBResultados = this.RBResultados;
		location = new System.Drawing.Point(82, 35);
		rBResultados.Location = location;
		this.RBResultados.Name = "RBResultados";
		System.Windows.Forms.RadioButton rBResultados2 = this.RBResultados;
		size = new System.Drawing.Size(87, 17);
		rBResultados2.Size = size;
		this.RBResultados.TabIndex = 22;
		this.RBResultados.Text = "Resultados";
		this.RBResultados.UseVisualStyleBackColor = true;
		this.RBOrdenes.AutoSize = true;
		this.RBOrdenes.Checked = true;
		System.Windows.Forms.RadioButton rBOrdenes = this.RBOrdenes;
		location = new System.Drawing.Point(82, 18);
		rBOrdenes.Location = location;
		this.RBOrdenes.Name = "RBOrdenes";
		System.Windows.Forms.RadioButton rBOrdenes2 = this.RBOrdenes;
		size = new System.Drawing.Size(73, 17);
		rBOrdenes2.Size = size;
		this.RBOrdenes.TabIndex = 0;
		this.RBOrdenes.TabStop = true;
		this.RBOrdenes.Text = "Ordenes";
		this.RBOrdenes.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.Button2);
		this.GroupBox4.Controls.Add(this._BRutaE);
		this.GroupBox4.Controls.Add(this.BModificarD);
		this.GroupBox4.Controls.Add(this.TBUbicacionE);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.CBDestino);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(11, 3);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(474, 81);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 90;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(391, 44);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(71, 24);
		button2.Size = size;
		this.Button2.TabIndex = 63;
		this.Button2.Text = "Traer";
		this.Button2.UseVisualStyleBackColor = true;
		this._BRutaE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaE = this._BRutaE;
		location = new System.Drawing.Point(280, 43);
		bRutaE.Location = location;
		this._BRutaE.Name = "BRutaE";
		System.Windows.Forms.Button bRutaE2 = this._BRutaE;
		size = new System.Drawing.Size(28, 25);
		bRutaE2.Size = size;
		this._BRutaE.TabIndex = 62;
		this._BRutaE.Text = "...";
		this._BRutaE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificarD = this.BModificarD;
		location = new System.Drawing.Point(314, 44);
		bModificarD.Location = location;
		this.BModificarD.Name = "BModificarD";
		System.Windows.Forms.Button bModificarD2 = this.BModificarD;
		size = new System.Drawing.Size(71, 24);
		bModificarD2.Size = size;
		this.BModificarD.TabIndex = 54;
		this.BModificarD.Text = "PreFijar";
		this.BModificarD.UseVisualStyleBackColor = true;
		this.TBUbicacionE.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacionE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacionE.Enabled = false;
		this.TBUbicacionE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionE = this.TBUbicacionE;
		location = new System.Drawing.Point(76, 44);
		tBUbicacionE.Location = location;
		this.TBUbicacionE.MaxLength = 50;
		this.TBUbicacionE.Name = "TBUbicacionE";
		System.Windows.Forms.TextBox tBUbicacionE2 = this.TBUbicacionE;
		size = new System.Drawing.Size(200, 23);
		tBUbicacionE2.Size = size;
		this.TBUbicacionE.TabIndex = 51;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label = this.Label9;
		location = new System.Drawing.Point(11, 48);
		label.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label2 = this.Label9;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label9.TabIndex = 49;
		this.Label9.Text = "Ubicación";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(11, 23);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label2.TabIndex = 23;
		this.Label2.Text = "Destino";
		this.CBDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBDestino.FormattingEnabled = true;
		this.CBDestino.Items.AddRange(new object[1] { "Archivo de Texto" });
		System.Windows.Forms.ComboBox cBDestino = this.CBDestino;
		location = new System.Drawing.Point(76, 20);
		cBDestino.Location = location;
		this.CBDestino.Name = "CBDestino";
		System.Windows.Forms.ComboBox cBDestino2 = this.CBDestino;
		size = new System.Drawing.Size(150, 21);
		cBDestino2.Size = size;
		this.CBDestino.TabIndex = 22;
		this._BExportar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bExportar = this._BExportar;
		location = new System.Drawing.Point(409, 575);
		bExportar.Location = location;
		this._BExportar.Name = "BExportar";
		System.Windows.Forms.Button bExportar2 = this._BExportar;
		size = new System.Drawing.Size(76, 24);
		bExportar2.Size = size;
		this._BExportar.TabIndex = 89;
		this._BExportar.Text = "Exportar";
		this._BExportar.UseVisualStyleBackColor = true;
		this._BAplicarE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicarE = this._BAplicarE;
		location = new System.Drawing.Point(11, 575);
		bAplicarE.Location = location;
		this._BAplicarE.Name = "BAplicarE";
		System.Windows.Forms.Button bAplicarE2 = this._BAplicarE;
		size = new System.Drawing.Size(76, 24);
		bAplicarE2.Size = size;
		this._BAplicarE.TabIndex = 88;
		this._BAplicarE.Text = "Aplicar";
		this._BAplicarE.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.RBTodosE);
		this.GroupBox3.Controls.Add(this.CBElemento1);
		this.GroupBox3.Controls.Add(this.RBElemento1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(273, 90);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(212, 61);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 87;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Alcance";
		this.RBTodosE.AutoSize = true;
		this.RBTodosE.Checked = true;
		System.Windows.Forms.RadioButton rBTodosE = this.RBTodosE;
		location = new System.Drawing.Point(141, 15);
		rBTodosE.Location = location;
		this.RBTodosE.Name = "RBTodosE";
		System.Windows.Forms.RadioButton rBTodosE2 = this.RBTodosE;
		size = new System.Drawing.Size(58, 17);
		rBTodosE2.Size = size;
		this.RBTodosE.TabIndex = 22;
		this.RBTodosE.TabStop = true;
		this.RBTodosE.Text = "Todos";
		this.RBTodosE.UseVisualStyleBackColor = true;
		this.CBElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento = this.CBElemento1;
		location = new System.Drawing.Point(35, 33);
		cBElemento.Location = location;
		this.CBElemento1.Name = "CBElemento1";
		System.Windows.Forms.ComboBox cBElemento2 = this.CBElemento1;
		size = new System.Drawing.Size(165, 21);
		cBElemento2.Size = size;
		this.CBElemento1.TabIndex = 21;
		this.RBElemento1.AutoSize = true;
		System.Windows.Forms.RadioButton rBElemento = this.RBElemento1;
		location = new System.Drawing.Point(15, 15);
		rBElemento.Location = location;
		this.RBElemento1.Name = "RBElemento1";
		System.Windows.Forms.RadioButton rBElemento2 = this.RBElemento1;
		size = new System.Drawing.Size(64, 17);
		rBElemento2.Size = size;
		this.RBElemento1.TabIndex = 0;
		this.RBElemento1.Text = "Centro";
		this.RBElemento1.UseVisualStyleBackColor = true;
		this.DGVSeleccionE.AllowUserToAddRows = false;
		this.DGVSeleccionE.AllowUserToDeleteRows = false;
		this.DGVSeleccionE.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVSeleccionE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccionE = this.DGVSeleccionE;
		location = new System.Drawing.Point(11, 250);
		dGVSeleccionE.Location = location;
		this.DGVSeleccionE.Name = "DGVSeleccionE";
		this.DGVSeleccionE.ReadOnly = true;
		this.DGVSeleccionE.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVSeleccionE2 = this.DGVSeleccionE;
		size = new System.Drawing.Size(474, 319);
		dGVSeleccionE2.Size = size;
		this.DGVSeleccionE.TabIndex = 2;
		this.GroupBox2.Controls.Add(this.TBHasta);
		this.GroupBox2.Controls.Add(this.TBDesde);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.Label24);
		this.GroupBox2.Controls.Add(this.DTPHasta);
		this.GroupBox2.Controls.Add(this.DTPDesde);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(11, 90);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(256, 128);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Rango";
		this.TBHasta.BackColor = System.Drawing.SystemColors.Control;
		this.TBHasta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHasta.Enabled = false;
		this.TBHasta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHasta = this.TBHasta;
		location = new System.Drawing.Point(135, 94);
		tBHasta.Location = location;
		this.TBHasta.MaxLength = 50;
		this.TBHasta.Name = "TBHasta";
		System.Windows.Forms.TextBox tBHasta2 = this.TBHasta;
		size = new System.Drawing.Size(66, 23);
		tBHasta2.Size = size;
		this.TBHasta.TabIndex = 49;
		this.TBDesde.BackColor = System.Drawing.SystemColors.Control;
		this.TBDesde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDesde.Enabled = false;
		this.TBDesde.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDesde = this.TBDesde;
		location = new System.Drawing.Point(135, 69);
		tBDesde.Location = location;
		this.TBDesde.MaxLength = 50;
		this.TBDesde.Name = "TBDesde";
		System.Windows.Forms.TextBox tBDesde2 = this.TBDesde;
		size = new System.Drawing.Size(66, 23);
		tBDesde2.Size = size;
		this.TBDesde.TabIndex = 48;
		this.TBDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(16, 19);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(111, 13);
		label6.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "Fecha de Atención";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label24;
		location = new System.Drawing.Point(16, 73);
		label7.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label8 = this.Label24;
		size = new System.Drawing.Size(109, 13);
		label8.Size = size;
		this.Label24.TabIndex = 3;
		this.Label24.Text = "Número de Orden";
		this.DTPHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHasta = this.DTPHasta;
		location = new System.Drawing.Point(135, 40);
		dTPHasta.Location = location;
		this.DTPHasta.Name = "DTPHasta";
		System.Windows.Forms.DateTimePicker dTPHasta2 = this.DTPHasta;
		size = new System.Drawing.Size(105, 21);
		dTPHasta2.Size = size;
		this.DTPHasta.TabIndex = 2;
		this.DTPDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesde = this.DTPDesde;
		location = new System.Drawing.Point(135, 15);
		dTPDesde.Location = location;
		this.DTPDesde.Name = "DTPDesde";
		System.Windows.Forms.DateTimePicker dTPDesde2 = this.DTPDesde;
		size = new System.Drawing.Size(105, 21);
		dTPDesde2.Size = size;
		this.DTPDesde.TabIndex = 1;
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.CHAutoI);
		this.Panel4.Controls.Add(this.DGVSeleccionR);
		this.Panel4.Controls.Add(this._BImportar);
		this.Panel4.Controls.Add(this.BAplicarR);
		this.Panel4.Controls.Add(this.GroupBox5);
		System.Windows.Forms.Panel panel3 = this.Panel4;
		location = new System.Drawing.Point(534, 83);
		panel3.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel4 = this.Panel4;
		size = new System.Drawing.Size(450, 517);
		panel4.Size = size;
		this.Panel4.TabIndex = 107;
		this.CHAutoI.AutoSize = true;
		System.Windows.Forms.CheckBox cHAutoI = this.CHAutoI;
		location = new System.Drawing.Point(207, 484);
		cHAutoI.Location = location;
		this.CHAutoI.Name = "CHAutoI";
		System.Windows.Forms.CheckBox cHAutoI2 = this.CHAutoI;
		size = new System.Drawing.Size(52, 17);
		cHAutoI2.Size = size;
		this.CHAutoI.TabIndex = 202;
		this.CHAutoI.Text = "Auto";
		this.CHAutoI.UseVisualStyleBackColor = true;
		this.DGVSeleccionR.AllowUserToAddRows = false;
		this.DGVSeleccionR.AllowUserToDeleteRows = false;
		this.DGVSeleccionR.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVSeleccionR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccionR = this.DGVSeleccionR;
		location = new System.Drawing.Point(12, 178);
		dGVSeleccionR.Location = location;
		this.DGVSeleccionR.Name = "DGVSeleccionR";
		this.DGVSeleccionR.ReadOnly = true;
		System.Windows.Forms.DataGridView dGVSeleccionR2 = this.DGVSeleccionR;
		size = new System.Drawing.Size(422, 295);
		dGVSeleccionR2.Size = size;
		this.DGVSeleccionR.TabIndex = 94;
		this._BImportar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bImportar = this._BImportar;
		location = new System.Drawing.Point(358, 479);
		bImportar.Location = location;
		this._BImportar.Name = "BImportar";
		System.Windows.Forms.Button bImportar2 = this._BImportar;
		size = new System.Drawing.Size(76, 24);
		bImportar2.Size = size;
		this._BImportar.TabIndex = 93;
		this._BImportar.Text = "Importar";
		this._BImportar.UseVisualStyleBackColor = true;
		this.BAplicarR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicarR = this.BAplicarR;
		location = new System.Drawing.Point(12, 479);
		bAplicarR.Location = location;
		this.BAplicarR.Name = "BAplicarR";
		System.Windows.Forms.Button bAplicarR2 = this.BAplicarR;
		size = new System.Drawing.Size(76, 24);
		bAplicarR2.Size = size;
		this.BAplicarR.TabIndex = 92;
		this.BAplicarR.Text = "Aplicar";
		this.BAplicarR.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.GroupBox6);
		this.GroupBox5.Controls.Add(this.Button3);
		this.GroupBox5.Controls.Add(this._BRutaR);
		this.GroupBox5.Controls.Add(this.Button5);
		this.GroupBox5.Controls.Add(this.TBUbicacionR);
		this.GroupBox5.Controls.Add(this.Label8);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.CBOrigen);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(12, 7);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(422, 161);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 91;
		this.GroupBox5.TabStop = false;
		this.GroupBox6.Controls.Add(this.RadioButton1);
		this.GroupBox6.Controls.Add(this.RadioButton2);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(78, 91);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(212, 61);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 92;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Contenido";
		this.RadioButton1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.RadioButton1;
		location = new System.Drawing.Point(82, 35);
		radioButton.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton1;
		size = new System.Drawing.Size(87, 17);
		radioButton2.Size = size;
		this.RadioButton1.TabIndex = 22;
		this.RadioButton1.Text = "Resultados";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.RadioButton2.AutoSize = true;
		this.RadioButton2.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton2;
		location = new System.Drawing.Point(82, 18);
		radioButton3.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton2;
		size = new System.Drawing.Size(73, 17);
		radioButton4.Size = size;
		this.RadioButton2.TabIndex = 0;
		this.RadioButton2.TabStop = true;
		this.RadioButton2.Text = "Ordenes";
		this.RadioButton2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button3;
		location = new System.Drawing.Point(327, 70);
		button3.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button4 = this.Button3;
		size = new System.Drawing.Size(71, 24);
		button4.Size = size;
		this.Button3.TabIndex = 63;
		this.Button3.Text = "Traer";
		this.Button3.UseVisualStyleBackColor = true;
		this._BRutaR.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaR = this._BRutaR;
		location = new System.Drawing.Point(293, 43);
		bRutaR.Location = location;
		this._BRutaR.Name = "BRutaR";
		System.Windows.Forms.Button bRutaR2 = this._BRutaR;
		size = new System.Drawing.Size(28, 25);
		bRutaR2.Size = size;
		this._BRutaR.TabIndex = 62;
		this._BRutaR.Text = "...";
		this._BRutaR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.Button5;
		location = new System.Drawing.Point(327, 44);
		button5.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button6 = this.Button5;
		size = new System.Drawing.Size(71, 24);
		button6.Size = size;
		this.Button5.TabIndex = 54;
		this.Button5.Text = "PreFijar";
		this.Button5.UseVisualStyleBackColor = true;
		this.TBUbicacionR.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacionR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacionR.Enabled = false;
		this.TBUbicacionR.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionR = this.TBUbicacionR;
		location = new System.Drawing.Point(77, 44);
		tBUbicacionR.Location = location;
		this.TBUbicacionR.MaxLength = 50;
		this.TBUbicacionR.Name = "TBUbicacionR";
		System.Windows.Forms.TextBox tBUbicacionR2 = this.TBUbicacionR;
		size = new System.Drawing.Size(211, 23);
		tBUbicacionR2.Size = size;
		this.TBUbicacionR.TabIndex = 51;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(12, 48);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(61, 13);
		label10.Size = size;
		this.Label8.TabIndex = 49;
		this.Label8.Text = "Ubicación";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(11, 23);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(45, 13);
		label12.Size = size;
		this.Label11.TabIndex = 23;
		this.Label11.Text = "Origen";
		this.CBOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBOrigen.FormattingEnabled = true;
		this.CBOrigen.Items.AddRange(new object[1] { "Archivo de Texto" });
		System.Windows.Forms.ComboBox cBOrigen = this.CBOrigen;
		location = new System.Drawing.Point(76, 20);
		cBOrigen.Location = location;
		this.CBOrigen.Name = "CBOrigen";
		System.Windows.Forms.ComboBox cBOrigen2 = this.CBOrigen;
		size = new System.Drawing.Size(150, 21);
		cBOrigen2.Size = size;
		this.CBOrigen.TabIndex = 22;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(30, 39);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(162, 13);
		label14.Size = size;
		this.Label5.TabIndex = 108;
		this.Label5.Text = "Entrega de Información";
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(544, 75);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(177, 13);
		label16.Size = size;
		this.Label4.TabIndex = 109;
		this.Label4.Text = "Recepción de Información";
		this.MSPrincipal.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 27);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 110;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIInicio, this._TSMICierre, this._TSMISalida });
		this.TSMISesion.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(64, 23);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this.TSMIInicio.Enabled = false;
		this.TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this.TSMIInicio;
		size = new System.Drawing.Size(117, 24);
		tSMIInicio.Size = size;
		this.TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(117, 24);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(117, 24);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICitaciones, this._TSMICotizaciones });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(98, 23);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(159, 24);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(159, 24);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(62, 23);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(239, 24);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(239, 24);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(239, 24);
		tSMIAtencion.Size = size;
		this._TSMIAtencion.Text = "Atención";
		this.TSMIFlujo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMITransferencias, this._TSMIRespaldos, this._TSMIIntercambios });
		this.TSMIFlujo.Name = "TSMIFlujo";
		System.Windows.Forms.ToolStripMenuItem tSMIFlujo = this.TSMIFlujo;
		size = new System.Drawing.Size(124, 23);
		tSMIFlujo.Size = size;
		this.TSMIFlujo.Text = "Movimiento";
		this._TSMITransferencias.Enabled = false;
		this._TSMITransferencias.Name = "TSMITransferencias";
		System.Windows.Forms.ToolStripMenuItem tSMITransferencias = this._TSMITransferencias;
		size = new System.Drawing.Size(172, 24);
		tSMITransferencias.Size = size;
		this._TSMITransferencias.Text = "Transferencias";
		this._TSMIRespaldos.Name = "TSMIRespaldos";
		System.Windows.Forms.ToolStripMenuItem tSMIRespaldos = this._TSMIRespaldos;
		size = new System.Drawing.Size(172, 24);
		tSMIRespaldos.Size = size;
		this._TSMIRespaldos.Text = "Respaldos";
		this._TSMIIntercambios.Name = "TSMIIntercambios";
		System.Windows.Forms.ToolStripMenuItem tSMIIntercambios = this._TSMIIntercambios;
		size = new System.Drawing.Size(172, 24);
		tSMIIntercambios.Size = size;
		this._TSMIIntercambios.Text = "Intercambios";
		this.TSMIEstadistica.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIGeneral, this._TSMIEspecifica, this._TSMIValorizada, this._TSMICalidad });
		this.TSMIEstadistica.Name = "TSMIEstadistica";
		System.Windows.Forms.ToolStripMenuItem tSMIEstadistica = this.TSMIEstadistica;
		size = new System.Drawing.Size(89, 23);
		tSMIEstadistica.Size = size;
		this.TSMIEstadistica.Text = "Estadística";
		this._TSMIGeneral.Name = "TSMIGeneral";
		System.Windows.Forms.ToolStripMenuItem tSMIGeneral = this._TSMIGeneral;
		size = new System.Drawing.Size(208, 24);
		tSMIGeneral.Size = size;
		this._TSMIGeneral.Text = "General";
		this._TSMIEspecifica.Name = "TSMIEspecifica";
		System.Windows.Forms.ToolStripMenuItem tSMIEspecifica = this._TSMIEspecifica;
		size = new System.Drawing.Size(208, 24);
		tSMIEspecifica.Size = size;
		this._TSMIEspecifica.Text = "Específica";
		this._TSMIValorizada.Name = "TSMIValorizada";
		System.Windows.Forms.ToolStripMenuItem tSMIValorizada = this._TSMIValorizada;
		size = new System.Drawing.Size(208, 24);
		tSMIValorizada.Size = size;
		this._TSMIValorizada.Text = "Valorizada";
		this._TSMICalidad.Name = "TSMICalidad";
		System.Windows.Forms.ToolStripMenuItem tSMICalidad = this._TSMICalidad;
		size = new System.Drawing.Size(208, 24);
		tSMICalidad.Size = size;
		this._TSMICalidad.Text = "Control de Calidad";
		this.TSMIParametrizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.TSMISistema, this.TSMIFormatos });
		this.TSMIParametrizacion.Name = "TSMIParametrizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIParametrizacion = this.TSMIParametrizacion;
		size = new System.Drawing.Size(123, 23);
		tSMIParametrizacion.Size = size;
		this.TSMIParametrizacion.Text = "Parametrización";
		this.TSMISistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIGlobal, this._TSMILocal });
		this.TSMISistema.Name = "TSMISistema";
		System.Windows.Forms.ToolStripMenuItem tSMISistema = this.TSMISistema;
		size = new System.Drawing.Size(137, 24);
		tSMISistema.Size = size;
		this.TSMISistema.Text = "Sistema";
		this._TSMIGlobal.Name = "TSMIGlobal";
		System.Windows.Forms.ToolStripMenuItem tSMIGlobal = this._TSMIGlobal;
		size = new System.Drawing.Size(216, 24);
		tSMIGlobal.Size = size;
		this._TSMIGlobal.Text = "Configuración Global";
		this._TSMILocal.Name = "TSMILocal";
		System.Windows.Forms.ToolStripMenuItem tSMILocal = this._TSMILocal;
		size = new System.Drawing.Size(216, 24);
		tSMILocal.Size = size;
		this._TSMILocal.Text = "Configuración Local";
		this.TSMIFormatos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._TSMIFormatosInf, this._TSMIPlanillas, this._TSMIListados, this._TSMIRecibos, this._TSMIEtiquetas });
		this.TSMIFormatos.Name = "TSMIFormatos";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatos = this.TSMIFormatos;
		size = new System.Drawing.Size(137, 24);
		tSMIFormatos.Size = size;
		this.TSMIFormatos.Text = "Formatos";
		this._TSMIFormatosInf.Name = "TSMIFormatosInf";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatosInf = this._TSMIFormatosInf;
		size = new System.Drawing.Size(279, 24);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(279, 24);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(279, 24);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(279, 24);
		tSMIEtiquetas.Size = size;
		this._TSMIEtiquetas.Text = "Etiquetas";
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this.TSMIPredefinidos, this._TSMIUsuarios, this._TSMIPacientes });
		this.TSMIDefiniciones.Name = "TSMIDefiniciones";
		System.Windows.Forms.ToolStripMenuItem tSMIDefiniciones = this.TSMIDefiniciones;
		size = new System.Drawing.Size(98, 23);
		tSMIDefiniciones.Size = size;
		this.TSMIDefiniciones.Text = "Definiciones";
		this._TSMIBasicos.Name = "TSMIBasicos";
		System.Windows.Forms.ToolStripMenuItem tSMIBasicos = this._TSMIBasicos;
		size = new System.Drawing.Size(264, 24);
		tSMIBasicos.Size = size;
		this._TSMIBasicos.Text = "Elementos Básicos";
		this._TSMIConstituyentes.Name = "TSMIConstituyentes";
		System.Windows.Forms.ToolStripMenuItem tSMIConstituyentes = this._TSMIConstituyentes;
		size = new System.Drawing.Size(264, 24);
		tSMIConstituyentes.Size = size;
		this._TSMIConstituyentes.Text = "Elementos Constituyentes";
		this._TSMIAdicionales.Name = "TSMIAdicionales";
		System.Windows.Forms.ToolStripMenuItem tSMIAdicionales = this._TSMIAdicionales;
		size = new System.Drawing.Size(264, 24);
		tSMIAdicionales.Size = size;
		this._TSMIAdicionales.Text = "Elementos Adicionales";
		this._TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this._TSMIComplementarios;
		size = new System.Drawing.Size(264, 24);
		tSMIComplementarios.Size = size;
		this._TSMIComplementarios.Text = "Elementos Complementarios";
		this._TSMICostos.Name = "TSMICostos";
		System.Windows.Forms.ToolStripMenuItem tSMICostos = this._TSMICostos;
		size = new System.Drawing.Size(264, 24);
		tSMICostos.Size = size;
		this._TSMICostos.Text = "Elementos de Costos";
		this.TSMIPredefinidos.Name = "TSMIPredefinidos";
		System.Windows.Forms.ToolStripMenuItem tSMIPredefinidos = this.TSMIPredefinidos;
		size = new System.Drawing.Size(264, 24);
		tSMIPredefinidos.Size = size;
		this.TSMIPredefinidos.Text = "Resultados Predefinidos";
		this.TSMIPredefinidos.Visible = false;
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(264, 24);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Name = "TSMIPacientes";
		System.Windows.Forms.ToolStripMenuItem tSMIPacientes = this._TSMIPacientes;
		size = new System.Drawing.Size(264, 24);
		tSMIPacientes.Size = size;
		this._TSMIPacientes.Text = "Pacientes";
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIPrestacionesDef, this._TSMIPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(103, 23);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this._TSMIPrestacionesDef;
		size = new System.Drawing.Size(155, 24);
		tSMIPrestacionesDef.Size = size;
		this._TSMIPrestacionesDef.Text = "Definición";
		this._TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this._TSMIPrestacionesVal;
		size = new System.Drawing.Size(155, 24);
		tSMIPrestacionesVal.Size = size;
		this._TSMIPrestacionesVal.Text = "Valorización";
		this.TSMIConexion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIConfiguracion, this._TSMIRegistro });
		this.TSMIConexion.Name = "TSMIConexion";
		System.Windows.Forms.ToolStripMenuItem tSMIConexion = this.TSMIConexion;
		size = new System.Drawing.Size(132, 23);
		tSMIConexion.Size = size;
		this.TSMIConexion.Text = "AutoAnalizadores";
		this._TSMIConfiguracion.Name = "TSMIConfiguracion";
		System.Windows.Forms.ToolStripMenuItem tSMIConfiguracion = this._TSMIConfiguracion;
		size = new System.Drawing.Size(256, 24);
		tSMIConfiguracion.Size = size;
		this._TSMIConfiguracion.Text = "Configuración";
		this._TSMIRegistro.Name = "TSMIRegistro";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistro = this._TSMIRegistro;
		size = new System.Drawing.Size(256, 24);
		tSMIRegistro.Size = size;
		this._TSMIRegistro.Text = "Registro de Comunicación";
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(61, 23);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
		this.STSPrincipal.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLEstacionL.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacionL.Name = "TSSLEstacionL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacionL = this.TSSLEstacionL;
		size = new System.Drawing.Size(65, 20);
		tSSLEstacionL.Size = size;
		this.TSSLEstacionL.Text = "Estación:";
		this.TSSLEstacionL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstacion.AutoSize = false;
		this.TSSLEstacion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacion.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacion.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacion.Name = "TSSLEstacion";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacion = this.TSSLEstacion;
		size = new System.Drawing.Size(30, 20);
		tSSLEstacion.Size = size;
		this.TSSLEstacion.Text = "nn";
		this.TSSLEstacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLServidor.AutoSize = false;
		this.TSSLServidor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLServidor.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLServidor.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLUsuario.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLFecha.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLHora.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLEstado.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(279, 24);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Panel1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu31_Transferencias";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Transferencias de Información]";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionE).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionR).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void FlujoTra_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Transferencias de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Transferencias de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		LeerParametrizacion();
		CBDestino.Text = "Archivo de Texto";
		CBOrigen.Text = "Archivo de Texto";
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

	private void Transferencias_Activated(object sender, EventArgs e)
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
			TSMITransferencias.Enabled = false;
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

	private void BAplicarE_Click(object sender, EventArgs e)
	{
		DateTime value = DTPDesde.Value;
		DateTime value2 = DTPHasta.Value;
		if ((Operators.CompareString(TBDesde.Text, "", TextCompare: false) == 0) & Versioned.IsNumeric(TBHasta.Text) & TBHasta.Visible)
		{
			TBDesde.Text = TBHasta.Text;
		}
		if ((Operators.CompareString(TBHasta.Text, "", TextCompare: false) == 0) & Versioned.IsNumeric(TBDesde.Text))
		{
			TBHasta.Text = TBDesde.Text;
		}
		string text = "";
		string text2 = "";
		string text3 = "";
		text2 = ((Operators.CompareString(numeracion, "manual", TextCompare: false) != 0) ? ncorrel : numeracion);
		if (TBHasta.Visible)
		{
			if ((Operators.CompareString(TBHasta.Text, "", TextCompare: false) == 0) & (Operators.CompareString(TBDesde.Text, "", TextCompare: false) == 0))
			{
				text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			}
			else
			{
				string left = ncorrel;
				if (Operators.CompareString(left, "diario", TextCompare: false) == 0 || Operators.CompareString(left, "gdiario", TextCompare: false) == 0)
				{
					text = "ordenesL." + text2 + ">= " + TBDesde.Text + " AND ordenesL." + text2 + "<= " + TBHasta.Text + " AND ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				}
				else if (Operators.CompareString(left, "mensual", TextCompare: false) == 0 || Operators.CompareString(left, "gmensual", TextCompare: false) == 0)
				{
					text = "ordenesL." + text2 + ">= " + TBDesde.Text + " AND ordenesL." + text2 + "<= " + TBHasta.Text + " AND ordenesL.mm>= " + Conversions.ToString(value.Month) + " AND ordenesL.mm<= " + Conversions.ToString(value2.Month) + " AND ordenesL.aa>= " + Conversions.ToString(value.Year) + " AND ordenesL.aa<= " + Conversions.ToString(value2.Year);
				}
				else if (Operators.CompareString(left, "anual", TextCompare: false) == 0 || Operators.CompareString(left, "ganual", TextCompare: false) == 0)
				{
					text = "ordenesL." + text2 + ">= " + TBDesde.Text + " AND ordenesL." + text2 + "<= " + TBHasta.Text + " AND ordenesL.aa>= " + Conversions.ToString(value.Year) + " AND ordenesL.aa<= " + Conversions.ToString(value2.Year);
				}
				else if (Operators.CompareString(left, "unico", TextCompare: false) == 0 || Operators.CompareString(left, "gunico", TextCompare: false) == 0)
				{
					text = "ordenesL." + text2 + ">= " + TBDesde.Text + " AND ordenesL." + text2 + "<= " + TBHasta.Text + " AND ordenesL." + text2 + "<= " + TBHasta.Text;
				}
			}
		}
		else if (Operators.CompareString(TBDesde.Text, "", TextCompare: false) == 0)
		{
			text = "ordenesL.dd= " + Conversions.ToString(value.Day) + " AND ordenesL.mm= " + Conversions.ToString(value.Month) + " AND ordenesL.aa= " + Conversions.ToString(value.Year);
		}
		else
		{
			string left2 = ncorrel;
			if (Operators.CompareString(left2, "diario", TextCompare: false) == 0 || Operators.CompareString(left2, "gdiario", TextCompare: false) == 0)
			{
				text = "ordenesL." + text2 + "= " + TBDesde.Text + " AND ordenesL.dd= " + Conversions.ToString(value.Day) + " AND ordenesL.mm= " + Conversions.ToString(value.Month) + " AND ordenesL.aa= " + Conversions.ToString(value.Year);
			}
			else if (Operators.CompareString(left2, "mensual", TextCompare: false) == 0 || Operators.CompareString(left2, "gmensual", TextCompare: false) == 0)
			{
				text = "ordenesL." + text2 + "= " + TBDesde.Text + " AND ordenesL.mm= " + Conversions.ToString(value.Month) + " AND ordenesL.aa= " + Conversions.ToString(value.Year);
			}
			else if (Operators.CompareString(left2, "anual", TextCompare: false) == 0 || Operators.CompareString(left2, "ganual", TextCompare: false) == 0)
			{
				text = "ordenesL." + text2 + "= " + TBDesde.Text + " AND ordenesL.aa= " + Conversions.ToString(value.Year);
			}
			else if (Operators.CompareString(left2, "unico", TextCompare: false) == 0 || Operators.CompareString(left2, "gunico", TextCompare: false) == 0)
			{
				text = "ordenesL." + text2 + "= " + TBDesde.Text;
			}
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				string text4 = "";
				while (oleDbDataReader.Read())
				{
					string text5 = oleDbDataReader["tabla"].ToString();
					string value3 = DateTime.Now.Year + Strings.Format(DateTime.Now.Month, "00");
					if (Conversions.ToInteger(text5) > Conversions.ToInteger(value3))
					{
						break;
					}
					if (Operators.CompareString(text4, "", TextCompare: false) != 0)
					{
						text4 += " UNION ";
					}
					if (RBTodosE.Checked)
					{
						text3 = "";
					}
					if (RBElemento1.Checked)
					{
						text3 = " AND ordenesL" + text5 + ".elemento1= '" + Class4.CodigoDe("E1", CBElemento1.Text) + "'";
					}
					text4 = text4 + "SELECT ordenesL" + text5 + ".fecha AS Fecha, ordenesL." + text2 + " AS Orden, pacientesL.nombre AS Paciente, peticionesL" + text5 + ".linea, examenesdefL.compacto AS Prestacion, ordenesL.unico, ordenesL.tabla, ordenesL.idpaciente FROM peticionesL" + text5 + " ";
					text4 = text4 + "INNER JOIN ordenesL ON peticionesL" + text5 + ".unico= ordenesL.unico ";
					text4 = text4 + "INNER JOIN ordenesL" + text5 + " ON peticionesL" + text5 + ".unico= ordenesL" + text5 + ".unico ";
					text4 = text4 + "INNER JOIN examenesdefL ON peticionesL" + text5 + ".examen= examenesdefL.codigo ";
					text4 = text4 + "INNER JOIN pacientesL ON ordenesL" + text5 + ".idpaciente= pacientesL.id ";
					text4 = text4 + "WHERE " + text + text3;
				}
				text4 = text4 + " ORDER BY ordenesL." + text2;
				using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text4, oleDbConnection2);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
				BindingSourceSel.DataSource = dataTable;
				DGVSeleccionE.Columns.Clear();
				DGVSeleccionE.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
				LRegistrosE.Text = BindingSourceSel.Count.ToString();
				CompletarColumnasE();
			}
			else
			{
				DataTable dataSource = new DataTable();
				BindingSourceSel.DataSource = dataSource;
				DGVSeleccionE.Columns.Clear();
				DGVSeleccionE.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
				LRegistrosE.Text = BindingSourceSel.Count.ToString();
			}
		}
		TSPB.Value = 0;
	}

	private void BExportar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = TBUbicacionE.Text;
				if (Operators.CompareString(text, "", TextCompare: false) == 0 || DGVSeleccionE.RowCount == 0)
				{
					return;
				}
				BExportar.Enabled = false;
				TSPB.Value = 0;
				if (Operators.CompareString(Strings.Right(text, 1), "\\", TextCompare: false) != 0)
				{
					text += "\\";
				}
				StreamWriter streamWriter = new StreamWriter(text + "ordenes.txt");
				int num = 0;
				int num2 = DGVSeleccionE.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					TSPB.Value = (int)Math.Round((double)num3 / (double)DGVSeleccionE.RowCount * 100.0);
					int num6 = Conversions.ToInteger(DGVSeleccionE.Rows[num3].Cells[5].Value);
					string text2 = Conversions.ToString(DGVSeleccionE.Rows[num3].Cells[6].Value);
					int num7 = Conversions.ToInteger(DGVSeleccionE.Rows[num3].Cells[3].Value);
					if (num != num6)
					{
						num = num6;
						int num8 = Conversions.ToInteger(DGVSeleccionE.Rows[num3].Cells[7].Value);
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(num8), oleDbConnection);
						using (oleDbConnection)
						{
							oleDbConnection.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								oleDbDataReader.Read();
								string text3 = "Ps:";
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["id"])) ? (text3 + "0~") : (text3 + oleDbDataReader["id"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["cedula"])) ? (text3 + "~") : (text3 + oleDbDataReader["cedula"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["nombre"])) ? (text3 + "~") : (text3 + oleDbDataReader["nombre"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["sexo"])) ? (text3 + "~") : (text3 + oleDbDataReader["sexo"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fnacimiento"])) ? (text3 + "~") : (text3 + oleDbDataReader["fnacimiento"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["edad"])) ? (text3 + "~") : (text3 + oleDbDataReader["edad"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento11"])) ? (text3 + "~") : (text3 + oleDbDataReader["elemento11"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento12"])) ? (text3 + "~") : (text3 + oleDbDataReader["elemento12"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento13"])) ? (text3 + "~") : (text3 + oleDbDataReader["elemento13"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento14"])) ? (text3 + "~") : (text3 + oleDbDataReader["elemento14"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento15"])) ? (text3 + "~") : (text3 + oleDbDataReader["elemento15"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fingreso"])) ? (text3 + "~") : (text3 + oleDbDataReader["fingreso"].ToString() + "~"));
								streamWriter.WriteLine(text3);
							}
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(num6), oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								string text3 = "Os:";
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["diario"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["diario"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["mensual"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["mensual"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["anual"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["anual"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["unico"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["gdiario"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["gdiario"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["gmensual"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["gmensual"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["ganual"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["ganual"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["gunico"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["gunico"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["externo"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["externo"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["manual"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["manual"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["dd"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["dd"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["mm"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["mm"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["aa"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["aa"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["idpaciente"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["idpaciente"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["tabla"])) ? (text3 + "~") : (text3 + oleDbDataReader2["tabla"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["fabsoluta"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["fabsoluta"].ToString() + "~"));
								streamWriter.WriteLine(text3);
							}
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text2 + " WHERE unico= " + Conversions.ToString(num6), oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader3.HasRows)
							{
								oleDbDataReader3.Read();
								string text3 = "Ot:";
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["idpaciente"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["idpaciente"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["fatencion"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["fatencion"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["fh3d"])) ? (text3 + "~") : (text3 + oleDbDataReader3["fh3d"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["fecha"])) ? (text3 + "~") : (text3 + oleDbDataReader3["fecha"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["unico"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento1"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento1"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento5"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento5"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento6"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento6"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento7"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento7"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento8"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento8"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento9"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento9"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento10"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento10"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento16"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento16"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["obs"])) ? (text3 + "~") : (text3 + oleDbDataReader3["obs"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["urgente"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["urgente"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["estado"])) ? (text3 + "~") : (text3 + oleDbDataReader3["estado"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["examenes"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["examenes"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["transmitidos"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["transmitidos"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["validados"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["validados"].ToString() + "~"));
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["indiceweb"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["indiceweb"].ToString() + "~"));
								streamWriter.WriteLine(text3);
							}
						}
					}
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + text2 + " WHERE unico= " + Conversions.ToString(num6) + " AND linea= " + Conversions.ToString(num7), oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
						if (oleDbDataReader4.HasRows)
						{
							oleDbDataReader4.Read();
							string text3 = "Pt:";
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["unico"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["linea"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["linea"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["examen"])) ? (text3 + "~") : (text3 + oleDbDataReader4["examen"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["obs"])) ? (text3 + "~") : (text3 + oleDbDataReader4["obs"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["muestra"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["muestra"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["estado"])) ? (text3 + "~") : (text3 + oleDbDataReader4["estado"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["impreso"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["impreso"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["transmitido"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["transmitido"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["costo"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["costo"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["pago"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["pago"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["forma"])) ? (text3 + "~") : (text3 + oleDbDataReader4["forma"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["prestador"])) ? (text3 + "~") : (text3 + oleDbDataReader4["prestador"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["documento"])) ? (text3 + "~") : (text3 + oleDbDataReader4["documento"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["fpago"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["fpago"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["registro"])) ? (text3 + "~") : (text3 + oleDbDataReader4["registro"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["alterado"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["alterado"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["lineas"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["lineas"].ToString() + "~"));
							int num9 = Conversions.ToInteger(oleDbDataReader4["lineas"]);
							int num10 = 1;
							while (true)
							{
								int num11 = num10;
								num5 = num9;
								if (num11 > num5)
								{
									break;
								}
								text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4[num10 + 16])) ? (text3 + "~") : (text3 + oleDbDataReader4[num10 + 16].ToString() + "~"));
								num10++;
							}
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["etiquetas"])) ? (text3 + "~") : (text3 + oleDbDataReader4["etiquetas"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["condicion"])) ? (text3 + "~") : (text3 + oleDbDataReader4["condicion"].ToString() + "~"));
							streamWriter.WriteLine(text3);
						}
					}
					num3++;
				}
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter.Dispose();
				BExportar.Enabled = true;
				TSPB.Value = 0;
				MessageBox.Show("proceso finalizado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al exportar información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				BExportar.Enabled = true;
				TSPB.Value = 0;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BImportar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = TBUbicacionR.Text;
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					return;
				}
				BImportar.Enabled = false;
				TSPB.Value = 0;
				if (Operators.CompareString(Strings.Right(text, 1), "\\", TextCompare: false) != 0)
				{
					text += "\\";
				}
				StreamReader streamReader = new StreamReader(text + "ordenes.txt");
				string text2 = "ok";
				int num = 0;
				bool flag = false;
				while (!flag)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT bloqueo FROM parametrosgloL", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (!oleDbDataReader.HasRows)
						{
							continue;
						}
						oleDbDataReader.Read();
						if (Conversions.ToInteger(oleDbDataReader["bloqueo"]) == 0)
						{
							flag = true;
						}
						if (Conversions.ToInteger(oleDbDataReader["bloqueo"]) == 1)
						{
							Class4.Pausa(3);
							num++;
						}
						if (num == 3)
						{
							if (MessageBox.Show("la base de datos permanece bloqueada,\rdesbloquearla para poder grabar?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								flag = true;
							}
							else
							{
								num = 0;
							}
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE parametrosgloL SET bloqueo= 1", oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
				string text14 = default;
				string text13 = default;
				string text12 = default;
				string text11 = default;
				string text10 = default;
				string text9 = default;
				string text8 = default;
				string text7 = default;
				string text6 = default;
				string text5 = default;
				string text4 = default;
				int num6 = default;
				string text33 = default;
				string text32 = default;
				string text31 = default;
				string text29 = default;
				string text28 = default;
				string text27 = default;
				string text26 = default;
				string text25 = default;
				string text24 = default;
				string text23 = default;
				string text22 = default;
				string text21 = default;
				string text19 = default;
				string text18 = default;
				int orden = default;
				int aa = default;
				string cmdText = default;
				int mm = default;
				bool flag2 = default;
				int num10 = default;
				string text34 = default;
				string text55 = default;
				string text54 = default;
				string text53 = default;
				string text51 = default;
				string text50 = default;
				string text49 = default;
				string text48 = default;
				string text47 = default;
				string text46 = default;
				string text45 = default;
				string text44 = default;
				string text43 = default;
				string text42 = default;
				string text41 = default;
				string text40 = default;
				string text39 = default;
				string text38 = default;
				string text37 = default;
				string text76 = default;
				string text75 = default;
				string text74 = default;
				string text73 = default;
				string text72 = default;
				string text71 = default;
				string text70 = default;
				string text69 = default;
				string text68 = default;
				string text67 = default;
				string text66 = default;
				string text65 = default;
				string text64 = default;
				string text63 = default;
				string text62 = default;
				string text61 = default;
				string text60 = default;
				string text59 = default;
				while (text2.Length > 1)
				{
					text2 = streamReader.ReadLine();
					if (text2 == null)
					{
						break;
					}
					if (Operators.CompareString(Strings.Left(text2, 3), "Ps:", TextCompare: false) == 0)
					{
						int num2 = 1;
						string text3 = "";
						int length = text2.Length;
						int num3 = 1;
						while (true)
						{
							int num4 = num3;
							int num5 = length;
							if (num4 > num5)
							{
								break;
							}
							if (Operators.CompareString(Strings.Mid(text2, num3, 1), "~", TextCompare: false) == 0)
							{
								switch (num2)
								{
								case 1:
								{
									string text15 = text3;
									break;
								}
								case 2:
									text14 = text3;
									break;
								case 3:
									text13 = text3;
									break;
								case 4:
									text12 = text3;
									break;
								case 5:
									text11 = text3;
									break;
								case 6:
									text10 = text3;
									break;
								case 7:
									text9 = text3;
									break;
								case 8:
									text8 = text3;
									break;
								case 9:
									text7 = text3;
									break;
								case 10:
									text6 = text3;
									break;
								case 11:
									text5 = text3;
									break;
								case 12:
									text4 = text3;
									break;
								}
								num2++;
								text3 = "";
							}
							else
							{
								text3 += Strings.Mid(text2, num3, 1);
							}
							num3++;
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM pacientesL WHERE cedula= '" + text14 + "' AND nombre= '" + text13 + "'", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								num6 = SiguienteCorrelativo("paciente");
								string text16 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) VALUES (";
								text16 = text16 + Conversions.ToString(num6) + ", '" + text14 + "', '" + text13 + "', '" + text12 + "', '" + text11 + "', '" + text10 + "', '" + text9 + "', '" + text8 + "', '" + text7 + "', '" + text6 + "', '" + text5 + "', '" + text4 + "')";
								OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand4 = new OleDbCommand(text16, oleDbConnection4);
								oleDbConnection4.Open();
								object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
								oleDbConnection4.Close();
							}
							else
							{
								oleDbDataReader2.Read();
								num6 = Conversions.ToInteger(oleDbDataReader2["id"]);
							}
						}
					}
					if (Operators.CompareString(Strings.Left(text2, 3), "Os:", TextCompare: false) == 0)
					{
						int num7 = 1;
						string text17 = "";
						int length2 = text2.Length;
						int num8 = 4;
						while (true)
						{
							int num9 = num8;
							int num5 = length2;
							if (num9 > num5)
							{
								break;
							}
							if (Operators.CompareString(Strings.Mid(text2, num8, 1), "~", TextCompare: false) == 0)
							{
								switch (num7)
								{
								case 1:
									text33 = text17;
									break;
								case 2:
									text32 = text17;
									break;
								case 3:
									text31 = text17;
									break;
								case 4:
								{
									string text30 = text17;
									break;
								}
								case 5:
									text29 = text17;
									break;
								case 6:
									text28 = text17;
									break;
								case 7:
									text27 = text17;
									break;
								case 8:
									text26 = text17;
									break;
								case 9:
									text25 = text17;
									break;
								case 10:
									text24 = text17;
									break;
								case 11:
									text23 = text17;
									break;
								case 12:
									text22 = text17;
									break;
								case 13:
									text21 = text17;
									break;
								case 14:
								{
									string text20 = text17;
									break;
								}
								case 15:
									text19 = text17;
									break;
								case 16:
									text18 = text17;
									break;
								}
								num7++;
								text17 = "";
							}
							else
							{
								text17 += Strings.Mid(text2, num8, 1);
							}
							num8++;
						}
						string left = ncorrel;
						if (Operators.CompareString(left, "ganual", TextCompare: false) == 0)
						{
							orden = Conversions.ToInteger(text27);
							aa = Conversions.ToInteger(text21);
							cmdText = "SELECT * FROM ordenesL WHERE ganual= " + text27 + " AND aa= " + text21;
						}
						else if (Operators.CompareString(left, "gmensual", TextCompare: false) == 0)
						{
							orden = Conversions.ToInteger(text28);
							mm = Conversions.ToInteger(text22);
							aa = Conversions.ToInteger(text21);
							cmdText = "SELECT * FROM ordenesL WHERE gmensual= " + text28 + " AND mm= " + text22 + " AND aa= " + text21;
						}
						OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText, oleDbConnection5);
						using (oleDbConnection5)
						{
							oleDbConnection5.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
							if (!oleDbDataReader3.HasRows)
							{
								flag2 = true;
								num10 = SiguienteCorrelativo("unico");
								text34 = text19;
								string text35 = "INSERT INTO ordenesL (diario, mensual, anual, unico, gdiario, gmensual, ganual, gunico, externo, manual, aa, mm, dd, idpaciente, tabla, fabsoluta) VALUES (";
								text35 = text35 + text33 + ", " + text32 + ", " + text31 + ", " + Conversions.ToString(num10) + ", " + text29 + ", " + text28 + ", " + text27 + ", " + text26 + ", " + text25 + ", " + text24 + ", " + text21 + ", " + text22 + ", " + text23 + ", " + Conversions.ToString(num6) + ", '" + text19 + "', " + text18 + ")";
								OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand6 = new OleDbCommand(text35, oleDbConnection6);
								oleDbConnection6.Open();
								object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
								oleDbConnection6.Close();
							}
							else
							{
								flag2 = false;
							}
						}
					}
					if (Operators.CompareString(Strings.Left(text2, 3), "Ot:", TextCompare: false) == 0)
					{
						int num11 = 1;
						string text36 = "";
						int length3 = text2.Length;
						int num12 = 1;
						while (true)
						{
							int num13 = num12;
							int num5 = length3;
							if (num13 > num5)
							{
								break;
							}
							if (Operators.CompareString(Strings.Mid(text2, num12, 1), "~", TextCompare: false) == 0)
							{
								switch (num11)
								{
								case 1:
								{
									string text56 = text36;
									break;
								}
								case 2:
									text55 = text36;
									break;
								case 3:
									text54 = text36;
									break;
								case 4:
									text53 = text36;
									break;
								case 5:
								{
									string text52 = text36;
									break;
								}
								case 6:
									text51 = text36;
									break;
								case 7:
									text50 = text36;
									break;
								case 8:
									text49 = text36;
									break;
								case 9:
									text48 = text36;
									break;
								case 10:
									text47 = text36;
									break;
								case 11:
									text46 = text36;
									break;
								case 12:
									text45 = text36;
									break;
								case 13:
									text44 = text36;
									break;
								case 14:
									text43 = text36;
									break;
								case 15:
									text42 = text36;
									break;
								case 16:
									text41 = text36;
									break;
								case 17:
									text40 = text36;
									break;
								case 18:
									text39 = text36;
									break;
								case 19:
									text38 = text36;
									break;
								case 20:
									text37 = text36;
									break;
								}
								num11++;
								text36 = "";
							}
							else
							{
								text36 += Strings.Mid(text2, num12, 1);
							}
							num12++;
						}
						if (flag2)
						{
							string text57 = "INSERT INTO ordenesL" + text34 + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, obs, urgente, estado, examenes, transmitidos, validados, indiceweb) VALUES (";
							text57 = text57 + Conversions.ToString(num6) + ", " + text55 + ", '" + text54 + "', '" + text53 + "', " + Conversions.ToString(num10) + ", '" + text51 + "', '" + text50 + "', '" + text49 + "', '" + text48 + "', '" + text47 + "', '" + text46 + "', '" + text45 + "', '" + text44 + "', '" + text43 + "', " + text42 + ", '" + text41 + "', " + text40 + ", " + text39 + ", " + text38 + ", " + text37 + ")";
							OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand7 = new OleDbCommand(text57, oleDbConnection7);
							oleDbConnection7.Open();
							object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
							oleDbConnection7.Close();
							FijarSgteCorrelativo(ncorrel, orden, 0, mm, aa, text51);
						}
					}
					if (Operators.CompareString(Strings.Left(text2, 3), "Pt:", TextCompare: false) != 0)
					{
						continue;
					}
					string[] array = new string[51];
					int num14 = 1;
					string text58 = "";
					int length4 = text2.Length;
					int num15 = 1;
					while (true)
					{
						int num16 = num15;
						int num5 = length4;
						if (num16 > num5)
						{
							break;
						}
						if (Operators.CompareString(Strings.Mid(text2, num15, 1), "~", TextCompare: false) == 0)
						{
							switch (num14)
							{
							case 1:
							{
								string text77 = text58;
								break;
							}
							case 2:
								text76 = text58;
								break;
							case 3:
								text75 = text58;
								break;
							case 4:
								text74 = text58;
								break;
							case 5:
								text73 = text58;
								break;
							case 6:
								text72 = text58;
								break;
							case 7:
								text71 = text58;
								break;
							case 8:
								text70 = text58;
								break;
							case 9:
								text69 = text58;
								break;
							case 10:
								text68 = text58;
								break;
							case 11:
								text67 = text58;
								break;
							case 12:
								text66 = text58;
								break;
							case 13:
								text65 = text58;
								break;
							case 14:
								text64 = text58;
								break;
							case 15:
								text63 = text58;
								break;
							case 16:
								text62 = text58;
								break;
							case 17:
								text61 = text58;
								break;
							case 18:
								array[1] = text58;
								break;
							case 19:
								array[2] = text58;
								break;
							case 20:
								array[3] = text58;
								break;
							case 21:
								array[4] = text58;
								break;
							case 22:
								array[5] = text58;
								break;
							case 23:
								array[6] = text58;
								break;
							case 24:
								array[7] = text58;
								break;
							case 25:
								array[8] = text58;
								break;
							case 26:
								array[9] = text58;
								break;
							case 27:
								array[10] = text58;
								break;
							case 28:
								array[11] = text58;
								break;
							case 29:
								array[12] = text58;
								break;
							case 30:
								array[13] = text58;
								break;
							case 31:
								array[14] = text58;
								break;
							case 32:
								array[15] = text58;
								break;
							case 33:
								array[16] = text58;
								break;
							case 34:
								array[17] = text58;
								break;
							case 35:
								array[18] = text58;
								break;
							case 36:
								array[19] = text58;
								break;
							case 37:
								array[20] = text58;
								break;
							case 38:
								array[21] = text58;
								break;
							case 39:
								array[22] = text58;
								break;
							case 40:
								array[23] = text58;
								break;
							case 41:
								array[24] = text58;
								break;
							case 42:
								array[25] = text58;
								break;
							case 43:
								array[26] = text58;
								break;
							case 44:
								array[27] = text58;
								break;
							case 45:
								array[28] = text58;
								break;
							case 46:
								array[29] = text58;
								break;
							case 47:
								array[30] = text58;
								break;
							case 48:
								array[31] = text58;
								break;
							case 49:
								array[32] = text58;
								break;
							case 50:
								array[33] = text58;
								break;
							case 51:
								array[34] = text58;
								break;
							case 52:
								array[35] = text58;
								break;
							case 53:
								array[36] = text58;
								break;
							case 54:
								array[37] = text58;
								break;
							case 55:
								array[38] = text58;
								break;
							case 56:
								array[39] = text58;
								break;
							case 57:
								array[40] = text58;
								break;
							case 58:
								array[41] = text58;
								break;
							case 59:
								array[42] = text58;
								break;
							case 60:
								array[43] = text58;
								break;
							case 61:
								array[44] = text58;
								break;
							case 62:
								array[45] = text58;
								break;
							case 63:
								array[46] = text58;
								break;
							case 64:
								array[47] = text58;
								break;
							case 65:
								array[48] = text58;
								break;
							case 66:
								array[49] = text58;
								break;
							case 67:
								array[50] = text58;
								break;
							case 68:
								text60 = text58;
								break;
							case 69:
								text59 = text58;
								break;
							}
							num14++;
							text58 = "";
						}
						else
						{
							text58 += Strings.Mid(text2, num15, 1);
						}
						num15++;
					}
					if (!flag2)
					{
						continue;
					}
					string text78 = "INSERT INTO peticionesL" + text34 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, lineas";
					string text79 = "VALUES (" + Conversions.ToString(num10) + ", " + text76 + ", '" + text75 + "', '" + text74 + "', '" + text73 + "', '" + text72 + "', " + text71 + ", " + text70 + ", " + text69 + ", " + text68 + ", '" + text67 + "', '" + text66 + "', '" + text65 + "', '" + text64 + "', '" + text63 + "', " + text62 + ", " + text61;
					int num17 = Conversions.ToInteger(text61);
					int num18 = 1;
					while (true)
					{
						int num19 = num18;
						int num5 = num17;
						if (num19 > num5)
						{
							break;
						}
						text78 = text78 + ", resultado" + num18;
						text79 = text79 + ", '" + array[num18] + "'";
						num18++;
					}
					text78 += ", etiquetas, condicion) ";
					text79 = text79 + ", '" + text60 + "', '" + text59 + "')";
					OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand8 = new OleDbCommand(text78 + text79, oleDbConnection8);
					oleDbConnection8.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
					oleDbConnection8.Close();
				}
				OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand9 = new OleDbCommand("UPDATE parametrosgloL SET bloqueo= 0", oleDbConnection9);
				oleDbConnection9.Open();
				object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand9.ExecuteScalar());
				oleDbConnection9.Close();
				BImportar.Enabled = true;
				TSPB.Value = 0;
				MessageBox.Show("proceso finalizado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al importar información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				BImportar.Enabled = true;
				TSPB.Value = 0;
				OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand10 = new OleDbCommand("UPDATE parametrosgloL SET bloqueo= 0", oleDbConnection10);
				oleDbConnection10.Open();
				object objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
				oleDbConnection10.Close();
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BRutaE_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog folderBrowserDialog = FolderBrowserDialog;
			folderBrowserDialog.Reset();
			folderBrowserDialog.ShowNewFolderButton = false;
			folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
			DialogResult dialogResult = folderBrowserDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				TBUbicacionE.Text = folderBrowserDialog.SelectedPath;
			}
			folderBrowserDialog.Dispose();
			folderBrowserDialog = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BRutaR_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog folderBrowserDialog = FolderBrowserDialog;
			folderBrowserDialog.Reset();
			folderBrowserDialog.ShowNewFolderButton = false;
			folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
			DialogResult dialogResult = folderBrowserDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				TBUbicacionR.Text = folderBrowserDialog.SelectedPath;
			}
			folderBrowserDialog.Dispose();
			folderBrowserDialog = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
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

	public void CompletarColumnasE()
	{
		DataGridView dGVSeleccionE = DGVSeleccionE;
		dGVSeleccionE.Columns[0].Width = 80;
		dGVSeleccionE.Columns[1].Width = 60;
		dGVSeleccionE.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		dGVSeleccionE.Columns[2].Width = 158;
		dGVSeleccionE.Columns[3].Visible = false;
		dGVSeleccionE.Columns[4].Width = 170;
		dGVSeleccionE.Columns[5].Visible = false;
		dGVSeleccionE.Columns[6].Visible = false;
		dGVSeleccionE.Columns[7].Visible = false;
		dGVSeleccionE.Columns.Add(" ", " ");
		dGVSeleccionE.Columns[8].Width = 16;
		dGVSeleccionE.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVSeleccionE = null;
	}

	public void FijarSgteCorrelativo(string tipo, int orden, int dd = 0, int mm = 0, int aa = 0, string codigo = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "";
		if (Operators.CompareString(tipo, "diario", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
		}
		if (Operators.CompareString(tipo, "mensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
		}
		if (Operators.CompareString(tipo, "anual", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
		}
		if (Operators.CompareString(tipo, "unico", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'U'";
		}
		if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "gmensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "ganual", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
		}
		if (Operators.CompareString(tipo, "gunico", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = checked(Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1);
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		string cmdText2 = "";
		if (num == 0)
		{
			if (Operators.CompareString(tipo, "diario", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('D', " + Conversions.ToString(orden) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
			}
			if (Operators.CompareString(tipo, "mensual", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('M', " + Conversions.ToString(orden) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
			}
			if (Operators.CompareString(tipo, "anual", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('A', " + Conversions.ToString(orden) + ", 0, 0, " + Conversions.ToString(aa) + ", '')";
			}
			if (Operators.CompareString(tipo, "unico", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('U', " + Conversions.ToString(orden) + ", 0, 0, 0, '')";
			}
			if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GD', " + Conversions.ToString(orden) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
			}
			if (Operators.CompareString(tipo, "gmensual", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GM', " + Conversions.ToString(orden) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
			}
			if (Operators.CompareString(tipo, "ganual", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GA', " + Conversions.ToString(orden) + ", 0, 0, " + Conversions.ToString(aa) + ", '" + codigo + "')";
			}
			if (Operators.CompareString(tipo, "gunico", TextCompare: false) == 0)
			{
				cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GU', " + Conversions.ToString(orden) + ", 0, 0, 0, '" + codigo + "')";
			}
		}
		else
		{
			if (Operators.CompareString(tipo, "diario", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			}
			if (Operators.CompareString(tipo, "mensual", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			}
			if (Operators.CompareString(tipo, "anual", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
			}
			if (Operators.CompareString(tipo, "unico", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'U'";
			}
			if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			}
			if (Operators.CompareString(tipo, "gmensual", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			}
			if (Operators.CompareString(tipo, "ganual", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			}
			if (Operators.CompareString(tipo, "gunico", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(orden) + " WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
			}
		}
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
	}

	public void Exportar0()
	{
		string text = TBUbicacionE.Text;
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || DGVSeleccionE.RowCount == 0)
		{
			return;
		}
		BExportar.Enabled = false;
		TSPB.Value = 0;
		if (Operators.CompareString(Strings.Right(text, 1), "\\", TextCompare: false) != 0)
		{
			text += "\\";
		}
		StreamWriter streamWriter = new StreamWriter(text + "resumen.txt");
		StreamWriter streamWriter2 = new StreamWriter(text + "ordenes.txt");
		StreamWriter streamWriter3 = new StreamWriter(text + "peticiones.txt");
		StreamWriter streamWriter4 = new StreamWriter(text + "pacientes.txt");
		int num = 0;
		checked
		{
			int num2 = DGVSeleccionE.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				TSPB.Value = (int)Math.Round((double)num3 / (double)DGVSeleccionE.RowCount * 100.0);
				int num6 = Conversions.ToInteger(DGVSeleccionE.Rows[num3].Cells[5].Value);
				string text2 = Conversions.ToString(DGVSeleccionE.Rows[num3].Cells[6].Value);
				if (num != num6)
				{
					num = num6;
					int num7 = Conversions.ToInteger(DGVSeleccionE.Rows[num3].Cells[7].Value);
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(num6), oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							string text3 = "";
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["diario"])) ? (text3 + "0~") : (text3 + oleDbDataReader["diario"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["mensual"])) ? (text3 + "0~") : (text3 + oleDbDataReader["mensual"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["anual"])) ? (text3 + "0~") : (text3 + oleDbDataReader["anual"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader["unico"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["gdiario"])) ? (text3 + "0~") : (text3 + oleDbDataReader["gdiario"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["gmensual"])) ? (text3 + "0~") : (text3 + oleDbDataReader["gmensual"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["ganual"])) ? (text3 + "0~") : (text3 + oleDbDataReader["ganual"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["gunico"])) ? (text3 + "0~") : (text3 + oleDbDataReader["gunico"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["externo"])) ? (text3 + "0~") : (text3 + oleDbDataReader["externo"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["manual"])) ? (text3 + "0~") : (text3 + oleDbDataReader["manual"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["dd"])) ? (text3 + "0~") : (text3 + oleDbDataReader["dd"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["mm"])) ? (text3 + "0~") : (text3 + oleDbDataReader["mm"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["aa"])) ? (text3 + "0~") : (text3 + oleDbDataReader["aa"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["idpaciente"])) ? (text3 + "0~") : (text3 + oleDbDataReader["idpaciente"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["tabla"])) ? (text3 + "~") : (text3 + oleDbDataReader["tabla"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fabsoluta"])) ? (text3 + "0~") : (text3 + oleDbDataReader["fabsoluta"].ToString() + "~"));
							streamWriter.WriteLine(text3);
						}
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + text2 + " WHERE unico= " + Conversions.ToString(num6), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							string text3 = "";
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["idpaciente"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["idpaciente"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["fatencion"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["fatencion"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["fh3d"])) ? (text3 + "~") : (text3 + oleDbDataReader2["fh3d"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["fecha"])) ? (text3 + "~") : (text3 + oleDbDataReader2["fecha"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["unico"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento1"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento1"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento5"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento5"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento6"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento6"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento7"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento7"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento8"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento8"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento9"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento9"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["elemento10"])) ? (text3 + "~") : (text3 + oleDbDataReader2["elemento10"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["obs"])) ? (text3 + "~") : (text3 + oleDbDataReader2["obs"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["urgente"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["urgente"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["estado"])) ? (text3 + "~") : (text3 + oleDbDataReader2["estado"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["examenes"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["examenes"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["transmitidos"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["transmitidos"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["validados"])) ? (text3 + "0~") : (text3 + oleDbDataReader2["validados"].ToString() + "~"));
							streamWriter2.WriteLine(text3);
						}
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(num7), oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							oleDbDataReader3.Read();
							string text3 = "";
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["id"])) ? (text3 + "0~") : (text3 + oleDbDataReader3["id"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["cedula"])) ? (text3 + "~") : (text3 + oleDbDataReader3["cedula"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["nombre"])) ? (text3 + "~") : (text3 + oleDbDataReader3["nombre"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["sexo"])) ? (text3 + "~") : (text3 + oleDbDataReader3["sexo"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["fnacimiento"])) ? (text3 + "~") : (text3 + oleDbDataReader3["fnacimiento"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["edad"])) ? (text3 + "~") : (text3 + oleDbDataReader3["edad"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento11"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento11"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento12"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento12"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento13"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento13"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento14"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento14"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["elemento15"])) ? (text3 + "~") : (text3 + oleDbDataReader3["elemento15"].ToString() + "~"));
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["fingreso"])) ? (text3 + "~") : (text3 + oleDbDataReader3["fingreso"].ToString() + "~"));
							streamWriter4.WriteLine(text3);
						}
					}
				}
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + text2 + " WHERE unico= " + Conversions.ToString(num6), oleDbConnection4);
				using (oleDbConnection4)
				{
					oleDbConnection4.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
					if (oleDbDataReader4.HasRows)
					{
						oleDbDataReader4.Read();
						string text3 = "";
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["unico"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["unico"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["linea"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["linea"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["examen"])) ? (text3 + "~") : (text3 + oleDbDataReader4["examen"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["obs"])) ? (text3 + "~") : (text3 + oleDbDataReader4["obs"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["muestra"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["muestra"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["estado"])) ? (text3 + "~") : (text3 + oleDbDataReader4["estado"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["impreso"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["impreso"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["transmitido"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["transmitido"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["costo"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["costo"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["pago"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["pago"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["forma"])) ? (text3 + "~") : (text3 + oleDbDataReader4["forma"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["prestador"])) ? (text3 + "~") : (text3 + oleDbDataReader4["prestador"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["documento"])) ? (text3 + "~") : (text3 + oleDbDataReader4["documento"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["fpago"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["fpago"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["registro"])) ? (text3 + "~") : (text3 + oleDbDataReader4["registro"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["alterado"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["alterado"].ToString() + "~"));
						text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["lineas"])) ? (text3 + "0~") : (text3 + oleDbDataReader4["lineas"].ToString() + "~"));
						int num8 = Conversions.ToInteger(oleDbDataReader4["lineas"]);
						int num9 = 1;
						while (true)
						{
							int num10 = num9;
							num5 = num8;
							if (num10 > num5)
							{
								break;
							}
							text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4[num9 + 16])) ? (text3 + "~") : (text3 + oleDbDataReader4[num9 + 16].ToString() + "~"));
							num9++;
						}
						streamWriter3.WriteLine(text3);
					}
				}
				num3++;
			}
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			streamWriter2.Flush();
			streamWriter2.Close();
			streamWriter2.Dispose();
			streamWriter3.Flush();
			streamWriter3.Close();
			streamWriter3.Dispose();
			streamWriter4.Flush();
			streamWriter4.Close();
			streamWriter4.Dispose();
			BExportar.Enabled = true;
			TSPB.Value = 0;
			MessageBox.Show("proceso finalizado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public void Importar0()
	{
		string text = TBUbicacionR.Text;
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			return;
		}
		BImportar.Enabled = false;
		TSPB.Value = 0;
		if (Operators.CompareString(Strings.Right(text, 1), "\\", TextCompare: false) != 0)
		{
			text += "\\";
		}
		StreamReader streamReader = new StreamReader(text + "resumen.txt");
		string text2 = "ok";
		checked
		{
			string text19 = default;
			string text18 = default;
			string text17 = default;
			string text16 = default;
			string text15 = default;
			string text14 = default;
			string text13 = default;
			string text12 = default;
			string text11 = default;
			string text10 = default;
			string text9 = default;
			string text8 = default;
			string text7 = default;
			string text6 = default;
			string text5 = default;
			string text4 = default;
			while (text2.Length > 1)
			{
				text2 = streamReader.ReadLine();
				if (text2 == null)
				{
					break;
				}
				int num = 1;
				string text3 = "";
				int length = text2.Length;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = length;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(text2, num2, 1), "~", TextCompare: false) == 0)
					{
						switch (num)
						{
						case 1:
							text19 = text3;
							break;
						case 2:
							text18 = text3;
							break;
						case 3:
							text17 = text3;
							break;
						case 4:
							text16 = text3;
							break;
						case 5:
							text15 = text3;
							break;
						case 6:
							text14 = text3;
							break;
						case 7:
							text13 = text3;
							break;
						case 8:
							text12 = text3;
							break;
						case 9:
							text11 = text3;
							break;
						case 10:
							text10 = text3;
							break;
						case 11:
							text9 = text3;
							break;
						case 12:
							text8 = text3;
							break;
						case 13:
							text7 = text3;
							break;
						case 14:
							text6 = text3;
							break;
						case 15:
							text5 = text3;
							break;
						case 16:
							text4 = text3;
							break;
						}
						num++;
						text3 = "";
					}
					else
					{
						text3 += Strings.Mid(text2, num2, 1);
					}
					num2++;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + text16, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						string text20 = "INSERT INTO ordenesL (diario, mensual, anual, unico, gdiario, gmensual, ganual, gunico, externo, manual, aa, mm, dd, idpaciente, tabla, fabsoluta) VALUES (";
						text20 = text20 + text19 + ", " + text18 + ", " + text17 + ", " + text16 + ", " + text15 + ", " + text14 + ", " + text13 + ", " + text12 + ", " + text11 + ", " + text10 + ", " + text7 + ", " + text8 + ", " + text9 + ", " + text6 + ", '" + text5 + "', " + text4 + ")";
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand(text20, oleDbConnection2);
						oleDbConnection2.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
					}
				}
			}
			streamReader = new StreamReader(text + "ordenes.txt");
			text2 = "ok";
			string text39 = default;
			string text38 = default;
			string text37 = default;
			string text36 = default;
			string text35 = default;
			string text34 = default;
			string text33 = default;
			string text32 = default;
			string text31 = default;
			string text30 = default;
			string text29 = default;
			string text28 = default;
			string text27 = default;
			string text26 = default;
			string text25 = default;
			string text24 = default;
			string text23 = default;
			string text22 = default;
			while (text2.Length > 1)
			{
				text2 = streamReader.ReadLine();
				if (text2 == null)
				{
					break;
				}
				int num5 = 1;
				string text21 = "";
				int length2 = text2.Length;
				int num6 = 1;
				while (true)
				{
					int num7 = num6;
					int num4 = length2;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(text2, num6, 1), "~", TextCompare: false) == 0)
					{
						switch (num5)
						{
						case 1:
							text39 = text21;
							break;
						case 2:
							text38 = text21;
							break;
						case 3:
							text37 = text21;
							break;
						case 4:
							text36 = text21;
							break;
						case 5:
							text35 = text21;
							break;
						case 6:
							text34 = text21;
							break;
						case 7:
							text33 = text21;
							break;
						case 8:
							text32 = text21;
							break;
						case 9:
							text31 = text21;
							break;
						case 10:
							text30 = text21;
							break;
						case 11:
							text29 = text21;
							break;
						case 12:
							text28 = text21;
							break;
						case 13:
							text27 = text21;
							break;
						case 14:
							text26 = text21;
							break;
						case 15:
							text25 = text21;
							break;
						case 16:
							text24 = text21;
							break;
						case 17:
							text23 = text21;
							break;
						case 18:
							text22 = text21;
							break;
						}
						num5++;
						text21 = "";
					}
					else
					{
						text21 += Strings.Mid(text2, num6, 1);
					}
					num6++;
				}
				string text40 = DeterminarTabla(Conversions.ToInteger(text35));
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text40 + " WHERE unico= " + text35, oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						string text41 = "INSERT INTO ordenesL" + text40 + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, obs, urgente, estado, examenes, transmitidos, validados) VALUES (";
						text41 = text41 + text39 + ", " + text38 + ", '" + text37 + "', '" + text36 + "', " + text35 + ", '" + text34 + "', '" + text33 + "', '" + text32 + "', '" + text31 + "', '" + text30 + "', '" + text29 + "', '" + text28 + "', '" + text27 + "', " + text26 + ", '" + text25 + "', " + text24 + ", " + text23 + ", " + text22 + ")";
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand4 = new OleDbCommand(text41, oleDbConnection4);
						oleDbConnection4.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						oleDbConnection4.Close();
					}
				}
			}
			streamReader = new StreamReader(text + "peticiones.txt");
			text2 = "ok";
			string text59 = default;
			string text58 = default;
			string text57 = default;
			string text56 = default;
			string text55 = default;
			string text54 = default;
			string text53 = default;
			string text52 = default;
			string text51 = default;
			string text50 = default;
			string text49 = default;
			string text48 = default;
			string text47 = default;
			string text46 = default;
			string text45 = default;
			string text44 = default;
			string text43 = default;
			while (text2.Length > 1)
			{
				text2 = streamReader.ReadLine();
				if (text2 == null)
				{
					break;
				}
				string[] array = new string[51];
				int num8 = 1;
				string text42 = "";
				int length3 = text2.Length;
				int num9 = 1;
				while (true)
				{
					int num10 = num9;
					int num4 = length3;
					if (num10 > num4)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(text2, num9, 1), "~", TextCompare: false) == 0)
					{
						switch (num8)
						{
						case 1:
							text59 = text42;
							break;
						case 2:
							text58 = text42;
							break;
						case 3:
							text57 = text42;
							break;
						case 4:
							text56 = text42;
							break;
						case 5:
							text55 = text42;
							break;
						case 6:
							text54 = text42;
							break;
						case 7:
							text53 = text42;
							break;
						case 8:
							text52 = text42;
							break;
						case 9:
							text51 = text42;
							break;
						case 10:
							text50 = text42;
							break;
						case 11:
							text49 = text42;
							break;
						case 12:
							text48 = text42;
							break;
						case 13:
							text47 = text42;
							break;
						case 14:
							text46 = text42;
							break;
						case 15:
							text45 = text42;
							break;
						case 16:
							text44 = text42;
							break;
						case 17:
							text43 = text42;
							break;
						case 18:
							array[1] = text42;
							break;
						case 19:
							array[2] = text42;
							break;
						case 20:
							array[3] = text42;
							break;
						case 21:
							array[4] = text42;
							break;
						case 22:
							array[5] = text42;
							break;
						case 23:
							array[6] = text42;
							break;
						case 24:
							array[7] = text42;
							break;
						case 25:
							array[8] = text42;
							break;
						case 26:
							array[9] = text42;
							break;
						case 27:
							array[10] = text42;
							break;
						case 28:
							array[11] = text42;
							break;
						case 29:
							array[12] = text42;
							break;
						case 30:
							array[13] = text42;
							break;
						case 31:
							array[14] = text42;
							break;
						case 32:
							array[15] = text42;
							break;
						case 33:
							array[16] = text42;
							break;
						case 34:
							array[17] = text42;
							break;
						case 35:
							array[18] = text42;
							break;
						case 36:
							array[19] = text42;
							break;
						case 37:
							array[20] = text42;
							break;
						case 38:
							array[21] = text42;
							break;
						case 39:
							array[22] = text42;
							break;
						case 40:
							array[23] = text42;
							break;
						case 41:
							array[24] = text42;
							break;
						case 42:
							array[25] = text42;
							break;
						case 43:
							array[26] = text42;
							break;
						case 44:
							array[27] = text42;
							break;
						case 45:
							array[28] = text42;
							break;
						case 46:
							array[29] = text42;
							break;
						case 47:
							array[30] = text42;
							break;
						case 48:
							array[31] = text42;
							break;
						case 49:
							array[32] = text42;
							break;
						case 50:
							array[33] = text42;
							break;
						case 51:
							array[34] = text42;
							break;
						case 52:
							array[35] = text42;
							break;
						case 53:
							array[36] = text42;
							break;
						case 54:
							array[37] = text42;
							break;
						case 55:
							array[38] = text42;
							break;
						case 56:
							array[39] = text42;
							break;
						case 57:
							array[40] = text42;
							break;
						case 58:
							array[41] = text42;
							break;
						case 59:
							array[42] = text42;
							break;
						case 60:
							array[43] = text42;
							break;
						case 61:
							array[44] = text42;
							break;
						case 62:
							array[45] = text42;
							break;
						case 63:
							array[46] = text42;
							break;
						case 64:
							array[47] = text42;
							break;
						case 65:
							array[48] = text42;
							break;
						case 66:
							array[49] = text42;
							break;
						case 67:
							array[50] = text42;
							break;
						}
						num8++;
						text42 = "";
					}
					else
					{
						text42 += Strings.Mid(text2, num9, 1);
					}
					num9++;
				}
				string text60 = DeterminarTabla(Conversions.ToInteger(text59));
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM peticionesL" + text60 + " WHERE unico= " + text59, oleDbConnection5);
				using (oleDbConnection5)
				{
					oleDbConnection5.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						continue;
					}
					string text61 = "INSERT INTO peticionesL" + text60 + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, lineas";
					string text62 = "VALUES (" + text59 + ", " + text58 + ", '" + text57 + "', '" + text56 + "', '" + text55 + "', '" + text54 + "', " + text53 + ", " + text52 + ", " + text51 + ", " + text50 + ", '" + text49 + "', '" + text48 + "', '" + text47 + "', '" + text46 + "', '" + text45 + "', " + text44 + ", " + text43;
					int num11 = Conversions.ToInteger(text43);
					int num12 = 1;
					while (true)
					{
						int num13 = num12;
						int num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						text61 = text61 + ", resultado" + num12;
						text62 = text62 + ", '" + array[num12] + "'";
						num12++;
					}
					text61 += ") ";
					text62 += ")";
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand6 = new OleDbCommand(text61 + text62, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
			}
			streamReader = new StreamReader(text + "pacientes.txt");
			text2 = "ok";
			string text75 = default;
			string text74 = default;
			string text73 = default;
			string text72 = default;
			string text71 = default;
			string text70 = default;
			string text69 = default;
			string text68 = default;
			string text67 = default;
			string text66 = default;
			string text65 = default;
			string text64 = default;
			while (text2.Length > 1)
			{
				text2 = streamReader.ReadLine();
				if (text2 == null)
				{
					break;
				}
				int num14 = 1;
				string text63 = "";
				int length4 = text2.Length;
				int num15 = 1;
				while (true)
				{
					int num16 = num15;
					int num4 = length4;
					if (num16 > num4)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(text2, num15, 1), "~", TextCompare: false) == 0)
					{
						switch (num14)
						{
						case 1:
							text75 = text63;
							break;
						case 2:
							text74 = text63;
							break;
						case 3:
							text73 = text63;
							break;
						case 4:
							text72 = text63;
							break;
						case 5:
							text71 = text63;
							break;
						case 6:
							text70 = text63;
							break;
						case 7:
							text69 = text63;
							break;
						case 8:
							text68 = text63;
							break;
						case 9:
							text67 = text63;
							break;
						case 10:
							text66 = text63;
							break;
						case 11:
							text65 = text63;
							break;
						case 12:
							text64 = text63;
							break;
						}
						num14++;
						text63 = "";
					}
					else
					{
						text63 += Strings.Mid(text2, num15, 1);
					}
					num15++;
				}
				OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + text75, oleDbConnection7);
				using (oleDbConnection7)
				{
					oleDbConnection7.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand7.ExecuteReader();
					if (!oleDbDataReader4.HasRows)
					{
						string text76 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) VALUES (";
						text76 = text76 + text75 + ", '" + text74 + "', '" + text73 + "', '" + text72 + "', '" + text71 + "', '" + text70 + "', '" + text69 + "', '" + text68 + "', '" + text67 + "', '" + text66 + "', '" + text65 + "', '" + text64 + "')";
						OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand8 = new OleDbCommand(text76, oleDbConnection8);
						oleDbConnection8.Open();
						object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
						oleDbConnection8.Close();
					}
				}
			}
			BImportar.Enabled = true;
			TSPB.Value = 0;
			MessageBox.Show("proceso finalizado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public string DeterminarTabla(int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["tabla"].ToString();
			}
			return string.Empty;
		}
	}

	public int SiguienteCorrelativo(string tipo, int dd = 0, int mm = 0, int aa = 0, string codigo = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "";
		switch (tipo)
		{
		case "paciente":
			cmdText = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? "SELECT correlativo FROM correlativosL WHERE tipo= 'P'" : ("SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
			break;
		case "diario":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			break;
		case "mensual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
			break;
		case "anual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
			break;
		case "unico":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'U'";
			break;
		case "gdiario":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "gmensual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "ganual":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
			break;
		case "gunico":
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
			break;
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1;
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "";
			if (num == 0)
			{
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					if (Operators.CompareString(ncorrel, "gunico", TextCompare: false) == 0)
					{
						num = Conversions.ToInteger(codigo) * 1000000 + 1;
					}
					else
					{
						num = 1;
					}
				}
				num = ((!((Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0) | (Operators.CompareString(tipo, "gmensual", TextCompare: false) == 0) | (Operators.CompareString(tipo, "ganual", TextCompare: false) == 0) | (Operators.CompareString(tipo, "gunico", TextCompare: false) == 0))) ? Conversions.ToInteger(CorrelativoBase()) : Conversions.ToInteger(CorrelativoBase(codigo)));
				switch (tipo)
				{
				case "paciente":
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '')") : ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')"));
					break;
				case "diario":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('D', " + Conversions.ToString(num) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
					break;
				case "mensual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('M', " + Conversions.ToString(num) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '')";
					break;
				case "anual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('A', " + Conversions.ToString(num) + ", 0, 0, " + Conversions.ToString(aa) + ", '')";
					break;
				case "unico":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('U', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
					break;
				case "gdiario":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GD', " + Conversions.ToString(num) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "gmensual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GM', " + Conversions.ToString(num) + ", 0, " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "ganual":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GA', " + Conversions.ToString(num) + ", 0, 0, " + Conversions.ToString(aa) + ", '" + codigo + "')";
					break;
				case "gunico":
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('GU', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')";
					break;
				}
			}
			else
			{
				switch (tipo)
				{
				case "paciente":
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'P'" : ("UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
					break;
				case "diario":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'D' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
					break;
				case "mensual":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'M' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa);
					break;
				case "anual":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'A' AND aa= " + Conversions.ToString(aa);
					break;
				case "unico":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'U'";
					break;
				case "gdiario":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "gmensual":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'GM' AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "ganual":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'GA' AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + codigo + "'";
					break;
				case "gunico":
					cmdText2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'GU' AND elemento= '" + codigo + "'";
					break;
				}
			}
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			return num;
		}
	}

	public string CorrelativoBase(string codigo = "")
	{
		checked
		{
			if (Operators.CompareString(codigo, "", TextCompare: false) == 0)
			{
				string text = "";
				string text2 = "";
				string cmdText = "SELECT compuesto FROM parametrosgloL";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				string result = default;
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						result = Conversions.ToString(1);
						return result;
					}
					oleDbDataReader.Read();
					text = oleDbDataReader["compuesto"].ToString().ToLower();
					if (Versioned.IsNumeric(text))
					{
						result = text;
						return result;
					}
					text2 = Strings.Mid(text, 5, 3);
					if (Operators.CompareString(Strings.Mid(text, 1, 4), "aamm", TextCompare: false) == 0)
					{
						result = Strings.Format(DateTime.Now.Year - 2000, "00") + Strings.Format(DateTime.Now.Month, "00") + text2;
						return result;
					}
					if (Operators.CompareString(Strings.Mid(text, 1, 4), "mmaa", TextCompare: false) == 0)
					{
						result = Strings.Format(DateTime.Now.Month, "00") + Strings.Format(DateTime.Now.Year - 2000, "00") + text2;
						return result;
					}
				}
				return result;
			}
			string cmdText2 = "SELECT inicial FROM elementos1L WHERE codigo= '" + codigo + "'";
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					return Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["inicial"]));
				}
				return Conversions.ToString(1);
			}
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
