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
public class Menu51_ParametrizacionSistema : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("TBCliente")]
	private TextBox _TBCliente;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("BCrearS")]
	private Button _BCrearS;

	[AccessedThroughProperty("BAnular")]
	private Button _BAnular;

	[AccessedThroughProperty("LEstado")]
	private Label _LEstado;

	[AccessedThroughProperty("LEstaciones")]
	private Label _LEstaciones;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("BModificarDAP")]
	private Button _BModificarDAP;

	[AccessedThroughProperty("BCancelarDAP")]
	private Button _BCancelarDAP;

	[AccessedThroughProperty("BAceptarDAP")]
	private Button _BAceptarDAP;

	[AccessedThroughProperty("DGVPaciente")]
	private DataGridView _DGVPaciente;

	[AccessedThroughProperty("DGVOrden")]
	private DataGridView _DGVOrden;

	[AccessedThroughProperty("BModificarDAO")]
	private Button _BModificarDAO;

	[AccessedThroughProperty("BCancelarDAO")]
	private Button _BCancelarDAO;

	[AccessedThroughProperty("BAceptarDAO")]
	private Button _BAceptarDAO;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("BCancelarN")]
	private Button _BCancelarN;

	[AccessedThroughProperty("BModificarN")]
	private Button _BModificarN;

	[AccessedThroughProperty("BAceptarN")]
	private Button _BAceptarN;

	[AccessedThroughProperty("CHDigito")]
	private CheckBox _CHDigito;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("BCeder")]
	private Button _BCeder;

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

	[AccessedThroughProperty("GBOrden")]
	private GroupBox _GBOrden;

	[AccessedThroughProperty("RBGUnico")]
	private RadioButton _RBGUnico;

	[AccessedThroughProperty("RBGAnual")]
	private RadioButton _RBGAnual;

	[AccessedThroughProperty("RBGMensual")]
	private RadioButton _RBGMensual;

	[AccessedThroughProperty("RBUnico")]
	private RadioButton _RBUnico;

	[AccessedThroughProperty("RBGDiario")]
	private RadioButton _RBGDiario;

	[AccessedThroughProperty("RBAnual")]
	private RadioButton _RBAnual;

	[AccessedThroughProperty("RBMensual")]
	private RadioButton _RBMensual;

	[AccessedThroughProperty("RBDiario")]
	private RadioButton _RBDiario;

	[AccessedThroughProperty("GBNumeracion")]
	private GroupBox _GBNumeracion;

	[AccessedThroughProperty("RBMan")]
	private RadioButton _RBMan;

	[AccessedThroughProperty("RBAuto")]
	private RadioButton _RBAuto;

	[AccessedThroughProperty("Panel6")]
	private Panel _Panel6;

	[AccessedThroughProperty("DGVCorrelativos")]
	private DataGridView _DGVCorrelativos;

	[AccessedThroughProperty("TBIdWeb")]
	private TextBox _TBIdWeb;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("DGVPeriodosM")]
	private DataGridView _DGVPeriodosM;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("BReset")]
	private Button _BReset;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("DGVEstaciones")]
	private DataGridView _DGVEstaciones;

	[AccessedThroughProperty("BModificarC")]
	private Button _BModificarC;

	[AccessedThroughProperty("BCancelarC")]
	private Button _BCancelarC;

	[AccessedThroughProperty("BAceptarC")]
	private Button _BAceptarC;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("CHPagoDir")]
	private CheckBox _CHPagoDir;

	[AccessedThroughProperty("CHValor")]
	private CheckBox _CHValor;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("CHRev")]
	private CheckBox _CHRev;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("CHCtaCte")]
	private CheckBox _CHCtaCte;

	[AccessedThroughProperty("CHIniciales")]
	private CheckBox _CHIniciales;

	[AccessedThroughProperty("BModificarW")]
	private Button _BModificarW;

	[AccessedThroughProperty("BCancelarW")]
	private Button _BCancelarW;

	[AccessedThroughProperty("BAceptarW")]
	private Button _BAceptarW;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Panel8")]
	private Panel _Panel8;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TBInicial")]
	private TextBox _TBInicial;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("CHPacMay")]
	private CheckBox _CHPacMay;

	[AccessedThroughProperty("CHDiv")]
	private CheckBox _CHDiv;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBIdRed")]
	private TextBox _TBIdRed;

	[AccessedThroughProperty("CHNoPag")]
	private CheckBox _CHNoPag;

	[AccessedThroughProperty("CHActiva")]
	private CheckBox _CHActiva;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("CBBloqueo")]
	private ComboBox _CBBloqueo;

	[AccessedThroughProperty("CHDesMod")]
	private CheckBox _CHDesMod;

	[AccessedThroughProperty("CHSinExa")]
	private CheckBox _CHSinExa;

	[AccessedThroughProperty("BConfigurarW")]
	private Button _BConfigurarW;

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

	[AccessedThroughProperty("TBCritS")]
	private TextBox _TBCritS;

	[AccessedThroughProperty("TBCritI")]
	private TextBox _TBCritI;

	[AccessedThroughProperty("TBAlterS")]
	private TextBox _TBAlterS;

	[AccessedThroughProperty("TBAlterI")]
	private TextBox _TBAlterI;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("CBPos")]
	private ComboBox _CBPos;

	[AccessedThroughProperty("CHTxtAcum")]
	private CheckBox _CHTxtAcum;

	[AccessedThroughProperty("TBFechaI")]
	private TextBox _TBFechaI;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("BModificarF")]
	private Button _BModificarF;

	[AccessedThroughProperty("BCancelarF")]
	private Button _BCancelarF;

	[AccessedThroughProperty("BAceptarF")]
	private Button _BAceptarF;

	[AccessedThroughProperty("PInicio")]
	private Panel _PInicio;

	[AccessedThroughProperty("CHIdAlt")]
	private CheckBox _CHIdAlt;

	[AccessedThroughProperty("CHInval")]
	private CheckBox _CHInval;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("CBInteg")]
	private ComboBox _CBInteg;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("CHAuto")]
	private CheckBox _CHAuto;

	[AccessedThroughProperty("BConfigurarE")]
	private Button _BConfigurarE;

	[AccessedThroughProperty("BModificarE")]
	private Button _BModificarE;

	[AccessedThroughProperty("BCancelarE")]
	private Button _BCancelarE;

	[AccessedThroughProperty("BAceptarE")]
	private Button _BAceptarE;

	[AccessedThroughProperty("BSoportar")]
	private Button _BSoportar;

	[AccessedThroughProperty("BCambiarE")]
	private Button _BCambiarE;

	[AccessedThroughProperty("DGVEspecificos")]
	private DataGridView _DGVEspecificos;

	[AccessedThroughProperty("CHCentral")]
	private CheckBox _CHCentral;

	[AccessedThroughProperty("CHExtendido")]
	private CheckBox _CHExtendido;

	[AccessedThroughProperty("TCPeriodos")]
	private TabControl _TCPeriodos;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("DGVPeriodosA")]
	private DataGridView _DGVPeriodosA;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("LTab")]
	private Label _LTab;

	[AccessedThroughProperty("BFechaI")]
	private Button _BFechaI;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBSep")]
	private TextBox _TBSep;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CHOS")]
	private CheckBox _CHOS;

	[AccessedThroughProperty("CHOC")]
	private CheckBox _CHOC;

	[AccessedThroughProperty("CHOR")]
	private CheckBox _CHOR;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("CHMul")]
	private CheckBox _CHMul;

	[AccessedThroughProperty("CHConBd")]
	private CheckBox _CHConBd;

	[AccessedThroughProperty("CHDesPre")]
	private CheckBox _CHDesPre;

	[AccessedThroughProperty("BListar")]
	private Button _BListar;

	[AccessedThroughProperty("CHSelCod")]
	private CheckBox _CHSelCod;

	[AccessedThroughProperty("BCrearP")]
	private Button _BCrearP;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("CHDigitado")]
	private CheckBox _CHDigitado;

	[AccessedThroughProperty("CHDualP")]
	private CheckBox _CHDualP;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("TabPage4")]
	private TabPage _TabPage4;

	[AccessedThroughProperty("CHPAB")]
	private CheckBox _CHPAB;

	[AccessedThroughProperty("CHVih1")]
	private CheckBox _CHVih1;

	[AccessedThroughProperty("CHVih2")]
	private CheckBox _CHVih2;

	[AccessedThroughProperty("CHMes")]
	private CheckBox _CHMes;

	[AccessedThroughProperty("RBGSemanal")]
	private RadioButton _RBGSemanal;

	[AccessedThroughProperty("RBSemanal")]
	private RadioButton _RBSemanal;

	[AccessedThroughProperty("CHCW")]
	private CheckBox _CHCW;

	[AccessedThroughProperty("CHON")]
	private CheckBox _CHON;

	[AccessedThroughProperty("CHValorSep")]
	private CheckBox _CHValorSep;

	[AccessedThroughProperty("CHValorDual")]
	private CheckBox _CHValorDual;

	[AccessedThroughProperty("CHEr")]
	private CheckBox _CHEr;

	[AccessedThroughProperty("CHUltV")]
	private CheckBox _CHUltV;

	[AccessedThroughProperty("CHUltIE")]
	private CheckBox _CHUltIE;

	[AccessedThroughProperty("TBFechaT")]
	private TextBox _TBFechaT;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("BLimpiar")]
	private Button _BLimpiar;

	[AccessedThroughProperty("CHN")]
	private CheckBox _CHN;

	[AccessedThroughProperty("CHCriticos")]
	private CheckBox _CHCriticos;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("CHVih3")]
	private CheckBox _CHVih3;

	[AccessedThroughProperty("TBDestino")]
	private TextBox _TBDestino;

	[AccessedThroughProperty("CHDual")]
	private CheckBox _CHDual;

	[AccessedThroughProperty("CHAparte")]
	private CheckBox _CHAparte;

	[AccessedThroughProperty("CHPendientes")]
	private CheckBox _CHPendientes;

	[AccessedThroughProperty("CHPrimeraP")]
	private CheckBox _CHPrimeraP;

	[AccessedThroughProperty("TabControl2")]
	private TabControl _TabControl2;

	[AccessedThroughProperty("TabPage5")]
	private TabPage _TabPage5;

	[AccessedThroughProperty("TabPage6")]
	private TabPage _TabPage6;

	[AccessedThroughProperty("RBEU")]
	private RadioButton _RBEU;

	[AccessedThroughProperty("RBEO")]
	private RadioButton _RBEO;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("RBED")]
	private RadioButton _RBED;

	[AccessedThroughProperty("CHRecepcion")]
	private CheckBox _CHRecepcion;

	[AccessedThroughProperty("CHResIguales")]
	private CheckBox _CHResIguales;

	[AccessedThroughProperty("CHEliDef")]
	private CheckBox _CHEliDef;

	[AccessedThroughProperty("BMantener")]
	private Button _BMantener;

	[AccessedThroughProperty("CHDualNyA")]
	private CheckBox _CHDualNyA;

	[AccessedThroughProperty("BMantenerW")]
	private Button _BMantenerW;

	[AccessedThroughProperty("CHPre")]
	private CheckBox _CHPre;

	private string servidorlab;

	private string version;

	private string perfil;

	private string ruta;

	private string archivo;

	private string usuario;

	private bool existe;

	private bool nuevo;

	private bool modored;

	private bool admin;

	private bool soporte;

	private bool modificandoDAP;

	private bool modificandoDAO;

	private string[] elemento;

	private string[] mes;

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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual TextBox TBCliente
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCliente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCliente = value;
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

	internal virtual Button BCrearS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearS != null)
			{
				_BCrearS.Click -= BCrearS_Click;
			}
			_BCrearS = value;
			if (_BCrearS != null)
			{
				_BCrearS.Click += BCrearS_Click;
			}
		}
	}

	internal virtual Button BAnular
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAnular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAnular != null)
			{
				_BAnular.Click -= BActivar_Click;
			}
			_BAnular = value;
			if (_BAnular != null)
			{
				_BAnular.Click += BActivar_Click;
			}
		}
	}

	internal virtual Label LEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstado = value;
		}
	}

	internal virtual Label LEstaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstaciones = value;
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

	internal virtual Button BModificarDAP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarDAP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarDAP != null)
			{
				_BModificarDAP.Click -= BModificarDAP_Click;
			}
			_BModificarDAP = value;
			if (_BModificarDAP != null)
			{
				_BModificarDAP.Click += BModificarDAP_Click;
			}
		}
	}

	internal virtual Button BCancelarDAP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarDAP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarDAP != null)
			{
				_BCancelarDAP.Click -= BCancelarDAP_Click;
			}
			_BCancelarDAP = value;
			if (_BCancelarDAP != null)
			{
				_BCancelarDAP.Click += BCancelarDAP_Click;
			}
		}
	}

	internal virtual Button BAceptarDAP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarDAP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarDAP != null)
			{
				_BAceptarDAP.Click -= BAceptarDAP_Click;
			}
			_BAceptarDAP = value;
			if (_BAceptarDAP != null)
			{
				_BAceptarDAP.Click += BAceptarDAP_Click;
			}
		}
	}

	internal virtual DataGridView DGVPaciente
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPaciente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPaciente != null)
			{
				_DGVPaciente.CellContentClick -= DGVPaciente_CellContentClick;
				_DGVPaciente.CellBeginEdit -= DGVPaciente_CellBeginEdit;
			}
			_DGVPaciente = value;
			if (_DGVPaciente != null)
			{
				_DGVPaciente.CellContentClick += DGVPaciente_CellContentClick;
				_DGVPaciente.CellBeginEdit += DGVPaciente_CellBeginEdit;
			}
		}
	}

	internal virtual DataGridView DGVOrden
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVOrden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVOrden != null)
			{
				_DGVOrden.CellContentClick -= DGVOrden_CellContentClick;
				_DGVOrden.CellEndEdit -= DGVOrden_CellEndEdit;
				_DGVOrden.CellBeginEdit -= DGVOrden_CellBeginEdit;
			}
			_DGVOrden = value;
			if (_DGVOrden != null)
			{
				_DGVOrden.CellContentClick += DGVOrden_CellContentClick;
				_DGVOrden.CellEndEdit += DGVOrden_CellEndEdit;
				_DGVOrden.CellBeginEdit += DGVOrden_CellBeginEdit;
			}
		}
	}

	internal virtual Button BModificarDAO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarDAO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarDAO != null)
			{
				_BModificarDAO.Click -= BModificarDAO_Click;
			}
			_BModificarDAO = value;
			if (_BModificarDAO != null)
			{
				_BModificarDAO.Click += BModificarDAO_Click;
			}
		}
	}

	internal virtual Button BCancelarDAO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarDAO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarDAO != null)
			{
				_BCancelarDAO.Click -= BCancelarDAO_Click;
			}
			_BCancelarDAO = value;
			if (_BCancelarDAO != null)
			{
				_BCancelarDAO.Click += BCancelarDAO_Click;
			}
		}
	}

	internal virtual Button BAceptarDAO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarDAO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarDAO != null)
			{
				_BAceptarDAO.Click -= BAceptarDAO_Click;
			}
			_BAceptarDAO = value;
			if (_BAceptarDAO != null)
			{
				_BAceptarDAO.Click += BAceptarDAO_Click;
			}
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual Button BCancelarN
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarN != null)
			{
				_BCancelarN.Click -= BCancelarN_Click;
			}
			_BCancelarN = value;
			if (_BCancelarN != null)
			{
				_BCancelarN.Click += BCancelarN_Click;
			}
		}
	}

	internal virtual Button BModificarN
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarN != null)
			{
				_BModificarN.Click -= BModificarN_Click;
			}
			_BModificarN = value;
			if (_BModificarN != null)
			{
				_BModificarN.Click += BModificarN_Click;
			}
		}
	}

	internal virtual Button BAceptarN
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarN != null)
			{
				_BAceptarN.Click -= BAceptarN_Click;
			}
			_BAceptarN = value;
			if (_BAceptarN != null)
			{
				_BAceptarN.Click += BAceptarN_Click;
			}
		}
	}

	internal virtual CheckBox CHDigito
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDigito;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDigito = value;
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

	internal virtual Button BCeder
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCeder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCeder != null)
			{
				_BCeder.Click -= BCeder_Click;
			}
			_BCeder = value;
			if (_BCeder != null)
			{
				_BCeder.Click += BCeder_Click;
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

	internal virtual GroupBox GBOrden
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBOrden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBOrden = value;
		}
	}

	internal virtual RadioButton RBGUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGUnico = value;
		}
	}

	internal virtual RadioButton RBGAnual
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGAnual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGAnual = value;
		}
	}

	internal virtual RadioButton RBGMensual
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGMensual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGMensual = value;
		}
	}

	internal virtual RadioButton RBUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBUnico = value;
		}
	}

	internal virtual RadioButton RBGDiario
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGDiario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGDiario = value;
		}
	}

	internal virtual RadioButton RBAnual
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAnual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAnual = value;
		}
	}

	internal virtual RadioButton RBMensual
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBMensual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBMensual = value;
		}
	}

	internal virtual RadioButton RBDiario
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBDiario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBDiario = value;
		}
	}

	internal virtual GroupBox GBNumeracion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBNumeracion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBNumeracion = value;
		}
	}

	internal virtual RadioButton RBMan
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBMan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBMan = value;
		}
	}

	internal virtual RadioButton RBAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAuto = value;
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

	internal virtual DataGridView DGVCorrelativos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCorrelativos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVCorrelativos != null)
			{
				_DGVCorrelativos.CellBeginEdit -= DGVCorrelativos_CellBeginEdit;
			}
			_DGVCorrelativos = value;
			if (_DGVCorrelativos != null)
			{
				_DGVCorrelativos.CellBeginEdit += DGVCorrelativos_CellBeginEdit;
			}
		}
	}

	internal virtual TextBox TBIdWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdWeb = value;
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

	internal virtual DataGridView DGVPeriodosM
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPeriodosM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPeriodosM != null)
			{
				_DGVPeriodosM.CellContentClick -= DGVPeriodos_CellContentClick;
			}
			_DGVPeriodosM = value;
			if (_DGVPeriodosM != null)
			{
				_DGVPeriodosM.CellContentClick += DGVPeriodos_CellContentClick;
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

	internal virtual Button BReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _BReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BReset != null)
			{
				_BReset.Click -= BReset_Click;
			}
			_BReset = value;
			if (_BReset != null)
			{
				_BReset.Click += BReset_Click;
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

	internal virtual DataGridView DGVEstaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEstaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEstaciones != null)
			{
				_DGVEstaciones.CellContentClick -= DGVEstaciones_CellContentClick;
				_DGVEstaciones.CellBeginEdit -= DGVEstaciones_CellBeginEdit;
			}
			_DGVEstaciones = value;
			if (_DGVEstaciones != null)
			{
				_DGVEstaciones.CellContentClick += DGVEstaciones_CellContentClick;
				_DGVEstaciones.CellBeginEdit += DGVEstaciones_CellBeginEdit;
			}
		}
	}

	internal virtual Button BModificarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarC != null)
			{
				_BModificarC.Click -= BModificarC_Click;
			}
			_BModificarC = value;
			if (_BModificarC != null)
			{
				_BModificarC.Click += BModificarC_Click;
			}
		}
	}

	internal virtual Button BCancelarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarC != null)
			{
				_BCancelarC.Click -= BCancelarC_Click;
			}
			_BCancelarC = value;
			if (_BCancelarC != null)
			{
				_BCancelarC.Click += BCancelarC_Click;
			}
		}
	}

	internal virtual Button BAceptarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarC != null)
			{
				_BAceptarC.Click -= BAceptarC_Click;
			}
			_BAceptarC = value;
			if (_BAceptarC != null)
			{
				_BAceptarC.Click += BAceptarC_Click;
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

	internal virtual CheckBox CHPagoDir
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPagoDir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPagoDir = value;
		}
	}

	internal virtual CheckBox CHValor
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHValor != null)
			{
				_CHValor.CheckedChanged -= CHValor_CheckedChanged;
			}
			_CHValor = value;
			if (_CHValor != null)
			{
				_CHValor.CheckedChanged += CHValor_CheckedChanged;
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

	internal virtual CheckBox CHRev
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRev;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRev = value;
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

	internal virtual CheckBox CHCtaCte
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCtaCte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCtaCte != null)
			{
				_CHCtaCte.CheckedChanged -= CHCtaCte_CheckedChanged;
			}
			_CHCtaCte = value;
			if (_CHCtaCte != null)
			{
				_CHCtaCte.CheckedChanged += CHCtaCte_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHIniciales
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHIniciales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHIniciales = value;
		}
	}

	internal virtual Button BModificarW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarW != null)
			{
				_BModificarW.Click -= BModificarW_Click;
			}
			_BModificarW = value;
			if (_BModificarW != null)
			{
				_BModificarW.Click += BModificarW_Click;
			}
		}
	}

	internal virtual Button BCancelarW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarW != null)
			{
				_BCancelarW.Click -= BCancelarW_Click;
			}
			_BCancelarW = value;
			if (_BCancelarW != null)
			{
				_BCancelarW.Click += BCancelarW_Click;
			}
		}
	}

	internal virtual Button BAceptarW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarW != null)
			{
				_BAceptarW.Click -= BAceptarW_Click;
			}
			_BAceptarW = value;
			if (_BAceptarW != null)
			{
				_BAceptarW.Click += BAceptarW_Click;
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

	internal virtual Panel Panel8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel8 = value;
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

	internal virtual TextBox TBInicial
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInicial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInicial = value;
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

	internal virtual CheckBox CHPacMay
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPacMay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPacMay = value;
		}
	}

	internal virtual CheckBox CHDiv
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDiv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHDiv != null)
			{
				_CHDiv.CheckedChanged -= CHDiv_CheckedChanged;
			}
			_CHDiv = value;
			if (_CHDiv != null)
			{
				_CHDiv.CheckedChanged += CHDiv_CheckedChanged;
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

	internal virtual TextBox TBIdRed
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdRed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdRed = value;
		}
	}

	internal virtual CheckBox CHNoPag
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoPag;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHNoPag = value;
		}
	}

	internal virtual CheckBox CHActiva
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHActiva;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHActiva = value;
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

	internal virtual ComboBox CBBloqueo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBBloqueo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBBloqueo = value;
		}
	}

	internal virtual CheckBox CHDesMod
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDesMod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHDesMod != null)
			{
				_CHDesMod.CheckedChanged -= CHDesMod_CheckedChanged;
			}
			_CHDesMod = value;
			if (_CHDesMod != null)
			{
				_CHDesMod.CheckedChanged += CHDesMod_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHSinExa
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSinExa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSinExa = value;
		}
	}

	internal virtual Button BConfigurarW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfigurarW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfigurarW != null)
			{
				_BConfigurarW.Click -= BConfigurar_Click;
			}
			_BConfigurarW = value;
			if (_BConfigurarW != null)
			{
				_BConfigurarW.Click += BConfigurar_Click;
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

	internal virtual TextBox TBCritS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCritS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCritS = value;
		}
	}

	internal virtual TextBox TBCritI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCritI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCritI = value;
		}
	}

	internal virtual TextBox TBAlterS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlterS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAlterS = value;
		}
	}

	internal virtual TextBox TBAlterI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlterI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAlterI = value;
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

	internal virtual ComboBox CBPos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPos = value;
		}
	}

	internal virtual CheckBox CHTxtAcum
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHTxtAcum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHTxtAcum = value;
		}
	}

	internal virtual TextBox TBFechaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFechaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFechaI = value;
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

	internal virtual Button BModificarF
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarF != null)
			{
				_BModificarF.Click -= BModificarF_Click;
			}
			_BModificarF = value;
			if (_BModificarF != null)
			{
				_BModificarF.Click += BModificarF_Click;
			}
		}
	}

	internal virtual Button BCancelarF
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarF != null)
			{
				_BCancelarF.Click -= BCancelarF_Click;
			}
			_BCancelarF = value;
			if (_BCancelarF != null)
			{
				_BCancelarF.Click += BCancelarF_Click;
			}
		}
	}

	internal virtual Button BAceptarF
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarF != null)
			{
				_BAceptarF.Click -= BAceptarF_Click;
			}
			_BAceptarF = value;
			if (_BAceptarF != null)
			{
				_BAceptarF.Click += BAceptarF_Click;
			}
		}
	}

	internal virtual Panel PInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _PInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PInicio = value;
		}
	}

	internal virtual CheckBox CHIdAlt
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHIdAlt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHIdAlt != null)
			{
				_CHIdAlt.CheckedChanged -= CHIdAlt_CheckedChanged;
			}
			_CHIdAlt = value;
			if (_CHIdAlt != null)
			{
				_CHIdAlt.CheckedChanged += CHIdAlt_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHInval
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHInval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHInval = value;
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

	internal virtual ComboBox CBInteg
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBInteg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBInteg = value;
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

	internal virtual Button BConfigurarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfigurarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfigurarE != null)
			{
				_BConfigurarE.Click -= BConfigurarE_Click;
			}
			_BConfigurarE = value;
			if (_BConfigurarE != null)
			{
				_BConfigurarE.Click += BConfigurarE_Click;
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

	internal virtual Button BSoportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSoportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSoportar != null)
			{
				_BSoportar.Click -= BSoportar_Click;
			}
			_BSoportar = value;
			if (_BSoportar != null)
			{
				_BSoportar.Click += BSoportar_Click;
			}
		}
	}

	internal virtual Button BCambiarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE != null)
			{
				_BCambiarE.Click -= BCambiarE_Click;
			}
			_BCambiarE = value;
			if (_BCambiarE != null)
			{
				_BCambiarE.Click += BCambiarE_Click;
			}
		}
	}

	internal virtual DataGridView DGVEspecificos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEspecificos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEspecificos != null)
			{
				_DGVEspecificos.CellBeginEdit -= DGVEspecificos_CellBeginEdit;
			}
			_DGVEspecificos = value;
			if (_DGVEspecificos != null)
			{
				_DGVEspecificos.CellBeginEdit += DGVEspecificos_CellBeginEdit;
			}
		}
	}

	internal virtual CheckBox CHCentral
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHCentral = value;
		}
	}

	internal virtual CheckBox CHExtendido
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHExtendido;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHExtendido = value;
		}
	}

	internal virtual TabControl TCPeriodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TCPeriodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TCPeriodos != null)
			{
				_TCPeriodos.Selected -= TabControl1_Selected;
			}
			_TCPeriodos = value;
			if (_TCPeriodos != null)
			{
				_TCPeriodos.Selected += TabControl1_Selected;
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

	internal virtual DataGridView DGVPeriodosA
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPeriodosA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVPeriodosA = value;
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

	internal virtual Label LTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTab = value;
		}
	}

	internal virtual Button BFechaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFechaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFechaI != null)
			{
				_BFechaI.Click -= BFechaI_Click;
			}
			_BFechaI = value;
			if (_BFechaI != null)
			{
				_BFechaI.Click += BFechaI_Click;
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

	internal virtual TextBox TBSep
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSep = value;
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

	internal virtual CheckBox CHOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHOS != null)
			{
				_CHOS.CheckedChanged -= CHOS_CheckedChanged;
			}
			_CHOS = value;
			if (_CHOS != null)
			{
				_CHOS.CheckedChanged += CHOS_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHOC != null)
			{
				_CHOC.CheckedChanged -= CHOC_CheckedChanged;
			}
			_CHOC = value;
			if (_CHOC != null)
			{
				_CHOC.CheckedChanged += CHOC_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHOR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHOR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHOR != null)
			{
				_CHOR.CheckedChanged -= CHOR_CheckedChanged;
			}
			_CHOR = value;
			if (_CHOR != null)
			{
				_CHOR.CheckedChanged += CHOR_CheckedChanged;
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

	internal virtual CheckBox CHMul
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHMul;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHMul = value;
		}
	}

	internal virtual CheckBox CHConBd
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHConBd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHConBd = value;
		}
	}

	internal virtual CheckBox CHDesPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDesPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHDesPre != null)
			{
				_CHDesPre.CheckedChanged -= CHDesPre_CheckedChanged;
			}
			_CHDesPre = value;
			if (_CHDesPre != null)
			{
				_CHDesPre.CheckedChanged += CHDesPre_CheckedChanged;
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

	internal virtual CheckBox CHSelCod
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSelCod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSelCod = value;
		}
	}

	internal virtual Button BCrearP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearP != null)
			{
				_BCrearP.Click -= BCrearP_Click;
			}
			_BCrearP = value;
			if (_BCrearP != null)
			{
				_BCrearP.Click += BCrearP_Click;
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

	internal virtual CheckBox CHDigitado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDigitado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDigitado = value;
		}
	}

	internal virtual CheckBox CHDualP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDualP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDualP = value;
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

	internal virtual CheckBox CHPAB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPAB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPAB = value;
		}
	}

	internal virtual CheckBox CHVih1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVih1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHVih1 = value;
		}
	}

	internal virtual CheckBox CHVih2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVih2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHVih2 = value;
		}
	}

	internal virtual CheckBox CHMes
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHMes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHMes != null)
			{
				_CHMes.CheckedChanged -= CHMes_CheckedChanged;
			}
			_CHMes = value;
			if (_CHMes != null)
			{
				_CHMes.CheckedChanged += CHMes_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBGSemanal
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGSemanal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGSemanal = value;
		}
	}

	internal virtual RadioButton RBSemanal
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSemanal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSemanal = value;
		}
	}

	internal virtual CheckBox CHCW
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHCW = value;
		}
	}

	internal virtual CheckBox CHON
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHON;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHON != null)
			{
				_CHON.CheckedChanged -= CHON_CheckedChanged;
			}
			_CHON = value;
			if (_CHON != null)
			{
				_CHON.CheckedChanged += CHON_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHValorSep
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValorSep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHValorSep != null)
			{
				_CHValorSep.CheckedChanged -= CHValorSep_CheckedChanged;
			}
			_CHValorSep = value;
			if (_CHValorSep != null)
			{
				_CHValorSep.CheckedChanged += CHValorSep_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHValorDual
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValorDual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHValorDual != null)
			{
				_CHValorDual.CheckedChanged -= CHValorDual_CheckedChanged;
			}
			_CHValorDual = value;
			if (_CHValorDual != null)
			{
				_CHValorDual.CheckedChanged += CHValorDual_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHEr
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHEr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHEr = value;
		}
	}

	internal virtual CheckBox CHUltV
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUltV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHUltV = value;
		}
	}

	internal virtual CheckBox CHUltIE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUltIE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHUltIE = value;
		}
	}

	internal virtual TextBox TBFechaT
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFechaT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFechaT = value;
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

	internal virtual Button BLimpiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiar != null)
			{
				_BLimpiar.Click -= BLimpiar_Click;
			}
			_BLimpiar = value;
			if (_BLimpiar != null)
			{
				_BLimpiar.Click += BLimpiar_Click;
			}
		}
	}

	internal virtual CheckBox CHN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHN = value;
		}
	}

	internal virtual CheckBox CHCriticos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCriticos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHCriticos = value;
		}
	}

	internal virtual TextBox TBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBId = value;
		}
	}

	internal virtual CheckBox CHVih3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVih3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHVih3 = value;
		}
	}

	internal virtual TextBox TBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDestino = value;
		}
	}

	internal virtual CheckBox CHDual
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDual = value;
		}
	}

	internal virtual CheckBox CHAparte
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAparte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAparte = value;
		}
	}

	internal virtual CheckBox CHPendientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPendientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPendientes = value;
		}
	}

	internal virtual CheckBox CHPrimeraP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPrimeraP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPrimeraP = value;
		}
	}

	internal virtual TabControl TabControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl2 = value;
		}
	}

	internal virtual TabPage TabPage5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage5 = value;
		}
	}

	internal virtual TabPage TabPage6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage6 = value;
		}
	}

	internal virtual RadioButton RBEU
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEU = value;
		}
	}

	internal virtual RadioButton RBEO
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEO = value;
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

	internal virtual RadioButton RBED
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBED;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBED = value;
		}
	}

	internal virtual CheckBox CHRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecepcion = value;
		}
	}

	internal virtual CheckBox CHResIguales
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHResIguales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHResIguales = value;
		}
	}

	internal virtual CheckBox CHEliDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHEliDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHEliDef = value;
		}
	}

	internal virtual Button BMantener
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMantener;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMantener != null)
			{
				_BMantener.Click -= BMantener_Click;
			}
			_BMantener = value;
			if (_BMantener != null)
			{
				_BMantener.Click += BMantener_Click;
			}
		}
	}

	internal virtual CheckBox CHDualNyA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDualNyA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDualNyA = value;
		}
	}

	internal virtual Button BMantenerW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMantenerW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMantenerW != null)
			{
				_BMantenerW.Click -= BMantenerW_Click;
			}
			_BMantenerW = value;
			if (_BMantenerW != null)
			{
				_BMantenerW.Click += BMantenerW_Click;
			}
		}
	}

	internal virtual CheckBox CHPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPre = value;
		}
	}

	public Menu51_ParametrizacionSistema()
	{
		FormClosing += Me_FormClosing;
		Load += ConfiguracionLocal_Load;
		Activated += ParamSistema_Activated;
		__ENCList.Add(new WeakReference(this));
		existe = false;
		nuevo = false;
		modored = true;
		elemento = new string[11];
		mes = new string[13];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu51_ParametrizacionSistema));
		this.Label20 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this._BCrearP = new System.Windows.Forms.Button();
		this._BCrearP.Click += new System.EventHandler(this.BCrearP_Click);
		this.LTab = new System.Windows.Forms.Label();
		this._TCPeriodos = new System.Windows.Forms.TabControl();
		this._TCPeriodos.Selected += new System.Windows.Forms.TabControlEventHandler(this.TabControl1_Selected);
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this._DGVPeriodosM = new System.Windows.Forms.DataGridView();
		this._DGVPeriodosM.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPeriodos_CellContentClick);
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.DGVPeriodosA = new System.Windows.Forms.DataGridView();
		this._BCrearS = new System.Windows.Forms.Button();
		this._BCrearS.Click += new System.EventHandler(this.BCrearS_Click);
		this._BReset = new System.Windows.Forms.Button();
		this._BReset.Click += new System.EventHandler(this.BReset_Click);
		this._BModificarDAO = new System.Windows.Forms.Button();
		this._BModificarDAO.Click += new System.EventHandler(this.BModificarDAO_Click);
		this._BCancelarDAO = new System.Windows.Forms.Button();
		this._BCancelarDAO.Click += new System.EventHandler(this.BCancelarDAO_Click);
		this._BAceptarDAO = new System.Windows.Forms.Button();
		this._BAceptarDAO.Click += new System.EventHandler(this.BAceptarDAO_Click);
		this._DGVOrden = new System.Windows.Forms.DataGridView();
		this._DGVOrden.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVOrden_CellContentClick);
		this._DGVOrden.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVOrden_CellEndEdit);
		this._DGVOrden.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVOrden_CellBeginEdit);
		this._BModificarDAP = new System.Windows.Forms.Button();
		this._BModificarDAP.Click += new System.EventHandler(this.BModificarDAP_Click);
		this._BCancelarDAP = new System.Windows.Forms.Button();
		this._BCancelarDAP.Click += new System.EventHandler(this.BCancelarDAP_Click);
		this._BAceptarDAP = new System.Windows.Forms.Button();
		this._BAceptarDAP.Click += new System.EventHandler(this.BAceptarDAP_Click);
		this._DGVPaciente = new System.Windows.Forms.DataGridView();
		this._DGVPaciente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPaciente_CellContentClick);
		this._DGVPaciente.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVPaciente_CellBeginEdit);
		this.Label5 = new System.Windows.Forms.Label();
		this.Panel5 = new System.Windows.Forms.Panel();
		this._BCeder = new System.Windows.Forms.Button();
		this._BCeder.Click += new System.EventHandler(this.BCeder_Click);
		this.LEstado = new System.Windows.Forms.Label();
		this._BAnular = new System.Windows.Forms.Button();
		this._BAnular.Click += new System.EventHandler(this.BActivar_Click);
		this.Label6 = new System.Windows.Forms.Label();
		this.TBCliente = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
		this.CHDigito = new System.Windows.Forms.CheckBox();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.CBBloqueo = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBInicial = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.GBNumeracion = new System.Windows.Forms.GroupBox();
		this.RBMan = new System.Windows.Forms.RadioButton();
		this.RBAuto = new System.Windows.Forms.RadioButton();
		this.GBOrden = new System.Windows.Forms.GroupBox();
		this.RBGSemanal = new System.Windows.Forms.RadioButton();
		this.RBSemanal = new System.Windows.Forms.RadioButton();
		this.RBGUnico = new System.Windows.Forms.RadioButton();
		this.RBGAnual = new System.Windows.Forms.RadioButton();
		this.RBGMensual = new System.Windows.Forms.RadioButton();
		this.RBUnico = new System.Windows.Forms.RadioButton();
		this.RBGDiario = new System.Windows.Forms.RadioButton();
		this.RBAnual = new System.Windows.Forms.RadioButton();
		this.RBMensual = new System.Windows.Forms.RadioButton();
		this.RBDiario = new System.Windows.Forms.RadioButton();
		this._BCancelarN = new System.Windows.Forms.Button();
		this._BCancelarN.Click += new System.EventHandler(this.BCancelarN_Click);
		this._BModificarN = new System.Windows.Forms.Button();
		this._BModificarN.Click += new System.EventHandler(this.BModificarN_Click);
		this._BAceptarN = new System.Windows.Forms.Button();
		this._BAceptarN.Click += new System.EventHandler(this.BAceptarN_Click);
		this.CHN = new System.Windows.Forms.CheckBox();
		this.LEstaciones = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this._BModificarC = new System.Windows.Forms.Button();
		this._BModificarC.Click += new System.EventHandler(this.BModificarC_Click);
		this._BCancelarC = new System.Windows.Forms.Button();
		this._BCancelarC.Click += new System.EventHandler(this.BCancelarC_Click);
		this._BAceptarC = new System.Windows.Forms.Button();
		this._BAceptarC.Click += new System.EventHandler(this.BAceptarC_Click);
		this._DGVCorrelativos = new System.Windows.Forms.DataGridView();
		this._DGVCorrelativos.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVCorrelativos_CellBeginEdit);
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
		this.Panel6 = new System.Windows.Forms.Panel();
		this._DGVEspecificos = new System.Windows.Forms.DataGridView();
		this._DGVEspecificos.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVEspecificos_CellBeginEdit);
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.CHDualNyA = new System.Windows.Forms.CheckBox();
		this.CHEliDef = new System.Windows.Forms.CheckBox();
		this.CHResIguales = new System.Windows.Forms.CheckBox();
		this.CHRecepcion = new System.Windows.Forms.CheckBox();
		this.CHPrimeraP = new System.Windows.Forms.CheckBox();
		this.CHAparte = new System.Windows.Forms.CheckBox();
		this.CHPendientes = new System.Windows.Forms.CheckBox();
		this.CHVih3 = new System.Windows.Forms.CheckBox();
		this.CHCriticos = new System.Windows.Forms.CheckBox();
		this.CHEr = new System.Windows.Forms.CheckBox();
		this.CHUltIE = new System.Windows.Forms.CheckBox();
		this.CHUltV = new System.Windows.Forms.CheckBox();
		this._CHValorDual = new System.Windows.Forms.CheckBox();
		this._CHValorDual.CheckedChanged += new System.EventHandler(this.CHValorDual_CheckedChanged);
		this._CHValorSep = new System.Windows.Forms.CheckBox();
		this._CHValorSep.CheckedChanged += new System.EventHandler(this.CHValorSep_CheckedChanged);
		this._CHMes = new System.Windows.Forms.CheckBox();
		this._CHMes.CheckedChanged += new System.EventHandler(this.CHMes_CheckedChanged);
		this.CHVih2 = new System.Windows.Forms.CheckBox();
		this.CHVih1 = new System.Windows.Forms.CheckBox();
		this.CHPAB = new System.Windows.Forms.CheckBox();
		this.CHDualP = new System.Windows.Forms.CheckBox();
		this.CHDigitado = new System.Windows.Forms.CheckBox();
		this.CHSelCod = new System.Windows.Forms.CheckBox();
		this._CHDesPre = new System.Windows.Forms.CheckBox();
		this._CHDesPre.CheckedChanged += new System.EventHandler(this.CHDesPre_CheckedChanged);
		this._CHDiv = new System.Windows.Forms.CheckBox();
		this._CHDiv.CheckedChanged += new System.EventHandler(this.CHDiv_CheckedChanged);
		this.CHExtendido = new System.Windows.Forms.CheckBox();
		this.CHCentral = new System.Windows.Forms.CheckBox();
		this.CHAuto = new System.Windows.Forms.CheckBox();
		this.CHInval = new System.Windows.Forms.CheckBox();
		this._CHIdAlt = new System.Windows.Forms.CheckBox();
		this._CHIdAlt.CheckedChanged += new System.EventHandler(this.CHIdAlt_CheckedChanged);
		this.CHTxtAcum = new System.Windows.Forms.CheckBox();
		this.CHNoPag = new System.Windows.Forms.CheckBox();
		this.CHSinExa = new System.Windows.Forms.CheckBox();
		this._CHValor = new System.Windows.Forms.CheckBox();
		this._CHValor.CheckedChanged += new System.EventHandler(this.CHValor_CheckedChanged);
		this.CHPagoDir = new System.Windows.Forms.CheckBox();
		this._CHDesMod = new System.Windows.Forms.CheckBox();
		this._CHDesMod.CheckedChanged += new System.EventHandler(this.CHDesMod_CheckedChanged);
		this.CHPacMay = new System.Windows.Forms.CheckBox();
		this._CHCtaCte = new System.Windows.Forms.CheckBox();
		this._CHCtaCte.CheckedChanged += new System.EventHandler(this.CHCtaCte_CheckedChanged);
		this.CHIniciales = new System.Windows.Forms.CheckBox();
		this.CHRev = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this._CHON = new System.Windows.Forms.CheckBox();
		this._CHON.CheckedChanged += new System.EventHandler(this.CHON_CheckedChanged);
		this._CHOR = new System.Windows.Forms.CheckBox();
		this._CHOR.CheckedChanged += new System.EventHandler(this.CHOR_CheckedChanged);
		this._CHOS = new System.Windows.Forms.CheckBox();
		this._CHOS.CheckedChanged += new System.EventHandler(this.CHOS_CheckedChanged);
		this._CHOC = new System.Windows.Forms.CheckBox();
		this._CHOC.CheckedChanged += new System.EventHandler(this.CHOC_CheckedChanged);
		this.TabControl2 = new System.Windows.Forms.TabControl();
		this.TabPage5 = new System.Windows.Forms.TabPage();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBSep = new System.Windows.Forms.TextBox();
		this.TBAlterI = new System.Windows.Forms.TextBox();
		this.CBPos = new System.Windows.Forms.ComboBox();
		this.TBAlterS = new System.Windows.Forms.TextBox();
		this.TBCritS = new System.Windows.Forms.TextBox();
		this.TBCritI = new System.Windows.Forms.TextBox();
		this.TabPage6 = new System.Windows.Forms.TabPage();
		this.Label4 = new System.Windows.Forms.Label();
		this.RBED = new System.Windows.Forms.RadioButton();
		this.RBEU = new System.Windows.Forms.RadioButton();
		this.RBEO = new System.Windows.Forms.RadioButton();
		this._BConfigurarW = new System.Windows.Forms.Button();
		this._BConfigurarW.Click += new System.EventHandler(this.BConfigurar_Click);
		this.CHActiva = new System.Windows.Forms.CheckBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBIdRed = new System.Windows.Forms.TextBox();
		this._BModificarW = new System.Windows.Forms.Button();
		this._BModificarW.Click += new System.EventHandler(this.BModificarW_Click);
		this._BCancelarW = new System.Windows.Forms.Button();
		this._BCancelarW.Click += new System.EventHandler(this.BCancelarW_Click);
		this._BAceptarW = new System.Windows.Forms.Button();
		this._BAceptarW.Click += new System.EventHandler(this.BAceptarW_Click);
		this.Label9 = new System.Windows.Forms.Label();
		this.TBIdWeb = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel9 = new System.Windows.Forms.Panel();
		this._BListar = new System.Windows.Forms.Button();
		this._BListar.Click += new System.EventHandler(this.BListar_Click);
		this._BCambiarE = new System.Windows.Forms.Button();
		this._BCambiarE.Click += new System.EventHandler(this.BCambiarE_Click);
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this._BConfigurarE = new System.Windows.Forms.Button();
		this._BConfigurarE.Click += new System.EventHandler(this.BConfigurarE_Click);
		this._DGVEstaciones = new System.Windows.Forms.DataGridView();
		this._DGVEstaciones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVEstaciones_CellContentClick);
		this._DGVEstaciones.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVEstaciones_CellBeginEdit);
		this.Label8 = new System.Windows.Forms.Label();
		this.Panel8 = new System.Windows.Forms.Panel();
		this._BMantenerW = new System.Windows.Forms.Button();
		this._BMantenerW.Click += new System.EventHandler(this.BMantenerW_Click);
		this.CHDual = new System.Windows.Forms.CheckBox();
		this.TBDestino = new System.Windows.Forms.TextBox();
		this.TBId = new System.Windows.Forms.TextBox();
		this.CHCW = new System.Windows.Forms.CheckBox();
		this.CHConBd = new System.Windows.Forms.CheckBox();
		this.CHMul = new System.Windows.Forms.CheckBox();
		this.CBInteg = new System.Windows.Forms.ComboBox();
		this.Label18 = new System.Windows.Forms.Label();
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
		this.TBFechaI = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this._BModificarF = new System.Windows.Forms.Button();
		this._BModificarF.Click += new System.EventHandler(this.BModificarF_Click);
		this._BCancelarF = new System.Windows.Forms.Button();
		this._BCancelarF.Click += new System.EventHandler(this.BCancelarF_Click);
		this._BAceptarF = new System.Windows.Forms.Button();
		this._BAceptarF.Click += new System.EventHandler(this.BAceptarF_Click);
		this.PInicio = new System.Windows.Forms.Panel();
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this._BLimpiar = new System.Windows.Forms.Button();
		this._BLimpiar.Click += new System.EventHandler(this.BLimpiar_Click);
		this.TBFechaT = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BFechaI = new System.Windows.Forms.Button();
		this._BFechaI.Click += new System.EventHandler(this.BFechaI_Click);
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this.Label17 = new System.Windows.Forms.Label();
		this._BSoportar = new System.Windows.Forms.Button();
		this._BSoportar.Click += new System.EventHandler(this.BSoportar_Click);
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.TabPage4 = new System.Windows.Forms.TabPage();
		this._BMantener = new System.Windows.Forms.Button();
		this._BMantener.Click += new System.EventHandler(this.BMantener_Click);
		this.CHPre = new System.Windows.Forms.CheckBox();
		this.Panel3.SuspendLayout();
		this._TCPeriodos.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPeriodosM).BeginInit();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVPeriodosA).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVOrden).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPaciente).BeginInit();
		this.Panel5.SuspendLayout();
		this.Panel7.SuspendLayout();
		this.GBNumeracion.SuspendLayout();
		this.GBOrden.SuspendLayout();
		this.Panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVCorrelativos).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.Panel6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEspecificos).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.TabControl2.SuspendLayout();
		this.TabPage5.SuspendLayout();
		this.TabPage6.SuspendLayout();
		this.Panel9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEstaciones).BeginInit();
		this.Panel8.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.PInicio.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.TabPage4.SuspendLayout();
		this.SuspendLayout();
		this.Label20.AutoSize = true;
		this.Label20.BackColor = System.Drawing.Color.Transparent;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label20;
		System.Drawing.Point location = new System.Drawing.Point(348, 112);
		label.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label2 = this.Label20;
		System.Drawing.Size size = new System.Drawing.Size(64, 13);
		label2.Size = size;
		this.Label20.TabIndex = 37;
		this.Label20.Text = "Periodos";
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this._BCrearP);
		this.Panel3.Controls.Add(this.LTab);
		this.Panel3.Controls.Add(this._TCPeriodos);
		this.Panel3.Controls.Add(this._BCrearS);
		this.Panel3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(181, 120);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(244, 162);
		panel2.Size = size;
		this.Panel3.TabIndex = 40;
		System.Windows.Forms.Button bCrearP = this._BCrearP;
		location = new System.Drawing.Point(133, 132);
		bCrearP.Location = location;
		this._BCrearP.Name = "BCrearP";
		System.Windows.Forms.Button bCrearP2 = this._BCrearP;
		size = new System.Drawing.Size(82, 24);
		bCrearP2.Size = size;
		this._BCrearP.TabIndex = 46;
		this._BCrearP.Text = "Crear Per.";
		this._BCrearP.UseVisualStyleBackColor = true;
		this.LTab.AutoSize = true;
		System.Windows.Forms.Label lTab = this.LTab;
		location = new System.Drawing.Point(11, 137);
		lTab.Location = location;
		this.LTab.Name = "LTab";
		System.Windows.Forms.Label lTab2 = this.LTab;
		size = new System.Drawing.Size(16, 13);
		lTab2.Size = size;
		this.LTab.TabIndex = 45;
		this.LTab.Text = "M";
		this.LTab.Visible = false;
		this._TCPeriodos.Controls.Add(this.TabPage1);
		this._TCPeriodos.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tCPeriodos = this._TCPeriodos;
		location = new System.Drawing.Point(10, 8);
		tCPeriodos.Location = location;
		this._TCPeriodos.Name = "TCPeriodos";
		this._TCPeriodos.SelectedIndex = 0;
		System.Windows.Forms.TabControl tCPeriodos2 = this._TCPeriodos;
		size = new System.Drawing.Size(223, 121);
		tCPeriodos2.Size = size;
		this._TCPeriodos.TabIndex = 44;
		this.TabPage1.Controls.Add(this._DGVPeriodosM);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(215, 95);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Mensuales";
		this.TabPage1.UseVisualStyleBackColor = true;
		this._DGVPeriodosM.AllowUserToAddRows = false;
		this._DGVPeriodosM.AllowUserToDeleteRows = false;
		this._DGVPeriodosM.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPeriodosM.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPeriodosM = this._DGVPeriodosM;
		location = new System.Drawing.Point(14, 3);
		dGVPeriodosM.Location = location;
		this._DGVPeriodosM.Name = "DGVPeriodosM";
		this._DGVPeriodosM.ReadOnly = true;
		this._DGVPeriodosM.RowHeadersVisible = false;
		this._DGVPeriodosM.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPeriodosM.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPeriodosM2 = this._DGVPeriodosM;
		size = new System.Drawing.Size(186, 89);
		dGVPeriodosM2.Size = size;
		this._DGVPeriodosM.TabIndex = 43;
		this.TabPage2.Controls.Add(this.DGVPeriodosA);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(215, 95);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Anuales";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.DGVPeriodosA.AllowUserToAddRows = false;
		this.DGVPeriodosA.AllowUserToDeleteRows = false;
		this.DGVPeriodosA.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVPeriodosA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPeriodosA = this.DGVPeriodosA;
		location = new System.Drawing.Point(49, 3);
		dGVPeriodosA.Location = location;
		this.DGVPeriodosA.Name = "DGVPeriodosA";
		this.DGVPeriodosA.ReadOnly = true;
		this.DGVPeriodosA.RowHeadersVisible = false;
		this.DGVPeriodosA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVPeriodosA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPeriodosA2 = this.DGVPeriodosA;
		size = new System.Drawing.Size(115, 89);
		dGVPeriodosA2.Size = size;
		this.DGVPeriodosA.TabIndex = 44;
		System.Windows.Forms.Button bCrearS = this._BCrearS;
		location = new System.Drawing.Point(27, 132);
		bCrearS.Location = location;
		this._BCrearS.Name = "BCrearS";
		System.Windows.Forms.Button bCrearS2 = this._BCrearS;
		size = new System.Drawing.Size(82, 24);
		bCrearS2.Size = size;
		this._BCrearS.TabIndex = 42;
		this._BCrearS.Text = "Crear Sgte.";
		this._BCrearS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bReset = this._BReset;
		location = new System.Drawing.Point(294, 149);
		bReset.Location = location;
		this._BReset.Name = "BReset";
		System.Windows.Forms.Button bReset2 = this._BReset;
		size = new System.Drawing.Size(80, 24);
		bReset2.Size = size;
		this._BReset.TabIndex = 44;
		this._BReset.Text = "ReIniciar";
		this._BReset.UseVisualStyleBackColor = true;
		this._BReset.Visible = false;
		System.Windows.Forms.Button bModificarDAO = this._BModificarDAO;
		location = new System.Drawing.Point(27, 235);
		bModificarDAO.Location = location;
		this._BModificarDAO.Name = "BModificarDAO";
		System.Windows.Forms.Button bModificarDAO2 = this._BModificarDAO;
		size = new System.Drawing.Size(80, 24);
		bModificarDAO2.Size = size;
		this._BModificarDAO.TabIndex = 48;
		this._BModificarDAO.Text = "Modificar";
		this._BModificarDAO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarDAO = this._BCancelarDAO;
		location = new System.Drawing.Point(156, 235);
		bCancelarDAO.Location = location;
		this._BCancelarDAO.Name = "BCancelarDAO";
		System.Windows.Forms.Button bCancelarDAO2 = this._BCancelarDAO;
		size = new System.Drawing.Size(80, 24);
		bCancelarDAO2.Size = size;
		this._BCancelarDAO.TabIndex = 47;
		this._BCancelarDAO.Text = "Cancelar";
		this._BCancelarDAO.UseVisualStyleBackColor = true;
		this._BCancelarDAO.Visible = false;
		System.Windows.Forms.Button bAceptarDAO = this._BAceptarDAO;
		location = new System.Drawing.Point(59, 235);
		bAceptarDAO.Location = location;
		this._BAceptarDAO.Name = "BAceptarDAO";
		System.Windows.Forms.Button bAceptarDAO2 = this._BAceptarDAO;
		size = new System.Drawing.Size(80, 24);
		bAceptarDAO2.Size = size;
		this._BAceptarDAO.TabIndex = 46;
		this._BAceptarDAO.Text = "Aceptar";
		this._BAceptarDAO.UseVisualStyleBackColor = true;
		this._BAceptarDAO.Visible = false;
		this._DGVOrden.AllowUserToAddRows = false;
		this._DGVOrden.AllowUserToDeleteRows = false;
		this._DGVOrden.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVOrden.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVOrden = this._DGVOrden;
		location = new System.Drawing.Point(12, 21);
		dGVOrden.Location = location;
		this._DGVOrden.Name = "DGVOrden";
		this._DGVOrden.ReadOnly = true;
		this._DGVOrden.RowHeadersVisible = false;
		this._DGVOrden.ScrollBars = System.Windows.Forms.ScrollBars.None;
		this._DGVOrden.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVOrden2 = this._DGVOrden;
		size = new System.Drawing.Size(236, 199);
		dGVOrden2.Size = size;
		this._DGVOrden.TabIndex = 1;
		System.Windows.Forms.Button bModificarDAP = this._BModificarDAP;
		location = new System.Drawing.Point(27, 235);
		bModificarDAP.Location = location;
		this._BModificarDAP.Name = "BModificarDAP";
		System.Windows.Forms.Button bModificarDAP2 = this._BModificarDAP;
		size = new System.Drawing.Size(80, 24);
		bModificarDAP2.Size = size;
		this._BModificarDAP.TabIndex = 45;
		this._BModificarDAP.Text = "Modificar";
		this._BModificarDAP.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarDAP = this._BCancelarDAP;
		location = new System.Drawing.Point(155, 235);
		bCancelarDAP.Location = location;
		this._BCancelarDAP.Name = "BCancelarDAP";
		System.Windows.Forms.Button bCancelarDAP2 = this._BCancelarDAP;
		size = new System.Drawing.Size(80, 24);
		bCancelarDAP2.Size = size;
		this._BCancelarDAP.TabIndex = 44;
		this._BCancelarDAP.Text = "Cancelar";
		this._BCancelarDAP.UseVisualStyleBackColor = true;
		this._BCancelarDAP.Visible = false;
		System.Windows.Forms.Button bAceptarDAP = this._BAceptarDAP;
		location = new System.Drawing.Point(58, 235);
		bAceptarDAP.Location = location;
		this._BAceptarDAP.Name = "BAceptarDAP";
		System.Windows.Forms.Button bAceptarDAP2 = this._BAceptarDAP;
		size = new System.Drawing.Size(80, 24);
		bAceptarDAP2.Size = size;
		this._BAceptarDAP.TabIndex = 43;
		this._BAceptarDAP.Text = "Aceptar";
		this._BAceptarDAP.UseVisualStyleBackColor = true;
		this._BAceptarDAP.Visible = false;
		this._DGVPaciente.AllowUserToAddRows = false;
		this._DGVPaciente.AllowUserToDeleteRows = false;
		this._DGVPaciente.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPaciente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPaciente = this._DGVPaciente;
		location = new System.Drawing.Point(21, 8);
		dGVPaciente.Location = location;
		this._DGVPaciente.Name = "DGVPaciente";
		this._DGVPaciente.ReadOnly = true;
		this._DGVPaciente.RowHeadersVisible = false;
		this._DGVPaciente.ScrollBars = System.Windows.Forms.ScrollBars.None;
		this._DGVPaciente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPaciente2 = this._DGVPaciente;
		size = new System.Drawing.Size(217, 221);
		dGVPaciente2.Size = size;
		this._DGVPaciente.TabIndex = 0;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(51, 28);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(138, 13);
		label4.Size = size;
		this.Label5.TabIndex = 50;
		this.Label5.Text = "Registro de Licencia";
		this.Panel5.BackColor = System.Drawing.Color.Transparent;
		this.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel5.Controls.Add(this._BCeder);
		this.Panel5.Controls.Add(this.LEstado);
		this.Panel5.Controls.Add(this._BAnular);
		this.Panel5.Controls.Add(this.Label6);
		this.Panel5.Controls.Add(this.TBCliente);
		this.Panel5.Controls.Add(this.Label10);
		this.Panel5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel3 = this.Panel5;
		location = new System.Drawing.Point(39, 35);
		panel3.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel4 = this.Panel5;
		size = new System.Drawing.Size(386, 73);
		panel4.Size = size;
		this.Panel5.TabIndex = 51;
		System.Windows.Forms.Button bCeder = this._BCeder;
		location = new System.Drawing.Point(200, 37);
		bCeder.Location = location;
		this._BCeder.Name = "BCeder";
		System.Windows.Forms.Button bCeder2 = this._BCeder;
		size = new System.Drawing.Size(80, 24);
		bCeder2.Size = size;
		this._BCeder.TabIndex = 56;
		this._BCeder.Text = "Ceder";
		this._BCeder.UseVisualStyleBackColor = true;
		this.LEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LEstado.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lEstado = this.LEstado;
		location = new System.Drawing.Point(95, 37);
		lEstado.Location = location;
		this.LEstado.Name = "LEstado";
		System.Windows.Forms.Label lEstado2 = this.LEstado;
		size = new System.Drawing.Size(99, 23);
		lEstado2.Size = size;
		this.LEstado.TabIndex = 55;
		this.LEstado.Text = "?";
		this.LEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button bAnular = this._BAnular;
		location = new System.Drawing.Point(286, 37);
		bAnular.Location = location;
		this._BAnular.Name = "BAnular";
		System.Windows.Forms.Button bAnular2 = this._BAnular;
		size = new System.Drawing.Size(80, 24);
		bAnular2.Size = size;
		this._BAnular.TabIndex = 53;
		this._BAnular.Text = "Anular";
		this._BAnular.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(12, 42);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(76, 13);
		label6.Size = size;
		this.Label6.TabIndex = 52;
		this.Label6.Text = "Vencimiento";
		this.TBCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCliente.Enabled = false;
		this.TBCliente.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCliente = this.TBCliente;
		location = new System.Drawing.Point(95, 11);
		tBCliente.Location = location;
		this.TBCliente.MaxLength = 50;
		this.TBCliente.Name = "TBCliente";
		this.TBCliente.ReadOnly = true;
		System.Windows.Forms.TextBox tBCliente2 = this.TBCliente;
		size = new System.Drawing.Size(271, 23);
		tBCliente2.Size = size;
		this.TBCliente.TabIndex = 17;
		this.TBCliente.Text = "Centro Médico";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label10;
		location = new System.Drawing.Point(12, 15);
		label7.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label8 = this.Label10;
		size = new System.Drawing.Size(74, 13);
		label8.Size = size;
		this.Label10.TabIndex = 0;
		this.Label10.Text = "Beneficiario";
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(29, 603);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(80, 24);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 54;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(177, 603);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(80, 24);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 53;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(91, 603);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(80, 24);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 52;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		this.CHDigito.AutoSize = true;
		this.CHDigito.Enabled = false;
		System.Windows.Forms.CheckBox cHDigito = this.CHDigito;
		location = new System.Drawing.Point(5, 90);
		cHDigito.Location = location;
		this.CHDigito.Name = "CHDigito";
		System.Windows.Forms.CheckBox cHDigito2 = this.CHDigito;
		size = new System.Drawing.Size(124, 17);
		cHDigito2.Size = size;
		this.CHDigito.TabIndex = 0;
		this.CHDigito.Text = "Dígito Verificador";
		this.CHDigito.UseVisualStyleBackColor = true;
		this.Panel7.BackColor = System.Drawing.Color.Transparent;
		this.Panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel7.Controls.Add(this.CBBloqueo);
		this.Panel7.Controls.Add(this.Label13);
		this.Panel7.Controls.Add(this.TBInicial);
		this.Panel7.Controls.Add(this.Label11);
		this.Panel7.Controls.Add(this.GBNumeracion);
		this.Panel7.Controls.Add(this.GBOrden);
		this.Panel7.Controls.Add(this._BCancelarN);
		this.Panel7.Controls.Add(this._BModificarN);
		this.Panel7.Controls.Add(this._BAceptarN);
		System.Windows.Forms.Panel panel5 = this.Panel7;
		location = new System.Drawing.Point(731, 35);
		panel5.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel6 = this.Panel7;
		size = new System.Drawing.Size(262, 207);
		panel6.Size = size;
		this.Panel7.TabIndex = 54;
		this.CBBloqueo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBBloqueo.Enabled = false;
		this.CBBloqueo.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBBloqueo.FormattingEnabled = true;
		this.CBBloqueo.Items.AddRange(new object[3] { "Sin Bl.", "Global", "Grupal" });
		System.Windows.Forms.ComboBox cBBloqueo = this.CBBloqueo;
		location = new System.Drawing.Point(152, 147);
		cBBloqueo.Location = location;
		this.CBBloqueo.Name = "CBBloqueo";
		System.Windows.Forms.ComboBox cBBloqueo2 = this.CBBloqueo;
		size = new System.Drawing.Size(94, 22);
		cBBloqueo2.Size = size;
		this.CBBloqueo.TabIndex = 58;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(124, 133);
		label9.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label10 = this.Label13;
		size = new System.Drawing.Size(53, 13);
		label10.Size = size;
		this.Label13.TabIndex = 57;
		this.Label13.Text = "Bloqueo";
		this.TBInicial.BackColor = System.Drawing.SystemColors.Control;
		this.TBInicial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBInicial.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInicial = this.TBInicial;
		location = new System.Drawing.Point(39, 147);
		tBInicial.Location = location;
		this.TBInicial.MaxLength = 10;
		this.TBInicial.Name = "TBInicial";
		this.TBInicial.ReadOnly = true;
		System.Windows.Forms.TextBox tBInicial2 = this.TBInicial;
		size = new System.Drawing.Size(77, 23);
		tBInicial2.Size = size;
		this.TBInicial.TabIndex = 55;
		this.TBInicial.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(15, 133);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(41, 13);
		label12.Size = size;
		this.Label11.TabIndex = 54;
		this.Label11.Text = "Inicial";
		this.GBNumeracion.Controls.Add(this.RBMan);
		this.GBNumeracion.Controls.Add(this.RBAuto);
		this.GBNumeracion.Enabled = false;
		System.Windows.Forms.GroupBox gBNumeracion = this.GBNumeracion;
		location = new System.Drawing.Point(17, 1);
		gBNumeracion.Location = location;
		this.GBNumeracion.Name = "GBNumeracion";
		System.Windows.Forms.GroupBox gBNumeracion2 = this.GBNumeracion;
		size = new System.Drawing.Size(230, 32);
		gBNumeracion2.Size = size;
		this.GBNumeracion.TabIndex = 53;
		this.GBNumeracion.TabStop = false;
		this.GBNumeracion.Text = "Modalidad";
		this.RBMan.AutoSize = true;
		System.Windows.Forms.RadioButton rBMan = this.RBMan;
		location = new System.Drawing.Point(22, 12);
		rBMan.Location = location;
		this.RBMan.Name = "RBMan";
		System.Windows.Forms.RadioButton rBMan2 = this.RBMan;
		size = new System.Drawing.Size(65, 17);
		rBMan2.Size = size;
		this.RBMan.TabIndex = 54;
		this.RBMan.Text = "Manual";
		this.RBMan.UseVisualStyleBackColor = true;
		this.RBAuto.AutoSize = true;
		this.RBAuto.Checked = true;
		System.Windows.Forms.RadioButton rBAuto = this.RBAuto;
		location = new System.Drawing.Point(105, 12);
		rBAuto.Location = location;
		this.RBAuto.Name = "RBAuto";
		System.Windows.Forms.RadioButton rBAuto2 = this.RBAuto;
		size = new System.Drawing.Size(89, 17);
		rBAuto2.Size = size;
		this.RBAuto.TabIndex = 53;
		this.RBAuto.TabStop = true;
		this.RBAuto.Text = "Automática";
		this.RBAuto.UseVisualStyleBackColor = true;
		this.GBOrden.Controls.Add(this.RBGSemanal);
		this.GBOrden.Controls.Add(this.RBSemanal);
		this.GBOrden.Controls.Add(this.RBGUnico);
		this.GBOrden.Controls.Add(this.RBGAnual);
		this.GBOrden.Controls.Add(this.RBGMensual);
		this.GBOrden.Controls.Add(this.RBUnico);
		this.GBOrden.Controls.Add(this.RBGDiario);
		this.GBOrden.Controls.Add(this.RBAnual);
		this.GBOrden.Controls.Add(this.RBMensual);
		this.GBOrden.Controls.Add(this.RBDiario);
		this.GBOrden.Enabled = false;
		System.Windows.Forms.GroupBox gBOrden = this.GBOrden;
		location = new System.Drawing.Point(18, 33);
		gBOrden.Location = location;
		this.GBOrden.Name = "GBOrden";
		System.Windows.Forms.GroupBox gBOrden2 = this.GBOrden;
		size = new System.Drawing.Size(229, 99);
		gBOrden2.Size = size;
		this.GBOrden.TabIndex = 52;
		this.GBOrden.TabStop = false;
		this.GBOrden.Text = "Número";
		this.RBGSemanal.AutoSize = true;
		System.Windows.Forms.RadioButton rBGSemanal = this.RBGSemanal;
		location = new System.Drawing.Point(105, 29);
		rBGSemanal.Location = location;
		this.RBGSemanal.Name = "RBGSemanal";
		System.Windows.Forms.RadioButton rBGSemanal2 = this.RBGSemanal;
		size = new System.Drawing.Size(117, 17);
		rBGSemanal2.Size = size;
		this.RBGSemanal.TabIndex = 61;
		this.RBGSemanal.Text = "Grupal Semanal";
		this.RBGSemanal.UseVisualStyleBackColor = true;
		this.RBSemanal.AutoSize = true;
		System.Windows.Forms.RadioButton rBSemanal = this.RBSemanal;
		location = new System.Drawing.Point(22, 29);
		rBSemanal.Location = location;
		this.RBSemanal.Name = "RBSemanal";
		System.Windows.Forms.RadioButton rBSemanal2 = this.RBSemanal;
		size = new System.Drawing.Size(75, 17);
		rBSemanal2.Size = size;
		this.RBSemanal.TabIndex = 60;
		this.RBSemanal.Text = "Semanal";
		this.RBSemanal.UseVisualStyleBackColor = true;
		this.RBGUnico.AutoSize = true;
		System.Windows.Forms.RadioButton rBGUnico = this.RBGUnico;
		location = new System.Drawing.Point(105, 77);
		rBGUnico.Location = location;
		this.RBGUnico.Name = "RBGUnico";
		System.Windows.Forms.RadioButton rBGUnico2 = this.RBGUnico;
		size = new System.Drawing.Size(98, 17);
		rBGUnico2.Size = size;
		this.RBGUnico.TabIndex = 59;
		this.RBGUnico.Text = "Grupal Unico";
		this.RBGUnico.UseVisualStyleBackColor = true;
		this.RBGAnual.AutoSize = true;
		System.Windows.Forms.RadioButton rBGAnual = this.RBGAnual;
		location = new System.Drawing.Point(105, 61);
		rBGAnual.Location = location;
		this.RBGAnual.Name = "RBGAnual";
		System.Windows.Forms.RadioButton rBGAnual2 = this.RBGAnual;
		size = new System.Drawing.Size(99, 17);
		rBGAnual2.Size = size;
		this.RBGAnual.TabIndex = 58;
		this.RBGAnual.Text = "Grupal Anual";
		this.RBGAnual.UseVisualStyleBackColor = true;
		this.RBGMensual.AutoSize = true;
		System.Windows.Forms.RadioButton rBGMensual = this.RBGMensual;
		location = new System.Drawing.Point(105, 45);
		rBGMensual.Location = location;
		this.RBGMensual.Name = "RBGMensual";
		System.Windows.Forms.RadioButton rBGMensual2 = this.RBGMensual;
		size = new System.Drawing.Size(113, 17);
		rBGMensual2.Size = size;
		this.RBGMensual.TabIndex = 57;
		this.RBGMensual.Text = "Grupal Mensual";
		this.RBGMensual.UseVisualStyleBackColor = true;
		this.RBUnico.AutoSize = true;
		System.Windows.Forms.RadioButton rBUnico = this.RBUnico;
		location = new System.Drawing.Point(22, 77);
		rBUnico.Location = location;
		this.RBUnico.Name = "RBUnico";
		System.Windows.Forms.RadioButton rBUnico2 = this.RBUnico;
		size = new System.Drawing.Size(56, 17);
		rBUnico2.Size = size;
		this.RBUnico.TabIndex = 56;
		this.RBUnico.Text = "Unico";
		this.RBUnico.UseVisualStyleBackColor = true;
		this.RBGDiario.AutoSize = true;
		System.Windows.Forms.RadioButton rBGDiario = this.RBGDiario;
		location = new System.Drawing.Point(105, 13);
		rBGDiario.Location = location;
		this.RBGDiario.Name = "RBGDiario";
		System.Windows.Forms.RadioButton rBGDiario2 = this.RBGDiario;
		size = new System.Drawing.Size(101, 17);
		rBGDiario2.Size = size;
		this.RBGDiario.TabIndex = 55;
		this.RBGDiario.Text = "Grupal Diario";
		this.RBGDiario.UseVisualStyleBackColor = true;
		this.RBAnual.AutoSize = true;
		System.Windows.Forms.RadioButton rBAnual = this.RBAnual;
		location = new System.Drawing.Point(22, 61);
		rBAnual.Location = location;
		this.RBAnual.Name = "RBAnual";
		System.Windows.Forms.RadioButton rBAnual2 = this.RBAnual;
		size = new System.Drawing.Size(57, 17);
		rBAnual2.Size = size;
		this.RBAnual.TabIndex = 54;
		this.RBAnual.Text = "Anual";
		this.RBAnual.UseVisualStyleBackColor = true;
		this.RBMensual.AutoSize = true;
		System.Windows.Forms.RadioButton rBMensual = this.RBMensual;
		location = new System.Drawing.Point(22, 45);
		rBMensual.Location = location;
		this.RBMensual.Name = "RBMensual";
		System.Windows.Forms.RadioButton rBMensual2 = this.RBMensual;
		size = new System.Drawing.Size(71, 17);
		rBMensual2.Size = size;
		this.RBMensual.TabIndex = 53;
		this.RBMensual.Text = "Mensual";
		this.RBMensual.UseVisualStyleBackColor = true;
		this.RBDiario.AutoSize = true;
		this.RBDiario.Checked = true;
		System.Windows.Forms.RadioButton rBDiario = this.RBDiario;
		location = new System.Drawing.Point(22, 13);
		rBDiario.Location = location;
		this.RBDiario.Name = "RBDiario";
		System.Windows.Forms.RadioButton rBDiario2 = this.RBDiario;
		size = new System.Drawing.Size(59, 17);
		rBDiario2.Size = size;
		this.RBDiario.TabIndex = 52;
		this.RBDiario.TabStop = true;
		this.RBDiario.Text = "Diario";
		this.RBDiario.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarN = this._BCancelarN;
		location = new System.Drawing.Point(167, 175);
		bCancelarN.Location = location;
		this._BCancelarN.Name = "BCancelarN";
		System.Windows.Forms.Button bCancelarN2 = this._BCancelarN;
		size = new System.Drawing.Size(80, 24);
		bCancelarN2.Size = size;
		this._BCancelarN.TabIndex = 48;
		this._BCancelarN.Text = "Cancelar";
		this._BCancelarN.UseVisualStyleBackColor = true;
		this._BCancelarN.Visible = false;
		System.Windows.Forms.Button bModificarN = this._BModificarN;
		location = new System.Drawing.Point(17, 175);
		bModificarN.Location = location;
		this._BModificarN.Name = "BModificarN";
		System.Windows.Forms.Button bModificarN2 = this._BModificarN;
		size = new System.Drawing.Size(80, 24);
		bModificarN2.Size = size;
		this._BModificarN.TabIndex = 46;
		this._BModificarN.Text = "Modificar";
		this._BModificarN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarN = this._BAceptarN;
		location = new System.Drawing.Point(83, 175);
		bAceptarN.Location = location;
		this._BAceptarN.Name = "BAceptarN";
		System.Windows.Forms.Button bAceptarN2 = this._BAceptarN;
		size = new System.Drawing.Size(80, 24);
		bAceptarN2.Size = size;
		this._BAceptarN.TabIndex = 47;
		this._BAceptarN.Text = "Aceptar";
		this._BAceptarN.UseVisualStyleBackColor = true;
		this._BAceptarN.Visible = false;
		this.CHN.AutoSize = true;
		this.CHN.Enabled = false;
		System.Windows.Forms.CheckBox cHN = this.CHN;
		location = new System.Drawing.Point(5, 362);
		cHN.Location = location;
		this.CHN.Name = "CHN";
		System.Windows.Forms.CheckBox cHN2 = this.CHN;
		size = new System.Drawing.Size(168, 17);
		cHN2.Size = size;
		this.CHN.TabIndex = 72;
		this.CHN.Text = "Numeración por Estación";
		this.CHN.UseVisualStyleBackColor = true;
		this.LEstaciones.AutoSize = true;
		this.LEstaciones.BackColor = System.Drawing.Color.Transparent;
		this.LEstaciones.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lEstaciones = this.LEstaciones;
		location = new System.Drawing.Point(27, 480);
		lEstaciones.Location = location;
		this.LEstaciones.Name = "LEstaciones";
		System.Windows.Forms.Label lEstaciones2 = this.LEstaciones;
		size = new System.Drawing.Size(200, 13);
		lEstaciones2.Size = size;
		this.LEstaciones.TabIndex = 52;
		this.LEstaciones.Text = "Estaciones de Trabajo en Red";
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this._BModificarC);
		this.Panel4.Controls.Add(this._BCancelarC);
		this.Panel4.Controls.Add(this._BAceptarC);
		this.Panel4.Controls.Add(this._DGVCorrelativos);
		this.Panel4.Controls.Add(this._BReset);
		System.Windows.Forms.Panel panel7 = this.Panel4;
		location = new System.Drawing.Point(12, 294);
		panel7.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel8 = this.Panel4;
		size = new System.Drawing.Size(413, 181);
		panel8.Size = size;
		this.Panel4.TabIndex = 53;
		System.Windows.Forms.Button bModificarC = this._BModificarC;
		location = new System.Drawing.Point(36, 149);
		bModificarC.Location = location;
		this._BModificarC.Name = "BModificarC";
		System.Windows.Forms.Button bModificarC2 = this._BModificarC;
		size = new System.Drawing.Size(80, 24);
		bModificarC2.Size = size;
		this._BModificarC.TabIndex = 60;
		this._BModificarC.Text = "Modificar";
		this._BModificarC.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarC = this._BCancelarC;
		location = new System.Drawing.Point(295, 149);
		bCancelarC.Location = location;
		this._BCancelarC.Name = "BCancelarC";
		System.Windows.Forms.Button bCancelarC2 = this._BCancelarC;
		size = new System.Drawing.Size(80, 24);
		bCancelarC2.Size = size;
		this._BCancelarC.TabIndex = 59;
		this._BCancelarC.Text = "Cancelar";
		this._BCancelarC.UseVisualStyleBackColor = true;
		this._BCancelarC.Visible = false;
		System.Windows.Forms.Button bAceptarC = this._BAceptarC;
		location = new System.Drawing.Point(210, 149);
		bAceptarC.Location = location;
		this._BAceptarC.Name = "BAceptarC";
		System.Windows.Forms.Button bAceptarC2 = this._BAceptarC;
		size = new System.Drawing.Size(80, 24);
		bAceptarC2.Size = size;
		this._BAceptarC.TabIndex = 58;
		this._BAceptarC.Text = "Aceptar";
		this._BAceptarC.UseVisualStyleBackColor = true;
		this._BAceptarC.Visible = false;
		this._DGVCorrelativos.AllowUserToAddRows = false;
		this._DGVCorrelativos.AllowUserToDeleteRows = false;
		this._DGVCorrelativos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVCorrelativos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCorrelativos = this._DGVCorrelativos;
		location = new System.Drawing.Point(11, 10);
		dGVCorrelativos.Location = location;
		this._DGVCorrelativos.Name = "DGVCorrelativos";
		this._DGVCorrelativos.ReadOnly = true;
		this._DGVCorrelativos.RowHeadersVisible = false;
		this._DGVCorrelativos.RowHeadersWidth = 24;
		this._DGVCorrelativos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVCorrelativos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVCorrelativos2 = this._DGVCorrelativos;
		size = new System.Drawing.Size(388, 133);
		dGVCorrelativos2.Size = size;
		this._DGVCorrelativos.TabIndex = 57;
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
		this.MSPrincipal.TabIndex = 58;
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
		this._TSMIGlobal.Enabled = false;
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
		this.Panel6.BackColor = System.Drawing.Color.Transparent;
		this.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel6.Controls.Add(this._DGVEspecificos);
		this.Panel6.Controls.Add(this.GroupBox5);
		this.Panel6.Controls.Add(this._BModificarI);
		this.Panel6.Controls.Add(this._BCancelarI);
		this.Panel6.Controls.Add(this._BAceptarI);
		this.Panel6.Controls.Add(this.GroupBox2);
		this.Panel6.Controls.Add(this.TabControl2);
		System.Windows.Forms.Panel panel9 = this.Panel6;
		location = new System.Drawing.Point(436, 35);
		panel9.Location = location;
		this.Panel6.Name = "Panel6";
		System.Windows.Forms.Panel panel10 = this.Panel6;
		size = new System.Drawing.Size(283, 635);
		panel10.Size = size;
		this.Panel6.TabIndex = 64;
		this._DGVEspecificos.AllowUserToAddRows = false;
		this._DGVEspecificos.AllowUserToDeleteRows = false;
		this._DGVEspecificos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEspecificos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVEspecificos.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVEspecificos = this._DGVEspecificos;
		location = new System.Drawing.Point(5, 478);
		dGVEspecificos.Location = location;
		this._DGVEspecificos.Name = "DGVEspecificos";
		this._DGVEspecificos.ReadOnly = true;
		this._DGVEspecificos.RowHeadersVisible = false;
		this._DGVEspecificos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEspecificos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEspecificos2 = this._DGVEspecificos;
		size = new System.Drawing.Size(272, 55);
		dGVEspecificos2.Size = size;
		this._DGVEspecificos.TabIndex = 59;
		this.GroupBox5.Controls.Add(this.CHPre);
		this.GroupBox5.Controls.Add(this.CHDualNyA);
		this.GroupBox5.Controls.Add(this.CHEliDef);
		this.GroupBox5.Controls.Add(this.CHResIguales);
		this.GroupBox5.Controls.Add(this.CHRecepcion);
		this.GroupBox5.Controls.Add(this.CHPrimeraP);
		this.GroupBox5.Controls.Add(this.CHAparte);
		this.GroupBox5.Controls.Add(this.CHPendientes);
		this.GroupBox5.Controls.Add(this.CHVih3);
		this.GroupBox5.Controls.Add(this.CHCriticos);
		this.GroupBox5.Controls.Add(this.CHEr);
		this.GroupBox5.Controls.Add(this.CHN);
		this.GroupBox5.Controls.Add(this.CHUltIE);
		this.GroupBox5.Controls.Add(this.CHUltV);
		this.GroupBox5.Controls.Add(this._CHValorDual);
		this.GroupBox5.Controls.Add(this._CHValorSep);
		this.GroupBox5.Controls.Add(this._CHMes);
		this.GroupBox5.Controls.Add(this.CHVih2);
		this.GroupBox5.Controls.Add(this.CHVih1);
		this.GroupBox5.Controls.Add(this.CHPAB);
		this.GroupBox5.Controls.Add(this.CHDualP);
		this.GroupBox5.Controls.Add(this.CHDigitado);
		this.GroupBox5.Controls.Add(this.CHSelCod);
		this.GroupBox5.Controls.Add(this._CHDesPre);
		this.GroupBox5.Controls.Add(this._CHDiv);
		this.GroupBox5.Controls.Add(this.CHExtendido);
		this.GroupBox5.Controls.Add(this.CHCentral);
		this.GroupBox5.Controls.Add(this.CHAuto);
		this.GroupBox5.Controls.Add(this.CHInval);
		this.GroupBox5.Controls.Add(this._CHIdAlt);
		this.GroupBox5.Controls.Add(this.CHTxtAcum);
		this.GroupBox5.Controls.Add(this.CHNoPag);
		this.GroupBox5.Controls.Add(this.CHSinExa);
		this.GroupBox5.Controls.Add(this.CHDigito);
		this.GroupBox5.Controls.Add(this._CHValor);
		this.GroupBox5.Controls.Add(this.CHPagoDir);
		this.GroupBox5.Controls.Add(this._CHDesMod);
		this.GroupBox5.Controls.Add(this.CHPacMay);
		this.GroupBox5.Controls.Add(this._CHCtaCte);
		this.GroupBox5.Controls.Add(this.CHIniciales);
		this.GroupBox5.Controls.Add(this.CHRev);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(5, -3);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(272, 478);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 56;
		this.GroupBox5.TabStop = false;
		this.CHDualNyA.AutoSize = true;
		this.CHDualNyA.Enabled = false;
		System.Windows.Forms.CheckBox cHDualNyA = this.CHDualNyA;
		location = new System.Drawing.Point(5, 106);
		cHDualNyA.Location = location;
		this.CHDualNyA.Name = "CHDualNyA";
		System.Windows.Forms.CheckBox cHDualNyA2 = this.CHDualNyA;
		size = new System.Drawing.Size(193, 17);
		cHDualNyA2.Size = size;
		this.CHDualNyA.TabIndex = 81;
		this.CHDualNyA.Text = "Separar Nombres y Apellidos";
		this.CHDualNyA.UseVisualStyleBackColor = true;
		this.CHEliDef.AutoSize = true;
		this.CHEliDef.Enabled = false;
		System.Windows.Forms.CheckBox cHEliDef = this.CHEliDef;
		location = new System.Drawing.Point(5, 266);
		cHEliDef.Location = location;
		this.CHEliDef.Name = "CHEliDef";
		System.Windows.Forms.CheckBox cHEliDef2 = this.CHEliDef;
		size = new System.Drawing.Size(221, 17);
		cHEliDef2.Size = size;
		this.CHEliDef.TabIndex = 80;
		this.CHEliDef.Text = "Eliminación definitiva de Registros";
		this.CHEliDef.UseVisualStyleBackColor = true;
		this.CHResIguales.AutoSize = true;
		this.CHResIguales.Enabled = false;
		System.Windows.Forms.CheckBox cHResIguales = this.CHResIguales;
		location = new System.Drawing.Point(238, 234);
		cHResIguales.Location = location;
		this.CHResIguales.Name = "CHResIguales";
		System.Windows.Forms.CheckBox cHResIguales2 = this.CHResIguales;
		size = new System.Drawing.Size(35, 17);
		cHResIguales2.Size = size;
		this.CHResIguales.TabIndex = 79;
		this.CHResIguales.Text = "=";
		this.CHResIguales.UseVisualStyleBackColor = true;
		this.CHRecepcion.AutoSize = true;
		this.CHRecepcion.Enabled = false;
		System.Windows.Forms.CheckBox cHRecepcion = this.CHRecepcion;
		location = new System.Drawing.Point(5, 458);
		cHRecepcion.Location = location;
		this.CHRecepcion.Name = "CHRecepcion";
		System.Windows.Forms.CheckBox cHRecepcion2 = this.CHRecepcion;
		size = new System.Drawing.Size(208, 17);
		cHRecepcion2.Size = size;
		this.CHRecepcion.TabIndex = 78;
		this.CHRecepcion.Text = "Habilitar Recepción de Muestras";
		this.CHRecepcion.UseVisualStyleBackColor = true;
		this.CHPrimeraP.AutoSize = true;
		this.CHPrimeraP.Enabled = false;
		System.Windows.Forms.CheckBox cHPrimeraP = this.CHPrimeraP;
		location = new System.Drawing.Point(196, 426);
		cHPrimeraP.Location = location;
		this.CHPrimeraP.Name = "CHPrimeraP";
		System.Windows.Forms.CheckBox cHPrimeraP2 = this.CHPrimeraP;
		size = new System.Drawing.Size(82, 17);
		cHPrimeraP2.Size = size;
		this.CHPrimeraP.TabIndex = 77;
		this.CHPrimeraP.Text = "en 1°pág.";
		this.CHPrimeraP.UseVisualStyleBackColor = true;
		this.CHAparte.AutoSize = true;
		this.CHAparte.Enabled = false;
		System.Windows.Forms.CheckBox cHAparte = this.CHAparte;
		location = new System.Drawing.Point(5, 442);
		cHAparte.Location = location;
		this.CHAparte.Name = "CHAparte";
		System.Windows.Forms.CheckBox cHAparte2 = this.CHAparte;
		size = new System.Drawing.Size(235, 17);
		cHAparte2.Size = size;
		this.CHAparte.TabIndex = 76;
		this.CHAparte.Text = "Enviar pendientes en informe aparte";
		this.CHAparte.UseVisualStyleBackColor = true;
		this.CHPendientes.AutoSize = true;
		this.CHPendientes.Enabled = false;
		System.Windows.Forms.CheckBox cHPendientes = this.CHPendientes;
		location = new System.Drawing.Point(5, 426);
		cHPendientes.Location = location;
		this.CHPendientes.Name = "CHPendientes";
		System.Windows.Forms.CheckBox cHPendientes2 = this.CHPendientes;
		size = new System.Drawing.Size(194, 17);
		cHPendientes2.Size = size;
		this.CHPendientes.TabIndex = 75;
		this.CHPendientes.Text = "Incluir pendientes en informe";
		this.CHPendientes.UseVisualStyleBackColor = true;
		this.CHVih3.AutoSize = true;
		this.CHVih3.Enabled = false;
		System.Windows.Forms.CheckBox cHVih = this.CHVih3;
		location = new System.Drawing.Point(222, 218);
		cHVih.Location = location;
		this.CHVih3.Name = "CHVih3";
		System.Windows.Forms.CheckBox cHVih2 = this.CHVih3;
		size = new System.Drawing.Size(35, 17);
		cHVih2.Size = size;
		this.CHVih3.TabIndex = 74;
		this.CHVih3.Text = "<";
		this.CHVih3.UseVisualStyleBackColor = true;
		this.CHCriticos.AutoSize = true;
		this.CHCriticos.Checked = true;
		this.CHCriticos.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHCriticos.Enabled = false;
		System.Windows.Forms.CheckBox cHCriticos = this.CHCriticos;
		location = new System.Drawing.Point(165, 314);
		cHCriticos.Location = location;
		this.CHCriticos.Name = "CHCriticos";
		System.Windows.Forms.CheckBox cHCriticos2 = this.CHCriticos;
		size = new System.Drawing.Size(99, 17);
		cHCriticos2.Size = size;
		this.CHCriticos.TabIndex = 73;
		this.CHCriticos.Text = "Auto Críticos";
		this.CHCriticos.UseVisualStyleBackColor = true;
		this.CHEr.AutoSize = true;
		this.CHEr.Enabled = false;
		System.Windows.Forms.CheckBox cHEr = this.CHEr;
		location = new System.Drawing.Point(5, 378);
		cHEr.Location = location;
		this.CHEr.Name = "CHEr";
		System.Windows.Forms.CheckBox cHEr2 = this.CHEr;
		size = new System.Drawing.Size(211, 17);
		cHEr2.Size = size;
		this.CHEr.TabIndex = 71;
		this.CHEr.Text = "Registrar errores en Integración";
		this.CHEr.UseVisualStyleBackColor = true;
		this.CHUltIE.AutoSize = true;
		this.CHUltIE.Enabled = false;
		System.Windows.Forms.CheckBox cHUltIE = this.CHUltIE;
		location = new System.Drawing.Point(5, 410);
		cHUltIE.Location = location;
		this.CHUltIE.Name = "CHUltIE";
		System.Windows.Forms.CheckBox cHUltIE2 = this.CHUltIE;
		size = new System.Drawing.Size(222, 17);
		cHUltIE2.Size = size;
		this.CHUltIE.TabIndex = 71;
		this.CHUltIE.Text = "Informar última impresión o envío";
		this.CHUltIE.UseVisualStyleBackColor = true;
		this.CHUltV.AutoSize = true;
		this.CHUltV.Enabled = false;
		System.Windows.Forms.CheckBox cHUltV = this.CHUltV;
		location = new System.Drawing.Point(5, 394);
		cHUltV.Location = location;
		this.CHUltV.Name = "CHUltV";
		System.Windows.Forms.CheckBox cHUltV2 = this.CHUltV;
		size = new System.Drawing.Size(177, 17);
		cHUltV2.Size = size;
		this.CHUltV.TabIndex = 70;
		this.CHUltV.Text = "Informar última validación";
		this.CHUltV.UseVisualStyleBackColor = true;
		this._CHValorDual.AutoSize = true;
		this._CHValorDual.Enabled = false;
		System.Windows.Forms.CheckBox cHValorDual = this._CHValorDual;
		location = new System.Drawing.Point(156, 42);
		cHValorDual.Location = location;
		this._CHValorDual.Name = "CHValorDual";
		System.Windows.Forms.CheckBox cHValorDual2 = this._CHValorDual;
		size = new System.Drawing.Size(98, 17);
		cHValorDual2.Size = size;
		this._CHValorDual.TabIndex = 69;
		this._CHValorDual.Text = "Valoriz. Dual";
		this._CHValorDual.UseVisualStyleBackColor = true;
		this._CHValorSep.AutoSize = true;
		this._CHValorSep.Enabled = false;
		System.Windows.Forms.CheckBox cHValorSep = this._CHValorSep;
		location = new System.Drawing.Point(5, 42);
		cHValorSep.Location = location;
		this._CHValorSep.Name = "CHValorSep";
		System.Windows.Forms.CheckBox cHValorSep2 = this._CHValorSep;
		size = new System.Drawing.Size(151, 17);
		cHValorSep2.Size = size;
		this._CHValorSep.TabIndex = 68;
		this._CHValorSep.Text = "Valorización separada";
		this._CHValorSep.UseVisualStyleBackColor = true;
		this._CHMes.AutoSize = true;
		this._CHMes.Enabled = false;
		System.Windows.Forms.CheckBox cHMes = this._CHMes;
		location = new System.Drawing.Point(191, 330);
		cHMes.Location = location;
		this._CHMes.Name = "CHMes";
		System.Windows.Forms.CheckBox cHMes2 = this._CHMes;
		size = new System.Drawing.Size(73, 17);
		cHMes2.Size = size;
		this._CHMes.TabIndex = 67;
		this._CHMes.Text = "por mes";
		this._CHMes.UseVisualStyleBackColor = true;
		this.CHVih2.AutoSize = true;
		this.CHVih2.Enabled = false;
		System.Windows.Forms.CheckBox cHVih3 = this.CHVih2;
		location = new System.Drawing.Point(5, 218);
		cHVih3.Location = location;
		this.CHVih2.Name = "CHVih2";
		System.Windows.Forms.CheckBox cHVih4 = this.CHVih2;
		size = new System.Drawing.Size(217, 17);
		cHVih4.Size = size;
		this.CHVih2.TabIndex = 66;
		this.CHVih2.Text = "Tratamiento por separado de VIH";
		this.CHVih2.UseVisualStyleBackColor = true;
		this.CHVih1.AutoSize = true;
		this.CHVih1.Enabled = false;
		System.Windows.Forms.CheckBox cHVih5 = this.CHVih1;
		location = new System.Drawing.Point(5, 202);
		cHVih5.Location = location;
		this.CHVih1.Name = "CHVih1";
		System.Windows.Forms.CheckBox cHVih6 = this.CHVih1;
		size = new System.Drawing.Size(263, 17);
		cHVih6.Size = size;
		this.CHVih1.TabIndex = 65;
		this.CHVih1.Text = "Iniciales nombre-apellido en etiqueta VIH";
		this.CHVih1.UseVisualStyleBackColor = true;
		this.CHPAB.AutoSize = true;
		this.CHPAB.Enabled = false;
		System.Windows.Forms.CheckBox cHPAB = this.CHPAB;
		location = new System.Drawing.Point(222, 106);
		cHPAB.Location = location;
		this.CHPAB.Name = "CHPAB";
		System.Windows.Forms.CheckBox cHPAB2 = this.CHPAB;
		size = new System.Drawing.Size(42, 17);
		cHPAB2.Size = size;
		this.CHPAB.TabIndex = 64;
		this.CHPAB.Text = "AB";
		this.CHPAB.UseVisualStyleBackColor = true;
		this.CHPAB.Visible = false;
		this.CHDualP.AutoSize = true;
		this.CHDualP.Enabled = false;
		System.Windows.Forms.CheckBox cHDualP = this.CHDualP;
		location = new System.Drawing.Point(5, 106);
		cHDualP.Location = location;
		this.CHDualP.Name = "CHDualP";
		System.Windows.Forms.CheckBox cHDualP2 = this.CHDualP;
		size = new System.Drawing.Size(217, 17);
		cHDualP2.Size = size;
		this.CHDualP.TabIndex = 63;
		this.CHDualP.Text = "Utilizar registro dual de pacientes";
		this.CHDualP.UseVisualStyleBackColor = true;
		this.CHDualP.Visible = false;
		this.CHDigitado.AutoSize = true;
		this.CHDigitado.Enabled = false;
		System.Windows.Forms.CheckBox cHDigitado = this.CHDigitado;
		location = new System.Drawing.Point(5, 298);
		cHDigitado.Location = location;
		this.CHDigitado.Name = "CHDigitado";
		System.Windows.Forms.CheckBox cHDigitado2 = this.CHDigitado;
		size = new System.Drawing.Size(244, 17);
		cHDigitado2.Size = size;
		this.CHDigitado.TabIndex = 62;
		this.CHDigitado.Text = "Dejar 'Digitado' al Grabar sin cambios";
		this.CHDigitado.UseVisualStyleBackColor = true;
		this.CHSelCod.AutoSize = true;
		this.CHSelCod.Enabled = false;
		System.Windows.Forms.CheckBox cHSelCod = this.CHSelCod;
		location = new System.Drawing.Point(5, 170);
		cHSelCod.Location = location;
		this.CHSelCod.Name = "CHSelCod";
		System.Windows.Forms.CheckBox cHSelCod2 = this.CHSelCod;
		size = new System.Drawing.Size(235, 17);
		cHSelCod2.Size = size;
		this.CHSelCod.TabIndex = 61;
		this.CHSelCod.Text = "SubListado de exámenes en Ingreso";
		this.CHSelCod.UseVisualStyleBackColor = true;
		this._CHDesPre.AutoSize = true;
		this._CHDesPre.Enabled = false;
		System.Windows.Forms.CheckBox cHDesPre = this._CHDesPre;
		location = new System.Drawing.Point(5, 250);
		cHDesPre.Location = location;
		this._CHDesPre.Name = "CHDesPre";
		System.Windows.Forms.CheckBox cHDesPre2 = this._CHDesPre;
		size = new System.Drawing.Size(249, 17);
		cHDesPre2.Size = size;
		this._CHDesPre.TabIndex = 60;
		this._CHDesPre.Text = "Impedir modificación si tiene validados";
		this._CHDesPre.UseVisualStyleBackColor = true;
		this._CHDiv.AutoSize = true;
		this._CHDiv.Enabled = false;
		System.Windows.Forms.CheckBox cHDiv = this._CHDiv;
		location = new System.Drawing.Point(5, 330);
		cHDiv.Location = location;
		this._CHDiv.Name = "CHDiv";
		System.Windows.Forms.CheckBox cHDiv2 = this._CHDiv;
		size = new System.Drawing.Size(189, 17);
		cHDiv2.Size = size;
		this._CHDiv.TabIndex = 59;
		this._CHDiv.Text = "Informes en subcarpetas AB";
		this._CHDiv.UseVisualStyleBackColor = true;
		this.CHExtendido.AutoSize = true;
		this.CHExtendido.Enabled = false;
		System.Windows.Forms.CheckBox cHExtendido = this.CHExtendido;
		location = new System.Drawing.Point(219, 346);
		cHExtendido.Location = location;
		this.CHExtendido.Name = "CHExtendido";
		System.Windows.Forms.CheckBox cHExtendido2 = this.CHExtendido;
		size = new System.Drawing.Size(48, 17);
		cHExtendido2.Size = size;
		this.CHExtendido.TabIndex = 59;
		this.CHExtendido.Text = "ext.";
		this.CHExtendido.UseVisualStyleBackColor = true;
		this.CHCentral.AutoSize = true;
		this.CHCentral.Enabled = false;
		System.Windows.Forms.CheckBox cHCentral = this.CHCentral;
		location = new System.Drawing.Point(5, 346);
		cHCentral.Location = location;
		this.CHCentral.Name = "CHCentral";
		System.Windows.Forms.CheckBox cHCentral2 = this.CHCentral;
		size = new System.Drawing.Size(216, 17);
		cHCentral2.Size = size;
		this.CHCentral.TabIndex = 58;
		this.CHCentral.Text = "Registro centralizado de Ordenes";
		this.CHCentral.UseVisualStyleBackColor = true;
		this.CHAuto.AutoSize = true;
		this.CHAuto.Checked = true;
		this.CHAuto.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHAuto.Enabled = false;
		System.Windows.Forms.CheckBox cHAuto = this.CHAuto;
		location = new System.Drawing.Point(5, 314);
		cHAuto.Location = location;
		this.CHAuto.Name = "CHAuto";
		System.Windows.Forms.CheckBox cHAuto2 = this.CHAuto;
		size = new System.Drawing.Size(150, 17);
		cHAuto2.Size = size;
		this.CHAuto.TabIndex = 57;
		this.CHAuto.Text = "Auto sólo en Servidor";
		this.CHAuto.UseVisualStyleBackColor = true;
		this.CHInval.AutoSize = true;
		this.CHInval.Enabled = false;
		System.Windows.Forms.CheckBox cHInval = this.CHInval;
		location = new System.Drawing.Point(127, 90);
		cHInval.Location = location;
		this.CHInval.Name = "CHInval";
		System.Windows.Forms.CheckBox cHInval2 = this.CHInval;
		size = new System.Drawing.Size(147, 17);
		cHInval2.Size = size;
		this.CHInval.TabIndex = 56;
		this.CHInval.Text = "Aceptar Rut inválidos";
		this.CHInval.UseVisualStyleBackColor = true;
		this._CHIdAlt.AutoSize = true;
		this._CHIdAlt.Enabled = false;
		System.Windows.Forms.CheckBox cHIdAlt = this._CHIdAlt;
		location = new System.Drawing.Point(5, 122);
		cHIdAlt.Location = location;
		this._CHIdAlt.Name = "CHIdAlt";
		System.Windows.Forms.CheckBox cHIdAlt2 = this._CHIdAlt;
		size = new System.Drawing.Size(161, 17);
		cHIdAlt2.Size = size;
		this._CHIdAlt.TabIndex = 55;
		this._CHIdAlt.Text = "Id alternativo Pacientes";
		this._CHIdAlt.UseVisualStyleBackColor = true;
		this.CHTxtAcum.AutoSize = true;
		this.CHTxtAcum.Checked = true;
		this.CHTxtAcum.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHTxtAcum.Enabled = false;
		System.Windows.Forms.CheckBox cHTxtAcum = this.CHTxtAcum;
		location = new System.Drawing.Point(5, 154);
		cHTxtAcum.Location = location;
		this.CHTxtAcum.Name = "CHTxtAcum";
		System.Windows.Forms.CheckBox cHTxtAcum2 = this.CHTxtAcum;
		size = new System.Drawing.Size(216, 17);
		cHTxtAcum2.Size = size;
		this.CHTxtAcum.TabIndex = 54;
		this.CHTxtAcum.Text = "Textos predefinidos acumulativos";
		this.CHTxtAcum.UseVisualStyleBackColor = true;
		this.CHNoPag.AutoSize = true;
		this.CHNoPag.Enabled = false;
		System.Windows.Forms.CheckBox cHNoPag = this.CHNoPag;
		location = new System.Drawing.Point(5, 58);
		cHNoPag.Location = location;
		this.CHNoPag.Name = "CHNoPag";
		System.Windows.Forms.CheckBox cHNoPag2 = this.CHNoPag;
		size = new System.Drawing.Size(213, 17);
		cHNoPag2.Size = size;
		this.CHNoPag.TabIndex = 13;
		this.CHNoPag.Text = "No entregar exámenes sin pago ";
		this.CHNoPag.UseVisualStyleBackColor = true;
		this.CHSinExa.AutoSize = true;
		this.CHSinExa.Checked = true;
		this.CHSinExa.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHSinExa.Enabled = false;
		System.Windows.Forms.CheckBox cHSinExa = this.CHSinExa;
		location = new System.Drawing.Point(5, 74);
		cHSinExa.Location = location;
		this.CHSinExa.Name = "CHSinExa";
		System.Windows.Forms.CheckBox cHSinExa2 = this.CHSinExa;
		size = new System.Drawing.Size(214, 17);
		cHSinExa2.Size = size;
		this.CHSinExa.TabIndex = 15;
		this.CHSinExa.Text = "Grabar Ordenes sin Prestaciones";
		this.CHSinExa.UseVisualStyleBackColor = true;
		this._CHValor.AutoSize = true;
		this._CHValor.Checked = true;
		this._CHValor.CheckState = System.Windows.Forms.CheckState.Checked;
		this._CHValor.Enabled = false;
		System.Windows.Forms.CheckBox cHValor = this._CHValor;
		location = new System.Drawing.Point(5, 26);
		cHValor.Location = location;
		this._CHValor.Name = "CHValor";
		System.Windows.Forms.CheckBox cHValor2 = this._CHValor;
		size = new System.Drawing.Size(231, 17);
		cHValor2.Size = size;
		this._CHValor.TabIndex = 9;
		this._CHValor.Text = "Utilizar Valorización de Prestaciones";
		this._CHValor.UseVisualStyleBackColor = true;
		this.CHPagoDir.AutoSize = true;
		this.CHPagoDir.Enabled = false;
		System.Windows.Forms.CheckBox cHPagoDir = this.CHPagoDir;
		location = new System.Drawing.Point(5, 10);
		cHPagoDir.Location = location;
		this.CHPagoDir.Name = "CHPagoDir";
		System.Windows.Forms.CheckBox cHPagoDir2 = this.CHPagoDir;
		size = new System.Drawing.Size(142, 17);
		cHPagoDir2.Size = size;
		this.CHPagoDir.TabIndex = 10;
		this.CHPagoDir.Text = "Marcar Pago Directo";
		this.CHPagoDir.UseVisualStyleBackColor = true;
		this._CHDesMod.AutoSize = true;
		this._CHDesMod.Enabled = false;
		System.Windows.Forms.CheckBox cHDesMod = this._CHDesMod;
		location = new System.Drawing.Point(5, 234);
		cHDesMod.Location = location;
		this._CHDesMod.Name = "CHDesMod";
		System.Windows.Forms.CheckBox cHDesMod2 = this._CHDesMod;
		size = new System.Drawing.Size(231, 17);
		cHDesMod2.Size = size;
		this._CHDesMod.TabIndex = 14;
		this._CHDesMod.Text = "DesValidación antes de Modificación";
		this._CHDesMod.UseVisualStyleBackColor = true;
		this.CHPacMay.AutoSize = true;
		this.CHPacMay.Enabled = false;
		System.Windows.Forms.CheckBox cHPacMay = this.CHPacMay;
		location = new System.Drawing.Point(5, 138);
		cHPacMay.Location = location;
		this.CHPacMay.Name = "CHPacMay";
		System.Windows.Forms.CheckBox cHPacMay2 = this.CHPacMay;
		size = new System.Drawing.Size(230, 17);
		cHPacMay2.Size = size;
		this.CHPacMay.TabIndex = 12;
		this.CHPacMay.Text = "Nombre de Paciente en mayúsculas";
		this.CHPacMay.UseVisualStyleBackColor = true;
		this._CHCtaCte.AutoSize = true;
		this._CHCtaCte.Enabled = false;
		System.Windows.Forms.CheckBox cHCtaCte = this._CHCtaCte;
		location = new System.Drawing.Point(168, 122);
		cHCtaCte.Location = location;
		this._CHCtaCte.Name = "CHCtaCte";
		System.Windows.Forms.CheckBox cHCtaCte2 = this._CHCtaCte;
		size = new System.Drawing.Size(78, 17);
		cHCtaCte2.Size = size;
		this._CHCtaCte.TabIndex = 11;
		this._CHCtaCte.Text = "Cta. Cte.";
		this._CHCtaCte.UseVisualStyleBackColor = true;
		this.CHIniciales.AutoSize = true;
		this.CHIniciales.Enabled = false;
		System.Windows.Forms.CheckBox cHIniciales = this.CHIniciales;
		location = new System.Drawing.Point(5, 186);
		cHIniciales.Location = location;
		this.CHIniciales.Name = "CHIniciales";
		System.Windows.Forms.CheckBox cHIniciales2 = this.CHIniciales;
		size = new System.Drawing.Size(199, 17);
		cHIniciales2.Size = size;
		this.CHIniciales.TabIndex = 10;
		this.CHIniciales.Text = "Iniciales Paciente en Etiquetas";
		this.CHIniciales.UseVisualStyleBackColor = true;
		this.CHRev.AutoSize = true;
		this.CHRev.Enabled = false;
		System.Windows.Forms.CheckBox cHRev = this.CHRev;
		location = new System.Drawing.Point(5, 282);
		cHRev.Location = location;
		this.CHRev.Name = "CHRev";
		System.Windows.Forms.CheckBox cHRev2 = this.CHRev;
		size = new System.Drawing.Size(204, 17);
		cHRev2.Size = size;
		this.CHRev.TabIndex = 9;
		this.CHRev.Text = "Revisión después de Validación";
		this.CHRev.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this._CHON);
		this.GroupBox2.Controls.Add(this._CHOR);
		this.GroupBox2.Controls.Add(this._CHOS);
		this.GroupBox2.Controls.Add(this._CHOC);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(4, 442);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(273, 50);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 68;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "en Incorporación de Ordenes:";
		this.GroupBox2.Visible = false;
		this._CHON.AutoSize = true;
		this._CHON.Enabled = false;
		System.Windows.Forms.CheckBox cHON = this._CHON;
		location = new System.Drawing.Point(153, 31);
		cHON.Location = location;
		this._CHON.Name = "CHON";
		System.Windows.Forms.CheckBox cHON2 = this._CHON;
		size = new System.Drawing.Size(118, 17);
		cHON2.Size = size;
		this._CHON.TabIndex = 63;
		this._CHON.Text = "Asignar Número";
		this._CHON.UseVisualStyleBackColor = true;
		this._CHOR.AutoSize = true;
		this._CHOR.Enabled = false;
		System.Windows.Forms.CheckBox cHOR = this._CHOR;
		location = new System.Drawing.Point(6, 15);
		cHOR.Location = location;
		this._CHOR.Name = "CHOR";
		System.Windows.Forms.CheckBox cHOR2 = this._CHOR;
		size = new System.Drawing.Size(147, 17);
		cHOR2.Size = size;
		this._CHOR.TabIndex = 60;
		this._CHOR.Text = "Renumerar repetidos";
		this._CHOR.UseVisualStyleBackColor = true;
		this._CHOS.AutoSize = true;
		this._CHOS.Enabled = false;
		System.Windows.Forms.CheckBox cHOS = this._CHOS;
		location = new System.Drawing.Point(153, 15);
		cHOS.Location = location;
		this._CHOS.Name = "CHOS";
		System.Windows.Forms.CheckBox cHOS2 = this._CHOS;
		size = new System.Drawing.Size(117, 17);
		cHOS2.Size = size;
		this._CHOS.TabIndex = 62;
		this._CHOS.Text = "Saltar repetidos";
		this._CHOS.UseVisualStyleBackColor = true;
		this._CHOC.AutoSize = true;
		this._CHOC.Enabled = false;
		System.Windows.Forms.CheckBox cHOC = this._CHOC;
		location = new System.Drawing.Point(6, 31);
		cHOC.Location = location;
		this._CHOC.Name = "CHOC";
		System.Windows.Forms.CheckBox cHOC2 = this._CHOC;
		size = new System.Drawing.Size(143, 17);
		cHOC2.Size = size;
		this._CHOC.TabIndex = 61;
		this._CHOC.Text = "Conservar repetidos";
		this._CHOC.UseVisualStyleBackColor = true;
		this.TabControl2.Controls.Add(this.TabPage5);
		this.TabControl2.Controls.Add(this.TabPage6);
		System.Windows.Forms.TabControl tabControl = this.TabControl2;
		location = new System.Drawing.Point(7, 537);
		tabControl.Location = location;
		this.TabControl2.Name = "TabControl2";
		this.TabControl2.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl2;
		size = new System.Drawing.Size(271, 61);
		tabControl2.Size = size;
		this.TabControl2.TabIndex = 69;
		this.TabPage5.Controls.Add(this.Label2);
		this.TabPage5.Controls.Add(this.Label14);
		this.TabPage5.Controls.Add(this.TBSep);
		this.TabPage5.Controls.Add(this.TBAlterI);
		this.TabPage5.Controls.Add(this.CBPos);
		this.TabPage5.Controls.Add(this.TBAlterS);
		this.TabPage5.Controls.Add(this.TBCritS);
		this.TabPage5.Controls.Add(this.TBCritI);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage5;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage5.Name = "TabPage5";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage5;
		padding = new System.Windows.Forms.Padding(3);
		tabPage8.Padding = padding;
		System.Windows.Forms.TabPage tabPage9 = this.TabPage5;
		size = new System.Drawing.Size(263, 35);
		tabPage9.Size = size;
		this.TabPage5.TabIndex = 0;
		this.TabPage5.Text = "Marcas";
		this.TabPage5.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(233, 23);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(31, 13);
		label14.Size = size;
		this.Label2.TabIndex = 63;
		this.Label2.Text = "sep.";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label14;
		location = new System.Drawing.Point(9, 23);
		label15.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label16 = this.Label14;
		size = new System.Drawing.Size(173, 13);
		label16.Size = size;
		this.Label14.TabIndex = 67;
		this.Label14.Text = "<       >      <<     >>    pos.";
		this.TBSep.BackColor = System.Drawing.SystemColors.Control;
		this.TBSep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSep.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSep = this.TBSep;
		location = new System.Drawing.Point(233, 0);
		tBSep.Location = location;
		this.TBSep.MaxLength = 5;
		this.TBSep.Name = "TBSep";
		this.TBSep.ReadOnly = true;
		System.Windows.Forms.TextBox tBSep2 = this.TBSep;
		size = new System.Drawing.Size(30, 23);
		tBSep2.Size = size;
		this.TBSep.TabIndex = 62;
		this.TBSep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBAlterI.BackColor = System.Drawing.SystemColors.Control;
		this.TBAlterI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAlterI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlterI = this.TBAlterI;
		location = new System.Drawing.Point(0, 0);
		tBAlterI.Location = location;
		this.TBAlterI.MaxLength = 5;
		this.TBAlterI.Name = "TBAlterI";
		this.TBAlterI.ReadOnly = true;
		System.Windows.Forms.TextBox tBAlterI2 = this.TBAlterI;
		size = new System.Drawing.Size(32, 23);
		tBAlterI2.Size = size;
		this.TBAlterI.TabIndex = 61;
		this.TBAlterI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBPos.BackColor = System.Drawing.SystemColors.Window;
		this.CBPos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPos.Enabled = false;
		this.CBPos.FormattingEnabled = true;
		this.CBPos.Items.AddRange(new object[3] { "", ">", "<" });
		System.Windows.Forms.ComboBox cBPos = this.CBPos;
		location = new System.Drawing.Point(148, 1);
		cBPos.Location = location;
		this.CBPos.Name = "CBPos";
		System.Windows.Forms.ComboBox cBPos2 = this.CBPos;
		size = new System.Drawing.Size(34, 21);
		cBPos2.Size = size;
		this.CBPos.TabIndex = 66;
		this.TBAlterS.BackColor = System.Drawing.SystemColors.Control;
		this.TBAlterS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAlterS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlterS = this.TBAlterS;
		location = new System.Drawing.Point(37, 0);
		tBAlterS.Location = location;
		this.TBAlterS.MaxLength = 5;
		this.TBAlterS.Name = "TBAlterS";
		this.TBAlterS.ReadOnly = true;
		System.Windows.Forms.TextBox tBAlterS2 = this.TBAlterS;
		size = new System.Drawing.Size(32, 23);
		tBAlterS2.Size = size;
		this.TBAlterS.TabIndex = 62;
		this.TBAlterS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBCritS.BackColor = System.Drawing.SystemColors.Control;
		this.TBCritS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCritS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCritS = this.TBCritS;
		location = new System.Drawing.Point(111, 0);
		tBCritS.Location = location;
		this.TBCritS.MaxLength = 5;
		this.TBCritS.Name = "TBCritS";
		this.TBCritS.ReadOnly = true;
		System.Windows.Forms.TextBox tBCritS2 = this.TBCritS;
		size = new System.Drawing.Size(32, 23);
		tBCritS2.Size = size;
		this.TBCritS.TabIndex = 64;
		this.TBCritS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBCritI.BackColor = System.Drawing.SystemColors.Control;
		this.TBCritI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCritI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCritI = this.TBCritI;
		location = new System.Drawing.Point(74, 0);
		tBCritI.Location = location;
		this.TBCritI.MaxLength = 5;
		this.TBCritI.Name = "TBCritI";
		this.TBCritI.ReadOnly = true;
		System.Windows.Forms.TextBox tBCritI2 = this.TBCritI;
		size = new System.Drawing.Size(32, 23);
		tBCritI2.Size = size;
		this.TBCritI.TabIndex = 63;
		this.TBCritI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TabPage6.Controls.Add(this.Label4);
		this.TabPage6.Controls.Add(this.RBED);
		this.TabPage6.Controls.Add(this.RBEU);
		this.TabPage6.Controls.Add(this.RBEO);
		System.Windows.Forms.TabPage tabPage10 = this.TabPage6;
		location = new System.Drawing.Point(4, 22);
		tabPage10.Location = location;
		this.TabPage6.Name = "TabPage6";
		System.Windows.Forms.TabPage tabPage11 = this.TabPage6;
		padding = new System.Windows.Forms.Padding(3);
		tabPage11.Padding = padding;
		System.Windows.Forms.TabPage tabPage12 = this.TabPage6;
		size = new System.Drawing.Size(263, 35);
		tabPage12.Size = size;
		this.TabPage6.TabIndex = 1;
		this.TabPage6.Text = "Etiquetas";
		this.TabPage6.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(52, 1);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(108, 13);
		label18.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "contiene número:";
		this.RBED.AutoSize = true;
		this.RBED.Enabled = false;
		System.Windows.Forms.RadioButton rBED = this.RBED;
		location = new System.Drawing.Point(170, 16);
		rBED.Location = location;
		this.RBED.Name = "RBED";
		System.Windows.Forms.RadioButton rBED2 = this.RBED;
		size = new System.Drawing.Size(88, 17);
		rBED2.Size = size;
		this.RBED.TabIndex = 59;
		this.RBED.Text = "día del año";
		this.RBED.UseVisualStyleBackColor = true;
		this.RBEU.AutoSize = true;
		this.RBEU.Enabled = false;
		System.Windows.Forms.RadioButton rBEU = this.RBEU;
		location = new System.Drawing.Point(101, 16);
		rBEU.Location = location;
		this.RBEU.Name = "RBEU";
		System.Windows.Forms.RadioButton rBEU2 = this.RBEU;
		size = new System.Drawing.Size(55, 17);
		rBEU2.Size = size;
		this.RBEU.TabIndex = 58;
		this.RBEU.Text = "único";
		this.RBEU.UseVisualStyleBackColor = true;
		this.RBEO.AutoSize = true;
		this.RBEO.Checked = true;
		this.RBEO.Enabled = false;
		System.Windows.Forms.RadioButton rBEO = this.RBEO;
		location = new System.Drawing.Point(12, 16);
		rBEO.Location = location;
		this.RBEO.Name = "RBEO";
		System.Windows.Forms.RadioButton rBEO2 = this.RBEO;
		size = new System.Drawing.Size(76, 17);
		rBEO2.Size = size;
		this.RBEO.TabIndex = 57;
		this.RBEO.TabStop = true;
		this.RBEO.Text = "de orden";
		this.RBEO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bConfigurarW = this._BConfigurarW;
		location = new System.Drawing.Point(175, 85);
		bConfigurarW.Location = location;
		this._BConfigurarW.Name = "BConfigurarW";
		System.Windows.Forms.Button bConfigurarW2 = this._BConfigurarW;
		size = new System.Drawing.Size(80, 24);
		bConfigurarW2.Size = size;
		this._BConfigurarW.TabIndex = 63;
		this._BConfigurarW.Text = "Configurar";
		this._BConfigurarW.UseVisualStyleBackColor = true;
		this._BConfigurarW.Visible = false;
		this.CHActiva.AutoSize = true;
		this.CHActiva.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHActiva.Enabled = false;
		System.Windows.Forms.CheckBox cHActiva = this.CHActiva;
		location = new System.Drawing.Point(194, 20);
		cHActiva.Location = location;
		this.CHActiva.Name = "CHActiva";
		System.Windows.Forms.CheckBox cHActiva2 = this.CHActiva;
		size = new System.Drawing.Size(60, 17);
		cHActiva2.Size = size;
		this.CHActiva.TabIndex = 62;
		this.CHActiva.Text = "activa";
		this.CHActiva.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(3, 12);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(59, 13);
		label20.Size = size;
		this.Label7.TabIndex = 61;
		this.Label7.Text = "Id Propio";
		this.TBIdRed.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdRed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdRed.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdRed = this.TBIdRed;
		location = new System.Drawing.Point(61, 8);
		tBIdRed.Location = location;
		this.TBIdRed.MaxLength = 3;
		this.TBIdRed.Name = "TBIdRed";
		this.TBIdRed.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdRed2 = this.TBIdRed;
		size = new System.Drawing.Size(28, 23);
		tBIdRed2.Size = size;
		this.TBIdRed.TabIndex = 60;
		this.TBIdRed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button bModificarW = this._BModificarW;
		location = new System.Drawing.Point(6, 85);
		bModificarW.Location = location;
		this._BModificarW.Name = "BModificarW";
		System.Windows.Forms.Button bModificarW2 = this._BModificarW;
		size = new System.Drawing.Size(80, 24);
		bModificarW2.Size = size;
		this._BModificarW.TabIndex = 57;
		this._BModificarW.Text = "Modificar";
		this._BModificarW.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarW = this._BCancelarW;
		location = new System.Drawing.Point(160, 85);
		bCancelarW.Location = location;
		this._BCancelarW.Name = "BCancelarW";
		System.Windows.Forms.Button bCancelarW2 = this._BCancelarW;
		size = new System.Drawing.Size(80, 24);
		bCancelarW2.Size = size;
		this._BCancelarW.TabIndex = 56;
		this._BCancelarW.Text = "Cancelar";
		this._BCancelarW.UseVisualStyleBackColor = true;
		this._BCancelarW.Visible = false;
		System.Windows.Forms.Button bAceptarW = this._BAceptarW;
		location = new System.Drawing.Point(74, 85);
		bAceptarW.Location = location;
		this._BAceptarW.Name = "BAceptarW";
		System.Windows.Forms.Button bAceptarW2 = this._BAceptarW;
		size = new System.Drawing.Size(80, 24);
		bAceptarW2.Size = size;
		this._BAceptarW.TabIndex = 55;
		this._BAceptarW.Text = "Aceptar";
		this._BAceptarW.UseVisualStyleBackColor = true;
		this._BAceptarW.Visible = false;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(3, 37);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(47, 13);
		label22.Size = size;
		this.Label9.TabIndex = 47;
		this.Label9.Text = "Id Web";
		this.TBIdWeb.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdWeb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdWeb.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdWeb = this.TBIdWeb;
		location = new System.Drawing.Point(61, 33);
		tBIdWeb.Location = location;
		this.TBIdWeb.MaxLength = 3;
		this.TBIdWeb.Name = "TBIdWeb";
		this.TBIdWeb.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdWeb2 = this.TBIdWeb;
		size = new System.Drawing.Size(28, 23);
		tBIdWeb2.Size = size;
		this.TBIdWeb.TabIndex = 46;
		this.TBIdWeb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.Color.Transparent;
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(530, 27);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(167, 13);
		label24.Size = size;
		this.Label12.TabIndex = 65;
		this.Label12.Text = "Configuración Específica";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(27, 286);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(87, 13);
		label26.Size = size;
		this.Label3.TabIndex = 67;
		this.Label3.Text = "Correlativos";
		this.Panel9.BackColor = System.Drawing.Color.Transparent;
		this.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel9.Controls.Add(this._BListar);
		this.Panel9.Controls.Add(this._BCambiarE);
		this.Panel9.Controls.Add(this._BCancelarE);
		this.Panel9.Controls.Add(this._BAceptarE);
		this.Panel9.Controls.Add(this._BModificarE);
		this.Panel9.Controls.Add(this._BConfigurarE);
		this.Panel9.Controls.Add(this._DGVEstaciones);
		System.Windows.Forms.Panel panel11 = this.Panel9;
		location = new System.Drawing.Point(12, 487);
		panel11.Location = location;
		this.Panel9.Name = "Panel9";
		System.Windows.Forms.Panel panel12 = this.Panel9;
		size = new System.Drawing.Size(413, 183);
		panel12.Size = size;
		this.Panel9.TabIndex = 68;
		System.Windows.Forms.Button bListar = this._BListar;
		location = new System.Drawing.Point(117, 151);
		bListar.Location = location;
		this._BListar.Name = "BListar";
		System.Windows.Forms.Button bListar2 = this._BListar;
		size = new System.Drawing.Size(80, 24);
		bListar2.Size = size;
		this._BListar.TabIndex = 65;
		this._BListar.Text = "Listar";
		this._BListar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE = this._BCambiarE;
		location = new System.Drawing.Point(11, 151);
		bCambiarE.Location = location;
		this._BCambiarE.Name = "BCambiarE";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE;
		size = new System.Drawing.Size(80, 24);
		bCambiarE2.Size = size;
		this._BCambiarE.TabIndex = 64;
		this._BCambiarE.Text = "Int./Ext.";
		this._BCambiarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(320, 151);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(80, 24);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 63;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(235, 151);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(80, 24);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 62;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(231, 151);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(80, 24);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 61;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bConfigurarE = this._BConfigurarE;
		location = new System.Drawing.Point(321, 151);
		bConfigurarE.Location = location;
		this._BConfigurarE.Name = "BConfigurarE";
		System.Windows.Forms.Button bConfigurarE2 = this._BConfigurarE;
		size = new System.Drawing.Size(80, 24);
		bConfigurarE2.Size = size;
		this._BConfigurarE.TabIndex = 58;
		this._BConfigurarE.Text = "Configurar";
		this._BConfigurarE.UseVisualStyleBackColor = true;
		this._DGVEstaciones.AllowUserToAddRows = false;
		this._DGVEstaciones.AllowUserToDeleteRows = false;
		this._DGVEstaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEstaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEstaciones = this._DGVEstaciones;
		location = new System.Drawing.Point(11, 12);
		dGVEstaciones.Location = location;
		this._DGVEstaciones.Name = "DGVEstaciones";
		this._DGVEstaciones.ReadOnly = true;
		this._DGVEstaciones.RowHeadersVisible = false;
		this._DGVEstaciones.RowHeadersWidth = 24;
		this._DGVEstaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEstaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEstaciones2 = this._DGVEstaciones;
		size = new System.Drawing.Size(388, 133);
		dGVEstaciones2.Size = size;
		this._DGVEstaciones.TabIndex = 57;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label8;
		location = new System.Drawing.Point(893, 27);
		label27.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label28 = this.Label8;
		size = new System.Drawing.Size(85, 13);
		label28.Size = size;
		this.Label8.TabIndex = 69;
		this.Label8.Text = "Numeración";
		this.Panel8.BackColor = System.Drawing.Color.Transparent;
		this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel8.Controls.Add(this._BMantenerW);
		this.Panel8.Controls.Add(this.CHDual);
		this.Panel8.Controls.Add(this.TBDestino);
		this.Panel8.Controls.Add(this.TBId);
		this.Panel8.Controls.Add(this.CHCW);
		this.Panel8.Controls.Add(this.CHConBd);
		this.Panel8.Controls.Add(this.CHMul);
		this.Panel8.Controls.Add(this.CHActiva);
		this.Panel8.Controls.Add(this.Label9);
		this.Panel8.Controls.Add(this.CBInteg);
		this.Panel8.Controls.Add(this.Label18);
		this.Panel8.Controls.Add(this._BConfigurarW);
		this.Panel8.Controls.Add(this._BModificarW);
		this.Panel8.Controls.Add(this._BCancelarW);
		this.Panel8.Controls.Add(this._BAceptarW);
		this.Panel8.Controls.Add(this.TBIdRed);
		this.Panel8.Controls.Add(this.TBIdWeb);
		this.Panel8.Controls.Add(this.Label7);
		System.Windows.Forms.Panel panel13 = this.Panel8;
		location = new System.Drawing.Point(731, 553);
		panel13.Location = location;
		this.Panel8.Name = "Panel8";
		System.Windows.Forms.Panel panel14 = this.Panel8;
		size = new System.Drawing.Size(262, 117);
		panel14.Size = size;
		this.Panel8.TabIndex = 70;
		System.Windows.Forms.Button bMantenerW = this._BMantenerW;
		location = new System.Drawing.Point(90, 85);
		bMantenerW.Location = location;
		this._BMantenerW.Name = "BMantenerW";
		System.Windows.Forms.Button bMantenerW2 = this._BMantenerW;
		size = new System.Drawing.Size(80, 24);
		bMantenerW2.Size = size;
		this._BMantenerW.TabIndex = 88;
		this._BMantenerW.Text = "Mantener";
		this._BMantenerW.UseVisualStyleBackColor = true;
		this.CHDual.AutoSize = true;
		this.CHDual.Enabled = false;
		System.Windows.Forms.CheckBox cHDual = this.CHDual;
		location = new System.Drawing.Point(114, 4);
		cHDual.Location = location;
		this.CHDual.Name = "CHDual";
		System.Windows.Forms.CheckBox cHDual2 = this.CHDual;
		size = new System.Drawing.Size(50, 17);
		cHDual2.Size = size;
		this.CHDual.TabIndex = 87;
		this.CHDual.Text = "dual";
		this.CHDual.UseVisualStyleBackColor = true;
		this.TBDestino.BackColor = System.Drawing.SystemColors.Control;
		this.TBDestino.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDestino.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDestino = this.TBDestino;
		location = new System.Drawing.Point(92, 33);
		tBDestino.Location = location;
		this.TBDestino.MaxLength = 3;
		this.TBDestino.Name = "TBDestino";
		this.TBDestino.ReadOnly = true;
		System.Windows.Forms.TextBox tBDestino2 = this.TBDestino;
		size = new System.Drawing.Size(28, 23);
		tBDestino2.Size = size;
		this.TBDestino.TabIndex = 86;
		this.TBDestino.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(92, 8);
		tBId.Location = location;
		this.TBId.MaxLength = 1;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(18, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 85;
		this.TBId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CHCW.AutoSize = true;
		this.CHCW.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHCW.Enabled = false;
		System.Windows.Forms.CheckBox cHCW = this.CHCW;
		location = new System.Drawing.Point(134, 36);
		cHCW.Location = location;
		this.CHCW.Name = "CHCW";
		System.Windows.Forms.CheckBox cHCW2 = this.CHCW;
		size = new System.Drawing.Size(120, 17);
		cHCW2.Size = size;
		this.CHCW.TabIndex = 70;
		this.CHCW.Text = "Cód. web propio";
		this.CHCW.UseVisualStyleBackColor = true;
		this.CHConBd.AutoSize = true;
		this.CHConBd.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHConBd.Enabled = false;
		System.Windows.Forms.CheckBox cHConBd = this.CHConBd;
		location = new System.Drawing.Point(175, 4);
		cHConBd.Location = location;
		this.CHConBd.Name = "CHConBd";
		System.Windows.Forms.CheckBox cHConBd2 = this.CHConBd;
		size = new System.Drawing.Size(79, 17);
		cHConBd2.Size = size;
		this.CHConBd.TabIndex = 69;
		this.CHConBd.Text = "B.D. Web";
		this.CHConBd.UseVisualStyleBackColor = true;
		this.CHMul.AutoSize = true;
		this.CHMul.Enabled = false;
		System.Windows.Forms.CheckBox cHMul = this.CHMul;
		location = new System.Drawing.Point(114, 20);
		cHMul.Location = location;
		this.CHMul.Name = "CHMul";
		System.Windows.Forms.CheckBox cHMul2 = this.CHMul;
		size = new System.Drawing.Size(69, 17);
		cHMul2.Size = size;
		this.CHMul.TabIndex = 68;
		this.CHMul.Text = "Múltiple";
		this.CHMul.UseVisualStyleBackColor = true;
		this.CBInteg.BackColor = System.Drawing.SystemColors.Window;
		this.CBInteg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBInteg.Enabled = false;
		this.CBInteg.FormattingEnabled = true;
		this.CBInteg.Items.AddRange(new object[11]
		{
			"", "con Barnafi", "con Barnafi-Pdf", "con H. C.", "con Kopland", "con Rayen", "con Rayen PreP.", "con Trakcare", "con Sismeden", "con Labocenter",
			"con Planilla Local"
		});
		System.Windows.Forms.ComboBox cBInteg = this.CBInteg;
		location = new System.Drawing.Point(96, 58);
		cBInteg.Location = location;
		this.CBInteg.Name = "CBInteg";
		System.Windows.Forms.ComboBox cBInteg2 = this.CBInteg;
		size = new System.Drawing.Size(144, 21);
		cBInteg2.Size = size;
		this.CBInteg.TabIndex = 67;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label18;
		location = new System.Drawing.Point(21, 62);
		label29.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label30 = this.Label18;
		size = new System.Drawing.Size(72, 13);
		label30.Size = size;
		this.Label18.TabIndex = 65;
		this.Label18.Text = "Integración";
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
		this.TBFechaI.BackColor = System.Drawing.SystemColors.Control;
		this.TBFechaI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFechaI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFechaI = this.TBFechaI;
		location = new System.Drawing.Point(38, 18);
		tBFechaI.Location = location;
		this.TBFechaI.MaxLength = 10;
		this.TBFechaI.Name = "TBFechaI";
		this.TBFechaI.ReadOnly = true;
		System.Windows.Forms.TextBox tBFechaI2 = this.TBFechaI;
		size = new System.Drawing.Size(82, 23);
		tBFechaI2.Size = size;
		this.TBFechaI.TabIndex = 57;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label16;
		location = new System.Drawing.Point(33, 3);
		label31.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label32 = this.Label16;
		size = new System.Drawing.Size(93, 13);
		label32.Size = size;
		this.Label16.TabIndex = 56;
		this.Label16.Text = "Fecha de Inicio";
		System.Windows.Forms.Button bModificarF = this._BModificarF;
		location = new System.Drawing.Point(45, 90);
		bModificarF.Location = location;
		this._BModificarF.Name = "BModificarF";
		System.Windows.Forms.Button bModificarF2 = this._BModificarF;
		size = new System.Drawing.Size(68, 24);
		bModificarF2.Size = size;
		this._BModificarF.TabIndex = 218;
		this._BModificarF.Text = "Modificar";
		this._BModificarF.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarF = this._BCancelarF;
		location = new System.Drawing.Point(78, 90);
		bCancelarF.Location = location;
		this._BCancelarF.Name = "BCancelarF";
		System.Windows.Forms.Button bCancelarF2 = this._BCancelarF;
		size = new System.Drawing.Size(68, 24);
		bCancelarF2.Size = size;
		this._BCancelarF.TabIndex = 217;
		this._BCancelarF.Text = "Cancelar";
		this._BCancelarF.UseVisualStyleBackColor = true;
		this._BCancelarF.Visible = false;
		System.Windows.Forms.Button bAceptarF = this._BAceptarF;
		location = new System.Drawing.Point(7, 90);
		bAceptarF.Location = location;
		this._BAceptarF.Name = "BAceptarF";
		System.Windows.Forms.Button bAceptarF2 = this._BAceptarF;
		size = new System.Drawing.Size(68, 24);
		bAceptarF2.Size = size;
		this._BAceptarF.TabIndex = 216;
		this._BAceptarF.Text = "Aceptar";
		this._BAceptarF.UseVisualStyleBackColor = true;
		this._BAceptarF.Visible = false;
		this.PInicio.BackColor = System.Drawing.Color.Transparent;
		this.PInicio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PInicio.Controls.Add(this.DTPFechaT);
		this.PInicio.Controls.Add(this._BLimpiar);
		this.PInicio.Controls.Add(this.TBFechaT);
		this.PInicio.Controls.Add(this.Label1);
		this.PInicio.Controls.Add(this._BFechaI);
		this.PInicio.Controls.Add(this._BModificarF);
		this.PInicio.Controls.Add(this._BCancelarF);
		this.PInicio.Controls.Add(this.Label16);
		this.PInicio.Controls.Add(this._BAceptarF);
		this.PInicio.Controls.Add(this.DTPFechaI);
		this.PInicio.Controls.Add(this.TBFechaI);
		System.Windows.Forms.Panel pInicio = this.PInicio;
		location = new System.Drawing.Point(13, 127);
		pInicio.Location = location;
		this.PInicio.Name = "PInicio";
		System.Windows.Forms.Panel pInicio2 = this.PInicio;
		size = new System.Drawing.Size(158, 123);
		pInicio2.Size = size;
		this.PInicio.TabIndex = 184;
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(9, 59);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(105, 21);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 224;
		this.DTPFechaT.Visible = false;
		this._BLimpiar.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(128, 58);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(18, 22);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 223;
		this._BLimpiar.Text = "x";
		this._BLimpiar.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BLimpiar.UseVisualStyleBackColor = true;
		this._BLimpiar.Visible = false;
		this.TBFechaT.BackColor = System.Drawing.SystemColors.Control;
		this.TBFechaT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFechaT.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFechaT = this.TBFechaT;
		location = new System.Drawing.Point(38, 59);
		tBFechaT.Location = location;
		this.TBFechaT.MaxLength = 10;
		this.TBFechaT.Name = "TBFechaT";
		this.TBFechaT.ReadOnly = true;
		System.Windows.Forms.TextBox tBFechaT2 = this.TBFechaT;
		size = new System.Drawing.Size(82, 23);
		tBFechaT2.Size = size;
		this.TBFechaT.TabIndex = 222;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label1;
		location = new System.Drawing.Point(25, 44);
		label33.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label34 = this.Label1;
		size = new System.Drawing.Size(109, 13);
		label34.Size = size;
		this.Label1.TabIndex = 221;
		this.Label1.Text = "Fecha de Término";
		this._BFechaI.BackColor = System.Drawing.Color.LightYellow;
		this._BFechaI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFechaI = this._BFechaI;
		location = new System.Drawing.Point(118, 17);
		bFechaI.Location = location;
		this._BFechaI.Name = "BFechaI";
		System.Windows.Forms.Button bFechaI2 = this._BFechaI;
		size = new System.Drawing.Size(28, 25);
		bFechaI2.Size = size;
		this._BFechaI.TabIndex = 220;
		this._BFechaI.Text = "...";
		this._BFechaI.UseVisualStyleBackColor = false;
		this._BFechaI.Visible = false;
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(9, 19);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(105, 21);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 219;
		this.DTPFechaI.Visible = false;
		this.Label17.AutoSize = true;
		this.Label17.BackColor = System.Drawing.Color.Transparent;
		this.Label17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label17;
		location = new System.Drawing.Point(740, 545);
		label35.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label36 = this.Label17;
		size = new System.Drawing.Size(82, 13);
		label36.Size = size;
		this.Label17.TabIndex = 185;
		this.Label17.Text = "Interacción";
		System.Windows.Forms.Button bSoportar = this._BSoportar;
		location = new System.Drawing.Point(100, 254);
		bSoportar.Location = location;
		this._BSoportar.Name = "BSoportar";
		System.Windows.Forms.Button bSoportar2 = this._BSoportar;
		size = new System.Drawing.Size(72, 24);
		bSoportar2.Size = size;
		this._BSoportar.TabIndex = 219;
		this._BSoportar.Text = "Soporte";
		this._BSoportar.UseVisualStyleBackColor = true;
		this._BSoportar.Visible = false;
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
		this.TabControl1.Controls.Add(this.TabPage3);
		this.TabControl1.Controls.Add(this.TabPage4);
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(727, 252);
		tabControl3.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		size = new System.Drawing.Size(270, 293);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 225;
		this.TabPage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TabPage3.Controls.Add(this._BModificarDAO);
		this.TabPage3.Controls.Add(this._DGVOrden);
		this.TabPage3.Controls.Add(this._BCancelarDAO);
		this.TabPage3.Controls.Add(this._BAceptarDAO);
		System.Windows.Forms.TabPage tabPage13 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage13.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage14 = this.TabPage3;
		padding = new System.Windows.Forms.Padding(3);
		tabPage14.Padding = padding;
		System.Windows.Forms.TabPage tabPage15 = this.TabPage3;
		size = new System.Drawing.Size(262, 267);
		tabPage15.Size = size;
		this.TabPage3.TabIndex = 0;
		this.TabPage3.Text = "Datos de la Orden";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.TabPage4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TabPage4.Controls.Add(this._BModificarDAP);
		this.TabPage4.Controls.Add(this._BCancelarDAP);
		this.TabPage4.Controls.Add(this._DGVPaciente);
		this.TabPage4.Controls.Add(this._BAceptarDAP);
		System.Windows.Forms.TabPage tabPage16 = this.TabPage4;
		location = new System.Drawing.Point(4, 22);
		tabPage16.Location = location;
		this.TabPage4.Name = "TabPage4";
		System.Windows.Forms.TabPage tabPage17 = this.TabPage4;
		padding = new System.Windows.Forms.Padding(3);
		tabPage17.Padding = padding;
		System.Windows.Forms.TabPage tabPage18 = this.TabPage4;
		size = new System.Drawing.Size(262, 267);
		tabPage18.Size = size;
		this.TabPage4.TabIndex = 1;
		this.TabPage4.Text = "Datos del Paciente";
		this.TabPage4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bMantener = this._BMantener;
		location = new System.Drawing.Point(12, 254);
		bMantener.Location = location;
		this._BMantener.Name = "BMantener";
		System.Windows.Forms.Button bMantener2 = this._BMantener;
		size = new System.Drawing.Size(72, 24);
		bMantener2.Size = size;
		this._BMantener.TabIndex = 226;
		this._BMantener.Text = "Imágenes";
		this._BMantener.UseVisualStyleBackColor = true;
		this._BMantener.Visible = false;
		this.CHPre.AutoSize = true;
		this.CHPre.Enabled = false;
		System.Windows.Forms.CheckBox cHPre = this.CHPre;
		location = new System.Drawing.Point(215, 458);
		cHPre.Location = location;
		this.CHPre.Name = "CHPre";
		System.Windows.Forms.CheckBox cHPre2 = this.CHPre;
		size = new System.Drawing.Size(60, 17);
		cHPre2.Size = size;
		this.CHPre.TabIndex = 82;
		this.CHPre.Text = "preV2";
		this.CHPre.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMantener);
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this._BSoportar);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.PInicio);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.Panel8);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.LEstaciones);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Panel9);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Panel7);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Panel6);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu51_ParametrizacionSistema";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Parametrización del Sistema]";
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this._TCPeriodos.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVPeriodosM).EndInit();
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVPeriodosA).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVOrden).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPaciente).EndInit();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.Panel7.ResumeLayout(false);
		this.Panel7.PerformLayout();
		this.GBNumeracion.ResumeLayout(false);
		this.GBNumeracion.PerformLayout();
		this.GBOrden.ResumeLayout(false);
		this.GBOrden.PerformLayout();
		this.Panel4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVCorrelativos).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.Panel6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVEspecificos).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.TabControl2.ResumeLayout(false);
		this.TabPage5.ResumeLayout(false);
		this.TabPage5.PerformLayout();
		this.TabPage6.ResumeLayout(false);
		this.TabPage6.PerformLayout();
		this.Panel9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVEstaciones).EndInit();
		this.Panel8.ResumeLayout(false);
		this.Panel8.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.PInicio.ResumeLayout(false);
		this.PInicio.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage3.ResumeLayout(false);
		this.TabPage4.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ConfiguracionLocal_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Parametrización del Sistema]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Parametrización del Sistema]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		mes[1] = "Enero";
		mes[2] = "Febrero";
		mes[3] = "Marzo";
		mes[4] = "Abril";
		mes[5] = "Mayo";
		mes[6] = "Junio";
		mes[7] = "Julio";
		mes[8] = "Agosto";
		mes[9] = "Septiembre";
		mes[10] = "Octubre";
		mes[11] = "Noviembre";
		mes[12] = "Diciembre";
		elemento[1] = "Centro";
		elemento[2] = "Sección";
		elemento[3] = "SubSección";
		elemento[4] = "Categoría";
		elemento[5] = "Programa";
		elemento[6] = "Previsión";
		elemento[7] = "Médico";
		elemento[8] = "Servicio";
		elemento[9] = "Sector";
		elemento[10] = "Convenio";
		LEstado.Text = Class4.FVencimiento();
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		LeerEstaciones();
		LeerPeriodos();
		LeerParametrizacionN();
		LeerParametrizacionI();
		TBFechaI.Text = Class4.FechaInicio();
		LeerDatosPaciente();
		LeerDatosOrden();
		LeerCorrelativos();
		if (admin)
		{
			BCeder.Visible = true;
		}
		else
		{
			BCeder.Visible = false;
		}
		if (admin)
		{
			BAnular.Visible = true;
		}
		else
		{
			BAnular.Visible = false;
		}
		if (soporte)
		{
			BReset.Visible = true;
		}
		else
		{
			BReset.Visible = false;
		}
		if (admin)
		{
			BModificarC.Visible = true;
		}
		else
		{
			BModificarC.Visible = false;
		}
		if (admin)
		{
			BModificarW.Visible = true;
		}
		else
		{
			BModificarW.Visible = false;
		}
		if (admin)
		{
			BMantenerW.Visible = true;
		}
		else
		{
			BMantenerW.Visible = false;
		}
		if (admin)
		{
			BConfigurarW.Visible = true;
		}
		else
		{
			BConfigurarW.Visible = false;
		}
		if (admin)
		{
			BModificarF.Visible = true;
		}
		else
		{
			BModificarF.Visible = false;
		}
		if (admin)
		{
			BConfigurarE.Visible = true;
		}
		else
		{
			BConfigurarE.Visible = false;
		}
		if (admin)
		{
			BModificarE.Visible = true;
		}
		else
		{
			BModificarE.Visible = false;
		}
		if (soporte)
		{
			BSoportar.Visible = true;
		}
		else
		{
			BSoportar.Visible = false;
		}
		if (soporte)
		{
			BAnular.Text = "Extender";
		}
		else
		{
			BAnular.Text = "Anular";
		}
		if (admin | soporte)
		{
			BMantener.Visible = true;
		}
		else
		{
			BMantener.Visible = false;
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

	private void ParamSistema_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(TSSLUsuario.Text, MyProject.Forms.Menu00_Base.TSSLUsuario.Text, TextCompare: false) != 0)
		{
			TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
			perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
			admin = Class4.EsAdmin(TSSLUsuario.Text);
			LeerAtributos(perfil);
		}
		TBCliente.Text = MyProject.Forms.Menu00_Base.LCliente.Text;
	}

	public void Refrescar()
	{
		LeerEstaciones();
		LeerPeriodos();
		LeerParametrizacionN();
		LeerParametrizacionI();
		LeerCorrelativos();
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

	private void BActivar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(BAnular.Text, "Anular", TextCompare: false) == 0)
		{
		}
		if (Operators.CompareString(BAnular.Text, "Extender", TextCompare: false) != 0)
		{
			return;
		}
		string text = SerieDeServidor();
		string text2 = TBCliente.Text + text;
		int num = 0;
		int num2 = 1;
		int length = text2.Length;
		int num3 = 1;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = length;
				if (num4 > num5)
				{
					break;
				}
				num += Strings.Asc(Strings.Mid(text2, num3, 1));
				if (num2 < 10000000)
				{
					num2 *= Strings.Asc(Strings.Mid(text2, num3, 1));
				}
				num3++;
			}
			string str = Strings.Left(Strings.Format(num2), 3) + Strings.Right(Strings.Format(num, "000"), 3);
			string str2 = "00-00-00";
			string text3 = Strings.Mid(str, 1, 1) + Strings.Mid(str2, 7, 1) + Strings.Mid(str, 2, 1) + Strings.Mid(str2, 4, 1) + Strings.Mid(str, 3, 1) + Strings.Mid(str2, 1, 1) + Strings.Mid(str, 4, 1) + Strings.Mid(str2, 8, 1) + Strings.Mid(str, 5, 1) + Strings.Mid(str2, 5, 1) + Strings.Mid(str, 6, 1) + Strings.Mid(str2, 2, 1);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE parametrosgloL SET laboratorio= '" + TBCliente.Text + "', licencia= '" + text3 + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LEstado.Text = "00.00.0000";
		}
	}

	private void BCrearS_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(Strings.Mid(perfil, 1, 1), "1", TextCompare: false) != 0)
				{
					return;
				}
				if (Operators.CompareString(LTab.Text, "M", TextCompare: false) == 0)
				{
					int num2 = default;
					int num = default;
					if (DGVPeriodosM.Rows.Count == 0)
					{
						if (Information.IsDate(TBFechaI.Text))
						{
							num = Conversions.ToInteger(Strings.Mid(TBFechaI.Text, 4, 2));
							num2 = Conversions.ToInteger(Strings.Mid(TBFechaI.Text, 7, 4));
						}
						else
						{
							num = DateAndTime.Now.Month;
							num2 = DateAndTime.Now.Year;
						}
					}
					else
					{
						int num3 = DGVPeriodosM.Rows.Count - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							num = Array.IndexOf((Array)mes, RuntimeHelpers.GetObjectValue(DGVPeriodosM.Rows[num4].Cells[0].Value));
							num2 = Conversions.ToInteger(DGVPeriodosM.Rows[num4].Cells[1].Value);
							num4++;
						}
						num++;
						if (num == 13)
						{
							num = 1;
							num2++;
						}
					}
					string text = num2.ToString("0000") + num.ToString("00");
					if (MessageBox.Show("Crear siguiente Periodo mensual " + mes[num] + " " + num2 + " para el Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						if (servidorlab.Contains("SQL"))
						{
							OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
							string cmdText = "CREATE TABLE logsL" + text + " (fecha NvarChar(15), hora NVarChar(5), accion NVarChar(100), detalle NVarChar(500), unico Int, linea SmallInt, usuario NVarChar(5), estacion NVarChar(5), version NVarChar(10), secuencia Int, eliminacion NVarChar(25))";
							oleDbConnection.Open();
							OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand.ExecuteNonQuery();
							cmdText = "CREATE TABLE ordenesL" + text + " (idpaciente BigInt, fatencion BigInt, fh3d NVarChar(28), fecha NVarChar(10), unico BigInt, orden BigInt NOT NULL DEFAULT 0, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), cuenta NVarChar(15), obs NVarChar(50), urgente SmallInt, estado NVarChar(10), examenes SmallInt, validados SmallInt, transmitidos SmallInt, indiceweb Int, indiceweb2 Int, elemento16 NVarChar(5), lista SmallInt, eliminacion NVarChar(25))";
							oleDbCommand.CommandText = cmdText;
							oleDbCommand.ExecuteNonQuery();
							cmdText = "CREATE TABLE peticionesL" + text + " (unico BigInt, linea SmallInt, examen NvarChar(15), obs NVarChar(50), muestra NVarChar(5), estado NVarChar(15), impreso SmallInt, transmitido SmallInt, costo BigInt, pago BigInt, forma NVarChar(5), prestador NVarChar(5), documento NVarChar(50), fpago NVarChar(12), registro NVarChar(50), alterado SmallInt, lineas SmallInt, ";
							cmdText += "resultado1 NVarChar(250), resultado2 NVarChar(250), resultado3 NVarChar(250), resultado4 NVarChar(250), resultado5 NVarChar(250), resultado6 NVarChar(250), resultado7 NVarChar(250), resultado8 NVarChar(250), resultado9 NVarChar(250), resultado10 NVarChar(250), ";
							cmdText += "resultado11 NVarChar(250), resultado12 NVarChar(250), resultado13 NVarChar(250), resultado14 NVarChar(250), resultado15 NVarChar(250), resultado16 NVarChar(250), resultado17 NVarChar(250), resultado18 NVarChar(250), resultado19 NVarChar(250), resultado20 NVarChar(250), ";
							cmdText += "resultado21 NVarChar(250), resultado22 NVarChar(250), resultado23 NVarChar(250), resultado24 NVarChar(250), resultado25 NVarChar(250), resultado26 NVarChar(250), resultado27 NVarChar(250), resultado28 NVarChar(250), resultado29 NVarChar(250), resultado30 NVarChar(250), ";
							cmdText += "resultado31 NVarChar(250), resultado32 NVarChar(250), resultado33 NVarChar(250), resultado34 NVarChar(250), resultado35 NVarChar(250), resultado36 NVarChar(250), resultado37 NVarChar(250), resultado38 NVarChar(250), resultado39 NVarChar(250), resultado40 NVarChar(250), ";
							cmdText += "resultado41 NVarChar(250), resultado42 NVarChar(250), resultado43 NVarChar(250), resultado44 NVarChar(250), resultado45 NVarChar(250), resultado46 NVarChar(250), resultado47 NVarChar(250), resultado48 NVarChar(250), resultado49 NVarChar(250), resultado50 NVarChar(250), etiquetas NVarChar(100), condicion NVarChar(15), eliminacion NVarChar(25))";
							oleDbCommand.CommandText = cmdText;
							oleDbCommand.ExecuteNonQuery();
							cmdText = "CREATE TABLE instanciaslogL" + text + " (fecha NVarChar(15), linea SmallInt, unico BigInt, instancia SmallInt, agente NVarChar(5), accion NVarChar(25), registro NVarChar(250), secuencia Int)";
							oleDbCommand.CommandText = cmdText;
							oleDbCommand.ExecuteNonQuery();
							DGVPeriodosM.Rows.Add(mes[num], num2.ToString());
						}
						if (servidorlab.Contains("Jet"))
						{
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							string cmdText2 = "CREATE TABLE logsL" + text + " (fecha CHAR(15), hora CHAR(5), accion CHAR(100), detalle CHAR(255), unico INT, linea BYTE, usuario CHAR(5), estacion CHAR(5), version CHAR(10), secuencia BYTE, eliminacion CHAR(25))";
							oleDbConnection2.Open();
							OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbCommand2.ExecuteNonQuery();
							cmdText2 = "CREATE TABLE ordenesL" + text + " (idpaciente INT, fatencion INT, fh3d CHAR(28), fecha CHAR(10), unico INT, orden INT, elemento1 CHAR(5), elemento5 CHAR(5), elemento6 CHAR(5), elemento7 CHAR(5), elemento8 CHAR(5),elemento9 CHAR(5), elemento10 CHAR(5), cuenta CHAR(15), obs CHAR(50), urgente BYTE, estado CHAR(10), examenes BYTE, validados BYTE, transmitidos BYTE, indiceweb INT, indiceweb2 INT, elemento16 CHAR(5), lista BYTE, eliminacion CHAR(25))";
							oleDbCommand2.CommandText = cmdText2;
							oleDbCommand2.ExecuteNonQuery();
							cmdText2 = "CREATE TABLE instanciaslogL" + text + " (fecha CHAR(15), linea BYTE, unico INT, instancia BYTE, agente CHAR(5), accion CHAR(25), registro CHAR(250), secuencia INT)";
							oleDbCommand2.CommandText = cmdText2;
							oleDbCommand2.ExecuteNonQuery();
							MessageBox.Show("peticionesL" + text + " debe ser creada manualmente!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							DGVPeriodosM.Rows.Add(mes[num], num2.ToString());
						}
					}
				}
				if (Operators.CompareString(LTab.Text, "A", TextCompare: false) != 0)
				{
					return;
				}
				int num7 = default;
				if (DGVPeriodosA.Rows.Count == 0)
				{
					num7 = DateAndTime.Now.Year;
				}
				else
				{
					int num8 = DGVPeriodosA.Rows.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num6 = num8;
						if (num10 > num6)
						{
							break;
						}
						num7 = Conversions.ToInteger(DGVPeriodosA.Rows[num9].Cells[0].Value);
						num9++;
					}
					num7++;
				}
				string text2 = num7.ToString("0000");
				if (MessageBox.Show("Crear siguiente Periodo anual " + text2 + " para el Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && servidorlab.Contains("SQL"))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					string cmdText3 = "CREATE TABLE ordenesL" + text2 + " (diario BigInt, semanal BigInt, mensual BigInt, anual BigInt, unico BigInt, gdiario BigInt, gsemanal BigInt, gmensual BigInt, ganual BigInt, gunico BigInt, externo BigInt, manual BigInt, dd SmallInt, mm SmallInt, aa Int, idpaciente BigInt, tabla NVarchar(6), fabsoluta BigInt)";
					oleDbConnection3.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbCommand3.ExecuteNonQuery();
					DGVPeriodosA.Rows.Add(text2);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al crear periodo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BCrearP_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(Strings.Mid(perfil, 1, 1), "1", TextCompare: false) != 0)
			{
				return;
			}
			if (Operators.CompareString(LTab.Text, "M", TextCompare: false) == 0)
			{
				MyProject.Forms.Ventana_Periodos.TBPeriodo.Text = "";
				MyProject.Forms.Ventana_Periodos.TBAlcance.Text = LTab.Text;
				MyProject.Forms.Ventana_Periodos.ShowDialog();
				if (Operators.CompareString(MyProject.Forms.Ventana_Periodos.TBPeriodo.Text, "", TextCompare: false) != 0)
				{
					string text = MyProject.Forms.Ventana_Periodos.TBPeriodo.Text;
					int num = Conversions.ToInteger(Strings.Mid(text, 1, 4));
					int num2 = Conversions.ToInteger(Strings.Mid(text, 5, 2));
					if (servidorlab.Contains("SQL"))
					{
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						string cmdText = "CREATE TABLE logsL" + text + " (fecha NvarChar(15), hora NVarChar(5), accion NVarChar(100), detalle NVarChar(500), unico Int, linea SmallInt, usuario NVarChar(5), estacion NVarChar(5), version NVarChar(10), secuencia Int, eliminacion NVarChar(25))";
						oleDbConnection.Open();
						OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbCommand.ExecuteNonQuery();
						cmdText = "CREATE TABLE ordenesL" + text + " (idpaciente BigInt, fatencion BigInt, fh3d NVarChar(28), fecha NVarChar(10), unico BigInt, orden BigInt NOT NULL DEFAULT 0, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), cuenta NVarChar(15), obs NVarChar(50), urgente SmallInt, estado NVarChar(10), examenes SmallInt, validados SmallInt, transmitidos SmallInt, indiceweb Int, indiceweb2 Int, elemento16 NVarChar(5), lista SmallInt, eliminacion NVarChar(25))";
						oleDbCommand.CommandText = cmdText;
						oleDbCommand.ExecuteNonQuery();
						cmdText = "CREATE TABLE peticionesL" + text + " (unico BigInt, linea SmallInt, examen NvarChar(15), obs NVarChar(50), muestra NVarChar(5), estado NVarChar(15), impreso SmallInt, transmitido SmallInt, costo BigInt, pago BigInt, forma NVarChar(5), prestador NVarChar(5), documento NVarChar(50), fpago NVarChar(12), registro NVarChar(50), alterado SmallInt, lineas SmallInt, ";
						cmdText += "resultado1 NVarChar(250), resultado2 NVarChar(250), resultado3 NVarChar(250), resultado4 NVarChar(250), resultado5 NVarChar(250), resultado6 NVarChar(250), resultado7 NVarChar(250), resultado8 NVarChar(250), resultado9 NVarChar(250), resultado10 NVarChar(250), ";
						cmdText += "resultado11 NVarChar(250), resultado12 NVarChar(250), resultado13 NVarChar(250), resultado14 NVarChar(250), resultado15 NVarChar(250), resultado16 NVarChar(250), resultado17 NVarChar(250), resultado18 NVarChar(250), resultado19 NVarChar(250), resultado20 NVarChar(250), ";
						cmdText += "resultado21 NVarChar(250), resultado22 NVarChar(250), resultado23 NVarChar(250), resultado24 NVarChar(250), resultado25 NVarChar(250), resultado26 NVarChar(250), resultado27 NVarChar(250), resultado28 NVarChar(250), resultado29 NVarChar(250), resultado30 NVarChar(250), ";
						cmdText += "resultado31 NVarChar(250), resultado32 NVarChar(250), resultado33 NVarChar(250), resultado34 NVarChar(250), resultado35 NVarChar(250), resultado36 NVarChar(250), resultado37 NVarChar(250), resultado38 NVarChar(250), resultado39 NVarChar(250), resultado40 NVarChar(250), ";
						cmdText += "resultado41 NVarChar(250), resultado42 NVarChar(250), resultado43 NVarChar(250), resultado44 NVarChar(250), resultado45 NVarChar(250), resultado46 NVarChar(250), resultado47 NVarChar(250), resultado48 NVarChar(250), resultado49 NVarChar(250), resultado50 NVarChar(250), etiquetas NVarChar(100), condicion NVarChar(15), eliminacion NVarChar(25))";
						oleDbCommand.CommandText = cmdText;
						oleDbCommand.ExecuteNonQuery();
						cmdText = "CREATE TABLE instanciaslogL" + text + " (fecha NVarChar(15), linea SmallInt, unico BigInt, instancia SmallInt, agente NVarChar(5), accion NVarChar(25), registro NVarChar(250), secuencia Int)";
						oleDbCommand.CommandText = cmdText;
						oleDbCommand.ExecuteNonQuery();
						LeerPeriodos();
					}
					if (servidorlab.Contains("Jet"))
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						string cmdText2 = "CREATE TABLE logsL" + text + " (fecha CHAR(15), hora CHAR(5), accion CHAR(100), detalle CHAR(255), unico INT, linea BYTE, usuario CHAR(5), estacion CHAR(5), version CHAR(10), secuencia BYTE, eliminacion CHAR(25))";
						oleDbConnection2.Open();
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbCommand2.ExecuteNonQuery();
						cmdText2 = "CREATE TABLE ordenesL" + text + " (idpaciente INT, fatencion INT, fh3d CHAR(28), fecha CHAR(10), unico INT, orden INT, elemento1 CHAR(5), elemento5 CHAR(5), elemento6 CHAR(5), elemento7 CHAR(5), elemento8 CHAR(5),elemento9 CHAR(5), elemento10 CHAR(5), cuenta CHAR(15), obs CHAR(50), urgente BYTE, estado CHAR(10), examenes BYTE, validados BYTE, transmitidos BYTE, indiceweb INT, indiceweb2 INT, elemento16 CHAR(5), lista BYTE, eliminacion CHAR(25))";
						oleDbCommand2.CommandText = cmdText2;
						oleDbCommand2.ExecuteNonQuery();
						cmdText2 = "CREATE TABLE instanciaslogL" + text + " (fecha CHAR(15), linea BYTE, unico INT, instancia BYTE, agente CHAR(5), accion CHAR(25), registro CHAR(250), secuencia INT)";
						oleDbCommand2.CommandText = cmdText2;
						oleDbCommand2.ExecuteNonQuery();
						MessageBox.Show("peticionesL" + text + " debe ser creada manualmente!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			if (Operators.CompareString(LTab.Text, "A", TextCompare: false) != 0)
			{
				return;
			}
			MyProject.Forms.Ventana_Periodos.TBPeriodo.Text = "";
			MyProject.Forms.Ventana_Periodos.TBAlcance.Text = LTab.Text;
			MyProject.Forms.Ventana_Periodos.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.Ventana_Periodos.TBPeriodo.Text, "", TextCompare: false) != 0)
			{
				string text2 = MyProject.Forms.Ventana_Periodos.TBAa.Text;
				if (servidorlab.Contains("SQL"))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					string cmdText3 = "CREATE TABLE ordenesL" + text2 + " (diario BigInt, semanal BigInt, mensual BigInt, anual BigInt, unico BigInt, gdiario BigInt, gsemanal BigInt, gmensual BigInt, ganual BigInt, gunico BigInt, externo BigInt, manual BigInt, dd SmallInt, mm SmallInt, aa Int, idpaciente BigInt, tabla NVarchar(6), fabsoluta BigInt)";
					oleDbConnection3.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbCommand3.ExecuteNonQuery();
					LeerPeriodos();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al crear periodo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BReset_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("ReIniciar Correlativos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "DELETE FROM correlativosL WHERE tipo= 'U' OR tipo= 'D' OR tipo= 'M' OR tipo= 'A' OR tipo= 'GU' OR tipo= 'GD' OR tipo= 'GM' OR tipo= 'GA'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			MessageBox.Show("Acción realizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BCambiarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(LEstaciones.Text, "Estaciones de Trabajo en Red", TextCompare: false) == 0)
		{
			LEstaciones.Text = "Estaciones de Trabajo Autónomas";
			BConfigurarE.Enabled = false;
			modored = false;
		}
		else
		{
			LEstaciones.Text = "Estaciones de Trabajo en Red";
			BConfigurarE.Enabled = true;
			modored = true;
		}
		LeerEstaciones();
	}

	private void BListar_Click(object sender, EventArgs e)
	{
		string text = "estaciones.lab";
		string text2 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text2 = "c:\\nobel1.0";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text2 = "c:\\neolab2.0";
		}
		StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text);
		checked
		{
			int num = DGVEstaciones.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				streamWriter.WriteLine(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Right: (!Operators.ConditionalCompareObjectEqual(DGVEstaciones.Rows[num2].Cells[2].Value, true, TextCompare: false)) ? "" : " [SRV]", Left: Operators.ConcatenateObject(Operators.ConcatenateObject(DGVEstaciones.Rows[num2].Cells[0].Value, '\t'), DGVEstaciones.Rows[num2].Cells[1].Value)), '\t'), '\t'), DGVEstaciones.Rows[num2].Cells[3].Value), '\t'), DGVEstaciones.Rows[num2].Cells[4].Value));
				num2++;
			}
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			MessageBox.Show("archivo '" + text2 + "\\" + text + "' generado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BModificarC_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesC();
		HabilitarTextosC();
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesE();
		HabilitarTextosE();
	}

	private void BModificarN_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesN();
		HabilitarTextosN();
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesI();
		HabilitarTextosI();
		DGVEspecificos.Focus();
	}

	private void BModificarW_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesW();
		HabilitarTextosW();
		TBIdWeb.Focus();
	}

	private void BModificarDAO_Click(object sender, EventArgs e)
	{
		modificandoDAO = true;
		DGVOrden.ReadOnly = false;
		BModificarDAO.Visible = false;
		BAceptarDAO.Visible = true;
		BCancelarDAO.Visible = true;
	}

	private void BModificarDAP_Click(object sender, EventArgs e)
	{
		modificandoDAP = true;
		DGVPaciente.ReadOnly = false;
		BModificarDAP.Visible = false;
		BAceptarDAP.Visible = true;
		BCancelarDAP.Visible = true;
	}

	private void BModificarF_Click(object sender, EventArgs e)
	{
		if (Information.IsDate(TBFechaI.Text))
		{
			DTPFechaI.Value = Conversions.ToDate(TBFechaI.Text);
		}
		if (Information.IsDate(TBFechaT.Text))
		{
			DTPFechaT.Value = Conversions.ToDate(TBFechaT.Text);
		}
		TBFechaI.Visible = false;
		TBFechaT.Visible = false;
		DTPFechaI.Visible = true;
		DTPFechaT.Visible = true;
		BFechaI.Visible = true;
		BLimpiar.Visible = true;
		BModificarF.Visible = false;
		BLimpiar.Visible = true;
		BAceptarF.Visible = true;
		BCancelarF.Visible = true;
	}

	private void BAceptarC_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = DGVCorrelativos.Rows.Count - 1;
				int num2 = 0;
				string cmdText = default;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[1].Value, DGVCorrelativos.Rows[num2].Cells[4].Value, TextCompare: false))) && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVCorrelativos.Rows[num2].Cells[1].Value)))
					{
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "G.Diario", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GD' AND dd= "), DGVCorrelativos.Rows[num2].Cells[5].Value), " AND mm= "), DGVCorrelativos.Rows[num2].Cells[6].Value), " AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value), " AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "G.Semanal", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GS' AND ss= "), DGVCorrelativos.Rows[num2].Cells[6].Value), " AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value), " AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "G.Mensual", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GM' AND mm= "), DGVCorrelativos.Rows[num2].Cells[6].Value), " AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value), " AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "G.Anual", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GA' AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value), " AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "G.Unico", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GU' AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Diario", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'GD' AND dd= "), DGVCorrelativos.Rows[num2].Cells[5].Value), " AND mm= "), DGVCorrelativos.Rows[num2].Cells[6].Value), " AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Semanal", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'S' AND ss= "), Strings.Mid(Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[2].Value), 1, 2)), " AND aa= "), Strings.Mid(Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[2].Value), 4, 4)));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Mensual", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'M' AND mm= "), Strings.Mid(Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[2].Value), 1, 2)), " AND aa= "), Strings.Mid(Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[2].Value), 4, 4)));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Anual", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'A' AND aa= "), DGVCorrelativos.Rows[num2].Cells[7].Value));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Unico", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'U'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Paciente", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'P' AND elemento= '"), Class4.CodigoDe("E1", Conversions.ToString(DGVCorrelativos.Rows[num2].Cells[3].Value))), "'"));
						}
						if (Operators.ConditionalCompareObjectEqual(DGVCorrelativos.Rows[num2].Cells[0].Value, "Interno", TextCompare: false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE correlativosL SET correlativo= ", DGVCorrelativos.Rows[num2].Cells[1].Value), " WHERE tipo= 'N' AND elemento= '"), DGVCorrelativos.Rows[num2].Cells[3].Value), "'"));
						}
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						oleDbConnection.Close();
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Modificar Correlativos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			InHabilitarTextosC();
			HabilitarBotonesC();
			Class4.ActivarCambio();
		}
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (modored)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					oleDbConnection.Open();
					int num = DGVEstaciones.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVEstaciones.Rows[num2].Cells[1].Value, DGVEstaciones.Rows[num2].Cells[7].Value, TextCompare: false))))
						{
							string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE parametroslocL SET descripcion= '", DGVEstaciones.Rows[num2].Cells[1].Value), "' WHERE estacion= '"), DGVEstaciones.Rows[num2].Cells[0].Value), "'"));
							OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						}
						num2++;
					}
					oleDbConnection.Close();
					string text = "";
					int num5 = DGVEstaciones.Rows.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVEstaciones.Rows[num6].Cells[2].Value, true, TextCompare: false), Operators.CompareObjectEqual(DGVEstaciones.Rows[num6].Cells[8].Value, false, TextCompare: false))) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("El nuevo Servidor será la estación ", DGVEstaciones.Rows[num6].Cells[0].Value), " ?")), "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
						{
							text = Conversions.ToString(DGVEstaciones.Rows[num6].Cells[0].Value);
						}
						num6++;
					}
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						string text2 = "";
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE parametrosgloL SET servidor= '" + text + "', serie= '" + text2 + "'", oleDbConnection2);
						oleDbConnection2.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
						ProjectData.EndApp();
					}
				}
				else
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("DELETE FROM parametroslocL WHERE red= 0", oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					oleDbConnection4.Open();
					int num8 = DGVEstaciones.Rows.Count - 2;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						int num11 = (Operators.ConditionalCompareObjectEqual(DGVEstaciones.Rows[num9].Cells[3].Value, true, TextCompare: false) ? 1 : 0);
						int num12 = (Operators.ConditionalCompareObjectEqual(DGVEstaciones.Rows[num9].Cells[4].Value, true, TextCompare: false) ? 1 : 0);
						string cmdText = "INSERT INTO parametroslocL (version, estacion, descripcion, serie, servidor, selmultiple, bonounico, impretiq, puerto, formato, ancho, margen1, margen2, margen3, separacion, ingunico, satelite, auto, dedicado, ingreso, red, puerto2, parcial, predeterminado, comportamiento, propio, externo, recepcion, interaccion) VALUES ('";
						cmdText = Conversions.ToString(Operators.AddObject(cmdText, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("', '", DGVEstaciones.Rows[num9].Cells[0].Value), "', '"), DGVEstaciones.Rows[num9].Cells[1].Value), "', '', "), num11), ", "), num12), ", 0, 0, '', 0, 0, 0, 0, 0, 0, 0, 0, 0, '"), DGVEstaciones.Rows[num9].Cells[2].Value), "', 0, 0, '', 0, 0, '', '', '', 0, '')")));
						OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection4);
						object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						num9++;
					}
					oleDbConnection4.Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Modificar Estaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			LeerEstaciones();
			InHabilitarTextosE();
			HabilitarBotonesE();
			Class4.ActivarCambio();
		}
	}

	private void BAceptarN_Click(object sender, EventArgs e)
	{
		string text = default;
		if (RBAuto.Checked)
		{
			text = "sistema";
		}
		if (RBMan.Checked)
		{
			text = "manual";
		}
		string text2 = default;
		if (RBDiario.Checked)
		{
			text2 = "diario";
		}
		if (RBSemanal.Checked)
		{
			text2 = "semanal";
		}
		if (RBMensual.Checked)
		{
			text2 = "mensual";
		}
		if (RBAnual.Checked)
		{
			text2 = "anual";
		}
		if (RBUnico.Checked)
		{
			text2 = "unico";
		}
		if (RBGDiario.Checked)
		{
			text2 = "gdiario";
		}
		if (RBGSemanal.Checked)
		{
			text2 = "gsemanal";
		}
		if (RBGMensual.Checked)
		{
			text2 = "gmensual";
		}
		if (RBGAnual.Checked)
		{
			text2 = "ganual";
		}
		if (RBGUnico.Checked)
		{
			text2 = "gunico";
		}
		if (Operators.CompareString(TBInicial.Text, "", TextCompare: false) == 0)
		{
			TBInicial.Text = "1";
		}
		int num = default;
		if (Operators.CompareString(CBBloqueo.Text, "Sin Bl.", TextCompare: false) == 0)
		{
			num = 0;
		}
		if (Operators.CompareString(CBBloqueo.Text, "Global", TextCompare: false) == 0)
		{
			num = 1;
		}
		if (Operators.CompareString(CBBloqueo.Text, "Grupal", TextCompare: false) == 0)
		{
			num = 2;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametrosgloL SET numeracion= '" + text + "', orden= '" + text2 + "', compuesto= '" + TBInicial.Text + "', tipobloqueo= " + Conversions.ToString(num);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosN();
		HabilitarBotonesN();
		Class4.ActivarCambio();
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(DGVEspecificos.Rows[0].Cells[1].Value, "", TextCompare: false))
		{
			MessageBox.Show("Ref. de Prestación no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			DGVEspecificos.Focus();
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVEspecificos.Rows[1].Cells[1].Value, "", TextCompare: false))
		{
			MessageBox.Show("Def. de Prestación no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			DGVEspecificos.Focus();
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVEspecificos.Rows[2].Cells[1].Value, "", TextCompare: false))
		{
			MessageBox.Show("Doc. de Pago no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			DGVEspecificos.Focus();
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVEspecificos.Rows[3].Cells[1].Value, "", TextCompare: false))
		{
			MessageBox.Show("Doc. de Ingreso no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			DGVEspecificos.Focus();
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 1;
		if (CHDigito.Checked)
		{
			num = 1;
		}
		if (CHInval.Checked)
		{
			num = 2;
		}
		int num10 = (CHSinExa.Checked ? 1 : 0);
		int num11 = default;
		if (!CHRev.Checked & !CHDigitado.Checked)
		{
			num11 = 0;
		}
		if (CHRev.Checked & !CHDigitado.Checked)
		{
			num11 = 1;
		}
		if (!CHRev.Checked & CHDigitado.Checked)
		{
			num11 = 2;
		}
		if (CHRev.Checked & CHDigitado.Checked)
		{
			num11 = 3;
		}
		int num12 = default;
		if (!CHValor.Checked & !CHValorSep.Checked & !CHValorDual.Checked)
		{
			num12 = 0;
		}
		if (CHValor.Checked)
		{
			num12 = 1;
		}
		if (CHValorSep.Checked)
		{
			num12 = 2;
		}
		if (CHValorDual.Checked)
		{
			num12 = 3;
		}
		int num13 = (CHPagoDir.Checked ? 1 : 0);
		if (CHIniciales.Checked & !CHDualP.Checked & !CHPAB.Checked)
		{
			num3 = 1;
		}
		if (!CHIniciales.Checked & CHDualP.Checked & !CHPAB.Checked)
		{
			num3 = 2;
		}
		if (CHIniciales.Checked & CHDualP.Checked & !CHPAB.Checked)
		{
			num3 = 3;
		}
		if (!CHIniciales.Checked & !CHDualP.Checked & CHPAB.Checked)
		{
			num3 = 4;
		}
		if (CHIniciales.Checked & !CHDualP.Checked & CHPAB.Checked)
		{
			num3 = 5;
		}
		if (!CHIniciales.Checked & CHDualP.Checked & CHPAB.Checked)
		{
			num3 = 6;
		}
		if (CHIniciales.Checked & CHDualP.Checked & CHPAB.Checked)
		{
			num3 = 7;
		}
		int num14 = (CHDualNyA.Checked ? 1 : 0);
		int num15 = (CHPacMay.Checked ? 1 : 0);
		if (CHDesMod.Checked)
		{
			num4 = 1;
		}
		if (CHDesPre.Checked)
		{
			num4 = 2;
		}
		int num16 = (CHEliDef.Checked ? 1 : 0);
		int num17 = (CHResIguales.Checked ? 1 : 0);
		int num18 = (CHNoPag.Checked ? 1 : 0);
		int num19 = default;
		if (!CHTxtAcum.Checked & !CHSelCod.Checked)
		{
			num19 = 0;
		}
		if (CHTxtAcum.Checked & !CHSelCod.Checked)
		{
			num19 = 1;
		}
		if (!CHTxtAcum.Checked & CHSelCod.Checked)
		{
			num19 = 2;
		}
		if (CHTxtAcum.Checked & CHSelCod.Checked)
		{
			num19 = 3;
		}
		int num20 = (CHAuto.Checked ? 1 : 0);
		int num21 = (CHPre.Checked ? 1 : 0);
		int num22 = default;
		if (!CHCentral.Checked & !CHExtendido.Checked)
		{
			num22 = 0;
		}
		if (CHCentral.Checked & !CHExtendido.Checked)
		{
			num22 = 1;
		}
		if (!CHCentral.Checked & CHExtendido.Checked)
		{
			num22 = 2;
		}
		if (CHCentral.Checked & CHExtendido.Checked)
		{
			num22 = 3;
		}
		if (CHCtaCte.Checked)
		{
			num2 = 1;
		}
		if (CHIdAlt.Checked)
		{
			num2 = 2;
		}
		if (CHDiv.Checked)
		{
			num6 = 1;
		}
		if (CHMes.Checked)
		{
			num6 = 2;
		}
		int num23 = default;
		if (CHOR.Checked)
		{
			num23 = 0;
		}
		if (CHOC.Checked)
		{
			num23 = 1;
		}
		if (CHOS.Checked)
		{
			num23 = 2;
		}
		if (CHON.Checked)
		{
			num23 = 3;
		}
		if (CHVih1.Checked & !CHVih2.Checked & !CHVih3.Checked)
		{
			num5 = 1;
		}
		if (CHVih1.Checked & CHVih2.Checked & !CHVih3.Checked)
		{
			num5 = 3;
		}
		if (!CHVih1.Checked & !CHVih2.Checked & !CHVih3.Checked)
		{
			num5 = 2;
		}
		if (!CHVih1.Checked & CHVih2.Checked & !CHVih3.Checked)
		{
			num5 = 4;
		}
		if (CHVih1.Checked & !CHVih2.Checked & CHVih3.Checked)
		{
			num5 = 5;
		}
		if (!CHVih1.Checked & !CHVih2.Checked & CHVih3.Checked)
		{
			num5 = 6;
		}
		if (CHUltV.Checked & !CHUltIE.Checked)
		{
			num7 = 1;
		}
		if (!CHUltV.Checked & CHUltIE.Checked)
		{
			num7 = 2;
		}
		if (CHUltV.Checked & CHUltIE.Checked)
		{
			num7 = 3;
		}
		int num24 = (CHN.Checked ? 1 : 0);
		if (CHEr.Checked)
		{
			num8 = 1;
		}
		if (!CHCriticos.Checked)
		{
			num9 = 0;
		}
		if (!CHPendientes.Checked & CHPrimeraP.Checked)
		{
			CHPendientes.Checked = true;
		}
		if (CHPendientes.Checked & CHAparte.Checked)
		{
			CHAparte.Checked = false;
		}
		int num25 = default;
		if (!CHPendientes.Checked & !CHAparte.Checked)
		{
			num25 = 0;
		}
		if (CHPendientes.Checked & CHPrimeraP.Checked)
		{
			num25 = 1;
		}
		if (CHPendientes.Checked & !CHPrimeraP.Checked)
		{
			num25 = 2;
		}
		if (CHAparte.Checked)
		{
			num25 = 3;
		}
		int num26 = (CHRecepcion.Checked ? 1 : 0);
		string text = TBSep.Text + "|" + CBPos.Text + "|" + TBAlterI.Text + "|" + TBAlterS.Text + "|" + TBCritI.Text + "|" + TBCritS.Text;
		int num27 = default;
		if (RBEO.Checked)
		{
			num27 = 0;
		}
		if (RBEU.Checked)
		{
			num27 = 1;
		}
		if (RBED.Checked)
		{
			num27 = 2;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("UPDATE parametrosgloL SET digito= " + Conversions.ToString(num), ", generico= '"), DGVEspecificos.Rows[0].Cells[1].Value), "', prestacion= '"), DGVEspecificos.Rows[1].Cells[1].Value), "', docpago= '"), DGVEspecificos.Rows[2].Cells[1].Value), "', docingreso= '"), DGVEspecificos.Rows[3].Cells[1].Value), "', confirmado= '"), DGVEspecificos.Rows[4].Cells[1].Value), "', exclusiones= '"), DGVEspecificos.Rows[5].Cells[1].Value), "', valor= "), num12), ", pagodirecto= "), num13));
		text2 = text2 + ", revision= " + Conversions.ToString(num11) + ", mayusculas= " + Conversions.ToString(num15) + ", iniciales= " + Conversions.ToString(num3) + ", alternativo= " + Conversions.ToString(num2) + ", nopagos= " + Conversions.ToString(num18) + ", redundantes= " + Conversions.ToString(num4) + ", sinexs= " + Conversions.ToString(num10) + ", acumulativo= " + Conversions.ToString(num19) + ", posiciones= " + Conversions.ToString(num7);
		text2 = text2 + ", marcas= '" + text + "', contenido= " + Conversions.ToString(num27) + ", auto= " + Conversions.ToString(num20) + ", central= " + Conversions.ToString(num22) + ", subcarpetas= " + Conversions.ToString(num6) + ", incorporacion= " + Conversions.ToString(num23) + ", vih= " + Conversions.ToString(num5) + ", origen= " + Conversions.ToString(num24) + ", modo= " + Conversions.ToString(num8) + ", critico= " + Conversions.ToString(num9) + ", pendientes= " + Conversions.ToString(num25) + ", recepcion= " + Conversions.ToString(num26) + ", resiguales= " + Conversions.ToString(num17) + ", eliminacion= " + Conversions.ToString(num16) + ", separados= " + Conversions.ToString(num14) + ", pre= " + Conversions.ToString(num21);
		OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosI();
		HabilitarBotonesI();
		Class4.ActivarCambio();
	}

	private void BAceptarW_Click(object sender, EventArgs e)
	{
		if (!CHConBd.Checked & CHActiva.Checked)
		{
			CHActiva.Checked = false;
		}
		int num = 1;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string text = "";
		if (CHConBd.Checked)
		{
			num = 0;
		}
		if (CHActiva.Checked)
		{
			num2 = 1;
		}
		if (CHMul.Checked & !CHDual.Checked)
		{
			num3 = 1;
		}
		if (!CHMul.Checked & CHDual.Checked)
		{
			num3 = 2;
		}
		if (CHMul.Checked & CHDual.Checked)
		{
			num3 = 3;
		}
		if (CHCW.Checked)
		{
			text = "+";
		}
		if (!Versioned.IsNumeric(TBDestino.Text))
		{
			TBDestino.Text = "0";
		}
		num4 = CBInteg.Text switch
		{
			"con Barnafi" => 1, 
			"con Barnafi-Pdf" => 11, 
			"con H. C." => 2, 
			"con Kopland" => 3, 
			"con Rayen" => 4, 
			"con Rayen PreP." => 14, 
			"con Trakcare" => 5, 
			"con Sismeden" => 6, 
			"con Labocenter" => 7, 
			"con Planilla Local" => 8, 
			_ => 0, 
		};
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET idweb= '" + TBIdWeb.Text + "', instancia2= '" + TBIdRed.Text + "', id= '" + TBId.Text + "', integracion= " + Conversions.ToString(num4) + ", multiple= " + Conversions.ToString(num3) + ", web= " + Conversions.ToString(num2) + ", sinbd= " + Conversions.ToString(num) + ", accesowebalt= '" + text + "', externo= " + TBDestino.Text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosW();
		HabilitarBotonesW();
		Class4.ActivarCambio();
	}

	private void BAceptarDAP_Click(object sender, EventArgs e)
	{
		int num = 0;
		checked
		{
			int num4;
			int num5;
			do
			{
				int num2 = 0;
				int num3 = 0;
				if (Operators.ConditionalCompareObjectEqual(DGVPaciente.Rows[num].Cells[2].Value, true, TextCompare: false))
				{
					num2 = 1;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVPaciente.Rows[num].Cells[3].Value, true, TextCompare: false))
				{
					num3 = 1;
				}
				if (num3 == 1)
				{
					num2 = 1;
				}
				string cmdText;
				if (num != 0)
				{
					cmdText = ((num >= 4) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE elementosdefL SET nombre= '", DGVPaciente.Rows[num].Cells[1].Value), "', posicion= "), num - 3), ", activo= "), num2), ", obligatorio= "), num3), " WHERE numero= "), DGVPaciente.Rows[num].Cells[4].Value)) : Conversions.ToString(Operators.ConcatenateObject(string.Concat("UPDATE elementosdefL SET obligatorio= " + Conversions.ToString(num3), " WHERE numero= "), DGVPaciente.Rows[num].Cells[4].Value)));
				}
				else
				{
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE elementosdefL SET nombre= '", DGVPaciente.Rows[num].Cells[1].Value), "', obligatorio= "), num3), " WHERE numero= "), DGVPaciente.Rows[num].Cells[4].Value));
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				num++;
				num4 = num;
				num5 = 8;
			}
			while (num4 <= num5);
			modificandoDAP = false;
			DGVPaciente.ReadOnly = true;
			BModificarDAP.Visible = true;
			BAceptarDAP.Visible = false;
			BCancelarDAP.Visible = false;
			Class4.ActivarCambio();
		}
	}

	private void BAceptarDAO_Click(object sender, EventArgs e)
	{
		int num = 0;
		int num6;
		int num7;
		do
		{
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[num].Cells[2].Value, true, TextCompare: false))
			{
				num2 = 1;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[num].Cells[3].Value, true, TextCompare: false))
			{
				num3 = 1;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[num].Cells[4].Value, true, TextCompare: false))
			{
				num4 = 1;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[num].Cells[5].Value, true, TextCompare: false))
			{
				num5 = 1;
			}
			if (num3 == 1)
			{
				num2 = 1;
			}
			string cmdText;
			if (num == 0)
			{
				if (RBAuto.Checked & (RBGDiario.Checked | RBGMensual.Checked | RBGAnual.Checked | RBGUnico.Checked))
				{
					num3 = 1;
				}
				cmdText = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE elementosdefL SET obligatorio= " + Conversions.ToString(num3), ", resultados= "), Conversions.ToString(num4)), ", ingresos= "), Conversions.ToString(num5)), " WHERE numero= "), DGVOrden.Rows[num].Cells[6].Value));
			}
			else
			{
				cmdText = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE elementosdefL SET posicion= " + Conversions.ToString(num), ", activo= "), Conversions.ToString(num2)), ", obligatorio= "), Conversions.ToString(num3)), ", resultados= "), Conversions.ToString(num4)), ", ingresos= "), Conversions.ToString(num5)), " WHERE numero= "), DGVOrden.Rows[num].Cells[6].Value));
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			num = checked(num + 1);
			num6 = num;
			num7 = 7;
		}
		while (num6 <= num7);
		modificandoDAO = false;
		DGVOrden.ReadOnly = true;
		BModificarDAO.Visible = true;
		BAceptarDAO.Visible = false;
		BCancelarDAO.Visible = false;
		LeerDatosOrden();
		Class4.ActivarCambio();
	}

	private void BAceptarF_Click(object sender, EventArgs e)
	{
		TBFechaI.Text = DTPFechaI.Value.Day.ToString("00") + "." + DTPFechaI.Value.Month.ToString("00") + "." + DTPFechaI.Value.Year;
		TBFechaT.Text = DTPFechaT.Value.Day.ToString("00") + "." + DTPFechaT.Value.Month.ToString("00") + "." + DTPFechaT.Value.Year;
		if (!DTPFechaT.Visible)
		{
			TBFechaT.Text = "";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET finicio= '" + TBFechaI.Text + "', ftermino= '" + TBFechaT.Text + "'", oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		TBFechaI.Visible = true;
		TBFechaT.Visible = true;
		DTPFechaI.Visible = false;
		DTPFechaT.Visible = false;
		BFechaI.Visible = false;
		BLimpiar.Visible = false;
		BModificarF.Visible = true;
		BAceptarF.Visible = false;
		BCancelarF.Visible = false;
		Class4.ActivarCambio();
	}

	private void BCancelarC_Click(object sender, EventArgs e)
	{
		InHabilitarTextosC();
		HabilitarBotonesC();
		LeerCorrelativos();
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		InHabilitarTextosE();
		HabilitarBotonesE();
		LeerEstaciones();
	}

	private void BCancelarN_Click(object sender, EventArgs e)
	{
		InHabilitarTextosN();
		HabilitarBotonesN();
		LeerParametrizacionN();
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		InHabilitarTextosI();
		HabilitarBotonesI();
		LeerParametrizacionI();
	}

	private void BCancelarW_Click(object sender, EventArgs e)
	{
		InHabilitarTextosW();
		HabilitarBotonesW();
	}

	private void BCancelarDAP_Click(object sender, EventArgs e)
	{
		LeerDatosPaciente();
		modificandoDAP = false;
		DGVPaciente.ReadOnly = true;
		BModificarDAP.Visible = true;
		BAceptarDAP.Visible = false;
		BCancelarDAP.Visible = false;
	}

	private void BCancelarDAO_Click(object sender, EventArgs e)
	{
		LeerDatosOrden();
		modificandoDAO = false;
		DGVOrden.ReadOnly = true;
		BModificarDAO.Visible = true;
		BAceptarDAO.Visible = false;
		BCancelarDAO.Visible = false;
	}

	private void BCancelarF_Click(object sender, EventArgs e)
	{
		TBFechaI.Visible = true;
		TBFechaT.Visible = true;
		DTPFechaI.Visible = false;
		DTPFechaT.Visible = false;
		BFechaI.Visible = false;
		BLimpiar.Visible = false;
		BModificarF.Visible = true;
		BAceptarF.Visible = false;
		BCancelarF.Visible = false;
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		DTPFechaT.Visible = false;
		TBFechaT.Visible = true;
		TBFechaT.Text = "";
	}

	private void BConfigurar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_ConfiguracionWebFtp.ShowDialog();
	}

	private void BMantenerW_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_MantencionWeb.ShowDialog();
	}

	private void BConfigurarE_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Configuracion.ShowDialog();
	}

	private void BCeder_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Ceder la Licencia de " + TBCliente.Text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET licencia= '0'", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			ProjectData.EndApp();
		}
	}

	private void BFechaI_Click(object sender, EventArgs e)
	{
		string value = DateTime.Now.Day.ToString("00") + "." + DateTime.Now.Month.ToString("00") + "." + DateTime.Now.Year;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT dd, mm, aa FROM ordenesL ORDER BY aa, mm, dd", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				value = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["aa"]));
			}
		}
		DTPFechaI.Value = Conversions.ToDate(value);
	}

	private void BSoportar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Soporte.ShowDialog();
	}

	private void BMantener_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_ImagenesPropias.ShowDialog();
	}

	private void DGVOrden_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
		if ((e.RowIndex == 0) & (e.ColumnIndex == 2))
		{
			e.Cancel = true;
		}
	}

	private void DGVOrden_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void DGVOrden_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (((e.ColumnIndex == 0) & modificandoDAO) && e.RowIndex != 0)
		{
			string value = Conversions.ToString(DGVOrden.Rows[e.RowIndex].Cells[1].Value);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[e.RowIndex].Cells[2].Value, true, TextCompare: false))
			{
				flag = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[e.RowIndex].Cells[3].Value, true, TextCompare: false))
			{
				flag2 = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[e.RowIndex].Cells[4].Value, true, TextCompare: false))
			{
				flag3 = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVOrden.Rows[e.RowIndex].Cells[5].Value, true, TextCompare: false))
			{
				flag4 = true;
			}
			string value2 = Conversions.ToString(DGVOrden.Rows[e.RowIndex].Cells[6].Value);
			int num = checked(e.RowIndex + 1);
			if (num > 7)
			{
				num = 1;
			}
			DGVOrden.Rows[e.RowIndex].Cells[1].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[1].Value);
			DGVOrden.Rows[e.RowIndex].Cells[2].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[2].Value);
			DGVOrden.Rows[e.RowIndex].Cells[3].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[3].Value);
			DGVOrden.Rows[e.RowIndex].Cells[4].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[4].Value);
			DGVOrden.Rows[e.RowIndex].Cells[5].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[5].Value);
			DGVOrden.Rows[e.RowIndex].Cells[6].Value = RuntimeHelpers.GetObjectValue(DGVOrden.Rows[num].Cells[6].Value);
			DGVOrden.Rows[num].Cells[1].Value = value;
			DGVOrden.Rows[num].Cells[2].Value = flag;
			DGVOrden.Rows[num].Cells[3].Value = flag2;
			DGVOrden.Rows[num].Cells[4].Value = flag3;
			DGVOrden.Rows[num].Cells[5].Value = flag4;
			DGVOrden.Rows[num].Cells[6].Value = value2;
		}
	}

	private void DGVPaciente_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 1) & (e.RowIndex > 0) & (e.RowIndex < 4))
		{
			e.Cancel = true;
		}
		if ((e.RowIndex < 4) & (e.ColumnIndex == 2))
		{
			e.Cancel = true;
		}
	}

	private void DGVPaciente_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (((e.ColumnIndex == 0) & modificandoDAP) && e.RowIndex >= 4)
		{
			string value = Conversions.ToString(DGVPaciente.Rows[e.RowIndex].Cells[1].Value);
			bool flag = false;
			bool flag2 = false;
			if (Operators.ConditionalCompareObjectEqual(DGVPaciente.Rows[e.RowIndex].Cells[2].Value, true, TextCompare: false))
			{
				flag = true;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVPaciente.Rows[e.RowIndex].Cells[3].Value, true, TextCompare: false))
			{
				flag2 = true;
			}
			string value2 = Conversions.ToString(DGVPaciente.Rows[e.RowIndex].Cells[4].Value);
			int num = checked(e.RowIndex + 1);
			if (num > 8)
			{
				num = 4;
			}
			DGVPaciente.Rows[e.RowIndex].Cells[1].Value = RuntimeHelpers.GetObjectValue(DGVPaciente.Rows[num].Cells[1].Value);
			DGVPaciente.Rows[e.RowIndex].Cells[2].Value = RuntimeHelpers.GetObjectValue(DGVPaciente.Rows[num].Cells[2].Value);
			DGVPaciente.Rows[e.RowIndex].Cells[3].Value = RuntimeHelpers.GetObjectValue(DGVPaciente.Rows[num].Cells[3].Value);
			DGVPaciente.Rows[e.RowIndex].Cells[4].Value = RuntimeHelpers.GetObjectValue(DGVPaciente.Rows[num].Cells[4].Value);
			DGVPaciente.Rows[num].Cells[1].Value = value;
			DGVPaciente.Rows[num].Cells[2].Value = flag;
			DGVPaciente.Rows[num].Cells[3].Value = flag2;
			DGVPaciente.Rows[num].Cells[4].Value = value2;
		}
	}

	private void DGVPeriodos_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 2 && !admin)
		{
		}
	}

	private void DGVCorrelativos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex != 1)
		{
			e.Cancel = true;
		}
	}

	private void DGVEstaciones_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (modored && ((e.ColumnIndex == 0) | (e.ColumnIndex == 3) | (e.ColumnIndex == 4)))
		{
			e.Cancel = true;
		}
	}

	private void DGVEstaciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		checked
		{
			if (modored)
			{
				if (e.ColumnIndex == 2)
				{
					int rowIndex = e.RowIndex;
					if (Operators.ConditionalCompareObjectEqual(DGVEstaciones.Rows[e.RowIndex].Cells[2].Value, false, TextCompare: false))
					{
						int num = DGVEstaciones.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							DGVEstaciones.Rows[num2].Cells[2].Value = false;
							num2++;
						}
						DGVEstaciones.Rows[rowIndex].Cells[2].Value = true;
					}
				}
				if (e.ColumnIndex == 5 && admin)
				{
					string text = Conversions.ToString(DGVEstaciones.Rows[e.RowIndex].Cells[0].Value);
					if (MessageBox.Show("eliminar registro de Estación Número " + text + " ?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						oleDbConnection.Open();
						OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM parametroslocL WHERE estacion= '" + text + "' AND red= 1", oleDbConnection);
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						oleDbConnection.Close();
						LeerEstaciones();
					}
				}
				return;
			}
			if (e.ColumnIndex == 3)
			{
				int rowIndex2 = e.RowIndex;
				if (Operators.ConditionalCompareObjectEqual(DGVEstaciones.Rows[e.RowIndex].Cells[2].Value, false, TextCompare: false))
				{
					int num5 = DGVEstaciones.Rows.Count - 2;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						DGVEstaciones.Rows[num6].Cells[2].Value = false;
						num6++;
					}
					DGVEstaciones.Rows[rowIndex2].Cells[2].Value = true;
				}
			}
			if (e.ColumnIndex == 5 && admin)
			{
				string text2 = Conversions.ToString(DGVEstaciones.Rows[e.RowIndex].Cells[0].Value);
				if (MessageBox.Show("eliminar registro de Estación Número " + text2 + " ?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM parametroslocL WHERE estacion= '" + text2 + "' AND red= 0", oleDbConnection2);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					LeerEstaciones();
				}
			}
		}
	}

	private void DGVEspecificos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			e.Cancel = true;
		}
	}

	private void CHValor_CheckedChanged(object sender, EventArgs e)
	{
		if (CHValor.Checked)
		{
			CHValorSep.Checked = false;
			CHValorDual.Checked = false;
		}
	}

	private void CHValorSep_CheckedChanged(object sender, EventArgs e)
	{
		if (CHValorSep.Checked)
		{
			CHValor.Checked = false;
			CHValorDual.Checked = false;
		}
	}

	private void CHValorDual_CheckedChanged(object sender, EventArgs e)
	{
		if (CHValorDual.Checked)
		{
			CHValor.Checked = false;
			CHValorSep.Checked = false;
		}
	}

	private void CHIdAlt_CheckedChanged(object sender, EventArgs e)
	{
		if (CHIdAlt.Checked)
		{
			CHCtaCte.Checked = false;
		}
	}

	private void CHCtaCte_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCtaCte.Checked)
		{
			CHIdAlt.Checked = false;
		}
	}

	private void CHOR_CheckedChanged(object sender, EventArgs e)
	{
		if (CHOR.Checked)
		{
			CHOC.Checked = false;
			CHOS.Checked = false;
			CHON.Checked = false;
		}
	}

	private void CHOC_CheckedChanged(object sender, EventArgs e)
	{
		if (CHOC.Checked)
		{
			CHOR.Checked = false;
			CHOS.Checked = false;
			CHON.Checked = false;
		}
	}

	private void CHOS_CheckedChanged(object sender, EventArgs e)
	{
		if (CHOS.Checked)
		{
			CHOR.Checked = false;
			CHOC.Checked = false;
			CHON.Checked = false;
		}
	}

	private void CHON_CheckedChanged(object sender, EventArgs e)
	{
		if (CHON.Checked)
		{
			CHOR.Checked = false;
			CHOC.Checked = false;
			CHOS.Checked = false;
		}
	}

	private void CHDesMod_CheckedChanged(object sender, EventArgs e)
	{
		if (CHDesMod.Checked)
		{
			CHDesPre.Checked = false;
		}
	}

	private void CHDesPre_CheckedChanged(object sender, EventArgs e)
	{
		if (CHDesPre.Checked)
		{
			CHDesMod.Checked = false;
		}
	}

	private void CHDiv_CheckedChanged(object sender, EventArgs e)
	{
		if (CHDiv.Checked)
		{
			CHMes.Checked = false;
		}
	}

	private void CHMes_CheckedChanged(object sender, EventArgs e)
	{
		if (CHMes.Checked)
		{
			CHDiv.Checked = false;
		}
	}

	private void TabControl1_Selected(object sender, TabControlEventArgs e)
	{
		if (Operators.CompareString(e.TabPage.Text, "Mensuales", TextCompare: false) == 0)
		{
			LTab.Text = "M";
		}
		if (Operators.CompareString(e.TabPage.Text, "Anuales", TextCompare: false) == 0)
		{
			LTab.Text = "A";
		}
	}

	private void HabilitarBotonesC()
	{
		BModificarC.Visible = true;
		if (soporte)
		{
			BReset.Visible = true;
		}
		BAceptarC.Visible = false;
		BCancelarC.Visible = false;
	}

	private void HabilitarBotonesE()
	{
		if (admin)
		{
			BModificarE.Visible = true;
		}
		if (admin)
		{
			BConfigurarE.Visible = true;
		}
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
	}

	private void HabilitarBotonesN()
	{
		BModificarN.Visible = true;
		BAceptarN.Visible = false;
		BCancelarN.Visible = false;
	}

	private void HabilitarBotonesI()
	{
		BModificarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
	}

	private void HabilitarBotonesW()
	{
		BModificarW.Visible = true;
		BMantenerW.Visible = true;
		BConfigurarW.Visible = true;
		BAceptarW.Visible = false;
		BCancelarW.Visible = false;
	}

	private void DesHabilitarBotonesC()
	{
		BReset.Visible = false;
		BModificarC.Visible = false;
		BAceptarC.Visible = true;
		BCancelarC.Visible = true;
	}

	private void DesHabilitarBotonesE()
	{
		BConfigurarE.Visible = false;
		BModificarE.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
	}

	private void DesHabilitarBotonesN()
	{
		BModificarN.Visible = false;
		BAceptarN.Visible = true;
		BCancelarN.Visible = true;
	}

	private void DesHabilitarBotonesI()
	{
		BModificarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
	}

	private void DesHabilitarBotonesW()
	{
		BModificarW.Visible = false;
		BMantenerW.Visible = false;
		BConfigurarW.Visible = false;
		BAceptarW.Visible = true;
		BCancelarW.Visible = true;
	}

	private void HabilitarTextosC()
	{
		DGVCorrelativos.ReadOnly = false;
	}

	private void HabilitarTextosE()
	{
		DGVEstaciones.ReadOnly = false;
		if (modored)
		{
			DGVEstaciones.AllowUserToAddRows = false;
		}
		else
		{
			DGVEstaciones.AllowUserToAddRows = true;
		}
	}

	private void HabilitarTextosN()
	{
		GBNumeracion.Enabled = true;
		GBOrden.Enabled = true;
		TBInicial.ReadOnly = false;
		CBBloqueo.Enabled = true;
	}

	private void HabilitarTextosI()
	{
		DGVEspecificos.ReadOnly = false;
		CHDigito.Enabled = true;
		CHInval.Enabled = true;
		CHValor.Enabled = true;
		CHValorSep.Enabled = true;
		CHValorDual.Enabled = true;
		CHPagoDir.Enabled = true;
		CHPacMay.Enabled = true;
		CHTxtAcum.Enabled = true;
		CHSelCod.Enabled = true;
		CHAuto.Enabled = true;
		CHPre.Enabled = true;
		CHCriticos.Enabled = true;
		CHCentral.Enabled = true;
		CHExtendido.Enabled = true;
		CHNoPag.Enabled = true;
		CHDesMod.Enabled = true;
		CHDesPre.Enabled = true;
		CHEliDef.Enabled = true;
		CHResIguales.Enabled = true;
		CHSinExa.Enabled = true;
		CHRev.Enabled = true;
		CHUltV.Enabled = true;
		CHUltIE.Enabled = true;
		CHDigitado.Enabled = true;
		CHIniciales.Enabled = true;
		CHDualP.Enabled = true;
		CHDualNyA.Enabled = true;
		CHPAB.Enabled = true;
		CHVih1.Enabled = true;
		CHVih2.Enabled = true;
		CHVih3.Enabled = true;
		CHCtaCte.Enabled = true;
		CHIdAlt.Enabled = true;
		TBAlterI.ReadOnly = false;
		TBAlterS.ReadOnly = false;
		TBCritI.ReadOnly = false;
		TBCritS.ReadOnly = false;
		CBPos.Enabled = true;
		TBSep.ReadOnly = false;
		RBEO.Enabled = true;
		RBEU.Enabled = true;
		RBED.Enabled = true;
		CHDiv.Enabled = true;
		CHMes.Enabled = true;
		CHOC.Enabled = true;
		CHOR.Enabled = true;
		CHOS.Enabled = true;
		CHON.Enabled = true;
		CHN.Enabled = true;
		CHEr.Enabled = true;
		CHPendientes.Enabled = true;
		CHPrimeraP.Enabled = true;
		CHAparte.Enabled = true;
		CHRecepcion.Enabled = true;
	}

	private void HabilitarTextosW()
	{
		TBIdWeb.ReadOnly = false;
		TBDestino.ReadOnly = false;
		TBIdRed.ReadOnly = false;
		TBId.ReadOnly = false;
		CHActiva.Enabled = true;
		CHCW.Enabled = true;
		CHConBd.Enabled = true;
		CHMul.Enabled = true;
		CHDual.Enabled = true;
		CBInteg.Enabled = true;
	}

	private void InHabilitarTextosC()
	{
		DGVCorrelativos.ReadOnly = true;
	}

	private void InHabilitarTextosE()
	{
		DGVEstaciones.ReadOnly = true;
		DGVEstaciones.AllowUserToAddRows = false;
	}

	private void InHabilitarTextosN()
	{
		GBNumeracion.Enabled = false;
		GBOrden.Enabled = false;
		TBInicial.ReadOnly = true;
		CBBloqueo.Enabled = false;
	}

	private void InHabilitarTextosI()
	{
		DGVEspecificos.ReadOnly = true;
		CHDigito.Enabled = false;
		CHInval.Enabled = false;
		CHValor.Enabled = false;
		CHValorSep.Enabled = false;
		CHValorDual.Enabled = false;
		CHPagoDir.Enabled = false;
		CHPacMay.Enabled = false;
		CHTxtAcum.Enabled = false;
		CHSelCod.Enabled = false;
		CHAuto.Enabled = false;
		CHPre.Enabled = false;
		CHCriticos.Enabled = false;
		CHCentral.Enabled = false;
		CHExtendido.Enabled = false;
		CHNoPag.Enabled = false;
		CHDesMod.Enabled = false;
		CHDesPre.Enabled = false;
		CHEliDef.Enabled = false;
		CHResIguales.Enabled = false;
		CHSinExa.Enabled = false;
		CHRev.Enabled = false;
		CHUltV.Enabled = false;
		CHUltIE.Enabled = false;
		CHDigitado.Enabled = false;
		CHIniciales.Enabled = false;
		CHDualP.Enabled = false;
		CHDualNyA.Enabled = false;
		CHPAB.Enabled = false;
		CHVih1.Enabled = false;
		CHVih2.Enabled = false;
		CHVih3.Enabled = false;
		CHCtaCte.Enabled = false;
		CHIdAlt.Enabled = false;
		TBAlterI.ReadOnly = true;
		TBAlterS.ReadOnly = true;
		TBCritI.ReadOnly = true;
		TBCritS.ReadOnly = true;
		CBPos.Enabled = false;
		TBSep.ReadOnly = true;
		RBEO.Enabled = false;
		RBEU.Enabled = false;
		RBED.Enabled = false;
		CHDiv.Enabled = false;
		CHMes.Enabled = false;
		CHOC.Enabled = false;
		CHOR.Enabled = false;
		CHOS.Enabled = false;
		CHON.Enabled = false;
		CHN.Enabled = false;
		CHEr.Enabled = false;
		CHPendientes.Enabled = false;
		CHPrimeraP.Enabled = false;
		CHAparte.Enabled = false;
		CHRecepcion.Enabled = false;
	}

	private void InHabilitarTextosW()
	{
		TBIdWeb.ReadOnly = true;
		TBDestino.ReadOnly = true;
		TBIdRed.ReadOnly = true;
		TBId.ReadOnly = true;
		CHActiva.Enabled = false;
		CHCW.Enabled = false;
		CHConBd.Enabled = false;
		CHMul.Enabled = false;
		CHDual.Enabled = false;
		CBInteg.Enabled = false;
	}

	private void FijarColumnas()
	{
		DataGridView dGVCorrelativos = DGVCorrelativos;
		dGVCorrelativos.Columns.Clear();
		dGVCorrelativos.Columns.Add("Tipo", "Tipo");
		dGVCorrelativos.Columns.Add("Actual", "Actual");
		dGVCorrelativos.Columns.Add("Fecha", "Fecha");
		dGVCorrelativos.Columns.Add("Centro", "Centro");
		dGVCorrelativos.Columns[0].Width = 70;
		dGVCorrelativos.Columns[1].Width = 70;
		dGVCorrelativos.Columns[2].Width = 80;
		dGVCorrelativos.Columns[3].Width = 200;
		dGVCorrelativos.Columns.Add("anterior", "anterior");
		dGVCorrelativos.Columns[4].Visible = false;
		dGVCorrelativos.Columns.Add("dd", "dd");
		dGVCorrelativos.Columns[5].Visible = false;
		dGVCorrelativos.Columns.Add("mm", "mm");
		dGVCorrelativos.Columns[6].Visible = false;
		dGVCorrelativos.Columns.Add("aa", "aa");
		dGVCorrelativos.Columns[7].Visible = false;
		dGVCorrelativos.Columns.Add("", "");
		dGVCorrelativos.Columns[8].Width = 20;
		dGVCorrelativos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVCorrelativos = null;
		DataGridView dGVPaciente = DGVPaciente;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Bajar";
		dataGridViewButtonColumn.HeaderText = "";
		dGVPaciente.Columns.Add(dataGridViewButtonColumn);
		dGVPaciente.Columns.Add("Elemento", "Elemento");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Act";
		dataGridViewCheckBoxColumn.HeaderText = "Act";
		dGVPaciente.Columns.Add(dataGridViewCheckBoxColumn);
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "Obl";
		dataGridViewCheckBoxColumn2.HeaderText = "Obl";
		dGVPaciente.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVPaciente.Columns.Add("numero", "numero");
		dGVPaciente.RowsDefaultCellStyle.BackColor = Color.White;
		dGVPaciente.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPaciente.Columns[0].Width = 30;
		dGVPaciente.Columns[1].Width = 120;
		dGVPaciente.Columns[2].Width = 30;
		dGVPaciente.Columns[3].Width = 30;
		dGVPaciente = null;
		DataGridView dGVOrden = DGVOrden;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "Bajar";
		dataGridViewButtonColumn2.HeaderText = "";
		dGVOrden.Columns.Add(dataGridViewButtonColumn2);
		dGVOrden.Columns.Add("Elemento", "Elemento");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn3.Name = "Act";
		dataGridViewCheckBoxColumn3.HeaderText = "Act";
		dGVOrden.Columns.Add(dataGridViewCheckBoxColumn3);
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn4.Name = "Obl";
		dataGridViewCheckBoxColumn4.HeaderText = "Obl";
		dGVOrden.Columns.Add(dataGridViewCheckBoxColumn4);
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn5 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn5.Name = "Res";
		dataGridViewCheckBoxColumn5.HeaderText = "Res";
		dGVOrden.Columns.Add(dataGridViewCheckBoxColumn5);
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn6 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn6.Name = "Ing";
		dataGridViewCheckBoxColumn6.HeaderText = "Ing";
		dGVOrden.Columns.Add(dataGridViewCheckBoxColumn6);
		dGVOrden.Columns.Add("numero", "numero");
		dGVOrden.RowsDefaultCellStyle.BackColor = Color.White;
		dGVOrden.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVOrden.Columns[0].Width = 30;
		dGVOrden.Columns[1].Width = 80;
		dGVOrden.Columns[2].Width = 30;
		dGVOrden.Columns[3].Width = 30;
		dGVOrden.Columns[4].Width = 30;
		dGVOrden.Columns[5].Width = 30;
		dGVOrden = null;
		DataGridView dGVPeriodosM = DGVPeriodosM;
		dGVPeriodosM.Columns.Clear();
		dGVPeriodosM.Columns.Add("Mes", "Mes");
		dGVPeriodosM.Columns.Add("Año", "Año");
		dGVPeriodosM.Columns[0].Width = 100;
		dGVPeriodosM.Columns[1].Width = 65;
		dGVPeriodosM.Columns.Add("", "");
		dGVPeriodosM.Columns[2].Width = 18;
		dGVPeriodosM.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPeriodosM = null;
		DataGridView dGVPeriodosA = DGVPeriodosA;
		dGVPeriodosA.Columns.Clear();
		dGVPeriodosA.Columns.Add("Año", "Año");
		dGVPeriodosA.Columns[0].Width = 100;
		dGVPeriodosA.Columns.Add("", "");
		dGVPeriodosA.Columns[1].Width = 18;
		dGVPeriodosA.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPeriodosA = null;
		DataGridView dGVEspecificos = DGVEspecificos;
		dGVEspecificos.Columns.Clear();
		dGVEspecificos.Columns.Add("Descripcion", "Descripcion");
		dGVEspecificos.Columns.Add("Contenido", "Contenido");
		dGVEspecificos.Columns[0].Width = 160;
		dGVEspecificos.Columns[1].Width = 92;
		dGVEspecificos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEspecificos = null;
	}

	private void FijarColumnasEstaciones()
	{
		DataGridView dGVEstaciones = DGVEstaciones;
		dGVEstaciones.Columns.Clear();
		if (modored)
		{
			dGVEstaciones.Columns.Add("Numero", "Numero");
			dGVEstaciones.Columns.Add("Descripcion", "Descripcion");
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn.Name = "Svr";
			dataGridViewCheckBoxColumn.HeaderText = "Svr";
			dGVEstaciones.Columns.Add(dataGridViewCheckBoxColumn);
			dGVEstaciones.Columns.Add("Version", "Version");
			dGVEstaciones.Columns.Add("Ult.Ingreso", "Ult.Ingreso");
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			dataGridViewButtonColumn.Name = "-";
			dataGridViewButtonColumn.HeaderText = "-";
			dGVEstaciones.Columns.Add(dataGridViewButtonColumn);
			dGVEstaciones.Columns.Add("", "");
			dGVEstaciones.Columns[0].Width = 55;
			dGVEstaciones.Columns[1].Width = 108;
			dGVEstaciones.Columns[2].Width = 30;
			dGVEstaciones.Columns[3].Width = 75;
			dGVEstaciones.Columns[4].Width = 75;
			dGVEstaciones.Columns[5].Width = 25;
			dGVEstaciones.Columns[6].Width = 20;
			dGVEstaciones.Columns.Add("desc0", "desc0");
			dGVEstaciones.Columns[7].Visible = false;
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn2.Name = "";
			dataGridViewCheckBoxColumn2.HeaderText = "";
			dGVEstaciones.Columns.Add(dataGridViewCheckBoxColumn2);
			dGVEstaciones.Columns[8].Visible = false;
		}
		else
		{
			dGVEstaciones.Columns.Add("Numero", "Numero");
			dGVEstaciones.Columns.Add("Descripcion", "Descripcion");
			dGVEstaciones.Columns.Add("Asociado", "Asociado");
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn3.Name = "central";
			dataGridViewCheckBoxColumn3.HeaderText = "central";
			dGVEstaciones.Columns.Add(dataGridViewCheckBoxColumn3);
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn4.Name = "multiple";
			dataGridViewCheckBoxColumn4.HeaderText = "multiple";
			dGVEstaciones.Columns.Add(dataGridViewCheckBoxColumn4);
			DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
			dataGridViewButtonColumn2.Name = "-";
			dataGridViewButtonColumn2.HeaderText = "-";
			dGVEstaciones.Columns.Add(dataGridViewButtonColumn2);
			dGVEstaciones.Columns.Add("", "");
			dGVEstaciones.Columns[0].Width = 55;
			dGVEstaciones.Columns[1].Width = 123;
			dGVEstaciones.Columns[2].Width = 60;
			dGVEstaciones.Columns[3].Width = 50;
			dGVEstaciones.Columns[4].Width = 50;
			dGVEstaciones.Columns[5].Width = 25;
			dGVEstaciones.Columns[6].Width = 20;
		}
		dGVEstaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEstaciones = null;
	}

	private void LeerEstaciones()
	{
		try
		{
			if (modored)
			{
				string right = "";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT servidor FROM parametrosgloL", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						right = oleDbDataReader["servidor"].ToString();
					}
				}
				FijarColumnasEstaciones();
				DGVEstaciones.Rows.Clear();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametroslocL WHERE red= 1 ORDER BY estacion", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						return;
					}
					while (oleDbDataReader2.Read())
					{
						string text = oleDbDataReader2["estacion"].ToString();
						string text2 = UltimoIngresoDe(text);
						string text3 = UltimaVersionDe(text);
						if (Operators.CompareString(text3, "", TextCompare: false) == 0)
						{
							text3 = oleDbDataReader2["version"].ToString();
						}
						bool flag = Operators.CompareString(text, right, TextCompare: false) == 0;
						DGVEstaciones.Rows.Add(text, oleDbDataReader2["descripcion"].ToString(), flag, text3, text2, "-", "", oleDbDataReader2["descripcion"].ToString(), flag);
					}
					return;
				}
			}
			FijarColumnasEstaciones();
			DGVEstaciones.Rows.Clear();
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM parametroslocL WHERE red= 0 ORDER BY estacion", oleDbConnection3);
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					while (oleDbDataReader3.Read())
					{
						bool flag2 = Conversions.ToInteger(oleDbDataReader3["servidor"]) == 1;
						bool flag3 = Conversions.ToInteger(oleDbDataReader3["selmultiple"]) == 1;
						DGVEstaciones.Rows.Add(oleDbDataReader3["estacion"].ToString(), oleDbDataReader3["descripcion"].ToString(), oleDbDataReader3["dedicado"].ToString(), flag2, flag3, "-", "");
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Interrupción al mostrar Estaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void LeerPeriodos()
	{
		DGVPeriodosM.Rows.Clear();
		DGVPeriodosA.Rows.Clear();
		checked
		{
			if (servidorlab.Contains("Jet"))
			{
				int num = 201901;
				int num2 = 202912;
				int num3 = num;
				while (num3 <= num2)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + num3, oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						try
						{
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							DGVPeriodosM.Rows.Add(mes[Conversions.ToInteger(Strings.Mid(num3.ToString(), 5, 2))], Strings.Mid(num3.ToString(), 1, 4));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
					num3++;
					if (Operators.CompareString(Strings.Mid(num3.ToString(), 5, 2), "13", TextCompare: false) == 0)
					{
						num3 += 88;
					}
				}
			}
			if (!servidorlab.Contains("SQL"))
			{
				return;
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT name FROM sysobjects WHERE type= 'U' ORDER BY name", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				while (oleDbDataReader2.Read())
				{
					string text = oleDbDataReader2["name"].ToString();
					if (Operators.CompareString(Strings.Mid(text, 1, 8), "ordenesL", TextCompare: false) == 0)
					{
						if (text.Length > 12)
						{
							DGVPeriodosM.Rows.Add(mes[Conversions.ToInteger(Strings.Mid(text, 13, 2))], Strings.Mid(text, 9, 4));
						}
						if (text.Length == 12)
						{
							DGVPeriodosA.Rows.Add(Strings.Mid(text, 9, 4));
						}
					}
				}
			}
		}
	}

	private void LeerPeriodos0()
	{
		DGVPeriodosM.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT mm, aa FROM ordenesL GROUP BY mm, aa ORDER BY aa, mm", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVPeriodosM.Rows.Add(mes[Conversions.ToInteger(oleDbDataReader["mm"])], oleDbDataReader["aa"].ToString(), "-");
				}
			}
		}
	}

	private void LeerCorrelativos()
	{
		DGVCorrelativos.Rows.Clear();
		if (RBUnico.Checked)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'U'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						DGVCorrelativos.Rows.Add("Unico", oleDbDataReader["correlativo"].ToString(), "", "", oleDbDataReader["correlativo"].ToString(), oleDbDataReader["mm"].ToString(), oleDbDataReader["mm"].ToString(), oleDbDataReader["aa"].ToString());
					}
				}
			}
		}
		if (RBDiario.Checked)
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'D' ORDER BY aa DESC, mm DESC, dd DESC", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						DGVCorrelativos.Rows.Add("Diario", oleDbDataReader2["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader2["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader2["mm"]), "00") + "." + oleDbDataReader2["aa"].ToString(), "", oleDbDataReader2["correlativo"].ToString(), oleDbDataReader2["mm"].ToString(), oleDbDataReader2["mm"].ToString(), oleDbDataReader2["aa"].ToString());
					}
				}
			}
		}
		if (RBSemanal.Checked)
		{
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'S' ORDER BY aa DESC, ss DESC", oleDbConnection3);
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					while (oleDbDataReader3.Read())
					{
						DGVCorrelativos.Rows.Add("Semanal", oleDbDataReader3["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader3["ss"]), "00") + "." + oleDbDataReader3["aa"].ToString(), "", oleDbDataReader3["correlativo"].ToString(), oleDbDataReader3["mm"].ToString(), oleDbDataReader3["mm"].ToString(), oleDbDataReader3["aa"].ToString());
					}
				}
			}
		}
		if (RBMensual.Checked)
		{
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'M' ORDER BY aa DESC, mm DESC", oleDbConnection4);
			using (oleDbConnection4)
			{
				oleDbConnection4.Open();
				OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
				if (oleDbDataReader4.HasRows)
				{
					while (oleDbDataReader4.Read())
					{
						DGVCorrelativos.Rows.Add("Mensual", oleDbDataReader4["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader4["mm"]), "00") + "." + oleDbDataReader4["aa"].ToString(), "", oleDbDataReader4["correlativo"].ToString(), oleDbDataReader4["mm"].ToString(), oleDbDataReader4["mm"].ToString(), oleDbDataReader4["aa"].ToString());
					}
				}
			}
		}
		if (RBAnual.Checked)
		{
			OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'A' ORDER BY aa DESC", oleDbConnection5);
			using (oleDbConnection5)
			{
				oleDbConnection5.Open();
				OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
				if (oleDbDataReader5.HasRows)
				{
					while (oleDbDataReader5.Read())
					{
						DGVCorrelativos.Rows.Add("Anual", oleDbDataReader5["correlativo"].ToString(), oleDbDataReader5["aa"].ToString(), "", oleDbDataReader5["correlativo"].ToString(), oleDbDataReader5["mm"].ToString(), oleDbDataReader5["mm"].ToString(), oleDbDataReader5["aa"].ToString());
					}
				}
			}
		}
		if (RBGUnico.Checked)
		{
			OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'GU' ORDER BY elemento", oleDbConnection6);
			using (oleDbConnection6)
			{
				oleDbConnection6.Open();
				OleDbDataReader oleDbDataReader6 = oleDbCommand6.ExecuteReader();
				if (oleDbDataReader6.HasRows)
				{
					while (oleDbDataReader6.Read())
					{
						DGVCorrelativos.Rows.Add("G.Unico", oleDbDataReader6["correlativo"].ToString(), "", Class4.NombreDe("E1", oleDbDataReader6["elemento"].ToString()), oleDbDataReader6["correlativo"].ToString(), oleDbDataReader6["mm"].ToString(), oleDbDataReader6["mm"].ToString(), oleDbDataReader6["aa"].ToString());
					}
				}
			}
		}
		if (RBGDiario.Checked)
		{
			OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'GD' AND aa= " + Conversions.ToString(DateAndTime.Now.Year) + " AND mm= " + Conversions.ToString(DateAndTime.Now.Month) + " AND dd= " + Conversions.ToString(DateAndTime.Now.Day) + " ORDER BY aa DESC, mm DESC, dd DESC, elemento", oleDbConnection7);
			using (oleDbConnection7)
			{
				oleDbConnection7.Open();
				OleDbDataReader oleDbDataReader7 = oleDbCommand7.ExecuteReader();
				if (oleDbDataReader7.HasRows)
				{
					while (oleDbDataReader7.Read())
					{
						DGVCorrelativos.Rows.Add("G.Diario", oleDbDataReader7["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader7["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader7["mm"]), "00") + "." + oleDbDataReader7["aa"].ToString(), Class4.NombreDe("E1", oleDbDataReader7["elemento"].ToString()), oleDbDataReader7["correlativo"].ToString(), oleDbDataReader7["mm"].ToString(), oleDbDataReader7["mm"].ToString(), oleDbDataReader7["aa"].ToString());
					}
				}
			}
		}
		if (RBGSemanal.Checked)
		{
			OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'GS' ORDER BY aa DESC, ss DESC, elemento", oleDbConnection8);
			using (oleDbConnection8)
			{
				oleDbConnection8.Open();
				OleDbDataReader oleDbDataReader8 = oleDbCommand8.ExecuteReader();
				if (oleDbDataReader8.HasRows)
				{
					while (oleDbDataReader8.Read())
					{
						DGVCorrelativos.Rows.Add("G.Semanal", oleDbDataReader8["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader8["ss"]), "00") + "." + oleDbDataReader8["aa"].ToString(), Class4.NombreDe("E1", oleDbDataReader8["elemento"].ToString()), oleDbDataReader8["correlativo"].ToString(), oleDbDataReader8["mm"].ToString(), oleDbDataReader8["mm"].ToString(), oleDbDataReader8["aa"].ToString());
					}
				}
			}
		}
		if (RBGMensual.Checked)
		{
			OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'GM' ORDER BY aa DESC, mm DESC, elemento", oleDbConnection9);
			using (oleDbConnection9)
			{
				oleDbConnection9.Open();
				OleDbDataReader oleDbDataReader9 = oleDbCommand9.ExecuteReader();
				if (oleDbDataReader9.HasRows)
				{
					while (oleDbDataReader9.Read())
					{
						DGVCorrelativos.Rows.Add("G.Mensual", oleDbDataReader9["correlativo"].ToString(), Strings.Format(Conversions.ToInteger(oleDbDataReader9["mm"]), "00") + "." + oleDbDataReader9["aa"].ToString(), Class4.NombreDe("E1", oleDbDataReader9["elemento"].ToString()), oleDbDataReader9["correlativo"].ToString(), oleDbDataReader9["mm"].ToString(), oleDbDataReader9["mm"].ToString(), oleDbDataReader9["aa"].ToString());
					}
				}
			}
		}
		if (RBGAnual.Checked)
		{
			OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand10 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'GA' ORDER BY aa DESC, elemento", oleDbConnection10);
			using (oleDbConnection10)
			{
				oleDbConnection10.Open();
				OleDbDataReader oleDbDataReader10 = oleDbCommand10.ExecuteReader();
				if (oleDbDataReader10.HasRows)
				{
					while (oleDbDataReader10.Read())
					{
						DGVCorrelativos.Rows.Add("G.Anual", oleDbDataReader10["correlativo"].ToString(), oleDbDataReader10["aa"].ToString(), Class4.NombreDe("E1", oleDbDataReader10["elemento"].ToString()), oleDbDataReader10["correlativo"].ToString(), oleDbDataReader10["mm"].ToString(), oleDbDataReader10["mm"].ToString(), oleDbDataReader10["aa"].ToString());
					}
				}
			}
		}
		if (!soporte)
		{
			return;
		}
		OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'P' ORDER BY elemento", oleDbConnection11);
		using (oleDbConnection11)
		{
			oleDbConnection11.Open();
			OleDbDataReader oleDbDataReader11 = oleDbCommand11.ExecuteReader();
			if (oleDbDataReader11.HasRows)
			{
				while (oleDbDataReader11.Read())
				{
					DGVCorrelativos.Rows.Add("Paciente", oleDbDataReader11["correlativo"].ToString(), "", Class4.NombreDe("E1", oleDbDataReader11["elemento"].ToString()), oleDbDataReader11["correlativo"].ToString(), 0, 0, 0);
				}
			}
		}
		OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand12 = new OleDbCommand("SELECT * FROM correlativosL WHERE tipo= 'N' ORDER BY elemento", oleDbConnection12);
		using (oleDbConnection12)
		{
			oleDbConnection12.Open();
			OleDbDataReader oleDbDataReader12 = oleDbCommand12.ExecuteReader();
			if (oleDbDataReader12.HasRows)
			{
				while (oleDbDataReader12.Read())
				{
					DGVCorrelativos.Rows.Add("Interno", oleDbDataReader12["correlativo"].ToString(), "", oleDbDataReader12["elemento"].ToString(), oleDbDataReader12["correlativo"].ToString(), 0, 0, 0);
				}
			}
		}
	}

	private void LeerParametrizacionN()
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
				string left = oleDbDataReader["numeracion"].ToString();
				string left2 = oleDbDataReader["orden"].ToString();
				int num = Conversions.ToInteger(oleDbDataReader["tipobloqueo"]);
				if (Operators.CompareString(left, "sistema", TextCompare: false) == 0)
				{
					RBAuto.Checked = true;
				}
				if (Operators.CompareString(left, "manual", TextCompare: false) == 0)
				{
					RBMan.Checked = true;
				}
				if (Operators.CompareString(left2, "diario", TextCompare: false) == 0)
				{
					RBDiario.Checked = true;
				}
				if (Operators.CompareString(left2, "semanal", TextCompare: false) == 0)
				{
					RBSemanal.Checked = true;
				}
				if (Operators.CompareString(left2, "mensual", TextCompare: false) == 0)
				{
					RBMensual.Checked = true;
				}
				if (Operators.CompareString(left2, "anual", TextCompare: false) == 0)
				{
					RBAnual.Checked = true;
				}
				if (Operators.CompareString(left2, "unico", TextCompare: false) == 0)
				{
					RBUnico.Checked = true;
				}
				if (Operators.CompareString(left2, "gdiario", TextCompare: false) == 0)
				{
					RBGDiario.Checked = true;
				}
				if (Operators.CompareString(left2, "gsemanal", TextCompare: false) == 0)
				{
					RBGSemanal.Checked = true;
				}
				if (Operators.CompareString(left2, "gmensual", TextCompare: false) == 0)
				{
					RBGMensual.Checked = true;
				}
				if (Operators.CompareString(left2, "ganual", TextCompare: false) == 0)
				{
					RBGAnual.Checked = true;
				}
				if (Operators.CompareString(left2, "gunico", TextCompare: false) == 0)
				{
					RBGUnico.Checked = true;
				}
				TBInicial.Text = oleDbDataReader["compuesto"].ToString();
				if (num == 0)
				{
					CBBloqueo.Text = "Sin Bl.";
				}
				if (num == 1)
				{
					CBBloqueo.Text = "Global";
				}
				if (num == 2)
				{
					CBBloqueo.Text = "Grupal";
				}
			}
		}
	}

	private void LeerParametrizacionI()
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
				DGVEspecificos.Rows.Clear();
				DGVEspecificos.Rows.Add("Ref. de Prestación", oleDbDataReader["generico"].ToString());
				DGVEspecificos.Rows.Add("Def. de Prestación", oleDbDataReader["prestacion"].ToString());
				DGVEspecificos.Rows.Add("Documento de Pago", oleDbDataReader["docpago"].ToString());
				DGVEspecificos.Rows.Add("Documento de Ingreso", oleDbDataReader["docingreso"].ToString());
				DGVEspecificos.Rows.Add("Mensaje de Confirmado", oleDbDataReader["confirmado"].ToString());
				DGVEspecificos.Rows.Add("Exclusiones", oleDbDataReader["exclusiones"].ToString());
				if ((Conversions.ToInteger(oleDbDataReader["digito"]) == 1) | (Conversions.ToInteger(oleDbDataReader["digito"]) == 2))
				{
					CHDigito.Checked = true;
				}
				else
				{
					CHDigito.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["digito"]) == 2)
				{
					CHInval.Checked = true;
				}
				else
				{
					CHInval.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["valor"]) == 0)
				{
					CHValor.Checked = false;
					CHValorSep.Checked = false;
					CHValorDual.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["valor"]) == 1)
				{
					CHValor.Checked = true;
					CHValorSep.Checked = false;
					CHValorDual.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["valor"]) == 2)
				{
					CHValor.Checked = false;
					CHValorSep.Checked = true;
					CHValorDual.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["valor"]) == 3)
				{
					CHValor.Checked = false;
					CHValorSep.Checked = false;
					CHValorDual.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["revision"]) == 0)
				{
					CHRev.Checked = false;
					CHDigitado.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["revision"]) == 1)
				{
					CHRev.Checked = true;
					CHDigitado.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["revision"]) == 2)
				{
					CHRev.Checked = false;
					CHDigitado.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["revision"]) == 3)
				{
					CHRev.Checked = true;
					CHDigitado.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["sinexs"]) == 1)
				{
					CHSinExa.Checked = true;
				}
				else
				{
					CHSinExa.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["mayusculas"]) == 1)
				{
					CHPacMay.Checked = true;
				}
				else
				{
					CHPacMay.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["nopagos"]) == 1)
				{
					CHNoPag.Checked = true;
				}
				else
				{
					CHNoPag.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["redundantes"]) == 1)
				{
					CHDesMod.Checked = true;
				}
				else
				{
					CHDesMod.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["redundantes"]) == 2)
				{
					CHDesPre.Checked = true;
				}
				else
				{
					CHDesPre.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["eliminacion"]) == 1)
				{
					CHEliDef.Checked = true;
				}
				else
				{
					CHEliDef.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["resiguales"]) == 1)
				{
					CHResIguales.Checked = true;
				}
				else
				{
					CHResIguales.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 0)
				{
					CHIniciales.Checked = false;
					CHDualP.Checked = false;
					CHPAB.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 1)
				{
					CHIniciales.Checked = true;
					CHDualP.Checked = false;
					CHPAB.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 2)
				{
					CHIniciales.Checked = false;
					CHDualP.Checked = true;
					CHPAB.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 3)
				{
					CHIniciales.Checked = true;
					CHDualP.Checked = true;
					CHPAB.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 4)
				{
					CHIniciales.Checked = false;
					CHDualP.Checked = false;
					CHPAB.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 5)
				{
					CHIniciales.Checked = true;
					CHDualP.Checked = false;
					CHPAB.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 6)
				{
					CHIniciales.Checked = false;
					CHDualP.Checked = true;
					CHPAB.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["iniciales"]) == 7)
				{
					CHIniciales.Checked = true;
					CHDualP.Checked = true;
					CHPAB.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["alternativo"]) == 0)
				{
					CHCtaCte.Checked = false;
					CHIdAlt.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["alternativo"]) == 1)
				{
					CHCtaCte.Checked = true;
					CHIdAlt.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["alternativo"]) == 2)
				{
					CHIdAlt.Checked = true;
					CHCtaCte.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["separados"]) == 0)
				{
					CHDualNyA.Checked = false;
				}
				else
				{
					CHDualNyA.Checked = true;
				}
				TBIdWeb.Text = oleDbDataReader["idweb"].ToString();
				TBIdRed.Text = oleDbDataReader["instancia2"].ToString();
				TBId.Text = oleDbDataReader["id"].ToString();
				TBDestino.Text = oleDbDataReader["externo"].ToString();
				if (Conversions.ToInteger(oleDbDataReader["sinbd"]) == 0)
				{
					CHConBd.Checked = true;
				}
				else
				{
					CHConBd.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["modo"]) == 1)
				{
					CHEr.Checked = true;
				}
				else
				{
					CHEr.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["web"]) == 1)
				{
					CHActiva.Checked = true;
				}
				else
				{
					CHActiva.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["accesowebalt"], "", TextCompare: false))
				{
					CHCW.Checked = false;
				}
				else
				{
					CHCW.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["multiple"]) == 0)
				{
					CHMul.Checked = false;
					CHDual.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["multiple"]) == 1)
				{
					CHMul.Checked = true;
					CHDual.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["multiple"]) == 2)
				{
					CHMul.Checked = false;
					CHDual.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["multiple"]) == 3)
				{
					CHMul.Checked = true;
					CHDual.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 0)
				{
					CHVih1.Checked = false;
					CHVih2.Checked = false;
					CHVih3.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 1)
				{
					CHVih1.Checked = true;
					CHVih2.Checked = false;
					CHVih3.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 3)
				{
					CHVih1.Checked = true;
					CHVih2.Checked = true;
					CHVih3.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 2)
				{
					CHVih1.Checked = false;
					CHVih2.Checked = false;
					CHVih3.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 4)
				{
					CHVih1.Checked = false;
					CHVih2.Checked = true;
					CHVih3.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 5)
				{
					CHVih1.Checked = true;
					CHVih2.Checked = false;
					CHVih3.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["vih"]) == 6)
				{
					CHVih1.Checked = false;
					CHVih2.Checked = false;
					CHVih3.Checked = true;
				}
				string left = oleDbDataReader["integracion"].ToString();
				if (Operators.CompareString(left, Conversions.ToString(1), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Barnafi";
				}
				else if (Operators.CompareString(left, Conversions.ToString(11), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Barnafi-Pdf";
				}
				else if (Operators.CompareString(left, Conversions.ToString(2), TextCompare: false) == 0)
				{
					CBInteg.Text = "con H. C.";
				}
				else if (Operators.CompareString(left, Conversions.ToString(3), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Kopland";
				}
				else if (Operators.CompareString(left, Conversions.ToString(4), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Rayen";
				}
				else if (Operators.CompareString(left, Conversions.ToString(14), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Rayen PreP.";
				}
				else if (Operators.CompareString(left, Conversions.ToString(5), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Trakcare";
				}
				else if (Operators.CompareString(left, Conversions.ToString(6), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Sismeden";
				}
				else if (Operators.CompareString(left, Conversions.ToString(7), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Labocenter";
				}
				else if (Operators.CompareString(left, Conversions.ToString(8), TextCompare: false) == 0)
				{
					CBInteg.Text = "con Planilla Local";
				}
				else if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) == 0)
				{
					CBInteg.Text = "";
				}
				string[] array = oleDbDataReader["marcas"].ToString().Split('|');
				TBSep.Text = array[0];
				CBPos.Text = array[1];
				TBAlterI.Text = array[2];
				TBAlterS.Text = array[3];
				TBCritI.Text = array[4];
				TBCritS.Text = array[5];
				if (Conversions.ToInteger(oleDbDataReader["contenido"]) == 0)
				{
					RBEO.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["contenido"]) == 1)
				{
					RBEU.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["contenido"]) == 2)
				{
					RBED.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["pagodirecto"]) == 1)
				{
					CHPagoDir.Checked = true;
				}
				else
				{
					CHPagoDir.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["acumulativo"]) == 0)
				{
					CHTxtAcum.Checked = false;
					CHSelCod.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["acumulativo"]) == 1)
				{
					CHTxtAcum.Checked = true;
					CHSelCod.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["acumulativo"]) == 2)
				{
					CHTxtAcum.Checked = false;
					CHSelCod.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["acumulativo"]) == 3)
				{
					CHTxtAcum.Checked = true;
					CHSelCod.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["auto"]) == 1)
				{
					CHAuto.Checked = true;
				}
				else
				{
					CHAuto.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["critico"]) == 1)
				{
					CHCriticos.Checked = true;
				}
				else
				{
					CHCriticos.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["pre"]) == 0)
				{
					CHPre.Checked = false;
				}
				else
				{
					CHPre.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["central"]) == 0)
				{
					CHCentral.Checked = false;
					CHExtendido.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["central"]) == 1)
				{
					CHCentral.Checked = true;
					CHExtendido.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["central"]) == 2)
				{
					CHCentral.Checked = false;
					CHExtendido.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["central"]) == 3)
				{
					CHCentral.Checked = true;
					CHExtendido.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["subcarpetas"]) == 0)
				{
					CHDiv.Checked = false;
					CHMes.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["subcarpetas"]) == 1)
				{
					CHDiv.Checked = true;
					CHMes.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["subcarpetas"]) == 2)
				{
					CHDiv.Checked = false;
					CHMes.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["incorporacion"]) == 0)
				{
					CHOR.Checked = true;
					CHOC.Checked = false;
					CHOS.Checked = false;
					CHON.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["incorporacion"]) == 1)
				{
					CHOC.Checked = true;
					CHOR.Checked = false;
					CHOS.Checked = false;
					CHON.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["incorporacion"]) == 2)
				{
					CHOS.Checked = true;
					CHOC.Checked = false;
					CHOR.Checked = false;
					CHON.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["incorporacion"]) == 3)
				{
					CHON.Checked = true;
					CHOC.Checked = false;
					CHOR.Checked = false;
					CHOS.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["posiciones"]) == 0)
				{
					CHUltV.Checked = false;
					CHUltIE.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["posiciones"]) == 1)
				{
					CHUltV.Checked = true;
					CHUltIE.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["posiciones"]) == 2)
				{
					CHUltV.Checked = false;
					CHUltIE.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["posiciones"]) == 3)
				{
					CHUltV.Checked = true;
					CHUltIE.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["origen"]) == 1)
				{
					CHN.Checked = true;
				}
				else
				{
					CHN.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["pendientes"]) == 0)
				{
					CHPendientes.Checked = false;
					CHPrimeraP.Checked = false;
					CHAparte.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["pendientes"]) == 1)
				{
					CHPendientes.Checked = true;
					CHPrimeraP.Checked = true;
					CHAparte.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["pendientes"]) == 2)
				{
					CHPendientes.Checked = true;
					CHPrimeraP.Checked = false;
					CHAparte.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["pendientes"]) == 3)
				{
					CHPendientes.Checked = false;
					CHPrimeraP.Checked = false;
					CHAparte.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["recepcion"]) == 1)
				{
					CHRecepcion.Checked = true;
				}
				else
				{
					CHRecepcion.Checked = false;
				}
			}
		}
	}

	private void LeerParametrizacionF()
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
				TBFechaI.Text = oleDbDataReader["finicio"].ToString();
				TBFechaT.Text = oleDbDataReader["ftermino"].ToString();
			}
		}
	}

	private void LeerDatosPaciente()
	{
		try
		{
			DGVPaciente.Rows.Clear();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero=32 OR numero=24 OR numero=25 OR numero=26 ORDER BY numero DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						int num = Conversions.ToInteger(oleDbDataReader["obligatorio"]);
						if (num == 1)
						{
							DGVPaciente.Rows.Add("", oleDbDataReader["nombre"].ToString(), true, true, oleDbDataReader["numero"].ToString());
						}
						if (num == 0)
						{
							DGVPaciente.Rows.Add("", oleDbDataReader["nombre"].ToString(), true, false, oleDbDataReader["numero"].ToString());
						}
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'P' ORDER BY posicion", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				while (oleDbDataReader2.Read())
				{
					int num2 = Conversions.ToInteger(oleDbDataReader2["activo"]);
					int num3 = Conversions.ToInteger(oleDbDataReader2["obligatorio"]);
					if ((num2 == 1) & (num3 == 1))
					{
						DGVPaciente.Rows.Add("v", oleDbDataReader2["nombre"].ToString(), true, true, oleDbDataReader2["numero"].ToString());
					}
					if ((num2 == 1) & (num3 == 0))
					{
						DGVPaciente.Rows.Add("v", oleDbDataReader2["nombre"].ToString(), true, false, oleDbDataReader2["numero"].ToString());
					}
					if ((num2 == 0) & (num3 == 0))
					{
						DGVPaciente.Rows.Add("v", oleDbDataReader2["nombre"].ToString(), false, false, oleDbDataReader2["numero"].ToString());
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error al leer datos del Paciente", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void LeerDatosOrden()
	{
		try
		{
			DGVOrden.Rows.Clear();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					bool flag = Conversions.ToInteger(oleDbDataReader["obligatorio"]) == 1;
					bool flag2 = Conversions.ToInteger(oleDbDataReader["resultados"]) == 1;
					bool flag3 = Conversions.ToInteger(oleDbDataReader["ingresos"]) == 1;
					DGVOrden.Rows.Add("", oleDbDataReader["nombre"].ToString(), true, flag, flag2, flag3, oleDbDataReader["numero"].ToString());
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'O' ORDER BY posicion", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						bool flag4 = Conversions.ToInteger(oleDbDataReader2["activo"]) == 1;
						bool flag5 = Conversions.ToInteger(oleDbDataReader2["obligatorio"]) == 1;
						bool flag6 = Conversions.ToInteger(oleDbDataReader2["resultados"]) == 1;
						bool flag7 = Conversions.ToInteger(oleDbDataReader2["ingresos"]) == 1;
						DGVOrden.Rows.Add("v", oleDbDataReader2["nombre"].ToString(), flag4, flag5, flag6, flag7, oleDbDataReader2["numero"].ToString());
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error al leer datos de la Solicitud", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public string UltimoIngresoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fechahora FROM ingresosL WHERE estacion= '" + estacion + "' ORDER BY fechahora DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string str = oleDbDataReader["fechahora"].ToString();
				return Strings.Mid(str, 5, 2) + "." + Strings.Mid(str, 3, 2) + ".20" + Strings.Mid(str, 1, 2);
			}
			return string.Empty;
		}
	}

	public string UltimaVersionDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT version FROM ingresosL WHERE estacion= '" + estacion + "' ORDER BY fechahora DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["version"].ToString();
			}
			return string.Empty;
		}
	}

	public string SerieDeServidor()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT serie FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["serie"].ToString();
				}
				else
				{
					result = string.Empty;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = "?";
			ProjectData.ClearProjectError();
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

	private void BRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}
}
