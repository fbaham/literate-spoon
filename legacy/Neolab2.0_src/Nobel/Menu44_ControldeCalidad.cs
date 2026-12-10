using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Nobel;

[DesignerGenerated]
public class Menu44_ControldeCalidad : Form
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

	[AccessedThroughProperty("BIngresar")]
	private System.Windows.Forms.Button _BIngresar;

	[AccessedThroughProperty("BCrear")]
	private System.Windows.Forms.Button _BCrear;

	[AccessedThroughProperty("BImprimir")]
	private System.Windows.Forms.Button _BImprimir;

	[AccessedThroughProperty("BPreparar")]
	private System.Windows.Forms.Button _BPreparar;

	[AccessedThroughProperty("GroupBox4")]
	private System.Windows.Forms.GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox6")]
	private System.Windows.Forms.GroupBox _GroupBox6;

	[AccessedThroughProperty("LSigma")]
	private System.Windows.Forms.Label _LSigma;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("TBVarR")]
	private System.Windows.Forms.TextBox _TBVarR;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("TBVarB")]
	private System.Windows.Forms.TextBox _TBVarB;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("TBVarA")]
	private System.Windows.Forms.TextBox _TBVarA;

	[AccessedThroughProperty("RBP")]
	private RadioButton _RBP;

	[AccessedThroughProperty("RBM")]
	private RadioButton _RBM;

	[AccessedThroughProperty("GroupBox5")]
	private System.Windows.Forms.GroupBox _GroupBox5;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("TBDM")]
	private System.Windows.Forms.TextBox _TBDM;

	[AccessedThroughProperty("TBXM")]
	private System.Windows.Forms.TextBox _TBXM;

	[AccessedThroughProperty("TBSupM")]
	private System.Windows.Forms.TextBox _TBSupM;

	[AccessedThroughProperty("TBInfM")]
	private System.Windows.Forms.TextBox _TBInfM;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("TBDP")]
	private System.Windows.Forms.TextBox _TBDP;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("TBXP")]
	private System.Windows.Forms.TextBox _TBXP;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("TBSupP")]
	private System.Windows.Forms.TextBox _TBSupP;

	[AccessedThroughProperty("LLim")]
	private System.Windows.Forms.Label _LLim;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("TBInfP")]
	private System.Windows.Forms.TextBox _TBInfP;

	[AccessedThroughProperty("GroupBox3")]
	private System.Windows.Forms.GroupBox _GroupBox3;

	[AccessedThroughProperty("PBG")]
	private PictureBox _PBG;

	[AccessedThroughProperty("DGVCal")]
	private DataGridView _DGVCal;

	[AccessedThroughProperty("CBLoteI")]
	private ComboBox _CBLoteI;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("GroupBox11")]
	private System.Windows.Forms.GroupBox _GroupBox11;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("DTPHastaI")]
	private DateTimePicker _DTPHastaI;

	[AccessedThroughProperty("DTPDesdeI")]
	private DateTimePicker _DTPDesdeI;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("BBuscarI")]
	private System.Windows.Forms.Button _BBuscarI;

	[AccessedThroughProperty("LMuestras")]
	private System.Windows.Forms.Label _LMuestras;

	[AccessedThroughProperty("CBSeccion")]
	private ComboBox _CBSeccion;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("BGenerar")]
	private System.Windows.Forms.Button _BGenerar;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("RBF")]
	private RadioButton _RBF;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("Label29")]
	private System.Windows.Forms.Label _Label29;

	[AccessedThroughProperty("TBDF")]
	private System.Windows.Forms.TextBox _TBDF;

	[AccessedThroughProperty("TBXF")]
	private System.Windows.Forms.TextBox _TBXF;

	[AccessedThroughProperty("TBSupF")]
	private System.Windows.Forms.TextBox _TBSupF;

	[AccessedThroughProperty("TBInfF")]
	private System.Windows.Forms.TextBox _TBInfF;

	[AccessedThroughProperty("CBLimites")]
	private ComboBox _CBLimites;

	[AccessedThroughProperty("BLimitar")]
	private System.Windows.Forms.Button _BLimitar;

	[AccessedThroughProperty("BPerfilar")]
	private System.Windows.Forms.Button _BPerfilar;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("BMenuP")]
	private System.Windows.Forms.Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("DTPHastaGS")]
	private DateTimePicker _DTPHastaGS;

	[AccessedThroughProperty("DTPDesdeGS")]
	private DateTimePicker _DTPDesdeGS;

	[AccessedThroughProperty("Label27")]
	private System.Windows.Forms.Label _Label27;

	[AccessedThroughProperty("Label28")]
	private System.Windows.Forms.Label _Label28;

	[AccessedThroughProperty("CBSeccionGS")]
	private ComboBox _CBSeccionGS;

	[AccessedThroughProperty("BMostrarSGS")]
	private System.Windows.Forms.Button _BMostrarSGS;

	[AccessedThroughProperty("Label30")]
	private System.Windows.Forms.Label _Label30;

	[AccessedThroughProperty("Label31")]
	private System.Windows.Forms.Label _Label31;

	[AccessedThroughProperty("TBNivelGS")]
	private System.Windows.Forms.TextBox _TBNivelGS;

	[AccessedThroughProperty("TBExamenGS")]
	private System.Windows.Forms.TextBox _TBExamenGS;

	[AccessedThroughProperty("BMostrarAGS")]
	private System.Windows.Forms.Button _BMostrarAGS;

	[AccessedThroughProperty("Label32")]
	private System.Windows.Forms.Label _Label32;

	[AccessedThroughProperty("TBLoteGS")]
	private System.Windows.Forms.TextBox _TBLoteGS;

	[AccessedThroughProperty("LRegGS")]
	private System.Windows.Forms.Label _LRegGS;

	[AccessedThroughProperty("BModificar")]
	private System.Windows.Forms.Button _BModificar;

	[AccessedThroughProperty("BAceptar")]
	private System.Windows.Forms.Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private System.Windows.Forms.Button _BCancelar;

	[AccessedThroughProperty("BIdentificar")]
	private System.Windows.Forms.Button _BIdentificar;

	[AccessedThroughProperty("TBNivelI")]
	private System.Windows.Forms.TextBox _TBNivelI;

	[AccessedThroughProperty("BReglas")]
	private System.Windows.Forms.Button _BReglas;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("RBXd")]
	private RadioButton _RBXd;

	[AccessedThroughProperty("RBUd")]
	private RadioButton _RBUd;

	[AccessedThroughProperty("RBTd")]
	private RadioButton _RBTd;

	[AccessedThroughProperty("RBPd")]
	private RadioButton _RBPd;

	[AccessedThroughProperty("BSesgar")]
	private System.Windows.Forms.Button _BSesgar;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("TBEmax")]
	private System.Windows.Forms.TextBox _TBEmax;

	[AccessedThroughProperty("TBCVAmax")]
	private System.Windows.Forms.TextBox _TBCVAmax;

	[AccessedThroughProperty("Label33")]
	private System.Windows.Forms.Label _Label33;

	[AccessedThroughProperty("Label34")]
	private System.Windows.Forms.Label _Label34;

	[AccessedThroughProperty("TBET")]
	private System.Windows.Forms.TextBox _TBET;

	[AccessedThroughProperty("TBSesgo")]
	private System.Windows.Forms.TextBox _TBSesgo;

	[AccessedThroughProperty("TBLimites")]
	private System.Windows.Forms.TextBox _TBLimites;

	[AccessedThroughProperty("Label35")]
	private System.Windows.Forms.Label _Label35;

	[AccessedThroughProperty("CHRefF")]
	private System.Windows.Forms.CheckBox _CHRefF;

	[AccessedThroughProperty("CHRefP")]
	private System.Windows.Forms.CheckBox _CHRefP;

	[AccessedThroughProperty("TBSup3F")]
	private System.Windows.Forms.TextBox _TBSup3F;

	[AccessedThroughProperty("TBInf3F")]
	private System.Windows.Forms.TextBox _TBInf3F;

	[AccessedThroughProperty("TBSup3M")]
	private System.Windows.Forms.TextBox _TBSup3M;

	[AccessedThroughProperty("TBInf3M")]
	private System.Windows.Forms.TextBox _TBInf3M;

	[AccessedThroughProperty("Label37")]
	private System.Windows.Forms.Label _Label37;

	[AccessedThroughProperty("TBSup3P")]
	private System.Windows.Forms.TextBox _TBSup3P;

	[AccessedThroughProperty("Label38")]
	private System.Windows.Forms.Label _Label38;

	[AccessedThroughProperty("TBInf3P")]
	private System.Windows.Forms.TextBox _TBInf3P;

	[AccessedThroughProperty("TBSup2F")]
	private System.Windows.Forms.TextBox _TBSup2F;

	[AccessedThroughProperty("TBInf2F")]
	private System.Windows.Forms.TextBox _TBInf2F;

	[AccessedThroughProperty("TBSup2M")]
	private System.Windows.Forms.TextBox _TBSup2M;

	[AccessedThroughProperty("TBInf2M")]
	private System.Windows.Forms.TextBox _TBInf2M;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("TBSup2P")]
	private System.Windows.Forms.TextBox _TBSup2P;

	[AccessedThroughProperty("Label36")]
	private System.Windows.Forms.Label _Label36;

	[AccessedThroughProperty("TBInf2P")]
	private System.Windows.Forms.TextBox _TBInf2P;

	[AccessedThroughProperty("TBN")]
	private System.Windows.Forms.TextBox _TBN;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("PBF")]
	private PictureBox _PBF;

	[AccessedThroughProperty("PBM")]
	private PictureBox _PBM;

	[AccessedThroughProperty("PBP")]
	private PictureBox _PBP;

	[AccessedThroughProperty("CHRefM")]
	private System.Windows.Forms.CheckBox _CHRefM;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("LRegGL")]
	private System.Windows.Forms.Label _LRegGL;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("TBSeccionGL")]
	private System.Windows.Forms.TextBox _TBSeccionGL;

	[AccessedThroughProperty("Label22")]
	private System.Windows.Forms.Label _Label22;

	[AccessedThroughProperty("TBNivelGL")]
	private System.Windows.Forms.TextBox _TBNivelGL;

	[AccessedThroughProperty("TBExamenGL")]
	private System.Windows.Forms.TextBox _TBExamenGL;

	[AccessedThroughProperty("BMostrarAGL")]
	private System.Windows.Forms.Button _BMostrarAGL;

	[AccessedThroughProperty("BMostrarSGL")]
	private System.Windows.Forms.Button _BMostrarSGL;

	[AccessedThroughProperty("Label23")]
	private System.Windows.Forms.Label _Label23;

	[AccessedThroughProperty("DTPHastaGL")]
	private DateTimePicker _DTPHastaGL;

	[AccessedThroughProperty("DTPDesdeGL")]
	private DateTimePicker _DTPDesdeGL;

	[AccessedThroughProperty("Label24")]
	private System.Windows.Forms.Label _Label24;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

	[AccessedThroughProperty("CBLoteGL")]
	private ComboBox _CBLoteGL;

	private string local;

	private string servidorlab;

	private string sel;

	private string msg;

	private string perfil;

	private int cx;

	private int cy;

	private int xm;

	private int ym;

	private int xa;

	private int ya;

	private int ncs;

	private int ncl;

	private int ncmaxs;

	private int ncmaxl;

	private int ndes;

	private int ndec;

	private bool admin;

	private int pagina;

	private bool proceso;

	private string[] cexamens;

	private string[] cseccions;

	private string[] cnivels;

	private string[] clotes;

	private int[] cinicios;

	private int[] cterminos;

	private string[] cexamenl;

	private string[] cseccionl;

	private string[] cnivell;

	private string[] clotel;

	private int[] ciniciol;

	private int[] cterminol;

	private Pen oPen;

	private SolidBrush oBrush;

	private SolidBrush oBrushTxt;

	private System.Drawing.Font oFont;

	private Graphics oGrafico;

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

	internal virtual System.Windows.Forms.Button BIngresar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIngresar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIngresar != null)
			{
				_BIngresar.Click -= BIngresar_Click;
			}
			_BIngresar = value;
			if (_BIngresar != null)
			{
				_BIngresar.Click += BIngresar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCrear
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

	internal virtual System.Windows.Forms.Button BImprimir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImprimir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImprimir != null)
			{
				_BImprimir.Click -= BImprimir_Click;
			}
			_BImprimir = value;
			if (_BImprimir != null)
			{
				_BImprimir.Click += BImprimir_Click;
			}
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
				_BPreparar.Click -= BPreparar_Click;
			}
			_BPreparar = value;
			if (_BPreparar != null)
			{
				_BPreparar.Click += BPreparar_Click;
			}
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

	internal virtual System.Windows.Forms.GroupBox GroupBox6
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

	internal virtual System.Windows.Forms.Label LSigma
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSigma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSigma = value;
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

	internal virtual System.Windows.Forms.TextBox TBVarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVarR = value;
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

	internal virtual System.Windows.Forms.TextBox TBVarB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVarB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVarB = value;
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

	internal virtual System.Windows.Forms.TextBox TBVarA
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVarA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVarA = value;
		}
	}

	internal virtual RadioButton RBP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBP != null)
			{
				_RBP.CheckedChanged -= RBP_CheckedChanged;
			}
			_RBP = value;
			if (_RBP != null)
			{
				_RBP.CheckedChanged += RBP_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBM
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBM != null)
			{
				_RBM.CheckedChanged -= RBM_CheckedChanged;
			}
			_RBM = value;
			if (_RBM != null)
			{
				_RBM.CheckedChanged += RBM_CheckedChanged;
			}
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

	internal virtual System.Windows.Forms.TextBox TBDM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDM = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBXM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXM = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSupM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSupM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSupM = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInfM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInfM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInfM = value;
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

	internal virtual System.Windows.Forms.TextBox TBDP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDP = value;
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

	internal virtual System.Windows.Forms.TextBox TBXP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXP = value;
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

	internal virtual System.Windows.Forms.TextBox TBSupP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSupP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSupP = value;
		}
	}

	internal virtual System.Windows.Forms.Label LLim
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLim;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLim = value;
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

	internal virtual System.Windows.Forms.TextBox TBInfP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInfP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInfP = value;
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

	internal virtual PictureBox PBG
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBG = value;
		}
	}

	internal virtual DataGridView DGVCal
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVCal != null)
			{
				_DGVCal.CellContentClick -= DataGridViewSeleccion_CellContentClick;
			}
			_DGVCal = value;
			if (_DGVCal != null)
			{
				_DGVCal.CellContentClick += DataGridViewSeleccion_CellContentClick;
			}
		}
	}

	internal virtual ComboBox CBLoteI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLoteI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBLoteI = value;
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

	internal virtual System.Windows.Forms.GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual DateTimePicker DTPHastaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaI = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeI
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeI = value;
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

	internal virtual System.Windows.Forms.Button BBuscarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscarI != null)
			{
				_BBuscarI.Click -= BBuscar_Click;
			}
			_BBuscarI = value;
			if (_BBuscarI != null)
			{
				_BBuscarI.Click += BBuscar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label LMuestras
	{
		[DebuggerNonUserCode]
		get
		{
			return _LMuestras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LMuestras = value;
		}
	}

	internal virtual ComboBox CBSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSeccion != null)
			{
				_CBSeccion.SelectedIndexChanged -= CBSec_SelectedIndexChanged;
			}
			_CBSeccion = value;
			if (_CBSeccion != null)
			{
				_CBSeccion.SelectedIndexChanged += CBSec_SelectedIndexChanged;
			}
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
				_CBExamen.SelectedIndexChanged -= CBExa_SelectedIndexChanged;
			}
			_CBExamen = value;
			if (_CBExamen != null)
			{
				_CBExamen.SelectedIndexChanged += CBExa_SelectedIndexChanged;
			}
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
				_BGenerar.Click -= BGenerar_Click;
			}
			_BGenerar = value;
			if (_BGenerar != null)
			{
				_BGenerar.Click += BGenerar_Click;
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

	internal virtual RadioButton RBF
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBF != null)
			{
				_RBF.CheckedChanged -= RBF_CheckedChanged;
			}
			_RBF = value;
			if (_RBF != null)
			{
				_RBF.CheckedChanged += RBF_CheckedChanged;
			}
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

	internal virtual System.Windows.Forms.Label Label29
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

	internal virtual System.Windows.Forms.TextBox TBDF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDF = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBXF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXF = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSupF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSupF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSupF = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInfF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInfF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInfF = value;
		}
	}

	internal virtual ComboBox CBLimites
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLimites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBLimites != null)
			{
				_CBLimites.SelectedValueChanged -= CBLimites_SelectedValueChanged;
			}
			_CBLimites = value;
			if (_CBLimites != null)
			{
				_CBLimites.SelectedValueChanged += CBLimites_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BLimitar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimitar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimitar != null)
			{
				_BLimitar.Click -= BLimitar_Click;
			}
			_BLimitar = value;
			if (_BLimitar != null)
			{
				_BLimitar.Click += BLimitar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BPerfilar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPerfilar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPerfilar != null)
			{
				_BPerfilar.Click -= BPerfilar_Click;
			}
			_BPerfilar = value;
			if (_BPerfilar != null)
			{
				_BPerfilar.Click += BPerfilar_Click;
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
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged -= TabControl1_SelectedIndexChanged;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
			}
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

	internal virtual DateTimePicker DTPHastaGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaGS = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeGS = value;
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

	internal virtual ComboBox CBSeccionGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccionGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSeccionGS = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMostrarSGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarSGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarSGS != null)
			{
				_BMostrarSGS.Click -= BMostrarSGS_Click;
			}
			_BMostrarSGS = value;
			if (_BMostrarSGS != null)
			{
				_BMostrarSGS.Click += BMostrarSGS_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label30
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

	internal virtual System.Windows.Forms.TextBox TBNivelGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelGS = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBExamenGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExamenGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExamenGS = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMostrarAGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarAGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarAGS != null)
			{
				_BMostrarAGS.Click -= BMostrarAGS_Click;
			}
			_BMostrarAGS = value;
			if (_BMostrarAGS != null)
			{
				_BMostrarAGS.Click += BMostrarAGS_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label32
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

	internal virtual System.Windows.Forms.TextBox TBLoteGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLoteGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLoteGS = value;
		}
	}

	internal virtual System.Windows.Forms.Label LRegGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegGS = value;
		}
	}

	internal virtual System.Windows.Forms.Button BModificar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificar != null)
			{
				_BModificar.Click -= BModificar_Click;
			}
			_BModificar = value;
			if (_BModificar != null)
			{
				_BModificar.Click += BModificar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptar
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

	internal virtual System.Windows.Forms.Button BCancelar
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

	internal virtual System.Windows.Forms.Button BIdentificar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIdentificar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIdentificar != null)
			{
				_BIdentificar.Click -= BIdentificar_Click;
			}
			_BIdentificar = value;
			if (_BIdentificar != null)
			{
				_BIdentificar.Click += BIdentificar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNivelI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelI = value;
		}
	}

	internal virtual System.Windows.Forms.Button BReglas
	{
		[DebuggerNonUserCode]
		get
		{
			return _BReglas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BReglas != null)
			{
				_BReglas.Click -= BReglas_Click;
			}
			_BReglas = value;
			if (_BReglas != null)
			{
				_BReglas.Click += BReglas_Click;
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

	internal virtual RadioButton RBXd
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBXd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBXd != null)
			{
				_RBXd.CheckedChanged -= RBXd_CheckedChanged;
			}
			_RBXd = value;
			if (_RBXd != null)
			{
				_RBXd.CheckedChanged += RBXd_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBUd
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBUd != null)
			{
				_RBUd.CheckedChanged -= RBUd_CheckedChanged;
			}
			_RBUd = value;
			if (_RBUd != null)
			{
				_RBUd.CheckedChanged += RBUd_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBTd
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBTd != null)
			{
				_RBTd.CheckedChanged -= RBTd_CheckedChanged;
			}
			_RBTd = value;
			if (_RBTd != null)
			{
				_RBTd.CheckedChanged += RBTd_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBPd
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBPd != null)
			{
				_RBPd.CheckedChanged -= RBPd_CheckedChanged;
			}
			_RBPd = value;
			if (_RBPd != null)
			{
				_RBPd.CheckedChanged += RBPd_CheckedChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BSesgar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSesgar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSesgar != null)
			{
				_BSesgar.Click -= BSesgar_Click;
			}
			_BSesgar = value;
			if (_BSesgar != null)
			{
				_BSesgar.Click += BSesgar_Click;
			}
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

	internal virtual System.Windows.Forms.TextBox TBEmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEmax = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCVAmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCVAmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCVAmax = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label33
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

	internal virtual System.Windows.Forms.Label Label34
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

	internal virtual System.Windows.Forms.TextBox TBET
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBET;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBET = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSesgo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSesgo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSesgo = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLimites
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLimites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLimites = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label35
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

	internal virtual System.Windows.Forms.CheckBox CHRefF
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRefF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHRefF != null)
			{
				_CHRefF.CheckedChanged -= CHRefF_CheckedChanged;
			}
			_CHRefF = value;
			if (_CHRefF != null)
			{
				_CHRefF.CheckedChanged += CHRefF_CheckedChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRefP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRefP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHRefP != null)
			{
				_CHRefP.CheckedChanged -= CHRefP_CheckedChanged;
			}
			_CHRefP = value;
			if (_CHRefP != null)
			{
				_CHRefP.CheckedChanged += CHRefP_CheckedChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSup3F
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup3F;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup3F = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInf3F
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf3F;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf3F = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSup3M
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup3M;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup3M = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInf3M
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf3M;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf3M = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label37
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

	internal virtual System.Windows.Forms.TextBox TBSup3P
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup3P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup3P = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label38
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

	internal virtual System.Windows.Forms.TextBox TBInf3P
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf3P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf3P = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSup2F
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup2F;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup2F = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInf2F
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf2F;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf2F = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSup2M
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup2M;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup2M = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBInf2M
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf2M;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf2M = value;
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

	internal virtual System.Windows.Forms.TextBox TBSup2P
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup2P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup2P = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label36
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

	internal virtual System.Windows.Forms.TextBox TBInf2P
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf2P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf2P = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBN = value;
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

	internal virtual PictureBox PBF
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBF = value;
		}
	}

	internal virtual PictureBox PBM
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBM = value;
		}
	}

	internal virtual PictureBox PBP
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBP = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRefM
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRefM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHRefM != null)
			{
				_CHRefM.CheckedChanged -= CHRefM_CheckedChanged;
			}
			_CHRefM = value;
			if (_CHRefM != null)
			{
				_CHRefM.CheckedChanged += CHRefM_CheckedChanged;
			}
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

	internal virtual System.Windows.Forms.Label LRegGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegGL = value;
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

	internal virtual System.Windows.Forms.TextBox TBSeccionGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSeccionGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSeccionGL = value;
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

	internal virtual System.Windows.Forms.TextBox TBNivelGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelGL = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBExamenGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExamenGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExamenGL = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMostrarAGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarAGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarAGL != null)
			{
				_BMostrarAGL.Click -= BMostrarAGL_Click;
			}
			_BMostrarAGL = value;
			if (_BMostrarAGL != null)
			{
				_BMostrarAGL.Click += BMostrarAGL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMostrarSGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarSGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarSGL != null)
			{
				_BMostrarSGL.Click -= BMostrarSGL_Click;
			}
			_BMostrarSGL = value;
			if (_BMostrarSGL != null)
			{
				_BMostrarSGL.Click += BMostrarSGL_Click;
			}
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

	internal virtual DateTimePicker DTPHastaGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaGL = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeGL = value;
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

	internal virtual ComboBox CBLoteGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLoteGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBLoteGL = value;
		}
	}

	public Menu44_ControldeCalidad()
	{
		FormClosing += Me_FormClosing;
		Load += ControldeCalidad_Load;
		Activated += Calidad_Activated;
		__ENCList.Add(new WeakReference(this));
		pagina = 1;
		proceso = true;
		oBrush = new SolidBrush(Color.White);
		oBrushTxt = new SolidBrush(Color.Black);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu44_ControldeCalidad));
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
		this._TSMIRefresco = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRefresco.Click += new System.EventHandler(this.TSMIRefresco_Click);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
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
		this._BIngresar = new System.Windows.Forms.Button();
		this._BIngresar.Click += new System.EventHandler(this.BIngresar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BImprimir = new System.Windows.Forms.Button();
		this._BImprimir.Click += new System.EventHandler(this.BImprimir_Click);
		this._BPreparar = new System.Windows.Forms.Button();
		this._BPreparar.Click += new System.EventHandler(this.BPreparar_Click);
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.TBET = new System.Windows.Forms.TextBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.TBN = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBEmax = new System.Windows.Forms.TextBox();
		this.TBCVAmax = new System.Windows.Forms.TextBox();
		this.LSigma = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBVarR = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBVarB = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBVarA = new System.Windows.Forms.TextBox();
		this.TBSesgo = new System.Windows.Forms.TextBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.TBSup3F = new System.Windows.Forms.TextBox();
		this.TBInf3F = new System.Windows.Forms.TextBox();
		this.TBSup3M = new System.Windows.Forms.TextBox();
		this.TBInf3M = new System.Windows.Forms.TextBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.TBSup3P = new System.Windows.Forms.TextBox();
		this.Label38 = new System.Windows.Forms.Label();
		this.TBInf3P = new System.Windows.Forms.TextBox();
		this.TBSup2F = new System.Windows.Forms.TextBox();
		this.TBInf2F = new System.Windows.Forms.TextBox();
		this.TBSup2M = new System.Windows.Forms.TextBox();
		this.TBInf2M = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBSup2P = new System.Windows.Forms.TextBox();
		this.Label36 = new System.Windows.Forms.Label();
		this.TBInf2P = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.TBDF = new System.Windows.Forms.TextBox();
		this.TBXF = new System.Windows.Forms.TextBox();
		this.TBSupF = new System.Windows.Forms.TextBox();
		this.TBInfF = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.TBDM = new System.Windows.Forms.TextBox();
		this.TBXM = new System.Windows.Forms.TextBox();
		this.TBSupM = new System.Windows.Forms.TextBox();
		this.TBInfM = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBDP = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBXP = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.TBSupP = new System.Windows.Forms.TextBox();
		this.LLim = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBInfP = new System.Windows.Forms.TextBox();
		this._RBP = new System.Windows.Forms.RadioButton();
		this._RBP.CheckedChanged += new System.EventHandler(this.RBP_CheckedChanged);
		this._RBM = new System.Windows.Forms.RadioButton();
		this._RBM.CheckedChanged += new System.EventHandler(this.RBM_CheckedChanged);
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.PBG = new System.Windows.Forms.PictureBox();
		this._DGVCal = new System.Windows.Forms.DataGridView();
		this._DGVCal.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridViewSeleccion_CellContentClick);
		this._BBuscarI = new System.Windows.Forms.Button();
		this._BBuscarI.Click += new System.EventHandler(this.BBuscar_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.CBLoteI = new System.Windows.Forms.ComboBox();
		this.DTPHastaI = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeI = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this._TabControl1 = new System.Windows.Forms.TabControl();
		this._TabControl1.SelectedIndexChanged += new System.EventHandler(this.TabControl1_SelectedIndexChanged);
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.LRegGS = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.TBLoteGS = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.TBNivelGS = new System.Windows.Forms.TextBox();
		this.TBExamenGS = new System.Windows.Forms.TextBox();
		this._BMostrarAGS = new System.Windows.Forms.Button();
		this._BMostrarAGS.Click += new System.EventHandler(this.BMostrarAGS_Click);
		this._BMostrarSGS = new System.Windows.Forms.Button();
		this._BMostrarSGS.Click += new System.EventHandler(this.BMostrarSGS_Click);
		this.Label30 = new System.Windows.Forms.Label();
		this.DTPHastaGS = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeGS = new System.Windows.Forms.DateTimePicker();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.CBSeccionGS = new System.Windows.Forms.ComboBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.LRegGL = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.TBSeccionGL = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBNivelGL = new System.Windows.Forms.TextBox();
		this.TBExamenGL = new System.Windows.Forms.TextBox();
		this._BMostrarAGL = new System.Windows.Forms.Button();
		this._BMostrarAGL.Click += new System.EventHandler(this.BMostrarAGL_Click);
		this._BMostrarSGL = new System.Windows.Forms.Button();
		this._BMostrarSGL.Click += new System.EventHandler(this.BMostrarSGL_Click);
		this.Label23 = new System.Windows.Forms.Label();
		this.DTPHastaGL = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeGL = new System.Windows.Forms.DateTimePicker();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.CBLoteGL = new System.Windows.Forms.ComboBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.TBNivelI = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._CBSeccion = new System.Windows.Forms.ComboBox();
		this._CBSeccion.SelectedIndexChanged += new System.EventHandler(this.CBSec_SelectedIndexChanged);
		this.Label10 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this._CBExamen = new System.Windows.Forms.ComboBox();
		this._CBExamen.SelectedIndexChanged += new System.EventHandler(this.CBExa_SelectedIndexChanged);
		this.LMuestras = new System.Windows.Forms.Label();
		this._BGenerar = new System.Windows.Forms.Button();
		this._BGenerar.Click += new System.EventHandler(this.BGenerar_Click);
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.PBF = new System.Windows.Forms.PictureBox();
		this.PBM = new System.Windows.Forms.PictureBox();
		this.PBP = new System.Windows.Forms.PictureBox();
		this._CHRefM = new System.Windows.Forms.CheckBox();
		this._CHRefM.CheckedChanged += new System.EventHandler(this.CHRefM_CheckedChanged);
		this._CHRefF = new System.Windows.Forms.CheckBox();
		this._CHRefF.CheckedChanged += new System.EventHandler(this.CHRefF_CheckedChanged);
		this._CHRefP = new System.Windows.Forms.CheckBox();
		this._CHRefP.CheckedChanged += new System.EventHandler(this.CHRefP_CheckedChanged);
		this._CBLimites = new System.Windows.Forms.ComboBox();
		this._CBLimites.SelectedValueChanged += new System.EventHandler(this.CBLimites_SelectedValueChanged);
		this._RBF = new System.Windows.Forms.RadioButton();
		this._RBF.CheckedChanged += new System.EventHandler(this.RBF_CheckedChanged);
		this.TBLimites = new System.Windows.Forms.TextBox();
		this._BLimitar = new System.Windows.Forms.Button();
		this._BLimitar.Click += new System.EventHandler(this.BLimitar_Click);
		this._BPerfilar = new System.Windows.Forms.Button();
		this._BPerfilar.Click += new System.EventHandler(this.BPerfilar_Click);
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BIdentificar = new System.Windows.Forms.Button();
		this._BIdentificar.Click += new System.EventHandler(this.BIdentificar_Click);
		this._BReglas = new System.Windows.Forms.Button();
		this._BReglas.Click += new System.EventHandler(this.BReglas_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._RBPd = new System.Windows.Forms.RadioButton();
		this._RBPd.CheckedChanged += new System.EventHandler(this.RBPd_CheckedChanged);
		this._RBXd = new System.Windows.Forms.RadioButton();
		this._RBXd.CheckedChanged += new System.EventHandler(this.RBXd_CheckedChanged);
		this._RBUd = new System.Windows.Forms.RadioButton();
		this._RBUd.CheckedChanged += new System.EventHandler(this.RBUd_CheckedChanged);
		this._RBTd = new System.Windows.Forms.RadioButton();
		this._RBTd.CheckedChanged += new System.EventHandler(this.RBTd_CheckedChanged);
		this._BSesgar = new System.Windows.Forms.Button();
		this._BSesgar.Click += new System.EventHandler(this.BSesgar_Click);
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PBG).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVCal).BeginInit();
		this.GroupBox11.SuspendLayout();
		this._TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PBF).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PBM).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PBP).BeginInit();
		this.GroupBox1.SuspendLayout();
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
		this._TSMICalidad.Enabled = false;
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
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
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
		System.Windows.Forms.Button bIngresar = this._BIngresar;
		location = new System.Drawing.Point(113, 649);
		bIngresar.Location = location;
		this._BIngresar.Name = "BIngresar";
		System.Windows.Forms.Button bIngresar2 = this._BIngresar;
		size = new System.Drawing.Size(95, 24);
		bIngresar2.Size = size;
		this._BIngresar.TabIndex = 192;
		this._BIngresar.Text = "Controles";
		this._BIngresar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(7, 649);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(95, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 191;
		this._BCrear.Text = "Lotes";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImprimir = this._BImprimir;
		location = new System.Drawing.Point(245, 237);
		bImprimir.Location = location;
		this._BImprimir.Name = "BImprimir";
		System.Windows.Forms.Button bImprimir2 = this._BImprimir;
		size = new System.Drawing.Size(95, 24);
		bImprimir2.Size = size;
		this._BImprimir.TabIndex = 190;
		this._BImprimir.Text = "Imprimir";
		this._BImprimir.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPreparar = this._BPreparar;
		location = new System.Drawing.Point(43, 237);
		bPreparar.Location = location;
		this._BPreparar.Name = "BPreparar";
		System.Windows.Forms.Button bPreparar2 = this._BPreparar;
		size = new System.Drawing.Size(95, 24);
		bPreparar2.Size = size;
		this._BPreparar.TabIndex = 189;
		this._BPreparar.Text = "Preparar";
		this._BPreparar.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox4.Controls.Add(this.GroupBox6);
		this.GroupBox4.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(8, 362);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(419, 281);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 188;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Análisis Estadístico";
		this.GroupBox6.Controls.Add(this.Label18);
		this.GroupBox6.Controls.Add(this.Label3);
		this.GroupBox6.Controls.Add(this.Label35);
		this.GroupBox6.Controls.Add(this.TBET);
		this.GroupBox6.Controls.Add(this.Label34);
		this.GroupBox6.Controls.Add(this.Label33);
		this.GroupBox6.Controls.Add(this.TBN);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.TBEmax);
		this.GroupBox6.Controls.Add(this.TBCVAmax);
		this.GroupBox6.Controls.Add(this.LSigma);
		this.GroupBox6.Controls.Add(this.Label16);
		this.GroupBox6.Controls.Add(this.TBVarR);
		this.GroupBox6.Controls.Add(this.Label15);
		this.GroupBox6.Controls.Add(this.TBVarB);
		this.GroupBox6.Controls.Add(this.Label4);
		this.GroupBox6.Controls.Add(this.TBVarA);
		this.GroupBox6.Controls.Add(this.TBSesgo);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(273, 15);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(138, 260);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 75;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Precisión";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label = this.Label18;
		location = new System.Drawing.Point(9, 180);
		label.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label2 = this.Label18;
		size = new System.Drawing.Size(57, 13);
		label2.Size = size;
		this.Label18.TabIndex = 79;
		this.Label18.Text = "Sesgo a.";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(7, 18);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(80, 13);
		label4.Size = size;
		this.Label3.TabIndex = 78;
		this.Label3.Text = "Muestras (N)";
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label35;
		location = new System.Drawing.Point(18, 127);
		label5.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label6 = this.Label35;
		size = new System.Drawing.Size(42, 13);
		label6.Size = size;
		this.Label35.TabIndex = 77;
		this.Label35.Text = "Nivel i";
		this.TBET.BackColor = System.Drawing.SystemColors.Control;
		this.TBET.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBET = this.TBET;
		location = new System.Drawing.Point(68, 229);
		tBET.Location = location;
		this.TBET.MaxLength = 6;
		this.TBET.Name = "TBET";
		this.TBET.ReadOnly = true;
		System.Windows.Forms.TextBox tBET2 = this.TBET;
		size = new System.Drawing.Size(58, 23);
		tBET2.Size = size;
		this.TBET.TabIndex = 75;
		this.TBET.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label34;
		location = new System.Drawing.Point(6, 234);
		label7.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label8 = this.Label34;
		size = new System.Drawing.Size(61, 13);
		label8.Size = size;
		this.Label34.TabIndex = 74;
		this.Label34.Text = "E. T. calc.";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label33;
		location = new System.Drawing.Point(20, 207);
		label9.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label10 = this.Label33;
		size = new System.Drawing.Size(46, 13);
		label10.Size = size;
		this.Label33.TabIndex = 73;
		this.Label33.Text = "E. T. a.";
		this.TBN.BackColor = System.Drawing.Color.GhostWhite;
		this.TBN.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBN = this.TBN;
		location = new System.Drawing.Point(87, 13);
		tBN.Location = location;
		this.TBN.MaxLength = 6;
		this.TBN.Name = "TBN";
		System.Windows.Forms.TextBox tBN2 = this.TBN;
		size = new System.Drawing.Size(39, 23);
		tBN2.Size = size;
		this.TBN.TabIndex = 2;
		this.TBN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(9, 153);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(57, 13);
		label12.Size = size;
		this.Label6.TabIndex = 72;
		this.Label6.Text = "(CVA) a.";
		this.TBEmax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEmax = this.TBEmax;
		location = new System.Drawing.Point(68, 202);
		tBEmax.Location = location;
		this.TBEmax.MaxLength = 6;
		this.TBEmax.Name = "TBEmax";
		this.TBEmax.ReadOnly = true;
		System.Windows.Forms.TextBox tBEmax2 = this.TBEmax;
		size = new System.Drawing.Size(58, 23);
		tBEmax2.Size = size;
		this.TBEmax.TabIndex = 71;
		this.TBEmax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBCVAmax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCVAmax = this.TBCVAmax;
		location = new System.Drawing.Point(68, 148);
		tBCVAmax.Location = location;
		this.TBCVAmax.MaxLength = 6;
		this.TBCVAmax.Name = "TBCVAmax";
		this.TBCVAmax.ReadOnly = true;
		System.Windows.Forms.TextBox tBCVAmax2 = this.TBCVAmax;
		size = new System.Drawing.Size(58, 23);
		tBCVAmax2.Size = size;
		this.TBCVAmax.TabIndex = 70;
		this.TBCVAmax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.LSigma.AutoSize = true;
		System.Windows.Forms.Label lSigma = this.LSigma;
		location = new System.Drawing.Point(66, 127);
		lSigma.Location = location;
		this.LSigma.Name = "LSigma";
		System.Windows.Forms.Label lSigma2 = this.LSigma;
		size = new System.Drawing.Size(62, 13);
		lSigma2.Size = size;
		this.LSigma.TabIndex = 69;
		this.LSigma.Text = "aceptable";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label16;
		location = new System.Drawing.Point(16, 100);
		label13.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label14 = this.Label16;
		size = new System.Drawing.Size(50, 13);
		label14.Size = size;
		this.Label16.TabIndex = 68;
		this.Label16.Text = "C. V. R.";
		this.TBVarR.BackColor = System.Drawing.Color.MintCream;
		this.TBVarR.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVarR = this.TBVarR;
		location = new System.Drawing.Point(68, 95);
		tBVarR.Location = location;
		this.TBVarR.MaxLength = 6;
		this.TBVarR.Name = "TBVarR";
		System.Windows.Forms.TextBox tBVarR2 = this.TBVarR;
		size = new System.Drawing.Size(58, 23);
		tBVarR2.Size = size;
		this.TBVarR.TabIndex = 67;
		this.TBVarR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label15;
		location = new System.Drawing.Point(16, 73);
		label15.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label16 = this.Label15;
		size = new System.Drawing.Size(50, 13);
		label16.Size = size;
		this.Label15.TabIndex = 66;
		this.Label15.Text = "C. V. B.";
		this.TBVarB.BackColor = System.Drawing.Color.MintCream;
		this.TBVarB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVarB = this.TBVarB;
		location = new System.Drawing.Point(68, 68);
		tBVarB.Location = location;
		this.TBVarB.MaxLength = 6;
		this.TBVarB.Name = "TBVarB";
		System.Windows.Forms.TextBox tBVarB2 = this.TBVarB;
		size = new System.Drawing.Size(58, 23);
		tBVarB2.Size = size;
		this.TBVarB.TabIndex = 65;
		this.TBVarB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(16, 46);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(50, 13);
		label18.Size = size;
		this.Label4.TabIndex = 63;
		this.Label4.Text = "C. V. A.";
		this.TBVarA.BackColor = System.Drawing.Color.MintCream;
		this.TBVarA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVarA = this.TBVarA;
		location = new System.Drawing.Point(68, 41);
		tBVarA.Location = location;
		this.TBVarA.MaxLength = 6;
		this.TBVarA.Name = "TBVarA";
		System.Windows.Forms.TextBox tBVarA2 = this.TBVarA;
		size = new System.Drawing.Size(58, 23);
		tBVarA2.Size = size;
		this.TBVarA.TabIndex = 64;
		this.TBVarA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSesgo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSesgo = this.TBSesgo;
		location = new System.Drawing.Point(68, 175);
		tBSesgo.Location = location;
		this.TBSesgo.MaxLength = 6;
		this.TBSesgo.Name = "TBSesgo";
		this.TBSesgo.ReadOnly = true;
		System.Windows.Forms.TextBox tBSesgo2 = this.TBSesgo;
		size = new System.Drawing.Size(58, 23);
		tBSesgo2.Size = size;
		this.TBSesgo.TabIndex = 76;
		this.TBSesgo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox5.Controls.Add(this.TBSup3F);
		this.GroupBox5.Controls.Add(this.TBInf3F);
		this.GroupBox5.Controls.Add(this.TBSup3M);
		this.GroupBox5.Controls.Add(this.TBInf3M);
		this.GroupBox5.Controls.Add(this.Label37);
		this.GroupBox5.Controls.Add(this.TBSup3P);
		this.GroupBox5.Controls.Add(this.Label38);
		this.GroupBox5.Controls.Add(this.TBInf3P);
		this.GroupBox5.Controls.Add(this.TBSup2F);
		this.GroupBox5.Controls.Add(this.TBInf2F);
		this.GroupBox5.Controls.Add(this.TBSup2M);
		this.GroupBox5.Controls.Add(this.TBInf2M);
		this.GroupBox5.Controls.Add(this.Label9);
		this.GroupBox5.Controls.Add(this.TBSup2P);
		this.GroupBox5.Controls.Add(this.Label36);
		this.GroupBox5.Controls.Add(this.TBInf2P);
		this.GroupBox5.Controls.Add(this.Label29);
		this.GroupBox5.Controls.Add(this.TBDF);
		this.GroupBox5.Controls.Add(this.TBXF);
		this.GroupBox5.Controls.Add(this.TBSupF);
		this.GroupBox5.Controls.Add(this.TBInfF);
		this.GroupBox5.Controls.Add(this.Label17);
		this.GroupBox5.Controls.Add(this.TBDM);
		this.GroupBox5.Controls.Add(this.TBXM);
		this.GroupBox5.Controls.Add(this.TBSupM);
		this.GroupBox5.Controls.Add(this.TBInfM);
		this.GroupBox5.Controls.Add(this.Label14);
		this.GroupBox5.Controls.Add(this.TBDP);
		this.GroupBox5.Controls.Add(this.Label13);
		this.GroupBox5.Controls.Add(this.TBXP);
		this.GroupBox5.Controls.Add(this.Label12);
		this.GroupBox5.Controls.Add(this.TBSupP);
		this.GroupBox5.Controls.Add(this.LLim);
		this.GroupBox5.Controls.Add(this.Label5);
		this.GroupBox5.Controls.Add(this.TBInfP);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(6, 15);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(261, 260);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 54;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Límites";
		this.TBSup3F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup3F = this.TBSup3F;
		location = new System.Drawing.Point(131, 229);
		tBSup3F.Location = location;
		this.TBSup3F.MaxLength = 6;
		this.TBSup3F.Name = "TBSup3F";
		System.Windows.Forms.TextBox tBSup3F2 = this.TBSup3F;
		size = new System.Drawing.Size(58, 23);
		tBSup3F2.Size = size;
		this.TBSup3F.TabIndex = 84;
		this.TBSup3F.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInf3F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf3F = this.TBInf3F;
		location = new System.Drawing.Point(131, 202);
		tBInf3F.Location = location;
		this.TBInf3F.MaxLength = 6;
		this.TBInf3F.Name = "TBInf3F";
		System.Windows.Forms.TextBox tBInf3F2 = this.TBInf3F;
		size = new System.Drawing.Size(58, 23);
		tBInf3F2.Size = size;
		this.TBInf3F.TabIndex = 83;
		this.TBInf3F.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSup3M.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup3M = this.TBSup3M;
		location = new System.Drawing.Point(194, 229);
		tBSup3M.Location = location;
		this.TBSup3M.MaxLength = 6;
		this.TBSup3M.Name = "TBSup3M";
		System.Windows.Forms.TextBox tBSup3M2 = this.TBSup3M;
		size = new System.Drawing.Size(58, 23);
		tBSup3M2.Size = size;
		this.TBSup3M.TabIndex = 82;
		this.TBSup3M.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInf3M.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf3M = this.TBInf3M;
		location = new System.Drawing.Point(194, 202);
		tBInf3M.Location = location;
		this.TBInf3M.MaxLength = 6;
		this.TBInf3M.Name = "TBInf3M";
		System.Windows.Forms.TextBox tBInf3M2 = this.TBInf3M;
		size = new System.Drawing.Size(58, 23);
		tBInf3M2.Size = size;
		this.TBInf3M.TabIndex = 81;
		this.TBInf3M.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label37;
		location = new System.Drawing.Point(2, 234);
		label19.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label20 = this.Label37;
		size = new System.Drawing.Size(65, 13);
		label20.Size = size;
		this.Label37.TabIndex = 80;
		this.Label37.Text = "Sup.X+3S";
		this.TBSup3P.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup3P = this.TBSup3P;
		location = new System.Drawing.Point(68, 229);
		tBSup3P.Location = location;
		this.TBSup3P.MaxLength = 6;
		this.TBSup3P.Name = "TBSup3P";
		System.Windows.Forms.TextBox tBSup3P2 = this.TBSup3P;
		size = new System.Drawing.Size(58, 23);
		tBSup3P2.Size = size;
		this.TBSup3P.TabIndex = 79;
		this.TBSup3P.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label38;
		location = new System.Drawing.Point(2, 207);
		label21.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label22 = this.Label38;
		size = new System.Drawing.Size(58, 13);
		label22.Size = size;
		this.Label38.TabIndex = 78;
		this.Label38.Text = "Inf. X-3S";
		this.TBInf3P.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf3P = this.TBInf3P;
		location = new System.Drawing.Point(68, 202);
		tBInf3P.Location = location;
		this.TBInf3P.MaxLength = 6;
		this.TBInf3P.Name = "TBInf3P";
		System.Windows.Forms.TextBox tBInf3P2 = this.TBInf3P;
		size = new System.Drawing.Size(58, 23);
		tBInf3P2.Size = size;
		this.TBInf3P.TabIndex = 77;
		this.TBInf3P.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSup2F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup2F = this.TBSup2F;
		location = new System.Drawing.Point(131, 172);
		tBSup2F.Location = location;
		this.TBSup2F.MaxLength = 6;
		this.TBSup2F.Name = "TBSup2F";
		System.Windows.Forms.TextBox tBSup2F2 = this.TBSup2F;
		size = new System.Drawing.Size(58, 23);
		tBSup2F2.Size = size;
		this.TBSup2F.TabIndex = 76;
		this.TBSup2F.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInf2F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf2F = this.TBInf2F;
		location = new System.Drawing.Point(131, 145);
		tBInf2F.Location = location;
		this.TBInf2F.MaxLength = 6;
		this.TBInf2F.Name = "TBInf2F";
		System.Windows.Forms.TextBox tBInf2F2 = this.TBInf2F;
		size = new System.Drawing.Size(58, 23);
		tBInf2F2.Size = size;
		this.TBInf2F.TabIndex = 75;
		this.TBInf2F.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSup2M.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup2M = this.TBSup2M;
		location = new System.Drawing.Point(194, 172);
		tBSup2M.Location = location;
		this.TBSup2M.MaxLength = 6;
		this.TBSup2M.Name = "TBSup2M";
		System.Windows.Forms.TextBox tBSup2M2 = this.TBSup2M;
		size = new System.Drawing.Size(58, 23);
		tBSup2M2.Size = size;
		this.TBSup2M.TabIndex = 74;
		this.TBSup2M.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInf2M.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf2M = this.TBInf2M;
		location = new System.Drawing.Point(194, 145);
		tBInf2M.Location = location;
		this.TBInf2M.MaxLength = 6;
		this.TBInf2M.Name = "TBInf2M";
		System.Windows.Forms.TextBox tBInf2M2 = this.TBInf2M;
		size = new System.Drawing.Size(58, 23);
		tBInf2M2.Size = size;
		this.TBInf2M.TabIndex = 73;
		this.TBInf2M.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label9;
		location = new System.Drawing.Point(2, 177);
		label23.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label24 = this.Label9;
		size = new System.Drawing.Size(65, 13);
		label24.Size = size;
		this.Label9.TabIndex = 72;
		this.Label9.Text = "Sup.X+2S";
		this.TBSup2P.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup2P = this.TBSup2P;
		location = new System.Drawing.Point(68, 172);
		tBSup2P.Location = location;
		this.TBSup2P.MaxLength = 6;
		this.TBSup2P.Name = "TBSup2P";
		System.Windows.Forms.TextBox tBSup2P2 = this.TBSup2P;
		size = new System.Drawing.Size(58, 23);
		tBSup2P2.Size = size;
		this.TBSup2P.TabIndex = 71;
		this.TBSup2P.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label36;
		location = new System.Drawing.Point(2, 150);
		label25.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label26 = this.Label36;
		size = new System.Drawing.Size(58, 13);
		label26.Size = size;
		this.Label36.TabIndex = 70;
		this.Label36.Text = "Inf. X-2S";
		this.TBInf2P.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf2P = this.TBInf2P;
		location = new System.Drawing.Point(68, 145);
		tBInf2P.Location = location;
		this.TBInf2P.MaxLength = 6;
		this.TBInf2P.Name = "TBInf2P";
		System.Windows.Forms.TextBox tBInf2P2 = this.TBInf2P;
		size = new System.Drawing.Size(58, 23);
		tBInf2P2.Size = size;
		this.TBInf2P.TabIndex = 69;
		this.TBInf2P.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label29;
		location = new System.Drawing.Point(67, 13);
		label27.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label28 = this.Label29;
		size = new System.Drawing.Size(66, 13);
		label28.Size = size;
		this.Label29.TabIndex = 68;
		this.Label29.Text = "Proveedor";
		this.TBDF.BackColor = System.Drawing.Color.OldLace;
		this.TBDF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDF = this.TBDF;
		location = new System.Drawing.Point(131, 58);
		tBDF.Location = location;
		this.TBDF.MaxLength = 6;
		this.TBDF.Name = "TBDF";
		System.Windows.Forms.TextBox tBDF2 = this.TBDF;
		size = new System.Drawing.Size(58, 23);
		tBDF2.Size = size;
		this.TBDF.TabIndex = 67;
		this.TBDF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBXF.BackColor = System.Drawing.Color.OldLace;
		this.TBXF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXF = this.TBXF;
		location = new System.Drawing.Point(131, 31);
		tBXF.Location = location;
		this.TBXF.MaxLength = 6;
		this.TBXF.Name = "TBXF";
		System.Windows.Forms.TextBox tBXF2 = this.TBXF;
		size = new System.Drawing.Size(58, 23);
		tBXF2.Size = size;
		this.TBXF.TabIndex = 66;
		this.TBXF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSupF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSupF = this.TBSupF;
		location = new System.Drawing.Point(131, 115);
		tBSupF.Location = location;
		this.TBSupF.MaxLength = 6;
		this.TBSupF.Name = "TBSupF";
		System.Windows.Forms.TextBox tBSupF2 = this.TBSupF;
		size = new System.Drawing.Size(58, 23);
		tBSupF2.Size = size;
		this.TBSupF.TabIndex = 65;
		this.TBSupF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInfF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInfF = this.TBInfF;
		location = new System.Drawing.Point(131, 88);
		tBInfF.Location = location;
		this.TBInfF.MaxLength = 6;
		this.TBInfF.Name = "TBInfF";
		System.Windows.Forms.TextBox tBInfF2 = this.TBInfF;
		size = new System.Drawing.Size(58, 23);
		tBInfF2.Size = size;
		this.TBInfF.TabIndex = 64;
		this.TBInfF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label17;
		location = new System.Drawing.Point(130, 13);
		label29.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label30 = this.Label17;
		size = new System.Drawing.Size(64, 13);
		label30.Size = size;
		this.Label17.TabIndex = 63;
		this.Label17.Text = "Prefijados";
		this.TBDM.BackColor = System.Drawing.Color.OldLace;
		this.TBDM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDM = this.TBDM;
		location = new System.Drawing.Point(194, 58);
		tBDM.Location = location;
		this.TBDM.MaxLength = 6;
		this.TBDM.Name = "TBDM";
		System.Windows.Forms.TextBox tBDM2 = this.TBDM;
		size = new System.Drawing.Size(58, 23);
		tBDM2.Size = size;
		this.TBDM.TabIndex = 17;
		this.TBDM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBXM.BackColor = System.Drawing.Color.OldLace;
		this.TBXM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXM = this.TBXM;
		location = new System.Drawing.Point(194, 31);
		tBXM.Location = location;
		this.TBXM.MaxLength = 6;
		this.TBXM.Name = "TBXM";
		System.Windows.Forms.TextBox tBXM2 = this.TBXM;
		size = new System.Drawing.Size(58, 23);
		tBXM2.Size = size;
		this.TBXM.TabIndex = 16;
		this.TBXM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBSupM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSupM = this.TBSupM;
		location = new System.Drawing.Point(194, 115);
		tBSupM.Location = location;
		this.TBSupM.MaxLength = 6;
		this.TBSupM.Name = "TBSupM";
		System.Windows.Forms.TextBox tBSupM2 = this.TBSupM;
		size = new System.Drawing.Size(58, 23);
		tBSupM2.Size = size;
		this.TBSupM.TabIndex = 15;
		this.TBSupM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBInfM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInfM = this.TBInfM;
		location = new System.Drawing.Point(194, 88);
		tBInfM.Location = location;
		this.TBInfM.MaxLength = 6;
		this.TBInfM.Name = "TBInfM";
		System.Windows.Forms.TextBox tBInfM2 = this.TBInfM;
		size = new System.Drawing.Size(58, 23);
		tBInfM2.Size = size;
		this.TBInfM.TabIndex = 14;
		this.TBInfM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label14;
		location = new System.Drawing.Point(2, 63);
		label31.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label32 = this.Label14;
		size = new System.Drawing.Size(61, 13);
		label32.Size = size;
		this.Label14.TabIndex = 13;
		this.Label14.Text = "Desv. (S)";
		this.TBDP.BackColor = System.Drawing.Color.OldLace;
		this.TBDP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDP = this.TBDP;
		location = new System.Drawing.Point(68, 58);
		tBDP.Location = location;
		this.TBDP.MaxLength = 6;
		this.TBDP.Name = "TBDP";
		System.Windows.Forms.TextBox tBDP2 = this.TBDP;
		size = new System.Drawing.Size(58, 23);
		tBDP2.Size = size;
		this.TBDP.TabIndex = 12;
		this.TBDP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label13;
		location = new System.Drawing.Point(2, 36);
		label33.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label34 = this.Label13;
		size = new System.Drawing.Size(62, 13);
		label34.Size = size;
		this.Label13.TabIndex = 11;
		this.Label13.Text = "Media (X)";
		this.TBXP.BackColor = System.Drawing.Color.OldLace;
		this.TBXP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXP = this.TBXP;
		location = new System.Drawing.Point(68, 31);
		tBXP.Location = location;
		this.TBXP.MaxLength = 6;
		this.TBXP.Name = "TBXP";
		System.Windows.Forms.TextBox tBXP2 = this.TBXP;
		size = new System.Drawing.Size(58, 23);
		tBXP2.Size = size;
		this.TBXP.TabIndex = 10;
		this.TBXP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label12;
		location = new System.Drawing.Point(2, 120);
		label35.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label36 = this.Label12;
		size = new System.Drawing.Size(62, 13);
		label36.Size = size;
		this.Label12.TabIndex = 9;
		this.Label12.Text = "Sup. X+S";
		this.TBSupP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSupP = this.TBSupP;
		location = new System.Drawing.Point(68, 115);
		tBSupP.Location = location;
		this.TBSupP.MaxLength = 6;
		this.TBSupP.Name = "TBSupP";
		System.Windows.Forms.TextBox tBSupP2 = this.TBSupP;
		size = new System.Drawing.Size(58, 23);
		tBSupP2.Size = size;
		this.TBSupP.TabIndex = 8;
		this.TBSupP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.LLim.AutoSize = true;
		System.Windows.Forms.Label lLim = this.LLim;
		location = new System.Drawing.Point(195, 13);
		lLim.Location = location;
		this.LLim.Name = "LLim";
		System.Windows.Forms.Label lLim2 = this.LLim;
		size = new System.Drawing.Size(59, 13);
		lLim2.Size = size;
		this.LLim.TabIndex = 7;
		this.LLim.Text = "Variables";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label5;
		location = new System.Drawing.Point(2, 94);
		label37.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label38 = this.Label5;
		size = new System.Drawing.Size(51, 13);
		label38.Size = size;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "Inf. X-S";
		this.TBInfP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInfP = this.TBInfP;
		location = new System.Drawing.Point(68, 88);
		tBInfP.Location = location;
		this.TBInfP.MaxLength = 6;
		this.TBInfP.Name = "TBInfP";
		System.Windows.Forms.TextBox tBInfP2 = this.TBInfP;
		size = new System.Drawing.Size(58, 23);
		tBInfP2.Size = size;
		this.TBInfP.TabIndex = 4;
		this.TBInfP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.RadioButton rBP = this._RBP;
		location = new System.Drawing.Point(13, 12);
		rBP.Location = location;
		this._RBP.Name = "RBP";
		System.Windows.Forms.RadioButton rBP2 = this._RBP;
		size = new System.Drawing.Size(110, 21);
		rBP2.Size = size;
		this._RBP.TabIndex = 56;
		this._RBP.Text = "Proveedor";
		this._RBP.UseVisualStyleBackColor = true;
		this._RBM.Checked = true;
		System.Windows.Forms.RadioButton rBM = this._RBM;
		location = new System.Drawing.Point(13, 31);
		rBM.Location = location;
		this._RBM.Name = "RBM";
		System.Windows.Forms.RadioButton rBM2 = this._RBM;
		size = new System.Drawing.Size(94, 19);
		rBM2.Size = size;
		this._RBM.TabIndex = 55;
		this._RBM.TabStop = true;
		this._RBM.Text = "Variables";
		this._RBM.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this.PBG);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(373, 25);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(619, 291);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 187;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Gráfico Levey-Jennings";
		this.PBG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBG = this.PBG;
		location = new System.Drawing.Point(6, 15);
		pBG.Location = location;
		this.PBG.Name = "PBG";
		System.Windows.Forms.PictureBox pBG2 = this.PBG;
		size = new System.Drawing.Size(606, 270);
		pBG2.Size = size;
		this.PBG.TabIndex = 94;
		this.PBG.TabStop = false;
		this._DGVCal.AllowUserToAddRows = false;
		this._DGVCal.AllowUserToDeleteRows = false;
		this._DGVCal.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
		this._DGVCal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCal = this._DGVCal;
		location = new System.Drawing.Point(435, 333);
		dGVCal.Location = location;
		this._DGVCal.MultiSelect = false;
		this._DGVCal.Name = "DGVCal";
		this._DGVCal.ReadOnly = true;
		this._DGVCal.RowHeadersWidth = 24;
		this._DGVCal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVCal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVCal2 = this._DGVCal;
		size = new System.Drawing.Size(564, 309);
		dGVCal2.Size = size;
		this._DGVCal.TabIndex = 186;
		this._BBuscarI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscarI = this._BBuscarI;
		location = new System.Drawing.Point(213, 66);
		bBuscarI.Location = location;
		this._BBuscarI.Name = "BBuscarI";
		System.Windows.Forms.Button bBuscarI2 = this._BBuscarI;
		size = new System.Drawing.Size(86, 23);
		bBuscarI2.Size = size;
		this._BBuscarI.TabIndex = 67;
		this._BBuscarI.Text = "Buscar Fechas";
		this._BBuscarI.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label2;
		location = new System.Drawing.Point(13, 70);
		label39.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label40 = this.Label2;
		size = new System.Drawing.Size(67, 13);
		label40.Size = size;
		this.Label2.TabIndex = 66;
		this.Label2.Text = "N° de Lote";
		this.CBLoteI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLoteI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBLoteI.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLoteI = this.CBLoteI;
		location = new System.Drawing.Point(85, 67);
		cBLoteI.Location = location;
		this.CBLoteI.Name = "CBLoteI";
		System.Windows.Forms.ComboBox cBLoteI2 = this.CBLoteI;
		size = new System.Drawing.Size(123, 21);
		cBLoteI2.Size = size;
		this.CBLoteI.TabIndex = 65;
		this.DTPHastaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaI = this.DTPHastaI;
		location = new System.Drawing.Point(192, 119);
		dTPHastaI.Location = location;
		this.DTPHastaI.Name = "DTPHastaI";
		System.Windows.Forms.DateTimePicker dTPHastaI2 = this.DTPHastaI;
		size = new System.Drawing.Size(105, 21);
		dTPHastaI2.Size = size;
		this.DTPHastaI.TabIndex = 45;
		this.DTPDesdeI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeI = this.DTPDesdeI;
		location = new System.Drawing.Point(65, 119);
		dTPDesdeI.Location = location;
		this.DTPDesdeI.Name = "DTPDesdeI";
		System.Windows.Forms.DateTimePicker dTPDesdeI2 = this.DTPDesdeI;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeI2.Size = size;
		this.DTPDesdeI.TabIndex = 44;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label8;
		location = new System.Drawing.Point(13, 123);
		label41.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label42 = this.Label8;
		size = new System.Drawing.Size(50, 13);
		label42.Size = size;
		this.Label8.TabIndex = 10;
		this.Label8.Text = "Periodo";
		this.GroupBox11.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox11.Controls.Add(this._TabControl1);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox11;
		location = new System.Drawing.Point(20, 25);
		groupBox9.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox11;
		size = new System.Drawing.Size(338, 208);
		groupBox10.Size = size;
		this.GroupBox11.TabIndex = 184;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Selección";
		this._TabControl1.Controls.Add(this.TabPage1);
		this._TabControl1.Controls.Add(this.TabPage3);
		this._TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this._TabControl1;
		location = new System.Drawing.Point(14, 19);
		tabControl.Location = location;
		this._TabControl1.Name = "TabControl1";
		this._TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this._TabControl1;
		size = new System.Drawing.Size(314, 180);
		tabControl2.Size = size;
		this._TabControl1.TabIndex = 189;
		this.TabPage1.Controls.Add(this.LRegGS);
		this.TabPage1.Controls.Add(this.Label32);
		this.TabPage1.Controls.Add(this.TBLoteGS);
		this.TabPage1.Controls.Add(this.Label31);
		this.TabPage1.Controls.Add(this.TBNivelGS);
		this.TabPage1.Controls.Add(this.TBExamenGS);
		this.TabPage1.Controls.Add(this._BMostrarAGS);
		this.TabPage1.Controls.Add(this._BMostrarSGS);
		this.TabPage1.Controls.Add(this.Label30);
		this.TabPage1.Controls.Add(this.DTPHastaGS);
		this.TabPage1.Controls.Add(this.DTPDesdeGS);
		this.TabPage1.Controls.Add(this.Label27);
		this.TabPage1.Controls.Add(this.Label28);
		this.TabPage1.Controls.Add(this.CBSeccionGS);
		this.TabPage1.Controls.Add(this.Label20);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(306, 154);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Grupal Sección";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.LRegGS.AutoSize = true;
		System.Windows.Forms.Label lRegGS = this.LRegGS;
		location = new System.Drawing.Point(5, 133);
		lRegGS.Location = location;
		this.LRegGS.Name = "LRegGS";
		System.Windows.Forms.Label lRegGS2 = this.LRegGS;
		size = new System.Drawing.Size(13, 13);
		lRegGS2.Size = size;
		this.LRegGS.TabIndex = 205;
		this.LRegGS.Text = "?";
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label32;
		location = new System.Drawing.Point(23, 57);
		label43.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label44 = this.Label32;
		size = new System.Drawing.Size(67, 13);
		label44.Size = size;
		this.Label32.TabIndex = 204;
		this.Label32.Text = "N° de Lote";
		this.TBLoteGS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLoteGS = this.TBLoteGS;
		location = new System.Drawing.Point(92, 52);
		tBLoteGS.Location = location;
		this.TBLoteGS.MaxLength = 0;
		this.TBLoteGS.Name = "TBLoteGS";
		this.TBLoteGS.ReadOnly = true;
		System.Windows.Forms.TextBox tBLoteGS2 = this.TBLoteGS;
		size = new System.Drawing.Size(135, 23);
		tBLoteGS2.Size = size;
		this.TBLoteGS.TabIndex = 203;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label31;
		location = new System.Drawing.Point(55, 107);
		label45.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label46 = this.Label31;
		size = new System.Drawing.Size(35, 13);
		label46.Size = size;
		this.Label31.TabIndex = 202;
		this.Label31.Text = "Nivel";
		this.TBNivelGS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelGS = this.TBNivelGS;
		location = new System.Drawing.Point(92, 102);
		tBNivelGS.Location = location;
		this.TBNivelGS.MaxLength = 0;
		this.TBNivelGS.Name = "TBNivelGS";
		this.TBNivelGS.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelGS2 = this.TBNivelGS;
		size = new System.Drawing.Size(135, 23);
		tBNivelGS2.Size = size;
		this.TBNivelGS.TabIndex = 201;
		this.TBExamenGS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExamenGS = this.TBExamenGS;
		location = new System.Drawing.Point(92, 77);
		tBExamenGS.Location = location;
		this.TBExamenGS.MaxLength = 0;
		this.TBExamenGS.Name = "TBExamenGS";
		this.TBExamenGS.ReadOnly = true;
		System.Windows.Forms.TextBox tBExamenGS2 = this.TBExamenGS;
		size = new System.Drawing.Size(175, 23);
		tBExamenGS2.Size = size;
		this.TBExamenGS.TabIndex = 200;
		this._BMostrarAGS.Enabled = false;
		System.Windows.Forms.Button bMostrarAGS = this._BMostrarAGS;
		location = new System.Drawing.Point(91, 127);
		bMostrarAGS.Location = location;
		this._BMostrarAGS.Name = "BMostrarAGS";
		System.Windows.Forms.Button bMostrarAGS2 = this._BMostrarAGS;
		size = new System.Drawing.Size(76, 24);
		bMostrarAGS2.Size = size;
		this._BMostrarAGS.TabIndex = 199;
		this._BMostrarAGS.Text = "< Mostrar";
		this._BMostrarAGS.UseVisualStyleBackColor = true;
		this._BMostrarSGS.Enabled = false;
		System.Windows.Forms.Button bMostrarSGS = this._BMostrarSGS;
		location = new System.Drawing.Point(192, 127);
		bMostrarSGS.Location = location;
		this._BMostrarSGS.Name = "BMostrarSGS";
		System.Windows.Forms.Button bMostrarSGS2 = this._BMostrarSGS;
		size = new System.Drawing.Size(76, 24);
		bMostrarSGS2.Size = size;
		this._BMostrarSGS.TabIndex = 198;
		this._BMostrarSGS.Text = "Mostrar >";
		this._BMostrarSGS.UseVisualStyleBackColor = true;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label30;
		location = new System.Drawing.Point(37, 81);
		label47.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label48 = this.Label30;
		size = new System.Drawing.Size(53, 13);
		label48.Size = size;
		this.Label30.TabIndex = 197;
		this.Label30.Text = "Examen";
		this.DTPHastaGS.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaGS = this.DTPHastaGS;
		location = new System.Drawing.Point(189, 28);
		dTPHastaGS.Location = location;
		this.DTPHastaGS.Name = "DTPHastaGS";
		System.Windows.Forms.DateTimePicker dTPHastaGS2 = this.DTPHastaGS;
		size = new System.Drawing.Size(105, 21);
		dTPHastaGS2.Size = size;
		this.DTPHastaGS.TabIndex = 191;
		this.DTPDesdeGS.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeGS = this.DTPDesdeGS;
		location = new System.Drawing.Point(63, 28);
		dTPDesdeGS.Location = location;
		this.DTPDesdeGS.Name = "DTPDesdeGS";
		System.Windows.Forms.DateTimePicker dTPDesdeGS2 = this.DTPDesdeGS;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeGS2.Size = size;
		this.DTPDesdeGS.TabIndex = 190;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label27;
		location = new System.Drawing.Point(10, 32);
		label49.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label50 = this.Label27;
		size = new System.Drawing.Size(50, 13);
		label50.Size = size;
		this.Label27.TabIndex = 189;
		this.Label27.Text = "Periodo";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label28;
		location = new System.Drawing.Point(38, 7);
		label51.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label52 = this.Label28;
		size = new System.Drawing.Size(51, 13);
		label52.Size = size;
		this.Label28.TabIndex = 193;
		this.Label28.Text = "Sección";
		this.CBSeccionGS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeccionGS.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBSeccionGS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccionGS = this.CBSeccionGS;
		location = new System.Drawing.Point(91, 4);
		cBSeccionGS.Location = location;
		this.CBSeccionGS.Name = "CBSeccionGS";
		System.Windows.Forms.ComboBox cBSeccionGS2 = this.CBSeccionGS;
		size = new System.Drawing.Size(153, 21);
		cBSeccionGS2.Size = size;
		this.CBSeccionGS.TabIndex = 192;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label20;
		location = new System.Drawing.Point(170, 32);
		label53.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label54 = this.Label20;
		size = new System.Drawing.Size(17, 13);
		label54.Size = size;
		this.Label20.TabIndex = 195;
		this.Label20.Text = "al";
		this.TabPage3.Controls.Add(this.LRegGL);
		this.TabPage3.Controls.Add(this.Label21);
		this.TabPage3.Controls.Add(this.TBSeccionGL);
		this.TabPage3.Controls.Add(this.Label22);
		this.TabPage3.Controls.Add(this.TBNivelGL);
		this.TabPage3.Controls.Add(this.TBExamenGL);
		this.TabPage3.Controls.Add(this._BMostrarAGL);
		this.TabPage3.Controls.Add(this._BMostrarSGL);
		this.TabPage3.Controls.Add(this.Label23);
		this.TabPage3.Controls.Add(this.DTPHastaGL);
		this.TabPage3.Controls.Add(this.DTPDesdeGL);
		this.TabPage3.Controls.Add(this.Label24);
		this.TabPage3.Controls.Add(this.Label25);
		this.TabPage3.Controls.Add(this.CBLoteGL);
		this.TabPage3.Controls.Add(this.Label26);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage3;
		size = new System.Drawing.Size(306, 154);
		tabPage5.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Grupal Lote";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.LRegGL.AutoSize = true;
		System.Windows.Forms.Label lRegGL = this.LRegGL;
		location = new System.Drawing.Point(5, 133);
		lRegGL.Location = location;
		this.LRegGL.Name = "LRegGL";
		System.Windows.Forms.Label lRegGL2 = this.LRegGL;
		size = new System.Drawing.Size(13, 13);
		lRegGL2.Size = size;
		this.LRegGL.TabIndex = 220;
		this.LRegGL.Text = "?";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label21;
		location = new System.Drawing.Point(23, 8);
		label55.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label56 = this.Label21;
		size = new System.Drawing.Size(67, 13);
		label56.Size = size;
		this.Label21.TabIndex = 219;
		this.Label21.Text = "N° de Lote";
		this.TBSeccionGL.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSeccionGL = this.TBSeccionGL;
		location = new System.Drawing.Point(92, 52);
		tBSeccionGL.Location = location;
		this.TBSeccionGL.MaxLength = 0;
		this.TBSeccionGL.Name = "TBSeccionGL";
		this.TBSeccionGL.ReadOnly = true;
		System.Windows.Forms.TextBox tBSeccionGL2 = this.TBSeccionGL;
		size = new System.Drawing.Size(135, 23);
		tBSeccionGL2.Size = size;
		this.TBSeccionGL.TabIndex = 218;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label22;
		location = new System.Drawing.Point(55, 107);
		label57.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label58 = this.Label22;
		size = new System.Drawing.Size(35, 13);
		label58.Size = size;
		this.Label22.TabIndex = 217;
		this.Label22.Text = "Nivel";
		this.TBNivelGL.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelGL = this.TBNivelGL;
		location = new System.Drawing.Point(92, 102);
		tBNivelGL.Location = location;
		this.TBNivelGL.MaxLength = 0;
		this.TBNivelGL.Name = "TBNivelGL";
		this.TBNivelGL.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelGL2 = this.TBNivelGL;
		size = new System.Drawing.Size(135, 23);
		tBNivelGL2.Size = size;
		this.TBNivelGL.TabIndex = 216;
		this.TBExamenGL.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExamenGL = this.TBExamenGL;
		location = new System.Drawing.Point(92, 77);
		tBExamenGL.Location = location;
		this.TBExamenGL.MaxLength = 0;
		this.TBExamenGL.Name = "TBExamenGL";
		this.TBExamenGL.ReadOnly = true;
		System.Windows.Forms.TextBox tBExamenGL2 = this.TBExamenGL;
		size = new System.Drawing.Size(175, 23);
		tBExamenGL2.Size = size;
		this.TBExamenGL.TabIndex = 215;
		this._BMostrarAGL.Enabled = false;
		System.Windows.Forms.Button bMostrarAGL = this._BMostrarAGL;
		location = new System.Drawing.Point(91, 127);
		bMostrarAGL.Location = location;
		this._BMostrarAGL.Name = "BMostrarAGL";
		System.Windows.Forms.Button bMostrarAGL2 = this._BMostrarAGL;
		size = new System.Drawing.Size(76, 24);
		bMostrarAGL2.Size = size;
		this._BMostrarAGL.TabIndex = 214;
		this._BMostrarAGL.Text = "< Mostrar";
		this._BMostrarAGL.UseVisualStyleBackColor = true;
		this._BMostrarSGL.Enabled = false;
		System.Windows.Forms.Button bMostrarSGL = this._BMostrarSGL;
		location = new System.Drawing.Point(192, 127);
		bMostrarSGL.Location = location;
		this._BMostrarSGL.Name = "BMostrarSGL";
		System.Windows.Forms.Button bMostrarSGL2 = this._BMostrarSGL;
		size = new System.Drawing.Size(76, 24);
		bMostrarSGL2.Size = size;
		this._BMostrarSGL.TabIndex = 213;
		this._BMostrarSGL.Text = "Mostrar >";
		this._BMostrarSGL.UseVisualStyleBackColor = true;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label23;
		location = new System.Drawing.Point(37, 81);
		label59.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label60 = this.Label23;
		size = new System.Drawing.Size(53, 13);
		label60.Size = size;
		this.Label23.TabIndex = 212;
		this.Label23.Text = "Examen";
		this.DTPHastaGL.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaGL = this.DTPHastaGL;
		location = new System.Drawing.Point(189, 28);
		dTPHastaGL.Location = location;
		this.DTPHastaGL.Name = "DTPHastaGL";
		System.Windows.Forms.DateTimePicker dTPHastaGL2 = this.DTPHastaGL;
		size = new System.Drawing.Size(105, 21);
		dTPHastaGL2.Size = size;
		this.DTPHastaGL.TabIndex = 208;
		this.DTPDesdeGL.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeGL = this.DTPDesdeGL;
		location = new System.Drawing.Point(63, 28);
		dTPDesdeGL.Location = location;
		this.DTPDesdeGL.Name = "DTPDesdeGL";
		System.Windows.Forms.DateTimePicker dTPDesdeGL2 = this.DTPDesdeGL;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeGL2.Size = size;
		this.DTPDesdeGL.TabIndex = 207;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label24;
		location = new System.Drawing.Point(10, 32);
		label61.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label62 = this.Label24;
		size = new System.Drawing.Size(50, 13);
		label62.Size = size;
		this.Label24.TabIndex = 206;
		this.Label24.Text = "Periodo";
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label63 = this.Label25;
		location = new System.Drawing.Point(39, 56);
		label63.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label64 = this.Label25;
		size = new System.Drawing.Size(51, 13);
		label64.Size = size;
		this.Label25.TabIndex = 210;
		this.Label25.Text = "Sección";
		this.CBLoteGL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLoteGL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBLoteGL.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLoteGL = this.CBLoteGL;
		location = new System.Drawing.Point(91, 4);
		cBLoteGL.Location = location;
		this.CBLoteGL.Name = "CBLoteGL";
		System.Windows.Forms.ComboBox cBLoteGL2 = this.CBLoteGL;
		size = new System.Drawing.Size(153, 21);
		cBLoteGL2.Size = size;
		this.CBLoteGL.TabIndex = 209;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label26;
		location = new System.Drawing.Point(170, 32);
		label65.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label66 = this.Label26;
		size = new System.Drawing.Size(17, 13);
		label66.Size = size;
		this.Label26.TabIndex = 211;
		this.Label26.Text = "al";
		this.TabPage2.Controls.Add(this.TBNivelI);
		this.TabPage2.Controls.Add(this.Label1);
		this.TabPage2.Controls.Add(this._CBSeccion);
		this.TabPage2.Controls.Add(this.DTPHastaI);
		this.TabPage2.Controls.Add(this.Label10);
		this.TabPage2.Controls.Add(this.Label7);
		this.TabPage2.Controls.Add(this.DTPDesdeI);
		this.TabPage2.Controls.Add(this._BBuscarI);
		this.TabPage2.Controls.Add(this.Label11);
		this.TabPage2.Controls.Add(this._CBExamen);
		this.TabPage2.Controls.Add(this.Label8);
		this.TabPage2.Controls.Add(this.Label2);
		this.TabPage2.Controls.Add(this.CBLoteI);
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage6.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage7 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage7.Padding = padding;
		System.Windows.Forms.TabPage tabPage8 = this.TabPage2;
		size = new System.Drawing.Size(306, 154);
		tabPage8.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Individual";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.TBNivelI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelI = this.TBNivelI;
		location = new System.Drawing.Point(85, 92);
		tBNivelI.Location = location;
		this.TBNivelI.MaxLength = 0;
		this.TBNivelI.Name = "TBNivelI";
		this.TBNivelI.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelI2 = this.TBNivelI;
		size = new System.Drawing.Size(135, 23);
		tBNivelI2.Size = size;
		this.TBNivelI.TabIndex = 202;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label1;
		location = new System.Drawing.Point(172, 123);
		label67.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label68 = this.Label1;
		size = new System.Drawing.Size(17, 13);
		label68.Size = size;
		this.Label1.TabIndex = 188;
		this.Label1.Text = "al";
		this._CBSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccion = this._CBSeccion;
		location = new System.Drawing.Point(85, 14);
		cBSeccion.Location = location;
		this._CBSeccion.Name = "CBSeccion";
		System.Windows.Forms.ComboBox cBSeccion2 = this._CBSeccion;
		size = new System.Drawing.Size(175, 21);
		cBSeccion2.Size = size;
		this._CBSeccion.TabIndex = 186;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label10;
		location = new System.Drawing.Point(13, 17);
		label69.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label70 = this.Label10;
		size = new System.Drawing.Size(51, 13);
		label70.Size = size;
		this.Label10.TabIndex = 39;
		this.Label10.Text = "Sección";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label7;
		location = new System.Drawing.Point(13, 95);
		label71.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label72 = this.Label7;
		size = new System.Drawing.Size(35, 13);
		label72.Size = size;
		this.Label7.TabIndex = 37;
		this.Label7.Text = "Nivel";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label11;
		location = new System.Drawing.Point(13, 43);
		label73.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label74 = this.Label11;
		size = new System.Drawing.Size(53, 13);
		label74.Size = size;
		this.Label11.TabIndex = 45;
		this.Label11.Text = "Examen";
		this._CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this._CBExamen;
		location = new System.Drawing.Point(85, 40);
		cBExamen.Location = location;
		this._CBExamen.MaxDropDownItems = 16;
		this._CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this._CBExamen;
		size = new System.Drawing.Size(175, 21);
		cBExamen2.Size = size;
		this._CBExamen.TabIndex = 187;
		this.LMuestras.AutoSize = true;
		this.LMuestras.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lMuestras = this.LMuestras;
		location = new System.Drawing.Point(432, 318);
		lMuestras.Location = location;
		this.LMuestras.Name = "LMuestras";
		System.Windows.Forms.Label lMuestras2 = this.LMuestras;
		size = new System.Drawing.Size(58, 13);
		lMuestras2.Size = size;
		this.LMuestras.TabIndex = 193;
		this.LMuestras.Text = "Muestras";
		System.Windows.Forms.Button bGenerar = this._BGenerar;
		location = new System.Drawing.Point(144, 237);
		bGenerar.Location = location;
		this._BGenerar.Name = "BGenerar";
		System.Windows.Forms.Button bGenerar2 = this._BGenerar;
		size = new System.Drawing.Size(95, 24);
		bGenerar2.Size = size;
		this._BGenerar.TabIndex = 194;
		this._BGenerar.Text = "Generar";
		this._BGenerar.UseVisualStyleBackColor = true;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.PBF);
		this.GroupBox2.Controls.Add(this.PBM);
		this.GroupBox2.Controls.Add(this.PBP);
		this.GroupBox2.Controls.Add(this._CHRefM);
		this.GroupBox2.Controls.Add(this._CHRefF);
		this.GroupBox2.Controls.Add(this._CHRefP);
		this.GroupBox2.Controls.Add(this._CBLimites);
		this.GroupBox2.Controls.Add(this._RBF);
		this.GroupBox2.Controls.Add(this._RBP);
		this.GroupBox2.Controls.Add(this._RBM);
		this.GroupBox2.Controls.Add(this.TBLimites);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(8, 264);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(235, 96);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 195;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Límite Principal";
		this.PBF.BackColor = System.Drawing.Color.Transparent;
		this.PBF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBF = this.PBF;
		location = new System.Drawing.Point(99, 54);
		pBF.Location = location;
		this.PBF.Name = "PBF";
		System.Windows.Forms.PictureBox pBF2 = this.PBF;
		size = new System.Drawing.Size(31, 10);
		pBF2.Size = size;
		this.PBF.TabIndex = 230;
		this.PBF.TabStop = false;
		this.PBM.BackColor = System.Drawing.Color.Transparent;
		this.PBM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBM = this.PBM;
		location = new System.Drawing.Point(99, 36);
		pBM.Location = location;
		this.PBM.Name = "PBM";
		System.Windows.Forms.PictureBox pBM2 = this.PBM;
		size = new System.Drawing.Size(31, 10);
		pBM2.Size = size;
		this.PBM.TabIndex = 229;
		this.PBM.TabStop = false;
		this.PBP.BackColor = System.Drawing.Color.Transparent;
		this.PBP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBP = this.PBP;
		location = new System.Drawing.Point(99, 18);
		pBP.Location = location;
		this.PBP.Name = "PBP";
		System.Windows.Forms.PictureBox pBP2 = this.PBP;
		size = new System.Drawing.Size(31, 10);
		pBP2.Size = size;
		this.PBP.TabIndex = 228;
		this.PBP.TabStop = false;
		this._CHRefM.AutoSize = true;
		System.Windows.Forms.CheckBox cHRefM = this._CHRefM;
		location = new System.Drawing.Point(143, 33);
		cHRefM.Location = location;
		this._CHRefM.Name = "CHRefM";
		System.Windows.Forms.CheckBox cHRefM2 = this._CHRefM;
		size = new System.Drawing.Size(93, 17);
		cHRefM2.Size = size;
		this._CHRefM.TabIndex = 204;
		this._CHRefM.Text = "+referencia";
		this._CHRefM.UseVisualStyleBackColor = true;
		this._CHRefF.AutoSize = true;
		System.Windows.Forms.CheckBox cHRefF = this._CHRefF;
		location = new System.Drawing.Point(143, 51);
		cHRefF.Location = location;
		this._CHRefF.Name = "CHRefF";
		System.Windows.Forms.CheckBox cHRefF2 = this._CHRefF;
		size = new System.Drawing.Size(93, 17);
		cHRefF2.Size = size;
		this._CHRefF.TabIndex = 203;
		this._CHRefF.Text = "+referencia";
		this._CHRefF.UseVisualStyleBackColor = true;
		this._CHRefP.AutoSize = true;
		System.Windows.Forms.CheckBox cHRefP = this._CHRefP;
		location = new System.Drawing.Point(143, 15);
		cHRefP.Location = location;
		this._CHRefP.Name = "CHRefP";
		System.Windows.Forms.CheckBox cHRefP2 = this._CHRefP;
		size = new System.Drawing.Size(93, 17);
		cHRefP2.Size = size;
		this._CHRefP.TabIndex = 202;
		this._CHRefP.Text = "+referencia";
		this._CHRefP.UseVisualStyleBackColor = true;
		this._CBLimites.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBLimites.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBLimites.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLimites = this._CBLimites;
		location = new System.Drawing.Point(33, 68);
		cBLimites.Location = location;
		this._CBLimites.Name = "CBLimites";
		System.Windows.Forms.ComboBox cBLimites2 = this._CBLimites;
		size = new System.Drawing.Size(195, 21);
		cBLimites2.Size = size;
		this._CBLimites.TabIndex = 136;
		System.Windows.Forms.RadioButton rBF = this._RBF;
		location = new System.Drawing.Point(13, 49);
		rBF.Location = location;
		this._RBF.Name = "RBF";
		System.Windows.Forms.RadioButton rBF2 = this._RBF;
		size = new System.Drawing.Size(85, 19);
		rBF2.Size = size;
		this._RBF.TabIndex = 57;
		this._RBF.Text = "Prefijados";
		this._RBF.UseVisualStyleBackColor = true;
		this.TBLimites.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLimites = this.TBLimites;
		location = new System.Drawing.Point(33, 68);
		tBLimites.Location = location;
		this.TBLimites.MaxLength = 0;
		this.TBLimites.Name = "TBLimites";
		this.TBLimites.ReadOnly = true;
		System.Windows.Forms.TextBox tBLimites2 = this.TBLimites;
		size = new System.Drawing.Size(195, 21);
		tBLimites2.Size = size;
		this.TBLimites.TabIndex = 201;
		this.TBLimites.Visible = false;
		System.Windows.Forms.Button bLimitar = this._BLimitar;
		location = new System.Drawing.Point(326, 649);
		bLimitar.Location = location;
		this._BLimitar.Name = "BLimitar";
		System.Windows.Forms.Button bLimitar2 = this._BLimitar;
		size = new System.Drawing.Size(95, 24);
		bLimitar2.Size = size;
		this._BLimitar.TabIndex = 196;
		this._BLimitar.Text = "Límites";
		this._BLimitar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPerfilar = this._BPerfilar;
		location = new System.Drawing.Point(219, 649);
		bPerfilar.Location = location;
		this._BPerfilar.Name = "BPerfilar";
		System.Windows.Forms.Button bPerfilar2 = this._BPerfilar;
		size = new System.Drawing.Size(95, 24);
		bPerfilar2.Size = size;
		this._BPerfilar.TabIndex = 197;
		this._BPerfilar.Text = "Perfiles";
		this._BPerfilar.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(918, 649);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(74, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 221;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(841, 649);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(74, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 222;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(918, 649);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(74, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 223;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bIdentificar = this._BIdentificar;
		location = new System.Drawing.Point(545, 649);
		bIdentificar.Location = location;
		this._BIdentificar.Name = "BIdentificar";
		System.Windows.Forms.Button bIdentificar2 = this._BIdentificar;
		size = new System.Drawing.Size(95, 24);
		bIdentificar2.Size = size;
		this._BIdentificar.TabIndex = 224;
		this._BIdentificar.Text = "Identificación";
		this._BIdentificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bReglas = this._BReglas;
		location = new System.Drawing.Point(654, 649);
		bReglas.Location = location;
		this._BReglas.Name = "BReglas";
		System.Windows.Forms.Button bReglas2 = this._BReglas;
		size = new System.Drawing.Size(95, 24);
		bReglas2.Size = size;
		this._BReglas.TabIndex = 225;
		this._BReglas.Text = "Reglas";
		this._BReglas.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._RBPd);
		this.GroupBox1.Controls.Add(this._RBXd);
		this.GroupBox1.Controls.Add(this._RBUd);
		this.GroupBox1.Controls.Add(this._RBTd);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(249, 264);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(117, 96);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 226;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Inclusión por día";
		this._RBPd.AutoSize = true;
		System.Windows.Forms.RadioButton rBPd = this._RBPd;
		location = new System.Drawing.Point(24, 34);
		rBPd.Location = location;
		this._RBPd.Name = "RBPd";
		System.Windows.Forms.RadioButton rBPd2 = this._RBPd;
		size = new System.Drawing.Size(70, 17);
		rBPd2.Size = size;
		this._RBPd.TabIndex = 3;
		this._RBPd.Text = "Primero";
		this._RBPd.UseVisualStyleBackColor = true;
		this._RBXd.AutoSize = true;
		System.Windows.Forms.RadioButton rBXd = this._RBXd;
		location = new System.Drawing.Point(24, 70);
		rBXd.Location = location;
		this._RBXd.Name = "RBXd";
		System.Windows.Forms.RadioButton rBXd2 = this._RBXd;
		size = new System.Drawing.Size(79, 17);
		rBXd2.Size = size;
		this._RBXd.TabIndex = 2;
		this._RBXd.Text = "Promedio";
		this._RBXd.UseVisualStyleBackColor = true;
		this._RBUd.AutoSize = true;
		System.Windows.Forms.RadioButton rBUd = this._RBUd;
		location = new System.Drawing.Point(24, 52);
		rBUd.Location = location;
		this._RBUd.Name = "RBUd";
		System.Windows.Forms.RadioButton rBUd2 = this._RBUd;
		size = new System.Drawing.Size(61, 17);
		rBUd2.Size = size;
		this._RBUd.TabIndex = 1;
		this._RBUd.Text = "Ultimo";
		this._RBUd.UseVisualStyleBackColor = true;
		this._RBTd.AutoSize = true;
		this._RBTd.Checked = true;
		System.Windows.Forms.RadioButton rBTd = this._RBTd;
		location = new System.Drawing.Point(24, 16);
		rBTd.Location = location;
		this._RBTd.Name = "RBTd";
		System.Windows.Forms.RadioButton rBTd2 = this._RBTd;
		size = new System.Drawing.Size(58, 17);
		rBTd2.Size = size;
		this._RBTd.TabIndex = 0;
		this._RBTd.TabStop = true;
		this._RBTd.Text = "Todos";
		this._RBTd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSesgar = this._BSesgar;
		location = new System.Drawing.Point(435, 649);
		bSesgar.Location = location;
		this._BSesgar.Name = "BSesgar";
		System.Windows.Forms.Button bSesgar2 = this._BSesgar;
		size = new System.Drawing.Size(95, 24);
		bSesgar2.Size = size;
		this._BSesgar.TabIndex = 227;
		this._BSesgar.Text = "Sesgos y Ref.";
		this._BSesgar.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BSesgar);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BReglas);
		this.Controls.Add(this._BIdentificar);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this._BPerfilar);
		this.Controls.Add(this._BLimitar);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this._BGenerar);
		this.Controls.Add(this.LMuestras);
		this.Controls.Add(this._BImprimir);
		this.Controls.Add(this._BIngresar);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BPreparar);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this._DGVCal);
		this.Controls.Add(this.GroupBox11);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCancelar);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu44_ControldeCalidad";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Estadística de Control de Calidad]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PBG).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVCal).EndInit();
		this.GroupBox11.ResumeLayout(false);
		this._TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.TabPage3.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PBF).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PBM).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PBP).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ControldeCalidad_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Estadística de Control de Calidad]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Estadística de Control de Calidad]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		LeerAtributos(perfil);
		LeerParametrizacion();
		LeerSecciones();
		LeerExamenes();
		LeerAlias();
		FijarColumnas();
		LimpiarEstadistica();
		proceso = false;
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

	private void Calidad_Activated(object sender, EventArgs e)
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
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIParametrizacion.Enabled = true;
			TSMISistema.Enabled = true;
			TSMIGlobal.Enabled = true;
			TSMIGlobal.Enabled = false;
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

	public void Refrescar()
	{
		LeerSecciones();
		LeerExamenes();
		LeerAlias();
		FijarColumnas();
		LimpiarEstadistica();
		proceso = false;
	}

	public void LeerSecciones()
	{
		CBSeccion.Items.Clear();
		CBSeccionGS.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2 AND selecto= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBSeccion.Items.Add(oleDbDataReader["nombre"].ToString());
					CBSeccionGS.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void LeerExamenes(string seccion = "")
	{
		CBExamen.Items.Clear();
		if (Operators.CompareString(seccion, "", TextCompare: false) == 0)
		{
			sel = "SELECT compacto FROM examenesdefL WHERE controlable= 1 ORDER BY nombre";
		}
		else
		{
			sel = "SELECT compacto FROM examenesdefL WHERE controlable= 1 AND seccion= '" + Class4.CodigoDe("seccion", seccion) + "' ORDER BY nombre";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBExamen.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerLotes(string examen = "")
	{
		CBLoteI.Items.Clear();
		CBLoteGL.Items.Clear();
		string right = "";
		if (Operators.CompareString(examen, "", TextCompare: false) == 0)
		{
			sel = "SELECT lote, fecha FROM controlesdefL GROUP BY lote, fecha ORDER BY fecha DESC, lote";
		}
		else
		{
			sel = "SELECT lote, fecha FROM controlesdefL WHERE examen= '" + Class4.CodigoDe("P", examen, "compacto") + "' GROUP BY lote, fecha ORDER BY fecha DESC, lote";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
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
				string text = oleDbDataReader["lote"].ToString();
				if (Operators.CompareString(text, right, TextCompare: false) != 0)
				{
					CBLoteI.Items.Add(text);
					CBLoteGL.Items.Add(text);
					right = text;
				}
			}
		}
	}

	public void LeerAlias(string examen = "")
	{
		CBLoteI.Items.Clear();
		CBLoteGL.Items.Clear();
		string right = "";
		if (Operators.CompareString(examen, "", TextCompare: false) == 0)
		{
			sel = "SELECT lote, fecha FROM controlesdefL WHERE lote<> '' GROUP BY lote, fecha ORDER BY fecha DESC, lote";
		}
		else
		{
			sel = "SELECT lote, fecha FROM controlesdefL WHERE lote<> '' AND examen= '" + Class4.CodigoDe("P", examen, "compacto") + "' GROUP BY lote, fecha ORDER BY fecha DESC, lote";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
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
				string text = oleDbDataReader["lote"].ToString();
				if (Operators.CompareString(text, right, TextCompare: false) != 0)
				{
					string text2 = AliasDe(text);
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						CBLoteI.Items.Add(text2);
						CBLoteGL.Items.Add(text2);
					}
					right = text;
				}
			}
		}
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT preferencia FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				switch (Conversions.ToInteger(oleDbDataReader["preferencia"]))
				{
				case 12:
					ndes = 1;
					ndec = 2;
					break;
				case 13:
					ndes = 1;
					ndec = 3;
					break;
				case 22:
					ndes = 2;
					ndec = 2;
					break;
				case 23:
					ndes = 2;
					ndec = 3;
					break;
				case 32:
					ndes = 3;
					ndec = 2;
					break;
				case 33:
					ndes = 3;
					ndec = 3;
					break;
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
					break;
				}
			}
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVCal = DGVCal;
		dGVCal.Columns.Add("n", "n");
		dGVCal.Columns.Add("Fecha", "Fecha");
		dGVCal.Columns.Add("Valor", "Valor");
		dGVCal.Columns.Add("Obs", "Obs");
		dGVCal.Columns.Add("#", "#");
		dGVCal.Columns.Add("Westgard", "Westgard");
		dGVCal.Columns.Add("CuSum", "CuSum");
		dGVCal.RowsDefaultCellStyle.BackColor = Color.White;
		dGVCal.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVCal.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVCal.Columns[0].Width = 30;
		dGVCal.Columns[1].Width = 80;
		dGVCal.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		dGVCal.Columns[2].Width = 50;
		dGVCal.Columns[3].Width = 75;
		dGVCal.Columns[4].Width = 25;
		dGVCal.Columns[5].Width = 100;
		dGVCal.Columns[6].Width = 100;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Hab";
		dataGridViewCheckBoxColumn.HeaderText = "Hab";
		dGVCal.Columns.Add(dataGridViewCheckBoxColumn);
		dGVCal.Columns[7].Width = 35;
		dGVCal.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVCal.Columns.Add(dataGridViewButtonColumn);
		dGVCal.Columns[8].Width = 25;
		dGVCal.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVCal.Columns.Add("", "");
		dGVCal.Columns[9].Width = 20;
		dGVCal = null;
	}

	public void PrepararLineas()
	{
		if (RBP.Checked | CHRefP.Checked)
		{
			PBP.Visible = true;
		}
		else
		{
			PBP.Visible = false;
		}
		if (RBF.Checked | CHRefF.Checked)
		{
			PBF.Visible = true;
		}
		else
		{
			PBF.Visible = false;
		}
		if (RBM.Checked | CHRefM.Checked)
		{
			PBM.Visible = true;
		}
		else
		{
			PBM.Visible = false;
		}
		oPen = new Pen(Color.Black, 1f);
		oGrafico = PBP.CreateGraphics();
		oGrafico.Clear(Color.WhiteSmoke);
		oGrafico = PBF.CreateGraphics();
		oGrafico.Clear(Color.WhiteSmoke);
		oGrafico = PBM.CreateGraphics();
		oGrafico.Clear(Color.WhiteSmoke);
		if (RBP.Checked)
		{
			oGrafico = PBP.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 30, 5);
		}
		if (RBF.Checked)
		{
			oGrafico = PBF.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 30, 5);
		}
		if (RBM.Checked)
		{
			oGrafico = PBM.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 30, 5);
		}
		if (CHRefP.Checked & !CHRefF.Checked & !CHRefM.Checked)
		{
			oGrafico = PBP.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
		}
		if (!CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
		{
			oGrafico = PBF.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
		}
		if (!CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
		{
			oGrafico = PBM.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
		}
		if (CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
		{
			oGrafico = PBP.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
			oGrafico = PBM.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 3, 5);
			oGrafico.DrawLine(oPen, 7, 5, 9, 5);
			oGrafico.DrawLine(oPen, 13, 5, 15, 5);
			oGrafico.DrawLine(oPen, 19, 5, 21, 5);
			oGrafico.DrawLine(oPen, 25, 5, 27, 5);
		}
		if (CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
		{
			oGrafico = PBP.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
			oGrafico = PBF.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 3, 5);
			oGrafico.DrawLine(oPen, 7, 5, 9, 5);
			oGrafico.DrawLine(oPen, 13, 5, 15, 5);
			oGrafico.DrawLine(oPen, 19, 5, 21, 5);
			oGrafico.DrawLine(oPen, 25, 5, 27, 5);
		}
		if (!CHRefP.Checked & CHRefF.Checked & CHRefM.Checked)
		{
			oGrafico = PBF.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 6, 5);
			oGrafico.DrawLine(oPen, 13, 5, 18, 5);
			oGrafico.DrawLine(oPen, 25, 5, 30, 5);
			oGrafico = PBM.CreateGraphics();
			oGrafico.DrawLine(oPen, 1, 5, 3, 5);
			oGrafico.DrawLine(oPen, 7, 5, 9, 5);
			oGrafico.DrawLine(oPen, 13, 5, 15, 5);
			oGrafico.DrawLine(oPen, 19, 5, 21, 5);
			oGrafico.DrawLine(oPen, 25, 5, 27, 5);
		}
	}

	public void PrepararGrafico(int p, string mref1 = "", string dref1 = "", string mref2 = "", string dref2 = "")
	{
		xm = 50;
		ym = 15;
		oGrafico = PBG.CreateGraphics();
		oPen = new Pen(Color.Black, 1f);
		oBrush.Color = Color.AliceBlue;
		oFont = new System.Drawing.Font("Arial", 8f);
		oGrafico.FillRectangle(oBrush, 0, 0, PBG.Width, PBG.Height);
		checked
		{
			oGrafico.DrawLine(oPen, xm, ym, xm, PBG.Height - ym);
			oPen = new Pen(Color.Gray, 1f);
			if (p == 1)
			{
				cx = 0;
			}
			else
			{
				cx = (int)Math.Round((double)(PBG.Width - xm * 2) / (double)(p - 1));
			}
			int num = 0;
			int num2 = p - 1;
			int num3 = 1;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				oGrafico.DrawLine(oPen, xm + cx * num3, ym, xm + cx * num3, PBG.Height - ym);
				if (xm + cx * num3 > num)
				{
					num = xm + cx * num3;
				}
				num3++;
			}
			if (p < 30)
			{
				int num6 = 1;
				while (true)
				{
					int num7 = num6;
					int num5 = p;
					if (num7 <= num5)
					{
						if (num6 < 10)
						{
							oGrafico.DrawString(num6.ToString(), oFont, oBrushTxt, xm + cx * (num6 - 1) - 5, PBG.Height - ym);
							oGrafico.DrawString(num6.ToString(), oFont, oBrushTxt, xm + cx * (num6 - 1) - 5, 1f);
						}
						else
						{
							oGrafico.DrawString(num6.ToString(), oFont, oBrushTxt, xm + cx * (num6 - 1) - 7, PBG.Height - ym);
							oGrafico.DrawString(num6.ToString(), oFont, oBrushTxt, xm + cx * (num6 - 1) - 7, 1f);
						}
						num6++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num8 = 1;
				while (true)
				{
					int num9 = num8;
					int num5 = p;
					if (num9 > num5)
					{
						break;
					}
					if (num8 == 1)
					{
						oGrafico.DrawString(num8.ToString(), oFont, oBrushTxt, xm + cx * (num8 - 1) - 5, PBG.Height - ym);
						oGrafico.DrawString(num8.ToString(), oFont, oBrushTxt, xm + cx * (num8 - 1) - 5, 1f);
					}
					else if (num8 < 10)
					{
						oGrafico.DrawString((num8 - 1).ToString(), oFont, oBrushTxt, xm + cx * (num8 - 2) - 5, PBG.Height - ym);
						oGrafico.DrawString((num8 - 1).ToString(), oFont, oBrushTxt, xm + cx * (num8 - 2) - 5, 1f);
					}
					else
					{
						oGrafico.DrawString((num8 - 1).ToString(), oFont, oBrushTxt, xm + cx * (num8 - 2) - 7, PBG.Height - ym);
						oGrafico.DrawString((num8 - 1).ToString(), oFont, oBrushTxt, xm + cx * (num8 - 2) - 7, 1f);
					}
					num8 += 5;
				}
			}
			oPen = new Pen(Color.Blue, 1f);
			int num10 = num;
			int num11 = (int)Math.Round((double)PBG.Height / 2.0);
			oGrafico.DrawLine(oPen, xm, num11, num10, num11);
			oGrafico.DrawString("X", oFont, oBrushTxt, xm - 45, num11 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBXP.Text, oFont, oBrushTxt, num10 + 5, num11 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBXM.Text, oFont, oBrushTxt, num10 + 5, num11 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBXF.Text, oFont, oBrushTxt, num10 + 5, num11 - 5);
			}
			cy = (int)Math.Round((double)(PBG.Height - ym * 2) / 8.0);
			oPen = new Pen(Color.Green, 1f);
			int num12 = (int)Math.Round((double)PBG.Height / 2.0) - cy;
			oGrafico.DrawLine(oPen, xm, num12, num10, num12);
			oGrafico.DrawString("X + S", oFont, oBrushTxt, xm - 45, num12 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBSupP.Text, oFont, oBrushTxt, num10 + 5, num12 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBSupM.Text, oFont, oBrushTxt, num10 + 5, num12 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBSupF.Text, oFont, oBrushTxt, num10 + 5, num12 - 5);
			}
			int num13 = (int)Math.Round((double)PBG.Height / 2.0) + cy;
			oGrafico.DrawLine(oPen, xm, num13, num10, num13);
			oGrafico.DrawString("X - S", oFont, oBrushTxt, xm - 45, num13 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBInfP.Text, oFont, oBrushTxt, num10 + 5, num13 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBInfM.Text, oFont, oBrushTxt, num10 + 5, num13 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBInfF.Text, oFont, oBrushTxt, num10 + 5, num13 - 5);
			}
			oPen = new Pen(Color.Gold, 1f);
			int num14 = (int)Math.Round((double)PBG.Height / 2.0) - cy * 2;
			oGrafico.DrawLine(oPen, xm, num14, num10, num14);
			oGrafico.DrawString("X + 2S", oFont, oBrushTxt, xm - 45, num14 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBSup2P.Text, oFont, oBrushTxt, num10 + 5, num14 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBSup2M.Text, oFont, oBrushTxt, num10 + 5, num14 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBSup2F.Text, oFont, oBrushTxt, num10 + 5, num14 - 5);
			}
			int num15 = (int)Math.Round((double)PBG.Height / 2.0) + cy * 2;
			oGrafico.DrawLine(oPen, xm, num15, num10, num15);
			oGrafico.DrawString("X - 2S", oFont, oBrushTxt, xm - 45, num15 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBInf2P.Text, oFont, oBrushTxt, num10 + 5, num15 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBInf2M.Text, oFont, oBrushTxt, num10 + 5, num15 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBInf2F.Text, oFont, oBrushTxt, num10 + 5, num15 - 5);
			}
			oPen = new Pen(Color.Coral, 1f);
			int num16 = (int)Math.Round((double)PBG.Height / 2.0) - cy * 3;
			oGrafico.DrawLine(oPen, xm, num16, num10, num16);
			oGrafico.DrawString("X + 3S", oFont, oBrushTxt, xm - 45, num16 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBSup3P.Text, oFont, oBrushTxt, num10 + 5, num16 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBSup3M.Text, oFont, oBrushTxt, num10 + 5, num16 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBSup3F.Text, oFont, oBrushTxt, num10 + 5, num16 - 5);
			}
			int num17 = (int)Math.Round((double)PBG.Height / 2.0) + cy * 3;
			oGrafico.DrawLine(oPen, xm, num17, num10, num17);
			oGrafico.DrawString("X - 3S", oFont, oBrushTxt, xm - 45, num17 - 5);
			if (RBP.Checked)
			{
				oGrafico.DrawString(TBInf3P.Text, oFont, oBrushTxt, num10 + 5, num17 - 5);
			}
			if (RBM.Checked)
			{
				oGrafico.DrawString(TBInf3M.Text, oFont, oBrushTxt, num10 + 5, num17 - 5);
			}
			if (RBF.Checked)
			{
				oGrafico.DrawString(TBInf3F.Text, oFont, oBrushTxt, num10 + 5, num17 - 5);
			}
			xa = 0;
			ya = 0;
			int num19 = default;
			int num20 = default;
			int num21 = default;
			if (Versioned.IsNumeric(mref1) & Versioned.IsNumeric(dref1))
			{
				if (RBP.Checked)
				{
					double num18 = (double)cy / Conversion.Val(TBDP.Text);
					num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - Conversion.Val(TBXP.Text)));
					num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXP.Text)));
					num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXP.Text)));
				}
				if (RBM.Checked)
				{
					double num18 = (double)cy / Conversion.Val(TBDM.Text);
					num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - Conversion.Val(TBXM.Text)));
					num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXM.Text)));
					num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXM.Text)));
				}
				if (RBF.Checked)
				{
					double num18 = (double)cy / Conversion.Val(TBDF.Text);
					num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - Conversion.Val(TBXF.Text)));
					num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXF.Text)));
					num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXF.Text)));
				}
				if ((num19 == num11) | (num19 == num12) | (num19 == num13) | (num19 == num14) | (num19 == num15) | (num19 == num16) | (num19 == num17))
				{
					num19--;
				}
				if ((num20 == num11) | (num20 == num12) | (num20 == num13) | (num20 == num14) | (num20 == num15) | (num20 == num16) | (num20 == num17))
				{
					num20--;
				}
				if ((num21 == num11) | (num21 == num12) | (num21 == num13) | (num21 == num14) | (num21 == num15) | (num21 == num16) | (num21 == num17))
				{
					num21--;
				}
				if (num19 < 10)
				{
					num19 = 10;
				}
				if (num19 > PBG.Height - 10)
				{
					num19 = PBG.Height - 10;
				}
				if (num20 < 10)
				{
					num20 = 10;
				}
				if (num20 > PBG.Height - 10)
				{
					num20 = PBG.Height - 10;
				}
				if (num21 < 10)
				{
					num21 = 10;
				}
				if (num21 > PBG.Height - 10)
				{
					num21 = PBG.Height - 10;
				}
				int num22 = xm;
				int num23 = num10;
				int num24 = num22;
				while (true)
				{
					int num25 = num24;
					int num5 = num23;
					if (num25 > num5)
					{
						break;
					}
					oPen = new Pen(Color.Blue, 1f);
					int num26 = num24 + 5;
					if (num26 > num10)
					{
						num26 = num10;
					}
					oGrafico.DrawLine(oPen, num24, num19, num26, num19);
					if (ndes == 1)
					{
						oPen = new Pen(Color.Green, 1f);
					}
					if (ndes == 2)
					{
						oPen = new Pen(Color.Gold, 1f);
					}
					if (ndes == 3)
					{
						oPen = new Pen(Color.Coral, 1f);
					}
					oGrafico.DrawLine(oPen, num24, num20, num26, num20);
					oGrafico.DrawLine(oPen, num24, num21, num26, num21);
					num24 += 12;
				}
			}
			if (!(Versioned.IsNumeric(mref2) & Versioned.IsNumeric(dref2)))
			{
				return;
			}
			if (RBP.Checked)
			{
				double num18 = (double)cy / Conversion.Val(TBDP.Text);
				num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - Conversion.Val(TBXP.Text)));
				num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXP.Text)));
				num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXP.Text)));
			}
			if (RBM.Checked)
			{
				double num18 = (double)cy / Conversion.Val(TBDM.Text);
				num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - Conversion.Val(TBXM.Text)));
				num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXM.Text)));
				num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXM.Text)));
			}
			if (RBF.Checked)
			{
				double num18 = (double)cy / Conversion.Val(TBDF.Text);
				num19 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - Conversion.Val(TBXF.Text)));
				num20 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXF.Text)));
				num21 = (int)Math.Round((double)PBG.Height / 2.0 - num18 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXF.Text)));
			}
			if ((num19 == num11) | (num19 == num12) | (num19 == num13) | (num19 == num14) | (num19 == num15) | (num19 == num16) | (num19 == num17))
			{
				num19--;
			}
			if ((num20 == num11) | (num20 == num12) | (num20 == num13) | (num20 == num14) | (num20 == num15) | (num20 == num16) | (num20 == num17))
			{
				num20--;
			}
			if ((num21 == num11) | (num21 == num12) | (num21 == num13) | (num21 == num14) | (num21 == num15) | (num21 == num16) | (num21 == num17))
			{
				num21--;
			}
			if (num19 < 10)
			{
				num19 = 10;
			}
			if (num19 > PBG.Height - 10)
			{
				num19 = PBG.Height - 10;
			}
			if (num20 < 10)
			{
				num20 = 10;
			}
			if (num20 > PBG.Height - 10)
			{
				num20 = PBG.Height - 10;
			}
			if (num21 < 10)
			{
				num21 = 10;
			}
			if (num21 > PBG.Height - 10)
			{
				num21 = PBG.Height - 10;
			}
			int num27 = xm;
			int num28 = num10;
			int num29 = num27;
			while (true)
			{
				int num30 = num29;
				int num5 = num28;
				if (num30 <= num5)
				{
					oPen = new Pen(Color.Blue, 1f);
					int num31 = num29 + 2;
					if (num31 > num10)
					{
						num31 = num10;
					}
					oGrafico.DrawLine(oPen, num29, num19, num31, num19);
					if (ndes == 1)
					{
						oPen = new Pen(Color.Green, 1f);
					}
					if (ndes == 2)
					{
						oPen = new Pen(Color.Gold, 1f);
					}
					if (ndes == 3)
					{
						oPen = new Pen(Color.Coral, 1f);
					}
					oGrafico.DrawLine(oPen, num29, num20, num31, num20);
					oGrafico.DrawLine(oPen, num29, num21, num31, num21);
					num29 += 6;
					continue;
				}
				break;
			}
		}
	}

	public void ColocarPunto(int pn, double rel)
	{
		checked
		{
			try
			{
				int num = 3;
				int num2 = 2;
				oPen = new Pen(Color.Red, num2);
				int num3 = (pn - 1) * cx + xm;
				int num4 = (int)Math.Round((double)(int)Math.Round((double)PBG.Height / 2.0) - rel * (double)cy);
				if (num4 < 5)
				{
					num4 = 5;
				}
				if (num4 > PBG.Height - 5)
				{
					num4 = PBG.Height - 5;
				}
				oGrafico.DrawLine(oPen, num3 - num, num4 - num, num3 + num, num4 + num);
				oGrafico.DrawLine(oPen, num3 + num, num4 - num, num3 - num, num4 + num);
				if ((xa > 0) & (ya > 0))
				{
					oPen = new Pen(Color.DarkBlue, 1f);
					oGrafico.DrawLine(oPen, xa, ya, num3, num4);
				}
				xa = num3;
				ya = num4;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void LimpiarGrafico()
	{
		PrepararGrafico(1);
	}

	public void LimpiarEstadistica()
	{
		DGVCal.Rows.Clear();
		PrepararGrafico(31);
		TBN.Text = "";
		TBInfP.Text = "";
		TBSupP.Text = "";
		TBInf2P.Text = "";
		TBSup2P.Text = "";
		TBInf3P.Text = "";
		TBSup3P.Text = "";
		TBXP.Text = "";
		TBDP.Text = "";
		TBInfF.Text = "";
		TBSupF.Text = "";
		TBInf2F.Text = "";
		TBSup2F.Text = "";
		TBInf3F.Text = "";
		TBSup3F.Text = "";
		TBXF.Text = "";
		TBDF.Text = "";
		TBInfM.Text = "";
		TBSupM.Text = "";
		TBInf2M.Text = "";
		TBSup2M.Text = "";
		TBInf3M.Text = "";
		TBSup3M.Text = "";
		TBXM.Text = "";
		TBDM.Text = "";
		TBVarA.Text = "";
		TBVarB.Text = "";
		TBVarR.Text = "";
		LSigma.Text = "";
		TBCVAmax.Text = "";
		TBSesgo.Text = "";
		TBEmax.Text = "";
		TBET.Text = "";
		if (ndes == 1)
		{
			TBInfP.BackColor = Color.OldLace;
			TBSupP.BackColor = Color.OldLace;
			TBInfF.BackColor = Color.OldLace;
			TBSupF.BackColor = Color.OldLace;
			TBInfM.BackColor = Color.OldLace;
			TBSupM.BackColor = Color.OldLace;
			TBInf2P.BackColor = Color.WhiteSmoke;
			TBSup2P.BackColor = Color.WhiteSmoke;
			TBInf2F.BackColor = Color.WhiteSmoke;
			TBSup2F.BackColor = Color.WhiteSmoke;
			TBInf2M.BackColor = Color.WhiteSmoke;
			TBSup2M.BackColor = Color.WhiteSmoke;
			TBInf3P.BackColor = Color.WhiteSmoke;
			TBSup3P.BackColor = Color.WhiteSmoke;
			TBInf3F.BackColor = Color.WhiteSmoke;
			TBSup3F.BackColor = Color.WhiteSmoke;
			TBInf3M.BackColor = Color.WhiteSmoke;
			TBSup3M.BackColor = Color.WhiteSmoke;
		}
		if (ndes == 2)
		{
			TBInfP.BackColor = Color.WhiteSmoke;
			TBSupP.BackColor = Color.WhiteSmoke;
			TBInfF.BackColor = Color.WhiteSmoke;
			TBSupF.BackColor = Color.WhiteSmoke;
			TBInfM.BackColor = Color.WhiteSmoke;
			TBSupM.BackColor = Color.WhiteSmoke;
			TBInf2P.BackColor = Color.OldLace;
			TBSup2P.BackColor = Color.OldLace;
			TBInf2F.BackColor = Color.OldLace;
			TBSup2F.BackColor = Color.OldLace;
			TBInf2M.BackColor = Color.OldLace;
			TBSup2M.BackColor = Color.OldLace;
			TBInf3P.BackColor = Color.WhiteSmoke;
			TBSup3P.BackColor = Color.WhiteSmoke;
			TBInf3F.BackColor = Color.WhiteSmoke;
			TBSup3F.BackColor = Color.WhiteSmoke;
			TBInf3M.BackColor = Color.WhiteSmoke;
			TBSup3M.BackColor = Color.WhiteSmoke;
		}
		if (ndes == 3)
		{
			TBInfP.BackColor = Color.WhiteSmoke;
			TBSupP.BackColor = Color.WhiteSmoke;
			TBInfF.BackColor = Color.WhiteSmoke;
			TBSupF.BackColor = Color.WhiteSmoke;
			TBInfM.BackColor = Color.WhiteSmoke;
			TBSupM.BackColor = Color.WhiteSmoke;
			TBInf2P.BackColor = Color.WhiteSmoke;
			TBSup2P.BackColor = Color.WhiteSmoke;
			TBInf2F.BackColor = Color.WhiteSmoke;
			TBSup2F.BackColor = Color.WhiteSmoke;
			TBInf2M.BackColor = Color.WhiteSmoke;
			TBSup2M.BackColor = Color.WhiteSmoke;
			TBInf3P.BackColor = Color.OldLace;
			TBSup3P.BackColor = Color.OldLace;
			TBInf3F.BackColor = Color.OldLace;
			TBSup3F.BackColor = Color.OldLace;
			TBInf3M.BackColor = Color.OldLace;
			TBSup3M.BackColor = Color.OldLace;
		}
	}

	public void PrepararEstadistica(string examen, string lote, int finicio, int ftermino)
	{
		TBVarB.Text = "";
		TBVarR.Text = "";
		LSigma.Text = "";
		TBCVAmax.Text = "";
		TBSesgo.Text = "";
		TBEmax.Text = "";
		TBET.Text = "";
		string cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + examen + "' AND lote= '" + lote + "' AND fecha>= " + Conversions.ToString(finicio) + " AND fecha<= " + Conversions.ToString(ftermino) + " AND habilitado= 1 ORDER BY fecha, linea";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + examen + "' AND lote= '" + lote + "'", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (ndec == 2)
					{
						TBXP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(oleDbDataReader["media"].ToString()), "####.00"));
						TBDP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(oleDbDataReader["desviacion"].ToString()), "####.00"));
						TBInfP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - Conversion.Val(TBDP.Text), "####.00"));
						TBSupP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + Conversion.Val(TBDP.Text), "####.00"));
						TBInf2P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - 2.0 * Conversion.Val(TBDP.Text), "####.00"));
						TBSup2P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + 2.0 * Conversion.Val(TBDP.Text), "####.00"));
						TBInf3P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - 3.0 * Conversion.Val(TBDP.Text), "####.00"));
						TBSup3P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + 3.0 * Conversion.Val(TBDP.Text), "####.00"));
					}
					if (ndec == 3)
					{
						TBXP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(oleDbDataReader["media"].ToString()), "####.000"));
						TBDP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(oleDbDataReader["desviacion"].ToString()), "####.000"));
						TBInfP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - Conversion.Val(TBDP.Text), "####.000"));
						TBSupP.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + Conversion.Val(TBDP.Text), "####.000"));
						TBInf2P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - 2.0 * Conversion.Val(TBDP.Text), "####.000"));
						TBSup2P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + 2.0 * Conversion.Val(TBDP.Text), "####.000"));
						TBInf3P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) - 3.0 * Conversion.Val(TBDP.Text), "####.000"));
						TBSup3P.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXP.Text) + 3.0 * Conversion.Val(TBDP.Text), "####.000"));
					}
					switch (pagina)
					{
					case 1:
					{
						int num = Conversions.ToInteger(oleDbDataReader["predeterminado"]);
						if (num > 0)
						{
							TBLimites.Text = oleDbDataReader[10 + (num - 1) * 5].ToString();
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 3])))
							{
								TBXF.Text = oleDbDataReader[10 + (num - 1) * 5 + 3].ToString();
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 4])))
							{
								TBDF.Text = oleDbDataReader[10 + (num - 1) * 5 + 4].ToString();
							}
						}
						else
						{
							TBLimites.Text = "";
						}
						break;
					}
					case 2:
					{
						int num = Conversions.ToInteger(oleDbDataReader["predeterminado"]);
						if (num > 0)
						{
							TBLimites.Text = oleDbDataReader[10 + (num - 1) * 5].ToString();
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 3])))
							{
								TBXF.Text = oleDbDataReader[10 + (num - 1) * 5 + 3].ToString();
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 4])))
							{
								TBDF.Text = oleDbDataReader[10 + (num - 1) * 5 + 4].ToString();
							}
						}
						else
						{
							TBLimites.Text = "";
						}
						break;
					}
					case 3:
					{
						if (Operators.CompareString(CBLimites.Text, "", TextCompare: false) == 0)
						{
							int num = Conversions.ToInteger(oleDbDataReader["predeterminado"]);
							if (num > 0)
							{
								CBLimites.Text = oleDbDataReader[10 + (num - 1) * 5].ToString();
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 3])))
								{
									TBXF.Text = oleDbDataReader[10 + (num - 1) * 5 + 3].ToString();
								}
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + (num - 1) * 5 + 4])))
								{
									TBDF.Text = oleDbDataReader[10 + (num - 1) * 5 + 4].ToString();
								}
							}
							break;
						}
						int num2 = 0;
						int num3;
						int num4;
						do
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + num2 * 5])) && Operators.CompareString(CBLimites.Text, oleDbDataReader[10 + num2 * 5].ToString(), TextCompare: false) == 0)
							{
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + num2 * 5 + 3])))
								{
									TBXF.Text = oleDbDataReader[10 + num2 * 5 + 3].ToString();
								}
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[10 + num2 * 5 + 4])))
								{
									TBDF.Text = oleDbDataReader[10 + num2 * 5 + 4].ToString();
								}
								break;
							}
							num2++;
							num3 = num2;
							num4 = 9;
						}
						while (num3 <= num4);
						break;
					}
					}
					if (ndec == 2)
					{
						TBInfF.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - Conversion.Val(TBDF.Text), "####.00"));
						TBSupF.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + Conversion.Val(TBDF.Text), "####.00"));
						TBInf2F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - 2.0 * Conversion.Val(TBDF.Text), "####.00"));
						TBSup2F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + 2.0 * Conversion.Val(TBDF.Text), "####.00"));
						TBInf3F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - 3.0 * Conversion.Val(TBDF.Text), "####.00"));
						TBSup3F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + 3.0 * Conversion.Val(TBDF.Text), "####.00"));
					}
					if (ndec == 3)
					{
						TBInfF.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - Conversion.Val(TBDF.Text), "####.000"));
						TBSupF.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + Conversion.Val(TBDF.Text), "####.000"));
						TBInf2F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - 2.0 * Conversion.Val(TBDF.Text), "####.000"));
						TBSup2F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + 2.0 * Conversion.Val(TBDF.Text), "####.000"));
						TBInf3F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) - 3.0 * Conversion.Val(TBDF.Text), "####.000"));
						TBSup3F.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXF.Text) + 3.0 * Conversion.Val(TBDF.Text), "####.000"));
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					TSPB.Value = 10;
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM controlesrefL WHERE examen= '" + examen + "' AND tipo= 'R'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							oleDbDataReader3.Read();
							if (Versioned.IsNumeric(oleDbDataReader3["cvbmin"].ToString()) & Versioned.IsNumeric(oleDbDataReader3["cvbmax"].ToString()))
							{
								double num5 = (Conversion.Val(RuntimeHelpers.GetObjectValue(oleDbDataReader3["cvbmin"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(oleDbDataReader3["cvbmax"]))) / 2.0;
								double num6 = Conversions.ToDouble(Desviacion2P(oleDbDataReader3["cvbmin"].ToString(), oleDbDataReader3["cvbmax"].ToString()));
								if (num5 > 0.0)
								{
									TBVarB.Text = Class4.PuntoDe(Strings.Format(num6 / num5 * 100.0, "###.000"));
								}
							}
							TBCVAmax.Text = oleDbDataReader3["cvamax"].ToString();
							TBEmax.Text = oleDbDataReader3["errormax"].ToString();
						}
					}
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM controlesrefL WHERE examen= '" + examen + "' AND tipo= 'S' AND finicio<= " + Conversions.ToString(finicio) + " ORDER BY finicio DESC", oleDbConnection4);
					using (oleDbConnection4)
					{
						oleDbConnection4.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
						if (oleDbDataReader4.HasRows)
						{
							oleDbDataReader4.Read();
							TBSesgo.Text = oleDbDataReader4["valor"].ToString();
						}
					}
					int num7 = 1;
					DGVCal.Rows.Clear();
					int num8 = 0;
					string[] array = default;
					string[] array2 = default;
					string[] array3 = default;
					string[] array4 = default;
					while (oleDbDataReader2.Read())
					{
						bool flag = true;
						if (Conversions.ToInteger(oleDbDataReader2["habilitado"]) == 0)
						{
							flag = false;
						}
						if (RBTd.Checked)
						{
							DGVCal.Rows.Add(num7.ToString(), Class4.FechaLegible(oleDbDataReader2["fecha"].ToString()), oleDbDataReader2["valor"].ToString(), oleDbDataReader2["obs"].ToString(), oleDbDataReader2["linea"].ToString(), "", "", flag, "-");
							num7++;
						}
						else
						{
							array = (string[])Utils.CopyArray(array, new string[num8 + 1]);
							array2 = (string[])Utils.CopyArray(array2, new string[num8 + 1]);
							array3 = (string[])Utils.CopyArray(array3, new string[num8 + 1]);
							array4 = (string[])Utils.CopyArray(array4, new string[num8 + 1]);
							array[num8] = oleDbDataReader2["fecha"].ToString();
							array2[num8] = oleDbDataReader2["valor"].ToString();
							array3[num8] = oleDbDataReader2["obs"].ToString();
							array4[num8] = oleDbDataReader2["linea"].ToString();
							num8++;
						}
					}
					if (!RBTd.Checked)
					{
						array = (string[])Utils.CopyArray(array, new string[num8 + 1]);
						array2 = (string[])Utils.CopyArray(array2, new string[num8 + 1]);
						array3 = (string[])Utils.CopyArray(array3, new string[num8 + 1]);
						array4 = (string[])Utils.CopyArray(array4, new string[num8 + 1]);
						array[num8] = "";
						array4[num8] = "";
						array2[num8] = "";
						string text = "";
						double num9 = 0.0;
						int num10 = 0;
						int num11 = num8;
						int num12 = 0;
						string text2 = default;
						string text3 = default;
						while (true)
						{
							int num13 = num12;
							int num4 = num11;
							if (num13 > num4)
							{
								break;
							}
							if ((Operators.CompareString(array[num12], text, TextCompare: false) != 0) & (Operators.CompareString(text, "", TextCompare: false) != 0))
							{
								if (RBUd.Checked & (num10 > 1))
								{
									text2 = array2[num12 - 1];
									text3 = array4[num12 - 1];
								}
								if (RBXd.Checked & (num10 > 1))
								{
									text2 = Class4.PuntoDe((num9 / (double)num10).ToString("####0.0"));
									text3 = "0";
								}
								DGVCal.Rows.Add(num7.ToString(), Class4.FechaLegible(array[num12 - 1]), text2, array3[num12 - 1], text3, "", "", true, "");
								num7++;
								num9 = 0.0;
								num10 = 0;
							}
							if (Versioned.IsNumeric(array2[num12]))
							{
								num9 += Conversion.Val(array2[num12]);
							}
							num10++;
							text = array[num12];
							if (num10 == 1)
							{
								text2 = array2[num12];
								text3 = array4[num12];
							}
							num12++;
						}
					}
					num7--;
					TBN.Text = num7.ToString();
				}
			}
			TSPB.Value = 40;
			double num14 = 0.0;
			int num15 = DGVCal.Rows.Count - 1;
			int num16 = 0;
			while (true)
			{
				int num17 = num16;
				int num4 = num15;
				if (num17 > num4)
				{
					break;
				}
				double num18 = Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num16].Cells[2].Value));
				num14 += num18;
				num16++;
			}
			if (ndec == 2)
			{
				TBXM.Text = Class4.PuntoDe(Strings.Format(num14 / (double)DGVCal.Rows.Count, "####.00"));
			}
			if (ndec == 3)
			{
				TBXM.Text = Class4.PuntoDe(Strings.Format(num14 / (double)DGVCal.Rows.Count, "####.000"));
			}
			TBDM.Text = Class4.PuntoDe(DesviacionNP());
			if (ndec == 2)
			{
				TBSupM.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + Conversion.Val(TBDM.Text), "####.00"));
				TBInfM.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - Conversion.Val(TBDM.Text), "####.00"));
				TBSup2M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + 2.0 * Conversion.Val(TBDM.Text), "####.00"));
				TBInf2M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - 2.0 * Conversion.Val(TBDM.Text), "####.00"));
				TBSup3M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + 3.0 * Conversion.Val(TBDM.Text), "####.00"));
				TBInf3M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - 3.0 * Conversion.Val(TBDM.Text), "####.00"));
			}
			if (ndec == 3)
			{
				TBSupM.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + Conversion.Val(TBDM.Text), "####.000"));
				TBInfM.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - Conversion.Val(TBDM.Text), "####.000"));
				TBSup2M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + 2.0 * Conversion.Val(TBDM.Text), "####.000"));
				TBInf2M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - 2.0 * Conversion.Val(TBDM.Text), "####.000"));
				TBSup3M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) + 3.0 * Conversion.Val(TBDM.Text), "####.000"));
				TBInf3M.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBXM.Text) - 3.0 * Conversion.Val(TBDM.Text), "####.000"));
			}
			double num19 = default;
			double num20 = default;
			double num21 = default;
			double num22 = default;
			if (RBM.Checked)
			{
				num19 = Conversion.Val(TBXM.Text);
				num20 = Conversion.Val(TBDM.Text);
				num21 = Conversion.Val(TBXM.Text);
				num22 = Conversion.Val(TBDM.Text);
			}
			if (RBP.Checked)
			{
				num19 = Conversion.Val(TBXP.Text);
				num20 = Conversion.Val(TBDP.Text);
				num21 = Conversion.Val(TBXP.Text);
				num22 = Conversion.Val(TBDP.Text);
			}
			if (RBF.Checked)
			{
				num19 = Conversion.Val(TBXF.Text);
				num20 = Conversion.Val(TBDF.Text);
				num21 = Conversion.Val(TBXF.Text);
				num22 = Conversion.Val(TBDF.Text);
			}
			if (num21 != 0.0)
			{
				TBVarA.Text = Class4.PuntoDe(Strings.Format(num22 / num21 * 100.0, "###.000"));
			}
			if (Versioned.IsNumeric(TBVarA.Text) & Versioned.IsNumeric(TBSesgo.Text))
			{
				TBET.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBVarA.Text) * 1.65 + Conversion.Val(TBSesgo.Text), "###.00"));
			}
			if (Versioned.IsNumeric(TBEmax.Text) & Versioned.IsNumeric(TBET.Text))
			{
				if (Conversion.Val(TBET.Text) > Conversion.Val(TBEmax.Text))
				{
					TBET.BackColor = Color.Orange;
				}
				if (Conversion.Val(TBET.Text) == Conversion.Val(TBEmax.Text))
				{
					TBET.BackColor = Color.Yellow;
				}
				if (Conversion.Val(TBET.Text) < Conversion.Val(TBEmax.Text))
				{
					TBET.BackColor = Color.LightGreen;
				}
			}
			else
			{
				TBET.BackColor = Color.LightGray;
			}
			if (Operators.CompareString(TBVarB.Text, "", TextCompare: false) != 0 && Conversion.Val(TBVarB.Text) != 0.0)
			{
				TBVarR.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(TBVarA.Text) / Conversion.Val(TBVarB.Text), "####.000"));
				if (Conversion.Val(TBVarR.Text) > 2.0)
				{
					LSigma.Text = "no conforme";
				}
				if ((Conversion.Val(TBVarR.Text) > 1.0) & (Conversion.Val(TBVarR.Text) <= 2.0))
				{
					LSigma.Text = "alerta";
				}
				if ((Conversion.Val(TBVarR.Text) > 0.25) & (Conversion.Val(TBVarR.Text) <= 1.0))
				{
					LSigma.Text = "aceptable";
				}
				if (Conversion.Val(TBVarR.Text) < 0.25)
				{
					LSigma.Text = "Tonks";
				}
				if (Conversion.Val(TBVarR.Text) < 0.12)
				{
					LSigma.Text = "Aspen";
				}
				if (Conversion.Val(TBVarR.Text) < 0.04)
				{
					LSigma.Text = "6 Sigma";
				}
			}
			TSPB.Value = 60;
			if (Versioned.IsNumeric(TBN.Text))
			{
				int num23 = Conversions.ToInteger(TBN.Text);
				string mref = "";
				string dref = "";
				string mref2 = "";
				string dref2 = "";
				if (CHRefP.Checked & !CHRefF.Checked & !CHRefM.Checked)
				{
					mref = TBXP.Text;
					dref = TBDP.Text;
				}
				if (!CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
				{
					mref = TBXF.Text;
					dref = TBDF.Text;
				}
				if (!CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
				{
					mref = TBXM.Text;
					dref = TBDM.Text;
				}
				if (CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
				{
					mref = TBXP.Text;
					dref = TBDP.Text;
					mref2 = TBXM.Text;
					dref2 = TBDM.Text;
				}
				if (CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
				{
					mref = TBXP.Text;
					dref = TBDP.Text;
					mref2 = TBXF.Text;
					dref2 = TBDF.Text;
				}
				if (!CHRefP.Checked & CHRefF.Checked & CHRefM.Checked)
				{
					mref = TBXF.Text;
					dref = TBDF.Text;
					mref2 = TBXM.Text;
					dref2 = TBDM.Text;
				}
				PrepararLineas();
				if (num23 > 1)
				{
					PrepararGrafico(num23, mref, dref, mref2, dref2);
				}
				else
				{
					LimpiarGrafico();
				}
			}
			int count = DGVCal.Rows.Count;
			int num24 = 1;
			while (true)
			{
				int num25 = num24;
				int num4 = count;
				if (num25 > num4)
				{
					break;
				}
				double num26 = Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num24 - 1].Cells[2].Value));
				double rel = (num26 - num19) / num20;
				ColocarPunto(num24, rel);
				num24++;
			}
			TSPB.Value = 70;
			int num27 = 0;
			int num28 = 0;
			int num29 = 0;
			int num30 = 0;
			int num31 = 0;
			int num32 = 0;
			int num33 = 0;
			int num34 = 0;
			int num35 = 0;
			int num36 = 0;
			int num37 = 0;
			int num38 = 0;
			string inputStr = default;
			string inputStr2 = default;
			string inputStr3 = default;
			string inputStr4 = default;
			string inputStr5 = default;
			string inputStr6 = default;
			if (RBP.Checked)
			{
				inputStr = TBInfP.Text;
				inputStr2 = TBSupP.Text;
				inputStr3 = TBInf2P.Text;
				inputStr4 = TBSup2P.Text;
				inputStr5 = TBInf3P.Text;
				inputStr6 = TBSup3P.Text;
			}
			if (RBF.Checked)
			{
				inputStr = TBInfF.Text;
				inputStr2 = TBSupF.Text;
				inputStr3 = TBInf2F.Text;
				inputStr4 = TBSup2F.Text;
				inputStr5 = TBInf3F.Text;
				inputStr6 = TBSup3F.Text;
			}
			if (RBM.Checked)
			{
				inputStr = TBInfM.Text;
				inputStr2 = TBSupM.Text;
				inputStr3 = TBInf2M.Text;
				inputStr4 = TBSup2M.Text;
				inputStr5 = TBInf3M.Text;
				inputStr6 = TBSup3M.Text;
			}
			double num39 = 0.0;
			int count2 = DGVCal.Rows.Count;
			int num40 = 1;
			double num43 = default;
			while (true)
			{
				int num41 = num40;
				int num4 = count2;
				if (num41 > num4)
				{
					break;
				}
				double num42 = Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num40 - 1].Cells[2].Value));
				string text4 = "";
				if ((num42 > Conversion.Val(inputStr6)) | (num42 < Conversion.Val(inputStr5)))
				{
					text4 = "1/3s ";
				}
				if (num42 > Conversion.Val(inputStr4))
				{
					if ((num27 > 0) & (num27 == num40 - 1))
					{
						text4 += "2/2s+ ";
					}
					num27 = num40;
				}
				if (num42 < Conversion.Val(inputStr3))
				{
					if ((num28 > 0) & (num28 == num40 - 1))
					{
						text4 += "2/2s- ";
					}
					num28 = num40;
				}
				if ((num42 > Conversion.Val(inputStr4)) | (num42 < Conversion.Val(inputStr3)))
				{
					if (num42 > Conversion.Val(inputStr4))
					{
						if ((num30 > 0) & (num30 == num40 - 1))
						{
							text4 += "r/4s+ ";
						}
						num29 = num40;
					}
					if (num42 < Conversion.Val(inputStr3))
					{
						if ((num29 > 0) & (num29 == num40 - 1))
						{
							text4 += "r/4s- ";
						}
						num30 = num40;
					}
				}
				if (num42 > Conversion.Val(inputStr2))
				{
					if (num31 == num40 - 1)
					{
						num35++;
						if (num35 == 4)
						{
							text4 += "4/1s+ ";
						}
					}
					else
					{
						num35 = 1;
					}
					num31 = num40;
				}
				if (num42 < Conversion.Val(inputStr))
				{
					if (num32 == num40 - 1)
					{
						num36++;
						if (num36 == 4)
						{
							text4 += "4/1s- ";
						}
					}
					else
					{
						num36 = 1;
					}
					num32 = num40;
				}
				if (num42 > num19)
				{
					if (num33 == num40 - 1)
					{
						num37++;
						if (num37 == 10)
						{
							text4 += "10/x+ ";
						}
					}
					else
					{
						num37 = 1;
					}
					num33 = num40;
				}
				if (num42 < num19)
				{
					if (num34 == num40 - 1)
					{
						num38++;
						if (num38 == 10)
						{
							text4 += "10/x- ";
						}
					}
					else
					{
						num38 = 1;
					}
					num34 = num40;
				}
				string value = "";
				if ((num42 < Conversion.Val(inputStr)) | (num42 > Conversion.Val(inputStr2)))
				{
					if (num42 < Conversion.Val(inputStr))
					{
						num43 = num42 - Conversion.Val(inputStr);
					}
					if (num42 > Conversion.Val(inputStr2))
					{
						num43 = num42 - Conversion.Val(inputStr2);
					}
					if (num39 == 0.0)
					{
						num39 = num43;
						value = "(" + Class4.PuntoDe(Strings.Format(num39, "####.000")) + ") cusum inicial";
					}
					else if (((num39 < 0.0) & (num39 + num43 > 0.0)) | ((num39 > 0.0) & (num39 + num43 < 0.0)))
					{
						value = "(" + Class4.PuntoDe(Strings.Format(num39 + num43, "####.000")) + ") cusum final";
						num39 = 0.0;
					}
					else
					{
						num39 += num43;
						if (Math.Abs(num39) > Conversion.Val(TBDP.Text) * 2.7)
						{
							value = "(" + Class4.PuntoDe(Strings.Format(num39, "####.000")) + ") control fuera";
							num39 = 0.0;
						}
					}
				}
				if (Operators.CompareString(text4, "", TextCompare: false) == 0)
				{
					DGVCal.Rows[num40 - 1].Cells[5].Value = "normal";
				}
				else
				{
					DGVCal.Rows[num40 - 1].Cells[5].Value = "excede " + text4;
				}
				DGVCal.Rows[num40 - 1].Cells[6].Value = value;
				num40++;
			}
			TSPB.Value = 100;
			TSPB.Value = 0;
		}
	}

	public void GenerarPlanilla()
	{
		if (!Versioned.IsNumeric(TBN.Text))
		{
			return;
		}
		string text = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
		string text2 = default;
		string text3 = default;
		string text4 = default;
		string text5 = default;
		string text6 = default;
		switch (pagina)
		{
		case 1:
			text2 = Strings.Format(DTPDesdeGS.Value.Day, "00") + "." + Strings.Format(DTPDesdeGS.Value.Month, "00") + "." + DTPDesdeGS.Value.Year;
			text3 = Strings.Format(DTPHastaGS.Value.Day, "00") + "." + Strings.Format(DTPHastaGS.Value.Month, "00") + "." + DTPHastaGS.Value.Year;
			text4 = TBExamenGS.Text;
			text5 = TBLoteGS.Text;
			text6 = TBNivelGS.Text;
			break;
		case 2:
			text2 = Strings.Format(DTPDesdeGL.Value.Day, "00") + "." + Strings.Format(DTPDesdeGL.Value.Month, "00") + "." + DTPDesdeGL.Value.Year;
			text3 = Strings.Format(DTPHastaGL.Value.Day, "00") + "." + Strings.Format(DTPHastaGL.Value.Month, "00") + "." + DTPHastaGL.Value.Year;
			text4 = TBExamenGL.Text;
			text5 = CBLoteGL.Text;
			text6 = TBNivelGL.Text;
			break;
		case 3:
			text2 = Strings.Format(DTPDesdeI.Value.Day, "00") + "." + Strings.Format(DTPDesdeI.Value.Month, "00") + "." + DTPDesdeI.Value.Year;
			text3 = Strings.Format(DTPHastaI.Value.Day, "00") + "." + Strings.Format(DTPHastaI.Value.Month, "00") + "." + DTPHastaI.Value.Year;
			text4 = CBExamen.Text;
			text5 = LoteDe(CBLoteI.Text);
			text6 = TBNivelI.Text;
			break;
		}
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Add(Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		worksheet.Cells[1, 1] = "Análisis Estadístico de " + text4 + " Control " + text6;
		worksheet.Cells[2, 1] = "de Lote " + text5 + " entre el " + text2 + " y el " + text3;
		worksheet.Cells[5, 3] = "Muestras (N)";
		((_Worksheet)worksheet).get_Range((object)"c5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 4] = TBN.Text;
		worksheet.Cells[6, 3] = "Límites";
		((_Worksheet)worksheet).get_Range((object)"c6", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[7, 3] = "Media (X)";
		((_Worksheet)worksheet).get_Range((object)"c7", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[8, 3] = "Desviación (S)";
		((_Worksheet)worksheet).get_Range((object)"c8", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[9, 3] = "X+S";
		((_Worksheet)worksheet).get_Range((object)"c9", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[10, 3] = "X-S";
		((_Worksheet)worksheet).get_Range((object)"c10", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[11, 3] = "X+2S";
		((_Worksheet)worksheet).get_Range((object)"c11", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[12, 3] = "X-2S";
		((_Worksheet)worksheet).get_Range((object)"c12", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[13, 3] = "X+3S";
		((_Worksheet)worksheet).get_Range((object)"c13", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[14, 3] = "X-3S";
		((_Worksheet)worksheet).get_Range((object)"c14", (object)Missing.Value).Font.Italic = true;
		if (RBP.Checked)
		{
			worksheet.Cells[6, 4] = "Proveedor";
			((_Worksheet)worksheet).get_Range((object)"d6", (object)Missing.Value).Font.Italic = true;
			worksheet.Cells[7, 4] = TBXP.Text;
			worksheet.Cells[8, 4] = TBDP.Text;
			worksheet.Cells[9, 4] = TBSupP.Text;
			if (ndes == 1)
			{
				worksheet.Cells[9, 5] = "(superior)";
			}
			worksheet.Cells[10, 4] = TBInfP.Text;
			if (ndes == 1)
			{
				worksheet.Cells[10, 5] = "(inferior)";
			}
			worksheet.Cells[11, 4] = TBSup2P.Text;
			if (ndes == 2)
			{
				worksheet.Cells[11, 5] = "(superior)";
			}
			worksheet.Cells[12, 4] = TBInf2P.Text;
			if (ndes == 2)
			{
				worksheet.Cells[12, 5] = "(inferior)";
			}
			worksheet.Cells[13, 4] = TBSup3P.Text;
			if (ndes == 3)
			{
				worksheet.Cells[13, 5] = "(superior)";
			}
			worksheet.Cells[14, 4] = TBInf3P.Text;
			if (ndes == 3)
			{
				worksheet.Cells[14, 5] = "(inferior)";
			}
		}
		if (RBF.Checked)
		{
			worksheet.Cells[6, 4] = CBLimites.Text;
			((_Worksheet)worksheet).get_Range((object)"d6", (object)Missing.Value).Font.Italic = true;
			worksheet.Cells[7, 4] = TBXF.Text;
			worksheet.Cells[8, 4] = TBDF.Text;
			worksheet.Cells[9, 4] = TBSupF.Text;
			if (ndes == 1)
			{
				worksheet.Cells[9, 5] = "(superior)";
			}
			worksheet.Cells[10, 4] = TBInfF.Text;
			if (ndes == 1)
			{
				worksheet.Cells[10, 5] = "(inferior)";
			}
			worksheet.Cells[11, 4] = TBSup2F.Text;
			if (ndes == 2)
			{
				worksheet.Cells[11, 5] = "(superior)";
			}
			worksheet.Cells[12, 4] = TBInf2F.Text;
			if (ndes == 2)
			{
				worksheet.Cells[12, 5] = "(inferior)";
			}
			worksheet.Cells[13, 4] = TBSup3F.Text;
			if (ndes == 3)
			{
				worksheet.Cells[13, 5] = "(superior)";
			}
			worksheet.Cells[14, 4] = TBInf3F.Text;
			if (ndes == 3)
			{
				worksheet.Cells[14, 5] = "(inferior)";
			}
		}
		if (RBM.Checked)
		{
			worksheet.Cells[6, 4] = "Variables";
			((_Worksheet)worksheet).get_Range((object)"d6", (object)Missing.Value).Font.Italic = true;
			worksheet.Cells[7, 4] = TBXM.Text;
			worksheet.Cells[8, 4] = TBDM.Text;
			worksheet.Cells[9, 4] = TBSupM.Text;
			if (ndes == 1)
			{
				worksheet.Cells[9, 5] = "(superior)";
			}
			worksheet.Cells[10, 4] = TBInfM.Text;
			if (ndes == 1)
			{
				worksheet.Cells[10, 5] = "(inferior)";
			}
			worksheet.Cells[11, 4] = TBSup2M.Text;
			if (ndes == 2)
			{
				worksheet.Cells[11, 5] = "(superior)";
			}
			worksheet.Cells[12, 4] = TBInf2M.Text;
			if (ndes == 2)
			{
				worksheet.Cells[12, 5] = "(inferior)";
			}
			worksheet.Cells[13, 4] = TBSup3M.Text;
			if (ndes == 3)
			{
				worksheet.Cells[13, 5] = "(superior)";
			}
			worksheet.Cells[14, 4] = TBInf3M.Text;
			if (ndes == 3)
			{
				worksheet.Cells[14, 5] = "(inferior)";
			}
		}
		worksheet.Cells[17, 3] = "Coef. Var. Analítico";
		((_Worksheet)worksheet).get_Range((object)"c17", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[17, 5] = TBVarA.Text;
		worksheet.Cells[18, 3] = "Coef. Var. Biológico";
		((_Worksheet)worksheet).get_Range((object)"c18", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[18, 5] = TBVarB.Text;
		worksheet.Cells[19, 3] = "Coef. Var. Relativo";
		((_Worksheet)worksheet).get_Range((object)"c19", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[19, 5] = TBVarR.Text;
		worksheet.Cells[19, 6] = LSigma.Text;
		worksheet.Cells[21, 3] = "a.";
		((_Worksheet)worksheet).get_Range((object)"d21", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[21, 5] = TBCVAmax.Text;
		worksheet.Cells[22, 3] = "Sesgo aceptado";
		((_Worksheet)worksheet).get_Range((object)"c22", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[22, 5] = TBSesgo.Text;
		worksheet.Cells[23, 3] = "Error Total aceptado";
		((_Worksheet)worksheet).get_Range((object)"c23", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[23, 5] = TBEmax.Text;
		worksheet.Cells[24, 3] = "Error Total calculado";
		((_Worksheet)worksheet).get_Range((object)"c24", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[24, 5] = TBET.Text;
		worksheet.Cells[29, 3] = "Registro de Controles";
		worksheet.Cells[30, 3] = "Muestra";
		((_Worksheet)worksheet).get_Range((object)"c30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 4] = "Fecha";
		((_Worksheet)worksheet).get_Range((object)"d30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 5] = "Valor";
		((_Worksheet)worksheet).get_Range((object)"e30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 6] = "Comentario";
		((_Worksheet)worksheet).get_Range((object)"f30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 7] = "#";
		((_Worksheet)worksheet).get_Range((object)"g30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 8] = "Westgard";
		((_Worksheet)worksheet).get_Range((object)"h30", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[30, 9] = "CuSum";
		((_Worksheet)worksheet).get_Range((object)"i30", (object)Missing.Value).Font.Italic = true;
		checked
		{
			int num = DGVCal.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				worksheet.Cells[31 + num2, 3] = Operators.ConcatenateObject(DGVCal.Rows[num2].Cells[0].Value, ".-");
				worksheet.Cells[31 + num2, 4] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[1].Value);
				worksheet.Cells[31 + num2, 5] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[2].Value);
				worksheet.Cells[31 + num2, 6] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[3].Value);
				worksheet.Cells[31 + num2, 7] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[4].Value);
				worksheet.Cells[31 + num2, 8] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[5].Value);
				worksheet.Cells[31 + num2, 9] = RuntimeHelpers.GetObjectValue(DGVCal.Rows[num2].Cells[6].Value);
				num2++;
			}
			worksheet.Application.Visible = true;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\nobel1.0\\informes\\controldecalidad" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\neolab2.0\\informes\\controldecalidad" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
		}
	}

	public void Imprimir(int p, string mref1 = "", string dref1 = "", string mref2 = "", string dref2 = "")
	{
		string text = default;
		string text2 = default;
		string text3 = default;
		string text4 = default;
		string text5 = default;
		switch (pagina)
		{
		case 1:
			text = Strings.Format(DTPDesdeGS.Value.Day, "00") + "." + Strings.Format(DTPDesdeGS.Value.Month, "00") + "." + DTPDesdeGS.Value.Year;
			text2 = Strings.Format(DTPHastaGS.Value.Day, "00") + "." + Strings.Format(DTPHastaGS.Value.Month, "00") + "." + DTPHastaGS.Value.Year;
			text3 = TBExamenGS.Text;
			text4 = TBLoteGS.Text;
			text5 = TBNivelGS.Text;
			break;
		case 2:
			text = Strings.Format(DTPDesdeGL.Value.Day, "00") + "." + Strings.Format(DTPDesdeGL.Value.Month, "00") + "." + DTPDesdeGL.Value.Year;
			text2 = Strings.Format(DTPHastaGL.Value.Day, "00") + "." + Strings.Format(DTPHastaGL.Value.Month, "00") + "." + DTPHastaGL.Value.Year;
			text3 = TBExamenGL.Text;
			text4 = CBLoteGL.Text;
			text5 = TBNivelGL.Text;
			break;
		case 3:
			text = Strings.Format(DTPDesdeI.Value.Day, "00") + "." + Strings.Format(DTPDesdeI.Value.Month, "00") + "." + DTPDesdeI.Value.Year;
			text2 = Strings.Format(DTPHastaI.Value.Day, "00") + "." + Strings.Format(DTPHastaI.Value.Month, "00") + "." + DTPHastaI.Value.Year;
			text3 = CBExamen.Text;
			text4 = LoteDe(CBLoteI.Text);
			text5 = TBNivelI.Text;
			break;
		}
		string text6 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + DateAndTime.Now.Year;
		PdfDocument pdfDocument = new PdfDocument();
		PdfPage page = pdfDocument.AddPage();
		XGraphics xGraphics = XGraphics.FromPdfPage(page);
		XFont font = new XFont("Tahoma", 8.0, XFontStyle.Regular);
		XFont font2 = new XFont("Verdana", 8.0, XFontStyle.Italic);
		XFont font3 = new XFont("Verdana", 10.0, XFontStyle.Regular);
		XFont xFont = new XFont("Verdana", 9.0, XFontStyle.Regular);
		XFont xFont2 = new XFont("Verdana", 9.0, XFontStyle.Bold);
		XFont xFont3 = new XFont("Verdana", 9.0, XFontStyle.Italic);
		oPen = new Pen(Color.Black, 0.5f);
		int num = 30;
		int num2 = 20;
		XGraphics xGraphics2 = xGraphics;
		string s = "Análisis Estadístico de " + text3 + " Control " + text5;
		XSolidBrush black = XBrushes.Black;
		checked
		{
			XPoint point = new XPoint(num + 270, num2);
			xGraphics2.DrawString(s, font3, black, point, XStringFormat.TopCenter);
			num2 += 12;
			XGraphics xGraphics3 = xGraphics;
			string s2 = "de Lote " + text4 + " entre el " + text + " y el " + text2;
			XSolidBrush black2 = XBrushes.Black;
			point = new XPoint(num + 270, num2);
			xGraphics3.DrawString(s2, font3, black2, point, XStringFormat.TopCenter);
			xGraphics.DrawLine(oPen, num, num2 + 15, num + 520, num2 + 15);
			num2 += 50;
			int num3 = 525;
			int num4 = 200;
			xm = 50;
			ym = 15;
			xGraphics.DrawRectangle(oPen, num, num2, num3, num4);
			xGraphics.DrawLine(oPen, num + xm, num2 + ym, num + xm, num2 + num4 - ym);
			oPen = new Pen(Color.Gray, 0.5f);
			cx = (int)Math.Round((double)(num3 - xm * 2) / (double)(p - 1));
			int num5 = 0;
			int num6 = p - 1;
			int num7 = 1;
			while (true)
			{
				int num8 = num7;
				int num9 = num6;
				if (num8 > num9)
				{
					break;
				}
				xGraphics.DrawLine(oPen, num + xm + cx * num7, num2 + ym, num + xm + cx * num7, num2 + num4 - ym);
				if (xm + cx * num7 > num5)
				{
					num5 = xm + cx * num7;
				}
				num7++;
			}
			if (p < 30)
			{
				int num10 = 1;
				while (true)
				{
					int num11 = num10;
					int num9 = p;
					if (num11 <= num9)
					{
						if (num10 < 10)
						{
							xGraphics.DrawString(num10.ToString(), font, oBrushTxt, num + xm + cx * (num10 - 1) - 1, (double)(num2 + num4) - (double)ym / 2.0);
							xGraphics.DrawString(num10.ToString(), font, oBrushTxt, num + xm + cx * (num10 - 1) - 1, num2 + 10);
						}
						else
						{
							xGraphics.DrawString(num10.ToString(), font, oBrushTxt, num + xm + cx * (num10 - 1) - 3, (double)(num2 + num4) - (double)ym / 2.0);
							xGraphics.DrawString(num10.ToString(), font, oBrushTxt, num + xm + cx * (num10 - 1) - 3, num2 + 10);
						}
						num10++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num12 = 1;
				while (true)
				{
					int num13 = num12;
					int num9 = p;
					if (num13 > num9)
					{
						break;
					}
					if (num12 == 1)
					{
						xGraphics.DrawString(num12.ToString(), font, oBrushTxt, num + xm + cx * (num12 - 1) - 1, (double)(num2 + num4) - (double)ym / 2.0);
						xGraphics.DrawString(num12.ToString(), font, oBrushTxt, num + xm + cx * (num12 - 1) - 1, num2 + 10);
					}
					else if (num12 < 10)
					{
						xGraphics.DrawString((num12 - 1).ToString(), font, oBrushTxt, num + xm + cx * (num12 - 2) - 1, (double)(num2 + num4) - (double)ym / 2.0);
						xGraphics.DrawString((num12 - 1).ToString(), font, oBrushTxt, num + xm + cx * (num12 - 2) - 1, num2 + 10);
					}
					else
					{
						xGraphics.DrawString((num12 - 1).ToString(), font, oBrushTxt, num + xm + cx * (num12 - 2) - 3, (double)(num2 + num4) - (double)ym / 2.0);
						xGraphics.DrawString((num12 - 1).ToString(), font, oBrushTxt, num + xm + cx * (num12 - 2) - 3, num2 + 10);
					}
					num12 += 5;
				}
			}
			oPen = new Pen(Color.Blue, 0.5f);
			int num14 = num5;
			int num15 = (int)Math.Round((double)num4 / 2.0);
			xGraphics.DrawLine(oPen, num + xm, num2 + num15, num + num14, num2 + num15);
			xGraphics.DrawString("X", font, oBrushTxt, num + xm - 45, num2 + num15);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBXP.Text, font, oBrushTxt, num + num14 + 5, num2 + num15);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBXF.Text, font, oBrushTxt, num + num14 + 5, num2 + num15);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBXM.Text, font, oBrushTxt, num + num14 + 5, num2 + num15);
			}
			cy = (int)Math.Round((double)(num4 - ym * 2) / 8.0);
			oPen = new Pen(Color.Green, 0.5f);
			int num16 = (int)Math.Round((double)num4 / 2.0) - cy;
			xGraphics.DrawLine(oPen, num + xm, num2 + num16, num + num14, num2 + num16);
			xGraphics.DrawString("X + S", font, oBrushTxt, num + xm - 45, num2 + num16);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBSupP.Text, font, oBrushTxt, num + num14 + 5, num2 + num16);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBSupF.Text, font, oBrushTxt, num + num14 + 5, num2 + num16);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBSupM.Text, font, oBrushTxt, num + num14 + 5, num2 + num16);
			}
			int num17 = (int)Math.Round((double)num4 / 2.0) + cy;
			xGraphics.DrawLine(oPen, num + xm, num2 + num17, num + num14, num2 + num17);
			xGraphics.DrawString("X - S", font, oBrushTxt, num + xm - 45, num2 + num17);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBInfP.Text, font, oBrushTxt, num + num14 + 5, num2 + num17);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBInfF.Text, font, oBrushTxt, num + num14 + 5, num2 + num17);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBInfM.Text, font, oBrushTxt, num + num14 + 5, num2 + num17);
			}
			oPen = new Pen(Color.Gold, 0.5f);
			int num18 = (int)Math.Round((double)num4 / 2.0) - cy * 2;
			xGraphics.DrawLine(oPen, num + xm, num2 + num18, num + num14, num2 + num18);
			xGraphics.DrawString("X + 2S", font, oBrushTxt, num + xm - 45, num2 + num18);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBSup2P.Text, font, oBrushTxt, num + num14 + 5, num2 + num18);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBSup2F.Text, font, oBrushTxt, num + num14 + 5, num2 + num18);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBSup2M.Text, font, oBrushTxt, num + num14 + 5, num2 + num18);
			}
			int num19 = (int)Math.Round((double)num4 / 2.0) + cy * 2;
			xGraphics.DrawLine(oPen, num + xm, num2 + num19, num + num14, num2 + num19);
			xGraphics.DrawString("X - 2S", font, oBrushTxt, num + xm - 45, num2 + num19);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBInf2P.Text, font, oBrushTxt, num + num14 + 5, num2 + num19);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBInf2F.Text, font, oBrushTxt, num + num14 + 5, num2 + num19);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBInf2M.Text, font, oBrushTxt, num + num14 + 5, num2 + num19);
			}
			oPen = new Pen(Color.Coral, 0.5f);
			int num20 = (int)Math.Round((double)num4 / 2.0) - cy * 3;
			xGraphics.DrawLine(oPen, num + xm, num2 + num20, num + num14, num2 + num20);
			xGraphics.DrawString("X + 3S", font, oBrushTxt, num + xm - 45, num2 + num20);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBSup3P.Text, font, oBrushTxt, num + num14 + 5, num2 + num20);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBSup3F.Text, font, oBrushTxt, num + num14 + 5, num2 + num20);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBSup3M.Text, font, oBrushTxt, num + num14 + 5, num2 + num20);
			}
			int num21 = (int)Math.Round((double)num4 / 2.0) + cy * 3;
			xGraphics.DrawLine(oPen, num + xm, num2 + num21, num + num14, num2 + num21);
			xGraphics.DrawString("X - 3S", font, oBrushTxt, num + xm - 45, num2 + num21);
			if (RBP.Checked)
			{
				xGraphics.DrawString(TBInf3P.Text, font, oBrushTxt, num + num14 + 5, num2 + num21);
			}
			if (RBF.Checked)
			{
				xGraphics.DrawString(TBInf3F.Text, font, oBrushTxt, num + num14 + 5, num2 + num21);
			}
			if (RBM.Checked)
			{
				xGraphics.DrawString(TBInf3M.Text, font, oBrushTxt, num + num14 + 5, num2 + num21);
			}
			int num23 = default;
			int num24 = default;
			int num25 = default;
			if (Versioned.IsNumeric(mref1) & Versioned.IsNumeric(dref1))
			{
				if (RBP.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDP.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - Conversion.Val(TBXP.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXP.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXP.Text)));
				}
				if (RBM.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDM.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - Conversion.Val(TBXM.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXM.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXM.Text)));
				}
				if (RBF.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDF.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - Conversion.Val(TBXF.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) + (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXF.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref1) - (double)ndes * Conversion.Val(dref1) - Conversion.Val(TBXF.Text)));
				}
				if ((num23 == num15) | (num23 == num16) | (num23 == num17) | (num23 == num18) | (num23 == num19) | (num23 == num20) | (num23 == num21))
				{
					num23--;
				}
				if ((num24 == num15) | (num24 == num16) | (num24 == num17) | (num24 == num18) | (num24 == num19) | (num24 == num20) | (num24 == num21))
				{
					num24--;
				}
				if ((num25 == num15) | (num25 == num16) | (num25 == num17) | (num25 == num18) | (num25 == num19) | (num25 == num20) | (num25 == num21))
				{
					num25--;
				}
				if (num23 < 10)
				{
					num23 = 10;
				}
				if (num23 > num4 - 10)
				{
					num23 = num4 - 10;
				}
				if (num24 < 10)
				{
					num24 = 10;
				}
				if (num24 > num4 - 10)
				{
					num24 = num4 - 10;
				}
				if (num25 < 10)
				{
					num25 = 10;
				}
				if (num25 > num4 - 10)
				{
					num25 = num4 - 10;
				}
				int num26 = xm;
				int num27 = num14;
				int num28 = num26;
				while (true)
				{
					int num29 = num28;
					int num9 = num27;
					if (num29 > num9)
					{
						break;
					}
					oPen = new Pen(Color.Blue, 1f);
					int num30 = num28 + 5;
					if (num30 > num14)
					{
						num30 = num14;
					}
					xGraphics.DrawLine(oPen, num + num28, num2 + num23, num + num30, num2 + num23);
					if (ndes == 1)
					{
						oPen = new Pen(Color.Green, 1f);
					}
					if (ndes == 2)
					{
						oPen = new Pen(Color.Gold, 1f);
					}
					if (ndes == 3)
					{
						oPen = new Pen(Color.Coral, 1f);
					}
					xGraphics.DrawLine(oPen, num + num28, num2 + num24, num + num30, num2 + num24);
					xGraphics.DrawLine(oPen, num + num28, num2 + num25, num + num30, num2 + num25);
					num28 += 12;
				}
			}
			if (Versioned.IsNumeric(mref2) & Versioned.IsNumeric(dref2))
			{
				if (RBP.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDP.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - Conversion.Val(TBXP.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXP.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXP.Text)));
				}
				if (RBM.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDM.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - Conversion.Val(TBXM.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXM.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXM.Text)));
				}
				if (RBF.Checked)
				{
					double num22 = (double)cy / Conversion.Val(TBDF.Text);
					num23 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - Conversion.Val(TBXF.Text)));
					num24 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) + (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXF.Text)));
					num25 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num22 * (Conversion.Val(mref2) - (double)ndes * Conversion.Val(dref2) - Conversion.Val(TBXF.Text)));
				}
				if ((num23 == num15) | (num23 == num16) | (num23 == num17) | (num23 == num18) | (num23 == num19) | (num23 == num20) | (num23 == num21))
				{
					num23--;
				}
				if ((num24 == num15) | (num24 == num16) | (num24 == num17) | (num24 == num18) | (num24 == num19) | (num24 == num20) | (num24 == num21))
				{
					num24--;
				}
				if ((num25 == num15) | (num25 == num16) | (num25 == num17) | (num25 == num18) | (num25 == num19) | (num25 == num20) | (num25 == num21))
				{
					num25--;
				}
				if (num23 < 10)
				{
					num23 = 10;
				}
				if (num23 > num4 - 10)
				{
					num23 = num4 - 10;
				}
				if (num24 < 10)
				{
					num24 = 10;
				}
				if (num24 > num4 - 10)
				{
					num24 = num4 - 10;
				}
				if (num25 < 10)
				{
					num25 = 10;
				}
				if (num25 > num4 - 10)
				{
					num25 = num4 - 10;
				}
				int num31 = xm;
				int num32 = num14;
				int num33 = num31;
				while (true)
				{
					int num34 = num33;
					int num9 = num32;
					if (num34 > num9)
					{
						break;
					}
					oPen = new Pen(Color.Blue, 1f);
					int num35 = num33 + 2;
					if (num35 > num14)
					{
						num35 = num14;
					}
					xGraphics.DrawLine(oPen, num + num33, num2 + num23, num + num35, num2 + num23);
					if (ndes == 1)
					{
						oPen = new Pen(Color.Green, 1f);
					}
					if (ndes == 2)
					{
						oPen = new Pen(Color.Gold, 1f);
					}
					if (ndes == 3)
					{
						oPen = new Pen(Color.Coral, 1f);
					}
					xGraphics.DrawLine(oPen, num + num33, num2 + num24, num + num35, num2 + num24);
					xGraphics.DrawLine(oPen, num + num33, num2 + num25, num + num35, num2 + num25);
					num33 += 6;
				}
			}
			xa = 0;
			ya = 0;
			double num36 = default;
			double num37 = default;
			if (RBM.Checked)
			{
				num36 = Conversion.Val(TBXM.Text);
				num37 = Conversion.Val(TBDM.Text);
			}
			if (RBP.Checked)
			{
				num36 = Conversion.Val(TBXP.Text);
				num37 = Conversion.Val(TBDP.Text);
			}
			if (RBF.Checked)
			{
				num36 = Conversion.Val(TBXF.Text);
				num37 = Conversion.Val(TBDF.Text);
			}
			int count = DGVCal.Rows.Count;
			int num38 = 1;
			while (true)
			{
				int num39 = num38;
				int num9 = count;
				if (num39 > num9)
				{
					break;
				}
				double num40 = Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num38 - 1].Cells[2].Value));
				double num41 = (num40 - num36) / num37;
				int num42 = 3;
				int num43 = 2;
				oPen = new Pen(Color.Red, num43);
				int num44 = (num38 - 1) * cx + xm;
				int num45 = (int)Math.Round((double)(int)Math.Round((double)num4 / 2.0) - num41 * (double)cy);
				if (num45 < 5)
				{
					num45 = 5;
				}
				if (num45 > num4 - 5)
				{
					num45 = num4 - 5;
				}
				xGraphics.DrawEllipse(oPen, num - 2 + num44, num2 - 2 + num45, 5, 5);
				if ((xa > 0) & (ya > 0))
				{
					oPen = new Pen(Color.Black, 0.75f);
					xGraphics.DrawLine(oPen, num + xa, num2 + ya, num + num44, num2 + num45);
				}
				xa = num44;
				ya = num45;
				num38++;
			}
			num2 += 300;
			XGraphics xGraphics4 = xGraphics;
			XSolidBrush black3 = XBrushes.Black;
			point = new XPoint(num, num2);
			xGraphics4.DrawString("Registro de Controles:", font2, black3, point, XStringFormat.TopLeft);
			num2 += 15;
			XGraphics xGraphics5 = xGraphics;
			XSolidBrush black4 = XBrushes.Black;
			point = new XPoint(num + 10, num2);
			xGraphics5.DrawString("Muestra", font2, black4, point, XStringFormat.TopLeft);
			XGraphics xGraphics6 = xGraphics;
			XSolidBrush black5 = XBrushes.Black;
			point = new XPoint(num + 70, num2);
			xGraphics6.DrawString("Fecha", font2, black5, point, XStringFormat.TopLeft);
			XGraphics xGraphics7 = xGraphics;
			XSolidBrush black6 = XBrushes.Black;
			point = new XPoint(num + 150, num2);
			xGraphics7.DrawString("Valor", font2, black6, point, XStringFormat.TopLeft);
			XGraphics xGraphics8 = xGraphics;
			XSolidBrush black7 = XBrushes.Black;
			point = new XPoint(num + 200, num2);
			xGraphics8.DrawString("Comentario", font2, black7, point, XStringFormat.TopLeft);
			XGraphics xGraphics9 = xGraphics;
			XSolidBrush black8 = XBrushes.Black;
			point = new XPoint(num + 300, num2);
			xGraphics9.DrawString("#", font2, black8, point, XStringFormat.TopLeft);
			XGraphics xGraphics10 = xGraphics;
			XSolidBrush black9 = XBrushes.Black;
			point = new XPoint(num + 350, num2);
			xGraphics10.DrawString("Westgard", font2, black9, point, XStringFormat.TopLeft);
			XGraphics xGraphics11 = xGraphics;
			XSolidBrush black10 = XBrushes.Black;
			point = new XPoint(num + 450, num2);
			xGraphics11.DrawString("CuSum", font2, black10, point, XStringFormat.TopLeft);
			oPen = new Pen(Color.Black, 0.5f);
			xGraphics.DrawLine(oPen, num, num2 + 15, num + 520, num2 + 15);
			num2 += 15;
			int num46 = DGVCal.Rows.Count - 1;
			int num47 = 0;
			while (true)
			{
				int num48 = num47;
				int num9 = num46;
				if (num48 > num9)
				{
					break;
				}
				if (num2 > 790)
				{
					page = pdfDocument.AddPage();
					xGraphics = XGraphics.FromPdfPage(page);
					num2 = 30;
					XGraphics xGraphics12 = xGraphics;
					XSolidBrush black11 = XBrushes.Black;
					point = new XPoint(num + 10, num2);
					xGraphics12.DrawString("Muestra", font2, black11, point, XStringFormat.TopLeft);
					XGraphics xGraphics13 = xGraphics;
					XSolidBrush black12 = XBrushes.Black;
					point = new XPoint(num + 70, num2);
					xGraphics13.DrawString("Fecha", font2, black12, point, XStringFormat.TopLeft);
					XGraphics xGraphics14 = xGraphics;
					XSolidBrush black13 = XBrushes.Black;
					point = new XPoint(num + 150, num2);
					xGraphics14.DrawString("Valor", font2, black13, point, XStringFormat.TopLeft);
					XGraphics xGraphics15 = xGraphics;
					XSolidBrush black14 = XBrushes.Black;
					point = new XPoint(num + 200, num2);
					xGraphics15.DrawString("Comentario", font2, black14, point, XStringFormat.TopLeft);
					XGraphics xGraphics16 = xGraphics;
					XSolidBrush black15 = XBrushes.Black;
					point = new XPoint(num + 300, num2);
					xGraphics16.DrawString("#", font2, black15, point, XStringFormat.TopLeft);
					XGraphics xGraphics17 = xGraphics;
					XSolidBrush black16 = XBrushes.Black;
					point = new XPoint(num + 350, num2);
					xGraphics17.DrawString("Westgard", font2, black16, point, XStringFormat.TopLeft);
					XGraphics xGraphics18 = xGraphics;
					XSolidBrush black17 = XBrushes.Black;
					point = new XPoint(num + 450, num2);
					xGraphics18.DrawString("CuSum", font2, black17, point, XStringFormat.TopLeft);
					oPen = new Pen(Color.Black, 0.5f);
					xGraphics.DrawLine(oPen, num, num2 + 15, num + 520, num2 + 15);
					num2 += 15;
				}
				XGraphics xGraphics19 = xGraphics;
				string s3 = Conversions.ToString(Operators.ConcatenateObject(DGVCal.Rows[num47].Cells[0].Value, ".-"));
				XSolidBrush black18 = XBrushes.Black;
				point = new XPoint(num + 10, num2);
				xGraphics19.DrawString(s3, font, black18, point, XStringFormat.TopLeft);
				XGraphics xGraphics20 = xGraphics;
				string s4 = Conversions.ToString(DGVCal.Rows[num47].Cells[1].Value);
				XSolidBrush black19 = XBrushes.Black;
				point = new XPoint(num + 70, num2);
				xGraphics20.DrawString(s4, font, black19, point, XStringFormat.TopLeft);
				XGraphics xGraphics21 = xGraphics;
				string s5 = Conversions.ToString(DGVCal.Rows[num47].Cells[2].Value);
				XSolidBrush black20 = XBrushes.Black;
				point = new XPoint(num + 150, num2);
				xGraphics21.DrawString(s5, font, black20, point, XStringFormat.TopLeft);
				XGraphics xGraphics22 = xGraphics;
				string s6 = Conversions.ToString(DGVCal.Rows[num47].Cells[3].Value);
				XSolidBrush black21 = XBrushes.Black;
				point = new XPoint(num + 200, num2);
				xGraphics22.DrawString(s6, font, black21, point, XStringFormat.TopLeft);
				XGraphics xGraphics23 = xGraphics;
				string s7 = Conversions.ToString(DGVCal.Rows[num47].Cells[4].Value);
				XSolidBrush black22 = XBrushes.Black;
				point = new XPoint(num + 300, num2);
				xGraphics23.DrawString(s7, font, black22, point, XStringFormat.TopLeft);
				XGraphics xGraphics24 = xGraphics;
				string s8 = Conversions.ToString(DGVCal.Rows[num47].Cells[5].Value);
				XSolidBrush black23 = XBrushes.Black;
				point = new XPoint(num + 350, num2);
				xGraphics24.DrawString(s8, font, black23, point, XStringFormat.TopLeft);
				XGraphics xGraphics25 = xGraphics;
				string s9 = Conversions.ToString(DGVCal.Rows[num47].Cells[6].Value);
				XSolidBrush black24 = XBrushes.Black;
				point = new XPoint(num + 450, num2);
				xGraphics25.DrawString(s9, font, black24, point, XStringFormat.TopLeft);
				num2 += 12;
				num47++;
			}
			xGraphics.DrawLine(oPen, num, num2 + 3, num + 520, num2 + 3);
			num2 = 810;
			XGraphics xGraphics26 = xGraphics;
			string s10 = "Fecha de Impresión: " + text6;
			XSolidBrush black25 = XBrushes.Black;
			point = new XPoint(num + 10, num2);
			xGraphics26.DrawString(s10, font, black25, point, XStringFormat.TopLeft);
			string text7 = "analisis.pdf";
			pdfDocument.Save(text7);
			Process.Start(text7);
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		LimpiarEstadistica();
		string cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + LoteDe(CBLoteI.Text) + "' ORDER BY fecha DESC, linea";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = Class4.FechaLegible(oleDbDataReader["fecha"].ToString());
				if (Information.IsDate(text))
				{
					DTPHastaI.Value = Conversions.ToDate(text);
				}
			}
		}
		cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + LoteDe(CBLoteI.Text) + "' ORDER BY fecha, linea";
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				string text2 = Class4.FechaLegible(oleDbDataReader2["fecha"].ToString());
				if (Information.IsDate(text2))
				{
					DTPDesdeI.Value = Conversions.ToDate(text2);
				}
			}
		}
		CBLimites.Items.Clear();
		cmdText = "SELECT * FROM controlesdefL WHERE lote= '" + LoteDe(CBLoteI.Text) + "' AND examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "'";
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection3);
		checked
		{
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (!oleDbDataReader3.HasRows)
				{
					return;
				}
				while (oleDbDataReader3.Read())
				{
					int num = 0;
					int num2;
					int num3;
					do
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3[10 + num * 5])))
						{
							CBLimites.Items.Add(oleDbDataReader3[10 + num * 5].ToString());
						}
						num++;
						num2 = num;
						num3 = 9;
					}
					while (num2 <= num3);
				}
			}
		}
	}

	private void BPreparar_Click(object sender, EventArgs e)
	{
		BMostrarAGS.Enabled = false;
		BMostrarSGS.Enabled = false;
		LimpiarEstadistica();
		checked
		{
			switch (pagina)
			{
			case 1:
			{
				CBLimites.Visible = false;
				TBLimites.Visible = true;
				string text5 = Class4.CodigoDe("E2", CBSeccionGS.Text);
				int num4 = DTPDesdeGS.Value.Year * 10000 + DTPDesdeGS.Value.Month * 100 + DTPDesdeGS.Value.Day;
				int num5 = DTPHastaGS.Value.Year * 10000 + DTPHastaGS.Value.Month * 100 + DTPHastaGS.Value.Day;
				int num6 = 0;
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT examen, nivel, lote FROM controlesdefL WHERE seccion= '" + text5 + "' AND habilitado= 1 ORDER BY tecnica, examen, nivel, lote", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						while (oleDbDataReader3.Read())
						{
							string text6 = oleDbDataReader3["examen"].ToString();
							string text7 = oleDbDataReader3["nivel"].ToString();
							string text8 = oleDbDataReader3["lote"].ToString();
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM controlesdetL WHERE examen= '" + text6 + "' AND lote= '" + text8 + "' AND fecha>= " + Conversions.ToString(num4) + " AND fecha<= " + Conversions.ToString(num5), oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (oleDbDataReader4.HasRows)
								{
									cexamens = (string[])Utils.CopyArray(cexamens, new string[num6 + 1]);
									cseccions = (string[])Utils.CopyArray(cseccions, new string[num6 + 1]);
									cnivels = (string[])Utils.CopyArray(cnivels, new string[num6 + 1]);
									clotes = (string[])Utils.CopyArray(clotes, new string[num6 + 1]);
									cinicios = (int[])Utils.CopyArray(cinicios, new int[num6 + 1]);
									cterminos = (int[])Utils.CopyArray(cterminos, new int[num6 + 1]);
									cexamens[num6] = text6;
									cseccions[num6] = text5;
									cnivels[num6] = text7;
									clotes[num6] = text8;
									cinicios[num6] = num4;
									cterminos[num6] = num5;
									num6++;
								}
							}
						}
					}
				}
				if (num6 > 0)
				{
					PrepararEstadistica(cexamens[0], clotes[0], cinicios[0], cterminos[0]);
					TBLoteGS.Text = clotes[0];
					TBNivelGS.Text = cnivels[0];
					TBExamenGS.Text = Class4.NombreDe("P", cexamens[0], "compacto");
					ncs = 0;
					ncmaxs = num6 - 1;
					LRegGS.Text = "(1 de " + (ncmaxs + 1) + ")";
					BMostrarAGS.Enabled = true;
					BMostrarSGS.Enabled = true;
				}
				break;
			}
			case 2:
			{
				CBLimites.Visible = false;
				TBLimites.Visible = true;
				int num = DTPDesdeGL.Value.Year * 10000 + DTPDesdeGL.Value.Month * 100 + DTPDesdeGL.Value.Day;
				int num2 = DTPHastaGL.Value.Year * 10000 + DTPHastaGL.Value.Month * 100 + DTPHastaGL.Value.Day;
				int num3 = 0;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT examen, nivel, lote, seccion FROM controlesdefL WHERE lote= '" + LoteDe(CBLoteGL.Text) + "' AND habilitado= 1 ORDER BY tecnica, examen, nivel", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string text = oleDbDataReader["examen"].ToString();
							string text2 = oleDbDataReader["nivel"].ToString();
							string text3 = oleDbDataReader["lote"].ToString();
							string text4 = oleDbDataReader["seccion"].ToString();
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM controlesdetL WHERE examen= '" + text + "' AND lote= '" + text3 + "' AND fecha>= " + Conversions.ToString(num) + " AND fecha<= " + Conversions.ToString(num2), oleDbConnection2);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (oleDbDataReader2.HasRows)
								{
									cexamenl = (string[])Utils.CopyArray(cexamenl, new string[num3 + 1]);
									cseccionl = (string[])Utils.CopyArray(cseccionl, new string[num3 + 1]);
									cnivell = (string[])Utils.CopyArray(cnivell, new string[num3 + 1]);
									clotel = (string[])Utils.CopyArray(clotel, new string[num3 + 1]);
									ciniciol = (int[])Utils.CopyArray(ciniciol, new int[num3 + 1]);
									cterminol = (int[])Utils.CopyArray(cterminol, new int[num3 + 1]);
									cexamenl[num3] = text;
									cseccionl[num3] = text4;
									cnivell[num3] = text2;
									clotel[num3] = text3;
									ciniciol[num3] = num;
									cterminol[num3] = num2;
									num3++;
								}
							}
						}
					}
				}
				if (num3 > 0)
				{
					PrepararEstadistica(cexamenl[0], clotel[0], ciniciol[0], cterminol[0]);
					TBSeccionGL.Text = Class4.NombreDe("E2", cseccionl[0]);
					TBNivelGL.Text = cnivell[0];
					TBExamenGL.Text = Class4.NombreDe("P", cexamenl[0], "compacto");
					ncl = 0;
					ncmaxl = num3 - 1;
					LRegGL.Text = "(1 de " + (ncmaxl + 1) + ")";
					BMostrarAGL.Enabled = true;
					BMostrarSGL.Enabled = true;
				}
				break;
			}
			case 3:
			{
				CBLimites.Visible = true;
				TBLimites.Visible = false;
				int finicio = DTPDesdeI.Value.Year * 10000 + DTPDesdeI.Value.Month * 100 + DTPDesdeI.Value.Day;
				int ftermino = DTPHastaI.Value.Year * 10000 + DTPHastaI.Value.Month * 100 + DTPHastaI.Value.Day;
				PrepararEstadistica(Class4.CodigoDe("P", CBExamen.Text, "compacto"), LoteDe(CBLoteI.Text), finicio, ftermino);
				break;
			}
			}
		}
	}

	private void BMostrarAGS_Click(object sender, EventArgs e)
	{
		checked
		{
			ncs--;
			if (ncs < 0)
			{
				ncs = ncmaxs;
			}
			PrepararEstadistica(cexamens[ncs], clotes[ncs], cinicios[ncs], cterminos[ncs]);
			TBLoteGS.Text = clotes[ncs];
			TBNivelGS.Text = cnivels[ncs];
			TBExamenGS.Text = Class4.NombreDe("P", cexamens[ncs], "compacto");
			LRegGS.Text = "(" + (ncs + 1) + " de " + (ncmaxs + 1) + ")";
			BMostrarAGS.Enabled = true;
			BMostrarSGS.Enabled = true;
		}
	}

	private void BMostrarAGL_Click(object sender, EventArgs e)
	{
		checked
		{
			ncl--;
			if (ncl < 0)
			{
				ncl = ncmaxl;
			}
			PrepararEstadistica(cexamenl[ncl], clotel[ncl], ciniciol[ncl], cterminol[ncl]);
			TBSeccionGL.Text = Class4.NombreDe("E2", cseccionl[ncl]);
			TBNivelGL.Text = cnivell[ncl];
			TBExamenGL.Text = Class4.NombreDe("P", cexamenl[ncl], "compacto");
			LRegGL.Text = "(" + (ncl + 1) + " de " + (ncmaxl + 1) + ")";
			BMostrarAGL.Enabled = true;
			BMostrarSGL.Enabled = true;
		}
	}

	private void BMostrarSGS_Click(object sender, EventArgs e)
	{
		checked
		{
			ncs++;
			if (ncs > ncmaxs)
			{
				ncs = 0;
			}
			PrepararEstadistica(cexamens[ncs], clotes[ncs], cinicios[ncs], cterminos[ncs]);
			TBLoteGS.Text = clotes[ncs];
			TBNivelGS.Text = cnivels[ncs];
			TBExamenGS.Text = Class4.NombreDe("P", cexamens[ncs], "compacto");
			LRegGS.Text = "(" + (ncs + 1) + " de " + (ncmaxs + 1) + ")";
			BMostrarAGS.Enabled = true;
			BMostrarSGS.Enabled = true;
		}
	}

	private void BMostrarSGL_Click(object sender, EventArgs e)
	{
		checked
		{
			ncl++;
			if (ncl > ncmaxl)
			{
				ncl = 0;
			}
			PrepararEstadistica(cexamenl[ncl], clotel[ncl], ciniciol[ncl], cterminol[ncl]);
			TBSeccionGL.Text = Class4.NombreDe("E2", cseccionl[ncl]);
			TBNivelGL.Text = cnivell[ncl];
			TBExamenGL.Text = Class4.NombreDe("P", cexamenl[ncl], "compacto");
			LRegGL.Text = "(" + (ncl + 1) + " de " + (ncmaxl + 1) + ")";
			BMostrarAGL.Enabled = true;
			BMostrarSGL.Enabled = true;
		}
	}

	private void BGenerar_Click(object sender, EventArgs e)
	{
		GenerarPlanilla();
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBN.Text))
		{
			int num = Conversions.ToInteger(TBN.Text);
			string mref = "";
			string dref = "";
			string mref2 = "";
			string dref2 = "";
			if (CHRefP.Checked & !CHRefF.Checked & !CHRefM.Checked)
			{
				mref = TBXP.Text;
				dref = TBDP.Text;
			}
			if (!CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
			{
				mref = TBXF.Text;
				dref = TBDF.Text;
			}
			if (!CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
			{
				mref = TBXM.Text;
				dref = TBDM.Text;
			}
			if (CHRefP.Checked & !CHRefF.Checked & CHRefM.Checked)
			{
				mref = TBXP.Text;
				dref = TBDP.Text;
				mref2 = TBXM.Text;
				dref2 = TBDM.Text;
			}
			if (CHRefP.Checked & CHRefF.Checked & !CHRefM.Checked)
			{
				mref = TBXP.Text;
				dref = TBDP.Text;
				mref2 = TBXF.Text;
				dref2 = TBDF.Text;
			}
			if (!CHRefP.Checked & CHRefF.Checked & CHRefM.Checked)
			{
				mref = TBXF.Text;
				dref = TBDF.Text;
				mref2 = TBXM.Text;
				dref2 = TBDM.Text;
			}
			if (num > 1)
			{
				Imprimir(num, mref, dref, mref2, dref2);
			}
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Lotes.ShowDialog();
	}

	private void BIngresar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Controles.ShowDialog();
	}

	private void BPerfilar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Perfiles.TBEstacion.Text = TSSLEstacion.Text;
		MyProject.Forms.Ventana_Perfiles.ShowDialog();
	}

	private void BLimitar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Limites.ShowDialog();
	}

	private void BSesgar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Sesgos.ShowDialog();
	}

	private void BIdentificar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_NumerosdeControles.TBEstacion.Text = TSSLEstacion.Text;
		MyProject.Forms.Ventana_NumerosdeControles.ShowDialog();
	}

	private void BReglas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Reglas.ShowDialog();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (DGVCal.Rows.Count != 0)
		{
			BModificar.Visible = false;
			BAceptar.Visible = true;
			BCancelar.Visible = true;
			DGVCal.ReadOnly = false;
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		string text = default;
		string text3 = default;
		switch (pagina)
		{
		case 1:
		{
			text = Class4.CodigoDe("P", TBExamenGS.Text, "compacto");
			string text2 = TBNivelGS.Text;
			text3 = TBLoteGS.Text;
			break;
		}
		case 2:
		{
			text = Class4.CodigoDe("P", TBExamenGL.Text, "compacto");
			string text2 = TBNivelGL.Text;
			text3 = CBLoteGL.Text;
			break;
		}
		case 3:
		{
			text = Class4.CodigoDe("P", CBExamen.Text, "compacto");
			string text2 = TBNivelI.Text;
			text3 = CBLoteI.Text;
			break;
		}
		}
		int num = 0;
		checked
		{
			int num2 = DGVCal.RowCount - 1;
			int num3 = 0;
			string[] array = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = Class4.FAbsoluta(Conversions.ToString(DGVCal.Rows[num3].Cells[1].Value));
				int num7 = Conversions.ToInteger(DGVCal.Rows[num3].Cells[4].Value);
				if (!DGVCal.Rows[num3].Visible)
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = "DELETE FROM controlesdetL WHERE examen= '" + text + "' AND fecha= " + Conversions.ToString(num6) + " AND linea= " + Conversions.ToString(num7) + " AND lote= '" + text3 + "'";
					num++;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVCal.Rows[num3].Cells[7].Value, false, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = "UPDATE controlesdetL SET habilitado= 0 WHERE examen= '" + text + "' AND fecha= " + Conversions.ToString(num6) + " AND linea= " + Conversions.ToString(num7) + " AND lote= '" + text3 + "'";
					num++;
				}
				num3++;
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num8 = num - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num5 = num8;
					if (num10 > num5)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array[num9], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num9++;
				}
				oleDbConnection.Close();
			}
			switch (pagina)
			{
			case 1:
				PrepararEstadistica(cexamens[ncs], clotes[ncs], cinicios[ncs], cterminos[ncs]);
				break;
			case 2:
				PrepararEstadistica(cexamenl[ncl], clotel[ncl], ciniciol[ncl], cterminol[ncl]);
				break;
			case 3:
			{
				int finicio = DTPDesdeI.Value.Year * 10000 + DTPDesdeI.Value.Month * 100 + DTPDesdeI.Value.Day;
				int ftermino = DTPHastaI.Value.Year * 10000 + DTPHastaI.Value.Month * 100 + DTPHastaI.Value.Day;
				PrepararEstadistica(Class4.CodigoDe("P", CBExamen.Text, "compacto"), LoteDe(CBLoteI.Text), finicio, ftermino);
				break;
			}
			}
			BModificar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			DGVCal.ReadOnly = true;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		checked
		{
			switch (pagina)
			{
			case 1:
				PrepararEstadistica(cexamens[ncs], clotes[ncs], cinicios[ncs], cterminos[ncs]);
				break;
			case 2:
				PrepararEstadistica(cexamenl[ncl], clotel[ncl], ciniciol[ncl], cterminol[ncl]);
				break;
			case 3:
			{
				int finicio = DTPDesdeI.Value.Year * 10000 + DTPDesdeI.Value.Month * 100 + DTPDesdeI.Value.Day;
				int ftermino = DTPHastaI.Value.Year * 10000 + DTPHastaI.Value.Month * 100 + DTPHastaI.Value.Day;
				PrepararEstadistica(Class4.CodigoDe("P", CBExamen.Text, "compacto"), LoteDe(CBLoteI.Text), finicio, ftermino);
				break;
			}
			}
			BModificar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			DGVCal.ReadOnly = true;
		}
	}

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			pagina = TabControl1.SelectedIndex + 1;
			switch (pagina)
			{
			case 1:
				if (cexamens != null)
				{
					PrepararEstadistica(cexamens[ncs], clotes[ncs], cinicios[ncs], cterminos[ncs]);
				}
				else
				{
					LimpiarEstadistica();
				}
				break;
			case 2:
				if (cexamenl != null)
				{
					PrepararEstadistica(cexamenl[ncl], clotel[ncl], ciniciol[ncl], cterminol[ncl]);
				}
				else
				{
					LimpiarEstadistica();
				}
				break;
			case 3:
			{
				LimpiarEstadistica();
				int finicio = DTPDesdeI.Value.Year * 10000 + DTPDesdeI.Value.Month * 100 + DTPDesdeI.Value.Day;
				int ftermino = DTPHastaI.Value.Year * 10000 + DTPHastaI.Value.Month * 100 + DTPHastaI.Value.Day;
				PrepararEstadistica(Class4.CodigoDe("P", CBExamen.Text, "compacto"), LoteDe(CBLoteI.Text), finicio, ftermino);
				break;
			}
			}
		}
	}

	private void CBSec_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerExamenes(CBSeccion.Text);
		}
	}

	private void CBExa_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void CBLimites_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBF.Checked = true;
		}
	}

	private void DataGridViewSeleccion_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (!DGVCal.ReadOnly && e.ColumnIndex == 8)
		{
			DGVCal.Rows[e.RowIndex].Visible = false;
		}
	}

	private void RBTd_CheckedChanged(object sender, EventArgs e)
	{
		if (RBTd.Checked)
		{
			BModificar.Enabled = true;
		}
		else
		{
			BModificar.Enabled = false;
		}
		LimpiarEstadistica();
	}

	private void RBPd_CheckedChanged(object sender, EventArgs e)
	{
		if (RBTd.Checked)
		{
			BModificar.Enabled = true;
		}
		else
		{
			BModificar.Enabled = false;
		}
		LimpiarEstadistica();
	}

	private void RBUd_CheckedChanged(object sender, EventArgs e)
	{
		if (RBTd.Checked)
		{
			BModificar.Enabled = true;
		}
		else
		{
			BModificar.Enabled = false;
		}
		LimpiarEstadistica();
	}

	private void RBXd_CheckedChanged(object sender, EventArgs e)
	{
		if (RBTd.Checked)
		{
			BModificar.Enabled = true;
		}
		else
		{
			BModificar.Enabled = false;
		}
		LimpiarEstadistica();
	}

	private void CHRefP_CheckedChanged(object sender, EventArgs e)
	{
		if (CHRefP.Checked & RBP.Checked)
		{
			CHRefP.Checked = false;
		}
	}

	private void CHRefF_CheckedChanged(object sender, EventArgs e)
	{
		if (CHRefF.Checked & RBF.Checked)
		{
			CHRefF.Checked = false;
		}
	}

	private void CHRefM_CheckedChanged(object sender, EventArgs e)
	{
		if (CHRefM.Checked & RBM.Checked)
		{
			CHRefM.Checked = false;
		}
	}

	private void RBP_CheckedChanged(object sender, EventArgs e)
	{
		if (RBP.Checked)
		{
			CHRefP.Checked = false;
		}
	}

	private void RBF_CheckedChanged(object sender, EventArgs e)
	{
		if (RBF.Checked)
		{
			CHRefF.Checked = false;
		}
	}

	private void RBM_CheckedChanged(object sender, EventArgs e)
	{
		if (RBM.Checked)
		{
			CHRefM.Checked = false;
		}
	}

	public double Absoluto(double n)
	{
		if (n == 0.0)
		{
			return n;
		}
		return n * -1.0;
	}

	public string Desviacion2P(string p1, string p2)
	{
		double num = (Conversion.Val(p1) + Conversion.Val(p2)) / 2.0;
		double num2 = Math.Sqrt((Math.Pow(Conversion.Val(p1) - num, 2.0) + Math.Pow(Conversion.Val(p2) - num, 2.0)) / 2.0);
		num2 /= 2.0;
		if (ndec == 2)
		{
			return Strings.Format(num2, "####.00");
		}
		if (ndec == 3)
		{
			return Strings.Format(num2, "####.000");
		}
		string result = default;
		return result;
	}

	public string DesviacionNP()
	{
		double num = 0.0;
		checked
		{
			int num2 = DGVCal.Rows.Count - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num += Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num3].Cells[2].Value));
				num3++;
			}
			double num6 = num / (double)DGVCal.Rows.Count;
			num = 0.0;
			int num7 = DGVCal.Rows.Count - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num5 = num7;
				if (num9 > num5)
				{
					break;
				}
				num += Math.Pow(Conversion.Val(RuntimeHelpers.GetObjectValue(DGVCal.Rows[num8].Cells[2].Value)) - num6, 2.0);
				num8++;
			}
			double num10 = Math.Sqrt(num / (double)DGVCal.Rows.Count);
			if (ndec == 2)
			{
				return Strings.Format(num10, "####.00");
			}
			if (ndec == 3)
			{
				return Strings.Format(num10, "####.000");
			}
			string result = default;
			return result;
		}
	}

	public string LoteDe(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT lote FROM controlesdefL WHERE alias= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["lote"].ToString();
			}
			return string.Empty;
		}
	}

	public string AliasDe(string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT alias FROM controlesdefL WHERE lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["alias"].ToString();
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
