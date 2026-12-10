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
public class Menu56_FormatoListados : Form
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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("PLisR")]
	private Panel _PLisR;

	[AccessedThroughProperty("CBOrigenLD")]
	private ComboBox _CBOrigenLD;

	[AccessedThroughProperty("CBUbicacionL")]
	private ComboBox _CBUbicacionL;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBSepL")]
	private ComboBox _CBSepL;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("CBOrigenL")]
	private ComboBox _CBOrigenL;

	[AccessedThroughProperty("CHSubrayadoRLisB")]
	private CheckBox _CHSubrayadoRLisB;

	[AccessedThroughProperty("CHVisibleRLisB")]
	private CheckBox _CHVisibleRLisB;

	[AccessedThroughProperty("CBTipoRLisB")]
	private ComboBox _CBTipoRLisB;

	[AccessedThroughProperty("CBTamanoRLisB")]
	private ComboBox _CBTamanoRLisB;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("CBFuenteRLisB")]
	private ComboBox _CBFuenteRLisB;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CHSubrayadoRLisA")]
	private CheckBox _CHSubrayadoRLisA;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CBYRLis")]
	private ComboBox _CBYRLis;

	[AccessedThroughProperty("CBXRLis")]
	private ComboBox _CBXRLis;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBYRLis")]
	private TextBox _TBYRLis;

	[AccessedThroughProperty("CHVisibleRLisA")]
	private CheckBox _CHVisibleRLisA;

	[AccessedThroughProperty("TBContenidoRLis")]
	private TextBox _TBContenidoRLis;

	[AccessedThroughProperty("TBXRLis")]
	private TextBox _TBXRLis;

	[AccessedThroughProperty("CBTipoRLisA")]
	private ComboBox _CBTipoRLisA;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("CBTamanoRLisA")]
	private ComboBox _CBTamanoRLisA;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("CBFuenteRLisA")]
	private ComboBox _CBFuenteRLisA;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("LEstadoInst")]
	private Label _LEstadoInst;

	[AccessedThroughProperty("CHNoVisiblesL")]
	private CheckBox _CHNoVisiblesL;

	[AccessedThroughProperty("LPropiedadesL")]
	private Label _LPropiedadesL;

	[AccessedThroughProperty("PLisB")]
	private Panel _PLisB;

	[AccessedThroughProperty("CHSubrayadoBLis")]
	private CheckBox _CHSubrayadoBLis;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("CBYBLis")]
	private ComboBox _CBYBLis;

	[AccessedThroughProperty("CBXBLis")]
	private ComboBox _CBXBLis;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBYBLis")]
	private TextBox _TBYBLis;

	[AccessedThroughProperty("CHVisibleBLis")]
	private CheckBox _CHVisibleBLis;

	[AccessedThroughProperty("CHCentradoBLis")]
	private CheckBox _CHCentradoBLis;

	[AccessedThroughProperty("TBContenidoBLis")]
	private TextBox _TBContenidoBLis;

	[AccessedThroughProperty("TBXBLis")]
	private TextBox _TBXBLis;

	[AccessedThroughProperty("CBTipoBLis")]
	private ComboBox _CBTipoBLis;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("CBTamanoBLis")]
	private ComboBox _CBTamanoBLis;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("CBFuenteBLis")]
	private ComboBox _CBFuenteBLis;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("BCancelarL")]
	private Button _BCancelarL;

	[AccessedThroughProperty("BModificarL")]
	private Button _BModificarL;

	[AccessedThroughProperty("BAceptarL")]
	private Button _BAceptarL;

	[AccessedThroughProperty("PanelLis")]
	private Panel _PanelLis;

	[AccessedThroughProperty("Button21")]
	private Button _Button21;

	[AccessedThroughProperty("Button22")]
	private Button _Button22;

	[AccessedThroughProperty("Button23")]
	private Button _Button23;

	[AccessedThroughProperty("Button24")]
	private Button _Button24;

	[AccessedThroughProperty("Button25")]
	private Button _Button25;

	[AccessedThroughProperty("Button26")]
	private Button _Button26;

	[AccessedThroughProperty("Button27")]
	private Button _Button27;

	[AccessedThroughProperty("Button28")]
	private Button _Button28;

	[AccessedThroughProperty("Button29")]
	private Button _Button29;

	[AccessedThroughProperty("Button30")]
	private Button _Button30;

	[AccessedThroughProperty("Button31")]
	private Button _Button31;

	[AccessedThroughProperty("Button32")]
	private Button _Button32;

	[AccessedThroughProperty("Button33")]
	private Button _Button33;

	[AccessedThroughProperty("Button34")]
	private Button _Button34;

	[AccessedThroughProperty("Button35")]
	private Button _Button35;

	[AccessedThroughProperty("Button36")]
	private Button _Button36;

	[AccessedThroughProperty("Button37")]
	private Button _Button37;

	[AccessedThroughProperty("Button38")]
	private Button _Button38;

	[AccessedThroughProperty("Button39")]
	private Button _Button39;

	[AccessedThroughProperty("Button40")]
	private Button _Button40;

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

	[AccessedThroughProperty("GBL")]
	private GroupBox _GBL;

	[AccessedThroughProperty("TBHTL")]
	private TextBox _TBHTL;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("ComboBox3")]
	private ComboBox _ComboBox3;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("ComboBox5")]
	private ComboBox _ComboBox5;

	[AccessedThroughProperty("ComboBox6")]
	private ComboBox _ComboBox6;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("ComboBox7")]
	private ComboBox _ComboBox7;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("CheckBox4")]
	private CheckBox _CheckBox4;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("ComboBox10")]
	private ComboBox _ComboBox10;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("ComboBox11")]
	private ComboBox _ComboBox11;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("ComboBox12")]
	private ComboBox _ComboBox12;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("CheckBox6")]
	private CheckBox _CheckBox6;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("ComboBox13")]
	private ComboBox _ComboBox13;

	[AccessedThroughProperty("ComboBox14")]
	private ComboBox _ComboBox14;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("CheckBox7")]
	private CheckBox _CheckBox7;

	[AccessedThroughProperty("CheckBox8")]
	private CheckBox _CheckBox8;

	[AccessedThroughProperty("TextBox6")]
	private TextBox _TextBox6;

	[AccessedThroughProperty("TextBox7")]
	private TextBox _TextBox7;

	[AccessedThroughProperty("ComboBox15")]
	private ComboBox _ComboBox15;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("ComboBox16")]
	private ComboBox _ComboBox16;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("ComboBox17")]
	private ComboBox _ComboBox17;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("Button13")]
	private Button _Button13;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("Button15")]
	private Button _Button15;

	[AccessedThroughProperty("Button16")]
	private Button _Button16;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

	[AccessedThroughProperty("Button41")]
	private Button _Button41;

	[AccessedThroughProperty("Button42")]
	private Button _Button42;

	[AccessedThroughProperty("Button43")]
	private Button _Button43;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CBSep")]
	private ComboBox _CBSep;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("PLisL")]
	private Panel _PLisL;

	[AccessedThroughProperty("CHVisibleLLis")]
	private CheckBox _CHVisibleLLis;

	[AccessedThroughProperty("TBFormaLis")]
	private TextBox _TBFormaLis;

	[AccessedThroughProperty("Label64")]
	private Label _Label64;

	[AccessedThroughProperty("CBTipoLis")]
	private ComboBox _CBTipoLis;

	[AccessedThroughProperty("Label67")]
	private Label _Label67;

	[AccessedThroughProperty("HSALis")]
	private HScrollBar _HSALis;

	[AccessedThroughProperty("VSALis")]
	private VScrollBar _VSALis;

	[AccessedThroughProperty("TBAltoLis")]
	private TextBox _TBAltoLis;

	[AccessedThroughProperty("TBAnchoLis")]
	private TextBox _TBAnchoLis;

	[AccessedThroughProperty("Label73")]
	private Label _Label73;

	[AccessedThroughProperty("Label74")]
	private Label _Label74;

	[AccessedThroughProperty("PanelH")]
	private Panel _PanelH;

	[AccessedThroughProperty("TBFY")]
	private TextBox _TBFY;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("TBTitulo")]
	private TextBox _TBTitulo;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	private const int pasoXB = 55;

	private const int pasoYB = 19;

	private string servidorlab;

	private string perfil;

	private int elemento;

	private int maximo;

	private bool admin;

	private int[] iposicionx;

	private int[] iposiciony;

	private byte[] iajustex;

	private byte[] iajustey;

	private byte[] isepx;

	private string[] itipoele;

	private string[] inombre;

	private string[] icontenido;

	private string[] ifuente;

	private string[] itipo;

	private byte[] itamano;

	private byte[] isubrayado;

	private string[] ifuentec;

	private string[] itipoc;

	private byte[] itamanoc;

	private byte[] isubrayadoc;

	private string[] iposicionc;

	private byte[] icentrado;

	private byte[] ivisible;

	private int[] iancho;

	private string[] igrosor;

	private string[] iorien;

	private string[] iubicacion;

	private Color colorelemento;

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

	internal virtual Panel PLisR
	{
		[DebuggerNonUserCode]
		get
		{
			return _PLisR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PLisR = value;
		}
	}

	internal virtual ComboBox CBOrigenLD
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigenLD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigenLD != null)
			{
				_CBOrigenLD.SelectedIndexChanged -= CBOrigenLD_SelectedIndexChanged;
			}
			_CBOrigenLD = value;
			if (_CBOrigenLD != null)
			{
				_CBOrigenLD.SelectedIndexChanged += CBOrigenLD_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBUbicacionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBUbicacionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBUbicacionL != null)
			{
				_CBUbicacionL.SelectedIndexChanged -= CBUbicacionL_SelectedIndexChanged;
			}
			_CBUbicacionL = value;
			if (_CBUbicacionL != null)
			{
				_CBUbicacionL.SelectedIndexChanged += CBUbicacionL_SelectedIndexChanged;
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

	internal virtual ComboBox CBSepL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSepL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSepL != null)
			{
				_CBSepL.SelectedIndexChanged -= CBSepL_SelectedIndexChanged;
			}
			_CBSepL = value;
			if (_CBSepL != null)
			{
				_CBSepL.SelectedIndexChanged += CBSepL_SelectedIndexChanged;
			}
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

	internal virtual ComboBox CBOrigenL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigenL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigenL != null)
			{
				_CBOrigenL.SelectedIndexChanged -= CBOrigenL_SelectedIndexChanged;
			}
			_CBOrigenL = value;
			if (_CBOrigenL != null)
			{
				_CBOrigenL.SelectedIndexChanged += CBOrigenL_SelectedIndexChanged;
			}
		}
	}

	internal virtual CheckBox CHSubrayadoRLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoRLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoRLisB != null)
			{
				_CHSubrayadoRLisB.CheckedChanged -= CHSubrayadoRLisB_CheckedChanged;
			}
			_CHSubrayadoRLisB = value;
			if (_CHSubrayadoRLisB != null)
			{
				_CHSubrayadoRLisB.CheckedChanged += CHSubrayadoRLisB_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHVisibleRLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleRLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleRLisB != null)
			{
				_CHVisibleRLisB.CheckedChanged -= CHVisibleRLisB_CheckedChanged;
			}
			_CHVisibleRLisB = value;
			if (_CHVisibleRLisB != null)
			{
				_CHVisibleRLisB.CheckedChanged += CHVisibleRLisB_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBTipoRLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoRLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoRLisB != null)
			{
				_CBTipoRLisB.SelectedIndexChanged -= CBTipoRLisB_SelectedIndexChanged;
			}
			_CBTipoRLisB = value;
			if (_CBTipoRLisB != null)
			{
				_CBTipoRLisB.SelectedIndexChanged += CBTipoRLisB_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamanoRLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoRLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoRLisB != null)
			{
				_CBTamanoRLisB.SelectedIndexChanged -= CBTamanoRLisB_SelectedIndexChanged;
			}
			_CBTamanoRLisB = value;
			if (_CBTamanoRLisB != null)
			{
				_CBTamanoRLisB.SelectedIndexChanged += CBTamanoRLisB_SelectedIndexChanged;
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

	internal virtual ComboBox CBFuenteRLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteRLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteRLisB != null)
			{
				_CBFuenteRLisB.SelectedIndexChanged -= CBFuenteRLisB_SelectedIndexChanged;
			}
			_CBFuenteRLisB = value;
			if (_CBFuenteRLisB != null)
			{
				_CBFuenteRLisB.SelectedIndexChanged += CBFuenteRLisB_SelectedIndexChanged;
			}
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

	internal virtual CheckBox CHSubrayadoRLisA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoRLisA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoRLisA != null)
			{
				_CHSubrayadoRLisA.CheckedChanged -= CHSubrayadoRLisA_CheckedChanged;
			}
			_CHSubrayadoRLisA = value;
			if (_CHSubrayadoRLisA != null)
			{
				_CHSubrayadoRLisA.CheckedChanged += CHSubrayadoRLisA_CheckedChanged;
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

	internal virtual ComboBox CBYRLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYRLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYRLis != null)
			{
				_CBYRLis.SelectedIndexChanged -= CBYRLis_SelectedIndexChanged;
			}
			_CBYRLis = value;
			if (_CBYRLis != null)
			{
				_CBYRLis.SelectedIndexChanged += CBYRLis_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXRLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXRLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXRLis != null)
			{
				_CBXRLis.SelectedIndexChanged -= CBXRLis_SelectedIndexChanged;
			}
			_CBXRLis = value;
			if (_CBXRLis != null)
			{
				_CBXRLis.SelectedIndexChanged += CBXRLis_SelectedIndexChanged;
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

	internal virtual TextBox TBYRLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYRLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYRLis = value;
		}
	}

	internal virtual CheckBox CHVisibleRLisA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleRLisA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleRLisA != null)
			{
				_CHVisibleRLisA.CheckedChanged -= CHVisibleRLisA_CheckedChanged;
			}
			_CHVisibleRLisA = value;
			if (_CHVisibleRLisA != null)
			{
				_CHVisibleRLisA.CheckedChanged += CHVisibleRLisA_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoRLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoRLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoRLis != null)
			{
				_TBContenidoRLis.TextChanged -= TBContenidoRLis_TextChanged;
			}
			_TBContenidoRLis = value;
			if (_TBContenidoRLis != null)
			{
				_TBContenidoRLis.TextChanged += TBContenidoRLis_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXRLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXRLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXRLis = value;
		}
	}

	internal virtual ComboBox CBTipoRLisA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoRLisA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoRLisA != null)
			{
				_CBTipoRLisA.SelectedIndexChanged -= CBTipoRLisA_SelectedIndexChanged;
			}
			_CBTipoRLisA = value;
			if (_CBTipoRLisA != null)
			{
				_CBTipoRLisA.SelectedIndexChanged += CBTipoRLisA_SelectedIndexChanged;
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

	internal virtual ComboBox CBTamanoRLisA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoRLisA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoRLisA != null)
			{
				_CBTamanoRLisA.SelectedIndexChanged -= CBTamanoRLisA_SelectedIndexChanged;
			}
			_CBTamanoRLisA = value;
			if (_CBTamanoRLisA != null)
			{
				_CBTamanoRLisA.SelectedIndexChanged += CBTamanoRLisA_SelectedIndexChanged;
			}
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

	internal virtual Label Label22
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

	internal virtual ComboBox CBFuenteRLisA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteRLisA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteRLisA != null)
			{
				_CBFuenteRLisA.SelectedIndexChanged -= CBFuenteRLisA_SelectedIndexChanged;
			}
			_CBFuenteRLisA = value;
			if (_CBFuenteRLisA != null)
			{
				_CBFuenteRLisA.SelectedIndexChanged += CBFuenteRLisA_SelectedIndexChanged;
			}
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

	internal virtual Label LEstadoInst
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstadoInst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstadoInst = value;
		}
	}

	internal virtual CheckBox CHNoVisiblesL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisiblesL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisiblesL != null)
			{
				_CHNoVisiblesL.CheckedChanged -= CHNoVisiblesL_CheckedChanged;
			}
			_CHNoVisiblesL = value;
			if (_CHNoVisiblesL != null)
			{
				_CHNoVisiblesL.CheckedChanged += CHNoVisiblesL_CheckedChanged;
			}
		}
	}

	internal virtual Label LPropiedadesL
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedadesL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedadesL = value;
		}
	}

	internal virtual Panel PLisB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PLisB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PLisB = value;
		}
	}

	internal virtual CheckBox CHSubrayadoBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoBLis != null)
			{
				_CHSubrayadoBLis.CheckedChanged -= CHSubrayadoBLis_CheckedChanged;
			}
			_CHSubrayadoBLis = value;
			if (_CHSubrayadoBLis != null)
			{
				_CHSubrayadoBLis.CheckedChanged += CHSubrayadoBLis_CheckedChanged;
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

	internal virtual ComboBox CBYBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYBLis != null)
			{
				_CBYBLis.SelectedIndexChanged -= CBYBLis_SelectedIndexChanged;
			}
			_CBYBLis = value;
			if (_CBYBLis != null)
			{
				_CBYBLis.SelectedIndexChanged += CBYBLis_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXBLis != null)
			{
				_CBXBLis.SelectedIndexChanged -= CBXBLis_SelectedIndexChanged;
			}
			_CBXBLis = value;
			if (_CBXBLis != null)
			{
				_CBXBLis.SelectedIndexChanged += CBXBLis_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBYBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYBLis = value;
		}
	}

	internal virtual CheckBox CHVisibleBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleBLis != null)
			{
				_CHVisibleBLis.CheckedChanged -= CHVisibleBLis_CheckedChanged;
			}
			_CHVisibleBLis = value;
			if (_CHVisibleBLis != null)
			{
				_CHVisibleBLis.CheckedChanged += CHVisibleBLis_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHCentradoBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentradoBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentradoBLis != null)
			{
				_CHCentradoBLis.CheckedChanged -= CHCentradoBLis_CheckedChanged;
			}
			_CHCentradoBLis = value;
			if (_CHCentradoBLis != null)
			{
				_CHCentradoBLis.CheckedChanged += CHCentradoBLis_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoBLis != null)
			{
				_TBContenidoBLis.TextChanged -= TBContenidoBLis_TextChanged;
			}
			_TBContenidoBLis = value;
			if (_TBContenidoBLis != null)
			{
				_TBContenidoBLis.TextChanged += TBContenidoBLis_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXBLis = value;
		}
	}

	internal virtual ComboBox CBTipoBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoBLis != null)
			{
				_CBTipoBLis.SelectedIndexChanged -= CBTipoBLis_SelectedIndexChanged;
			}
			_CBTipoBLis = value;
			if (_CBTipoBLis != null)
			{
				_CBTipoBLis.SelectedIndexChanged += CBTipoBLis_SelectedIndexChanged;
			}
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

	internal virtual ComboBox CBTamanoBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoBLis != null)
			{
				_CBTamanoBLis.SelectedIndexChanged -= CBTamanoBLis_SelectedIndexChanged;
			}
			_CBTamanoBLis = value;
			if (_CBTamanoBLis != null)
			{
				_CBTamanoBLis.SelectedIndexChanged += CBTamanoBLis_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label50 = value;
		}
	}

	internal virtual Label Label51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label51 = value;
		}
	}

	internal virtual ComboBox CBFuenteBLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteBLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteBLis != null)
			{
				_CBFuenteBLis.SelectedIndexChanged -= CBFuenteBLis_SelectedIndexChanged;
			}
			_CBFuenteBLis = value;
			if (_CBFuenteBLis != null)
			{
				_CBFuenteBLis.SelectedIndexChanged += CBFuenteBLis_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label52 = value;
		}
	}

	internal virtual Button BCancelarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarL != null)
			{
				_BCancelarL.Click -= BCancelarL_Click;
			}
			_BCancelarL = value;
			if (_BCancelarL != null)
			{
				_BCancelarL.Click += BCancelarL_Click;
			}
		}
	}

	internal virtual Button BModificarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarL != null)
			{
				_BModificarL.Click -= BModificarL_Click;
			}
			_BModificarL = value;
			if (_BModificarL != null)
			{
				_BModificarL.Click += BModificarL_Click;
			}
		}
	}

	internal virtual Button BAceptarL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarL != null)
			{
				_BAceptarL.Click -= BAceptarL_Click;
			}
			_BAceptarL = value;
			if (_BAceptarL != null)
			{
				_BAceptarL.Click += BAceptarL_Click;
			}
		}
	}

	internal virtual Panel PanelLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelLis != null)
			{
				_PanelLis.DragEnter -= Panel1_DragEnter;
				_PanelLis.DragOver -= PanelLis_DragOver;
			}
			_PanelLis = value;
			if (_PanelLis != null)
			{
				_PanelLis.DragEnter += Panel1_DragEnter;
				_PanelLis.DragOver += PanelLis_DragOver;
			}
		}
	}

	internal virtual Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button21 != null)
			{
				_Button21.MouseDown -= Buttons_MouseDown;
			}
			_Button21 = value;
			if (_Button21 != null)
			{
				_Button21.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button22 != null)
			{
				_Button22.MouseDown -= Buttons_MouseDown;
			}
			_Button22 = value;
			if (_Button22 != null)
			{
				_Button22.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button23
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
			if (_Button23 != null)
			{
				_Button23.MouseDown -= Buttons_MouseDown;
			}
			_Button23 = value;
			if (_Button23 != null)
			{
				_Button23.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button24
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
			if (_Button24 != null)
			{
				_Button24.MouseDown -= Buttons_MouseDown;
			}
			_Button24 = value;
			if (_Button24 != null)
			{
				_Button24.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button25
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
			if (_Button25 != null)
			{
				_Button25.MouseDown -= Buttons_MouseDown;
			}
			_Button25 = value;
			if (_Button25 != null)
			{
				_Button25.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button26 != null)
			{
				_Button26.MouseDown -= Buttons_MouseDown;
			}
			_Button26 = value;
			if (_Button26 != null)
			{
				_Button26.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button27 != null)
			{
				_Button27.MouseDown -= Buttons_MouseDown;
			}
			_Button27 = value;
			if (_Button27 != null)
			{
				_Button27.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button28 != null)
			{
				_Button28.MouseDown -= Buttons_MouseDown;
			}
			_Button28 = value;
			if (_Button28 != null)
			{
				_Button28.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button29 != null)
			{
				_Button29.MouseDown -= Buttons_MouseDown;
			}
			_Button29 = value;
			if (_Button29 != null)
			{
				_Button29.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button30 != null)
			{
				_Button30.MouseDown -= Buttons_MouseDown;
			}
			_Button30 = value;
			if (_Button30 != null)
			{
				_Button30.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button31 != null)
			{
				_Button31.MouseDown -= Buttons_MouseDown;
			}
			_Button31 = value;
			if (_Button31 != null)
			{
				_Button31.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button32 != null)
			{
				_Button32.MouseDown -= Buttons_MouseDown;
			}
			_Button32 = value;
			if (_Button32 != null)
			{
				_Button32.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button33 != null)
			{
				_Button33.MouseDown -= Buttons_MouseDown;
			}
			_Button33 = value;
			if (_Button33 != null)
			{
				_Button33.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button34 != null)
			{
				_Button34.MouseDown -= Buttons_MouseDown;
			}
			_Button34 = value;
			if (_Button34 != null)
			{
				_Button34.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button35 != null)
			{
				_Button35.MouseDown -= Buttons_MouseDown;
			}
			_Button35 = value;
			if (_Button35 != null)
			{
				_Button35.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button36 != null)
			{
				_Button36.MouseDown -= Buttons_MouseDown;
			}
			_Button36 = value;
			if (_Button36 != null)
			{
				_Button36.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button37 != null)
			{
				_Button37.MouseDown -= Buttons_MouseDown;
			}
			_Button37 = value;
			if (_Button37 != null)
			{
				_Button37.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button38 != null)
			{
				_Button38.MouseDown -= Buttons_MouseDown;
			}
			_Button38 = value;
			if (_Button38 != null)
			{
				_Button38.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button39 != null)
			{
				_Button39.MouseDown -= Buttons_MouseDown;
			}
			_Button39 = value;
			if (_Button39 != null)
			{
				_Button39.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button40 != null)
			{
				_Button40.MouseDown -= Buttons_MouseDown;
			}
			_Button40 = value;
			if (_Button40 != null)
			{
				_Button40.MouseDown += Buttons_MouseDown;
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

	internal virtual GroupBox GBL
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBL = value;
		}
	}

	internal virtual TextBox TBHTL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHTL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHTL = value;
		}
	}

	internal virtual Label Label26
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
		}
	}

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox2 = value;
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

	internal virtual ComboBox ComboBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox3 = value;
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

	internal virtual ComboBox ComboBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox4 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	internal virtual ComboBox ComboBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox5 = value;
		}
	}

	internal virtual ComboBox ComboBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox6 = value;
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

	internal virtual ComboBox ComboBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox7 = value;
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

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox3 = value;
		}
	}

	internal virtual Label Label23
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

	internal virtual ComboBox ComboBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox8 = value;
		}
	}

	internal virtual ComboBox ComboBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox9 = value;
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

	internal virtual Label Label27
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

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual CheckBox CheckBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox4 = value;
		}
	}

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox4 = value;
		}
	}

	internal virtual ComboBox ComboBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox10 = value;
		}
	}

	internal virtual Label Label28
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

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual ComboBox ComboBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox11 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Label Label31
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

	internal virtual ComboBox ComboBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox12 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual CheckBox CheckBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox5 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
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

	internal virtual CheckBox CheckBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox6 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual ComboBox ComboBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox13 = value;
		}
	}

	internal virtual ComboBox ComboBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox14 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual TextBox TextBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox5 = value;
		}
	}

	internal virtual CheckBox CheckBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox7 = value;
		}
	}

	internal virtual CheckBox CheckBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox8 = value;
		}
	}

	internal virtual TextBox TextBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox6 = value;
		}
	}

	internal virtual TextBox TextBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox7 = value;
		}
	}

	internal virtual ComboBox ComboBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox15 = value;
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual ComboBox ComboBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox16 = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual ComboBox ComboBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox17 = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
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

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button6 = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button7 = value;
		}
	}

	internal virtual Button Button8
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

	internal virtual Button Button9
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

	internal virtual Button Button10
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

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button11 = value;
		}
	}

	internal virtual Button Button12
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

	internal virtual Button Button13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button13 = value;
		}
	}

	internal virtual Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button14 = value;
		}
	}

	internal virtual Button Button15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button15 = value;
		}
	}

	internal virtual Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button16 = value;
		}
	}

	internal virtual Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button17 = value;
		}
	}

	internal virtual Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button18 = value;
		}
	}

	internal virtual Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button19 = value;
		}
	}

	internal virtual Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button20 = value;
		}
	}

	internal virtual Button Button41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button41 = value;
		}
	}

	internal virtual Button Button42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button42 = value;
		}
	}

	internal virtual Button Button43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button43 = value;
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

	internal virtual ComboBox CBSep
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSep = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual Panel PLisL
	{
		[DebuggerNonUserCode]
		get
		{
			return _PLisL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PLisL = value;
		}
	}

	internal virtual CheckBox CHVisibleLLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleLLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleLLis != null)
			{
				_CHVisibleLLis.CheckedChanged -= CHVisibleLLis_CheckedChanged;
			}
			_CHVisibleLLis = value;
			if (_CHVisibleLLis != null)
			{
				_CHVisibleLLis.CheckedChanged += CHVisibleLLis_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBFormaLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFormaLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFormaLis = value;
		}
	}

	internal virtual Label Label64
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label64 = value;
		}
	}

	internal virtual ComboBox CBTipoLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoLis != null)
			{
				_CBTipoLis.SelectedIndexChanged -= CBTipoLis_SelectedIndexChanged;
			}
			_CBTipoLis = value;
			if (_CBTipoLis != null)
			{
				_CBTipoLis.SelectedIndexChanged += CBTipoLis_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label67
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label67 = value;
		}
	}

	internal virtual HScrollBar HSALis
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSALis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_HSALis != null)
			{
				_HSALis.Scroll -= HSALis_Scroll;
			}
			_HSALis = value;
			if (_HSALis != null)
			{
				_HSALis.Scroll += HSALis_Scroll;
			}
		}
	}

	internal virtual VScrollBar VSALis
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSALis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_VSALis != null)
			{
				_VSALis.Scroll -= VSALis_Scroll;
			}
			_VSALis = value;
			if (_VSALis != null)
			{
				_VSALis.Scroll += VSALis_Scroll;
			}
		}
	}

	internal virtual TextBox TBAltoLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAltoLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAltoLis != null)
			{
				_TBAltoLis.TextChanged -= TBAltoLis_TextChanged;
				_TBAltoLis.KeyPress -= TBAnchoLis_KeyPress;
			}
			_TBAltoLis = value;
			if (_TBAltoLis != null)
			{
				_TBAltoLis.TextChanged += TBAltoLis_TextChanged;
				_TBAltoLis.KeyPress += TBAnchoLis_KeyPress;
			}
		}
	}

	internal virtual TextBox TBAnchoLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAnchoLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAnchoLis != null)
			{
				_TBAnchoLis.TextChanged -= TBAnchoLis_TextChanged;
				_TBAnchoLis.KeyPress -= TBAnchoLis_KeyPress;
			}
			_TBAnchoLis = value;
			if (_TBAnchoLis != null)
			{
				_TBAnchoLis.TextChanged += TBAnchoLis_TextChanged;
				_TBAnchoLis.KeyPress += TBAnchoLis_KeyPress;
			}
		}
	}

	internal virtual Label Label73
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label73;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label73 = value;
		}
	}

	internal virtual Label Label74
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label74;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label74 = value;
		}
	}

	internal virtual Panel PanelH
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelH = value;
		}
	}

	internal virtual TextBox TBFY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFY = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual TextBox TBTitulo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTitulo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTitulo = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	public Menu56_FormatoListados()
	{
		FormClosing += Me_FormClosing;
		Load += ParametrizacionForRec_Load;
		Activated += ParamRec_Activated;
		__ENCList.Add(new WeakReference(this));
		iposicionx = new int[76];
		iposiciony = new int[76];
		iajustex = new byte[76];
		iajustey = new byte[76];
		isepx = new byte[76];
		itipoele = new string[76];
		inombre = new string[76];
		icontenido = new string[76];
		ifuente = new string[76];
		itipo = new string[76];
		itamano = new byte[76];
		isubrayado = new byte[76];
		ifuentec = new string[76];
		itipoc = new string[76];
		itamanoc = new byte[76];
		isubrayadoc = new byte[76];
		iposicionc = new string[76];
		icentrado = new byte[76];
		ivisible = new byte[76];
		iancho = new int[76];
		igrosor = new string[76];
		iorien = new string[76];
		iubicacion = new string[76];
		colorelemento = Color.MintCream;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu56_FormatoListados));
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.PLisR = new System.Windows.Forms.Panel();
		this._CBOrigenLD = new System.Windows.Forms.ComboBox();
		this._CBOrigenLD.SelectedIndexChanged += new System.EventHandler(this.CBOrigenLD_SelectedIndexChanged);
		this._CBUbicacionL = new System.Windows.Forms.ComboBox();
		this._CBUbicacionL.SelectedIndexChanged += new System.EventHandler(this.CBUbicacionL_SelectedIndexChanged);
		this.Label1 = new System.Windows.Forms.Label();
		this._CBSepL = new System.Windows.Forms.ComboBox();
		this._CBSepL.SelectedIndexChanged += new System.EventHandler(this.CBSepL_SelectedIndexChanged);
		this.Label3 = new System.Windows.Forms.Label();
		this._CBOrigenL = new System.Windows.Forms.ComboBox();
		this._CBOrigenL.SelectedIndexChanged += new System.EventHandler(this.CBOrigenL_SelectedIndexChanged);
		this._CHSubrayadoRLisB = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoRLisB.CheckedChanged += new System.EventHandler(this.CHSubrayadoRLisB_CheckedChanged);
		this._CHVisibleRLisB = new System.Windows.Forms.CheckBox();
		this._CHVisibleRLisB.CheckedChanged += new System.EventHandler(this.CHVisibleRLisB_CheckedChanged);
		this._CBTipoRLisB = new System.Windows.Forms.ComboBox();
		this._CBTipoRLisB.SelectedIndexChanged += new System.EventHandler(this.CBTipoRLisB_SelectedIndexChanged);
		this._CBTamanoRLisB = new System.Windows.Forms.ComboBox();
		this._CBTamanoRLisB.SelectedIndexChanged += new System.EventHandler(this.CBTamanoRLisB_SelectedIndexChanged);
		this.Label4 = new System.Windows.Forms.Label();
		this._CBFuenteRLisB = new System.Windows.Forms.ComboBox();
		this._CBFuenteRLisB.SelectedIndexChanged += new System.EventHandler(this.CBFuenteRLisB_SelectedIndexChanged);
		this.Label6 = new System.Windows.Forms.Label();
		this._CHSubrayadoRLisA = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoRLisA.CheckedChanged += new System.EventHandler(this.CHSubrayadoRLisA_CheckedChanged);
		this.Label7 = new System.Windows.Forms.Label();
		this._CBYRLis = new System.Windows.Forms.ComboBox();
		this._CBYRLis.SelectedIndexChanged += new System.EventHandler(this.CBYRLis_SelectedIndexChanged);
		this._CBXRLis = new System.Windows.Forms.ComboBox();
		this._CBXRLis.SelectedIndexChanged += new System.EventHandler(this.CBXRLis_SelectedIndexChanged);
		this.Label12 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.TBYRLis = new System.Windows.Forms.TextBox();
		this._CHVisibleRLisA = new System.Windows.Forms.CheckBox();
		this._CHVisibleRLisA.CheckedChanged += new System.EventHandler(this.CHVisibleRLisA_CheckedChanged);
		this._TBContenidoRLis = new System.Windows.Forms.TextBox();
		this._TBContenidoRLis.TextChanged += new System.EventHandler(this.TBContenidoRLis_TextChanged);
		this.TBXRLis = new System.Windows.Forms.TextBox();
		this._CBTipoRLisA = new System.Windows.Forms.ComboBox();
		this._CBTipoRLisA.SelectedIndexChanged += new System.EventHandler(this.CBTipoRLisA_SelectedIndexChanged);
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this._CBTamanoRLisA = new System.Windows.Forms.ComboBox();
		this._CBTamanoRLisA.SelectedIndexChanged += new System.EventHandler(this.CBTamanoRLisA_SelectedIndexChanged);
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this._CBFuenteRLisA = new System.Windows.Forms.ComboBox();
		this._CBFuenteRLisA.SelectedIndexChanged += new System.EventHandler(this.CBFuenteRLisA_SelectedIndexChanged);
		this.Label24 = new System.Windows.Forms.Label();
		this._PanelLis = new System.Windows.Forms.Panel();
		this._PanelLis.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._PanelLis.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelLis_DragOver);
		this.PanelH = new System.Windows.Forms.Panel();
		this._Button21 = new System.Windows.Forms.Button();
		this._Button21.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button22 = new System.Windows.Forms.Button();
		this._Button22.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button23 = new System.Windows.Forms.Button();
		this._Button23.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button24 = new System.Windows.Forms.Button();
		this._Button24.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button25 = new System.Windows.Forms.Button();
		this._Button25.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button26 = new System.Windows.Forms.Button();
		this._Button26.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button27 = new System.Windows.Forms.Button();
		this._Button27.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button28 = new System.Windows.Forms.Button();
		this._Button28.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button29 = new System.Windows.Forms.Button();
		this._Button29.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button30 = new System.Windows.Forms.Button();
		this._Button30.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button31 = new System.Windows.Forms.Button();
		this._Button31.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button32 = new System.Windows.Forms.Button();
		this._Button32.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button33 = new System.Windows.Forms.Button();
		this._Button33.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button34 = new System.Windows.Forms.Button();
		this._Button34.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button35 = new System.Windows.Forms.Button();
		this._Button35.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button36 = new System.Windows.Forms.Button();
		this._Button36.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button37 = new System.Windows.Forms.Button();
		this._Button37.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button38 = new System.Windows.Forms.Button();
		this._Button38.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button39 = new System.Windows.Forms.Button();
		this._Button39.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button40 = new System.Windows.Forms.Button();
		this._Button40.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.PLisL = new System.Windows.Forms.Panel();
		this._CHVisibleLLis = new System.Windows.Forms.CheckBox();
		this._CHVisibleLLis.CheckedChanged += new System.EventHandler(this.CHVisibleLLis_CheckedChanged);
		this.TBFormaLis = new System.Windows.Forms.TextBox();
		this.Label64 = new System.Windows.Forms.Label();
		this._CBTipoLis = new System.Windows.Forms.ComboBox();
		this._CBTipoLis.SelectedIndexChanged += new System.EventHandler(this.CBTipoLis_SelectedIndexChanged);
		this.Label67 = new System.Windows.Forms.Label();
		this._HSALis = new System.Windows.Forms.HScrollBar();
		this._HSALis.Scroll += new System.Windows.Forms.ScrollEventHandler(this.HSALis_Scroll);
		this._VSALis = new System.Windows.Forms.VScrollBar();
		this._VSALis.Scroll += new System.Windows.Forms.ScrollEventHandler(this.VSALis_Scroll);
		this._TBAltoLis = new System.Windows.Forms.TextBox();
		this._TBAltoLis.TextChanged += new System.EventHandler(this.TBAltoLis_TextChanged);
		this._TBAltoLis.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAnchoLis_KeyPress);
		this._TBAnchoLis = new System.Windows.Forms.TextBox();
		this._TBAnchoLis.TextChanged += new System.EventHandler(this.TBAnchoLis_TextChanged);
		this._TBAnchoLis.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAnchoLis_KeyPress);
		this.Label73 = new System.Windows.Forms.Label();
		this.Label74 = new System.Windows.Forms.Label();
		this.GBL = new System.Windows.Forms.GroupBox();
		this.TBFY = new System.Windows.Forms.TextBox();
		this.Label43 = new System.Windows.Forms.Label();
		this.CBSep = new System.Windows.Forms.ComboBox();
		this.Label42 = new System.Windows.Forms.Label();
		this.TBHTL = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.LEstadoInst = new System.Windows.Forms.Label();
		this._CHNoVisiblesL = new System.Windows.Forms.CheckBox();
		this._CHNoVisiblesL.CheckedChanged += new System.EventHandler(this.CHNoVisiblesL_CheckedChanged);
		this.LPropiedadesL = new System.Windows.Forms.Label();
		this.PLisB = new System.Windows.Forms.Panel();
		this._CHSubrayadoBLis = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoBLis.CheckedChanged += new System.EventHandler(this.CHSubrayadoBLis_CheckedChanged);
		this.Label13 = new System.Windows.Forms.Label();
		this._CBYBLis = new System.Windows.Forms.ComboBox();
		this._CBYBLis.SelectedIndexChanged += new System.EventHandler(this.CBYBLis_SelectedIndexChanged);
		this._CBXBLis = new System.Windows.Forms.ComboBox();
		this._CBXBLis.SelectedIndexChanged += new System.EventHandler(this.CBXBLis_SelectedIndexChanged);
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBYBLis = new System.Windows.Forms.TextBox();
		this._CHVisibleBLis = new System.Windows.Forms.CheckBox();
		this._CHVisibleBLis.CheckedChanged += new System.EventHandler(this.CHVisibleBLis_CheckedChanged);
		this._CHCentradoBLis = new System.Windows.Forms.CheckBox();
		this._CHCentradoBLis.CheckedChanged += new System.EventHandler(this.CHCentradoBLis_CheckedChanged);
		this._TBContenidoBLis = new System.Windows.Forms.TextBox();
		this._TBContenidoBLis.TextChanged += new System.EventHandler(this.TBContenidoBLis_TextChanged);
		this.TBXBLis = new System.Windows.Forms.TextBox();
		this._CBTipoBLis = new System.Windows.Forms.ComboBox();
		this._CBTipoBLis.SelectedIndexChanged += new System.EventHandler(this.CBTipoBLis_SelectedIndexChanged);
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this._CBTamanoBLis = new System.Windows.Forms.ComboBox();
		this._CBTamanoBLis.SelectedIndexChanged += new System.EventHandler(this.CBTamanoBLis_SelectedIndexChanged);
		this.Label50 = new System.Windows.Forms.Label();
		this.Label51 = new System.Windows.Forms.Label();
		this._CBFuenteBLis = new System.Windows.Forms.ComboBox();
		this._CBFuenteBLis.SelectedIndexChanged += new System.EventHandler(this.CBFuenteBLis_SelectedIndexChanged);
		this.Label52 = new System.Windows.Forms.Label();
		this._BCancelarL = new System.Windows.Forms.Button();
		this._BCancelarL.Click += new System.EventHandler(this.BCancelarL_Click);
		this._BModificarL = new System.Windows.Forms.Button();
		this._BModificarL.Click += new System.EventHandler(this.BModificarL_Click);
		this._BAceptarL = new System.Windows.Forms.Button();
		this._BAceptarL.Click += new System.EventHandler(this.BAceptarL_Click);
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
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.ComboBox3 = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.ComboBox4 = new System.Windows.Forms.ComboBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.ComboBox5 = new System.Windows.Forms.ComboBox();
		this.ComboBox6 = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.ComboBox7 = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.ComboBox8 = new System.Windows.Forms.ComboBox();
		this.ComboBox9 = new System.Windows.Forms.ComboBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.CheckBox4 = new System.Windows.Forms.CheckBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.ComboBox10 = new System.Windows.Forms.ComboBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.ComboBox11 = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.ComboBox12 = new System.Windows.Forms.ComboBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.CheckBox5 = new System.Windows.Forms.CheckBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.CheckBox6 = new System.Windows.Forms.CheckBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.ComboBox13 = new System.Windows.Forms.ComboBox();
		this.ComboBox14 = new System.Windows.Forms.ComboBox();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this.CheckBox7 = new System.Windows.Forms.CheckBox();
		this.CheckBox8 = new System.Windows.Forms.CheckBox();
		this.TextBox6 = new System.Windows.Forms.TextBox();
		this.TextBox7 = new System.Windows.Forms.TextBox();
		this.ComboBox15 = new System.Windows.Forms.ComboBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.ComboBox16 = new System.Windows.Forms.ComboBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label40 = new System.Windows.Forms.Label();
		this.ComboBox17 = new System.Windows.Forms.ComboBox();
		this.Label41 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button13 = new System.Windows.Forms.Button();
		this.Button14 = new System.Windows.Forms.Button();
		this.Button15 = new System.Windows.Forms.Button();
		this.Button16 = new System.Windows.Forms.Button();
		this.Button17 = new System.Windows.Forms.Button();
		this.Button18 = new System.Windows.Forms.Button();
		this.Button19 = new System.Windows.Forms.Button();
		this.Button20 = new System.Windows.Forms.Button();
		this.Button41 = new System.Windows.Forms.Button();
		this.Button42 = new System.Windows.Forms.Button();
		this.Button43 = new System.Windows.Forms.Button();
		this.TBTitulo = new System.Windows.Forms.TextBox();
		this.Label44 = new System.Windows.Forms.Label();
		this.MSPrincipal.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.PLisR.SuspendLayout();
		this._PanelLis.SuspendLayout();
		this.PLisL.SuspendLayout();
		this.GBL.SuspendLayout();
		this.PLisB.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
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
		this._TSMIListados.Enabled = false;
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
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.PLisR);
		this.GroupBox2.Controls.Add(this._PanelLis);
		this.GroupBox2.Controls.Add(this.PLisL);
		this.GroupBox2.Controls.Add(this.GBL);
		this.GroupBox2.Controls.Add(this.LEstadoInst);
		this.GroupBox2.Controls.Add(this._CHNoVisiblesL);
		this.GroupBox2.Controls.Add(this.LPropiedadesL);
		this.GroupBox2.Controls.Add(this.PLisB);
		this.GroupBox2.Controls.Add(this._BCancelarL);
		this.GroupBox2.Controls.Add(this._BModificarL);
		this.GroupBox2.Controls.Add(this._BAceptarL);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(26, 74);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(956, 285);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 117;
		this.GroupBox2.TabStop = false;
		this.PLisR.BackColor = System.Drawing.Color.Transparent;
		this.PLisR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PLisR.Controls.Add(this._CBOrigenLD);
		this.PLisR.Controls.Add(this._CBUbicacionL);
		this.PLisR.Controls.Add(this.Label1);
		this.PLisR.Controls.Add(this._CBSepL);
		this.PLisR.Controls.Add(this.Label3);
		this.PLisR.Controls.Add(this._CBOrigenL);
		this.PLisR.Controls.Add(this._CHSubrayadoRLisB);
		this.PLisR.Controls.Add(this._CHVisibleRLisB);
		this.PLisR.Controls.Add(this._CBTipoRLisB);
		this.PLisR.Controls.Add(this._CBTamanoRLisB);
		this.PLisR.Controls.Add(this.Label4);
		this.PLisR.Controls.Add(this._CBFuenteRLisB);
		this.PLisR.Controls.Add(this.Label6);
		this.PLisR.Controls.Add(this._CHSubrayadoRLisA);
		this.PLisR.Controls.Add(this.Label7);
		this.PLisR.Controls.Add(this._CBYRLis);
		this.PLisR.Controls.Add(this._CBXRLis);
		this.PLisR.Controls.Add(this.Label12);
		this.PLisR.Controls.Add(this.Label18);
		this.PLisR.Controls.Add(this.TBYRLis);
		this.PLisR.Controls.Add(this._CHVisibleRLisA);
		this.PLisR.Controls.Add(this._TBContenidoRLis);
		this.PLisR.Controls.Add(this.TBXRLis);
		this.PLisR.Controls.Add(this._CBTipoRLisA);
		this.PLisR.Controls.Add(this.Label19);
		this.PLisR.Controls.Add(this.Label20);
		this.PLisR.Controls.Add(this._CBTamanoRLisA);
		this.PLisR.Controls.Add(this.Label21);
		this.PLisR.Controls.Add(this.Label22);
		this.PLisR.Controls.Add(this._CBFuenteRLisA);
		this.PLisR.Controls.Add(this.Label24);
		this.PLisR.Enabled = false;
		System.Windows.Forms.Panel pLisR = this.PLisR;
		location = new System.Drawing.Point(248, 42);
		pLisR.Location = location;
		this.PLisR.Name = "PLisR";
		System.Windows.Forms.Panel pLisR2 = this.PLisR;
		size = new System.Drawing.Size(339, 176);
		pLisR2.Size = size;
		this.PLisR.TabIndex = 124;
		this.PLisR.Visible = false;
		this._CBOrigenLD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigenLD.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigenLD.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBOrigenLD = this._CBOrigenLD;
		location = new System.Drawing.Point(79, 32);
		cBOrigenLD.Location = location;
		this._CBOrigenLD.Name = "CBOrigenLD";
		System.Windows.Forms.ComboBox cBOrigenLD2 = this._CBOrigenLD;
		size = new System.Drawing.Size(118, 21);
		cBOrigenLD2.Size = size;
		this._CBOrigenLD.TabIndex = 107;
		this._CBOrigenLD.Visible = false;
		this._CBUbicacionL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBUbicacionL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBUbicacionL.FormattingEnabled = true;
		this._CBUbicacionL.Items.AddRange(new object[3] { "", "Abajo", "Al lado" });
		System.Windows.Forms.ComboBox cBUbicacionL = this._CBUbicacionL;
		location = new System.Drawing.Point(80, 148);
		cBUbicacionL.Location = location;
		this._CBUbicacionL.Name = "CBUbicacionL";
		System.Windows.Forms.ComboBox cBUbicacionL2 = this._CBUbicacionL;
		size = new System.Drawing.Size(94, 21);
		cBUbicacionL2.Size = size;
		this._CBUbicacionL.TabIndex = 106;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(9, 151);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label1.TabIndex = 105;
		this.Label1.Text = "Ubicación";
		this._CBSepL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSepL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBSepL.FormattingEnabled = true;
		this._CBSepL.Items.AddRange(new object[17]
		{
			"", "0", "1", "2", "3", "4", "5", "6", "7", "8",
			"9", "10", "11", "12", "13", "14", "15"
		});
		System.Windows.Forms.ComboBox cBSepL = this._CBSepL;
		location = new System.Drawing.Point(272, 148);
		cBSepL.Location = location;
		this._CBSepL.Name = "CBSepL";
		System.Windows.Forms.ComboBox cBSepL2 = this._CBSepL;
		size = new System.Drawing.Size(52, 21);
		cBSepL2.Size = size;
		this._CBSepL.TabIndex = 104;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(198, 151);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(71, 13);
		label4.Size = size;
		this.Label3.TabIndex = 103;
		this.Label3.Text = "Separación";
		this._CBOrigenL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigenL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigenL.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBOrigenL = this._CBOrigenL;
		location = new System.Drawing.Point(79, 32);
		cBOrigenL.Location = location;
		this._CBOrigenL.Name = "CBOrigenL";
		System.Windows.Forms.ComboBox cBOrigenL2 = this._CBOrigenL;
		size = new System.Drawing.Size(118, 21);
		cBOrigenL2.Size = size;
		this._CBOrigenL.TabIndex = 102;
		this._CHSubrayadoRLisB.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoRLisB = this._CHSubrayadoRLisB;
		location = new System.Drawing.Point(176, 129);
		cHSubrayadoRLisB.Location = location;
		this._CHSubrayadoRLisB.Name = "CHSubrayadoRLisB";
		System.Windows.Forms.CheckBox cHSubrayadoRLisB2 = this._CHSubrayadoRLisB;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoRLisB2.Size = size;
		this._CHSubrayadoRLisB.TabIndex = 101;
		this._CHSubrayadoRLisB.Text = "subrayado";
		this._CHSubrayadoRLisB.UseVisualStyleBackColor = true;
		this._CHVisibleRLisB.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleRLisB = this._CHVisibleRLisB;
		location = new System.Drawing.Point(269, 129);
		cHVisibleRLisB.Location = location;
		this._CHVisibleRLisB.Name = "CHVisibleRLisB";
		System.Windows.Forms.CheckBox cHVisibleRLisB2 = this._CHVisibleRLisB;
		size = new System.Drawing.Size(62, 17);
		cHVisibleRLisB2.Size = size;
		this._CHVisibleRLisB.TabIndex = 100;
		this._CHVisibleRLisB.Text = "visible";
		this._CHVisibleRLisB.UseVisualStyleBackColor = true;
		this._CBTipoRLisB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoRLisB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoRLisB.FormattingEnabled = true;
		this._CBTipoRLisB.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoRLisB = this._CBTipoRLisB;
		location = new System.Drawing.Point(180, 105);
		cBTipoRLisB.Location = location;
		this._CBTipoRLisB.Name = "CBTipoRLisB";
		System.Windows.Forms.ComboBox cBTipoRLisB2 = this._CBTipoRLisB;
		size = new System.Drawing.Size(85, 21);
		cBTipoRLisB2.Size = size;
		this._CBTipoRLisB.TabIndex = 98;
		this._CBTamanoRLisB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoRLisB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoRLisB.FormattingEnabled = true;
		this._CBTamanoRLisB.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoRLisB = this._CBTamanoRLisB;
		location = new System.Drawing.Point(272, 105);
		cBTamanoRLisB.Location = location;
		this._CBTamanoRLisB.Name = "CBTamanoRLisB";
		System.Windows.Forms.ComboBox cBTamanoRLisB2 = this._CBTamanoRLisB;
		size = new System.Drawing.Size(52, 21);
		cBTamanoRLisB2.Size = size;
		this._CBTamanoRLisB.TabIndex = 97;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(7, 88);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(70, 13);
		label6.Size = size;
		this.Label4.TabIndex = 96;
		this.Label4.Text = "Contenido:";
		this._CBFuenteRLisB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteRLisB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteRLisB.FormattingEnabled = true;
		this._CBFuenteRLisB.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteRLisB = this._CBFuenteRLisB;
		location = new System.Drawing.Point(80, 105);
		cBFuenteRLisB.Location = location;
		this._CBFuenteRLisB.Name = "CBFuenteRLisB";
		System.Windows.Forms.ComboBox cBFuenteRLisB2 = this._CBFuenteRLisB;
		size = new System.Drawing.Size(94, 21);
		cBFuenteRLisB2.Size = size;
		this._CBFuenteRLisB.TabIndex = 95;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(9, 108);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(45, 13);
		label8.Size = size;
		this.Label6.TabIndex = 94;
		this.Label6.Text = "Fuente";
		this._CHSubrayadoRLisA.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoRLisA = this._CHSubrayadoRLisA;
		location = new System.Drawing.Point(175, 81);
		cHSubrayadoRLisA.Location = location;
		this._CHSubrayadoRLisA.Name = "CHSubrayadoRLisA";
		System.Windows.Forms.CheckBox cHSubrayadoRLisA2 = this._CHSubrayadoRLisA;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoRLisA2.Size = size;
		this._CHSubrayadoRLisA.TabIndex = 93;
		this._CHSubrayadoRLisA.Text = "subrayado";
		this._CHSubrayadoRLisA.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(172, 10);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label7.TabIndex = 92;
		this.Label7.Text = "Ajuste";
		this._CBYRLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYRLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYRLis.FormattingEnabled = true;
		this._CBYRLis.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYRLis = this._CBYRLis;
		location = new System.Drawing.Point(287, 7);
		cBYRLis.Location = location;
		this._CBYRLis.Name = "CBYRLis";
		System.Windows.Forms.ComboBox cBYRLis2 = this._CBYRLis;
		size = new System.Drawing.Size(36, 21);
		cBYRLis2.Size = size;
		this._CBYRLis.TabIndex = 91;
		this._CBXRLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXRLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXRLis.FormattingEnabled = true;
		this._CBXRLis.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXRLis = this._CBXRLis;
		location = new System.Drawing.Point(233, 7);
		cBXRLis.Location = location;
		this._CBXRLis.Name = "CBXRLis";
		System.Windows.Forms.ComboBox cBXRLis2 = this._CBXRLis;
		size = new System.Drawing.Size(36, 21);
		cBXRLis2.Size = size;
		this._CBXRLis.TabIndex = 90;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(121, 10);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(14, 13);
		label12.Size = size;
		this.Label12.TabIndex = 89;
		this.Label12.Text = "Y";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label18;
		location = new System.Drawing.Point(76, 10);
		label13.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label14 = this.Label18;
		size = new System.Drawing.Size(15, 13);
		label14.Size = size;
		this.Label18.TabIndex = 88;
		this.Label18.Text = "X";
		this.TBYRLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYRLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYRLis = this.TBYRLis;
		location = new System.Drawing.Point(136, 7);
		tBYRLis.Location = location;
		this.TBYRLis.MaxLength = 2;
		this.TBYRLis.Name = "TBYRLis";
		this.TBYRLis.ReadOnly = true;
		System.Windows.Forms.TextBox tBYRLis2 = this.TBYRLis;
		size = new System.Drawing.Size(25, 21);
		tBYRLis2.Size = size;
		this.TBYRLis.TabIndex = 87;
		this.TBYRLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleRLisA.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleRLisA = this._CHVisibleRLisA;
		location = new System.Drawing.Point(268, 81);
		cHVisibleRLisA.Location = location;
		this._CHVisibleRLisA.Name = "CHVisibleRLisA";
		System.Windows.Forms.CheckBox cHVisibleRLisA2 = this._CHVisibleRLisA;
		size = new System.Drawing.Size(62, 17);
		cHVisibleRLisA2.Size = size;
		this._CHVisibleRLisA.TabIndex = 86;
		this._CHVisibleRLisA.Text = "visible";
		this._CHVisibleRLisA.UseVisualStyleBackColor = true;
		this._TBContenidoRLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoRLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoRLis = this._TBContenidoRLis;
		location = new System.Drawing.Point(202, 32);
		tBContenidoRLis.Location = location;
		this._TBContenidoRLis.MaxLength = 50;
		this._TBContenidoRLis.Name = "TBContenidoRLis";
		System.Windows.Forms.TextBox tBContenidoRLis2 = this._TBContenidoRLis;
		size = new System.Drawing.Size(122, 21);
		tBContenidoRLis2.Size = size;
		this._TBContenidoRLis.TabIndex = 84;
		this.TBXRLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXRLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXRLis = this.TBXRLis;
		location = new System.Drawing.Point(92, 7);
		tBXRLis.Location = location;
		this.TBXRLis.MaxLength = 2;
		this.TBXRLis.Name = "TBXRLis";
		this.TBXRLis.ReadOnly = true;
		System.Windows.Forms.TextBox tBXRLis2 = this.TBXRLis;
		size = new System.Drawing.Size(25, 21);
		tBXRLis2.Size = size;
		this.TBXRLis.TabIndex = 83;
		this.TBXRLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoRLisA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoRLisA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoRLisA.FormattingEnabled = true;
		this._CBTipoRLisA.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoRLisA = this._CBTipoRLisA;
		location = new System.Drawing.Point(179, 57);
		cBTipoRLisA.Location = location;
		this._CBTipoRLisA.Name = "CBTipoRLisA";
		System.Windows.Forms.ComboBox cBTipoRLisA2 = this._CBTipoRLisA;
		size = new System.Drawing.Size(85, 21);
		cBTipoRLisA2.Size = size;
		this._CBTipoRLisA.TabIndex = 82;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label19;
		location = new System.Drawing.Point(272, 10);
		label15.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label16 = this.Label19;
		size = new System.Drawing.Size(14, 13);
		label16.Size = size;
		this.Label19.TabIndex = 77;
		this.Label19.Text = "Y";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label20;
		location = new System.Drawing.Point(216, 10);
		label17.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label18 = this.Label20;
		size = new System.Drawing.Size(15, 13);
		label18.Size = size;
		this.Label20.TabIndex = 76;
		this.Label20.Text = "X";
		this._CBTamanoRLisA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoRLisA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoRLisA.FormattingEnabled = true;
		this._CBTamanoRLisA.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoRLisA = this._CBTamanoRLisA;
		location = new System.Drawing.Point(271, 57);
		cBTamanoRLisA.Location = location;
		this._CBTamanoRLisA.Name = "CBTamanoRLisA";
		System.Windows.Forms.ComboBox cBTamanoRLisA2 = this._CBTamanoRLisA;
		size = new System.Drawing.Size(52, 21);
		cBTamanoRLisA2.Size = size;
		this._CBTamanoRLisA.TabIndex = 73;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label21;
		location = new System.Drawing.Point(8, 35);
		label19.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label20 = this.Label21;
		size = new System.Drawing.Size(45, 13);
		label20.Size = size;
		this.Label21.TabIndex = 72;
		this.Label21.Text = "Origen";
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label22;
		location = new System.Drawing.Point(8, 10);
		label21.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label22 = this.Label22;
		size = new System.Drawing.Size(53, 13);
		label22.Size = size;
		this.Label22.TabIndex = 71;
		this.Label22.Text = "Posición";
		this._CBFuenteRLisA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteRLisA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteRLisA.FormattingEnabled = true;
		this._CBFuenteRLisA.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteRLisA = this._CBFuenteRLisA;
		location = new System.Drawing.Point(79, 57);
		cBFuenteRLisA.Location = location;
		this._CBFuenteRLisA.Name = "CBFuenteRLisA";
		System.Windows.Forms.ComboBox cBFuenteRLisA2 = this._CBFuenteRLisA;
		size = new System.Drawing.Size(94, 21);
		cBFuenteRLisA2.Size = size;
		this._CBFuenteRLisA.TabIndex = 5;
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label24;
		location = new System.Drawing.Point(8, 60);
		label23.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label24 = this.Label24;
		size = new System.Drawing.Size(45, 13);
		label24.Size = size;
		this.Label24.TabIndex = 4;
		this.Label24.Text = "Fuente";
		this._PanelLis.AllowDrop = true;
		this._PanelLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelLis.Controls.Add(this.PanelH);
		this._PanelLis.Controls.Add(this._Button21);
		this._PanelLis.Controls.Add(this._Button22);
		this._PanelLis.Controls.Add(this._Button23);
		this._PanelLis.Controls.Add(this._Button24);
		this._PanelLis.Controls.Add(this._Button25);
		this._PanelLis.Controls.Add(this._Button26);
		this._PanelLis.Controls.Add(this._Button27);
		this._PanelLis.Controls.Add(this._Button28);
		this._PanelLis.Controls.Add(this._Button29);
		this._PanelLis.Controls.Add(this._Button30);
		this._PanelLis.Controls.Add(this._Button31);
		this._PanelLis.Controls.Add(this._Button32);
		this._PanelLis.Controls.Add(this._Button33);
		this._PanelLis.Controls.Add(this._Button34);
		this._PanelLis.Controls.Add(this._Button35);
		this._PanelLis.Controls.Add(this._Button36);
		this._PanelLis.Controls.Add(this._Button37);
		this._PanelLis.Controls.Add(this._Button38);
		this._PanelLis.Controls.Add(this._Button39);
		this._PanelLis.Controls.Add(this._Button40);
		System.Windows.Forms.Panel panelLis = this._PanelLis;
		location = new System.Drawing.Point(23, 25);
		panelLis.Location = location;
		this._PanelLis.Name = "PanelLis";
		System.Windows.Forms.Panel panelLis2 = this._PanelLis;
		size = new System.Drawing.Size(551, 173);
		panelLis2.Size = size;
		this._PanelLis.TabIndex = 24;
		this.PanelH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Panel panelH = this.PanelH;
		location = new System.Drawing.Point(-1, 57);
		panelH.Location = location;
		this.PanelH.Name = "PanelH";
		System.Windows.Forms.Panel panelH2 = this.PanelH;
		size = new System.Drawing.Size(551, 1);
		panelH2.Size = size;
		this.PanelH.TabIndex = 46;
		this._Button21.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button21.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button21;
		location = new System.Drawing.Point(-1, 155);
		button.Location = location;
		this._Button21.Name = "Button21";
		System.Windows.Forms.Button button2 = this._Button21;
		size = new System.Drawing.Size(55, 19);
		button2.Size = size;
		this._Button21.TabIndex = 44;
		this._Button21.Text = "Elemento 21";
		this._Button21.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button21.UseVisualStyleBackColor = true;
		this._Button21.Visible = false;
		this._Button22.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button22.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button22;
		location = new System.Drawing.Point(110, 155);
		button3.Location = location;
		this._Button22.Name = "Button22";
		System.Windows.Forms.Button button4 = this._Button22;
		size = new System.Drawing.Size(55, 19);
		button4.Size = size;
		this._Button22.TabIndex = 43;
		this._Button22.Text = "Elemento 22";
		this._Button22.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button22.UseVisualStyleBackColor = true;
		this._Button22.Visible = false;
		this._Button23.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button23.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button23;
		location = new System.Drawing.Point(110, -1);
		button5.Location = location;
		this._Button23.Name = "Button23";
		System.Windows.Forms.Button button6 = this._Button23;
		size = new System.Drawing.Size(55, 19);
		button6.Size = size;
		this._Button23.TabIndex = 42;
		this._Button23.Text = "Elemento23";
		this._Button23.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button23.UseVisualStyleBackColor = true;
		this._Button23.Visible = false;
		this._Button24.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button24.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button24;
		location = new System.Drawing.Point(110, 15);
		button7.Location = location;
		this._Button24.Name = "Button24";
		System.Windows.Forms.Button button8 = this._Button24;
		size = new System.Drawing.Size(55, 19);
		button8.Size = size;
		this._Button24.TabIndex = 41;
		this._Button24.Text = "Elemento 24";
		this._Button24.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button24.UseVisualStyleBackColor = true;
		this._Button24.Visible = false;
		this._Button25.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button25.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button25;
		location = new System.Drawing.Point(110, 32);
		button9.Location = location;
		this._Button25.Name = "Button25";
		System.Windows.Forms.Button button10 = this._Button25;
		size = new System.Drawing.Size(55, 19);
		button10.Size = size;
		this._Button25.TabIndex = 40;
		this._Button25.Text = "Elemento 25";
		this._Button25.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button25.UseVisualStyleBackColor = true;
		this._Button25.Visible = false;
		this._Button26.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button26.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button26;
		location = new System.Drawing.Point(110, 50);
		button11.Location = location;
		this._Button26.Name = "Button26";
		System.Windows.Forms.Button button12 = this._Button26;
		size = new System.Drawing.Size(55, 19);
		button12.Size = size;
		this._Button26.TabIndex = 39;
		this._Button26.Text = "Elemento 26";
		this._Button26.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button26.UseVisualStyleBackColor = true;
		this._Button26.Visible = false;
		this._Button27.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button27.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button27;
		location = new System.Drawing.Point(110, 65);
		button13.Location = location;
		this._Button27.Name = "Button27";
		System.Windows.Forms.Button button14 = this._Button27;
		size = new System.Drawing.Size(55, 19);
		button14.Size = size;
		this._Button27.TabIndex = 38;
		this._Button27.Text = "Elemento 27";
		this._Button27.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button27.UseVisualStyleBackColor = true;
		this._Button27.Visible = false;
		this._Button28.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button28.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button28;
		location = new System.Drawing.Point(110, 83);
		button15.Location = location;
		this._Button28.Name = "Button28";
		System.Windows.Forms.Button button16 = this._Button28;
		size = new System.Drawing.Size(55, 19);
		button16.Size = size;
		this._Button28.TabIndex = 37;
		this._Button28.Text = "Elemento 28";
		this._Button28.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button28.UseVisualStyleBackColor = true;
		this._Button28.Visible = false;
		this._Button29.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button29.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button29;
		location = new System.Drawing.Point(110, 119);
		button17.Location = location;
		this._Button29.Name = "Button29";
		System.Windows.Forms.Button button18 = this._Button29;
		size = new System.Drawing.Size(55, 19);
		button18.Size = size;
		this._Button29.TabIndex = 35;
		this._Button29.Text = "Elemento 29";
		this._Button29.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button29.UseVisualStyleBackColor = true;
		this._Button29.Visible = false;
		this._Button30.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button30.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button30;
		location = new System.Drawing.Point(110, 101);
		button19.Location = location;
		this._Button30.Name = "Button30";
		System.Windows.Forms.Button button20 = this._Button30;
		size = new System.Drawing.Size(55, 19);
		button20.Size = size;
		this._Button30.TabIndex = 36;
		this._Button30.Text = "Elemento 30";
		this._Button30.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button30.UseVisualStyleBackColor = true;
		this._Button30.Visible = false;
		this._Button31.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button31.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button31.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button31;
		location = new System.Drawing.Point(110, 136);
		button21.Location = location;
		this._Button31.Name = "Button31";
		System.Windows.Forms.Button button22 = this._Button31;
		size = new System.Drawing.Size(55, 19);
		button22.Size = size;
		this._Button31.TabIndex = 34;
		this._Button31.Text = "Elemento 31";
		this._Button31.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button31.UseVisualStyleBackColor = true;
		this._Button31.Visible = false;
		this._Button32.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button32.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button32;
		location = new System.Drawing.Point(-1, 137);
		button23.Location = location;
		this._Button32.Name = "Button32";
		System.Windows.Forms.Button button24 = this._Button32;
		size = new System.Drawing.Size(55, 19);
		button24.Size = size;
		this._Button32.TabIndex = 33;
		this._Button32.Text = "Elemento 32";
		this._Button32.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button32.UseVisualStyleBackColor = true;
		this._Button32.Visible = false;
		this._Button33.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button33.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this._Button33;
		location = new System.Drawing.Point(-1, 119);
		button25.Location = location;
		this._Button33.Name = "Button33";
		System.Windows.Forms.Button button26 = this._Button33;
		size = new System.Drawing.Size(55, 19);
		button26.Size = size;
		this._Button33.TabIndex = 32;
		this._Button33.Text = "Elemento 33";
		this._Button33.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button33.UseVisualStyleBackColor = true;
		this._Button33.Visible = false;
		this._Button34.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button34.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this._Button34;
		location = new System.Drawing.Point(-1, 101);
		button27.Location = location;
		this._Button34.Name = "Button34";
		System.Windows.Forms.Button button28 = this._Button34;
		size = new System.Drawing.Size(55, 19);
		button28.Size = size;
		this._Button34.TabIndex = 31;
		this._Button34.Text = "Elemento 34";
		this._Button34.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button34.UseVisualStyleBackColor = true;
		this._Button34.Visible = false;
		this._Button35.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button35.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button35;
		location = new System.Drawing.Point(-1, 83);
		button29.Location = location;
		this._Button35.Name = "Button35";
		System.Windows.Forms.Button button30 = this._Button35;
		size = new System.Drawing.Size(55, 19);
		button30.Size = size;
		this._Button35.TabIndex = 30;
		this._Button35.Text = "Elemento 35";
		this._Button35.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button35.UseVisualStyleBackColor = true;
		this._Button35.Visible = false;
		this._Button36.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button36.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button36;
		location = new System.Drawing.Point(-1, 65);
		button31.Location = location;
		this._Button36.Name = "Button36";
		System.Windows.Forms.Button button32 = this._Button36;
		size = new System.Drawing.Size(55, 19);
		button32.Size = size;
		this._Button36.TabIndex = 29;
		this._Button36.Text = "Elemento 36";
		this._Button36.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button36.UseVisualStyleBackColor = true;
		this._Button36.Visible = false;
		this._Button37.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button37.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button37;
		location = new System.Drawing.Point(-1, 49);
		button33.Location = location;
		this._Button37.Name = "Button37";
		System.Windows.Forms.Button button34 = this._Button37;
		size = new System.Drawing.Size(55, 19);
		button34.Size = size;
		this._Button37.TabIndex = 28;
		this._Button37.Text = "Elemento 37";
		this._Button37.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button37.UseVisualStyleBackColor = true;
		this._Button37.Visible = false;
		this._Button38.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button38.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this._Button38;
		location = new System.Drawing.Point(-1, 15);
		button35.Location = location;
		this._Button38.Name = "Button38";
		System.Windows.Forms.Button button36 = this._Button38;
		size = new System.Drawing.Size(55, 19);
		button36.Size = size;
		this._Button38.TabIndex = 26;
		this._Button38.Text = "Elemento 38";
		this._Button38.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button38.UseVisualStyleBackColor = true;
		this._Button38.Visible = false;
		this._Button39.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button39.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button39;
		location = new System.Drawing.Point(-1, 32);
		button37.Location = location;
		this._Button39.Name = "Button39";
		System.Windows.Forms.Button button38 = this._Button39;
		size = new System.Drawing.Size(55, 19);
		button38.Size = size;
		this._Button39.TabIndex = 27;
		this._Button39.Text = "Elemento 39";
		this._Button39.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button39.UseVisualStyleBackColor = true;
		this._Button39.Visible = false;
		this._Button40.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button40.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button40.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button40;
		location = new System.Drawing.Point(-1, -1);
		button39.Location = location;
		this._Button40.Name = "Button40";
		System.Windows.Forms.Button button40 = this._Button40;
		size = new System.Drawing.Size(55, 19);
		button40.Size = size;
		this._Button40.TabIndex = 25;
		this._Button40.Text = "Elemento 40";
		this._Button40.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button40.UseVisualStyleBackColor = true;
		this._Button40.Visible = false;
		this.PLisL.BackColor = System.Drawing.Color.Transparent;
		this.PLisL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PLisL.Controls.Add(this._CHVisibleLLis);
		this.PLisL.Controls.Add(this.TBFormaLis);
		this.PLisL.Controls.Add(this.Label64);
		this.PLisL.Controls.Add(this._CBTipoLis);
		this.PLisL.Controls.Add(this.Label67);
		this.PLisL.Controls.Add(this._HSALis);
		this.PLisL.Controls.Add(this._VSALis);
		this.PLisL.Controls.Add(this._TBAltoLis);
		this.PLisL.Controls.Add(this._TBAnchoLis);
		this.PLisL.Controls.Add(this.Label73);
		this.PLisL.Controls.Add(this.Label74);
		System.Windows.Forms.Panel pLisL = this.PLisL;
		location = new System.Drawing.Point(594, 136);
		pLisL.Location = location;
		this.PLisL.Name = "PLisL";
		System.Windows.Forms.Panel pLisL2 = this.PLisL;
		size = new System.Drawing.Size(339, 89);
		pLisL2.Size = size;
		this.PLisL.TabIndex = 128;
		this.PLisL.Visible = false;
		this._CHVisibleLLis.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleLLis = this._CHVisibleLLis;
		location = new System.Drawing.Point(267, 67);
		cHVisibleLLis.Location = location;
		this._CHVisibleLLis.Name = "CHVisibleLLis";
		System.Windows.Forms.CheckBox cHVisibleLLis2 = this._CHVisibleLLis;
		size = new System.Drawing.Size(62, 17);
		cHVisibleLLis2.Size = size;
		this._CHVisibleLLis.TabIndex = 95;
		this._CHVisibleLLis.Text = "visible";
		this._CHVisibleLLis.UseVisualStyleBackColor = true;
		this.TBFormaLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFormaLis.Enabled = false;
		this.TBFormaLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFormaLis = this.TBFormaLis;
		location = new System.Drawing.Point(67, 13);
		tBFormaLis.Location = location;
		this.TBFormaLis.MaxLength = 2;
		this.TBFormaLis.Name = "TBFormaLis";
		this.TBFormaLis.ReadOnly = true;
		System.Windows.Forms.TextBox tBFormaLis2 = this.TBFormaLis;
		size = new System.Drawing.Size(70, 21);
		tBFormaLis2.Size = size;
		this.TBFormaLis.TabIndex = 94;
		this.Label64.AutoSize = true;
		this.Label64.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label64;
		location = new System.Drawing.Point(10, 43);
		label25.Location = location;
		this.Label64.Name = "Label64";
		System.Windows.Forms.Label label26 = this.Label64;
		size = new System.Drawing.Size(31, 13);
		label26.Size = size;
		this.Label64.TabIndex = 93;
		this.Label64.Text = "Tipo";
		this._CBTipoLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoLis.FormattingEnabled = true;
		this._CBTipoLis.Items.AddRange(new object[3] { "", "Continua", "Punteada" });
		System.Windows.Forms.ComboBox cBTipoLis = this._CBTipoLis;
		location = new System.Drawing.Point(67, 40);
		cBTipoLis.Location = location;
		this._CBTipoLis.Name = "CBTipoLis";
		System.Windows.Forms.ComboBox cBTipoLis2 = this._CBTipoLis;
		size = new System.Drawing.Size(97, 21);
		cBTipoLis2.Size = size;
		this._CBTipoLis.TabIndex = 92;
		this.Label67.AutoSize = true;
		this.Label67.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label67;
		location = new System.Drawing.Point(12, 17);
		label27.Location = location;
		this.Label67.Name = "Label67";
		System.Windows.Forms.Label label28 = this.Label67;
		size = new System.Drawing.Size(43, 13);
		label28.Size = size;
		this.Label67.TabIndex = 91;
		this.Label67.Text = "Forma";
		System.Windows.Forms.HScrollBar hSALis = this._HSALis;
		location = new System.Drawing.Point(290, 43);
		hSALis.Location = location;
		this._HSALis.Maximum = 600;
		this._HSALis.Minimum = 10;
		this._HSALis.Name = "HSALis";
		System.Windows.Forms.HScrollBar hSALis2 = this._HSALis;
		size = new System.Drawing.Size(28, 16);
		hSALis2.Size = size;
		this._HSALis.SmallChange = 10;
		this._HSALis.TabIndex = 88;
		this._HSALis.Value = 50;
		this._HSALis.Visible = false;
		System.Windows.Forms.VScrollBar vSALis = this._VSALis;
		location = new System.Drawing.Point(296, 11);
		vSALis.Location = location;
		this._VSALis.Maximum = 500;
		this._VSALis.Minimum = 1;
		this._VSALis.Name = "VSALis";
		System.Windows.Forms.VScrollBar vSALis2 = this._VSALis;
		size = new System.Drawing.Size(16, 22);
		vSALis2.Size = size;
		this._VSALis.SmallChange = 10;
		this._VSALis.TabIndex = 87;
		this._VSALis.Value = 5;
		this._VSALis.Visible = false;
		this._TBAltoLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAltoLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAltoLis = this._TBAltoLis;
		location = new System.Drawing.Point(241, 12);
		tBAltoLis.Location = location;
		this._TBAltoLis.MaxLength = 3;
		this._TBAltoLis.Name = "TBAltoLis";
		System.Windows.Forms.TextBox tBAltoLis2 = this._TBAltoLis;
		size = new System.Drawing.Size(46, 21);
		tBAltoLis2.Size = size;
		this._TBAltoLis.TabIndex = 86;
		this._TBAltoLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._TBAnchoLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAnchoLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAnchoLis = this._TBAnchoLis;
		location = new System.Drawing.Point(241, 39);
		tBAnchoLis.Location = location;
		this._TBAnchoLis.MaxLength = 3;
		this._TBAnchoLis.Name = "TBAnchoLis";
		System.Windows.Forms.TextBox tBAnchoLis2 = this._TBAnchoLis;
		size = new System.Drawing.Size(46, 21);
		tBAnchoLis2.Size = size;
		this._TBAnchoLis.TabIndex = 85;
		this._TBAnchoLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label73.AutoSize = true;
		this.Label73.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label73;
		location = new System.Drawing.Point(190, 17);
		label29.Location = location;
		this.Label73.Name = "Label73";
		System.Windows.Forms.Label label30 = this.Label73;
		size = new System.Drawing.Size(29, 13);
		label30.Size = size;
		this.Label73.TabIndex = 77;
		this.Label73.Text = "Alto";
		this.Label74.AutoSize = true;
		this.Label74.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label74;
		location = new System.Drawing.Point(190, 44);
		label31.Location = location;
		this.Label74.Name = "Label74";
		System.Windows.Forms.Label label32 = this.Label74;
		size = new System.Drawing.Size(42, 13);
		label32.Size = size;
		this.Label74.TabIndex = 20;
		this.Label74.Text = "Ancho";
		this.GBL.Controls.Add(this.TBTitulo);
		this.GBL.Controls.Add(this.Label44);
		this.GBL.Controls.Add(this.TBFY);
		this.GBL.Controls.Add(this.Label43);
		this.GBL.Controls.Add(this.CBSep);
		this.GBL.Controls.Add(this.Label42);
		this.GBL.Controls.Add(this.TBHTL);
		this.GBL.Controls.Add(this.Label26);
		this.GBL.Enabled = false;
		System.Windows.Forms.GroupBox gBL = this.GBL;
		location = new System.Drawing.Point(23, 213);
		gBL.Location = location;
		this.GBL.Name = "GBL";
		System.Windows.Forms.GroupBox gBL2 = this.GBL;
		size = new System.Drawing.Size(551, 66);
		gBL2.Size = size;
		this.GBL.TabIndex = 126;
		this.GBL.TabStop = false;
		this.TBFY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFY.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFY = this.TBFY;
		location = new System.Drawing.Point(489, 37);
		tBFY.Location = location;
		this.TBFY.MaxLength = 2;
		this.TBFY.Name = "TBFY";
		System.Windows.Forms.TextBox tBFY2 = this.TBFY;
		size = new System.Drawing.Size(48, 21);
		tBFY2.Size = size;
		this.TBFY.TabIndex = 95;
		this.TBFY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label43;
		location = new System.Drawing.Point(405, 40);
		label33.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label34 = this.Label43;
		size = new System.Drawing.Size(81, 13);
		label34.Size = size;
		this.Label43.TabIndex = 94;
		this.Label43.Text = "Alto de Línea";
		this.CBSep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSep.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBSep.FormattingEnabled = true;
		this.CBSep.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBSep = this.CBSep;
		location = new System.Drawing.Point(348, 37);
		cBSep.Location = location;
		this.CBSep.Name = "CBSep";
		System.Windows.Forms.ComboBox cBSep2 = this.CBSep;
		size = new System.Drawing.Size(36, 21);
		cBSep2.Size = size;
		this.CBSep.TabIndex = 93;
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label42;
		location = new System.Drawing.Point(182, 40);
		label35.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label36 = this.Label42;
		size = new System.Drawing.Size(163, 13);
		label36.Size = size;
		this.Label42.TabIndex = 92;
		this.Label42.Text = "Separación entre Pacientes";
		this.TBHTL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHTL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHTL = this.TBHTL;
		location = new System.Drawing.Point(119, 37);
		tBHTL.Location = location;
		this.TBHTL.MaxLength = 3;
		this.TBHTL.Name = "TBHTL";
		System.Windows.Forms.TextBox tBHTL2 = this.TBHTL;
		size = new System.Drawing.Size(48, 21);
		tBHTL2.Size = size;
		this.TBHTL.TabIndex = 85;
		this.TBHTL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label26;
		location = new System.Drawing.Point(8, 40);
		label37.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label38 = this.Label26;
		size = new System.Drawing.Size(108, 13);
		label38.Size = size;
		this.Label26.TabIndex = 84;
		this.Label26.Text = "Líneas por Página";
		this.LEstadoInst.AutoSize = true;
		this.LEstadoInst.BackColor = System.Drawing.Color.Transparent;
		this.LEstadoInst.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lEstadoInst = this.LEstadoInst;
		location = new System.Drawing.Point(20, -1);
		lEstadoInst.Location = location;
		this.LEstadoInst.Name = "LEstadoInst";
		System.Windows.Forms.Label lEstadoInst2 = this.LEstadoInst;
		size = new System.Drawing.Size(124, 13);
		lEstadoInst2.Size = size;
		this.LEstadoInst.TabIndex = 116;
		this.LEstadoInst.Text = "Listados Resumen";
		this._CHNoVisiblesL.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisiblesL = this._CHNoVisiblesL;
		location = new System.Drawing.Point(606, 230);
		cHNoVisiblesL.Location = location;
		this._CHNoVisiblesL.Name = "CHNoVisiblesL";
		System.Windows.Forms.CheckBox cHNoVisiblesL2 = this._CHNoVisiblesL;
		size = new System.Drawing.Size(86, 17);
		cHNoVisiblesL2.Size = size;
		this._CHNoVisiblesL.TabIndex = 123;
		this._CHNoVisiblesL.Text = "no visibles";
		this._CHNoVisiblesL.UseVisualStyleBackColor = true;
		this.LPropiedadesL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedadesL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedadesL = this.LPropiedadesL;
		location = new System.Drawing.Point(594, 25);
		lPropiedadesL.Location = location;
		this.LPropiedadesL.Name = "LPropiedadesL";
		System.Windows.Forms.Label lPropiedadesL2 = this.LPropiedadesL;
		size = new System.Drawing.Size(339, 18);
		lPropiedadesL2.Size = size;
		this.LPropiedadesL.TabIndex = 114;
		this.LPropiedadesL.Text = "Propiedades";
		this.LPropiedadesL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PLisB.BackColor = System.Drawing.Color.Transparent;
		this.PLisB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PLisB.Controls.Add(this._CHSubrayadoBLis);
		this.PLisB.Controls.Add(this.Label13);
		this.PLisB.Controls.Add(this._CBYBLis);
		this.PLisB.Controls.Add(this._CBXBLis);
		this.PLisB.Controls.Add(this.Label14);
		this.PLisB.Controls.Add(this.Label15);
		this.PLisB.Controls.Add(this.TBYBLis);
		this.PLisB.Controls.Add(this._CHVisibleBLis);
		this.PLisB.Controls.Add(this._CHCentradoBLis);
		this.PLisB.Controls.Add(this._TBContenidoBLis);
		this.PLisB.Controls.Add(this.TBXBLis);
		this.PLisB.Controls.Add(this._CBTipoBLis);
		this.PLisB.Controls.Add(this.Label16);
		this.PLisB.Controls.Add(this.Label17);
		this.PLisB.Controls.Add(this._CBTamanoBLis);
		this.PLisB.Controls.Add(this.Label50);
		this.PLisB.Controls.Add(this.Label51);
		this.PLisB.Controls.Add(this._CBFuenteBLis);
		this.PLisB.Controls.Add(this.Label52);
		this.PLisB.Enabled = false;
		System.Windows.Forms.Panel pLisB = this.PLisB;
		location = new System.Drawing.Point(594, 42);
		pLisB.Location = location;
		this.PLisB.Name = "PLisB";
		System.Windows.Forms.Panel pLisB2 = this.PLisB;
		size = new System.Drawing.Size(339, 105);
		pLisB2.Size = size;
		this.PLisB.TabIndex = 115;
		this._CHSubrayadoBLis.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoBLis = this._CHSubrayadoBLis;
		location = new System.Drawing.Point(168, 83);
		cHSubrayadoBLis.Location = location;
		this._CHSubrayadoBLis.Name = "CHSubrayadoBLis";
		System.Windows.Forms.CheckBox cHSubrayadoBLis2 = this._CHSubrayadoBLis;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoBLis2.Size = size;
		this._CHSubrayadoBLis.TabIndex = 93;
		this._CHSubrayadoBLis.Text = "subrayado";
		this._CHSubrayadoBLis.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label13;
		location = new System.Drawing.Point(172, 10);
		label39.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label40 = this.Label13;
		size = new System.Drawing.Size(43, 13);
		label40.Size = size;
		this.Label13.TabIndex = 92;
		this.Label13.Text = "Ajuste";
		this._CBYBLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYBLis.FormattingEnabled = true;
		this._CBYBLis.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYBLis = this._CBYBLis;
		location = new System.Drawing.Point(287, 7);
		cBYBLis.Location = location;
		this._CBYBLis.Name = "CBYBLis";
		System.Windows.Forms.ComboBox cBYBLis2 = this._CBYBLis;
		size = new System.Drawing.Size(36, 21);
		cBYBLis2.Size = size;
		this._CBYBLis.TabIndex = 91;
		this._CBXBLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXBLis.FormattingEnabled = true;
		this._CBXBLis.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXBLis = this._CBXBLis;
		location = new System.Drawing.Point(233, 7);
		cBXBLis.Location = location;
		this._CBXBLis.Name = "CBXBLis";
		System.Windows.Forms.ComboBox cBXBLis2 = this._CBXBLis;
		size = new System.Drawing.Size(36, 21);
		cBXBLis2.Size = size;
		this._CBXBLis.TabIndex = 90;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label14;
		location = new System.Drawing.Point(121, 10);
		label41.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label42 = this.Label14;
		size = new System.Drawing.Size(14, 13);
		label42.Size = size;
		this.Label14.TabIndex = 89;
		this.Label14.Text = "Y";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label15;
		location = new System.Drawing.Point(76, 10);
		label43.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label44 = this.Label15;
		size = new System.Drawing.Size(15, 13);
		label44.Size = size;
		this.Label15.TabIndex = 88;
		this.Label15.Text = "X";
		this.TBYBLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYBLis = this.TBYBLis;
		location = new System.Drawing.Point(136, 7);
		tBYBLis.Location = location;
		this.TBYBLis.MaxLength = 2;
		this.TBYBLis.Name = "TBYBLis";
		this.TBYBLis.ReadOnly = true;
		System.Windows.Forms.TextBox tBYBLis2 = this.TBYBLis;
		size = new System.Drawing.Size(25, 21);
		tBYBLis2.Size = size;
		this.TBYBLis.TabIndex = 87;
		this.TBYBLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleBLis.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleBLis = this._CHVisibleBLis;
		location = new System.Drawing.Point(267, 83);
		cHVisibleBLis.Location = location;
		this._CHVisibleBLis.Name = "CHVisibleBLis";
		System.Windows.Forms.CheckBox cHVisibleBLis2 = this._CHVisibleBLis;
		size = new System.Drawing.Size(62, 17);
		cHVisibleBLis2.Size = size;
		this._CHVisibleBLis.TabIndex = 86;
		this._CHVisibleBLis.Text = "visible";
		this._CHVisibleBLis.UseVisualStyleBackColor = true;
		this._CHCentradoBLis.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentradoBLis = this._CHCentradoBLis;
		location = new System.Drawing.Point(80, 83);
		cHCentradoBLis.Location = location;
		this._CHCentradoBLis.Name = "CHCentradoBLis";
		System.Windows.Forms.CheckBox cHCentradoBLis2 = this._CHCentradoBLis;
		size = new System.Drawing.Size(76, 17);
		cHCentradoBLis2.Size = size;
		this._CHCentradoBLis.TabIndex = 85;
		this._CHCentradoBLis.Text = "centrado";
		this._CHCentradoBLis.UseVisualStyleBackColor = true;
		this._TBContenidoBLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoBLis = this._TBContenidoBLis;
		location = new System.Drawing.Point(79, 32);
		tBContenidoBLis.Location = location;
		this._TBContenidoBLis.MaxLength = 250;
		this._TBContenidoBLis.Name = "TBContenidoBLis";
		System.Windows.Forms.TextBox tBContenidoBLis2 = this._TBContenidoBLis;
		size = new System.Drawing.Size(244, 21);
		tBContenidoBLis2.Size = size;
		this._TBContenidoBLis.TabIndex = 84;
		this.TBXBLis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXBLis = this.TBXBLis;
		location = new System.Drawing.Point(92, 7);
		tBXBLis.Location = location;
		this.TBXBLis.MaxLength = 2;
		this.TBXBLis.Name = "TBXBLis";
		this.TBXBLis.ReadOnly = true;
		System.Windows.Forms.TextBox tBXBLis2 = this.TBXBLis;
		size = new System.Drawing.Size(25, 21);
		tBXBLis2.Size = size;
		this.TBXBLis.TabIndex = 83;
		this.TBXBLis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoBLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoBLis.FormattingEnabled = true;
		this._CBTipoBLis.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoBLis = this._CBTipoBLis;
		location = new System.Drawing.Point(179, 57);
		cBTipoBLis.Location = location;
		this._CBTipoBLis.Name = "CBTipoBLis";
		System.Windows.Forms.ComboBox cBTipoBLis2 = this._CBTipoBLis;
		size = new System.Drawing.Size(85, 21);
		cBTipoBLis2.Size = size;
		this._CBTipoBLis.TabIndex = 82;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label16;
		location = new System.Drawing.Point(272, 10);
		label45.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label46 = this.Label16;
		size = new System.Drawing.Size(14, 13);
		label46.Size = size;
		this.Label16.TabIndex = 77;
		this.Label16.Text = "Y";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label17;
		location = new System.Drawing.Point(216, 10);
		label47.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label48 = this.Label17;
		size = new System.Drawing.Size(15, 13);
		label48.Size = size;
		this.Label17.TabIndex = 76;
		this.Label17.Text = "X";
		this._CBTamanoBLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoBLis.FormattingEnabled = true;
		this._CBTamanoBLis.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoBLis = this._CBTamanoBLis;
		location = new System.Drawing.Point(271, 57);
		cBTamanoBLis.Location = location;
		this._CBTamanoBLis.Name = "CBTamanoBLis";
		System.Windows.Forms.ComboBox cBTamanoBLis2 = this._CBTamanoBLis;
		size = new System.Drawing.Size(52, 21);
		cBTamanoBLis2.Size = size;
		this._CBTamanoBLis.TabIndex = 73;
		this.Label50.AutoSize = true;
		this.Label50.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label50;
		location = new System.Drawing.Point(8, 35);
		label49.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label50 = this.Label50;
		size = new System.Drawing.Size(65, 13);
		label50.Size = size;
		this.Label50.TabIndex = 72;
		this.Label50.Text = "Contenido";
		this.Label51.AutoSize = true;
		this.Label51.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label51;
		location = new System.Drawing.Point(8, 10);
		label51.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label52 = this.Label51;
		size = new System.Drawing.Size(53, 13);
		label52.Size = size;
		this.Label51.TabIndex = 71;
		this.Label51.Text = "Posición";
		this._CBFuenteBLis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteBLis.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteBLis.FormattingEnabled = true;
		this._CBFuenteBLis.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteBLis = this._CBFuenteBLis;
		location = new System.Drawing.Point(79, 57);
		cBFuenteBLis.Location = location;
		this._CBFuenteBLis.Name = "CBFuenteBLis";
		System.Windows.Forms.ComboBox cBFuenteBLis2 = this._CBFuenteBLis;
		size = new System.Drawing.Size(94, 21);
		cBFuenteBLis2.Size = size;
		this._CBFuenteBLis.TabIndex = 5;
		this.Label52.AutoSize = true;
		this.Label52.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label52;
		location = new System.Drawing.Point(8, 60);
		label53.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label54 = this.Label52;
		size = new System.Drawing.Size(45, 13);
		label54.Size = size;
		this.Label52.TabIndex = 4;
		this.Label52.Text = "Fuente";
		System.Windows.Forms.Button bCancelarL = this._BCancelarL;
		location = new System.Drawing.Point(862, 227);
		bCancelarL.Location = location;
		this._BCancelarL.Name = "BCancelarL";
		System.Windows.Forms.Button bCancelarL2 = this._BCancelarL;
		size = new System.Drawing.Size(69, 22);
		bCancelarL2.Size = size;
		this._BCancelarL.TabIndex = 77;
		this._BCancelarL.Text = "Cancelar";
		this._BCancelarL.UseVisualStyleBackColor = true;
		this._BCancelarL.Visible = false;
		System.Windows.Forms.Button bModificarL = this._BModificarL;
		location = new System.Drawing.Point(703, 227);
		bModificarL.Location = location;
		this._BModificarL.Name = "BModificarL";
		System.Windows.Forms.Button bModificarL2 = this._BModificarL;
		size = new System.Drawing.Size(77, 22);
		bModificarL2.Size = size;
		this._BModificarL.TabIndex = 78;
		this._BModificarL.Text = "Modificar";
		this._BModificarL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarL = this._BAceptarL;
		location = new System.Drawing.Point(786, 227);
		bAceptarL.Location = location;
		this._BAceptarL.Name = "BAceptarL";
		System.Windows.Forms.Button bAceptarL2 = this._BAceptarL;
		size = new System.Drawing.Size(69, 22);
		bAceptarL2.Size = size;
		this._BAceptarL.TabIndex = 76;
		this._BAceptarL.Text = "Aceptar";
		this._BAceptarL.UseVisualStyleBackColor = true;
		this._BAceptarL.Visible = false;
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
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label2;
		location = new System.Drawing.Point(20, -1);
		label55.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label56 = this.Label2;
		size = new System.Drawing.Size(197, 13);
		label56.Size = size;
		this.Label2.TabIndex = 116;
		this.Label2.Text = "Listados Resumen sin Detalle";
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Panel1);
		this.GroupBox1.Controls.Add(this.CheckBox5);
		this.GroupBox1.Controls.Add(this.Label33);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.Button2);
		this.GroupBox1.Controls.Add(this.Button3);
		this.GroupBox1.Controls.Add(this.Panel3);
		this.GroupBox1.Enabled = false;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(26, 376);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(956, 264);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 221;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.TextBox1);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Enabled = false;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(23, 213);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(195, 43);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 126;
		this.GroupBox3.TabStop = false;
		this.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(130, 15);
		textBox.Location = location;
		this.TextBox1.MaxLength = 3;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(48, 21);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 85;
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label5;
		location = new System.Drawing.Point(16, 18);
		label57.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label58 = this.Label5;
		size = new System.Drawing.Size(108, 13);
		label58.Size = size;
		this.Label5.TabIndex = 84;
		this.Label5.Text = "Líneas por Página";
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.ComboBox1);
		this.Panel1.Controls.Add(this.ComboBox2);
		this.Panel1.Controls.Add(this.Label8);
		this.Panel1.Controls.Add(this.ComboBox3);
		this.Panel1.Controls.Add(this.Label9);
		this.Panel1.Controls.Add(this.ComboBox4);
		this.Panel1.Controls.Add(this.CheckBox1);
		this.Panel1.Controls.Add(this.CheckBox2);
		this.Panel1.Controls.Add(this.ComboBox5);
		this.Panel1.Controls.Add(this.ComboBox6);
		this.Panel1.Controls.Add(this.Label10);
		this.Panel1.Controls.Add(this.ComboBox7);
		this.Panel1.Controls.Add(this.Label11);
		this.Panel1.Controls.Add(this.CheckBox3);
		this.Panel1.Controls.Add(this.Label23);
		this.Panel1.Controls.Add(this.ComboBox8);
		this.Panel1.Controls.Add(this.ComboBox9);
		this.Panel1.Controls.Add(this.Label25);
		this.Panel1.Controls.Add(this.Label27);
		this.Panel1.Controls.Add(this.TextBox2);
		this.Panel1.Controls.Add(this.CheckBox4);
		this.Panel1.Controls.Add(this.TextBox3);
		this.Panel1.Controls.Add(this.TextBox4);
		this.Panel1.Controls.Add(this.ComboBox10);
		this.Panel1.Controls.Add(this.Label28);
		this.Panel1.Controls.Add(this.Label29);
		this.Panel1.Controls.Add(this.ComboBox11);
		this.Panel1.Controls.Add(this.Label30);
		this.Panel1.Controls.Add(this.Label31);
		this.Panel1.Controls.Add(this.ComboBox12);
		this.Panel1.Controls.Add(this.Label32);
		this.Panel1.Enabled = false;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(248, 42);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(339, 176);
		panel2.Size = size;
		this.Panel1.TabIndex = 124;
		this.Panel1.Visible = false;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(79, 32);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(118, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 107;
		this.ComboBox1.Visible = false;
		this.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox2.FormattingEnabled = true;
		this.ComboBox2.Items.AddRange(new object[3] { "", "Abajo", "Al lado" });
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox2;
		location = new System.Drawing.Point(80, 148);
		comboBox3.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox2;
		size = new System.Drawing.Size(94, 21);
		comboBox4.Size = size;
		this.ComboBox2.TabIndex = 106;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label8;
		location = new System.Drawing.Point(9, 151);
		label59.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label60 = this.Label8;
		size = new System.Drawing.Size(61, 13);
		label60.Size = size;
		this.Label8.TabIndex = 105;
		this.Label8.Text = "Ubicación";
		this.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox3.FormattingEnabled = true;
		this.ComboBox3.Items.AddRange(new object[17]
		{
			"", "0", "1", "2", "3", "4", "5", "6", "7", "8",
			"9", "10", "11", "12", "13", "14", "15"
		});
		System.Windows.Forms.ComboBox comboBox5 = this.ComboBox3;
		location = new System.Drawing.Point(272, 148);
		comboBox5.Location = location;
		this.ComboBox3.Name = "ComboBox3";
		System.Windows.Forms.ComboBox comboBox6 = this.ComboBox3;
		size = new System.Drawing.Size(52, 21);
		comboBox6.Size = size;
		this.ComboBox3.TabIndex = 104;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label9;
		location = new System.Drawing.Point(186, 151);
		label61.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label62 = this.Label9;
		size = new System.Drawing.Size(83, 13);
		label62.Size = size;
		this.Label9.TabIndex = 103;
		this.Label9.Text = "Separación X";
		this.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox4;
		location = new System.Drawing.Point(79, 32);
		comboBox7.Location = location;
		this.ComboBox4.Name = "ComboBox4";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox4;
		size = new System.Drawing.Size(118, 21);
		comboBox8.Size = size;
		this.ComboBox4.TabIndex = 102;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(176, 129);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(86, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 101;
		this.CheckBox1.Text = "subrayado";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.CheckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox2;
		location = new System.Drawing.Point(269, 129);
		checkBox3.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox2;
		size = new System.Drawing.Size(62, 17);
		checkBox4.Size = size;
		this.CheckBox2.TabIndex = 100;
		this.CheckBox2.Text = "visible";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox5.FormattingEnabled = true;
		this.ComboBox5.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox comboBox9 = this.ComboBox5;
		location = new System.Drawing.Point(180, 105);
		comboBox9.Location = location;
		this.ComboBox5.Name = "ComboBox5";
		System.Windows.Forms.ComboBox comboBox10 = this.ComboBox5;
		size = new System.Drawing.Size(85, 21);
		comboBox10.Size = size;
		this.ComboBox5.TabIndex = 98;
		this.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox6.FormattingEnabled = true;
		this.ComboBox6.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox6;
		location = new System.Drawing.Point(272, 105);
		comboBox11.Location = location;
		this.ComboBox6.Name = "ComboBox6";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox6;
		size = new System.Drawing.Size(52, 21);
		comboBox12.Size = size;
		this.ComboBox6.TabIndex = 97;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label10;
		location = new System.Drawing.Point(7, 88);
		label63.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label64 = this.Label10;
		size = new System.Drawing.Size(70, 13);
		label64.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "Contenido:";
		this.ComboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox7.FormattingEnabled = true;
		this.ComboBox7.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox comboBox13 = this.ComboBox7;
		location = new System.Drawing.Point(80, 105);
		comboBox13.Location = location;
		this.ComboBox7.Name = "ComboBox7";
		System.Windows.Forms.ComboBox comboBox14 = this.ComboBox7;
		size = new System.Drawing.Size(94, 21);
		comboBox14.Size = size;
		this.ComboBox7.TabIndex = 95;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label65 = this.Label11;
		location = new System.Drawing.Point(9, 108);
		label65.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label66 = this.Label11;
		size = new System.Drawing.Size(45, 13);
		label66.Size = size;
		this.Label11.TabIndex = 94;
		this.Label11.Text = "Fuente";
		this.CheckBox3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox3;
		location = new System.Drawing.Point(175, 81);
		checkBox5.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox3;
		size = new System.Drawing.Size(86, 17);
		checkBox6.Size = size;
		this.CheckBox3.TabIndex = 93;
		this.CheckBox3.Text = "subrayado";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label67 = this.Label23;
		location = new System.Drawing.Point(172, 10);
		label67.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label68 = this.Label23;
		size = new System.Drawing.Size(43, 13);
		label68.Size = size;
		this.Label23.TabIndex = 92;
		this.Label23.Text = "Ajuste";
		this.ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox8.FormattingEnabled = true;
		this.ComboBox8.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox comboBox15 = this.ComboBox8;
		location = new System.Drawing.Point(287, 7);
		comboBox15.Location = location;
		this.ComboBox8.Name = "ComboBox8";
		System.Windows.Forms.ComboBox comboBox16 = this.ComboBox8;
		size = new System.Drawing.Size(36, 21);
		comboBox16.Size = size;
		this.ComboBox8.TabIndex = 91;
		this.ComboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox9.FormattingEnabled = true;
		this.ComboBox9.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox comboBox17 = this.ComboBox9;
		location = new System.Drawing.Point(233, 7);
		comboBox17.Location = location;
		this.ComboBox9.Name = "ComboBox9";
		System.Windows.Forms.ComboBox comboBox18 = this.ComboBox9;
		size = new System.Drawing.Size(36, 21);
		comboBox18.Size = size;
		this.ComboBox9.TabIndex = 90;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label25;
		location = new System.Drawing.Point(121, 10);
		label69.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label70 = this.Label25;
		size = new System.Drawing.Size(14, 13);
		label70.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "Y";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label27;
		location = new System.Drawing.Point(76, 10);
		label71.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label72 = this.Label27;
		size = new System.Drawing.Size(15, 13);
		label72.Size = size;
		this.Label27.TabIndex = 88;
		this.Label27.Text = "X";
		this.TextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.TextBox2;
		location = new System.Drawing.Point(136, 7);
		textBox3.Location = location;
		this.TextBox2.MaxLength = 2;
		this.TextBox2.Name = "TextBox2";
		this.TextBox2.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.TextBox2;
		size = new System.Drawing.Size(25, 21);
		textBox4.Size = size;
		this.TextBox2.TabIndex = 87;
		this.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CheckBox4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox4;
		location = new System.Drawing.Point(268, 81);
		checkBox7.Location = location;
		this.CheckBox4.Name = "CheckBox4";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox4;
		size = new System.Drawing.Size(62, 17);
		checkBox8.Size = size;
		this.CheckBox4.TabIndex = 86;
		this.CheckBox4.Text = "visible";
		this.CheckBox4.UseVisualStyleBackColor = true;
		this.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.TextBox3;
		location = new System.Drawing.Point(202, 32);
		textBox5.Location = location;
		this.TextBox3.MaxLength = 50;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox6 = this.TextBox3;
		size = new System.Drawing.Size(122, 21);
		textBox6.Size = size;
		this.TextBox3.TabIndex = 84;
		this.TextBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.TextBox4;
		location = new System.Drawing.Point(92, 7);
		textBox7.Location = location;
		this.TextBox4.MaxLength = 2;
		this.TextBox4.Name = "TextBox4";
		this.TextBox4.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.TextBox4;
		size = new System.Drawing.Size(25, 21);
		textBox8.Size = size;
		this.TextBox4.TabIndex = 83;
		this.TextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox10.FormattingEnabled = true;
		this.ComboBox10.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox comboBox19 = this.ComboBox10;
		location = new System.Drawing.Point(179, 57);
		comboBox19.Location = location;
		this.ComboBox10.Name = "ComboBox10";
		System.Windows.Forms.ComboBox comboBox20 = this.ComboBox10;
		size = new System.Drawing.Size(85, 21);
		comboBox20.Size = size;
		this.ComboBox10.TabIndex = 82;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label28;
		location = new System.Drawing.Point(272, 10);
		label73.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label74 = this.Label28;
		size = new System.Drawing.Size(14, 13);
		label74.Size = size;
		this.Label28.TabIndex = 77;
		this.Label28.Text = "Y";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label29;
		location = new System.Drawing.Point(216, 10);
		label75.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label76 = this.Label29;
		size = new System.Drawing.Size(15, 13);
		label76.Size = size;
		this.Label29.TabIndex = 76;
		this.Label29.Text = "X";
		this.ComboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox11.FormattingEnabled = true;
		this.ComboBox11.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox comboBox21 = this.ComboBox11;
		location = new System.Drawing.Point(271, 57);
		comboBox21.Location = location;
		this.ComboBox11.Name = "ComboBox11";
		System.Windows.Forms.ComboBox comboBox22 = this.ComboBox11;
		size = new System.Drawing.Size(52, 21);
		comboBox22.Size = size;
		this.ComboBox11.TabIndex = 73;
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label77 = this.Label30;
		location = new System.Drawing.Point(8, 35);
		label77.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label78 = this.Label30;
		size = new System.Drawing.Size(45, 13);
		label78.Size = size;
		this.Label30.TabIndex = 72;
		this.Label30.Text = "Origen";
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label79 = this.Label31;
		location = new System.Drawing.Point(8, 10);
		label79.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label80 = this.Label31;
		size = new System.Drawing.Size(53, 13);
		label80.Size = size;
		this.Label31.TabIndex = 71;
		this.Label31.Text = "Posición";
		this.ComboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox12.FormattingEnabled = true;
		this.ComboBox12.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox comboBox23 = this.ComboBox12;
		location = new System.Drawing.Point(79, 57);
		comboBox23.Location = location;
		this.ComboBox12.Name = "ComboBox12";
		System.Windows.Forms.ComboBox comboBox24 = this.ComboBox12;
		size = new System.Drawing.Size(94, 21);
		comboBox24.Size = size;
		this.ComboBox12.TabIndex = 5;
		this.Label32.AutoSize = true;
		this.Label32.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label81 = this.Label32;
		location = new System.Drawing.Point(8, 60);
		label81.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label82 = this.Label32;
		size = new System.Drawing.Size(45, 13);
		label82.Size = size;
		this.Label32.TabIndex = 4;
		this.Label32.Text = "Fuente";
		this.CheckBox5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.CheckBox5;
		location = new System.Drawing.Point(606, 230);
		checkBox9.Location = location;
		this.CheckBox5.Name = "CheckBox5";
		System.Windows.Forms.CheckBox checkBox10 = this.CheckBox5;
		size = new System.Drawing.Size(86, 17);
		checkBox10.Size = size;
		this.CheckBox5.TabIndex = 123;
		this.CheckBox5.Text = "no visibles";
		this.CheckBox5.UseVisualStyleBackColor = true;
		this.Label33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label33.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label83 = this.Label33;
		location = new System.Drawing.Point(594, 25);
		label83.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label84 = this.Label33;
		size = new System.Drawing.Size(339, 18);
		label84.Size = size;
		this.Label33.TabIndex = 114;
		this.Label33.Text = "Propiedades";
		this.Label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.CheckBox6);
		this.Panel2.Controls.Add(this.Label34);
		this.Panel2.Controls.Add(this.ComboBox13);
		this.Panel2.Controls.Add(this.ComboBox14);
		this.Panel2.Controls.Add(this.Label35);
		this.Panel2.Controls.Add(this.Label36);
		this.Panel2.Controls.Add(this.TextBox5);
		this.Panel2.Controls.Add(this.CheckBox7);
		this.Panel2.Controls.Add(this.CheckBox8);
		this.Panel2.Controls.Add(this.TextBox6);
		this.Panel2.Controls.Add(this.TextBox7);
		this.Panel2.Controls.Add(this.ComboBox15);
		this.Panel2.Controls.Add(this.Label37);
		this.Panel2.Controls.Add(this.Label38);
		this.Panel2.Controls.Add(this.ComboBox16);
		this.Panel2.Controls.Add(this.Label39);
		this.Panel2.Controls.Add(this.Label40);
		this.Panel2.Controls.Add(this.ComboBox17);
		this.Panel2.Controls.Add(this.Label41);
		this.Panel2.Enabled = false;
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(594, 42);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(339, 105);
		panel4.Size = size;
		this.Panel2.TabIndex = 115;
		this.CheckBox6.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.CheckBox6;
		location = new System.Drawing.Point(168, 83);
		checkBox11.Location = location;
		this.CheckBox6.Name = "CheckBox6";
		System.Windows.Forms.CheckBox checkBox12 = this.CheckBox6;
		size = new System.Drawing.Size(86, 17);
		checkBox12.Size = size;
		this.CheckBox6.TabIndex = 93;
		this.CheckBox6.Text = "subrayado";
		this.CheckBox6.UseVisualStyleBackColor = true;
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label85 = this.Label34;
		location = new System.Drawing.Point(172, 10);
		label85.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label86 = this.Label34;
		size = new System.Drawing.Size(43, 13);
		label86.Size = size;
		this.Label34.TabIndex = 92;
		this.Label34.Text = "Ajuste";
		this.ComboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox13.FormattingEnabled = true;
		this.ComboBox13.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox comboBox25 = this.ComboBox13;
		location = new System.Drawing.Point(287, 7);
		comboBox25.Location = location;
		this.ComboBox13.Name = "ComboBox13";
		System.Windows.Forms.ComboBox comboBox26 = this.ComboBox13;
		size = new System.Drawing.Size(36, 21);
		comboBox26.Size = size;
		this.ComboBox13.TabIndex = 91;
		this.ComboBox14.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox14.FormattingEnabled = true;
		this.ComboBox14.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox comboBox27 = this.ComboBox14;
		location = new System.Drawing.Point(233, 7);
		comboBox27.Location = location;
		this.ComboBox14.Name = "ComboBox14";
		System.Windows.Forms.ComboBox comboBox28 = this.ComboBox14;
		size = new System.Drawing.Size(36, 21);
		comboBox28.Size = size;
		this.ComboBox14.TabIndex = 90;
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label35;
		location = new System.Drawing.Point(121, 10);
		label87.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label88 = this.Label35;
		size = new System.Drawing.Size(14, 13);
		label88.Size = size;
		this.Label35.TabIndex = 89;
		this.Label35.Text = "Y";
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label89 = this.Label36;
		location = new System.Drawing.Point(76, 10);
		label89.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label90 = this.Label36;
		size = new System.Drawing.Size(15, 13);
		label90.Size = size;
		this.Label36.TabIndex = 88;
		this.Label36.Text = "X";
		this.TextBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.TextBox5;
		location = new System.Drawing.Point(136, 7);
		textBox9.Location = location;
		this.TextBox5.MaxLength = 2;
		this.TextBox5.Name = "TextBox5";
		this.TextBox5.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.TextBox5;
		size = new System.Drawing.Size(25, 21);
		textBox10.Size = size;
		this.TextBox5.TabIndex = 87;
		this.TextBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CheckBox7.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.CheckBox7;
		location = new System.Drawing.Point(267, 83);
		checkBox13.Location = location;
		this.CheckBox7.Name = "CheckBox7";
		System.Windows.Forms.CheckBox checkBox14 = this.CheckBox7;
		size = new System.Drawing.Size(62, 17);
		checkBox14.Size = size;
		this.CheckBox7.TabIndex = 86;
		this.CheckBox7.Text = "visible";
		this.CheckBox7.UseVisualStyleBackColor = true;
		this.CheckBox8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.CheckBox8;
		location = new System.Drawing.Point(80, 83);
		checkBox15.Location = location;
		this.CheckBox8.Name = "CheckBox8";
		System.Windows.Forms.CheckBox checkBox16 = this.CheckBox8;
		size = new System.Drawing.Size(76, 17);
		checkBox16.Size = size;
		this.CheckBox8.TabIndex = 85;
		this.CheckBox8.Text = "centrado";
		this.CheckBox8.UseVisualStyleBackColor = true;
		this.TextBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.TextBox6;
		location = new System.Drawing.Point(79, 32);
		textBox11.Location = location;
		this.TextBox6.MaxLength = 250;
		this.TextBox6.Name = "TextBox6";
		System.Windows.Forms.TextBox textBox12 = this.TextBox6;
		size = new System.Drawing.Size(244, 21);
		textBox12.Size = size;
		this.TextBox6.TabIndex = 84;
		this.TextBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.TextBox7;
		location = new System.Drawing.Point(92, 7);
		textBox13.Location = location;
		this.TextBox7.MaxLength = 2;
		this.TextBox7.Name = "TextBox7";
		this.TextBox7.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.TextBox7;
		size = new System.Drawing.Size(25, 21);
		textBox14.Size = size;
		this.TextBox7.TabIndex = 83;
		this.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox15.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox15.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox15.FormattingEnabled = true;
		this.ComboBox15.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox comboBox29 = this.ComboBox15;
		location = new System.Drawing.Point(179, 57);
		comboBox29.Location = location;
		this.ComboBox15.Name = "ComboBox15";
		System.Windows.Forms.ComboBox comboBox30 = this.ComboBox15;
		size = new System.Drawing.Size(85, 21);
		comboBox30.Size = size;
		this.ComboBox15.TabIndex = 82;
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label91 = this.Label37;
		location = new System.Drawing.Point(272, 10);
		label91.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label92 = this.Label37;
		size = new System.Drawing.Size(14, 13);
		label92.Size = size;
		this.Label37.TabIndex = 77;
		this.Label37.Text = "Y";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label93 = this.Label38;
		location = new System.Drawing.Point(216, 10);
		label93.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label94 = this.Label38;
		size = new System.Drawing.Size(15, 13);
		label94.Size = size;
		this.Label38.TabIndex = 76;
		this.Label38.Text = "X";
		this.ComboBox16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox16.FormattingEnabled = true;
		this.ComboBox16.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox comboBox31 = this.ComboBox16;
		location = new System.Drawing.Point(271, 57);
		comboBox31.Location = location;
		this.ComboBox16.Name = "ComboBox16";
		System.Windows.Forms.ComboBox comboBox32 = this.ComboBox16;
		size = new System.Drawing.Size(52, 21);
		comboBox32.Size = size;
		this.ComboBox16.TabIndex = 73;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label95 = this.Label39;
		location = new System.Drawing.Point(8, 35);
		label95.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label96 = this.Label39;
		size = new System.Drawing.Size(65, 13);
		label96.Size = size;
		this.Label39.TabIndex = 72;
		this.Label39.Text = "Contenido";
		this.Label40.AutoSize = true;
		this.Label40.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label97 = this.Label40;
		location = new System.Drawing.Point(8, 10);
		label97.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label98 = this.Label40;
		size = new System.Drawing.Size(53, 13);
		label98.Size = size;
		this.Label40.TabIndex = 71;
		this.Label40.Text = "Posición";
		this.ComboBox17.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox17.FormattingEnabled = true;
		this.ComboBox17.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox comboBox33 = this.ComboBox17;
		location = new System.Drawing.Point(79, 57);
		comboBox33.Location = location;
		this.ComboBox17.Name = "ComboBox17";
		System.Windows.Forms.ComboBox comboBox34 = this.ComboBox17;
		size = new System.Drawing.Size(94, 21);
		comboBox34.Size = size;
		this.ComboBox17.TabIndex = 5;
		this.Label41.AutoSize = true;
		this.Label41.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label99 = this.Label41;
		location = new System.Drawing.Point(8, 60);
		label99.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label100 = this.Label41;
		size = new System.Drawing.Size(45, 13);
		label100.Size = size;
		this.Label41.TabIndex = 4;
		this.Label41.Text = "Fuente";
		System.Windows.Forms.Button button41 = this.Button1;
		location = new System.Drawing.Point(862, 227);
		button41.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button42 = this.Button1;
		size = new System.Drawing.Size(69, 22);
		button42.Size = size;
		this.Button1.TabIndex = 77;
		this.Button1.Text = "Cancelar";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		System.Windows.Forms.Button button43 = this.Button2;
		location = new System.Drawing.Point(703, 227);
		button43.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button44 = this.Button2;
		size = new System.Drawing.Size(77, 22);
		button44.Size = size;
		this.Button2.TabIndex = 78;
		this.Button2.Text = "Modificar";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button45 = this.Button3;
		location = new System.Drawing.Point(786, 227);
		button45.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button46 = this.Button3;
		size = new System.Drawing.Size(69, 22);
		button46.Size = size;
		this.Button3.TabIndex = 76;
		this.Button3.Text = "Aceptar";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button3.Visible = false;
		this.Panel3.AllowDrop = true;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Button4);
		this.Panel3.Controls.Add(this.Button5);
		this.Panel3.Controls.Add(this.Button6);
		this.Panel3.Controls.Add(this.Button7);
		this.Panel3.Controls.Add(this.Button8);
		this.Panel3.Controls.Add(this.Button9);
		this.Panel3.Controls.Add(this.Button10);
		this.Panel3.Controls.Add(this.Button11);
		this.Panel3.Controls.Add(this.Button12);
		this.Panel3.Controls.Add(this.Button13);
		this.Panel3.Controls.Add(this.Button14);
		this.Panel3.Controls.Add(this.Button15);
		this.Panel3.Controls.Add(this.Button16);
		this.Panel3.Controls.Add(this.Button17);
		this.Panel3.Controls.Add(this.Button18);
		this.Panel3.Controls.Add(this.Button19);
		this.Panel3.Controls.Add(this.Button20);
		this.Panel3.Controls.Add(this.Button41);
		this.Panel3.Controls.Add(this.Button42);
		this.Panel3.Controls.Add(this.Button43);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(23, 25);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(551, 173);
		panel6.Size = size;
		this.Panel3.TabIndex = 24;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this.Button4;
		location = new System.Drawing.Point(-1, 155);
		button47.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button48 = this.Button4;
		size = new System.Drawing.Size(55, 19);
		button48.Size = size;
		this.Button4.TabIndex = 44;
		this.Button4.Text = "Elemento 21";
		this.Button4.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button4.UseVisualStyleBackColor = true;
		this.Button4.Visible = false;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this.Button5;
		location = new System.Drawing.Point(110, 155);
		button49.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button50 = this.Button5;
		size = new System.Drawing.Size(55, 19);
		button50.Size = size;
		this.Button5.TabIndex = 43;
		this.Button5.Text = "Elemento 22";
		this.Button5.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button5.UseVisualStyleBackColor = true;
		this.Button5.Visible = false;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this.Button6;
		location = new System.Drawing.Point(110, -1);
		button51.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button52 = this.Button6;
		size = new System.Drawing.Size(55, 19);
		button52.Size = size;
		this.Button6.TabIndex = 42;
		this.Button6.Text = "Elemento23";
		this.Button6.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button6.UseVisualStyleBackColor = true;
		this.Button6.Visible = false;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this.Button7;
		location = new System.Drawing.Point(110, 15);
		button53.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button54 = this.Button7;
		size = new System.Drawing.Size(55, 19);
		button54.Size = size;
		this.Button7.TabIndex = 41;
		this.Button7.Text = "Elemento 24";
		this.Button7.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button7.UseVisualStyleBackColor = true;
		this.Button7.Visible = false;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button8.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this.Button8;
		location = new System.Drawing.Point(110, 32);
		button55.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button56 = this.Button8;
		size = new System.Drawing.Size(55, 19);
		button56.Size = size;
		this.Button8.TabIndex = 40;
		this.Button8.Text = "Elemento 25";
		this.Button8.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button8.UseVisualStyleBackColor = true;
		this.Button8.Visible = false;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this.Button9;
		location = new System.Drawing.Point(110, 50);
		button57.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button58 = this.Button9;
		size = new System.Drawing.Size(55, 19);
		button58.Size = size;
		this.Button9.TabIndex = 39;
		this.Button9.Text = "Elemento 26";
		this.Button9.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button9.UseVisualStyleBackColor = true;
		this.Button9.Visible = false;
		this.Button10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button10.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this.Button10;
		location = new System.Drawing.Point(110, 65);
		button59.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button60 = this.Button10;
		size = new System.Drawing.Size(55, 19);
		button60.Size = size;
		this.Button10.TabIndex = 38;
		this.Button10.Text = "Elemento 27";
		this.Button10.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button10.UseVisualStyleBackColor = true;
		this.Button10.Visible = false;
		this.Button11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button11.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this.Button11;
		location = new System.Drawing.Point(110, 83);
		button61.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button62 = this.Button11;
		size = new System.Drawing.Size(55, 19);
		button62.Size = size;
		this.Button11.TabIndex = 37;
		this.Button11.Text = "Elemento 28";
		this.Button11.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button11.UseVisualStyleBackColor = true;
		this.Button11.Visible = false;
		this.Button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button12.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this.Button12;
		location = new System.Drawing.Point(110, 119);
		button63.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button64 = this.Button12;
		size = new System.Drawing.Size(55, 19);
		button64.Size = size;
		this.Button12.TabIndex = 35;
		this.Button12.Text = "Elemento 29";
		this.Button12.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button12.UseVisualStyleBackColor = true;
		this.Button12.Visible = false;
		this.Button13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button13.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this.Button13;
		location = new System.Drawing.Point(110, 101);
		button65.Location = location;
		this.Button13.Name = "Button13";
		System.Windows.Forms.Button button66 = this.Button13;
		size = new System.Drawing.Size(55, 19);
		button66.Size = size;
		this.Button13.TabIndex = 36;
		this.Button13.Text = "Elemento 30";
		this.Button13.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button13.UseVisualStyleBackColor = true;
		this.Button13.Visible = false;
		this.Button14.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button14.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this.Button14;
		location = new System.Drawing.Point(110, 136);
		button67.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button68 = this.Button14;
		size = new System.Drawing.Size(55, 19);
		button68.Size = size;
		this.Button14.TabIndex = 34;
		this.Button14.Text = "Elemento 31";
		this.Button14.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button14.UseVisualStyleBackColor = true;
		this.Button14.Visible = false;
		this.Button15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button15.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button69 = this.Button15;
		location = new System.Drawing.Point(-1, 137);
		button69.Location = location;
		this.Button15.Name = "Button15";
		System.Windows.Forms.Button button70 = this.Button15;
		size = new System.Drawing.Size(55, 19);
		button70.Size = size;
		this.Button15.TabIndex = 33;
		this.Button15.Text = "Elemento 32";
		this.Button15.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button15.UseVisualStyleBackColor = true;
		this.Button15.Visible = false;
		this.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button16.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button71 = this.Button16;
		location = new System.Drawing.Point(-1, 119);
		button71.Location = location;
		this.Button16.Name = "Button16";
		System.Windows.Forms.Button button72 = this.Button16;
		size = new System.Drawing.Size(55, 19);
		button72.Size = size;
		this.Button16.TabIndex = 32;
		this.Button16.Text = "Elemento 33";
		this.Button16.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button16.UseVisualStyleBackColor = true;
		this.Button16.Visible = false;
		this.Button17.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button17.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button73 = this.Button17;
		location = new System.Drawing.Point(-1, 101);
		button73.Location = location;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button74 = this.Button17;
		size = new System.Drawing.Size(55, 19);
		button74.Size = size;
		this.Button17.TabIndex = 31;
		this.Button17.Text = "Elemento 34";
		this.Button17.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button17.UseVisualStyleBackColor = true;
		this.Button17.Visible = false;
		this.Button18.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button18.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button75 = this.Button18;
		location = new System.Drawing.Point(-1, 83);
		button75.Location = location;
		this.Button18.Name = "Button18";
		System.Windows.Forms.Button button76 = this.Button18;
		size = new System.Drawing.Size(55, 19);
		button76.Size = size;
		this.Button18.TabIndex = 30;
		this.Button18.Text = "Elemento 35";
		this.Button18.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button18.UseVisualStyleBackColor = true;
		this.Button18.Visible = false;
		this.Button19.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button19.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button77 = this.Button19;
		location = new System.Drawing.Point(-1, 65);
		button77.Location = location;
		this.Button19.Name = "Button19";
		System.Windows.Forms.Button button78 = this.Button19;
		size = new System.Drawing.Size(55, 19);
		button78.Size = size;
		this.Button19.TabIndex = 29;
		this.Button19.Text = "Elemento 36";
		this.Button19.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button19.UseVisualStyleBackColor = true;
		this.Button19.Visible = false;
		this.Button20.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button20.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button79 = this.Button20;
		location = new System.Drawing.Point(-1, 49);
		button79.Location = location;
		this.Button20.Name = "Button20";
		System.Windows.Forms.Button button80 = this.Button20;
		size = new System.Drawing.Size(55, 19);
		button80.Size = size;
		this.Button20.TabIndex = 28;
		this.Button20.Text = "Elemento 37";
		this.Button20.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button20.UseVisualStyleBackColor = true;
		this.Button20.Visible = false;
		this.Button41.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button41.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button81 = this.Button41;
		location = new System.Drawing.Point(-1, 15);
		button81.Location = location;
		this.Button41.Name = "Button41";
		System.Windows.Forms.Button button82 = this.Button41;
		size = new System.Drawing.Size(55, 19);
		button82.Size = size;
		this.Button41.TabIndex = 26;
		this.Button41.Text = "Elemento 38";
		this.Button41.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button41.UseVisualStyleBackColor = true;
		this.Button41.Visible = false;
		this.Button42.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button42.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button83 = this.Button42;
		location = new System.Drawing.Point(-1, 32);
		button83.Location = location;
		this.Button42.Name = "Button42";
		System.Windows.Forms.Button button84 = this.Button42;
		size = new System.Drawing.Size(55, 19);
		button84.Size = size;
		this.Button42.TabIndex = 27;
		this.Button42.Text = "Elemento 39";
		this.Button42.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button42.UseVisualStyleBackColor = true;
		this.Button42.Visible = false;
		this.Button43.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button43.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button43.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button85 = this.Button43;
		location = new System.Drawing.Point(-1, -1);
		button85.Location = location;
		this.Button43.Name = "Button43";
		System.Windows.Forms.Button button86 = this.Button43;
		size = new System.Drawing.Size(55, 19);
		button86.Size = size;
		this.Button43.TabIndex = 25;
		this.Button43.Text = "Elemento 40";
		this.Button43.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button43.UseVisualStyleBackColor = true;
		this.Button43.Visible = false;
		this.TBTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBTitulo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTitulo = this.TBTitulo;
		location = new System.Drawing.Point(119, 14);
		tBTitulo.Location = location;
		this.TBTitulo.MaxLength = 50;
		this.TBTitulo.Name = "TBTitulo";
		System.Windows.Forms.TextBox tBTitulo2 = this.TBTitulo;
		size = new System.Drawing.Size(371, 21);
		tBTitulo2.Size = size;
		this.TBTitulo.TabIndex = 97;
		this.Label44.AutoSize = true;
		this.Label44.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label101 = this.Label44;
		location = new System.Drawing.Point(75, 19);
		label101.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label102 = this.Label44;
		size = new System.Drawing.Size(38, 13);
		label102.Size = size;
		this.Label44.TabIndex = 96;
		this.Label44.Text = "Título";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.MSPrincipal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu56_FormatoListados";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Parametrización de Listados]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.PLisR.ResumeLayout(false);
		this.PLisR.PerformLayout();
		this._PanelLis.ResumeLayout(false);
		this.PLisL.ResumeLayout(false);
		this.PLisL.PerformLayout();
		this.GBL.ResumeLayout(false);
		this.GBL.PerformLayout();
		this.PLisB.ResumeLayout(false);
		this.PLisB.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ParametrizacionForRec_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Formatos de Listados]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Formatos de Listados]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		OcultarElementos();
		CHNoVisiblesL.Checked = true;
		LeerMaximos();
		LeerComponentes("C");
		LeerComponentes("L");
		if (Operators.CompareString(Strings.Mid(perfil, 34, 1), "1", TextCompare: false) == 0)
		{
			BModificarL.Enabled = true;
		}
		else
		{
			BModificarL.Enabled = false;
		}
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

	private void ParamRec_Activated(object sender, EventArgs e)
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
				TSMIListados.Enabled = false;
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

	private void LeerMaximos()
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
				string[] array = oleDbDataReader["listado1"].ToString().Split('|');
				TBHTL.Text = array[0];
				CBSep.Text = array[1];
				if (Information.UBound(array) >= 2)
				{
					TBFY.Text = array[2];
				}
				else
				{
					TBFY.Text = "12";
				}
				if (Information.UBound(array) >= 3)
				{
					TBTitulo.Text = array[3];
				}
				else
				{
					TBTitulo.Text = "";
				}
			}
		}
	}

	private void LeerComponentes(string seccion)
	{
		if (Operators.CompareString(seccion, "C", TextCompare: false) == 0)
		{
			CBOrigenL.Items.Clear();
			CBOrigenLD.Items.Clear();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE listado> 0 ORDER BY nombre", oleDbConnection);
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
					if (Conversions.ToInteger(oleDbDataReader["listado"]) == 10)
					{
						CBOrigenL.Items.Add(oleDbDataReader["nombre"].ToString());
					}
					if (Conversions.ToInteger(oleDbDataReader["listado"]) == 11)
					{
						CBOrigenLD.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
				return;
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= '" + seccion + "' ORDER BY elemento", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				bool flag = false;
				while (oleDbDataReader2.Read())
				{
					elemento = Conversions.ToInteger(oleDbDataReader2["elemento"]);
					itipoele[elemento] = oleDbDataReader2["tipo"].ToString();
					iposicionx[elemento] = Conversions.ToInteger(oleDbDataReader2["posicionx"]);
					iposiciony[elemento] = Conversions.ToInteger(oleDbDataReader2["posiciony"]);
					iajustex[elemento] = (byte)Conversions.ToInteger(oleDbDataReader2["ajustex"]);
					iajustey[elemento] = (byte)Conversions.ToInteger(oleDbDataReader2["ajustey"]);
					ivisible[elemento] = (byte)Conversions.ToInteger(oleDbDataReader2["habilitado"]);
					string text = oleDbDataReader2["formato"].ToString();
					if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
					{
						inombre[elemento] = oleDbDataReader2["nombre"].ToString();
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itipo[elemento] = Strings.Mid(text, 1, 10).Trim();
							ifuente[elemento] = Strings.Mid(text, 11, 10).Trim();
							itamano[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 21, 2));
							icentrado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 24, 1));
						}
					}
					if ((Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
					{
						iubicacion[elemento] = oleDbDataReader2["numero"].ToString();
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itipo[elemento] = Strings.Mid(text, 1, 10).Trim();
							ifuente[elemento] = Strings.Mid(text, 11, 10).Trim();
							itamano[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 21, 2));
							isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							itipoc[elemento] = Strings.Mid(text, 25, 10).Trim();
							ifuentec[elemento] = Strings.Mid(text, 35, 10).Trim();
							itamanoc[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 45, 2));
							isubrayadoc[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 47, 1));
							if ((Operators.CompareString(Strings.Mid(text, 48, 2), "", TextCompare: false) == 0) | !Versioned.IsNumeric(Strings.Mid(text, 48, 2)))
							{
								isepx[elemento] = 10;
							}
							else
							{
								isepx[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 48, 2));
							}
							iposicionc[elemento] = Strings.Mid(text, 50, 1);
						}
					}
					if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0)
					{
						inombre[elemento] = oleDbDataReader2["nombre"].ToString();
						itipo[elemento] = Strings.Mid(text, 1, 8);
						if (Versioned.IsNumeric(Strings.Mid(text, 9, 3)))
						{
							iancho[elemento] = Conversions.ToInteger(Strings.Mid(text, 9, 3).Trim());
						}
						if (Versioned.IsNumeric(Strings.Mid(text, 12, 3)))
						{
							igrosor[elemento] = Strings.Mid(text, 12, 3).Trim();
						}
					}
					bool flag2 = true;
					if ((Operators.CompareString(seccion, "L", TextCompare: false) == 0) & !CHNoVisiblesL.Checked & (ivisible[elemento] == 0))
					{
						flag2 = false;
					}
					if (flag2)
					{
						if ((Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0))
						{
							MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], inombre[elemento]);
						}
						if ((Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
						{
							MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], icontenido[elemento]);
						}
					}
					else
					{
						OcultarElemento(elemento);
					}
				}
			}
		}
	}

	private void MostrarElementoB(int item, byte corX, byte corY, string nombre)
	{
		checked
		{
			int num = (corX - 1) * 55;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 21:
			{
				Button21.Visible = true;
				Button button8 = Button21;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button21.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button21.Text = nombre;
				}
				break;
			}
			case 22:
			{
				Button22.Visible = true;
				Button button16 = Button22;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button22.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button22.Text = nombre;
				}
				break;
			}
			case 23:
			{
				Button23.Visible = true;
				Button button20 = Button23;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button23.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button23.Text = nombre;
				}
				break;
			}
			case 24:
			{
				Button24.Visible = true;
				Button button12 = Button24;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button24.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button24.Text = nombre;
				}
				break;
			}
			case 25:
			{
				Button25.Visible = true;
				Button button4 = Button25;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button25.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button25.Text = nombre;
				}
				break;
			}
			case 26:
			{
				Button26.Visible = true;
				Button button18 = Button26;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button26.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button26.Text = nombre;
				}
				break;
			}
			case 27:
			{
				Button27.Visible = true;
				Button button14 = Button27;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button27.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button27.Text = nombre;
				}
				break;
			}
			case 28:
			{
				Button28.Visible = true;
				Button button10 = Button28;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button28.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button28.Text = nombre;
				}
				break;
			}
			case 29:
			{
				Button29.Visible = true;
				Button button6 = Button29;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button29.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button29.Text = nombre;
				}
				break;
			}
			case 30:
			{
				Button30.Visible = true;
				Button button2 = Button30;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button30.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button30.Text = nombre;
				}
				break;
			}
			case 31:
			{
				Button31.Visible = true;
				Button button19 = Button31;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button31.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button31.Text = nombre;
				}
				break;
			}
			case 32:
			{
				Button32.Visible = true;
				Button button17 = Button32;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button32.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button32.Text = nombre;
				}
				break;
			}
			case 33:
			{
				Button33.Visible = true;
				Button button15 = Button33;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button33.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button33.Text = nombre;
				}
				break;
			}
			case 34:
			{
				Button34.Visible = true;
				Button button13 = Button34;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button34.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button34.Text = nombre;
				}
				break;
			}
			case 35:
			{
				Button35.Visible = true;
				Button button11 = Button35;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button35.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button35.Text = nombre;
				}
				break;
			}
			case 36:
			{
				Button36.Visible = true;
				Button button9 = Button36;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button36.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button36.Text = nombre;
				}
				break;
			}
			case 37:
			{
				Button37.Visible = true;
				Button button7 = Button37;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button37.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button37.Text = nombre;
				}
				break;
			}
			case 38:
			{
				Button38.Visible = true;
				Button button5 = Button38;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button38.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button38.Text = nombre;
				}
				break;
			}
			case 39:
			{
				Button39.Visible = true;
				Button button3 = Button39;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button39.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button39.Text = nombre;
				}
				break;
			}
			case 40:
			{
				Button40.Visible = true;
				Button button = Button40;
				Point location = new Point(num, num2);
				button.Location = location;
				Button40.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button40.Text = nombre;
				}
				break;
			}
			}
		}
	}

	public void OcultarElementos()
	{
		Button21.Visible = false;
		Button22.Visible = false;
		Button23.Visible = false;
		Button24.Visible = false;
		Button25.Visible = false;
		Button26.Visible = false;
		Button27.Visible = false;
		Button28.Visible = false;
		Button29.Visible = false;
		Button30.Visible = false;
		Button31.Visible = false;
		Button32.Visible = false;
		Button33.Visible = false;
		Button34.Visible = false;
		Button35.Visible = false;
		Button36.Visible = false;
		Button37.Visible = false;
		Button38.Visible = false;
		Button39.Visible = false;
		Button40.Visible = false;
	}

	private void OcultarElemento(int item)
	{
		switch (item)
		{
		case 21:
			Button21.Visible = false;
			break;
		case 22:
			Button22.Visible = false;
			break;
		case 23:
			Button23.Visible = false;
			break;
		case 24:
			Button24.Visible = false;
			break;
		case 25:
			Button25.Visible = false;
			break;
		case 26:
			Button26.Visible = false;
			break;
		case 27:
			Button27.Visible = false;
			break;
		case 28:
			Button28.Visible = false;
			break;
		case 29:
			Button29.Visible = false;
			break;
		case 30:
			Button30.Visible = false;
			break;
		case 31:
			Button31.Visible = false;
			break;
		case 32:
			Button32.Visible = false;
			break;
		case 33:
			Button33.Visible = false;
			break;
		case 34:
			Button34.Visible = false;
			break;
		case 35:
			Button35.Visible = false;
			break;
		case 36:
			Button36.Visible = false;
			break;
		case 37:
			Button37.Visible = false;
			break;
		case 38:
			Button38.Visible = false;
			break;
		case 39:
			Button39.Visible = false;
			break;
		case 40:
			Button40.Visible = false;
			break;
		}
	}

	private void LeerComponenteB(int ele)
	{
		LPropiedadesL.Text = "Propiedades de Elemento " + ele;
		if (ele < 36)
		{
			Panel pLisB = PLisB;
			Point location = new Point(594, 42);
			pLisB.Location = location;
			PLisB.Visible = true;
			PLisR.Visible = false;
			PLisL.Visible = false;
			TBXBLis.Text = Strings.Format(iposicionx[ele], "00");
			TBYBLis.Text = Strings.Format(iposiciony[ele], "00");
			CBXBLis.Text = Conversions.ToString(iajustex[ele]);
			CBYBLis.Text = Conversions.ToString(iajustey[ele]);
			TBContenidoBLis.Text = icontenido[ele];
			CBFuenteBLis.Text = ifuente[ele];
			CBTipoBLis.Text = itipo[ele];
			CBTamanoBLis.Text = Conversions.ToString(itamano[ele]);
			if (icentrado[ele] == 0)
			{
				CHCentradoBLis.Checked = false;
			}
			else
			{
				CHCentradoBLis.Checked = true;
			}
			if (isubrayado[ele] == 0)
			{
				CHSubrayadoBLis.Checked = false;
			}
			else
			{
				CHSubrayadoBLis.Checked = true;
			}
			if (ivisible[ele] == 0)
			{
				CHVisibleBLis.Checked = false;
			}
			else
			{
				CHVisibleBLis.Checked = true;
			}
		}
		else
		{
			Panel pLisL = PLisL;
			Point location = new Point(594, 42);
			pLisL.Location = location;
			PLisB.Visible = false;
			PLisR.Visible = false;
			PLisL.Visible = true;
			TBAnchoLis.Text = Conversions.ToString(iancho[ele]);
			TBAltoLis.Text = igrosor[ele];
			if ((Operators.CompareString(TBAltoLis.Text, "1", TextCompare: false) == 0) | (Operators.CompareString(TBAltoLis.Text, "001", TextCompare: false) == 0))
			{
				TBFormaLis.Text = "Línea";
			}
			else
			{
				TBFormaLis.Text = "Marco";
			}
			CBTipoLis.Text = itipo[ele];
			if (ivisible[ele] == 0)
			{
				CHVisibleLLis.Checked = false;
			}
			else
			{
				CHVisibleLLis.Checked = true;
			}
		}
	}

	private void LeerComponenteR(int ele)
	{
		if ((ele >= 38) & (ele <= 40))
		{
			CBOrigenL.Visible = false;
			CBOrigenLD.Visible = true;
		}
		else
		{
			CBOrigenL.Visible = true;
			CBOrigenLD.Visible = false;
		}
		LPropiedadesL.Text = "Propiedades de Elemento " + ele;
		Panel pLisR = PLisR;
		Point location = new Point(594, 42);
		pLisR.Location = location;
		PLisB.Visible = false;
		PLisR.Visible = true;
		PLisL.Visible = false;
		TBXRLis.Text = Strings.Format(iposicionx[ele], "00");
		TBYRLis.Text = Strings.Format(iposiciony[ele], "00");
		CBXRLis.Text = Conversions.ToString(iajustex[ele]);
		CBYRLis.Text = Conversions.ToString(iajustey[ele]);
		if (CBOrigenL.Visible)
		{
			CBOrigenL.Text = NombreDe(iubicacion[ele]);
		}
		if (CBOrigenLD.Visible)
		{
			CBOrigenLD.Text = NombreDe(iubicacion[ele]);
		}
		TBContenidoRLis.Text = icontenido[ele];
		CBFuenteRLisA.Text = ifuente[ele];
		CBTipoRLisA.Text = itipo[ele];
		CBTamanoRLisA.Text = Conversions.ToString(itamano[ele]);
		CBFuenteRLisB.Text = ifuentec[ele];
		CBTipoRLisB.Text = itipoc[ele];
		CBTamanoRLisB.Text = Conversions.ToString(itamanoc[ele]);
		if (isubrayado[ele] == 0)
		{
			CHSubrayadoRLisA.Checked = false;
		}
		else
		{
			CHSubrayadoRLisA.Checked = true;
		}
		if (isubrayadoc[ele] == 0)
		{
			CHSubrayadoRLisB.Checked = false;
		}
		else
		{
			CHSubrayadoRLisB.Checked = true;
		}
		if (ivisible[ele] == 0)
		{
			CHVisibleRLisA.Checked = false;
			CHVisibleRLisB.Checked = false;
		}
		if (ivisible[ele] == 1)
		{
			CHVisibleRLisA.Checked = true;
			CHVisibleRLisB.Checked = false;
		}
		if (ivisible[ele] == 2)
		{
			CHVisibleRLisA.Checked = false;
			CHVisibleRLisB.Checked = true;
		}
		if (ivisible[ele] == 3)
		{
			CHVisibleRLisA.Checked = true;
			CHVisibleRLisB.Checked = true;
		}
		CBSepL.Text = Conversions.ToString(isepx[ele]);
		if (Operators.CompareString(iposicionc[ele], "V", TextCompare: false) == 0)
		{
			CBUbicacionL.Text = "Abajo";
		}
		else
		{
			CBUbicacionL.Text = "Al lado";
		}
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void PanelLis_DragOver(object sender, DragEventArgs e)
	{
		int num = 40;
		int num2 = 130;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) != 0)
		{
			return;
		}
		elemento = Conversions.ToInteger(Strings.Right(str, 2));
		checked
		{
			int num3 = (int)Math.Round(Conversion.Int((double)(e.X - num - Location.X) / 55.0));
			int num4 = (int)Math.Round(Conversion.Int((double)(e.Y - num2 - Location.Y) / 19.0));
			if (num3 > 9)
			{
				num3 = 9;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			if ((elemento <= 33) | (elemento == 36))
			{
				if (num4 > 2)
				{
					num4 = 2;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
			}
			else if (elemento > 36)
			{
				if (num4 > 8)
				{
					num4 = 8;
				}
				if (num4 < 3)
				{
					num4 = 3;
				}
			}
			else
			{
				if (num4 > 8)
				{
					num4 = 8;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
			}
			iposicionx[elemento] = num3 + 1;
			iposiciony[elemento] = num4 + 1;
			if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
			{
				MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
				LeerComponenteB(elemento);
			}
			if ((Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
			{
				MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
				LeerComponenteR(elemento);
			}
			if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0)
			{
				MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
			}
		}
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 2));
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		if ((elemento >= 34) & (elemento <= 37))
		{
			LeerComponenteB(elemento);
		}
		else
		{
			LeerComponenteR(elemento);
		}
		if (!BModificarL.Visible)
		{
			object[] array = new object[2];
			array[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Name", new object[0], null, null, null));
			array[1] = DragDropEffects.Move;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, false };
			NewLateBinding.LateCall(sender, null, "DoDragDrop", array2, null, null, array3, IgnoreReturn: true);
			if (array3[0])
			{
				NewLateBinding.LateSetComplex(sender, null, "Name", new object[1] { RuntimeHelpers.GetObjectValue(array2[0]) }, null, null, OptimisticSet: true, RValueBase: false);
			}
		}
	}

	private void BModificarL_Click(object sender, EventArgs e)
	{
		PLisB.Enabled = true;
		PLisR.Enabled = true;
		PLisL.Enabled = true;
		GBL.Enabled = true;
		CHNoVisiblesL.Visible = false;
		BModificarL.Visible = false;
		BAceptarL.Visible = true;
		BCancelarL.Visible = true;
	}

	private void BAceptarL_Click(object sender, EventArgs e)
	{
		int num = 21;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text = "UPDATE elementosinfL SET ";
			text = text + "posicionx= " + Conversions.ToString(iposicionx[num]) + ", posiciony= " + Conversions.ToString(iposiciony[num]) + ", ajustex= " + Conversions.ToString(iajustex[num]) + ", ajustey= " + Conversions.ToString(iajustey[num]) + ", ";
			if (Operators.CompareString(itipoele[num], "T", TextCompare: false) == 0)
			{
				string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + icentrado[num] + isubrayado[num];
				text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', ";
			}
			if ((Operators.CompareString(itipoele[num], "R", TextCompare: false) == 0) | (Operators.CompareString(itipoele[num], "D", TextCompare: false) == 0))
			{
				string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + isubrayado[num] + "|" + Strings.Left(itipoc[num] + "          ", 10) + Strings.Left(ifuentec[num] + "          ", 10) + Strings.Format(itamanoc[num], "00") + isubrayadoc[num] + Strings.Format(isepx[num], "00") + iposicionc[num];
				text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', numero= " + iubicacion[num] + ", ";
			}
			if (Operators.CompareString(itipoele[num], "L", TextCompare: false) == 0)
			{
				string text2 = Strings.Left(itipo[num] + "        ", 8) + Strings.Format(iancho[num], "000") + Strings.Format(Conversion.Val(igrosor[num]), "000");
				text = text + "formato= '" + text2 + "', ";
			}
			text = text + "habilitado= " + Conversions.ToString(ivisible[num]) + " WHERE seccion= 'L' AND elemento= " + Conversions.ToString(num);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 40;
		}
		while (num2 <= num3);
		if (!Versioned.IsNumeric(TBHTL.Text))
		{
			TBHTL.Text = "50";
		}
		if (!Versioned.IsNumeric(TBFY.Text))
		{
			TBFY.Text = "12";
		}
		string text3 = TBHTL.Text + "|" + CBSep.Text + "|" + TBFY.Text + "|" + TBTitulo.Text;
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE parametrosgloL SET listado1= '" + text3 + "'", oleDbConnection2);
		object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		PLisB.Enabled = false;
		PLisR.Enabled = false;
		PLisL.Enabled = false;
		GBL.Enabled = false;
		CHNoVisiblesL.Visible = true;
		BModificarL.Visible = true;
		BAceptarL.Visible = false;
		BCancelarL.Visible = false;
		LeerComponentes("L");
	}

	private void BCancelarL_Click(object sender, EventArgs e)
	{
		PLisB.Enabled = false;
		PLisR.Enabled = false;
		PLisL.Enabled = false;
		GBL.Enabled = false;
		CHNoVisiblesL.Visible = true;
		BModificarL.Visible = true;
		BAceptarL.Visible = false;
		BCancelarL.Visible = false;
		LeerComponentes("L");
	}

	private void TBAnchoLis_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBContenidoBLis_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoBLis.Text;
	}

	private void TBContenidoRLis_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoRLis.Text;
	}

	private void CBOrigenL_SelectedIndexChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = NumeroDe(CBOrigenL.Text);
	}

	private void CBOrigenLD_SelectedIndexChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = NumeroDe(CBOrigenLD.Text);
	}

	private void CBXBLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXBLis.Text);
	}

	private void CBXRLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXRLis.Text);
	}

	private void CBYBLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYBLis.Text);
	}

	private void CBYRLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYRLis.Text);
	}

	private void CBFuenteBLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteBLis.Text;
	}

	private void CBFuenteRLisA_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteRLisA.Text;
	}

	private void CBFuenteRLisB_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuentec[elemento] = CBFuenteRLisB.Text;
	}

	private void CBTipoBLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoBLis.Text;
	}

	private void CBTipoRLisA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoRLisA.Text;
	}

	private void CBTipoRLisB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipoc[elemento] = CBTipoRLisB.Text;
	}

	private void CBTamanoBLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToByte(CBTamanoBLis.Text);
	}

	private void CBTamanoRLisA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToByte(CBTamanoRLisA.Text);
	}

	private void CBTamanoRLisB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamanoc[elemento] = Conversions.ToByte(CBTamanoRLisB.Text);
	}

	private void CHCentradoBLis_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCentradoBLis.Checked)
		{
			icentrado[elemento] = 1;
		}
		else
		{
			icentrado[elemento] = 0;
		}
	}

	private void CHSubrayadoBLis_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoBLis.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoRLisA_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoRLisA.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoRLisB_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoRLisB.Checked)
		{
			isubrayadoc[elemento] = 1;
		}
		else
		{
			isubrayadoc[elemento] = 0;
		}
	}

	private void CBSepL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBSepL.Text, "", TextCompare: false) == 0)
		{
			isepx[elemento] = 0;
		}
		else
		{
			isepx[elemento] = Conversions.ToByte(CBSepL.Text);
		}
	}

	private void CBUbicacionL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBUbicacionL.Text, "Abajo", TextCompare: false) == 0)
		{
			iposicionc[elemento] = "V";
		}
		else
		{
			iposicionc[elemento] = "H";
		}
	}

	private void CBTipoLis_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoLis.Text;
	}

	private void HSALis_Scroll(object sender, ScrollEventArgs e)
	{
	}

	private void VSALis_Scroll(object sender, ScrollEventArgs e)
	{
	}

	private void TBAnchoLis_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAnchoLis.Text))
		{
			iancho[elemento] = Conversions.ToInteger(TBAnchoLis.Text);
		}
	}

	private void TBAltoLis_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAltoLis.Text))
		{
			igrosor[elemento] = Conversions.ToString(Conversions.ToInteger(TBAltoLis.Text));
		}
	}

	private void CHVisibleBLis_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleBLis.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleRLisA_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleRLisA.Checked & !CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleRLisA.Checked & !CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleRLisA.Checked & CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleRLisA.Checked & CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleRLisB_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleRLisA.Checked & !CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleRLisA.Checked & !CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleRLisA.Checked & CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleRLisA.Checked & CHVisibleRLisB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleLLis_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleLLis.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHNoVisiblesL_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes("L");
	}

	public string NombreDe(string numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM elementosdefL WHERE numero= " + numero, oleDbConnection);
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

	public string NumeroDe(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["numero"].ToString();
			}
			return Conversions.ToString(0);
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
