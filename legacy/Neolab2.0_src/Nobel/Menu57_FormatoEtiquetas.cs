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
public class Menu57_FormatoEtiquetas : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBFormatoN")]
	private GroupBox _GBFormatoN;

	[AccessedThroughProperty("CHNoVisibles1")]
	private CheckBox _CHNoVisibles1;

	[AccessedThroughProperty("PTexto1")]
	private Panel _PTexto1;

	[AccessedThroughProperty("CBOrienTxt1")]
	private ComboBox _CBOrienTxt1;

	[AccessedThroughProperty("Label70")]
	private Label _Label70;

	[AccessedThroughProperty("Label71")]
	private Label _Label71;

	[AccessedThroughProperty("Label72")]
	private Label _Label72;

	[AccessedThroughProperty("Label73")]
	private Label _Label73;

	[AccessedThroughProperty("TBYTxt1")]
	private TextBox _TBYTxt1;

	[AccessedThroughProperty("CHVisibleTxt1")]
	private CheckBox _CHVisibleTxt1;

	[AccessedThroughProperty("TBXTxt1")]
	private TextBox _TBXTxt1;

	[AccessedThroughProperty("CBGxTxt1")]
	private ComboBox _CBGxTxt1;

	[AccessedThroughProperty("Label75")]
	private Label _Label75;

	[AccessedThroughProperty("LPropiedades1")]
	private Label _LPropiedades1;

	[AccessedThroughProperty("PCodigo1")]
	private Panel _PCodigo1;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBYCod1")]
	private TextBox _TBYCod1;

	[AccessedThroughProperty("CHVisibleCod1")]
	private CheckBox _CHVisibleCod1;

	[AccessedThroughProperty("CHLCod1")]
	private CheckBox _CHLCod1;

	[AccessedThroughProperty("TBXCod1")]
	private TextBox _TBXCod1;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("CBConTxt1")]
	private ComboBox _CBConTxt1;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("BCancelarE1")]
	private Button _BCancelarE1;

	[AccessedThroughProperty("BModificarE1")]
	private Button _BModificarE1;

	[AccessedThroughProperty("BAceptarE1")]
	private Button _BAceptarE1;

	[AccessedThroughProperty("PanelE1")]
	private Panel _PanelE1;

	[AccessedThroughProperty("Button06")]
	private Button _Button06;

	[AccessedThroughProperty("Button00")]
	private Button _Button00;

	[AccessedThroughProperty("Button05")]
	private Button _Button05;

	[AccessedThroughProperty("Button03")]
	private Button _Button03;

	[AccessedThroughProperty("Button04")]
	private Button _Button04;

	[AccessedThroughProperty("Button02")]
	private Button _Button02;

	[AccessedThroughProperty("Button01")]
	private Button _Button01;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBGyTxt1")]
	private ComboBox _CBGyTxt1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBCharTxt1")]
	private TextBox _TBCharTxt1;

	[AccessedThroughProperty("TBDCod1")]
	private TextBox _TBDCod1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBACod1")]
	private TextBox _TBACod1;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CBGCod1")]
	private ComboBox _CBGCod1;

	[AccessedThroughProperty("Button09")]
	private Button _Button09;

	[AccessedThroughProperty("Button08")]
	private Button _Button08;

	[AccessedThroughProperty("Button07")]
	private Button _Button07;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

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

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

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

	[AccessedThroughProperty("GBFormato")]
	private GroupBox _GBFormato;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BSelec")]
	private Button _BSelec;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("HSXc")]
	private HScrollBar _HSXc;

	[AccessedThroughProperty("VSYc")]
	private VScrollBar _VSYc;

	[AccessedThroughProperty("VSYt")]
	private VScrollBar _VSYt;

	[AccessedThroughProperty("HSXt")]
	private HScrollBar _HSXt;

	[AccessedThroughProperty("BAjustar")]
	private Button _BAjustar;

	[AccessedThroughProperty("CBZoom")]
	private ComboBox _CBZoom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("VScrollBar1")]
	private VScrollBar _VScrollBar1;

	[AccessedThroughProperty("HScrollBar1")]
	private HScrollBar _HScrollBar1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("ComboBox3")]
	private ComboBox _ComboBox3;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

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

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("VScrollBar3")]
	private VScrollBar _VScrollBar3;

	[AccessedThroughProperty("HScrollBar3")]
	private HScrollBar _HScrollBar3;

	[AccessedThroughProperty("ComboBox6")]
	private ComboBox _ComboBox6;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("ComboBox7")]
	private ComboBox _ComboBox7;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("CheckBox6")]
	private CheckBox _CheckBox6;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("Button15")]
	private Button _Button15;

	[AccessedThroughProperty("Button16")]
	private Button _Button16;

	[AccessedThroughProperty("Panel6")]
	private Panel _Panel6;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("VSY1")]
	private VScrollBar _VSY1;

	[AccessedThroughProperty("HSX1")]
	private HScrollBar _HSX1;

	[AccessedThroughProperty("VScrollBar5")]
	private VScrollBar _VScrollBar5;

	[AccessedThroughProperty("HScrollBar5")]
	private HScrollBar _HScrollBar5;

	[AccessedThroughProperty("VScrollBar4")]
	private VScrollBar _VScrollBar4;

	[AccessedThroughProperty("HScrollBar4")]
	private HScrollBar _HScrollBar4;

	[AccessedThroughProperty("BRecopilar")]
	private Button _BRecopilar;

	private const int pasoXB = 1;

	private const int pasoYB = 1;

	private string servidorlab;

	private string perfil;

	private int divisor;

	private int elemento;

	private int fto;

	private int maximo;

	private bool admin;

	private Color colorelemento;

	private int[] iposicionx;

	private int[] iposiciony;

	private string[] itipoele;

	private byte[] ivisible;

	private byte[] iorien;

	private byte[] ilargo;

	private byte[] ilegible;

	private int[] ialtura;

	private string[] igrosorx;

	private string[] igrosory;

	private int[] icontenido;

	private int[] mposicionx;

	private int[] mposiciony;

	private string[] mtipoele;

	private byte[] mvisible;

	private byte[] morien;

	private byte[] mlargo;

	private byte[] mlegible;

	private int[] maltura;

	private string[] mgrosorx;

	private string[] mgrosory;

	private int[] mcontenido;

	internal virtual GroupBox GBFormatoN
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBFormatoN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBFormatoN = value;
		}
	}

	internal virtual CheckBox CHNoVisibles1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisibles1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisibles1 != null)
			{
				_CHNoVisibles1.CheckedChanged -= CHNoVisiblesCod1_CheckedChanged;
			}
			_CHNoVisibles1 = value;
			if (_CHNoVisibles1 != null)
			{
				_CHNoVisibles1.CheckedChanged += CHNoVisiblesCod1_CheckedChanged;
			}
		}
	}

	internal virtual Panel PTexto1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PTexto1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PTexto1 = value;
		}
	}

	internal virtual ComboBox CBOrienTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrienTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrienTxt1 != null)
			{
				_CBOrienTxt1.SelectedIndexChanged -= CBOrienTxt1_SelectedIndexChanged;
			}
			_CBOrienTxt1 = value;
			if (_CBOrienTxt1 != null)
			{
				_CBOrienTxt1.SelectedIndexChanged += CBOrienTxt1_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label70
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label70;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label70 = value;
		}
	}

	internal virtual Label Label71
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label71;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label71 = value;
		}
	}

	internal virtual Label Label72
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label72 = value;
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

	internal virtual TextBox TBYTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYTxt1 = value;
		}
	}

	internal virtual CheckBox CHVisibleTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleTxt1 != null)
			{
				_CHVisibleTxt1.CheckedChanged -= CHVisibleTxt1_CheckedChanged;
			}
			_CHVisibleTxt1 = value;
			if (_CHVisibleTxt1 != null)
			{
				_CHVisibleTxt1.CheckedChanged += CHVisibleTxt1_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBXTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXTxt1 = value;
		}
	}

	internal virtual ComboBox CBGxTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBGxTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBGxTxt1 != null)
			{
				_CBGxTxt1.SelectedIndexChanged -= CBGxTxt1_SelectedIndexChanged;
			}
			_CBGxTxt1 = value;
			if (_CBGxTxt1 != null)
			{
				_CBGxTxt1.SelectedIndexChanged += CBGxTxt1_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label75
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label75;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label75 = value;
		}
	}

	internal virtual Label LPropiedades1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedades1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedades1 = value;
		}
	}

	internal virtual Panel PCodigo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PCodigo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PCodigo1 = value;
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

	internal virtual TextBox TBYCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYCod1 = value;
		}
	}

	internal virtual CheckBox CHVisibleCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleCod1 != null)
			{
				_CHVisibleCod1.CheckedChanged -= CHVisibleCod1_CheckedChanged;
			}
			_CHVisibleCod1 = value;
			if (_CHVisibleCod1 != null)
			{
				_CHVisibleCod1.CheckedChanged += CHVisibleCod1_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHLCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHLCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHLCod1 != null)
			{
				_CHLCod1.CheckedChanged -= CHLCod1_CheckedChanged;
			}
			_CHLCod1 = value;
			if (_CHLCod1 != null)
			{
				_CHLCod1.CheckedChanged += CHLCod1_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBXCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXCod1 = value;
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

	internal virtual ComboBox CBConTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBConTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBConTxt1 != null)
			{
				_CBConTxt1.SelectedIndexChanged -= CBConTxt1_SelectedIndexChanged;
			}
			_CBConTxt1 = value;
			if (_CBConTxt1 != null)
			{
				_CBConTxt1.SelectedIndexChanged += CBConTxt1_SelectedIndexChanged;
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

	internal virtual Button BCancelarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE1 != null)
			{
				_BCancelarE1.Click -= BCancelarE1_Click;
			}
			_BCancelarE1 = value;
			if (_BCancelarE1 != null)
			{
				_BCancelarE1.Click += BCancelarE1_Click;
			}
		}
	}

	internal virtual Button BModificarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE1 != null)
			{
				_BModificarE1.Click -= BModificarE1_Click;
			}
			_BModificarE1 = value;
			if (_BModificarE1 != null)
			{
				_BModificarE1.Click += BModificarE1_Click;
			}
		}
	}

	internal virtual Button BAceptarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE1 != null)
			{
				_BAceptarE1.Click -= BAceptarE1_Click;
			}
			_BAceptarE1 = value;
			if (_BAceptarE1 != null)
			{
				_BAceptarE1.Click += BAceptarE1_Click;
			}
		}
	}

	internal virtual Panel PanelE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelE1 != null)
			{
				_PanelE1.DragOver -= PanelE1_DragOver;
				_PanelE1.DragEnter -= PanelE_DragEnter;
			}
			_PanelE1 = value;
			if (_PanelE1 != null)
			{
				_PanelE1.DragOver += PanelE1_DragOver;
				_PanelE1.DragEnter += PanelE_DragEnter;
			}
		}
	}

	internal virtual Button Button06
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button06 != null)
			{
				_Button06.MouseDown -= Buttons_MouseDown;
			}
			_Button06 = value;
			if (_Button06 != null)
			{
				_Button06.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button00
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button00;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button00 != null)
			{
				_Button00.MouseDown -= Buttons_MouseDown;
			}
			_Button00 = value;
			if (_Button00 != null)
			{
				_Button00.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button05
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button05 != null)
			{
				_Button05.MouseDown -= Buttons_MouseDown;
			}
			_Button05 = value;
			if (_Button05 != null)
			{
				_Button05.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button03
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button03 != null)
			{
				_Button03.MouseDown -= Buttons_MouseDown;
			}
			_Button03 = value;
			if (_Button03 != null)
			{
				_Button03.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button04
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button04 != null)
			{
				_Button04.MouseDown -= Buttons_MouseDown;
			}
			_Button04 = value;
			if (_Button04 != null)
			{
				_Button04.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button02
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button02 != null)
			{
				_Button02.MouseDown -= Buttons_MouseDown;
			}
			_Button02 = value;
			if (_Button02 != null)
			{
				_Button02.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button01
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button01 != null)
			{
				_Button01.MouseDown -= Buttons_MouseDown;
			}
			_Button01 = value;
			if (_Button01 != null)
			{
				_Button01.MouseDown += Buttons_MouseDown;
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

	internal virtual ComboBox CBGyTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBGyTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBGyTxt1 != null)
			{
				_CBGyTxt1.SelectedIndexChanged -= CBGyTxt1_SelectedIndexChanged;
			}
			_CBGyTxt1 = value;
			if (_CBGyTxt1 != null)
			{
				_CBGyTxt1.SelectedIndexChanged += CBGyTxt1_SelectedIndexChanged;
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

	internal virtual TextBox TBCharTxt1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCharTxt1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCharTxt1 != null)
			{
				_TBCharTxt1.TextChanged -= TBCharTxt1_TextChanged;
			}
			_TBCharTxt1 = value;
			if (_TBCharTxt1 != null)
			{
				_TBCharTxt1.TextChanged += TBCharTxt1_TextChanged;
			}
		}
	}

	internal virtual TextBox TBDCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBDCod1 != null)
			{
				_TBDCod1.TextChanged -= TBDCod1_TextChanged;
			}
			_TBDCod1 = value;
			if (_TBDCod1 != null)
			{
				_TBDCod1.TextChanged += TBDCod1_TextChanged;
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

	internal virtual TextBox TBACod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBACod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBACod1 != null)
			{
				_TBACod1.TextChanged -= TBACod1_TextChanged;
			}
			_TBACod1 = value;
			if (_TBACod1 != null)
			{
				_TBACod1.TextChanged += TBACod1_TextChanged;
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

	internal virtual ComboBox CBGCod1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBGCod1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBGCod1 != null)
			{
				_CBGCod1.SelectedIndexChanged -= CBGCod1_SelectedIndexChanged;
			}
			_CBGCod1 = value;
			if (_CBGCod1 != null)
			{
				_CBGCod1.SelectedIndexChanged += CBGCod1_SelectedIndexChanged;
			}
		}
	}

	internal virtual Button Button09
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button09 != null)
			{
				_Button09.MouseDown -= Buttons_MouseDown;
			}
			_Button09 = value;
			if (_Button09 != null)
			{
				_Button09.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button08
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button08 != null)
			{
				_Button08.MouseDown -= Buttons_MouseDown;
			}
			_Button08 = value;
			if (_Button08 != null)
			{
				_Button08.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button07
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button07 != null)
			{
				_Button07.MouseDown -= Buttons_MouseDown;
			}
			_Button07 = value;
			if (_Button07 != null)
			{
				_Button07.MouseDown += Buttons_MouseDown;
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

	internal virtual GroupBox GBFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBFormato = value;
		}
	}

	internal virtual Button BEliminar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminar != null)
			{
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
			}
		}
	}

	internal virtual Button BCrear
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrear != null)
			{
				_BCrear.Click -= BCrear_Click;
			}
			_BCrear = value;
			if (_BCrear != null)
			{
				_BCrear.Click += BCrear_Click;
			}
		}
	}

	internal virtual Button BSelec
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSelec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSelec != null)
			{
				_BSelec.Click -= BSelec_Click;
			}
			_BSelec = value;
			if (_BSelec != null)
			{
				_BSelec.Click += BSelec_Click;
			}
		}
	}

	internal virtual Label Label77
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label77;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label77 = value;
		}
	}

	internal virtual ComboBox CBFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormato = value;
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

	internal virtual HScrollBar HSXc
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSXc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_HSXc != null)
			{
				_HSXc.Scroll -= HSX_Scroll;
			}
			_HSXc = value;
			if (_HSXc != null)
			{
				_HSXc.Scroll += HSX_Scroll;
			}
		}
	}

	internal virtual VScrollBar VSYc
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSYc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_VSYc != null)
			{
				_VSYc.Scroll -= VSY_Scroll;
			}
			_VSYc = value;
			if (_VSYc != null)
			{
				_VSYc.Scroll += VSY_Scroll;
			}
		}
	}

	internal virtual VScrollBar VSYt
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSYt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_VSYt != null)
			{
				_VSYt.Scroll -= VSYt_Scroll;
			}
			_VSYt = value;
			if (_VSYt != null)
			{
				_VSYt.Scroll += VSYt_Scroll;
			}
		}
	}

	internal virtual HScrollBar HSXt
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSXt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_HSXt != null)
			{
				_HSXt.Scroll -= HSXt_Scroll;
			}
			_HSXt = value;
			if (_HSXt != null)
			{
				_HSXt.Scroll += HSXt_Scroll;
			}
		}
	}

	internal virtual Button BAjustar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAjustar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAjustar != null)
			{
				_BAjustar.Click -= BAjustar_Click;
			}
			_BAjustar = value;
			if (_BAjustar != null)
			{
				_BAjustar.Click += BAjustar_Click;
			}
		}
	}

	internal virtual ComboBox CBZoom
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBZoom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBZoom = value;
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

	internal virtual VScrollBar VScrollBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _VScrollBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VScrollBar1 = value;
		}
	}

	internal virtual HScrollBar HScrollBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _HScrollBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HScrollBar1 = value;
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

	internal virtual VScrollBar VScrollBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _VScrollBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VScrollBar3 = value;
		}
	}

	internal virtual HScrollBar HScrollBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _HScrollBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HScrollBar3 = value;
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

	internal virtual TextBox TextBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox8 = value;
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

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox9 = value;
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

	internal virtual TextBox TextBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox10 = value;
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

	internal virtual Panel Panel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel6 = value;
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
			_Button22 = value;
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
			_Button23 = value;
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
			_Button24 = value;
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
			_Button25 = value;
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
			_Button26 = value;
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

	internal virtual VScrollBar VSY1
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSY1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_VSY1 != null)
			{
				_VSY1.Scroll -= VSY1_Scroll;
			}
			_VSY1 = value;
			if (_VSY1 != null)
			{
				_VSY1.Scroll += VSY1_Scroll;
			}
		}
	}

	internal virtual HScrollBar HSX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_HSX1 != null)
			{
				_HSX1.Scroll -= HSX1_Scroll;
			}
			_HSX1 = value;
			if (_HSX1 != null)
			{
				_HSX1.Scroll += HSX1_Scroll;
			}
		}
	}

	internal virtual VScrollBar VScrollBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _VScrollBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VScrollBar5 = value;
		}
	}

	internal virtual HScrollBar HScrollBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _HScrollBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HScrollBar5 = value;
		}
	}

	internal virtual VScrollBar VScrollBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _VScrollBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VScrollBar4 = value;
		}
	}

	internal virtual HScrollBar HScrollBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _HScrollBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HScrollBar4 = value;
		}
	}

	internal virtual Button BRecopilar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecopilar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecopilar != null)
			{
				_BRecopilar.Click -= BRecopilar_Click;
			}
			_BRecopilar = value;
			if (_BRecopilar != null)
			{
				_BRecopilar.Click += BRecopilar_Click;
			}
		}
	}

	public Menu57_FormatoEtiquetas()
	{
		FormClosing += Me_FormClosing;
		Load += ParametrizacionForEti_Load;
		Activated += ParamEti_Activated;
		__ENCList.Add(new WeakReference(this));
		colorelemento = Color.MintCream;
		iposicionx = new int[10];
		iposiciony = new int[10];
		itipoele = new string[10];
		ivisible = new byte[10];
		iorien = new byte[10];
		ilargo = new byte[10];
		ilegible = new byte[10];
		ialtura = new int[10];
		igrosorx = new string[10];
		igrosory = new string[10];
		icontenido = new int[10];
		mposicionx = new int[10];
		mposiciony = new int[10];
		mtipoele = new string[10];
		mvisible = new byte[10];
		morien = new byte[10];
		mlargo = new byte[10];
		mlegible = new byte[10];
		maltura = new int[10];
		mgrosorx = new string[10];
		mgrosory = new string[10];
		mcontenido = new int[10];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu57_FormatoEtiquetas));
		this.GBFormatoN = new System.Windows.Forms.GroupBox();
		this.VScrollBar5 = new System.Windows.Forms.VScrollBar();
		this.HScrollBar5 = new System.Windows.Forms.HScrollBar();
		this.VScrollBar4 = new System.Windows.Forms.VScrollBar();
		this.HScrollBar4 = new System.Windows.Forms.HScrollBar();
		this._VSY1 = new System.Windows.Forms.VScrollBar();
		this._VSY1.Scroll += new System.Windows.Forms.ScrollEventHandler(this.VSY1_Scroll);
		this._HSX1 = new System.Windows.Forms.HScrollBar();
		this._HSX1.Scroll += new System.Windows.Forms.ScrollEventHandler(this.HSX1_Scroll);
		this.Panel4 = new System.Windows.Forms.Panel();
		this.VScrollBar3 = new System.Windows.Forms.VScrollBar();
		this.HScrollBar3 = new System.Windows.Forms.HScrollBar();
		this.ComboBox6 = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.TextBox8 = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.ComboBox7 = new System.Windows.Forms.ComboBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.ComboBox8 = new System.Windows.Forms.ComboBox();
		this.CheckBox5 = new System.Windows.Forms.CheckBox();
		this.TextBox10 = new System.Windows.Forms.TextBox();
		this.ComboBox9 = new System.Windows.Forms.ComboBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.CheckBox6 = new System.Windows.Forms.CheckBox();
		this.Label40 = new System.Windows.Forms.Label();
		this.Button14 = new System.Windows.Forms.Button();
		this.Button15 = new System.Windows.Forms.Button();
		this.Button16 = new System.Windows.Forms.Button();
		this.Panel6 = new System.Windows.Forms.Panel();
		this.Button17 = new System.Windows.Forms.Button();
		this.Button18 = new System.Windows.Forms.Button();
		this.Button19 = new System.Windows.Forms.Button();
		this.Button20 = new System.Windows.Forms.Button();
		this.Button22 = new System.Windows.Forms.Button();
		this.Button23 = new System.Windows.Forms.Button();
		this.Button24 = new System.Windows.Forms.Button();
		this.Button25 = new System.Windows.Forms.Button();
		this.Button26 = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.VScrollBar1 = new System.Windows.Forms.VScrollBar();
		this.HScrollBar1 = new System.Windows.Forms.HScrollBar();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.ComboBox3 = new System.Windows.Forms.ComboBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.ComboBox4 = new System.Windows.Forms.ComboBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button13 = new System.Windows.Forms.Button();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.PTexto1 = new System.Windows.Forms.Panel();
		this._VSYt = new System.Windows.Forms.VScrollBar();
		this._VSYt.Scroll += new System.Windows.Forms.ScrollEventHandler(this.VSYt_Scroll);
		this._HSXt = new System.Windows.Forms.HScrollBar();
		this._HSXt.Scroll += new System.Windows.Forms.ScrollEventHandler(this.HSXt_Scroll);
		this._CBGyTxt1 = new System.Windows.Forms.ComboBox();
		this._CBGyTxt1.SelectedIndexChanged += new System.EventHandler(this.CBGyTxt1_SelectedIndexChanged);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._TBCharTxt1 = new System.Windows.Forms.TextBox();
		this._TBCharTxt1.TextChanged += new System.EventHandler(this.TBCharTxt1_TextChanged);
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this._CBOrienTxt1 = new System.Windows.Forms.ComboBox();
		this._CBOrienTxt1.SelectedIndexChanged += new System.EventHandler(this.CBOrienTxt1_SelectedIndexChanged);
		this.Label70 = new System.Windows.Forms.Label();
		this.Label71 = new System.Windows.Forms.Label();
		this.Label50 = new System.Windows.Forms.Label();
		this.Label72 = new System.Windows.Forms.Label();
		this.Label73 = new System.Windows.Forms.Label();
		this.TBYTxt1 = new System.Windows.Forms.TextBox();
		this._CBConTxt1 = new System.Windows.Forms.ComboBox();
		this._CBConTxt1.SelectedIndexChanged += new System.EventHandler(this.CBConTxt1_SelectedIndexChanged);
		this._CHVisibleTxt1 = new System.Windows.Forms.CheckBox();
		this._CHVisibleTxt1.CheckedChanged += new System.EventHandler(this.CHVisibleTxt1_CheckedChanged);
		this.TBXTxt1 = new System.Windows.Forms.TextBox();
		this._CBGxTxt1 = new System.Windows.Forms.ComboBox();
		this._CBGxTxt1.SelectedIndexChanged += new System.EventHandler(this.CBGxTxt1_SelectedIndexChanged);
		this.Label75 = new System.Windows.Forms.Label();
		this._CHNoVisibles1 = new System.Windows.Forms.CheckBox();
		this._CHNoVisibles1.CheckedChanged += new System.EventHandler(this.CHNoVisiblesCod1_CheckedChanged);
		this.LPropiedades1 = new System.Windows.Forms.Label();
		this.PCodigo1 = new System.Windows.Forms.Panel();
		this._HSXc = new System.Windows.Forms.HScrollBar();
		this._HSXc.Scroll += new System.Windows.Forms.ScrollEventHandler(this.HSX_Scroll);
		this._VSYc = new System.Windows.Forms.VScrollBar();
		this._VSYc.Scroll += new System.Windows.Forms.ScrollEventHandler(this.VSY_Scroll);
		this.Label6 = new System.Windows.Forms.Label();
		this._CBGCod1 = new System.Windows.Forms.ComboBox();
		this._CBGCod1.SelectedIndexChanged += new System.EventHandler(this.CBGCod1_SelectedIndexChanged);
		this._TBDCod1 = new System.Windows.Forms.TextBox();
		this._TBDCod1.TextChanged += new System.EventHandler(this.TBDCod1_TextChanged);
		this.Label5 = new System.Windows.Forms.Label();
		this._TBACod1 = new System.Windows.Forms.TextBox();
		this._TBACod1.TextChanged += new System.EventHandler(this.TBACod1_TextChanged);
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBYCod1 = new System.Windows.Forms.TextBox();
		this._CHVisibleCod1 = new System.Windows.Forms.CheckBox();
		this._CHVisibleCod1.CheckedChanged += new System.EventHandler(this.CHVisibleCod1_CheckedChanged);
		this._CHLCod1 = new System.Windows.Forms.CheckBox();
		this._CHLCod1.CheckedChanged += new System.EventHandler(this.CHLCod1_CheckedChanged);
		this.TBXCod1 = new System.Windows.Forms.TextBox();
		this.Label51 = new System.Windows.Forms.Label();
		this.Label52 = new System.Windows.Forms.Label();
		this._BCancelarE1 = new System.Windows.Forms.Button();
		this._BCancelarE1.Click += new System.EventHandler(this.BCancelarE1_Click);
		this._BModificarE1 = new System.Windows.Forms.Button();
		this._BModificarE1.Click += new System.EventHandler(this.BModificarE1_Click);
		this._BAceptarE1 = new System.Windows.Forms.Button();
		this._BAceptarE1.Click += new System.EventHandler(this.BAceptarE1_Click);
		this._PanelE1 = new System.Windows.Forms.Panel();
		this._PanelE1.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelE1_DragOver);
		this._PanelE1.DragEnter += new System.Windows.Forms.DragEventHandler(this.PanelE_DragEnter);
		this._Button09 = new System.Windows.Forms.Button();
		this._Button09.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button08 = new System.Windows.Forms.Button();
		this._Button08.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button07 = new System.Windows.Forms.Button();
		this._Button07.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button06 = new System.Windows.Forms.Button();
		this._Button06.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button00 = new System.Windows.Forms.Button();
		this._Button00.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button05 = new System.Windows.Forms.Button();
		this._Button05.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button03 = new System.Windows.Forms.Button();
		this._Button03.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button04 = new System.Windows.Forms.Button();
		this._Button04.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button02 = new System.Windows.Forms.Button();
		this._Button02.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button01 = new System.Windows.Forms.Button();
		this._Button01.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._BRecopilar = new System.Windows.Forms.Button();
		this._BRecopilar.Click += new System.EventHandler(this.BRecopilar_Click);
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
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
		this.GBFormato = new System.Windows.Forms.GroupBox();
		this._BAjustar = new System.Windows.Forms.Button();
		this._BAjustar.Click += new System.EventHandler(this.BAjustar_Click);
		this.CBZoom = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BSelec = new System.Windows.Forms.Button();
		this._BSelec.Click += new System.EventHandler(this.BSelec_Click);
		this.Label77 = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GBFormatoN.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel6.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.PTexto1.SuspendLayout();
		this.PCodigo1.SuspendLayout();
		this._PanelE1.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.GBFormato.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.GBFormatoN.BackColor = System.Drawing.Color.Transparent;
		this.GBFormatoN.Controls.Add(this.VScrollBar5);
		this.GBFormatoN.Controls.Add(this.HScrollBar5);
		this.GBFormatoN.Controls.Add(this.VScrollBar4);
		this.GBFormatoN.Controls.Add(this.HScrollBar4);
		this.GBFormatoN.Controls.Add(this._VSY1);
		this.GBFormatoN.Controls.Add(this._HSX1);
		this.GBFormatoN.Controls.Add(this.Panel4);
		this.GBFormatoN.Controls.Add(this.CheckBox6);
		this.GBFormatoN.Controls.Add(this.Label40);
		this.GBFormatoN.Controls.Add(this.Button14);
		this.GBFormatoN.Controls.Add(this.Button15);
		this.GBFormatoN.Controls.Add(this.Button16);
		this.GBFormatoN.Controls.Add(this.Panel6);
		this.GBFormatoN.Controls.Add(this.Panel1);
		this.GBFormatoN.Controls.Add(this.CheckBox2);
		this.GBFormatoN.Controls.Add(this.Label23);
		this.GBFormatoN.Controls.Add(this.Button1);
		this.GBFormatoN.Controls.Add(this.Button2);
		this.GBFormatoN.Controls.Add(this.Button3);
		this.GBFormatoN.Controls.Add(this.Panel3);
		this.GBFormatoN.Controls.Add(this.Label10);
		this.GBFormatoN.Controls.Add(this.Label9);
		this.GBFormatoN.Controls.Add(this.Label8);
		this.GBFormatoN.Controls.Add(this.PTexto1);
		this.GBFormatoN.Controls.Add(this._CHNoVisibles1);
		this.GBFormatoN.Controls.Add(this.LPropiedades1);
		this.GBFormatoN.Controls.Add(this.PCodigo1);
		this.GBFormatoN.Controls.Add(this._BCancelarE1);
		this.GBFormatoN.Controls.Add(this._BModificarE1);
		this.GBFormatoN.Controls.Add(this._BAceptarE1);
		this.GBFormatoN.Controls.Add(this._PanelE1);
		System.Windows.Forms.GroupBox gBFormatoN = this.GBFormatoN;
		System.Drawing.Point location = new System.Drawing.Point(26, 72);
		gBFormatoN.Location = location;
		this.GBFormatoN.Name = "GBFormatoN";
		System.Windows.Forms.GroupBox gBFormatoN2 = this.GBFormatoN;
		System.Drawing.Size size = new System.Drawing.Size(956, 604);
		gBFormatoN2.Size = size;
		this.GBFormatoN.TabIndex = 115;
		this.GBFormatoN.TabStop = false;
		this.GBFormatoN.Text = "Formato 1";
		this.VScrollBar5.LargeChange = 1;
		System.Windows.Forms.VScrollBar vScrollBar = this.VScrollBar5;
		location = new System.Drawing.Point(564, 499);
		vScrollBar.Location = location;
		this.VScrollBar5.Maximum = 400;
		this.VScrollBar5.Minimum = 1;
		this.VScrollBar5.Name = "VScrollBar5";
		System.Windows.Forms.VScrollBar vScrollBar2 = this.VScrollBar5;
		size = new System.Drawing.Size(16, 22);
		vScrollBar2.Size = size;
		this.VScrollBar5.TabIndex = 223;
		this.VScrollBar5.Value = 1;
		this.HScrollBar5.LargeChange = 1;
		System.Windows.Forms.HScrollBar hScrollBar = this.HScrollBar5;
		location = new System.Drawing.Point(558, 479);
		hScrollBar.Location = location;
		this.HScrollBar5.Maximum = 500;
		this.HScrollBar5.Minimum = 1;
		this.HScrollBar5.Name = "HScrollBar5";
		System.Windows.Forms.HScrollBar hScrollBar2 = this.HScrollBar5;
		size = new System.Drawing.Size(28, 16);
		hScrollBar2.Size = size;
		this.HScrollBar5.TabIndex = 222;
		this.HScrollBar5.Value = 1;
		this.VScrollBar4.LargeChange = 1;
		System.Windows.Forms.VScrollBar vScrollBar3 = this.VScrollBar4;
		location = new System.Drawing.Point(564, 303);
		vScrollBar3.Location = location;
		this.VScrollBar4.Maximum = 400;
		this.VScrollBar4.Minimum = 1;
		this.VScrollBar4.Name = "VScrollBar4";
		System.Windows.Forms.VScrollBar vScrollBar4 = this.VScrollBar4;
		size = new System.Drawing.Size(16, 22);
		vScrollBar4.Size = size;
		this.VScrollBar4.TabIndex = 221;
		this.VScrollBar4.Value = 1;
		this.HScrollBar4.LargeChange = 1;
		System.Windows.Forms.HScrollBar hScrollBar3 = this.HScrollBar4;
		location = new System.Drawing.Point(558, 283);
		hScrollBar3.Location = location;
		this.HScrollBar4.Maximum = 500;
		this.HScrollBar4.Minimum = 1;
		this.HScrollBar4.Name = "HScrollBar4";
		System.Windows.Forms.HScrollBar hScrollBar4 = this.HScrollBar4;
		size = new System.Drawing.Size(28, 16);
		hScrollBar4.Size = size;
		this.HScrollBar4.TabIndex = 220;
		this.HScrollBar4.Value = 1;
		this._VSY1.LargeChange = 1;
		System.Windows.Forms.VScrollBar vSY = this._VSY1;
		location = new System.Drawing.Point(564, 107);
		vSY.Location = location;
		this._VSY1.Maximum = 400;
		this._VSY1.Minimum = 1;
		this._VSY1.Name = "VSY1";
		System.Windows.Forms.VScrollBar vSY2 = this._VSY1;
		size = new System.Drawing.Size(16, 22);
		vSY2.Size = size;
		this._VSY1.TabIndex = 219;
		this._VSY1.Value = 1;
		this._HSX1.LargeChange = 1;
		System.Windows.Forms.HScrollBar hSX = this._HSX1;
		location = new System.Drawing.Point(558, 87);
		hSX.Location = location;
		this._HSX1.Maximum = 500;
		this._HSX1.Minimum = 1;
		this._HSX1.Name = "HSX1";
		System.Windows.Forms.HScrollBar hSX2 = this._HSX1;
		size = new System.Drawing.Size(28, 16);
		hSX2.Size = size;
		this._HSX1.TabIndex = 218;
		this._HSX1.Value = 1;
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.VScrollBar3);
		this.Panel4.Controls.Add(this.HScrollBar3);
		this.Panel4.Controls.Add(this.ComboBox6);
		this.Panel4.Controls.Add(this.Label30);
		this.Panel4.Controls.Add(this.Label31);
		this.Panel4.Controls.Add(this.TextBox8);
		this.Panel4.Controls.Add(this.Label32);
		this.Panel4.Controls.Add(this.Label33);
		this.Panel4.Controls.Add(this.ComboBox7);
		this.Panel4.Controls.Add(this.Label34);
		this.Panel4.Controls.Add(this.Label35);
		this.Panel4.Controls.Add(this.Label36);
		this.Panel4.Controls.Add(this.Label37);
		this.Panel4.Controls.Add(this.Label38);
		this.Panel4.Controls.Add(this.TextBox9);
		this.Panel4.Controls.Add(this.ComboBox8);
		this.Panel4.Controls.Add(this.CheckBox5);
		this.Panel4.Controls.Add(this.TextBox10);
		this.Panel4.Controls.Add(this.ComboBox9);
		this.Panel4.Controls.Add(this.Label39);
		this.Panel4.Enabled = false;
		System.Windows.Forms.Panel panel = this.Panel4;
		location = new System.Drawing.Point(594, 435);
		panel.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel2 = this.Panel4;
		size = new System.Drawing.Size(339, 136);
		panel2.Size = size;
		this.Panel4.TabIndex = 204;
		this.VScrollBar3.LargeChange = 1;
		System.Windows.Forms.VScrollBar vScrollBar5 = this.VScrollBar3;
		location = new System.Drawing.Point(223, 7);
		vScrollBar5.Location = location;
		this.VScrollBar3.Maximum = 400;
		this.VScrollBar3.Minimum = 1;
		this.VScrollBar3.Name = "VScrollBar3";
		System.Windows.Forms.VScrollBar vScrollBar6 = this.VScrollBar3;
		size = new System.Drawing.Size(16, 22);
		vScrollBar6.Size = size;
		this.VScrollBar3.TabIndex = 134;
		this.VScrollBar3.Value = 1;
		this.HScrollBar3.LargeChange = 1;
		System.Windows.Forms.HScrollBar hScrollBar5 = this.HScrollBar3;
		location = new System.Drawing.Point(132, 10);
		hScrollBar5.Location = location;
		this.HScrollBar3.Maximum = 500;
		this.HScrollBar3.Minimum = 1;
		this.HScrollBar3.Name = "HScrollBar3";
		System.Windows.Forms.HScrollBar hScrollBar6 = this.HScrollBar3;
		size = new System.Drawing.Size(28, 16);
		hScrollBar6.Size = size;
		this.HScrollBar3.TabIndex = 133;
		this.HScrollBar3.Value = 1;
		this.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox6.FormattingEnabled = true;
		this.ComboBox6.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox6;
		location = new System.Drawing.Point(183, 32);
		comboBox.Location = location;
		this.ComboBox6.Name = "ComboBox6";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox6;
		size = new System.Drawing.Size(36, 21);
		comboBox2.Size = size;
		this.ComboBox6.TabIndex = 127;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label = this.Label30;
		location = new System.Drawing.Point(134, 110);
		label.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label2 = this.Label30;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label30.TabIndex = 126;
		this.Label30.Text = "(Máximo)";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label31;
		location = new System.Drawing.Point(7, 110);
		label3.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label4 = this.Label31;
		size = new System.Drawing.Size(70, 13);
		label4.Size = size;
		this.Label31.TabIndex = 125;
		this.Label31.Text = "Caracteres";
		this.TextBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.TextBox8;
		location = new System.Drawing.Point(92, 107);
		textBox.Location = location;
		this.TextBox8.MaxLength = 2;
		this.TextBox8.Name = "TextBox8";
		System.Windows.Forms.TextBox textBox2 = this.TextBox8;
		size = new System.Drawing.Size(36, 21);
		textBox2.Size = size;
		this.TextBox8.TabIndex = 124;
		this.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label32;
		location = new System.Drawing.Point(168, 35);
		label5.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label6 = this.Label32;
		size = new System.Drawing.Size(14, 13);
		label6.Size = size;
		this.Label32.TabIndex = 123;
		this.Label32.Text = "Y";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label33;
		location = new System.Drawing.Point(76, 35);
		label7.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label8 = this.Label33;
		size = new System.Drawing.Size(15, 13);
		label8.Size = size;
		this.Label33.TabIndex = 121;
		this.Label33.Text = "X";
		this.ComboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox7.FormattingEnabled = true;
		this.ComboBox7.Items.AddRange(new object[3] { "horizontal", "vertical arriba/abajo", "vertical abajo/arriba" });
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox7;
		location = new System.Drawing.Point(92, 57);
		comboBox3.Location = location;
		this.ComboBox7.Name = "ComboBox7";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox7;
		size = new System.Drawing.Size(145, 21);
		comboBox4.Size = size;
		this.ComboBox7.TabIndex = 120;
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label34;
		location = new System.Drawing.Point(8, 60);
		label9.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label10 = this.Label34;
		size = new System.Drawing.Size(72, 13);
		label10.Size = size;
		this.Label34.TabIndex = 119;
		this.Label34.Text = "Orientación";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label35;
		location = new System.Drawing.Point(8, 35);
		label11.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label12 = this.Label35;
		size = new System.Drawing.Size(46, 13);
		label12.Size = size;
		this.Label35.TabIndex = 118;
		this.Label35.Text = "Grosor";
		this.Label36.AutoSize = true;
		this.Label36.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label36;
		location = new System.Drawing.Point(7, 85);
		label13.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label14 = this.Label36;
		size = new System.Drawing.Size(65, 13);
		label14.Size = size;
		this.Label36.TabIndex = 72;
		this.Label36.Text = "Contenido";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label37;
		location = new System.Drawing.Point(168, 10);
		label15.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label16 = this.Label37;
		size = new System.Drawing.Size(14, 13);
		label16.Size = size;
		this.Label37.TabIndex = 89;
		this.Label37.Text = "Y";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label38;
		location = new System.Drawing.Point(76, 10);
		label17.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label18 = this.Label38;
		size = new System.Drawing.Size(15, 13);
		label18.Size = size;
		this.Label38.TabIndex = 88;
		this.Label38.Text = "X";
		this.TextBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.TextBox9;
		location = new System.Drawing.Point(183, 7);
		textBox3.Location = location;
		this.TextBox9.MaxLength = 3;
		this.TextBox9.Name = "TextBox9";
		this.TextBox9.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.TextBox9;
		size = new System.Drawing.Size(36, 21);
		textBox4.Size = size;
		this.TextBox9.TabIndex = 87;
		this.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox8.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ComboBox8;
		location = new System.Drawing.Point(92, 82);
		comboBox5.Location = location;
		this.ComboBox8.Name = "ComboBox8";
		System.Windows.Forms.ComboBox comboBox6 = this.ComboBox8;
		size = new System.Drawing.Size(127, 21);
		comboBox6.Size = size;
		this.ComboBox8.TabIndex = 5;
		this.CheckBox5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox5;
		location = new System.Drawing.Point(263, 108);
		checkBox.Location = location;
		this.CheckBox5.Name = "CheckBox5";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox5;
		size = new System.Drawing.Size(62, 17);
		checkBox2.Size = size;
		this.CheckBox5.TabIndex = 86;
		this.CheckBox5.Text = "visible";
		this.CheckBox5.UseVisualStyleBackColor = true;
		this.TextBox10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.TextBox10;
		location = new System.Drawing.Point(92, 7);
		textBox5.Location = location;
		this.TextBox10.MaxLength = 3;
		this.TextBox10.Name = "TextBox10";
		this.TextBox10.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.TextBox10;
		size = new System.Drawing.Size(36, 21);
		textBox6.Size = size;
		this.TextBox10.TabIndex = 83;
		this.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox9.FormattingEnabled = true;
		this.ComboBox9.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox9;
		location = new System.Drawing.Point(92, 32);
		comboBox7.Location = location;
		this.ComboBox9.Name = "ComboBox9";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox9;
		size = new System.Drawing.Size(36, 21);
		comboBox8.Size = size;
		this.ComboBox9.TabIndex = 73;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label39;
		location = new System.Drawing.Point(8, 10);
		label19.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label20 = this.Label39;
		size = new System.Drawing.Size(53, 13);
		label20.Size = size;
		this.Label39.TabIndex = 71;
		this.Label39.Text = "Posición";
		this.CheckBox6.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox6;
		location = new System.Drawing.Point(608, 581);
		checkBox3.Location = location;
		this.CheckBox6.Name = "CheckBox6";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox6;
		size = new System.Drawing.Size(86, 17);
		checkBox4.Size = size;
		this.CheckBox6.TabIndex = 205;
		this.CheckBox6.Text = "no visibles";
		this.CheckBox6.UseVisualStyleBackColor = true;
		this.Label40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label40.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label40;
		location = new System.Drawing.Point(594, 418);
		label21.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label22 = this.Label40;
		size = new System.Drawing.Size(339, 18);
		label22.Size = size;
		this.Label40.TabIndex = 202;
		this.Label40.Text = "Propiedades";
		this.Label40.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button = this.Button14;
		location = new System.Drawing.Point(864, 578);
		button.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button2 = this.Button14;
		size = new System.Drawing.Size(69, 22);
		button2.Size = size;
		this.Button14.TabIndex = 200;
		this.Button14.Text = "Cancelar";
		this.Button14.UseVisualStyleBackColor = true;
		this.Button14.Visible = false;
		System.Windows.Forms.Button button3 = this.Button15;
		location = new System.Drawing.Point(705, 578);
		button3.Location = location;
		this.Button15.Name = "Button15";
		System.Windows.Forms.Button button4 = this.Button15;
		size = new System.Drawing.Size(77, 22);
		button4.Size = size;
		this.Button15.TabIndex = 201;
		this.Button15.Text = "Modificar";
		this.Button15.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.Button16;
		location = new System.Drawing.Point(788, 578);
		button5.Location = location;
		this.Button16.Name = "Button16";
		System.Windows.Forms.Button button6 = this.Button16;
		size = new System.Drawing.Size(69, 22);
		button6.Size = size;
		this.Button16.TabIndex = 199;
		this.Button16.Text = "Aceptar";
		this.Button16.UseVisualStyleBackColor = true;
		this.Button16.Visible = false;
		this.Panel6.AllowDrop = true;
		this.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel6.Controls.Add(this.Button17);
		this.Panel6.Controls.Add(this.Button18);
		this.Panel6.Controls.Add(this.Button19);
		this.Panel6.Controls.Add(this.Button20);
		this.Panel6.Controls.Add(this.Button22);
		this.Panel6.Controls.Add(this.Button23);
		this.Panel6.Controls.Add(this.Button24);
		this.Panel6.Controls.Add(this.Button25);
		this.Panel6.Controls.Add(this.Button26);
		System.Windows.Forms.Panel panel3 = this.Panel6;
		location = new System.Drawing.Point(23, 418);
		panel3.Location = location;
		this.Panel6.Name = "Panel6";
		System.Windows.Forms.Panel panel4 = this.Panel6;
		size = new System.Drawing.Size(528, 173);
		panel4.Size = size;
		this.Panel6.TabIndex = 198;
		this.Button17.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button17.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button17;
		location = new System.Drawing.Point(0, 152);
		button7.Location = location;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button8 = this.Button17;
		size = new System.Drawing.Size(110, 19);
		button8.Size = size;
		this.Button17.TabIndex = 125;
		this.Button17.Text = "Elemento 09";
		this.Button17.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button17.UseVisualStyleBackColor = true;
		this.Button17.Visible = false;
		this.Button18.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button18.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button18;
		location = new System.Drawing.Point(0, 133);
		button9.Location = location;
		this.Button18.Name = "Button18";
		System.Windows.Forms.Button button10 = this.Button18;
		size = new System.Drawing.Size(110, 19);
		button10.Size = size;
		this.Button18.TabIndex = 124;
		this.Button18.Text = "Elemento 08";
		this.Button18.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button18.UseVisualStyleBackColor = true;
		this.Button18.Visible = false;
		this.Button19.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button19.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button19;
		location = new System.Drawing.Point(0, 114);
		button11.Location = location;
		this.Button19.Name = "Button19";
		System.Windows.Forms.Button button12 = this.Button19;
		size = new System.Drawing.Size(110, 19);
		button12.Size = size;
		this.Button19.TabIndex = 123;
		this.Button19.Text = "Elemento 07";
		this.Button19.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button19.UseVisualStyleBackColor = true;
		this.Button19.Visible = false;
		this.Button20.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button20.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button20;
		location = new System.Drawing.Point(0, 95);
		button13.Location = location;
		this.Button20.Name = "Button20";
		System.Windows.Forms.Button button14 = this.Button20;
		size = new System.Drawing.Size(110, 19);
		button14.Size = size;
		this.Button20.TabIndex = 10;
		this.Button20.Text = "Elemento 06";
		this.Button20.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button20.UseVisualStyleBackColor = true;
		this.Button20.Visible = false;
		this.Button22.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button22.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button22;
		location = new System.Drawing.Point(0, 76);
		button15.Location = location;
		this.Button22.Name = "Button22";
		System.Windows.Forms.Button button16 = this.Button22;
		size = new System.Drawing.Size(110, 19);
		button16.Size = size;
		this.Button22.TabIndex = 8;
		this.Button22.Text = "Elemento 05";
		this.Button22.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button22.UseVisualStyleBackColor = true;
		this.Button22.Visible = false;
		this.Button23.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button23.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.Button23;
		location = new System.Drawing.Point(0, 38);
		button17.Location = location;
		this.Button23.Name = "Button23";
		System.Windows.Forms.Button button18 = this.Button23;
		size = new System.Drawing.Size(110, 19);
		button18.Size = size;
		this.Button23.TabIndex = 7;
		this.Button23.Text = "Elemento 03";
		this.Button23.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button23.UseVisualStyleBackColor = true;
		this.Button23.Visible = false;
		this.Button24.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button24.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.Button24;
		location = new System.Drawing.Point(0, 57);
		button19.Location = location;
		this.Button24.Name = "Button24";
		System.Windows.Forms.Button button20 = this.Button24;
		size = new System.Drawing.Size(110, 19);
		button20.Size = size;
		this.Button24.TabIndex = 7;
		this.Button24.Text = "Elemento 04";
		this.Button24.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button24.UseVisualStyleBackColor = true;
		this.Button24.Visible = false;
		this.Button25.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button25.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button25.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.Button25;
		location = new System.Drawing.Point(0, 19);
		button21.Location = location;
		this.Button25.Name = "Button25";
		System.Windows.Forms.Button button22 = this.Button25;
		size = new System.Drawing.Size(110, 19);
		button22.Size = size;
		this.Button25.TabIndex = 6;
		this.Button25.Text = "Elemento 02";
		this.Button25.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button25.UseVisualStyleBackColor = true;
		this.Button25.Visible = false;
		this.Button26.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button26.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button26.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.Button26;
		location = new System.Drawing.Point(0, 0);
		button23.Location = location;
		this.Button26.Name = "Button26";
		System.Windows.Forms.Button button24 = this.Button26;
		size = new System.Drawing.Size(110, 19);
		button24.Size = size;
		this.Button26.TabIndex = 5;
		this.Button26.Text = "Elemento 01";
		this.Button26.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button26.UseVisualStyleBackColor = true;
		this.Button26.Visible = false;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.VScrollBar1);
		this.Panel1.Controls.Add(this.HScrollBar1);
		this.Panel1.Controls.Add(this.ComboBox1);
		this.Panel1.Controls.Add(this.Label11);
		this.Panel1.Controls.Add(this.Label12);
		this.Panel1.Controls.Add(this.TextBox1);
		this.Panel1.Controls.Add(this.Label13);
		this.Panel1.Controls.Add(this.Label16);
		this.Panel1.Controls.Add(this.ComboBox2);
		this.Panel1.Controls.Add(this.Label17);
		this.Panel1.Controls.Add(this.Label18);
		this.Panel1.Controls.Add(this.Label19);
		this.Panel1.Controls.Add(this.Label20);
		this.Panel1.Controls.Add(this.Label21);
		this.Panel1.Controls.Add(this.TextBox2);
		this.Panel1.Controls.Add(this.ComboBox3);
		this.Panel1.Controls.Add(this.CheckBox1);
		this.Panel1.Controls.Add(this.TextBox3);
		this.Panel1.Controls.Add(this.ComboBox4);
		this.Panel1.Controls.Add(this.Label22);
		this.Panel1.Enabled = false;
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(594, 239);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(339, 136);
		panel6.Size = size;
		this.Panel1.TabIndex = 196;
		this.VScrollBar1.LargeChange = 1;
		System.Windows.Forms.VScrollBar vScrollBar7 = this.VScrollBar1;
		location = new System.Drawing.Point(223, 7);
		vScrollBar7.Location = location;
		this.VScrollBar1.Maximum = 400;
		this.VScrollBar1.Minimum = 1;
		this.VScrollBar1.Name = "VScrollBar1";
		System.Windows.Forms.VScrollBar vScrollBar8 = this.VScrollBar1;
		size = new System.Drawing.Size(16, 22);
		vScrollBar8.Size = size;
		this.VScrollBar1.TabIndex = 134;
		this.VScrollBar1.Value = 1;
		this.HScrollBar1.LargeChange = 1;
		System.Windows.Forms.HScrollBar hScrollBar7 = this.HScrollBar1;
		location = new System.Drawing.Point(132, 10);
		hScrollBar7.Location = location;
		this.HScrollBar1.Maximum = 500;
		this.HScrollBar1.Minimum = 1;
		this.HScrollBar1.Name = "HScrollBar1";
		System.Windows.Forms.HScrollBar hScrollBar8 = this.HScrollBar1;
		size = new System.Drawing.Size(28, 16);
		hScrollBar8.Size = size;
		this.HScrollBar1.TabIndex = 133;
		this.HScrollBar1.Value = 1;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox comboBox9 = this.ComboBox1;
		location = new System.Drawing.Point(183, 32);
		comboBox9.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox10 = this.ComboBox1;
		size = new System.Drawing.Size(36, 21);
		comboBox10.Size = size;
		this.ComboBox1.TabIndex = 127;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(134, 110);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(61, 13);
		label24.Size = size;
		this.Label11.TabIndex = 126;
		this.Label11.Text = "(Máximo)";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(7, 110);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(70, 13);
		label26.Size = size;
		this.Label12.TabIndex = 125;
		this.Label12.Text = "Caracteres";
		this.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.TextBox1;
		location = new System.Drawing.Point(92, 107);
		textBox7.Location = location;
		this.TextBox1.MaxLength = 2;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox8 = this.TextBox1;
		size = new System.Drawing.Size(36, 21);
		textBox8.Size = size;
		this.TextBox1.TabIndex = 124;
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label13;
		location = new System.Drawing.Point(168, 35);
		label27.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label28 = this.Label13;
		size = new System.Drawing.Size(14, 13);
		label28.Size = size;
		this.Label13.TabIndex = 123;
		this.Label13.Text = "Y";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label16;
		location = new System.Drawing.Point(76, 35);
		label29.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label30 = this.Label16;
		size = new System.Drawing.Size(15, 13);
		label30.Size = size;
		this.Label16.TabIndex = 121;
		this.Label16.Text = "X";
		this.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox2.FormattingEnabled = true;
		this.ComboBox2.Items.AddRange(new object[3] { "horizontal", "vertical arriba/abajo", "vertical abajo/arriba" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox2;
		location = new System.Drawing.Point(92, 57);
		comboBox11.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox2;
		size = new System.Drawing.Size(145, 21);
		comboBox12.Size = size;
		this.ComboBox2.TabIndex = 120;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label17;
		location = new System.Drawing.Point(8, 60);
		label31.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label32 = this.Label17;
		size = new System.Drawing.Size(72, 13);
		label32.Size = size;
		this.Label17.TabIndex = 119;
		this.Label17.Text = "Orientación";
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label18;
		location = new System.Drawing.Point(8, 35);
		label33.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label34 = this.Label18;
		size = new System.Drawing.Size(46, 13);
		label34.Size = size;
		this.Label18.TabIndex = 118;
		this.Label18.Text = "Grosor";
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label19;
		location = new System.Drawing.Point(7, 85);
		label35.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label36 = this.Label19;
		size = new System.Drawing.Size(65, 13);
		label36.Size = size;
		this.Label19.TabIndex = 72;
		this.Label19.Text = "Contenido";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label20;
		location = new System.Drawing.Point(168, 10);
		label37.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label38 = this.Label20;
		size = new System.Drawing.Size(14, 13);
		label38.Size = size;
		this.Label20.TabIndex = 89;
		this.Label20.Text = "Y";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label21;
		location = new System.Drawing.Point(76, 10);
		label39.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label40 = this.Label21;
		size = new System.Drawing.Size(15, 13);
		label40.Size = size;
		this.Label21.TabIndex = 88;
		this.Label21.Text = "X";
		this.TextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.TextBox2;
		location = new System.Drawing.Point(183, 7);
		textBox9.Location = location;
		this.TextBox2.MaxLength = 3;
		this.TextBox2.Name = "TextBox2";
		this.TextBox2.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.TextBox2;
		size = new System.Drawing.Size(36, 21);
		textBox10.Size = size;
		this.TextBox2.TabIndex = 87;
		this.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.ComboBox3;
		location = new System.Drawing.Point(92, 82);
		comboBox13.Location = location;
		this.ComboBox3.Name = "ComboBox3";
		System.Windows.Forms.ComboBox comboBox14 = this.ComboBox3;
		size = new System.Drawing.Size(127, 21);
		comboBox14.Size = size;
		this.ComboBox3.TabIndex = 5;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox1;
		location = new System.Drawing.Point(263, 108);
		checkBox5.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox1;
		size = new System.Drawing.Size(62, 17);
		checkBox6.Size = size;
		this.CheckBox1.TabIndex = 86;
		this.CheckBox1.Text = "visible";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.TextBox3;
		location = new System.Drawing.Point(92, 7);
		textBox11.Location = location;
		this.TextBox3.MaxLength = 3;
		this.TextBox3.Name = "TextBox3";
		this.TextBox3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.TextBox3;
		size = new System.Drawing.Size(36, 21);
		textBox12.Size = size;
		this.TextBox3.TabIndex = 83;
		this.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox4.FormattingEnabled = true;
		this.ComboBox4.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox comboBox15 = this.ComboBox4;
		location = new System.Drawing.Point(92, 32);
		comboBox15.Location = location;
		this.ComboBox4.Name = "ComboBox4";
		System.Windows.Forms.ComboBox comboBox16 = this.ComboBox4;
		size = new System.Drawing.Size(36, 21);
		comboBox16.Size = size;
		this.ComboBox4.TabIndex = 73;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label22;
		location = new System.Drawing.Point(8, 10);
		label41.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label42 = this.Label22;
		size = new System.Drawing.Size(53, 13);
		label42.Size = size;
		this.Label22.TabIndex = 71;
		this.Label22.Text = "Posición";
		this.CheckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox2;
		location = new System.Drawing.Point(608, 385);
		checkBox7.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox2;
		size = new System.Drawing.Size(86, 17);
		checkBox8.Size = size;
		this.CheckBox2.TabIndex = 197;
		this.CheckBox2.Text = "no visibles";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label23;
		location = new System.Drawing.Point(594, 222);
		label43.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label44 = this.Label23;
		size = new System.Drawing.Size(339, 18);
		label44.Size = size;
		this.Label23.TabIndex = 194;
		this.Label23.Text = "Propiedades";
		this.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button25 = this.Button1;
		location = new System.Drawing.Point(864, 382);
		button25.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button26 = this.Button1;
		size = new System.Drawing.Size(69, 22);
		button26.Size = size;
		this.Button1.TabIndex = 192;
		this.Button1.Text = "Cancelar";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		System.Windows.Forms.Button button27 = this.Button2;
		location = new System.Drawing.Point(705, 382);
		button27.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button28 = this.Button2;
		size = new System.Drawing.Size(77, 22);
		button28.Size = size;
		this.Button2.TabIndex = 193;
		this.Button2.Text = "Modificar";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.Button3;
		location = new System.Drawing.Point(788, 382);
		button29.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button30 = this.Button3;
		size = new System.Drawing.Size(69, 22);
		button30.Size = size;
		this.Button3.TabIndex = 191;
		this.Button3.Text = "Aceptar";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button3.Visible = false;
		this.Panel3.AllowDrop = true;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Button4);
		this.Panel3.Controls.Add(this.Button5);
		this.Panel3.Controls.Add(this.Button6);
		this.Panel3.Controls.Add(this.Button7);
		this.Panel3.Controls.Add(this.Button9);
		this.Panel3.Controls.Add(this.Button10);
		this.Panel3.Controls.Add(this.Button11);
		this.Panel3.Controls.Add(this.Button12);
		this.Panel3.Controls.Add(this.Button13);
		System.Windows.Forms.Panel panel7 = this.Panel3;
		location = new System.Drawing.Point(23, 222);
		panel7.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel8 = this.Panel3;
		size = new System.Drawing.Size(528, 173);
		panel8.Size = size;
		this.Panel3.TabIndex = 190;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.Button4;
		location = new System.Drawing.Point(0, 152);
		button31.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button32 = this.Button4;
		size = new System.Drawing.Size(110, 19);
		button32.Size = size;
		this.Button4.TabIndex = 125;
		this.Button4.Text = "Elemento 09";
		this.Button4.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button4.UseVisualStyleBackColor = true;
		this.Button4.Visible = false;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this.Button5;
		location = new System.Drawing.Point(0, 133);
		button33.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button34 = this.Button5;
		size = new System.Drawing.Size(110, 19);
		button34.Size = size;
		this.Button5.TabIndex = 124;
		this.Button5.Text = "Elemento 08";
		this.Button5.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button5.UseVisualStyleBackColor = true;
		this.Button5.Visible = false;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this.Button6;
		location = new System.Drawing.Point(0, 114);
		button35.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button36 = this.Button6;
		size = new System.Drawing.Size(110, 19);
		button36.Size = size;
		this.Button6.TabIndex = 123;
		this.Button6.Text = "Elemento 07";
		this.Button6.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button6.UseVisualStyleBackColor = true;
		this.Button6.Visible = false;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.Button7;
		location = new System.Drawing.Point(0, 95);
		button37.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button38 = this.Button7;
		size = new System.Drawing.Size(110, 19);
		button38.Size = size;
		this.Button7.TabIndex = 10;
		this.Button7.Text = "Elemento 06";
		this.Button7.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button7.UseVisualStyleBackColor = true;
		this.Button7.Visible = false;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this.Button9;
		location = new System.Drawing.Point(0, 76);
		button39.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button40 = this.Button9;
		size = new System.Drawing.Size(110, 19);
		button40.Size = size;
		this.Button9.TabIndex = 8;
		this.Button9.Text = "Elemento 05";
		this.Button9.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button9.UseVisualStyleBackColor = true;
		this.Button9.Visible = false;
		this.Button10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button10.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this.Button10;
		location = new System.Drawing.Point(0, 38);
		button41.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button42 = this.Button10;
		size = new System.Drawing.Size(110, 19);
		button42.Size = size;
		this.Button10.TabIndex = 7;
		this.Button10.Text = "Elemento 03";
		this.Button10.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button10.UseVisualStyleBackColor = true;
		this.Button10.Visible = false;
		this.Button11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button11.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this.Button11;
		location = new System.Drawing.Point(0, 57);
		button43.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button44 = this.Button11;
		size = new System.Drawing.Size(110, 19);
		button44.Size = size;
		this.Button11.TabIndex = 7;
		this.Button11.Text = "Elemento 04";
		this.Button11.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button11.UseVisualStyleBackColor = true;
		this.Button11.Visible = false;
		this.Button12.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button12.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this.Button12;
		location = new System.Drawing.Point(0, 19);
		button45.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button46 = this.Button12;
		size = new System.Drawing.Size(110, 19);
		button46.Size = size;
		this.Button12.TabIndex = 6;
		this.Button12.Text = "Elemento 02";
		this.Button12.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button12.UseVisualStyleBackColor = true;
		this.Button12.Visible = false;
		this.Button13.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Button13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button13.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this.Button13;
		location = new System.Drawing.Point(0, 0);
		button47.Location = location;
		this.Button13.Name = "Button13";
		System.Windows.Forms.Button button48 = this.Button13;
		size = new System.Drawing.Size(110, 19);
		button48.Size = size;
		this.Button13.TabIndex = 5;
		this.Button13.Text = "Elemento 01";
		this.Button13.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button13.UseVisualStyleBackColor = true;
		this.Button13.Visible = false;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label10;
		location = new System.Drawing.Point(220, 402);
		label45.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label46 = this.Label10;
		size = new System.Drawing.Size(165, 13);
		label46.Size = size;
		this.Label10.TabIndex = 189;
		this.Label10.Text = "Etiqueta Resumen Adicional";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label9;
		location = new System.Drawing.Point(245, 206);
		label47.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label48 = this.Label9;
		size = new System.Drawing.Size(110, 13);
		label48.Size = size;
		this.Label9.TabIndex = 188;
		this.Label9.Text = "Etiqueta Resumen";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label8;
		location = new System.Drawing.Point(237, 10);
		label49.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label50 = this.Label8;
		size = new System.Drawing.Size(120, 13);
		label50.Size = size;
		this.Label8.TabIndex = 187;
		this.Label8.Text = "Etiqueta para Tubos";
		this.PTexto1.BackColor = System.Drawing.Color.Transparent;
		this.PTexto1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PTexto1.Controls.Add(this._VSYt);
		this.PTexto1.Controls.Add(this._HSXt);
		this.PTexto1.Controls.Add(this._CBGyTxt1);
		this.PTexto1.Controls.Add(this.Label4);
		this.PTexto1.Controls.Add(this.Label3);
		this.PTexto1.Controls.Add(this._TBCharTxt1);
		this.PTexto1.Controls.Add(this.Label2);
		this.PTexto1.Controls.Add(this.Label1);
		this.PTexto1.Controls.Add(this._CBOrienTxt1);
		this.PTexto1.Controls.Add(this.Label70);
		this.PTexto1.Controls.Add(this.Label71);
		this.PTexto1.Controls.Add(this.Label50);
		this.PTexto1.Controls.Add(this.Label72);
		this.PTexto1.Controls.Add(this.Label73);
		this.PTexto1.Controls.Add(this.TBYTxt1);
		this.PTexto1.Controls.Add(this._CBConTxt1);
		this.PTexto1.Controls.Add(this._CHVisibleTxt1);
		this.PTexto1.Controls.Add(this.TBXTxt1);
		this.PTexto1.Controls.Add(this._CBGxTxt1);
		this.PTexto1.Controls.Add(this.Label75);
		this.PTexto1.Enabled = false;
		System.Windows.Forms.Panel pTexto = this.PTexto1;
		location = new System.Drawing.Point(218, 43);
		pTexto.Location = location;
		this.PTexto1.Name = "PTexto1";
		System.Windows.Forms.Panel pTexto2 = this.PTexto1;
		size = new System.Drawing.Size(339, 136);
		pTexto2.Size = size;
		this.PTexto1.TabIndex = 122;
		this.PTexto1.Visible = false;
		this._VSYt.LargeChange = 1;
		System.Windows.Forms.VScrollBar vSYt = this._VSYt;
		location = new System.Drawing.Point(223, 7);
		vSYt.Location = location;
		this._VSYt.Maximum = 400;
		this._VSYt.Minimum = 1;
		this._VSYt.Name = "VSYt";
		System.Windows.Forms.VScrollBar vSYt2 = this._VSYt;
		size = new System.Drawing.Size(16, 22);
		vSYt2.Size = size;
		this._VSYt.TabIndex = 134;
		this._VSYt.Value = 1;
		this._HSXt.LargeChange = 1;
		System.Windows.Forms.HScrollBar hSXt = this._HSXt;
		location = new System.Drawing.Point(132, 10);
		hSXt.Location = location;
		this._HSXt.Maximum = 500;
		this._HSXt.Minimum = 1;
		this._HSXt.Name = "HSXt";
		System.Windows.Forms.HScrollBar hSXt2 = this._HSXt;
		size = new System.Drawing.Size(28, 16);
		hSXt2.Size = size;
		this._HSXt.TabIndex = 133;
		this._HSXt.Value = 1;
		this._CBGyTxt1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBGyTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBGyTxt1.FormattingEnabled = true;
		this._CBGyTxt1.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox cBGyTxt = this._CBGyTxt1;
		location = new System.Drawing.Point(183, 32);
		cBGyTxt.Location = location;
		this._CBGyTxt1.Name = "CBGyTxt1";
		System.Windows.Forms.ComboBox cBGyTxt2 = this._CBGyTxt1;
		size = new System.Drawing.Size(36, 21);
		cBGyTxt2.Size = size;
		this._CBGyTxt1.TabIndex = 127;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label4;
		location = new System.Drawing.Point(134, 110);
		label51.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label52 = this.Label4;
		size = new System.Drawing.Size(61, 13);
		label52.Size = size;
		this.Label4.TabIndex = 126;
		this.Label4.Text = "(Máximo)";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label3;
		location = new System.Drawing.Point(7, 110);
		label53.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label54 = this.Label3;
		size = new System.Drawing.Size(70, 13);
		label54.Size = size;
		this.Label3.TabIndex = 125;
		this.Label3.Text = "Caracteres";
		this._TBCharTxt1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCharTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCharTxt = this._TBCharTxt1;
		location = new System.Drawing.Point(92, 107);
		tBCharTxt.Location = location;
		this._TBCharTxt1.MaxLength = 2;
		this._TBCharTxt1.Name = "TBCharTxt1";
		System.Windows.Forms.TextBox tBCharTxt2 = this._TBCharTxt1;
		size = new System.Drawing.Size(36, 21);
		tBCharTxt2.Size = size;
		this._TBCharTxt1.TabIndex = 124;
		this._TBCharTxt1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label2;
		location = new System.Drawing.Point(168, 35);
		label55.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label56 = this.Label2;
		size = new System.Drawing.Size(14, 13);
		label56.Size = size;
		this.Label2.TabIndex = 123;
		this.Label2.Text = "Y";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label1;
		location = new System.Drawing.Point(76, 35);
		label57.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label58 = this.Label1;
		size = new System.Drawing.Size(15, 13);
		label58.Size = size;
		this.Label1.TabIndex = 121;
		this.Label1.Text = "X";
		this._CBOrienTxt1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrienTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrienTxt1.FormattingEnabled = true;
		this._CBOrienTxt1.Items.AddRange(new object[3] { "horizontal", "vertical arriba/abajo", "vertical abajo/arriba" });
		System.Windows.Forms.ComboBox cBOrienTxt = this._CBOrienTxt1;
		location = new System.Drawing.Point(92, 57);
		cBOrienTxt.Location = location;
		this._CBOrienTxt1.Name = "CBOrienTxt1";
		System.Windows.Forms.ComboBox cBOrienTxt2 = this._CBOrienTxt1;
		size = new System.Drawing.Size(145, 21);
		cBOrienTxt2.Size = size;
		this._CBOrienTxt1.TabIndex = 120;
		this.Label70.AutoSize = true;
		this.Label70.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label70;
		location = new System.Drawing.Point(8, 60);
		label59.Location = location;
		this.Label70.Name = "Label70";
		System.Windows.Forms.Label label60 = this.Label70;
		size = new System.Drawing.Size(72, 13);
		label60.Size = size;
		this.Label70.TabIndex = 119;
		this.Label70.Text = "Orientación";
		this.Label71.AutoSize = true;
		this.Label71.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label71;
		location = new System.Drawing.Point(8, 35);
		label61.Location = location;
		this.Label71.Name = "Label71";
		System.Windows.Forms.Label label62 = this.Label71;
		size = new System.Drawing.Size(46, 13);
		label62.Size = size;
		this.Label71.TabIndex = 118;
		this.Label71.Text = "Grosor";
		this.Label50.AutoSize = true;
		this.Label50.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label50;
		location = new System.Drawing.Point(7, 85);
		label63.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label64 = this.Label50;
		size = new System.Drawing.Size(65, 13);
		label64.Size = size;
		this.Label50.TabIndex = 72;
		this.Label50.Text = "Contenido";
		this.Label72.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label72;
		location = new System.Drawing.Point(168, 10);
		label65.Location = location;
		this.Label72.Name = "Label72";
		System.Windows.Forms.Label label66 = this.Label72;
		size = new System.Drawing.Size(14, 13);
		label66.Size = size;
		this.Label72.TabIndex = 89;
		this.Label72.Text = "Y";
		this.Label73.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label73;
		location = new System.Drawing.Point(76, 10);
		label67.Location = location;
		this.Label73.Name = "Label73";
		System.Windows.Forms.Label label68 = this.Label73;
		size = new System.Drawing.Size(15, 13);
		label68.Size = size;
		this.Label73.TabIndex = 88;
		this.Label73.Text = "X";
		this.TBYTxt1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYTxt = this.TBYTxt1;
		location = new System.Drawing.Point(183, 7);
		tBYTxt.Location = location;
		this.TBYTxt1.MaxLength = 3;
		this.TBYTxt1.Name = "TBYTxt1";
		this.TBYTxt1.ReadOnly = true;
		System.Windows.Forms.TextBox tBYTxt2 = this.TBYTxt1;
		size = new System.Drawing.Size(36, 21);
		tBYTxt2.Size = size;
		this.TBYTxt1.TabIndex = 87;
		this.TBYTxt1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBConTxt1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBConTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBConTxt1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBConTxt = this._CBConTxt1;
		location = new System.Drawing.Point(92, 82);
		cBConTxt.Location = location;
		this._CBConTxt1.Name = "CBConTxt1";
		System.Windows.Forms.ComboBox cBConTxt2 = this._CBConTxt1;
		size = new System.Drawing.Size(127, 21);
		cBConTxt2.Size = size;
		this._CBConTxt1.TabIndex = 5;
		this._CHVisibleTxt1.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleTxt = this._CHVisibleTxt1;
		location = new System.Drawing.Point(263, 108);
		cHVisibleTxt.Location = location;
		this._CHVisibleTxt1.Name = "CHVisibleTxt1";
		System.Windows.Forms.CheckBox cHVisibleTxt2 = this._CHVisibleTxt1;
		size = new System.Drawing.Size(62, 17);
		cHVisibleTxt2.Size = size;
		this._CHVisibleTxt1.TabIndex = 86;
		this._CHVisibleTxt1.Text = "visible";
		this._CHVisibleTxt1.UseVisualStyleBackColor = true;
		this.TBXTxt1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXTxt = this.TBXTxt1;
		location = new System.Drawing.Point(92, 7);
		tBXTxt.Location = location;
		this.TBXTxt1.MaxLength = 3;
		this.TBXTxt1.Name = "TBXTxt1";
		this.TBXTxt1.ReadOnly = true;
		System.Windows.Forms.TextBox tBXTxt2 = this.TBXTxt1;
		size = new System.Drawing.Size(36, 21);
		tBXTxt2.Size = size;
		this.TBXTxt1.TabIndex = 83;
		this.TBXTxt1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBGxTxt1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBGxTxt1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBGxTxt1.FormattingEnabled = true;
		this._CBGxTxt1.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox cBGxTxt = this._CBGxTxt1;
		location = new System.Drawing.Point(92, 32);
		cBGxTxt.Location = location;
		this._CBGxTxt1.Name = "CBGxTxt1";
		System.Windows.Forms.ComboBox cBGxTxt2 = this._CBGxTxt1;
		size = new System.Drawing.Size(36, 21);
		cBGxTxt2.Size = size;
		this._CBGxTxt1.TabIndex = 73;
		this.Label75.AutoSize = true;
		this.Label75.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label69 = this.Label75;
		location = new System.Drawing.Point(8, 10);
		label69.Location = location;
		this.Label75.Name = "Label75";
		System.Windows.Forms.Label label70 = this.Label75;
		size = new System.Drawing.Size(53, 13);
		label70.Size = size;
		this.Label75.TabIndex = 71;
		this.Label75.Text = "Posición";
		this._CHNoVisibles1.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisibles = this._CHNoVisibles1;
		location = new System.Drawing.Point(608, 189);
		cHNoVisibles.Location = location;
		this._CHNoVisibles1.Name = "CHNoVisibles1";
		System.Windows.Forms.CheckBox cHNoVisibles2 = this._CHNoVisibles1;
		size = new System.Drawing.Size(86, 17);
		cHNoVisibles2.Size = size;
		this._CHNoVisibles1.TabIndex = 123;
		this._CHNoVisibles1.Text = "no visibles";
		this._CHNoVisibles1.UseVisualStyleBackColor = true;
		this.LPropiedades1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedades1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedades = this.LPropiedades1;
		location = new System.Drawing.Point(594, 26);
		lPropiedades.Location = location;
		this.LPropiedades1.Name = "LPropiedades1";
		System.Windows.Forms.Label lPropiedades2 = this.LPropiedades1;
		size = new System.Drawing.Size(339, 18);
		lPropiedades2.Size = size;
		this.LPropiedades1.TabIndex = 114;
		this.LPropiedades1.Text = "Propiedades";
		this.LPropiedades1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PCodigo1.BackColor = System.Drawing.Color.Transparent;
		this.PCodigo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PCodigo1.Controls.Add(this._HSXc);
		this.PCodigo1.Controls.Add(this._VSYc);
		this.PCodigo1.Controls.Add(this.Label6);
		this.PCodigo1.Controls.Add(this._CBGCod1);
		this.PCodigo1.Controls.Add(this._TBDCod1);
		this.PCodigo1.Controls.Add(this.Label5);
		this.PCodigo1.Controls.Add(this._TBACod1);
		this.PCodigo1.Controls.Add(this.Label14);
		this.PCodigo1.Controls.Add(this.Label15);
		this.PCodigo1.Controls.Add(this.TBYCod1);
		this.PCodigo1.Controls.Add(this._CHVisibleCod1);
		this.PCodigo1.Controls.Add(this._CHLCod1);
		this.PCodigo1.Controls.Add(this.TBXCod1);
		this.PCodigo1.Controls.Add(this.Label51);
		this.PCodigo1.Controls.Add(this.Label52);
		this.PCodigo1.Enabled = false;
		System.Windows.Forms.Panel pCodigo = this.PCodigo1;
		location = new System.Drawing.Point(594, 42);
		pCodigo.Location = location;
		this.PCodigo1.Name = "PCodigo1";
		System.Windows.Forms.Panel pCodigo2 = this.PCodigo1;
		size = new System.Drawing.Size(339, 137);
		pCodigo2.Size = size;
		this.PCodigo1.TabIndex = 115;
		this._HSXc.LargeChange = 1;
		System.Windows.Forms.HScrollBar hSXc = this._HSXc;
		location = new System.Drawing.Point(142, 9);
		hSXc.Location = location;
		this._HSXc.Maximum = 500;
		this._HSXc.Minimum = 1;
		this._HSXc.Name = "HSXc";
		System.Windows.Forms.HScrollBar hSXc2 = this._HSXc;
		size = new System.Drawing.Size(28, 16);
		hSXc2.Size = size;
		this._HSXc.TabIndex = 132;
		this._HSXc.Value = 1;
		this._VSYc.LargeChange = 1;
		System.Windows.Forms.VScrollBar vSYc = this._VSYc;
		location = new System.Drawing.Point(236, 6);
		vSYc.Location = location;
		this._VSYc.Maximum = 400;
		this._VSYc.Minimum = 1;
		this._VSYc.Name = "VSYc";
		System.Windows.Forms.VScrollBar vSYc2 = this._VSYc;
		size = new System.Drawing.Size(16, 22);
		vSYc2.Size = size;
		this._VSYc.TabIndex = 131;
		this._VSYc.Value = 1;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label71 = this.Label6;
		location = new System.Drawing.Point(8, 35);
		label71.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label72 = this.Label6;
		size = new System.Drawing.Size(87, 13);
		label72.Size = size;
		this.Label6.TabIndex = 130;
		this.Label6.Text = "Grosor barras";
		this._CBGCod1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBGCod1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBGCod1.FormattingEnabled = true;
		this._CBGCod1.Items.AddRange(new object[2] { "2", "3" });
		System.Windows.Forms.ComboBox cBGCod = this._CBGCod1;
		location = new System.Drawing.Point(101, 32);
		cBGCod.Location = location;
		this._CBGCod1.Name = "CBGCod1";
		System.Windows.Forms.ComboBox cBGCod2 = this._CBGCod1;
		size = new System.Drawing.Size(36, 21);
		cBGCod2.Size = size;
		this._CBGCod1.TabIndex = 129;
		this._TBDCod1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBDCod1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDCod = this._TBDCod1;
		location = new System.Drawing.Point(101, 84);
		tBDCod.Location = location;
		this._TBDCod1.MaxLength = 2;
		this._TBDCod1.Name = "TBDCod1";
		System.Windows.Forms.TextBox tBDCod2 = this._TBDCod1;
		size = new System.Drawing.Size(36, 21);
		tBDCod2.Size = size;
		this._TBDCod1.TabIndex = 128;
		this._TBDCod1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label5;
		location = new System.Drawing.Point(47, 86);
		label73.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label74 = this.Label5;
		size = new System.Drawing.Size(46, 13);
		label74.Size = size;
		this.Label5.TabIndex = 127;
		this.Label5.Text = "Dígitos";
		this._TBACod1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBACod1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBACod = this._TBACod1;
		location = new System.Drawing.Point(101, 58);
		tBACod.Location = location;
		this._TBACod1.MaxLength = 3;
		this._TBACod1.Name = "TBACod1";
		System.Windows.Forms.TextBox tBACod2 = this._TBACod1;
		size = new System.Drawing.Size(36, 21);
		tBACod2.Size = size;
		this._TBACod1.TabIndex = 126;
		this._TBACod1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label14;
		location = new System.Drawing.Point(182, 9);
		label75.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label76 = this.Label14;
		size = new System.Drawing.Size(14, 13);
		label76.Size = size;
		this.Label14.TabIndex = 89;
		this.Label14.Text = "Y";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label15;
		location = new System.Drawing.Point(85, 9);
		label77.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label78 = this.Label15;
		size = new System.Drawing.Size(15, 13);
		label78.Size = size;
		this.Label15.TabIndex = 88;
		this.Label15.Text = "X";
		this.TBYCod1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYCod1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYCod = this.TBYCod1;
		location = new System.Drawing.Point(197, 6);
		tBYCod.Location = location;
		this.TBYCod1.MaxLength = 3;
		this.TBYCod1.Name = "TBYCod1";
		this.TBYCod1.ReadOnly = true;
		System.Windows.Forms.TextBox tBYCod2 = this.TBYCod1;
		size = new System.Drawing.Size(36, 21);
		tBYCod2.Size = size;
		this.TBYCod1.TabIndex = 87;
		this.TBYCod1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleCod1.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleCod = this._CHVisibleCod1;
		location = new System.Drawing.Point(257, 111);
		cHVisibleCod.Location = location;
		this._CHVisibleCod1.Name = "CHVisibleCod1";
		System.Windows.Forms.CheckBox cHVisibleCod2 = this._CHVisibleCod1;
		size = new System.Drawing.Size(62, 17);
		cHVisibleCod2.Size = size;
		this._CHVisibleCod1.TabIndex = 86;
		this._CHVisibleCod1.Text = "visible";
		this._CHVisibleCod1.UseVisualStyleBackColor = true;
		this._CHLCod1.AutoSize = true;
		System.Windows.Forms.CheckBox cHLCod = this._CHLCod1;
		location = new System.Drawing.Point(101, 111);
		cHLCod.Location = location;
		this._CHLCod1.Name = "CHLCod1";
		System.Windows.Forms.CheckBox cHLCod2 = this._CHLCod1;
		size = new System.Drawing.Size(111, 17);
		cHLCod2.Size = size;
		this._CHLCod1.TabIndex = 85;
		this._CHLCod1.Text = "número legible";
		this._CHLCod1.UseVisualStyleBackColor = true;
		this.TBXCod1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXCod1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXCod = this.TBXCod1;
		location = new System.Drawing.Point(101, 6);
		tBXCod.Location = location;
		this.TBXCod1.MaxLength = 3;
		this.TBXCod1.Name = "TBXCod1";
		this.TBXCod1.ReadOnly = true;
		System.Windows.Forms.TextBox tBXCod2 = this.TBXCod1;
		size = new System.Drawing.Size(36, 21);
		tBXCod2.Size = size;
		this.TBXCod1.TabIndex = 83;
		this.TBXCod1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label51.AutoSize = true;
		this.Label51.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label79 = this.Label51;
		location = new System.Drawing.Point(8, 10);
		label79.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label80 = this.Label51;
		size = new System.Drawing.Size(53, 13);
		label80.Size = size;
		this.Label51.TabIndex = 71;
		this.Label51.Text = "Posición";
		this.Label52.AutoSize = true;
		this.Label52.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label81 = this.Label52;
		location = new System.Drawing.Point(47, 60);
		label81.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label82 = this.Label52;
		size = new System.Drawing.Size(41, 13);
		label82.Size = size;
		this.Label52.TabIndex = 4;
		this.Label52.Text = "Altura";
		System.Windows.Forms.Button bCancelarE = this._BCancelarE1;
		location = new System.Drawing.Point(864, 186);
		bCancelarE.Location = location;
		this._BCancelarE1.Name = "BCancelarE1";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE1;
		size = new System.Drawing.Size(69, 22);
		bCancelarE2.Size = size;
		this._BCancelarE1.TabIndex = 77;
		this._BCancelarE1.Text = "Cancelar";
		this._BCancelarE1.UseVisualStyleBackColor = true;
		this._BCancelarE1.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE1;
		location = new System.Drawing.Point(705, 186);
		bModificarE.Location = location;
		this._BModificarE1.Name = "BModificarE1";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE1;
		size = new System.Drawing.Size(77, 22);
		bModificarE2.Size = size;
		this._BModificarE1.TabIndex = 78;
		this._BModificarE1.Text = "Modificar";
		this._BModificarE1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE1;
		location = new System.Drawing.Point(788, 186);
		bAceptarE.Location = location;
		this._BAceptarE1.Name = "BAceptarE1";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE1;
		size = new System.Drawing.Size(69, 22);
		bAceptarE2.Size = size;
		this._BAceptarE1.TabIndex = 76;
		this._BAceptarE1.Text = "Aceptar";
		this._BAceptarE1.UseVisualStyleBackColor = true;
		this._BAceptarE1.Visible = false;
		this._PanelE1.AllowDrop = true;
		this._PanelE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelE1.Controls.Add(this._Button09);
		this._PanelE1.Controls.Add(this._Button08);
		this._PanelE1.Controls.Add(this._Button07);
		this._PanelE1.Controls.Add(this._Button06);
		this._PanelE1.Controls.Add(this._Button00);
		this._PanelE1.Controls.Add(this._Button05);
		this._PanelE1.Controls.Add(this._Button03);
		this._PanelE1.Controls.Add(this._Button04);
		this._PanelE1.Controls.Add(this._Button02);
		this._PanelE1.Controls.Add(this._Button01);
		System.Windows.Forms.Panel panelE = this._PanelE1;
		location = new System.Drawing.Point(23, 26);
		panelE.Location = location;
		this._PanelE1.Name = "PanelE1";
		System.Windows.Forms.Panel panelE2 = this._PanelE1;
		size = new System.Drawing.Size(528, 173);
		panelE2.Size = size;
		this._PanelE1.TabIndex = 24;
		this._Button09.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button09.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button09;
		location = new System.Drawing.Point(0, 152);
		button49.Location = location;
		this._Button09.Name = "Button09";
		System.Windows.Forms.Button button50 = this._Button09;
		size = new System.Drawing.Size(110, 19);
		button50.Size = size;
		this._Button09.TabIndex = 125;
		this._Button09.Text = "Elemento 09";
		this._Button09.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button09.UseVisualStyleBackColor = true;
		this._Button09.Visible = false;
		this._Button08.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button08.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this._Button08;
		location = new System.Drawing.Point(0, 133);
		button51.Location = location;
		this._Button08.Name = "Button08";
		System.Windows.Forms.Button button52 = this._Button08;
		size = new System.Drawing.Size(110, 19);
		button52.Size = size;
		this._Button08.TabIndex = 124;
		this._Button08.Text = "Elemento 08";
		this._Button08.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button08.UseVisualStyleBackColor = true;
		this._Button08.Visible = false;
		this._Button07.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button07.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this._Button07;
		location = new System.Drawing.Point(0, 114);
		button53.Location = location;
		this._Button07.Name = "Button07";
		System.Windows.Forms.Button button54 = this._Button07;
		size = new System.Drawing.Size(110, 19);
		button54.Size = size;
		this._Button07.TabIndex = 123;
		this._Button07.Text = "Elemento 07";
		this._Button07.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button07.UseVisualStyleBackColor = true;
		this._Button07.Visible = false;
		this._Button06.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button06.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this._Button06;
		location = new System.Drawing.Point(0, 95);
		button55.Location = location;
		this._Button06.Name = "Button06";
		System.Windows.Forms.Button button56 = this._Button06;
		size = new System.Drawing.Size(110, 19);
		button56.Size = size;
		this._Button06.TabIndex = 10;
		this._Button06.Text = "Elemento 06";
		this._Button06.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button06.UseVisualStyleBackColor = true;
		this._Button06.Visible = false;
		this._Button00.BackgroundImage = Nobel.My.Resources.Resources.MISC25;
		this._Button00.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._Button00.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button00.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this._Button00;
		location = new System.Drawing.Point(403, -1);
		button57.Location = location;
		this._Button00.Name = "Button00";
		System.Windows.Forms.Button button58 = this._Button00;
		size = new System.Drawing.Size(110, 57);
		button58.Size = size;
		this._Button00.TabIndex = 9;
		this._Button00.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button00.UseVisualStyleBackColor = true;
		this._Button00.Visible = false;
		this._Button05.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button05.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this._Button05;
		location = new System.Drawing.Point(0, 76);
		button59.Location = location;
		this._Button05.Name = "Button05";
		System.Windows.Forms.Button button60 = this._Button05;
		size = new System.Drawing.Size(110, 19);
		button60.Size = size;
		this._Button05.TabIndex = 8;
		this._Button05.Text = "Elemento 05";
		this._Button05.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button05.UseVisualStyleBackColor = true;
		this._Button05.Visible = false;
		this._Button03.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button03.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this._Button03;
		location = new System.Drawing.Point(0, 38);
		button61.Location = location;
		this._Button03.Name = "Button03";
		System.Windows.Forms.Button button62 = this._Button03;
		size = new System.Drawing.Size(110, 19);
		button62.Size = size;
		this._Button03.TabIndex = 7;
		this._Button03.Text = "Elemento 03";
		this._Button03.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button03.UseVisualStyleBackColor = true;
		this._Button03.Visible = false;
		this._Button04.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button04.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this._Button04;
		location = new System.Drawing.Point(0, 57);
		button63.Location = location;
		this._Button04.Name = "Button04";
		System.Windows.Forms.Button button64 = this._Button04;
		size = new System.Drawing.Size(110, 19);
		button64.Size = size;
		this._Button04.TabIndex = 7;
		this._Button04.Text = "Elemento 04";
		this._Button04.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button04.UseVisualStyleBackColor = true;
		this._Button04.Visible = false;
		this._Button02.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button02.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button02.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this._Button02;
		location = new System.Drawing.Point(0, 19);
		button65.Location = location;
		this._Button02.Name = "Button02";
		System.Windows.Forms.Button button66 = this._Button02;
		size = new System.Drawing.Size(110, 19);
		button66.Size = size;
		this._Button02.TabIndex = 6;
		this._Button02.Text = "Elemento 02";
		this._Button02.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button02.UseVisualStyleBackColor = true;
		this._Button02.Visible = false;
		this._Button01.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button01.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button01.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this._Button01;
		location = new System.Drawing.Point(0, 0);
		button67.Location = location;
		this._Button01.Name = "Button01";
		System.Windows.Forms.Button button68 = this._Button01;
		size = new System.Drawing.Size(110, 19);
		button68.Size = size;
		this._Button01.TabIndex = 5;
		this._Button01.Text = "Elemento 01";
		this._Button01.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button01.UseVisualStyleBackColor = true;
		this._Button01.Visible = false;
		System.Windows.Forms.Button bRecopilar = this._BRecopilar;
		location = new System.Drawing.Point(222, 15);
		bRecopilar.Location = location;
		this._BRecopilar.Name = "BRecopilar";
		System.Windows.Forms.Button bRecopilar2 = this._BRecopilar;
		size = new System.Drawing.Size(77, 22);
		bRecopilar2.Size = size;
		this._BRecopilar.TabIndex = 224;
		this._BRecopilar.Text = "Recopilar";
		this._BRecopilar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPegar = this._BPegar;
		location = new System.Drawing.Point(91, 14);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		size = new System.Drawing.Size(69, 24);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 186;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = true;
		this._BPegar.Visible = false;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(15, 14);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(69, 24);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 185;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = true;
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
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
		this.MSPrincipal.TabIndex = 125;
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
		this._TSMIIntercambios.Text = "Intercamhios";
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
		this._TSMIEtiquetas.Enabled = false;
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
		this.GBFormato.BackColor = System.Drawing.Color.Transparent;
		this.GBFormato.Controls.Add(this._BRecopilar);
		this.GBFormato.Controls.Add(this._BAjustar);
		this.GBFormato.Controls.Add(this.CBZoom);
		this.GBFormato.Controls.Add(this.Label7);
		this.GBFormato.Controls.Add(this._BEliminar);
		this.GBFormato.Controls.Add(this._BCrear);
		this.GBFormato.Controls.Add(this._BSelec);
		this.GBFormato.Controls.Add(this.Label77);
		this.GBFormato.Controls.Add(this.CBFormato);
		System.Windows.Forms.GroupBox gBFormato = this.GBFormato;
		location = new System.Drawing.Point(82, 24);
		gBFormato.Location = location;
		this.GBFormato.Name = "GBFormato";
		System.Windows.Forms.GroupBox gBFormato2 = this.GBFormato;
		size = new System.Drawing.Size(709, 46);
		gBFormato2.Size = size;
		this.GBFormato.TabIndex = 184;
		this.GBFormato.TabStop = false;
		System.Windows.Forms.Button bAjustar = this._BAjustar;
		location = new System.Drawing.Point(612, 15);
		bAjustar.Location = location;
		this._BAjustar.Name = "BAjustar";
		System.Windows.Forms.Button bAjustar2 = this._BAjustar;
		size = new System.Drawing.Size(83, 22);
		bAjustar2.Size = size;
		this._BAjustar.TabIndex = 122;
		this._BAjustar.Text = "Ajustar";
		this._BAjustar.UseVisualStyleBackColor = true;
		this.CBZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBZoom.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBZoom.FormattingEnabled = true;
		this.CBZoom.Items.AddRange(new object[2] { "x 1", "x 2" });
		System.Windows.Forms.ComboBox cBZoom = this.CBZoom;
		location = new System.Drawing.Point(554, 15);
		cBZoom.Location = location;
		this.CBZoom.Name = "CBZoom";
		System.Windows.Forms.ComboBox cBZoom2 = this.CBZoom;
		size = new System.Drawing.Size(51, 21);
		cBZoom2.Size = size;
		this.CBZoom.TabIndex = 121;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label7;
		location = new System.Drawing.Point(507, 19);
		label83.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label84 = this.Label7;
		size = new System.Drawing.Size(40, 13);
		label84.Size = size;
		this.Label7.TabIndex = 120;
		this.Label7.Text = "Zoom";
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(408, 15);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(77, 22);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 119;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(324, 15);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(77, 22);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 118;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSelec = this._BSelec;
		location = new System.Drawing.Point(133, 15);
		bSelec.Location = location;
		this._BSelec.Name = "BSelec";
		System.Windows.Forms.Button bSelec2 = this._BSelec;
		size = new System.Drawing.Size(83, 22);
		bSelec2.Size = size;
		this._BSelec.TabIndex = 117;
		this._BSelec.Text = "Seleccionar";
		this._BSelec.UseVisualStyleBackColor = true;
		this.Label77.AutoSize = true;
		this.Label77.BackColor = System.Drawing.Color.Transparent;
		this.Label77.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label85 = this.Label77;
		location = new System.Drawing.Point(16, 18);
		label85.Location = location;
		this.Label77.Name = "Label77";
		System.Windows.Forms.Label label86 = this.Label77;
		size = new System.Drawing.Size(54, 13);
		label86.Size = size;
		this.Label77.TabIndex = 115;
		this.Label77.Text = "Formato";
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormato.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(75, 15);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(51, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 116;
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
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BCopiar);
		this.GroupBox1.Controls.Add(this._BPegar);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(808, 24);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(174, 46);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 221;
		this.GroupBox1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.GBFormato);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.GBFormatoN);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu57_FormatoEtiquetas";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Formato de Etiquetas]";
		this.GBFormatoN.ResumeLayout(false);
		this.GBFormatoN.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		this.Panel6.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.PTexto1.ResumeLayout(false);
		this.PTexto1.PerformLayout();
		this.PCodigo1.ResumeLayout(false);
		this.PCodigo1.PerformLayout();
		this._PanelE1.ResumeLayout(false);
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GBFormato.ResumeLayout(false);
		this.GBFormato.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ParametrizacionForEti_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Formatos de Etiquetas]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Formatos de Etiquetas]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		LeerContenidos();
		LeerFormatos();
		CBZoom.Text = "x 1";
		divisor = 2;
		CBFormato.Text = "1";
		fto = 1;
		LeerComponentes(fto);
		if (Operators.CompareString(Strings.Mid(perfil, 35, 1), "1", TextCompare: false) == 0)
		{
			BModificarE1.Enabled = true;
			BCrear.Enabled = true;
			BEliminar.Enabled = true;
		}
		else
		{
			BModificarE1.Enabled = false;
			BCrear.Enabled = false;
			BEliminar.Enabled = false;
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

	private void ParamEti_Activated(object sender, EventArgs e)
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
				TSMIEtiquetas.Enabled = false;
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

	private void LeerContenidos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE barra= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				CBConTxt1.Items.Clear();
				while (oleDbDataReader.Read())
				{
					CBConTxt1.Items.Add(oleDbDataReader["nombre"].ToString());
				}
				CBConTxt1.Items.Add("");
			}
		}
	}

	private void LeerFormatos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'etiquetas' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				CBFormato.Items.Clear();
				while (oleDbDataReader.Read())
				{
					CBFormato.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
		}
	}

	private void LeerComponentes(int conjunto)
	{
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(conjunto) + " ORDER BY elemento", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						return;
					}
					bool flag = false;
					while (oleDbDataReader.Read())
					{
						int num = conjunto * 10 - 10;
						elemento = Conversions.ToInteger(oleDbDataReader["elemento"]) - num;
						itipoele[elemento] = oleDbDataReader["tipo"].ToString();
						iposicionx[elemento] = (int)Math.Round((double)Conversions.ToInteger(oleDbDataReader["posicionx"]) / (double)divisor);
						iposiciony[elemento] = (int)Math.Round((double)Conversions.ToInteger(oleDbDataReader["posiciony"]) / (double)divisor);
						ivisible[elemento] = (byte)Conversions.ToInteger(oleDbDataReader["habilitado"]);
						string text = oleDbDataReader["formato"].ToString();
						if (text.Length >= 5)
						{
							if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
							{
								if (Versioned.IsNumeric(Strings.Mid(text, 1, 1)))
								{
									iorien[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 1, 1));
								}
								else
								{
									iorien[elemento] = 0;
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 2, 1)))
								{
									igrosorx[elemento] = Strings.Mid(text, 2, 1);
								}
								else
								{
									igrosorx[elemento] = Conversions.ToString(2);
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 3, 1)))
								{
									igrosory[elemento] = Strings.Mid(text, 3, 1);
								}
								else
								{
									igrosory[elemento] = Conversions.ToString(1);
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 4, 2)))
								{
									ilargo[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 4, 2));
								}
								else
								{
									ilargo[elemento] = 20;
								}
								icontenido[elemento] = Conversions.ToInteger(oleDbDataReader["numero"]);
							}
							if (Operators.CompareString(itipoele[elemento], "C", TextCompare: false) == 0)
							{
								if (Versioned.IsNumeric(Strings.Mid(text, 1, 1)))
								{
									igrosorx[elemento] = Strings.Mid(text, 1, 1);
								}
								else
								{
									igrosorx[elemento] = Conversions.ToString(2);
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 6, 2)))
								{
									ilargo[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 6, 2));
								}
								else
								{
									ilargo[elemento] = 8;
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 3, 3)))
								{
									ialtura[elemento] = Conversions.ToInteger(Strings.Mid(text, 3, 3));
								}
								else
								{
									ialtura[elemento] = 80;
								}
								if (Versioned.IsNumeric(Strings.Mid(text, 2, 1)))
								{
									ilegible[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 2, 1));
								}
								else
								{
									ilegible[elemento] = 1;
								}
							}
						}
						bool flag2 = true;
						if (!CHNoVisibles1.Checked & (ivisible[elemento] == 0))
						{
							flag2 = false;
						}
						if (flag2)
						{
							if (Operators.CompareString(itipoele[elemento], "C", TextCompare: false) == 0)
							{
								MostrarElementoC(elemento, iposicionx[elemento], iposiciony[elemento]);
							}
							if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
							{
								MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
							}
						}
						else
						{
							OcultarElemento(elemento);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Error al Leer Componentes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void OcultarElementos()
	{
		Button00.Visible = false;
		Button01.Visible = false;
		Button02.Visible = false;
		Button03.Visible = false;
		Button04.Visible = false;
		Button05.Visible = false;
		Button06.Visible = false;
		Button07.Visible = false;
		Button08.Visible = false;
		Button09.Visible = false;
	}

	private void OcultarElemento(int item)
	{
		switch (item)
		{
		case 0:
			Button00.Visible = false;
			break;
		case 1:
			Button01.Visible = false;
			break;
		case 2:
			Button02.Visible = false;
			break;
		case 3:
			Button03.Visible = false;
			break;
		case 4:
			Button04.Visible = false;
			break;
		case 5:
			Button05.Visible = false;
			break;
		case 6:
			Button06.Visible = false;
			break;
		case 7:
			Button07.Visible = false;
			break;
		case 8:
			Button08.Visible = false;
			break;
		case 9:
			Button09.Visible = false;
			break;
		}
	}

	private void MostrarElementoC(int item, int corX, int corY)
	{
		checked
		{
			int num = (corX - 1) * 1;
			int num2 = (corY - 1) * 1;
			Color backColor = colorelemento;
			if (item == 0)
			{
				Button00.Visible = true;
				Button button = Button00;
				Point location = new Point(num, num2);
				button.Location = location;
				Button00.BackColor = backColor;
			}
		}
	}

	private void MostrarElementoT(int item, int corX, int corY, string nombre, int orient)
	{
		checked
		{
			int num = (corX - 1) * 1;
			int num2 = (corY - 1) * 1;
			Color backColor = colorelemento;
			switch (item)
			{
			case 1:
			{
				Button01.Visible = true;
				Button button22 = Button01;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button01.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button01.Text = nombre;
				}
				if (orient == 0)
				{
					Button button23 = Button01;
					Size size = new Size(100, 19);
					button23.Size = size;
				}
				else
				{
					Button button24 = Button01;
					Size size = new Size(19, 100);
					button24.Size = size;
				}
				break;
			}
			case 2:
			{
				Button02.Visible = true;
				Button button10 = Button02;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button02.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button02.Text = nombre;
				}
				if (orient == 0)
				{
					Button button11 = Button02;
					Size size = new Size(100, 19);
					button11.Size = size;
				}
				else
				{
					Button button12 = Button02;
					Size size = new Size(19, 100);
					button12.Size = size;
				}
				break;
			}
			case 3:
			{
				Button03.Visible = true;
				Button button13 = Button03;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button03.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button03.Text = nombre;
				}
				if (orient == 0)
				{
					Button button14 = Button03;
					Size size = new Size(100, 19);
					button14.Size = size;
				}
				else
				{
					Button button15 = Button03;
					Size size = new Size(19, 100);
					button15.Size = size;
				}
				break;
			}
			case 4:
			{
				Button04.Visible = true;
				Button button7 = Button04;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button04.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button04.Text = nombre;
				}
				if (orient == 0)
				{
					Button button8 = Button04;
					Size size = new Size(100, 19);
					button8.Size = size;
				}
				else
				{
					Button button9 = Button04;
					Size size = new Size(19, 100);
					button9.Size = size;
				}
				break;
			}
			case 5:
			{
				Button05.Visible = true;
				Button button19 = Button05;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button05.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button05.Text = nombre;
				}
				if (orient == 0)
				{
					Button button20 = Button05;
					Size size = new Size(100, 19);
					button20.Size = size;
				}
				else
				{
					Button button21 = Button05;
					Size size = new Size(19, 100);
					button21.Size = size;
				}
				break;
			}
			case 6:
			{
				Button06.Visible = true;
				Button button25 = Button06;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button06.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button06.Text = nombre;
				}
				if (orient == 0)
				{
					Button button26 = Button06;
					Size size = new Size(100, 19);
					button26.Size = size;
				}
				else
				{
					Button button27 = Button06;
					Size size = new Size(19, 100);
					button27.Size = size;
				}
				break;
			}
			case 7:
			{
				Button07.Visible = true;
				Button button4 = Button07;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button07.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button07.Text = nombre;
				}
				if (orient == 0)
				{
					Button button5 = Button07;
					Size size = new Size(100, 19);
					button5.Size = size;
				}
				else
				{
					Button button6 = Button07;
					Size size = new Size(19, 100);
					button6.Size = size;
				}
				break;
			}
			case 8:
			{
				Button08.Visible = true;
				Button button16 = Button08;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button08.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button08.Text = nombre;
				}
				if (orient == 0)
				{
					Button button17 = Button08;
					Size size = new Size(100, 19);
					button17.Size = size;
				}
				else
				{
					Button button18 = Button08;
					Size size = new Size(19, 100);
					button18.Size = size;
				}
				break;
			}
			case 9:
			{
				Button09.Visible = true;
				Button button = Button09;
				Point location = new Point(num, num2);
				button.Location = location;
				Button09.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button09.Text = nombre;
				}
				if (orient == 0)
				{
					Button button2 = Button09;
					Size size = new Size(100, 19);
					button2.Size = size;
				}
				else
				{
					Button button3 = Button09;
					Size size = new Size(19, 100);
					button3.Size = size;
				}
				break;
			}
			}
		}
	}

	private void LeerComponente(int conjunto, int ele)
	{
		if (ele == -1)
		{
			LPropiedades1.Text = "Propiedades";
		}
		Point location;
		if (ele == 0)
		{
			LPropiedades1.Text = "Propiedades de Elemento " + ele;
			Panel pCodigo = PCodigo1;
			location = new Point(594, 44);
			pCodigo.Location = location;
			PTexto1.Visible = false;
			PCodigo1.Visible = true;
			TBXCod1.Text = Strings.Format(iposicionx[ele], "00");
			TBYCod1.Text = Strings.Format(iposiciony[ele], "00");
			CBGCod1.Text = igrosorx[ele];
			TBACod1.Text = Conversions.ToString(ialtura[ele]);
			TBDCod1.Text = Conversions.ToString(ilargo[ele]);
			HSXc.Value = iposicionx[ele];
			VSYc.Value = iposiciony[ele];
			if (ilegible[ele] == 0)
			{
				CHLCod1.Checked = false;
			}
			else
			{
				CHLCod1.Checked = true;
			}
			if (ivisible[ele] == 0)
			{
				CHVisibleCod1.Checked = false;
			}
			else
			{
				CHVisibleCod1.Checked = true;
			}
			return;
		}
		LPropiedades1.Text = "Propiedades de Elemento " + ele;
		Panel pTexto = PTexto1;
		location = new Point(594, 44);
		pTexto.Location = location;
		PCodigo1.Visible = false;
		PTexto1.Visible = true;
		TBXTxt1.Text = Strings.Format(iposicionx[ele], "00");
		TBYTxt1.Text = Strings.Format(iposiciony[ele], "00");
		CBGxTxt1.Text = igrosorx[ele];
		CBGyTxt1.Text = igrosory[ele];
		HSXt.Value = iposicionx[ele];
		VSYt.Value = iposiciony[ele];
		if (iorien[ele] == 0)
		{
			CBOrienTxt1.Text = "horizontal";
		}
		if (iorien[ele] == 1)
		{
			CBOrienTxt1.Text = "vertical arriba/abajo";
		}
		if (iorien[ele] == 3)
		{
			CBOrienTxt1.Text = "vertical abajo/arriba";
		}
		CBConTxt1.Text = NombreDe(Conversions.ToString(icontenido[ele]));
		TBCharTxt1.Text = Conversions.ToString(ilargo[ele]);
		if (ivisible[ele] == 0)
		{
			CHVisibleTxt1.Checked = false;
		}
		else
		{
			CHVisibleTxt1.Checked = true;
		}
	}

	private void PanelE_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void PanelE1_DragOver(object sender, DragEventArgs e)
	{
		int num = 70;
		int num2 = 134;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		elemento = Conversions.ToInteger(Strings.Right(str, 2));
		checked
		{
			int num3 = (int)Math.Round(Conversion.Int((double)(e.X - num - Location.X) / 1.0));
			int num4 = (int)Math.Round(Conversion.Int((double)(e.Y - num2 - Location.Y) / 1.0));
			if ((num3 > 440) & (Operators.CompareString(itipoele[elemento], "C", TextCompare: false) == 0))
			{
				num3 = 440;
			}
			if ((num3 > 450) & (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) & (iorien[elemento] == 0))
			{
				num3 = 450;
			}
			if ((num3 > 520) & (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) & (iorien[elemento] > 0))
			{
				num3 = 520;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			if ((num4 > 155) & (divisor == 2) & (iorien[elemento] == 0))
			{
				num4 = 155;
			}
			if ((num4 > 155) & (divisor == 2) & (iorien[elemento] > 0))
			{
				num4 = 155;
			}
			if ((num4 > 265) & (divisor == 1) & (iorien[elemento] == 0))
			{
				num4 = 265;
			}
			if ((num4 > 265) & (divisor == 1) & (iorien[elemento] > 0))
			{
				num4 = 265;
			}
			if (num4 < 0)
			{
				num4 = 0;
			}
			iposicionx[elemento] = num3 + 1;
			iposiciony[elemento] = num4 + 1;
			if (Operators.CompareString(itipoele[elemento], "C", TextCompare: false) == 0)
			{
				MostrarElementoC(elemento, iposicionx[elemento], iposiciony[elemento]);
				LeerComponente(fto, elemento);
			}
			if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
			{
				MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
				LeerComponente(fto, elemento);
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
		LeerComponente(fto, elemento);
		if (!BModificarE1.Visible)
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

	private void BSelec_Click(object sender, EventArgs e)
	{
		fto = Conversions.ToInteger(CBFormato.Text);
		GBFormatoN.Text = "Formato " + CBFormato.Text;
		OcultarElementos();
		LeerComponentes(fto);
	}

	private void BAjustar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBZoom.Text, "x 1", TextCompare: false) == 0)
		{
			divisor = 2;
			Panel panelE = PanelE1;
			Size size = new Size(551, 173);
			panelE.Size = size;
		}
		if (Operators.CompareString(CBZoom.Text, "x 2", TextCompare: false) == 0)
		{
			divisor = 1;
			Panel panelE2 = PanelE1;
			Size size = new Size(551, 285);
			panelE2.Size = size;
		}
		LeerComponentes(fto);
	}

	private void BModificarE1_Click(object sender, EventArgs e)
	{
		GBFormato.Enabled = false;
		PCodigo1.Enabled = true;
		PTexto1.Enabled = true;
		CHNoVisibles1.Visible = false;
		BModificarE1.Visible = false;
		BAceptarE1.Visible = true;
		BCancelarE1.Visible = true;
		BCopiar.Visible = false;
		BPegar.Visible = true;
	}

	private void BAceptarE1_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = fto * 10 - 10;
			int num2 = 0;
			int num3;
			int num4;
			do
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				if (iposicionx[num2] > 450)
				{
					iposicionx[num2] = 450;
				}
				if ((iposiciony[num2] > 155) & (divisor == 2))
				{
					iposiciony[num2] = 155;
				}
				if ((iposiciony[num2] > 265) & (divisor == 1))
				{
					iposiciony[num2] = 265;
				}
				string text = "UPDATE elementosinfL SET ";
				text = text + "posicionx= " + Conversions.ToString(iposicionx[num2] * divisor) + ", posiciony= " + Conversions.ToString(iposiciony[num2] * divisor) + ", ";
				if (Operators.CompareString(itipoele[num2], "C", TextCompare: false) == 0)
				{
					string text2 = igrosorx[num2] + ilegible[num2] + Strings.Format(ialtura[num2], "000") + Strings.Format(ilargo[num2], "00");
					text = text + "formato= '" + text2 + "', numero= 0, ";
				}
				if (Operators.CompareString(itipoele[num2], "T", TextCompare: false) == 0)
				{
					string text2 = iorien[num2] + igrosorx[num2] + igrosory[num2] + Strings.Format(ilargo[num2], "00");
					text = text + "formato= '" + text2 + "', numero= " + Conversions.ToString(icontenido[num2]) + ", ";
				}
				text = text + "habilitado= " + Conversions.ToString(ivisible[num2]) + " WHERE seccion= 'B' AND elemento= " + Conversions.ToString(num + num2);
				OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					oleDbConnection.Close();
				}
				num2++;
				num3 = num2;
				num4 = 9;
			}
			while (num3 <= num4);
			GBFormato.Enabled = true;
			PCodigo1.Enabled = false;
			PTexto1.Enabled = false;
			CHNoVisibles1.Visible = true;
			BModificarE1.Visible = true;
			BAceptarE1.Visible = false;
			BCancelarE1.Visible = false;
			BCopiar.Visible = true;
			BPegar.Visible = false;
			LeerComponentes(fto);
		}
	}

	private void BCancelarE1_Click(object sender, EventArgs e)
	{
		GBFormato.Enabled = true;
		PCodigo1.Enabled = false;
		PTexto1.Enabled = false;
		CHNoVisibles1.Visible = true;
		BModificarE1.Visible = true;
		BAceptarE1.Visible = false;
		BCancelarE1.Visible = false;
		BCopiar.Visible = true;
		BPegar.Visible = false;
		LeerComponentes(fto);
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Crear un nuevo Formato para Etiquetas?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'etiquetas' ORDER BY numero DESC", oleDbConnection);
		checked
		{
			int num = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["numero"]) + 1;
				}
			}
			int num2 = num * 10 - 10;
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("INSERT INTO formatosL (numero, tipo) VALUES (" + Conversions.ToString(num) + ", 'etiquetas')", oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			string text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
			string[] array = new string[10]
			{
				text + Conversions.ToString(num) + ", " + num2 + ", 0, 'codigob', 1, 1, 'B', 'C', 0, '2108008', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 1) + ", 0, 'texto1', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 2) + ", 0, 'texto2', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 3) + ", 0, 'texto3', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 4) + ", 0, 'texto4', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 5) + ", 0, 'texto5', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 6) + ", 0, 'texto6', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 7) + ", 0, 'texto7', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 8) + ", 0, 'texto8', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')",
				text + Conversions.ToString(num) + ", " + (num2 + 9) + ", 0, 'texto9', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')"
			};
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			OleDbCommand oleDbCommand3 = new OleDbCommand(array[0], oleDbConnection3);
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			int num3 = 1;
			int num4;
			int num5;
			do
			{
				oleDbCommand3 = new OleDbCommand(array[num3], oleDbConnection3);
				objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num3++;
				num4 = num3;
				num5 = 9;
			}
			while (num4 <= num5);
			oleDbConnection3.Close();
			CBFormato.Items.Add(num.ToString());
			CBFormato.Text = num.ToString();
			GBFormatoN.Text = "Formato " + num;
			OcultarElementos();
			CHNoVisibles1.Checked = true;
			fto = num;
			LeerComponentes(fto);
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(CBFormato.Text, "1", TextCompare: false) == 0) | (Operators.CompareString(CBFormato.Text, "2", TextCompare: false) == 0) | (Operators.CompareString(CBFormato.Text, "3", TextCompare: false) == 0))
		{
			MessageBox.Show("Este Formato no puede ser eliminado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (MessageBox.Show("Eliminar Formato " + CBFormato.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosinfL WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND seccion= 'B'", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM formatosL WHERE numero= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND tipo= 'etiquetas'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerFormatos();
			CBFormato.Text = "1";
			GBFormatoN.Text = "Formato 1";
			OcultarElementos();
			CHNoVisibles1.Checked = true;
			fto = 1;
			LeerComponentes(fto);
		}
	}

	private void BRecopilar_Click(object sender, EventArgs e)
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT estacion FROM parametroslocL WHERE formato= '" + CBFormato.Text + "' ORDER BY estacion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + oleDbDataReader["estacion"].ToString() + "; ";
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Este formato no es ocupado por ninguna Estación de Trabajo!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("Este formato es ocupado por estaciones: " + text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(fto) + " ORDER BY elemento", oleDbConnection);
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
						int num = fto * 10 - 10;
						elemento = Conversions.ToInteger(oleDbDataReader["elemento"]) - num;
						mtipoele[elemento] = oleDbDataReader["tipo"].ToString();
						mposicionx[elemento] = (int)Math.Round((double)Conversions.ToInteger(oleDbDataReader["posicionx"]) / (double)divisor);
						mposiciony[elemento] = (int)Math.Round((double)Conversions.ToInteger(oleDbDataReader["posiciony"]) / (double)divisor);
						mvisible[elemento] = (byte)Conversions.ToInteger(oleDbDataReader["habilitado"]);
						string text = oleDbDataReader["formato"].ToString();
						if (text.Length >= 5)
						{
							if (Operators.CompareString(mtipoele[elemento], "T", TextCompare: false) == 0)
							{
								morien[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 1, 1));
								mgrosorx[elemento] = Strings.Mid(text, 2, 1);
								mgrosory[elemento] = Strings.Mid(text, 3, 1);
								mlargo[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 4, 2));
								mcontenido[elemento] = Conversions.ToInteger(oleDbDataReader["numero"]);
							}
							if (Operators.CompareString(mtipoele[elemento], "C", TextCompare: false) == 0)
							{
								mgrosorx[elemento] = Strings.Mid(text, 1, 1);
								mlargo[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 6, 2));
								maltura[elemento] = Conversions.ToInteger(Strings.Mid(text, 3, 3));
								mlegible[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 2, 1));
							}
						}
					}
				}
			}
			MessageBox.Show("Definición de formato memorizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		int num = 0;
		int num2;
		int num3;
		do
		{
			itipoele[num] = mtipoele[num];
			iposicionx[num] = mposicionx[num];
			iposiciony[num] = mposiciony[num];
			ivisible[num] = mvisible[num];
			iorien[num] = morien[num];
			igrosorx[num] = mgrosorx[num];
			igrosory[num] = mgrosory[num];
			ilargo[num] = mlargo[num];
			icontenido[num] = mcontenido[num];
			ialtura[num] = maltura[num];
			ilegible[num] = mlegible[num];
			bool flag = true;
			if (!CHNoVisibles1.Checked & (ivisible[num] == 0))
			{
				flag = false;
			}
			if (flag)
			{
				if (Operators.CompareString(itipoele[num], "C", TextCompare: false) == 0)
				{
					MostrarElementoC(num, iposicionx[num], iposiciony[num]);
				}
				if (Operators.CompareString(itipoele[num], "T", TextCompare: false) == 0)
				{
					MostrarElementoT(num, iposicionx[num], iposiciony[num], NombreDe(Conversions.ToString(icontenido[num])), iorien[num]);
				}
			}
			else
			{
				OcultarElemento(num);
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 9;
		}
		while (num2 <= num3);
	}

	private void CBGCod1_SelectedIndexChanged(object sender, EventArgs e)
	{
		igrosorx[elemento] = CBGCod1.Text;
	}

	private void CBGxTxt1_SelectedIndexChanged(object sender, EventArgs e)
	{
		igrosorx[elemento] = CBGxTxt1.Text;
	}

	private void CBGyTxt1_SelectedIndexChanged(object sender, EventArgs e)
	{
		igrosory[elemento] = CBGyTxt1.Text;
	}

	private void CBOrienTxt1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBOrienTxt1.Text, "horizontal", TextCompare: false) == 0)
		{
			iorien[elemento] = 0;
		}
		if (Operators.CompareString(CBOrienTxt1.Text, "vertical arriba/abajo", TextCompare: false) == 0)
		{
			iorien[elemento] = 1;
		}
		if (Operators.CompareString(CBOrienTxt1.Text, "vertical abajo/arriba", TextCompare: false) == 0)
		{
			iorien[elemento] = 3;
		}
		MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
	}

	private void CBConTxt1_SelectedIndexChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = Conversions.ToInteger(NumeroDe(CBConTxt1.Text));
		MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
	}

	private void TBACod1_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBACod1.Text))
		{
			ialtura[elemento] = Conversions.ToInteger(TBACod1.Text);
		}
	}

	private void TBDCod1_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBDCod1.Text))
		{
			ilargo[elemento] = Conversions.ToByte(TBDCod1.Text);
		}
	}

	private void TBCharTxt1_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBCharTxt1.Text))
		{
			ilargo[elemento] = Conversions.ToByte(TBCharTxt1.Text);
		}
	}

	private void CHLCod1_CheckedChanged(object sender, EventArgs e)
	{
		if (CHLCod1.Checked)
		{
			ilegible[elemento] = 1;
		}
		else
		{
			ilegible[elemento] = 0;
		}
	}

	private void CHVisibleCod1_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleCod1.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleTxt1_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleTxt1.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHNoVisiblesCod1_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes(fto);
	}

	private void HSX_Scroll(object sender, ScrollEventArgs e)
	{
		TBXCod1.Text = Strings.Format(e.NewValue, "000");
		iposicionx[elemento] = Conversions.ToInteger(TBXCod1.Text);
		MostrarElementoC(elemento, iposicionx[elemento], iposiciony[elemento]);
	}

	private void VSY_Scroll(object sender, ScrollEventArgs e)
	{
		TBYCod1.Text = Strings.Format(e.NewValue, "000");
		iposiciony[elemento] = Conversions.ToInteger(TBYCod1.Text);
		MostrarElementoC(elemento, iposicionx[elemento], iposiciony[elemento]);
	}

	private void HSXt_Scroll(object sender, ScrollEventArgs e)
	{
		TBXTxt1.Text = Strings.Format(e.NewValue, "000");
		iposicionx[elemento] = Conversions.ToInteger(TBXTxt1.Text);
		MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
	}

	private void VSYt_Scroll(object sender, ScrollEventArgs e)
	{
		TBYTxt1.Text = Strings.Format(e.NewValue, "000");
		iposiciony[elemento] = Conversions.ToInteger(TBYTxt1.Text);
		MostrarElementoT(elemento, iposicionx[elemento], iposiciony[elemento], NombreDe(Conversions.ToString(icontenido[elemento])), iorien[elemento]);
	}

	private void HSX1_Scroll(object sender, ScrollEventArgs e)
	{
		if (!BAceptarE1.Visible)
		{
			return;
		}
		checked
		{
			int num4;
			if (e.NewValue > e.OldValue)
			{
				int num = 0;
				int num3;
				do
				{
					int[] array = iposicionx;
					int num2 = num;
					array[num2] = iposicionx[num2] + 1;
					if (num == 0)
					{
						MostrarElementoC(num, iposicionx[num], iposiciony[num]);
					}
					else
					{
						MostrarElementoT(num, iposicionx[num], iposiciony[num], NombreDe(Conversions.ToString(icontenido[num])), iorien[num]);
					}
					num++;
					num3 = num;
					num4 = 9;
				}
				while (num3 <= num4);
				LeerComponente(fto, elemento);
				return;
			}
			int num5 = 0;
			int num6;
			do
			{
				int[] array2 = iposicionx;
				int num2 = num5;
				array2[num2] = iposicionx[num2] - 1;
				if (num5 == 0)
				{
					MostrarElementoC(num5, iposicionx[num5], iposiciony[num5]);
				}
				else
				{
					MostrarElementoT(num5, iposicionx[num5], iposiciony[num5], NombreDe(Conversions.ToString(icontenido[num5])), iorien[num5]);
				}
				num5++;
				num6 = num5;
				num4 = 9;
			}
			while (num6 <= num4);
			LeerComponente(fto, elemento);
		}
	}

	private void VSY1_Scroll(object sender, ScrollEventArgs e)
	{
		if (!BAceptarE1.Visible)
		{
			return;
		}
		checked
		{
			int num4;
			if (e.NewValue > e.OldValue)
			{
				int num = 0;
				int num3;
				do
				{
					int[] array = iposiciony;
					int num2 = num;
					array[num2] = iposiciony[num2] + 1;
					if (num == 0)
					{
						MostrarElementoC(num, iposicionx[num], iposiciony[num]);
					}
					else
					{
						MostrarElementoT(num, iposicionx[num], iposiciony[num], NombreDe(Conversions.ToString(icontenido[num])), iorien[num]);
					}
					num++;
					num3 = num;
					num4 = 9;
				}
				while (num3 <= num4);
				LeerComponente(fto, elemento);
				return;
			}
			int num5 = 0;
			int num6;
			do
			{
				int[] array2 = iposiciony;
				int num2 = num5;
				array2[num2] = iposiciony[num2] - 1;
				if (num5 == 0)
				{
					MostrarElementoC(num5, iposicionx[num5], iposiciony[num5]);
				}
				else
				{
					MostrarElementoT(num5, iposicionx[num5], iposiciony[num5], NombreDe(Conversions.ToString(icontenido[num5])), iorien[num5]);
				}
				num5++;
				num6 = num5;
				num4 = 9;
			}
			while (num6 <= num4);
			LeerComponente(fto, elemento);
		}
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
			return "0";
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
