using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu42_EstadisticaEspecifica : Form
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

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("PSensib")]
	private Panel _PSensib;

	[AccessedThroughProperty("Button8")]
	private System.Windows.Forms.Button _Button8;

	[AccessedThroughProperty("Button25")]
	private System.Windows.Forms.Button _Button25;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("CBSContenido5")]
	private ComboBox _CBSContenido5;

	[AccessedThroughProperty("CBSContenido4")]
	private ComboBox _CBSContenido4;

	[AccessedThroughProperty("CBSElemento5")]
	private ComboBox _CBSElemento5;

	[AccessedThroughProperty("CBSElemento4")]
	private ComboBox _CBSElemento4;

	[AccessedThroughProperty("CBSFormato")]
	private ComboBox _CBSFormato;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("CBSEstudio")]
	private ComboBox _CBSEstudio;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("Button9")]
	private System.Windows.Forms.Button _Button9;

	[AccessedThroughProperty("Button10")]
	private System.Windows.Forms.Button _Button10;

	[AccessedThroughProperty("Button12")]
	private System.Windows.Forms.Button _Button12;

	[AccessedThroughProperty("Button23")]
	private System.Windows.Forms.Button _Button23;

	[AccessedThroughProperty("Button24")]
	private System.Windows.Forms.Button _Button24;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("DateTimePicker3")]
	private DateTimePicker _DateTimePicker3;

	[AccessedThroughProperty("DateTimePicker4")]
	private DateTimePicker _DateTimePicker4;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("CBSContenido3")]
	private ComboBox _CBSContenido3;

	[AccessedThroughProperty("CBSContenido2")]
	private ComboBox _CBSContenido2;

	[AccessedThroughProperty("CBSContenido1")]
	private ComboBox _CBSContenido1;

	[AccessedThroughProperty("CBSElemento3")]
	private ComboBox _CBSElemento3;

	[AccessedThroughProperty("CBSElemento2")]
	private ComboBox _CBSElemento2;

	[AccessedThroughProperty("CBSAlcance")]
	private ComboBox _CBSAlcance;

	[AccessedThroughProperty("CBSElemento1")]
	private ComboBox _CBSElemento1;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("PRnE")]
	private Panel _PRnE;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("DGVR0")]
	private DataGridView _DGVR0;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("DGVR1")]
	private DataGridView _DGVR1;

	[AccessedThroughProperty("DGVReP")]
	private DataGridView _DGVReP;

	[AccessedThroughProperty("BGenerar")]
	private System.Windows.Forms.Button _BGenerar;

	[AccessedThroughProperty("Label31")]
	private System.Windows.Forms.Label _Label31;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("BPreparar")]
	private System.Windows.Forms.Button _BPreparar;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("DTPHastaRnE")]
	private DateTimePicker _DTPHastaRnE;

	[AccessedThroughProperty("DTPDesdeRnE")]
	private DateTimePicker _DTPDesdeRnE;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("CBEContenido1")]
	private ComboBox _CBEContenido1;

	[AccessedThroughProperty("CBEElemento1")]
	private ComboBox _CBEElemento1;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("BRutaO")]
	private System.Windows.Forms.Button _BRutaO;

	[AccessedThroughProperty("TBUbicacion")]
	private System.Windows.Forms.TextBox _TBUbicacion;

	[AccessedThroughProperty("TBNombre")]
	private System.Windows.Forms.TextBox _TBNombre;

	[AccessedThroughProperty("LUbicacionO")]
	private System.Windows.Forms.Label _LUbicacionO;

	[AccessedThroughProperty("LNombreO")]
	private System.Windows.Forms.Label _LNombreO;

	[AccessedThroughProperty("TBHoja")]
	private System.Windows.Forms.TextBox _TBHoja;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("BMesS")]
	private System.Windows.Forms.Button _BMesS;

	[AccessedThroughProperty("BMesA")]
	private System.Windows.Forms.Button _BMesA;

	[AccessedThroughProperty("BMes")]
	private System.Windows.Forms.Button _BMes;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("LSensib")]
	private System.Windows.Forms.Label _LSensib;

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

	[AccessedThroughProperty("GroupBox3")]
	private System.Windows.Forms.GroupBox _GroupBox3;

	[AccessedThroughProperty("RBF2")]
	private RadioButton _RBF2;

	[AccessedThroughProperty("RBF1")]
	private RadioButton _RBF1;

	[AccessedThroughProperty("CBRem")]
	private ComboBox _CBRem;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("RBF3")]
	private RadioButton _RBF3;

	[AccessedThroughProperty("LRpr")]
	private System.Windows.Forms.Label _LRpr;

	[AccessedThroughProperty("PRpr")]
	private Panel _PRpr;

	[AccessedThroughProperty("BPrepararV")]
	private System.Windows.Forms.Button _BPrepararV;

	[AccessedThroughProperty("BGenerarV")]
	private System.Windows.Forms.Button _BGenerarV;

	[AccessedThroughProperty("BMesVS")]
	private System.Windows.Forms.Button _BMesVS;

	[AccessedThroughProperty("BMesVA")]
	private System.Windows.Forms.Button _BMesVA;

	[AccessedThroughProperty("BMesV")]
	private System.Windows.Forms.Button _BMesV;

	[AccessedThroughProperty("DGVSeleccionV")]
	private DataGridView _DGVSeleccionV;

	[AccessedThroughProperty("Label22")]
	private System.Windows.Forms.Label _Label22;

	[AccessedThroughProperty("Label23")]
	private System.Windows.Forms.Label _Label23;

	[AccessedThroughProperty("LYel")]
	private System.Windows.Forms.Label _LYel;

	[AccessedThroughProperty("DTPHastaV")]
	private DateTimePicker _DTPHastaV;

	[AccessedThroughProperty("DTPDesdeV")]
	private DateTimePicker _DTPDesdeV;

	[AccessedThroughProperty("LComp")]
	private System.Windows.Forms.Label _LComp;

	[AccessedThroughProperty("CBVElemento1")]
	private ComboBox _CBVElemento1;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("DGVR2")]
	private DataGridView _DGVR2;

	[AccessedThroughProperty("TabPage4")]
	private TabPage _TabPage4;

	[AccessedThroughProperty("DGVR3")]
	private DataGridView _DGVR3;

	[AccessedThroughProperty("GroupBox4")]
	private System.Windows.Forms.GroupBox _GroupBox4;

	[AccessedThroughProperty("CBVContenido1")]
	private ComboBox _CBVContenido1;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("BMenuP")]
	private System.Windows.Forms.Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CBElementoM2")]
	private ComboBox _CBElementoM2;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("CHActFec")]
	private System.Windows.Forms.CheckBox _CHActFec;

	[AccessedThroughProperty("GroupBox5")]
	private System.Windows.Forms.GroupBox _GroupBox5;

	[AccessedThroughProperty("TBHoja2")]
	private System.Windows.Forms.TextBox _TBHoja2;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("TBNombre2")]
	private System.Windows.Forms.TextBox _TBNombre2;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("BRuta2")]
	private System.Windows.Forms.Button _BRuta2;

	[AccessedThroughProperty("TBUbicacion2")]
	private System.Windows.Forms.TextBox _TBUbicacion2;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("BBorrarV")]
	private System.Windows.Forms.Button _BBorrarV;

	[AccessedThroughProperty("BConfigurar")]
	private System.Windows.Forms.Button _BConfigurar;

	[AccessedThroughProperty("CBColumnaC")]
	private ComboBox _CBColumnaC;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("CBColumnaT")]
	private ComboBox _CBColumnaT;

	[AccessedThroughProperty("Label24")]
	private System.Windows.Forms.Label _Label24;

	[AccessedThroughProperty("RBValidados")]
	private RadioButton _RBValidados;

	[AccessedThroughProperty("RBTodos")]
	private RadioButton _RBTodos;

	[AccessedThroughProperty("DGVPrefijados1")]
	private DataGridView _DGVPrefijados1;

	[AccessedThroughProperty("DGVPrefijados2")]
	private DataGridView _DGVPrefijados2;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

	[AccessedThroughProperty("BEjecutar")]
	private System.Windows.Forms.Button _BEjecutar;

	[AccessedThroughProperty("TBCriterio1")]
	private System.Windows.Forms.TextBox _TBCriterio1;

	[AccessedThroughProperty("Label27")]
	private System.Windows.Forms.Label _Label27;

	[AccessedThroughProperty("TBCriterio2")]
	private System.Windows.Forms.TextBox _TBCriterio2;

	[AccessedThroughProperty("Label28")]
	private System.Windows.Forms.Label _Label28;

	[AccessedThroughProperty("DGVPrefijados0")]
	private DataGridView _DGVPrefijados0;

	[AccessedThroughProperty("RBF22")]
	private RadioButton _RBF22;

	[AccessedThroughProperty("RBF21")]
	private RadioButton _RBF21;

	[AccessedThroughProperty("RBF23")]
	private RadioButton _RBF23;

	private const int indres = 17;

	private string rpr;

	private string tbc;

	private string tbc2;

	private string bunpre;

	private string bunpos;

	private string hto;

	private string hb;

	private string calcio;

	private string crea;

	private string got;

	private string gpt;

	private string gli;

	private string fosf;

	private string na;

	private string k;

	private string cl;

	private string hepc;

	private string vih;

	private string hepb;

	private string parath;

	private string ferri;

	private string falc;

	private string bicar;

	private string alb;

	private string hh;

	private string ep;

	private string servidorlab;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string desde;

	private string hasta;

	private string alcance;

	private string linea;

	private string ruta0;

	private string archivo0;

	private bool proceso;

	private bool redundantes;

	private bool admin;

	private bool volumen;

	private bool dual;

	private bool separados;

	private BindingSource BindingSourceSel;

	private BindingSource BindingSourceSel1;

	private BindingSource BindingSourceSel2;

	private BindingSource BindingSourceSel3;

	private BindingSource BindingSourceSel4;

	private int reg;

	private int reg1;

	private int reg2;

	private int reg3;

	private int reg4;

	private int max;

	private int pac;

	private int exs;

	private string[,] desglosables;

	private string[,] componentes;

	private string[] parametro;

	private string[] derivados;

	private string[] col;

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

	internal virtual Panel PSensib
	{
		[DebuggerNonUserCode]
		get
		{
			return _PSensib;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PSensib = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button8 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button25 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label14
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

	internal virtual System.Windows.Forms.Label Label15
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

	internal virtual ComboBox CBSContenido5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSContenido5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSContenido5 = value;
		}
	}

	internal virtual ComboBox CBSContenido4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSContenido4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSContenido4 = value;
		}
	}

	internal virtual ComboBox CBSElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSElemento5 = value;
		}
	}

	internal virtual ComboBox CBSElemento4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSElemento4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSElemento4 = value;
		}
	}

	internal virtual ComboBox CBSFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSFormato = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label13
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

	internal virtual ComboBox CBSEstudio
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSEstudio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSEstudio = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label16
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

	internal virtual System.Windows.Forms.Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button9 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button10 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button12 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button23 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button24 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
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

	internal virtual DateTimePicker DateTimePicker3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker3 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label18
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

	internal virtual System.Windows.Forms.Label Label19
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

	internal virtual System.Windows.Forms.Label Label20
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

	internal virtual ComboBox CBSContenido3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSContenido3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSContenido3 = value;
		}
	}

	internal virtual ComboBox CBSContenido2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSContenido2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSContenido2 = value;
		}
	}

	internal virtual ComboBox CBSContenido1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSContenido1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSContenido1 = value;
		}
	}

	internal virtual ComboBox CBSElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSElemento3 = value;
		}
	}

	internal virtual ComboBox CBSElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSElemento2 = value;
		}
	}

	internal virtual ComboBox CBSAlcance
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSAlcance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSAlcance = value;
		}
	}

	internal virtual ComboBox CBSElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSElemento1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label21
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

	internal virtual Panel PRnE
	{
		[DebuggerNonUserCode]
		get
		{
			return _PRnE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PRnE = value;
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual DataGridView DGVR0
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVR0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVR0 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual DataGridView DGVR1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVR1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVR1 = value;
		}
	}

	internal virtual DataGridView DGVReP
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVReP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVReP = value;
		}
	}

	internal virtual System.Windows.Forms.Button BGenerar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGenerar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGenerar != null)
			{
				_BGenerar.Click -= BGenerarRnE_Click;
			}
			_BGenerar = value;
			if (_BGenerar != null)
			{
				_BGenerar.Click += BGenerarRnE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label9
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

	internal virtual System.Windows.Forms.Button BPreparar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPreparar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPreparar != null)
			{
				_BPreparar.Click -= BPrepararRnE_Click;
			}
			_BPreparar = value;
			if (_BPreparar != null)
			{
				_BPreparar.Click += BPrepararRnE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label8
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

	internal virtual DateTimePicker DTPHastaRnE
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaRnE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaRnE = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeRnE
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeRnE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeRnE = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label7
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

	internal virtual ComboBox CBEContenido1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido1 = value;
		}
	}

	internal virtual ComboBox CBEElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento1 != null)
			{
				_CBEElemento1.SelectedValueChanged -= CBEElementos_SelectedValueChanged;
			}
			_CBEElemento1 = value;
			if (_CBEElemento1 != null)
			{
				_CBEElemento1.SelectedValueChanged += CBEElementos_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox1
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

	internal virtual System.Windows.Forms.Button BRutaO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaO != null)
			{
				_BRutaO.Click -= BRuta_Click;
			}
			_BRutaO = value;
			if (_BRutaO != null)
			{
				_BRutaO.Click += BRuta_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUbicacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacion = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombre = value;
		}
	}

	internal virtual System.Windows.Forms.Label LUbicacionO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUbicacionO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUbicacionO = value;
		}
	}

	internal virtual System.Windows.Forms.Label LNombreO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNombreO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNombreO = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHoja = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual System.Windows.Forms.Button BMesS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesS != null)
			{
				_BMesS.Click -= BMesS_Click;
			}
			_BMesS = value;
			if (_BMesS != null)
			{
				_BMesS.Click += BMesS_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesA != null)
			{
				_BMesA.Click -= BMesA_Click;
			}
			_BMesA = value;
			if (_BMesA != null)
			{
				_BMesA.Click += BMesA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMes
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMes != null)
			{
				_BMes.Click -= BMes_Click;
			}
			_BMes = value;
			if (_BMes != null)
			{
				_BMes.Click += BMes_Click;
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

	internal virtual System.Windows.Forms.Label Label5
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

	internal virtual System.Windows.Forms.Label LSensib
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSensib;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSensib = value;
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

	internal virtual System.Windows.Forms.GroupBox GroupBox3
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

	internal virtual RadioButton RBF2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF2 = value;
		}
	}

	internal virtual RadioButton RBF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF1 = value;
		}
	}

	internal virtual ComboBox CBRem
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBRem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBRem = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label10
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

	internal virtual RadioButton RBF3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LRpr
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRpr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRpr = value;
		}
	}

	internal virtual Panel PRpr
	{
		[DebuggerNonUserCode]
		get
		{
			return _PRpr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PRpr = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPrepararV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrepararV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPrepararV != null)
			{
				_BPrepararV.Click -= BPrepararV_Click;
			}
			_BPrepararV = value;
			if (_BPrepararV != null)
			{
				_BPrepararV.Click += BPrepararV_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BGenerarV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGenerarV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGenerarV != null)
			{
				_BGenerarV.Click -= BGenerarV_Click;
			}
			_BGenerarV = value;
			if (_BGenerarV != null)
			{
				_BGenerarV.Click += BGenerarV_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesVS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesVS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesVS != null)
			{
				_BMesVS.Click -= BMesVS_Click;
			}
			_BMesVS = value;
			if (_BMesVS != null)
			{
				_BMesVS.Click += BMesVS_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesVA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesVA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesVA != null)
			{
				_BMesVA.Click -= BMesVA_Click;
			}
			_BMesVA = value;
			if (_BMesVA != null)
			{
				_BMesVA.Click += BMesVA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesV != null)
			{
				_BMesV.Click -= BMesV_Click;
			}
			_BMesV = value;
			if (_BMesV != null)
			{
				_BMesV.Click += BMesV_Click;
			}
		}
	}

	internal virtual DataGridView DGVSeleccionV
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccionV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVSeleccionV = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LYel
	{
		[DebuggerNonUserCode]
		get
		{
			return _LYel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LYel = value;
		}
	}

	internal virtual DateTimePicker DTPHastaV
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaV = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeV
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeV = value;
		}
	}

	internal virtual System.Windows.Forms.Label LComp
	{
		[DebuggerNonUserCode]
		get
		{
			return _LComp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LComp = value;
		}
	}

	internal virtual ComboBox CBVElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBVElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBVElemento1 != null)
			{
				_CBVElemento1.SelectedValueChanged -= CBVElementos_SelectedValueChanged;
			}
			_CBVElemento1 = value;
			if (_CBVElemento1 != null)
			{
				_CBVElemento1.SelectedValueChanged += CBVElementos_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox2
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

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual DataGridView DGVR2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVR2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVR2 = value;
		}
	}

	internal virtual TabPage TabPage4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage4 = value;
		}
	}

	internal virtual DataGridView DGVR3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVR3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVR3 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox4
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

	internal virtual ComboBox CBVContenido1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBVContenido1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBVContenido1 = value;
		}
	}

	internal virtual ComboBox CBExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBExamen != null)
			{
				_CBExamen.SelectedValueChanged -= CBExamen_SelectedValueChanged;
			}
			_CBExamen = value;
			if (_CBExamen != null)
			{
				_CBExamen.SelectedValueChanged += CBExamen_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual System.Windows.Forms.Button BMenuP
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

	internal virtual ComboBox CBElementoM2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElementoM2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBElementoM2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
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

	internal virtual System.Windows.Forms.CheckBox CHActFec
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHActFec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHActFec = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox5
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

	internal virtual System.Windows.Forms.TextBox TBHoja2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHoja2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHoja2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label11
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

	internal virtual System.Windows.Forms.TextBox TBNombre2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombre2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombre2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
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

	internal virtual System.Windows.Forms.Button BRuta2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRuta2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRuta2 != null)
			{
				_BRuta2.Click -= BRuta2_Click;
			}
			_BRuta2 = value;
			if (_BRuta2 != null)
			{
				_BRuta2.Click += BRuta2_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBUbicacion2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacion2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacion2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label4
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

	internal virtual System.Windows.Forms.Button BBorrarV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrarV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrarV != null)
			{
				_BBorrarV.Click -= BBorrarV_Click;
			}
			_BBorrarV = value;
			if (_BBorrarV != null)
			{
				_BBorrarV.Click += BBorrarV_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BConfigurar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfigurar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfigurar != null)
			{
				_BConfigurar.Click -= BConfigurar_Click;
			}
			_BConfigurar = value;
			if (_BConfigurar != null)
			{
				_BConfigurar.Click += BConfigurar_Click;
			}
		}
	}

	internal virtual ComboBox CBColumnaC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBColumnaC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBColumnaC = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label12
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

	internal virtual ComboBox CBColumnaT
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBColumnaT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBColumnaT = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label24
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

	internal virtual RadioButton RBValidados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBValidados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBValidados = value;
		}
	}

	internal virtual RadioButton RBTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodos = value;
		}
	}

	internal virtual DataGridView DGVPrefijados1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPrefijados1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPrefijados1 != null)
			{
				_DGVPrefijados1.CellContentClick -= DGVPrefijados1_CellContentClick;
			}
			_DGVPrefijados1 = value;
			if (_DGVPrefijados1 != null)
			{
				_DGVPrefijados1.CellContentClick += DGVPrefijados1_CellContentClick;
			}
		}
	}

	internal virtual DataGridView DGVPrefijados2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPrefijados2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPrefijados2 != null)
			{
				_DGVPrefijados2.CellContentClick -= DGVPrefijados2_CellContentClick;
			}
			_DGVPrefijados2 = value;
			if (_DGVPrefijados2 != null)
			{
				_DGVPrefijados2.CellContentClick += DGVPrefijados2_CellContentClick;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label25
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

	internal virtual System.Windows.Forms.Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BEjecutar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEjecutar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEjecutar != null)
			{
				_BEjecutar.Click -= BEjecutar_Click;
			}
			_BEjecutar = value;
			if (_BEjecutar != null)
			{
				_BEjecutar.Click += BEjecutar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCriterio1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCriterio1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCriterio1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCriterio2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCriterio2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCriterio2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual DataGridView DGVPrefijados0
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPrefijados0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPrefijados0 != null)
			{
				_DGVPrefijados0.CellContentClick -= DGVPrefijados0_CellContentClick;
			}
			_DGVPrefijados0 = value;
			if (_DGVPrefijados0 != null)
			{
				_DGVPrefijados0.CellContentClick += DGVPrefijados0_CellContentClick;
			}
		}
	}

	internal virtual RadioButton RBF22
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF22 = value;
		}
	}

	internal virtual RadioButton RBF21
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF21 = value;
		}
	}

	internal virtual RadioButton RBF23
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBF23 = value;
		}
	}

	public Menu42_EstadisticaEspecifica()
	{
		Load += EstadisticaEsp_Load;
		Activated += EstadisticasEsp_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		rpr = "0306038";
		tbc = "0306021";
		tbc2 = "0306021-2";
		bunpre = "0309020C";
		bunpos = "0309020-1A";
		hto = "0301036";
		hb = "0301038";
		calcio = "0302015";
		crea = "0302023";
		got = "0302063";
		gpt = "0302063-2";
		gli = "0302047";
		fosf = "0302042";
		na = "0302032A";
		k = "0302032B";
		cl = "0302032C";
		hepc = "0306081";
		vih = "0306169";
		hepb = "030607";
		parath = "0303018";
		ferri = "0301026-3";
		falc = "0302040";
		bicar = "0302011";
		alb = "0302060-2";
		hh = "0301036A";
		ep = "0302032";
		BindingSourceSel = new BindingSource();
		BindingSourceSel1 = new BindingSource();
		BindingSourceSel2 = new BindingSource();
		BindingSourceSel3 = new BindingSource();
		BindingSourceSel4 = new BindingSource();
		col = new string[53]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW",
			"AX", "AY", "AZ"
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu42_EstadisticaEspecifica));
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
		this.PSensib = new System.Windows.Forms.Panel();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button25 = new System.Windows.Forms.Button();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.CBSContenido5 = new System.Windows.Forms.ComboBox();
		this.CBSContenido4 = new System.Windows.Forms.ComboBox();
		this.CBSElemento5 = new System.Windows.Forms.ComboBox();
		this.CBSElemento4 = new System.Windows.Forms.ComboBox();
		this.CBSFormato = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.CBSEstudio = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button23 = new System.Windows.Forms.Button();
		this.Button24 = new System.Windows.Forms.Button();
		this.Label17 = new System.Windows.Forms.Label();
		this.DateTimePicker3 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.CBSContenido3 = new System.Windows.Forms.ComboBox();
		this.CBSContenido2 = new System.Windows.Forms.ComboBox();
		this.CBSContenido1 = new System.Windows.Forms.ComboBox();
		this.CBSElemento3 = new System.Windows.Forms.ComboBox();
		this.CBSElemento2 = new System.Windows.Forms.ComboBox();
		this.CBSAlcance = new System.Windows.Forms.ComboBox();
		this.CBSElemento1 = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.PRnE = new System.Windows.Forms.Panel();
		this._DGVPrefijados0 = new System.Windows.Forms.DataGridView();
		this._DGVPrefijados0.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPrefijados0_CellContentClick);
		this.TBCriterio1 = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this._BEjecutar = new System.Windows.Forms.Button();
		this._BEjecutar.Click += new System.EventHandler(this.BEjecutar_Click);
		this.Label25 = new System.Windows.Forms.Label();
		this._DGVPrefijados1 = new System.Windows.Forms.DataGridView();
		this._DGVPrefijados1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPrefijados1_CellContentClick);
		this._BConfigurar = new System.Windows.Forms.Button();
		this._BConfigurar.Click += new System.EventHandler(this.BConfigurar_Click);
		this._BPreparar = new System.Windows.Forms.Button();
		this._BPreparar.Click += new System.EventHandler(this.BPrepararRnE_Click);
		this._BMesS = new System.Windows.Forms.Button();
		this._BMesS.Click += new System.EventHandler(this.BMesS_Click);
		this._BGenerar = new System.Windows.Forms.Button();
		this._BGenerar.Click += new System.EventHandler(this.BGenerarRnE_Click);
		this._BMesA = new System.Windows.Forms.Button();
		this._BMesA.Click += new System.EventHandler(this.BMesA_Click);
		this._BMes = new System.Windows.Forms.Button();
		this._BMes.Click += new System.EventHandler(this.BMes_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.CBColumnaT = new System.Windows.Forms.ComboBox();
		this.CBColumnaC = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.RBValidados = new System.Windows.Forms.RadioButton();
		this.RBTodos = new System.Windows.Forms.RadioButton();
		this.CHActFec = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.RBF3 = new System.Windows.Forms.RadioButton();
		this.RBF2 = new System.Windows.Forms.RadioButton();
		this.RBF1 = new System.Windows.Forms.RadioButton();
		this.CBRem = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBHoja = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BRutaO = new System.Windows.Forms.Button();
		this._BRutaO.Click += new System.EventHandler(this.BRuta_Click);
		this.TBUbicacion = new System.Windows.Forms.TextBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.LUbicacionO = new System.Windows.Forms.Label();
		this.LNombreO = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this._CBEElemento1 = new System.Windows.Forms.ComboBox();
		this._CBEElemento1.SelectedValueChanged += new System.EventHandler(this.CBEElementos_SelectedValueChanged);
		this.Label9 = new System.Windows.Forms.Label();
		this.CBEContenido1 = new System.Windows.Forms.ComboBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.DGVR0 = new System.Windows.Forms.DataGridView();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.DGVR1 = new System.Windows.Forms.DataGridView();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.DGVR2 = new System.Windows.Forms.DataGridView();
		this.TabPage4 = new System.Windows.Forms.TabPage();
		this.DGVR3 = new System.Windows.Forms.DataGridView();
		this.DGVReP = new System.Windows.Forms.DataGridView();
		this.Label8 = new System.Windows.Forms.Label();
		this.DTPHastaRnE = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeRnE = new System.Windows.Forms.DateTimePicker();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.LSensib = new System.Windows.Forms.Label();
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
		this.LRpr = new System.Windows.Forms.Label();
		this.PRpr = new System.Windows.Forms.Panel();
		this.TBCriterio2 = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this._DGVPrefijados2 = new System.Windows.Forms.DataGridView();
		this._DGVPrefijados2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPrefijados2_CellContentClick);
		this._BBorrarV = new System.Windows.Forms.Button();
		this._BBorrarV.Click += new System.EventHandler(this.BBorrarV_Click);
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.RBF23 = new System.Windows.Forms.RadioButton();
		this.RBF22 = new System.Windows.Forms.RadioButton();
		this.RBF21 = new System.Windows.Forms.RadioButton();
		this.TBHoja2 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.TBNombre2 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._BRuta2 = new System.Windows.Forms.Button();
		this._BRuta2.Click += new System.EventHandler(this.BRuta2_Click);
		this.TBUbicacion2 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this._CBExamen = new System.Windows.Forms.ComboBox();
		this._CBExamen.SelectedValueChanged += new System.EventHandler(this.CBExamen_SelectedValueChanged);
		this.Label23 = new System.Windows.Forms.Label();
		this.CBVContenido1 = new System.Windows.Forms.ComboBox();
		this._CBVElemento1 = new System.Windows.Forms.ComboBox();
		this._CBVElemento1.SelectedValueChanged += new System.EventHandler(this.CBVElementos_SelectedValueChanged);
		this.Label22 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.CBElementoM2 = new System.Windows.Forms.ComboBox();
		this._BPrepararV = new System.Windows.Forms.Button();
		this._BPrepararV.Click += new System.EventHandler(this.BPrepararV_Click);
		this.DGVSeleccionV = new System.Windows.Forms.DataGridView();
		this._BGenerarV = new System.Windows.Forms.Button();
		this._BGenerarV.Click += new System.EventHandler(this.BGenerarV_Click);
		this._BMesVS = new System.Windows.Forms.Button();
		this._BMesVS.Click += new System.EventHandler(this.BMesVS_Click);
		this._BMesVA = new System.Windows.Forms.Button();
		this._BMesVA.Click += new System.EventHandler(this.BMesVA_Click);
		this._BMesV = new System.Windows.Forms.Button();
		this._BMesV.Click += new System.EventHandler(this.BMesV_Click);
		this.LYel = new System.Windows.Forms.Label();
		this.DTPHastaV = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeV = new System.Windows.Forms.DateTimePicker();
		this.LComp = new System.Windows.Forms.Label();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this.MSPrincipal.SuspendLayout();
		this.PSensib.SuspendLayout();
		this.PRnE.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados0).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVR0).BeginInit();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVR1).BeginInit();
		this.TabPage3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVR2).BeginInit();
		this.TabPage4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVR3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVReP).BeginInit();
		this.STSPrincipal.SuspendLayout();
		this.PRpr.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados2).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionV).BeginInit();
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
		this.MSPrincipal.TabIndex = 53;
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
		this._TSMIEspecifica.Enabled = false;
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
		this.PSensib.BackColor = System.Drawing.Color.Transparent;
		this.PSensib.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PSensib.Controls.Add(this.Button8);
		this.PSensib.Controls.Add(this.Button25);
		this.PSensib.Controls.Add(this.Label14);
		this.PSensib.Controls.Add(this.Label15);
		this.PSensib.Controls.Add(this.CBSContenido5);
		this.PSensib.Controls.Add(this.CBSContenido4);
		this.PSensib.Controls.Add(this.CBSElemento5);
		this.PSensib.Controls.Add(this.CBSElemento4);
		this.PSensib.Controls.Add(this.CBSFormato);
		this.PSensib.Controls.Add(this.Label13);
		this.PSensib.Controls.Add(this.CBSEstudio);
		this.PSensib.Controls.Add(this.Label16);
		this.PSensib.Controls.Add(this.Button9);
		this.PSensib.Controls.Add(this.Button10);
		this.PSensib.Controls.Add(this.Button12);
		this.PSensib.Controls.Add(this.Button23);
		this.PSensib.Controls.Add(this.Button24);
		this.PSensib.Controls.Add(this.Label17);
		this.PSensib.Controls.Add(this.DateTimePicker3);
		this.PSensib.Controls.Add(this.DateTimePicker4);
		this.PSensib.Controls.Add(this.Label18);
		this.PSensib.Controls.Add(this.Label19);
		this.PSensib.Controls.Add(this.Label20);
		this.PSensib.Controls.Add(this.CBSContenido3);
		this.PSensib.Controls.Add(this.CBSContenido2);
		this.PSensib.Controls.Add(this.CBSContenido1);
		this.PSensib.Controls.Add(this.CBSElemento3);
		this.PSensib.Controls.Add(this.CBSElemento2);
		this.PSensib.Controls.Add(this.CBSAlcance);
		this.PSensib.Controls.Add(this.CBSElemento1);
		this.PSensib.Controls.Add(this.Label21);
		System.Windows.Forms.Panel pSensib = this.PSensib;
		location = new System.Drawing.Point(54, 503);
		pSensib.Location = location;
		this.PSensib.Name = "PSensib";
		System.Windows.Forms.Panel pSensib2 = this.PSensib;
		size = new System.Drawing.Size(906, 167);
		pSensib2.Size = size;
		this.PSensib.TabIndex = 56;
		this.Button8.Enabled = false;
		this.Button8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.Button8;
		location = new System.Drawing.Point(606, 128);
		button.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button2 = this.Button8;
		size = new System.Drawing.Size(76, 24);
		button2.Size = size;
		this.Button8.TabIndex = 103;
		this.Button8.Text = "Utilizar 3";
		this.Button8.UseVisualStyleBackColor = true;
		this.Button25.Enabled = false;
		this.Button25.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button25;
		location = new System.Drawing.Point(524, 128);
		button3.Location = location;
		this.Button25.Name = "Button25";
		System.Windows.Forms.Button button4 = this.Button25;
		size = new System.Drawing.Size(76, 24);
		button4.Size = size;
		this.Button25.TabIndex = 101;
		this.Button25.Text = "PreFijar 3";
		this.Button25.UseVisualStyleBackColor = true;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label = this.Label14;
		location = new System.Drawing.Point(164, 134);
		label.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label2 = this.Label14;
		size = new System.Drawing.Size(14, 13);
		label2.Size = size;
		this.Label14.TabIndex = 99;
		this.Label14.Text = "y";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label15;
		location = new System.Drawing.Point(164, 110);
		label3.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label4 = this.Label15;
		size = new System.Drawing.Size(14, 13);
		label4.Size = size;
		this.Label15.TabIndex = 98;
		this.Label15.Text = "y";
		this.CBSContenido5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSContenido5.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSContenido = this.CBSContenido5;
		location = new System.Drawing.Point(293, 131);
		cBSContenido.Location = location;
		this.CBSContenido5.Name = "CBSContenido5";
		System.Windows.Forms.ComboBox cBSContenido2 = this.CBSContenido5;
		size = new System.Drawing.Size(166, 21);
		cBSContenido2.Size = size;
		this.CBSContenido5.TabIndex = 97;
		this.CBSContenido4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSContenido4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSContenido3 = this.CBSContenido4;
		location = new System.Drawing.Point(293, 107);
		cBSContenido3.Location = location;
		this.CBSContenido4.Name = "CBSContenido4";
		System.Windows.Forms.ComboBox cBSContenido4 = this.CBSContenido4;
		size = new System.Drawing.Size(166, 21);
		cBSContenido4.Size = size;
		this.CBSContenido4.TabIndex = 96;
		this.CBSElemento5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSElemento5.FormattingEnabled = true;
		this.CBSElemento5.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBSElemento = this.CBSElemento5;
		location = new System.Drawing.Point(184, 131);
		cBSElemento.Location = location;
		this.CBSElemento5.Name = "CBSElemento5";
		System.Windows.Forms.ComboBox cBSElemento2 = this.CBSElemento5;
		size = new System.Drawing.Size(103, 21);
		cBSElemento2.Size = size;
		this.CBSElemento5.TabIndex = 95;
		this.CBSElemento4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSElemento4.FormattingEnabled = true;
		this.CBSElemento4.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBSElemento3 = this.CBSElemento4;
		location = new System.Drawing.Point(184, 107);
		cBSElemento3.Location = location;
		this.CBSElemento4.Name = "CBSElemento4";
		System.Windows.Forms.ComboBox cBSElemento4 = this.CBSElemento4;
		size = new System.Drawing.Size(103, 21);
		cBSElemento4.Size = size;
		this.CBSElemento4.TabIndex = 94;
		this.CBSFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSFormato.FormattingEnabled = true;
		this.CBSFormato.Items.AddRange(new object[2] { "formato individual", "formato cuádruple" });
		System.Windows.Forms.ComboBox cBSFormato = this.CBSFormato;
		location = new System.Drawing.Point(478, 11);
		cBSFormato.Location = location;
		this.CBSFormato.Name = "CBSFormato";
		System.Windows.Forms.ComboBox cBSFormato2 = this.CBSFormato;
		size = new System.Drawing.Size(146, 21);
		cBSFormato2.Size = size;
		this.CBSFormato.TabIndex = 93;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label13;
		location = new System.Drawing.Point(462, 14);
		label5.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label6 = this.Label13;
		size = new System.Drawing.Size(11, 13);
		label6.Size = size;
		this.Label13.TabIndex = 92;
		this.Label13.Text = ";";
		this.CBSEstudio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSEstudio.FormattingEnabled = true;
		this.CBSEstudio.Items.AddRange(new object[2] { "Bacteria/Antibiótico", "Antibiótico/Bacteria" });
		System.Windows.Forms.ComboBox cBSEstudio = this.CBSEstudio;
		location = new System.Drawing.Point(172, 11);
		cBSEstudio.Location = location;
		this.CBSEstudio.Name = "CBSEstudio";
		System.Windows.Forms.ComboBox cBSEstudio2 = this.CBSEstudio;
		size = new System.Drawing.Size(167, 21);
		cBSEstudio2.Size = size;
		this.CBSEstudio.TabIndex = 91;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label16;
		location = new System.Drawing.Point(10, 14);
		label7.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label8 = this.Label16;
		size = new System.Drawing.Size(158, 13);
		label8.Size = size;
		this.Label16.TabIndex = 90;
		this.Label16.Text = "Estudio de Sensibilidad";
		this.Button9.Enabled = false;
		this.Button9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button9;
		location = new System.Drawing.Point(606, 102);
		button5.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button6 = this.Button9;
		size = new System.Drawing.Size(76, 24);
		button6.Size = size;
		this.Button9.TabIndex = 88;
		this.Button9.Text = "Utilizar 2";
		this.Button9.UseVisualStyleBackColor = true;
		this.Button10.Enabled = false;
		this.Button10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button10;
		location = new System.Drawing.Point(606, 76);
		button7.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button8 = this.Button10;
		size = new System.Drawing.Size(76, 24);
		button8.Size = size;
		this.Button10.TabIndex = 87;
		this.Button10.Text = "Utilizar 1";
		this.Button10.UseVisualStyleBackColor = true;
		this.Button12.Enabled = false;
		this.Button12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button12;
		location = new System.Drawing.Point(524, 102);
		button9.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button10 = this.Button12;
		size = new System.Drawing.Size(76, 24);
		button10.Size = size;
		this.Button12.TabIndex = 85;
		this.Button12.Text = "PreFijar 2";
		this.Button12.UseVisualStyleBackColor = true;
		this.Button23.Enabled = false;
		this.Button23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button23;
		location = new System.Drawing.Point(524, 76);
		button11.Location = location;
		this.Button23.Name = "Button23";
		System.Windows.Forms.Button button12 = this.Button23;
		size = new System.Drawing.Size(76, 24);
		button12.Size = size;
		this.Button23.TabIndex = 84;
		this.Button23.Text = "PreFijar 1";
		this.Button23.UseVisualStyleBackColor = true;
		this.Button24.Enabled = false;
		this.Button24.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button24;
		location = new System.Drawing.Point(811, 75);
		button13.Location = location;
		this.Button24.Name = "Button24";
		System.Windows.Forms.Button button14 = this.Button24;
		size = new System.Drawing.Size(76, 24);
		button14.Size = size;
		this.Button24.TabIndex = 83;
		this.Button24.Text = "Preparar";
		this.Button24.UseVisualStyleBackColor = true;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label17;
		location = new System.Drawing.Point(748, 39);
		label9.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label10 = this.Label17;
		size = new System.Drawing.Size(28, 13);
		label10.Size = size;
		this.Label17.TabIndex = 44;
		this.Label17.Text = "y el";
		this.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker3;
		location = new System.Drawing.Point(782, 36);
		dateTimePicker.Location = location;
		this.DateTimePicker3.Name = "DateTimePicker3";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker3;
		size = new System.Drawing.Size(105, 21);
		dateTimePicker2.Size = size;
		this.DateTimePicker3.TabIndex = 43;
		this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker4;
		location = new System.Drawing.Point(782, 11);
		dateTimePicker3.Location = location;
		this.DateTimePicker4.Name = "DateTimePicker4";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker4;
		size = new System.Drawing.Size(105, 21);
		dateTimePicker4.Size = size;
		this.DateTimePicker4.TabIndex = 42;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label18;
		location = new System.Drawing.Point(633, 14);
		label11.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label12 = this.Label18;
		size = new System.Drawing.Size(143, 13);
		label12.Size = size;
		this.Label18.TabIndex = 41;
		this.Label18.Text = ", comprendidos entre el";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label19;
		location = new System.Drawing.Point(164, 86);
		label13.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label14 = this.Label19;
		size = new System.Drawing.Size(14, 13);
		label14.Size = size;
		this.Label19.TabIndex = 36;
		this.Label19.Text = "y";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label20;
		location = new System.Drawing.Point(164, 62);
		label15.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label16 = this.Label20;
		size = new System.Drawing.Size(14, 13);
		label16.Size = size;
		this.Label20.TabIndex = 35;
		this.Label20.Text = "y";
		this.CBSContenido3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSContenido3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSContenido5 = this.CBSContenido3;
		location = new System.Drawing.Point(293, 83);
		cBSContenido5.Location = location;
		this.CBSContenido3.Name = "CBSContenido3";
		System.Windows.Forms.ComboBox cBSContenido6 = this.CBSContenido3;
		size = new System.Drawing.Size(166, 21);
		cBSContenido6.Size = size;
		this.CBSContenido3.TabIndex = 32;
		this.CBSContenido2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSContenido2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSContenido7 = this.CBSContenido2;
		location = new System.Drawing.Point(293, 59);
		cBSContenido7.Location = location;
		this.CBSContenido2.Name = "CBSContenido2";
		System.Windows.Forms.ComboBox cBSContenido8 = this.CBSContenido2;
		size = new System.Drawing.Size(166, 21);
		cBSContenido8.Size = size;
		this.CBSContenido2.TabIndex = 31;
		this.CBSContenido1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSContenido1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSContenido9 = this.CBSContenido1;
		location = new System.Drawing.Point(293, 35);
		cBSContenido9.Location = location;
		this.CBSContenido1.Name = "CBSContenido1";
		System.Windows.Forms.ComboBox cBSContenido10 = this.CBSContenido1;
		size = new System.Drawing.Size(166, 21);
		cBSContenido10.Size = size;
		this.CBSContenido1.TabIndex = 30;
		this.CBSElemento3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSElemento3.FormattingEnabled = true;
		this.CBSElemento3.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBSElemento5 = this.CBSElemento3;
		location = new System.Drawing.Point(184, 83);
		cBSElemento5.Location = location;
		this.CBSElemento3.Name = "CBSElemento3";
		System.Windows.Forms.ComboBox cBSElemento6 = this.CBSElemento3;
		size = new System.Drawing.Size(103, 21);
		cBSElemento6.Size = size;
		this.CBSElemento3.TabIndex = 27;
		this.CBSElemento2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSElemento2.FormattingEnabled = true;
		this.CBSElemento2.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBSElemento7 = this.CBSElemento2;
		location = new System.Drawing.Point(184, 59);
		cBSElemento7.Location = location;
		this.CBSElemento2.Name = "CBSElemento2";
		System.Windows.Forms.ComboBox cBSElemento8 = this.CBSElemento2;
		size = new System.Drawing.Size(103, 21);
		cBSElemento8.Size = size;
		this.CBSElemento2.TabIndex = 26;
		this.CBSAlcance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSAlcance.FormattingEnabled = true;
		this.CBSAlcance.Items.AddRange(new object[2] { "sin distinción", "solamente de" });
		System.Windows.Forms.ComboBox cBSAlcance = this.CBSAlcance;
		location = new System.Drawing.Point(356, 11);
		cBSAlcance.Location = location;
		this.CBSAlcance.Name = "CBSAlcance";
		System.Windows.Forms.ComboBox cBSAlcance2 = this.CBSAlcance;
		size = new System.Drawing.Size(103, 21);
		cBSAlcance2.Size = size;
		this.CBSAlcance.TabIndex = 25;
		this.CBSElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSElemento1.FormattingEnabled = true;
		this.CBSElemento1.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBSElemento9 = this.CBSElemento1;
		location = new System.Drawing.Point(184, 35);
		cBSElemento9.Location = location;
		this.CBSElemento1.Name = "CBSElemento1";
		System.Windows.Forms.ComboBox cBSElemento10 = this.CBSElemento1;
		size = new System.Drawing.Size(103, 21);
		cBSElemento10.Size = size;
		this.CBSElemento1.TabIndex = 24;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label21;
		location = new System.Drawing.Point(344, 14);
		label17.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label18 = this.Label21;
		size = new System.Drawing.Size(11, 13);
		label18.Size = size;
		this.Label21.TabIndex = 0;
		this.Label21.Text = ",";
		this.PRnE.BackColor = System.Drawing.Color.Transparent;
		this.PRnE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PRnE.Controls.Add(this._DGVPrefijados0);
		this.PRnE.Controls.Add(this.TBCriterio1);
		this.PRnE.Controls.Add(this.Label27);
		this.PRnE.Controls.Add(this._BEjecutar);
		this.PRnE.Controls.Add(this.Label25);
		this.PRnE.Controls.Add(this._DGVPrefijados1);
		this.PRnE.Controls.Add(this._BConfigurar);
		this.PRnE.Controls.Add(this._BPreparar);
		this.PRnE.Controls.Add(this._BMesS);
		this.PRnE.Controls.Add(this._BGenerar);
		this.PRnE.Controls.Add(this._BMesA);
		this.PRnE.Controls.Add(this._BMes);
		this.PRnE.Controls.Add(this.GroupBox1);
		this.PRnE.Controls.Add(this.TabControl1);
		this.PRnE.Controls.Add(this.DGVReP);
		this.PRnE.Controls.Add(this.Label8);
		this.PRnE.Controls.Add(this.DTPHastaRnE);
		this.PRnE.Controls.Add(this.DTPDesdeRnE);
		this.PRnE.Controls.Add(this.Label7);
		System.Windows.Forms.Panel pRnE = this.PRnE;
		location = new System.Drawing.Point(21, 35);
		pRnE.Location = location;
		this.PRnE.Name = "PRnE";
		System.Windows.Forms.Panel pRnE2 = this.PRnE;
		size = new System.Drawing.Size(964, 328);
		pRnE2.Size = size;
		this.PRnE.TabIndex = 57;
		this._DGVPrefijados0.AllowUserToAddRows = false;
		this._DGVPrefijados0.AllowUserToDeleteRows = false;
		this._DGVPrefijados0.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPrefijados0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVPrefijados0.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVPrefijados = this._DGVPrefijados0;
		location = new System.Drawing.Point(14, 159);
		dGVPrefijados.Location = location;
		this._DGVPrefijados0.Name = "DGVPrefijados0";
		this._DGVPrefijados0.RowHeadersVisible = false;
		this._DGVPrefijados0.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPrefijados0.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVPrefijados2 = this._DGVPrefijados0;
		size = new System.Drawing.Size(331, 47);
		dGVPrefijados2.Size = size;
		this._DGVPrefijados0.TabIndex = 285;
		System.Windows.Forms.TextBox tBCriterio = this.TBCriterio1;
		location = new System.Drawing.Point(449, 4);
		tBCriterio.Location = location;
		this.TBCriterio1.MaxLength = 50;
		this.TBCriterio1.Name = "TBCriterio1";
		System.Windows.Forms.TextBox tBCriterio2 = this.TBCriterio1;
		size = new System.Drawing.Size(165, 21);
		tBCriterio2.Size = size;
		this.TBCriterio1.TabIndex = 284;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label27;
		location = new System.Drawing.Point(395, 8);
		label19.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label20 = this.Label27;
		size = new System.Drawing.Size(50, 13);
		label20.Size = size;
		this.Label27.TabIndex = 283;
		this.Label27.Text = "Criterio";
		this._BEjecutar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEjecutar = this._BEjecutar;
		location = new System.Drawing.Point(270, 210);
		bEjecutar.Location = location;
		this._BEjecutar.Name = "BEjecutar";
		System.Windows.Forms.Button bEjecutar2 = this._BEjecutar;
		size = new System.Drawing.Size(76, 24);
		bEjecutar2.Size = size;
		this._BEjecutar.TabIndex = 278;
		this._BEjecutar.Text = "Ejecutar";
		this._BEjecutar.UseVisualStyleBackColor = true;
		this._BEjecutar.Visible = false;
		this.Label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label21 = this.Label25;
		location = new System.Drawing.Point(14, 11);
		label21.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label22 = this.Label25;
		size = new System.Drawing.Size(331, 15);
		label22.Size = size;
		this.Label25.TabIndex = 277;
		this.Label25.Text = "Criterios definidos";
		this.Label25.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._DGVPrefijados1.AllowUserToAddRows = false;
		this._DGVPrefijados1.AllowUserToDeleteRows = false;
		this._DGVPrefijados1.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPrefijados1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVPrefijados1.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVPrefijados3 = this._DGVPrefijados1;
		location = new System.Drawing.Point(14, 25);
		dGVPrefijados3.Location = location;
		this._DGVPrefijados1.Name = "DGVPrefijados1";
		this._DGVPrefijados1.RowHeadersVisible = false;
		this._DGVPrefijados1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPrefijados1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVPrefijados4 = this._DGVPrefijados1;
		size = new System.Drawing.Size(331, 135);
		dGVPrefijados4.Size = size;
		this._DGVPrefijados1.TabIndex = 276;
		this._BConfigurar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConfigurar = this._BConfigurar;
		location = new System.Drawing.Point(867, 4);
		bConfigurar.Location = location;
		this._BConfigurar.Name = "BConfigurar";
		System.Windows.Forms.Button bConfigurar2 = this._BConfigurar;
		size = new System.Drawing.Size(76, 24);
		bConfigurar2.Size = size;
		this._BConfigurar.TabIndex = 135;
		this._BConfigurar.Text = "Configurar";
		this._BConfigurar.UseVisualStyleBackColor = true;
		this._BPreparar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPreparar = this._BPreparar;
		location = new System.Drawing.Point(122, 294);
		bPreparar.Location = location;
		this._BPreparar.Name = "BPreparar";
		System.Windows.Forms.Button bPreparar2 = this._BPreparar;
		size = new System.Drawing.Size(76, 24);
		bPreparar2.Size = size;
		this._BPreparar.TabIndex = 83;
		this._BPreparar.Text = "Preparar";
		this._BPreparar.UseVisualStyleBackColor = true;
		this._BMesS.BackColor = System.Drawing.Color.LightYellow;
		this._BMesS.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesS = this._BMesS;
		location = new System.Drawing.Point(234, 268);
		bMesS.Location = location;
		this._BMesS.Name = "BMesS";
		System.Windows.Forms.Button bMesS2 = this._BMesS;
		size = new System.Drawing.Size(25, 23);
		bMesS2.Size = size;
		this._BMesS.TabIndex = 126;
		this._BMesS.Text = ">";
		this._BMesS.UseVisualStyleBackColor = false;
		this._BGenerar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGenerar = this._BGenerar;
		location = new System.Drawing.Point(205, 294);
		bGenerar.Location = location;
		this._BGenerar.Name = "BGenerar";
		System.Windows.Forms.Button bGenerar2 = this._BGenerar;
		size = new System.Drawing.Size(76, 24);
		bGenerar2.Size = size;
		this._BGenerar.TabIndex = 97;
		this._BGenerar.Text = "Actualizar";
		this._BGenerar.UseVisualStyleBackColor = true;
		this._BMesA.BackColor = System.Drawing.Color.LightYellow;
		this._BMesA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesA = this._BMesA;
		location = new System.Drawing.Point(148, 268);
		bMesA.Location = location;
		this._BMesA.Name = "BMesA";
		System.Windows.Forms.Button bMesA2 = this._BMesA;
		size = new System.Drawing.Size(25, 23);
		bMesA2.Size = size;
		this._BMesA.TabIndex = 125;
		this._BMesA.Text = "<";
		this._BMesA.UseVisualStyleBackColor = false;
		this._BMes.BackColor = System.Drawing.Color.LightYellow;
		this._BMes.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMes = this._BMes;
		location = new System.Drawing.Point(174, 268);
		bMes.Location = location;
		this._BMes.Name = "BMes";
		System.Windows.Forms.Button bMes2 = this._BMes;
		size = new System.Drawing.Size(59, 23);
		bMes2.Size = size;
		this._BMes.TabIndex = 124;
		this._BMes.Text = "este mes";
		this._BMes.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMes.UseVisualStyleBackColor = false;
		this.GroupBox1.Controls.Add(this.Label24);
		this.GroupBox1.Controls.Add(this.CBColumnaT);
		this.GroupBox1.Controls.Add(this.CBColumnaC);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.CHActFec);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.CBRem);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.TBHoja);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this._BRutaO);
		this.GroupBox1.Controls.Add(this.TBUbicacion);
		this.GroupBox1.Controls.Add(this.TBNombre);
		this.GroupBox1.Controls.Add(this.LUbicacionO);
		this.GroupBox1.Controls.Add(this.LNombreO);
		this.GroupBox1.Controls.Add(this.Label31);
		this.GroupBox1.Controls.Add(this._CBEElemento1);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.CBEContenido1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(356, 28);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(594, 141);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 123;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Composición";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label24;
		location = new System.Drawing.Point(344, 52);
		label23.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label24 = this.Label24;
		size = new System.Drawing.Size(104, 13);
		label24.Size = size;
		this.Label24.TabIndex = 280;
		this.Label24.Text = "código   cantidad";
		this.CBColumnaT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBColumnaT.FormattingEnabled = true;
		this.CBColumnaT.Items.AddRange(new object[53]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW",
			"AX", "AY", "AZ"
		});
		System.Windows.Forms.ComboBox cBColumnaT = this.CBColumnaT;
		location = new System.Drawing.Point(396, 66);
		cBColumnaT.Location = location;
		this.CBColumnaT.Name = "CBColumnaT";
		System.Windows.Forms.ComboBox cBColumnaT2 = this.CBColumnaT;
		size = new System.Drawing.Size(48, 21);
		cBColumnaT2.Size = size;
		this.CBColumnaT.TabIndex = 279;
		this.CBColumnaC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBColumnaC.FormattingEnabled = true;
		this.CBColumnaC.Items.AddRange(new object[27]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z"
		});
		System.Windows.Forms.ComboBox cBColumnaC = this.CBColumnaC;
		location = new System.Drawing.Point(343, 66);
		cBColumnaC.Location = location;
		this.CBColumnaC.Name = "CBColumnaC";
		System.Windows.Forms.ComboBox cBColumnaC2 = this.CBColumnaC;
		size = new System.Drawing.Size(48, 21);
		cBColumnaC2.Size = size;
		this.CBColumnaC.TabIndex = 278;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(283, 70);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(58, 13);
		label26.Size = size;
		this.Label12.TabIndex = 136;
		this.Label12.Text = "Columna";
		this.GroupBox2.Controls.Add(this.RBValidados);
		this.GroupBox2.Controls.Add(this.RBTodos);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(489, 7);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(92, 52);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 134;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Cobertura";
		this.RBValidados.AutoSize = true;
		System.Windows.Forms.RadioButton rBValidados = this.RBValidados;
		location = new System.Drawing.Point(7, 30);
		rBValidados.Location = location;
		this.RBValidados.Name = "RBValidados";
		System.Windows.Forms.RadioButton rBValidados2 = this.RBValidados;
		size = new System.Drawing.Size(79, 17);
		rBValidados2.Size = size;
		this.RBValidados.TabIndex = 2;
		this.RBValidados.Text = "Validados";
		this.RBValidados.UseVisualStyleBackColor = true;
		this.RBTodos.AutoSize = true;
		this.RBTodos.Checked = true;
		System.Windows.Forms.RadioButton rBTodos = this.RBTodos;
		location = new System.Drawing.Point(7, 13);
		rBTodos.Location = location;
		this.RBTodos.Name = "RBTodos";
		System.Windows.Forms.RadioButton rBTodos2 = this.RBTodos;
		size = new System.Drawing.Size(58, 17);
		rBTodos2.Size = size;
		this.RBTodos.TabIndex = 1;
		this.RBTodos.TabStop = true;
		this.RBTodos.Text = "Todos";
		this.RBTodos.UseVisualStyleBackColor = true;
		this.CHActFec.AutoSize = true;
		this.CHActFec.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHActFec = this.CHActFec;
		location = new System.Drawing.Point(81, 40);
		cHActFec.Location = location;
		this.CHActFec.Name = "CHActFec";
		System.Windows.Forms.CheckBox cHActFec2 = this.CHActFec;
		size = new System.Drawing.Size(118, 17);
		cHActFec2.Size = size;
		this.CHActFec.TabIndex = 275;
		this.CHActFec.Text = "actualizar Fecha";
		this.CHActFec.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.RBF3);
		this.GroupBox3.Controls.Add(this.RBF2);
		this.GroupBox3.Controls.Add(this.RBF1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(489, 60);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(92, 71);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 130;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Tipo";
		this.RBF3.AutoSize = true;
		System.Windows.Forms.RadioButton rBF = this.RBF3;
		location = new System.Drawing.Point(8, 47);
		rBF.Location = location;
		this.RBF3.Name = "RBF3";
		System.Windows.Forms.RadioButton rBF2 = this.RBF3;
		size = new System.Drawing.Size(83, 17);
		rBF2.Size = size;
		this.RBF3.TabIndex = 84;
		this.RBF3.Text = "Formato 3";
		this.RBF3.UseVisualStyleBackColor = true;
		this.RBF2.AutoSize = true;
		System.Windows.Forms.RadioButton rBF3 = this.RBF2;
		location = new System.Drawing.Point(8, 30);
		rBF3.Location = location;
		this.RBF2.Name = "RBF2";
		System.Windows.Forms.RadioButton rBF4 = this.RBF2;
		size = new System.Drawing.Size(83, 17);
		rBF4.Size = size;
		this.RBF2.TabIndex = 1;
		this.RBF2.Text = "Formato 2";
		this.RBF2.UseVisualStyleBackColor = true;
		this.RBF1.AutoSize = true;
		this.RBF1.Checked = true;
		System.Windows.Forms.RadioButton rBF5 = this.RBF1;
		location = new System.Drawing.Point(8, 14);
		rBF5.Location = location;
		this.RBF1.Name = "RBF1";
		System.Windows.Forms.RadioButton rBF6 = this.RBF1;
		size = new System.Drawing.Size(83, 17);
		rBF6.Size = size;
		this.RBF1.TabIndex = 0;
		this.RBF1.TabStop = true;
		this.RBF1.Text = "Formato 1";
		this.RBF1.UseVisualStyleBackColor = true;
		this.CBRem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBRem.FormattingEnabled = true;
		this.CBRem.Items.AddRange(new object[8] { "", "Rem 18A", "Rem 17A", "Rem 11A", "Rem 11G", "Rem 10", "Propia", "Específica" });
		System.Windows.Forms.ComboBox cBRem = this.CBRem;
		location = new System.Drawing.Point(51, 66);
		cBRem.Location = location;
		this.CBRem.Name = "CBRem";
		System.Windows.Forms.ComboBox cBRem2 = this.CBRem;
		size = new System.Drawing.Size(88, 21);
		cBRem2.Size = size;
		this.CBRem.TabIndex = 71;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label10;
		location = new System.Drawing.Point(4, 69);
		label27.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label28 = this.Label10;
		size = new System.Drawing.Size(45, 13);
		label28.Size = size;
		this.Label10.TabIndex = 70;
		this.Label10.Text = "Origen";
		this.TBHoja.BackColor = System.Drawing.SystemColors.Control;
		this.TBHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHoja.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHoja = this.TBHoja;
		location = new System.Drawing.Point(179, 65);
		tBHoja.Location = location;
		this.TBHoja.MaxLength = 50;
		this.TBHoja.Name = "TBHoja";
		System.Windows.Forms.TextBox tBHoja2 = this.TBHoja;
		size = new System.Drawing.Size(94, 23);
		tBHoja2.Size = size;
		this.TBHoja.TabIndex = 69;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(143, 70);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(33, 13);
		label30.Size = size;
		this.Label1.TabIndex = 68;
		this.Label1.Text = "Hoja";
		this._BRutaO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaO = this._BRutaO;
		location = new System.Drawing.Point(141, 106);
		bRutaO.Location = location;
		this._BRutaO.Name = "BRutaO";
		System.Windows.Forms.Button bRutaO2 = this._BRutaO;
		size = new System.Drawing.Size(28, 25);
		bRutaO2.Size = size;
		this._BRutaO.TabIndex = 67;
		this._BRutaO.Text = "...";
		this._BRutaO.UseVisualStyleBackColor = true;
		this.TBUbicacion.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacion = this.TBUbicacion;
		location = new System.Drawing.Point(7, 107);
		tBUbicacion.Location = location;
		this.TBUbicacion.MaxLength = 50;
		this.TBUbicacion.Name = "TBUbicacion";
		System.Windows.Forms.TextBox tBUbicacion2 = this.TBUbicacion;
		size = new System.Drawing.Size(132, 23);
		tBUbicacion2.Size = size;
		this.TBUbicacion.TabIndex = 66;
		this.TBUbicacion.Text = "C:\\Nobel1.0";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(179, 107);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(295, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 65;
		this.TBNombre.Text = "Rem.xls";
		this.LUbicacionO.AutoSize = true;
		System.Windows.Forms.Label lUbicacionO = this.LUbicacionO;
		location = new System.Drawing.Point(4, 91);
		lUbicacionO.Location = location;
		this.LUbicacionO.Name = "LUbicacionO";
		System.Windows.Forms.Label lUbicacionO2 = this.LUbicacionO;
		size = new System.Drawing.Size(61, 13);
		lUbicacionO2.Size = size;
		this.LUbicacionO.TabIndex = 64;
		this.LUbicacionO.Text = "Ubicación";
		this.LNombreO.AutoSize = true;
		System.Windows.Forms.Label lNombreO = this.LNombreO;
		location = new System.Drawing.Point(176, 91);
		lNombreO.Location = location;
		this.LNombreO.Name = "LNombreO";
		System.Windows.Forms.Label lNombreO2 = this.LNombreO;
		size = new System.Drawing.Size(52, 13);
		lNombreO2.Size = size;
		this.LNombreO.TabIndex = 63;
		this.LNombreO.Text = "Nombre";
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label31;
		location = new System.Drawing.Point(476, 17);
		label31.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label32 = this.Label31;
		size = new System.Drawing.Size(11, 13);
		label32.Size = size;
		this.Label31.TabIndex = 92;
		this.Label31.Text = ";";
		this._CBEElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento = this._CBEElemento1;
		location = new System.Drawing.Point(185, 14);
		cBEElemento.Location = location;
		this._CBEElemento1.Name = "CBEElemento1";
		System.Windows.Forms.ComboBox cBEElemento2 = this._CBEElemento1;
		size = new System.Drawing.Size(107, 21);
		cBEElemento2.Size = size;
		this._CBEElemento1.TabIndex = 24;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label9;
		location = new System.Drawing.Point(6, 18);
		label33.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label34 = this.Label9;
		size = new System.Drawing.Size(177, 13);
		label34.Size = size;
		this.Label9.TabIndex = 90;
		this.Label9.Text = "Resumen de Exámenes de";
		this.CBEContenido1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido = this.CBEContenido1;
		location = new System.Drawing.Point(295, 14);
		cBEContenido.Location = location;
		this.CBEContenido1.Name = "CBEContenido1";
		System.Windows.Forms.ComboBox cBEContenido2 = this.CBEContenido1;
		size = new System.Drawing.Size(180, 21);
		cBEContenido2.Size = size;
		this.CBEContenido1.TabIndex = 30;
		this.TabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage3);
		this.TabControl1.Controls.Add(this.TabPage4);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		size = new System.Drawing.Size(32, 24);
		tabControl.ItemSize = size;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		location = new System.Drawing.Point(355, 177);
		tabControl2.Location = location;
		this.TabControl1.Multiline = true;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		size = new System.Drawing.Size(595, 140);
		tabControl3.Size = size;
		this.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
		this.TabControl1.TabIndex = 105;
		this.TabPage1.Controls.Add(this.DGVR0);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(28, 4);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(563, 132);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "1";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.DGVR0.AllowUserToAddRows = false;
		this.DGVR0.AllowUserToDeleteRows = false;
		this.DGVR0.AllowUserToResizeRows = false;
		this.DGVR0.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVR0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVR = this.DGVR0;
		location = new System.Drawing.Point(0, 1);
		dGVR.Location = location;
		this.DGVR0.Name = "DGVR0";
		this.DGVR0.ReadOnly = true;
		this.DGVR0.RowHeadersWidth = 24;
		this.DGVR0.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVR2 = this.DGVR0;
		size = new System.Drawing.Size(563, 132);
		dGVR2.Size = size;
		this.DGVR0.TabIndex = 94;
		this.TabPage2.Controls.Add(this.DGVR1);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(28, 4);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(563, 132);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "2";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.DGVR1.AllowUserToAddRows = false;
		this.DGVR1.AllowUserToDeleteRows = false;
		this.DGVR1.AllowUserToResizeRows = false;
		this.DGVR1.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVR1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVR3 = this.DGVR1;
		location = new System.Drawing.Point(0, 1);
		dGVR3.Location = location;
		this.DGVR1.Name = "DGVR1";
		this.DGVR1.ReadOnly = true;
		this.DGVR1.RowHeadersWidth = 24;
		this.DGVR1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVR4 = this.DGVR1;
		size = new System.Drawing.Size(563, 132);
		dGVR4.Size = size;
		this.DGVR1.TabIndex = 95;
		this.TabPage3.Controls.Add(this.DGVR2);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(28, 4);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		size = new System.Drawing.Size(563, 132);
		tabPage8.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "3";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.DGVR2.AllowUserToAddRows = false;
		this.DGVR2.AllowUserToDeleteRows = false;
		this.DGVR2.AllowUserToResizeRows = false;
		this.DGVR2.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVR2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVR5 = this.DGVR2;
		location = new System.Drawing.Point(0, 1);
		dGVR5.Location = location;
		this.DGVR2.Name = "DGVR2";
		this.DGVR2.ReadOnly = true;
		this.DGVR2.RowHeadersWidth = 24;
		this.DGVR2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVR6 = this.DGVR2;
		size = new System.Drawing.Size(563, 132);
		dGVR6.Size = size;
		this.DGVR2.TabIndex = 95;
		this.TabPage4.Controls.Add(this.DGVR3);
		System.Windows.Forms.TabPage tabPage9 = this.TabPage4;
		location = new System.Drawing.Point(28, 4);
		tabPage9.Location = location;
		this.TabPage4.Name = "TabPage4";
		System.Windows.Forms.TabPage tabPage10 = this.TabPage4;
		size = new System.Drawing.Size(563, 132);
		tabPage10.Size = size;
		this.TabPage4.TabIndex = 3;
		this.TabPage4.Text = "4";
		this.TabPage4.UseVisualStyleBackColor = true;
		this.DGVR3.AllowUserToAddRows = false;
		this.DGVR3.AllowUserToDeleteRows = false;
		this.DGVR3.AllowUserToResizeRows = false;
		this.DGVR3.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVR3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVR7 = this.DGVR3;
		location = new System.Drawing.Point(0, 1);
		dGVR7.Location = location;
		this.DGVR3.Name = "DGVR3";
		this.DGVR3.ReadOnly = true;
		this.DGVR3.RowHeadersWidth = 24;
		this.DGVR3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVR8 = this.DGVR3;
		size = new System.Drawing.Size(563, 132);
		dGVR8.Size = size;
		this.DGVR3.TabIndex = 95;
		this.DGVReP.AllowUserToAddRows = false;
		this.DGVReP.AllowUserToDeleteRows = false;
		this.DGVReP.AllowUserToResizeRows = false;
		this.DGVReP.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVReP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVReP = this.DGVReP;
		location = new System.Drawing.Point(728, 175);
		dGVReP.Location = location;
		this.DGVReP.Name = "DGVReP";
		this.DGVReP.ReadOnly = true;
		this.DGVReP.RowHeadersWidth = 24;
		this.DGVReP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVReP2 = this.DGVReP;
		size = new System.Drawing.Size(191, 143);
		dGVReP2.Size = size;
		this.DGVReP.TabIndex = 104;
		this.DGVReP.Visible = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label8;
		location = new System.Drawing.Point(118, 247);
		label35.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label36 = this.Label8;
		size = new System.Drawing.Size(28, 13);
		label36.Size = size;
		this.Label8.TabIndex = 44;
		this.Label8.Text = "y el";
		this.DTPHastaRnE.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaRnE = this.DTPHastaRnE;
		location = new System.Drawing.Point(152, 243);
		dTPHastaRnE.Location = location;
		this.DTPHastaRnE.Name = "DTPHastaRnE";
		System.Windows.Forms.DateTimePicker dTPHastaRnE2 = this.DTPHastaRnE;
		size = new System.Drawing.Size(105, 21);
		dTPHastaRnE2.Size = size;
		this.DTPHastaRnE.TabIndex = 43;
		this.DTPDesdeRnE.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeRnE = this.DTPDesdeRnE;
		location = new System.Drawing.Point(152, 220);
		dTPDesdeRnE.Location = location;
		this.DTPDesdeRnE.Name = "DTPDesdeRnE";
		System.Windows.Forms.DateTimePicker dTPDesdeRnE2 = this.DTPDesdeRnE;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeRnE2.Size = size;
		this.DTPDesdeRnE.TabIndex = 42;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label7;
		location = new System.Drawing.Point(11, 224);
		label37.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label38 = this.Label7;
		size = new System.Drawing.Size(135, 13);
		label38.Size = size;
		this.Label7.TabIndex = 41;
		this.Label7.Text = "comprendidos entre el";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label5;
		location = new System.Drawing.Point(45, 26);
		label39.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label40 = this.Label5;
		size = new System.Drawing.Size(85, 13);
		label40.Size = size;
		this.Label5.TabIndex = 115;
		this.Label5.Text = "Modalidad 1";
		this.LSensib.AutoSize = true;
		this.LSensib.BackColor = System.Drawing.Color.Transparent;
		this.LSensib.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lSensib = this.LSensib;
		location = new System.Drawing.Point(73, 496);
		lSensib.Location = location;
		this.LSensib.Name = "LSensib";
		System.Windows.Forms.Label lSensib2 = this.LSensib;
		size = new System.Drawing.Size(85, 13);
		lSensib2.Size = size;
		this.LSensib.TabIndex = 116;
		this.LSensib.Text = "Modalidad 3";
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
		this.LRpr.AutoSize = true;
		this.LRpr.BackColor = System.Drawing.Color.Transparent;
		this.LRpr.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lRpr = this.LRpr;
		location = new System.Drawing.Point(41, 363);
		lRpr.Location = location;
		this.LRpr.Name = "LRpr";
		System.Windows.Forms.Label lRpr2 = this.LRpr;
		size = new System.Drawing.Size(85, 13);
		lRpr2.Size = size;
		this.LRpr.TabIndex = 185;
		this.LRpr.Text = "Modalidad 2";
		this.PRpr.BackColor = System.Drawing.Color.Transparent;
		this.PRpr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PRpr.Controls.Add(this.TBCriterio2);
		this.PRpr.Controls.Add(this.Label28);
		this.PRpr.Controls.Add(this.Label26);
		this.PRpr.Controls.Add(this._DGVPrefijados2);
		this.PRpr.Controls.Add(this._BBorrarV);
		this.PRpr.Controls.Add(this.GroupBox5);
		this.PRpr.Controls.Add(this.GroupBox4);
		this.PRpr.Controls.Add(this.DGVSeleccionV);
		this.PRpr.Controls.Add(this._BGenerarV);
		this.PRpr.Controls.Add(this._BMesVS);
		this.PRpr.Controls.Add(this._BMesVA);
		this.PRpr.Controls.Add(this._BMesV);
		this.PRpr.Controls.Add(this.LYel);
		this.PRpr.Controls.Add(this.DTPHastaV);
		this.PRpr.Controls.Add(this.DTPDesdeV);
		this.PRpr.Controls.Add(this.LComp);
		System.Windows.Forms.Panel pRpr = this.PRpr;
		location = new System.Drawing.Point(21, 370);
		pRpr.Location = location;
		this.PRpr.Name = "PRpr";
		System.Windows.Forms.Panel pRpr2 = this.PRpr;
		size = new System.Drawing.Size(964, 302);
		pRpr2.Size = size;
		this.PRpr.TabIndex = 184;
		System.Windows.Forms.TextBox tBCriterio3 = this.TBCriterio2;
		location = new System.Drawing.Point(449, 5);
		tBCriterio3.Location = location;
		this.TBCriterio2.MaxLength = 50;
		this.TBCriterio2.Name = "TBCriterio2";
		System.Windows.Forms.TextBox tBCriterio4 = this.TBCriterio2;
		size = new System.Drawing.Size(165, 21);
		tBCriterio4.Size = size;
		this.TBCriterio2.TabIndex = 286;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label28;
		location = new System.Drawing.Point(395, 8);
		label41.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label42 = this.Label28;
		size = new System.Drawing.Size(50, 13);
		label42.Size = size;
		this.Label28.TabIndex = 285;
		this.Label28.Text = "Criterio";
		this.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label43 = this.Label26;
		location = new System.Drawing.Point(15, 14);
		label43.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label44 = this.Label26;
		size = new System.Drawing.Size(306, 15);
		label44.Size = size;
		this.Label26.TabIndex = 280;
		this.Label26.Text = "Criterios definidos";
		this.Label26.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._DGVPrefijados2.AllowUserToAddRows = false;
		this._DGVPrefijados2.AllowUserToDeleteRows = false;
		this._DGVPrefijados2.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPrefijados2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVPrefijados2.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVPrefijados5 = this._DGVPrefijados2;
		location = new System.Drawing.Point(15, 28);
		dGVPrefijados5.Location = location;
		this._DGVPrefijados2.Name = "DGVPrefijados2";
		this._DGVPrefijados2.ReadOnly = true;
		this._DGVPrefijados2.RowHeadersVisible = false;
		this._DGVPrefijados2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPrefijados2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPrefijados6 = this._DGVPrefijados2;
		size = new System.Drawing.Size(306, 113);
		dGVPrefijados6.Size = size;
		this._DGVPrefijados2.TabIndex = 279;
		this._BBorrarV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBorrarV = this._BBorrarV;
		location = new System.Drawing.Point(219, 240);
		bBorrarV.Location = location;
		this._BBorrarV.Name = "BBorrarV";
		System.Windows.Forms.Button bBorrarV2 = this._BBorrarV;
		size = new System.Drawing.Size(76, 24);
		bBorrarV2.Size = size;
		this._BBorrarV.TabIndex = 278;
		this._BBorrarV.Text = "Borrar";
		this._BBorrarV.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.RBF23);
		this.GroupBox5.Controls.Add(this.RBF22);
		this.GroupBox5.Controls.Add(this.RBF21);
		this.GroupBox5.Controls.Add(this.TBHoja2);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.TBNombre2);
		this.GroupBox5.Controls.Add(this.Label6);
		this.GroupBox5.Controls.Add(this._BRuta2);
		this.GroupBox5.Controls.Add(this.TBUbicacion2);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.Label4);
		this.GroupBox5.Controls.Add(this._CBExamen);
		this.GroupBox5.Controls.Add(this.Label23);
		this.GroupBox5.Controls.Add(this.CBVContenido1);
		this.GroupBox5.Controls.Add(this._CBVElemento1);
		this.GroupBox5.Controls.Add(this.Label22);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(356, 36);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(594, 106);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 277;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Composición";
		this.RBF23.AutoSize = true;
		System.Windows.Forms.RadioButton rBF7 = this.RBF23;
		location = new System.Drawing.Point(511, 83);
		rBF7.Location = location;
		this.RBF23.Name = "RBF23";
		System.Windows.Forms.RadioButton rBF8 = this.RBF23;
		size = new System.Drawing.Size(83, 17);
		rBF8.Size = size;
		this.RBF23.TabIndex = 279;
		this.RBF23.Text = "Formato 3";
		this.RBF23.UseVisualStyleBackColor = true;
		this.RBF22.AutoSize = true;
		System.Windows.Forms.RadioButton rBF9 = this.RBF22;
		location = new System.Drawing.Point(511, 67);
		rBF9.Location = location;
		this.RBF22.Name = "RBF22";
		System.Windows.Forms.RadioButton rBF10 = this.RBF22;
		size = new System.Drawing.Size(83, 17);
		rBF10.Size = size;
		this.RBF22.TabIndex = 278;
		this.RBF22.Text = "Formato 2";
		this.RBF22.UseVisualStyleBackColor = true;
		this.RBF21.AutoSize = true;
		this.RBF21.Checked = true;
		System.Windows.Forms.RadioButton rBF11 = this.RBF21;
		location = new System.Drawing.Point(511, 51);
		rBF11.Location = location;
		this.RBF21.Name = "RBF21";
		System.Windows.Forms.RadioButton rBF12 = this.RBF21;
		size = new System.Drawing.Size(83, 17);
		rBF12.Size = size;
		this.RBF21.TabIndex = 277;
		this.RBF21.TabStop = true;
		this.RBF21.Text = "Formato 1";
		this.RBF21.UseVisualStyleBackColor = true;
		this.TBHoja2.BackColor = System.Drawing.SystemColors.Control;
		this.TBHoja2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHoja2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHoja3 = this.TBHoja2;
		location = new System.Drawing.Point(418, 66);
		tBHoja3.Location = location;
		this.TBHoja2.MaxLength = 50;
		this.TBHoja2.Name = "TBHoja2";
		System.Windows.Forms.TextBox tBHoja4 = this.TBHoja2;
		size = new System.Drawing.Size(82, 23);
		tBHoja4.Size = size;
		this.TBHoja2.TabIndex = 74;
		this.TBHoja2.Text = "Hoja1";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label11;
		location = new System.Drawing.Point(415, 51);
		label45.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label46 = this.Label11;
		size = new System.Drawing.Size(33, 13);
		label46.Size = size;
		this.Label11.TabIndex = 73;
		this.Label11.Text = "Hoja";
		this.TBNombre2.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre3 = this.TBNombre2;
		location = new System.Drawing.Point(157, 66);
		tBNombre3.Location = location;
		this.TBNombre2.MaxLength = 50;
		this.TBNombre2.Name = "TBNombre2";
		System.Windows.Forms.TextBox tBNombre4 = this.TBNombre2;
		size = new System.Drawing.Size(245, 23);
		tBNombre4.Size = size;
		this.TBNombre2.TabIndex = 72;
		this.TBNombre2.Text = "Dialisis.xls";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label6;
		location = new System.Drawing.Point(154, 51);
		label47.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label48 = this.Label6;
		size = new System.Drawing.Size(52, 13);
		label48.Size = size;
		this.Label6.TabIndex = 71;
		this.Label6.Text = "Nombre";
		this._BRuta2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRuta = this._BRuta2;
		location = new System.Drawing.Point(113, 65);
		bRuta.Location = location;
		this._BRuta2.Name = "BRuta2";
		System.Windows.Forms.Button bRuta2 = this._BRuta2;
		size = new System.Drawing.Size(28, 25);
		bRuta2.Size = size;
		this._BRuta2.TabIndex = 70;
		this._BRuta2.Text = "...";
		this._BRuta2.UseVisualStyleBackColor = true;
		this.TBUbicacion2.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacion2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacion2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacion3 = this.TBUbicacion2;
		location = new System.Drawing.Point(8, 66);
		tBUbicacion3.Location = location;
		this.TBUbicacion2.MaxLength = 50;
		this.TBUbicacion2.Name = "TBUbicacion2";
		System.Windows.Forms.TextBox tBUbicacion4 = this.TBUbicacion2;
		size = new System.Drawing.Size(103, 23);
		tBUbicacion4.Size = size;
		this.TBUbicacion2.TabIndex = 69;
		this.TBUbicacion2.Text = "C:\\Nobel1.0";
		System.Windows.Forms.Label label49 = this.Label2;
		location = new System.Drawing.Point(266, 20);
		label49.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label50 = this.Label2;
		size = new System.Drawing.Size(8, 17);
		label50.Size = size;
		this.Label2.TabIndex = 276;
		this.Label2.Text = ",";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label4;
		location = new System.Drawing.Point(5, 51);
		label51.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label52 = this.Label4;
		size = new System.Drawing.Size(61, 13);
		label52.Size = size;
		this.Label4.TabIndex = 68;
		this.Label4.Text = "Ubicación";
		this._CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamen.FormattingEnabled = true;
		this._CBExamen.Items.AddRange(new object[5] { "", "RPR", "TBC", "Diálisis", "Derivados" });
		System.Windows.Forms.ComboBox cBExamen = this._CBExamen;
		location = new System.Drawing.Point(176, 16);
		cBExamen.Location = location;
		this._CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this._CBExamen;
		size = new System.Drawing.Size(89, 21);
		cBExamen2.Size = size;
		this._CBExamen.TabIndex = 275;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label23;
		location = new System.Drawing.Point(6, 20);
		label53.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label54 = this.Label23;
		size = new System.Drawing.Size(168, 13);
		label54.Size = size;
		this.Label23.TabIndex = 90;
		this.Label23.Text = "Listado de Pacientes con";
		this.CBVContenido1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBVContenido1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBVContenido = this.CBVContenido1;
		location = new System.Drawing.Point(390, 16);
		cBVContenido.Location = location;
		this.CBVContenido1.Name = "CBVContenido1";
		System.Windows.Forms.ComboBox cBVContenido2 = this.CBVContenido1;
		size = new System.Drawing.Size(156, 21);
		cBVContenido2.Size = size;
		this.CBVContenido1.TabIndex = 133;
		this._CBVElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBVElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBVElemento = this._CBVElemento1;
		location = new System.Drawing.Point(275, 16);
		cBVElemento.Location = location;
		this._CBVElemento1.Name = "CBVElemento1";
		System.Windows.Forms.ComboBox cBVElemento2 = this._CBVElemento1;
		size = new System.Drawing.Size(111, 21);
		cBVElemento2.Size = size;
		this._CBVElemento1.TabIndex = 30;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label22;
		location = new System.Drawing.Point(548, 19);
		label55.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label56 = this.Label22;
		size = new System.Drawing.Size(11, 13);
		label56.Size = size;
		this.Label22.TabIndex = 92;
		this.Label22.Text = ";";
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.CBElementoM2);
		this.GroupBox4.Controls.Add(this._BPrepararV);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(87, 229);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(124, 67);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 132;
		this.GroupBox4.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label3;
		location = new System.Drawing.Point(5, 17);
		label57.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label58 = this.Label3;
		size = new System.Drawing.Size(60, 13);
		label58.Size = size;
		this.Label3.TabIndex = 278;
		this.Label3.Text = "Elemento";
		this.CBElementoM2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElementoM2.FormattingEnabled = true;
		this.CBElementoM2.Items.AddRange(new object[5] { "", "8", "9", "10", "11" });
		System.Windows.Forms.ComboBox cBElementoM = this.CBElementoM2;
		location = new System.Drawing.Point(65, 13);
		cBElementoM.Location = location;
		this.CBElementoM2.Name = "CBElementoM2";
		System.Windows.Forms.ComboBox cBElementoM2 = this.CBElementoM2;
		size = new System.Drawing.Size(48, 21);
		cBElementoM2.Size = size;
		this.CBElementoM2.TabIndex = 277;
		this._BPrepararV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPrepararV = this._BPrepararV;
		location = new System.Drawing.Point(37, 37);
		bPrepararV.Location = location;
		this._BPrepararV.Name = "BPrepararV";
		System.Windows.Forms.Button bPrepararV2 = this._BPrepararV;
		size = new System.Drawing.Size(76, 24);
		bPrepararV2.Size = size;
		this._BPrepararV.TabIndex = 83;
		this._BPrepararV.Text = "Preparar";
		this._BPrepararV.UseVisualStyleBackColor = true;
		this.DGVSeleccionV.AllowUserToAddRows = false;
		this.DGVSeleccionV.AllowUserToDeleteRows = false;
		this.DGVSeleccionV.AllowUserToResizeRows = false;
		this.DGVSeleccionV.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVSeleccionV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccionV = this.DGVSeleccionV;
		location = new System.Drawing.Point(355, 158);
		dGVSeleccionV.Location = location;
		this.DGVSeleccionV.Name = "DGVSeleccionV";
		this.DGVSeleccionV.ReadOnly = true;
		this.DGVSeleccionV.RowHeadersWidth = 24;
		this.DGVSeleccionV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccionV2 = this.DGVSeleccionV;
		size = new System.Drawing.Size(595, 132);
		dGVSeleccionV2.Size = size;
		this.DGVSeleccionV.TabIndex = 94;
		this._BGenerarV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGenerarV = this._BGenerarV;
		location = new System.Drawing.Point(219, 266);
		bGenerarV.Location = location;
		this._BGenerarV.Name = "BGenerarV";
		System.Windows.Forms.Button bGenerarV2 = this._BGenerarV;
		size = new System.Drawing.Size(76, 24);
		bGenerarV2.Size = size;
		this._BGenerarV.TabIndex = 97;
		this._BGenerarV.Text = "Actualizar";
		this._BGenerarV.UseVisualStyleBackColor = true;
		this._BMesVS.BackColor = System.Drawing.Color.LightYellow;
		this._BMesVS.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesVS = this._BMesVS;
		location = new System.Drawing.Point(236, 207);
		bMesVS.Location = location;
		this._BMesVS.Name = "BMesVS";
		System.Windows.Forms.Button bMesVS2 = this._BMesVS;
		size = new System.Drawing.Size(25, 23);
		bMesVS2.Size = size;
		this._BMesVS.TabIndex = 126;
		this._BMesVS.Text = ">";
		this._BMesVS.UseVisualStyleBackColor = false;
		this._BMesVA.BackColor = System.Drawing.Color.LightYellow;
		this._BMesVA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesVA = this._BMesVA;
		location = new System.Drawing.Point(150, 207);
		bMesVA.Location = location;
		this._BMesVA.Name = "BMesVA";
		System.Windows.Forms.Button bMesVA2 = this._BMesVA;
		size = new System.Drawing.Size(25, 23);
		bMesVA2.Size = size;
		this._BMesVA.TabIndex = 125;
		this._BMesVA.Text = "<";
		this._BMesVA.UseVisualStyleBackColor = false;
		this._BMesV.BackColor = System.Drawing.Color.LightYellow;
		this._BMesV.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesV = this._BMesV;
		location = new System.Drawing.Point(176, 207);
		bMesV.Location = location;
		this._BMesV.Name = "BMesV";
		System.Windows.Forms.Button bMesV2 = this._BMesV;
		size = new System.Drawing.Size(59, 23);
		bMesV2.Size = size;
		this._BMesV.TabIndex = 124;
		this._BMesV.Text = "este mes";
		this._BMesV.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMesV.UseVisualStyleBackColor = false;
		this.LYel.AutoSize = true;
		System.Windows.Forms.Label lYel = this.LYel;
		location = new System.Drawing.Point(119, 187);
		lYel.Location = location;
		this.LYel.Name = "LYel";
		System.Windows.Forms.Label lYel2 = this.LYel;
		size = new System.Drawing.Size(28, 13);
		lYel2.Size = size;
		this.LYel.TabIndex = 44;
		this.LYel.Text = "y el";
		this.DTPHastaV.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaV = this.DTPHastaV;
		location = new System.Drawing.Point(153, 182);
		dTPHastaV.Location = location;
		this.DTPHastaV.Name = "DTPHastaV";
		System.Windows.Forms.DateTimePicker dTPHastaV2 = this.DTPHastaV;
		size = new System.Drawing.Size(105, 21);
		dTPHastaV2.Size = size;
		this.DTPHastaV.TabIndex = 43;
		this.DTPDesdeV.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeV = this.DTPDesdeV;
		location = new System.Drawing.Point(153, 159);
		dTPDesdeV.Location = location;
		this.DTPDesdeV.Name = "DTPDesdeV";
		System.Windows.Forms.DateTimePicker dTPDesdeV2 = this.DTPDesdeV;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeV2.Size = size;
		this.DTPDesdeV.TabIndex = 42;
		this.LComp.AutoSize = true;
		System.Windows.Forms.Label lComp = this.LComp;
		location = new System.Drawing.Point(12, 163);
		lComp.Location = location;
		this.LComp.Name = "LComp";
		System.Windows.Forms.Label lComp2 = this.LComp;
		size = new System.Drawing.Size(135, 13);
		lComp2.Size = size;
		this.LComp.TabIndex = 41;
		this.LComp.Text = "comprendidos entre el";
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.LRpr);
		this.Controls.Add(this.PRpr);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.LSensib);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.PRnE);
		this.Controls.Add(this.PSensib);
		this.Controls.Add(this.MSPrincipal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu42_EstadisticaEspecifica";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Estadística Específica";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.PSensib.ResumeLayout(false);
		this.PSensib.PerformLayout();
		this.PRnE.ResumeLayout(false);
		this.PRnE.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados0).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVR0).EndInit();
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVR1).EndInit();
		this.TabPage3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVR2).EndInit();
		this.TabPage4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVR3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVReP).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.PRpr.ResumeLayout(false);
		this.PRpr.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados2).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionV).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void EstadisticaEsp_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Estadística Específica]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Estadística Específica]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		exs = ExsHab();
		componentes = new string[checked(exs + 1), 26];
		FijarColumnas();
		LeerElementos();
		LeerDesglosables();
		LeerParametrizacion();
		LeerPrefijados();
		LeerDerivados("9");
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			ruta0 = "C:\\nobel1.0\\informes";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			ruta0 = "C:\\neolab2.0\\informes";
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

	private void EstadisticasEsp_Activated(object sender, EventArgs e)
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
			TSMIEspecifica.Enabled = false;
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

	public void LeerDerivados(string seccion)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE seccion= '" + seccion + "' AND habilitado= 1", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						derivados = (string[])Utils.CopyArray(derivados, new string[num + 1]);
						derivados[num] = oleDbDataReader["codigo"].ToString();
						num++;
					}
				}
			}
		}
	}

	private void BConfigurar_Click(object sender, EventArgs e)
	{
		Actualizar();
		MyProject.Forms.Ventana_RelacionesEst.ShowDialog();
	}

	private void BPrepararRnE_Click(object sender, EventArgs e)
	{
		switch (CBRem.Text)
		{
		case "Rem 18A":
			if (RBF1.Checked)
			{
				PrepararRnEDetallada();
			}
			if (RBF2.Checked)
			{
				PrepararRnE();
			}
			if (RBF3.Checked)
			{
				PrepararRnE();
			}
			break;
		case "Rem 11A":
			if (RBF1.Checked)
			{
				Preparar2(8);
			}
			if (RBF2.Checked)
			{
				Preparar2(9);
			}
			if (RBF3.Checked)
			{
				Preparar2Compuesta();
			}
			break;
		case "Rem 11G":
			if (RBF1.Checked)
			{
				Preparar2G(8);
			}
			if (RBF2.Checked)
			{
				Preparar2G(9);
			}
			break;
		case "Rem 17A":
			if (RBF1.Checked)
			{
				PrepararRnE17();
			}
			if (RBF2.Checked)
			{
				PrepararRnE17();
			}
			if (RBF3.Checked)
			{
				PrepararRnE17Compuesta();
			}
			break;
		case "Rem 10":
			MessageBox.Show("Opción en preparación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			break;
		case "Propia":
			if (RBF2.Checked)
			{
				PrepararPlanillaPropia();
			}
			break;
		case "Específica":
			PrepararPlanillaEspecifica();
			break;
		}
	}

	private void BGenerarRnE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBRem.Text, "", TextCompare: false) == 0 || ((Operators.CompareString(TBUbicacion.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)))
		{
			return;
		}
		if (Operators.CompareString(TBHoja.Text, "", TextCompare: false) == 0)
		{
			TBHoja.Text = "Hoja1";
		}
		try
		{
			BGenerar.Enabled = false;
			switch (CBRem.Text)
			{
			case "Rem 18A":
				if (RBF1.Checked)
				{
					ModificarPlanillaDetallada();
				}
				if (RBF2.Checked)
				{
					ModificarPlanilla();
				}
				if (RBF3.Checked)
				{
					ModificarPlanilla();
				}
				break;
			case "Rem 11A":
				if (RBF1.Checked)
				{
					Modificar2(8);
				}
				if (RBF2.Checked)
				{
					Modificar2N(9);
				}
				if (RBF3.Checked)
				{
					Generar2Compuesta();
				}
				break;
			case "Rem 11G":
				if (RBF1.Checked)
				{
					Modificar2G(8);
				}
				if (RBF2.Checked)
				{
					Modificar2NG(9);
				}
				break;
			case "Rem 17A":
				if (RBF1.Checked)
				{
					ModificarPlanilla17();
				}
				if (RBF2.Checked)
				{
					ModificarPlanilla17();
				}
				if (RBF3.Checked)
				{
					ModificarPlanilla17Compuesta();
				}
				break;
			case "Rem 10":
				MessageBox.Show("Opción en preparación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				break;
			case "Propia":
				if (!RBF2.Checked)
				{
					break;
				}
				if ((Operators.CompareString(CBColumnaC.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBColumnaT.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("debe identificar columnas a utilizar de la planilla!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					BGenerar.Enabled = true;
					if (Operators.CompareString(CBColumnaC.Text, "", TextCompare: false) == 0)
					{
						CBColumnaC.Focus();
					}
					if (Operators.CompareString(CBColumnaT.Text, "", TextCompare: false) == 0)
					{
						CBColumnaT.Focus();
					}
					return;
				}
				ModificarPlanillaPropia();
				break;
			case "Específica":
				if ((Operators.CompareString(CBColumnaC.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBColumnaT.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("debe identificar columnas a utilizar de la planilla!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					BGenerar.Enabled = true;
					if (Operators.CompareString(CBColumnaC.Text, "", TextCompare: false) == 0)
					{
						CBColumnaC.Focus();
					}
					if (Operators.CompareString(CBColumnaT.Text, "", TextCompare: false) == 0)
					{
						CBColumnaT.Focus();
					}
					return;
				}
				ModificarPlanillaEspecifica();
				break;
			}
			MessageBox.Show(TBNombre.Text + " ha sido actualizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			BGenerar.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al modificar planilla", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			BGenerar.Enabled = true;
			TSPB.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	private void BEjecutar_Click(object sender, EventArgs e)
	{
		string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
		string index = TBHoja.Text;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[index];
		checked
		{
			int num = DGVPrefijados1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				TSPB.Value = (int)Math.Round((double)num2 / (double)DGVPrefijados1.RowCount * 100.0);
				if (Operators.ConditionalCompareObjectEqual(DGVPrefijados1.Rows[num2].Cells[4].Value, true, TextCompare: false))
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'EE" + DGVPrefijados1.Rows[num2].Cells[0].Value.ToString() + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							CBEElemento1.Text = oleDbDataReader["item1"].ToString();
							CBEContenido1.Text = oleDbDataReader["item2"].ToString();
							CBRem.Text = oleDbDataReader["item3"].ToString();
							TBNombre.Text = oleDbDataReader["item4"].ToString();
							TBUbicacion.Text = oleDbDataReader["item5"].ToString();
							TBHoja.Text = oleDbDataReader["item6"].ToString();
							if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F1", TextCompare: false) == 0)
							{
								RBF1.Checked = true;
							}
							if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F2", TextCompare: false) == 0)
							{
								RBF2.Checked = true;
							}
							if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F3", TextCompare: false) == 0)
							{
								RBF3.Checked = true;
							}
							string str = oleDbDataReader["item8"].ToString();
							if (Operators.CompareString(Strings.Mid(str, 1, 1), "1", TextCompare: false) == 0)
							{
								RBTodos.Checked = true;
							}
							if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
							{
								RBValidados.Checked = true;
							}
							CBColumnaC.Text = oleDbDataReader["item9"].ToString();
							CBColumnaT.Text = oleDbDataReader["item10"].ToString();
							if (Operators.CompareString(oleDbDataReader["item11"].ToString(), "0", TextCompare: false) == 0)
							{
								CHActFec.Checked = false;
							}
							if (Operators.CompareString(oleDbDataReader["item11"].ToString(), "1", TextCompare: false) == 0)
							{
								CHActFec.Checked = true;
							}
							TBCriterio1.Text = oleDbDataReader["item50"].ToString();
							PrepararPlanillaEspecifica();
							int num5 = Array.IndexOf(col, CBColumnaC.Text);
							int num6 = Array.IndexOf(col, CBColumnaT.Text);
							string[] array = new string[DGVR0.Rows.Count + 1];
							int[] array2 = new int[DGVR0.Rows.Count + 1];
							int num7 = DGVR0.Rows.Count - 1;
							int num8 = 0;
							while (true)
							{
								int num9 = num8;
								num4 = num7;
								if (num9 > num4)
								{
									break;
								}
								array[num8] = Conversions.ToString(DGVR0.Rows[num8].Cells[0].Value);
								array2[num8] = Conversions.ToInteger(DGVR0.Rows[num8].Cells[2].Value);
								num8++;
							}
							int num10 = 1;
							bool flag = false;
							while (!flag)
							{
								string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num10, num5], null, "Value", new object[0], null, null, null));
								if (Operators.CompareString(text, "", TextCompare: false) != 0 && Operators.CompareString(Strings.Mid(text, 1, 2), "03", TextCompare: false) == 0)
								{
									string text2 = FormulaDe(text);
									int num11 = 0;
									if (Operators.CompareString(text2, "", TextCompare: false) != 0)
									{
										string[] array3 = text2.Split(';');
										int num12 = 0;
										int num14;
										do
										{
											if (Operators.CompareString(array3[num12], "", TextCompare: false) != 0)
											{
												int num13 = Array.IndexOf(array, array3[num12]);
												if (num13 != -1 && Versioned.IsNumeric(array3[num12 + 1]))
												{
													num11 += array2[num13] * Conversions.ToInteger(array3[num12 + 1]);
												}
											}
											num12 += 2;
											num14 = num12;
											num4 = 48;
										}
										while (num14 <= num4);
									}
									worksheet.Cells[num10, num6] = num11;
								}
								num10++;
								if (num10 == 383)
								{
									flag = true;
								}
							}
						}
					}
				}
				num2++;
			}
			TSPB.Value = 0;
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	private void BPrepararV_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBExamen.Text, "Diálisis", TextCompare: false) == 0)
		{
			if (RBF21.Checked)
			{
				PrepararRPR(16);
			}
			if (RBF22.Checked)
			{
				PrepararTodoDialisis();
			}
		}
		else if (Operators.CompareString(CBExamen.Text, "Derivados", TextCompare: false) == 0)
		{
			PrepararDerivados();
		}
		else if (Versioned.IsNumeric(CBElementoM2.Text))
		{
			PrepararRPR(Conversions.ToInteger(CBElementoM2.Text));
		}
	}

	private void BGenerarV_Click(object sender, EventArgs e)
	{
		try
		{
			BGenerarV.Enabled = false;
			if (Operators.CompareString(CBExamen.Text, "Diálisis", TextCompare: false) == 0)
			{
				if (RBF21.Checked)
				{
					if (NumerodeLineas(TBNombre2.Text) == -1)
					{
						ModificarPlanillaListado(TBNombre2.Text);
					}
					else
					{
						ModificarPlanillaListado0(TBNombre2.Text);
					}
				}
				if (RBF22.Checked)
				{
					ModificarPlanillaPerfil(TBNombre2.Text);
				}
				MessageBox.Show(TBNombre2.Text + " ha sido actualizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (Operators.CompareString(CBExamen.Text, "Derivados", TextCompare: false) == 0)
			{
				ModificarPlanillaDerivados();
			}
			else if (Versioned.IsNumeric(CBElementoM2.Text))
			{
				GenerarRPR(Conversions.ToInteger(CBElementoM2.Text));
			}
			BGenerarV.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al generar planilla", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			BGenerarV.Enabled = true;
			TSPB.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	private void BBorrarV_Click(object sender, EventArgs e)
	{
		BBorrarV.Enabled = false;
		if (Operators.CompareString(CBExamen.Text, "Diálisis", TextCompare: false) == 0)
		{
			BorrarPlanillaListadoDialisis(TBNombre2.Text);
			MessageBox.Show("El contenido de " + TBNombre2.Text + " ha sido borrado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		if (Operators.CompareString(CBExamen.Text, "Derivados", TextCompare: false) == 0)
		{
			BorrarPlanillaListadoDerivados(TBNombre2.Text);
			MessageBox.Show("El contenido de " + TBNombre2.Text + " ha sido borrado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		BBorrarV.Enabled = true;
	}

	private void BRuta_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBUbicacion.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text;
			TBNombre.Text = MyProject.Forms.Ventana_Archivos.TBImagen.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
	}

	private void BRuta2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBUbicacion2.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text;
			TBNombre2.Text = MyProject.Forms.Ventana_Archivos.TBImagen.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
	}

	private void BMes_Click(object sender, EventArgs e)
	{
		DateTime value = Conversions.ToDate("01." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		string text = default;
		if (DateAndTime.Now.Month == 2)
		{
			text = "28";
		}
		if ((DateAndTime.Now.Month == 4) | (DateAndTime.Now.Month == 6) | (DateAndTime.Now.Month == 9) | (DateAndTime.Now.Month == 11))
		{
			text = "30";
		}
		if ((DateAndTime.Now.Month == 1) | (DateAndTime.Now.Month == 3) | (DateAndTime.Now.Month == 5) | (DateAndTime.Now.Month == 7) | (DateAndTime.Now.Month == 8) | (DateAndTime.Now.Month == 10) | (DateAndTime.Now.Month == 12))
		{
			text = "31";
		}
		DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		DTPDesdeRnE.Value = value;
		DTPHastaRnE.Value = value2;
	}

	private void BMesA_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeRnE.Value.Year;
		checked
		{
			int num2 = DTPDesdeRnE.Value.Month - 1;
			if (num2 == 0)
			{
				num2 = 12;
				num--;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeRnE.Value = value;
			DTPHastaRnE.Value = value2;
		}
	}

	private void BMesS_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeRnE.Value.Year;
		checked
		{
			int num2 = DTPDesdeRnE.Value.Month + 1;
			if (num2 == 13)
			{
				num2 = 1;
				num++;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeRnE.Value = value;
			DTPHastaRnE.Value = value2;
		}
	}

	private void BMesV_Click(object sender, EventArgs e)
	{
		DateTime value = Conversions.ToDate("01." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		string text = default;
		if (DateAndTime.Now.Month == 2)
		{
			text = "28";
		}
		if ((DateAndTime.Now.Month == 4) | (DateAndTime.Now.Month == 6) | (DateAndTime.Now.Month == 9) | (DateAndTime.Now.Month == 11))
		{
			text = "30";
		}
		if ((DateAndTime.Now.Month == 1) | (DateAndTime.Now.Month == 3) | (DateAndTime.Now.Month == 5) | (DateAndTime.Now.Month == 7) | (DateAndTime.Now.Month == 8) | (DateAndTime.Now.Month == 10) | (DateAndTime.Now.Month == 12))
		{
			text = "31";
		}
		DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		DTPDesdeV.Value = value;
		DTPHastaV.Value = value2;
	}

	private void BMesVA_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeV.Value.Year;
		checked
		{
			int num2 = DTPDesdeV.Value.Month - 1;
			if (num2 == 0)
			{
				num2 = 12;
				num--;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeV.Value = value;
			DTPHastaV.Value = value2;
		}
	}

	private void BMesVS_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeV.Value.Year;
		checked
		{
			int num2 = DTPDesdeV.Value.Month + 1;
			if (num2 == 13)
			{
				num2 = 1;
				num++;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeV.Value = value;
			DTPHastaV.Value = value2;
		}
	}

	private void CBEElementos_SelectedValueChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			return;
		}
		CBEContenido1.Items.Clear();
		CBEContenido1.Items.Add("");
		if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM agrupacionesL WHERE numero= 1 ORDER BY nombre", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						CBEContenido1.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
				return;
			}
		}
		int num = NumeroDe(CBEElemento1.Text);
		string cmdText;
		if (num == 1)
		{
			cmdText = "SELECT nombre FROM elementos1L ORDER BY nombre";
		}
		else if (num < 100)
		{
			cmdText = "SELECT nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre";
		}
		else
		{
			num = checked(num - 100);
			cmdText = "SELECT compacto AS nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " GROUP BY compacto ORDER BY compacto";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					CBEContenido1.Items.Add(oleDbDataReader2["nombre"].ToString());
				}
			}
		}
	}

	private void CBVElementos_SelectedValueChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			return;
		}
		CBVContenido1.Items.Clear();
		CBVContenido1.Items.Add("");
		if (Operators.CompareString(CBVElemento1.Text, "Agrupación", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM agrupacionesL WHERE numero= 1 ORDER BY nombre", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						CBVContenido1.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
				return;
			}
		}
		int num = NumeroDe(CBVElemento1.Text);
		string cmdText = ((num != 1) ? ("SELECT nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre") : "SELECT nombre FROM elementos1L ORDER BY nombre");
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					CBVContenido1.Items.Add(oleDbDataReader2["nombre"].ToString());
				}
			}
		}
	}

	private void CBExamen_SelectedValueChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBExamen.Text, "Derivados", TextCompare: false) == 0)
		{
			DTPHastaV.Visible = false;
			LYel.Visible = false;
			LComp.Text = "correspondientes al ";
		}
		else
		{
			DTPHastaV.Visible = true;
			LYel.Visible = true;
			LComp.Text = "comprendidos entre el ";
		}
	}

	private void DGVPrefijados1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex == -1)
		{
			return;
		}
		checked
		{
			if (e.ColumnIndex == 1)
			{
				string text = "EE" + DGVPrefijados1.Rows[DGVPrefijados1.CurrentRow.Index].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= '" + text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						CBEElemento1.Text = oleDbDataReader["item1"].ToString();
						CBEContenido1.Text = oleDbDataReader["item2"].ToString();
						CBRem.Text = oleDbDataReader["item3"].ToString();
						TBNombre.Text = oleDbDataReader["item4"].ToString();
						TBUbicacion.Text = oleDbDataReader["item5"].ToString();
						TBHoja.Text = oleDbDataReader["item6"].ToString();
						if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F1", TextCompare: false) == 0)
						{
							RBF1.Checked = true;
						}
						if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F2", TextCompare: false) == 0)
						{
							RBF2.Checked = true;
						}
						if (Operators.CompareString(oleDbDataReader["item7"].ToString(), "F3", TextCompare: false) == 0)
						{
							RBF3.Checked = true;
						}
						string str = oleDbDataReader["item8"].ToString();
						if (Operators.CompareString(Strings.Mid(str, 1, 1), "1", TextCompare: false) == 0)
						{
							RBTodos.Checked = true;
						}
						if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
						{
							RBValidados.Checked = true;
						}
						CBColumnaC.Text = oleDbDataReader["item9"].ToString();
						CBColumnaT.Text = oleDbDataReader["item10"].ToString();
						if (Operators.CompareString(oleDbDataReader["item11"].ToString(), "0", TextCompare: false) == 0)
						{
							CHActFec.Checked = false;
						}
						if (Operators.CompareString(oleDbDataReader["item11"].ToString(), "1", TextCompare: false) == 0)
						{
							CHActFec.Checked = true;
						}
						TBCriterio1.Text = oleDbDataReader["item50"].ToString();
						int num = DateAndTime.Now.Year;
						int num2 = DateAndTime.Now.Month - 1;
						if (num2 == 0)
						{
							num2 = 12;
							num--;
						}
						DateTime value = Conversions.ToDate("01." + num2.ToString("00") + "." + num);
						string text2 = default;
						if (num2 == 2)
						{
							text2 = "28";
						}
						if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
						{
							text2 = "30";
						}
						if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
						{
							text2 = "31";
						}
						DateTime value2 = Conversions.ToDate(text2 + "." + num2.ToString("00") + "." + num);
						DTPDesdeRnE.Value = value;
						DTPHastaRnE.Value = value2;
					}
					else
					{
						CBEElemento1.Text = "";
						CBEContenido1.Text = "";
						CBRem.Text = "";
						TBNombre.Text = "";
						TBUbicacion.Text = "";
						TBHoja.Text = "";
						RBTodos.Checked = true;
						TBCriterio1.Text = "";
					}
				}
			}
			if (e.ColumnIndex == 2)
			{
				if (Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) == 0)
				{
					return;
				}
				if (MessageBox.Show("actualizar criterio con esta configuración?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					string text3 = "EE" + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text3 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					string text4 = default;
					if (RBF1.Checked)
					{
						text4 = "F1";
					}
					if (RBF2.Checked)
					{
						text4 = "F2";
					}
					if (RBF3.Checked)
					{
						text4 = "F3";
					}
					string sDest = "00000000";
					if (RBTodos.Checked)
					{
						StringType.MidStmtStr(ref sDest, 1, 1, "1");
					}
					if (RBValidados.Checked)
					{
						StringType.MidStmtStr(ref sDest, 5, 1, "1");
					}
					int num3 = 0;
					if (CHActFec.Checked)
					{
						num3 = 1;
					}
					if (Operators.CompareString(TBCriterio1.Text, "", TextCompare: false) == 0)
					{
						TBCriterio1.Text = "Criterio " + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
					}
					string text5 = "INSERT INTO programacionesL (codigo, item1, item2, item3, item4, item5, item6, item7, item8, item9, item10, item11, item50) VALUES ('";
					text5 = text5 + text3 + "', '" + CBEElemento1.Text + "', '" + CBEContenido1.Text + "', '" + CBRem.Text + "', '" + TBNombre.Text + "', '";
					text5 = text5 + TBUbicacion.Text + "', '" + TBHoja.Text + "', '" + text4 + "', '" + sDest + "', '" + CBColumnaC.Text + "', '" + CBColumnaT.Text + "', '" + num3 + "', '" + TBCriterio1.Text + "')";
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand(text5, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					DGVPrefijados1.Rows[e.RowIndex].Cells[1].Value = TBCriterio1.Text;
				}
			}
			if (e.ColumnIndex == 3 && Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) != 0 && MessageBox.Show("eliminar criterio prefijado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text6 = "EE" + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text6 + "'", oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
				DGVPrefijados1.Rows[e.RowIndex].Cells[1].Value = "";
			}
		}
	}

	private void DGVPrefijados0_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex == -1)
		{
			return;
		}
		checked
		{
			if (e.ColumnIndex == 1)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'EEG" + DGVPrefijados0.Rows[DGVPrefijados0.CurrentRow.Index].Cells[0].Value.ToString() + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						if (MessageBox.Show("Preparar y Generar Estadística " + oleDbDataReader["item50"].ToString(), "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
						{
							Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
							string text = oleDbDataReader["item1"].ToString();
							bool flag = true;
							int length = text.Length;
							int num = 1;
							Workbook workbook = default;
							Worksheet worksheet = default;
							while (true)
							{
								int num2 = num;
								int num3 = length;
								if (num2 > num3)
								{
									break;
								}
								TSPB.Value = (int)Math.Round((double)num / (double)text.Length * 100.0);
								if (Operators.CompareString(Strings.Mid(text, num, 1), "1", TextCompare: false) == 0)
								{
									OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'EE" + num + "'", oleDbConnection2);
									using (oleDbConnection2)
									{
										oleDbConnection2.Open();
										OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
										if (oleDbDataReader2.HasRows)
										{
											oleDbDataReader2.Read();
											CBEElemento1.Text = oleDbDataReader2["item1"].ToString();
											CBEContenido1.Text = oleDbDataReader2["item2"].ToString();
											CBRem.Text = oleDbDataReader2["item3"].ToString();
											TBNombre.Text = oleDbDataReader2["item4"].ToString();
											TBUbicacion.Text = oleDbDataReader2["item5"].ToString();
											TBHoja.Text = oleDbDataReader2["item6"].ToString();
											if (Operators.CompareString(oleDbDataReader2["item7"].ToString(), "F1", TextCompare: false) == 0)
											{
												RBF1.Checked = true;
											}
											if (Operators.CompareString(oleDbDataReader2["item7"].ToString(), "F2", TextCompare: false) == 0)
											{
												RBF2.Checked = true;
											}
											if (Operators.CompareString(oleDbDataReader2["item7"].ToString(), "F3", TextCompare: false) == 0)
											{
												RBF3.Checked = true;
											}
											string str = oleDbDataReader2["item8"].ToString();
											if (Operators.CompareString(Strings.Mid(str, 1, 1), "1", TextCompare: false) == 0)
											{
												RBTodos.Checked = true;
											}
											if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
											{
												RBValidados.Checked = true;
											}
											CBColumnaC.Text = oleDbDataReader2["item9"].ToString();
											CBColumnaT.Text = oleDbDataReader2["item10"].ToString();
											if (Operators.CompareString(oleDbDataReader2["item11"].ToString(), "0", TextCompare: false) == 0)
											{
												CHActFec.Checked = false;
											}
											if (Operators.CompareString(oleDbDataReader2["item11"].ToString(), "1", TextCompare: false) == 0)
											{
												CHActFec.Checked = true;
											}
											PrepararPlanillaEspecifica();
											if (flag)
											{
												string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
												string index = TBHoja.Text;
												workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
												worksheet = (Worksheet)workbook.Worksheets[index];
												flag = false;
											}
											int num4 = Array.IndexOf(col, CBColumnaC.Text);
											int num5 = Array.IndexOf(col, CBColumnaT.Text);
											string[] array = new string[DGVR0.Rows.Count + 1];
											int[] array2 = new int[DGVR0.Rows.Count + 1];
											int num6 = DGVR0.Rows.Count - 1;
											int num7 = 0;
											while (true)
											{
												int num8 = num7;
												num3 = num6;
												if (num8 > num3)
												{
													break;
												}
												array[num7] = Conversions.ToString(DGVR0.Rows[num7].Cells[0].Value);
												array2[num7] = Conversions.ToInteger(DGVR0.Rows[num7].Cells[2].Value);
												num7++;
											}
											int num9 = 1;
											bool flag2 = false;
											while (!flag2)
											{
												string text2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num9, num4], null, "Value", new object[0], null, null, null));
												if (Operators.CompareString(text2, "", TextCompare: false) != 0 && Operators.CompareString(Strings.Mid(text2, 1, 2), "03", TextCompare: false) == 0)
												{
													string text3 = FormulaDe(text2);
													int num10 = 0;
													if (Operators.CompareString(text3, "", TextCompare: false) != 0)
													{
														string[] array3 = text3.Split(';');
														int num11 = 0;
														int num13;
														do
														{
															if (Operators.CompareString(array3[num11], "", TextCompare: false) != 0)
															{
																int num12 = Array.IndexOf(array, array3[num11]);
																if (num12 != -1 && Versioned.IsNumeric(array3[num11 + 1]))
																{
																	num10 += array2[num12] * Conversions.ToInteger(array3[num11 + 1]);
																}
															}
															num11 += 2;
															num13 = num11;
															num3 = 48;
														}
														while (num13 <= num3);
													}
													worksheet.Cells[num9, num5] = num10;
												}
												num9++;
												if (num9 == 383)
												{
													flag2 = true;
												}
											}
										}
									}
								}
								num++;
							}
							TSPB.Value = 0;
							workbook.Close(Missing.Value, Missing.Value, Missing.Value);
						}
					}
				}
			}
			if (e.ColumnIndex == 2)
			{
				if (Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) == 0)
				{
					return;
				}
				if (MessageBox.Show("actualizar criterio con esta configuración?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					string text4 = "EEG" + DGVPrefijados0.Rows[e.RowIndex].Cells[0].Value.ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text4 + "'", oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					string sDest = "00000000000000000000000000000000000000000000000000";
					string text5 = "Grupal:";
					int num14 = DGVPrefijados1.RowCount - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						int num3 = num14;
						if (num16 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DGVPrefijados1.Rows[num15].Cells[4].Value, true, TextCompare: false))
						{
							StringType.MidStmtStr(ref sDest, num15 + 1, 1, "1");
							text5 = text5 + (num15 + 1) + "+";
						}
						num15++;
					}
					if (Operators.CompareString(Strings.Right(text5, 1), "+", TextCompare: false) == 0)
					{
						text5 = Strings.Left(text5, text5.Length - 1);
					}
					string text6 = "INSERT INTO programacionesL (codigo, item1, item50) VALUES ('";
					text6 = text6 + text4 + "', '" + sDest + "', '" + text5 + "')";
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand(text6, oleDbConnection4);
					oleDbConnection4.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbConnection4.Close();
					DGVPrefijados0.Rows[e.RowIndex].Cells[1].Value = text5;
				}
			}
			if (e.ColumnIndex == 3 && Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) != 0 && MessageBox.Show("eliminar criterio prefijado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text7 = "EEG" + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text7 + "'", oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				DGVPrefijados0.Rows[e.RowIndex].Cells[1].Value = "";
			}
		}
	}

	private void DGVPrefijados2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		checked
		{
			if (e.ColumnIndex == 1)
			{
				string text = "ER" + DGVPrefijados2.Rows[e.RowIndex].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= '" + text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						CBExamen.Text = oleDbDataReader["item1"].ToString();
						CBVElemento1.Text = oleDbDataReader["item2"].ToString();
						CBVContenido1.Text = oleDbDataReader["item3"].ToString();
						TBUbicacion2.Text = oleDbDataReader["item4"].ToString();
						TBNombre2.Text = oleDbDataReader["item5"].ToString() + oleDbDataReader["item6"].ToString();
						TBHoja2.Text = oleDbDataReader["item7"].ToString();
						CBElementoM2.Text = oleDbDataReader["item8"].ToString();
						if (Operators.CompareString(oleDbDataReader["item9"].ToString(), "RBF21", TextCompare: false) == 0)
						{
							RBF21.Checked = true;
						}
						if (Operators.CompareString(oleDbDataReader["item9"].ToString(), "RBF22", TextCompare: false) == 0)
						{
							RBF22.Checked = true;
						}
						if (Operators.CompareString(oleDbDataReader["item9"].ToString(), "RBF23", TextCompare: false) == 0)
						{
							RBF23.Checked = true;
						}
						TBCriterio2.Text = oleDbDataReader["item50"].ToString();
						int num = DateAndTime.Now.Year;
						int num2 = DateAndTime.Now.Month - 1;
						if (num2 == 0)
						{
							num2 = 12;
							num--;
						}
						DateTime value = Conversions.ToDate("01." + num2.ToString("00") + "." + num);
						string text2 = default;
						if (num2 == 2)
						{
							text2 = "28";
						}
						if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
						{
							text2 = "30";
						}
						if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
						{
							text2 = "31";
						}
						DateTime value2 = Conversions.ToDate(text2 + "." + num2.ToString("00") + "." + num);
						DTPDesdeV.Value = value;
						DTPHastaV.Value = value2;
					}
					else
					{
						CBExamen.Text = "";
						CBVElemento1.Text = "";
						CBVContenido1.Text = "";
						TBUbicacion2.Text = "";
						TBNombre2.Text = "";
						TBHoja2.Text = "";
						CBElementoM2.Text = "";
						TBCriterio2.Text = "";
						RBF21.Checked = false;
						RBF22.Checked = false;
						RBF23.Checked = false;
					}
				}
			}
			if (e.ColumnIndex == 2)
			{
				if (Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) == 0)
				{
					return;
				}
				if (MessageBox.Show("actualizar criterio con esta configuración?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					string text3 = "ER" + DGVPrefijados2.Rows[e.RowIndex].Cells[0].Value.ToString();
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text3 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					string text4 = "";
					if (RBF21.Checked)
					{
						text4 = "RBF21";
					}
					if (RBF22.Checked)
					{
						text4 = "RBF22";
					}
					if (RBF23.Checked)
					{
						text4 = "RBF23";
					}
					if (Operators.CompareString(TBCriterio2.Text, "", TextCompare: false) == 0)
					{
						TBCriterio2.Text = "Criterio " + DGVPrefijados2.Rows[e.RowIndex].Cells[0].Value.ToString();
					}
					string text5 = "INSERT INTO programacionesL (codigo, item1, item2, item3, item4, item5, item6, item7, item8, item9, item50) VALUES ('";
					text5 = text5 + text3 + "', '" + CBExamen.Text + "', '" + CBVElemento1.Text + "', '" + CBVContenido1.Text + "', '" + TBUbicacion2.Text + "', '" + Strings.Mid(TBNombre2.Text, 1, 50) + "', '" + Strings.Mid(TBNombre2.Text, 51) + "', '" + TBHoja2.Text + "', '" + CBElementoM2.Text + "', '" + text4 + "', '" + TBCriterio2.Text + "')";
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand(text5, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					DGVPrefijados2.Rows[e.RowIndex].Cells[1].Value = TBCriterio2.Text;
				}
			}
			if (e.ColumnIndex == 3 && Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) != 0 && MessageBox.Show("eliminar criterio prefijado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text6 = "ER" + DGVPrefijados2.Rows[e.RowIndex].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text6 + "'", oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
				DGVPrefijados2.Rows[e.RowIndex].Cells[1].Value = "";
			}
		}
	}

	public void Actualizar()
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesestL", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows || Operators.CompareString(CBRem.Text, "Específica", TextCompare: false) != 0)
				{
					return;
				}
				int num2 = Array.IndexOf(col, CBColumnaC.Text);
				int num3 = Array.IndexOf(col, CBColumnaT.Text);
				string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
				string index = TBHoja.Text;
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[index];
				int num4 = 1;
				bool flag = false;
				string[] array = default;
				while (!flag)
				{
					string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num4, num2], null, "Value", new object[0], null, null, null));
					if (Operators.CompareString(Strings.Mid(text, 1, 2), "03", TextCompare: false) == 0)
					{
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = "INSERT INTO relacionesestL (item, codigo, examen1, cantidad1) VALUES(" + Conversions.ToString(num + 1) + ", '" + text + "', '" + text + "', 1)";
						num++;
					}
					num4++;
					if (num4 == 383)
					{
						flag = true;
					}
				}
				workbook.Close(Missing.Value, Missing.Value, Missing.Value);
				if (num <= 0)
				{
					return;
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				int num5 = num - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num8 = num5;
					if (num7 > num8)
					{
						break;
					}
					OleDbCommand oleDbCommand2 = new OleDbCommand(array[num6], oleDbConnection2);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					num6++;
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void LeerElementos()
	{
		proceso = true;
		CBEElemento1.Items.Clear();
		CBEElemento1.Items.Add("");
		CBVElemento1.Items.Clear();
		CBVElemento1.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 1 OR (numero>=5 AND numero<=10) OR numero=16 ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBEElemento1.Items.Add(oleDbDataReader["nombre"].ToString());
					if (Conversions.ToInteger(oleDbDataReader["numero"]) == 5)
					{
						CBEElemento1.Items.Add("G." + oleDbDataReader["nombre"].ToString());
					}
					CBVElemento1.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBEElemento1.Items.Add("Agrupación");
		CBVElemento1.Items.Add("Agrupación");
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
				if (Conversions.ToInteger(oleDbDataReader["redundantes"]) == 1)
				{
					redundantes = true;
				}
				else
				{
					redundantes = false;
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
				if (Conversions.ToInteger(oleDbDataReader["separados"]) == 0)
				{
					separados = false;
				}
				else
				{
					separados = true;
				}
			}
		}
	}

	public void LeerDesglosables()
	{
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE desglosable= 1", oleDbConnection);
				int num2;
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						int num = 0;
						while (oleDbDataReader.Read())
						{
							desglosables = (string[,])Utils.CopyArray(desglosables, new string[26, num + 1]);
							string text = oleDbDataReader["codigo"].ToString();
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria')", oleDbConnection2);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (!oleDbDataReader2.HasRows)
								{
									continue;
								}
								num2 = 1;
								while (oleDbDataReader2.Read())
								{
									string text2 = oleDbDataReader2["texto1"].ToString();
									if (Operators.CompareString(text2, text, TextCompare: false) != 0 && EsDesglosable(text2))
									{
										desglosables[num2, num] = text2;
										num2++;
									}
								}
								if (num2 > 1)
								{
									desglosables[0, num] = text;
									num++;
								}
							}
						}
						max = num - 1;
					}
				}
				if (desglosables == null)
				{
					return;
				}
				num2 = 0;
				int num3 = max;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					int num7 = 1;
					int num11;
					do
					{
						string text3 = desglosables[num7, num4];
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							int num8 = -1;
							if (parametro != null)
							{
								num8 = Array.IndexOf(parametro, text3);
							}
							if (num8 == -1)
							{
								parametro = (string[])Utils.CopyArray(parametro, new string[num2 + 1]);
								parametro[num2] = text3;
								componentes[num2, 0] = desglosables[0, num4];
								num2++;
							}
							else
							{
								int num9 = 1;
								int num10;
								do
								{
									if (Operators.CompareString(componentes[num8, num9], "", TextCompare: false) == 0)
									{
										componentes[num8, num9] = desglosables[0, num4];
										break;
									}
									num9++;
									num10 = num9;
									num6 = 25;
								}
								while (num10 <= num6);
							}
						}
						num7++;
						num11 = num7;
						num6 = 25;
					}
					while (num11 <= num6);
					num4++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVPrefijados = DGVPrefijados1;
		dGVPrefijados.Columns.Clear();
		dGVPrefijados.Columns.Add("#", "#");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "=";
		dataGridViewButtonColumn.HeaderText = "";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn);
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "+";
		dataGridViewButtonColumn2.HeaderText = "";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn2);
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "-";
		dataGridViewButtonColumn3.HeaderText = "-";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn3);
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "*";
		dataGridViewCheckBoxColumn.HeaderText = "*";
		dGVPrefijados.Columns.Add(dataGridViewCheckBoxColumn);
		dGVPrefijados.Columns.Add("", "");
		dGVPrefijados.Columns[0].ReadOnly = true;
		dGVPrefijados.Columns[0].Width = 25;
		dGVPrefijados.Columns[1].Width = 155;
		dGVPrefijados.Columns[2].Width = 80;
		dGVPrefijados.Columns[3].Width = 25;
		dGVPrefijados.Columns[4].Width = 25;
		dGVPrefijados.Columns[5].Width = 18;
		dGVPrefijados.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVPrefijados = null;
		DataGridView dGVPrefijados2 = DGVPrefijados0;
		dGVPrefijados2.Columns.Clear();
		dGVPrefijados2.Columns.Add("#", "#");
		DataGridViewButtonColumn dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn4.Name = "=";
		dataGridViewButtonColumn4.HeaderText = "";
		dGVPrefijados2.Columns.Add(dataGridViewButtonColumn4);
		DataGridViewButtonColumn dataGridViewButtonColumn5 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn5.Name = "+";
		dataGridViewButtonColumn5.HeaderText = "";
		dGVPrefijados2.Columns.Add(dataGridViewButtonColumn5);
		DataGridViewButtonColumn dataGridViewButtonColumn6 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn6.Name = "-";
		dataGridViewButtonColumn6.HeaderText = "-";
		dGVPrefijados2.Columns.Add(dataGridViewButtonColumn6);
		dGVPrefijados2.Columns.Add("", "");
		dGVPrefijados2.Columns.Add("", "");
		dGVPrefijados2.Columns[0].ReadOnly = true;
		dGVPrefijados2.Columns[0].Width = 25;
		dGVPrefijados2.Columns[1].Width = 155;
		dGVPrefijados2.Columns[2].Width = 80;
		dGVPrefijados2.Columns[3].Width = 25;
		dGVPrefijados2.Columns[4].Width = 25;
		dGVPrefijados2.Columns[5].Width = 18;
		dGVPrefijados2.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVPrefijados2 = null;
		DataGridView dGVPrefijados3 = DGVPrefijados2;
		dGVPrefijados3.Columns.Clear();
		dGVPrefijados3.Columns.Add("#", "#");
		DataGridViewButtonColumn dataGridViewButtonColumn7 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn7.Name = "=";
		dataGridViewButtonColumn7.HeaderText = "";
		dGVPrefijados3.Columns.Add(dataGridViewButtonColumn7);
		DataGridViewButtonColumn dataGridViewButtonColumn8 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn8.Name = "+";
		dataGridViewButtonColumn8.HeaderText = "";
		dGVPrefijados3.Columns.Add(dataGridViewButtonColumn8);
		DataGridViewButtonColumn dataGridViewButtonColumn9 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn9.Name = "-";
		dataGridViewButtonColumn9.HeaderText = "-";
		dGVPrefijados3.Columns.Add(dataGridViewButtonColumn9);
		dGVPrefijados3.Columns.Add("", "");
		dGVPrefijados3.Columns[0].ReadOnly = true;
		dGVPrefijados3.Columns[0].Width = 25;
		dGVPrefijados3.Columns[1].Width = 155;
		dGVPrefijados3.Columns[2].Width = 80;
		dGVPrefijados3.Columns[3].Width = 25;
		dGVPrefijados3.Columns[4].Width = 18;
		dGVPrefijados3.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVPrefijados3 = null;
	}

	public void CompletarColumnas(int grilla)
	{
		switch (grilla)
		{
		case 0:
		{
			DataGridView dGVR4 = DGVR0;
			dGVR4.Columns[1].Width = 250;
			dGVR4.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVR4 = null;
			break;
		}
		case 1:
		{
			DataGridView dGVR3 = DGVR1;
			dGVR3.Columns[1].Width = 250;
			dGVR3.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVR3 = null;
			break;
		}
		case 2:
		{
			DataGridView dGVR2 = DGVR2;
			dGVR2.Columns[1].Width = 250;
			dGVR2.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVR2 = null;
			break;
		}
		case 3:
		{
			DataGridView dGVR = DGVR3;
			dGVR.Columns[1].Width = 250;
			dGVR.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVR = null;
			break;
		}
		case 4:
			break;
		}
	}

	public void LeerPrefijados()
	{
		checked
		{
			try
			{
				DGVPrefijados1.Rows.Clear();
				int num = 1;
				int num2;
				int num3;
				do
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'EE" + num + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							DGVPrefijados1.Rows.Add(num.ToString(), oleDbDataReader["item50"].ToString(), "Actualizar", "-", false);
						}
						else
						{
							DGVPrefijados1.Rows.Add(num.ToString(), "", "Actualizar", "-", false);
						}
					}
					num++;
					num2 = num;
					num3 = 25;
				}
				while (num2 <= num3);
				DGVPrefijados0.Rows.Clear();
				int num4 = 1;
				int num5;
				do
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'EEG" + num4 + "'", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							DGVPrefijados0.Rows.Add(num4.ToString(), oleDbDataReader2["item50"].ToString(), "Actualizar", "-");
						}
						else
						{
							DGVPrefijados0.Rows.Add(num4.ToString(), "", "Actualizar", "-");
						}
					}
					num4++;
					num5 = num4;
					num3 = 25;
				}
				while (num5 <= num3);
				DGVPrefijados2.Rows.Clear();
				int num6 = 1;
				int num7;
				do
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'ER" + num6 + "'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							oleDbDataReader3.Read();
							DGVPrefijados2.Rows.Add(num6.ToString(), oleDbDataReader3["item50"].ToString(), "Actualizar", "-");
						}
						else
						{
							DGVPrefijados2.Rows.Add(num6.ToString(), "", "Actualizar", "-");
						}
					}
					num6++;
					num7 = num6;
					num3 = 25;
				}
				while (num7 <= num3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararRnE()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				alcance = "";
				string text2 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text2 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text3 = "";
						string text4 = "";
						string text10 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text3, "", TextCompare: false) != 0)
							{
								text3 += " UNION ";
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text4 += " UNION ";
							}
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text5 += " AND (";
									int length = text2.Length;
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
											text5 += " OR ";
										}
										text5 = text5 + "ordenesL" + text9 + ".elemento1= '" + Strings.Mid(text2, num, 5).Trim() + "'";
										num += 5;
									}
									text5 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBEElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBEContenido1.Text) + "' ";
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
							string text12;
							if (RBTodos.Checked)
							{
								text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
							}
							else
							{
								text12 = " AND (";
								if (RBValidados.Checked)
								{
									text12 = text12 + "peticionesL" + text9 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text12, 3), "OR ", TextCompare: false) == 0)
								{
									text12 = Strings.Left(text12, text12.Length - 3);
								}
								text12 += ")";
							}
							text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad ";
							text3 = text3 + "FROM peticionesL" + text9 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
							text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
							text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
							text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
							text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre" + text7;
						}
						string text13 = default;
						text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
						using OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						oleDbConnection3.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection3);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						CompletarColumnas(0);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararRnE17()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				reg2 = 0;
				alcance = "";
				string text2 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text2 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text3 = "";
						string text4 = "";
						string text10 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text3, "", TextCompare: false) != 0)
							{
								text3 += " UNION ";
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text4 += " UNION ";
							}
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text5 += " AND (";
									int length = text2.Length;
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
											text5 += " OR ";
										}
										text5 = text5 + "ordenesL" + text9 + ".elemento1= '" + Strings.Mid(text2, num, 5).Trim() + "'";
										num += 5;
									}
									text5 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBEElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBEContenido1.Text) + "' ";
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
							string text12;
							if (RBTodos.Checked)
							{
								text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
							}
							else
							{
								text12 = " AND (";
								if (RBValidados.Checked)
								{
									text12 = text12 + "peticionesL" + text9 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text12, 3), "OR ", TextCompare: false) == 0)
								{
									text12 = Strings.Left(text12, text12.Length - 3);
								}
								text12 += ")";
							}
							text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad ";
							text3 = text3 + "FROM peticionesL" + text9 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
							text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
							text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
							text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
							text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre" + text7;
							text4 = text4 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad ";
							text4 = text4 + "FROM peticionesL" + text9 + " ";
							text4 = text4 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
							text4 = text4 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
							text4 = text4 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
							text4 = text4 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
							text4 = text4 + "WHERE " + text + text5 + text6 + text11 + text12;
							text4 = text4 + " AND (ordenesL" + text9 + ".elemento6<> '06' AND ordenesL" + text9 + ".elemento6<> '05')";
							text4 = text4 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre" + text7;
						}
						string text13 = default;
						text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
						using (OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab))
						{
							oleDbConnection3.Open();
							OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection3);
							System.Data.DataTable dataTable = new System.Data.DataTable();
							oleDbDataAdapter.Fill(dataTable);
							BindingSourceSel.DataSource = dataTable;
							DGVR0.Columns.Clear();
							DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
							reg = BindingSourceSel.Count;
							CompletarColumnas(0);
						}
						text4 = text4 + " ORDER BY " + text13 + "examenesdefL.nombre";
						using OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(text4, oleDbConnection4);
						System.Data.DataTable dataTable2 = new System.Data.DataTable();
						oleDbDataAdapter2.Fill(dataTable2);
						BindingSourceSel2.DataSource = dataTable2;
						DGVR1.Columns.Clear();
						DGVR1.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel2.DataSource);
						reg2 = BindingSourceSel2.Count;
						CompletarColumnas(1);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						System.Data.DataTable dataSource2 = new System.Data.DataTable();
						BindingSourceSel2.DataSource = dataSource2;
						DGVR1.Columns.Clear();
						DGVR1.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel2.DataSource);
						reg2 = BindingSourceSel2.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararRnE17Compuesta()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				reg2 = 0;
				alcance = "";
				string text2 = "Beneficiarios";
				string text3 = "A. Cerrada";
				string text4 = "A. Abierta";
				string text5 = "";
				string text6 = "";
				string text7 = "";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre, contenido FROM agrupacionesL WHERE (nombre= '" + text2 + "' OR nombre= '" + text3 + "' OR nombre= '" + text4 + "')", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							if (Operators.CompareString(oleDbDataReader["nombre"].ToString(), text2, TextCompare: false) == 0)
							{
								text5 = oleDbDataReader["contenido"].ToString();
							}
							if (Operators.CompareString(oleDbDataReader["nombre"].ToString(), text3, TextCompare: false) == 0)
							{
								text6 = oleDbDataReader["contenido"].ToString();
							}
							if (Operators.CompareString(oleDbDataReader["nombre"].ToString(), text4, TextCompare: false) == 0)
							{
								text7 = oleDbDataReader["contenido"].ToString();
							}
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text8 = "";
						string text9 = "";
						string text10 = "";
						string text11 = "";
						string text12 = "";
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text9, "", TextCompare: false) != 0)
							{
								text9 += " UNION ";
							}
							if (Operators.CompareString(text10, "", TextCompare: false) != 0)
							{
								text10 += " UNION ";
							}
							if (Operators.CompareString(text11, "", TextCompare: false) != 0)
							{
								text11 += " UNION ";
							}
							if (Operators.CompareString(text12, "", TextCompare: false) != 0)
							{
								text12 += " UNION ";
							}
							string text13 = "";
							string text14 = "";
							string text15 = "";
							string text16 = "";
							string text17 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(text5, "", TextCompare: false) != 0)
							{
								text13 += " AND (";
								int length = text5.Length;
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
										text13 += " OR ";
									}
									text13 = text13 + "ordenesL" + text17 + ".elemento1= '" + Strings.Mid(text5, num, 5).Trim() + "'";
									num += 5;
								}
								text13 += ") ";
							}
							if (Operators.CompareString(text6, "", TextCompare: false) != 0)
							{
								text14 += " AND (";
								int length2 = text6.Length;
								int num4 = 1;
								while (true)
								{
									int num5 = num4;
									int num3 = length2;
									if (num5 > num3)
									{
										break;
									}
									if (num4 > 1)
									{
										text14 += " OR ";
									}
									text14 = text14 + "ordenesL" + text17 + ".elemento1= '" + Strings.Mid(text6, num4, 5).Trim() + "'";
									num4 += 5;
								}
								text14 += ") ";
							}
							if (Operators.CompareString(text7, "", TextCompare: false) != 0)
							{
								text15 += " AND (";
								int length3 = text7.Length;
								int num6 = 1;
								while (true)
								{
									int num7 = num6;
									int num3 = length3;
									if (num7 > num3)
									{
										break;
									}
									if (num6 > 1)
									{
										text15 += " OR ";
									}
									text15 = text15 + "ordenesL" + text17 + ".elemento1= '" + Strings.Mid(text7, num6, 5).Trim() + "'";
									num6 += 5;
								}
								text15 += ") ";
							}
							string text18 = " AND ordenesL" + text17 + ".estado<> 'Eliminado'";
							string text19;
							if (RBTodos.Checked)
							{
								text19 = " AND peticionesL" + text17 + ".estado<> 'Eliminado'";
							}
							else
							{
								text19 = " AND (";
								if (RBValidados.Checked)
								{
									text19 = text19 + "peticionesL" + text17 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text19, 3), "OR ", TextCompare: false) == 0)
								{
									text19 = Strings.Left(text19, text19.Length - 3);
								}
								text19 += ")";
							}
							text8 = text8 + "SELECT peticionesL" + text17 + ".examen, examenesdefL.nombre, COUNT(peticionesL" + text17 + ".examen) AS cantidad ";
							text8 = text8 + "FROM peticionesL" + text17 + " ";
							text8 = text8 + "INNER JOIN ordenesL ON peticionesL" + text17 + ".unico= ordenesL.unico ";
							text8 = text8 + "INNER JOIN ordenesL" + text17 + " ON peticionesL" + text17 + ".unico= ordenesL" + text17 + ".unico ";
							text8 = text8 + "INNER JOIN examenesdefL ON peticionesL" + text17 + ".examen= examenesdefL.codigo ";
							text8 = text8 + "INNER JOIN pacientesL ON ordenesL" + text17 + ".idpaciente= pacientesL.id ";
							text8 = text8 + "WHERE " + text + text18 + text19;
							text8 = text8 + " GROUP BY peticionesL" + text17 + ".examen, examenesdefL.nombre";
							text9 = text9 + "SELECT peticionesL" + text17 + ".examen, examenesdefL.nombre, COUNT(peticionesL" + text17 + ".examen) AS cantidad ";
							text9 = text9 + "FROM peticionesL" + text17 + " ";
							text9 = text9 + "INNER JOIN ordenesL ON peticionesL" + text17 + ".unico= ordenesL.unico ";
							text9 = text9 + "INNER JOIN ordenesL" + text17 + " ON peticionesL" + text17 + ".unico= ordenesL" + text17 + ".unico ";
							text9 = text9 + "INNER JOIN examenesdefL ON peticionesL" + text17 + ".examen= examenesdefL.codigo ";
							text9 = text9 + "INNER JOIN pacientesL ON ordenesL" + text17 + ".idpaciente= pacientesL.id ";
							text9 = text9 + "WHERE " + text + text13 + text18 + text19;
							text9 = text9 + " GROUP BY peticionesL" + text17 + ".examen, examenesdefL.nombre";
							text10 = text10 + "SELECT peticionesL" + text17 + ".examen, examenesdefL.nombre, COUNT(peticionesL" + text17 + ".examen) AS cantidad ";
							text10 = text10 + "FROM peticionesL" + text17 + " ";
							text10 = text10 + "INNER JOIN ordenesL ON peticionesL" + text17 + ".unico= ordenesL.unico ";
							text10 = text10 + "INNER JOIN ordenesL" + text17 + " ON peticionesL" + text17 + ".unico= ordenesL" + text17 + ".unico ";
							text10 = text10 + "INNER JOIN examenesdefL ON peticionesL" + text17 + ".examen= examenesdefL.codigo ";
							text10 = text10 + "INNER JOIN pacientesL ON ordenesL" + text17 + ".idpaciente= pacientesL.id ";
							text10 = text10 + "WHERE " + text + text14 + text18 + text19;
							text10 = text10 + " GROUP BY peticionesL" + text17 + ".examen, examenesdefL.nombre";
							text11 = text11 + "SELECT peticionesL" + text17 + ".examen, examenesdefL.nombre, COUNT(peticionesL" + text17 + ".examen) AS cantidad ";
							text11 = text11 + "FROM peticionesL" + text17 + " ";
							text11 = text11 + "INNER JOIN ordenesL ON peticionesL" + text17 + ".unico= ordenesL.unico ";
							text11 = text11 + "INNER JOIN ordenesL" + text17 + " ON peticionesL" + text17 + ".unico= ordenesL" + text17 + ".unico ";
							text11 = text11 + "INNER JOIN examenesdefL ON peticionesL" + text17 + ".examen= examenesdefL.codigo ";
							text11 = text11 + "INNER JOIN pacientesL ON ordenesL" + text17 + ".idpaciente= pacientesL.id ";
							text11 = text11 + "WHERE " + text + text15 + text18 + text19;
							text11 = text11 + " GROUP BY peticionesL" + text17 + ".examen, examenesdefL.nombre";
						}
						text8 += " ORDER BY examenesdefL.nombre";
						using (OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab))
						{
							oleDbConnection3.Open();
							OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text8, oleDbConnection3);
							System.Data.DataTable dataTable = new System.Data.DataTable();
							oleDbDataAdapter.Fill(dataTable);
							BindingSourceSel.DataSource = dataTable;
							DGVR0.Columns.Clear();
							DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
							reg = BindingSourceSel.Count;
							CompletarColumnas(0);
						}
						text9 += " ORDER BY examenesdefL.nombre";
						using (OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab))
						{
							oleDbConnection4.Open();
							OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(text9, oleDbConnection4);
							System.Data.DataTable dataTable2 = new System.Data.DataTable();
							oleDbDataAdapter2.Fill(dataTable2);
							BindingSourceSel1.DataSource = dataTable2;
							DGVR1.Columns.Clear();
							DGVR1.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel1.DataSource);
							reg1 = BindingSourceSel1.Count;
							CompletarColumnas(1);
						}
						text10 += " ORDER BY examenesdefL.nombre";
						using (OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab))
						{
							oleDbConnection5.Open();
							OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter(text10, oleDbConnection5);
							System.Data.DataTable dataTable3 = new System.Data.DataTable();
							oleDbDataAdapter3.Fill(dataTable3);
							BindingSourceSel2.DataSource = dataTable3;
							DGVR2.Columns.Clear();
							DGVR2.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel2.DataSource);
							reg2 = BindingSourceSel2.Count;
							CompletarColumnas(2);
						}
						text11 += " ORDER BY examenesdefL.nombre";
						using OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
						oleDbConnection6.Open();
						OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter(text11, oleDbConnection6);
						System.Data.DataTable dataTable4 = new System.Data.DataTable();
						oleDbDataAdapter4.Fill(dataTable4);
						BindingSourceSel3.DataSource = dataTable4;
						DGVR3.Columns.Clear();
						DGVR3.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel3.DataSource);
						reg3 = BindingSourceSel3.Count;
						CompletarColumnas(3);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						System.Data.DataTable dataSource2 = new System.Data.DataTable();
						BindingSourceSel1.DataSource = dataSource2;
						DGVR1.Columns.Clear();
						DGVR1.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel1.DataSource);
						reg1 = BindingSourceSel1.Count;
						System.Data.DataTable dataSource3 = new System.Data.DataTable();
						BindingSourceSel2.DataSource = dataSource3;
						DGVR2.Columns.Clear();
						DGVR2.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel2.DataSource);
						reg2 = BindingSourceSel2.Count;
						System.Data.DataTable dataSource4 = new System.Data.DataTable();
						BindingSourceSel3.DataSource = dataSource4;
						DGVR3.Columns.Clear();
						DGVR3.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel3.DataSource);
						reg3 = BindingSourceSel3.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararRnEDetallada()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				string text = "";
				string text2 = "SA";
				string text3 = "SPY";
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text4 = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				alcance = "";
				string text5 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text5 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text4 + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text6 = "";
						string text7 = "";
						string text13 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text6, "", TextCompare: false) != 0)
							{
								text6 += " UNION ";
							}
							if (Operators.CompareString(text7, "", TextCompare: false) != 0)
							{
								text7 += " UNION ";
							}
							string text8 = "";
							string text9 = "";
							string text10 = "";
							string text11 = "";
							string text12 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text8 += " AND (";
									int length = text5.Length;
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
											text8 += " OR ";
										}
										text8 = text8 + "ordenesL" + text12 + ".elemento1= '" + Strings.Mid(text5, num, 5).Trim() + "'";
										num += 5;
									}
									text8 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBEElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text8 = text8 + " AND " + text13 + "ordenesL" + text12 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBEContenido1.Text) + "' ";
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							string text14 = " AND ordenesL" + text12 + ".estado<> 'Eliminado'";
							string text15;
							if (RBTodos.Checked)
							{
								text15 = " AND peticionesL" + text12 + ".estado<> 'Eliminado'";
							}
							else
							{
								text15 = " AND (";
								if (RBValidados.Checked)
								{
									text15 = text15 + "peticionesL" + text12 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text15, 3), "OR ", TextCompare: false) == 0)
								{
									text15 = Strings.Left(text15, text15.Length - 3);
								}
								text15 += ")";
							}
							text6 = text6 + "SELECT peticionesL" + text12 + ".examen, examenesdefL.nombre" + text11 + ", COUNT(peticionesL" + text12 + ".examen) AS cantidad ";
							text6 = text6 + "FROM peticionesL" + text12 + " ";
							text6 = text6 + "INNER JOIN ordenesL ON peticionesL" + text12 + ".unico= ordenesL.unico ";
							text6 = text6 + "INNER JOIN ordenesL" + text12 + " ON peticionesL" + text12 + ".unico= ordenesL" + text12 + ".unico ";
							text6 = text6 + "INNER JOIN examenesdefL ON peticionesL" + text12 + ".examen= examenesdefL.codigo ";
							text6 = text6 + "INNER JOIN pacientesL ON ordenesL" + text12 + ".idpaciente= pacientesL.id ";
							text6 = text6 + "WHERE " + text4 + text8 + text9 + text14 + text15;
							text6 = text6 + " GROUP BY peticionesL" + text12 + ".examen, examenesdefL.nombre" + text10;
							text7 = text7 + "SELECT peticionesL" + text12 + ".examen, examenesdefL.nombre" + text11 + ", COUNT(peticionesL" + text12 + ".examen) AS cantidad ";
							text7 = text7 + "FROM peticionesL" + text12 + " ";
							text7 = text7 + "INNER JOIN ordenesL ON peticionesL" + text12 + ".unico= ordenesL.unico ";
							text7 = text7 + "INNER JOIN ordenesL" + text12 + " ON peticionesL" + text12 + ".unico= ordenesL" + text12 + ".unico ";
							text7 = text7 + "INNER JOIN examenesdefL ON peticionesL" + text12 + ".examen= examenesdefL.codigo ";
							text7 = text7 + "INNER JOIN pacientesL ON ordenesL" + text12 + ".idpaciente= pacientesL.id ";
							text7 = text7 + "WHERE " + text4 + text8 + text9 + text14 + text15 + " AND (ordenesL" + text12 + ".elemento5= '" + text2 + "' OR ordenesL" + text12 + ".elemento5= '" + text3 + "')";
							text7 = text7 + " GROUP BY peticionesL" + text12 + ".examen, examenesdefL.nombre" + text10;
						}
						string text16 = default;
						text6 = text6 + " ORDER BY " + text16 + "examenesdefL.nombre";
						text7 = text7 + " ORDER BY " + text16 + "examenesdefL.nombre";
						using (OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab))
						{
							oleDbConnection3.Open();
							OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text6, oleDbConnection3);
							System.Data.DataTable dataTable = new System.Data.DataTable();
							oleDbDataAdapter.Fill(dataTable);
							BindingSourceSel.DataSource = dataTable;
							DGVR0.Columns.Clear();
							DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
							reg = BindingSourceSel.Count;
							CompletarColumnas(0);
						}
						using OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(text7, oleDbConnection4);
						System.Data.DataTable dataTable2 = new System.Data.DataTable();
						oleDbDataAdapter2.Fill(dataTable2);
						BindingSourceSel.DataSource = dataTable2;
						DGVR1.Columns.Clear();
						DGVR1.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg2 = BindingSourceSel.Count;
						CompletarColumnas(1);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararRPR(int elemento)
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPrepararV.Enabled = false;
			if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) == 0)
			{
				CBExamen.Text = "RPR";
			}
			DateTime value = DTPDesdeV.Value;
			DateTime value2 = DTPHastaV.Value;
			desde = Strings.Format(DTPDesdeV.Value.Day, "00") + "." + Strings.Format(DTPDesdeV.Value.Month, "00") + "." + DTPDesdeV.Value.Year;
			hasta = Strings.Format(DTPHastaV.Value.Day, "00") + "." + Strings.Format(DTPHastaV.Value.Month, "00") + "." + DTPHastaV.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text2 = ncorrel;
			string text3 = "";
			if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBVContenido1.Text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						text3 = oleDbDataReader["contenido"].ToString();
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					string text4 = "";
					string text6 = default;
					string text7 = default;
					string text8 = default;
					while (oleDbDataReader2.Read())
					{
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += " UNION ";
						}
						string text5 = oleDbDataReader2["tabla"].ToString();
						if (Operators.CompareString(CBVElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBVElemento1.Text, "Agrupación", TextCompare: false) == 0)
							{
								text6 += " AND (";
								int length = text3.Length;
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
										text6 += " OR ";
									}
									text6 = text6 + "ordenesL" + text5 + ".elemento1= '" + Strings.Mid(text3, num, 5).Trim() + "'";
									num = checked(num + 5);
								}
								text6 += ") ";
							}
							else
							{
								int num4 = NumeroDe(CBVElemento1.Text);
								if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
								{
									text6 = text6 + " AND " + text7 + "ordenesL" + text5 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBVContenido1.Text) + "' ";
								}
							}
							alcance = alcance + CBVElemento1.Text + " " + CBVContenido1.Text;
						}
						if (Operators.CompareString(CBExamen.Text, "RPR", TextCompare: false) == 0)
						{
							text8 = " AND peticionesL" + text5 + ".examen= '" + rpr + "'";
						}
						if (Operators.CompareString(CBExamen.Text, "TBC", TextCompare: false) == 0)
						{
							text8 = " AND (peticionesL" + text5 + ".examen= '" + tbc + "' OR peticionesL" + text5 + ".examen= '" + tbc2 + "')";
						}
						if (Operators.CompareString(CBExamen.Text, "Diálisis", TextCompare: false) == 0)
						{
							text8 = " AND (";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + bunpre + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + bunpos + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + hto + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + hb + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + calcio + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + crea + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + got + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + gpt + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + gli + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + fosf + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + na + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + k + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + cl + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + hepc + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + vih + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + hepb + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + parath + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + ferri + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + falc + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + bicar + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + alb + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + hh + "' OR ";
							text8 = text8 + "peticionesL" + text5 + ".examen= '" + ep + "')";
						}
						string text9 = " AND ordenesL" + text5 + ".estado<> 'Eliminado'";
						string text10 = " AND peticionesL" + text5 + ".estado<> 'Eliminado'";
						text4 = ((!separados) ? (text4 + "SELECT ordenesL" + text5 + ".fecha, ordenesL." + text2 + " AS orden, pacientesL.nombre, pacientesL.nombre, pacientesL.cedula, ordenesL" + text5 + ".elemento1 AS origen, ordenesL" + text5 + ".elemento" + elemento + " AS pesquisa, peticionesL" + text5 + ".resultado1 AS resultado1, peticionesL" + text5 + ".resultado2 AS resultado2, peticionesL" + text5 + ".resultado3 AS resultado3, peticionesL" + text5 + ".examen ") : (text4 + "SELECT ordenesL" + text5 + ".fecha, ordenesL." + text2 + " AS orden, pacientesL.nombres, pacientesL.apellidos, pacientesL.cedula, ordenesL" + text5 + ".elemento1 AS origen, ordenesL" + text5 + ".elemento" + elemento + " AS pesquisa, peticionesL" + text5 + ".resultado1 AS resultado1, peticionesL" + text5 + ".resultado2 AS resultado2, peticionesL" + text5 + ".resultado3 AS resultado3, peticionesL" + text5 + ".examen "));
						text4 = text4 + "FROM peticionesL" + text5 + " ";
						text4 = text4 + "INNER JOIN ordenesL ON peticionesL" + text5 + ".unico= ordenesL.unico ";
						text4 = text4 + "INNER JOIN ordenesL" + text5 + " ON peticionesL" + text5 + ".unico= ordenesL" + text5 + ".unico ";
						text4 = text4 + "INNER JOIN pacientesL ON ordenesL" + text5 + ".idpaciente= pacientesL.id ";
						text4 = text4 + "WHERE " + text + text6 + text8 + text9 + text10;
					}
					if (Operators.CompareString(CBExamen.Text, "Diálisis", TextCompare: false) != 0)
					{
						text4 += " ORDER BY ordenesL.unico";
					}
					else
					{
						text4 = ((!separados) ? (text4 + " ORDER BY pacientesL.nombre") : (text4 + " ORDER BY pacientesL.apellidos"));
					}
					using OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					oleDbConnection3.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text4, oleDbConnection3);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVSeleccionV.Columns.Clear();
					DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVSeleccionV.Columns.Clear();
					DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPrepararV.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPrepararV.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void PrepararTodoDialisis()
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPrepararV.Enabled = false;
			if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) == 0)
			{
				CBExamen.Text = "RPR";
			}
			DateTime value = DTPDesdeV.Value;
			DateTime value2 = DTPHastaV.Value;
			desde = Strings.Format(DTPDesdeV.Value.Day, "00") + "." + Strings.Format(DTPDesdeV.Value.Month, "00") + "." + DTPDesdeV.Value.Year;
			hasta = Strings.Format(DTPHastaV.Value.Day, "00") + "." + Strings.Format(DTPHastaV.Value.Month, "00") + "." + DTPHastaV.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text2 = ncorrel;
			string text3 = "";
			if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBVContenido1.Text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						text3 = oleDbDataReader["contenido"].ToString();
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					string text4 = "";
					string text6 = default;
					string text7 = default;
					string text10 = default;
					while (oleDbDataReader2.Read())
					{
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += " UNION ";
						}
						string text5 = oleDbDataReader2["tabla"].ToString();
						if (Operators.CompareString(CBVElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBVElemento1.Text, "Agrupación", TextCompare: false) == 0)
							{
								text6 += " AND (";
								int length = text3.Length;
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
										text6 += " OR ";
									}
									text6 = text6 + "ordenesL" + text5 + ".elemento1= '" + Strings.Mid(text3, num, 5).Trim() + "'";
									num = checked(num + 5);
								}
								text6 += ") ";
							}
							else
							{
								int num4 = NumeroDe(CBVElemento1.Text);
								if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
								{
									text6 = text6 + " AND " + text7 + "ordenesL" + text5 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBVContenido1.Text) + "' ";
								}
							}
							alcance = alcance + CBVElemento1.Text + " " + CBVContenido1.Text;
						}
						string text8 = " AND ordenesL" + text5 + ".estado<> 'Eliminado'";
						string text9 = " AND peticionesL" + text5 + ".estado<> 'Eliminado'";
						text4 = text4 + "SELECT ordenesL" + text5 + ".fecha, ordenesL." + text2 + " AS orden, pacientesL.nombre, pacientesL.cedula, ordenesL" + text5 + ".elemento1 AS origen, ordenesL.unico AS interno, ";
						text4 = text4 + "ordenesL.tabla AS tabla, peticionesL" + text5 + ".linea AS linea ";
						text4 = text4 + "FROM peticionesL" + text5 + " ";
						text4 = text4 + "INNER JOIN ordenesL ON peticionesL" + text5 + ".unico= ordenesL.unico ";
						text4 = text4 + "INNER JOIN ordenesL" + text5 + " ON peticionesL" + text5 + ".unico= ordenesL" + text5 + ".unico ";
						text4 = text4 + "INNER JOIN pacientesL ON ordenesL" + text5 + ".idpaciente= pacientesL.id ";
						text4 = text4 + "WHERE " + text + text6 + text10 + text8 + text9;
					}
					text4 += " ORDER BY pacientesL.nombre";
					using OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					oleDbConnection3.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text4, oleDbConnection3);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVSeleccionV.Columns.Clear();
					DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVSeleccionV.Columns.Clear();
					DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPrepararV.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPrepararV.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void PrepararDerivados()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPrepararV.Enabled = false;
				DateTime value = DTPDesdeV.Value;
				desde = Strings.Format(DTPDesdeV.Value.Day, "00") + "." + Strings.Format(DTPDesdeV.Value.Month, "00") + "." + DTPDesdeV.Value.Year;
				string text = "ordenesL.fabsoluta= " + Conversions.ToString(Class4.FAbsolutaF(value));
				reg = 0;
				alcance = "";
				string text2 = ncorrel;
				string text3 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBVContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text3 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text4 = "";
						string text6 = default;
						string text7 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text4 += " UNION ";
							}
							string text5 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBVElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBVElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text6 += " AND (";
									int length = text3.Length;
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
											text6 += " OR ";
										}
										text6 = text6 + "ordenesL" + text5 + ".elemento1= '" + Strings.Mid(text3, num, 5).Trim() + "'";
										num += 5;
									}
									text6 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBVElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text6 = text6 + " AND " + text7 + "ordenesL" + text5 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBVContenido1.Text) + "' ";
									}
								}
								alcance = alcance + CBVElemento1.Text + " " + CBVContenido1.Text;
							}
							string text8 = " AND (";
							int num5 = Information.UBound(derivados);
							int num6 = 0;
							while (true)
							{
								int num7 = num6;
								int num3 = num5;
								if (num7 > num3)
								{
									break;
								}
								text8 = text8 + "peticionesL" + text5 + ".examen= '" + derivados[num6] + "' OR ";
								num6++;
							}
							text8 = Strings.Mid(text8, 1, text8.Length - 4) + ")";
							string text9 = " AND ordenesL" + text5 + ".estado<> 'Eliminado'";
							string text10 = " AND peticionesL" + text5 + ".estado<> 'Eliminado'";
							text4 = text4 + "SELECT ordenesL." + text2 + " AS orden, pacientesL.nombre, pacientesL.cedula, pacientesL.fnacimiento, pacientesL.edad, pacientesL.sexo, ordenesL" + text5 + ".fh3d, peticionesL" + text5 + ".examen ";
							text4 = text4 + "FROM peticionesL" + text5 + " ";
							text4 = text4 + "INNER JOIN ordenesL ON peticionesL" + text5 + ".unico= ordenesL.unico ";
							text4 = text4 + "INNER JOIN ordenesL" + text5 + " ON peticionesL" + text5 + ".unico= ordenesL" + text5 + ".unico ";
							text4 = text4 + "INNER JOIN pacientesL ON ordenesL" + text5 + ".idpaciente= pacientesL.id ";
							text4 = text4 + "WHERE " + text + text6 + text8 + text9 + text10;
						}
						text4 += " ORDER BY ordenesL.anual";
						using OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						oleDbConnection3.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text4, oleDbConnection3);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVSeleccionV.Columns.Clear();
						DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVSeleccionV.Columns.Clear();
						DGVSeleccionV.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
				BPrepararV.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPrepararV.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void Preparar2(int elemento)
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPreparar.Enabled = false;
			DateTime value = DTPDesdeRnE.Value;
			DateTime value2 = DTPHastaRnE.Value;
			desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
			hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text2 = "0306038";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text3 = "";
					string text4 = "";
					string text10 = default;
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 += " UNION ";
						}
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += " UNION ";
						}
						string text5 = "";
						string text6 = "";
						string text7 = "";
						string text8 = "";
						string text9 = oleDbDataReader["tabla"].ToString();
						if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								int num = NumeroDe(CBEElemento1.Text);
								if ((num == 1) | ((num >= 5) & (num <= 10)) | (num == 16))
								{
									text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num) + "= '" + CodigoDe(num, CBEContenido1.Text) + "' ";
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
						}
						string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
						string text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
						text12 = text12 + " AND peticionesL" + text9 + ".examen= '" + text2 + "'";
						text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad, ordenesL" + text9 + ".elemento" + elemento + " AS pesquisa, pacientesL.sexo, peticionesL" + text9 + ".resultado1 AS resultado ";
						text3 = text3 + "FROM peticionesL" + text9 + " ";
						text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
						text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
						text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
						text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
						text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
						text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre, ordenesL" + text9 + ".elemento" + elemento + ", pacientesL.sexo, peticionesL" + text9 + ".resultado1";
					}
					string text13 = default;
					text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
					using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection2);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
					CompletarColumnas(0);
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPreparar.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPreparar.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void Preparar2G(int elemento)
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPreparar.Enabled = false;
			DateTime value = DTPDesdeRnE.Value;
			DateTime value2 = DTPHastaRnE.Value;
			desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
			hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text2 = "0306038";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text3 = "";
					string text4 = "";
					string text10 = default;
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 += " UNION ";
						}
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += " UNION ";
						}
						string text5 = "";
						string text6 = "";
						string text7 = "";
						string text8 = "";
						string text9 = oleDbDataReader["tabla"].ToString();
						if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								int num = NumeroDe(CBEElemento1.Text);
								if ((num == 1) | ((num >= 5) & (num <= 10)) | (num == 16))
								{
									text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num) + "= '" + CodigoDe(num, CBEContenido1.Text) + "' ";
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
						}
						string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
						string text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
						text12 = text12 + " AND peticionesL" + text9 + ".examen= '" + text2 + "'";
						text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad, ordenesL" + text9 + ".elemento" + elemento + " AS pesquisa, pacientesL.sexo, pacientesL.getario AS grupo, peticionesL" + text9 + ".resultado1 AS resultado ";
						text3 = text3 + "FROM peticionesL" + text9 + " ";
						text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
						text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
						text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
						text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
						text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
						text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre, ordenesL" + text9 + ".elemento" + elemento + ", pacientesL.sexo, pacientesL.getario, peticionesL" + text9 + ".resultado1";
					}
					string text13 = default;
					text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
					using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection2);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
					CompletarColumnas(0);
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPreparar.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPreparar.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void Preparar2Compuesta()
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPreparar.Enabled = false;
			DateTime value = DTPDesdeRnE.Value;
			DateTime value2 = DTPHastaRnE.Value;
			desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
			hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text2 = "";
					string text3 = "";
					string text9 = default;
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							text2 += " UNION ";
						}
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 += " UNION ";
						}
						string text4 = "";
						string text5 = "";
						string text6 = "";
						string text7 = "";
						string text8 = oleDbDataReader["tabla"].ToString();
						if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								int num = NumeroDe(CBEElemento1.Text);
								if ((num == 1) | ((num >= 5) & (num <= 10)) | (num == 16))
								{
									text4 = text4 + " AND " + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num) + "= '" + CodigoDe(num, CBEContenido1.Text) + "' ";
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
						}
						string text10 = " AND ordenesL" + text8 + ".estado<> 'Eliminado'";
						string text11 = " AND peticionesL" + text8 + ".estado<> 'Eliminado'";
						text11 += " AND (examenesdefL.asociado2= 'RPR' OR examenesdefL.asociado2= 'VDRL')";
						text2 = text2 + "SELECT peticionesL" + text8 + ".examen, examenesdefL.nombre" + text7 + ", COUNT(peticionesL" + text8 + ".examen) AS cantidad, examenesdefL.asociado1 AS pesquisa, pacientesL.sexo, peticionesL" + text8 + ".resultado1 AS resultado ";
						text2 = text2 + "FROM peticionesL" + text8 + " ";
						text2 = text2 + "INNER JOIN ordenesL ON peticionesL" + text8 + ".unico= ordenesL.unico ";
						text2 = text2 + "INNER JOIN ordenesL" + text8 + " ON peticionesL" + text8 + ".unico= ordenesL" + text8 + ".unico ";
						text2 = text2 + "INNER JOIN examenesdefL ON peticionesL" + text8 + ".examen= examenesdefL.codigo ";
						text2 = text2 + "INNER JOIN pacientesL ON ordenesL" + text8 + ".idpaciente= pacientesL.id ";
						text2 = text2 + "WHERE " + text + text4 + text5 + text10 + text11;
						text2 = text2 + " GROUP BY peticionesL" + text8 + ".examen, examenesdefL.nombre, examenesdefL.asociado1, pacientesL.sexo, peticionesL" + text8 + ".resultado1";
					}
					string text12 = default;
					text2 = text2 + " ORDER BY " + text12 + "examenesdefL.nombre";
					using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text2, oleDbConnection2);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
					CompletarColumnas(0);
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPreparar.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPreparar.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void Preparar20(int elemento)
	{
		try
		{
			PSensib.Visible = false;
			LSensib.Visible = false;
			BPreparar.Enabled = false;
			DateTime value = DTPDesdeRnE.Value;
			DateTime value2 = DTPHastaRnE.Value;
			desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
			hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text2 = "0306038";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text3 = "";
					string text4 = "";
					string text10 = default;
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 += " UNION ";
						}
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += " UNION ";
						}
						string text5 = "";
						string text6 = "";
						string text7 = "";
						string text8 = "";
						string text9 = oleDbDataReader["tabla"].ToString();
						if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								int num = NumeroDe(CBEElemento1.Text);
								if ((num == 1) | ((num >= 5) & (num <= 10)) | (num == 16))
								{
									text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num) + "= '" + CodigoDe(num, CBEContenido1.Text) + "' ";
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
						}
						string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
						string text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
						text12 = text12 + " AND peticionesL" + text9 + ".examen= '" + text2 + "'";
						text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad, ordenesL" + text9 + ".elemento" + elemento + " AS pesquisa, pacientesL.sexo ";
						text3 = text3 + "FROM peticionesL" + text9 + " ";
						text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
						text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
						text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
						text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
						text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
						text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre, ordenesL" + text9 + ".elemento" + elemento + ", pacientesL.sexo";
					}
					string text13 = default;
					text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
					using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection2);
					System.Data.DataTable dataTable = new System.Data.DataTable();
					oleDbDataAdapter.Fill(dataTable);
					BindingSourceSel.DataSource = dataTable;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
					CompletarColumnas(0);
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVR0.Columns.Clear();
					DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPreparar.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPreparar.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void PrepararPlanillaPropia()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				alcance = "";
				string text2 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text2 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text3 = "";
						string text4 = "";
						string text10 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text3, "", TextCompare: false) != 0)
							{
								text3 += " UNION ";
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text4 += " UNION ";
							}
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text5 += " AND (";
									int length = text2.Length;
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
											text5 += " OR ";
										}
										text5 = text5 + "ordenesL" + text9 + ".elemento1= '" + Strings.Mid(text2, num, 5).Trim() + "'";
										num += 5;
									}
									text5 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBEElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBEContenido1.Text) + "' ";
									}
									else if (num4 > 100 && num4 == 105)
									{
										text5 += " AND (";
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(num4 - 100) + " AND compacto= '" + CBEContenido1.Text + "'", oleDbConnection3);
										using (oleDbConnection3)
										{
											oleDbConnection3.Open();
											OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
											if (oleDbDataReader3.HasRows)
											{
												while (oleDbDataReader3.Read())
												{
													if (text5.Length > 6)
													{
														text5 += " OR ";
													}
													text5 = text5 + "ordenesL" + text9 + ".elemento5= '" + oleDbDataReader3["codigo"].ToString() + "'";
												}
											}
										}
										text5 += ") ";
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
							string text12;
							if (RBTodos.Checked)
							{
								text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
							}
							else
							{
								text12 = " AND (";
								if (RBValidados.Checked)
								{
									text12 = text12 + "peticionesL" + text9 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text12, 3), "OR ", TextCompare: false) == 0)
								{
									text12 = Strings.Left(text12, text12.Length - 3);
								}
								text12 += ")";
							}
							text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad ";
							text3 = text3 + "FROM peticionesL" + text9 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
							text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
							text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
							text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
							text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre" + text7;
						}
						string text13 = default;
						text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
						using OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection4);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						CompletarColumnas(0);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void PrepararPlanillaEspecifica()
	{
		checked
		{
			try
			{
				PSensib.Visible = false;
				LSensib.Visible = false;
				BPreparar.Enabled = false;
				DateTime value = DTPDesdeRnE.Value;
				DateTime value2 = DTPHastaRnE.Value;
				desde = Strings.Format(DTPDesdeRnE.Value.Day, "00") + "." + Strings.Format(DTPDesdeRnE.Value.Month, "00") + "." + DTPDesdeRnE.Value.Year;
				hasta = Strings.Format(DTPHastaRnE.Value.Day, "00") + "." + Strings.Format(DTPHastaRnE.Value.Month, "00") + "." + DTPHastaRnE.Value.Year;
				string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
				reg = 0;
				alcance = "";
				string text2 = "";
				if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							text2 = oleDbDataReader["contenido"].ToString();
						}
					}
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						string text3 = "";
						string text4 = "";
						string text10 = default;
						while (oleDbDataReader2.Read())
						{
							if (Operators.CompareString(text3, "", TextCompare: false) != 0)
							{
								text3 += " UNION ";
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text4 += " UNION ";
							}
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text5 += " AND (";
									int length = text2.Length;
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
											text5 += " OR ";
										}
										text5 = text5 + "ordenesL" + text9 + ".elemento1= '" + Strings.Mid(text2, num, 5).Trim() + "'";
										num += 5;
									}
									text5 += ") ";
								}
								else
								{
									int num4 = NumeroDe(CBEElemento1.Text);
									if ((num4 == 1) | ((num4 >= 5) & (num4 <= 10)) | (num4 == 16))
									{
										text5 = text5 + " AND " + text10 + "ordenesL" + text9 + ".elemento" + Conversions.ToString(num4) + "= '" + CodigoDe(num4, CBEContenido1.Text) + "' ";
									}
									else if (num4 > 100 && num4 == 105)
									{
										text5 += " AND (";
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(num4 - 100) + " AND compacto= '" + CBEContenido1.Text + "'", oleDbConnection3);
										using (oleDbConnection3)
										{
											oleDbConnection3.Open();
											OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
											if (oleDbDataReader3.HasRows)
											{
												while (oleDbDataReader3.Read())
												{
													if (text5.Length > 6)
													{
														text5 += " OR ";
													}
													text5 = text5 + "ordenesL" + text9 + ".elemento5= '" + oleDbDataReader3["codigo"].ToString() + "'";
												}
											}
										}
										text5 += ") ";
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							string text11 = " AND ordenesL" + text9 + ".estado<> 'Eliminado'";
							string text12;
							if (RBTodos.Checked)
							{
								text12 = " AND peticionesL" + text9 + ".estado<> 'Eliminado'";
							}
							else
							{
								text12 = " AND (";
								if (RBValidados.Checked)
								{
									text12 = text12 + "peticionesL" + text9 + ".estado= 'Validado' OR ";
								}
								if (Operators.CompareString(Strings.Right(text12, 3), "OR ", TextCompare: false) == 0)
								{
									text12 = Strings.Left(text12, text12.Length - 3);
								}
								text12 += ")";
							}
							text3 = text3 + "SELECT peticionesL" + text9 + ".examen, examenesdefL.nombre" + text8 + ", COUNT(peticionesL" + text9 + ".examen) AS cantidad ";
							text3 = text3 + "FROM peticionesL" + text9 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text9 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text9 + " ON peticionesL" + text9 + ".unico= ordenesL" + text9 + ".unico ";
							text3 = text3 + "INNER JOIN examenesdefL ON peticionesL" + text9 + ".examen= examenesdefL.codigo ";
							text3 = text3 + "INNER JOIN pacientesL ON ordenesL" + text9 + ".idpaciente= pacientesL.id ";
							text3 = text3 + "WHERE " + text + text5 + text6 + text11 + text12;
							text3 = text3 + " GROUP BY peticionesL" + text9 + ".examen, examenesdefL.nombre" + text7;
						}
						string text13 = default;
						text3 = text3 + " ORDER BY " + text13 + "examenesdefL.nombre";
						using OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection4);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						CompletarColumnas(0);
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVR0.Columns.Clear();
						DGVR0.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
				BPreparar.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPreparar.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GenerarRPR(int elemento)
	{
		string text = Class4.NombreDe(elemento);
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Add(Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		if (Operators.CompareString(CBExamen.Text, "RPR", TextCompare: false) == 0)
		{
			worksheet.Cells[1, "A"] = "Planilla de Resultados R.P.R.";
		}
		if (Operators.CompareString(CBExamen.Text, "TBC", TextCompare: false) == 0)
		{
			worksheet.Cells[1, "A"] = "Planilla de Resultados TBC";
		}
		worksheet.Cells[2, "A"] = "comprendidos entre el " + desde + " y el " + hasta;
		worksheet.Cells[3, "A"] = alcance;
		worksheet.Cells[6, "A"] = "#";
		((_Worksheet)worksheet).get_Range((object)"A6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "B"] = "Fecha";
		((_Worksheet)worksheet).get_Range((object)"B6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "C"] = "Orden";
		((_Worksheet)worksheet).get_Range((object)"C6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "D"] = "Nombre";
		((_Worksheet)worksheet).get_Range((object)"D6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "E"] = "Rut";
		((_Worksheet)worksheet).get_Range((object)"E6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "F"] = "Domicilio";
		((_Worksheet)worksheet).get_Range((object)"F6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "G"] = Class4.NombreDe(1);
		((_Worksheet)worksheet).get_Range((object)"G6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "H"] = text;
		((_Worksheet)worksheet).get_Range((object)"H5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "H"] = PesquisaDe(elemento, "11");
		((_Worksheet)worksheet).get_Range((object)"H6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "I"] = text;
		((_Worksheet)worksheet).get_Range((object)"I5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "I"] = PesquisaDe(elemento, "12");
		((_Worksheet)worksheet).get_Range((object)"I6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "J"] = text;
		((_Worksheet)worksheet).get_Range((object)"J5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "J"] = PesquisaDe(elemento, "13");
		((_Worksheet)worksheet).get_Range((object)"J6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "K"] = text;
		((_Worksheet)worksheet).get_Range((object)"K5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "K"] = PesquisaDe(elemento, "14");
		((_Worksheet)worksheet).get_Range((object)"K6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "L"] = text;
		((_Worksheet)worksheet).get_Range((object)"L5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "L"] = PesquisaDe(elemento, "15");
		((_Worksheet)worksheet).get_Range((object)"L6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "M"] = text;
		((_Worksheet)worksheet).get_Range((object)"M5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "M"] = PesquisaDe(elemento, "16");
		((_Worksheet)worksheet).get_Range((object)"M6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "N"] = text;
		((_Worksheet)worksheet).get_Range((object)"N5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "N"] = PesquisaDe(elemento, "17");
		((_Worksheet)worksheet).get_Range((object)"N6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "O"] = text;
		((_Worksheet)worksheet).get_Range((object)"O5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "O"] = PesquisaDe(elemento, "18");
		((_Worksheet)worksheet).get_Range((object)"O6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "P"] = text;
		((_Worksheet)worksheet).get_Range((object)"P5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "P"] = PesquisaDe(elemento, "19");
		((_Worksheet)worksheet).get_Range((object)"P6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "Q"] = text;
		((_Worksheet)worksheet).get_Range((object)"Q5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "Q"] = PesquisaDe(elemento, "20");
		((_Worksheet)worksheet).get_Range((object)"Q6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "R"] = text;
		((_Worksheet)worksheet).get_Range((object)"R5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "R"] = PesquisaDe(elemento, "21");
		((_Worksheet)worksheet).get_Range((object)"R6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "S"] = text;
		((_Worksheet)worksheet).get_Range((object)"S5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "S"] = PesquisaDe(elemento, "22");
		((_Worksheet)worksheet).get_Range((object)"S6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "T"] = text;
		((_Worksheet)worksheet).get_Range((object)"T5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "T"] = PesquisaDe(elemento, "23");
		((_Worksheet)worksheet).get_Range((object)"T6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "U"] = text;
		((_Worksheet)worksheet).get_Range((object)"U5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "U"] = PesquisaDe(elemento, "24");
		((_Worksheet)worksheet).get_Range((object)"U6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "V"] = text;
		((_Worksheet)worksheet).get_Range((object)"V5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "V"] = PesquisaDe(elemento, "25");
		((_Worksheet)worksheet).get_Range((object)"V6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, "W"] = text;
		((_Worksheet)worksheet).get_Range((object)"W5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "W"] = PesquisaDe(elemento, "26");
		((_Worksheet)worksheet).get_Range((object)"W6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[6, "X"] = "Resultado";
		((_Worksheet)worksheet).get_Range((object)"X6", (object)Missing.Value).Font.Italic = true;
		if (Operators.CompareString(CBExamen.Text, "TBC", TextCompare: false) == 0)
		{
			worksheet.Cells[6, "Y"] = "Muestra";
			((_Worksheet)worksheet).get_Range((object)"Y6", (object)Missing.Value).Font.Italic = true;
		}
		checked
		{
			int num = DGVSeleccionV.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 7, "A"] = num2 + 1 + ")";
				worksheet.Cells[num2 + 7, "B"] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num2].Cells[0].Value);
				worksheet.Cells[num2 + 7, "C"] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num2].Cells[1].Value);
				worksheet.Cells[num2 + 7, "D"] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num2].Cells[2].Value);
				worksheet.Cells[num2 + 7, "E"] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num2].Cells[3].Value);
				worksheet.Cells[num2 + 7, "G"] = Class4.NombreDe("E1", Conversions.ToString(DGVSeleccionV.Rows[num2].Cells[4].Value));
				string text2 = ColumnaDe(elemento, Conversions.ToString(DGVSeleccionV.Rows[num2].Cells[5].Value));
				if (Versioned.IsNumeric(text2))
				{
					switch (text2)
					{
					case "11":
						worksheet.Cells[num2 + 7, "H"] = 1;
						break;
					case "12":
						worksheet.Cells[num2 + 7, "I"] = 1;
						break;
					case "13":
						worksheet.Cells[num2 + 7, "J"] = 1;
						break;
					case "14":
						worksheet.Cells[num2 + 7, "K"] = 1;
						break;
					case "15":
						worksheet.Cells[num2 + 7, "L"] = 1;
						break;
					case "16":
						worksheet.Cells[num2 + 7, "M"] = 1;
						break;
					case "17":
						worksheet.Cells[num2 + 7, "N"] = 1;
						break;
					case "18":
						worksheet.Cells[num2 + 7, "O"] = 1;
						break;
					case "19":
						worksheet.Cells[num2 + 7, "P"] = 1;
						break;
					case "20":
						worksheet.Cells[num2 + 7, "Q"] = 1;
						break;
					case "21":
						worksheet.Cells[num2 + 7, "R"] = 1;
						break;
					case "22":
						worksheet.Cells[num2 + 7, "S"] = 1;
						break;
					case "23":
						worksheet.Cells[num2 + 7, "T"] = 1;
						break;
					case "24":
						worksheet.Cells[num2 + 7, "U"] = 1;
						break;
					case "25":
						worksheet.Cells[num2 + 7, "V"] = 1;
						break;
					case "26":
						worksheet.Cells[num2 + 7, "W"] = 1;
						break;
					}
				}
				string text3 = Conversions.ToString(DGVSeleccionV.Rows[num2].Cells[6].Value);
				string left = Conversions.ToString(DGVSeleccionV.Rows[num2].Cells[9].Value);
				string text4 = "";
				for (int i = 21; (Operators.CompareString(Strings.Mid(text3, i, 1), "|", TextCompare: false) != 0) & (i < text3.Length); i++)
				{
					text4 += Strings.Mid(text3, i, 1);
				}
				worksheet.Cells[num2 + 7, "X"] = text4;
				if (Operators.CompareString(CBExamen.Text, "TBC", TextCompare: false) == 0)
				{
					if (Operators.CompareString(left, tbc, TextCompare: false) == 0)
					{
						worksheet.Cells[num2 + 7, "Y"] = "Primera";
					}
					if (Operators.CompareString(left, tbc2, TextCompare: false) == 0)
					{
						worksheet.Cells[num2 + 7, "Y"] = "Segunda";
					}
				}
				num2++;
			}
			int num5 = DGVSeleccionV.Rows.Count + 7;
			worksheet.Cells[num5, "a"] = "Total";
			((_Worksheet)worksheet).get_Range((object)("a" + num5), (object)Missing.Value).Font.Italic = true;
			((_Worksheet)worksheet).get_Range((object)("h" + num5), (object)Missing.Value).Formula = "=suma(h7:h" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("i" + num5), (object)Missing.Value).Formula = "=suma(i7:i" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("j" + num5), (object)Missing.Value).Formula = "=suma(j7:j" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("k" + num5), (object)Missing.Value).Formula = "=suma(k7:k" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("l" + num5), (object)Missing.Value).Formula = "=suma(l7:l" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("m" + num5), (object)Missing.Value).Formula = "=suma(m7:m" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("n" + num5), (object)Missing.Value).Formula = "=suma(n7:n" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("o" + num5), (object)Missing.Value).Formula = "=suma(o7:o" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("p" + num5), (object)Missing.Value).Formula = "=suma(p7:p" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("q" + num5), (object)Missing.Value).Formula = "=suma(q7:q" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("r" + num5), (object)Missing.Value).Formula = "=suma(r7:r" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("s" + num5), (object)Missing.Value).Formula = "=suma(s7:s" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("t" + num5), (object)Missing.Value).Formula = "=suma(t7:t" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("u" + num5), (object)Missing.Value).Formula = "=suma(u7:u" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("v" + num5), (object)Missing.Value).Formula = "=suma(v7:v" + (num5 - 1) + ")";
			((_Worksheet)worksheet).get_Range((object)("w" + num5), (object)Missing.Value).Formula = "=suma(w7:w" + (num5 - 1) + ")";
			worksheet.Application.Visible = true;
			string text5 = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\nobel1.0\\informes\\rpr" + text5 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\neolab2.0\\informes\\rpr" + text5 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
		}
	}

	public void Generar2(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		int[] array3 = new int[28];
		int[] array4 = new int[28];
		int i = 2;
		string text = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text2 = TBHoja.Text;
		string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				for (; oleDbDataReader.Read(); i++)
				{
					switch (i)
					{
					case 4:
						if (CHActFec.Checked)
						{
							string text4 = "MES: ";
							switch (DTPDesdeRnE.Value.Month)
							{
							case 1:
								text4 += "Enero";
								break;
							case 2:
								text4 += "Febrero";
								break;
							case 3:
								text4 += "Marzo";
								break;
							case 4:
								text4 += "Abril";
								break;
							case 5:
								text4 += "Mayo";
								break;
							case 6:
								text4 += "Junio";
								break;
							case 7:
								text4 += "Julio";
								break;
							case 8:
								text4 += "Agosto";
								break;
							case 9:
								text4 += "Septiembre";
								break;
							case 10:
								text4 += "Octubre";
								break;
							case 11:
								text4 += "Noviembre";
								break;
							case 12:
								text4 += "Diciembre";
								break;
							}
							OleDbConnection oleDbConnection3 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand();
							oleDbCommand2.Connection = oleDbConnection3;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + i + ":A" + i + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							text4 = "AÑO: " + DTPDesdeRnE.Value.Year;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (i + 1) + ":A" + (i + 1) + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						continue;
					default:
						if (0 == 0)
						{
							continue;
						}
						break;
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
						break;
					}
					OleDbConnection oleDbConnection4 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand();
					oleDbCommand3.Connection = oleDbConnection4;
					if (i > 18)
					{
						oleDbCommand3.CommandText = "UPDATE [" + text2 + "$D" + i + ":D" + i + "] SET F1 = '0'";
						oleDbCommand3.ExecuteNonQuery();
					}
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					if (i > 18)
					{
						oleDbCommand3.CommandText = "UPDATE [" + text2 + "$G" + i + ":G" + i + "] SET F1 = '0'";
						oleDbCommand3.ExecuteNonQuery();
					}
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$H" + i + ":H" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					int num = DGVR0.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string text5 = "";
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num2].Cells[3].Value)))
						{
							text5 = Conversions.ToString(DGVR0.Rows[num2].Cells[3].Value);
						}
						if (IdDe(text5, elemento) == i)
						{
							int num5 = Conversions.ToInteger(DGVR0.Rows[num2].Cells[2].Value);
							if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num2].Cells[4].Value, "Femenino", TextCompare: false))
							{
								int num6 = Conversions.ToInteger(text5);
								array2[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '" + array2[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
							}
							else
							{
								int num6 = Conversions.ToInteger(text5);
								array[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$D" + i + ":D" + i + "] SET F1 = '" + array[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
							}
						}
						num2++;
					}
					oleDbConnection4.Close();
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void Modificar2(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text = TBHoja.Text;
		int num = 0;
		int num2 = 9;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[TBHoja.Text];
		if (CHActFec.Checked)
		{
			string text2 = "MES: ";
			switch (DTPDesdeRnE.Value.Month)
			{
			case 1:
				text2 += "Enero";
				break;
			case 2:
				text2 += "Febrero";
				break;
			case 3:
				text2 += "Marzo";
				break;
			case 4:
				text2 += "Abril";
				break;
			case 5:
				text2 += "Mayo";
				break;
			case 6:
				text2 += "Junio";
				break;
			case 7:
				text2 += "Julio";
				break;
			case 8:
				text2 += "Agosto";
				break;
			case 9:
				text2 += "Septiembre";
				break;
			case 10:
				text2 += "Octubre";
				break;
			case 11:
				text2 += "Noviembre";
				break;
			case 12:
				text2 += "Diciembre";
				break;
			}
			worksheet.Cells[4, 1] = text2;
			text2 = "AÑO: " + DTPDesdeRnE.Value.Year;
			worksheet.Cells[5, 1] = text2;
		}
		int num3 = 11;
		checked
		{
			int num10;
			int num7;
			do
			{
				if (num3 > 18)
				{
					worksheet.Cells[num3, 4] = 0;
				}
				worksheet.Cells[num3, 5] = 0;
				if (num3 > 18)
				{
					worksheet.Cells[num3, 7] = 0;
				}
				worksheet.Cells[num3, 8] = 0;
				int num4 = DGVR0.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					string text3 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num5].Cells[3].Value)))
					{
						text3 = Conversions.ToString(DGVR0.Rows[num5].Cells[3].Value);
					}
					if (IdDe(text3, elemento) == num5)
					{
						int num8 = Conversions.ToInteger(DGVR0.Rows[num5].Cells[2].Value);
						if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num5].Cells[4].Value, "Femenino", TextCompare: false))
						{
							int num9 = Conversions.ToInteger(text3);
							array2[num9] += num8;
							worksheet.Cells[num3, 5] = array2[Conversions.ToInteger(text3)];
						}
						else
						{
							int num9 = Conversions.ToInteger(text3);
							array[num9] += num8;
							worksheet.Cells[num3, 4] = array[Conversions.ToInteger(text3)];
						}
					}
					num5++;
				}
				num3++;
				num10 = num3;
				num7 = 27;
			}
			while (num10 <= num7);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void Modificar2G(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		int[] array3 = new int[27];
		int[] array4 = new int[27];
		int[] array5 = new int[27];
		int[] array6 = new int[27];
		int[] array7 = new int[27];
		int[] array8 = new int[27];
		int[] array9 = new int[27];
		int[] array10 = new int[27];
		int[] array11 = new int[27];
		int[] array12 = new int[27];
		int[] array13 = new int[27];
		int[] array14 = new int[27];
		int[] array15 = new int[27];
		int[] array16 = new int[27];
		int[] array17 = new int[27];
		int[] array18 = new int[27];
		int[] array19 = new int[27];
		int[] array20 = new int[27];
		int[] array21 = new int[27];
		int[] array22 = new int[27];
		string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text = TBHoja.Text;
		int num = 0;
		int num2 = 9;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[TBHoja.Text];
		if (CHActFec.Checked)
		{
			string text2 = "MES: ";
			switch (DTPDesdeRnE.Value.Month)
			{
			case 1:
				text2 += "Enero";
				break;
			case 2:
				text2 += "Febrero";
				break;
			case 3:
				text2 += "Marzo";
				break;
			case 4:
				text2 += "Abril";
				break;
			case 5:
				text2 += "Mayo";
				break;
			case 6:
				text2 += "Junio";
				break;
			case 7:
				text2 += "Julio";
				break;
			case 8:
				text2 += "Agosto";
				break;
			case 9:
				text2 += "Septiembre";
				break;
			case 10:
				text2 += "Octubre";
				break;
			case 11:
				text2 += "Noviembre";
				break;
			case 12:
				text2 += "Diciembre";
				break;
			}
			worksheet.Cells[4, 1] = text2;
			text2 = "AÑO: " + DTPDesdeRnE.Value.Year;
			worksheet.Cells[5, 1] = text2;
		}
		int num3 = FilaMenor(elemento);
		checked
		{
			int num4 = num3 + 17;
			int num5 = num3;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				int num8 = 2;
				int num9;
				do
				{
					worksheet.Cells[num5, num8] = 0;
					num8++;
					num9 = num8;
					num7 = 49;
				}
				while (num9 <= num7);
				int num10 = DGVR0.Rows.Count - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num7 = num10;
					if (num12 > num7)
					{
						break;
					}
					int num13 = Conversions.ToInteger(DGVR0.Rows[num11].Cells[2].Value);
					string text3 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[3].Value)))
					{
						text3 = Conversions.ToString(DGVR0.Rows[num11].Cells[3].Value);
					}
					string text4 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[4].Value)))
					{
						text4 = Conversions.ToString(DGVR0.Rows[num11].Cells[4].Value);
					}
					string text5 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[5].Value)))
					{
						text5 = Conversions.ToString(DGVR0.Rows[num11].Cells[5].Value);
					}
					if (IdDe(text3, elemento) == num5)
					{
						if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num11].Cells[4].Value, "Femenino", TextCompare: false))
						{
							int num14 = Conversions.ToInteger(text3);
							array2[num14] += num13;
							worksheet.Cells[num5, 45] = array2[Conversions.ToInteger(text3)];
						}
						else
						{
							int num14 = Conversions.ToInteger(text3);
							array[num14] += num13;
							worksheet.Cells[num5, 44] = array[Conversions.ToInteger(text3)];
						}
						worksheet.Cells[num5, 2] = array[Conversions.ToInteger(text3)] + array2[Conversions.ToInteger(text3)];
						switch (text5)
						{
						case "01":
						{
							int num14 = Conversions.ToInteger(text3);
							array3[num14] += num13;
							worksheet.Cells[num5, 4] = array3[Conversions.ToInteger(text3)];
							break;
						}
						case "02":
						{
							int num14 = Conversions.ToInteger(text3);
							array4[num14] += num13;
							worksheet.Cells[num5, 6] = array4[Conversions.ToInteger(text3)];
							break;
						}
						case "03":
						{
							int num14 = Conversions.ToInteger(text3);
							array5[num14] += num13;
							worksheet.Cells[num5, 8] = array5[Conversions.ToInteger(text3)];
							break;
						}
						case "04":
						{
							int num14 = Conversions.ToInteger(text3);
							array6[num14] += num13;
							worksheet.Cells[num5, 10] = array6[Conversions.ToInteger(text3)];
							break;
						}
						case "05":
						{
							int num14 = Conversions.ToInteger(text3);
							array7[num14] += num13;
							worksheet.Cells[num5, 12] = array7[Conversions.ToInteger(text3)];
							break;
						}
						case "06":
						{
							int num14 = Conversions.ToInteger(text3);
							array8[num14] += num13;
							worksheet.Cells[num5, 14] = array8[Conversions.ToInteger(text3)];
							break;
						}
						case "07":
						{
							int num14 = Conversions.ToInteger(text3);
							array9[num14] += num13;
							worksheet.Cells[num5, 16] = array9[Conversions.ToInteger(text3)];
							break;
						}
						case "08":
						{
							int num14 = Conversions.ToInteger(text3);
							array10[num14] += num13;
							worksheet.Cells[num5, 18] = array10[Conversions.ToInteger(text3)];
							break;
						}
						case "09":
						{
							int num14 = Conversions.ToInteger(text3);
							array11[num14] += num13;
							worksheet.Cells[num5, 20] = array11[Conversions.ToInteger(text3)];
							break;
						}
						case "10":
						{
							int num14 = Conversions.ToInteger(text3);
							array12[num14] += num13;
							worksheet.Cells[num5, 22] = array12[Conversions.ToInteger(text3)];
							break;
						}
						case "11":
						{
							int num14 = Conversions.ToInteger(text3);
							array13[num14] += num13;
							worksheet.Cells[num5, 24] = array13[Conversions.ToInteger(text3)];
							break;
						}
						case "12":
						{
							int num14 = Conversions.ToInteger(text3);
							array14[num14] += num13;
							worksheet.Cells[num5, 26] = array14[Conversions.ToInteger(text3)];
							break;
						}
						case "13":
						{
							int num14 = Conversions.ToInteger(text3);
							array15[num14] += num13;
							worksheet.Cells[num5, 28] = array15[Conversions.ToInteger(text3)];
							break;
						}
						case "14":
						{
							int num14 = Conversions.ToInteger(text3);
							array16[num14] += num13;
							worksheet.Cells[num5, 30] = array16[Conversions.ToInteger(text3)];
							break;
						}
						case "15":
						{
							int num14 = Conversions.ToInteger(text3);
							array17[num14] += num13;
							worksheet.Cells[num5, 32] = array17[Conversions.ToInteger(text3)];
							break;
						}
						case "16":
						{
							int num14 = Conversions.ToInteger(text3);
							array18[num14] += num13;
							worksheet.Cells[num5, 34] = array18[Conversions.ToInteger(text3)];
							break;
						}
						case "17":
						{
							int num14 = Conversions.ToInteger(text3);
							array19[num14] += num13;
							worksheet.Cells[num5, 36] = array19[Conversions.ToInteger(text3)];
							break;
						}
						case "18":
						{
							int num14 = Conversions.ToInteger(text3);
							array20[num14] += num13;
							worksheet.Cells[num5, 38] = array20[Conversions.ToInteger(text3)];
							break;
						}
						case "19":
						{
							int num14 = Conversions.ToInteger(text3);
							array21[num14] += num13;
							worksheet.Cells[num5, 40] = array21[Conversions.ToInteger(text3)];
							break;
						}
						case "20":
						{
							int num14 = Conversions.ToInteger(text3);
							array22[num14] += num13;
							worksheet.Cells[num5, 42] = array22[Conversions.ToInteger(text3)];
							break;
						}
						}
					}
					num11++;
				}
				num5++;
			}
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void Generar2N(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		int i = 2;
		string text = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text2 = TBHoja.Text;
		string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				for (; oleDbDataReader.Read(); i++)
				{
					switch (i)
					{
					case 4:
						if (CHActFec.Checked)
						{
							string text4 = "MES: ";
							switch (DTPDesdeRnE.Value.Month)
							{
							case 1:
								text4 += "Enero";
								break;
							case 2:
								text4 += "Febrero";
								break;
							case 3:
								text4 += "Marzo";
								break;
							case 4:
								text4 += "Abril";
								break;
							case 5:
								text4 += "Mayo";
								break;
							case 6:
								text4 += "Junio";
								break;
							case 7:
								text4 += "Julio";
								break;
							case 8:
								text4 += "Agosto";
								break;
							case 9:
								text4 += "Septiembre";
								break;
							case 10:
								text4 += "Octubre";
								break;
							case 11:
								text4 += "Noviembre";
								break;
							case 12:
								text4 += "Diciembre";
								break;
							}
							OleDbConnection oleDbConnection3 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand();
							oleDbCommand2.Connection = oleDbConnection3;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + i + ":A" + i + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							text4 = "AÑO: " + DTPDesdeRnE.Value.Year;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (i + 1) + ":A" + (i + 1) + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						continue;
					default:
						if (0 == 0)
						{
							continue;
						}
						break;
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
						break;
					}
					OleDbConnection oleDbConnection4 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand();
					oleDbCommand3.Connection = oleDbConnection4;
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$C" + i + ":C" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					if (i > 17)
					{
						oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '0'";
						oleDbCommand3.ExecuteNonQuery();
					}
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$F" + i + ":F" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					int num = DGVR0.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string text5 = "";
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num2].Cells[3].Value)))
						{
							text5 = Conversions.ToString(DGVR0.Rows[num2].Cells[3].Value);
						}
						if (IdDe(text5, elemento) == i)
						{
							int num5 = Conversions.ToInteger(DGVR0.Rows[num2].Cells[2].Value);
							if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num2].Cells[4].Value, "Femenino", TextCompare: false))
							{
								int num6 = Conversions.ToInteger(text5);
								array2[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$F" + i + ":F" + i + "] SET F1 = '" + array2[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
							}
							else
							{
								int num6 = Conversions.ToInteger(text5);
								array[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '" + array[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
							}
							oleDbCommand3.CommandText = "UPDATE [" + text2 + "$C" + i + ":C" + i + "] SET F1 = '" + (array[Conversions.ToInteger(text5)] + array2[Conversions.ToInteger(text5)]) + "'";
							oleDbCommand3.ExecuteNonQuery();
						}
						num2++;
					}
					oleDbConnection4.Close();
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void Modificar2N(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text = TBHoja.Text;
		int num = 0;
		int num2 = 9;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[TBHoja.Text];
		if (CHActFec.Checked)
		{
			string text2 = "MES: ";
			switch (DTPDesdeRnE.Value.Month)
			{
			case 1:
				text2 += "Enero";
				break;
			case 2:
				text2 += "Febrero";
				break;
			case 3:
				text2 += "Marzo";
				break;
			case 4:
				text2 += "Abril";
				break;
			case 5:
				text2 += "Mayo";
				break;
			case 6:
				text2 += "Junio";
				break;
			case 7:
				text2 += "Julio";
				break;
			case 8:
				text2 += "Agosto";
				break;
			case 9:
				text2 += "Septiembre";
				break;
			case 10:
				text2 += "Octubre";
				break;
			case 11:
				text2 += "Noviembre";
				break;
			case 12:
				text2 += "Diciembre";
				break;
			}
			worksheet.Cells[4, 1] = text2;
			text2 = "AÑO: " + DTPDesdeRnE.Value.Year;
			worksheet.Cells[5, 1] = text2;
		}
		int num3 = 9;
		checked
		{
			int num10;
			int num7;
			do
			{
				worksheet.Cells[num3, 3] = 0;
				if (num3 > 17)
				{
					worksheet.Cells[num3, 5] = 0;
				}
				worksheet.Cells[num3, 6] = 0;
				int num4 = DGVR0.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					string text3 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num5].Cells[3].Value)))
					{
						text3 = Conversions.ToString(DGVR0.Rows[num5].Cells[3].Value);
					}
					if (IdDe(text3, elemento) == num3)
					{
						int num8 = Conversions.ToInteger(DGVR0.Rows[num5].Cells[2].Value);
						if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num5].Cells[4].Value, "Femenino", TextCompare: false))
						{
							int num9 = Conversions.ToInteger(text3);
							array2[num9] += num8;
							worksheet.Cells[num3, 6] = array2[Conversions.ToInteger(text3)];
						}
						else
						{
							int num9 = Conversions.ToInteger(text3);
							array[num9] += num8;
							worksheet.Cells[num3, 5] = array[Conversions.ToInteger(text3)];
						}
						worksheet.Cells[num3, 3] = array[Conversions.ToInteger(text3)] + array2[Conversions.ToInteger(text3)];
					}
					num5++;
				}
				num3++;
				num10 = num3;
				num7 = 26;
			}
			while (num10 <= num7);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void Modificar2NG(int elemento)
	{
		int[] array = new int[27];
		int[] array2 = new int[27];
		int[] array3 = new int[27];
		int[] array4 = new int[27];
		int[] array5 = new int[27];
		int[] array6 = new int[27];
		int[] array7 = new int[27];
		int[] array8 = new int[27];
		int[] array9 = new int[27];
		int[] array10 = new int[27];
		int[] array11 = new int[27];
		int[] array12 = new int[27];
		int[] array13 = new int[27];
		int[] array14 = new int[27];
		int[] array15 = new int[27];
		int[] array16 = new int[27];
		int[] array17 = new int[27];
		int[] array18 = new int[27];
		int[] array19 = new int[27];
		int[] array20 = new int[27];
		int[] array21 = new int[27];
		int[] array22 = new int[27];
		string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text = TBHoja.Text;
		int num = 0;
		int num2 = 9;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[TBHoja.Text];
		if (CHActFec.Checked)
		{
			string text2 = "MES: ";
			switch (DTPDesdeRnE.Value.Month)
			{
			case 1:
				text2 += "Enero";
				break;
			case 2:
				text2 += "Febrero";
				break;
			case 3:
				text2 += "Marzo";
				break;
			case 4:
				text2 += "Abril";
				break;
			case 5:
				text2 += "Mayo";
				break;
			case 6:
				text2 += "Junio";
				break;
			case 7:
				text2 += "Julio";
				break;
			case 8:
				text2 += "Agosto";
				break;
			case 9:
				text2 += "Septiembre";
				break;
			case 10:
				text2 += "Octubre";
				break;
			case 11:
				text2 += "Noviembre";
				break;
			case 12:
				text2 += "Diciembre";
				break;
			}
			worksheet.Cells[4, 1] = text2;
			text2 = "AÑO: " + DTPDesdeRnE.Value.Year;
			worksheet.Cells[5, 1] = text2;
		}
		int num3 = FilaMenor(elemento);
		checked
		{
			int num4 = num3 + 17;
			int num5 = num3;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				int num8 = 2;
				int num9;
				do
				{
					worksheet.Cells[num5, num8] = 0;
					num8++;
					num9 = num8;
					num7 = 49;
				}
				while (num9 <= num7);
				int num10 = DGVR0.Rows.Count - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num7 = num10;
					if (num12 > num7)
					{
						break;
					}
					int num13 = Conversions.ToInteger(DGVR0.Rows[num11].Cells[2].Value);
					string text3 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[3].Value)))
					{
						text3 = Conversions.ToString(DGVR0.Rows[num11].Cells[3].Value);
					}
					string text4 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[4].Value)))
					{
						text4 = Conversions.ToString(DGVR0.Rows[num11].Cells[4].Value);
					}
					string text5 = "";
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num11].Cells[5].Value)))
					{
						text5 = Conversions.ToString(DGVR0.Rows[num11].Cells[5].Value);
					}
					if (IdDe(text3, elemento) == num5)
					{
						if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num11].Cells[4].Value, "Femenino", TextCompare: false))
						{
							int num14 = Conversions.ToInteger(text3);
							array2[num14] += num13;
							worksheet.Cells[num5, 45] = array2[Conversions.ToInteger(text3)];
						}
						else
						{
							int num14 = Conversions.ToInteger(text3);
							array[num14] += num13;
							worksheet.Cells[num5, 44] = array[Conversions.ToInteger(text3)];
						}
						worksheet.Cells[num5, 2] = array[Conversions.ToInteger(text3)] + array2[Conversions.ToInteger(text3)];
						switch (text5)
						{
						case "01":
						{
							int num14 = Conversions.ToInteger(text3);
							array3[num14] += num13;
							worksheet.Cells[num5, 4] = array3[Conversions.ToInteger(text3)];
							break;
						}
						case "02":
						{
							int num14 = Conversions.ToInteger(text3);
							array4[num14] += num13;
							worksheet.Cells[num5, 6] = array4[Conversions.ToInteger(text3)];
							break;
						}
						case "03":
						{
							int num14 = Conversions.ToInteger(text3);
							array5[num14] += num13;
							worksheet.Cells[num5, 8] = array5[Conversions.ToInteger(text3)];
							break;
						}
						case "04":
						{
							int num14 = Conversions.ToInteger(text3);
							array6[num14] += num13;
							worksheet.Cells[num5, 10] = array6[Conversions.ToInteger(text3)];
							break;
						}
						case "05":
						{
							int num14 = Conversions.ToInteger(text3);
							array7[num14] += num13;
							worksheet.Cells[num5, 12] = array7[Conversions.ToInteger(text3)];
							break;
						}
						case "06":
						{
							int num14 = Conversions.ToInteger(text3);
							array8[num14] += num13;
							worksheet.Cells[num5, 14] = array8[Conversions.ToInteger(text3)];
							break;
						}
						case "07":
						{
							int num14 = Conversions.ToInteger(text3);
							array9[num14] += num13;
							worksheet.Cells[num5, 16] = array9[Conversions.ToInteger(text3)];
							break;
						}
						case "08":
						{
							int num14 = Conversions.ToInteger(text3);
							array10[num14] += num13;
							worksheet.Cells[num5, 18] = array10[Conversions.ToInteger(text3)];
							break;
						}
						case "09":
						{
							int num14 = Conversions.ToInteger(text3);
							array11[num14] += num13;
							worksheet.Cells[num5, 20] = array11[Conversions.ToInteger(text3)];
							break;
						}
						case "10":
						{
							int num14 = Conversions.ToInteger(text3);
							array12[num14] += num13;
							worksheet.Cells[num5, 22] = array12[Conversions.ToInteger(text3)];
							break;
						}
						case "11":
						{
							int num14 = Conversions.ToInteger(text3);
							array13[num14] += num13;
							worksheet.Cells[num5, 24] = array13[Conversions.ToInteger(text3)];
							break;
						}
						case "12":
						{
							int num14 = Conversions.ToInteger(text3);
							array14[num14] += num13;
							worksheet.Cells[num5, 26] = array14[Conversions.ToInteger(text3)];
							break;
						}
						case "13":
						{
							int num14 = Conversions.ToInteger(text3);
							array15[num14] += num13;
							worksheet.Cells[num5, 28] = array15[Conversions.ToInteger(text3)];
							break;
						}
						case "14":
						{
							int num14 = Conversions.ToInteger(text3);
							array16[num14] += num13;
							worksheet.Cells[num5, 30] = array16[Conversions.ToInteger(text3)];
							break;
						}
						case "15":
						{
							int num14 = Conversions.ToInteger(text3);
							array17[num14] += num13;
							worksheet.Cells[num5, 32] = array17[Conversions.ToInteger(text3)];
							break;
						}
						case "16":
						{
							int num14 = Conversions.ToInteger(text3);
							array18[num14] += num13;
							worksheet.Cells[num5, 34] = array18[Conversions.ToInteger(text3)];
							break;
						}
						case "17":
						{
							int num14 = Conversions.ToInteger(text3);
							array19[num14] += num13;
							worksheet.Cells[num5, 36] = array19[Conversions.ToInteger(text3)];
							break;
						}
						case "18":
						{
							int num14 = Conversions.ToInteger(text3);
							array20[num14] += num13;
							worksheet.Cells[num5, 38] = array20[Conversions.ToInteger(text3)];
							break;
						}
						case "19":
						{
							int num14 = Conversions.ToInteger(text3);
							array21[num14] += num13;
							worksheet.Cells[num5, 40] = array21[Conversions.ToInteger(text3)];
							break;
						}
						case "20":
						{
							int num14 = Conversions.ToInteger(text3);
							array22[num14] += num13;
							worksheet.Cells[num5, 42] = array22[Conversions.ToInteger(text3)];
							break;
						}
						}
					}
					num11++;
				}
				num5++;
			}
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void Generar2Compuesta()
	{
		string right = "0306038";
		int[] array = new int[27];
		int[] array2 = new int[27];
		int[] array3 = new int[27];
		int[] array4 = new int[27];
		int[] array5 = new int[27];
		int i = 2;
		string text = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text2 = TBHoja.Text;
		string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				for (; oleDbDataReader.Read(); i++)
				{
					switch (i)
					{
					case 4:
						if (CHActFec.Checked)
						{
							string text4 = "MES: ";
							switch (DTPDesdeRnE.Value.Month)
							{
							case 1:
								text4 += "Enero";
								break;
							case 2:
								text4 += "Febrero";
								break;
							case 3:
								text4 += "Marzo";
								break;
							case 4:
								text4 += "Abril";
								break;
							case 5:
								text4 += "Mayo";
								break;
							case 6:
								text4 += "Junio";
								break;
							case 7:
								text4 += "Julio";
								break;
							case 8:
								text4 += "Agosto";
								break;
							case 9:
								text4 += "Septiembre";
								break;
							case 10:
								text4 += "Octubre";
								break;
							case 11:
								text4 += "Noviembre";
								break;
							case 12:
								text4 += "Diciembre";
								break;
							}
							OleDbConnection oleDbConnection3 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand();
							oleDbCommand2.Connection = oleDbConnection3;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + i + ":A" + i + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							text4 = "AÑO: " + DTPDesdeRnE.Value.Year;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (i + 1) + ":A" + (i + 1) + "] SET F1 = '" + text4 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						continue;
					default:
						if (0 == 0)
						{
							continue;
						}
						break;
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
						break;
					}
					OleDbConnection oleDbConnection4 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand();
					oleDbCommand3.Connection = oleDbConnection4;
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$B" + i + ":B" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$C" + i + ":C" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					if (i > 18)
					{
						oleDbCommand3.CommandText = "UPDATE [" + text2 + "$D" + i + ":D" + i + "] SET F1 = '0'";
						oleDbCommand3.ExecuteNonQuery();
					}
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					if (i > 18)
					{
						oleDbCommand3.CommandText = "UPDATE [" + text2 + "$G" + i + ":G" + i + "] SET F1 = '0'";
						oleDbCommand3.ExecuteNonQuery();
					}
					oleDbCommand3.CommandText = "UPDATE [" + text2 + "$H" + i + ":H" + i + "] SET F1 = '0'";
					oleDbCommand3.ExecuteNonQuery();
					int num = DGVR0.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string text5 = "";
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num2].Cells[3].Value)))
						{
							text5 = Conversions.ToString(DGVR0.Rows[num2].Cells[3].Value);
						}
						if (Operators.CompareString(text5, i.ToString(), TextCompare: false) == 0)
						{
							int num5 = Conversions.ToInteger(DGVR0.Rows[num2].Cells[2].Value);
							string text6 = Conversions.ToString(DGVR0.Rows[num2].Cells[5].Value);
							int j = 21;
							string text7 = "";
							for (; (Operators.CompareString(Strings.Mid(text6, j, 1), "|", TextCompare: false) != 0) & (j < text6.Length); j++)
							{
								text7 += Strings.Mid(text6, j, 1);
							}
							int num6;
							if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num2].Cells[4].Value, "Femenino", TextCompare: false))
							{
								num6 = Conversions.ToInteger(text5);
								array3[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$E" + i + ":E" + i + "] SET F1 = '" + array3[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
								if ((Operators.CompareString(text7, "No reactivo", TextCompare: false) != 0) & (Operators.CompareString(text7, "", TextCompare: false) != 0))
								{
									num6 = Conversions.ToInteger(text5);
									array5[num6]++;
									oleDbCommand3.CommandText = "UPDATE [" + text2 + "$H" + i + ":H" + i + "] SET F1 = '" + array5[Conversions.ToInteger(text5)] + "'";
									oleDbCommand3.ExecuteNonQuery();
								}
							}
							else
							{
								num6 = Conversions.ToInteger(text5);
								array2[num6] += num5;
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$D" + i + ":D" + i + "] SET F1 = '" + array2[Conversions.ToInteger(text5)] + "'";
								oleDbCommand3.ExecuteNonQuery();
								if ((Operators.CompareString(text7, "No reactivo", TextCompare: false) != 0) & (Operators.CompareString(text7, "", TextCompare: false) != 0))
								{
									num6 = Conversions.ToInteger(text5);
									array4[num6]++;
									oleDbCommand3.CommandText = "UPDATE [" + text2 + "$G" + i + ":G" + i + "] SET F1 = '" + array4[Conversions.ToInteger(text5)] + "'";
									oleDbCommand3.ExecuteNonQuery();
								}
							}
							num6 = Conversions.ToInteger(text5);
							array[num6] += num5;
							if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num2].Cells[0].Value, right, TextCompare: false))
							{
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$C" + i + ":C" + i + "] SET F1 = '" + array[Conversions.ToInteger(text5)] + "'";
							}
							else
							{
								oleDbCommand3.CommandText = "UPDATE [" + text2 + "$B" + i + ":B" + i + "] SET F1 = '" + array[Conversions.ToInteger(text5)] + "'";
							}
							oleDbCommand3.ExecuteNonQuery();
						}
						num2++;
					}
					oleDbConnection4.Close();
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void Generar20(int elemento)
	{
		int[] array = new int[28];
		int[] array2 = new int[28];
		int num = 2;
		string text = TBUbicacion.Text + "\\" + TBNombre.Text;
		string text2 = TBHoja.Text;
		string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				oleDbConnection2.Open();
				while (oleDbDataReader.Read())
				{
					int num2 = num;
					if ((num2 >= 11 && num2 <= 27) ? true : false)
					{
						OleDbConnection oleDbConnection3 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
						oleDbConnection3.Open();
						OleDbCommand oleDbCommand2 = new OleDbCommand();
						oleDbCommand2.Connection = oleDbConnection3;
						oleDbCommand2.CommandText = "UPDATE [" + text2 + "$D" + num + ":D" + num + "] SET F1 = '0'";
						oleDbCommand2.ExecuteNonQuery();
						oleDbCommand2.CommandText = "UPDATE [" + text2 + "$E" + num + ":E" + num + "] SET F1 = '0'";
						oleDbCommand2.ExecuteNonQuery();
						int num3 = DGVR0.Rows.Count - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							string codigo = "";
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[3].Value)))
							{
								codigo = Conversions.ToString(DGVR0.Rows[num4].Cells[3].Value);
							}
							if (IdDe(codigo, elemento) == num)
							{
								if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num4].Cells[4].Value, "Femenino", TextCompare: false))
								{
									oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$E"), num.ToString()), ":E"), num.ToString()), "] SET F1 = '"), DGVR0.Rows[num4].Cells[2].Value), "'"));
								}
								else
								{
									oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$D"), num.ToString()), ":D"), num.ToString()), "] SET F1 = '"), DGVR0.Rows[num4].Cells[2].Value), "'"));
								}
								oleDbCommand2.ExecuteNonQuery();
							}
							num4++;
						}
						oleDbConnection3.Close();
					}
					num++;
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void GenerarNuevaPlanilla()
	{
		int num = 0;
		string text = "0";
		string text2 = "0";
		int num2 = 0;
		checked
		{
			int num3 = reg - 1;
			int num4 = 0;
			string[] array = default;
			int[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
				array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
				array[num2] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
				array2[num2] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
				num2++;
				num4++;
			}
			int num7 = num2 - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				bool flag = false;
				int num10 = max;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Operators.CompareString(array[num8], desglosables[0, num11], TextCompare: false) == 0)
					{
						flag = true;
						int num13 = 1;
						while (Operators.CompareString(desglosables[num13, num11], "", TextCompare: false) != 0)
						{
							int num14 = Array.IndexOf(array, desglosables[num13, num11]);
							if (num14 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
								array[num2] = desglosables[num13, num11];
								array2[num2] = array2[num8];
								num2++;
							}
							else
							{
								int[] array3 = array2;
								int num15 = num14;
								array3[num15] = array2[num15] + array2[num8];
							}
							num13++;
							int num16 = num13;
							num6 = 25;
							if (num16 > num6)
							{
								break;
							}
						}
					}
					num11++;
				}
				if (flag)
				{
					array2[num8] = 0;
				}
				num8++;
			}
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Add(Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
			worksheet.Cells[1, 1] = "SERVICIO DE SALUD";
			int num17 = 2;
			string text3 = TBUbicacion.Text + "\\" + TBNombre.Text;
			string text4 = TBHoja.Text;
			string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection);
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
						switch (num17)
						{
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
						case 9:
						case 12:
						case 104:
						case 175:
						case 182:
						case 246:
						case 330:
						case 376:
						case 411:
						case 495:
						case 498:
						case 500:
						case 511:
						case 519:
						case 526:
						case 531:
						case 537:
						case 541:
						case 545:
						case 547:
						case 556:
						case 569:
						case 594:
						case 612:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							break;
						case 10:
						case 588:
						case 591:
						case 592:
						case 610:
						case 613:
						case 614:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							worksheet.Cells[num17, 2] = oleDbDataReader[1].ToString();
							worksheet.Cells[num17, 3] = oleDbDataReader[2].ToString();
							worksheet.Cells[num17, 4] = oleDbDataReader[3].ToString();
							worksheet.Cells[num17, 5] = oleDbDataReader[4].ToString();
							worksheet.Cells[num17, 6] = oleDbDataReader[5].ToString();
							break;
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
						case 21:
						case 22:
						case 23:
						case 24:
						case 25:
						case 26:
						case 27:
						case 28:
						case 29:
						case 30:
						case 31:
						case 32:
						case 33:
						case 34:
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
						case 40:
						case 41:
						case 42:
						case 43:
						case 44:
						case 45:
						case 46:
						case 47:
						case 48:
						case 49:
						case 50:
						case 51:
						case 52:
						case 53:
						case 54:
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						case 64:
						case 65:
						case 66:
						case 67:
						case 68:
						case 69:
						case 70:
						case 71:
						case 72:
						case 73:
						case 74:
						case 75:
						case 76:
						case 77:
						case 78:
						case 79:
						case 80:
						case 81:
						case 82:
						case 83:
						case 84:
						case 85:
						case 86:
						case 87:
						case 88:
						case 89:
						case 90:
						case 91:
						case 92:
						case 93:
						case 94:
						case 95:
						case 96:
						case 97:
						case 98:
						case 99:
						case 100:
						case 101:
						case 102:
						case 105:
						case 106:
						case 107:
						case 108:
						case 109:
						case 110:
						case 111:
						case 112:
						case 113:
						case 114:
						case 115:
						case 116:
						case 117:
						case 118:
						case 119:
						case 120:
						case 121:
						case 122:
						case 123:
						case 124:
						case 125:
						case 126:
						case 127:
						case 128:
						case 129:
						case 130:
						case 131:
						case 132:
						case 133:
						case 134:
						case 135:
						case 136:
						case 137:
						case 138:
						case 139:
						case 140:
						case 141:
						case 142:
						case 143:
						case 144:
						case 145:
						case 146:
						case 147:
						case 148:
						case 149:
						case 150:
						case 151:
						case 152:
						case 153:
						case 154:
						case 155:
						case 156:
						case 157:
						case 158:
						case 159:
						case 160:
						case 161:
						case 162:
						case 163:
						case 164:
						case 165:
						case 166:
						case 167:
						case 168:
						case 169:
						case 170:
						case 171:
						case 172:
						case 173:
						case 176:
						case 177:
						case 178:
						case 179:
						case 180:
						case 183:
						case 184:
						case 185:
						case 186:
						case 187:
						case 188:
						case 189:
						case 190:
						case 191:
						case 192:
						case 193:
						case 194:
						case 195:
						case 196:
						case 197:
						case 198:
						case 199:
						case 200:
						case 201:
						case 202:
						case 203:
						case 204:
						case 205:
						case 206:
						case 207:
						case 208:
						case 209:
						case 210:
						case 211:
						case 212:
						case 213:
						case 214:
						case 215:
						case 216:
						case 217:
						case 218:
						case 219:
						case 220:
						case 221:
						case 222:
						case 223:
						case 224:
						case 225:
						case 226:
						case 227:
						case 228:
						case 229:
						case 230:
						case 231:
						case 232:
						case 233:
						case 234:
						case 235:
						case 236:
						case 237:
						case 238:
						case 239:
						case 240:
						case 241:
						case 242:
						case 243:
						case 244:
						case 247:
						case 248:
						case 249:
						case 250:
						case 251:
						case 252:
						case 253:
						case 254:
						case 255:
						case 256:
						case 257:
						case 258:
						case 259:
						case 260:
						case 261:
						case 262:
						case 263:
						case 264:
						case 265:
						case 266:
						case 267:
						case 268:
						case 269:
						case 270:
						case 271:
						case 272:
						case 273:
						case 274:
						case 275:
						case 276:
						case 277:
						case 278:
						case 279:
						case 280:
						case 281:
						case 282:
						case 283:
						case 284:
						case 285:
						case 286:
						case 287:
						case 288:
						case 289:
						case 290:
						case 291:
						case 292:
						case 293:
						case 294:
						case 295:
						case 296:
						case 297:
						case 298:
						case 299:
						case 300:
						case 301:
						case 302:
						case 303:
						case 304:
						case 305:
						case 306:
						case 307:
						case 308:
						case 309:
						case 310:
						case 311:
						case 312:
						case 313:
						case 314:
						case 315:
						case 316:
						case 317:
						case 318:
						case 319:
						case 320:
						case 321:
						case 322:
						case 323:
						case 324:
						case 325:
						case 326:
						case 327:
						case 328:
						case 331:
						case 332:
						case 333:
						case 334:
						case 335:
						case 336:
						case 337:
						case 338:
						case 339:
						case 340:
						case 341:
						case 342:
						case 343:
						case 344:
						case 345:
						case 346:
						case 347:
						case 348:
						case 349:
						case 350:
						case 351:
						case 352:
						case 353:
						case 354:
						case 355:
						case 356:
						case 357:
						case 358:
						case 359:
						case 360:
						case 361:
						case 362:
						case 363:
						case 364:
						case 365:
						case 366:
						case 367:
						case 368:
						case 369:
						case 370:
						case 371:
						case 372:
						case 373:
						case 374:
						case 377:
						case 378:
						case 379:
						case 380:
						case 381:
						case 382:
						case 383:
						case 384:
						case 385:
						case 386:
						case 387:
						case 388:
						case 389:
						case 390:
						case 391:
						case 392:
						case 393:
						case 394:
						case 395:
						case 396:
						case 397:
						case 398:
						case 399:
						case 400:
						case 401:
						case 402:
						case 403:
						case 404:
						case 405:
						case 406:
						case 407:
						case 408:
						{
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							worksheet.Cells[num17, 2] = oleDbDataReader[1].ToString();
							string text5 = CodigoPrestacion(oleDbDataReader[0].ToString());
							string value = Conversions.ToString(Array.IndexOf(array, text5));
							if (Conversions.ToDouble(value) != -1.0)
							{
								worksheet.Cells[num17, 3] = array2[Conversions.ToInteger(value)];
								break;
							}
							text5 = GenericoDe(text5);
							value = Conversions.ToString(Array.IndexOf(array, text5));
							if (Conversions.ToDouble(value) != -1.0)
							{
								worksheet.Cells[num17, 3] = array2[Conversions.ToInteger(value)];
							}
							else
							{
								worksheet.Cells[num17, 3] = 0;
							}
							break;
						}
						case 103:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c103", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c103", (object)Missing.Value).Formula = "=suma(c13:c102)";
							break;
						case 174:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c174", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c174", (object)Missing.Value).Formula = "=suma(c105:c173)";
							break;
						case 181:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c181", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c181", (object)Missing.Value).Formula = "=suma(c176:c180)";
							break;
						case 245:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c245", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c245", (object)Missing.Value).Formula = "=suma(c183:c244)";
							break;
						case 329:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c329", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c329", (object)Missing.Value).Formula = "=suma(c247:c328)";
							break;
						case 375:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c375", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c375", (object)Missing.Value).Formula = "=suma(c331:c374)";
							break;
						case 409:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c409", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c409", (object)Missing.Value).Formula = "=suma(c377:c408)";
							break;
						case 410:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c410", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c410", (object)Missing.Value).Formula = "=c103+c174+c181+c245+c329+c375+c409";
							break;
						case 412:
						case 413:
						case 414:
						case 415:
						case 416:
						case 417:
						case 418:
						case 419:
						case 420:
						case 421:
						case 422:
						case 423:
						case 424:
						case 425:
						case 426:
						case 427:
						case 428:
						case 429:
						case 430:
						case 431:
						case 432:
						case 433:
						case 434:
						case 435:
						case 436:
						case 437:
						case 438:
						case 439:
						case 440:
						case 441:
						case 442:
						case 443:
						case 444:
						case 445:
						case 446:
						case 447:
						case 448:
						case 449:
						case 450:
						case 451:
						case 452:
						case 453:
						case 454:
						case 455:
						case 456:
						case 457:
						case 458:
						case 459:
						case 460:
						case 461:
						case 462:
						case 463:
						case 464:
						case 465:
						case 466:
						case 467:
						case 468:
						case 469:
						case 470:
						case 471:
						case 472:
						case 473:
						case 474:
						case 475:
						case 476:
						case 477:
						case 478:
						case 479:
						case 480:
						case 481:
						case 482:
						case 483:
						case 484:
						case 485:
						case 486:
						case 487:
						case 488:
						case 489:
						case 490:
						case 491:
						case 492:
						case 493:
						case 494:
						case 499:
						case 501:
						case 502:
						case 503:
						case 504:
						case 505:
						case 506:
						case 507:
						case 508:
						case 509:
						case 512:
						case 513:
						case 514:
						case 515:
						case 516:
						case 517:
						case 520:
						case 521:
						case 522:
						case 523:
						case 524:
						case 527:
						case 528:
						case 529:
						case 532:
						case 533:
						case 534:
						case 535:
						case 538:
						case 539:
						case 542:
						case 543:
						case 546:
						case 548:
						case 549:
						case 550:
						case 551:
						case 552:
						case 553:
						case 554:
						case 557:
						case 558:
						case 559:
						case 560:
						case 561:
						case 562:
						case 563:
						case 564:
						case 565:
						case 566:
						case 567:
						case 570:
						case 571:
						case 572:
						case 573:
						case 574:
						case 575:
						case 576:
						case 577:
						case 578:
						case 579:
						case 580:
						case 581:
						case 582:
						case 583:
						case 584:
						case 585:
						case 597:
						case 598:
						case 599:
						case 600:
						case 601:
						case 602:
						case 603:
						case 604:
						case 605:
						case 606:
						case 607:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							worksheet.Cells[num17, 2] = oleDbDataReader[1].ToString();
							worksheet.Cells[num17, 3] = 0;
							break;
						case 496:
						case 497:
						case 595:
						case 596:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							worksheet.Cells[num17, 2] = oleDbDataReader[1].ToString();
							worksheet.Cells[num17, 3] = oleDbDataReader[2].ToString();
							worksheet.Cells[num17, 4] = oleDbDataReader[3].ToString();
							worksheet.Cells[num17, 5] = oleDbDataReader[4].ToString();
							worksheet.Cells[num17, 6] = oleDbDataReader[5].ToString();
							worksheet.Cells[num17, 7] = oleDbDataReader[5].ToString();
							worksheet.Cells[num17, 8] = oleDbDataReader[5].ToString();
							break;
						case 510:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c510", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c510", (object)Missing.Value).Formula = "=suma(c501:c509)";
							break;
						case 518:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c518", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c518", (object)Missing.Value).Formula = "=suma(c512:c517)";
							break;
						case 525:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c525", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c525", (object)Missing.Value).Formula = "=suma(c520:c524)";
							break;
						case 530:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c530", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c530", (object)Missing.Value).Formula = "=suma(c527:c529)";
							break;
						case 536:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c536", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c536", (object)Missing.Value).Formula = "=suma(c532:c535)";
							break;
						case 540:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c540", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c540", (object)Missing.Value).Formula = "=suma(c538:c539)";
							break;
						case 544:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c544", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c544", (object)Missing.Value).Formula = "=suma(c542:c543)";
							break;
						case 555:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c555", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c555", (object)Missing.Value).Formula = "=suma(c548:c554)";
							break;
						case 568:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c568", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c568", (object)Missing.Value).Formula = "=suma(c557:c567)";
							break;
						case 586:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c586", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c586", (object)Missing.Value).Formula = "=suma(c570:c585)";
							break;
						case 593:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c593", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c593", (object)Missing.Value).Formula = "=suma(c591:c592)";
							break;
						case 608:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c608", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c608", (object)Missing.Value).Formula = "=suma(c597:c607)";
							break;
						case 615:
							worksheet.Cells[num17, 1] = oleDbDataReader[0].ToString();
							((_Worksheet)worksheet).get_Range((object)"c615", (object)Missing.Value).Font.Bold = true;
							((_Worksheet)worksheet).get_Range((object)"c615", (object)Missing.Value).Formula = "=suma(c613:c614)";
							break;
						}
						num17++;
					}
					oleDbConnection2.Close();
				}
			}
			worksheet.Application.Visible = true;
			string text6 = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\nobel1.0\\informes\\remBM18A" + text6 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\neolab2.0\\informes\\remBM18A" + text6 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
		}
	}

	public void ModificarPlanilla()
	{
		int num = 0;
		string text = "0";
		string text2 = "0";
		int num2 = 0;
		checked
		{
			int num3 = reg - 1;
			int num4 = 0;
			string[] array = default;
			int[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = ((array != null) ? Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[0].Value)) : (-1));
				if (num7 == -1)
				{
					array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
					array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
					array[num2] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
					array2[num2] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
					num2++;
				}
				else
				{
					int[] array3 = array2;
					int num8 = num7;
					array3[num8] = Conversions.ToInteger(Operators.AddObject(array2[num8], DGVR0.Rows[num4].Cells[2].Value));
				}
				num4++;
			}
			int num9 = num2 - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num6 = num9;
				if (num11 > num6)
				{
					break;
				}
				bool flag = false;
				int num12 = max;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num6 = num12;
					if (num14 > num6)
					{
						break;
					}
					if (Operators.CompareString(array[num10], desglosables[0, num13], TextCompare: false) == 0)
					{
						flag = true;
						int num15 = 1;
						while (Operators.CompareString(desglosables[num15, num13], "", TextCompare: false) != 0)
						{
							int num16 = Array.IndexOf(array, desglosables[num15, num13]);
							if (num16 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
								array[num2] = desglosables[num15, num13];
								array2[num2] = array2[num10];
								num2++;
							}
							else
							{
								int[] array4 = array2;
								int num8 = num16;
								array4[num8] = array2[num8] + array2[num10];
							}
							num15++;
							int num17 = num15;
							num6 = 25;
							if (num17 > num6)
							{
								break;
							}
						}
					}
					num13++;
				}
				if (flag)
				{
					array2[num10] = 0;
				}
				num10++;
			}
			int i = 2;
			string text3 = TBUbicacion.Text + "\\" + TBNombre.Text;
			string text4 = TBHoja.Text;
			string text5 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(text5);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection);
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
				for (; oleDbDataReader.Read(); i++)
				{
					int num18 = i;
					switch (num18)
					{
					case 4:
						if (CHActFec.Checked)
						{
							string text6 = "MES: ";
							switch (DTPDesdeRnE.Value.Month)
							{
							case 1:
								text6 += "Enero";
								break;
							case 2:
								text6 += "Febrero";
								break;
							case 3:
								text6 += "Marzo";
								break;
							case 4:
								text6 += "Abril";
								break;
							case 5:
								text6 += "Mayo";
								break;
							case 6:
								text6 += "Junio";
								break;
							case 7:
								text6 += "Julio";
								break;
							case 8:
								text6 += "Agosto";
								break;
							case 9:
								text6 += "Septiembre";
								break;
							case 10:
								text6 += "Octubre";
								break;
							case 11:
								text6 += "Noviembre";
								break;
							case 12:
								text6 += "Diciembre";
								break;
							}
							OleDbConnection oleDbConnection3 = new OleDbConnection(text5.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand();
							oleDbCommand2.Connection = oleDbConnection3;
							oleDbCommand2.CommandText = "UPDATE [" + text4 + "$A" + i + ":A" + i + "] SET F1 = '" + text6 + "'";
							oleDbCommand2.ExecuteNonQuery();
							text6 = "AÑO: " + DTPDesdeRnE.Value.Year;
							oleDbCommand2.CommandText = "UPDATE [" + text4 + "$A" + (i + 1) + ":A" + (i + 1) + "] SET F1 = '" + text6 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						continue;
					default:
						if ((num18 < 105 || num18 > 173) && (num18 < 176 || num18 > 180) && (num18 < 183 || num18 > 244) && (num18 < 247 || num18 > 328) && (num18 < 331 || num18 > 374) && (num18 < 377 || num18 > 408))
						{
							continue;
						}
						break;
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
					case 41:
					case 42:
					case 43:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
					case 65:
					case 66:
					case 67:
					case 68:
					case 69:
					case 70:
					case 71:
					case 72:
					case 73:
					case 74:
					case 75:
					case 76:
					case 77:
					case 78:
					case 79:
					case 80:
					case 81:
					case 82:
					case 83:
					case 84:
					case 85:
					case 86:
					case 87:
					case 88:
					case 89:
					case 90:
					case 91:
					case 92:
					case 93:
					case 94:
					case 95:
					case 96:
					case 97:
					case 98:
					case 99:
					case 100:
					case 101:
					case 102:
						break;
					}
					if (1 == 0)
					{
						continue;
					}
					string text7 = CodigoPrestacion(oleDbDataReader[0].ToString());
					int num19 = 0;
					int num20 = 0;
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo, factor FROM examenesdefL WHERE generico= '" + text7 + "'", oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								string text8 = oleDbDataReader2["codigo"].ToString();
								int num21 = 1;
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["factor"])))
								{
									num21 = Conversions.ToInteger(oleDbDataReader2["factor"]);
								}
								string value = Conversions.ToString(Array.IndexOf(array, text8));
								if (Conversions.ToDouble(value) != -1.0)
								{
									num20 += array2[Conversions.ToInteger(value)] * num21;
									num19 = DerivadoDe(text8);
								}
							}
						}
					}
					OleDbConnection oleDbConnection5 = new OleDbConnection(text5.Replace("HDR=YES", "HDR=NO"));
					oleDbConnection5.Open();
					OleDbCommand oleDbCommand4 = new OleDbCommand();
					oleDbCommand4.Connection = oleDbConnection5;
					if (num19 == 1)
					{
						oleDbCommand4.CommandText = "UPDATE [" + text4 + "$F" + i + ":F" + i + "] SET F1 = '" + num20 + "'";
						oleDbCommand4.ExecuteNonQuery();
					}
					else
					{
						oleDbCommand4.CommandText = "UPDATE [" + text4 + "$E" + i + ":E" + i + "] SET F1 = '" + num20 + "'";
						oleDbCommand4.ExecuteNonQuery();
					}
					oleDbConnection5.Close();
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void ModificarPlanillaDetallada()
	{
		int num = 0;
		int num2 = 0;
		string text = "0";
		string text2 = "0";
		int num3 = 0;
		checked
		{
			int num4 = reg - 1;
			int num5 = 0;
			string[] array = default;
			int[] array2 = default;
			int[] array3 = default;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				int num8 = ((array != null) ? Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num5].Cells[0].Value)) : (-1));
				if (num8 == -1)
				{
					array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
					array2 = (int[])Utils.CopyArray(array2, new int[num3 + 1]);
					array3 = (int[])Utils.CopyArray(array3, new int[num3 + 1]);
					array[num3] = Conversions.ToString(DGVR0.Rows[num5].Cells[0].Value);
					array2[num3] = Conversions.ToInteger(DGVR0.Rows[num5].Cells[2].Value);
					array3[num3] = 0;
					num3++;
				}
				else
				{
					int[] array4 = array2;
					int num9 = num8;
					array4[num9] = Conversions.ToInteger(Operators.AddObject(array2[num9], DGVR0.Rows[num5].Cells[2].Value));
				}
				num5++;
			}
			int num10 = num3 - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				int num7 = num10;
				if (num12 > num7)
				{
					break;
				}
				bool flag = false;
				int num13 = max;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num7 = num13;
					if (num15 > num7)
					{
						break;
					}
					if (Operators.CompareString(array[num11], desglosables[0, num14], TextCompare: false) == 0)
					{
						flag = true;
						int num16 = 1;
						while (Operators.CompareString(desglosables[num16, num14], "", TextCompare: false) != 0)
						{
							int num17 = Array.IndexOf(array, desglosables[num16, num14]);
							if (num17 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num3 + 1]);
								array3 = (int[])Utils.CopyArray(array3, new int[num3 + 1]);
								array[num3] = desglosables[num16, num14];
								array2[num3] = array2[num11];
								array3[num3] = 0;
								num3++;
							}
							else
							{
								int[] array5 = array2;
								int num9 = num17;
								array5[num9] = array2[num9] + array2[num11];
							}
							num16++;
							int num18 = num16;
							num7 = 25;
							if (num18 > num7)
							{
								break;
							}
						}
					}
					num14++;
				}
				if (flag)
				{
					array2[num11] = 0;
				}
				num11++;
			}
			int num19 = reg2 - 1;
			int num20 = 0;
			while (true)
			{
				int num21 = num20;
				int num7 = num19;
				if (num21 > num7)
				{
					break;
				}
				int num22 = Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR1.Rows[num20].Cells[0].Value));
				if (num22 != -1)
				{
					int[] array6 = array3;
					int num9 = num22;
					array6[num9] = Conversions.ToInteger(Operators.AddObject(array3[num9], DGVR1.Rows[num20].Cells[2].Value));
				}
				else
				{
					array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
					array2 = (int[])Utils.CopyArray(array2, new int[num3 + 1]);
					array3 = (int[])Utils.CopyArray(array3, new int[num3 + 1]);
					array[num3] = Conversions.ToString(DGVR1.Rows[num20].Cells[0].Value);
					array2[num3] = 0;
					array3[num3] = Conversions.ToInteger(DGVR1.Rows[num20].Cells[2].Value);
					num3++;
				}
				num20++;
			}
			int num23 = num3 - 1;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				int num7 = num23;
				if (num25 > num7)
				{
					break;
				}
				bool flag2 = false;
				int num26 = max;
				int num27 = 0;
				while (true)
				{
					int num28 = num27;
					num7 = num26;
					if (num28 > num7)
					{
						break;
					}
					if (Operators.CompareString(array[num24], desglosables[0, num27], TextCompare: false) == 0)
					{
						flag2 = true;
						int num29 = 1;
						while (Operators.CompareString(desglosables[num29, num27], "", TextCompare: false) != 0)
						{
							int num30 = Array.IndexOf(array, desglosables[num29, num27]);
							if (num30 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num3 + 1]);
								array3 = (int[])Utils.CopyArray(array3, new int[num3 + 1]);
								array[num3] = desglosables[num29, num27];
								array2[num3] = 0;
								array3[num3] = array3[num24];
								num3++;
							}
							else
							{
								int[] array7 = array3;
								int num9 = num30;
								array7[num9] = array3[num9] + array3[num24];
							}
							num29++;
							int num31 = num29;
							num7 = 25;
							if (num31 > num7)
							{
								break;
							}
						}
					}
					num27++;
				}
				if (flag2)
				{
					array3[num24] = 0;
				}
				num24++;
			}
			string text3 = Class4.CodigoDe("E1", CBEContenido1.Text);
			string text4 = Strings.Format(DTPDesdeRnE.Value.Year) + Strings.Format(DTPDesdeRnE.Value.Month, "00");
			string text5 = "0310002";
			string text6 = "0310003";
			string text7 = "0302005A";
			string text8 = "0302005B";
			string text9 = "0302005C";
			string text10 = "0302005D";
			string text11 = "0302005E";
			string text12 = "0302005F";
			string text13 = "0302005G";
			string text14 = "0302005H";
			string text15 = "0302032";
			string text16 = "0309013";
			string text17 = "0309010-2";
			string text18 = "0309010A";
			string text19 = "0302034";
			string text20 = "0302067";
			string text21 = "0302068";
			string text22 = "0302064";
			string text23 = "0301041";
			string text24 = "0302076";
			string text25 = "0302047";
			string text26 = "0306011";
			string text27 = "302068L";
			string text28 = "0302047CF";
			string text29 = "0302035";
			string text30 = "0302035A";
			string text31 = "0302035B";
			string text32 = "0302035C";
			string text33 = "0302035D";
			string text34 = "0302035E";
			string text35 = "0302035F";
			string text36 = "0302035G";
			string text37 = "0302063";
			string text38 = "0302063-2";
			string text39 = "0302013";
			string text40 = "0302013A";
			int num32 = 2;
			string text41 = TBUbicacion.Text + "\\" + TBNombre.Text;
			string text42 = TBHoja.Text;
			string text43 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text41 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(text43);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text42 + "$]", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					int num40 = default;
					int num39 = default;
					int num38 = default;
					int num33 = default;
					int num34 = default;
					while (oleDbDataReader.Read())
					{
						num += 10;
						if (num == 110)
						{
							num = 10;
						}
						TSPB.Value = num;
						switch (num32)
						{
						case 4:
							if (CHActFec.Checked)
							{
								string text50 = "MES: ";
								switch (DTPDesdeRnE.Value.Month)
								{
								case 1:
									text50 += "Enero";
									break;
								case 2:
									text50 += "Febrero";
									break;
								case 3:
									text50 += "Marzo";
									break;
								case 4:
									text50 += "Abril";
									break;
								case 5:
									text50 += "Mayo";
									break;
								case 6:
									text50 += "Junio";
									break;
								case 7:
									text50 += "Julio";
									break;
								case 8:
									text50 += "Agosto";
									break;
								case 9:
									text50 += "Septiembre";
									break;
								case 10:
									text50 += "Octubre";
									break;
								case 11:
									text50 += "Noviembre";
									break;
								case 12:
									text50 += "Diciembre";
									break;
								}
								OleDbConnection oleDbConnection18 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection18.Open();
								OleDbCommand oleDbCommand17 = new OleDbCommand();
								oleDbCommand17.Connection = oleDbConnection18;
								oleDbCommand17.CommandText = "UPDATE [" + text42 + "$A" + num32 + ":A" + num32 + "] SET F1 = '" + text50 + "'";
								oleDbCommand17.ExecuteNonQuery();
								text50 = "AÑO: " + DTPDesdeRnE.Value.Year;
								oleDbCommand17.CommandText = "UPDATE [" + text42 + "$A" + (num32 + 1) + ":A" + (num32 + 1) + "] SET F1 = '" + text50 + "'";
								oleDbCommand17.ExecuteNonQuery();
								oleDbConnection18.Close();
							}
							break;
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
						case 23:
						case 24:
						case 25:
						case 26:
						case 27:
						case 28:
						case 29:
						case 30:
						case 31:
						case 32:
						case 33:
						case 34:
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
						case 40:
						case 41:
						case 42:
						case 43:
						case 44:
						case 45:
						case 46:
						case 47:
						case 50:
						case 51:
						case 52:
						case 53:
						case 56:
						case 57:
						case 58:
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						case 64:
						case 67:
						case 68:
						case 69:
						case 70:
						case 71:
						case 72:
						case 73:
						case 74:
						case 75:
						case 76:
						case 77:
						case 78:
						case 79:
						case 80:
						case 83:
						case 84:
						case 85:
						case 88:
						case 89:
						case 90:
						case 91:
						case 92:
						case 101:
						case 102:
						case 103:
						case 104:
						case 105:
						case 106:
						case 107:
						case 108:
						case 109:
						case 110:
						case 111:
						case 112:
						{
							string text52 = CodigoPrestacion(oleDbDataReader[1].ToString());
							int num50 = 0;
							int num51 = 0;
							int num52 = 0;
							OleDbConnection oleDbConnection22 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand21 = new OleDbCommand("SELECT codigo, factor FROM examenesdefL WHERE generico= '" + text52 + "'", oleDbConnection22);
							using (oleDbConnection22)
							{
								oleDbConnection22.Open();
								OleDbDataReader oleDbDataReader11 = oleDbCommand21.ExecuteReader();
								if (oleDbDataReader11.HasRows)
								{
									while (oleDbDataReader11.Read())
									{
										string text53 = oleDbDataReader11["codigo"].ToString();
										int num53 = 1;
										if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader11["factor"])))
										{
											num53 = Conversions.ToInteger(oleDbDataReader11["factor"]);
										}
										string value = Conversions.ToString(Array.IndexOf(array, text53));
										if (Conversions.ToDouble(value) != -1.0)
										{
											num51 += array2[Conversions.ToInteger(value)] * num53;
											num52 += array3[Conversions.ToInteger(value)] * num53;
											num50 = DerivadoDe(text53);
										}
									}
								}
							}
							OleDbConnection oleDbConnection23 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection23.Open();
							OleDbCommand oleDbCommand22 = new OleDbCommand();
							oleDbCommand22.Connection = oleDbConnection23;
							oleDbCommand22.CommandText = "UPDATE [" + text42 + "$E" + num32 + ":E" + num32 + "] SET F1 = '" + num52 + "'";
							oleDbCommand22.ExecuteNonQuery();
							if (num50 == 1)
							{
								oleDbCommand22.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '0'";
								oleDbCommand22.ExecuteNonQuery();
								oleDbCommand22.CommandText = "UPDATE [" + text42 + "$G" + num32 + ":G" + num32 + "] SET F1 = '" + (num51 - num52) + "'";
								oleDbCommand22.ExecuteNonQuery();
							}
							else
							{
								oleDbCommand22.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + (num51 - num52) + "'";
								oleDbCommand22.ExecuteNonQuery();
								oleDbCommand22.CommandText = "UPDATE [" + text42 + "$G" + num32 + ":G" + num32 + "] SET F1 = '0'";
								oleDbCommand22.ExecuteNonQuery();
							}
							oleDbConnection23.Close();
							break;
						}
						case 128:
						{
							int num37 = 0;
							archivo0 = TBHoja.Text + " emp-uro.txt";
							StreamWriter streamWriter2 = new StreamWriter(ruta0 + "\\" + archivo0);
							OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT unico, examen FROM peticionesL" + text4 + " WHERE examen= '" + text26 + "' AND estado<> 'Eliminado'", oleDbConnection6);
							using (oleDbConnection6)
							{
								oleDbConnection6.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
								if (oleDbDataReader3.HasRows)
								{
									while (oleDbDataReader3.Read())
									{
										int unico2 = Conversions.ToInteger(oleDbDataReader3["unico"]);
										string codigo = oleDbDataReader3["examen"].ToString();
										if (!((Operators.CompareString(ElementoDe(unico2, text4, 1), text3, TextCompare: false) == 0) | (Operators.CompareString(text3, "", TextCompare: false) == 0)))
										{
											continue;
										}
										string str = ElementoDe(unico2, text4, 5);
										if ((Operators.CompareString(Strings.Mid(str, 1, 2), "EI", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(str, 1, 2), "EM", TextCompare: false) == 0))
										{
											string left2 = ElementoDe(unico2, text4, 9);
											if (Operators.CompareString(left2, "1", TextCompare: false) == 0)
											{
												num37++;
												linea = GAnualDe(text4, unico2) + ": " + CompactoDe(codigo) + ", 0306011";
												streamWriter2.WriteLine(linea);
											}
										}
									}
								}
							}
							streamWriter2.Flush();
							streamWriter2.Close();
							streamWriter2.Dispose();
							OleDbConnection oleDbConnection7 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection7.Open();
							OleDbCommand oleDbCommand6 = new OleDbCommand();
							oleDbCommand6.Connection = oleDbConnection7;
							oleDbCommand6.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num37 + "'";
							oleDbCommand6.ExecuteNonQuery();
							oleDbConnection7.Close();
							break;
						}
						case 129:
						{
							int num46 = 0;
							archivo0 = TBHoja.Text + " emp-gli.txt";
							StreamWriter streamWriter4 = new StreamWriter(ruta0 + "\\" + archivo0);
							string text49 = "(examen= '" + text25 + "' OR examen= '" + text28 + "'";
							OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
							string cmdText2 = "SELECT codigo FROM examenesdetL WHERE (texto1= '" + text25 + "' OR texto1= '" + text28 + "') AND (tipo= 'Prestación' OR tipo= 'Característica')";
							OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText2, oleDbConnection15);
							using (oleDbConnection15)
							{
								oleDbConnection15.Open();
								OleDbDataReader oleDbDataReader7 = oleDbCommand14.ExecuteReader();
								if (oleDbDataReader7.HasRows)
								{
									while (oleDbDataReader7.Read())
									{
										text49 = text49 + " OR examen= '" + oleDbDataReader7["codigo"].ToString() + "'";
									}
								}
							}
							text49 += ")";
							OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand15 = new OleDbCommand("SELECT unico, examen FROM peticionesL" + text4 + " WHERE " + text49 + " AND estado<> 'Eliminado'", oleDbConnection16);
							using (oleDbConnection16)
							{
								oleDbConnection16.Open();
								OleDbDataReader oleDbDataReader8 = oleDbCommand15.ExecuteReader();
								if (oleDbDataReader8.HasRows)
								{
									while (oleDbDataReader8.Read())
									{
										int unico3 = Conversions.ToInteger(oleDbDataReader8["unico"]);
										string codigo2 = oleDbDataReader8["examen"].ToString();
										if (!((Operators.CompareString(ElementoDe(unico3, text4, 1), text3, TextCompare: false) == 0) | (Operators.CompareString(text3, "", TextCompare: false) == 0)))
										{
											continue;
										}
										string str3 = ElementoDe(unico3, text4, 5);
										if ((Operators.CompareString(Strings.Mid(str3, 1, 2), "EI", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(str3, 1, 2), "EM", TextCompare: false) == 0))
										{
											int num47 = EdadDe(text4, unico3);
											if (num47 >= 15)
											{
												num46++;
												linea = GAnualDe(text4, unico3) + ": " + CompactoDe(codigo2) + ", 0302047";
												streamWriter4.WriteLine(linea);
											}
										}
									}
								}
							}
							streamWriter4.Flush();
							streamWriter4.Close();
							streamWriter4.Dispose();
							OleDbConnection oleDbConnection17 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection17.Open();
							OleDbCommand oleDbCommand16 = new OleDbCommand();
							oleDbCommand16.Connection = oleDbConnection17;
							oleDbCommand16.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num46 + "'";
							oleDbCommand16.ExecuteNonQuery();
							oleDbConnection17.Close();
							break;
						}
						case 130:
						{
							int num48 = 0;
							archivo0 = TBHoja.Text + " emp-col.txt";
							StreamWriter streamWriter5 = new StreamWriter(ruta0 + "\\" + archivo0);
							string text51 = "(examen= '" + text20 + "'";
							OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
							string cmdText3 = "SELECT codigo FROM examenesdetL WHERE texto1= '" + text20 + "' AND (tipo= 'Prestación' OR tipo= 'Característica')";
							OleDbCommand oleDbCommand18 = new OleDbCommand(cmdText3, oleDbConnection19);
							using (oleDbConnection19)
							{
								oleDbConnection19.Open();
								OleDbDataReader oleDbDataReader9 = oleDbCommand18.ExecuteReader();
								if (oleDbDataReader9.HasRows)
								{
									while (oleDbDataReader9.Read())
									{
										text51 = text51 + " OR examen= '" + oleDbDataReader9["codigo"].ToString() + "'";
									}
								}
							}
							text51 += ")";
							OleDbConnection oleDbConnection20 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand19 = new OleDbCommand("SELECT unico, examen FROM peticionesL" + text4 + " WHERE " + text51 + " AND estado<> 'Eliminado'", oleDbConnection20);
							using (oleDbConnection20)
							{
								oleDbConnection20.Open();
								OleDbDataReader oleDbDataReader10 = oleDbCommand19.ExecuteReader();
								if (oleDbDataReader10.HasRows)
								{
									while (oleDbDataReader10.Read())
									{
										int unico4 = Conversions.ToInteger(oleDbDataReader10["unico"]);
										string codigo3 = oleDbDataReader10["examen"].ToString();
										if (!((Operators.CompareString(ElementoDe(unico4, text4, 1), text3, TextCompare: false) == 0) | (Operators.CompareString(text3, "", TextCompare: false) == 0)))
										{
											continue;
										}
										string str4 = ElementoDe(unico4, text4, 5);
										if ((Operators.CompareString(Strings.Mid(str4, 1, 2), "EI", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(str4, 1, 2), "EM", TextCompare: false) == 0))
										{
											int num49 = EdadDe(text4, unico4);
											if (num49 >= 40)
											{
												num48++;
												linea = GAnualDe(text4, unico4) + ": " + CompactoDe(codigo3) + ", 0302067";
												streamWriter5.WriteLine(linea);
											}
										}
									}
								}
							}
							streamWriter5.Flush();
							streamWriter5.Close();
							streamWriter5.Dispose();
							OleDbConnection oleDbConnection21 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection21.Open();
							OleDbCommand oleDbCommand20 = new OleDbCommand();
							oleDbCommand20.Connection = oleDbConnection21;
							oleDbCommand20.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num48 + "'";
							oleDbCommand20.ExecuteNonQuery();
							oleDbConnection21.Close();
							break;
						}
						case 136:
						{
							int num41 = 0;
							num40 = 0;
							num39 = 0;
							num38 = 0;
							archivo0 = TBHoja.Text + " irc.txt";
							StreamWriter streamWriter3 = new StreamWriter(ruta0 + "\\" + archivo0);
							string text45 = "(examen= '" + text5 + "' OR examen= '" + text6 + "'";
							OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
							string cmdText = "SELECT codigo FROM examenesdetL WHERE (texto1= '" + text5 + "' OR texto1= '" + text6 + "') AND (tipo= 'Prestación' OR tipo= 'Característica')";
							OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText, oleDbConnection11);
							using (oleDbConnection11)
							{
								oleDbConnection11.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand10.ExecuteReader();
								if (oleDbDataReader4.HasRows)
								{
									while (oleDbDataReader4.Read())
									{
										text45 = text45 + " OR examen= '" + oleDbDataReader4["codigo"].ToString() + "'";
									}
								}
							}
							text45 += ")";
							OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM peticionesL" + text4 + " WHERE " + text45 + " AND estado<> 'Eliminado'", oleDbConnection12);
							using (oleDbConnection12)
							{
								oleDbConnection12.Open();
								OleDbDataReader oleDbDataReader5 = oleDbCommand11.ExecuteReader();
								if (oleDbDataReader5.HasRows)
								{
									while (oleDbDataReader5.Read())
									{
										int num42 = Conversions.ToInteger(oleDbDataReader5["unico"]);
										string text46 = oleDbDataReader5["examen"].ToString();
										if (!((Operators.CompareString(ElementoDe(num42, text4, 1), text3, TextCompare: false) == 0) | (Operators.CompareString(text3, "", TextCompare: false) == 0)))
										{
											continue;
										}
										int num43 = Conversions.ToInteger(oleDbDataReader5["lineas"]) - 1;
										int num44 = 0;
										while (true)
										{
											int num45 = num44;
											int num7 = num43;
											if (num45 > num7)
											{
												break;
											}
											string str2 = oleDbDataReader5[num44 + 17].ToString();
											string text47 = Strings.Mid(str2, 5, 15).Trim();
											if ((Operators.CompareString(text47, text5, TextCompare: false) == 0) | (Operators.CompareString(text47, text6, TextCompare: false) == 0))
											{
												string text48 = "";
												for (int i = 22; Operators.CompareString(Strings.Mid(str2, i, 1), "|", TextCompare: false) != 0; i++)
												{
													text48 += Strings.Mid(str2, i, 1);
												}
												if (!Versioned.IsNumeric(text48) || !(Conversion.Val(text48) < 60.0))
												{
													break;
												}
												OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand12 = new OleDbCommand("SELECT examen FROM peticionesL" + text4 + " WHERE unico= " + Conversions.ToString(num42) + " AND (examen= '" + text15 + "' OR examen= '" + text18 + "' OR examen= '" + text16 + "' OR examen= '" + text17 + "' OR examen= '" + text20 + "' OR examen= '" + text21 + "' OR examen= '" + text22 + "' OR examen= '" + text27 + "' OR examen= '" + text19 + "' OR examen= '" + text7 + "' OR examen= '" + text8 + "' OR examen= '" + text9 + "' OR examen= '" + text10 + "' OR examen= '" + text11 + "' OR examen= '" + text12 + "' OR examen= '" + text13 + "' OR examen= '" + text14 + "') AND estado<> 'Eliminado'", oleDbConnection13);
												using (oleDbConnection13)
												{
													oleDbConnection13.Open();
													OleDbDataReader oleDbDataReader6 = oleDbCommand12.ExecuteReader();
													if (!oleDbDataReader6.HasRows)
													{
														break;
													}
													while (oleDbDataReader6.Read())
													{
														string left3 = oleDbDataReader6["examen"].ToString();
														if (Operators.CompareString(left3, text15, TextCompare: false) == 0)
														{
															num41++;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0302032";
															streamWriter3.WriteLine(linea);
														}
														if (Operators.CompareString(left3, text18, TextCompare: false) == 0)
														{
															num40++;
															num39++;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0309013 y 0309010";
															streamWriter3.WriteLine(linea);
														}
														if (Operators.CompareString(left3, text16, TextCompare: false) == 0)
														{
															num40++;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0309013";
															streamWriter3.WriteLine(linea);
														}
														if (Operators.CompareString(left3, text17, TextCompare: false) == 0)
														{
															num39++;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0309010";
															streamWriter3.WriteLine(linea);
														}
														if ((Operators.CompareString(left3, text20, TextCompare: false) == 0) | (Operators.CompareString(left3, text21, TextCompare: false) == 0) | (Operators.CompareString(left3, text22, TextCompare: false) == 0) | (Operators.CompareString(left3, text27, TextCompare: false) == 0))
														{
															num38++;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0302034";
															streamWriter3.WriteLine(linea);
														}
														if ((Operators.CompareString(left3, text19, TextCompare: false) == 0) | (Operators.CompareString(left3, text7, TextCompare: false) == 0) | (Operators.CompareString(left3, text8, TextCompare: false) == 0) | (Operators.CompareString(left3, text9, TextCompare: false) == 0) | (Operators.CompareString(left3, text10, TextCompare: false) == 0) | (Operators.CompareString(left3, text11, TextCompare: false) == 0) | (Operators.CompareString(left3, text12, TextCompare: false) == 0) | (Operators.CompareString(left3, text13, TextCompare: false) == 0) | (Operators.CompareString(left3, text14, TextCompare: false) == 0))
														{
															num38 += 3;
															linea = GAnualDe(text4, num42) + ": " + CompactoDe(text47) + ", 0302034 x3";
															streamWriter3.WriteLine(linea);
														}
													}
												}
												break;
											}
											num44++;
										}
									}
								}
							}
							streamWriter3.Flush();
							streamWriter3.Close();
							streamWriter3.Dispose();
							OleDbConnection oleDbConnection14 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection14.Open();
							OleDbCommand oleDbCommand13 = new OleDbCommand();
							oleDbCommand13.Connection = oleDbConnection14;
							oleDbCommand13.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num41 + "'";
							oleDbCommand13.ExecuteNonQuery();
							oleDbConnection14.Close();
							break;
						}
						case 137:
						{
							OleDbConnection oleDbConnection10 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection10.Open();
							OleDbCommand oleDbCommand9 = new OleDbCommand();
							oleDbCommand9.Connection = oleDbConnection10;
							oleDbCommand9.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num40 + "'";
							oleDbCommand9.ExecuteNonQuery();
							oleDbConnection10.Close();
							break;
						}
						case 138:
						{
							OleDbConnection oleDbConnection9 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection9.Open();
							OleDbCommand oleDbCommand8 = new OleDbCommand();
							oleDbCommand8.Connection = oleDbConnection9;
							oleDbCommand8.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num39 + "'";
							oleDbCommand8.ExecuteNonQuery();
							oleDbConnection9.Close();
							break;
						}
						case 139:
						{
							OleDbConnection oleDbConnection8 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection8.Open();
							OleDbCommand oleDbCommand7 = new OleDbCommand();
							oleDbCommand7.Connection = oleDbConnection8;
							oleDbCommand7.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num38 + "'";
							oleDbCommand7.ExecuteNonQuery();
							oleDbConnection8.Close();
							break;
						}
						case 141:
						{
							int num35 = 0;
							int num36 = 0;
							num33 = 0;
							num34 = 0;
							archivo0 = TBHoja.Text + " epi.txt";
							StreamWriter streamWriter = new StreamWriter(ruta0 + "\\" + archivo0);
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT unico, examen FROM peticionesL" + text4 + " WHERE (examen= '" + text24 + "' OR examen= '" + text37 + "' OR examen= '" + text38 + "' OR examen= '" + text39 + "' OR examen= '" + text40 + "' OR examen= '" + text29 + "' OR examen= '" + text30 + "' OR examen= '" + text31 + "' OR examen= '" + text32 + "' OR examen= '" + text33 + "' OR examen= '" + text34 + "' OR examen= '" + text35 + "' OR examen= '" + text36 + "') AND estado<> 'Eliminado'", oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
								if (oleDbDataReader2.HasRows)
								{
									while (oleDbDataReader2.Read())
									{
										int unico = Conversions.ToInteger(oleDbDataReader2["unico"]);
										string text44 = oleDbDataReader2["examen"].ToString();
										if (!((Operators.CompareString(ElementoDe(unico, text4, 1), text3, TextCompare: false) == 0) | (Operators.CompareString(text3, "", TextCompare: false) == 0)))
										{
											continue;
										}
										string left = ElementoDe(unico, text4, 10);
										if ((Operators.CompareString(text44, text24, TextCompare: false) == 0) | (Operators.CompareString(text44, text37, TextCompare: false) == 0) | (Operators.CompareString(text44, text38, TextCompare: false) == 0) | (Operators.CompareString(text44, text39, TextCompare: false) == 0) | (Operators.CompareString(text44, text40, TextCompare: false) == 0))
										{
											if (Operators.CompareString(left, "1", TextCompare: false) == 0)
											{
												num35++;
												linea = GAnualDe(text4, unico) + ": " + CompactoDe(text44) + ", <15, 0302076";
												streamWriter.WriteLine(linea);
											}
											if (Operators.CompareString(left, "2", TextCompare: false) == 0)
											{
												num36++;
												linea = GAnualDe(text4, unico) + ": " + CompactoDe(text44) + ", >15, 0302076";
												streamWriter.WriteLine(linea);
											}
										}
										if ((Operators.CompareString(text44, text29, TextCompare: false) == 0) | (Operators.CompareString(text44, text30, TextCompare: false) == 0) | (Operators.CompareString(text44, text31, TextCompare: false) == 0) | (Operators.CompareString(text44, text32, TextCompare: false) == 0) | (Operators.CompareString(text44, text33, TextCompare: false) == 0) | (Operators.CompareString(text44, text34, TextCompare: false) == 0) | (Operators.CompareString(text44, text35, TextCompare: false) == 0) | (Operators.CompareString(text44, text36, TextCompare: false) == 0))
										{
											if (Operators.CompareString(left, "1", TextCompare: false) == 0)
											{
												num33++;
												linea = GAnualDe(text4, unico) + ": " + CompactoDe(text44) + ", <15, 0302035";
												streamWriter.WriteLine(linea);
											}
											if (Operators.CompareString(left, "2", TextCompare: false) == 0)
											{
												num34++;
												linea = GAnualDe(text4, unico) + ": " + CompactoDe(text44) + ", >15, 0302035";
												streamWriter.WriteLine(linea);
											}
										}
									}
								}
							}
							streamWriter.Flush();
							streamWriter.Close();
							streamWriter.Dispose();
							OleDbConnection oleDbConnection5 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection5.Open();
							OleDbCommand oleDbCommand4 = new OleDbCommand();
							oleDbCommand4.Connection = oleDbConnection5;
							oleDbCommand4.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num35 + "'";
							oleDbCommand4.ExecuteNonQuery();
							oleDbCommand4.CommandText = "UPDATE [" + text42 + "$G" + num32 + ":G" + num32 + "] SET F1 = '" + num36 + "'";
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection5.Close();
							break;
						}
						case 142:
						{
							OleDbConnection oleDbConnection3 = new OleDbConnection(text43.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection3.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand();
							oleDbCommand2.Connection = oleDbConnection3;
							oleDbCommand2.CommandText = "UPDATE [" + text42 + "$F" + num32 + ":F" + num32 + "] SET F1 = '" + num33 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text42 + "$G" + num32 + ":G" + num32 + "] SET F1 = '" + num34 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection3.Close();
							break;
						}
						}
						num32++;
					}
					oleDbConnection2.Close();
				}
			}
			TSPB.Value = 0;
		}
	}

	public void ModificarPlanilla17()
	{
		int num = 0;
		string text = "0";
		string text2 = "0";
		int num2 = 0;
		checked
		{
			int num3 = reg - 1;
			int num4 = 0;
			string[] array = default;
			int[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = ((array != null) ? Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[0].Value)) : (-1));
				if (num7 == -1)
				{
					array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
					array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
					array[num2] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
					array2[num2] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
					num2++;
				}
				else
				{
					int[] array3 = array2;
					int num8 = num7;
					array3[num8] = Conversions.ToInteger(Operators.AddObject(array2[num8], DGVR0.Rows[num4].Cells[2].Value));
				}
				num4++;
			}
			int num9 = num2 - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num6 = num9;
				if (num11 > num6)
				{
					break;
				}
				bool flag = false;
				int num12 = max;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num6 = num12;
					if (num14 > num6)
					{
						break;
					}
					if (Operators.CompareString(array[num10], desglosables[0, num13], TextCompare: false) == 0)
					{
						flag = true;
						int num15 = 1;
						while (Operators.CompareString(desglosables[num15, num13], "", TextCompare: false) != 0)
						{
							int num16 = Array.IndexOf(array, desglosables[num15, num13]);
							if (num16 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
								array[num2] = desglosables[num15, num13];
								array2[num2] = array2[num10];
								num2++;
							}
							else
							{
								int[] array4 = array2;
								int num8 = num16;
								array4[num8] = array2[num8] + array2[num10];
							}
							num15++;
							int num17 = num15;
							num6 = 25;
							if (num17 > num6)
							{
								break;
							}
						}
					}
					num13++;
				}
				if (flag)
				{
					array2[num10] = 0;
				}
				num10++;
			}
			int i = 2;
			string text3 = TBUbicacion.Text + "\\" + TBNombre.Text;
			string text4 = TBHoja.Text;
			string text5 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(text5);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					for (; oleDbDataReader.Read(); i++)
					{
						int num18 = i;
						switch (num18)
						{
						case 4:
							if (CHActFec.Checked)
							{
								string text6 = "MES: ";
								switch (DTPDesdeRnE.Value.Month)
								{
								case 1:
									text6 += "Enero";
									break;
								case 2:
									text6 += "Febrero";
									break;
								case 3:
									text6 += "Marzo";
									break;
								case 4:
									text6 += "Abril";
									break;
								case 5:
									text6 += "Mayo";
									break;
								case 6:
									text6 += "Junio";
									break;
								case 7:
									text6 += "Julio";
									break;
								case 8:
									text6 += "Agosto";
									break;
								case 9:
									text6 += "Septiembre";
									break;
								case 10:
									text6 += "Octubre";
									break;
								case 11:
									text6 += "Noviembre";
									break;
								case 12:
									text6 += "Diciembre";
									break;
								}
								OleDbConnection oleDbConnection3 = new OleDbConnection(text5.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection3.Open();
								OleDbCommand oleDbCommand2 = new OleDbCommand();
								oleDbCommand2.Connection = oleDbConnection3;
								oleDbCommand2.CommandText = "UPDATE [" + text4 + "$A" + i + ":A" + i + "] SET F1 = '" + text6 + "'";
								oleDbCommand2.ExecuteNonQuery();
								text6 = "AÑO: " + DTPDesdeRnE.Value.Year;
								oleDbCommand2.CommandText = "UPDATE [" + text4 + "$A" + (i + 1) + ":A" + (i + 1) + "] SET F1 = '" + text6 + "'";
								oleDbCommand2.ExecuteNonQuery();
								oleDbConnection3.Close();
							}
							continue;
						default:
							if ((num18 < 175 || num18 > 242) && (num18 < 244 || num18 > 288) && (num18 < 290 || num18 > 294) && (num18 < 296 || num18 > 360) && (num18 < 363 || num18 > 404) && (num18 < 406 || num18 > 427) && (num18 < 429 || num18 > 445) && (num18 < 447 || num18 > 455) && (num18 < 457 || num18 > 499) && (num18 < 501 || num18 > 533))
							{
								continue;
							}
							break;
						case 84:
						case 85:
						case 86:
						case 87:
						case 88:
						case 89:
						case 90:
						case 91:
						case 92:
						case 93:
						case 94:
						case 95:
						case 96:
						case 97:
						case 98:
						case 99:
						case 100:
						case 101:
						case 102:
						case 103:
						case 104:
						case 105:
						case 106:
						case 107:
						case 108:
						case 109:
						case 110:
						case 111:
						case 112:
						case 113:
						case 114:
						case 115:
						case 116:
						case 117:
						case 118:
						case 119:
						case 120:
						case 121:
						case 122:
						case 123:
						case 124:
						case 125:
						case 126:
						case 127:
						case 128:
						case 129:
						case 130:
						case 131:
						case 132:
						case 133:
						case 134:
						case 135:
						case 136:
						case 137:
						case 138:
						case 139:
						case 140:
						case 141:
						case 142:
						case 143:
						case 144:
						case 145:
						case 146:
						case 147:
						case 148:
						case 149:
						case 150:
						case 151:
						case 152:
						case 153:
						case 154:
						case 155:
						case 156:
						case 157:
						case 158:
						case 159:
						case 160:
						case 161:
						case 162:
						case 163:
						case 164:
						case 165:
						case 166:
						case 167:
						case 168:
						case 169:
						case 170:
						case 171:
						case 172:
						case 173:
							break;
						}
						if (1 == 0)
						{
							continue;
						}
						string text7 = CodigoPrestacion(oleDbDataReader[0].ToString());
						int num19 = 0;
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo, factor FROM examenesdefL WHERE generico= '" + text7 + "'", oleDbConnection4);
						using (oleDbConnection4)
						{
							oleDbConnection4.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									string value = oleDbDataReader2["codigo"].ToString();
									int num20 = 1;
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["factor"])))
									{
										num20 = Conversions.ToInteger(oleDbDataReader2["factor"]);
									}
									string value2 = Conversions.ToString(Array.IndexOf(array, value));
									if (Conversions.ToDouble(value2) != -1.0)
									{
										num19 += array2[Conversions.ToInteger(value2)] * num20;
									}
								}
							}
						}
						OleDbConnection oleDbConnection5 = new OleDbConnection(text5.Replace("HDR=YES", "HDR=NO"));
						oleDbConnection5.Open();
						OleDbCommand oleDbCommand4 = new OleDbCommand();
						oleDbCommand4.Connection = oleDbConnection5;
						oleDbCommand4.CommandText = "UPDATE [" + text4 + "$C" + i + ":C" + i + "] SET F1 = '" + num19 + "'";
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection5.Close();
					}
					oleDbConnection2.Close();
				}
			}
			num = 0;
			text = "0";
			text2 = "0";
			num2 = 0;
			int num21 = reg2 - 1;
			int num22 = 0;
			string[] array5 = default;
			int[] array6 = default;
			while (true)
			{
				int num23 = num22;
				int num6 = num21;
				if (num23 > num6)
				{
					break;
				}
				array5 = (string[])Utils.CopyArray(array5, new string[num2 + 1]);
				array6 = (int[])Utils.CopyArray(array6, new int[num2 + 1]);
				array5[num2] = Conversions.ToString(DGVR1.Rows[num22].Cells[0].Value);
				array6[num2] = Conversions.ToInteger(DGVR1.Rows[num22].Cells[2].Value);
				num2++;
				num22++;
			}
			int num24 = num2 - 1;
			int num25 = 0;
			while (true)
			{
				int num26 = num25;
				int num6 = num24;
				if (num26 > num6)
				{
					break;
				}
				bool flag2 = false;
				int num27 = max;
				int num28 = 0;
				while (true)
				{
					int num29 = num28;
					num6 = num27;
					if (num29 > num6)
					{
						break;
					}
					if (Operators.CompareString(array5[num25], desglosables[0, num28], TextCompare: false) == 0)
					{
						flag2 = true;
						int num30 = 1;
						while (Operators.CompareString(desglosables[num30, num28], "", TextCompare: false) != 0)
						{
							int num31 = Array.IndexOf(array5, desglosables[num30, num28]);
							if (num31 == -1)
							{
								array5 = (string[])Utils.CopyArray(array5, new string[num2 + 1]);
								array6 = (int[])Utils.CopyArray(array6, new int[num2 + 1]);
								array5[num2] = desglosables[num30, num28];
								array6[num2] = array6[num25];
								num2++;
							}
							else
							{
								int[] array7 = array6;
								int num32 = num31;
								array7[num32] = array6[num32] + array6[num25];
							}
							num30++;
							int num33 = num30;
							num6 = 25;
							if (num33 > num6)
							{
								break;
							}
						}
					}
					num28++;
				}
				if (flag2)
				{
					array6[num25] = 0;
				}
				num25++;
			}
			i = 2;
			string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection6 = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection6);
			using (oleDbConnection6)
			{
				oleDbConnection6.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
				if (!oleDbDataReader3.HasRows)
				{
					return;
				}
				OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
				oleDbConnection7.Open();
				while (oleDbDataReader3.Read())
				{
					int num34 = i;
					if (((num34 >= 84 && num34 <= 173) || (num34 >= 175 && num34 <= 242) || (num34 >= 244 && num34 <= 288) || (num34 >= 290 && num34 <= 294) || (num34 >= 296 && num34 <= 360) || (num34 >= 363 && num34 <= 404) || (num34 >= 406 && num34 <= 427) || (num34 >= 429 && num34 <= 445) || (num34 >= 447 && num34 <= 455) || (num34 >= 457 && num34 <= 499) || (num34 >= 501 && num34 <= 533)) ? true : false)
					{
						string text8 = CodigoPrestacion(oleDbDataReader3[0].ToString());
						string value3 = Conversions.ToString(Array.IndexOf(array5, text8));
						int num35 = 0;
						if (Conversions.ToDouble(value3) != -1.0)
						{
							num35 = array6[Conversions.ToInteger(value3)];
						}
						else
						{
							text8 = GenericoDe(text8);
							value3 = Conversions.ToString(Array.IndexOf(array5, text8));
							if (Conversions.ToDouble(value3) != -1.0)
							{
								num35 = array6[Conversions.ToInteger(value3)];
							}
						}
						OleDbConnection oleDbConnection8 = new OleDbConnection(text5.Replace("HDR=YES", "HDR=NO"));
						oleDbConnection8.Open();
						OleDbCommand oleDbCommand6 = new OleDbCommand();
						oleDbCommand6.Connection = oleDbConnection8;
						oleDbCommand6.CommandText = "UPDATE [" + text4 + "$D" + i + ":D" + i + "] SET F1 = '" + num35 + "'";
						oleDbCommand6.ExecuteNonQuery();
						oleDbConnection8.Close();
					}
					i++;
				}
				oleDbConnection7.Close();
			}
		}
	}

	public void ModificarPlanilla17Compuesta()
	{
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = reg - 1;
			int num4 = 0;
			string[] array = default;
			int[] array2 = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = ((array != null) ? Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[0].Value)) : (-1));
				if (num7 == -1)
				{
					array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
					array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
					array[num2] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
					array2[num2] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
					num2++;
				}
				else
				{
					int[] array3 = array2;
					int num8 = num7;
					array3[num8] = Conversions.ToInteger(Operators.AddObject(array2[num8], DGVR0.Rows[num4].Cells[2].Value));
				}
				num4++;
			}
			int num9 = num2 - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num6 = num9;
				if (num11 > num6)
				{
					break;
				}
				bool flag = false;
				int num12 = max;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num6 = num12;
					if (num14 > num6)
					{
						break;
					}
					if (Operators.CompareString(array[num10], desglosables[0, num13], TextCompare: false) == 0)
					{
						flag = true;
						int num15 = 1;
						while (Operators.CompareString(desglosables[num15, num13], "", TextCompare: false) != 0)
						{
							int num16 = Array.IndexOf(array, desglosables[num15, num13]);
							if (num16 == -1)
							{
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array2 = (int[])Utils.CopyArray(array2, new int[num2 + 1]);
								array[num2] = desglosables[num15, num13];
								array2[num2] = array2[num10];
								num2++;
							}
							else
							{
								int[] array4 = array2;
								int num8 = num16;
								array4[num8] = array2[num8] + array2[num10];
							}
							num15++;
							int num17 = num15;
							num6 = 25;
							if (num17 > num6)
							{
								break;
							}
						}
					}
					num13++;
				}
				if (flag)
				{
					array2[num10] = 0;
				}
				num10++;
			}
			int num18 = 2;
			string text = TBUbicacion.Text + "\\" + TBNombre.Text;
			string text2 = TBHoja.Text;
			string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(text3);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
						int num19 = num18;
						if (num19 == 4)
						{
							if (CHActFec.Checked)
							{
								string text4 = "MES: ";
								switch (DTPDesdeRnE.Value.Month)
								{
								case 1:
									text4 += "Enero";
									break;
								case 2:
									text4 += "Febrero";
									break;
								case 3:
									text4 += "Marzo";
									break;
								case 4:
									text4 += "Abril";
									break;
								case 5:
									text4 += "Mayo";
									break;
								case 6:
									text4 += "Junio";
									break;
								case 7:
									text4 += "Julio";
									break;
								case 8:
									text4 += "Agosto";
									break;
								case 9:
									text4 += "Septiembre";
									break;
								case 10:
									text4 += "Octubre";
									break;
								case 11:
									text4 += "Noviembre";
									break;
								case 12:
									text4 += "Diciembre";
									break;
								}
								OleDbConnection oleDbConnection3 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection3.Open();
								OleDbCommand oleDbCommand2 = new OleDbCommand();
								oleDbCommand2.Connection = oleDbConnection3;
								oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + num18 + ":A" + num18 + "] SET F1 = '" + text4 + "'";
								oleDbCommand2.ExecuteNonQuery();
								text4 = "AÑO: " + DTPDesdeRnE.Value.Year;
								oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (num18 + 1) + ":A" + (num18 + 1) + "] SET F1 = '" + text4 + "'";
								oleDbCommand2.ExecuteNonQuery();
								oleDbConnection3.Close();
							}
						}
						else if ((num19 >= 9 && num19 <= 458) ? true : false)
						{
							string text5 = CodigoPrestacion(oleDbDataReader[0].ToString());
							if (Operators.CompareString(text5, "", TextCompare: false) != 0)
							{
								int num20 = 0;
								OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT codigo, factor FROM examenesdefL WHERE generico= '" + text5 + "'", oleDbConnection4);
								using (oleDbConnection4)
								{
									oleDbConnection4.Open();
									OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
									if (oleDbDataReader2.HasRows)
									{
										while (oleDbDataReader2.Read())
										{
											string value = oleDbDataReader2["codigo"].ToString();
											int num21 = 1;
											if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["factor"])))
											{
												num21 = Conversions.ToInteger(oleDbDataReader2["factor"]);
											}
											string value2 = Conversions.ToString(Array.IndexOf(array, value));
											if (Conversions.ToDouble(value2) != -1.0)
											{
												num20 += array2[Conversions.ToInteger(value2)] * num21;
											}
										}
									}
								}
								OleDbConnection oleDbConnection5 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection5.Open();
								OleDbCommand oleDbCommand4 = new OleDbCommand();
								oleDbCommand4.Connection = oleDbConnection5;
								oleDbCommand4.CommandText = "UPDATE [" + text2 + "$C" + num18 + ":C" + num18 + "] SET F1 = '" + num20 + "'";
								oleDbCommand4.ExecuteNonQuery();
								oleDbConnection5.Close();
							}
						}
						num18++;
					}
					oleDbConnection2.Close();
				}
			}
			num = 0;
			num2 = 0;
			int num22 = reg1 - 1;
			int num23 = 0;
			string[] array5 = default;
			int[] array6 = default;
			while (true)
			{
				int num24 = num23;
				int num6 = num22;
				if (num24 > num6)
				{
					break;
				}
				array5 = (string[])Utils.CopyArray(array5, new string[num2 + 1]);
				array6 = (int[])Utils.CopyArray(array6, new int[num2 + 1]);
				array5[num2] = Conversions.ToString(DGVR1.Rows[num23].Cells[0].Value);
				array6[num2] = Conversions.ToInteger(DGVR1.Rows[num23].Cells[2].Value);
				num2++;
				num23++;
			}
			int num25 = num2 - 1;
			int num26 = 0;
			while (true)
			{
				int num27 = num26;
				int num6 = num25;
				if (num27 > num6)
				{
					break;
				}
				bool flag2 = false;
				int num28 = max;
				int num29 = 0;
				while (true)
				{
					int num30 = num29;
					num6 = num28;
					if (num30 > num6)
					{
						break;
					}
					if (Operators.CompareString(array5[num26], desglosables[0, num29], TextCompare: false) == 0)
					{
						flag2 = true;
						int num31 = 1;
						while (Operators.CompareString(desglosables[num31, num29], "", TextCompare: false) != 0)
						{
							int num32 = Array.IndexOf(array5, desglosables[num31, num29]);
							if (num32 == -1)
							{
								array5 = (string[])Utils.CopyArray(array5, new string[num2 + 1]);
								array6 = (int[])Utils.CopyArray(array6, new int[num2 + 1]);
								array5[num2] = desglosables[num31, num29];
								array6[num2] = array6[num26];
								num2++;
							}
							else
							{
								int[] array7 = array6;
								int num33 = num32;
								array7[num33] = array6[num33] + array6[num26];
							}
							num31++;
							int num34 = num31;
							num6 = 25;
							if (num34 > num6)
							{
								break;
							}
						}
					}
					num29++;
				}
				if (flag2)
				{
					array6[num26] = 0;
				}
				num26++;
			}
			num18 = 2;
			string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection6 = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection6);
			using (oleDbConnection6)
			{
				oleDbConnection6.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
					oleDbConnection7.Open();
					while (oleDbDataReader3.Read())
					{
						int num35 = num18;
						if ((num35 >= 9 && num35 <= 458) ? true : false)
						{
							string text6 = CodigoPrestacion(oleDbDataReader3[0].ToString());
							if (Operators.CompareString(text6, "", TextCompare: false) != 0)
							{
								string value3 = Conversions.ToString(Array.IndexOf(array5, text6));
								int num36 = 0;
								if (Conversions.ToDouble(value3) != -1.0)
								{
									num36 = array6[Conversions.ToInteger(value3)];
								}
								else
								{
									text6 = GenericoDe(text6);
									value3 = Conversions.ToString(Array.IndexOf(array5, text6));
									if (Conversions.ToDouble(value3) != -1.0)
									{
										num36 = array6[Conversions.ToInteger(value3)];
									}
								}
								OleDbConnection oleDbConnection8 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection8.Open();
								OleDbCommand oleDbCommand6 = new OleDbCommand();
								oleDbCommand6.Connection = oleDbConnection8;
								oleDbCommand6.CommandText = "UPDATE [" + text2 + "$D" + num18 + ":D" + num18 + "] SET F1 = '" + num36 + "'";
								oleDbCommand6.ExecuteNonQuery();
								oleDbConnection8.Close();
							}
						}
						num18++;
					}
					oleDbConnection7.Close();
				}
			}
			num = 0;
			num2 = 0;
			int num37 = reg2 - 1;
			int num38 = 0;
			string[] array8 = default;
			int[] array9 = default;
			while (true)
			{
				int num39 = num38;
				int num6 = num37;
				if (num39 > num6)
				{
					break;
				}
				array8 = (string[])Utils.CopyArray(array8, new string[num2 + 1]);
				array9 = (int[])Utils.CopyArray(array9, new int[num2 + 1]);
				array8[num2] = Conversions.ToString(DGVR2.Rows[num38].Cells[0].Value);
				array9[num2] = Conversions.ToInteger(DGVR2.Rows[num38].Cells[2].Value);
				num2++;
				num38++;
			}
			int num40 = num2 - 1;
			int num41 = 0;
			while (true)
			{
				int num42 = num41;
				int num6 = num40;
				if (num42 > num6)
				{
					break;
				}
				bool flag3 = false;
				int num43 = max;
				int num44 = 0;
				while (true)
				{
					int num45 = num44;
					num6 = num43;
					if (num45 > num6)
					{
						break;
					}
					if (Operators.CompareString(array8[num41], desglosables[0, num44], TextCompare: false) == 0)
					{
						flag3 = true;
						int num46 = 1;
						while (Operators.CompareString(desglosables[num46, num44], "", TextCompare: false) != 0)
						{
							int num47 = Array.IndexOf(array8, desglosables[num46, num44]);
							if (num47 == -1)
							{
								array8 = (string[])Utils.CopyArray(array8, new string[num2 + 1]);
								array9 = (int[])Utils.CopyArray(array9, new int[num2 + 1]);
								array8[num2] = desglosables[num46, num44];
								array9[num2] = array9[num41];
								num2++;
							}
							else
							{
								int[] array10 = array9;
								int num33 = num47;
								array10[num33] = array9[num33] + array9[num41];
							}
							num46++;
							int num48 = num46;
							num6 = 25;
							if (num48 > num6)
							{
								break;
							}
						}
					}
					num44++;
				}
				if (flag3)
				{
					array9[num41] = 0;
				}
				num41++;
			}
			num18 = 2;
			string connectionString2 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection9 = new OleDbConnection(connectionString2);
			OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection9);
			using (oleDbConnection9)
			{
				oleDbConnection9.Open();
				OleDbDataReader oleDbDataReader4 = oleDbCommand7.ExecuteReader();
				if (oleDbDataReader4.HasRows)
				{
					OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
					oleDbConnection10.Open();
					while (oleDbDataReader4.Read())
					{
						int num49 = num18;
						if ((num49 >= 9 && num49 <= 458) ? true : false)
						{
							string text7 = CodigoPrestacion(oleDbDataReader4[0].ToString());
							if (Operators.CompareString(text7, "", TextCompare: false) != 0)
							{
								string value4 = Conversions.ToString(Array.IndexOf(array8, text7));
								int num50 = 0;
								if (Conversions.ToDouble(value4) != -1.0)
								{
									num50 = array9[Conversions.ToInteger(value4)];
								}
								else
								{
									text7 = GenericoDe(text7);
									value4 = Conversions.ToString(Array.IndexOf(array8, text7));
									if (Conversions.ToDouble(value4) != -1.0)
									{
										num50 = array9[Conversions.ToInteger(value4)];
									}
								}
								OleDbConnection oleDbConnection11 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
								oleDbConnection11.Open();
								OleDbCommand oleDbCommand8 = new OleDbCommand();
								oleDbCommand8.Connection = oleDbConnection11;
								oleDbCommand8.CommandText = "UPDATE [" + text2 + "$F" + num18 + ":F" + num18 + "] SET F1 = '" + num50 + "'";
								oleDbCommand8.ExecuteNonQuery();
								oleDbConnection11.Close();
							}
						}
						num18++;
					}
					oleDbConnection10.Close();
				}
			}
			num = 0;
			num2 = 0;
			int num51 = reg3 - 1;
			int num52 = 0;
			string[] array11 = default;
			int[] array12 = default;
			while (true)
			{
				int num53 = num52;
				int num6 = num51;
				if (num53 > num6)
				{
					break;
				}
				array11 = (string[])Utils.CopyArray(array11, new string[num2 + 1]);
				array12 = (int[])Utils.CopyArray(array12, new int[num2 + 1]);
				array11[num2] = Conversions.ToString(DGVR3.Rows[num52].Cells[0].Value);
				array12[num2] = Conversions.ToInteger(DGVR3.Rows[num52].Cells[2].Value);
				num2++;
				num52++;
			}
			int num54 = num2 - 1;
			int num55 = 0;
			while (true)
			{
				int num56 = num55;
				int num6 = num54;
				if (num56 > num6)
				{
					break;
				}
				bool flag4 = false;
				int num57 = max;
				int num58 = 0;
				while (true)
				{
					int num59 = num58;
					num6 = num57;
					if (num59 > num6)
					{
						break;
					}
					if (Operators.CompareString(array11[num55], desglosables[0, num58], TextCompare: false) == 0)
					{
						flag4 = true;
						int num60 = 1;
						while (Operators.CompareString(desglosables[num60, num58], "", TextCompare: false) != 0)
						{
							int num61 = Array.IndexOf(array11, desglosables[num60, num58]);
							if (num61 == -1)
							{
								array11 = (string[])Utils.CopyArray(array11, new string[num2 + 1]);
								array12 = (int[])Utils.CopyArray(array12, new int[num2 + 1]);
								array11[num2] = desglosables[num60, num58];
								array12[num2] = array12[num55];
								num2++;
							}
							else
							{
								int[] array13 = array12;
								int num33 = num61;
								array13[num33] = array12[num33] + array12[num55];
							}
							num60++;
							int num62 = num60;
							num6 = 25;
							if (num62 > num6)
							{
								break;
							}
						}
					}
					num58++;
				}
				if (flag4)
				{
					array12[num55] = 0;
				}
				num55++;
			}
			num18 = 2;
			string connectionString3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection12 = new OleDbConnection(connectionString3);
			OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection12);
			using (oleDbConnection12)
			{
				oleDbConnection12.Open();
				OleDbDataReader oleDbDataReader5 = oleDbCommand9.ExecuteReader();
				if (!oleDbDataReader5.HasRows)
				{
					return;
				}
				OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
				oleDbConnection13.Open();
				while (oleDbDataReader5.Read())
				{
					int num63 = num18;
					if ((num63 >= 9 && num63 <= 458) ? true : false)
					{
						string text8 = CodigoPrestacion(oleDbDataReader5[0].ToString());
						if (Operators.CompareString(text8, "", TextCompare: false) != 0)
						{
							string value5 = Conversions.ToString(Array.IndexOf(array11, text8));
							int num64 = 0;
							if (Conversions.ToDouble(value5) != -1.0)
							{
								num64 = array12[Conversions.ToInteger(value5)];
							}
							else
							{
								text8 = GenericoDe(text8);
								value5 = Conversions.ToString(Array.IndexOf(array11, text8));
								if (Conversions.ToDouble(value5) != -1.0)
								{
									num64 = array12[Conversions.ToInteger(value5)];
								}
							}
							OleDbConnection oleDbConnection14 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
							oleDbConnection14.Open();
							OleDbCommand oleDbCommand10 = new OleDbCommand();
							oleDbCommand10.Connection = oleDbConnection14;
							oleDbCommand10.CommandText = "UPDATE [" + text2 + "$G" + num18 + ":G" + num18 + "] SET F1 = '" + num64 + "'";
							oleDbCommand10.ExecuteNonQuery();
							oleDbConnection14.Close();
						}
					}
					num18++;
				}
				oleDbConnection13.Close();
			}
		}
	}

	public void ModificarPlanillaListado(string archivo)
	{
		string filename = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text = TBHoja2.Text;
		int num = 0;
		int num2 = 9;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		string text2 = DateAndTime.Now.Day.ToString("00") + "-" + DateAndTime.Now.Month.ToString("00") + "-" + DateAndTime.Now.Year;
		worksheet.Cells[5, 5] = text2;
		string right = "";
		checked
		{
			int num3 = DGVSeleccionV.Rows.Count - 1;
			int num4 = 0;
			int num6;
			while (true)
			{
				int num5 = num4;
				num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (separados)
				{
					if (Operators.ConditionalCompareObjectNotEqual(Operators.ConcatenateObject(DGVSeleccionV.Rows[num4].Cells[2].Value, DGVSeleccionV.Rows[num4].Cells[3].Value), right, TextCompare: false))
					{
						right = Conversions.ToString(Operators.ConcatenateObject(DGVSeleccionV.Rows[num4].Cells[2].Value, DGVSeleccionV.Rows[num4].Cells[3].Value));
						num++;
						worksheet.Cells[num2 + num, 1] = num.ToString();
						worksheet.Cells[num2 + num, 2] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[4].Value);
						worksheet.Cells[num2 + num, 4] = Operators.ConcatenateObject(Operators.ConcatenateObject(DGVSeleccionV.Rows[num4].Cells[3].Value, ", "), DGVSeleccionV.Rows[num4].Cells[2].Value);
						worksheet.Cells[num2 + num, 5] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[0].Value);
					}
				}
				else if (Operators.ConditionalCompareObjectNotEqual(DGVSeleccionV.Rows[num4].Cells[2].Value, right, TextCompare: false))
				{
					right = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[2].Value);
					num++;
					worksheet.Cells[num2 + num, 1] = num.ToString();
					worksheet.Cells[num2 + num, 2] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[4].Value);
					worksheet.Cells[num2 + num, 4] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[2].Value);
					worksheet.Cells[num2 + num, 5] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[0].Value);
				}
				object[] array = DGVSeleccionV.Rows[num4].Cells[7].Value.ToString().Split('|');
				object[] array2 = DGVSeleccionV.Rows[num4].Cells[8].Value.ToString().Split('|');
				object[] array3 = DGVSeleccionV.Rows[num4].Cells[9].Value.ToString().Split('|');
				string text3 = "";
				string text4 = "";
				string text5 = "";
				if (Information.UBound(array) >= 3)
				{
					text3 = Conversions.ToString(array[3]);
				}
				if (Information.UBound(array2) >= 3)
				{
					text4 = Conversions.ToString(array2[3]);
				}
				if (Information.UBound(array3) >= 3)
				{
					text5 = Conversions.ToString(array3[3]);
				}
				if ((text3.Length > 1 && Operators.CompareString(Strings.Mid(text3, 1, 1), "@", TextCompare: false) == 0) ? true : false)
				{
					text3 = Strings.Right(text3, text3.Length - 1);
				}
				if ((text4.Length > 1 && Operators.CompareString(Strings.Mid(text4, 1, 1), "@", TextCompare: false) == 0) ? true : false)
				{
					text4 = Strings.Right(text4, text4.Length - 1);
				}
				if ((text5.Length > 1 && Operators.CompareString(Strings.Mid(text5, 1, 1), "@", TextCompare: false) == 0) ? true : false)
				{
					text5 = Strings.Right(text5, text5.Length - 1);
				}
				text3 = ComaDe(text3);
				text4 = ComaDe(text4);
				text5 = ComaDe(text5);
				object value = DGVSeleccionV.Rows[num4].Cells[10].Value;
				if (Operators.ConditionalCompareObjectEqual(value, bunpre, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 6] = text3;
					worksheet.Cells[num2 + num, 7] = text4;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, bunpos, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 8] = text3;
					worksheet.Cells[num2 + num, 9] = text4;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, hto, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 10] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, hb, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 11] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, calcio, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 12] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, crea, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 13] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, got, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 14] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, gpt, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 15] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, gli, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 16] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, fosf, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 17] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, na, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 18] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, k, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 19] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, cl, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 20] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, hepc, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 21] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, vih, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 22] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, hepb, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 23] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, parath, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 24] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, ferri, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 25] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, falc, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 26] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, bicar, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 27] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, alb, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 28] = text3;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, hh, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 10] = text3;
					worksheet.Cells[num2 + num, 11] = text4;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, ep, TextCompare: false))
				{
					worksheet.Cells[num2 + num, 18] = text3;
					worksheet.Cells[num2 + num, 19] = text4;
					worksheet.Cells[num2 + num, 20] = text5;
				}
				num4++;
			}
			int num7 = num2 + 1;
			int num8 = num2 + num;
			int num9 = num7;
			while (true)
			{
				int num10 = num9;
				num6 = num8;
				if (num10 > num6)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num9), (object)("AB" + num9)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.Black.ToArgb();
				num9++;
			}
			int num11 = 1;
			int num12;
			do
			{
				if (num11 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num11] + (num2 + 1)), (object)(col[num11] + (num2 + num))).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.Black.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num11] + (num2 + 1)), (object)(col[num11] + (num2 + num))).Borders[XlBordersIndex.xlEdgeRight].Color = Color.Black.ToArgb();
				num11++;
				num12 = num11;
				num6 = 28;
			}
			while (num12 <= num6);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void ModificarPlanillaListado0(string archivo)
	{
		bool flag = false;
		if (Operators.CompareString(Strings.Right(archivo, 5), ".xlsx", TextCompare: false) == 0)
		{
			flag = true;
		}
		string text = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text2 = TBHoja2.Text;
		int num = 0;
		int num2 = 9;
		string text3 = ((!flag) ? ("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties='Excel 12.0 Xml;HDR=Yes';Data Source=" + text));
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
		checked
		{
			int num6;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text4 = DateAndTime.Now.Day.ToString("00") + "-" + DateAndTime.Now.Month.ToString("00") + "-" + DateAndTime.Now.Year;
					OleDbConnection oleDbConnection2 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
					oleDbConnection2.Open();
					OleDbCommand oleDbCommand2 = new OleDbCommand();
					oleDbCommand2.Connection = oleDbConnection2;
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$E5:E5] SET F1 = '" + text4 + "'";
					oleDbCommand2.ExecuteNonQuery();
					string right = "";
					int num3 = DGVSeleccionV.Rows.Count - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						if (separados)
						{
							if (Operators.ConditionalCompareObjectNotEqual(Operators.ConcatenateObject(DGVSeleccionV.Rows[num4].Cells[2].Value, DGVSeleccionV.Rows[num4].Cells[3].Value), right, TextCompare: false))
							{
								right = Conversions.ToString(Operators.ConcatenateObject(DGVSeleccionV.Rows[num4].Cells[2].Value, DGVSeleccionV.Rows[num4].Cells[3].Value));
								num++;
								oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (num2 + num) + ":A" + (num2 + num) + "] SET F1 = '" + num + "'";
								oleDbCommand2.ExecuteNonQuery();
								oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$B"), (num2 + num).ToString()), ":B"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[4].Value), "'"));
								oleDbCommand2.ExecuteNonQuery();
								oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$D"), (num2 + num).ToString()), ":D"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[3].Value), ", "), DGVSeleccionV.Rows[num4].Cells[2].Value), "'"));
								oleDbCommand2.ExecuteNonQuery();
								oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$E"), (num2 + num).ToString()), ":E"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[0].Value), "'"));
								oleDbCommand2.ExecuteNonQuery();
							}
						}
						else if (Operators.ConditionalCompareObjectNotEqual(DGVSeleccionV.Rows[num4].Cells[2].Value, right, TextCompare: false))
						{
							right = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[2].Value);
							num++;
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + (num2 + num) + ":A" + (num2 + num) + "] SET F1 = '" + num + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$B"), (num2 + num).ToString()), ":B"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[4].Value), "'"));
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$D"), (num2 + num).ToString()), ":D"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[2].Value), "'"));
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE [" + text2, "$E"), (num2 + num).ToString()), ":E"), (num2 + num).ToString()), "] SET F1 = '"), DGVSeleccionV.Rows[num4].Cells[0].Value), "'"));
							oleDbCommand2.ExecuteNonQuery();
						}
						object[] array = DGVSeleccionV.Rows[num4].Cells[7].Value.ToString().Split('|');
						object[] array2 = DGVSeleccionV.Rows[num4].Cells[8].Value.ToString().Split('|');
						object[] array3 = DGVSeleccionV.Rows[num4].Cells[9].Value.ToString().Split('|');
						string text5 = "";
						string text6 = "";
						string text7 = "";
						if (Information.UBound(array) >= 3)
						{
							text5 = Conversions.ToString(array[3]);
						}
						if (Information.UBound(array2) >= 3)
						{
							text6 = Conversions.ToString(array2[3]);
						}
						if (Information.UBound(array3) >= 3)
						{
							text7 = Conversions.ToString(array3[3]);
						}
						if ((text5.Length > 1 && Operators.CompareString(Strings.Mid(text5, 1, 1), "@", TextCompare: false) == 0) ? true : false)
						{
							text5 = Strings.Right(text5, text5.Length - 1);
						}
						if ((text6.Length > 1 && Operators.CompareString(Strings.Mid(text6, 1, 1), "@", TextCompare: false) == 0) ? true : false)
						{
							text6 = Strings.Right(text6, text6.Length - 1);
						}
						if ((text7.Length > 1 && Operators.CompareString(Strings.Mid(text7, 1, 1), "@", TextCompare: false) == 0) ? true : false)
						{
							text7 = Strings.Right(text7, text7.Length - 1);
						}
						text5 = ComaDe(text5);
						text6 = ComaDe(text6);
						text7 = ComaDe(text7);
						object value = DGVSeleccionV.Rows[num4].Cells[10].Value;
						if (Operators.ConditionalCompareObjectEqual(value, bunpre, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$F" + (num2 + num) + ":F" + (num2 + num) + "] SET F1 = '" + text5 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$G" + (num2 + num) + ":G" + (num2 + num) + "] SET F1 = '" + text6 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, bunpos, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$H" + (num2 + num) + ":H" + (num2 + num) + "] SET F1 = '" + text5 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$I" + (num2 + num) + ":I" + (num2 + num) + "] SET F1 = '" + text6 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, hto, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$J" + (num2 + num) + ":J" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, hb, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$K" + (num2 + num) + ":K" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, calcio, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$L" + (num2 + num) + ":L" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, crea, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$M" + (num2 + num) + ":M" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, got, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$N" + (num2 + num) + ":N" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, gpt, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$O" + (num2 + num) + ":O" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, gli, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$P" + (num2 + num) + ":P" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, fosf, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Q" + (num2 + num) + ":Q" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, na, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$R" + (num2 + num) + ":R" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, k, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$S" + (num2 + num) + ":S" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, cl, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$T" + (num2 + num) + ":T" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, hepc, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$U" + (num2 + num) + ":U" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, vih, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$V" + (num2 + num) + ":V" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, hepb, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$W" + (num2 + num) + ":W" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, parath, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$X" + (num2 + num) + ":X" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, ferri, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Y" + (num2 + num) + ":Y" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, falc, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Z" + (num2 + num) + ":Z" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, bicar, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$AA" + (num2 + num) + ":AA" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, alb, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$AB" + (num2 + num) + ":AB" + (num2 + num) + "] SET F1 = '" + text5 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, hh, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$J" + (num2 + num) + ":J" + (num2 + num) + "] SET F1 = '" + text5 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$K" + (num2 + num) + ":K" + (num2 + num) + "] SET F1 = '" + text6 + "'";
						}
						else if (Operators.ConditionalCompareObjectEqual(value, ep, TextCompare: false))
						{
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$R" + (num2 + num) + ":R" + (num2 + num) + "] SET F1 = '" + text5 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$S" + (num2 + num) + ":S" + (num2 + num) + "] SET F1 = '" + text6 + "'";
							oleDbCommand2.ExecuteNonQuery();
							oleDbCommand2.CommandText = "UPDATE [" + text2 + "$T" + (num2 + num) + ":T" + (num2 + num) + "] SET F1 = '" + text7 + "'";
						}
						oleDbCommand2.ExecuteNonQuery();
						num4++;
					}
					oleDbConnection2.Close();
				}
			}
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Open(text, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
			int num7 = num2 + 1;
			int num8 = num2 + num;
			int num9 = num7;
			while (true)
			{
				int num10 = num9;
				num6 = num8;
				if (num10 > num6)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num9), (object)("AB" + num9)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.Black.ToArgb();
				num9++;
			}
			int num11 = 1;
			int num12;
			do
			{
				if (num11 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num11] + (num2 + 1)), (object)(col[num11] + (num2 + num))).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.Black.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num11] + (num2 + 1)), (object)(col[num11] + (num2 + num))).Borders[XlBordersIndex.xlEdgeRight].Color = Color.Black.ToArgb();
				num11++;
				num12 = num11;
				num6 = 28;
			}
			while (num12 <= num6);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void ModificarPlanillaPerfil(string archivo)
	{
		string filename = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text = TBHoja2.Text;
		int num = 0;
		int num2 = 8;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		worksheet.Cells[2, 2] = CBVContenido1.Text.ToUpper();
		string text2 = default;
		if (DTPDesdeV.Value.Month == 1)
		{
			text2 = "MES DE ENERO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 2)
		{
			text2 = "MES DE FEBRERO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 3)
		{
			text2 = "MES DE MARZO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 4)
		{
			text2 = "MES DE ABRIL " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 5)
		{
			text2 = "MES DE MAYO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 6)
		{
			text2 = "MES DE JUNIO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 7)
		{
			text2 = "MES DE JULIO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 8)
		{
			text2 = "MES DE AGOSTO " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 9)
		{
			text2 = "MES DE SEPTIEMBRE " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 10)
		{
			text2 = "MES DE OCTUBRE " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 11)
		{
			text2 = "MES DE NOVIEMBRE " + DTPDesdeV.Value.Year;
		}
		if (DTPDesdeV.Value.Month == 12)
		{
			text2 = "MES DE DICIEMBRE " + DTPDesdeV.Value.Year;
		}
		worksheet.Cells[3, 4] = text2;
		checked
		{
			int i;
			for (i = 4; i < 50; i++)
			{
				string left = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, i], null, "value", new object[0], null, null, null));
				if (Operators.CompareString(left, "_", TextCompare: false) == 0)
				{
					break;
				}
			}
			int num3 = i - 1;
			string right = "";
			int num4 = DGVSeleccionV.Rows.Count - 1;
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				TSPB.Value = (int)Math.Round((double)num5 / (double)DGVSeleccionV.Rows.Count * 100.0);
				if (Operators.ConditionalCompareObjectNotEqual(DGVSeleccionV.Rows[num5].Cells[2].Value, right, TextCompare: false))
				{
					right = Conversions.ToString(DGVSeleccionV.Rows[num5].Cells[2].Value);
					num++;
					worksheet.Cells[num2 + num, 1] = num.ToString();
					worksheet.Cells[num2 + num, 2] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num5].Cells[2].Value);
					worksheet.Cells[num2 + num, 3] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num5].Cells[3].Value);
					int num8 = num3;
					int num9 = 4;
					while (true)
					{
						int num10 = num9;
						num7 = num8;
						if (num10 > num7)
						{
							break;
						}
						worksheet.Cells[num2 + num, num9] = "";
						num9++;
					}
				}
				int num11 = Conversions.ToInteger(DGVSeleccionV.Rows[num5].Cells[5].Value);
				string text3 = Conversions.ToString(DGVSeleccionV.Rows[num5].Cells[6].Value);
				int num12 = Conversions.ToInteger(DGVSeleccionV.Rows[num5].Cells[7].Value);
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + text3 + " WHERE unico= " + Conversions.ToString(num11) + " AND linea= " + Conversions.ToString(num12), oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						int num13 = Conversions.ToInteger(oleDbDataReader["lineas"]) - 1;
						int num14 = 0;
						while (true)
						{
							int num15 = num14;
							num7 = num13;
							if (num15 > num7)
							{
								break;
							}
							string[] array = oleDbDataReader[17 + num14].ToString().Split('|');
							if (Operators.CompareString(array[0], "1", TextCompare: false) == 0 && Information.UBound(array) >= 3)
							{
								string right2 = array[2].Trim();
								string text4 = ComaDe(array[3]);
								if ((text4.Length > 1 && Operators.CompareString(Strings.Mid(text4, 1, 1), "@", TextCompare: false) == 0) ? true : false)
								{
									text4 = Strings.Right(text4, text4.Length - 1);
								}
								int num16 = num3;
								int num17 = 4;
								while (true)
								{
									int num18 = num17;
									num7 = num16;
									if (num18 > num7)
									{
										break;
									}
									string left2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, num17], null, "value", new object[0], null, null, null));
									if (Operators.CompareString(left2, right2, TextCompare: false) == 0)
									{
										worksheet.Cells[num2 + num, num17] = text4;
										break;
									}
									num17++;
								}
							}
							num14++;
						}
					}
				}
				num5++;
			}
			int num19 = num2 + num + 1;
			bool flag = true;
			while (flag)
			{
				string left3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num19, 2], null, "value", new object[0], null, null, null));
				if (Operators.CompareString(left3, "", TextCompare: false) != 0)
				{
					int num20 = num3;
					int num21 = 1;
					while (true)
					{
						int num22 = num21;
						int num7 = num20;
						if (num22 > num7)
						{
							break;
						}
						worksheet.Cells[num19, num21] = "";
						num21++;
					}
					num19++;
				}
				else
				{
					flag = false;
				}
			}
			TSPB.Value = 0;
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void BorrarPlanillaListadoDialisis(string archivo)
	{
		bool flag = false;
		if (Operators.CompareString(Strings.Right(archivo, 5), ".xlsx", TextCompare: false) == 0)
		{
			flag = true;
		}
		string text = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text2 = TBHoja2.Text;
		int num = 0;
		int num2 = 9;
		string connectionString = ((!flag) ? ("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties='Excel 12.0 Xml;HDR=Yes';Data Source=" + text));
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						num++;
					}
				}
			}
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Open(text, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
			worksheet.Cells[5, 5] = "";
			int num3 = num2 + 1;
			int num4 = num2 + num;
			int num5 = num3;
			int num7;
			while (true)
			{
				int num6 = num5;
				num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num5), (object)("AB" + num5)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.LightGray.ToArgb();
				int num8 = 1;
				int num9;
				do
				{
					worksheet.Cells[num5, num8] = "";
					num8++;
					num9 = num8;
					num7 = 28;
				}
				while (num9 <= num7);
				num5++;
			}
			int num10 = 1;
			int num11;
			do
			{
				if (num10 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num10] + (num2 + 1)), (object)(col[num10] + (num2 + num))).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.LightGray.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num10] + (num2 + 1)), (object)(col[num10] + (num2 + num))).Borders[XlBordersIndex.xlEdgeRight].Color = Color.LightGray.ToArgb();
				num10++;
				num11 = num10;
				num7 = 28;
			}
			while (num11 <= num7);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void BorrarPlanillaListadoDerivados(string archivo)
	{
		bool flag = false;
		if (Operators.CompareString(Strings.Right(archivo, 5), ".xlsx", TextCompare: false) == 0)
		{
			flag = true;
		}
		string text = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text2 = TBHoja2.Text;
		int num = 0;
		int num2 = 6;
		string connectionString = ((!flag) ? ("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties='Excel 12.0 Xml;HDR=Yes';Data Source=" + text));
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						num++;
					}
				}
			}
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Open(text, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
			worksheet.Cells[4, 1] = "Fecha de proceso: ";
			int num3 = num2 + 1;
			int num4 = num2 + num;
			int num5 = num3;
			int num7;
			while (true)
			{
				int num6 = num5;
				num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num5), (object)("O" + num5)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.LightGray.ToArgb();
				int num8 = 1;
				int num9;
				do
				{
					worksheet.Cells[num5, num8] = "";
					num8++;
					num9 = num8;
					num7 = 15;
				}
				while (num9 <= num7);
				num5++;
			}
			int num10 = 1;
			int num11;
			do
			{
				if (num10 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num10] + (num2 + 1)), (object)(col[num10] + (num2 + num))).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.LightGray.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num10] + (num2 + 1)), (object)(col[num10] + (num2 + num))).Borders[XlBordersIndex.xlEdgeRight].Color = Color.LightGray.ToArgb();
				num10++;
				num11 = num10;
				num7 = 15;
			}
			while (num11 <= num7);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void BorrarPlanillaListado0()
	{
		string text = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text2 = TBHoja2.Text;
		string text3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(text3);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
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
				int num = 0;
				while (oleDbDataReader.Read())
				{
					num++;
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection(text3.Replace("HDR=YES", "HDR=NO"));
				oleDbConnection2.Open();
				OleDbCommand oleDbCommand2 = new OleDbCommand();
				oleDbCommand2.Connection = oleDbConnection2;
				int num2 = num + 1;
				int num3 = 10;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$A" + num3 + ":A" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$B" + num3 + ":B" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$D" + num3 + ":D" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$E" + num3 + ":E" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$F" + num3 + ":F" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$G" + num3 + ":G" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$H" + num3 + ":H" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$I" + num3 + ":I" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$J" + num3 + ":J" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$K" + num3 + ":K" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$L" + num3 + ":L" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$M" + num3 + ":M" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$N" + num3 + ":N" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$O" + num3 + ":O" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$P" + num3 + ":P" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Q" + num3 + ":Q" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$R" + num3 + ":R" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$S" + num3 + ":S" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$T" + num3 + ":T" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$U" + num3 + ":U" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$V" + num3 + ":V" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$W" + num3 + ":W" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$X" + num3 + ":X" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Y" + num3 + ":Y" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$Z" + num3 + ":Z" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$AA" + num3 + ":AA" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					oleDbCommand2.CommandText = "UPDATE [" + text2 + "$AB" + num3 + ":AB" + num3 + "] SET F1 = ''";
					oleDbCommand2.ExecuteNonQuery();
					num3++;
				}
				oleDbConnection2.Close();
			}
		}
	}

	public void ModificarPlanillaDerivados()
	{
		string filename = TBUbicacion2.Text + "\\" + TBNombre2.Text;
		string text = TBHoja2.Text;
		int num = 0;
		int num2 = 6;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		string text2 = DTPDesdeV.Value.Day.ToString("00") + "/" + DTPDesdeV.Value.Month.ToString("00") + "/" + DTPDesdeV.Value.Year;
		worksheet.Cells[4, 1] = "Fecha de proceso: " + text2;
		string right = "";
		checked
		{
			int num3 = DGVSeleccionV.Rows.Count - 1;
			int num4 = 0;
			int num6;
			while (true)
			{
				int num5 = num4;
				num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				num++;
				int num7 = 1;
				int num8;
				do
				{
					worksheet.Cells[num2 + num, num7] = "";
					num7++;
					num8 = num7;
					num6 = 15;
				}
				while (num8 <= num6);
				if (Operators.ConditionalCompareObjectNotEqual(DGVSeleccionV.Rows[num4].Cells[1].Value, right, TextCompare: false))
				{
					right = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[1].Value);
					worksheet.Cells[num2 + num, 1] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[0].Value);
					worksheet.Cells[num2 + num, 2] = RuntimeHelpers.GetObjectValue(DGVSeleccionV.Rows[num4].Cells[1].Value);
					string[] array = DGVSeleccionV.Rows[num4].Cells[4].Value.ToString().Split(' ');
					if (array != null)
					{
						worksheet.Cells[num2 + num, 3] = array[0];
					}
					else
					{
						worksheet.Cells[num2 + num, 3] = "";
					}
					string text3 = Class4.RutsinPuntos(Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[2].Value));
					worksheet.Cells[num2 + num, 5] = text3;
					string str = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[5].Value);
					worksheet.Cells[num2 + num, 6] = Strings.Mid(str, 1, 1);
					string text4 = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[3].Value);
					worksheet.Cells[num2 + num, 8] = Strings.Mid(text4, 1, 2) + "-" + Strings.Mid(text4, 4, 2) + "-" + Strings.Mid(text4, 7, 4);
					if (Information.IsDate(text4))
					{
						worksheet.Cells[num2 + num, 3] = Class4.EdadActualAA(text4, "");
					}
					string str2 = Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[6].Value);
					worksheet.Cells[num2 + num, 11] = Strings.Mid(str2, 11, 2) + "-" + Strings.Mid(str2, 9, 2) + "-" + Strings.Mid(str2, 5, 4);
					worksheet.Cells[num2 + num, 12] = Strings.Mid(str2, 13, 2) + ":" + Strings.Mid(str2, 15, 2);
				}
				worksheet.Cells[num2 + num, 4] = Class4.NombreDe("P", Conversions.ToString(DGVSeleccionV.Rows[num4].Cells[7].Value), "compacto");
				num4++;
			}
			int num9 = num2 + 1;
			int num10 = num2 + num;
			int num11 = num9;
			while (true)
			{
				int num12 = num11;
				num6 = num10;
				if (num12 > num6)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num11), (object)("O" + num11)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.Black.ToArgb();
				num11++;
			}
			int num13 = 1;
			int num14;
			do
			{
				if (num13 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num13] + (num2 + 1)), (object)(col[num13] + (num2 + num))).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.Black.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num13] + (num2 + 1)), (object)(col[num13] + (num2 + num))).Borders[XlBordersIndex.xlEdgeRight].Color = Color.Black.ToArgb();
				num13++;
				num14 = num13;
				num6 = 15;
			}
			while (num14 <= num6);
			int num15 = 120;
			int num16 = num2 + num + 1;
			int num17 = num15;
			int num18 = num16;
			while (true)
			{
				int num19 = num18;
				num6 = num17;
				if (num19 > num6)
				{
					break;
				}
				((_Worksheet)worksheet).get_Range((object)("A" + num18), (object)("O" + num18)).Borders[XlBordersIndex.xlEdgeBottom].Color = Color.LightGray.ToArgb();
				int num20 = 1;
				int num21;
				do
				{
					worksheet.Cells[num18, num20] = "";
					num20++;
					num21 = num20;
					num6 = 15;
				}
				while (num21 <= num6);
				num18++;
			}
			int num22 = 1;
			int num23;
			do
			{
				if (num22 == 1)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num22] + (num2 + num + 1)), (object)(col[num22] + num15)).Borders[XlBordersIndex.xlEdgeLeft].Color = Color.LightGray.ToArgb();
				}
				((_Worksheet)worksheet).get_Range((object)(col[num22] + (num2 + num + 1)), (object)(col[num22] + num15)).Borders[XlBordersIndex.xlEdgeRight].Color = Color.LightGray.ToArgb();
				num22++;
				num23 = num22;
				num6 = 15;
			}
			while (num23 <= num6);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void ModificarPlanillaPropia()
	{
		int num = Array.IndexOf(col, CBColumnaC.Text);
		int num2 = Array.IndexOf(col, CBColumnaT.Text);
		checked
		{
			string[] array = new string[DGVR0.Rows.Count + 1];
			int[] array2 = new int[DGVR0.Rows.Count + 1];
			int num3 = DGVR0.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[0].Value));
				if (num7 == -1)
				{
					array[num4] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
					array2[num4] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
				}
				else
				{
					int num8 = num7;
					array2[num8] = Conversions.ToInteger(Operators.AddObject(array2[num8], DGVR0.Rows[num4].Cells[2].Value));
				}
				num4++;
			}
			string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
			string index = TBHoja.Text;
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[index];
			int num9 = 1;
			bool flag = false;
			while (!flag)
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num9, num], null, "Value", new object[0], null, null, null));
				if ((Operators.CompareString(text, "", TextCompare: false) != 0 && text.Contains("-")) ? true : false)
				{
					string text2 = FormulaDe(text);
					int num10 = 0;
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						string[] array3 = text2.Split(';');
						int num11 = 0;
						int num13;
						int num6;
						do
						{
							if (Operators.CompareString(array3[num11], "", TextCompare: false) != 0)
							{
								int num12 = Array.IndexOf(array, array3[num11]);
								if (num12 != -1 && Versioned.IsNumeric(array3[num11 + 1]))
								{
									num10 += array2[num12] * Conversions.ToInteger(array3[num11 + 1]);
								}
							}
							num11 += 2;
							num13 = num11;
							num6 = 48;
						}
						while (num13 <= num6);
					}
					worksheet.Cells[num9, num2] = num10;
				}
				num9++;
				if (num9 == 68)
				{
					flag = true;
				}
			}
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void ModificarPlanillaEspecifica()
	{
		int num = Array.IndexOf(col, CBColumnaC.Text);
		int num2 = Array.IndexOf(col, CBColumnaT.Text);
		checked
		{
			string[] array = new string[DGVR0.Rows.Count + 1];
			int[] array2 = new int[DGVR0.Rows.Count + 1];
			int num3 = DGVR0.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int num7 = Array.IndexOf((Array)array, RuntimeHelpers.GetObjectValue(DGVR0.Rows[num4].Cells[0].Value));
				if (num7 == -1)
				{
					array[num4] = Conversions.ToString(DGVR0.Rows[num4].Cells[0].Value);
					array2[num4] = Conversions.ToInteger(DGVR0.Rows[num4].Cells[2].Value);
				}
				else
				{
					int num8 = num7;
					array2[num8] = Conversions.ToInteger(Operators.AddObject(array2[num8], DGVR0.Rows[num4].Cells[2].Value));
				}
				num4++;
			}
			string filename = TBUbicacion.Text + "\\" + TBNombre.Text;
			string index = TBHoja.Text;
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
			Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			Worksheet worksheet = (Worksheet)workbook.Worksheets[index];
			int num9 = 1;
			bool flag = false;
			while (!flag)
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num9, num], null, "Value", new object[0], null, null, null));
				if (Operators.CompareString(text, "", TextCompare: false) != 0 && Operators.CompareString(Strings.Mid(text, 1, 2), "03", TextCompare: false) == 0)
				{
					string text2 = FormulaDe(text);
					int num10 = 0;
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						string[] array3 = text2.Split(';');
						int num11 = 0;
						int num13;
						int num6;
						do
						{
							if (Operators.CompareString(array3[num11], "", TextCompare: false) != 0)
							{
								int num12 = Array.IndexOf(array, array3[num11]);
								if (num12 != -1 && Versioned.IsNumeric(array3[num11 + 1]))
								{
									num10 += array2[num12] * Conversions.ToInteger(array3[num11 + 1]);
								}
							}
							num11 += 2;
							num13 = num11;
							num6 = 48;
						}
						while (num13 <= num6);
					}
					worksheet.Cells[num9, num2] = num10;
				}
				num9++;
				if (num9 == 383)
				{
					flag = true;
				}
			}
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public int NumerodeLineas(string archivo)
	{
		int result;
		try
		{
			bool flag = false;
			if (Operators.CompareString(Strings.Right(archivo, 5), ".xlsx", TextCompare: false) == 0)
			{
				flag = true;
			}
			string text = TBUbicacion2.Text + "\\" + TBNombre2.Text;
			string text2 = TBHoja2.Text;
			int num = 0;
			string connectionString = ((!flag) ? ("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text + "; Extended Properties=\"Excel 8.0; HDR=YES\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties='Excel 12.0 Xml;HDR=Yes';Data Source=" + text));
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text2 + "$]", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						num = checked(num + 1);
					}
				}
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = -1;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int NumeroDe(string nombre)
	{
		int num = 0;
		checked
		{
			if (Operators.CompareString(Strings.Mid(nombre, 1, 2), "G.", TextCompare: false) == 0)
			{
				num = 100;
				nombre = Strings.Right(nombre, nombre.Length - 2);
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + nombre + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					return Conversions.ToInteger(oleDbDataReader["numero"]) + num;
				}
				return 0;
			}
		}
	}

	public string CodigoDe(int numero, string nombre)
	{
		string cmdText = ((numero != 1) ? ("SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND nombre= '" + nombre + "'") : ("SELECT codigo FROM elementos1L WHERE nombre= '" + nombre + "'"));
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

	public string NombreDe(string tipo, string codigo)
	{
		switch (tipo)
		{
		case "P":
		{
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection3);
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					oleDbDataReader3.Read();
					return Conversions.ToString(oleDbDataReader3["compacto"]);
				}
				return string.Empty;
			}
		}
		case "C":
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= 16 AND codigo= '" + codigo + "'", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					return Conversions.ToString(oleDbDataReader2["compacto"]);
				}
				return string.Empty;
			}
		}
		case "A":
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= 19 AND codigo= '" + codigo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					return Conversions.ToString(oleDbDataReader["compacto"]);
				}
				return string.Empty;
			}
		}
		default:
		{
			string result = default;
			return result;
		}
		}
	}

	public string PesquisaDe(int numero, string pesquisa)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND compacto= '" + pesquisa + "'", oleDbConnection);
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

	public string FormulaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesestL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = oleDbDataReader["examen1"].ToString() + ";" + oleDbDataReader["cantidad1"].ToString() + ";" + oleDbDataReader["examen2"].ToString() + ";" + oleDbDataReader["cantidad2"].ToString() + ";" + oleDbDataReader["examen3"].ToString() + ";" + oleDbDataReader["cantidad3"].ToString() + ";" + oleDbDataReader["examen4"].ToString() + ";" + oleDbDataReader["cantidad4"].ToString() + ";" + oleDbDataReader["examen5"].ToString() + ";" + oleDbDataReader["cantidad5"].ToString() + ";";
				text = text + oleDbDataReader["examen6"].ToString() + ";" + oleDbDataReader["cantidad6"].ToString() + ";" + oleDbDataReader["examen7"].ToString() + ";" + oleDbDataReader["cantidad7"].ToString() + ";" + oleDbDataReader["examen8"].ToString() + ";" + oleDbDataReader["cantidad8"].ToString() + ";" + oleDbDataReader["examen9"].ToString() + ";" + oleDbDataReader["cantidad9"].ToString() + ";" + oleDbDataReader["examen10"].ToString() + ";" + oleDbDataReader["cantidad10"].ToString() + ";";
				text = text + oleDbDataReader["examen11"].ToString() + ";" + oleDbDataReader["cantidad11"].ToString() + ";" + oleDbDataReader["examen12"].ToString() + ";" + oleDbDataReader["cantidad12"].ToString() + ";" + oleDbDataReader["examen13"].ToString() + ";" + oleDbDataReader["cantidad13"].ToString() + ";" + oleDbDataReader["examen14"].ToString() + ";" + oleDbDataReader["cantidad14"].ToString() + ";" + oleDbDataReader["examen15"].ToString() + ";" + oleDbDataReader["cantidad15"].ToString() + ";";
				text = text + oleDbDataReader["examen16"].ToString() + ";" + oleDbDataReader["cantidad16"].ToString() + ";" + oleDbDataReader["examen17"].ToString() + ";" + oleDbDataReader["cantidad17"].ToString() + ";" + oleDbDataReader["examen18"].ToString() + ";" + oleDbDataReader["cantidad18"].ToString() + ";" + oleDbDataReader["examen19"].ToString() + ";" + oleDbDataReader["cantidad19"].ToString() + ";" + oleDbDataReader["examen20"].ToString() + ";" + oleDbDataReader["cantidad20"].ToString() + ";";
				return text + oleDbDataReader["examen21"].ToString() + ";" + oleDbDataReader["cantidad21"].ToString() + ";" + oleDbDataReader["examen22"].ToString() + ";" + oleDbDataReader["cantidad22"].ToString() + ";" + oleDbDataReader["examen23"].ToString() + ";" + oleDbDataReader["cantidad23"].ToString() + ";" + oleDbDataReader["examen24"].ToString() + ";" + oleDbDataReader["cantidad24"].ToString() + ";" + oleDbDataReader["examen25"].ToString() + ";" + oleDbDataReader["cantidad25"].ToString();
			}
			return string.Empty;
		}
	}

	public string ColumnaDe(int numero, string pesquisa)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND codigo= '" + pesquisa + "'", oleDbConnection);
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

	public bool EsDesglosable(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT desglosable FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Conversions.ToInteger(oleDbDataReader["desglosable"]) == 1)
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	public int ExsHab()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT COUNT(codigo) AS cantidad FROM examenesdefL WHERE habilitado= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["cantidad"]);
			}
			return 0;
		}
	}

	public string SeccionDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT seccion FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT nombre FROM elementosdetL WHERE numero= 2 AND codigo= '" + oleDbDataReader["seccion"].ToString() + "'", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						oleDbDataReader2.Read();
						return oleDbDataReader2["nombre"].ToString();
					}
					return string.Empty;
				}
			}
			return string.Empty;
		}
	}

	public string GenericoDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE generico= '" + codigo + "'", oleDbConnection);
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

	public string FonasaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT generico FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["generico"].ToString();
			}
			return string.Empty;
		}
	}

	public int DerivadoDe(string codigo)
	{
		int result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT externalizable FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["externalizable"]))) ? Conversions.ToInteger(oleDbDataReader["externalizable"]) : 0);
				}
				else
				{
					result = 0;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int CantidadDe(string codigo)
	{
		string text = "";
		int length = codigo.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				if (Operators.CompareString(Strings.Mid(codigo, num, 1), "-", TextCompare: false) != 0)
				{
					text += Strings.Mid(codigo, num, 1);
				}
				num++;
			}
			int num4 = DGVR0.Rows.Count - 1;
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num3 = num4;
				if (num6 > num3)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVR0.Rows[num5].Cells[0].Value, text, TextCompare: false))
				{
					return Conversions.ToInteger(DGVR0.Rows[num5].Cells[2].Value);
				}
				num5++;
			}
			return 0;
		}
	}

	public string CodigoPrestacion(string codigo)
	{
		string text = "";
		int length = codigo.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(codigo, num, 1), "-", TextCompare: false) != 0)
			{
				text += Strings.Mid(codigo, num, 1);
			}
			num = checked(num + 1);
		}
		return text;
	}

	public int IdDe(string codigo, int elemento)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= " + Conversions.ToString(elemento) + " AND codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(oleDbDataReader["compacto"])))
				{
					return Conversions.ToInteger(oleDbDataReader["compacto"]);
				}
				return 1;
			}
			return 1;
		}
	}

	public int FilaMenor(int elemento)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= " + Conversions.ToString(elemento) + " ORDER BY posicion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(oleDbDataReader["compacto"])))
				{
					return Conversions.ToInteger(oleDbDataReader["compacto"]);
				}
				return 1;
			}
			return 1;
		}
	}

	public string ElementoDe(int unico, string tabla, int numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT elemento" + numero + " FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				result = string.Empty;
				return result;
			}
			oleDbDataReader.Read();
			switch (numero)
			{
			case 1:
				result = oleDbDataReader["elemento1"].ToString();
				return result;
			case 5:
				result = oleDbDataReader["elemento5"].ToString();
				return result;
			case 9:
				result = oleDbDataReader["elemento9"].ToString();
				return result;
			case 10:
				result = oleDbDataReader["elemento10"].ToString();
				return result;
			}
		}
		return result;
	}

	public int EdadDe(string tabla, int unico)
	{
		string text = Strings.Left(tabla, 4);
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT idpaciente FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT fnacimiento, edad FROM pacientesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"])), oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						oleDbDataReader2.Read();
						string text2 = Class4.EdadActualAA(oleDbDataReader2["fnacimiento"].ToString(), oleDbDataReader2["edad"].ToString());
						if (Versioned.IsNumeric(text2))
						{
							return Conversions.ToInteger(text2);
						}
						return 0;
					}
					return 0;
				}
			}
			return 0;
		}
	}

	public string GAnualDe(string tabla, int unico)
	{
		string text = Strings.Left(tabla, 4);
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT ganual FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["ganual"].ToString();
			}
			return string.Empty;
		}
	}

	public string CompactoDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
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

	public string ComaDe(string res)
	{
		int length = res.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(res, num, 1), ".", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref res, num, 1, ",");
			}
			num = checked(num + 1);
		}
		return res;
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
