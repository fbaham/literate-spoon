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
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu58_FormatoComprobantes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("PHojaI")]
	private Panel _PHojaI;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("CBTamI")]
	private ComboBox _CBTamI;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("TBUbicacionI")]
	private TextBox _TBUbicacionI;

	[AccessedThroughProperty("BRutaI")]
	private Button _BRutaI;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("CBYI")]
	private ComboBox _CBYI;

	[AccessedThroughProperty("CBXI")]
	private ComboBox _CBXI;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("TBYI")]
	private TextBox _TBYI;

	[AccessedThroughProperty("CHVisibleI")]
	private CheckBox _CHVisibleI;

	[AccessedThroughProperty("TBNombreI")]
	private TextBox _TBNombreI;

	[AccessedThroughProperty("TBXI")]
	private TextBox _TBXI;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("TBHTH")]
	private TextBox _TBHTH;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("PHojaR")]
	private Panel _PHojaR;

	[AccessedThroughProperty("CBOrigenHD")]
	private ComboBox _CBOrigenHD;

	[AccessedThroughProperty("CBUbicacionH")]
	private ComboBox _CBUbicacionH;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("CBSepH")]
	private ComboBox _CBSepH;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CBOrigenH")]
	private ComboBox _CBOrigenH;

	[AccessedThroughProperty("CHSubrayadoRHojaB")]
	private CheckBox _CHSubrayadoRHojaB;

	[AccessedThroughProperty("CHVisibleRHojaB")]
	private CheckBox _CHVisibleRHojaB;

	[AccessedThroughProperty("CBTipoRHojaB")]
	private ComboBox _CBTipoRHojaB;

	[AccessedThroughProperty("CBTamanoRHojaB")]
	private ComboBox _CBTamanoRHojaB;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("CBFuenteRHojaB")]
	private ComboBox _CBFuenteRHojaB;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("CHSubrayadoRHojaA")]
	private CheckBox _CHSubrayadoRHojaA;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("CBYRHoja")]
	private ComboBox _CBYRHoja;

	[AccessedThroughProperty("CBXRHoja")]
	private ComboBox _CBXRHoja;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("TBYRHoja")]
	private TextBox _TBYRHoja;

	[AccessedThroughProperty("CHVisibleRHojaA")]
	private CheckBox _CHVisibleRHojaA;

	[AccessedThroughProperty("TBContenidoRHoja")]
	private TextBox _TBContenidoRHoja;

	[AccessedThroughProperty("TBXRHoja")]
	private TextBox _TBXRHoja;

	[AccessedThroughProperty("CBTipoRHojaA")]
	private ComboBox _CBTipoRHojaA;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("CBTamanoRHojaA")]
	private ComboBox _CBTamanoRHojaA;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("CBFuenteRHojaA")]
	private ComboBox _CBFuenteRHojaA;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("CHNoVisiblesH")]
	private CheckBox _CHNoVisiblesH;

	[AccessedThroughProperty("LPropiedadesH")]
	private Label _LPropiedadesH;

	[AccessedThroughProperty("PHojaB")]
	private Panel _PHojaB;

	[AccessedThroughProperty("CHCentradoBHoja")]
	private CheckBox _CHCentradoBHoja;

	[AccessedThroughProperty("CHSubrayadoBHoja")]
	private CheckBox _CHSubrayadoBHoja;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("CBYBHoja")]
	private ComboBox _CBYBHoja;

	[AccessedThroughProperty("CBXBHoja")]
	private ComboBox _CBXBHoja;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBYBHoja")]
	private TextBox _TBYBHoja;

	[AccessedThroughProperty("CHVisibleBHoja")]
	private CheckBox _CHVisibleBHoja;

	[AccessedThroughProperty("TBContenidoBHoja")]
	private TextBox _TBContenidoBHoja;

	[AccessedThroughProperty("TBXBHoja")]
	private TextBox _TBXBHoja;

	[AccessedThroughProperty("CBTipoBHoja")]
	private ComboBox _CBTipoBHoja;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CBTamanoBHoja")]
	private ComboBox _CBTamanoBHoja;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("CBFuenteBHoja")]
	private ComboBox _CBFuenteBHoja;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("BCancelarH")]
	private Button _BCancelarH;

	[AccessedThroughProperty("BModificarH")]
	private Button _BModificarH;

	[AccessedThroughProperty("BAceptarH")]
	private Button _BAceptarH;

	[AccessedThroughProperty("PanelHoja")]
	private Panel _PanelHoja;

	[AccessedThroughProperty("Button70")]
	private Button _Button70;

	[AccessedThroughProperty("Button61")]
	private Button _Button61;

	[AccessedThroughProperty("Button62")]
	private Button _Button62;

	[AccessedThroughProperty("Button63")]
	private Button _Button63;

	[AccessedThroughProperty("Button64")]
	private Button _Button64;

	[AccessedThroughProperty("Button65")]
	private Button _Button65;

	[AccessedThroughProperty("Button66")]
	private Button _Button66;

	[AccessedThroughProperty("Button68")]
	private Button _Button68;

	[AccessedThroughProperty("Button67")]
	private Button _Button67;

	[AccessedThroughProperty("Button69")]
	private Button _Button69;

	[AccessedThroughProperty("Button60")]
	private Button _Button60;

	[AccessedThroughProperty("Button50")]
	private Button _Button50;

	[AccessedThroughProperty("Button42")]
	private Button _Button42;

	[AccessedThroughProperty("Button43")]
	private Button _Button43;

	[AccessedThroughProperty("Button44")]
	private Button _Button44;

	[AccessedThroughProperty("Button45")]
	private Button _Button45;

	[AccessedThroughProperty("Button46")]
	private Button _Button46;

	[AccessedThroughProperty("Button47")]
	private Button _Button47;

	[AccessedThroughProperty("Button48")]
	private Button _Button48;

	[AccessedThroughProperty("Button49")]
	private Button _Button49;

	[AccessedThroughProperty("Button59")]
	private Button _Button59;

	[AccessedThroughProperty("Button58")]
	private Button _Button58;

	[AccessedThroughProperty("Button57")]
	private Button _Button57;

	[AccessedThroughProperty("Button56")]
	private Button _Button56;

	[AccessedThroughProperty("Button55")]
	private Button _Button55;

	[AccessedThroughProperty("Button54")]
	private Button _Button54;

	[AccessedThroughProperty("Button52")]
	private Button _Button52;

	[AccessedThroughProperty("Button53")]
	private Button _Button53;

	[AccessedThroughProperty("Button51")]
	private Button _Button51;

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

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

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

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("TSMIAyuda")]
	private ToolStripMenuItem _TSMIAyuda;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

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

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("Button41")]
	private Button _Button41;

	[AccessedThroughProperty("PHojaL")]
	private Panel _PHojaL;

	[AccessedThroughProperty("CBGrosorL")]
	private ComboBox _CBGrosorL;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("CBYL")]
	private ComboBox _CBYL;

	[AccessedThroughProperty("CBXL")]
	private ComboBox _CBXL;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBYL")]
	private TextBox _TBYL;

	[AccessedThroughProperty("CHVisibleL")]
	private CheckBox _CHVisibleL;

	[AccessedThroughProperty("TBXL")]
	private TextBox _TBXL;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Button73")]
	private Button _Button73;

	[AccessedThroughProperty("Button72")]
	private Button _Button72;

	[AccessedThroughProperty("Button71")]
	private Button _Button71;

	[AccessedThroughProperty("Button75")]
	private Button _Button75;

	[AccessedThroughProperty("Button74")]
	private Button _Button74;

	[AccessedThroughProperty("TBMaxL")]
	private TextBox _TBMaxL;

	[AccessedThroughProperty("LMaxL")]
	private Label _LMaxL;

	[AccessedThroughProperty("GBC")]
	private GroupBox _GBC;

	[AccessedThroughProperty("TBPos2C")]
	private TextBox _TBPos2C;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("CBEstilo")]
	private ComboBox _CBEstilo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GBFormato")]
	private GroupBox _GBFormato;

	[AccessedThroughProperty("BSelec")]
	private Button _BSelec;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("TB3")]
	private TextBox _TB3;

	[AccessedThroughProperty("TB2")]
	private TextBox _TB2;

	[AccessedThroughProperty("TB1")]
	private TextBox _TB1;

	[AccessedThroughProperty("TB0")]
	private TextBox _TB0;

	[AccessedThroughProperty("TBAnchoL")]
	private TextBox _TBAnchoL;

	private const int pasoXB = 55;

	private const int pasoYB = 19;

	private string servidorlab;

	private string perfil;

	private int elemento;

	private int maximo;

	private int conjunto;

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

	private int[] ilineas;

	private Color colorelemento;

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

	internal virtual Panel PHojaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _PHojaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PHojaI = value;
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

	internal virtual ComboBox CBTamI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamI != null)
			{
				_CBTamI.SelectedIndexChanged -= CBTamI_SelectedIndexChanged;
			}
			_CBTamI = value;
			if (_CBTamI != null)
			{
				_CBTamI.SelectedIndexChanged += CBTamI_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBUbicacionI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBUbicacionI != null)
			{
				_TBUbicacionI.TextChanged -= TBUbicacionI_TextChanged;
			}
			_TBUbicacionI = value;
			if (_TBUbicacionI != null)
			{
				_TBUbicacionI.TextChanged += TBUbicacionI_TextChanged;
			}
		}
	}

	internal virtual Button BRutaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaI != null)
			{
				_BRutaI.Click -= BRutaI_Click;
			}
			_BRutaI = value;
			if (_BRutaI != null)
			{
				_BRutaI.Click += BRutaI_Click;
			}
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

	internal virtual ComboBox CBYI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYI != null)
			{
				_CBYI.SelectedIndexChanged -= CBYI_SelectedIndexChanged;
			}
			_CBYI = value;
			if (_CBYI != null)
			{
				_CBYI.SelectedIndexChanged += CBYI_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXI != null)
			{
				_CBXI.SelectedIndexChanged -= CBXI_SelectedIndexChanged;
			}
			_CBXI = value;
			if (_CBXI != null)
			{
				_CBXI.SelectedIndexChanged += CBXI_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBYI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYI = value;
		}
	}

	internal virtual CheckBox CHVisibleI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleI != null)
			{
				_CHVisibleI.CheckedChanged -= CHVisibleI_CheckedChanged;
			}
			_CHVisibleI = value;
			if (_CHVisibleI != null)
			{
				_CHVisibleI.CheckedChanged += CHVisibleI_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBNombreI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBNombreI != null)
			{
				_TBNombreI.TextChanged -= TBNombreI_TextChanged;
			}
			_TBNombreI = value;
			if (_TBNombreI != null)
			{
				_TBNombreI.TextChanged += TBNombreI_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXI = value;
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

	internal virtual Label Label53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label53 = value;
		}
	}

	internal virtual TextBox TBHTH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHTH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHTH = value;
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

	internal virtual Panel PHojaR
	{
		[DebuggerNonUserCode]
		get
		{
			return _PHojaR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PHojaR = value;
		}
	}

	internal virtual ComboBox CBOrigenHD
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigenHD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigenHD != null)
			{
				_CBOrigenHD.SelectedIndexChanged -= CBOrigenHD_SelectedIndexChanged;
			}
			_CBOrigenHD = value;
			if (_CBOrigenHD != null)
			{
				_CBOrigenHD.SelectedIndexChanged += CBOrigenHD_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBUbicacionH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBUbicacionH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBUbicacionH != null)
			{
				_CBUbicacionH.SelectedIndexChanged -= CBUbicacionH_SelectedIndexChanged;
			}
			_CBUbicacionH = value;
			if (_CBUbicacionH != null)
			{
				_CBUbicacionH.SelectedIndexChanged += CBUbicacionH_SelectedIndexChanged;
			}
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

	internal virtual ComboBox CBSepH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSepH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSepH != null)
			{
				_CBSepH.SelectedIndexChanged -= CBSepH_SelectedIndexChanged;
			}
			_CBSepH = value;
			if (_CBSepH != null)
			{
				_CBSepH.SelectedIndexChanged += CBSepH_SelectedIndexChanged;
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

	internal virtual ComboBox CBOrigenH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigenH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigenH != null)
			{
				_CBOrigenH.SelectedIndexChanged -= CBOrigenH_SelectedIndexChanged;
			}
			_CBOrigenH = value;
			if (_CBOrigenH != null)
			{
				_CBOrigenH.SelectedIndexChanged += CBOrigenH_SelectedIndexChanged;
			}
		}
	}

	internal virtual CheckBox CHSubrayadoRHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoRHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoRHojaB != null)
			{
				_CHSubrayadoRHojaB.CheckedChanged -= CHSubrayadoRHojaB_CheckedChanged;
			}
			_CHSubrayadoRHojaB = value;
			if (_CHSubrayadoRHojaB != null)
			{
				_CHSubrayadoRHojaB.CheckedChanged += CHSubrayadoRHojaB_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHVisibleRHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleRHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleRHojaB != null)
			{
				_CHVisibleRHojaB.CheckedChanged -= CHVisibleRHojaB_CheckedChanged;
			}
			_CHVisibleRHojaB = value;
			if (_CHVisibleRHojaB != null)
			{
				_CHVisibleRHojaB.CheckedChanged += CHVisibleRHojaB_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBTipoRHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoRHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoRHojaB != null)
			{
				_CBTipoRHojaB.SelectedIndexChanged -= CBTipoRHojaB_SelectedIndexChanged;
			}
			_CBTipoRHojaB = value;
			if (_CBTipoRHojaB != null)
			{
				_CBTipoRHojaB.SelectedIndexChanged += CBTipoRHojaB_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamanoRHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoRHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoRHojaB != null)
			{
				_CBTamanoRHojaB.SelectedIndexChanged -= CBTamanoRHojaB_SelectedIndexChanged;
			}
			_CBTamanoRHojaB = value;
			if (_CBTamanoRHojaB != null)
			{
				_CBTamanoRHojaB.SelectedIndexChanged += CBTamanoRHojaB_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label48 = value;
		}
	}

	internal virtual ComboBox CBFuenteRHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteRHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteRHojaB != null)
			{
				_CBFuenteRHojaB.SelectedIndexChanged -= CBFuenteRHojaB_SelectedIndexChanged;
			}
			_CBFuenteRHojaB = value;
			if (_CBFuenteRHojaB != null)
			{
				_CBFuenteRHojaB.SelectedIndexChanged += CBFuenteRHojaB_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label49 = value;
		}
	}

	internal virtual CheckBox CHSubrayadoRHojaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoRHojaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoRHojaA != null)
			{
				_CHSubrayadoRHojaA.CheckedChanged -= CHSubrayadoRHojaA_CheckedChanged;
			}
			_CHSubrayadoRHojaA = value;
			if (_CHSubrayadoRHojaA != null)
			{
				_CHSubrayadoRHojaA.CheckedChanged += CHSubrayadoRHojaA_CheckedChanged;
			}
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

	internal virtual ComboBox CBYRHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYRHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYRHoja != null)
			{
				_CBYRHoja.SelectedIndexChanged -= CBYRHoja_SelectedIndexChanged;
			}
			_CBYRHoja = value;
			if (_CBYRHoja != null)
			{
				_CBYRHoja.SelectedIndexChanged += CBYRHoja_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXRHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXRHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXRHoja != null)
			{
				_CBXRHoja.SelectedIndexChanged -= CBXRHoja_SelectedIndexChanged;
			}
			_CBXRHoja = value;
			if (_CBXRHoja != null)
			{
				_CBXRHoja.SelectedIndexChanged += CBXRHoja_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBYRHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYRHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYRHoja = value;
		}
	}

	internal virtual CheckBox CHVisibleRHojaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleRHojaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleRHojaA != null)
			{
				_CHVisibleRHojaA.CheckedChanged -= CHVisibleRHojaA_CheckedChanged;
			}
			_CHVisibleRHojaA = value;
			if (_CHVisibleRHojaA != null)
			{
				_CHVisibleRHojaA.CheckedChanged += CHVisibleRHojaA_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoRHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoRHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoRHoja != null)
			{
				_TBContenidoRHoja.TextChanged -= TBContenidoRHoja_TextChanged;
			}
			_TBContenidoRHoja = value;
			if (_TBContenidoRHoja != null)
			{
				_TBContenidoRHoja.TextChanged += TBContenidoRHoja_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXRHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXRHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXRHoja = value;
		}
	}

	internal virtual ComboBox CBTipoRHojaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoRHojaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoRHojaA != null)
			{
				_CBTipoRHojaA.SelectedIndexChanged -= CBTipoRHojaA_SelectedIndexChanged;
			}
			_CBTipoRHojaA = value;
			if (_CBTipoRHojaA != null)
			{
				_CBTipoRHojaA.SelectedIndexChanged += CBTipoRHojaA_SelectedIndexChanged;
			}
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

	internal virtual ComboBox CBTamanoRHojaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoRHojaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoRHojaA != null)
			{
				_CBTamanoRHojaA.SelectedIndexChanged -= CBTamanoRHojaA_SelectedIndexChanged;
			}
			_CBTamanoRHojaA = value;
			if (_CBTamanoRHojaA != null)
			{
				_CBTamanoRHojaA.SelectedIndexChanged += CBTamanoRHojaA_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
		}
	}

	internal virtual Label Label46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label46 = value;
		}
	}

	internal virtual ComboBox CBFuenteRHojaA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteRHojaA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteRHojaA != null)
			{
				_CBFuenteRHojaA.SelectedIndexChanged -= CBFuenteRHojaA_SelectedIndexChanged;
			}
			_CBFuenteRHojaA = value;
			if (_CBFuenteRHojaA != null)
			{
				_CBFuenteRHojaA.SelectedIndexChanged += CBFuenteRHojaA_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label47 = value;
		}
	}

	internal virtual CheckBox CHNoVisiblesH
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisiblesH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisiblesH != null)
			{
				_CHNoVisiblesH.CheckedChanged -= CHNoVisiblesH_CheckedChanged;
			}
			_CHNoVisiblesH = value;
			if (_CHNoVisiblesH != null)
			{
				_CHNoVisiblesH.CheckedChanged += CHNoVisiblesH_CheckedChanged;
			}
		}
	}

	internal virtual Label LPropiedadesH
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedadesH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedadesH = value;
		}
	}

	internal virtual Panel PHojaB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PHojaB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PHojaB = value;
		}
	}

	internal virtual CheckBox CHCentradoBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentradoBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentradoBHoja != null)
			{
				_CHCentradoBHoja.CheckedChanged -= CHCentradoBHoja_CheckedChanged;
			}
			_CHCentradoBHoja = value;
			if (_CHCentradoBHoja != null)
			{
				_CHCentradoBHoja.CheckedChanged += CHCentradoBHoja_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHSubrayadoBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoBHoja != null)
			{
				_CHSubrayadoBHoja.CheckedChanged -= CHSubrayadoBHoja_CheckedChanged;
			}
			_CHSubrayadoBHoja = value;
			if (_CHSubrayadoBHoja != null)
			{
				_CHSubrayadoBHoja.CheckedChanged += CHSubrayadoBHoja_CheckedChanged;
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

	internal virtual ComboBox CBYBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYBHoja != null)
			{
				_CBYBHoja.SelectedIndexChanged -= CBYBHoja_SelectedIndexChanged;
			}
			_CBYBHoja = value;
			if (_CBYBHoja != null)
			{
				_CBYBHoja.SelectedIndexChanged += CBYBHoja_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXBHoja != null)
			{
				_CBXBHoja.SelectedIndexChanged -= CBXBHoja_SelectedIndexChanged;
			}
			_CBXBHoja = value;
			if (_CBXBHoja != null)
			{
				_CBXBHoja.SelectedIndexChanged += CBXBHoja_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBYBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYBHoja = value;
		}
	}

	internal virtual CheckBox CHVisibleBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleBHoja != null)
			{
				_CHVisibleBHoja.CheckedChanged -= CHVisibleBHoja_CheckedChanged;
			}
			_CHVisibleBHoja = value;
			if (_CHVisibleBHoja != null)
			{
				_CHVisibleBHoja.CheckedChanged += CHVisibleBHoja_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoBHoja != null)
			{
				_TBContenidoBHoja.TextChanged -= TBContenidoBHoja_TextChanged;
			}
			_TBContenidoBHoja = value;
			if (_TBContenidoBHoja != null)
			{
				_TBContenidoBHoja.TextChanged += TBContenidoBHoja_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXBHoja = value;
		}
	}

	internal virtual ComboBox CBTipoBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoBHoja != null)
			{
				_CBTipoBHoja.SelectedIndexChanged -= CBTipoBHoja_SelectedIndexChanged;
			}
			_CBTipoBHoja = value;
			if (_CBTipoBHoja != null)
			{
				_CBTipoBHoja.SelectedIndexChanged += CBTipoBHoja_SelectedIndexChanged;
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

	internal virtual ComboBox CBTamanoBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoBHoja != null)
			{
				_CBTamanoBHoja.SelectedIndexChanged -= CBTamanoBHoja_SelectedIndexChanged;
			}
			_CBTamanoBHoja = value;
			if (_CBTamanoBHoja != null)
			{
				_CBTamanoBHoja.SelectedIndexChanged += CBTamanoBHoja_SelectedIndexChanged;
			}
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

	internal virtual ComboBox CBFuenteBHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteBHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteBHoja != null)
			{
				_CBFuenteBHoja.SelectedIndexChanged -= CBFuenteBHoja_SelectedIndexChanged;
			}
			_CBFuenteBHoja = value;
			if (_CBFuenteBHoja != null)
			{
				_CBFuenteBHoja.SelectedIndexChanged += CBFuenteBHoja_SelectedIndexChanged;
			}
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

	internal virtual Button BCancelarH
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarH != null)
			{
				_BCancelarH.Click -= BCancelarH_Click;
			}
			_BCancelarH = value;
			if (_BCancelarH != null)
			{
				_BCancelarH.Click += BCancelarH_Click;
			}
		}
	}

	internal virtual Button BModificarH
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarH != null)
			{
				_BModificarH.Click -= BModificarH_Click;
			}
			_BModificarH = value;
			if (_BModificarH != null)
			{
				_BModificarH.Click += BModificarH_Click;
			}
		}
	}

	internal virtual Button BAceptarH
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarH != null)
			{
				_BAceptarH.Click -= BAceptarH_Click;
			}
			_BAceptarH = value;
			if (_BAceptarH != null)
			{
				_BAceptarH.Click += BAceptarH_Click;
			}
		}
	}

	internal virtual Panel PanelHoja
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelHoja;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelHoja != null)
			{
				_PanelHoja.DragOver -= PanelHoja_DragOver;
				_PanelHoja.DragEnter -= Panel1_DragEnter;
			}
			_PanelHoja = value;
			if (_PanelHoja != null)
			{
				_PanelHoja.DragOver += PanelHoja_DragOver;
				_PanelHoja.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button70
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button70;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button70 != null)
			{
				_Button70.MouseDown -= Buttons_MouseDown;
			}
			_Button70 = value;
			if (_Button70 != null)
			{
				_Button70.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button61
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button61 != null)
			{
				_Button61.MouseDown -= Buttons_MouseDown;
			}
			_Button61 = value;
			if (_Button61 != null)
			{
				_Button61.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button62
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button62 != null)
			{
				_Button62.MouseDown -= Buttons_MouseDown;
			}
			_Button62 = value;
			if (_Button62 != null)
			{
				_Button62.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button63
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button63 != null)
			{
				_Button63.MouseDown -= Buttons_MouseDown;
			}
			_Button63 = value;
			if (_Button63 != null)
			{
				_Button63.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button64
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button64 != null)
			{
				_Button64.MouseDown -= Buttons_MouseDown;
			}
			_Button64 = value;
			if (_Button64 != null)
			{
				_Button64.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button65
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button65;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button65 != null)
			{
				_Button65.MouseDown -= Buttons_MouseDown;
			}
			_Button65 = value;
			if (_Button65 != null)
			{
				_Button65.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button66
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button66;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button66 != null)
			{
				_Button66.MouseDown -= Buttons_MouseDown;
			}
			_Button66 = value;
			if (_Button66 != null)
			{
				_Button66.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button68
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button68;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button68 != null)
			{
				_Button68.MouseDown -= Buttons_MouseDown;
			}
			_Button68 = value;
			if (_Button68 != null)
			{
				_Button68.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button67
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button67 != null)
			{
				_Button67.MouseDown -= Buttons_MouseDown;
			}
			_Button67 = value;
			if (_Button67 != null)
			{
				_Button67.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button69
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button69;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button69 != null)
			{
				_Button69.MouseDown -= Buttons_MouseDown;
			}
			_Button69 = value;
			if (_Button69 != null)
			{
				_Button69.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button60
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button60 != null)
			{
				_Button60.MouseDown -= Buttons_MouseDown;
			}
			_Button60 = value;
			if (_Button60 != null)
			{
				_Button60.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button50 != null)
			{
				_Button50.MouseDown -= Buttons_MouseDown;
			}
			_Button50 = value;
			if (_Button50 != null)
			{
				_Button50.MouseDown += Buttons_MouseDown;
			}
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
			if (_Button42 != null)
			{
				_Button42.MouseDown -= Buttons_MouseDown;
			}
			_Button42 = value;
			if (_Button42 != null)
			{
				_Button42.MouseDown += Buttons_MouseDown;
			}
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
			if (_Button43 != null)
			{
				_Button43.MouseDown -= Buttons_MouseDown;
			}
			_Button43 = value;
			if (_Button43 != null)
			{
				_Button43.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button44 != null)
			{
				_Button44.MouseDown -= Buttons_MouseDown;
			}
			_Button44 = value;
			if (_Button44 != null)
			{
				_Button44.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button45 != null)
			{
				_Button45.MouseDown -= Buttons_MouseDown;
			}
			_Button45 = value;
			if (_Button45 != null)
			{
				_Button45.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button46 != null)
			{
				_Button46.MouseDown -= Buttons_MouseDown;
			}
			_Button46 = value;
			if (_Button46 != null)
			{
				_Button46.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button47 != null)
			{
				_Button47.MouseDown -= Buttons_MouseDown;
			}
			_Button47 = value;
			if (_Button47 != null)
			{
				_Button47.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button48 != null)
			{
				_Button48.MouseDown -= Buttons_MouseDown;
			}
			_Button48 = value;
			if (_Button48 != null)
			{
				_Button48.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button49 != null)
			{
				_Button49.MouseDown -= Buttons_MouseDown;
			}
			_Button49 = value;
			if (_Button49 != null)
			{
				_Button49.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button59
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button59 != null)
			{
				_Button59.MouseDown -= Buttons_MouseDown;
			}
			_Button59 = value;
			if (_Button59 != null)
			{
				_Button59.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button58
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button58 != null)
			{
				_Button58.MouseDown -= Buttons_MouseDown;
			}
			_Button58 = value;
			if (_Button58 != null)
			{
				_Button58.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button57 != null)
			{
				_Button57.MouseDown -= Buttons_MouseDown;
			}
			_Button57 = value;
			if (_Button57 != null)
			{
				_Button57.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button56 != null)
			{
				_Button56.MouseDown -= Buttons_MouseDown;
			}
			_Button56 = value;
			if (_Button56 != null)
			{
				_Button56.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button55 != null)
			{
				_Button55.MouseDown -= Buttons_MouseDown;
			}
			_Button55 = value;
			if (_Button55 != null)
			{
				_Button55.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button54 != null)
			{
				_Button54.MouseDown -= Buttons_MouseDown;
			}
			_Button54 = value;
			if (_Button54 != null)
			{
				_Button54.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button52 != null)
			{
				_Button52.MouseDown -= Buttons_MouseDown;
			}
			_Button52 = value;
			if (_Button52 != null)
			{
				_Button52.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button53 != null)
			{
				_Button53.MouseDown -= Buttons_MouseDown;
			}
			_Button53 = value;
			if (_Button53 != null)
			{
				_Button53.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button51 != null)
			{
				_Button51.MouseDown -= Buttons_MouseDown;
			}
			_Button51 = value;
			if (_Button51 != null)
			{
				_Button51.MouseDown += Buttons_MouseDown;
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
			if (_Button41 != null)
			{
				_Button41.MouseDown -= Buttons_MouseDown;
			}
			_Button41 = value;
			if (_Button41 != null)
			{
				_Button41.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Panel PHojaL
	{
		[DebuggerNonUserCode]
		get
		{
			return _PHojaL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PHojaL = value;
		}
	}

	internal virtual ComboBox CBGrosorL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBGrosorL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBGrosorL != null)
			{
				_CBGrosorL.SelectedIndexChanged -= CBGrosorL_SelectedIndexChanged;
			}
			_CBGrosorL = value;
			if (_CBGrosorL != null)
			{
				_CBGrosorL.SelectedIndexChanged += CBGrosorL_SelectedIndexChanged;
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

	internal virtual ComboBox CBYL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYL != null)
			{
				_CBYL.SelectedIndexChanged -= CBYL_SelectedIndexChanged;
			}
			_CBYL = value;
			if (_CBYL != null)
			{
				_CBYL.SelectedIndexChanged += CBYL_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXL != null)
			{
				_CBXL.SelectedIndexChanged -= CBXL_SelectedIndexChanged;
			}
			_CBXL = value;
			if (_CBXL != null)
			{
				_CBXL.SelectedIndexChanged += CBXL_SelectedIndexChanged;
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

	internal virtual TextBox TBYL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYL = value;
		}
	}

	internal virtual CheckBox CHVisibleL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleL != null)
			{
				_CHVisibleL.CheckedChanged -= CHVisibleL_CheckedChanged;
			}
			_CHVisibleL = value;
			if (_CHVisibleL != null)
			{
				_CHVisibleL.CheckedChanged += CHVisibleL_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBXL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXL = value;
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

	internal virtual Button Button73
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button73;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button73 != null)
			{
				_Button73.MouseDown -= Buttons_MouseDown;
			}
			_Button73 = value;
			if (_Button73 != null)
			{
				_Button73.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button72
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button72 != null)
			{
				_Button72.MouseDown -= Buttons_MouseDown;
			}
			_Button72 = value;
			if (_Button72 != null)
			{
				_Button72.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button71
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button71;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button71 != null)
			{
				_Button71.MouseDown -= Buttons_MouseDown;
			}
			_Button71 = value;
			if (_Button71 != null)
			{
				_Button71.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button75
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button75;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button75 != null)
			{
				_Button75.MouseDown -= Buttons_MouseDown;
			}
			_Button75 = value;
			if (_Button75 != null)
			{
				_Button75.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button74
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button74;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button74 != null)
			{
				_Button74.MouseDown -= Buttons_MouseDown;
			}
			_Button74 = value;
			if (_Button74 != null)
			{
				_Button74.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual TextBox TBMaxL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMaxL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBMaxL != null)
			{
				_TBMaxL.TextChanged -= TBMaxL_TextChanged;
			}
			_TBMaxL = value;
			if (_TBMaxL != null)
			{
				_TBMaxL.TextChanged += TBMaxL_TextChanged;
			}
		}
	}

	internal virtual Label LMaxL
	{
		[DebuggerNonUserCode]
		get
		{
			return _LMaxL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LMaxL = value;
		}
	}

	internal virtual GroupBox GBC
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBC = value;
		}
	}

	internal virtual TextBox TBPos2C
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPos2C;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPos2C = value;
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

	internal virtual ComboBox CBEstilo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstilo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEstilo != null)
			{
				_CBEstilo.SelectedIndexChanged -= CBEstilo_SelectedIndexChanged;
			}
			_CBEstilo = value;
			if (_CBEstilo != null)
			{
				_CBEstilo.SelectedIndexChanged += CBEstilo_SelectedIndexChanged;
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

	internal virtual TextBox TB3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TB3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TB3 = value;
		}
	}

	internal virtual TextBox TB2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TB2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TB2 = value;
		}
	}

	internal virtual TextBox TB1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TB1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TB1 = value;
		}
	}

	internal virtual TextBox TB0
	{
		[DebuggerNonUserCode]
		get
		{
			return _TB0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TB0 = value;
		}
	}

	internal virtual TextBox TBAnchoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAnchoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAnchoL != null)
			{
				_TBAnchoL.KeyPress -= TBAnchoL_KeyPress;
				_TBAnchoL.TextChanged -= TBAnchoL_TextChanged;
			}
			_TBAnchoL = value;
			if (_TBAnchoL != null)
			{
				_TBAnchoL.KeyPress += TBAnchoL_KeyPress;
				_TBAnchoL.TextChanged += TBAnchoL_TextChanged;
			}
		}
	}

	public Menu58_FormatoComprobantes()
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
		ilineas = new int[76];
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PHojaR = new System.Windows.Forms.Panel();
		this._TBMaxL = new System.Windows.Forms.TextBox();
		this._TBMaxL.TextChanged += new System.EventHandler(this.TBMaxL_TextChanged);
		this.LMaxL = new System.Windows.Forms.Label();
		this._CBOrigenHD = new System.Windows.Forms.ComboBox();
		this._CBOrigenHD.SelectedIndexChanged += new System.EventHandler(this.CBOrigenHD_SelectedIndexChanged);
		this._CBUbicacionH = new System.Windows.Forms.ComboBox();
		this._CBUbicacionH.SelectedIndexChanged += new System.EventHandler(this.CBUbicacionH_SelectedIndexChanged);
		this.Label23 = new System.Windows.Forms.Label();
		this._CBSepH = new System.Windows.Forms.ComboBox();
		this._CBSepH.SelectedIndexChanged += new System.EventHandler(this.CBSepH_SelectedIndexChanged);
		this.Label2 = new System.Windows.Forms.Label();
		this._CBOrigenH = new System.Windows.Forms.ComboBox();
		this._CBOrigenH.SelectedIndexChanged += new System.EventHandler(this.CBOrigenH_SelectedIndexChanged);
		this._CHSubrayadoRHojaB = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoRHojaB.CheckedChanged += new System.EventHandler(this.CHSubrayadoRHojaB_CheckedChanged);
		this._CHVisibleRHojaB = new System.Windows.Forms.CheckBox();
		this._CHVisibleRHojaB.CheckedChanged += new System.EventHandler(this.CHVisibleRHojaB_CheckedChanged);
		this._CBTipoRHojaB = new System.Windows.Forms.ComboBox();
		this._CBTipoRHojaB.SelectedIndexChanged += new System.EventHandler(this.CBTipoRHojaB_SelectedIndexChanged);
		this._CBTamanoRHojaB = new System.Windows.Forms.ComboBox();
		this._CBTamanoRHojaB.SelectedIndexChanged += new System.EventHandler(this.CBTamanoRHojaB_SelectedIndexChanged);
		this.Label48 = new System.Windows.Forms.Label();
		this._CBFuenteRHojaB = new System.Windows.Forms.ComboBox();
		this._CBFuenteRHojaB.SelectedIndexChanged += new System.EventHandler(this.CBFuenteRHojaB_SelectedIndexChanged);
		this.Label49 = new System.Windows.Forms.Label();
		this._CHSubrayadoRHojaA = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoRHojaA.CheckedChanged += new System.EventHandler(this.CHSubrayadoRHojaA_CheckedChanged);
		this.Label40 = new System.Windows.Forms.Label();
		this._CBYRHoja = new System.Windows.Forms.ComboBox();
		this._CBYRHoja.SelectedIndexChanged += new System.EventHandler(this.CBYRHoja_SelectedIndexChanged);
		this._CBXRHoja = new System.Windows.Forms.ComboBox();
		this._CBXRHoja.SelectedIndexChanged += new System.EventHandler(this.CBXRHoja_SelectedIndexChanged);
		this.Label41 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.TBYRHoja = new System.Windows.Forms.TextBox();
		this._CHVisibleRHojaA = new System.Windows.Forms.CheckBox();
		this._CHVisibleRHojaA.CheckedChanged += new System.EventHandler(this.CHVisibleRHojaA_CheckedChanged);
		this._TBContenidoRHoja = new System.Windows.Forms.TextBox();
		this._TBContenidoRHoja.TextChanged += new System.EventHandler(this.TBContenidoRHoja_TextChanged);
		this.TBXRHoja = new System.Windows.Forms.TextBox();
		this._CBTipoRHojaA = new System.Windows.Forms.ComboBox();
		this._CBTipoRHojaA.SelectedIndexChanged += new System.EventHandler(this.CBTipoRHojaA_SelectedIndexChanged);
		this.Label43 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this._CBTamanoRHojaA = new System.Windows.Forms.ComboBox();
		this._CBTamanoRHojaA.SelectedIndexChanged += new System.EventHandler(this.CBTamanoRHojaA_SelectedIndexChanged);
		this.Label45 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this._CBFuenteRHojaA = new System.Windows.Forms.ComboBox();
		this._CBFuenteRHojaA.SelectedIndexChanged += new System.EventHandler(this.CBFuenteRHojaA_SelectedIndexChanged);
		this.Label47 = new System.Windows.Forms.Label();
		this.TB3 = new System.Windows.Forms.TextBox();
		this.TB2 = new System.Windows.Forms.TextBox();
		this.TB1 = new System.Windows.Forms.TextBox();
		this.TB0 = new System.Windows.Forms.TextBox();
		this.GBC = new System.Windows.Forms.GroupBox();
		this.TBHTH = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.TBPos2C = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.PHojaL = new System.Windows.Forms.Panel();
		this._TBAnchoL = new System.Windows.Forms.TextBox();
		this._TBAnchoL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAnchoL_KeyPress);
		this._TBAnchoL.TextChanged += new System.EventHandler(this.TBAnchoL_TextChanged);
		this._CBEstilo = new System.Windows.Forms.ComboBox();
		this._CBEstilo.SelectedIndexChanged += new System.EventHandler(this.CBEstilo_SelectedIndexChanged);
		this.Label1 = new System.Windows.Forms.Label();
		this._CBGrosorL = new System.Windows.Forms.ComboBox();
		this._CBGrosorL.SelectedIndexChanged += new System.EventHandler(this.CBGrosorL_SelectedIndexChanged);
		this.Label4 = new System.Windows.Forms.Label();
		this._CBYL = new System.Windows.Forms.ComboBox();
		this._CBYL.SelectedIndexChanged += new System.EventHandler(this.CBYL_SelectedIndexChanged);
		this._CBXL = new System.Windows.Forms.ComboBox();
		this._CBXL.SelectedIndexChanged += new System.EventHandler(this.CBXL_SelectedIndexChanged);
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBYL = new System.Windows.Forms.TextBox();
		this._CHVisibleL = new System.Windows.Forms.CheckBox();
		this._CHVisibleL.CheckedChanged += new System.EventHandler(this.CHVisibleL_CheckedChanged);
		this.TBXL = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.PHojaI = new System.Windows.Forms.Panel();
		this.Label36 = new System.Windows.Forms.Label();
		this._CBTamI = new System.Windows.Forms.ComboBox();
		this._CBTamI.SelectedIndexChanged += new System.EventHandler(this.CBTamI_SelectedIndexChanged);
		this.Label28 = new System.Windows.Forms.Label();
		this._TBUbicacionI = new System.Windows.Forms.TextBox();
		this._TBUbicacionI.TextChanged += new System.EventHandler(this.TBUbicacionI_TextChanged);
		this._BRutaI = new System.Windows.Forms.Button();
		this._BRutaI.Click += new System.EventHandler(this.BRutaI_Click);
		this.Label29 = new System.Windows.Forms.Label();
		this._CBYI = new System.Windows.Forms.ComboBox();
		this._CBYI.SelectedIndexChanged += new System.EventHandler(this.CBYI_SelectedIndexChanged);
		this._CBXI = new System.Windows.Forms.ComboBox();
		this._CBXI.SelectedIndexChanged += new System.EventHandler(this.CBXI_SelectedIndexChanged);
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.TBYI = new System.Windows.Forms.TextBox();
		this._CHVisibleI = new System.Windows.Forms.CheckBox();
		this._CHVisibleI.CheckedChanged += new System.EventHandler(this.CHVisibleI_CheckedChanged);
		this._TBNombreI = new System.Windows.Forms.TextBox();
		this._TBNombreI.TextChanged += new System.EventHandler(this.TBNombreI_TextChanged);
		this.TBXI = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label53 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this._CHNoVisiblesH = new System.Windows.Forms.CheckBox();
		this._CHNoVisiblesH.CheckedChanged += new System.EventHandler(this.CHNoVisiblesH_CheckedChanged);
		this.LPropiedadesH = new System.Windows.Forms.Label();
		this.PHojaB = new System.Windows.Forms.Panel();
		this._CHCentradoBHoja = new System.Windows.Forms.CheckBox();
		this._CHCentradoBHoja.CheckedChanged += new System.EventHandler(this.CHCentradoBHoja_CheckedChanged);
		this._CHSubrayadoBHoja = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoBHoja.CheckedChanged += new System.EventHandler(this.CHSubrayadoBHoja_CheckedChanged);
		this.Label5 = new System.Windows.Forms.Label();
		this._CBYBHoja = new System.Windows.Forms.ComboBox();
		this._CBYBHoja.SelectedIndexChanged += new System.EventHandler(this.CBYBHoja_SelectedIndexChanged);
		this._CBXBHoja = new System.Windows.Forms.ComboBox();
		this._CBXBHoja.SelectedIndexChanged += new System.EventHandler(this.CBXBHoja_SelectedIndexChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBYBHoja = new System.Windows.Forms.TextBox();
		this._CHVisibleBHoja = new System.Windows.Forms.CheckBox();
		this._CHVisibleBHoja.CheckedChanged += new System.EventHandler(this.CHVisibleBHoja_CheckedChanged);
		this._TBContenidoBHoja = new System.Windows.Forms.TextBox();
		this._TBContenidoBHoja.TextChanged += new System.EventHandler(this.TBContenidoBHoja_TextChanged);
		this.TBXBHoja = new System.Windows.Forms.TextBox();
		this._CBTipoBHoja = new System.Windows.Forms.ComboBox();
		this._CBTipoBHoja.SelectedIndexChanged += new System.EventHandler(this.CBTipoBHoja_SelectedIndexChanged);
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this._CBTamanoBHoja = new System.Windows.Forms.ComboBox();
		this._CBTamanoBHoja.SelectedIndexChanged += new System.EventHandler(this.CBTamanoBHoja_SelectedIndexChanged);
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this._CBFuenteBHoja = new System.Windows.Forms.ComboBox();
		this._CBFuenteBHoja.SelectedIndexChanged += new System.EventHandler(this.CBFuenteBHoja_SelectedIndexChanged);
		this.Label39 = new System.Windows.Forms.Label();
		this._BCancelarH = new System.Windows.Forms.Button();
		this._BCancelarH.Click += new System.EventHandler(this.BCancelarH_Click);
		this._BModificarH = new System.Windows.Forms.Button();
		this._BModificarH.Click += new System.EventHandler(this.BModificarH_Click);
		this._BAceptarH = new System.Windows.Forms.Button();
		this._BAceptarH.Click += new System.EventHandler(this.BAceptarH_Click);
		this._PanelHoja = new System.Windows.Forms.Panel();
		this._PanelHoja.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelHoja_DragOver);
		this._PanelHoja.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button75 = new System.Windows.Forms.Button();
		this._Button75.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button74 = new System.Windows.Forms.Button();
		this._Button74.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button73 = new System.Windows.Forms.Button();
		this._Button73.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button72 = new System.Windows.Forms.Button();
		this._Button72.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button71 = new System.Windows.Forms.Button();
		this._Button71.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button41 = new System.Windows.Forms.Button();
		this._Button41.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button70 = new System.Windows.Forms.Button();
		this._Button70.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button61 = new System.Windows.Forms.Button();
		this._Button61.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button62 = new System.Windows.Forms.Button();
		this._Button62.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button63 = new System.Windows.Forms.Button();
		this._Button63.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button64 = new System.Windows.Forms.Button();
		this._Button64.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button65 = new System.Windows.Forms.Button();
		this._Button65.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button66 = new System.Windows.Forms.Button();
		this._Button66.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button68 = new System.Windows.Forms.Button();
		this._Button68.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button67 = new System.Windows.Forms.Button();
		this._Button67.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button69 = new System.Windows.Forms.Button();
		this._Button69.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button60 = new System.Windows.Forms.Button();
		this._Button60.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button50 = new System.Windows.Forms.Button();
		this._Button50.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button42 = new System.Windows.Forms.Button();
		this._Button42.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button43 = new System.Windows.Forms.Button();
		this._Button43.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button44 = new System.Windows.Forms.Button();
		this._Button44.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button45 = new System.Windows.Forms.Button();
		this._Button45.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button46 = new System.Windows.Forms.Button();
		this._Button46.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button47 = new System.Windows.Forms.Button();
		this._Button47.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button48 = new System.Windows.Forms.Button();
		this._Button48.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button49 = new System.Windows.Forms.Button();
		this._Button49.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button59 = new System.Windows.Forms.Button();
		this._Button59.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button58 = new System.Windows.Forms.Button();
		this._Button58.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button57 = new System.Windows.Forms.Button();
		this._Button57.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button56 = new System.Windows.Forms.Button();
		this._Button56.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button55 = new System.Windows.Forms.Button();
		this._Button55.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button54 = new System.Windows.Forms.Button();
		this._Button54.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button52 = new System.Windows.Forms.Button();
		this._Button52.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button53 = new System.Windows.Forms.Button();
		this._Button53.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button51 = new System.Windows.Forms.Button();
		this._Button51.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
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
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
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
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.GBFormato = new System.Windows.Forms.GroupBox();
		this._BSelec = new System.Windows.Forms.Button();
		this._BSelec.Click += new System.EventHandler(this.BSelec_Click);
		this.Label77 = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this.GroupBox1.SuspendLayout();
		this.PHojaR.SuspendLayout();
		this.GBC.SuspendLayout();
		this.PHojaL.SuspendLayout();
		this.PHojaI.SuspendLayout();
		this.PHojaB.SuspendLayout();
		this._PanelHoja.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.GBFormato.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.PHojaR);
		this.GroupBox1.Controls.Add(this.TB3);
		this.GroupBox1.Controls.Add(this.TB2);
		this.GroupBox1.Controls.Add(this.TB1);
		this.GroupBox1.Controls.Add(this.TB0);
		this.GroupBox1.Controls.Add(this.GBC);
		this.GroupBox1.Controls.Add(this.PHojaL);
		this.GroupBox1.Controls.Add(this.PHojaI);
		this.GroupBox1.Controls.Add(this.Label25);
		this.GroupBox1.Controls.Add(this._CHNoVisiblesH);
		this.GroupBox1.Controls.Add(this.LPropiedadesH);
		this.GroupBox1.Controls.Add(this.PHojaB);
		this.GroupBox1.Controls.Add(this._BCancelarH);
		this.GroupBox1.Controls.Add(this._BModificarH);
		this.GroupBox1.Controls.Add(this._BAceptarH);
		this.GroupBox1.Controls.Add(this._PanelHoja);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(26, 102);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(956, 527);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 117;
		this.GroupBox1.TabStop = false;
		this.PHojaR.BackColor = System.Drawing.Color.Transparent;
		this.PHojaR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PHojaR.Controls.Add(this._TBMaxL);
		this.PHojaR.Controls.Add(this.LMaxL);
		this.PHojaR.Controls.Add(this._CBOrigenHD);
		this.PHojaR.Controls.Add(this._CBUbicacionH);
		this.PHojaR.Controls.Add(this.Label23);
		this.PHojaR.Controls.Add(this._CBSepH);
		this.PHojaR.Controls.Add(this.Label2);
		this.PHojaR.Controls.Add(this._CBOrigenH);
		this.PHojaR.Controls.Add(this._CHSubrayadoRHojaB);
		this.PHojaR.Controls.Add(this._CHVisibleRHojaB);
		this.PHojaR.Controls.Add(this._CBTipoRHojaB);
		this.PHojaR.Controls.Add(this._CBTamanoRHojaB);
		this.PHojaR.Controls.Add(this.Label48);
		this.PHojaR.Controls.Add(this._CBFuenteRHojaB);
		this.PHojaR.Controls.Add(this.Label49);
		this.PHojaR.Controls.Add(this._CHSubrayadoRHojaA);
		this.PHojaR.Controls.Add(this.Label40);
		this.PHojaR.Controls.Add(this._CBYRHoja);
		this.PHojaR.Controls.Add(this._CBXRHoja);
		this.PHojaR.Controls.Add(this.Label41);
		this.PHojaR.Controls.Add(this.Label42);
		this.PHojaR.Controls.Add(this.TBYRHoja);
		this.PHojaR.Controls.Add(this._CHVisibleRHojaA);
		this.PHojaR.Controls.Add(this._TBContenidoRHoja);
		this.PHojaR.Controls.Add(this.TBXRHoja);
		this.PHojaR.Controls.Add(this._CBTipoRHojaA);
		this.PHojaR.Controls.Add(this.Label43);
		this.PHojaR.Controls.Add(this.Label44);
		this.PHojaR.Controls.Add(this._CBTamanoRHojaA);
		this.PHojaR.Controls.Add(this.Label45);
		this.PHojaR.Controls.Add(this.Label46);
		this.PHojaR.Controls.Add(this._CBFuenteRHojaA);
		this.PHojaR.Controls.Add(this.Label47);
		this.PHojaR.Enabled = false;
		System.Windows.Forms.Panel pHojaR = this.PHojaR;
		location = new System.Drawing.Point(250, 43);
		pHojaR.Location = location;
		this.PHojaR.Name = "PHojaR";
		System.Windows.Forms.Panel pHojaR2 = this.PHojaR;
		size = new System.Drawing.Size(339, 206);
		pHojaR2.Size = size;
		this.PHojaR.TabIndex = 123;
		this.PHojaR.Visible = false;
		this._TBMaxL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBMaxL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMaxL = this._TBMaxL;
		location = new System.Drawing.Point(287, 175);
		tBMaxL.Location = location;
		this._TBMaxL.MaxLength = 2;
		this._TBMaxL.Name = "TBMaxL";
		System.Windows.Forms.TextBox tBMaxL2 = this._TBMaxL;
		size = new System.Drawing.Size(37, 21);
		tBMaxL2.Size = size;
		this._TBMaxL.TabIndex = 110;
		this._TBMaxL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LMaxL.AutoSize = true;
		System.Windows.Forms.Label lMaxL = this.LMaxL;
		location = new System.Drawing.Point(137, 179);
		lMaxL.Location = location;
		this.LMaxL.Name = "LMaxL";
		System.Windows.Forms.Label lMaxL2 = this.LMaxL;
		size = new System.Drawing.Size(147, 13);
		lMaxL2.Size = size;
		this.LMaxL.TabIndex = 109;
		this.LMaxL.Text = "Líneas máx por columna";
		this._CBOrigenHD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigenHD.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigenHD.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBOrigenHD = this._CBOrigenHD;
		location = new System.Drawing.Point(79, 32);
		cBOrigenHD.Location = location;
		this._CBOrigenHD.Name = "CBOrigenHD";
		System.Windows.Forms.ComboBox cBOrigenHD2 = this._CBOrigenHD;
		size = new System.Drawing.Size(118, 21);
		cBOrigenHD2.Size = size;
		this._CBOrigenHD.TabIndex = 108;
		this._CBOrigenHD.Visible = false;
		this._CBUbicacionH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBUbicacionH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBUbicacionH.FormattingEnabled = true;
		this._CBUbicacionH.Items.AddRange(new object[3] { "", "Abajo", "Al lado" });
		System.Windows.Forms.ComboBox cBUbicacionH = this._CBUbicacionH;
		location = new System.Drawing.Point(80, 148);
		cBUbicacionH.Location = location;
		this._CBUbicacionH.Name = "CBUbicacionH";
		System.Windows.Forms.ComboBox cBUbicacionH2 = this._CBUbicacionH;
		size = new System.Drawing.Size(94, 21);
		cBUbicacionH2.Size = size;
		this._CBUbicacionH.TabIndex = 106;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label23;
		location = new System.Drawing.Point(9, 151);
		label.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label2 = this.Label23;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label23.TabIndex = 105;
		this.Label23.Text = "Ubicación";
		this._CBSepH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSepH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBSepH.FormattingEnabled = true;
		this._CBSepH.Items.AddRange(new object[17]
		{
			"", "0", "1", "2", "3", "4", "5", "6", "7", "8",
			"9", "10", "11", "12", "13", "14", "15"
		});
		System.Windows.Forms.ComboBox cBSepH = this._CBSepH;
		location = new System.Drawing.Point(272, 148);
		cBSepH.Location = location;
		this._CBSepH.Name = "CBSepH";
		System.Windows.Forms.ComboBox cBSepH2 = this._CBSepH;
		size = new System.Drawing.Size(52, 21);
		cBSepH2.Size = size;
		this._CBSepH.TabIndex = 104;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(186, 151);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(83, 13);
		label4.Size = size;
		this.Label2.TabIndex = 103;
		this.Label2.Text = "Separación X";
		this._CBOrigenH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigenH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigenH.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBOrigenH = this._CBOrigenH;
		location = new System.Drawing.Point(79, 32);
		cBOrigenH.Location = location;
		this._CBOrigenH.Name = "CBOrigenH";
		System.Windows.Forms.ComboBox cBOrigenH2 = this._CBOrigenH;
		size = new System.Drawing.Size(118, 21);
		cBOrigenH2.Size = size;
		this._CBOrigenH.TabIndex = 102;
		this._CHSubrayadoRHojaB.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoRHojaB = this._CHSubrayadoRHojaB;
		location = new System.Drawing.Point(176, 129);
		cHSubrayadoRHojaB.Location = location;
		this._CHSubrayadoRHojaB.Name = "CHSubrayadoRHojaB";
		System.Windows.Forms.CheckBox cHSubrayadoRHojaB2 = this._CHSubrayadoRHojaB;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoRHojaB2.Size = size;
		this._CHSubrayadoRHojaB.TabIndex = 101;
		this._CHSubrayadoRHojaB.Text = "subrayado";
		this._CHSubrayadoRHojaB.UseVisualStyleBackColor = true;
		this._CHVisibleRHojaB.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleRHojaB = this._CHVisibleRHojaB;
		location = new System.Drawing.Point(269, 129);
		cHVisibleRHojaB.Location = location;
		this._CHVisibleRHojaB.Name = "CHVisibleRHojaB";
		System.Windows.Forms.CheckBox cHVisibleRHojaB2 = this._CHVisibleRHojaB;
		size = new System.Drawing.Size(62, 17);
		cHVisibleRHojaB2.Size = size;
		this._CHVisibleRHojaB.TabIndex = 100;
		this._CHVisibleRHojaB.Text = "visible";
		this._CHVisibleRHojaB.UseVisualStyleBackColor = true;
		this._CBTipoRHojaB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoRHojaB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoRHojaB.FormattingEnabled = true;
		this._CBTipoRHojaB.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoRHojaB = this._CBTipoRHojaB;
		location = new System.Drawing.Point(180, 105);
		cBTipoRHojaB.Location = location;
		this._CBTipoRHojaB.Name = "CBTipoRHojaB";
		System.Windows.Forms.ComboBox cBTipoRHojaB2 = this._CBTipoRHojaB;
		size = new System.Drawing.Size(85, 21);
		cBTipoRHojaB2.Size = size;
		this._CBTipoRHojaB.TabIndex = 98;
		this._CBTamanoRHojaB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoRHojaB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoRHojaB.FormattingEnabled = true;
		this._CBTamanoRHojaB.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoRHojaB = this._CBTamanoRHojaB;
		location = new System.Drawing.Point(272, 105);
		cBTamanoRHojaB.Location = location;
		this._CBTamanoRHojaB.Name = "CBTamanoRHojaB";
		System.Windows.Forms.ComboBox cBTamanoRHojaB2 = this._CBTamanoRHojaB;
		size = new System.Drawing.Size(52, 21);
		cBTamanoRHojaB2.Size = size;
		this._CBTamanoRHojaB.TabIndex = 97;
		this.Label48.AutoSize = true;
		this.Label48.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label48;
		location = new System.Drawing.Point(7, 88);
		label5.Location = location;
		this.Label48.Name = "Label48";
		System.Windows.Forms.Label label6 = this.Label48;
		size = new System.Drawing.Size(70, 13);
		label6.Size = size;
		this.Label48.TabIndex = 96;
		this.Label48.Text = "Contenido:";
		this._CBFuenteRHojaB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteRHojaB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteRHojaB.FormattingEnabled = true;
		this._CBFuenteRHojaB.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteRHojaB = this._CBFuenteRHojaB;
		location = new System.Drawing.Point(80, 105);
		cBFuenteRHojaB.Location = location;
		this._CBFuenteRHojaB.Name = "CBFuenteRHojaB";
		System.Windows.Forms.ComboBox cBFuenteRHojaB2 = this._CBFuenteRHojaB;
		size = new System.Drawing.Size(94, 21);
		cBFuenteRHojaB2.Size = size;
		this._CBFuenteRHojaB.TabIndex = 95;
		this.Label49.AutoSize = true;
		this.Label49.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label49;
		location = new System.Drawing.Point(9, 108);
		label7.Location = location;
		this.Label49.Name = "Label49";
		System.Windows.Forms.Label label8 = this.Label49;
		size = new System.Drawing.Size(45, 13);
		label8.Size = size;
		this.Label49.TabIndex = 94;
		this.Label49.Text = "Fuente";
		this._CHSubrayadoRHojaA.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoRHojaA = this._CHSubrayadoRHojaA;
		location = new System.Drawing.Point(175, 81);
		cHSubrayadoRHojaA.Location = location;
		this._CHSubrayadoRHojaA.Name = "CHSubrayadoRHojaA";
		System.Windows.Forms.CheckBox cHSubrayadoRHojaA2 = this._CHSubrayadoRHojaA;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoRHojaA2.Size = size;
		this._CHSubrayadoRHojaA.TabIndex = 93;
		this._CHSubrayadoRHojaA.Text = "subrayado";
		this._CHSubrayadoRHojaA.UseVisualStyleBackColor = true;
		this.Label40.AutoSize = true;
		this.Label40.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label40;
		location = new System.Drawing.Point(172, 10);
		label9.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label10 = this.Label40;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label40.TabIndex = 92;
		this.Label40.Text = "Ajuste";
		this._CBYRHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYRHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYRHoja.FormattingEnabled = true;
		this._CBYRHoja.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYRHoja = this._CBYRHoja;
		location = new System.Drawing.Point(287, 7);
		cBYRHoja.Location = location;
		this._CBYRHoja.Name = "CBYRHoja";
		System.Windows.Forms.ComboBox cBYRHoja2 = this._CBYRHoja;
		size = new System.Drawing.Size(36, 21);
		cBYRHoja2.Size = size;
		this._CBYRHoja.TabIndex = 91;
		this._CBXRHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXRHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXRHoja.FormattingEnabled = true;
		this._CBXRHoja.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXRHoja = this._CBXRHoja;
		location = new System.Drawing.Point(233, 7);
		cBXRHoja.Location = location;
		this._CBXRHoja.Name = "CBXRHoja";
		System.Windows.Forms.ComboBox cBXRHoja2 = this._CBXRHoja;
		size = new System.Drawing.Size(36, 21);
		cBXRHoja2.Size = size;
		this._CBXRHoja.TabIndex = 90;
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label41;
		location = new System.Drawing.Point(121, 10);
		label11.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label12 = this.Label41;
		size = new System.Drawing.Size(14, 13);
		label12.Size = size;
		this.Label41.TabIndex = 89;
		this.Label41.Text = "Y";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label42;
		location = new System.Drawing.Point(76, 10);
		label13.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label14 = this.Label42;
		size = new System.Drawing.Size(15, 13);
		label14.Size = size;
		this.Label42.TabIndex = 88;
		this.Label42.Text = "X";
		this.TBYRHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYRHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYRHoja = this.TBYRHoja;
		location = new System.Drawing.Point(136, 7);
		tBYRHoja.Location = location;
		this.TBYRHoja.MaxLength = 2;
		this.TBYRHoja.Name = "TBYRHoja";
		this.TBYRHoja.ReadOnly = true;
		System.Windows.Forms.TextBox tBYRHoja2 = this.TBYRHoja;
		size = new System.Drawing.Size(25, 21);
		tBYRHoja2.Size = size;
		this.TBYRHoja.TabIndex = 87;
		this.TBYRHoja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleRHojaA.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleRHojaA = this._CHVisibleRHojaA;
		location = new System.Drawing.Point(268, 81);
		cHVisibleRHojaA.Location = location;
		this._CHVisibleRHojaA.Name = "CHVisibleRHojaA";
		System.Windows.Forms.CheckBox cHVisibleRHojaA2 = this._CHVisibleRHojaA;
		size = new System.Drawing.Size(62, 17);
		cHVisibleRHojaA2.Size = size;
		this._CHVisibleRHojaA.TabIndex = 86;
		this._CHVisibleRHojaA.Text = "visible";
		this._CHVisibleRHojaA.UseVisualStyleBackColor = true;
		this._TBContenidoRHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoRHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoRHoja = this._TBContenidoRHoja;
		location = new System.Drawing.Point(202, 32);
		tBContenidoRHoja.Location = location;
		this._TBContenidoRHoja.MaxLength = 50;
		this._TBContenidoRHoja.Name = "TBContenidoRHoja";
		System.Windows.Forms.TextBox tBContenidoRHoja2 = this._TBContenidoRHoja;
		size = new System.Drawing.Size(122, 21);
		tBContenidoRHoja2.Size = size;
		this._TBContenidoRHoja.TabIndex = 84;
		this.TBXRHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXRHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXRHoja = this.TBXRHoja;
		location = new System.Drawing.Point(92, 7);
		tBXRHoja.Location = location;
		this.TBXRHoja.MaxLength = 2;
		this.TBXRHoja.Name = "TBXRHoja";
		this.TBXRHoja.ReadOnly = true;
		System.Windows.Forms.TextBox tBXRHoja2 = this.TBXRHoja;
		size = new System.Drawing.Size(25, 21);
		tBXRHoja2.Size = size;
		this.TBXRHoja.TabIndex = 83;
		this.TBXRHoja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoRHojaA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoRHojaA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoRHojaA.FormattingEnabled = true;
		this._CBTipoRHojaA.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoRHojaA = this._CBTipoRHojaA;
		location = new System.Drawing.Point(179, 57);
		cBTipoRHojaA.Location = location;
		this._CBTipoRHojaA.Name = "CBTipoRHojaA";
		System.Windows.Forms.ComboBox cBTipoRHojaA2 = this._CBTipoRHojaA;
		size = new System.Drawing.Size(85, 21);
		cBTipoRHojaA2.Size = size;
		this._CBTipoRHojaA.TabIndex = 82;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label43;
		location = new System.Drawing.Point(272, 10);
		label15.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label16 = this.Label43;
		size = new System.Drawing.Size(14, 13);
		label16.Size = size;
		this.Label43.TabIndex = 77;
		this.Label43.Text = "Y";
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label44;
		location = new System.Drawing.Point(216, 10);
		label17.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label18 = this.Label44;
		size = new System.Drawing.Size(15, 13);
		label18.Size = size;
		this.Label44.TabIndex = 76;
		this.Label44.Text = "X";
		this._CBTamanoRHojaA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoRHojaA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoRHojaA.FormattingEnabled = true;
		this._CBTamanoRHojaA.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoRHojaA = this._CBTamanoRHojaA;
		location = new System.Drawing.Point(271, 57);
		cBTamanoRHojaA.Location = location;
		this._CBTamanoRHojaA.Name = "CBTamanoRHojaA";
		System.Windows.Forms.ComboBox cBTamanoRHojaA2 = this._CBTamanoRHojaA;
		size = new System.Drawing.Size(52, 21);
		cBTamanoRHojaA2.Size = size;
		this._CBTamanoRHojaA.TabIndex = 73;
		this.Label45.AutoSize = true;
		this.Label45.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label45;
		location = new System.Drawing.Point(8, 35);
		label19.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label20 = this.Label45;
		size = new System.Drawing.Size(45, 13);
		label20.Size = size;
		this.Label45.TabIndex = 72;
		this.Label45.Text = "Origen";
		this.Label46.AutoSize = true;
		this.Label46.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label46;
		location = new System.Drawing.Point(8, 10);
		label21.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label22 = this.Label46;
		size = new System.Drawing.Size(53, 13);
		label22.Size = size;
		this.Label46.TabIndex = 71;
		this.Label46.Text = "Posición";
		this._CBFuenteRHojaA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteRHojaA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteRHojaA.FormattingEnabled = true;
		this._CBFuenteRHojaA.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteRHojaA = this._CBFuenteRHojaA;
		location = new System.Drawing.Point(79, 57);
		cBFuenteRHojaA.Location = location;
		this._CBFuenteRHojaA.Name = "CBFuenteRHojaA";
		System.Windows.Forms.ComboBox cBFuenteRHojaA2 = this._CBFuenteRHojaA;
		size = new System.Drawing.Size(94, 21);
		cBFuenteRHojaA2.Size = size;
		this._CBFuenteRHojaA.TabIndex = 5;
		this.Label47.AutoSize = true;
		this.Label47.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label47;
		location = new System.Drawing.Point(8, 60);
		label23.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label24 = this.Label47;
		size = new System.Drawing.Size(45, 13);
		label24.Size = size;
		this.Label47.TabIndex = 4;
		this.Label47.Text = "Fuente";
		this.TB3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TB3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tB = this.TB3;
		location = new System.Drawing.Point(750, 486);
		tB.Location = location;
		this.TB3.MaxLength = 3;
		this.TB3.Name = "TB3";
		System.Windows.Forms.TextBox tB2 = this.TB3;
		size = new System.Drawing.Size(48, 21);
		tB2.Size = size;
		this.TB3.TabIndex = 133;
		this.TB3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TB3.Visible = false;
		this.TB2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TB2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tB3 = this.TB2;
		location = new System.Drawing.Point(698, 486);
		tB3.Location = location;
		this.TB2.MaxLength = 3;
		this.TB2.Name = "TB2";
		System.Windows.Forms.TextBox tB4 = this.TB2;
		size = new System.Drawing.Size(48, 21);
		tB4.Size = size;
		this.TB2.TabIndex = 132;
		this.TB2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TB2.Visible = false;
		this.TB1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TB1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tB5 = this.TB1;
		location = new System.Drawing.Point(646, 486);
		tB5.Location = location;
		this.TB1.MaxLength = 3;
		this.TB1.Name = "TB1";
		System.Windows.Forms.TextBox tB6 = this.TB1;
		size = new System.Drawing.Size(48, 21);
		tB6.Size = size;
		this.TB1.TabIndex = 131;
		this.TB1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TB1.Visible = false;
		this.TB0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TB0.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tB7 = this.TB0;
		location = new System.Drawing.Point(594, 486);
		tB7.Location = location;
		this.TB0.MaxLength = 3;
		this.TB0.Name = "TB0";
		System.Windows.Forms.TextBox tB8 = this.TB0;
		size = new System.Drawing.Size(48, 21);
		tB8.Size = size;
		this.TB0.TabIndex = 130;
		this.TB0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TB0.Visible = false;
		this.GBC.Controls.Add(this.TBHTH);
		this.GBC.Controls.Add(this.Label27);
		this.GBC.Controls.Add(this.TBPos2C);
		this.GBC.Controls.Add(this.Label26);
		this.GBC.Enabled = false;
		System.Windows.Forms.GroupBox gBC = this.GBC;
		location = new System.Drawing.Point(22, 471);
		gBC.Location = location;
		this.GBC.Name = "GBC";
		System.Windows.Forms.GroupBox gBC2 = this.GBC;
		size = new System.Drawing.Size(552, 43);
		gBC2.Size = size;
		this.GBC.TabIndex = 129;
		this.GBC.TabStop = false;
		this.TBHTH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHTH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHTH = this.TBHTH;
		location = new System.Drawing.Point(478, 15);
		tBHTH.Location = location;
		this.TBHTH.MaxLength = 3;
		this.TBHTH.Name = "TBHTH";
		System.Windows.Forms.TextBox tBHTH2 = this.TBHTH;
		size = new System.Drawing.Size(48, 21);
		tBHTH2.Size = size;
		this.TBHTH.TabIndex = 85;
		this.TBHTH.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBHTH.Visible = false;
		this.Label27.AutoSize = true;
		this.Label27.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label27;
		location = new System.Drawing.Point(364, 18);
		label25.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label26 = this.Label27;
		size = new System.Drawing.Size(108, 13);
		label26.Size = size;
		this.Label27.TabIndex = 84;
		this.Label27.Text = "Líneas por Página";
		this.Label27.Visible = false;
		this.TBPos2C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPos2C.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPos2C = this.TBPos2C;
		location = new System.Drawing.Point(130, 15);
		tBPos2C.Location = location;
		this.TBPos2C.MaxLength = 3;
		this.TBPos2C.Name = "TBPos2C";
		System.Windows.Forms.TextBox tBPos2C2 = this.TBPos2C;
		size = new System.Drawing.Size(48, 21);
		tBPos2C2.Size = size;
		this.TBPos2C.TabIndex = 85;
		this.TBPos2C.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label26;
		location = new System.Drawing.Point(16, 18);
		label27.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label28 = this.Label26;
		size = new System.Drawing.Size(104, 13);
		label28.Size = size;
		this.Label26.TabIndex = 84;
		this.Label26.Text = "Posición 2° copia";
		this.PHojaL.BackColor = System.Drawing.Color.Transparent;
		this.PHojaL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PHojaL.Controls.Add(this._TBAnchoL);
		this.PHojaL.Controls.Add(this._CBEstilo);
		this.PHojaL.Controls.Add(this.Label1);
		this.PHojaL.Controls.Add(this._CBGrosorL);
		this.PHojaL.Controls.Add(this.Label4);
		this.PHojaL.Controls.Add(this._CBYL);
		this.PHojaL.Controls.Add(this._CBXL);
		this.PHojaL.Controls.Add(this.Label6);
		this.PHojaL.Controls.Add(this.Label7);
		this.PHojaL.Controls.Add(this.TBYL);
		this.PHojaL.Controls.Add(this._CHVisibleL);
		this.PHojaL.Controls.Add(this.TBXL);
		this.PHojaL.Controls.Add(this.Label12);
		this.PHojaL.Controls.Add(this.Label13);
		this.PHojaL.Controls.Add(this.Label14);
		this.PHojaL.Controls.Add(this.Label15);
		this.PHojaL.Controls.Add(this.Label16);
		this.PHojaL.Enabled = false;
		System.Windows.Forms.Panel pHojaL = this.PHojaL;
		location = new System.Drawing.Point(250, 345);
		pHojaL.Location = location;
		this.PHojaL.Name = "PHojaL";
		System.Windows.Forms.Panel pHojaL2 = this.PHojaL;
		size = new System.Drawing.Size(339, 116);
		pHojaL2.Size = size;
		this.PHojaL.TabIndex = 128;
		this.PHojaL.Visible = false;
		this._TBAnchoL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAnchoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAnchoL = this._TBAnchoL;
		location = new System.Drawing.Point(79, 32);
		tBAnchoL.Location = location;
		this._TBAnchoL.MaxLength = 3;
		this._TBAnchoL.Name = "TBAnchoL";
		System.Windows.Forms.TextBox tBAnchoL2 = this._TBAnchoL;
		size = new System.Drawing.Size(52, 21);
		tBAnchoL2.Size = size;
		this._TBAnchoL.TabIndex = 108;
		this._TBAnchoL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._CBEstilo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEstilo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEstilo.FormattingEnabled = true;
		this._CBEstilo.Items.AddRange(new object[3] { "", "Continua", "Punteada" });
		System.Windows.Forms.ComboBox cBEstilo = this._CBEstilo;
		location = new System.Drawing.Point(79, 82);
		cBEstilo.Location = location;
		this._CBEstilo.Name = "CBEstilo";
		System.Windows.Forms.ComboBox cBEstilo2 = this._CBEstilo;
		size = new System.Drawing.Size(118, 21);
		cBEstilo2.Size = size;
		this._CBEstilo.TabIndex = 107;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(9, 85);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(37, 13);
		label30.Size = size;
		this.Label1.TabIndex = 106;
		this.Label1.Text = "Estilo";
		this._CBGrosorL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBGrosorL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBGrosorL.FormattingEnabled = true;
		this._CBGrosorL.Items.AddRange(new object[6] { "", "0.5", "1.0", "1.5", "2.0", "" });
		System.Windows.Forms.ComboBox cBGrosorL = this._CBGrosorL;
		location = new System.Drawing.Point(79, 57);
		cBGrosorL.Location = location;
		this._CBGrosorL.Name = "CBGrosorL";
		System.Windows.Forms.ComboBox cBGrosorL2 = this._CBGrosorL;
		size = new System.Drawing.Size(52, 21);
		cBGrosorL2.Size = size;
		this._CBGrosorL.TabIndex = 105;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label4;
		location = new System.Drawing.Point(172, 10);
		label31.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label32 = this.Label4;
		size = new System.Drawing.Size(43, 13);
		label32.Size = size;
		this.Label4.TabIndex = 92;
		this.Label4.Text = "Ajuste";
		this._CBYL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYL.FormattingEnabled = true;
		this._CBYL.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYL = this._CBYL;
		location = new System.Drawing.Point(287, 7);
		cBYL.Location = location;
		this._CBYL.Name = "CBYL";
		System.Windows.Forms.ComboBox cBYL2 = this._CBYL;
		size = new System.Drawing.Size(36, 21);
		cBYL2.Size = size;
		this._CBYL.TabIndex = 91;
		this._CBXL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXL.FormattingEnabled = true;
		this._CBXL.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXL = this._CBXL;
		location = new System.Drawing.Point(233, 7);
		cBXL.Location = location;
		this._CBXL.Name = "CBXL";
		System.Windows.Forms.ComboBox cBXL2 = this._CBXL;
		size = new System.Drawing.Size(36, 21);
		cBXL2.Size = size;
		this._CBXL.TabIndex = 90;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label6;
		location = new System.Drawing.Point(121, 10);
		label33.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label34 = this.Label6;
		size = new System.Drawing.Size(14, 13);
		label34.Size = size;
		this.Label6.TabIndex = 89;
		this.Label6.Text = "Y";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label7;
		location = new System.Drawing.Point(76, 10);
		label35.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label36 = this.Label7;
		size = new System.Drawing.Size(15, 13);
		label36.Size = size;
		this.Label7.TabIndex = 88;
		this.Label7.Text = "X";
		this.TBYL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYL = this.TBYL;
		location = new System.Drawing.Point(136, 7);
		tBYL.Location = location;
		this.TBYL.MaxLength = 2;
		this.TBYL.Name = "TBYL";
		this.TBYL.ReadOnly = true;
		System.Windows.Forms.TextBox tBYL2 = this.TBYL;
		size = new System.Drawing.Size(25, 21);
		tBYL2.Size = size;
		this.TBYL.TabIndex = 87;
		this.TBYL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleL.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleL = this._CHVisibleL;
		location = new System.Drawing.Point(267, 83);
		cHVisibleL.Location = location;
		this._CHVisibleL.Name = "CHVisibleL";
		System.Windows.Forms.CheckBox cHVisibleL2 = this._CHVisibleL;
		size = new System.Drawing.Size(62, 17);
		cHVisibleL2.Size = size;
		this._CHVisibleL.TabIndex = 86;
		this._CHVisibleL.Text = "visible";
		this._CHVisibleL.UseVisualStyleBackColor = true;
		this.TBXL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXL = this.TBXL;
		location = new System.Drawing.Point(92, 7);
		tBXL.Location = location;
		this.TBXL.MaxLength = 2;
		this.TBXL.Name = "TBXL";
		this.TBXL.ReadOnly = true;
		System.Windows.Forms.TextBox tBXL2 = this.TBXL;
		size = new System.Drawing.Size(25, 21);
		tBXL2.Size = size;
		this.TBXL.TabIndex = 83;
		this.TBXL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label12;
		location = new System.Drawing.Point(272, 10);
		label37.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label38 = this.Label12;
		size = new System.Drawing.Size(14, 13);
		label38.Size = size;
		this.Label12.TabIndex = 77;
		this.Label12.Text = "Y";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label13;
		location = new System.Drawing.Point(216, 10);
		label39.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label40 = this.Label13;
		size = new System.Drawing.Size(15, 13);
		label40.Size = size;
		this.Label13.TabIndex = 76;
		this.Label13.Text = "X";
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label14;
		location = new System.Drawing.Point(8, 35);
		label41.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label42 = this.Label14;
		size = new System.Drawing.Size(42, 13);
		label42.Size = size;
		this.Label14.TabIndex = 72;
		this.Label14.Text = "Ancho";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label15;
		location = new System.Drawing.Point(8, 10);
		label43.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label44 = this.Label15;
		size = new System.Drawing.Size(53, 13);
		label44.Size = size;
		this.Label15.TabIndex = 71;
		this.Label15.Text = "Posición";
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label16;
		location = new System.Drawing.Point(8, 60);
		label45.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label46 = this.Label16;
		size = new System.Drawing.Size(46, 13);
		label46.Size = size;
		this.Label16.TabIndex = 4;
		this.Label16.Text = "Grosor";
		this.PHojaI.BackColor = System.Drawing.Color.Transparent;
		this.PHojaI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PHojaI.Controls.Add(this.Label36);
		this.PHojaI.Controls.Add(this._CBTamI);
		this.PHojaI.Controls.Add(this.Label28);
		this.PHojaI.Controls.Add(this._TBUbicacionI);
		this.PHojaI.Controls.Add(this._BRutaI);
		this.PHojaI.Controls.Add(this.Label29);
		this.PHojaI.Controls.Add(this._CBYI);
		this.PHojaI.Controls.Add(this._CBXI);
		this.PHojaI.Controls.Add(this.Label30);
		this.PHojaI.Controls.Add(this.Label31);
		this.PHojaI.Controls.Add(this.TBYI);
		this.PHojaI.Controls.Add(this._CHVisibleI);
		this.PHojaI.Controls.Add(this._TBNombreI);
		this.PHojaI.Controls.Add(this.TBXI);
		this.PHojaI.Controls.Add(this.Label32);
		this.PHojaI.Controls.Add(this.Label33);
		this.PHojaI.Controls.Add(this.Label34);
		this.PHojaI.Controls.Add(this.Label35);
		this.PHojaI.Controls.Add(this.Label53);
		this.PHojaI.Enabled = false;
		System.Windows.Forms.Panel pHojaI = this.PHojaI;
		location = new System.Drawing.Point(250, 240);
		pHojaI.Location = location;
		this.PHojaI.Name = "PHojaI";
		System.Windows.Forms.Panel pHojaI2 = this.PHojaI;
		size = new System.Drawing.Size(339, 112);
		pHojaI2.Size = size;
		this.PHojaI.TabIndex = 127;
		this.PHojaI.Visible = false;
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label36;
		location = new System.Drawing.Point(137, 86);
		label47.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label48 = this.Label36;
		size = new System.Drawing.Size(19, 13);
		label48.Size = size;
		this.Label36.TabIndex = 97;
		this.Label36.Text = "%";
		this._CBTamI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamI.FormattingEnabled = true;
		this._CBTamI.Items.AddRange(new object[20]
		{
			"100", "95", "90", "85", "80", "75", "70", "65", "60", "55",
			"50", "45", "40", "35", "30", "25", "20", "15", "10", "5"
		});
		System.Windows.Forms.ComboBox cBTamI = this._CBTamI;
		location = new System.Drawing.Point(79, 82);
		cBTamI.Location = location;
		this._CBTamI.Name = "CBTamI";
		System.Windows.Forms.ComboBox cBTamI2 = this._CBTamI;
		size = new System.Drawing.Size(52, 21);
		cBTamI2.Size = size;
		this._CBTamI.TabIndex = 96;
		this.Label28.AutoSize = true;
		this.Label28.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label28;
		location = new System.Drawing.Point(8, 85);
		label49.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label50 = this.Label28;
		size = new System.Drawing.Size(52, 13);
		label50.Size = size;
		this.Label28.TabIndex = 95;
		this.Label28.Text = "Tamaño";
		this._TBUbicacionI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBUbicacionI.Enabled = false;
		this._TBUbicacionI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionI = this._TBUbicacionI;
		location = new System.Drawing.Point(79, 57);
		tBUbicacionI.Location = location;
		this._TBUbicacionI.MaxLength = 50;
		this._TBUbicacionI.Name = "TBUbicacionI";
		System.Windows.Forms.TextBox tBUbicacionI2 = this._TBUbicacionI;
		size = new System.Drawing.Size(52, 21);
		tBUbicacionI2.Size = size;
		this._TBUbicacionI.TabIndex = 94;
		this._BRutaI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaI = this._BRutaI;
		location = new System.Drawing.Point(136, 55);
		bRutaI.Location = location;
		this._BRutaI.Name = "BRutaI";
		System.Windows.Forms.Button bRutaI2 = this._BRutaI;
		size = new System.Drawing.Size(28, 25);
		bRutaI2.Size = size;
		this._BRutaI.TabIndex = 93;
		this._BRutaI.Text = "...";
		this._BRutaI.UseVisualStyleBackColor = true;
		this.Label29.AutoSize = true;
		this.Label29.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label29;
		location = new System.Drawing.Point(172, 10);
		label51.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label52 = this.Label29;
		size = new System.Drawing.Size(43, 13);
		label52.Size = size;
		this.Label29.TabIndex = 92;
		this.Label29.Text = "Ajuste";
		this._CBYI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYI.FormattingEnabled = true;
		this._CBYI.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYI = this._CBYI;
		location = new System.Drawing.Point(287, 7);
		cBYI.Location = location;
		this._CBYI.Name = "CBYI";
		System.Windows.Forms.ComboBox cBYI2 = this._CBYI;
		size = new System.Drawing.Size(36, 21);
		cBYI2.Size = size;
		this._CBYI.TabIndex = 91;
		this._CBXI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXI.FormattingEnabled = true;
		this._CBXI.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXI = this._CBXI;
		location = new System.Drawing.Point(233, 7);
		cBXI.Location = location;
		this._CBXI.Name = "CBXI";
		System.Windows.Forms.ComboBox cBXI2 = this._CBXI;
		size = new System.Drawing.Size(36, 21);
		cBXI2.Size = size;
		this._CBXI.TabIndex = 90;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label30;
		location = new System.Drawing.Point(121, 10);
		label53.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label54 = this.Label30;
		size = new System.Drawing.Size(14, 13);
		label54.Size = size;
		this.Label30.TabIndex = 89;
		this.Label30.Text = "Y";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label31;
		location = new System.Drawing.Point(76, 10);
		label55.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label56 = this.Label31;
		size = new System.Drawing.Size(15, 13);
		label56.Size = size;
		this.Label31.TabIndex = 88;
		this.Label31.Text = "X";
		this.TBYI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYI = this.TBYI;
		location = new System.Drawing.Point(136, 7);
		tBYI.Location = location;
		this.TBYI.MaxLength = 2;
		this.TBYI.Name = "TBYI";
		this.TBYI.ReadOnly = true;
		System.Windows.Forms.TextBox tBYI2 = this.TBYI;
		size = new System.Drawing.Size(25, 21);
		tBYI2.Size = size;
		this.TBYI.TabIndex = 87;
		this.TBYI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleI.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleI = this._CHVisibleI;
		location = new System.Drawing.Point(267, 85);
		cHVisibleI.Location = location;
		this._CHVisibleI.Name = "CHVisibleI";
		System.Windows.Forms.CheckBox cHVisibleI2 = this._CHVisibleI;
		size = new System.Drawing.Size(62, 17);
		cHVisibleI2.Size = size;
		this._CHVisibleI.TabIndex = 86;
		this._CHVisibleI.Text = "visible";
		this._CHVisibleI.UseVisualStyleBackColor = true;
		this._TBNombreI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombreI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreI = this._TBNombreI;
		location = new System.Drawing.Point(79, 32);
		tBNombreI.Location = location;
		this._TBNombreI.MaxLength = 50;
		this._TBNombreI.Name = "TBNombreI";
		System.Windows.Forms.TextBox tBNombreI2 = this._TBNombreI;
		size = new System.Drawing.Size(132, 21);
		tBNombreI2.Size = size;
		this._TBNombreI.TabIndex = 84;
		this.TBXI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXI = this.TBXI;
		location = new System.Drawing.Point(92, 7);
		tBXI.Location = location;
		this.TBXI.MaxLength = 2;
		this.TBXI.Name = "TBXI";
		this.TBXI.ReadOnly = true;
		System.Windows.Forms.TextBox tBXI2 = this.TBXI;
		size = new System.Drawing.Size(25, 21);
		tBXI2.Size = size;
		this.TBXI.TabIndex = 83;
		this.TBXI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label32;
		location = new System.Drawing.Point(272, 10);
		label57.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label58 = this.Label32;
		size = new System.Drawing.Size(14, 13);
		label58.Size = size;
		this.Label32.TabIndex = 77;
		this.Label32.Text = "Y";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label33;
		location = new System.Drawing.Point(216, 10);
		label59.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label60 = this.Label33;
		size = new System.Drawing.Size(15, 13);
		label60.Size = size;
		this.Label33.TabIndex = 76;
		this.Label33.Text = "X";
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label34;
		location = new System.Drawing.Point(8, 35);
		label61.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label62 = this.Label34;
		size = new System.Drawing.Size(52, 13);
		label62.Size = size;
		this.Label34.TabIndex = 72;
		this.Label34.Text = "Nombre";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label35;
		location = new System.Drawing.Point(8, 10);
		label63.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label64 = this.Label35;
		size = new System.Drawing.Size(53, 13);
		label64.Size = size;
		this.Label35.TabIndex = 71;
		this.Label35.Text = "Posición";
		this.Label53.AutoSize = true;
		this.Label53.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label65 = this.Label53;
		location = new System.Drawing.Point(8, 60);
		label65.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label66 = this.Label53;
		size = new System.Drawing.Size(61, 13);
		label66.Size = size;
		this.Label53.TabIndex = 4;
		this.Label53.Text = "Ubicación";
		this.Label25.AutoSize = true;
		this.Label25.BackColor = System.Drawing.Color.Transparent;
		this.Label25.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label67 = this.Label25;
		location = new System.Drawing.Point(19, 0);
		label67.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label68 = this.Label25;
		size = new System.Drawing.Size(101, 13);
		label68.Size = size;
		this.Label25.TabIndex = 116;
		this.Label25.Text = "Comprobantes";
		this._CHNoVisiblesH.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisiblesH = this._CHNoVisiblesH;
		location = new System.Drawing.Point(608, 392);
		cHNoVisiblesH.Location = location;
		this._CHNoVisiblesH.Name = "CHNoVisiblesH";
		System.Windows.Forms.CheckBox cHNoVisiblesH2 = this._CHNoVisiblesH;
		size = new System.Drawing.Size(86, 17);
		cHNoVisiblesH2.Size = size;
		this._CHNoVisiblesH.TabIndex = 122;
		this._CHNoVisiblesH.Text = "no visibles";
		this._CHNoVisiblesH.UseVisualStyleBackColor = true;
		this.LPropiedadesH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedadesH.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedadesH = this.LPropiedadesH;
		location = new System.Drawing.Point(594, 26);
		lPropiedadesH.Location = location;
		this.LPropiedadesH.Name = "LPropiedadesH";
		System.Windows.Forms.Label lPropiedadesH2 = this.LPropiedadesH;
		size = new System.Drawing.Size(339, 18);
		lPropiedadesH2.Size = size;
		this.LPropiedadesH.TabIndex = 114;
		this.LPropiedadesH.Text = "Propiedades";
		this.LPropiedadesH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PHojaB.BackColor = System.Drawing.Color.Transparent;
		this.PHojaB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PHojaB.Controls.Add(this._CHCentradoBHoja);
		this.PHojaB.Controls.Add(this._CHSubrayadoBHoja);
		this.PHojaB.Controls.Add(this.Label5);
		this.PHojaB.Controls.Add(this._CBYBHoja);
		this.PHojaB.Controls.Add(this._CBXBHoja);
		this.PHojaB.Controls.Add(this.Label8);
		this.PHojaB.Controls.Add(this.Label9);
		this.PHojaB.Controls.Add(this.TBYBHoja);
		this.PHojaB.Controls.Add(this._CHVisibleBHoja);
		this.PHojaB.Controls.Add(this._TBContenidoBHoja);
		this.PHojaB.Controls.Add(this.TBXBHoja);
		this.PHojaB.Controls.Add(this._CBTipoBHoja);
		this.PHojaB.Controls.Add(this.Label10);
		this.PHojaB.Controls.Add(this.Label11);
		this.PHojaB.Controls.Add(this._CBTamanoBHoja);
		this.PHojaB.Controls.Add(this.Label37);
		this.PHojaB.Controls.Add(this.Label38);
		this.PHojaB.Controls.Add(this._CBFuenteBHoja);
		this.PHojaB.Controls.Add(this.Label39);
		this.PHojaB.Enabled = false;
		System.Windows.Forms.Panel pHojaB = this.PHojaB;
		location = new System.Drawing.Point(594, 42);
		pHojaB.Location = location;
		this.PHojaB.Name = "PHojaB";
		System.Windows.Forms.Panel pHojaB2 = this.PHojaB;
		size = new System.Drawing.Size(339, 112);
		pHojaB2.Size = size;
		this.PHojaB.TabIndex = 115;
		this._CHCentradoBHoja.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentradoBHoja = this._CHCentradoBHoja;
		location = new System.Drawing.Point(79, 85);
		cHCentradoBHoja.Location = location;
		this._CHCentradoBHoja.Name = "CHCentradoBHoja";
		System.Windows.Forms.CheckBox cHCentradoBHoja2 = this._CHCentradoBHoja;
		size = new System.Drawing.Size(76, 17);
		cHCentradoBHoja2.Size = size;
		this._CHCentradoBHoja.TabIndex = 94;
		this._CHCentradoBHoja.Text = "centrado";
		this._CHCentradoBHoja.UseVisualStyleBackColor = true;
		this._CHSubrayadoBHoja.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoBHoja = this._CHSubrayadoBHoja;
		location = new System.Drawing.Point(168, 85);
		cHSubrayadoBHoja.Location = location;
		this._CHSubrayadoBHoja.Name = "CHSubrayadoBHoja";
		System.Windows.Forms.CheckBox cHSubrayadoBHoja2 = this._CHSubrayadoBHoja;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoBHoja2.Size = size;
		this._CHSubrayadoBHoja.TabIndex = 93;
		this._CHSubrayadoBHoja.Text = "subrayado";
		this._CHSubrayadoBHoja.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label69 = this.Label5;
		location = new System.Drawing.Point(172, 10);
		label69.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label70 = this.Label5;
		size = new System.Drawing.Size(43, 13);
		label70.Size = size;
		this.Label5.TabIndex = 92;
		this.Label5.Text = "Ajuste";
		this._CBYBHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYBHoja.FormattingEnabled = true;
		this._CBYBHoja.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYBHoja = this._CBYBHoja;
		location = new System.Drawing.Point(287, 7);
		cBYBHoja.Location = location;
		this._CBYBHoja.Name = "CBYBHoja";
		System.Windows.Forms.ComboBox cBYBHoja2 = this._CBYBHoja;
		size = new System.Drawing.Size(36, 21);
		cBYBHoja2.Size = size;
		this._CBYBHoja.TabIndex = 91;
		this._CBXBHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXBHoja.FormattingEnabled = true;
		this._CBXBHoja.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBXBHoja = this._CBXBHoja;
		location = new System.Drawing.Point(233, 7);
		cBXBHoja.Location = location;
		this._CBXBHoja.Name = "CBXBHoja";
		System.Windows.Forms.ComboBox cBXBHoja2 = this._CBXBHoja;
		size = new System.Drawing.Size(36, 21);
		cBXBHoja2.Size = size;
		this._CBXBHoja.TabIndex = 90;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label8;
		location = new System.Drawing.Point(121, 10);
		label71.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label72 = this.Label8;
		size = new System.Drawing.Size(14, 13);
		label72.Size = size;
		this.Label8.TabIndex = 89;
		this.Label8.Text = "Y";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label9;
		location = new System.Drawing.Point(76, 10);
		label73.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label74 = this.Label9;
		size = new System.Drawing.Size(15, 13);
		label74.Size = size;
		this.Label9.TabIndex = 88;
		this.Label9.Text = "X";
		this.TBYBHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYBHoja = this.TBYBHoja;
		location = new System.Drawing.Point(136, 7);
		tBYBHoja.Location = location;
		this.TBYBHoja.MaxLength = 2;
		this.TBYBHoja.Name = "TBYBHoja";
		this.TBYBHoja.ReadOnly = true;
		System.Windows.Forms.TextBox tBYBHoja2 = this.TBYBHoja;
		size = new System.Drawing.Size(25, 21);
		tBYBHoja2.Size = size;
		this.TBYBHoja.TabIndex = 87;
		this.TBYBHoja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleBHoja.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleBHoja = this._CHVisibleBHoja;
		location = new System.Drawing.Point(267, 85);
		cHVisibleBHoja.Location = location;
		this._CHVisibleBHoja.Name = "CHVisibleBHoja";
		System.Windows.Forms.CheckBox cHVisibleBHoja2 = this._CHVisibleBHoja;
		size = new System.Drawing.Size(62, 17);
		cHVisibleBHoja2.Size = size;
		this._CHVisibleBHoja.TabIndex = 86;
		this._CHVisibleBHoja.Text = "visible";
		this._CHVisibleBHoja.UseVisualStyleBackColor = true;
		this._TBContenidoBHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoBHoja = this._TBContenidoBHoja;
		location = new System.Drawing.Point(79, 32);
		tBContenidoBHoja.Location = location;
		this._TBContenidoBHoja.MaxLength = 250;
		this._TBContenidoBHoja.Name = "TBContenidoBHoja";
		System.Windows.Forms.TextBox tBContenidoBHoja2 = this._TBContenidoBHoja;
		size = new System.Drawing.Size(244, 21);
		tBContenidoBHoja2.Size = size;
		this._TBContenidoBHoja.TabIndex = 84;
		this.TBXBHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXBHoja = this.TBXBHoja;
		location = new System.Drawing.Point(92, 7);
		tBXBHoja.Location = location;
		this.TBXBHoja.MaxLength = 2;
		this.TBXBHoja.Name = "TBXBHoja";
		this.TBXBHoja.ReadOnly = true;
		System.Windows.Forms.TextBox tBXBHoja2 = this.TBXBHoja;
		size = new System.Drawing.Size(25, 21);
		tBXBHoja2.Size = size;
		this.TBXBHoja.TabIndex = 83;
		this.TBXBHoja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoBHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoBHoja.FormattingEnabled = true;
		this._CBTipoBHoja.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoBHoja = this._CBTipoBHoja;
		location = new System.Drawing.Point(179, 57);
		cBTipoBHoja.Location = location;
		this._CBTipoBHoja.Name = "CBTipoBHoja";
		System.Windows.Forms.ComboBox cBTipoBHoja2 = this._CBTipoBHoja;
		size = new System.Drawing.Size(85, 21);
		cBTipoBHoja2.Size = size;
		this._CBTipoBHoja.TabIndex = 82;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label10;
		location = new System.Drawing.Point(272, 10);
		label75.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label76 = this.Label10;
		size = new System.Drawing.Size(14, 13);
		label76.Size = size;
		this.Label10.TabIndex = 77;
		this.Label10.Text = "Y";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label11;
		location = new System.Drawing.Point(216, 10);
		label77.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label78 = this.Label11;
		size = new System.Drawing.Size(15, 13);
		label78.Size = size;
		this.Label11.TabIndex = 76;
		this.Label11.Text = "X";
		this._CBTamanoBHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoBHoja.FormattingEnabled = true;
		this._CBTamanoBHoja.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoBHoja = this._CBTamanoBHoja;
		location = new System.Drawing.Point(271, 57);
		cBTamanoBHoja.Location = location;
		this._CBTamanoBHoja.Name = "CBTamanoBHoja";
		System.Windows.Forms.ComboBox cBTamanoBHoja2 = this._CBTamanoBHoja;
		size = new System.Drawing.Size(52, 21);
		cBTamanoBHoja2.Size = size;
		this._CBTamanoBHoja.TabIndex = 73;
		this.Label37.AutoSize = true;
		this.Label37.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label79 = this.Label37;
		location = new System.Drawing.Point(8, 35);
		label79.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label80 = this.Label37;
		size = new System.Drawing.Size(65, 13);
		label80.Size = size;
		this.Label37.TabIndex = 72;
		this.Label37.Text = "Contenido";
		this.Label38.AutoSize = true;
		this.Label38.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label81 = this.Label38;
		location = new System.Drawing.Point(8, 10);
		label81.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label82 = this.Label38;
		size = new System.Drawing.Size(53, 13);
		label82.Size = size;
		this.Label38.TabIndex = 71;
		this.Label38.Text = "Posición";
		this._CBFuenteBHoja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteBHoja.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteBHoja.FormattingEnabled = true;
		this._CBFuenteBHoja.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteBHoja = this._CBFuenteBHoja;
		location = new System.Drawing.Point(79, 57);
		cBFuenteBHoja.Location = location;
		this._CBFuenteBHoja.Name = "CBFuenteBHoja";
		System.Windows.Forms.ComboBox cBFuenteBHoja2 = this._CBFuenteBHoja;
		size = new System.Drawing.Size(94, 21);
		cBFuenteBHoja2.Size = size;
		this._CBFuenteBHoja.TabIndex = 5;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label83 = this.Label39;
		location = new System.Drawing.Point(8, 60);
		label83.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label84 = this.Label39;
		size = new System.Drawing.Size(45, 13);
		label84.Size = size;
		this.Label39.TabIndex = 4;
		this.Label39.Text = "Fuente";
		System.Windows.Forms.Button bCancelarH = this._BCancelarH;
		location = new System.Drawing.Point(864, 389);
		bCancelarH.Location = location;
		this._BCancelarH.Name = "BCancelarH";
		System.Windows.Forms.Button bCancelarH2 = this._BCancelarH;
		size = new System.Drawing.Size(69, 22);
		bCancelarH2.Size = size;
		this._BCancelarH.TabIndex = 77;
		this._BCancelarH.Text = "Cancelar";
		this._BCancelarH.UseVisualStyleBackColor = true;
		this._BCancelarH.Visible = false;
		System.Windows.Forms.Button bModificarH = this._BModificarH;
		location = new System.Drawing.Point(705, 389);
		bModificarH.Location = location;
		this._BModificarH.Name = "BModificarH";
		System.Windows.Forms.Button bModificarH2 = this._BModificarH;
		size = new System.Drawing.Size(77, 22);
		bModificarH2.Size = size;
		this._BModificarH.TabIndex = 78;
		this._BModificarH.Text = "Modificar";
		this._BModificarH.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarH = this._BAceptarH;
		location = new System.Drawing.Point(788, 389);
		bAceptarH.Location = location;
		this._BAceptarH.Name = "BAceptarH";
		System.Windows.Forms.Button bAceptarH2 = this._BAceptarH;
		size = new System.Drawing.Size(69, 22);
		bAceptarH2.Size = size;
		this._BAceptarH.TabIndex = 76;
		this._BAceptarH.Text = "Aceptar";
		this._BAceptarH.UseVisualStyleBackColor = true;
		this._BAceptarH.Visible = false;
		this._PanelHoja.AllowDrop = true;
		this._PanelHoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelHoja.Controls.Add(this._Button75);
		this._PanelHoja.Controls.Add(this._Button74);
		this._PanelHoja.Controls.Add(this._Button73);
		this._PanelHoja.Controls.Add(this._Button72);
		this._PanelHoja.Controls.Add(this._Button71);
		this._PanelHoja.Controls.Add(this._Button41);
		this._PanelHoja.Controls.Add(this._Button70);
		this._PanelHoja.Controls.Add(this._Button61);
		this._PanelHoja.Controls.Add(this._Button62);
		this._PanelHoja.Controls.Add(this._Button63);
		this._PanelHoja.Controls.Add(this._Button64);
		this._PanelHoja.Controls.Add(this._Button65);
		this._PanelHoja.Controls.Add(this._Button66);
		this._PanelHoja.Controls.Add(this._Button68);
		this._PanelHoja.Controls.Add(this._Button67);
		this._PanelHoja.Controls.Add(this._Button69);
		this._PanelHoja.Controls.Add(this._Button60);
		this._PanelHoja.Controls.Add(this._Button50);
		this._PanelHoja.Controls.Add(this._Button42);
		this._PanelHoja.Controls.Add(this._Button43);
		this._PanelHoja.Controls.Add(this._Button44);
		this._PanelHoja.Controls.Add(this._Button45);
		this._PanelHoja.Controls.Add(this._Button46);
		this._PanelHoja.Controls.Add(this._Button47);
		this._PanelHoja.Controls.Add(this._Button48);
		this._PanelHoja.Controls.Add(this._Button49);
		this._PanelHoja.Controls.Add(this._Button59);
		this._PanelHoja.Controls.Add(this._Button58);
		this._PanelHoja.Controls.Add(this._Button57);
		this._PanelHoja.Controls.Add(this._Button56);
		this._PanelHoja.Controls.Add(this._Button55);
		this._PanelHoja.Controls.Add(this._Button54);
		this._PanelHoja.Controls.Add(this._Button52);
		this._PanelHoja.Controls.Add(this._Button53);
		this._PanelHoja.Controls.Add(this._Button51);
		System.Windows.Forms.Panel panelHoja = this._PanelHoja;
		location = new System.Drawing.Point(22, 26);
		panelHoja.Location = location;
		this._PanelHoja.Name = "PanelHoja";
		System.Windows.Forms.Panel panelHoja2 = this._PanelHoja;
		size = new System.Drawing.Size(552, 439);
		panelHoja2.Size = size;
		this._PanelHoja.TabIndex = 24;
		this._Button75.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button75.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button75.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button75;
		location = new System.Drawing.Point(217, 399);
		button.Location = location;
		this._Button75.Name = "Button75";
		System.Windows.Forms.Button button2 = this._Button75;
		size = new System.Drawing.Size(55, 19);
		button2.Size = size;
		this._Button75.TabIndex = 40;
		this._Button75.Text = "Elemento 75";
		this._Button75.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button75.UseVisualStyleBackColor = true;
		this._Button75.Visible = false;
		this._Button74.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button74.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button74.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button74;
		location = new System.Drawing.Point(163, 399);
		button3.Location = location;
		this._Button74.Name = "Button74";
		System.Windows.Forms.Button button4 = this._Button74;
		size = new System.Drawing.Size(55, 19);
		button4.Size = size;
		this._Button74.TabIndex = 39;
		this._Button74.Text = "Elemento 74";
		this._Button74.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button74.UseVisualStyleBackColor = true;
		this._Button74.Visible = false;
		this._Button73.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button73.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button73.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button73;
		location = new System.Drawing.Point(108, 399);
		button5.Location = location;
		this._Button73.Name = "Button73";
		System.Windows.Forms.Button button6 = this._Button73;
		size = new System.Drawing.Size(55, 19);
		button6.Size = size;
		this._Button73.TabIndex = 38;
		this._Button73.Text = "Elemento 73";
		this._Button73.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button73.UseVisualStyleBackColor = true;
		this._Button73.Visible = false;
		this._Button72.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button72.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button72.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button72;
		location = new System.Drawing.Point(54, 399);
		button7.Location = location;
		this._Button72.Name = "Button72";
		System.Windows.Forms.Button button8 = this._Button72;
		size = new System.Drawing.Size(55, 19);
		button8.Size = size;
		this._Button72.TabIndex = 37;
		this._Button72.Text = "Elemento 72";
		this._Button72.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button72.UseVisualStyleBackColor = true;
		this._Button72.Visible = false;
		this._Button71.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button71.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button71.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button71;
		location = new System.Drawing.Point(0, 399);
		button9.Location = location;
		this._Button71.Name = "Button71";
		System.Windows.Forms.Button button10 = this._Button71;
		size = new System.Drawing.Size(55, 19);
		button10.Size = size;
		this._Button71.TabIndex = 36;
		this._Button71.Text = "Elemento 71";
		this._Button71.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button71.UseVisualStyleBackColor = true;
		this._Button71.Visible = false;
		this._Button41.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._Button41.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button41.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button41;
		location = new System.Drawing.Point(166, 0);
		button11.Location = location;
		this._Button41.Name = "Button41";
		System.Windows.Forms.Button button12 = this._Button41;
		size = new System.Drawing.Size(55, 57);
		button12.Size = size;
		this._Button41.TabIndex = 35;
		this._Button41.Text = "Logo";
		this._Button41.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button41.UseVisualStyleBackColor = true;
		this._Button41.Visible = false;
		this._Button70.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button70.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button70;
		location = new System.Drawing.Point(53, 155);
		button13.Location = location;
		this._Button70.Name = "Button70";
		System.Windows.Forms.Button button14 = this._Button70;
		size = new System.Drawing.Size(55, 19);
		button14.Size = size;
		this._Button70.TabIndex = 34;
		this._Button70.Text = "Elemento 10";
		this._Button70.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button70.UseVisualStyleBackColor = true;
		this._Button70.Visible = false;
		this._Button61.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button61.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button61;
		location = new System.Drawing.Point(53, -1);
		button15.Location = location;
		this._Button61.Name = "Button61";
		System.Windows.Forms.Button button16 = this._Button61;
		size = new System.Drawing.Size(55, 19);
		button16.Size = size;
		this._Button61.TabIndex = 33;
		this._Button61.Text = "Elemento 1";
		this._Button61.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button61.UseVisualStyleBackColor = true;
		this._Button61.Visible = false;
		this._Button62.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button62.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button62;
		location = new System.Drawing.Point(53, 15);
		button17.Location = location;
		this._Button62.Name = "Button62";
		System.Windows.Forms.Button button18 = this._Button62;
		size = new System.Drawing.Size(55, 19);
		button18.Size = size;
		this._Button62.TabIndex = 32;
		this._Button62.Text = "Elemento 2";
		this._Button62.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button62.UseVisualStyleBackColor = true;
		this._Button62.Visible = false;
		this._Button63.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button63.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button63;
		location = new System.Drawing.Point(53, 32);
		button19.Location = location;
		this._Button63.Name = "Button63";
		System.Windows.Forms.Button button20 = this._Button63;
		size = new System.Drawing.Size(55, 19);
		button20.Size = size;
		this._Button63.TabIndex = 31;
		this._Button63.Text = "Elemento 3";
		this._Button63.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button63.UseVisualStyleBackColor = true;
		this._Button63.Visible = false;
		this._Button64.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button64.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button64;
		location = new System.Drawing.Point(53, 50);
		button21.Location = location;
		this._Button64.Name = "Button64";
		System.Windows.Forms.Button button22 = this._Button64;
		size = new System.Drawing.Size(55, 19);
		button22.Size = size;
		this._Button64.TabIndex = 30;
		this._Button64.Text = "Elemento 4";
		this._Button64.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button64.UseVisualStyleBackColor = true;
		this._Button64.Visible = false;
		this._Button65.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button65.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button65;
		location = new System.Drawing.Point(53, 65);
		button23.Location = location;
		this._Button65.Name = "Button65";
		System.Windows.Forms.Button button24 = this._Button65;
		size = new System.Drawing.Size(55, 19);
		button24.Size = size;
		this._Button65.TabIndex = 29;
		this._Button65.Text = "Elemento 5";
		this._Button65.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button65.UseVisualStyleBackColor = true;
		this._Button65.Visible = false;
		this._Button66.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button66.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this._Button66;
		location = new System.Drawing.Point(53, 83);
		button25.Location = location;
		this._Button66.Name = "Button66";
		System.Windows.Forms.Button button26 = this._Button66;
		size = new System.Drawing.Size(55, 19);
		button26.Size = size;
		this._Button66.TabIndex = 28;
		this._Button66.Text = "Elemento 6";
		this._Button66.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button66.UseVisualStyleBackColor = true;
		this._Button66.Visible = false;
		this._Button68.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button68.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this._Button68;
		location = new System.Drawing.Point(53, 119);
		button27.Location = location;
		this._Button68.Name = "Button68";
		System.Windows.Forms.Button button28 = this._Button68;
		size = new System.Drawing.Size(55, 19);
		button28.Size = size;
		this._Button68.TabIndex = 26;
		this._Button68.Text = "Elemento 8";
		this._Button68.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button68.UseVisualStyleBackColor = true;
		this._Button68.Visible = false;
		this._Button67.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button67.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button67;
		location = new System.Drawing.Point(53, 101);
		button29.Location = location;
		this._Button67.Name = "Button67";
		System.Windows.Forms.Button button30 = this._Button67;
		size = new System.Drawing.Size(55, 19);
		button30.Size = size;
		this._Button67.TabIndex = 27;
		this._Button67.Text = "Elemento 7";
		this._Button67.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button67.UseVisualStyleBackColor = true;
		this._Button67.Visible = false;
		this._Button69.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button69.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button69.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button69;
		location = new System.Drawing.Point(54, 210);
		button31.Location = location;
		this._Button69.Name = "Button69";
		System.Windows.Forms.Button button32 = this._Button69;
		size = new System.Drawing.Size(55, 19);
		button32.Size = size;
		this._Button69.TabIndex = 25;
		this._Button69.Text = "Elemento 9";
		this._Button69.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button69.UseVisualStyleBackColor = true;
		this._Button69.Visible = false;
		this._Button60.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button60.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button60;
		location = new System.Drawing.Point(0, 155);
		button33.Location = location;
		this._Button60.Name = "Button60";
		System.Windows.Forms.Button button34 = this._Button60;
		size = new System.Drawing.Size(55, 19);
		button34.Size = size;
		this._Button60.TabIndex = 24;
		this._Button60.Text = "Elemento 20";
		this._Button60.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button60.UseVisualStyleBackColor = true;
		this._Button60.Visible = false;
		this._Button50.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button50.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this._Button50;
		location = new System.Drawing.Point(111, 155);
		button35.Location = location;
		this._Button50.Name = "Button50";
		System.Windows.Forms.Button button36 = this._Button50;
		size = new System.Drawing.Size(55, 19);
		button36.Size = size;
		this._Button50.TabIndex = 23;
		this._Button50.Text = "Elemento 10";
		this._Button50.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button50.UseVisualStyleBackColor = true;
		this._Button50.Visible = false;
		this._Button42.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button42.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button42;
		location = new System.Drawing.Point(111, 15);
		button37.Location = location;
		this._Button42.Name = "Button42";
		System.Windows.Forms.Button button38 = this._Button42;
		size = new System.Drawing.Size(55, 19);
		button38.Size = size;
		this._Button42.TabIndex = 21;
		this._Button42.Text = "Elemento 2";
		this._Button42.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button42.UseVisualStyleBackColor = true;
		this._Button42.Visible = false;
		this._Button43.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button43.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button43;
		location = new System.Drawing.Point(111, 32);
		button39.Location = location;
		this._Button43.Name = "Button43";
		System.Windows.Forms.Button button40 = this._Button43;
		size = new System.Drawing.Size(55, 19);
		button40.Size = size;
		this._Button43.TabIndex = 20;
		this._Button43.Text = "Elemento 3";
		this._Button43.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button43.UseVisualStyleBackColor = true;
		this._Button43.Visible = false;
		this._Button44.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button44.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this._Button44;
		location = new System.Drawing.Point(111, 50);
		button41.Location = location;
		this._Button44.Name = "Button44";
		System.Windows.Forms.Button button42 = this._Button44;
		size = new System.Drawing.Size(55, 19);
		button42.Size = size;
		this._Button44.TabIndex = 19;
		this._Button44.Text = "Elemento 4";
		this._Button44.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button44.UseVisualStyleBackColor = true;
		this._Button44.Visible = false;
		this._Button45.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button45.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this._Button45;
		location = new System.Drawing.Point(111, 65);
		button43.Location = location;
		this._Button45.Name = "Button45";
		System.Windows.Forms.Button button44 = this._Button45;
		size = new System.Drawing.Size(55, 19);
		button44.Size = size;
		this._Button45.TabIndex = 18;
		this._Button45.Text = "Elemento 5";
		this._Button45.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button45.UseVisualStyleBackColor = true;
		this._Button45.Visible = false;
		this._Button46.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button46.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this._Button46;
		location = new System.Drawing.Point(111, 83);
		button45.Location = location;
		this._Button46.Name = "Button46";
		System.Windows.Forms.Button button46 = this._Button46;
		size = new System.Drawing.Size(55, 19);
		button46.Size = size;
		this._Button46.TabIndex = 17;
		this._Button46.Text = "Elemento 6";
		this._Button46.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button46.UseVisualStyleBackColor = true;
		this._Button46.Visible = false;
		this._Button47.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button47.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this._Button47;
		location = new System.Drawing.Point(111, 119);
		button47.Location = location;
		this._Button47.Name = "Button47";
		System.Windows.Forms.Button button48 = this._Button47;
		size = new System.Drawing.Size(55, 19);
		button48.Size = size;
		this._Button47.TabIndex = 15;
		this._Button47.Text = "Elemento 8";
		this._Button47.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button47.UseVisualStyleBackColor = true;
		this._Button47.Visible = false;
		this._Button48.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button48.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button48;
		location = new System.Drawing.Point(111, 101);
		button49.Location = location;
		this._Button48.Name = "Button48";
		System.Windows.Forms.Button button50 = this._Button48;
		size = new System.Drawing.Size(55, 19);
		button50.Size = size;
		this._Button48.TabIndex = 16;
		this._Button48.Text = "Elemento 7";
		this._Button48.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button48.UseVisualStyleBackColor = true;
		this._Button48.Visible = false;
		this._Button49.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button49.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button49.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this._Button49;
		location = new System.Drawing.Point(112, 210);
		button51.Location = location;
		this._Button49.Name = "Button49";
		System.Windows.Forms.Button button52 = this._Button49;
		size = new System.Drawing.Size(55, 19);
		button52.Size = size;
		this._Button49.TabIndex = 14;
		this._Button49.Text = "Elemento 9";
		this._Button49.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button49.UseVisualStyleBackColor = true;
		this._Button49.Visible = false;
		this._Button59.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button59.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this._Button59;
		location = new System.Drawing.Point(0, 137);
		button53.Location = location;
		this._Button59.Name = "Button59";
		System.Windows.Forms.Button button54 = this._Button59;
		size = new System.Drawing.Size(55, 19);
		button54.Size = size;
		this._Button59.TabIndex = 13;
		this._Button59.Text = "Elemento 19";
		this._Button59.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button59.UseVisualStyleBackColor = true;
		this._Button59.Visible = false;
		this._Button58.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button58.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this._Button58;
		location = new System.Drawing.Point(0, 119);
		button55.Location = location;
		this._Button58.Name = "Button58";
		System.Windows.Forms.Button button56 = this._Button58;
		size = new System.Drawing.Size(55, 19);
		button56.Size = size;
		this._Button58.TabIndex = 12;
		this._Button58.Text = "Elemento 18";
		this._Button58.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button58.UseVisualStyleBackColor = true;
		this._Button58.Visible = false;
		this._Button57.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button57.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this._Button57;
		location = new System.Drawing.Point(0, 101);
		button57.Location = location;
		this._Button57.Name = "Button57";
		System.Windows.Forms.Button button58 = this._Button57;
		size = new System.Drawing.Size(55, 19);
		button58.Size = size;
		this._Button57.TabIndex = 11;
		this._Button57.Text = "Elemento 17";
		this._Button57.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button57.UseVisualStyleBackColor = true;
		this._Button57.Visible = false;
		this._Button56.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button56.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this._Button56;
		location = new System.Drawing.Point(0, 83);
		button59.Location = location;
		this._Button56.Name = "Button56";
		System.Windows.Forms.Button button60 = this._Button56;
		size = new System.Drawing.Size(55, 19);
		button60.Size = size;
		this._Button56.TabIndex = 10;
		this._Button56.Text = "Elemento 16";
		this._Button56.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button56.UseVisualStyleBackColor = true;
		this._Button56.Visible = false;
		this._Button55.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button55.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this._Button55;
		location = new System.Drawing.Point(0, 65);
		button61.Location = location;
		this._Button55.Name = "Button55";
		System.Windows.Forms.Button button62 = this._Button55;
		size = new System.Drawing.Size(55, 19);
		button62.Size = size;
		this._Button55.TabIndex = 9;
		this._Button55.Text = "Elemento 15";
		this._Button55.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button55.UseVisualStyleBackColor = true;
		this._Button55.Visible = false;
		this._Button54.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button54.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this._Button54;
		location = new System.Drawing.Point(0, 49);
		button63.Location = location;
		this._Button54.Name = "Button54";
		System.Windows.Forms.Button button64 = this._Button54;
		size = new System.Drawing.Size(55, 19);
		button64.Size = size;
		this._Button54.TabIndex = 8;
		this._Button54.Text = "Elemento 14";
		this._Button54.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button54.UseVisualStyleBackColor = true;
		this._Button54.Visible = false;
		this._Button52.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button52.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this._Button52;
		location = new System.Drawing.Point(0, 15);
		button65.Location = location;
		this._Button52.Name = "Button52";
		System.Windows.Forms.Button button66 = this._Button52;
		size = new System.Drawing.Size(55, 19);
		button66.Size = size;
		this._Button52.TabIndex = 7;
		this._Button52.Text = "Elemento 12";
		this._Button52.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button52.UseVisualStyleBackColor = true;
		this._Button52.Visible = false;
		this._Button53.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button53.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this._Button53;
		location = new System.Drawing.Point(0, 32);
		button67.Location = location;
		this._Button53.Name = "Button53";
		System.Windows.Forms.Button button68 = this._Button53;
		size = new System.Drawing.Size(55, 19);
		button68.Size = size;
		this._Button53.TabIndex = 7;
		this._Button53.Text = "Elemento 13";
		this._Button53.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button53.UseVisualStyleBackColor = true;
		this._Button53.Visible = false;
		this._Button51.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button51.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button51.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button69 = this._Button51;
		location = new System.Drawing.Point(1, 59);
		button69.Location = location;
		this._Button51.Name = "Button51";
		System.Windows.Forms.Button button70 = this._Button51;
		size = new System.Drawing.Size(55, 19);
		button70.Size = size;
		this._Button51.TabIndex = 6;
		this._Button51.Text = "Elemento 11";
		this._Button51.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button51.UseVisualStyleBackColor = true;
		this._Button51.Visible = false;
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
		this.MSPrincipal.TabIndex = 118;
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
		this._TSMIRecibos.Enabled = false;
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
		this._BMenuP.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 221;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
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
		this.STSPrincipal.TabIndex = 222;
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
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.GBFormato.BackColor = System.Drawing.Color.Transparent;
		this.GBFormato.Controls.Add(this._BSelec);
		this.GBFormato.Controls.Add(this.Label77);
		this.GBFormato.Controls.Add(this.CBFormato);
		System.Windows.Forms.GroupBox gBFormato = this.GBFormato;
		location = new System.Drawing.Point(377, 40);
		gBFormato.Location = location;
		this.GBFormato.Name = "GBFormato";
		System.Windows.Forms.GroupBox gBFormato2 = this.GBFormato;
		size = new System.Drawing.Size(223, 46);
		gBFormato2.Size = size;
		this.GBFormato.TabIndex = 223;
		this.GBFormato.TabStop = false;
		System.Windows.Forms.Button bSelec = this._BSelec;
		location = new System.Drawing.Point(125, 15);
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
		location = new System.Drawing.Point(8, 18);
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
		this.CBFormato.Items.AddRange(new object[2] { "0", "1" });
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(67, 15);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(51, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 116;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GBFormato);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.GroupBox1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Menu58_FormatoComprobantes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Formato Comprobantes";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.PHojaR.ResumeLayout(false);
		this.PHojaR.PerformLayout();
		this.GBC.ResumeLayout(false);
		this.GBC.PerformLayout();
		this.PHojaL.ResumeLayout(false);
		this.PHojaL.PerformLayout();
		this.PHojaI.ResumeLayout(false);
		this.PHojaI.PerformLayout();
		this.PHojaB.ResumeLayout(false);
		this.PHojaB.PerformLayout();
		this._PanelHoja.ResumeLayout(false);
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GBFormato.ResumeLayout(false);
		this.GBFormato.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ParametrizacionForRec_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Formatos de Recibos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Formatos de Recibos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		conjunto = 0;
		CBFormato.Text = "0";
		OcultarElementos();
		CHNoVisiblesH.Checked = true;
		LeerMaximos();
		LeerComponentes("C");
		LeerComponentes("R");
		if (Operators.CompareString(Strings.Mid(perfil, 48, 1), "1", TextCompare: false) == 0)
		{
			BModificarH.Enabled = true;
		}
		else
		{
			BModificarH.Enabled = false;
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
				if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
				{
					TSMIListados.Enabled = true;
				}
				else
				{
					TSMIListados.Enabled = false;
				}
				TSMIRecibos.Enabled = false;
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
				string[] array = oleDbDataReader["recibo1"].ToString().Split('|');
				TB0.Text = array[0];
				TB1.Text = array[1];
				if (Information.UBound(array) > 1)
				{
					TB2.Text = array[2];
					TB3.Text = array[3];
				}
				else
				{
					TB2.Text = array[0];
					TB3.Text = array[1];
				}
				if (conjunto == 0)
				{
					TBHTH.Text = TB0.Text;
					TBPos2C.Text = TB1.Text;
				}
				else
				{
					TBHTH.Text = TB2.Text;
					TBPos2C.Text = TB3.Text;
				}
			}
		}
	}

	private void LeerComponentes(string seccion)
	{
		if (Operators.CompareString(seccion, "C", TextCompare: false) == 0)
		{
			CBOrigenH.Items.Clear();
			CBOrigenHD.Items.Clear();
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
						CBOrigenH.Items.Add(oleDbDataReader["nombre"].ToString());
					}
					if (Conversions.ToInteger(oleDbDataReader["listado"]) == 11)
					{
						CBOrigenHD.Items.Add(oleDbDataReader["nombre"].ToString());
					}
					if (Conversions.ToInteger(oleDbDataReader["listado"]) == 12)
					{
						CBOrigenHD.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
				return;
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosinfL WHERE conjunto= " + Conversions.ToString(conjunto) + " AND seccion= '" + seccion + "' ORDER BY elemento", oleDbConnection2);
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
					if (Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0)
					{
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						iubicacion[elemento] = oleDbDataReader2["ubicacion"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itamano[elemento] = Conversions.ToByte(text);
						}
					}
					if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
					{
						inombre[elemento] = oleDbDataReader2["nombre"].ToString();
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itipo[elemento] = Strings.Mid(text, 1, 10).Trim();
							ifuente[elemento] = Strings.Mid(text, 11, 10).Trim();
							if (Versioned.IsNumeric(Strings.Mid(text, 21, 2)))
							{
								itamano[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 21, 2));
							}
							if (Versioned.IsNumeric(Strings.Mid(text, 23, 1)))
							{
								icentrado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							}
							if (Versioned.IsNumeric(Strings.Mid(text, 24, 1)))
							{
								isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 24, 1));
							}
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
							if (Versioned.IsNumeric(Strings.Mid(text, 21, 2)))
							{
								itamano[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 21, 2));
							}
							if (Versioned.IsNumeric(Strings.Mid(text, 23, 1)))
							{
								isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							}
							itipoc[elemento] = Strings.Mid(text, 25, 10).Trim();
							ifuentec[elemento] = Strings.Mid(text, 35, 10).Trim();
							if (Versioned.IsNumeric(Strings.Mid(text, 45, 2)))
							{
								itamanoc[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 45, 2));
							}
							if (Versioned.IsNumeric(Strings.Mid(text, 47, 1)))
							{
								isubrayadoc[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 47, 1));
							}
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
						ilineas[elemento] = Conversions.ToInteger(oleDbDataReader2["lineas"].ToString());
					}
					if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0 && Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						if (Versioned.IsNumeric(Strings.Mid(text, 1, 3)))
						{
							iancho[elemento] = Conversions.ToInteger(Strings.Mid(text, 1, 3));
						}
						if (Versioned.IsNumeric(Strings.Mid(text, 4, 3)))
						{
							igrosor[elemento] = Strings.Mid(text, 4, 3);
						}
						if (Operators.CompareString(Strings.Mid(text, 7, 1), "P", TextCompare: false) == 0)
						{
							itipoc[elemento] = "Punteada";
						}
						else
						{
							itipoc[elemento] = "Continua";
						}
					}
					bool flag2 = true;
					if ((Operators.CompareString(seccion, "H", TextCompare: false) == 0) & !CHNoVisiblesH.Checked & (ivisible[elemento] == 0))
					{
						flag2 = false;
					}
					if (flag2)
					{
						if (Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0)
						{
							MostrarElementoI(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "img", iubicacion[elemento]);
						}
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
			case 42:
			{
				Button42.Visible = true;
				Button button4 = Button42;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button42.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button42.Text = nombre;
				}
				break;
			}
			case 43:
			{
				Button43.Visible = true;
				Button button20 = Button43;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button43.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button43.Text = nombre;
				}
				break;
			}
			case 44:
			{
				Button44.Visible = true;
				Button button28 = Button44;
				Point location = new Point(num, num2);
				button28.Location = location;
				Button44.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button44.Text = nombre;
				}
				break;
			}
			case 45:
			{
				Button45.Visible = true;
				Button button12 = Button45;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button45.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button45.Text = nombre;
				}
				break;
			}
			case 46:
			{
				Button46.Visible = true;
				Button button32 = Button46;
				Point location = new Point(num, num2);
				button32.Location = location;
				Button46.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button46.Text = nombre;
				}
				break;
			}
			case 47:
			{
				Button47.Visible = true;
				Button button24 = Button47;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button47.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button47.Text = nombre;
				}
				break;
			}
			case 48:
			{
				Button48.Visible = true;
				Button button16 = Button48;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button48.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button48.Text = nombre;
				}
				break;
			}
			case 49:
			{
				Button49.Visible = true;
				Button button8 = Button49;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button49.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button49.Text = nombre;
				}
				break;
			}
			case 50:
			{
				Button50.Visible = true;
				Button button34 = Button50;
				Point location = new Point(num, num2);
				button34.Location = location;
				Button50.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button50.Text = nombre;
				}
				break;
			}
			case 51:
			{
				Button51.Visible = true;
				Button button30 = Button51;
				Point location = new Point(num, num2);
				button30.Location = location;
				Button51.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button51.Text = nombre;
				}
				break;
			}
			case 52:
			{
				Button52.Visible = true;
				Button button26 = Button52;
				Point location = new Point(num, num2);
				button26.Location = location;
				Button52.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button52.Text = nombre;
				}
				break;
			}
			case 53:
			{
				Button53.Visible = true;
				Button button22 = Button53;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button53.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button53.Text = nombre;
				}
				break;
			}
			case 54:
			{
				Button54.Visible = true;
				Button button18 = Button54;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button54.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button54.Text = nombre;
				}
				break;
			}
			case 55:
			{
				Button55.Visible = true;
				Button button14 = Button55;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button55.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button55.Text = nombre;
				}
				break;
			}
			case 56:
			{
				Button56.Visible = true;
				Button button10 = Button56;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button56.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button56.Text = nombre;
				}
				break;
			}
			case 57:
			{
				Button57.Visible = true;
				Button button6 = Button57;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button57.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button57.Text = nombre;
				}
				break;
			}
			case 58:
			{
				Button58.Visible = true;
				Button button2 = Button58;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button58.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button58.Text = nombre;
				}
				break;
			}
			case 59:
			{
				Button59.Visible = true;
				Button button33 = Button59;
				Point location = new Point(num, num2);
				button33.Location = location;
				Button59.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button59.Text = nombre;
				}
				break;
			}
			case 60:
			{
				Button60.Visible = true;
				Button button31 = Button60;
				Point location = new Point(num, num2);
				button31.Location = location;
				Button60.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button60.Text = nombre;
				}
				break;
			}
			case 61:
			{
				Button61.Visible = true;
				Button button29 = Button61;
				Point location = new Point(num, num2);
				button29.Location = location;
				Button61.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button61.Text = nombre;
				}
				break;
			}
			case 62:
			{
				Button62.Visible = true;
				Button button27 = Button62;
				Point location = new Point(num, num2);
				button27.Location = location;
				Button62.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button62.Text = nombre;
				}
				break;
			}
			case 63:
			{
				Button63.Visible = true;
				Button button25 = Button63;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button63.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button63.Text = nombre;
				}
				break;
			}
			case 64:
			{
				Button64.Visible = true;
				Button button23 = Button64;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button64.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button64.Text = nombre;
				}
				break;
			}
			case 65:
			{
				Button65.Visible = true;
				Button button21 = Button65;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button65.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button65.Text = nombre;
				}
				break;
			}
			case 66:
			{
				Button66.Visible = true;
				Button button19 = Button66;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button66.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button66.Text = nombre;
				}
				break;
			}
			case 67:
			{
				Button67.Visible = true;
				Button button17 = Button67;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button67.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button67.Text = nombre;
				}
				break;
			}
			case 68:
			{
				Button68.Visible = true;
				Button button15 = Button68;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button68.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button68.Text = nombre;
				}
				break;
			}
			case 69:
			{
				Button69.Visible = true;
				Button button13 = Button69;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button69.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button69.Text = nombre;
				}
				break;
			}
			case 70:
			{
				Button70.Visible = true;
				Button button11 = Button70;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button70.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button70.Text = nombre;
				}
				break;
			}
			case 71:
			{
				Button71.Visible = true;
				Button button9 = Button71;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button71.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button71.Text = nombre;
				}
				break;
			}
			case 72:
			{
				Button72.Visible = true;
				Button button7 = Button72;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button72.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button72.Text = nombre;
				}
				break;
			}
			case 73:
			{
				Button73.Visible = true;
				Button button5 = Button73;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button73.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button73.Text = nombre;
				}
				break;
			}
			case 74:
			{
				Button74.Visible = true;
				Button button3 = Button74;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button74.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button74.Text = nombre;
				}
				break;
			}
			case 75:
			{
				Button75.Visible = true;
				Button button = Button75;
				Point location = new Point(num, num2);
				button.Location = location;
				Button75.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button75.Text = nombre;
				}
				break;
			}
			}
		}
	}

	private void MostrarElementoI(int item, byte corX, byte corY, string nombre, string ub)
	{
		checked
		{
			int num = (corX - 1) * 55;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			Button41.Visible = true;
			Button button = Button41;
			Point location = new Point(num, num2);
			button.Location = location;
			Button41.BackColor = backColor;
			if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
			{
				Button41.Text = nombre;
			}
			MostrarImagen(41, ub);
		}
	}

	public void OcultarElementos()
	{
		Button41.Visible = false;
		Button42.Visible = false;
		Button43.Visible = false;
		Button44.Visible = false;
		Button45.Visible = false;
		Button46.Visible = false;
		Button47.Visible = false;
		Button48.Visible = false;
		Button49.Visible = false;
		Button50.Visible = false;
		Button51.Visible = false;
		Button52.Visible = false;
		Button53.Visible = false;
		Button54.Visible = false;
		Button55.Visible = false;
		Button56.Visible = false;
		Button57.Visible = false;
		Button58.Visible = false;
		Button59.Visible = false;
		Button60.Visible = false;
		Button61.Visible = false;
		Button62.Visible = false;
		Button63.Visible = false;
		Button64.Visible = false;
		Button65.Visible = false;
		Button66.Visible = false;
		Button67.Visible = false;
		Button68.Visible = false;
		Button69.Visible = false;
		Button70.Visible = false;
		Button71.Visible = false;
		Button72.Visible = false;
		Button73.Visible = false;
		Button74.Visible = false;
		Button75.Visible = false;
	}

	private void OcultarElemento(int item)
	{
		switch (item)
		{
		case 41:
			Button41.Visible = false;
			break;
		case 42:
			Button42.Visible = false;
			break;
		case 43:
			Button43.Visible = false;
			break;
		case 44:
			Button44.Visible = false;
			break;
		case 45:
			Button45.Visible = false;
			break;
		case 46:
			Button46.Visible = false;
			break;
		case 47:
			Button47.Visible = false;
			break;
		case 48:
			Button48.Visible = false;
			break;
		case 49:
			Button49.Visible = false;
			break;
		case 50:
			Button50.Visible = false;
			break;
		case 51:
			Button51.Visible = false;
			break;
		case 52:
			Button52.Visible = false;
			break;
		case 53:
			Button53.Visible = false;
			break;
		case 54:
			Button54.Visible = false;
			break;
		case 55:
			Button55.Visible = false;
			break;
		case 56:
			Button56.Visible = false;
			break;
		case 57:
			Button57.Visible = false;
			break;
		case 58:
			Button58.Visible = false;
			break;
		case 59:
			Button59.Visible = false;
			break;
		case 60:
			Button60.Visible = false;
			break;
		case 61:
			Button61.Visible = false;
			break;
		case 62:
			Button62.Visible = false;
			break;
		case 63:
			Button63.Visible = false;
			break;
		case 64:
			Button64.Visible = false;
			break;
		case 65:
			Button65.Visible = false;
			break;
		case 66:
			Button66.Visible = false;
			break;
		case 67:
			Button67.Visible = false;
			break;
		case 68:
			Button68.Visible = false;
			break;
		case 69:
			Button69.Visible = false;
			break;
		case 70:
			Button70.Visible = false;
			break;
		case 71:
			Button71.Visible = false;
			break;
		case 72:
			Button72.Visible = false;
			break;
		case 73:
			Button73.Visible = false;
			break;
		case 74:
			Button74.Visible = false;
			break;
		case 75:
			Button75.Visible = false;
			break;
		}
	}

	private void LeerComponenteB(int ele)
	{
		LPropiedadesH.Text = "Propiedades de Elemento " + ele;
		Panel pHojaB = PHojaB;
		Point location = new Point(594, 42);
		pHojaB.Location = location;
		PHojaB.Visible = true;
		PHojaR.Visible = false;
		PHojaI.Visible = false;
		PHojaL.Visible = false;
		TBXBHoja.Text = Strings.Format(iposicionx[ele], "00");
		TBYBHoja.Text = Strings.Format(iposiciony[ele], "00");
		CBXBHoja.Text = Conversions.ToString(iajustex[ele]);
		CBYBHoja.Text = Conversions.ToString(iajustey[ele]);
		TBContenidoBHoja.Text = icontenido[ele];
		CBFuenteBHoja.Text = ifuente[ele];
		CBTipoBHoja.Text = itipo[ele];
		CBTamanoBHoja.Text = Conversions.ToString(itamano[ele]);
		if (icentrado[ele] == 0)
		{
			CHCentradoBHoja.Checked = false;
		}
		else
		{
			CHCentradoBHoja.Checked = true;
		}
		if (isubrayado[ele] == 0)
		{
			CHSubrayadoBHoja.Checked = false;
		}
		else
		{
			CHSubrayadoBHoja.Checked = true;
		}
		if (ivisible[ele] == 0)
		{
			CHVisibleBHoja.Checked = false;
		}
		else
		{
			CHVisibleBHoja.Checked = true;
		}
	}

	private void LeerComponenteR(int ele)
	{
		if ((ele >= 66) & (ele <= 70))
		{
			CBOrigenH.Visible = false;
			CBOrigenHD.Visible = true;
			LMaxL.Visible = true;
			TBMaxL.Visible = true;
		}
		else
		{
			CBOrigenH.Visible = true;
			CBOrigenHD.Visible = false;
			LMaxL.Visible = false;
			TBMaxL.Visible = false;
		}
		LPropiedadesH.Text = "Propiedades de Elemento " + ele;
		Panel pHojaR = PHojaR;
		Point location = new Point(594, 42);
		pHojaR.Location = location;
		PHojaB.Visible = false;
		PHojaR.Visible = true;
		PHojaI.Visible = false;
		PHojaL.Visible = false;
		TBXRHoja.Text = Strings.Format(iposicionx[ele], "00");
		TBYRHoja.Text = Strings.Format(iposiciony[ele], "00");
		CBXRHoja.Text = Conversions.ToString(iajustex[ele]);
		CBYRHoja.Text = Conversions.ToString(iajustey[ele]);
		if (CBOrigenH.Visible)
		{
			CBOrigenH.Text = NombreDe(iubicacion[ele]);
		}
		if (CBOrigenHD.Visible)
		{
			CBOrigenHD.Text = NombreDe(iubicacion[ele]);
		}
		TBContenidoRHoja.Text = icontenido[ele];
		CBFuenteRHojaA.Text = ifuente[ele];
		CBTipoRHojaA.Text = itipo[ele];
		CBTamanoRHojaA.Text = Conversions.ToString(itamano[ele]);
		CBFuenteRHojaB.Text = ifuentec[ele];
		CBTipoRHojaB.Text = itipoc[ele];
		CBTamanoRHojaB.Text = Conversions.ToString(itamanoc[ele]);
		if (isubrayado[ele] == 0)
		{
			CHSubrayadoRHojaA.Checked = false;
		}
		else
		{
			CHSubrayadoRHojaA.Checked = true;
		}
		if (isubrayadoc[ele] == 0)
		{
			CHSubrayadoRHojaB.Checked = false;
		}
		else
		{
			CHSubrayadoRHojaB.Checked = true;
		}
		if (ivisible[ele] == 0)
		{
			CHVisibleRHojaA.Checked = false;
			CHVisibleRHojaB.Checked = false;
		}
		if (ivisible[ele] == 1)
		{
			CHVisibleRHojaA.Checked = true;
			CHVisibleRHojaB.Checked = false;
		}
		if (ivisible[ele] == 2)
		{
			CHVisibleRHojaA.Checked = false;
			CHVisibleRHojaB.Checked = true;
		}
		if (ivisible[ele] == 3)
		{
			CHVisibleRHojaA.Checked = true;
			CHVisibleRHojaB.Checked = true;
		}
		CBSepH.Text = Conversions.ToString(isepx[ele]);
		if (Operators.CompareString(iposicionc[ele], "V", TextCompare: false) == 0)
		{
			CBUbicacionH.Text = "Abajo";
		}
		else
		{
			CBUbicacionH.Text = "Al lado";
		}
		TBMaxL.Text = Conversions.ToString(ilineas[ele]);
	}

	private void LeerComponenteI(int ele)
	{
		if (ele == -1)
		{
			LPropiedadesH.Text = "Propiedades";
		}
		LPropiedadesH.Text = "Propiedades de Elemento " + ele;
		Panel pHojaI = PHojaI;
		Point location = new Point(594, 42);
		pHojaI.Location = location;
		PHojaB.Visible = false;
		PHojaR.Visible = false;
		PHojaI.Visible = true;
		PHojaL.Visible = false;
		TBXI.Text = Strings.Format(iposicionx[ele], "00");
		TBYI.Text = Strings.Format(iposiciony[ele], "00");
		CBXI.Text = Conversions.ToString(iajustex[ele]);
		CBYI.Text = Conversions.ToString(iajustey[ele]);
		TBNombreI.Text = icontenido[ele];
		TBUbicacionI.Text = iubicacion[ele];
		CBTamI.Text = Conversions.ToString(itamano[ele]);
		if (ivisible[ele] == 0)
		{
			CHVisibleI.Checked = false;
		}
		else
		{
			CHVisibleI.Checked = true;
		}
	}

	private void LeerComponenteL(int ele)
	{
		if (ele == -1)
		{
			LPropiedadesH.Text = "Propiedades";
		}
		LPropiedadesH.Text = "Propiedades de Elemento " + ele;
		Panel pHojaL = PHojaL;
		Point location = new Point(594, 42);
		pHojaL.Location = location;
		PHojaB.Visible = false;
		PHojaR.Visible = false;
		PHojaI.Visible = false;
		PHojaL.Visible = true;
		TBXL.Text = Strings.Format(iposicionx[ele], "00");
		TBYL.Text = Strings.Format(iposiciony[ele], "00");
		CBXL.Text = Conversions.ToString(iajustex[ele]);
		CBYL.Text = Conversions.ToString(iajustey[ele]);
		TBAnchoL.Text = Conversions.ToString(iancho[ele]);
		CBGrosorL.Text = igrosor[ele];
		CBEstilo.Text = itipoc[ele];
		if (ivisible[ele] == 0)
		{
			CHVisibleL.Checked = false;
		}
		else
		{
			CHVisibleL.Checked = true;
		}
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void PanelHoja_DragOver(object sender, DragEventArgs e)
	{
		int num = 40;
		int num2 = 155;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		checked
		{
			if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) == 0)
			{
				elemento = Conversions.ToInteger(Strings.Right(str, 2));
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
				if (num4 > 22)
				{
					num4 = 22;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
				iposicionx[elemento] = num3 + 1;
				iposiciony[elemento] = num4 + 1;
				if (Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0)
				{
					MostrarElementoI(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "", iubicacion[elemento]);
					LeerComponenteI(elemento);
				}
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
					LeerComponenteL(elemento);
				}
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
		if (elemento == 41)
		{
			LeerComponenteI(elemento);
		}
		else if ((elemento >= 56) & (elemento <= 65))
		{
			LeerComponenteB(elemento);
		}
		else if ((elemento >= 71) & (elemento <= 75))
		{
			LeerComponenteL(elemento);
		}
		else
		{
			LeerComponenteR(elemento);
		}
		if (!BModificarH.Visible)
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

	private void BModificarH_Click(object sender, EventArgs e)
	{
		PHojaB.Enabled = true;
		PHojaR.Enabled = true;
		PHojaI.Enabled = true;
		PHojaL.Enabled = true;
		GBC.Enabled = true;
		GBFormato.Enabled = false;
		CHNoVisiblesH.Visible = false;
		BModificarH.Visible = false;
		BAceptarH.Visible = true;
		BCancelarH.Visible = true;
	}

	private void BAceptarH_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(iubicacion[41], "#", TextCompare: false) == 0)
		{
			int correl = SgteCorrelativo("imagen");
			GuardarImagen(41, "recibo", correl);
			iubicacion[41] = "#" + correl;
			TBUbicacionI.Text = "#" + correl;
		}
		int num = 41;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text = "UPDATE elementosinfL SET ";
			text = text + "posicionx= " + Conversions.ToString(iposicionx[num]) + ", posiciony= " + Conversions.ToString(iposiciony[num]) + ", ajustex= " + Conversions.ToString(iajustex[num]) + ", ajustey= " + Conversions.ToString(iajustey[num]) + ", ";
			if (Operators.CompareString(itipoele[num], "I", TextCompare: false) == 0)
			{
				text = text + "formato= '" + Conversions.ToString(itamano[num]) + "', contenido= '" + icontenido[num] + "', ubicacion= '" + iubicacion[num] + "', ";
			}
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
			if (Operators.CompareString(itipoele[num], "D", TextCompare: false) == 0)
			{
				text = text + "lineas= " + Conversions.ToString(ilineas[num]) + ", ";
			}
			if (Operators.CompareString(itipoele[num], "L", TextCompare: false) == 0)
			{
				if (Operators.CompareString(igrosor[num], "", TextCompare: false) == 0)
				{
					igrosor[num] = "0.5";
				}
				string text2 = iancho[num].ToString("000") + igrosor[num];
				text2 = ((Operators.CompareString(itipoc[num], "Punteada", TextCompare: false) != 0) ? (text2 + "C") : (text2 + "P"));
				text = text + "formato= '" + text2 + "', ";
			}
			text = text + "habilitado= " + Conversions.ToString(ivisible[num]) + " WHERE conjunto= " + Conversions.ToString(conjunto) + " AND seccion= 'R' AND elemento= " + Conversions.ToString(num);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 75;
		}
		while (num2 <= num3);
		if (!Versioned.IsNumeric(TBHTH.Text))
		{
			TBHTH.Text = "50";
		}
		if (!Versioned.IsNumeric(TBPos2C.Text))
		{
			TBPos2C.Text = "0";
		}
		if (conjunto == 0)
		{
			TB0.Text = TBHTH.Text;
			TB1.Text = TBPos2C.Text;
		}
		else
		{
			TB2.Text = TBHTH.Text;
			TB3.Text = TBPos2C.Text;
		}
		string text3 = TB0.Text + "|" + TB1.Text + "|" + TB2.Text + "|" + TB3.Text;
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		oleDbConnection2.Open();
		OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE parametrosgloL SET recibo1= '" + text3 + "'", oleDbConnection2);
		object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		PHojaB.Enabled = false;
		PHojaR.Enabled = false;
		PHojaI.Enabled = false;
		PHojaL.Enabled = false;
		GBC.Enabled = false;
		GBFormato.Enabled = true;
		CHNoVisiblesH.Visible = true;
		BModificarH.Visible = true;
		BAceptarH.Visible = false;
		BCancelarH.Visible = false;
		LeerComponentes("R");
	}

	private void BCancelarH_Click(object sender, EventArgs e)
	{
		PHojaB.Enabled = false;
		PHojaR.Enabled = false;
		PHojaI.Enabled = false;
		PHojaL.Enabled = false;
		GBC.Enabled = false;
		GBFormato.Enabled = true;
		CHNoVisiblesH.Visible = true;
		BModificarH.Visible = true;
		BAceptarH.Visible = false;
		BCancelarH.Visible = false;
		LeerComponentes("R");
	}

	private void BRutaI_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JPG(*.jpg)|*.jpg|PNG(*.png)|*.png|GIF(*… *.Png, *.Gif, *.Tiff, *.Jpeg, *.Bmp)|*.Jpg; *.Png; *.Gif; *.Tiff; *.Jpeg; *.Bmp|Todos|*.*";
			string filter = openFileDialog.Filter;
			openFileDialog.Title = "Archivo de Imagen";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = openFileDialog.FileName;
				FileStream stream = new FileStream(text, FileMode.Open);
				Button41.Image = Image.FromStream(stream);
				TBUbicacionI.Text = "#";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al seleccionar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BSelec_Click(object sender, EventArgs e)
	{
		conjunto = Conversions.ToInteger(CBFormato.Text);
		OcultarElementos();
		CHNoVisiblesH.Checked = true;
		LeerMaximos();
		LeerComponentes("C");
		LeerComponentes("R");
	}

	private void TBContenidoBHoja_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoBHoja.Text;
	}

	private void TBContenidoRHoja_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoRHoja.Text;
	}

	private void CBOrigenH_SelectedIndexChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = NumeroDe(CBOrigenH.Text);
	}

	private void CBOrigenHD_SelectedIndexChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = NumeroDe(CBOrigenHD.Text);
	}

	private void CBXBHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXBHoja.Text);
	}

	private void CBXRHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXRHoja.Text);
	}

	private void CBYBHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYBHoja.Text);
	}

	private void CBYRHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYRHoja.Text);
	}

	private void CBFuenteBHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteBHoja.Text;
	}

	private void CBFuenteRHojaA_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteRHojaA.Text;
	}

	private void CBFuenteRHojaB_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuentec[elemento] = CBFuenteRHojaB.Text;
	}

	private void CBTipoBHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoBHoja.Text;
	}

	private void CBTipoRHojaA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoRHojaA.Text;
	}

	private void CBTipoRHojaB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipoc[elemento] = CBTipoRHojaB.Text;
	}

	private void CBEstilo_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipoc[elemento] = CBEstilo.Text;
	}

	private void CBTamanoBHoja_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToByte(CBTamanoBHoja.Text);
	}

	private void CBTamanoRHojaA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToByte(CBTamanoRHojaA.Text);
	}

	private void CBTamanoRHojaB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamanoc[elemento] = Conversions.ToByte(CBTamanoRHojaB.Text);
	}

	private void CBXI_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXI.Text);
	}

	private void CBYI_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYI.Text);
	}

	private void CBXL_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToByte(CBXL.Text);
	}

	private void CBYL_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToByte(CBYL.Text);
	}

	private void TBNombreI_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBNombreI.Text;
	}

	private void TBUbicacionI_TextChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = TBUbicacionI.Text;
	}

	private void CBTamI_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToByte(CBTamI.Text);
	}

	private void TBAnchoL_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAnchoL.Text))
		{
			iancho[elemento] = Conversions.ToInteger(TBAnchoL.Text);
		}
	}

	private void TBAnchoL_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void CBGrosorL_SelectedIndexChanged(object sender, EventArgs e)
	{
		igrosor[elemento] = CBGrosorL.Text;
	}

	private void CHCentradoBHoja_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCentradoBHoja.Checked)
		{
			icentrado[elemento] = 1;
		}
		else
		{
			icentrado[elemento] = 0;
		}
	}

	private void CHSubrayadoBHoja_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoBHoja.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoRHojaA_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoRHojaA.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoRHojaB_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoRHojaB.Checked)
		{
			isubrayadoc[elemento] = 1;
		}
		else
		{
			isubrayadoc[elemento] = 0;
		}
	}

	private void CBSepH_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBSepH.Text, "", TextCompare: false) == 0)
		{
			isepx[elemento] = 0;
		}
		else
		{
			isepx[elemento] = Conversions.ToByte(CBSepH.Text);
		}
	}

	private void CBUbicacionH_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBUbicacionH.Text, "Abajo", TextCompare: false) == 0)
		{
			iposicionc[elemento] = "V";
		}
		else
		{
			iposicionc[elemento] = "H";
		}
	}

	private void TBMaxL_TextChanged(object sender, EventArgs e)
	{
		ilineas[elemento] = Conversions.ToInteger(TBMaxL.Text);
	}

	private void CHVisibleBHoja_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleBHoja.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleRHojaA_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleRHojaA.Checked & !CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleRHojaA.Checked & !CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleRHojaA.Checked & CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleRHojaA.Checked & CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleRHojaB_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleRHojaA.Checked & !CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleRHojaA.Checked & !CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleRHojaA.Checked & CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleRHojaA.Checked & CHVisibleRHojaB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleI_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleI.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleL_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleL.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHNoVisiblesH_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes("R");
	}

	public void MostrarImagen(int ielemento, string ubicacion)
	{
		if (Versioned.IsNumeric(Strings.Mid(ubicacion, 2)))
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(ubicacion, 2))), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
					{
						byte[] buffer = (byte[])oleDbDataReader["imagen"];
						MemoryStream stream = new MemoryStream(buffer);
						if (ielemento == 41)
						{
							Button41.Image = Image.FromStream(stream);
						}
					}
					else if (ielemento == 41)
					{
						Button41.Image = null;
					}
				}
				else if (ielemento == 41)
				{
					Button41.Image = null;
				}
				return;
			}
		}
		if (ielemento == 41)
		{
			Button41.Image = null;
		}
	}

	public void MostrarImagen0(int ielemento)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM elementosinfL WHERE seccion= 'R' AND elemento=" + Conversions.ToString(ielemento), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
				{
					byte[] buffer = (byte[])oleDbDataReader["imagen"];
					MemoryStream stream = new MemoryStream(buffer);
					if (ielemento == 41)
					{
						Button41.Image = Image.FromStream(stream);
					}
				}
				else if (ielemento == 41)
				{
					Button41.Image = null;
				}
			}
			else if (ielemento == 41)
			{
				Button41.Image = null;
			}
		}
	}

	public void GuardarImagen(int ielemento, string descripcion, int correl)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT descripcion FROM imagenesL WHERE tipo= 'recibo'", oleDbConnection);
			string cmdText;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				cmdText = (oleDbDataReader.HasRows ? ("UPDATE imagenesL SET id= " + Conversions.ToString(correl) + " WHERE tipo= 'recibo'") : ("INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(correl) + ", 'recibo', 'recibo')"));
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
			oleDbCommand2.ExecuteNonQuery();
			MemoryStream memoryStream = new MemoryStream();
			if (ielemento == 41)
			{
				Button41.Image.Save(memoryStream, Button41.Image.RawFormat);
			}
			byte[] buffer = memoryStream.GetBuffer();
			cmdText = "UPDATE imagenesL SET imagen = ? WHERE id= " + Conversions.ToString(correl);
			oleDbCommand2.CommandText = cmdText;
			oleDbCommand2.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, buffer.Length)).Value = buffer;
			oleDbCommand2.ExecuteNonQuery();
			oleDbCommand2.Parameters.Clear();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Problemas al guardar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void GuardarImagen0(int ielemento)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			MemoryStream memoryStream = new MemoryStream();
			if (ielemento == 41)
			{
				Button41.Image.Save(memoryStream, Button41.Image.RawFormat);
			}
			byte[] buffer = memoryStream.GetBuffer();
			OleDbCommand oleDbCommand = new OleDbCommand("UPDATE elementosinfL SET imagen = ? WHERE seccion= 'R' AND elemento= " + Conversions.ToString(ielemento), oleDbConnection);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand2 = oleDbCommand;
			oleDbCommand2.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, buffer.Length)).Value = buffer;
			oleDbCommand2.ExecuteNonQuery();
			oleDbCommand2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Imagen no actualizada", "Problemas al guardar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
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
			return Conversions.ToString(0);
		}
	}

	public int SgteCorrelativo(string tipo)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'I'", oleDbConnection);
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
		string cmdText;
		if (num == 0)
		{
			num = 1;
			cmdText = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('I', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
		}
		else
		{
			cmdText = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'I'";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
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
