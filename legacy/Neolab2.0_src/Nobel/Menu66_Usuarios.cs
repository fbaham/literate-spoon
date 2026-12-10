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
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Nobel;

[DesignerGenerated]
public class Menu66_Usuarios : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBAtributos")]
	private GroupBox _GBAtributos;

	[AccessedThroughProperty("CHF36")]
	private CheckBox _CHF36;

	[AccessedThroughProperty("CHF61")]
	private CheckBox _CHF61;

	[AccessedThroughProperty("CHF14")]
	private CheckBox _CHF14;

	[AccessedThroughProperty("CHF12")]
	private CheckBox _CHF12;

	[AccessedThroughProperty("CHF19")]
	private CheckBox _CHF19;

	[AccessedThroughProperty("CHF11")]
	private CheckBox _CHF11;

	[AccessedThroughProperty("CHF13")]
	private CheckBox _CHF13;

	[AccessedThroughProperty("CHF10")]
	private CheckBox _CHF10;

	[AccessedThroughProperty("CHF2")]
	private CheckBox _CHF2;

	[AccessedThroughProperty("CHF1")]
	private CheckBox _CHF1;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("DGVUsuarios")]
	private DataGridView _DGVUsuarios;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBAcceso")]
	private TextBox _TBAcceso;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("CHF8")]
	private CheckBox _CHF8;

	[AccessedThroughProperty("CHF6")]
	private CheckBox _CHF6;

	[AccessedThroughProperty("CHF4")]
	private CheckBox _CHF4;

	[AccessedThroughProperty("CHF3")]
	private CheckBox _CHF3;

	[AccessedThroughProperty("CHF59")]
	private CheckBox _CHF59;

	[AccessedThroughProperty("CHF54")]
	private CheckBox _CHF54;

	[AccessedThroughProperty("CHF29")]
	private CheckBox _CHF29;

	[AccessedThroughProperty("CHF22")]
	private CheckBox _CHF22;

	[AccessedThroughProperty("CHF9")]
	private CheckBox _CHF9;

	[AccessedThroughProperty("CHF32")]
	private CheckBox _CHF32;

	[AccessedThroughProperty("GBInformes")]
	private GroupBox _GBInformes;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBId3")]
	private TextBox _TBId3;

	[AccessedThroughProperty("TBId2")]
	private TextBox _TBId2;

	[AccessedThroughProperty("TBId1")]
	private TextBox _TBId1;

	[AccessedThroughProperty("PBFirma")]
	private PictureBox _PBFirma;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("BRuta")]
	private Button _BRuta;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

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

	[AccessedThroughProperty("CHF60")]
	private CheckBox _CHF60;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("CBTam")]
	private ComboBox _CBTam;

	[AccessedThroughProperty("Label54")]
	private Label _Label54;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CHF23")]
	private CheckBox _CHF23;

	[AccessedThroughProperty("CHF21")]
	private CheckBox _CHF21;

	[AccessedThroughProperty("CHF20")]
	private CheckBox _CHF20;

	[AccessedThroughProperty("CHF18")]
	private CheckBox _CHF18;

	[AccessedThroughProperty("CHF26")]
	private CheckBox _CHF26;

	[AccessedThroughProperty("CHF25")]
	private CheckBox _CHF25;

	[AccessedThroughProperty("CHF24")]
	private CheckBox _CHF24;

	[AccessedThroughProperty("CHF17")]
	private CheckBox _CHF17;

	[AccessedThroughProperty("CHF16")]
	private CheckBox _CHF16;

	[AccessedThroughProperty("CHF15")]
	private CheckBox _CHF15;

	[AccessedThroughProperty("CHF58")]
	private CheckBox _CHF58;

	[AccessedThroughProperty("CHF57")]
	private CheckBox _CHF57;

	[AccessedThroughProperty("CHF56")]
	private CheckBox _CHF56;

	[AccessedThroughProperty("CHF55")]
	private CheckBox _CHF55;

	[AccessedThroughProperty("CHF53")]
	private CheckBox _CHF53;

	[AccessedThroughProperty("CHF52")]
	private CheckBox _CHF52;

	[AccessedThroughProperty("CHF51")]
	private CheckBox _CHF51;

	[AccessedThroughProperty("CHF50")]
	private CheckBox _CHF50;

	[AccessedThroughProperty("CHF49")]
	private CheckBox _CHF49;

	[AccessedThroughProperty("CHF48")]
	private CheckBox _CHF48;

	[AccessedThroughProperty("CHF47")]
	private CheckBox _CHF47;

	[AccessedThroughProperty("CHF46")]
	private CheckBox _CHF46;

	[AccessedThroughProperty("CHF45")]
	private CheckBox _CHF45;

	[AccessedThroughProperty("CHF44")]
	private CheckBox _CHF44;

	[AccessedThroughProperty("CHF43")]
	private CheckBox _CHF43;

	[AccessedThroughProperty("CHF42")]
	private CheckBox _CHF42;

	[AccessedThroughProperty("CHF41")]
	private CheckBox _CHF41;

	[AccessedThroughProperty("CHF40")]
	private CheckBox _CHF40;

	[AccessedThroughProperty("CHF39")]
	private CheckBox _CHF39;

	[AccessedThroughProperty("CHF38")]
	private CheckBox _CHF38;

	[AccessedThroughProperty("CHF37")]
	private CheckBox _CHF37;

	[AccessedThroughProperty("CHF35")]
	private CheckBox _CHF35;

	[AccessedThroughProperty("CHF34")]
	private CheckBox _CHF34;

	[AccessedThroughProperty("CHF33")]
	private CheckBox _CHF33;

	[AccessedThroughProperty("CHF27")]
	private CheckBox _CHF27;

	[AccessedThroughProperty("CHF30")]
	private CheckBox _CHF30;

	[AccessedThroughProperty("CHF28")]
	private CheckBox _CHF28;

	[AccessedThroughProperty("BSubir")]
	private Button _BSubir;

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

	[AccessedThroughProperty("CHF31")]
	private CheckBox _CHF31;

	[AccessedThroughProperty("CHF62")]
	private CheckBox _CHF62;

	[AccessedThroughProperty("CHF5")]
	private CheckBox _CHF5;

	[AccessedThroughProperty("CHF63")]
	private CheckBox _CHF63;

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("CHF99")]
	private CheckBox _CHF99;

	[AccessedThroughProperty("GBIngresos")]
	private GroupBox _GBIngresos;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("GBId")]
	private GroupBox _GBId;

	[AccessedThroughProperty("CHF7")]
	private CheckBox _CHF7;

	[AccessedThroughProperty("CBIngreso")]
	private ComboBox _CBIngreso;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("LU")]
	private Label _LU;

	[AccessedThroughProperty("CHHabilitado")]
	private CheckBox _CHHabilitado;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("TBUbicacion")]
	private TextBox _TBUbicacion;

	[AccessedThroughProperty("BBorrar")]
	private Button _BBorrar;

	[AccessedThroughProperty("GBFunciones")]
	private GroupBox _GBFunciones;

	[AccessedThroughProperty("RBTecnologo")]
	private RadioButton _RBTecnologo;

	[AccessedThroughProperty("RBAsistente")]
	private RadioButton _RBAsistente;

	[AccessedThroughProperty("RBEspecialista")]
	private RadioButton _RBEspecialista;

	[AccessedThroughProperty("RBSupervisor")]
	private RadioButton _RBSupervisor;

	[AccessedThroughProperty("RBConsultor")]
	private RadioButton _RBConsultor;

	[AccessedThroughProperty("RBDirector")]
	private RadioButton _RBDirector;

	[AccessedThroughProperty("RBQFarma")]
	private RadioButton _RBQFarma;

	[AccessedThroughProperty("TBCorreo")]
	private TextBox _TBCorreo;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBClave")]
	private TextBox _TBClave;

	[AccessedThroughProperty("CHF64")]
	private CheckBox _CHF64;

	[AccessedThroughProperty("CHF65")]
	private CheckBox _CHF65;

	[AccessedThroughProperty("CBPredet")]
	private ComboBox _CBPredet;

	[AccessedThroughProperty("CHF66")]
	private CheckBox _CHF66;

	[AccessedThroughProperty("BMostrar")]
	private Button _BMostrar;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("CBConjunto")]
	private ComboBox _CBConjunto;

	[AccessedThroughProperty("BWeb")]
	private Button _BWeb;

	[AccessedThroughProperty("CHF67")]
	private CheckBox _CHF67;

	[AccessedThroughProperty("CHF68")]
	private CheckBox _CHF68;

	private string servidorlab;

	private string servidorweb;

	private string perfil;

	private string ruta;

	private string archivo;

	private string sel;

	private string mem;

	private bool nuevo;

	private bool admin;

	private bool soporte;

	private bool alternativo;

	private bool proceso;

	private bool activoweb;

	internal virtual GroupBox GBAtributos
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBAtributos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBAtributos = value;
		}
	}

	internal virtual CheckBox CHF36
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF36 = value;
		}
	}

	internal virtual CheckBox CHF61
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF61 = value;
		}
	}

	internal virtual CheckBox CHF14
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF14 = value;
		}
	}

	internal virtual CheckBox CHF12
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF12 = value;
		}
	}

	internal virtual CheckBox CHF19
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF19 = value;
		}
	}

	internal virtual CheckBox CHF11
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF11 = value;
		}
	}

	internal virtual CheckBox CHF13
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF13 = value;
		}
	}

	internal virtual CheckBox CHF10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF10 = value;
		}
	}

	internal virtual CheckBox CHF2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF2 = value;
		}
	}

	internal virtual CheckBox CHF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF1 = value;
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

	internal virtual DataGridView DGVUsuarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVUsuarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVUsuarios != null)
			{
				_DGVUsuarios.CurrentCellChanged -= DGVUsuarios_CurrentCellChanged;
			}
			_DGVUsuarios = value;
			if (_DGVUsuarios != null)
			{
				_DGVUsuarios.CurrentCellChanged += DGVUsuarios_CurrentCellChanged;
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
				_BEliminar.MouseDown -= BEliminar_MouseDown;
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.MouseDown += BEliminar_MouseDown;
				_BEliminar.Click += BEliminar_Click;
			}
		}
	}

	internal virtual Button BModificar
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

	internal virtual TextBox TBAcceso
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAcceso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAcceso != null)
			{
				_TBAcceso.KeyPress -= TBAcceso_KeyPress;
			}
			_TBAcceso = value;
			if (_TBAcceso != null)
			{
				_TBAcceso.KeyPress += TBAcceso_KeyPress;
			}
		}
	}

	internal virtual TextBox TBNombre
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
			if (_TBNombre != null)
			{
				_TBNombre.KeyPress -= TBNombre_KeyPress;
			}
			_TBNombre = value;
			if (_TBNombre != null)
			{
				_TBNombre.KeyPress += TBNombre_KeyPress;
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
			if (_TBCodigo != null)
			{
				_TBCodigo.KeyPress -= TBCodigo_KeyPress;
			}
			_TBCodigo = value;
			if (_TBCodigo != null)
			{
				_TBCodigo.KeyPress += TBCodigo_KeyPress;
			}
		}
	}

	internal virtual CheckBox CHF8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF8 = value;
		}
	}

	internal virtual CheckBox CHF6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF6 = value;
		}
	}

	internal virtual CheckBox CHF4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF4 = value;
		}
	}

	internal virtual CheckBox CHF3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF3 = value;
		}
	}

	internal virtual CheckBox CHF59
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF59 = value;
		}
	}

	internal virtual CheckBox CHF54
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF54 = value;
		}
	}

	internal virtual CheckBox CHF29
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF29 = value;
		}
	}

	internal virtual CheckBox CHF22
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF22 = value;
		}
	}

	internal virtual CheckBox CHF9
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF9 = value;
		}
	}

	internal virtual CheckBox CHF32
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF32 = value;
		}
	}

	internal virtual GroupBox GBInformes
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBInformes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBInformes = value;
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

	internal virtual TextBox TBId3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBId3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBId3 = value;
		}
	}

	internal virtual TextBox TBId2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBId2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBId2 = value;
		}
	}

	internal virtual TextBox TBId1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBId1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBId1 = value;
		}
	}

	internal virtual PictureBox PBFirma
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBFirma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PBFirma != null)
			{
				_PBFirma.Click -= PBFirma_Click;
			}
			_PBFirma = value;
			if (_PBFirma != null)
			{
				_PBFirma.Click += PBFirma_Click;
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

	internal virtual Button BRuta
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRuta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRuta != null)
			{
				_BRuta.Click -= BRuta_Click;
			}
			_BRuta = value;
			if (_BRuta != null)
			{
				_BRuta.Click += BRuta_Click;
			}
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

	internal virtual CheckBox CHF60
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF60 = value;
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

	internal virtual ComboBox CBTam
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTam;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTam = value;
		}
	}

	internal virtual Label Label54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label54 = value;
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

	internal virtual CheckBox CHF23
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF23 = value;
		}
	}

	internal virtual CheckBox CHF21
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF21 = value;
		}
	}

	internal virtual CheckBox CHF20
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF20 = value;
		}
	}

	internal virtual CheckBox CHF18
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF18 = value;
		}
	}

	internal virtual CheckBox CHF26
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF26 = value;
		}
	}

	internal virtual CheckBox CHF25
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF25 = value;
		}
	}

	internal virtual CheckBox CHF24
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF24 = value;
		}
	}

	internal virtual CheckBox CHF17
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF17 = value;
		}
	}

	internal virtual CheckBox CHF16
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF16 = value;
		}
	}

	internal virtual CheckBox CHF15
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF15 = value;
		}
	}

	internal virtual CheckBox CHF58
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF58 = value;
		}
	}

	internal virtual CheckBox CHF57
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF57 = value;
		}
	}

	internal virtual CheckBox CHF56
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF56 = value;
		}
	}

	internal virtual CheckBox CHF55
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF55 = value;
		}
	}

	internal virtual CheckBox CHF53
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF53 = value;
		}
	}

	internal virtual CheckBox CHF52
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF52 = value;
		}
	}

	internal virtual CheckBox CHF51
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF51 = value;
		}
	}

	internal virtual CheckBox CHF50
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF50 = value;
		}
	}

	internal virtual CheckBox CHF49
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF49 = value;
		}
	}

	internal virtual CheckBox CHF48
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF48 = value;
		}
	}

	internal virtual CheckBox CHF47
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF47 = value;
		}
	}

	internal virtual CheckBox CHF46
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF46 = value;
		}
	}

	internal virtual CheckBox CHF45
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF45 = value;
		}
	}

	internal virtual CheckBox CHF44
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF44 = value;
		}
	}

	internal virtual CheckBox CHF43
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF43 = value;
		}
	}

	internal virtual CheckBox CHF42
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF42 = value;
		}
	}

	internal virtual CheckBox CHF41
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF41 = value;
		}
	}

	internal virtual CheckBox CHF40
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF40 = value;
		}
	}

	internal virtual CheckBox CHF39
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF39 = value;
		}
	}

	internal virtual CheckBox CHF38
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF38 = value;
		}
	}

	internal virtual CheckBox CHF37
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF37 = value;
		}
	}

	internal virtual CheckBox CHF35
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF35 = value;
		}
	}

	internal virtual CheckBox CHF34
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF34 = value;
		}
	}

	internal virtual CheckBox CHF33
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF33 = value;
		}
	}

	internal virtual CheckBox CHF27
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF27 = value;
		}
	}

	internal virtual CheckBox CHF30
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF30 = value;
		}
	}

	internal virtual CheckBox CHF28
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF28 = value;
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

	internal virtual CheckBox CHF31
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF31 = value;
		}
	}

	internal virtual CheckBox CHF62
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF62 = value;
		}
	}

	internal virtual CheckBox CHF5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF5 = value;
		}
	}

	internal virtual CheckBox CHF63
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF63 = value;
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

	internal virtual CheckBox CHF99
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF99;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF99 = value;
		}
	}

	internal virtual GroupBox GBIngresos
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBIngresos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBIngresos = value;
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

	internal virtual GroupBox GBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBId = value;
		}
	}

	internal virtual CheckBox CHF7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF7 = value;
		}
	}

	internal virtual ComboBox CBIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBIngreso = value;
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

	internal virtual Label LU
	{
		[DebuggerNonUserCode]
		get
		{
			return _LU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LU = value;
		}
	}

	internal virtual CheckBox CHHabilitado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHabilitado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHHabilitado = value;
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

	internal virtual TextBox TBUbicacion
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
				_BBorrar.Click -= BBorrarI_Click;
			}
			_BBorrar = value;
			if (_BBorrar != null)
			{
				_BBorrar.Click += BBorrarI_Click;
			}
		}
	}

	internal virtual GroupBox GBFunciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBFunciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBFunciones = value;
		}
	}

	internal virtual RadioButton RBTecnologo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTecnologo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTecnologo = value;
		}
	}

	internal virtual RadioButton RBAsistente
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAsistente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAsistente = value;
		}
	}

	internal virtual RadioButton RBEspecialista
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEspecialista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEspecialista = value;
		}
	}

	internal virtual RadioButton RBSupervisor
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSupervisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSupervisor = value;
		}
	}

	internal virtual RadioButton RBConsultor
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBConsultor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBConsultor = value;
		}
	}

	internal virtual RadioButton RBDirector
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBDirector;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBDirector = value;
		}
	}

	internal virtual RadioButton RBQFarma
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBQFarma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBQFarma = value;
		}
	}

	internal virtual TextBox TBCorreo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCorreo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCorreo != null)
			{
				_TBCorreo.KeyPress -= TBCorreo_KeyPress;
			}
			_TBCorreo = value;
			if (_TBCorreo != null)
			{
				_TBCorreo.KeyPress += TBCorreo_KeyPress;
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

	internal virtual TextBox TBClave
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBClave != null)
			{
				_TBClave.KeyPress -= TBClave_KeyPress;
			}
			_TBClave = value;
			if (_TBClave != null)
			{
				_TBClave.KeyPress += TBClave_KeyPress;
			}
		}
	}

	internal virtual CheckBox CHF64
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF64 = value;
		}
	}

	internal virtual CheckBox CHF65
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF65;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF65 = value;
		}
	}

	internal virtual ComboBox CBPredet
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPredet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPredet = value;
		}
	}

	internal virtual CheckBox CHF66
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF66;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF66 = value;
		}
	}

	internal virtual Button BMostrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrar != null)
			{
				_BMostrar.Click -= BMostrar_Click;
			}
			_BMostrar = value;
			if (_BMostrar != null)
			{
				_BMostrar.Click += BMostrar_Click;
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

	internal virtual ComboBox CBConjunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBConjunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBConjunto = value;
		}
	}

	internal virtual Button BWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _BWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BWeb != null)
			{
				_BWeb.Click -= BWeb_Click;
			}
			_BWeb = value;
			if (_BWeb != null)
			{
				_BWeb.Click += BWeb_Click;
			}
		}
	}

	internal virtual CheckBox CHF67
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF67 = value;
		}
	}

	internal virtual CheckBox CHF68
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHF68;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHF68 = value;
		}
	}

	[DebuggerNonUserCode]
	public Menu66_Usuarios()
	{
		Load += Usuarios_Load;
		Activated += DefinUsu_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu66_Usuarios));
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._BSubir = new System.Windows.Forms.Button();
		this._BSubir.Click += new System.EventHandler(this.BSubir_Click);
		this.GBInformes = new System.Windows.Forms.GroupBox();
		this._BBorrar = new System.Windows.Forms.Button();
		this._BBorrar.Click += new System.EventHandler(this.BBorrarI_Click);
		this.TBUbicacion = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label53 = new System.Windows.Forms.Label();
		this.CBTam = new System.Windows.Forms.ComboBox();
		this.Label54 = new System.Windows.Forms.Label();
		this._BRuta = new System.Windows.Forms.Button();
		this._BRuta.Click += new System.EventHandler(this.BRuta_Click);
		this.Label7 = new System.Windows.Forms.Label();
		this._PBFirma = new System.Windows.Forms.PictureBox();
		this._PBFirma.Click += new System.EventHandler(this.PBFirma_Click);
		this.Label3 = new System.Windows.Forms.Label();
		this.TBId3 = new System.Windows.Forms.TextBox();
		this.TBId2 = new System.Windows.Forms.TextBox();
		this.TBId1 = new System.Windows.Forms.TextBox();
		this._BMostrar = new System.Windows.Forms.Button();
		this._BMostrar.Click += new System.EventHandler(this.BMostrar_Click);
		this.GBAtributos = new System.Windows.Forms.GroupBox();
		this.CHF68 = new System.Windows.Forms.CheckBox();
		this.CHF67 = new System.Windows.Forms.CheckBox();
		this.CHF66 = new System.Windows.Forms.CheckBox();
		this.CHF65 = new System.Windows.Forms.CheckBox();
		this.CHF64 = new System.Windows.Forms.CheckBox();
		this.CHF7 = new System.Windows.Forms.CheckBox();
		this.CHF99 = new System.Windows.Forms.CheckBox();
		this.CHF62 = new System.Windows.Forms.CheckBox();
		this.CHF5 = new System.Windows.Forms.CheckBox();
		this.CHF63 = new System.Windows.Forms.CheckBox();
		this.CHF17 = new System.Windows.Forms.CheckBox();
		this.CHF16 = new System.Windows.Forms.CheckBox();
		this.CHF15 = new System.Windows.Forms.CheckBox();
		this.CHF58 = new System.Windows.Forms.CheckBox();
		this.CHF57 = new System.Windows.Forms.CheckBox();
		this.CHF56 = new System.Windows.Forms.CheckBox();
		this.CHF55 = new System.Windows.Forms.CheckBox();
		this.CHF32 = new System.Windows.Forms.CheckBox();
		this.CHF36 = new System.Windows.Forms.CheckBox();
		this.CHF54 = new System.Windows.Forms.CheckBox();
		this.CHF53 = new System.Windows.Forms.CheckBox();
		this.CHF52 = new System.Windows.Forms.CheckBox();
		this.CHF51 = new System.Windows.Forms.CheckBox();
		this.CHF29 = new System.Windows.Forms.CheckBox();
		this.CHF48 = new System.Windows.Forms.CheckBox();
		this.CHF47 = new System.Windows.Forms.CheckBox();
		this.CHF46 = new System.Windows.Forms.CheckBox();
		this.CHF45 = new System.Windows.Forms.CheckBox();
		this.CHF44 = new System.Windows.Forms.CheckBox();
		this.CHF43 = new System.Windows.Forms.CheckBox();
		this.CHF42 = new System.Windows.Forms.CheckBox();
		this.CHF41 = new System.Windows.Forms.CheckBox();
		this.CHF40 = new System.Windows.Forms.CheckBox();
		this.CHF39 = new System.Windows.Forms.CheckBox();
		this.CHF38 = new System.Windows.Forms.CheckBox();
		this.CHF37 = new System.Windows.Forms.CheckBox();
		this.CHF35 = new System.Windows.Forms.CheckBox();
		this.CHF34 = new System.Windows.Forms.CheckBox();
		this.CHF33 = new System.Windows.Forms.CheckBox();
		this.CHF27 = new System.Windows.Forms.CheckBox();
		this.CHF30 = new System.Windows.Forms.CheckBox();
		this.CHF28 = new System.Windows.Forms.CheckBox();
		this.CHF26 = new System.Windows.Forms.CheckBox();
		this.CHF25 = new System.Windows.Forms.CheckBox();
		this.CHF24 = new System.Windows.Forms.CheckBox();
		this.CHF23 = new System.Windows.Forms.CheckBox();
		this.CHF21 = new System.Windows.Forms.CheckBox();
		this.CHF20 = new System.Windows.Forms.CheckBox();
		this.CHF18 = new System.Windows.Forms.CheckBox();
		this.CHF60 = new System.Windows.Forms.CheckBox();
		this.CHF22 = new System.Windows.Forms.CheckBox();
		this.CHF9 = new System.Windows.Forms.CheckBox();
		this.CHF8 = new System.Windows.Forms.CheckBox();
		this.CHF6 = new System.Windows.Forms.CheckBox();
		this.CHF4 = new System.Windows.Forms.CheckBox();
		this.CHF3 = new System.Windows.Forms.CheckBox();
		this.CHF59 = new System.Windows.Forms.CheckBox();
		this.CHF61 = new System.Windows.Forms.CheckBox();
		this.CHF14 = new System.Windows.Forms.CheckBox();
		this.CHF12 = new System.Windows.Forms.CheckBox();
		this.CHF19 = new System.Windows.Forms.CheckBox();
		this.CHF11 = new System.Windows.Forms.CheckBox();
		this.CHF13 = new System.Windows.Forms.CheckBox();
		this.CHF10 = new System.Windows.Forms.CheckBox();
		this.CHF2 = new System.Windows.Forms.CheckBox();
		this.CHF1 = new System.Windows.Forms.CheckBox();
		this.CHF31 = new System.Windows.Forms.CheckBox();
		this.CHF50 = new System.Windows.Forms.CheckBox();
		this.CHF49 = new System.Windows.Forms.CheckBox();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._DGVUsuarios = new System.Windows.Forms.DataGridView();
		this._DGVUsuarios.CurrentCellChanged += new System.EventHandler(this.DGVUsuarios_CurrentCellChanged);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminar_MouseDown);
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this.Label5 = new System.Windows.Forms.Label();
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this.Label4 = new System.Windows.Forms.Label();
		this._TBAcceso = new System.Windows.Forms.TextBox();
		this._TBAcceso.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAcceso_KeyPress);
		this._TBNombre = new System.Windows.Forms.TextBox();
		this._TBNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBNombre_KeyPress);
		this.Label1 = new System.Windows.Forms.Label();
		this._TBCodigo = new System.Windows.Forms.TextBox();
		this._TBCodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCodigo_KeyPress);
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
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
		this.GBIngresos = new System.Windows.Forms.GroupBox();
		this.CBPredet = new System.Windows.Forms.ComboBox();
		this.CBIngreso = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.GBId = new System.Windows.Forms.GroupBox();
		this.Label10 = new System.Windows.Forms.Label();
		this._TBClave = new System.Windows.Forms.TextBox();
		this._TBClave.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBClave_KeyPress);
		this._TBCorreo = new System.Windows.Forms.TextBox();
		this._TBCorreo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCorreo_KeyPress);
		this.Label9 = new System.Windows.Forms.Label();
		this.CHHabilitado = new System.Windows.Forms.CheckBox();
		this.LU = new System.Windows.Forms.Label();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.GBFunciones = new System.Windows.Forms.GroupBox();
		this.RBQFarma = new System.Windows.Forms.RadioButton();
		this.RBEspecialista = new System.Windows.Forms.RadioButton();
		this.RBSupervisor = new System.Windows.Forms.RadioButton();
		this.RBConsultor = new System.Windows.Forms.RadioButton();
		this.RBDirector = new System.Windows.Forms.RadioButton();
		this.RBTecnologo = new System.Windows.Forms.RadioButton();
		this.RBAsistente = new System.Windows.Forms.RadioButton();
		this.Label77 = new System.Windows.Forms.Label();
		this.CBConjunto = new System.Windows.Forms.ComboBox();
		this._BWeb = new System.Windows.Forms.Button();
		this._BWeb.Click += new System.EventHandler(this.BWeb_Click);
		this.GBInformes.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PBFirma).BeginInit();
		this.GBAtributos.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVUsuarios).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.GBIngresos.SuspendLayout();
		this.GBId.SuspendLayout();
		this.GBFunciones.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button bPegar = this._BPegar;
		System.Drawing.Point location = new System.Drawing.Point(912, 649);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		System.Drawing.Size size = new System.Drawing.Size(69, 24);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 115;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(835, 649);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(69, 24);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 114;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSubir = this._BSubir;
		location = new System.Drawing.Point(194, 66);
		bSubir.Location = location;
		this._BSubir.Name = "BSubir";
		System.Windows.Forms.Button bSubir2 = this._BSubir;
		size = new System.Drawing.Size(69, 24);
		bSubir2.Size = size;
		this._BSubir.TabIndex = 41;
		this._BSubir.Text = "Subir";
		this._BSubir.UseVisualStyleBackColor = true;
		this.GBInformes.BackColor = System.Drawing.Color.Transparent;
		this.GBInformes.Controls.Add(this._BBorrar);
		this.GBInformes.Controls.Add(this.TBUbicacion);
		this.GBInformes.Controls.Add(this.Label2);
		this.GBInformes.Controls.Add(this.Label53);
		this.GBInformes.Controls.Add(this.CBTam);
		this.GBInformes.Controls.Add(this.Label54);
		this.GBInformes.Controls.Add(this._BRuta);
		this.GBInformes.Controls.Add(this.Label7);
		this.GBInformes.Controls.Add(this._PBFirma);
		this.GBInformes.Controls.Add(this.Label3);
		this.GBInformes.Controls.Add(this.TBId3);
		this.GBInformes.Controls.Add(this.TBId2);
		this.GBInformes.Controls.Add(this.TBId1);
		this.GBInformes.Enabled = false;
		System.Windows.Forms.GroupBox gBInformes = this.GBInformes;
		location = new System.Drawing.Point(10, 155);
		gBInformes.Location = location;
		this.GBInformes.Name = "GBInformes";
		System.Windows.Forms.GroupBox gBInformes2 = this.GBInformes;
		size = new System.Drawing.Size(293, 245);
		gBInformes2.Size = size;
		this.GBInformes.TabIndex = 40;
		this.GBInformes.TabStop = false;
		this.GBInformes.Text = "Informes";
		this._BBorrar.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBorrar = this._BBorrar;
		location = new System.Drawing.Point(179, 216);
		bBorrar.Location = location;
		this._BBorrar.Name = "BBorrar";
		System.Windows.Forms.Button bBorrar2 = this._BBorrar;
		size = new System.Drawing.Size(18, 25);
		bBorrar2.Size = size;
		this._BBorrar.TabIndex = 156;
		this._BBorrar.Text = "x";
		this._BBorrar.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BBorrar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBUbicacion = this.TBUbicacion;
		location = new System.Drawing.Point(81, 218);
		tBUbicacion.Location = location;
		this.TBUbicacion.Name = "TBUbicacion";
		this.TBUbicacion.ReadOnly = true;
		System.Windows.Forms.TextBox tBUbicacion2 = this.TBUbicacion;
		size = new System.Drawing.Size(65, 21);
		tBUbicacion2.Size = size;
		this.TBUbicacion.TabIndex = 102;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(15, 221);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label2.TabIndex = 101;
		this.Label2.Text = "Ubicación";
		this.Label53.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label53;
		location = new System.Drawing.Point(275, 221);
		label3.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label4 = this.Label53;
		size = new System.Drawing.Size(19, 13);
		label4.Size = size;
		this.Label53.TabIndex = 100;
		this.Label53.Text = "%";
		this.CBTam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTam.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTam.FormattingEnabled = true;
		this.CBTam.Items.AddRange(new object[20]
		{
			"100", "95", "90", "85", "80", "75", "70", "65", "60", "55",
			"50", "45", "40", "35", "30", "25", "20", "15", "10", "5"
		});
		System.Windows.Forms.ComboBox cBTam = this.CBTam;
		location = new System.Drawing.Point(220, 218);
		cBTam.Location = location;
		this.CBTam.Name = "CBTam";
		System.Windows.Forms.ComboBox cBTam2 = this.CBTam;
		size = new System.Drawing.Size(52, 21);
		cBTam2.Size = size;
		this.CBTam.TabIndex = 99;
		this.Label54.AutoSize = true;
		this.Label54.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label54;
		location = new System.Drawing.Point(201, 221);
		label5.Location = location;
		this.Label54.Name = "Label54";
		System.Windows.Forms.Label label6 = this.Label54;
		size = new System.Drawing.Size(16, 13);
		label6.Size = size;
		this.Label54.TabIndex = 98;
		this.Label54.Text = "T.";
		this._BRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRuta = this._BRuta;
		location = new System.Drawing.Point(149, 216);
		bRuta.Location = location;
		this._BRuta.Name = "BRuta";
		System.Windows.Forms.Button bRuta2 = this._BRuta;
		size = new System.Drawing.Size(28, 25);
		bRuta2.Size = size;
		this._BRuta.TabIndex = 49;
		this._BRuta.Text = "...";
		this._BRuta.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(39, 96);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.Label7.TabIndex = 27;
		this.Label7.Text = "Firma";
		this._PBFirma.BackColor = System.Drawing.Color.WhiteSmoke;
		this._PBFirma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBFirma = this._PBFirma;
		location = new System.Drawing.Point(81, 98);
		pBFirma.Location = location;
		this._PBFirma.Name = "PBFirma";
		System.Windows.Forms.PictureBox pBFirma2 = this._PBFirma;
		size = new System.Drawing.Size(191, 115);
		pBFirma2.Size = size;
		this._PBFirma.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._PBFirma.TabIndex = 26;
		this._PBFirma.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(23, 16);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(57, 13);
		label10.Size = size;
		this.Label3.TabIndex = 21;
		this.Label3.Text = "Identific.";
		this.TBId3.BackColor = System.Drawing.SystemColors.Control;
		this.TBId3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId3;
		location = new System.Drawing.Point(81, 69);
		tBId.Location = location;
		this.TBId3.MaxLength = 50;
		this.TBId3.Name = "TBId3";
		System.Windows.Forms.TextBox tBId2 = this.TBId3;
		size = new System.Drawing.Size(191, 23);
		tBId2.Size = size;
		this.TBId3.TabIndex = 25;
		this.TBId2.BackColor = System.Drawing.SystemColors.Control;
		this.TBId2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId3 = this.TBId2;
		location = new System.Drawing.Point(81, 43);
		tBId3.Location = location;
		this.TBId2.MaxLength = 50;
		this.TBId2.Name = "TBId2";
		System.Windows.Forms.TextBox tBId4 = this.TBId2;
		size = new System.Drawing.Size(191, 23);
		tBId4.Size = size;
		this.TBId2.TabIndex = 22;
		this.TBId1.BackColor = System.Drawing.SystemColors.Control;
		this.TBId1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId5 = this.TBId1;
		location = new System.Drawing.Point(81, 17);
		tBId5.Location = location;
		this.TBId1.MaxLength = 50;
		this.TBId1.Name = "TBId1";
		System.Windows.Forms.TextBox tBId6 = this.TBId1;
		size = new System.Drawing.Size(191, 23);
		tBId6.Size = size;
		this.TBId1.TabIndex = 23;
		System.Windows.Forms.Button bMostrar = this._BMostrar;
		location = new System.Drawing.Point(159, 402);
		bMostrar.Location = location;
		this._BMostrar.Name = "BMostrar";
		System.Windows.Forms.Button bMostrar2 = this._BMostrar;
		size = new System.Drawing.Size(66, 23);
		bMostrar2.Size = size;
		this._BMostrar.TabIndex = 158;
		this._BMostrar.Text = "Mostrar";
		this._BMostrar.UseVisualStyleBackColor = true;
		this.GBAtributos.BackColor = System.Drawing.Color.Transparent;
		this.GBAtributos.Controls.Add(this.CHF68);
		this.GBAtributos.Controls.Add(this.CHF67);
		this.GBAtributos.Controls.Add(this.CHF66);
		this.GBAtributos.Controls.Add(this.CHF65);
		this.GBAtributos.Controls.Add(this.CHF64);
		this.GBAtributos.Controls.Add(this.CHF7);
		this.GBAtributos.Controls.Add(this.CHF99);
		this.GBAtributos.Controls.Add(this.CHF62);
		this.GBAtributos.Controls.Add(this.CHF5);
		this.GBAtributos.Controls.Add(this.CHF63);
		this.GBAtributos.Controls.Add(this.CHF17);
		this.GBAtributos.Controls.Add(this.CHF16);
		this.GBAtributos.Controls.Add(this.CHF15);
		this.GBAtributos.Controls.Add(this.CHF58);
		this.GBAtributos.Controls.Add(this.CHF57);
		this.GBAtributos.Controls.Add(this.CHF56);
		this.GBAtributos.Controls.Add(this.CHF55);
		this.GBAtributos.Controls.Add(this.CHF32);
		this.GBAtributos.Controls.Add(this.CHF36);
		this.GBAtributos.Controls.Add(this.CHF54);
		this.GBAtributos.Controls.Add(this.CHF53);
		this.GBAtributos.Controls.Add(this.CHF52);
		this.GBAtributos.Controls.Add(this.CHF51);
		this.GBAtributos.Controls.Add(this.CHF29);
		this.GBAtributos.Controls.Add(this.CHF48);
		this.GBAtributos.Controls.Add(this.CHF47);
		this.GBAtributos.Controls.Add(this.CHF46);
		this.GBAtributos.Controls.Add(this.CHF45);
		this.GBAtributos.Controls.Add(this.CHF44);
		this.GBAtributos.Controls.Add(this.CHF43);
		this.GBAtributos.Controls.Add(this.CHF42);
		this.GBAtributos.Controls.Add(this.CHF41);
		this.GBAtributos.Controls.Add(this.CHF40);
		this.GBAtributos.Controls.Add(this.CHF39);
		this.GBAtributos.Controls.Add(this.CHF38);
		this.GBAtributos.Controls.Add(this.CHF37);
		this.GBAtributos.Controls.Add(this.CHF35);
		this.GBAtributos.Controls.Add(this.CHF34);
		this.GBAtributos.Controls.Add(this.CHF33);
		this.GBAtributos.Controls.Add(this.CHF27);
		this.GBAtributos.Controls.Add(this.CHF30);
		this.GBAtributos.Controls.Add(this.CHF28);
		this.GBAtributos.Controls.Add(this.CHF26);
		this.GBAtributos.Controls.Add(this.CHF25);
		this.GBAtributos.Controls.Add(this.CHF24);
		this.GBAtributos.Controls.Add(this.CHF23);
		this.GBAtributos.Controls.Add(this.CHF21);
		this.GBAtributos.Controls.Add(this.CHF20);
		this.GBAtributos.Controls.Add(this.CHF18);
		this.GBAtributos.Controls.Add(this.CHF60);
		this.GBAtributos.Controls.Add(this.CHF22);
		this.GBAtributos.Controls.Add(this.CHF9);
		this.GBAtributos.Controls.Add(this.CHF8);
		this.GBAtributos.Controls.Add(this.CHF6);
		this.GBAtributos.Controls.Add(this.CHF4);
		this.GBAtributos.Controls.Add(this.CHF3);
		this.GBAtributos.Controls.Add(this.CHF59);
		this.GBAtributos.Controls.Add(this.CHF61);
		this.GBAtributos.Controls.Add(this.CHF14);
		this.GBAtributos.Controls.Add(this.CHF12);
		this.GBAtributos.Controls.Add(this.CHF19);
		this.GBAtributos.Controls.Add(this.CHF11);
		this.GBAtributos.Controls.Add(this.CHF13);
		this.GBAtributos.Controls.Add(this.CHF10);
		this.GBAtributos.Controls.Add(this.CHF2);
		this.GBAtributos.Controls.Add(this.CHF1);
		this.GBAtributos.Enabled = false;
		System.Windows.Forms.GroupBox gBAtributos = this.GBAtributos;
		location = new System.Drawing.Point(315, 66);
		gBAtributos.Location = location;
		this.GBAtributos.Name = "GBAtributos";
		System.Windows.Forms.GroupBox gBAtributos2 = this.GBAtributos;
		size = new System.Drawing.Size(682, 578);
		gBAtributos2.Size = size;
		this.GBAtributos.TabIndex = 3;
		this.GBAtributos.TabStop = false;
		this.GBAtributos.Text = "Atributos";
		this.CHF68.AutoSize = true;
		this.CHF68.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF = this.CHF68;
		location = new System.Drawing.Point(185, 518);
		cHF.Location = location;
		this.CHF68.Name = "CHF68";
		System.Windows.Forms.CheckBox cHF2 = this.CHF68;
		size = new System.Drawing.Size(180, 17);
		cHF2.Size = size;
		this.CHF68.TabIndex = 79;
		this.CHF68.Text = "Recuperación de Respaldos";
		this.CHF68.UseVisualStyleBackColor = true;
		this.CHF67.AutoSize = true;
		this.CHF67.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF3 = this.CHF67;
		location = new System.Drawing.Point(583, 338);
		cHF3.Location = location;
		this.CHF67.Name = "CHF67";
		System.Windows.Forms.CheckBox cHF4 = this.CHF67;
		size = new System.Drawing.Size(100, 17);
		cHF4.Size = size;
		this.CHF67.TabIndex = 78;
		this.CHF67.Text = "Usuarios Web";
		this.CHF67.UseVisualStyleBackColor = true;
		this.CHF66.AutoSize = true;
		this.CHF66.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF5 = this.CHF66;
		location = new System.Drawing.Point(34, 554);
		cHF5.Location = location;
		this.CHF66.Name = "CHF66";
		System.Windows.Forms.CheckBox cHF6 = this.CHF66;
		size = new System.Drawing.Size(278, 17);
		cHF6.Size = size;
		this.CHF66.TabIndex = 77;
		this.CHF66.Text = "Revisión de Registro de Sesiones y Acciones";
		this.CHF66.UseVisualStyleBackColor = true;
		this.CHF65.AutoSize = true;
		this.CHF65.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF7 = this.CHF65;
		location = new System.Drawing.Point(359, 464);
		cHF7.Location = location;
		this.CHF65.Name = "CHF65";
		System.Windows.Forms.CheckBox cHF8 = this.CHF65;
		size = new System.Drawing.Size(262, 17);
		cHF8.Size = size;
		this.CHF65.TabIndex = 76;
		this.CHF65.Text = "Actualización de Criterios para Estadística";
		this.CHF65.UseVisualStyleBackColor = true;
		this.CHF64.AutoSize = true;
		this.CHF64.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF9 = this.CHF64;
		location = new System.Drawing.Point(33, 50);
		cHF9.Location = location;
		this.CHF64.Name = "CHF64";
		System.Windows.Forms.CheckBox cHF10 = this.CHF64;
		size = new System.Drawing.Size(183, 17);
		cHF10.Size = size;
		this.CHF64.TabIndex = 75;
		this.CHF64.Text = "Configuración de Citaciones";
		this.CHF64.UseVisualStyleBackColor = true;
		this.CHF7.AutoSize = true;
		this.CHF7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF11 = this.CHF7;
		location = new System.Drawing.Point(34, 158);
		cHF11.Location = location;
		this.CHF7.Name = "CHF7";
		System.Windows.Forms.CheckBox cHF12 = this.CHF7;
		size = new System.Drawing.Size(243, 17);
		cHF12.Size = size;
		this.CHF7.TabIndex = 74;
		this.CHF7.Text = "Modificación de Ordenes de Exámenes";
		this.CHF7.UseVisualStyleBackColor = true;
		this.CHF99.AutoSize = true;
		this.CHF99.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF13 = this.CHF99;
		location = new System.Drawing.Point(359, 554);
		cHF13.Location = location;
		this.CHF99.Name = "CHF99";
		System.Windows.Forms.CheckBox cHF14 = this.CHF99;
		size = new System.Drawing.Size(268, 17);
		cHF14.Size = size;
		this.CHF99.TabIndex = 72;
		this.CHF99.Text = "Instalación de Actualizaciones Automáticas";
		this.CHF99.UseVisualStyleBackColor = true;
		this.CHF62.AutoSize = true;
		this.CHF62.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF15 = this.CHF62;
		location = new System.Drawing.Point(377, 536);
		cHF15.Location = location;
		this.CHF62.Name = "CHF62";
		System.Windows.Forms.CheckBox cHF16 = this.CHF62;
		size = new System.Drawing.Size(212, 17);
		cHF16.Size = size;
		this.CHF62.TabIndex = 70;
		this.CHF62.Text = "Estadística de Control de Calidad";
		this.CHF62.UseVisualStyleBackColor = true;
		this.CHF5.AutoSize = true;
		this.CHF5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF17 = this.CHF5;
		location = new System.Drawing.Point(15, 122);
		cHF17.Location = location;
		this.CHF5.Name = "CHF5";
		System.Windows.Forms.CheckBox cHF18 = this.CHF5;
		size = new System.Drawing.Size(287, 17);
		cHF18.Size = size;
		this.CHF5.TabIndex = 69;
		this.CHF5.Text = "Ingreso de Ordenes de Exámenes y Pacientes";
		this.CHF5.UseVisualStyleBackColor = true;
		this.CHF63.AutoSize = true;
		this.CHF63.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF19 = this.CHF63;
		location = new System.Drawing.Point(15, 104);
		cHF19.Location = location;
		this.CHF63.Name = "CHF63";
		System.Windows.Forms.CheckBox cHF20 = this.CHF63;
		size = new System.Drawing.Size(200, 17);
		cHF20.Size = size;
		this.CHF63.TabIndex = 68;
		this.CHF63.Text = "Toma y Recepción de Muestras";
		this.CHF63.UseVisualStyleBackColor = true;
		this.CHF17.AutoSize = true;
		this.CHF17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF21 = this.CHF17;
		location = new System.Drawing.Point(33, 338);
		cHF21.Location = location;
		this.CHF17.Name = "CHF17";
		System.Windows.Forms.CheckBox cHF22 = this.CHF17;
		size = new System.Drawing.Size(230, 17);
		cHF22.Size = size;
		this.CHF17.TabIndex = 67;
		this.CHF17.Text = "Inclusión de Comentarios a Historial";
		this.CHF17.UseVisualStyleBackColor = true;
		this.CHF16.AutoSize = true;
		this.CHF16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF23 = this.CHF16;
		location = new System.Drawing.Point(33, 320);
		cHF23.Location = location;
		this.CHF16.Name = "CHF16";
		System.Windows.Forms.CheckBox cHF24 = this.CHF16;
		size = new System.Drawing.Size(212, 17);
		cHF24.Size = size;
		this.CHF16.TabIndex = 66;
		this.CHF16.Text = "Revisión de Histórico de Paciente";
		this.CHF16.UseVisualStyleBackColor = true;
		this.CHF15.AutoSize = true;
		this.CHF15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF25 = this.CHF15;
		location = new System.Drawing.Point(15, 302);
		cHF25.Location = location;
		this.CHF15.Name = "CHF15";
		System.Windows.Forms.CheckBox cHF26 = this.CHF15;
		size = new System.Drawing.Size(283, 17);
		cHF26.Size = size;
		this.CHF15.TabIndex = 65;
		this.CHF15.Text = "Revisión de Historial de Ordenes y Exámenes";
		this.CHF15.UseVisualStyleBackColor = true;
		this.CHF58.AutoSize = true;
		this.CHF58.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF27 = this.CHF58;
		location = new System.Drawing.Point(377, 446);
		cHF27.Location = location;
		this.CHF58.Name = "CHF58";
		System.Windows.Forms.CheckBox cHF28 = this.CHF58;
		size = new System.Drawing.Size(258, 17);
		cHF28.Size = size;
		this.CHF58.TabIndex = 64;
		this.CHF58.Text = "Mantención de Valorización de Exámenes";
		this.CHF58.UseVisualStyleBackColor = true;
		this.CHF57.AutoSize = true;
		this.CHF57.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF29 = this.CHF57;
		location = new System.Drawing.Point(377, 428);
		cHF29.Location = location;
		this.CHF57.Name = "CHF57";
		System.Windows.Forms.CheckBox cHF30 = this.CHF57;
		size = new System.Drawing.Size(230, 17);
		cHF30.Size = size;
		this.CHF57.TabIndex = 63;
		this.CHF57.Text = "Mantención de Formatos de Planillas";
		this.CHF57.UseVisualStyleBackColor = true;
		this.CHF56.AutoSize = true;
		this.CHF56.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF31 = this.CHF56;
		location = new System.Drawing.Point(377, 410);
		cHF31.Location = location;
		this.CHF56.Name = "CHF56";
		System.Windows.Forms.CheckBox cHF32 = this.CHF56;
		size = new System.Drawing.Size(306, 17);
		cHF32.Size = size;
		this.CHF56.TabIndex = 62;
		this.CHF56.Text = "Mantención de Formato de Ingreso de Resultados";
		this.CHF56.UseVisualStyleBackColor = true;
		this.CHF55.AutoSize = true;
		this.CHF55.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF33 = this.CHF55;
		location = new System.Drawing.Point(377, 392);
		cHF33.Location = location;
		this.CHF55.Name = "CHF55";
		System.Windows.Forms.CheckBox cHF34 = this.CHF55;
		size = new System.Drawing.Size(224, 17);
		cHF34.Size = size;
		this.CHF55.TabIndex = 61;
		this.CHF55.Text = "Mantención de Formato de Informe";
		this.CHF55.UseVisualStyleBackColor = true;
		this.CHF32.AutoSize = true;
		this.CHF32.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF35 = this.CHF32;
		location = new System.Drawing.Point(359, 14);
		cHF35.Location = location;
		this.CHF32.Name = "CHF32";
		System.Windows.Forms.CheckBox cHF36 = this.CHF32;
		size = new System.Drawing.Size(247, 17);
		cHF36.Size = size;
		this.CHF32.TabIndex = 29;
		this.CHF32.Text = "Modificación de Formatos de Impresión";
		this.CHF32.UseVisualStyleBackColor = true;
		this.CHF36.AutoSize = true;
		this.CHF36.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF37 = this.CHF36;
		location = new System.Drawing.Point(359, 104);
		cHF37.Location = location;
		this.CHF36.Name = "CHF36";
		System.Windows.Forms.CheckBox cHF38 = this.CHF36;
		size = new System.Drawing.Size(265, 17);
		cHF38.Size = size;
		this.CHF36.TabIndex = 17;
		this.CHF36.Text = "Mantención de Elemento 1 y Agrupaciones";
		this.CHF36.UseVisualStyleBackColor = true;
		this.CHF54.AutoSize = true;
		this.CHF54.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF39 = this.CHF54;
		location = new System.Drawing.Point(359, 374);
		cHF39.Location = location;
		this.CHF54.Name = "CHF54";
		System.Windows.Forms.CheckBox cHF40 = this.CHF54;
		size = new System.Drawing.Size(259, 17);
		cHF40.Size = size;
		this.CHF54.TabIndex = 27;
		this.CHF54.Text = "Mantención de Definición de Prestaciones";
		this.CHF54.UseVisualStyleBackColor = true;
		this.CHF53.AutoSize = true;
		this.CHF53.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF41 = this.CHF53;
		location = new System.Drawing.Point(377, 356);
		cHF41.Location = location;
		this.CHF53.Name = "CHF53";
		System.Windows.Forms.CheckBox cHF42 = this.CHF53;
		size = new System.Drawing.Size(163, 17);
		cHF42.Size = size;
		this.CHF53.TabIndex = 60;
		this.CHF53.Text = "Mantención de Pacientes";
		this.CHF53.UseVisualStyleBackColor = true;
		this.CHF52.AutoSize = true;
		this.CHF52.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF43 = this.CHF52;
		location = new System.Drawing.Point(359, 338);
		cHF43.Location = location;
		this.CHF52.Name = "CHF52";
		System.Windows.Forms.CheckBox cHF44 = this.CHF52;
		size = new System.Drawing.Size(221, 17);
		cHF44.Size = size;
		this.CHF52.TabIndex = 59;
		this.CHF52.Text = "Mantención de Usuario Laboratorio";
		this.CHF52.UseVisualStyleBackColor = true;
		this.CHF51.AutoSize = true;
		this.CHF51.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF45 = this.CHF51;
		location = new System.Drawing.Point(359, 320);
		cHF45.Location = location;
		this.CHF51.Name = "CHF51";
		System.Windows.Forms.CheckBox cHF46 = this.CHF51;
		size = new System.Drawing.Size(229, 17);
		cHF46.Size = size;
		this.CHF51.TabIndex = 58;
		this.CHF51.Text = "Mantención de Elementos de Costos";
		this.CHF51.UseVisualStyleBackColor = true;
		this.CHF29.AutoSize = true;
		this.CHF29.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF47 = this.CHF29;
		location = new System.Drawing.Point(15, 518);
		cHF47.Location = location;
		this.CHF29.Name = "CHF29";
		System.Windows.Forms.CheckBox cHF48 = this.CHF29;
		size = new System.Drawing.Size(168, 17);
		cHF48.Size = size;
		this.CHF29.TabIndex = 26;
		this.CHF29.Text = "Generación de Respaldos";
		this.CHF29.UseVisualStyleBackColor = true;
		this.CHF48.AutoSize = true;
		this.CHF48.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF49 = this.CHF48;
		location = new System.Drawing.Point(376, 68);
		cHF49.Location = location;
		this.CHF48.Name = "CHF48";
		System.Windows.Forms.CheckBox cHF50 = this.CHF48;
		size = new System.Drawing.Size(233, 17);
		cHF50.Size = size;
		this.CHF48.TabIndex = 55;
		this.CHF48.Text = "Modificación de Formatos de Recibos";
		this.CHF48.UseVisualStyleBackColor = true;
		this.CHF47.AutoSize = true;
		this.CHF47.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF51 = this.CHF47;
		location = new System.Drawing.Point(376, 176);
		cHF51.Location = location;
		this.CHF47.Name = "CHF47";
		System.Windows.Forms.CheckBox cHF52 = this.CHF47;
		size = new System.Drawing.Size(206, 17);
		cHF52.Size = size;
		this.CHF47.TabIndex = 54;
		this.CHF47.Text = "Mantención de Tipos de Muestra";
		this.CHF47.UseVisualStyleBackColor = true;
		this.CHF46.AutoSize = true;
		this.CHF46.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF53 = this.CHF46;
		location = new System.Drawing.Point(376, 302);
		cHF53.Location = location;
		this.CHF46.Name = "CHF46";
		System.Windows.Forms.CheckBox cHF54 = this.CHF46;
		size = new System.Drawing.Size(180, 17);
		cHF54.Size = size;
		this.CHF46.TabIndex = 53;
		this.CHF46.Text = "Mantención de Elemento 16";
		this.CHF46.UseVisualStyleBackColor = true;
		this.CHF45.AutoSize = true;
		this.CHF45.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF55 = this.CHF45;
		location = new System.Drawing.Point(376, 284);
		cHF55.Location = location;
		this.CHF45.Name = "CHF45";
		System.Windows.Forms.CheckBox cHF56 = this.CHF45;
		size = new System.Drawing.Size(180, 17);
		cHF56.Size = size;
		this.CHF45.TabIndex = 52;
		this.CHF45.Text = "Mantención de Elemento 10";
		this.CHF45.UseVisualStyleBackColor = true;
		this.CHF44.AutoSize = true;
		this.CHF44.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF57 = this.CHF44;
		location = new System.Drawing.Point(376, 266);
		cHF57.Location = location;
		this.CHF44.Name = "CHF44";
		System.Windows.Forms.CheckBox cHF58 = this.CHF44;
		size = new System.Drawing.Size(173, 17);
		cHF58.Size = size;
		this.CHF44.TabIndex = 51;
		this.CHF44.Text = "Mantención de Elemento 9";
		this.CHF44.UseVisualStyleBackColor = true;
		this.CHF43.AutoSize = true;
		this.CHF43.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF59 = this.CHF43;
		location = new System.Drawing.Point(376, 248);
		cHF59.Location = location;
		this.CHF43.Name = "CHF43";
		System.Windows.Forms.CheckBox cHF60 = this.CHF43;
		size = new System.Drawing.Size(173, 17);
		cHF60.Size = size;
		this.CHF43.TabIndex = 50;
		this.CHF43.Text = "Mantención de Elemento 8";
		this.CHF43.UseVisualStyleBackColor = true;
		this.CHF42.AutoSize = true;
		this.CHF42.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF61 = this.CHF42;
		location = new System.Drawing.Point(376, 230);
		cHF61.Location = location;
		this.CHF42.Name = "CHF42";
		System.Windows.Forms.CheckBox cHF62 = this.CHF42;
		size = new System.Drawing.Size(173, 17);
		cHF62.Size = size;
		this.CHF42.TabIndex = 49;
		this.CHF42.Text = "Mantención de Elemento 7";
		this.CHF42.UseVisualStyleBackColor = true;
		this.CHF41.AutoSize = true;
		this.CHF41.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF63 = this.CHF41;
		location = new System.Drawing.Point(376, 212);
		cHF63.Location = location;
		this.CHF41.Name = "CHF41";
		System.Windows.Forms.CheckBox cHF64 = this.CHF41;
		size = new System.Drawing.Size(173, 17);
		cHF64.Size = size;
		this.CHF41.TabIndex = 48;
		this.CHF41.Text = "Mantención de Elemento 6";
		this.CHF41.UseVisualStyleBackColor = true;
		this.CHF40.AutoSize = true;
		this.CHF40.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF65 = this.CHF40;
		location = new System.Drawing.Point(359, 194);
		cHF65.Location = location;
		this.CHF40.Name = "CHF40";
		System.Windows.Forms.CheckBox cHF66 = this.CHF40;
		size = new System.Drawing.Size(173, 17);
		cHF66.Size = size;
		this.CHF40.TabIndex = 47;
		this.CHF40.Text = "Mantención de Elemento 5";
		this.CHF40.UseVisualStyleBackColor = true;
		this.CHF39.AutoSize = true;
		this.CHF39.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF67 = this.CHF39;
		location = new System.Drawing.Point(376, 158);
		cHF67.Location = location;
		this.CHF39.Name = "CHF39";
		System.Windows.Forms.CheckBox cHF68 = this.CHF39;
		size = new System.Drawing.Size(173, 17);
		cHF68.Size = size;
		this.CHF39.TabIndex = 46;
		this.CHF39.Text = "Mantención de Elemento 4";
		this.CHF39.UseVisualStyleBackColor = true;
		this.CHF38.AutoSize = true;
		this.CHF38.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF69 = this.CHF38;
		location = new System.Drawing.Point(376, 140);
		cHF69.Location = location;
		this.CHF38.Name = "CHF38";
		System.Windows.Forms.CheckBox cHF70 = this.CHF38;
		size = new System.Drawing.Size(173, 17);
		cHF70.Size = size;
		this.CHF38.TabIndex = 45;
		this.CHF38.Text = "Mantención de Elemento 3";
		this.CHF38.UseVisualStyleBackColor = true;
		this.CHF37.AutoSize = true;
		this.CHF37.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF71 = this.CHF37;
		location = new System.Drawing.Point(376, 122);
		cHF71.Location = location;
		this.CHF37.Name = "CHF37";
		System.Windows.Forms.CheckBox cHF72 = this.CHF37;
		size = new System.Drawing.Size(173, 17);
		cHF72.Size = size;
		this.CHF37.TabIndex = 44;
		this.CHF37.Text = "Mantención de Elemento 2";
		this.CHF37.UseVisualStyleBackColor = true;
		this.CHF35.AutoSize = true;
		this.CHF35.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF73 = this.CHF35;
		location = new System.Drawing.Point(376, 86);
		cHF73.Location = location;
		this.CHF35.Name = "CHF35";
		System.Windows.Forms.CheckBox cHF74 = this.CHF35;
		size = new System.Drawing.Size(241, 17);
		cHF74.Size = size;
		this.CHF35.TabIndex = 43;
		this.CHF35.Text = "Modificación de Formatos de Etiquetas";
		this.CHF35.UseVisualStyleBackColor = true;
		this.CHF34.AutoSize = true;
		this.CHF34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF75 = this.CHF34;
		location = new System.Drawing.Point(376, 50);
		cHF75.Location = location;
		this.CHF34.Name = "CHF34";
		System.Windows.Forms.CheckBox cHF76 = this.CHF34;
		size = new System.Drawing.Size(235, 17);
		cHF76.Size = size;
		this.CHF34.TabIndex = 42;
		this.CHF34.Text = "Modificación de Formatos de Listados";
		this.CHF34.UseVisualStyleBackColor = true;
		this.CHF33.AutoSize = true;
		this.CHF33.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF77 = this.CHF33;
		location = new System.Drawing.Point(376, 32);
		cHF77.Location = location;
		this.CHF33.Name = "CHF33";
		System.Windows.Forms.CheckBox cHF78 = this.CHF33;
		size = new System.Drawing.Size(286, 17);
		cHF78.Size = size;
		this.CHF33.TabIndex = 41;
		this.CHF33.Text = "Modificación de Formatos de Hojas de Trabajo";
		this.CHF33.UseVisualStyleBackColor = true;
		this.CHF27.AutoSize = true;
		this.CHF27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF79 = this.CHF27;
		location = new System.Drawing.Point(15, 500);
		cHF79.Location = location;
		this.CHF27.Name = "CHF27";
		System.Windows.Forms.CheckBox cHF80 = this.CHF27;
		size = new System.Drawing.Size(262, 17);
		cHF80.Size = size;
		this.CHF27.TabIndex = 40;
		this.CHF27.Text = "Ingreso y Modificación de Datos de Pagos";
		this.CHF27.UseVisualStyleBackColor = true;
		this.CHF30.AutoSize = true;
		this.CHF30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF81 = this.CHF30;
		location = new System.Drawing.Point(15, 536);
		cHF81.Location = location;
		this.CHF30.Name = "CHF30";
		System.Windows.Forms.CheckBox cHF82 = this.CHF30;
		size = new System.Drawing.Size(277, 17);
		cHF82.Size = size;
		this.CHF30.TabIndex = 39;
		this.CHF30.Text = "Creación automática de Periodos mensuales";
		this.CHF30.UseVisualStyleBackColor = true;
		this.CHF28.AutoSize = true;
		this.CHF28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF83 = this.CHF28;
		location = new System.Drawing.Point(15, 518);
		cHF83.Location = location;
		this.CHF28.Name = "CHF28";
		System.Windows.Forms.CheckBox cHF84 = this.CHF28;
		size = new System.Drawing.Size(161, 17);
		cHF84.Size = size;
		this.CHF28.TabIndex = 38;
		this.CHF28.Text = "Transferencias de Datos";
		this.CHF28.UseVisualStyleBackColor = true;
		this.CHF28.Visible = false;
		this.CHF26.AutoSize = true;
		this.CHF26.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF85 = this.CHF26;
		location = new System.Drawing.Point(33, 482);
		cHF85.Location = location;
		this.CHF26.Name = "CHF26";
		System.Windows.Forms.CheckBox cHF86 = this.CHF26;
		size = new System.Drawing.Size(208, 17);
		cHF86.Size = size;
		this.CHF26.TabIndex = 37;
		this.CHF26.Text = "Actualización desde y hacia Web";
		this.CHF26.UseVisualStyleBackColor = true;
		this.CHF25.AutoSize = true;
		this.CHF25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF87 = this.CHF25;
		location = new System.Drawing.Point(191, 464);
		cHF87.Location = location;
		this.CHF25.Name = "CHF25";
		System.Windows.Forms.CheckBox cHF88 = this.CHF25;
		size = new System.Drawing.Size(168, 17);
		cHF88.Size = size;
		this.CHF25.TabIndex = 36;
		this.CHF25.Text = "Incorporación desde Web";
		this.CHF25.UseVisualStyleBackColor = true;
		this.CHF24.AutoSize = true;
		this.CHF24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF89 = this.CHF24;
		location = new System.Drawing.Point(15, 464);
		cHF89.Location = location;
		this.CHF24.Name = "CHF24";
		System.Windows.Forms.CheckBox cHF90 = this.CHF24;
		size = new System.Drawing.Size(177, 17);
		cHF90.Size = size;
		this.CHF24.TabIndex = 35;
		this.CHF24.Text = "Envío de Resultados a Web";
		this.CHF24.UseVisualStyleBackColor = true;
		this.CHF23.AutoSize = true;
		this.CHF23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF91 = this.CHF23;
		location = new System.Drawing.Point(33, 446);
		cHF91.Location = location;
		this.CHF23.Name = "CHF23";
		System.Windows.Forms.CheckBox cHF92 = this.CHF23;
		size = new System.Drawing.Size(230, 17);
		cHF92.Size = size;
		this.CHF23.TabIndex = 34;
		this.CHF23.Text = "Generación de Informes en Carpeta";
		this.CHF23.UseVisualStyleBackColor = true;
		this.CHF21.AutoSize = true;
		this.CHF21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF93 = this.CHF21;
		location = new System.Drawing.Point(33, 410);
		cHF93.Location = location;
		this.CHF21.Name = "CHF21";
		System.Windows.Forms.CheckBox cHF94 = this.CHF21;
		size = new System.Drawing.Size(318, 17);
		cHF94.Size = size;
		this.CHF21.TabIndex = 33;
		this.CHF21.Text = "Impresión de Listados Resumen y Hojas de Trabajo";
		this.CHF21.UseVisualStyleBackColor = true;
		this.CHF20.AutoSize = true;
		this.CHF20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF95 = this.CHF20;
		location = new System.Drawing.Point(33, 392);
		cHF95.Location = location;
		this.CHF20.Name = "CHF20";
		System.Windows.Forms.CheckBox cHF96 = this.CHF20;
		size = new System.Drawing.Size(187, 17);
		cHF96.Size = size;
		this.CHF20.TabIndex = 32;
		this.CHF20.Text = "Impresión de Comprobantes";
		this.CHF20.UseVisualStyleBackColor = true;
		this.CHF18.AutoSize = true;
		this.CHF18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF97 = this.CHF18;
		location = new System.Drawing.Point(15, 356);
		cHF97.Location = location;
		this.CHF18.Name = "CHF18";
		System.Windows.Forms.CheckBox cHF98 = this.CHF18;
		size = new System.Drawing.Size(242, 17);
		cHF98.Size = size;
		this.CHF18.TabIndex = 31;
		this.CHF18.Text = "Operación con Exámenes Restringidos";
		this.CHF18.UseVisualStyleBackColor = true;
		this.CHF60.AutoSize = true;
		this.CHF60.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF99 = this.CHF60;
		location = new System.Drawing.Point(377, 500);
		cHF99.Location = location;
		this.CHF60.Name = "CHF60";
		System.Windows.Forms.CheckBox cHF100 = this.CHF60;
		size = new System.Drawing.Size(298, 17);
		cHF100.Size = size;
		this.CHF60.TabIndex = 30;
		this.CHF60.Text = "Generación de Informes Estadísticos Específicos";
		this.CHF60.UseVisualStyleBackColor = true;
		this.CHF22.AutoSize = true;
		this.CHF22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF101 = this.CHF22;
		location = new System.Drawing.Point(15, 428);
		cHF101.Location = location;
		this.CHF22.Name = "CHF22";
		System.Windows.Forms.CheckBox cHF102 = this.CHF22;
		size = new System.Drawing.Size(320, 17);
		cHF102.Size = size;
		this.CHF22.TabIndex = 24;
		this.CHF22.Text = "Impresión de Informes de Resultados de Exámenes";
		this.CHF22.UseVisualStyleBackColor = true;
		this.CHF9.AutoSize = true;
		this.CHF9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF103 = this.CHF9;
		location = new System.Drawing.Point(15, 194);
		cHF103.Location = location;
		this.CHF9.Name = "CHF9";
		System.Windows.Forms.CheckBox cHF104 = this.CHF9;
		size = new System.Drawing.Size(294, 17);
		cHF104.Size = size;
		this.CHF9.TabIndex = 23;
		this.CHF9.Text = "Ingreso de Resultados de Exámenes por Orden";
		this.CHF9.UseVisualStyleBackColor = true;
		this.CHF8.AutoSize = true;
		this.CHF8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF105 = this.CHF8;
		location = new System.Drawing.Point(34, 176);
		cHF105.Location = location;
		this.CHF8.Name = "CHF8";
		System.Windows.Forms.CheckBox cHF106 = this.CHF8;
		size = new System.Drawing.Size(238, 17);
		cHF106.Size = size;
		this.CHF8.TabIndex = 22;
		this.CHF8.Text = "Eliminación de Ordenes de Exámenes";
		this.CHF8.UseVisualStyleBackColor = true;
		this.CHF6.AutoSize = true;
		this.CHF6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF107 = this.CHF6;
		location = new System.Drawing.Point(34, 140);
		cHF107.Location = location;
		this.CHF6.Name = "CHF6";
		System.Windows.Forms.CheckBox cHF108 = this.CHF6;
		size = new System.Drawing.Size(319, 17);
		cHF108.Size = size;
		this.CHF6.TabIndex = 21;
		this.CHF6.Text = "Modificación de Pacientes en Ordenes de Exámenes";
		this.CHF6.UseVisualStyleBackColor = true;
		this.CHF4.AutoSize = true;
		this.CHF4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF109 = this.CHF4;
		location = new System.Drawing.Point(34, 86);
		cHF109.Location = location;
		this.CHF4.Name = "CHF4";
		System.Windows.Forms.CheckBox cHF110 = this.CHF4;
		size = new System.Drawing.Size(181, 17);
		cHF110.Size = size;
		this.CHF4.TabIndex = 20;
		this.CHF4.Text = "Eliminación de Cotizaciones";
		this.CHF4.UseVisualStyleBackColor = true;
		this.CHF3.AutoSize = true;
		this.CHF3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF111 = this.CHF3;
		location = new System.Drawing.Point(15, 68);
		cHF111.Location = location;
		this.CHF3.Name = "CHF3";
		System.Windows.Forms.CheckBox cHF112 = this.CHF3;
		size = new System.Drawing.Size(245, 17);
		cHF112.Size = size;
		this.CHF3.TabIndex = 19;
		this.CHF3.Text = "Ingreso y Modificación de Cotizaciones";
		this.CHF3.UseVisualStyleBackColor = true;
		this.CHF59.AutoSize = true;
		this.CHF59.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF113 = this.CHF59;
		location = new System.Drawing.Point(377, 482);
		cHF113.Location = location;
		this.CHF59.Name = "CHF59";
		System.Windows.Forms.CheckBox cHF114 = this.CHF59;
		size = new System.Drawing.Size(294, 17);
		cHF114.Size = size;
		this.CHF59.TabIndex = 18;
		this.CHF59.Text = "Generación de Informes Estadísticos Generales";
		this.CHF59.UseVisualStyleBackColor = true;
		this.CHF61.AutoSize = true;
		this.CHF61.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF115 = this.CHF61;
		location = new System.Drawing.Point(377, 518);
		cHF115.Location = location;
		this.CHF61.Name = "CHF61";
		System.Windows.Forms.CheckBox cHF116 = this.CHF61;
		size = new System.Drawing.Size(301, 17);
		cHF116.Size = size;
		this.CHF61.TabIndex = 16;
		this.CHF61.Text = "Generación de Informes Estadísticos Valorizados";
		this.CHF61.UseVisualStyleBackColor = true;
		this.CHF14.AutoSize = true;
		this.CHF14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF117 = this.CHF14;
		location = new System.Drawing.Point(32, 284);
		cHF117.Location = location;
		this.CHF14.Name = "CHF14";
		System.Windows.Forms.CheckBox cHF118 = this.CHF14;
		size = new System.Drawing.Size(267, 17);
		cHF118.Size = size;
		this.CHF14.TabIndex = 10;
		this.CHF14.Text = "DesValidación de Resultados de Exámenes";
		this.CHF14.UseVisualStyleBackColor = true;
		this.CHF12.AutoSize = true;
		this.CHF12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF119 = this.CHF12;
		location = new System.Drawing.Point(34, 248);
		cHF119.Location = location;
		this.CHF12.Name = "CHF12";
		System.Windows.Forms.CheckBox cHF120 = this.CHF12;
		size = new System.Drawing.Size(277, 17);
		cHF120.Size = size;
		this.CHF12.TabIndex = 9;
		this.CHF12.Text = "Ingreso de Resultados Grupal por Columnas";
		this.CHF12.UseVisualStyleBackColor = true;
		this.CHF19.AutoSize = true;
		this.CHF19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF121 = this.CHF19;
		location = new System.Drawing.Point(15, 374);
		cHF121.Location = location;
		this.CHF19.Name = "CHF19";
		System.Windows.Forms.CheckBox cHF122 = this.CHF19;
		size = new System.Drawing.Size(277, 17);
		cHF122.Size = size;
		this.CHF19.TabIndex = 5;
		this.CHF19.Text = "Impresión de Etiquetas de Códigos de Barra";
		this.CHF19.UseVisualStyleBackColor = true;
		this.CHF11.AutoSize = true;
		this.CHF11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF123 = this.CHF11;
		location = new System.Drawing.Point(34, 230);
		cHF123.Location = location;
		this.CHF11.Name = "CHF11";
		System.Windows.Forms.CheckBox cHF124 = this.CHF11;
		size = new System.Drawing.Size(245, 17);
		cHF124.Size = size;
		this.CHF11.TabIndex = 4;
		this.CHF11.Text = "Ingreso de Resultados Grupal por Filas";
		this.CHF11.UseVisualStyleBackColor = true;
		this.CHF13.AutoSize = true;
		this.CHF13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF125 = this.CHF13;
		location = new System.Drawing.Point(15, 266);
		cHF125.Location = location;
		this.CHF13.Name = "CHF13";
		System.Windows.Forms.CheckBox cHF126 = this.CHF13;
		size = new System.Drawing.Size(245, 17);
		cHF126.Size = size;
		this.CHF13.TabIndex = 3;
		this.CHF13.Text = "Validación de Resultados de Exámenes";
		this.CHF13.UseVisualStyleBackColor = true;
		this.CHF10.AutoSize = true;
		this.CHF10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF127 = this.CHF10;
		location = new System.Drawing.Point(34, 212);
		cHF127.Location = location;
		this.CHF10.Name = "CHF10";
		System.Windows.Forms.CheckBox cHF128 = this.CHF10;
		size = new System.Drawing.Size(307, 17);
		cHF128.Size = size;
		this.CHF10.TabIndex = 2;
		this.CHF10.Text = "Ingreso de Resultados de Exámenes por Paciente";
		this.CHF10.UseVisualStyleBackColor = true;
		this.CHF2.AutoSize = true;
		this.CHF2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF129 = this.CHF2;
		location = new System.Drawing.Point(33, 32);
		cHF129.Location = location;
		this.CHF2.Name = "CHF2";
		System.Windows.Forms.CheckBox cHF130 = this.CHF2;
		size = new System.Drawing.Size(168, 17);
		cHF130.Size = size;
		this.CHF2.TabIndex = 1;
		this.CHF2.Text = "Eliminación de Citaciones";
		this.CHF2.UseVisualStyleBackColor = true;
		this.CHF1.AutoSize = true;
		this.CHF1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF131 = this.CHF1;
		location = new System.Drawing.Point(15, 14);
		cHF131.Location = location;
		this.CHF1.Name = "CHF1";
		System.Windows.Forms.CheckBox cHF132 = this.CHF1;
		size = new System.Drawing.Size(232, 17);
		cHF132.Size = size;
		this.CHF1.TabIndex = 0;
		this.CHF1.Text = "Ingreso y Modificación de Citaciones";
		this.CHF1.UseVisualStyleBackColor = true;
		this.CHF31.AccessibleDescription = "";
		this.CHF31.AutoSize = true;
		this.CHF31.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF133 = this.CHF31;
		location = new System.Drawing.Point(597, 653);
		cHF133.Location = location;
		this.CHF31.Name = "CHF31";
		System.Windows.Forms.CheckBox cHF134 = this.CHF31;
		size = new System.Drawing.Size(232, 17);
		cHF134.Size = size;
		this.CHF31.TabIndex = 71;
		this.CHF31.Text = "Personalización de Fondos y Colores";
		this.CHF31.UseVisualStyleBackColor = true;
		this.CHF31.Visible = false;
		this.CHF50.AutoSize = true;
		this.CHF50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF135 = this.CHF50;
		location = new System.Drawing.Point(416, 659);
		cHF135.Location = location;
		this.CHF50.Name = "CHF50";
		System.Windows.Forms.CheckBox cHF136 = this.CHF50;
		size = new System.Drawing.Size(162, 17);
		cHF136.Size = size;
		this.CHF50.TabIndex = 57;
		this.CHF50.Text = "Mantención de Bacterias";
		this.CHF50.UseVisualStyleBackColor = true;
		this.CHF50.Visible = false;
		this.CHF49.AutoSize = true;
		this.CHF49.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHF137 = this.CHF49;
		location = new System.Drawing.Point(416, 645);
		cHF137.Location = location;
		this.CHF49.Name = "CHF49";
		System.Windows.Forms.CheckBox cHF138 = this.CHF49;
		size = new System.Drawing.Size(174, 17);
		cHF138.Size = size;
		this.CHF49.TabIndex = 56;
		this.CHF49.Text = "Mantención de Antibióticos";
		this.CHF49.UseVisualStyleBackColor = true;
		this.CHF49.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(204, 649);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(80, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 38;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		this._DGVUsuarios.AllowUserToAddRows = false;
		this._DGVUsuarios.AllowUserToDeleteRows = false;
		this._DGVUsuarios.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVUsuarios.GridColor = System.Drawing.SystemColors.ControlDarkDark;
		System.Windows.Forms.DataGridView dGVUsuarios = this._DGVUsuarios;
		location = new System.Drawing.Point(20, 510);
		dGVUsuarios.Location = location;
		this._DGVUsuarios.Name = "DGVUsuarios";
		this._DGVUsuarios.ReadOnly = true;
		this._DGVUsuarios.RowHeadersWidth = 24;
		this._DGVUsuarios.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVUsuarios2 = this._DGVUsuarios;
		size = new System.Drawing.Size(275, 133);
		dGVUsuarios2.Size = size;
		this._DGVUsuarios.TabIndex = 2;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(117, 649);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(80, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 37;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(205, 649);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(80, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 39;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(117, 649);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(80, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 36;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(11, 45);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label5.TabIndex = 14;
		this.Label5.Text = "Nombre";
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(31, 649);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(80, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 35;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(11, 19);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(47, 13);
		label14.Size = size;
		this.Label4.TabIndex = 15;
		this.Label4.Text = "Código";
		this._TBAcceso.BackColor = System.Drawing.SystemColors.Control;
		this._TBAcceso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAcceso.Enabled = false;
		this._TBAcceso.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAcceso = this._TBAcceso;
		location = new System.Drawing.Point(71, 67);
		tBAcceso.Location = location;
		this._TBAcceso.MaxLength = 10;
		this._TBAcceso.Name = "TBAcceso";
		System.Windows.Forms.TextBox tBAcceso2 = this._TBAcceso;
		size = new System.Drawing.Size(95, 23);
		tBAcceso2.Size = size;
		this._TBAcceso.TabIndex = 19;
		this._TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombre.Enabled = false;
		this._TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this._TBNombre;
		location = new System.Drawing.Point(71, 41);
		tBNombre.Location = location;
		this._TBNombre.MaxLength = 50;
		this._TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this._TBNombre;
		size = new System.Drawing.Size(191, 23);
		tBNombre2.Size = size;
		this._TBNombre.TabIndex = 16;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(11, 71);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label16.Size = size;
		this.Label1.TabIndex = 18;
		this.Label1.Text = "Acceso";
		this._TBCodigo.BackColor = System.Drawing.SystemColors.Control;
		this._TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodigo.Enabled = false;
		this._TBCodigo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this._TBCodigo;
		location = new System.Drawing.Point(71, 15);
		tBCodigo.Location = location;
		this._TBCodigo.MaxLength = 5;
		this._TBCodigo.Name = "TBCodigo";
		System.Windows.Forms.TextBox tBCodigo2 = this._TBCodigo;
		size = new System.Drawing.Size(95, 23);
		tBCodigo2.Size = size;
		this._TBCodigo.TabIndex = 17;
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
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
		this._TSMIUsuarios.Enabled = false;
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
		this.GBIngresos.BackColor = System.Drawing.Color.Transparent;
		this.GBIngresos.Controls.Add(this.CBPredet);
		this.GBIngresos.Controls.Add(this.CBIngreso);
		this.GBIngresos.Controls.Add(this.Label8);
		this.GBIngresos.Controls.Add(this.CBFormato);
		this.GBIngresos.Controls.Add(this.Label6);
		this.GBIngresos.Enabled = false;
		System.Windows.Forms.GroupBox gBIngresos = this.GBIngresos;
		location = new System.Drawing.Point(10, 427);
		gBIngresos.Location = location;
		this.GBIngresos.Name = "GBIngresos";
		System.Windows.Forms.GroupBox gBIngresos2 = this.GBIngresos;
		size = new System.Drawing.Size(293, 70);
		gBIngresos2.Size = size;
		this.GBIngresos.TabIndex = 116;
		this.GBIngresos.TabStop = false;
		this.GBIngresos.Text = "Personalización";
		this.CBPredet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPredet.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBPredet.FormattingEnabled = true;
		this.CBPredet.Items.AddRange(new object[9] { "Menú Principal", "Rutina Atención", "Citaciones", "Toma Muestras", "Rec. Muestras", "Estadística Gral.", "Estadística Esp.", "Estadística Val.", "Control Calidad" });
		System.Windows.Forms.ComboBox cBPredet = this.CBPredet;
		location = new System.Drawing.Point(137, 41);
		cBPredet.Location = location;
		this.CBPredet.Name = "CBPredet";
		System.Windows.Forms.ComboBox cBPredet2 = this.CBPredet;
		size = new System.Drawing.Size(147, 21);
		cBPredet2.Size = size;
		this.CBPredet.TabIndex = 103;
		this.CBIngreso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBIngreso.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBIngreso.FormattingEnabled = true;
		this.CBIngreso.Items.AddRange(new object[2] { "Integrados", "Separados" });
		System.Windows.Forms.ComboBox cBIngreso = this.CBIngreso;
		location = new System.Drawing.Point(137, 41);
		cBIngreso.Location = location;
		this.CBIngreso.Name = "CBIngreso";
		System.Windows.Forms.ComboBox cBIngreso2 = this.CBIngreso;
		size = new System.Drawing.Size(147, 21);
		cBIngreso2.Size = size;
		this.CBIngreso.TabIndex = 102;
		this.CBIngreso.Visible = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(8, 45);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(128, 13);
		label18.Size = size;
		this.Label8.TabIndex = 101;
		this.Label8.Text = "Menú ingreso Predet.";
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormato.FormattingEnabled = true;
		this.CBFormato.Items.AddRange(new object[4] { "Completar Nombre", "Sólo Primera Letra", "Planilla de Selección", "Dictado" });
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(137, 17);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(147, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 100;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(8, 21);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(108, 13);
		label20.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Formato Sel. Exs.";
		this.GBId.BackColor = System.Drawing.Color.Transparent;
		this.GBId.Controls.Add(this.Label10);
		this.GBId.Controls.Add(this._TBClave);
		this.GBId.Controls.Add(this._TBCorreo);
		this.GBId.Controls.Add(this.Label9);
		this.GBId.Controls.Add(this.CHHabilitado);
		this.GBId.Controls.Add(this._TBCodigo);
		this.GBId.Controls.Add(this.Label1);
		this.GBId.Controls.Add(this._TBNombre);
		this.GBId.Controls.Add(this._TBAcceso);
		this.GBId.Controls.Add(this._BSubir);
		this.GBId.Controls.Add(this.Label4);
		this.GBId.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox gBId = this.GBId;
		location = new System.Drawing.Point(20, 26);
		gBId.Location = location;
		this.GBId.Name = "GBId";
		System.Windows.Forms.GroupBox gBId2 = this.GBId;
		size = new System.Drawing.Size(275, 131);
		gBId2.Size = size;
		this.GBId.TabIndex = 117;
		this.GBId.TabStop = false;
		this.GBId.Text = "Id";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(186, 89);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(47, 13);
		label22.Size = size;
		this.Label10.TabIndex = 45;
		this.Label10.Text = "Acceso";
		this._TBClave.BackColor = System.Drawing.SystemColors.Control;
		this._TBClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBClave.Enabled = false;
		this._TBClave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBClave = this._TBClave;
		location = new System.Drawing.Point(188, 102);
		tBClave.Location = location;
		this._TBClave.MaxLength = 25;
		this._TBClave.Name = "TBClave";
		this._TBClave.PasswordChar = '*';
		System.Windows.Forms.TextBox tBClave2 = this._TBClave;
		size = new System.Drawing.Size(74, 23);
		tBClave2.Size = size;
		this._TBClave.TabIndex = 46;
		this._TBCorreo.BackColor = System.Drawing.SystemColors.Control;
		this._TBCorreo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCorreo.Enabled = false;
		this._TBCorreo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCorreo = this._TBCorreo;
		location = new System.Drawing.Point(14, 102);
		tBCorreo.Location = location;
		this._TBCorreo.MaxLength = 50;
		this._TBCorreo.Name = "TBCorreo";
		System.Windows.Forms.TextBox tBCorreo2 = this._TBCorreo;
		size = new System.Drawing.Size(168, 23);
		tBCorreo2.Size = size;
		this._TBCorreo.TabIndex = 44;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label9;
		location = new System.Drawing.Point(11, 89);
		label23.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label24 = this.Label9;
		size = new System.Drawing.Size(47, 13);
		label24.Size = size;
		this.Label9.TabIndex = 43;
		this.Label9.Text = "Correo";
		this.CHHabilitado.AutoSize = true;
		this.CHHabilitado.Enabled = false;
		System.Windows.Forms.CheckBox cHHabilitado = this.CHHabilitado;
		location = new System.Drawing.Point(188, 19);
		cHHabilitado.Location = location;
		this.CHHabilitado.Name = "CHHabilitado";
		System.Windows.Forms.CheckBox cHHabilitado2 = this.CHHabilitado;
		size = new System.Drawing.Size(81, 17);
		cHHabilitado2.Size = size;
		this.CHHabilitado.TabIndex = 42;
		this.CHHabilitado.Text = "habilitado";
		this.CHHabilitado.UseVisualStyleBackColor = true;
		this.LU.AutoSize = true;
		this.LU.BackColor = System.Drawing.Color.Transparent;
		this.LU.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lU = this.LU;
		location = new System.Drawing.Point(19, 496);
		lU.Location = location;
		this.LU.Name = "LU";
		System.Windows.Forms.Label lU2 = this.LU;
		size = new System.Drawing.Size(16, 13);
		lU2.Size = size;
		this.LU.TabIndex = 184;
		this.LU.Text = "#";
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
		this._BRefresco.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BRefresco.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRefresco = this._BRefresco;
		location = new System.Drawing.Point(941, 2);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 224;
		this._BRefresco.Tag = "";
		this._BRefresco.Text = "@";
		this._BRefresco.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BRefresco.UseVisualStyleBackColor = false;
		this.GBFunciones.BackColor = System.Drawing.Color.Transparent;
		this.GBFunciones.Controls.Add(this.RBQFarma);
		this.GBFunciones.Controls.Add(this.RBEspecialista);
		this.GBFunciones.Controls.Add(this.RBSupervisor);
		this.GBFunciones.Controls.Add(this.RBConsultor);
		this.GBFunciones.Controls.Add(this.RBDirector);
		this.GBFunciones.Controls.Add(this.RBTecnologo);
		this.GBFunciones.Controls.Add(this.RBAsistente);
		System.Windows.Forms.GroupBox gBFunciones = this.GBFunciones;
		location = new System.Drawing.Point(315, 26);
		gBFunciones.Location = location;
		this.GBFunciones.Name = "GBFunciones";
		System.Windows.Forms.GroupBox gBFunciones2 = this.GBFunciones;
		size = new System.Drawing.Size(683, 35);
		gBFunciones2.Size = size;
		this.GBFunciones.TabIndex = 225;
		this.GBFunciones.TabStop = false;
		this.GBFunciones.Text = "Funciones";
		this.RBQFarma.AutoSize = true;
		System.Windows.Forms.RadioButton rBQFarma = this.RBQFarma;
		location = new System.Drawing.Point(239, 13);
		rBQFarma.Location = location;
		this.RBQFarma.Name = "RBQFarma";
		System.Windows.Forms.RadioButton rBQFarma2 = this.RBQFarma;
		size = new System.Drawing.Size(90, 17);
		rBQFarma2.Size = size;
		this.RBQFarma.TabIndex = 6;
		this.RBQFarma.TabStop = true;
		this.RBQFarma.Text = "Qu.Farmac.";
		this.RBQFarma.UseVisualStyleBackColor = true;
		this.RBEspecialista.AutoSize = true;
		System.Windows.Forms.RadioButton rBEspecialista = this.RBEspecialista;
		location = new System.Drawing.Point(333, 13);
		rBEspecialista.Location = location;
		this.RBEspecialista.Name = "RBEspecialista";
		System.Windows.Forms.RadioButton rBEspecialista2 = this.RBEspecialista;
		size = new System.Drawing.Size(91, 17);
		rBEspecialista2.Size = size;
		this.RBEspecialista.TabIndex = 5;
		this.RBEspecialista.TabStop = true;
		this.RBEspecialista.Text = "Especialista";
		this.RBEspecialista.UseVisualStyleBackColor = true;
		this.RBSupervisor.AutoSize = true;
		System.Windows.Forms.RadioButton rBSupervisor = this.RBSupervisor;
		location = new System.Drawing.Point(584, 13);
		rBSupervisor.Location = location;
		this.RBSupervisor.Name = "RBSupervisor";
		System.Windows.Forms.RadioButton rBSupervisor2 = this.RBSupervisor;
		size = new System.Drawing.Size(87, 17);
		rBSupervisor2.Size = size;
		this.RBSupervisor.TabIndex = 4;
		this.RBSupervisor.TabStop = true;
		this.RBSupervisor.Text = "Supervisor";
		this.RBSupervisor.UseVisualStyleBackColor = true;
		this.RBConsultor.AutoSize = true;
		System.Windows.Forms.RadioButton rBConsultor = this.RBConsultor;
		location = new System.Drawing.Point(500, 13);
		rBConsultor.Location = location;
		this.RBConsultor.Name = "RBConsultor";
		System.Windows.Forms.RadioButton rBConsultor2 = this.RBConsultor;
		size = new System.Drawing.Size(80, 17);
		rBConsultor2.Size = size;
		this.RBConsultor.TabIndex = 3;
		this.RBConsultor.TabStop = true;
		this.RBConsultor.Text = "Consultor";
		this.RBConsultor.UseVisualStyleBackColor = true;
		this.RBDirector.AutoSize = true;
		System.Windows.Forms.RadioButton rBDirector = this.RBDirector;
		location = new System.Drawing.Point(427, 13);
		rBDirector.Location = location;
		this.RBDirector.Name = "RBDirector";
		System.Windows.Forms.RadioButton rBDirector2 = this.RBDirector;
		size = new System.Drawing.Size(71, 17);
		rBDirector2.Size = size;
		this.RBDirector.TabIndex = 2;
		this.RBDirector.TabStop = true;
		this.RBDirector.Text = "Director";
		this.RBDirector.UseVisualStyleBackColor = true;
		this.RBTecnologo.AutoSize = true;
		System.Windows.Forms.RadioButton rBTecnologo = this.RBTecnologo;
		location = new System.Drawing.Point(152, 13);
		rBTecnologo.Location = location;
		this.RBTecnologo.Name = "RBTecnologo";
		System.Windows.Forms.RadioButton rBTecnologo2 = this.RBTecnologo;
		size = new System.Drawing.Size(82, 17);
		rBTecnologo2.Size = size;
		this.RBTecnologo.TabIndex = 1;
		this.RBTecnologo.TabStop = true;
		this.RBTecnologo.Text = "Tecnólogo";
		this.RBTecnologo.UseVisualStyleBackColor = true;
		this.RBAsistente.AutoSize = true;
		System.Windows.Forms.RadioButton rBAsistente = this.RBAsistente;
		location = new System.Drawing.Point(72, 13);
		rBAsistente.Location = location;
		this.RBAsistente.Name = "RBAsistente";
		System.Windows.Forms.RadioButton rBAsistente2 = this.RBAsistente;
		size = new System.Drawing.Size(77, 17);
		rBAsistente2.Size = size;
		this.RBAsistente.TabIndex = 0;
		this.RBAsistente.TabStop = true;
		this.RBAsistente.Text = "Asistente";
		this.RBAsistente.UseVisualStyleBackColor = true;
		this.Label77.AutoSize = true;
		this.Label77.BackColor = System.Drawing.Color.Transparent;
		this.Label77.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label77;
		location = new System.Drawing.Point(32, 406);
		label25.Location = location;
		this.Label77.Name = "Label77";
		System.Windows.Forms.Label label26 = this.Label77;
		size = new System.Drawing.Size(54, 13);
		label26.Size = size;
		this.Label77.TabIndex = 159;
		this.Label77.Text = "Formato";
		this.CBConjunto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBConjunto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBConjunto.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBConjunto = this.CBConjunto;
		location = new System.Drawing.Point(91, 403);
		cBConjunto.Location = location;
		this.CBConjunto.Name = "CBConjunto";
		System.Windows.Forms.ComboBox cBConjunto2 = this.CBConjunto;
		size = new System.Drawing.Size(51, 21);
		cBConjunto2.Size = size;
		this.CBConjunto.TabIndex = 160;
		System.Windows.Forms.Button bWeb = this._BWeb;
		location = new System.Drawing.Point(293, 649);
		bWeb.Location = location;
		this._BWeb.Name = "BWeb";
		System.Windows.Forms.Button bWeb2 = this._BWeb;
		size = new System.Drawing.Size(80, 24);
		bWeb2.Size = size;
		this._BWeb.TabIndex = 226;
		this._BWeb.Text = "Web";
		this._BWeb.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BWeb);
		this.Controls.Add(this.Label77);
		this.Controls.Add(this.CBConjunto);
		this.Controls.Add(this.GBFunciones);
		this.Controls.Add(this._BMostrar);
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.CHF31);
		this.Controls.Add(this.LU);
		this.Controls.Add(this.GBIngresos);
		this.Controls.Add(this._DGVUsuarios);
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this.GBId);
		this.Controls.Add(this._BPegar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BCopiar);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.GBAtributos);
		this.Controls.Add(this.GBInformes);
		this.Controls.Add(this.CHF49);
		this.Controls.Add(this.CHF50);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu66_Usuarios";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Usuarios]";
		this.GBInformes.ResumeLayout(false);
		this.GBInformes.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PBFirma).EndInit();
		this.GBAtributos.ResumeLayout(false);
		this.GBAtributos.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVUsuarios).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GBIngresos.ResumeLayout(false);
		this.GBIngresos.PerformLayout();
		this.GBId.ResumeLayout(false);
		this.GBId.PerformLayout();
		this.GBFunciones.ResumeLayout(false);
		this.GBFunciones.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Usuarios_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Usuarios]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Usuarios]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		LeerParametrizacion();
		LeerElementos();
		LeerFormatos();
		alternativo = EsAlternativo();
		if (admin)
		{
			BPegar.Enabled = true;
		}
		else
		{
			BPegar.Enabled = false;
		}
		if (admin & alternativo)
		{
			BSubir.Visible = true;
		}
		else
		{
			BSubir.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 67, 1), "1", TextCompare: false) == 0)
		{
			BWeb.Visible = true;
		}
		else
		{
			BWeb.Visible = false;
		}
		proceso = true;
		LeerUsuarios(TSSLUsuario.Text);
		proceso = false;
		if (DGVUsuarios.Rows.Count > 0)
		{
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[0];
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[1];
		}
		mem = "";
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

	private void DefinUsu_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void Refrescar()
	{
		LeerAtributos(perfil);
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		HabilitarBotones();
		DesHabilitarTextos();
		proceso = true;
		LeerUsuarios(TSSLUsuario.Text);
		if (admin)
		{
			BPegar.Enabled = true;
		}
		else
		{
			BPegar.Enabled = false;
		}
		if (admin & alternativo)
		{
			BSubir.Visible = true;
		}
		else
		{
			BSubir.Visible = false;
		}
		proceso = false;
		if (DGVUsuarios.Rows.Count > 0)
		{
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[0];
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[1];
		}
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
			TSMIUsuarios.Enabled = false;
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

	private void BCrear_Click(object sender, EventArgs e)
	{
		if (admin)
		{
			DesHabilitarBotones();
			nuevo = true;
			proceso = true;
			LimpiarTextos();
			HabilitarTextos();
			TBCodigo.Focus();
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (DGVUsuarios.CurrentRow.Index >= 0)
		{
			DesHabilitarBotones();
			nuevo = false;
			proceso = true;
			HabilitarTextos();
			TBCodigo.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[0].Value);
			TBNombre.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[1].Value);
			TBAcceso.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[2].Value);
			string str = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[3].Value);
			CHF1.Checked = Conversions.ToInteger(Strings.Mid(str, 1, 1)) != 0;
			CHF2.Checked = Conversions.ToInteger(Strings.Mid(str, 2, 1)) != 0;
			CHF3.Checked = Conversions.ToInteger(Strings.Mid(str, 3, 1)) != 0;
			CHF4.Checked = Conversions.ToInteger(Strings.Mid(str, 4, 1)) != 0;
			CHF5.Checked = Conversions.ToInteger(Strings.Mid(str, 5, 1)) != 0;
			CHF6.Checked = Conversions.ToInteger(Strings.Mid(str, 6, 1)) != 0;
			CHF7.Checked = Conversions.ToInteger(Strings.Mid(str, 7, 1)) != 0;
			CHF8.Checked = Conversions.ToInteger(Strings.Mid(str, 8, 1)) != 0;
			CHF9.Checked = Conversions.ToInteger(Strings.Mid(str, 9, 1)) != 0;
			CHF10.Checked = Conversions.ToInteger(Strings.Mid(str, 10, 1)) != 0;
			CHF11.Checked = Conversions.ToInteger(Strings.Mid(str, 11, 1)) != 0;
			CHF12.Checked = Conversions.ToInteger(Strings.Mid(str, 12, 1)) != 0;
			CHF13.Checked = Conversions.ToInteger(Strings.Mid(str, 13, 1)) != 0;
			CHF14.Checked = Conversions.ToInteger(Strings.Mid(str, 14, 1)) != 0;
			CHF15.Checked = Conversions.ToInteger(Strings.Mid(str, 15, 1)) != 0;
			CHF16.Checked = Conversions.ToInteger(Strings.Mid(str, 16, 1)) != 0;
			CHF17.Checked = Conversions.ToInteger(Strings.Mid(str, 17, 1)) != 0;
			CHF18.Checked = Conversions.ToInteger(Strings.Mid(str, 18, 1)) != 0;
			CHF19.Checked = Conversions.ToInteger(Strings.Mid(str, 19, 1)) != 0;
			CHF20.Checked = Conversions.ToInteger(Strings.Mid(str, 20, 1)) != 0;
			CHF21.Checked = Conversions.ToInteger(Strings.Mid(str, 21, 1)) != 0;
			CHF22.Checked = Conversions.ToInteger(Strings.Mid(str, 22, 1)) != 0;
			CHF23.Checked = Conversions.ToInteger(Strings.Mid(str, 23, 1)) != 0;
			CHF24.Checked = Conversions.ToInteger(Strings.Mid(str, 24, 1)) != 0;
			CHF25.Checked = Conversions.ToInteger(Strings.Mid(str, 25, 1)) != 0;
			CHF26.Checked = Conversions.ToInteger(Strings.Mid(str, 26, 1)) != 0;
			CHF27.Checked = Conversions.ToInteger(Strings.Mid(str, 27, 1)) != 0;
			CHF28.Checked = Conversions.ToInteger(Strings.Mid(str, 28, 1)) != 0;
			CHF29.Checked = Conversions.ToInteger(Strings.Mid(str, 29, 1)) != 0;
			CHF30.Checked = Conversions.ToInteger(Strings.Mid(str, 30, 1)) != 0;
			CHF31.Checked = Conversions.ToInteger(Strings.Mid(str, 31, 1)) != 0;
			CHF32.Checked = Conversions.ToInteger(Strings.Mid(str, 32, 1)) != 0;
			CHF33.Checked = Conversions.ToInteger(Strings.Mid(str, 33, 1)) != 0;
			CHF34.Checked = Conversions.ToInteger(Strings.Mid(str, 34, 1)) != 0;
			CHF35.Checked = Conversions.ToInteger(Strings.Mid(str, 35, 1)) != 0;
			CHF36.Checked = Conversions.ToInteger(Strings.Mid(str, 36, 1)) != 0;
			CHF37.Checked = Conversions.ToInteger(Strings.Mid(str, 37, 1)) != 0;
			CHF38.Checked = Conversions.ToInteger(Strings.Mid(str, 38, 1)) != 0;
			CHF39.Checked = Conversions.ToInteger(Strings.Mid(str, 39, 1)) != 0;
			CHF40.Checked = Conversions.ToInteger(Strings.Mid(str, 40, 1)) != 0;
			CHF41.Checked = Conversions.ToInteger(Strings.Mid(str, 41, 1)) != 0;
			CHF42.Checked = Conversions.ToInteger(Strings.Mid(str, 42, 1)) != 0;
			CHF43.Checked = Conversions.ToInteger(Strings.Mid(str, 43, 1)) != 0;
			CHF44.Checked = Conversions.ToInteger(Strings.Mid(str, 44, 1)) != 0;
			CHF45.Checked = Conversions.ToInteger(Strings.Mid(str, 45, 1)) != 0;
			CHF46.Checked = Conversions.ToInteger(Strings.Mid(str, 46, 1)) != 0;
			CHF47.Checked = Conversions.ToInteger(Strings.Mid(str, 47, 1)) != 0;
			CHF48.Checked = Conversions.ToInteger(Strings.Mid(str, 48, 1)) != 0;
			CHF49.Checked = Conversions.ToInteger(Strings.Mid(str, 49, 1)) != 0;
			CHF50.Checked = Conversions.ToInteger(Strings.Mid(str, 50, 1)) != 0;
			CHF51.Checked = Conversions.ToInteger(Strings.Mid(str, 51, 1)) != 0;
			CHF52.Checked = Conversions.ToInteger(Strings.Mid(str, 52, 1)) != 0;
			CHF53.Checked = Conversions.ToInteger(Strings.Mid(str, 53, 1)) != 0;
			CHF54.Checked = Conversions.ToInteger(Strings.Mid(str, 54, 1)) != 0;
			CHF55.Checked = Conversions.ToInteger(Strings.Mid(str, 55, 1)) != 0;
			CHF56.Checked = Conversions.ToInteger(Strings.Mid(str, 56, 1)) != 0;
			CHF57.Checked = Conversions.ToInteger(Strings.Mid(str, 57, 1)) != 0;
			CHF58.Checked = Conversions.ToInteger(Strings.Mid(str, 58, 1)) != 0;
			CHF59.Checked = Conversions.ToInteger(Strings.Mid(str, 59, 1)) != 0;
			CHF60.Checked = Conversions.ToInteger(Strings.Mid(str, 60, 1)) != 0;
			CHF61.Checked = Conversions.ToInteger(Strings.Mid(str, 61, 1)) != 0;
			CHF62.Checked = Conversions.ToInteger(Strings.Mid(str, 62, 1)) != 0;
			CHF63.Checked = Conversions.ToInteger(Strings.Mid(str, 63, 1)) != 0;
			CHF64.Checked = Conversions.ToInteger(Strings.Mid(str, 64, 1)) != 0;
			CHF65.Checked = Conversions.ToInteger(Strings.Mid(str, 65, 1)) != 0;
			CHF66.Checked = Conversions.ToInteger(Strings.Mid(str, 66, 1)) != 0;
			CHF67.Checked = Conversions.ToInteger(Strings.Mid(str, 67, 1)) != 0;
			CHF68.Checked = Conversions.ToInteger(Strings.Mid(str, 68, 1)) != 0;
			CHF99.Checked = Conversions.ToInteger(Strings.Mid(str, 99, 1)) != 0;
			TBId1.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[4].Value);
			TBId2.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[5].Value);
			TBId3.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[6].Value);
			CBTam.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[7].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 11, TextCompare: false))
			{
				CBFormato.Text = "Completar Nombre";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 10, TextCompare: false))
			{
				CBFormato.Text = "Sólo Primera Letra";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 12, TextCompare: false))
			{
				CBFormato.Text = "Planilla de Selección";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 13, TextCompare: false))
			{
				CBFormato.Text = "Dictado";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 21, TextCompare: false))
			{
				CBFormato.Text = "Completar Nombre";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 20, TextCompare: false))
			{
				CBFormato.Text = "Sólo Primera Letra";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 22, TextCompare: false))
			{
				CBFormato.Text = "Planilla de Selección";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 23, TextCompare: false))
			{
				CBFormato.Text = "Dictado";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[9].Value, 1, TextCompare: false))
			{
				CHHabilitado.Checked = true;
			}
			else
			{
				CHHabilitado.Checked = false;
			}
			TBUbicacion.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[10].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "A", TextCompare: false))
			{
				RBAsistente.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "TM", TextCompare: false))
			{
				RBTecnologo.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "QF", TextCompare: false))
			{
				RBQFarma.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "E", TextCompare: false))
			{
				RBEspecialista.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "DT", TextCompare: false))
			{
				RBDirector.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "CT", TextCompare: false))
			{
				RBConsultor.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "S", TextCompare: false))
			{
				RBSupervisor.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "", TextCompare: false))
			{
				RBAsistente.Checked = false;
				RBTecnologo.Checked = false;
				RBQFarma.Checked = false;
				RBEspecialista.Checked = false;
				RBDirector.Checked = false;
				RBConsultor.Checked = false;
				RBSupervisor.Checked = false;
			}
			TBCorreo.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[12].Value);
			TBClave.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[13].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 0, TextCompare: false))
			{
				CBPredet.Text = "Menú Principal";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 23, TextCompare: false))
			{
				CBPredet.Text = "Rutina Atención";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 11, TextCompare: false))
			{
				CBPredet.Text = "Citaciones";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 21, TextCompare: false))
			{
				CBPredet.Text = "Toma Muestras";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 22, TextCompare: false))
			{
				CBPredet.Text = "Rec. Muestras";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 41, TextCompare: false))
			{
				CBPredet.Text = "Estadística Gral.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 42, TextCompare: false))
			{
				CBPredet.Text = "Estadística Esp.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 43, TextCompare: false))
			{
				CBPredet.Text = "Estadística Val.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 44, TextCompare: false))
			{
				CBPredet.Text = "Control Calidad";
			}
			TBNombre.Focus();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Código", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Nombre", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		if (Operators.CompareString(TBAcceso.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Contraseña", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBAcceso.Focus();
			return;
		}
		if (nuevo & ExisteUsuario(TBCodigo.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if ((nuevo & ExisteNombre(TBNombre.Text)) | (!nuevo & ExisteNombre(TBNombre.Text, TBCodigo.Text)))
		{
			MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		if ((Operators.CompareString(CBFormato.Text, "Planilla de Selección", TextCompare: false) == 0) & ConCostos())
		{
			MessageBox.Show("esta opción sólo puede ser habilitada si no se utiliza Valorización de Prestaciones", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		string text = "";
		text = ((!CHF1.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF2.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF3.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF4.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF5.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF6.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF7.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF8.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF9.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF10.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF11.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF12.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF13.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF14.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF15.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF16.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF17.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF18.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF19.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF20.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF21.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF22.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF23.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF24.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF25.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF26.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF27.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF28.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF29.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF30.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF31.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF32.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF33.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF34.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF35.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF36.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF37.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF38.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF39.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF40.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF41.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF42.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF43.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF44.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF45.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF46.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF47.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF48.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF49.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF50.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF51.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF52.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF53.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF54.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF55.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF56.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF57.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF58.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF59.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF60.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF61.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF62.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF63.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF64.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF65.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF66.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF67.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF68.Checked) ? (text + "0") : (text + "1"));
		text += "000000000000000000000000000000";
		text = ((!CHF99.Checked) ? (text + "0") : (text + "1"));
		text += "1";
		if (Operators.CompareString(CBFormato.Text, "", TextCompare: false) == 0)
		{
			CBFormato.Text = "Completar Nombre";
		}
		int num = default;
		if (Operators.CompareString(CBFormato.Text, "Completar Nombre", TextCompare: false) == 0)
		{
			num = 1;
		}
		if (Operators.CompareString(CBFormato.Text, "Sólo Primera Letra", TextCompare: false) == 0)
		{
			num = 0;
		}
		if (Operators.CompareString(CBFormato.Text, "Planilla de Selección", TextCompare: false) == 0)
		{
			num = 2;
		}
		if (Operators.CompareString(CBFormato.Text, "Dictado", TextCompare: false) == 0)
		{
			num = 3;
		}
		checked
		{
			if (Operators.CompareString(CBIngreso.Text, "Integrados", TextCompare: false) == 0)
			{
				num += 10;
			}
			if (Operators.CompareString(CBIngreso.Text, "Separados", TextCompare: false) == 0)
			{
				num += 20;
			}
			int num2 = (CHHabilitado.Checked ? 1 : 0);
			if (Operators.CompareString(TBUbicacion.Text, "#", TextCompare: false) == 0)
			{
				int correl = SgteCorrelativo("imagen");
				GuardarImagenUsuario(TBCodigo.Text, correl);
				TBUbicacion.Text = "#" + correl;
			}
			string text2 = "";
			if (RBAsistente.Checked)
			{
				text2 = "A";
			}
			if (RBTecnologo.Checked)
			{
				text2 = "TM";
			}
			if (RBQFarma.Checked)
			{
				text2 = "QF";
			}
			if (RBEspecialista.Checked)
			{
				text2 = "E";
			}
			if (RBDirector.Checked)
			{
				text2 = "DT";
			}
			if (RBConsultor.Checked)
			{
				text2 = "CT";
			}
			if (RBSupervisor.Checked)
			{
				text2 = "S";
			}
			int num3 = default;
			if (Operators.CompareString(CBPredet.Text, "Menú Principal", TextCompare: false) == 0)
			{
				num3 = 0;
			}
			if (Operators.CompareString(CBPredet.Text, "Rutina Atención", TextCompare: false) == 0)
			{
				num3 = 23;
			}
			if (Operators.CompareString(CBPredet.Text, "Citaciones", TextCompare: false) == 0)
			{
				num3 = 11;
			}
			if (Operators.CompareString(CBPredet.Text, "Toma Muestras", TextCompare: false) == 0)
			{
				num3 = 21;
			}
			if (Operators.CompareString(CBPredet.Text, "Rec. Muestras", TextCompare: false) == 0)
			{
				num3 = 22;
			}
			if (Operators.CompareString(CBPredet.Text, "Estadística Gral.", TextCompare: false) == 0)
			{
				num3 = 41;
			}
			if (Operators.CompareString(CBPredet.Text, "Estadística Esp.", TextCompare: false) == 0)
			{
				num3 = 42;
			}
			if (Operators.CompareString(CBPredet.Text, "Estadística Val.", TextCompare: false) == 0)
			{
				num3 = 43;
			}
			if (Operators.CompareString(CBPredet.Text, "Control Calidad", TextCompare: false) == 0)
			{
				num3 = 44;
			}
			if (nuevo)
			{
				sel = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, registro1, registro2, registro3, formato, admin, ingresos, habilitado, ubicacion, funcion, correo, clave, predeterminado) ";
				sel = sel + "VALUES ('" + TBCodigo.Text + "', '" + TBNombre.Text + "', '" + TBAcceso.Text + "', '" + text + "', '" + TBId1.Text + "', '" + TBId2.Text + "', '" + TBId3.Text + "', '" + CBTam.Text + "', 0, " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ", '" + TBUbicacion.Text + "', '" + text2 + "', '" + TBCorreo.Text + "', '" + TBClave.Text + "', " + Conversions.ToString(num3) + ")";
			}
			else
			{
				sel = "UPDATE usuariosL SET nombre= '" + TBNombre.Text + "', acceso= '" + TBAcceso.Text + "', perfil= '" + text + "', registro1= '" + TBId1.Text + "', registro2= '" + TBId2.Text + "', registro3= '" + TBId3.Text + "', formato= '" + CBTam.Text + "', ingresos= " + Conversions.ToString(num) + ", habilitado= " + Conversions.ToString(num2) + ", ubicacion= '" + TBUbicacion.Text + "', funcion= '" + text2 + "', correo= '" + TBCorreo.Text + "', clave= '" + TBClave.Text + "', predeterminado= " + Conversions.ToString(num3) + " WHERE codigo= '" + TBCodigo.Text + "'";
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			DesHabilitarTextos();
			HabilitarBotones();
			LeerUsuarios(TSSLUsuario.Text);
			proceso = false;
			if (DGVUsuarios.Rows.Count > 0)
			{
				DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[0];
				DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[1];
			}
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		HabilitarBotones();
		DesHabilitarTextos();
		LeerUsuarios(TSSLUsuario.Text);
		proceso = false;
		if (DGVUsuarios.Rows.Count > 0)
		{
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[0];
			DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[1];
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (DGVUsuarios.CurrentRow.Index >= 0 && admin && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar Usuario ", DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM usuariosL WHERE codigo= '", DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerUsuarios(TSSLUsuario.Text);
			proceso = false;
			if (DGVUsuarios.Rows.Count > 0)
			{
				DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[0];
				DGVUsuarios.CurrentCell = DGVUsuarios.Rows[0].Cells[1];
			}
		}
	}

	private void BEliminar_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de Usuarios?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de Usuarios?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			proceso = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM usuariosL WHERE admin= 0", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerUsuarios(TSSLUsuario.Text);
			LimpiarTextos();
			proceso = false;
		}
	}

	private void BSubir_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) != 0)
		{
			if (activoweb)
			{
				string cmdText = ((!ExisteUsuarioWeb(TBCodigo.Text)) ? ("INSERT INTO procedenciasL (codigo, nombre, acceso) VALUES ('" + TBCodigo.Text + "', '" + TBNombre.Text + "', '" + TBAcceso.Text + "')") : ("UPDATE procedenciasL SET acceso= '" + TBAcceso.Text + "', nombre= '" + TBNombre.Text + "' WHERE codigo= '" + TBCodigo.Text + "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			MessageBox.Show("datos actualizados!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BRuta_Click(object sender, EventArgs e)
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
				PBFirma.Image = Image.FromStream(stream);
				if (servidorlab.Contains("SQL"))
				{
					TBUbicacion.Text = "#";
				}
				if (servidorlab.Contains("Jet"))
				{
					TBUbicacion.Text = text;
				}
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

	private void BBorrarI_Click(object sender, EventArgs e)
	{
		TBUbicacion.Text = "";
		PBFirma.Image = null;
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		string text = "";
		text = ((!CHF1.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF2.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF3.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF4.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF5.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF6.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF7.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF8.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF9.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF10.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF11.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF12.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF13.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF14.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF15.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF16.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF17.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF18.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF19.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF20.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF21.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF22.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF23.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF24.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF25.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF26.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF27.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF28.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF29.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF30.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF31.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF32.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF33.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF34.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF35.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF36.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF37.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF38.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF39.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF40.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF41.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF42.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF43.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF44.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF45.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF46.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF47.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF48.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF49.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF50.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF51.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF52.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF53.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF54.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF55.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF56.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF57.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF58.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF59.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF60.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF61.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF62.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF63.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF64.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF65.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF66.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF67.Checked) ? (text + "0") : (text + "1"));
		text = ((!CHF68.Checked) ? (text + "0") : (text + "1"));
		text += "000000000000000000000000000000";
		text = ((!CHF99.Checked) ? (text + "0") : (text + "1"));
		text += "1";
		mem = text;
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		string str = mem;
		CHF1.Checked = Conversions.ToInteger(Strings.Mid(str, 1, 1)) != 0;
		CHF2.Checked = Conversions.ToInteger(Strings.Mid(str, 2, 1)) != 0;
		CHF3.Checked = Conversions.ToInteger(Strings.Mid(str, 3, 1)) != 0;
		CHF4.Checked = Conversions.ToInteger(Strings.Mid(str, 4, 1)) != 0;
		CHF5.Checked = Conversions.ToInteger(Strings.Mid(str, 5, 1)) != 0;
		CHF6.Checked = Conversions.ToInteger(Strings.Mid(str, 6, 1)) != 0;
		CHF7.Checked = Conversions.ToInteger(Strings.Mid(str, 7, 1)) != 0;
		CHF8.Checked = Conversions.ToInteger(Strings.Mid(str, 8, 1)) != 0;
		CHF9.Checked = Conversions.ToInteger(Strings.Mid(str, 9, 1)) != 0;
		CHF10.Checked = Conversions.ToInteger(Strings.Mid(str, 10, 1)) != 0;
		CHF11.Checked = Conversions.ToInteger(Strings.Mid(str, 11, 1)) != 0;
		CHF12.Checked = Conversions.ToInteger(Strings.Mid(str, 12, 1)) != 0;
		CHF13.Checked = Conversions.ToInteger(Strings.Mid(str, 13, 1)) != 0;
		CHF14.Checked = Conversions.ToInteger(Strings.Mid(str, 14, 1)) != 0;
		CHF15.Checked = Conversions.ToInteger(Strings.Mid(str, 15, 1)) != 0;
		CHF16.Checked = Conversions.ToInteger(Strings.Mid(str, 16, 1)) != 0;
		CHF17.Checked = Conversions.ToInteger(Strings.Mid(str, 17, 1)) != 0;
		CHF18.Checked = Conversions.ToInteger(Strings.Mid(str, 18, 1)) != 0;
		CHF19.Checked = Conversions.ToInteger(Strings.Mid(str, 19, 1)) != 0;
		CHF20.Checked = Conversions.ToInteger(Strings.Mid(str, 20, 1)) != 0;
		CHF21.Checked = Conversions.ToInteger(Strings.Mid(str, 21, 1)) != 0;
		CHF22.Checked = Conversions.ToInteger(Strings.Mid(str, 22, 1)) != 0;
		CHF23.Checked = Conversions.ToInteger(Strings.Mid(str, 23, 1)) != 0;
		CHF24.Checked = Conversions.ToInteger(Strings.Mid(str, 24, 1)) != 0;
		CHF25.Checked = Conversions.ToInteger(Strings.Mid(str, 25, 1)) != 0;
		CHF26.Checked = Conversions.ToInteger(Strings.Mid(str, 26, 1)) != 0;
		CHF27.Checked = Conversions.ToInteger(Strings.Mid(str, 27, 1)) != 0;
		CHF28.Checked = Conversions.ToInteger(Strings.Mid(str, 28, 1)) != 0;
		CHF29.Checked = Conversions.ToInteger(Strings.Mid(str, 29, 1)) != 0;
		CHF30.Checked = Conversions.ToInteger(Strings.Mid(str, 30, 1)) != 0;
		CHF31.Checked = Conversions.ToInteger(Strings.Mid(str, 31, 1)) != 0;
		CHF32.Checked = Conversions.ToInteger(Strings.Mid(str, 32, 1)) != 0;
		CHF33.Checked = Conversions.ToInteger(Strings.Mid(str, 33, 1)) != 0;
		CHF34.Checked = Conversions.ToInteger(Strings.Mid(str, 34, 1)) != 0;
		CHF35.Checked = Conversions.ToInteger(Strings.Mid(str, 35, 1)) != 0;
		CHF36.Checked = Conversions.ToInteger(Strings.Mid(str, 36, 1)) != 0;
		CHF37.Checked = Conversions.ToInteger(Strings.Mid(str, 37, 1)) != 0;
		CHF38.Checked = Conversions.ToInteger(Strings.Mid(str, 38, 1)) != 0;
		CHF39.Checked = Conversions.ToInteger(Strings.Mid(str, 39, 1)) != 0;
		CHF40.Checked = Conversions.ToInteger(Strings.Mid(str, 40, 1)) != 0;
		CHF41.Checked = Conversions.ToInteger(Strings.Mid(str, 41, 1)) != 0;
		CHF42.Checked = Conversions.ToInteger(Strings.Mid(str, 42, 1)) != 0;
		CHF43.Checked = Conversions.ToInteger(Strings.Mid(str, 43, 1)) != 0;
		CHF44.Checked = Conversions.ToInteger(Strings.Mid(str, 44, 1)) != 0;
		CHF45.Checked = Conversions.ToInteger(Strings.Mid(str, 45, 1)) != 0;
		CHF46.Checked = Conversions.ToInteger(Strings.Mid(str, 46, 1)) != 0;
		CHF47.Checked = Conversions.ToInteger(Strings.Mid(str, 47, 1)) != 0;
		CHF48.Checked = Conversions.ToInteger(Strings.Mid(str, 48, 1)) != 0;
		CHF49.Checked = Conversions.ToInteger(Strings.Mid(str, 49, 1)) != 0;
		CHF50.Checked = Conversions.ToInteger(Strings.Mid(str, 50, 1)) != 0;
		CHF51.Checked = Conversions.ToInteger(Strings.Mid(str, 51, 1)) != 0;
		CHF52.Checked = Conversions.ToInteger(Strings.Mid(str, 52, 1)) != 0;
		CHF53.Checked = Conversions.ToInteger(Strings.Mid(str, 53, 1)) != 0;
		CHF54.Checked = Conversions.ToInteger(Strings.Mid(str, 54, 1)) != 0;
		CHF55.Checked = Conversions.ToInteger(Strings.Mid(str, 55, 1)) != 0;
		CHF56.Checked = Conversions.ToInteger(Strings.Mid(str, 56, 1)) != 0;
		CHF57.Checked = Conversions.ToInteger(Strings.Mid(str, 57, 1)) != 0;
		CHF58.Checked = Conversions.ToInteger(Strings.Mid(str, 58, 1)) != 0;
		CHF59.Checked = Conversions.ToInteger(Strings.Mid(str, 59, 1)) != 0;
		CHF60.Checked = Conversions.ToInteger(Strings.Mid(str, 50, 1)) != 0;
		CHF61.Checked = Conversions.ToInteger(Strings.Mid(str, 61, 1)) != 0;
		CHF62.Checked = Conversions.ToInteger(Strings.Mid(str, 62, 1)) != 0;
		CHF63.Checked = Conversions.ToInteger(Strings.Mid(str, 63, 1)) != 0;
		CHF64.Checked = Conversions.ToInteger(Strings.Mid(str, 64, 1)) != 0;
		CHF65.Checked = Conversions.ToInteger(Strings.Mid(str, 65, 1)) != 0;
		CHF66.Checked = Conversions.ToInteger(Strings.Mid(str, 66, 1)) != 0;
		CHF67.Checked = Conversions.ToInteger(Strings.Mid(str, 67, 1)) != 0;
		CHF68.Checked = Conversions.ToInteger(Strings.Mid(str, 68, 1)) != 0;
		CHF99.Checked = Conversions.ToInteger(Strings.Mid(str, 99, 1)) != 0;
	}

	private void BMostrar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				if (Versioned.IsNumeric(CBConjunto.Text))
				{
					num = Conversions.ToInteger(CBConjunto.Text);
				}
				string str = DistribucionDe(num);
				int num2 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(str, 7, 3)).ToString());
				bool flag = Operators.CompareString(Strings.Mid(str, 21, 1), "1", TextCompare: false) == 0;
				int num3 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(str, 22, 3)).ToString());
				bool flag2 = default;
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "0", TextCompare: false) == 0)
				{
					flag2 = false;
					bool flag3 = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "1", TextCompare: false) == 0)
				{
					flag2 = true;
					bool flag3 = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "2", TextCompare: false) == 0)
				{
					flag2 = false;
					bool flag3 = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "3", TextCompare: false) == 0)
				{
					flag2 = true;
					bool flag3 = true;
				}
				int num4 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(str, 26, 3)).ToString());
				int num5 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(str, 29, 3)).ToString());
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				bool flag4 = true;
				int num6 = num2;
				int num7 = num2 + 200;
				int num8 = 20;
				int num9 = 560;
				double num10 = (double)(num9 - num8) / 5.0;
				double num11 = (double)(num7 - num6) / 10.0;
				int x = 18;
				int x2 = 585;
				int num12 = 2;
				XPen pen = new XPen(XColors.Black, 0.5);
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'P' AND conjunto= " + Conversions.ToString(num) + " ORDER BY numero", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						Image image = default;
						int num22 = default;
						XFontStyle style = default;
						while (oleDbDataReader.Read())
						{
							string left = oleDbDataReader["tipo"].ToString();
							int num13 = Conversions.ToInteger(oleDbDataReader["habilitado"]);
							if (num13 > 0)
							{
								int num14 = Conversions.ToInteger(oleDbDataReader["posicionx"]) - 1;
								int num15 = Conversions.ToInteger(oleDbDataReader["posiciony"]);
								int num16 = Conversions.ToInteger(oleDbDataReader["ajustex"]);
								int num17 = Conversions.ToInteger(oleDbDataReader["ajustey"]);
								if (Operators.CompareString(left, "F", TextCompare: false) == 0)
								{
									int num18 = Conversions.ToInteger(oleDbDataReader["elemento"]);
									int num19 = (int)Math.Round(num10 * (double)num14);
									if (num16 != 0)
									{
										num19 += (int)Math.Round(num10 * (double)num16 / 10.0);
									}
									int num20 = (int)Math.Round(num11 * (double)num15 + (double)num6 - 30.0);
									if (num17 != 0)
									{
										num20 += (int)Math.Round(num11 * (double)num17 / 10.0);
									}
									int num21 = 0;
									if (num13 == 1 && num18 == 30)
									{
										try
										{
											if (servidorlab.Contains("Jet"))
											{
												string text = TBUbicacion.Text;
												if (File.Exists(text))
												{
													image = Image.FromFile(text);
													flag4 = true;
												}
											}
											if (servidorlab.Contains("SQL"))
											{
												if (Versioned.IsNumeric(Strings.Mid(TBUbicacion.Text, 2)))
												{
													num22 = Conversions.ToInteger(Strings.Mid(TBUbicacion.Text, 2));
												}
												OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num22), oleDbConnection2);
												using (oleDbConnection2)
												{
													oleDbConnection2.Open();
													OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
													if (oleDbDataReader2.HasRows)
													{
														oleDbDataReader2.Read();
														if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["imagen"])))
														{
															byte[] buffer = (byte[])oleDbDataReader2["imagen"];
															MemoryStream stream = new MemoryStream(buffer);
															image = Image.FromStream(stream);
															flag4 = true;
														}
													}
												}
											}
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											flag4 = false;
											ProjectData.ClearProjectError();
										}
										if (Versioned.IsNumeric(CBTam.Text))
										{
											num21 = Conversions.ToInteger(CBTam.Text);
										}
										if (num21 == 0)
										{
											num21 = 100;
										}
										if (flag4)
										{
											if (num21 == 100)
											{
												xGraphics.DrawImage(image, num19, num20);
											}
											else
											{
												double num23 = image.Size.Height;
												double num24 = image.Size.Width;
												double num25 = (double)num21 / 100.0;
												xGraphics.DrawImage(image, num19, num20, num24 * num25, num23 * num25);
											}
										}
									}
									if (flag2 & (Operators.CompareString(left, "F", TextCompare: false) == 0))
									{
										xGraphics.DrawLine(pen, num19, num4, num19 + num5, num4);
									}
								}
								if (!((Operators.CompareString(left, "T", TextCompare: false) == 0) | (Operators.CompareString(left, "D", TextCompare: false) == 0)))
								{
									continue;
								}
								int num26 = (int)Math.Round(num10 * (double)num14);
								if (num16 != 0)
								{
									num26 += (int)Math.Round(num10 * (double)num16 / 10.0);
								}
								int num27 = (int)Math.Round(num11 * (double)(num15 + 3) / (double)num12 + (double)num6);
								if (num17 != 0)
								{
									num27 += (int)Math.Round(num11 * (double)num17 / 10.0);
								}
								string text2 = oleDbDataReader["contenido"].ToString();
								if (Operators.CompareString(left, "D", TextCompare: false) == 0)
								{
									int num28 = Conversions.ToInteger(oleDbDataReader["elemento"]);
									if (num13 == 1 && ((num28 == 31) | (num28 == 32) | (num28 == 33)))
									{
										int num29 = Conversions.ToInteger(oleDbDataReader["numero"]);
										if (num29 == 1)
										{
											text2 = TBId1.Text;
										}
										if (num29 == 2)
										{
											text2 = TBId2.Text;
										}
										if (num29 == 3)
										{
											text2 = TBId3.Text;
										}
									}
								}
								string left2 = "";
								string text3 = "";
								int num30 = 0;
								string text4 = oleDbDataReader["formato"].ToString();
								if (Operators.CompareString(text4, "", TextCompare: false) != 0)
								{
									left2 = Strings.Mid(text4, 1, 10).Trim();
									text3 = Strings.Mid(text4, 11, 10).Trim();
									num30 = Conversions.ToInteger(Strings.Mid(text4, 21, 2));
								}
								if (Operators.CompareString(left2, "", TextCompare: false) == 0)
								{
									left2 = "normal";
								}
								if (Operators.CompareString(text3, "", TextCompare: false) == 0)
								{
									text3 = "Verdana";
								}
								if (num30 == 0)
								{
									num30 = 10;
								}
								if (Operators.CompareString(left2, "normal", TextCompare: false) == 0)
								{
									style = XFontStyle.Regular;
								}
								if (Operators.CompareString(left2, "negrita", TextCompare: false) == 0)
								{
									style = XFontStyle.Bold;
								}
								if (Operators.CompareString(left2, "cursiva", TextCompare: false) == 0)
								{
									style = XFontStyle.Italic;
								}
								XFont font = new XFont(text3, num30, style);
								string s = text2;
								XSolidBrush black = XBrushes.Black;
								XPoint point = new XPoint(num26, num27);
								xGraphics.DrawString(s, font, black, point, XStringFormat.TopLeft);
							}
							else if (flag2 & (Operators.CompareString(left, "F", TextCompare: false) == 0))
							{
								int num31 = Conversions.ToInteger(oleDbDataReader["posicionx"]) - 1;
								int num32 = Conversions.ToInteger(oleDbDataReader["ajustex"]);
								int num33 = (int)Math.Round(num10 * (double)num31);
								if (num32 != 0)
								{
									num33 += (int)Math.Round(num10 * (double)num32 / 10.0);
								}
							}
						}
					}
				}
				if (flag)
				{
					pen = new XPen(XColors.Black, 1.0);
					xGraphics.DrawLine(pen, x, num3, x2, num3);
				}
				if (pdfDocument.Pages.Count > 0)
				{
					string text5 = "previa.pdf";
					pdfDocument.Save(text5);
					Process.Start(text5);
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				MessageBox.Show(Information.Err().Description, "Interrupción al Generar Pie de Página", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BWeb_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_ProcedenciasWeb.ShowDialog();
	}

	private void PBFirma_Click(object sender, EventArgs e)
	{
		if (PBFirma.SizeMode == PictureBoxSizeMode.Normal)
		{
			PBFirma.SizeMode = PictureBoxSizeMode.StretchImage;
		}
		else
		{
			PBFirma.SizeMode = PictureBoxSizeMode.Normal;
		}
	}

	private void TBCodigo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBNombre.Focus();
		}
	}

	private void TBNombre_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBAcceso.Focus();
		}
	}

	private void TBAcceso_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBCorreo.Focus();
		}
	}

	private void TBCorreo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBClave.Focus();
		}
	}

	private void TBClave_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBCodigo.Focus();
		}
	}

	private void DGVUsuarios_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			TBCodigo.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[0].Value);
			TBNombre.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[1].Value);
			TBAcceso.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[2].Value);
			string str = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[3].Value);
			CHF1.Checked = Conversions.ToInteger(Strings.Mid(str, 1, 1)) != 0;
			CHF2.Checked = Conversions.ToInteger(Strings.Mid(str, 2, 1)) != 0;
			CHF3.Checked = Conversions.ToInteger(Strings.Mid(str, 3, 1)) != 0;
			CHF4.Checked = Conversions.ToInteger(Strings.Mid(str, 4, 1)) != 0;
			CHF5.Checked = Conversions.ToInteger(Strings.Mid(str, 5, 1)) != 0;
			CHF6.Checked = Conversions.ToInteger(Strings.Mid(str, 6, 1)) != 0;
			CHF7.Checked = Conversions.ToInteger(Strings.Mid(str, 7, 1)) != 0;
			CHF8.Checked = Conversions.ToInteger(Strings.Mid(str, 8, 1)) != 0;
			CHF9.Checked = Conversions.ToInteger(Strings.Mid(str, 9, 1)) != 0;
			CHF10.Checked = Conversions.ToInteger(Strings.Mid(str, 10, 1)) != 0;
			CHF11.Checked = Conversions.ToInteger(Strings.Mid(str, 11, 1)) != 0;
			CHF12.Checked = Conversions.ToInteger(Strings.Mid(str, 12, 1)) != 0;
			CHF13.Checked = Conversions.ToInteger(Strings.Mid(str, 13, 1)) != 0;
			CHF14.Checked = Conversions.ToInteger(Strings.Mid(str, 14, 1)) != 0;
			CHF15.Checked = Conversions.ToInteger(Strings.Mid(str, 15, 1)) != 0;
			CHF16.Checked = Conversions.ToInteger(Strings.Mid(str, 16, 1)) != 0;
			CHF17.Checked = Conversions.ToInteger(Strings.Mid(str, 17, 1)) != 0;
			CHF18.Checked = Conversions.ToInteger(Strings.Mid(str, 18, 1)) != 0;
			CHF19.Checked = Conversions.ToInteger(Strings.Mid(str, 19, 1)) != 0;
			CHF20.Checked = Conversions.ToInteger(Strings.Mid(str, 20, 1)) != 0;
			CHF21.Checked = Conversions.ToInteger(Strings.Mid(str, 21, 1)) != 0;
			CHF22.Checked = Conversions.ToInteger(Strings.Mid(str, 22, 1)) != 0;
			CHF23.Checked = Conversions.ToInteger(Strings.Mid(str, 23, 1)) != 0;
			CHF24.Checked = Conversions.ToInteger(Strings.Mid(str, 24, 1)) != 0;
			CHF25.Checked = Conversions.ToInteger(Strings.Mid(str, 25, 1)) != 0;
			CHF26.Checked = Conversions.ToInteger(Strings.Mid(str, 26, 1)) != 0;
			CHF27.Checked = Conversions.ToInteger(Strings.Mid(str, 27, 1)) != 0;
			CHF28.Checked = Conversions.ToInteger(Strings.Mid(str, 28, 1)) != 0;
			CHF29.Checked = Conversions.ToInteger(Strings.Mid(str, 29, 1)) != 0;
			CHF30.Checked = Conversions.ToInteger(Strings.Mid(str, 30, 1)) != 0;
			CHF31.Checked = Conversions.ToInteger(Strings.Mid(str, 31, 1)) != 0;
			CHF32.Checked = Conversions.ToInteger(Strings.Mid(str, 32, 1)) != 0;
			CHF33.Checked = Conversions.ToInteger(Strings.Mid(str, 33, 1)) != 0;
			CHF34.Checked = Conversions.ToInteger(Strings.Mid(str, 34, 1)) != 0;
			CHF35.Checked = Conversions.ToInteger(Strings.Mid(str, 35, 1)) != 0;
			CHF36.Checked = Conversions.ToInteger(Strings.Mid(str, 36, 1)) != 0;
			CHF37.Checked = Conversions.ToInteger(Strings.Mid(str, 37, 1)) != 0;
			CHF38.Checked = Conversions.ToInteger(Strings.Mid(str, 38, 1)) != 0;
			CHF39.Checked = Conversions.ToInteger(Strings.Mid(str, 39, 1)) != 0;
			CHF40.Checked = Conversions.ToInteger(Strings.Mid(str, 40, 1)) != 0;
			CHF41.Checked = Conversions.ToInteger(Strings.Mid(str, 41, 1)) != 0;
			CHF42.Checked = Conversions.ToInteger(Strings.Mid(str, 42, 1)) != 0;
			CHF43.Checked = Conversions.ToInteger(Strings.Mid(str, 43, 1)) != 0;
			CHF44.Checked = Conversions.ToInteger(Strings.Mid(str, 44, 1)) != 0;
			CHF45.Checked = Conversions.ToInteger(Strings.Mid(str, 45, 1)) != 0;
			CHF46.Checked = Conversions.ToInteger(Strings.Mid(str, 46, 1)) != 0;
			CHF47.Checked = Conversions.ToInteger(Strings.Mid(str, 47, 1)) != 0;
			CHF48.Checked = Conversions.ToInteger(Strings.Mid(str, 48, 1)) != 0;
			CHF49.Checked = Conversions.ToInteger(Strings.Mid(str, 49, 1)) != 0;
			CHF50.Checked = Conversions.ToInteger(Strings.Mid(str, 50, 1)) != 0;
			CHF51.Checked = Conversions.ToInteger(Strings.Mid(str, 51, 1)) != 0;
			CHF52.Checked = Conversions.ToInteger(Strings.Mid(str, 52, 1)) != 0;
			CHF53.Checked = Conversions.ToInteger(Strings.Mid(str, 53, 1)) != 0;
			CHF54.Checked = Conversions.ToInteger(Strings.Mid(str, 54, 1)) != 0;
			CHF55.Checked = Conversions.ToInteger(Strings.Mid(str, 55, 1)) != 0;
			CHF56.Checked = Conversions.ToInteger(Strings.Mid(str, 56, 1)) != 0;
			CHF57.Checked = Conversions.ToInteger(Strings.Mid(str, 57, 1)) != 0;
			CHF58.Checked = Conversions.ToInteger(Strings.Mid(str, 58, 1)) != 0;
			CHF59.Checked = Conversions.ToInteger(Strings.Mid(str, 59, 1)) != 0;
			CHF60.Checked = Conversions.ToInteger(Strings.Mid(str, 50, 1)) != 0;
			CHF61.Checked = Conversions.ToInteger(Strings.Mid(str, 61, 1)) != 0;
			CHF62.Checked = Conversions.ToInteger(Strings.Mid(str, 62, 1)) != 0;
			CHF63.Checked = Conversions.ToInteger(Strings.Mid(str, 63, 1)) != 0;
			CHF64.Checked = Conversions.ToInteger(Strings.Mid(str, 64, 1)) != 0;
			CHF65.Checked = Conversions.ToInteger(Strings.Mid(str, 65, 1)) != 0;
			CHF66.Checked = Conversions.ToInteger(Strings.Mid(str, 66, 1)) != 0;
			CHF67.Checked = Conversions.ToInteger(Strings.Mid(str, 67, 1)) != 0;
			CHF68.Checked = Conversions.ToInteger(Strings.Mid(str, 68, 1)) != 0;
			CHF99.Checked = Conversions.ToInteger(Strings.Mid(str, 99, 1)) != 0;
			TBId1.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[4].Value);
			TBId2.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[5].Value);
			TBId3.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[6].Value);
			CBTam.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[7].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 11, TextCompare: false))
			{
				CBFormato.Text = "Completar Nombre";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 10, TextCompare: false))
			{
				CBFormato.Text = "Sólo Primera Letra";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 12, TextCompare: false))
			{
				CBFormato.Text = "Planilla de Selección";
				CBIngreso.Text = "Integrados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 21, TextCompare: false))
			{
				CBFormato.Text = "Completar Nombre";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 20, TextCompare: false))
			{
				CBFormato.Text = "Sólo Primera Letra";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[8].Value, 22, TextCompare: false))
			{
				CBFormato.Text = "Planilla de Selección";
				CBIngreso.Text = "Separados";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[9].Value, 1, TextCompare: false))
			{
				CHHabilitado.Checked = true;
			}
			else
			{
				CHHabilitado.Checked = false;
			}
			TBUbicacion.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[10].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "A", TextCompare: false))
			{
				RBAsistente.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "TM", TextCompare: false))
			{
				RBTecnologo.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "QF", TextCompare: false))
			{
				RBQFarma.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "E", TextCompare: false))
			{
				RBEspecialista.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "DT", TextCompare: false))
			{
				RBDirector.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "CT", TextCompare: false))
			{
				RBConsultor.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "S", TextCompare: false))
			{
				RBSupervisor.Checked = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[11].Value, "", TextCompare: false))
			{
				RBAsistente.Checked = false;
				RBTecnologo.Checked = false;
				RBQFarma.Checked = false;
				RBEspecialista.Checked = false;
				RBDirector.Checked = false;
				RBConsultor.Checked = false;
				RBSupervisor.Checked = false;
			}
			TBCorreo.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[12].Value);
			TBClave.Text = Conversions.ToString(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[13].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 0, TextCompare: false))
			{
				CBPredet.Text = "Menú Principal";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 23, TextCompare: false))
			{
				CBPredet.Text = "Rutina Atención";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 11, TextCompare: false))
			{
				CBPredet.Text = "Citaciones";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 21, TextCompare: false))
			{
				CBPredet.Text = "Toma Muestras";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 22, TextCompare: false))
			{
				CBPredet.Text = "Rec. Muestras";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 41, TextCompare: false))
			{
				CBPredet.Text = "Estadística Gral.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 42, TextCompare: false))
			{
				CBPredet.Text = "Estadística Esp.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 43, TextCompare: false))
			{
				CBPredet.Text = "Estadística Val.";
			}
			if (Operators.ConditionalCompareObjectEqual(DGVUsuarios.Rows[DGVUsuarios.CurrentRow.Index].Cells[14].Value, 44, TextCompare: false))
			{
				CBPredet.Text = "Control Calidad";
			}
			MostrarImagenUsuario(TBUbicacion.Text);
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVUsuarios = DGVUsuarios;
		dGVUsuarios.Columns.Clear();
		dGVUsuarios.Columns.Add("Codigo", "Codigo");
		dGVUsuarios.Columns.Add("Nombre", "Nombre");
		dGVUsuarios.Columns.Add("Acceso", "Acceso");
		dGVUsuarios.Columns.Add("Perfil", "Perfil");
		dGVUsuarios.RowsDefaultCellStyle.BackColor = Color.White;
		dGVUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVUsuarios.Columns[0].Width = 70;
		dGVUsuarios.Columns[1].Width = 160;
		dGVUsuarios.Columns[2].Visible = false;
		dGVUsuarios.Columns[3].Visible = false;
		dGVUsuarios.Columns.Add("id1", "id1");
		dGVUsuarios.Columns.Add("id2", "id2");
		dGVUsuarios.Columns.Add("id3", "id3");
		dGVUsuarios.Columns.Add("tamano", "tamano");
		dGVUsuarios.Columns.Add("ingreso", "ingreso");
		dGVUsuarios.Columns.Add("habilitado", "habilitado");
		dGVUsuarios.Columns.Add("ubicacion", "ubicacion");
		dGVUsuarios.Columns.Add("funcion", "funcion");
		dGVUsuarios.Columns.Add("correo", "correo");
		dGVUsuarios.Columns.Add("clave", "clave");
		dGVUsuarios.Columns.Add("predet", "predet");
		dGVUsuarios.Columns[4].Visible = false;
		dGVUsuarios.Columns[5].Visible = false;
		dGVUsuarios.Columns[6].Visible = false;
		dGVUsuarios.Columns[7].Visible = false;
		dGVUsuarios.Columns[8].Visible = false;
		dGVUsuarios.Columns[9].Visible = false;
		dGVUsuarios.Columns[10].Visible = false;
		dGVUsuarios.Columns[11].Visible = false;
		dGVUsuarios.Columns[12].Visible = false;
		dGVUsuarios.Columns[13].Visible = false;
		dGVUsuarios.Columns[14].Visible = false;
		dGVUsuarios = null;
	}

	private void LeerUsuarios(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = ((!admin) ? ("SELECT * FROM usuariosL WHERE nombre= '" + usuario + "'") : "SELECT * FROM usuariosL ORDER BY nombre");
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				DGVUsuarios.Rows.Clear();
				while (oleDbDataReader.Read())
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["admin"])))
					{
						DGVUsuarios.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["acceso"].ToString(), oleDbDataReader["perfil"].ToString(), oleDbDataReader["registro1"].ToString(), oleDbDataReader["registro2"].ToString(), oleDbDataReader["registro3"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["ingresos"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["ubicacion"].ToString(), oleDbDataReader["funcion"].ToString(), oleDbDataReader["correo"].ToString(), oleDbDataReader["clave"].ToString(), oleDbDataReader["predeterminado"].ToString());
					}
					else if (Conversions.ToInteger(oleDbDataReader["admin"]) < 2)
					{
						DGVUsuarios.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["acceso"].ToString(), oleDbDataReader["perfil"].ToString(), oleDbDataReader["registro1"].ToString(), oleDbDataReader["registro2"].ToString(), oleDbDataReader["registro3"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["ingresos"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["ubicacion"].ToString(), oleDbDataReader["funcion"].ToString(), oleDbDataReader["correo"].ToString(), oleDbDataReader["clave"].ToString(), oleDbDataReader["predeterminado"].ToString());
					}
				}
			}
		}
		LU.Text = checked(DGVUsuarios.Rows.Count - 1).ToString();
	}

	private void LeerParametrizacion()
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
				if (Operators.CompareString(oleDbDataReader["web"].ToString(), "1", TextCompare: false) == 0)
				{
					activoweb = true;
				}
				else
				{
					activoweb = false;
				}
			}
		}
	}

	private void LeerElementos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero, nombre FROM elementosdefL WHERE numero>=1 AND numero<=16 ORDER BY numero", oleDbConnection);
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
				switch (Conversions.ToInteger(oleDbDataReader["numero"]))
				{
				case 1:
					CHF36.Text = "Mantención de " + oleDbDataReader["nombre"].ToString() + " y Agrupaciones";
					break;
				case 2:
					CHF37.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 3:
					CHF38.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 4:
					CHF39.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 5:
					CHF40.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 6:
					CHF41.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 7:
					CHF42.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 8:
					CHF43.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 9:
					CHF44.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 10:
					CHF45.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				case 16:
					CHF46.Text = "Mantención de " + oleDbDataReader["nombre"].ToString();
					break;
				}
			}
		}
	}

	private void LeerFormatos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'procedencias' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				CBConjunto.Items.Clear();
				while (oleDbDataReader.Read())
				{
					CBConjunto.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
		}
	}

	private void HabilitarBotones()
	{
		BCrear.Visible = true;
		if (admin & alternativo)
		{
			BSubir.Visible = true;
		}
		else
		{
			BSubir.Visible = false;
		}
		BModificar.Visible = true;
		BMostrar.Enabled = true;
		BEliminar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void DesHabilitarBotones()
	{
		BCrear.Visible = false;
		BSubir.Visible = false;
		BModificar.Visible = false;
		BMostrar.Enabled = false;
		BEliminar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void LimpiarTextos()
	{
		TBCodigo.Text = "";
		CHHabilitado.Checked = false;
		TBNombre.Text = "";
		TBAcceso.Text = "";
		TBCorreo.Text = "";
		TBClave.Text = "";
		CHF1.Checked = false;
		CHF2.Checked = false;
		CHF3.Checked = false;
		CHF4.Checked = false;
		CHF5.Checked = false;
		CHF6.Checked = false;
		CHF7.Checked = false;
		CHF8.Checked = false;
		CHF9.Checked = false;
		CHF10.Checked = false;
		CHF11.Checked = false;
		CHF12.Checked = false;
		CHF13.Checked = false;
		CHF14.Checked = false;
		CHF15.Checked = false;
		CHF16.Checked = false;
		CHF17.Checked = false;
		CHF18.Checked = false;
		CHF19.Checked = false;
		CHF20.Checked = false;
		CHF21.Checked = false;
		CHF22.Checked = false;
		CHF23.Checked = false;
		CHF24.Checked = false;
		CHF25.Checked = false;
		CHF26.Checked = false;
		CHF27.Checked = false;
		CHF28.Checked = false;
		CHF29.Checked = false;
		CHF30.Checked = false;
		CHF31.Checked = false;
		CHF32.Checked = false;
		CHF33.Checked = false;
		CHF34.Checked = false;
		CHF35.Checked = false;
		CHF36.Checked = false;
		CHF37.Checked = false;
		CHF38.Checked = false;
		CHF39.Checked = false;
		CHF40.Checked = false;
		CHF41.Checked = false;
		CHF42.Checked = false;
		CHF43.Checked = false;
		CHF44.Checked = false;
		CHF45.Checked = false;
		CHF46.Checked = false;
		CHF47.Checked = false;
		CHF48.Checked = false;
		CHF49.Checked = false;
		CHF50.Checked = false;
		CHF51.Checked = false;
		CHF52.Checked = false;
		CHF53.Checked = false;
		CHF54.Checked = false;
		CHF55.Checked = false;
		CHF56.Checked = false;
		CHF57.Checked = false;
		CHF58.Checked = false;
		CHF59.Checked = false;
		CHF60.Checked = false;
		CHF61.Checked = false;
		CHF62.Checked = false;
		CHF63.Checked = false;
		CHF64.Checked = false;
		CHF65.Checked = false;
		CHF66.Checked = false;
		CHF67.Checked = false;
		CHF68.Checked = false;
		CHF99.Checked = false;
		TBId1.Text = "";
		TBId2.Text = "";
		TBId3.Text = "";
		CBTam.Text = "100";
		CBFormato.Text = "Completar Nombre";
		CBIngreso.Text = "Integrados";
		CBPredet.Text = "Menú Principal";
		PBFirma.Image = null;
	}

	private void HabilitarTextos()
	{
		if (nuevo)
		{
			TBCodigo.Enabled = true;
		}
		else
		{
			TBCodigo.Enabled = false;
		}
		TBNombre.Enabled = true;
		TBAcceso.Enabled = true;
		TBCorreo.Enabled = true;
		TBClave.Enabled = true;
		DGVUsuarios.Enabled = false;
		if (admin)
		{
			CHHabilitado.Enabled = true;
			GBAtributos.Enabled = true;
			GBInformes.Enabled = true;
			GBFunciones.Enabled = true;
			GBIngresos.Enabled = true;
		}
		else
		{
			CHHabilitado.Enabled = false;
			GBAtributos.Enabled = false;
			GBInformes.Enabled = false;
			GBFunciones.Enabled = false;
			GBIngresos.Enabled = false;
		}
	}

	private void DesHabilitarTextos()
	{
		TBCodigo.Enabled = false;
		CHHabilitado.Enabled = false;
		TBNombre.Enabled = false;
		TBAcceso.Enabled = false;
		TBCorreo.Enabled = false;
		TBClave.Enabled = false;
		DGVUsuarios.Enabled = true;
		GBAtributos.Enabled = false;
		GBInformes.Enabled = false;
		GBFunciones.Enabled = false;
		GBIngresos.Enabled = false;
	}

	public void GuardarImagenUsuario(string descripcion, int correl)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT descripcion FROM imagenesL WHERE tipo= 'usuario' AND descripcion= '" + descripcion + "'", oleDbConnection);
			string cmdText;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				cmdText = (oleDbDataReader.HasRows ? ("UPDATE imagenesL SET id= " + Conversions.ToString(correl) + " WHERE tipo= 'usuario' AND descripcion= '" + descripcion + "'") : ("INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(correl) + ", 'usuario', '" + descripcion + "')"));
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
			oleDbCommand2.ExecuteNonQuery();
			MemoryStream memoryStream = new MemoryStream();
			PBFirma.Image.Save(memoryStream, PBFirma.Image.RawFormat);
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

	public void GuardarImagenUsuario0(string usuario)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			MemoryStream memoryStream = new MemoryStream();
			PBFirma.Image.Save(memoryStream, PBFirma.Image.RawFormat);
			byte[] buffer = memoryStream.GetBuffer();
			OleDbCommand oleDbCommand = new OleDbCommand("UPDATE usuariosL SET imagen = ? WHERE codigo= '" + usuario + "'", oleDbConnection);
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
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void MostrarImagenUsuario(string ubicacion)
	{
		if (servidorlab.Contains("SQL"))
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
							PBFirma.Image = Image.FromStream(stream);
						}
						else
						{
							PBFirma.Image = null;
						}
					}
					else
					{
						PBFirma.Image = null;
					}
				}
			}
			else
			{
				PBFirma.Image = null;
			}
		}
		if (!servidorlab.Contains("Jet"))
		{
			return;
		}
		try
		{
			if (File.Exists(ubicacion))
			{
				Image image = Image.FromFile(ubicacion);
				PBFirma.Image = image;
			}
			else
			{
				PBFirma.Image = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void MostrarImagenUsuario0(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM usuariosL WHERE codigo= '" + usuario + "'", oleDbConnection);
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
					PBFirma.Image = Image.FromStream(stream);
				}
				else
				{
					PBFirma.Image = null;
				}
			}
		}
	}

	public bool ExisteUsuario(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteNombre(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteNombre(string nombre, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE nombre= '" + nombre + "' AND codigo<> '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteUsuarioWeb(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM procedenciasL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool EsAlternativo()
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT alternativo FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(oleDbDataReader["alternativo"]) == 1;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ConCostos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT valor FROM parametrosgloL", oleDbConnection);
		bool result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Conversions.ToInteger(oleDbDataReader["valor"]) == 1)
				{
					result = true;
					return result;
				}
				result = false;
				return result;
			}
		}
		return result;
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

	public string DistribucionDe(int conjunto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT distribucion FROM formatosL WHERE tipo= 'procedencias' AND numero= " + Conversions.ToString(conjunto), oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["distribucion"].ToString();
				return result;
			}
		}
		return result;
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

	private void TSMIUsuarios_Click(object sender, EventArgs e)
	{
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

	private void BRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}
}
