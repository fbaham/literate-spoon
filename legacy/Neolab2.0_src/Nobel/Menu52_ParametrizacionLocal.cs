#define DEBUG
using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu52_ParametrizacionLocal : Form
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

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("GBInterfaz")]
	private GroupBox _GBInterfaz;

	[AccessedThroughProperty("RBRed")]
	private RadioButton _RBRed;

	[AccessedThroughProperty("RBParalelo")]
	private RadioButton _RBParalelo;

	[AccessedThroughProperty("RBSerial")]
	private RadioButton _RBSerial;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("TBAncho")]
	private TextBox _TBAncho;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("TBMargen1")]
	private TextBox _TBMargen1;

	[AccessedThroughProperty("BModificarB")]
	private Button _BModificarB;

	[AccessedThroughProperty("BCancelarB")]
	private Button _BCancelarB;

	[AccessedThroughProperty("BAceptarB")]
	private Button _BAceptarB;

	[AccessedThroughProperty("Panel8")]
	private Panel _Panel8;

	[AccessedThroughProperty("BBuscarI")]
	private Button _BBuscarI;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("DGVImpresoras")]
	private DataGridView _DGVImpresoras;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel6")]
	private Panel _Panel6;

	[AccessedThroughProperty("CHServidor")]
	private CheckBox _CHServidor;

	[AccessedThroughProperty("TBNumero")]
	private TextBox _TBNumero;

	[AccessedThroughProperty("BCancelarE")]
	private Button _BCancelarE;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("BAceptarE")]
	private Button _BAceptarE;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("BModificarE")]
	private Button _BModificarE;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Panel10")]
	private Panel _Panel10;

	[AccessedThroughProperty("DGVIngresos")]
	private DataGridView _DGVIngresos;

	[AccessedThroughProperty("TBSerial")]
	private TextBox _TBSerial;

	[AccessedThroughProperty("TBParalelo")]
	private TextBox _TBParalelo;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("CHSelM")]
	private CheckBox _CHSelM;

	[AccessedThroughProperty("BModificarC")]
	private Button _BModificarC;

	[AccessedThroughProperty("BCancelarC")]
	private Button _BCancelarC;

	[AccessedThroughProperty("BAceptarC")]
	private Button _BAceptarC;

	[AccessedThroughProperty("CHImprE")]
	private CheckBox _CHImprE;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("BCambiar")]
	private Button _BCambiar;

	[AccessedThroughProperty("TBUbicacion")]
	private TextBox _TBUbicacion;

	[AccessedThroughProperty("TBBase")]
	private TextBox _TBBase;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("TBCliente")]
	private TextBox _TBCliente;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GBPrueba")]
	private GroupBox _GBPrueba;

	[AccessedThroughProperty("BImprimir")]
	private Button _BImprimir;

	[AccessedThroughProperty("TBEtiqueta")]
	private TextBox _TBEtiqueta;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("PBFondo")]
	private PictureBox _PBFondo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("BRuta")]
	private Button _BRuta;

	[AccessedThroughProperty("TBRuta")]
	private TextBox _TBRuta;

	[AccessedThroughProperty("BModificarP")]
	private Button _BModificarP;

	[AccessedThroughProperty("BCancelarP")]
	private Button _BCancelarP;

	[AccessedThroughProperty("BAceptarP")]
	private Button _BAceptarP;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TBUsb")]
	private TextBox _TBUsb;

	[AccessedThroughProperty("RBUsb")]
	private RadioButton _RBUsb;

	[AccessedThroughProperty("SerialPort1")]
	private SerialPort _SerialPort1;

	[AccessedThroughProperty("CHSIng")]
	private CheckBox _CHSIng;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("GBIngreso")]
	private GroupBox _GBIngreso;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("TBDescripcion")]
	private TextBox _TBDescripcion;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("BMemorizar")]
	private Button _BMemorizar;

	[AccessedThroughProperty("BSeleccionar")]
	private Button _BSeleccionar;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("CBSeleccion")]
	private ComboBox _CBSeleccion;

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

	[AccessedThroughProperty("CHDia")]
	private CheckBox _CHDia;

	[AccessedThroughProperty("CHSoloCB")]
	private CheckBox _CHSoloCB;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("BLimpiarInf")]
	private Button _BLimpiarInf;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("BTraerCon")]
	private Button _BTraerCon;

	[AccessedThroughProperty("BSubirCon")]
	private Button _BSubirCon;

	[AccessedThroughProperty("BLimpiarCon")]
	private Button _BLimpiarCon;

	[AccessedThroughProperty("BLimpiarCor")]
	private Button _BLimpiarCor;

	[AccessedThroughProperty("TBPto")]
	private TextBox _TBPto;

	[AccessedThroughProperty("CBElemento1")]
	private ComboBox _CBElemento1;

	[AccessedThroughProperty("TBDedicado")]
	private TextBox _TBDedicado;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("ListBox1")]
	private ListBox _ListBox1;

	[AccessedThroughProperty("BLimpiarDat")]
	private Button _BLimpiarDat;

	[AccessedThroughProperty("CHParcial")]
	private CheckBox _CHParcial;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("RB21")]
	private RadioButton _RB21;

	[AccessedThroughProperty("RB22")]
	private RadioButton _RB22;

	[AccessedThroughProperty("RB11")]
	private RadioButton _RB11;

	[AccessedThroughProperty("RB12")]
	private RadioButton _RB12;

	[AccessedThroughProperty("RB00")]
	private RadioButton _RB00;

	[AccessedThroughProperty("RB43")]
	private RadioButton _RB43;

	[AccessedThroughProperty("RB42")]
	private RadioButton _RB42;

	[AccessedThroughProperty("RB41")]
	private RadioButton _RB41;

	[AccessedThroughProperty("RB23")]
	private RadioButton _RB23;

	[AccessedThroughProperty("RB44")]
	private RadioButton _RB44;

	[AccessedThroughProperty("GBPredet")]
	private GroupBox _GBPredet;

	[AccessedThroughProperty("BModificarO")]
	private Button _BModificarO;

	[AccessedThroughProperty("BCancelarO")]
	private Button _BCancelarO;

	[AccessedThroughProperty("BAceptarO")]
	private Button _BAceptarO;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CHImprRP")]
	private CheckBox _CHImprRP;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GBComportamiento")]
	private GroupBox _GBComportamiento;

	[AccessedThroughProperty("CHC1")]
	private CheckBox _CHC1;

	[AccessedThroughProperty("CHC21")]
	private CheckBox _CHC21;

	[AccessedThroughProperty("CHC11")]
	private CheckBox _CHC11;

	[AccessedThroughProperty("CHC26")]
	private CheckBox _CHC26;

	[AccessedThroughProperty("CHC27")]
	private CheckBox _CHC27;

	[AccessedThroughProperty("GBRutaME")]
	private GroupBox _GBRutaME;

	[AccessedThroughProperty("CHResumen2")]
	private CheckBox _CHResumen2;

	[AccessedThroughProperty("CHResumen")]
	private CheckBox _CHResumen;

	[AccessedThroughProperty("TBRutaME")]
	private TextBox _TBRutaME;

	[AccessedThroughProperty("BRutaME")]
	private Button _BRutaME;

	[AccessedThroughProperty("CHRecPdfP")]
	private CheckBox _CHRecPdfP;

	[AccessedThroughProperty("CHRecVPP")]
	private CheckBox _CHRecVPP;

	[AccessedThroughProperty("CHPost")]
	private CheckBox _CHPost;

	[AccessedThroughProperty("CHRecep")]
	private CheckBox _CHRecep;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("CHC3")]
	private CheckBox _CHC3;

	[AccessedThroughProperty("CHC4")]
	private CheckBox _CHC4;

	[AccessedThroughProperty("CHC2")]
	private CheckBox _CHC2;

	[AccessedThroughProperty("CHC30")]
	private CheckBox _CHC30;

	[AccessedThroughProperty("CHC29")]
	private CheckBox _CHC29;

	[AccessedThroughProperty("CHC20")]
	private CheckBox _CHC20;

	[AccessedThroughProperty("CHC10")]
	private CheckBox _CHC10;

	[AccessedThroughProperty("CHC25")]
	private CheckBox _CHC25;

	[AccessedThroughProperty("CHC23")]
	private CheckBox _CHC23;

	[AccessedThroughProperty("CHC24")]
	private CheckBox _CHC24;

	[AccessedThroughProperty("CHC22")]
	private CheckBox _CHC22;

	[AccessedThroughProperty("CHC14")]
	private CheckBox _CHC14;

	[AccessedThroughProperty("CHC12")]
	private CheckBox _CHC12;

	[AccessedThroughProperty("CHC5")]
	private CheckBox _CHC5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("CHSCon")]
	private CheckBox _CHSCon;

	[AccessedThroughProperty("CHSCit")]
	private CheckBox _CHSCit;

	[AccessedThroughProperty("CBEstacionE")]
	private ComboBox _CBEstacionE;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("BSeleccionarE")]
	private Button _BSeleccionarE;

	[AccessedThroughProperty("CBEstacionC")]
	private ComboBox _CBEstacionC;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("BSeleccionarC")]
	private Button _BSeleccionarC;

	[AccessedThroughProperty("CBEstacionB")]
	private ComboBox _CBEstacionB;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("BSeleccionarB")]
	private Button _BSeleccionarB;

	[AccessedThroughProperty("TBVersion")]
	private TextBox _TBVersion;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("TBSerie")]
	private TextBox _TBSerie;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("CHRecPdfC")]
	private CheckBox _CHRecPdfC;

	[AccessedThroughProperty("CHRecVPC")]
	private CheckBox _CHRecVPC;

	[AccessedThroughProperty("CHImprRC")]
	private CheckBox _CHImprRC;

	[AccessedThroughProperty("CHSgte")]
	private CheckBox _CHSgte;

	[AccessedThroughProperty("CHCRed")]
	private CheckBox _CHCRed;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("CHCWeb")]
	private CheckBox _CHCWeb;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("TBArchivo")]
	private TextBox _TBArchivo;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("CBEstacionR")]
	private ComboBox _CBEstacionR;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("BAceptarR")]
	private Button _BAceptarR;

	[AccessedThroughProperty("RBParalelo2")]
	private RadioButton _RBParalelo2;

	[AccessedThroughProperty("TBSerial2")]
	private TextBox _TBSerial2;

	[AccessedThroughProperty("BSeleccionarR")]
	private Button _BSeleccionarR;

	[AccessedThroughProperty("BCancelarR")]
	private Button _BCancelarR;

	[AccessedThroughProperty("RBSerial2")]
	private RadioButton _RBSerial2;

	[AccessedThroughProperty("BModificarR")]
	private Button _BModificarR;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("TBUsb2")]
	private TextBox _TBUsb2;

	[AccessedThroughProperty("RBUsb2")]
	private RadioButton _RBUsb2;

	[AccessedThroughProperty("TBParalelo2")]
	private TextBox _TBParalelo2;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("RBHC")]
	private RadioButton _RBHC;

	[AccessedThroughProperty("RBHF")]
	private RadioButton _RBHF;

	[AccessedThroughProperty("GBHistorico")]
	private GroupBox _GBHistorico;

	[AccessedThroughProperty("CHHR")]
	private CheckBox _CHHR;

	[AccessedThroughProperty("TBVirtual")]
	private TextBox _TBVirtual;

	[AccessedThroughProperty("CHDual")]
	private CheckBox _CHDual;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("BCrearE")]
	private Button _BCrearE;

	private string servidorlab;

	private string perfil;

	private string usuario;

	private string ipftp;

	private string usuarioftp;

	private string claveftp;

	private bool admin;

	private bool enter;

	private bool nuevo;

	private string[] petterns;

	private byte[] e_hab;

	private byte[] e_max;

	private string[] e_posX;

	private string[] e_posY;

	private string[] e_rot;

	private string[] e_expX;

	private string[] e_expY;

	private const int GENERIC_WRITE = 1073741824;

	private const int OPEN_EXISTING = 3;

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

	internal virtual GroupBox GBInterfaz
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBInterfaz;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBInterfaz = value;
		}
	}

	internal virtual RadioButton RBRed
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBRed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBRed = value;
		}
	}

	internal virtual RadioButton RBParalelo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBParalelo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBParalelo = value;
		}
	}

	internal virtual RadioButton RBSerial
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSerial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSerial = value;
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

	internal virtual TextBox TBAncho
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAncho;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAncho = value;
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

	internal virtual TextBox TBMargen1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMargen1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMargen1 = value;
		}
	}

	internal virtual Button BModificarB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarB != null)
			{
				_BModificarB.Click -= BModificarB_Click;
			}
			_BModificarB = value;
			if (_BModificarB != null)
			{
				_BModificarB.Click += BModificarB_Click;
			}
		}
	}

	internal virtual Button BCancelarB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarB != null)
			{
				_BCancelarB.Click -= BCancelarB_Click;
			}
			_BCancelarB = value;
			if (_BCancelarB != null)
			{
				_BCancelarB.Click += BCancelarB_Click;
			}
		}
	}

	internal virtual Button BAceptarB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarB != null)
			{
				_BAceptarB.Click -= BAceptarB_Click;
			}
			_BAceptarB = value;
			if (_BAceptarB != null)
			{
				_BAceptarB.Click += BAceptarB_Click;
			}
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

	internal virtual Button BBuscarI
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
				_BBuscarI.Click -= BBuscarI_Click;
			}
			_BBuscarI = value;
			if (_BBuscarI != null)
			{
				_BBuscarI.Click += BBuscarI_Click;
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

	internal virtual DataGridView DGVImpresoras
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVImpresoras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVImpresoras != null)
			{
				_DGVImpresoras.CellBeginEdit -= DGVImpresoras_CellBeginEdit;
			}
			_DGVImpresoras = value;
			if (_DGVImpresoras != null)
			{
				_DGVImpresoras.CellBeginEdit += DGVImpresoras_CellBeginEdit;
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

	internal virtual CheckBox CHServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHServidor = value;
		}
	}

	internal virtual TextBox TBNumero
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNumero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNumero = value;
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
			_TBNombre = value;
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

	internal virtual Panel Panel10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel10 = value;
		}
	}

	internal virtual DataGridView DGVIngresos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVIngresos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVIngresos = value;
		}
	}

	internal virtual TextBox TBSerial
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSerial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSerial = value;
		}
	}

	internal virtual TextBox TBParalelo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParalelo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParalelo = value;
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

	internal virtual CheckBox CHSelM
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSelM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSelM = value;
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

	internal virtual CheckBox CHImprE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHImprE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHImprE = value;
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

	internal virtual Button BCambiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiar != null)
			{
				_BCambiar.Click -= BDes_Click;
			}
			_BCambiar = value;
			if (_BCambiar != null)
			{
				_BCambiar.Click += BDes_Click;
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

	internal virtual TextBox TBBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBBase = value;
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

	internal virtual GroupBox GBPrueba
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBPrueba;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBPrueba = value;
		}
	}

	internal virtual Button BImprimir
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

	internal virtual TextBox TBEtiqueta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEtiqueta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEtiqueta = value;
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

	internal virtual PictureBox PBFondo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBFondo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBFondo = value;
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
			_BRuta = value;
		}
	}

	internal virtual TextBox TBRuta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRuta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRuta = value;
		}
	}

	internal virtual Button BModificarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BModificarP = value;
		}
	}

	internal virtual Button BCancelarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BCancelarP = value;
		}
	}

	internal virtual Button BAceptarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAceptarP = value;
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

	internal virtual TextBox TBUsb
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsb = value;
		}
	}

	internal virtual RadioButton RBUsb
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUsb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBUsb = value;
		}
	}

	internal virtual SerialPort SerialPort1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPort1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SerialPort1 = value;
		}
	}

	internal virtual CheckBox CHSIng
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSIng;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSIng = value;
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

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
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

	internal virtual GroupBox GBIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBIngreso = value;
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

	internal virtual TextBox TBDescripcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDescripcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDescripcion = value;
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

	internal virtual Button BMemorizar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMemorizar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMemorizar != null)
			{
				_BMemorizar.Click -= BMem_Click;
			}
			_BMemorizar = value;
			if (_BMemorizar != null)
			{
				_BMemorizar.Click += BMem_Click;
			}
		}
	}

	internal virtual Button BSeleccionar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionar != null)
			{
				_BSeleccionar.Click -= BSel_Click;
			}
			_BSeleccionar = value;
			if (_BSeleccionar != null)
			{
				_BSeleccionar.Click += BSel_Click;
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

	internal virtual ComboBox CBSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSeleccion = value;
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

	internal virtual CheckBox CHDia
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHDia != null)
			{
				_CHDia.CheckedChanged -= CHDia_CheckedChanged;
			}
			_CHDia = value;
			if (_CHDia != null)
			{
				_CHDia.CheckedChanged += CHDia_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHSoloCB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSoloCB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSoloCB = value;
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

	internal virtual Button BLimpiarInf
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiarInf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiarInf != null)
			{
				_BLimpiarInf.Click -= BLimpiarInf_Click;
			}
			_BLimpiarInf = value;
			if (_BLimpiarInf != null)
			{
				_BLimpiarInf.Click += BLimpiarInf_Click;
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

	internal virtual Button BTraerCon
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTraerCon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTraerCon != null)
			{
				_BTraerCon.Click -= BTraerCon_Click;
			}
			_BTraerCon = value;
			if (_BTraerCon != null)
			{
				_BTraerCon.Click += BTraerCon_Click;
			}
		}
	}

	internal virtual Button BSubirCon
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSubirCon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSubirCon != null)
			{
				_BSubirCon.Click -= BSubirCon_Click;
			}
			_BSubirCon = value;
			if (_BSubirCon != null)
			{
				_BSubirCon.Click += BSubirCon_Click;
			}
		}
	}

	internal virtual Button BLimpiarCon
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiarCon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiarCon != null)
			{
				_BLimpiarCon.Click -= BLimpiarCon_Click;
			}
			_BLimpiarCon = value;
			if (_BLimpiarCon != null)
			{
				_BLimpiarCon.Click += BLimpiarCon_Click;
			}
		}
	}

	internal virtual Button BLimpiarCor
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiarCor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiarCor != null)
			{
				_BLimpiarCor.Click -= BLimpiarCor_Click;
			}
			_BLimpiarCor = value;
			if (_BLimpiarCor != null)
			{
				_BLimpiarCor.Click += BLimpiarCor_Click;
			}
		}
	}

	internal virtual TextBox TBPto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPto = value;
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

	internal virtual TextBox TBDedicado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDedicado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDedicado = value;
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

	internal virtual ListBox ListBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ListBox1 = value;
		}
	}

	internal virtual Button BLimpiarDat
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiarDat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiarDat != null)
			{
				_BLimpiarDat.Click -= BLimpiarDat_Click;
			}
			_BLimpiarDat = value;
			if (_BLimpiarDat != null)
			{
				_BLimpiarDat.Click += BLimpiarDat_Click;
			}
		}
	}

	internal virtual CheckBox CHParcial
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHParcial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHParcial = value;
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

	internal virtual RadioButton RB21
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB21 = value;
		}
	}

	internal virtual RadioButton RB22
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB22 = value;
		}
	}

	internal virtual RadioButton RB11
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB11 = value;
		}
	}

	internal virtual RadioButton RB12
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB12 = value;
		}
	}

	internal virtual RadioButton RB00
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB00;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB00 = value;
		}
	}

	internal virtual RadioButton RB43
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB43 = value;
		}
	}

	internal virtual RadioButton RB42
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB42 = value;
		}
	}

	internal virtual RadioButton RB41
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB41 = value;
		}
	}

	internal virtual RadioButton RB23
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB23 = value;
		}
	}

	internal virtual RadioButton RB44
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB44 = value;
		}
	}

	internal virtual GroupBox GBPredet
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBPredet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBPredet = value;
		}
	}

	internal virtual Button BModificarO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarO != null)
			{
				_BModificarO.Click -= BModificarO_Click;
			}
			_BModificarO = value;
			if (_BModificarO != null)
			{
				_BModificarO.Click += BModificarO_Click;
			}
		}
	}

	internal virtual Button BCancelarO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarO != null)
			{
				_BCancelarO.Click -= BCancelarO_Click;
			}
			_BCancelarO = value;
			if (_BCancelarO != null)
			{
				_BCancelarO.Click += BCancelarO_Click;
			}
		}
	}

	internal virtual Button BAceptarO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarO != null)
			{
				_BAceptarO.Click -= BAceptarO_Click;
			}
			_BAceptarO = value;
			if (_BAceptarO != null)
			{
				_BAceptarO.Click += BAceptarO_Click;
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

	internal virtual CheckBox CHImprRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHImprRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHImprRP = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual GroupBox GBComportamiento
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBComportamiento;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBComportamiento = value;
		}
	}

	internal virtual CheckBox CHC1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC1 = value;
		}
	}

	internal virtual CheckBox CHC21
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC21 != null)
			{
				_CHC21.CheckedChanged -= CHES_CheckedChanged;
			}
			_CHC21 = value;
			if (_CHC21 != null)
			{
				_CHC21.CheckedChanged += CHES_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC11
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC11 != null)
			{
				_CHC11.CheckedChanged -= CHIP_CheckedChanged;
			}
			_CHC11 = value;
			if (_CHC11 != null)
			{
				_CHC11.CheckedChanged += CHIP_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC26
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC26 = value;
		}
	}

	internal virtual CheckBox CHC27
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC27 = value;
		}
	}

	internal virtual GroupBox GBRutaME
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBRutaME;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBRutaME = value;
		}
	}

	internal virtual CheckBox CHResumen2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHResumen2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHResumen2 = value;
		}
	}

	internal virtual CheckBox CHResumen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHResumen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHResumen = value;
		}
	}

	internal virtual TextBox TBRutaME
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRutaME;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRutaME = value;
		}
	}

	internal virtual Button BRutaME
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaME;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaME != null)
			{
				_BRutaME.Click -= BRutaME_Click;
			}
			_BRutaME = value;
			if (_BRutaME != null)
			{
				_BRutaME.Click += BRutaME_Click;
			}
		}
	}

	internal virtual CheckBox CHRecPdfP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecPdfP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecPdfP = value;
		}
	}

	internal virtual CheckBox CHRecVPP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecVPP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecVPP = value;
		}
	}

	internal virtual CheckBox CHPost
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHPost != null)
			{
				_CHPost.CheckedChanged -= CHPost_CheckedChanged;
			}
			_CHPost = value;
			if (_CHPost != null)
			{
				_CHPost.CheckedChanged += CHPost_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHRecep
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecep = value;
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

	internal virtual CheckBox CHC3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC3 != null)
			{
				_CHC3.CheckedChanged -= CHC3_CheckedChanged;
			}
			_CHC3 = value;
			if (_CHC3 != null)
			{
				_CHC3.CheckedChanged += CHC3_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC4 != null)
			{
				_CHC4.CheckedChanged -= CHC4_CheckedChanged;
			}
			_CHC4 = value;
			if (_CHC4 != null)
			{
				_CHC4.CheckedChanged += CHC4_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC2 != null)
			{
				_CHC2.CheckedChanged -= CHC2_CheckedChanged;
			}
			_CHC2 = value;
			if (_CHC2 != null)
			{
				_CHC2.CheckedChanged += CHC2_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC30
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC30 = value;
		}
	}

	internal virtual CheckBox CHC29
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC29 = value;
		}
	}

	internal virtual CheckBox CHC20
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC20 = value;
		}
	}

	internal virtual CheckBox CHC10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC10 = value;
		}
	}

	internal virtual CheckBox CHC25
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC25 != null)
			{
				_CHC25.CheckedChanged -= CHC25_CheckedChanged;
			}
			_CHC25 = value;
			if (_CHC25 != null)
			{
				_CHC25.CheckedChanged += CHC25_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC23
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC23 != null)
			{
				_CHC23.CheckedChanged -= CHC23_CheckedChanged;
			}
			_CHC23 = value;
			if (_CHC23 != null)
			{
				_CHC23.CheckedChanged += CHC23_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC24
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC24 != null)
			{
				_CHC24.CheckedChanged -= CHC24_CheckedChanged;
			}
			_CHC24 = value;
			if (_CHC24 != null)
			{
				_CHC24.CheckedChanged += CHC24_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC22
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC22 != null)
			{
				_CHC22.CheckedChanged -= CHC22_CheckedChanged;
			}
			_CHC22 = value;
			if (_CHC22 != null)
			{
				_CHC22.CheckedChanged += CHC22_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC14
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC14 != null)
			{
				_CHC14.CheckedChanged -= CHC14_CheckedChanged;
			}
			_CHC14 = value;
			if (_CHC14 != null)
			{
				_CHC14.CheckedChanged += CHC14_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC12
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC12 != null)
			{
				_CHC12.CheckedChanged -= CHC12_CheckedChanged;
			}
			_CHC12 = value;
			if (_CHC12 != null)
			{
				_CHC12.CheckedChanged += CHC12_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHC5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHC5 != null)
			{
				_CHC5.CheckedChanged -= CHC5_CheckedChanged;
			}
			_CHC5 = value;
			if (_CHC5 != null)
			{
				_CHC5.CheckedChanged += CHC5_CheckedChanged;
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

	internal virtual CheckBox CHSCon
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSCon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSCon = value;
		}
	}

	internal virtual CheckBox CHSCit
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSCit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSCit = value;
		}
	}

	internal virtual ComboBox CBEstacionE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstacionE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEstacionE = value;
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

	internal virtual Button BSeleccionarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionarE != null)
			{
				_BSeleccionarE.Click -= BSeleccionarE_Click;
			}
			_BSeleccionarE = value;
			if (_BSeleccionarE != null)
			{
				_BSeleccionarE.Click += BSeleccionarE_Click;
			}
		}
	}

	internal virtual ComboBox CBEstacionC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstacionC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEstacionC = value;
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

	internal virtual Button BSeleccionarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionarC != null)
			{
				_BSeleccionarC.Click -= BSeleccionarC_Click;
			}
			_BSeleccionarC = value;
			if (_BSeleccionarC != null)
			{
				_BSeleccionarC.Click += BSeleccionarC_Click;
			}
		}
	}

	internal virtual ComboBox CBEstacionB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstacionB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEstacionB = value;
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

	internal virtual Button BSeleccionarB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionarB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionarB != null)
			{
				_BSeleccionarB.Click -= BSeleccionarB_Click;
			}
			_BSeleccionarB = value;
			if (_BSeleccionarB != null)
			{
				_BSeleccionarB.Click += BSeleccionarB_Click;
			}
		}
	}

	internal virtual TextBox TBVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVersion = value;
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

	internal virtual TextBox TBSerie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSerie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSerie = value;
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

	internal virtual CheckBox CHRecPdfC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecPdfC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecPdfC = value;
		}
	}

	internal virtual CheckBox CHRecVPC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecVPC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecVPC = value;
		}
	}

	internal virtual CheckBox CHImprRC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHImprRC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHImprRC = value;
		}
	}

	internal virtual CheckBox CHSgte
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSgte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSgte = value;
		}
	}

	internal virtual CheckBox CHCRed
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCRed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCRed != null)
			{
				_CHCRed.CheckedChanged -= CHCRed_CheckedChanged;
			}
			_CHCRed = value;
			if (_CHCRed != null)
			{
				_CHCRed.CheckedChanged += CHCRed_CheckedChanged;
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

	internal virtual CheckBox CHCWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCWeb != null)
			{
				_CHCWeb.CheckedChanged -= CHCWeb_CheckedChanged;
			}
			_CHCWeb = value;
			if (_CHCWeb != null)
			{
				_CHCWeb.CheckedChanged += CHCWeb_CheckedChanged;
			}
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

	internal virtual ComboBox CBEstacionR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstacionR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEstacionR = value;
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

	internal virtual Button BAceptarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarR != null)
			{
				_BAceptarR.Click -= BAceptarR_Click;
			}
			_BAceptarR = value;
			if (_BAceptarR != null)
			{
				_BAceptarR.Click += BAceptarR_Click;
			}
		}
	}

	internal virtual RadioButton RBParalelo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBParalelo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBParalelo2 = value;
		}
	}

	internal virtual TextBox TBSerial2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSerial2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSerial2 = value;
		}
	}

	internal virtual Button BSeleccionarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionarR != null)
			{
				_BSeleccionarR.Click -= BSeleccionarR_Click;
			}
			_BSeleccionarR = value;
			if (_BSeleccionarR != null)
			{
				_BSeleccionarR.Click += BSeleccionarR_Click;
			}
		}
	}

	internal virtual Button BCancelarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarR != null)
			{
				_BCancelarR.Click -= BCancelarR_Click;
			}
			_BCancelarR = value;
			if (_BCancelarR != null)
			{
				_BCancelarR.Click += BCancelarR_Click;
			}
		}
	}

	internal virtual RadioButton RBSerial2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSerial2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSerial2 = value;
		}
	}

	internal virtual Button BModificarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarR != null)
			{
				_BModificarR.Click -= BModificarR_Click;
			}
			_BModificarR = value;
			if (_BModificarR != null)
			{
				_BModificarR.Click += BModificarR_Click;
			}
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

	internal virtual TextBox TBUsb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsb2 = value;
		}
	}

	internal virtual RadioButton RBUsb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUsb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBUsb2 = value;
		}
	}

	internal virtual TextBox TBParalelo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParalelo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParalelo2 = value;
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

	internal virtual RadioButton RBHC
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBHC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBHC = value;
		}
	}

	internal virtual RadioButton RBHF
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBHF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBHF = value;
		}
	}

	internal virtual GroupBox GBHistorico
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBHistorico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBHistorico = value;
		}
	}

	internal virtual CheckBox CHHR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHHR = value;
		}
	}

	internal virtual TextBox TBVirtual
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVirtual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVirtual = value;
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

	internal virtual Button BCrearE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE != null)
			{
				_BCrearE.Click -= BCrearE_Click;
			}
			_BCrearE = value;
			if (_BCrearE != null)
			{
				_BCrearE.Click += BCrearE_Click;
			}
		}
	}

	public Menu52_ParametrizacionLocal()
	{
		Load += Configuracion_Load;
		FormClosing += Me_FormClosing;
		Activated += ParamLocal_Activated;
		__ENCList.Add(new WeakReference(this));
		petterns = new string[1] { "*.txt" };
		e_hab = new byte[40];
		e_max = new byte[40];
		e_posX = new string[40];
		e_posY = new string[40];
		e_rot = new string[40];
		e_expX = new string[40];
		e_expY = new string[40];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu52_ParametrizacionLocal));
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
		this.Label23 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.CBEstacionB = new System.Windows.Forms.ComboBox();
		this.Label19 = new System.Windows.Forms.Label();
		this._BSeleccionarB = new System.Windows.Forms.Button();
		this._BSeleccionarB.Click += new System.EventHandler(this.BSeleccionarB_Click);
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.TBAncho = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.TBMargen1 = new System.Windows.Forms.TextBox();
		this.GBPrueba = new System.Windows.Forms.GroupBox();
		this.CHSoloCB = new System.Windows.Forms.CheckBox();
		this._BImprimir = new System.Windows.Forms.Button();
		this._BImprimir.Click += new System.EventHandler(this.BImprimir_Click);
		this.TBEtiqueta = new System.Windows.Forms.TextBox();
		this.GBInterfaz = new System.Windows.Forms.GroupBox();
		this.TBVirtual = new System.Windows.Forms.TextBox();
		this.TBPto = new System.Windows.Forms.TextBox();
		this.TBUsb = new System.Windows.Forms.TextBox();
		this.RBUsb = new System.Windows.Forms.RadioButton();
		this.TBParalelo = new System.Windows.Forms.TextBox();
		this.TBSerial = new System.Windows.Forms.TextBox();
		this.RBRed = new System.Windows.Forms.RadioButton();
		this.RBParalelo = new System.Windows.Forms.RadioButton();
		this.RBSerial = new System.Windows.Forms.RadioButton();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this.Label29 = new System.Windows.Forms.Label();
		this._BModificarB = new System.Windows.Forms.Button();
		this._BModificarB.Click += new System.EventHandler(this.BModificarB_Click);
		this._BCancelarB = new System.Windows.Forms.Button();
		this._BCancelarB.Click += new System.EventHandler(this.BCancelarB_Click);
		this._BAceptarB = new System.Windows.Forms.Button();
		this._BAceptarB.Click += new System.EventHandler(this.BAceptarB_Click);
		this.Panel8 = new System.Windows.Forms.Panel();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.ListBox1 = new System.Windows.Forms.ListBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._DGVImpresoras = new System.Windows.Forms.DataGridView();
		this._DGVImpresoras.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVImpresoras_CellBeginEdit);
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
		this._BBuscarI = new System.Windows.Forms.Button();
		this._BBuscarI.Click += new System.EventHandler(this.BBuscarI_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel6 = new System.Windows.Forms.Panel();
		this._BCrearE = new System.Windows.Forms.Button();
		this._BCrearE.Click += new System.EventHandler(this.BCrearE_Click);
		this.TBSerie = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBVersion = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.CBEstacionE = new System.Windows.Forms.ComboBox();
		this.TBCliente = new System.Windows.Forms.TextBox();
		this._BSeleccionarE = new System.Windows.Forms.Button();
		this._BSeleccionarE.Click += new System.EventHandler(this.BSeleccionarE_Click);
		this.Label18 = new System.Windows.Forms.Label();
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this.CHParcial = new System.Windows.Forms.CheckBox();
		this.CBElemento1 = new System.Windows.Forms.ComboBox();
		this.TBDescripcion = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.CHServidor = new System.Windows.Forms.CheckBox();
		this.TBNumero = new System.Windows.Forms.TextBox();
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this.TBNombre = new System.Windows.Forms.TextBox();
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this.Label7 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.TBDedicado = new System.Windows.Forms.TextBox();
		this.Panel10 = new System.Windows.Forms.Panel();
		this.DGVIngresos = new System.Windows.Forms.DataGridView();
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.Panel1 = new System.Windows.Forms.Panel();
		this.CBEstacionC = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
		this._BSeleccionarC = new System.Windows.Forms.Button();
		this._BSeleccionarC.Click += new System.EventHandler(this.BSeleccionarC_Click);
		this.GBComportamiento = new System.Windows.Forms.GroupBox();
		this.CHDual = new System.Windows.Forms.CheckBox();
		this.Label24 = new System.Windows.Forms.Label();
		this._CHCWeb = new System.Windows.Forms.CheckBox();
		this._CHCWeb.CheckedChanged += new System.EventHandler(this.CHCWeb_CheckedChanged);
		this._CHCRed = new System.Windows.Forms.CheckBox();
		this._CHCRed.CheckedChanged += new System.EventHandler(this.CHCRed_CheckedChanged);
		this._CHC25 = new System.Windows.Forms.CheckBox();
		this._CHC25.CheckedChanged += new System.EventHandler(this.CHC25_CheckedChanged);
		this.CHC20 = new System.Windows.Forms.CheckBox();
		this.CHC30 = new System.Windows.Forms.CheckBox();
		this.CHC29 = new System.Windows.Forms.CheckBox();
		this.CHC10 = new System.Windows.Forms.CheckBox();
		this._CHC23 = new System.Windows.Forms.CheckBox();
		this._CHC23.CheckedChanged += new System.EventHandler(this.CHC23_CheckedChanged);
		this._CHC24 = new System.Windows.Forms.CheckBox();
		this._CHC24.CheckedChanged += new System.EventHandler(this.CHC24_CheckedChanged);
		this._CHC22 = new System.Windows.Forms.CheckBox();
		this._CHC22.CheckedChanged += new System.EventHandler(this.CHC22_CheckedChanged);
		this._CHC14 = new System.Windows.Forms.CheckBox();
		this._CHC14.CheckedChanged += new System.EventHandler(this.CHC14_CheckedChanged);
		this._CHC12 = new System.Windows.Forms.CheckBox();
		this._CHC12.CheckedChanged += new System.EventHandler(this.CHC12_CheckedChanged);
		this._CHC5 = new System.Windows.Forms.CheckBox();
		this._CHC5.CheckedChanged += new System.EventHandler(this.CHC5_CheckedChanged);
		this._CHC3 = new System.Windows.Forms.CheckBox();
		this._CHC3.CheckedChanged += new System.EventHandler(this.CHC3_CheckedChanged);
		this._CHC4 = new System.Windows.Forms.CheckBox();
		this._CHC4.CheckedChanged += new System.EventHandler(this.CHC4_CheckedChanged);
		this._CHC2 = new System.Windows.Forms.CheckBox();
		this._CHC2.CheckedChanged += new System.EventHandler(this.CHC2_CheckedChanged);
		this.CHC26 = new System.Windows.Forms.CheckBox();
		this._CHC21 = new System.Windows.Forms.CheckBox();
		this._CHC21.CheckedChanged += new System.EventHandler(this.CHES_CheckedChanged);
		this.CHC27 = new System.Windows.Forms.CheckBox();
		this.CHC1 = new System.Windows.Forms.CheckBox();
		this._CHC11 = new System.Windows.Forms.CheckBox();
		this._CHC11.CheckedChanged += new System.EventHandler(this.CHIP_CheckedChanged);
		this.GBRutaME = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this._BRutaME = new System.Windows.Forms.Button();
		this._BRutaME.Click += new System.EventHandler(this.BRutaME_Click);
		this.TBRutaME = new System.Windows.Forms.TextBox();
		this._BCancelarC = new System.Windows.Forms.Button();
		this._BCancelarC.Click += new System.EventHandler(this.BCancelarC_Click);
		this._BAceptarC = new System.Windows.Forms.Button();
		this._BAceptarC.Click += new System.EventHandler(this.BAceptarC_Click);
		this._BModificarC = new System.Windows.Forms.Button();
		this._BModificarC.Click += new System.EventHandler(this.BModificarC_Click);
		this.GBIngreso = new System.Windows.Forms.GroupBox();
		this.CHRecep = new System.Windows.Forms.CheckBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.GBHistorico = new System.Windows.Forms.GroupBox();
		this.CHHR = new System.Windows.Forms.CheckBox();
		this.RBHC = new System.Windows.Forms.RadioButton();
		this.RBHF = new System.Windows.Forms.RadioButton();
		this._CHPost = new System.Windows.Forms.CheckBox();
		this._CHPost.CheckedChanged += new System.EventHandler(this.CHPost_CheckedChanged);
		this.CHSgte = new System.Windows.Forms.CheckBox();
		this.CHRecPdfC = new System.Windows.Forms.CheckBox();
		this.CHRecVPC = new System.Windows.Forms.CheckBox();
		this.CHImprRC = new System.Windows.Forms.CheckBox();
		this.CHSCon = new System.Windows.Forms.CheckBox();
		this.CHSCit = new System.Windows.Forms.CheckBox();
		this.CHSelM = new System.Windows.Forms.CheckBox();
		this.CHRecPdfP = new System.Windows.Forms.CheckBox();
		this.CHRecVPP = new System.Windows.Forms.CheckBox();
		this.CHResumen2 = new System.Windows.Forms.CheckBox();
		this.CHResumen = new System.Windows.Forms.CheckBox();
		this._CHDia = new System.Windows.Forms.CheckBox();
		this._CHDia.CheckedChanged += new System.EventHandler(this.CHDia_CheckedChanged);
		this.CHImprRP = new System.Windows.Forms.CheckBox();
		this.CHSIng = new System.Windows.Forms.CheckBox();
		this.CHImprE = new System.Windows.Forms.CheckBox();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label8 = new System.Windows.Forms.Label();
		this.CBSeleccion = new System.Windows.Forms.ComboBox();
		this._BMemorizar = new System.Windows.Forms.Button();
		this._BMemorizar.Click += new System.EventHandler(this.BMem_Click);
		this._BSeleccionar = new System.Windows.Forms.Button();
		this._BSeleccionar.Click += new System.EventHandler(this.BSel_Click);
		this._BCambiar = new System.Windows.Forms.Button();
		this._BCambiar.Click += new System.EventHandler(this.BDes_Click);
		this.TBUbicacion = new System.Windows.Forms.TextBox();
		this.TBBase = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.BModificarP = new System.Windows.Forms.Button();
		this.BCancelarP = new System.Windows.Forms.Button();
		this.BAceptarP = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PBFondo = new System.Windows.Forms.PictureBox();
		this.TBArchivo = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.BRuta = new System.Windows.Forms.Button();
		this.TBRuta = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.SerialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.Panel4 = new System.Windows.Forms.Panel();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GBPredet = new System.Windows.Forms.GroupBox();
		this.RB41 = new System.Windows.Forms.RadioButton();
		this.RB00 = new System.Windows.Forms.RadioButton();
		this.RB12 = new System.Windows.Forms.RadioButton();
		this.RB44 = new System.Windows.Forms.RadioButton();
		this.RB11 = new System.Windows.Forms.RadioButton();
		this.RB43 = new System.Windows.Forms.RadioButton();
		this.RB22 = new System.Windows.Forms.RadioButton();
		this.RB42 = new System.Windows.Forms.RadioButton();
		this.RB21 = new System.Windows.Forms.RadioButton();
		this.RB23 = new System.Windows.Forms.RadioButton();
		this._BModificarO = new System.Windows.Forms.Button();
		this._BModificarO.Click += new System.EventHandler(this.BModificarO_Click);
		this._BCancelarO = new System.Windows.Forms.Button();
		this._BCancelarO.Click += new System.EventHandler(this.BCancelarO_Click);
		this._BAceptarO = new System.Windows.Forms.Button();
		this._BAceptarO.Click += new System.EventHandler(this.BAceptarO_Click);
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
		this.Panel5 = new System.Windows.Forms.Panel();
		this._BLimpiarDat = new System.Windows.Forms.Button();
		this._BLimpiarDat.Click += new System.EventHandler(this.BLimpiarDat_Click);
		this._BTraerCon = new System.Windows.Forms.Button();
		this._BTraerCon.Click += new System.EventHandler(this.BTraerCon_Click);
		this._BSubirCon = new System.Windows.Forms.Button();
		this._BSubirCon.Click += new System.EventHandler(this.BSubirCon_Click);
		this._BLimpiarCon = new System.Windows.Forms.Button();
		this._BLimpiarCon.Click += new System.EventHandler(this.BLimpiarCon_Click);
		this._BLimpiarCor = new System.Windows.Forms.Button();
		this._BLimpiarCor.Click += new System.EventHandler(this.BLimpiarCor_Click);
		this._BLimpiarInf = new System.Windows.Forms.Button();
		this._BLimpiarInf.Click += new System.EventHandler(this.BLimpiarInf_Click);
		this.Label16 = new System.Windows.Forms.Label();
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.Label17 = new System.Windows.Forms.Label();
		this.Panel9 = new System.Windows.Forms.Panel();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.TBUsb2 = new System.Windows.Forms.TextBox();
		this.RBUsb2 = new System.Windows.Forms.RadioButton();
		this.CBEstacionR = new System.Windows.Forms.ComboBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.TBParalelo2 = new System.Windows.Forms.TextBox();
		this._BAceptarR = new System.Windows.Forms.Button();
		this._BAceptarR.Click += new System.EventHandler(this.BAceptarR_Click);
		this.RBParalelo2 = new System.Windows.Forms.RadioButton();
		this.TBSerial2 = new System.Windows.Forms.TextBox();
		this._BSeleccionarR = new System.Windows.Forms.Button();
		this._BSeleccionarR.Click += new System.EventHandler(this.BSeleccionarR_Click);
		this._BCancelarR = new System.Windows.Forms.Button();
		this._BCancelarR.Click += new System.EventHandler(this.BCancelarR_Click);
		this.RBSerial2 = new System.Windows.Forms.RadioButton();
		this._BModificarR = new System.Windows.Forms.Button();
		this._BModificarR.Click += new System.EventHandler(this.BModificarR_Click);
		this.Label26 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.MSPrincipal.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GBPrueba.SuspendLayout();
		this.GBInterfaz.SuspendLayout();
		this.Panel8.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVImpresoras).BeginInit();
		this.Panel6.SuspendLayout();
		this.Panel10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVIngresos).BeginInit();
		this.Panel1.SuspendLayout();
		this.GBComportamiento.SuspendLayout();
		this.GBRutaME.SuspendLayout();
		this.GBIngreso.SuspendLayout();
		this.GBHistorico.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PBFondo).BeginInit();
		this.Panel4.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.TabPage2.SuspendLayout();
		this.GBPredet.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel9.SuspendLayout();
		this.Panel7.SuspendLayout();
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
		this.MSPrincipal.TabIndex = 47;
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
		this._TSMILocal.Enabled = false;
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
		this.Label23.AutoSize = true;
		this.Label23.BackColor = System.Drawing.Color.Transparent;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label23;
		location = new System.Drawing.Point(23, 259);
		label.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label2 = this.Label23;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.Label23.TabIndex = 61;
		this.Label23.Text = "Ingresos";
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.Color.Transparent;
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label12;
		location = new System.Drawing.Point(707, 30);
		label3.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label4 = this.Label12;
		size = new System.Drawing.Size(86, 13);
		label4.Size = size;
		this.Label12.TabIndex = 58;
		this.Label12.Text = "Dispositivos";
		this.CBEstacionB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEstacionB.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEstacionB.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEstacionB = this.CBEstacionB;
		location = new System.Drawing.Point(69, 193);
		cBEstacionB.Location = location;
		this.CBEstacionB.Name = "CBEstacionB";
		System.Windows.Forms.ComboBox cBEstacionB2 = this.CBEstacionB;
		size = new System.Drawing.Size(47, 22);
		cBEstacionB2.Size = size;
		this.CBEstacionB.TabIndex = 80;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label19;
		location = new System.Drawing.Point(13, 197);
		label5.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label6 = this.Label19;
		size = new System.Drawing.Size(54, 13);
		label6.Size = size;
		this.Label19.TabIndex = 79;
		this.Label19.Text = "Estación";
		System.Windows.Forms.Button bSeleccionarB = this._BSeleccionarB;
		location = new System.Drawing.Point(118, 192);
		bSeleccionarB.Location = location;
		this._BSeleccionarB.Name = "BSeleccionarB";
		System.Windows.Forms.Button bSeleccionarB2 = this._BSeleccionarB;
		size = new System.Drawing.Size(81, 24);
		bSeleccionarB2.Size = size;
		this._BSeleccionarB.TabIndex = 78;
		this._BSeleccionarB.Text = "Seleccionar";
		this._BSeleccionarB.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.Label28);
		this.GroupBox7.Controls.Add(this.TBAncho);
		this.GroupBox7.Controls.Add(this.Label25);
		this.GroupBox7.Controls.Add(this.TBMargen1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(76, 144);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(212, 43);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 77;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Márgenes";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label28;
		location = new System.Drawing.Point(6, 17);
		label7.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label8 = this.Label28;
		size = new System.Drawing.Size(56, 13);
		label8.Size = size;
		this.Label28.TabIndex = 60;
		this.Label28.Text = "Superior";
		this.TBAncho.BackColor = System.Drawing.SystemColors.Control;
		this.TBAncho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAncho.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAncho = this.TBAncho;
		location = new System.Drawing.Point(65, 13);
		tBAncho.Location = location;
		this.TBAncho.MaxLength = 50;
		this.TBAncho.Name = "TBAncho";
		this.TBAncho.ReadOnly = true;
		System.Windows.Forms.TextBox tBAncho2 = this.TBAncho;
		size = new System.Drawing.Size(36, 23);
		tBAncho2.Size = size;
		this.TBAncho.TabIndex = 59;
		this.TBAncho.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label25;
		location = new System.Drawing.Point(105, 17);
		label9.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label10 = this.Label25;
		size = new System.Drawing.Size(61, 13);
		label10.Size = size;
		this.Label25.TabIndex = 54;
		this.Label25.Text = "Izquierdo";
		this.TBMargen1.BackColor = System.Drawing.SystemColors.Control;
		this.TBMargen1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBMargen1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMargen = this.TBMargen1;
		location = new System.Drawing.Point(168, 13);
		tBMargen.Location = location;
		this.TBMargen1.MaxLength = 50;
		this.TBMargen1.Name = "TBMargen1";
		this.TBMargen1.ReadOnly = true;
		System.Windows.Forms.TextBox tBMargen2 = this.TBMargen1;
		size = new System.Drawing.Size(36, 23);
		tBMargen2.Size = size;
		this.TBMargen1.TabIndex = 53;
		this.TBMargen1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GBPrueba.Controls.Add(this.CHSoloCB);
		this.GBPrueba.Controls.Add(this._BImprimir);
		this.GBPrueba.Controls.Add(this.TBEtiqueta);
		System.Windows.Forms.GroupBox gBPrueba = this.GBPrueba;
		location = new System.Drawing.Point(13, 222);
		gBPrueba.Location = location;
		this.GBPrueba.Name = "GBPrueba";
		System.Windows.Forms.GroupBox gBPrueba2 = this.GBPrueba;
		size = new System.Drawing.Size(278, 50);
		gBPrueba2.Size = size;
		this.GBPrueba.TabIndex = 76;
		this.GBPrueba.TabStop = false;
		this.GBPrueba.Text = "Etiqueta de Prueba";
		this.CHSoloCB.Checked = true;
		this.CHSoloCB.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHSoloCB = this.CHSoloCB;
		location = new System.Drawing.Point(221, 16);
		cHSoloCB.Location = location;
		this.CHSoloCB.Name = "CHSoloCB";
		System.Windows.Forms.CheckBox cHSoloCB2 = this.CHSoloCB;
		size = new System.Drawing.Size(53, 30);
		cHSoloCB2.Size = size;
		this.CHSoloCB.TabIndex = 60;
		this.CHSoloCB.Text = "Sólo C.B.";
		this.CHSoloCB.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImprimir = this._BImprimir;
		location = new System.Drawing.Point(146, 18);
		bImprimir.Location = location;
		this._BImprimir.Name = "BImprimir";
		System.Windows.Forms.Button bImprimir2 = this._BImprimir;
		size = new System.Drawing.Size(69, 24);
		bImprimir2.Size = size;
		this._BImprimir.TabIndex = 59;
		this._BImprimir.Text = "Imprimir";
		this._BImprimir.UseVisualStyleBackColor = true;
		this.TBEtiqueta.BackColor = System.Drawing.SystemColors.Control;
		this.TBEtiqueta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEtiqueta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEtiqueta = this.TBEtiqueta;
		location = new System.Drawing.Point(26, 18);
		tBEtiqueta.Location = location;
		this.TBEtiqueta.MaxLength = 0;
		this.TBEtiqueta.Name = "TBEtiqueta";
		System.Windows.Forms.TextBox tBEtiqueta2 = this.TBEtiqueta;
		size = new System.Drawing.Size(111, 23);
		tBEtiqueta2.Size = size;
		this.TBEtiqueta.TabIndex = 58;
		this.GBInterfaz.Controls.Add(this.TBVirtual);
		this.GBInterfaz.Controls.Add(this.TBPto);
		this.GBInterfaz.Controls.Add(this.TBUsb);
		this.GBInterfaz.Controls.Add(this.RBUsb);
		this.GBInterfaz.Controls.Add(this.TBParalelo);
		this.GBInterfaz.Controls.Add(this.TBSerial);
		this.GBInterfaz.Controls.Add(this.RBRed);
		this.GBInterfaz.Controls.Add(this.RBParalelo);
		this.GBInterfaz.Controls.Add(this.RBSerial);
		this.GBInterfaz.Enabled = false;
		System.Windows.Forms.GroupBox gBInterfaz = this.GBInterfaz;
		location = new System.Drawing.Point(14, 4);
		gBInterfaz.Location = location;
		this.GBInterfaz.Name = "GBInterfaz";
		System.Windows.Forms.GroupBox gBInterfaz2 = this.GBInterfaz;
		size = new System.Drawing.Size(274, 140);
		gBInterfaz2.Size = size;
		this.GBInterfaz.TabIndex = 75;
		this.GBInterfaz.TabStop = false;
		this.GBInterfaz.Text = "Medio";
		this.TBVirtual.BackColor = System.Drawing.SystemColors.Control;
		this.TBVirtual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBVirtual.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVirtual = this.TBVirtual;
		location = new System.Drawing.Point(75, 110);
		tBVirtual.Location = location;
		this.TBVirtual.MaxLength = 50;
		this.TBVirtual.Name = "TBVirtual";
		System.Windows.Forms.TextBox tBVirtual2 = this.TBVirtual;
		size = new System.Drawing.Size(191, 23);
		tBVirtual2.Size = size;
		this.TBVirtual.TabIndex = 59;
		this.TBPto.BackColor = System.Drawing.SystemColors.Control;
		this.TBPto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPto.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPto = this.TBPto;
		location = new System.Drawing.Point(34, 110);
		tBPto.Location = location;
		this.TBPto.MaxLength = 2;
		this.TBPto.Name = "TBPto";
		System.Windows.Forms.TextBox tBPto2 = this.TBPto;
		size = new System.Drawing.Size(36, 23);
		tBPto2.Size = size;
		this.TBPto.TabIndex = 58;
		this.TBPto.Text = "1";
		this.TBUsb.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsb.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsb = this.TBUsb;
		location = new System.Drawing.Point(34, 69);
		tBUsb.Location = location;
		this.TBUsb.MaxLength = 50;
		this.TBUsb.Name = "TBUsb";
		System.Windows.Forms.TextBox tBUsb2 = this.TBUsb;
		size = new System.Drawing.Size(232, 23);
		tBUsb2.Size = size;
		this.TBUsb.TabIndex = 57;
		this.TBUsb.Text = "USB1";
		this.RBUsb.AutoSize = true;
		System.Windows.Forms.RadioButton rBUsb = this.RBUsb;
		location = new System.Drawing.Point(14, 53);
		rBUsb.Location = location;
		this.RBUsb.Name = "RBUsb";
		System.Windows.Forms.RadioButton rBUsb2 = this.RBUsb;
		size = new System.Drawing.Size(86, 17);
		rBUsb2.Size = size;
		this.RBUsb.TabIndex = 56;
		this.RBUsb.TabStop = true;
		this.RBUsb.Text = "puerto usb";
		this.RBUsb.UseVisualStyleBackColor = true;
		this.TBParalelo.BackColor = System.Drawing.SystemColors.Control;
		this.TBParalelo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParalelo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParalelo = this.TBParalelo;
		location = new System.Drawing.Point(138, 29);
		tBParalelo.Location = location;
		this.TBParalelo.MaxLength = 4;
		this.TBParalelo.Name = "TBParalelo";
		System.Windows.Forms.TextBox tBParalelo2 = this.TBParalelo;
		size = new System.Drawing.Size(60, 23);
		tBParalelo2.Size = size;
		this.TBParalelo.TabIndex = 55;
		this.TBParalelo.Text = "LPT1";
		this.TBSerial.BackColor = System.Drawing.SystemColors.Control;
		this.TBSerial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSerial.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSerial = this.TBSerial;
		location = new System.Drawing.Point(34, 30);
		tBSerial.Location = location;
		this.TBSerial.MaxLength = 4;
		this.TBSerial.Name = "TBSerial";
		System.Windows.Forms.TextBox tBSerial2 = this.TBSerial;
		size = new System.Drawing.Size(60, 23);
		tBSerial2.Size = size;
		this.TBSerial.TabIndex = 54;
		this.TBSerial.Text = "COM1";
		this.RBRed.AutoSize = true;
		this.RBRed.Checked = true;
		System.Windows.Forms.RadioButton rBRed = this.RBRed;
		location = new System.Drawing.Point(14, 92);
		rBRed.Location = location;
		this.RBRed.Name = "RBRed";
		System.Windows.Forms.RadioButton rBRed2 = this.RBRed;
		size = new System.Drawing.Size(143, 17);
		rBRed2.Size = size;
		this.RBRed.TabIndex = 2;
		this.RBRed.TabStop = true;
		this.RBRed.Text = "puerto virtual en red";
		this.RBRed.UseVisualStyleBackColor = true;
		this.RBParalelo.AutoSize = true;
		System.Windows.Forms.RadioButton rBParalelo = this.RBParalelo;
		location = new System.Drawing.Point(118, 13);
		rBParalelo.Location = location;
		this.RBParalelo.Name = "RBParalelo";
		System.Windows.Forms.RadioButton rBParalelo2 = this.RBParalelo;
		size = new System.Drawing.Size(112, 17);
		rBParalelo2.Size = size;
		this.RBParalelo.TabIndex = 1;
		this.RBParalelo.TabStop = true;
		this.RBParalelo.Text = "puerto paralelo";
		this.RBParalelo.UseVisualStyleBackColor = true;
		this.RBSerial.AutoSize = true;
		System.Windows.Forms.RadioButton rBSerial = this.RBSerial;
		location = new System.Drawing.Point(14, 13);
		rBSerial.Location = location;
		this.RBSerial.Name = "RBSerial";
		System.Windows.Forms.RadioButton rBSerial2 = this.RBSerial;
		size = new System.Drawing.Size(97, 17);
		rBSerial2.Size = size;
		this.RBSerial.TabIndex = 0;
		this.RBSerial.TabStop = true;
		this.RBSerial.Text = "puerto serial";
		this.RBSerial.UseVisualStyleBackColor = true;
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Enabled = false;
		this.CBFormato.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormato.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(25, 159);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(36, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 74;
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label29;
		location = new System.Drawing.Point(16, 144);
		label11.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label12 = this.Label29;
		size = new System.Drawing.Size(54, 13);
		label12.Size = size;
		this.Label29.TabIndex = 62;
		this.Label29.Text = "Formato";
		System.Windows.Forms.Button bModificarB = this._BModificarB;
		location = new System.Drawing.Point(213, 192);
		bModificarB.Location = location;
		this._BModificarB.Name = "BModificarB";
		System.Windows.Forms.Button bModificarB2 = this._BModificarB;
		size = new System.Drawing.Size(69, 24);
		bModificarB2.Size = size;
		this._BModificarB.TabIndex = 48;
		this._BModificarB.Text = "Modificar";
		this._BModificarB.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarB = this._BCancelarB;
		location = new System.Drawing.Point(220, 192);
		bCancelarB.Location = location;
		this._BCancelarB.Name = "BCancelarB";
		System.Windows.Forms.Button bCancelarB2 = this._BCancelarB;
		size = new System.Drawing.Size(69, 24);
		bCancelarB2.Size = size;
		this._BCancelarB.TabIndex = 47;
		this._BCancelarB.Text = "Cancelar";
		this._BCancelarB.UseVisualStyleBackColor = true;
		this._BCancelarB.Visible = false;
		System.Windows.Forms.Button bAceptarB = this._BAceptarB;
		location = new System.Drawing.Point(145, 192);
		bAceptarB.Location = location;
		this._BAceptarB.Name = "BAceptarB";
		System.Windows.Forms.Button bAceptarB2 = this._BAceptarB;
		size = new System.Drawing.Size(69, 24);
		bAceptarB2.Size = size;
		this._BAceptarB.TabIndex = 46;
		this._BAceptarB.Text = "Aceptar";
		this._BAceptarB.UseVisualStyleBackColor = true;
		this._BAceptarB.Visible = false;
		this.Panel8.BackColor = System.Drawing.Color.Transparent;
		this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel8.Controls.Add(this.GroupBox6);
		this.Panel8.Controls.Add(this.GroupBox5);
		System.Windows.Forms.Panel panel = this.Panel8;
		location = new System.Drawing.Point(693, 37);
		panel.Location = location;
		this.Panel8.Name = "Panel8";
		System.Windows.Forms.Panel panel2 = this.Panel8;
		size = new System.Drawing.Size(304, 221);
		panel2.Size = size;
		this.Panel8.TabIndex = 56;
		this.GroupBox6.Controls.Add(this.ListBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(12, 165);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(281, 48);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 60;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Puertos Seriales";
		this.ListBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.ListBox1;
		location = new System.Drawing.Point(120, 12);
		listBox.Location = location;
		this.ListBox1.Name = "ListBox1";
		System.Windows.Forms.ListBox listBox2 = this.ListBox1;
		size = new System.Drawing.Size(84, 30);
		listBox2.Size = size;
		this.ListBox1.TabIndex = 60;
		this.GroupBox5.Controls.Add(this._BCancelarI);
		this.GroupBox5.Controls.Add(this._DGVImpresoras);
		this.GroupBox5.Controls.Add(this._BModificarI);
		this.GroupBox5.Controls.Add(this._BAceptarI);
		this.GroupBox5.Controls.Add(this._BBuscarI);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(11, 5);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(283, 160);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 59;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Impresoras";
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(209, 128);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(69, 24);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 56;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		this._DGVImpresoras.AllowUserToAddRows = false;
		this._DGVImpresoras.AllowUserToDeleteRows = false;
		this._DGVImpresoras.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVImpresoras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVImpresoras = this._DGVImpresoras;
		location = new System.Drawing.Point(7, 16);
		dGVImpresoras.Location = location;
		this._DGVImpresoras.Name = "DGVImpresoras";
		this._DGVImpresoras.ReadOnly = true;
		this._DGVImpresoras.RowHeadersWidth = 24;
		this._DGVImpresoras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVImpresoras.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVImpresoras2 = this._DGVImpresoras;
		size = new System.Drawing.Size(270, 109);
		dGVImpresoras2.Size = size;
		this._DGVImpresoras.TabIndex = 54;
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(82, 128);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(69, 24);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 58;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(134, 128);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(69, 24);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 55;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		System.Windows.Forms.Button bBuscarI = this._BBuscarI;
		location = new System.Drawing.Point(7, 128);
		bBuscarI.Location = location;
		this._BBuscarI.Name = "BBuscarI";
		System.Windows.Forms.Button bBuscarI2 = this._BBuscarI;
		size = new System.Drawing.Size(69, 24);
		bBuscarI2.Size = size;
		this._BBuscarI.TabIndex = 57;
		this._BBuscarI.Text = "Buscar";
		this._BBuscarI.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(22, 30);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label14.Size = size;
		this.Label2.TabIndex = 52;
		this.Label2.Text = "Estación";
		this.Panel6.BackColor = System.Drawing.Color.Transparent;
		this.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel6.Controls.Add(this._BCrearE);
		this.Panel6.Controls.Add(this.TBSerie);
		this.Panel6.Controls.Add(this.Label22);
		this.Panel6.Controls.Add(this.TBVersion);
		this.Panel6.Controls.Add(this.Label21);
		this.Panel6.Controls.Add(this.CBEstacionE);
		this.Panel6.Controls.Add(this.TBCliente);
		this.Panel6.Controls.Add(this._BSeleccionarE);
		this.Panel6.Controls.Add(this.Label18);
		this.Panel6.Controls.Add(this._BModificarE);
		this.Panel6.Controls.Add(this.CHParcial);
		this.Panel6.Controls.Add(this.CBElemento1);
		this.Panel6.Controls.Add(this.TBDescripcion);
		this.Panel6.Controls.Add(this.Label15);
		this.Panel6.Controls.Add(this.Label14);
		this.Panel6.Controls.Add(this.Label1);
		this.Panel6.Controls.Add(this.CHServidor);
		this.Panel6.Controls.Add(this.TBNumero);
		this.Panel6.Controls.Add(this._BCancelarE);
		this.Panel6.Controls.Add(this.TBNombre);
		this.Panel6.Controls.Add(this._BAceptarE);
		this.Panel6.Controls.Add(this.Label7);
		this.Panel6.Controls.Add(this.Label11);
		this.Panel6.Controls.Add(this.TBDedicado);
		this.Panel6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel3 = this.Panel6;
		location = new System.Drawing.Point(11, 37);
		panel3.Location = location;
		this.Panel6.Name = "Panel6";
		System.Windows.Forms.Panel panel4 = this.Panel6;
		size = new System.Drawing.Size(409, 115);
		panel4.Size = size;
		this.Panel6.TabIndex = 53;
		System.Windows.Forms.Button bCrearE = this._BCrearE;
		location = new System.Drawing.Point(301, 84);
		bCrearE.Location = location;
		this._BCrearE.Name = "BCrearE";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE;
		size = new System.Drawing.Size(79, 24);
		bCrearE2.Size = size;
		this._BCrearE.TabIndex = 84;
		this._BCrearE.Text = "Crear";
		this._BCrearE.UseVisualStyleBackColor = true;
		this.TBSerie.BackColor = System.Drawing.SystemColors.Control;
		this.TBSerie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSerie.Enabled = false;
		this.TBSerie.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSerie = this.TBSerie;
		location = new System.Drawing.Point(319, 7);
		tBSerie.Location = location;
		this.TBSerie.MaxLength = 50;
		this.TBSerie.Name = "TBSerie";
		this.TBSerie.ReadOnly = true;
		System.Windows.Forms.TextBox tBSerie2 = this.TBSerie;
		size = new System.Drawing.Size(79, 23);
		tBSerie2.Size = size;
		this.TBSerie.TabIndex = 83;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label22;
		location = new System.Drawing.Point(282, 11);
		label15.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label16 = this.Label22;
		size = new System.Drawing.Size(37, 13);
		label16.Size = size;
		this.Label22.TabIndex = 82;
		this.Label22.Text = "Serie";
		this.TBVersion.BackColor = System.Drawing.SystemColors.Control;
		this.TBVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBVersion.Enabled = false;
		this.TBVersion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVersion = this.TBVersion;
		location = new System.Drawing.Point(69, 32);
		tBVersion.Location = location;
		this.TBVersion.MaxLength = 50;
		this.TBVersion.Name = "TBVersion";
		this.TBVersion.ReadOnly = true;
		System.Windows.Forms.TextBox tBVersion2 = this.TBVersion;
		size = new System.Drawing.Size(75, 23);
		tBVersion2.Size = size;
		this.TBVersion.TabIndex = 81;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label21;
		location = new System.Drawing.Point(6, 36);
		label17.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label18 = this.Label21;
		size = new System.Drawing.Size(49, 13);
		label18.Size = size;
		this.Label21.TabIndex = 80;
		this.Label21.Text = "Versión";
		this.CBEstacionE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEstacionE.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEstacionE.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEstacionE = this.CBEstacionE;
		location = new System.Drawing.Point(70, 85);
		cBEstacionE.Location = location;
		this.CBEstacionE.Name = "CBEstacionE";
		System.Windows.Forms.ComboBox cBEstacionE2 = this.CBEstacionE;
		size = new System.Drawing.Size(47, 22);
		cBEstacionE2.Size = size;
		this.CBEstacionE.TabIndex = 79;
		this.TBCliente.BackColor = System.Drawing.SystemColors.Control;
		this.TBCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCliente.Enabled = false;
		this.TBCliente.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCliente = this.TBCliente;
		location = new System.Drawing.Point(341, 57);
		tBCliente.Location = location;
		this.TBCliente.MaxLength = 50;
		this.TBCliente.Name = "TBCliente";
		System.Windows.Forms.TextBox tBCliente2 = this.TBCliente;
		size = new System.Drawing.Size(57, 23);
		tBCliente2.Size = size;
		this.TBCliente.TabIndex = 43;
		System.Windows.Forms.Button bSeleccionarE = this._BSeleccionarE;
		location = new System.Drawing.Point(119, 84);
		bSeleccionarE.Location = location;
		this._BSeleccionarE.Name = "BSeleccionarE";
		System.Windows.Forms.Button bSeleccionarE2 = this._BSeleccionarE;
		size = new System.Drawing.Size(81, 24);
		bSeleccionarE2.Size = size;
		this._BSeleccionarE.TabIndex = 77;
		this._BSeleccionarE.Text = "Seleccionar";
		this._BSeleccionarE.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label18;
		location = new System.Drawing.Point(12, 89);
		label19.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label20 = this.Label18;
		size = new System.Drawing.Size(54, 13);
		label20.Size = size;
		this.Label18.TabIndex = 78;
		this.Label18.Text = "Estación";
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(217, 84);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(79, 24);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 39;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		this.CHParcial.AutoSize = true;
		System.Windows.Forms.CheckBox cHParcial = this.CHParcial;
		location = new System.Drawing.Point(242, 59);
		cHParcial.Location = location;
		this.CHParcial.Name = "CHParcial";
		System.Windows.Forms.CheckBox cHParcial2 = this.CHParcial;
		size = new System.Drawing.Size(64, 17);
		cHParcial2.Size = size;
		this.CHParcial.TabIndex = 50;
		this.CHParcial.Text = "parcial";
		this.CHParcial.UseVisualStyleBackColor = true;
		this.CBElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento = this.CBElemento1;
		location = new System.Drawing.Point(70, 58);
		cBElemento.Location = location;
		this.CBElemento1.Name = "CBElemento1";
		System.Windows.Forms.ComboBox cBElemento2 = this.CBElemento1;
		size = new System.Drawing.Size(166, 21);
		cBElemento2.Size = size;
		this.CBElemento1.TabIndex = 48;
		this.CBElemento1.Visible = false;
		this.TBDescripcion.BackColor = System.Drawing.SystemColors.Control;
		this.TBDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDescripcion.Enabled = false;
		this.TBDescripcion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDescripcion = this.TBDescripcion;
		location = new System.Drawing.Point(280, 32);
		tBDescripcion.Location = location;
		this.TBDescripcion.MaxLength = 50;
		this.TBDescripcion.Name = "TBDescripcion";
		System.Windows.Forms.TextBox tBDescripcion2 = this.TBDescripcion;
		size = new System.Drawing.Size(118, 23);
		tBDescripcion2.Size = size;
		this.TBDescripcion.TabIndex = 47;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label15;
		location = new System.Drawing.Point(239, 35);
		label21.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label22 = this.Label15;
		size = new System.Drawing.Size(39, 13);
		label22.Size = size;
		this.Label15.TabIndex = 46;
		this.Label15.Text = "Desc.";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label14;
		location = new System.Drawing.Point(6, 61);
		label23.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label24 = this.Label14;
		size = new System.Drawing.Size(60, 13);
		label24.Size = size;
		this.Label14.TabIndex = 44;
		this.Label14.Text = "Dedicado";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label1;
		location = new System.Drawing.Point(321, 60);
		label25.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label26 = this.Label1;
		size = new System.Drawing.Size(19, 13);
		label26.Size = size;
		this.Label1.TabIndex = 42;
		this.Label1.Text = "Id";
		this.CHServidor.AutoSize = true;
		this.CHServidor.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHServidor.Enabled = false;
		this.CHServidor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHServidor = this.CHServidor;
		location = new System.Drawing.Point(145, 33);
		cHServidor.Location = location;
		this.CHServidor.Name = "CHServidor";
		System.Windows.Forms.CheckBox cHServidor2 = this.CHServidor;
		size = new System.Drawing.Size(72, 17);
		cHServidor2.Size = size;
		this.CHServidor.TabIndex = 19;
		this.CHServidor.Text = "Servidor";
		this.CHServidor.UseVisualStyleBackColor = true;
		this.TBNumero.BackColor = System.Drawing.SystemColors.Control;
		this.TBNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNumero.Enabled = false;
		this.TBNumero.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNumero = this.TBNumero;
		location = new System.Drawing.Point(69, 7);
		tBNumero.Location = location;
		this.TBNumero.MaxLength = 5;
		this.TBNumero.Name = "TBNumero";
		System.Windows.Forms.TextBox tBNumero2 = this.TBNumero;
		size = new System.Drawing.Size(37, 23);
		tBNumero2.Size = size;
		this.TBNumero.TabIndex = 18;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(325, 84);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(69, 24);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 41;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Enabled = false;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(155, 7);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(125, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 17;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(249, 84);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(69, 24);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 40;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label7;
		location = new System.Drawing.Point(111, 11);
		label27.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label28 = this.Label7;
		size = new System.Drawing.Size(45, 13);
		label28.Size = size;
		this.Label7.TabIndex = 3;
		this.Label7.Text = "Equipo";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label11;
		location = new System.Drawing.Point(7, 11);
		label29.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label30 = this.Label11;
		size = new System.Drawing.Size(52, 13);
		label30.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Número";
		this.TBDedicado.BackColor = System.Drawing.SystemColors.Control;
		this.TBDedicado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDedicado.Enabled = false;
		this.TBDedicado.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDedicado = this.TBDedicado;
		location = new System.Drawing.Point(69, 57);
		tBDedicado.Location = location;
		this.TBDedicado.MaxLength = 50;
		this.TBDedicado.Name = "TBDedicado";
		System.Windows.Forms.TextBox tBDedicado2 = this.TBDedicado;
		size = new System.Drawing.Size(168, 23);
		tBDedicado2.Size = size;
		this.TBDedicado.TabIndex = 49;
		this.Panel10.BackColor = System.Drawing.Color.Transparent;
		this.Panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel10.Controls.Add(this.DGVIngresos);
		System.Windows.Forms.Panel panel5 = this.Panel10;
		location = new System.Drawing.Point(11, 267);
		panel5.Location = location;
		this.Panel10.Name = "Panel10";
		System.Windows.Forms.Panel panel6 = this.Panel10;
		size = new System.Drawing.Size(375, 167);
		panel6.Size = size;
		this.Panel10.TabIndex = 60;
		this.DGVIngresos.AllowUserToAddRows = false;
		this.DGVIngresos.AllowUserToDeleteRows = false;
		this.DGVIngresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVIngresos = this.DGVIngresos;
		location = new System.Drawing.Point(25, 13);
		dGVIngresos.Location = location;
		this.DGVIngresos.Name = "DGVIngresos";
		this.DGVIngresos.RowHeadersVisible = false;
		this.DGVIngresos.RowHeadersWidth = 24;
		this.DGVIngresos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVIngresos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVIngresos2 = this.DGVIngresos;
		size = new System.Drawing.Size(323, 140);
		dGVIngresos2.Size = size;
		this.DGVIngresos.TabIndex = 56;
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.CBEstacionC);
		this.Panel1.Controls.Add(this.Label13);
		this.Panel1.Controls.Add(this._BSeleccionarC);
		this.Panel1.Controls.Add(this.GBComportamiento);
		this.Panel1.Controls.Add(this.GBRutaME);
		this.Panel1.Controls.Add(this._BCancelarC);
		this.Panel1.Controls.Add(this._BAceptarC);
		this.Panel1.Controls.Add(this._BModificarC);
		this.Panel1.Controls.Add(this.GBIngreso);
		System.Windows.Forms.Panel panel7 = this.Panel1;
		location = new System.Drawing.Point(11, 445);
		panel7.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel8 = this.Panel1;
		size = new System.Drawing.Size(672, 226);
		panel8.Size = size;
		this.Panel1.TabIndex = 62;
		this.CBEstacionC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEstacionC.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEstacionC.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEstacionC = this.CBEstacionC;
		location = new System.Drawing.Point(64, 196);
		cBEstacionC.Location = location;
		this.CBEstacionC.Name = "CBEstacionC";
		System.Windows.Forms.ComboBox cBEstacionC2 = this.CBEstacionC;
		size = new System.Drawing.Size(47, 22);
		cBEstacionC2.Size = size;
		this.CBEstacionC.TabIndex = 76;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label13;
		location = new System.Drawing.Point(6, 200);
		label31.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label32 = this.Label13;
		size = new System.Drawing.Size(54, 13);
		label32.Size = size;
		this.Label13.TabIndex = 75;
		this.Label13.Text = "Estación";
		System.Windows.Forms.Button bSeleccionarC = this._BSeleccionarC;
		location = new System.Drawing.Point(114, 195);
		bSeleccionarC.Location = location;
		this._BSeleccionarC.Name = "BSeleccionarC";
		System.Windows.Forms.Button bSeleccionarC2 = this._BSeleccionarC;
		size = new System.Drawing.Size(81, 24);
		bSeleccionarC2.Size = size;
		this._BSeleccionarC.TabIndex = 65;
		this._BSeleccionarC.Text = "Seleccionar";
		this._BSeleccionarC.UseVisualStyleBackColor = true;
		this.GBComportamiento.Controls.Add(this.CHDual);
		this.GBComportamiento.Controls.Add(this.Label24);
		this.GBComportamiento.Controls.Add(this._CHCWeb);
		this.GBComportamiento.Controls.Add(this._CHCRed);
		this.GBComportamiento.Controls.Add(this._CHC25);
		this.GBComportamiento.Controls.Add(this.CHC20);
		this.GBComportamiento.Controls.Add(this.CHC30);
		this.GBComportamiento.Controls.Add(this.CHC29);
		this.GBComportamiento.Controls.Add(this.CHC10);
		this.GBComportamiento.Controls.Add(this._CHC23);
		this.GBComportamiento.Controls.Add(this._CHC24);
		this.GBComportamiento.Controls.Add(this._CHC22);
		this.GBComportamiento.Controls.Add(this._CHC14);
		this.GBComportamiento.Controls.Add(this._CHC12);
		this.GBComportamiento.Controls.Add(this._CHC5);
		this.GBComportamiento.Controls.Add(this._CHC3);
		this.GBComportamiento.Controls.Add(this._CHC4);
		this.GBComportamiento.Controls.Add(this._CHC2);
		this.GBComportamiento.Controls.Add(this.CHC26);
		this.GBComportamiento.Controls.Add(this._CHC21);
		this.GBComportamiento.Controls.Add(this.CHC27);
		this.GBComportamiento.Controls.Add(this.CHC1);
		this.GBComportamiento.Controls.Add(this._CHC11);
		this.GBComportamiento.Enabled = false;
		System.Windows.Forms.GroupBox gBComportamiento = this.GBComportamiento;
		location = new System.Drawing.Point(7, -2);
		gBComportamiento.Location = location;
		this.GBComportamiento.Name = "GBComportamiento";
		System.Windows.Forms.GroupBox gBComportamiento2 = this.GBComportamiento;
		size = new System.Drawing.Size(374, 150);
		gBComportamiento2.Size = size;
		this.GBComportamiento.TabIndex = 62;
		this.GBComportamiento.TabStop = false;
		this.CHDual.AutoSize = true;
		System.Windows.Forms.CheckBox cHDual = this.CHDual;
		location = new System.Drawing.Point(323, 31);
		cHDual.Location = location;
		this.CHDual.Name = "CHDual";
		System.Windows.Forms.CheckBox cHDual2 = this.CHDual;
		size = new System.Drawing.Size(52, 17);
		cHDual2.Size = size;
		this.CHDual.TabIndex = 233;
		this.CHDual.Text = "Dual";
		this.CHDual.UseVisualStyleBackColor = true;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label24;
		location = new System.Drawing.Point(137, 128);
		label33.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label34 = this.Label24;
		size = new System.Drawing.Size(66, 13);
		label34.Size = size;
		this.Label24.TabIndex = 232;
		this.Label24.Text = "Citaciones";
		this._CHCWeb.AutoSize = true;
		System.Windows.Forms.CheckBox cHCWeb = this._CHCWeb;
		location = new System.Drawing.Point(305, 127);
		cHCWeb.Location = location;
		this._CHCWeb.Name = "CHCWeb";
		System.Windows.Forms.CheckBox cHCWeb2 = this._CHCWeb;
		size = new System.Drawing.Size(70, 17);
		cHCWeb2.Size = size;
		this._CHCWeb.TabIndex = 231;
		this._CHCWeb.Text = "BD web";
		this._CHCWeb.UseVisualStyleBackColor = true;
		this._CHCRed.AutoSize = true;
		System.Windows.Forms.CheckBox cHCRed = this._CHCRed;
		location = new System.Drawing.Point(208, 127);
		cHCRed.Location = location;
		this._CHCRed.Name = "CHCRed";
		System.Windows.Forms.CheckBox cHCRed2 = this._CHCRed;
		size = new System.Drawing.Size(97, 17);
		cHCRed2.Size = size;
		this._CHCRed.TabIndex = 230;
		this._CHCRed.Text = "BD red/local";
		this._CHCRed.UseVisualStyleBackColor = true;
		this._CHC25.AutoSize = true;
		System.Windows.Forms.CheckBox cHC = this._CHC25;
		location = new System.Drawing.Point(267, 81);
		cHC.Location = location;
		this._CHC25.Name = "CHC25";
		System.Windows.Forms.CheckBox cHC2 = this._CHC25;
		size = new System.Drawing.Size(56, 17);
		cHC2.Size = size;
		this._CHC25.TabIndex = 73;
		this._CHC25.Text = "SW 2";
		this._CHC25.UseVisualStyleBackColor = true;
		this.CHC20.AutoSize = true;
		System.Windows.Forms.CheckBox cHC3 = this.CHC20;
		location = new System.Drawing.Point(323, 48);
		cHC3.Location = location;
		this.CHC20.Name = "CHC20";
		System.Windows.Forms.CheckBox cHC4 = this.CHC20;
		size = new System.Drawing.Size(52, 17);
		cHC4.Size = size;
		this.CHC20.TabIndex = 225;
		this.CHC20.Text = "Auto";
		this.CHC20.UseVisualStyleBackColor = true;
		this.CHC30.AutoSize = true;
		System.Windows.Forms.CheckBox cHC5 = this.CHC30;
		location = new System.Drawing.Point(323, 81);
		cHC5.Location = location;
		this.CHC30.Name = "CHC30";
		System.Windows.Forms.CheckBox cHC6 = this.CHC30;
		size = new System.Drawing.Size(52, 17);
		cHC6.Size = size;
		this.CHC30.TabIndex = 225;
		this.CHC30.Text = "Auto";
		this.CHC30.UseVisualStyleBackColor = true;
		this.CHC29.AutoSize = true;
		System.Windows.Forms.CheckBox cHC7 = this.CHC29;
		location = new System.Drawing.Point(323, 65);
		cHC7.Location = location;
		this.CHC29.Name = "CHC29";
		System.Windows.Forms.CheckBox cHC8 = this.CHC29;
		size = new System.Drawing.Size(52, 17);
		cHC8.Size = size;
		this.CHC29.TabIndex = 229;
		this.CHC29.Text = "Auto";
		this.CHC29.UseVisualStyleBackColor = true;
		this.CHC10.AutoSize = true;
		System.Windows.Forms.CheckBox cHC9 = this.CHC10;
		location = new System.Drawing.Point(323, 15);
		cHC9.Location = location;
		this.CHC10.Name = "CHC10";
		System.Windows.Forms.CheckBox cHC10 = this.CHC10;
		size = new System.Drawing.Size(52, 17);
		cHC10.Size = size;
		this.CHC10.TabIndex = 221;
		this.CHC10.Text = "Auto";
		this.CHC10.UseVisualStyleBackColor = true;
		this._CHC23.AutoSize = true;
		System.Windows.Forms.CheckBox cHC11 = this._CHC23;
		location = new System.Drawing.Point(208, 81);
		cHC11.Location = location;
		this._CHC23.Name = "CHC23";
		System.Windows.Forms.CheckBox cHC12 = this._CHC23;
		size = new System.Drawing.Size(56, 17);
		cHC12.Size = size;
		this._CHC23.TabIndex = 72;
		this._CHC23.Text = "SW 1";
		this._CHC23.UseVisualStyleBackColor = true;
		this._CHC24.AutoSize = true;
		System.Windows.Forms.CheckBox cHC13 = this._CHC24;
		location = new System.Drawing.Point(267, 65);
		cHC13.Location = location;
		this._CHC24.Name = "CHC24";
		System.Windows.Forms.CheckBox cHC14 = this._CHC24;
		size = new System.Drawing.Size(54, 17);
		cHC14.Size = size;
		this._CHC24.TabIndex = 71;
		this._CHC24.Text = "Ftp 2";
		this._CHC24.UseVisualStyleBackColor = true;
		this._CHC22.AutoSize = true;
		System.Windows.Forms.CheckBox cHC15 = this._CHC22;
		location = new System.Drawing.Point(208, 65);
		cHC15.Location = location;
		this._CHC22.Name = "CHC22";
		System.Windows.Forms.CheckBox cHC16 = this._CHC22;
		size = new System.Drawing.Size(54, 17);
		cHC16.Size = size;
		this._CHC22.TabIndex = 70;
		this._CHC22.Text = "Ftp 1";
		this._CHC22.UseVisualStyleBackColor = true;
		this._CHC14.AutoSize = true;
		System.Windows.Forms.CheckBox cHC17 = this._CHC14;
		location = new System.Drawing.Point(267, 48);
		cHC17.Location = location;
		this._CHC14.Name = "CHC14";
		System.Windows.Forms.CheckBox cHC18 = this._CHC14;
		size = new System.Drawing.Size(54, 17);
		cHC18.Size = size;
		this._CHC14.TabIndex = 69;
		this._CHC14.Text = "BD 2";
		this._CHC14.UseVisualStyleBackColor = true;
		this._CHC12.AutoSize = true;
		System.Windows.Forms.CheckBox cHC19 = this._CHC12;
		location = new System.Drawing.Point(208, 48);
		cHC19.Location = location;
		this._CHC12.Name = "CHC12";
		System.Windows.Forms.CheckBox cHC20 = this._CHC12;
		size = new System.Drawing.Size(54, 17);
		cHC20.Size = size;
		this._CHC12.TabIndex = 68;
		this._CHC12.Text = "BD 1";
		this._CHC12.UseVisualStyleBackColor = true;
		this._CHC5.AutoSize = true;
		System.Windows.Forms.CheckBox cHC21 = this._CHC5;
		location = new System.Drawing.Point(267, 31);
		cHC21.Location = location;
		this._CHC5.Name = "CHC5";
		System.Windows.Forms.CheckBox cHC22 = this._CHC5;
		size = new System.Drawing.Size(56, 17);
		cHC22.Size = size;
		this._CHC5.TabIndex = 67;
		this._CHC5.Text = "SW 2";
		this._CHC5.UseVisualStyleBackColor = true;
		this._CHC3.AutoSize = true;
		System.Windows.Forms.CheckBox cHC23 = this._CHC3;
		location = new System.Drawing.Point(208, 31);
		cHC23.Location = location;
		this._CHC3.Name = "CHC3";
		System.Windows.Forms.CheckBox cHC24 = this._CHC3;
		size = new System.Drawing.Size(56, 17);
		cHC24.Size = size;
		this._CHC3.TabIndex = 66;
		this._CHC3.Text = "SW 1";
		this._CHC3.UseVisualStyleBackColor = true;
		this._CHC4.AutoSize = true;
		System.Windows.Forms.CheckBox cHC25 = this._CHC4;
		location = new System.Drawing.Point(267, 15);
		cHC25.Location = location;
		this._CHC4.Name = "CHC4";
		System.Windows.Forms.CheckBox cHC26 = this._CHC4;
		size = new System.Drawing.Size(54, 17);
		cHC26.Size = size;
		this._CHC4.TabIndex = 65;
		this._CHC4.Text = "Ftp 2";
		this._CHC4.UseVisualStyleBackColor = true;
		this._CHC2.AutoSize = true;
		System.Windows.Forms.CheckBox cHC27 = this._CHC2;
		location = new System.Drawing.Point(208, 15);
		cHC27.Location = location;
		this._CHC2.Name = "CHC2";
		System.Windows.Forms.CheckBox cHC28 = this._CHC2;
		size = new System.Drawing.Size(54, 17);
		cHC28.Size = size;
		this._CHC2.TabIndex = 64;
		this._CHC2.Text = "Ftp 1";
		this._CHC2.UseVisualStyleBackColor = true;
		this.CHC26.AutoSize = true;
		this.CHC26.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHC29 = this.CHC26;
		location = new System.Drawing.Point(9, 93);
		cHC29.Location = location;
		this.CHC26.Name = "CHC26";
		System.Windows.Forms.CheckBox cHC30 = this.CHC26;
		size = new System.Drawing.Size(178, 17);
		cHC30.Size = size;
		this.CHC26.TabIndex = 62;
		this.CHC26.Text = "Enviar Pacientes al Grabar";
		this.CHC26.UseVisualStyleBackColor = true;
		this._CHC21.AutoSize = true;
		this._CHC21.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHC31 = this._CHC21;
		location = new System.Drawing.Point(25, 72);
		cHC31.Location = location;
		this._CHC21.Name = "CHC21";
		System.Windows.Forms.CheckBox cHC32 = this._CHC21;
		size = new System.Drawing.Size(173, 17);
		cHC32.Size = size;
		this._CHC21.TabIndex = 61;
		this._CHC21.Text = "Enlazar Lab. y Sucursales";
		this._CHC21.UseVisualStyleBackColor = true;
		this.CHC27.AutoSize = true;
		this.CHC27.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHC33 = this.CHC27;
		location = new System.Drawing.Point(1, 109);
		cHC33.Location = location;
		this.CHC27.Name = "CHC27";
		System.Windows.Forms.CheckBox cHC34 = this.CHC27;
		size = new System.Drawing.Size(186, 17);
		cHC34.Size = size;
		this.CHC27.TabIndex = 63;
		this.CHC27.Text = "Enviar Resultados al Grabar";
		this.CHC27.UseVisualStyleBackColor = true;
		this.CHC1.AutoSize = true;
		this.CHC1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHC35 = this.CHC1;
		location = new System.Drawing.Point(41, 23);
		cHC35.Location = location;
		this.CHC1.Name = "CHC1";
		System.Windows.Forms.CheckBox cHC36 = this.CHC1;
		size = new System.Drawing.Size(157, 17);
		cHC36.Size = size;
		this.CHC1.TabIndex = 59;
		this.CHC1.Text = "Enviar Informes a Web";
		this.CHC1.UseVisualStyleBackColor = true;
		this._CHC11.AutoSize = true;
		this._CHC11.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHC37 = this._CHC11;
		location = new System.Drawing.Point(45, 48);
		cHC37.Location = location;
		this._CHC11.Name = "CHC11";
		System.Windows.Forms.CheckBox cHC38 = this._CHC11;
		size = new System.Drawing.Size(153, 17);
		cHC38.Size = size;
		this._CHC11.TabIndex = 60;
		this._CHC11.Text = "Incorporar desde Web";
		this._CHC11.UseVisualStyleBackColor = true;
		this.GBRutaME.Controls.Add(this.Label4);
		this.GBRutaME.Controls.Add(this._BRutaME);
		this.GBRutaME.Controls.Add(this.TBRutaME);
		this.GBRutaME.Enabled = false;
		System.Windows.Forms.GroupBox gBRutaME = this.GBRutaME;
		location = new System.Drawing.Point(7, 149);
		gBRutaME.Location = location;
		this.GBRutaME.Name = "GBRutaME";
		System.Windows.Forms.GroupBox gBRutaME2 = this.GBRutaME;
		size = new System.Drawing.Size(374, 43);
		gBRutaME2.Size = size;
		this.GBRutaME.TabIndex = 64;
		this.GBRutaME.TabStop = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label4;
		location = new System.Drawing.Point(7, 17);
		label35.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label36 = this.Label4;
		size = new System.Drawing.Size(118, 13);
		label36.Size = size;
		this.Label4.TabIndex = 58;
		this.Label4.Text = "Ruta Medio externo";
		this._BRutaME.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaME = this._BRutaME;
		location = new System.Drawing.Point(338, 13);
		bRutaME.Location = location;
		this._BRutaME.Name = "BRutaME";
		System.Windows.Forms.Button bRutaME2 = this._BRutaME;
		size = new System.Drawing.Size(28, 25);
		bRutaME2.Size = size;
		this._BRutaME.TabIndex = 57;
		this._BRutaME.Text = "...";
		this._BRutaME.UseVisualStyleBackColor = true;
		this.TBRutaME.BackColor = System.Drawing.SystemColors.Window;
		this.TBRutaME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRutaME.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRutaME = this.TBRutaME;
		location = new System.Drawing.Point(130, 14);
		tBRutaME.Location = location;
		this.TBRutaME.MaxLength = 50;
		this.TBRutaME.Name = "TBRutaME";
		System.Windows.Forms.TextBox tBRutaME2 = this.TBRutaME;
		size = new System.Drawing.Size(205, 23);
		tBRutaME2.Size = size;
		this.TBRutaME.TabIndex = 56;
		System.Windows.Forms.Button bCancelarC = this._BCancelarC;
		location = new System.Drawing.Point(279, 195);
		bCancelarC.Location = location;
		this._BCancelarC.Name = "BCancelarC";
		System.Windows.Forms.Button bCancelarC2 = this._BCancelarC;
		size = new System.Drawing.Size(69, 24);
		bCancelarC2.Size = size;
		this._BCancelarC.TabIndex = 50;
		this._BCancelarC.Text = "Cancelar";
		this._BCancelarC.UseVisualStyleBackColor = true;
		this._BCancelarC.Visible = false;
		System.Windows.Forms.Button bAceptarC = this._BAceptarC;
		location = new System.Drawing.Point(204, 195);
		bAceptarC.Location = location;
		this._BAceptarC.Name = "BAceptarC";
		System.Windows.Forms.Button bAceptarC2 = this._BAceptarC;
		size = new System.Drawing.Size(69, 24);
		bAceptarC2.Size = size;
		this._BAceptarC.TabIndex = 49;
		this._BAceptarC.Text = "Aceptar";
		this._BAceptarC.UseVisualStyleBackColor = true;
		this._BAceptarC.Visible = false;
		System.Windows.Forms.Button bModificarC = this._BModificarC;
		location = new System.Drawing.Point(204, 195);
		bModificarC.Location = location;
		this._BModificarC.Name = "BModificarC";
		System.Windows.Forms.Button bModificarC2 = this._BModificarC;
		size = new System.Drawing.Size(69, 24);
		bModificarC2.Size = size;
		this._BModificarC.TabIndex = 51;
		this._BModificarC.Text = "Modificar";
		this._BModificarC.UseVisualStyleBackColor = true;
		this.GBIngreso.Controls.Add(this.CHRecep);
		this.GBIngreso.Controls.Add(this.Label31);
		this.GBIngreso.Controls.Add(this.GBHistorico);
		this.GBIngreso.Controls.Add(this._CHPost);
		this.GBIngreso.Controls.Add(this.CHSgte);
		this.GBIngreso.Controls.Add(this.CHRecPdfC);
		this.GBIngreso.Controls.Add(this.CHRecVPC);
		this.GBIngreso.Controls.Add(this.CHImprRC);
		this.GBIngreso.Controls.Add(this.CHSCon);
		this.GBIngreso.Controls.Add(this.CHSCit);
		this.GBIngreso.Controls.Add(this.CHSelM);
		this.GBIngreso.Controls.Add(this.CHRecPdfP);
		this.GBIngreso.Controls.Add(this.CHRecVPP);
		this.GBIngreso.Controls.Add(this.CHResumen2);
		this.GBIngreso.Controls.Add(this.CHResumen);
		this.GBIngreso.Controls.Add(this._CHDia);
		this.GBIngreso.Controls.Add(this.CHImprRP);
		this.GBIngreso.Controls.Add(this.CHSIng);
		this.GBIngreso.Controls.Add(this.CHImprE);
		this.GBIngreso.Enabled = false;
		System.Windows.Forms.GroupBox gBIngreso = this.GBIngreso;
		location = new System.Drawing.Point(386, -2);
		gBIngreso.Location = location;
		this.GBIngreso.Name = "GBIngreso";
		System.Windows.Forms.GroupBox gBIngreso2 = this.GBIngreso;
		size = new System.Drawing.Size(280, 221);
		gBIngreso2.Size = size;
		this.GBIngreso.TabIndex = 57;
		this.GBIngreso.TabStop = false;
		this.CHRecep.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecep = this.CHRecep;
		location = new System.Drawing.Point(6, 180);
		cHRecep.Location = location;
		this.CHRecep.Name = "CHRecep";
		System.Windows.Forms.CheckBox cHRecep2 = this.CHRecep;
		size = new System.Drawing.Size(265, 17);
		cHRecep2.Size = size;
		this.CHRecep.TabIndex = 83;
		this.CHRecep.Text = "Recepcionar Exámenes al Grabar Ingreso";
		this.CHRecep.UseVisualStyleBackColor = true;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label31;
		location = new System.Drawing.Point(2, 164);
		label37.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label38 = this.Label31;
		size = new System.Drawing.Size(80, 13);
		label38.Size = size;
		this.Label31.TabIndex = 90;
		this.Label31.Text = "Ingresos de:";
		this.GBHistorico.Controls.Add(this.CHHR);
		this.GBHistorico.Controls.Add(this.RBHC);
		this.GBHistorico.Controls.Add(this.RBHF);
		System.Windows.Forms.GroupBox gBHistorico = this.GBHistorico;
		location = new System.Drawing.Point(0, 192);
		gBHistorico.Location = location;
		this.GBHistorico.Name = "GBHistorico";
		System.Windows.Forms.GroupBox gBHistorico2 = this.GBHistorico;
		size = new System.Drawing.Size(280, 31);
		gBHistorico2.Size = size;
		this.GBHistorico.TabIndex = 80;
		this.GBHistorico.TabStop = false;
		this.CHHR.AutoSize = true;
		System.Windows.Forms.CheckBox cHHR = this.CHHR;
		location = new System.Drawing.Point(6, 10);
		cHHR.Location = location;
		this.CHHR.Name = "CHHR";
		System.Windows.Forms.CheckBox cHHR2 = this.CHHR;
		size = new System.Drawing.Size(139, 17);
		cHHR2.Size = size;
		this.CHHR.TabIndex = 80;
		this.CHHR.Text = "Histórico con result.";
		this.CHHR.UseVisualStyleBackColor = true;
		this.RBHC.AutoSize = true;
		System.Windows.Forms.RadioButton rBHC = this.RBHC;
		location = new System.Drawing.Point(200, 9);
		rBHC.Location = location;
		this.RBHC.Name = "RBHC";
		System.Windows.Forms.RadioButton rBHC2 = this.RBHC;
		size = new System.Drawing.Size(79, 17);
		rBHC2.Size = size;
		this.RBHC.TabIndex = 79;
		this.RBHC.TabStop = true;
		this.RBHC.Text = "columnas";
		this.RBHC.UseVisualStyleBackColor = true;
		this.RBHF.AutoSize = true;
		System.Windows.Forms.RadioButton rBHF = this.RBHF;
		location = new System.Drawing.Point(153, 9);
		rBHF.Location = location;
		this.RBHF.Name = "RBHF";
		System.Windows.Forms.RadioButton rBHF2 = this.RBHF;
		size = new System.Drawing.Size(48, 17);
		rBHF2.Size = size;
		this.RBHF.TabIndex = 78;
		this.RBHF.TabStop = true;
		this.RBHF.Text = "filas";
		this.RBHF.UseVisualStyleBackColor = true;
		this._CHPost.AutoSize = true;
		System.Windows.Forms.CheckBox cHPost = this._CHPost;
		location = new System.Drawing.Point(153, 163);
		cHPost.Location = location;
		this._CHPost.Name = "CHPost";
		System.Windows.Forms.CheckBox cHPost2 = this._CHPost;
		size = new System.Drawing.Size(131, 17);
		cHPost2.Size = size;
		this._CHPost.TabIndex = 82;
		this._CHPost.Text = "fechas posteriores";
		this._CHPost.UseVisualStyleBackColor = true;
		this.CHSgte.AutoSize = true;
		System.Windows.Forms.CheckBox cHSgte = this.CHSgte;
		location = new System.Drawing.Point(6, 12);
		cHSgte.Location = location;
		this.CHSgte.Name = "CHSgte";
		System.Windows.Forms.CheckBox cHSgte2 = this.CHSgte;
		size = new System.Drawing.Size(229, 17);
		cHSgte2.Size = size;
		this.CHSgte.TabIndex = 89;
		this.CHSgte.Text = "Sgte. Número de Orden al Ingresar";
		this.CHSgte.UseVisualStyleBackColor = true;
		this.CHRecPdfC.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecPdfC = this.CHRecPdfC;
		location = new System.Drawing.Point(126, 147);
		cHRecPdfC.Location = location;
		this.CHRecPdfC.Name = "CHRecPdfC";
		System.Windows.Forms.CheckBox cHRecPdfC2 = this.CHRecPdfC;
		size = new System.Drawing.Size(44, 17);
		cHRecPdfC2.Size = size;
		this.CHRecPdfC.TabIndex = 88;
		this.CHRecPdfC.Text = "Pdf";
		this.CHRecPdfC.UseVisualStyleBackColor = true;
		this.CHRecVPC.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecVPC = this.CHRecVPC;
		location = new System.Drawing.Point(30, 147);
		cHRecVPC.Location = location;
		this.CHRecVPC.Name = "CHRecVPC";
		System.Windows.Forms.CheckBox cHRecVPC2 = this.CHRecVPC;
		size = new System.Drawing.Size(94, 17);
		cHRecVPC2.Size = size;
		this.CHRecVPC.TabIndex = 87;
		this.CHRecVPC.Text = "Vista Previa";
		this.CHRecVPC.UseVisualStyleBackColor = true;
		this.CHImprRC.AutoSize = true;
		System.Windows.Forms.CheckBox cHImprRC = this.CHImprRC;
		location = new System.Drawing.Point(6, 133);
		cHImprRC.Location = location;
		this.CHImprRC.Name = "CHImprRC";
		System.Windows.Forms.CheckBox cHImprRC2 = this.CHImprRC;
		size = new System.Drawing.Size(252, 17);
		cHImprRC2.Size = size;
		this.CHImprRC.TabIndex = 86;
		this.CHImprRC.Text = "Impresión de Recibo al Grabar Citación";
		this.CHImprRC.UseVisualStyleBackColor = true;
		this.CHSCon.AutoSize = true;
		System.Windows.Forms.CheckBox cHSCon = this.CHSCon;
		location = new System.Drawing.Point(6, 60);
		cHSCon.Location = location;
		this.CHSCon.Name = "CHSCon";
		System.Windows.Forms.CheckBox cHSCon2 = this.CHSCon;
		size = new System.Drawing.Size(259, 17);
		cHSCon2.Size = size;
		this.CHSCon.TabIndex = 85;
		this.CHSCon.Text = "Sgte. Paciente al Grabar Confirmaciones";
		this.CHSCon.UseVisualStyleBackColor = true;
		this.CHSCit.AutoSize = true;
		System.Windows.Forms.CheckBox cHSCit = this.CHSCit;
		location = new System.Drawing.Point(6, 44);
		cHSCit.Location = location;
		this.CHSCit.Name = "CHSCit";
		System.Windows.Forms.CheckBox cHSCit2 = this.CHSCit;
		size = new System.Drawing.Size(229, 17);
		cHSCit2.Size = size;
		this.CHSCit.TabIndex = 84;
		this.CHSCit.Text = "Sgte. Paciente al Grabar Citaciones";
		this.CHSCit.UseVisualStyleBackColor = true;
		this.CHSelM.AutoSize = true;
		System.Windows.Forms.CheckBox cHSelM = this.CHSelM;
		location = new System.Drawing.Point(30, 179);
		cHSelM.Location = location;
		this.CHSelM.Name = "CHSelM";
		System.Windows.Forms.CheckBox cHSelM2 = this.CHSelM;
		size = new System.Drawing.Size(237, 17);
		cHSelM2.Size = size;
		this.CHSelM.TabIndex = 52;
		this.CHSelM.Text = "Auto Búsqueda de siguiente Paciente";
		this.CHSelM.UseVisualStyleBackColor = true;
		this.CHSelM.Visible = false;
		this.CHRecPdfP.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecPdfP = this.CHRecPdfP;
		location = new System.Drawing.Point(126, 119);
		cHRecPdfP.Location = location;
		this.CHRecPdfP.Name = "CHRecPdfP";
		System.Windows.Forms.CheckBox cHRecPdfP2 = this.CHRecPdfP;
		size = new System.Drawing.Size(44, 17);
		cHRecPdfP2.Size = size;
		this.CHRecPdfP.TabIndex = 81;
		this.CHRecPdfP.Text = "Pdf";
		this.CHRecPdfP.UseVisualStyleBackColor = true;
		this.CHRecVPP.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecVPP = this.CHRecVPP;
		location = new System.Drawing.Point(30, 119);
		cHRecVPP.Location = location;
		this.CHRecVPP.Name = "CHRecVPP";
		System.Windows.Forms.CheckBox cHRecVPP2 = this.CHRecVPP;
		size = new System.Drawing.Size(94, 17);
		cHRecVPP2.Size = size;
		this.CHRecVPP.TabIndex = 80;
		this.CHRecVPP.Text = "Vista Previa";
		this.CHRecVPP.UseVisualStyleBackColor = true;
		this.CHResumen2.AutoSize = true;
		System.Windows.Forms.CheckBox cHResumen = this.CHResumen2;
		location = new System.Drawing.Point(126, 90);
		cHResumen.Location = location;
		this.CHResumen2.Name = "CHResumen2";
		System.Windows.Forms.CheckBox cHResumen2 = this.CHResumen2;
		size = new System.Drawing.Size(146, 17);
		cHResumen2.Size = size;
		this.CHResumen2.TabIndex = 79;
		this.CHResumen2.Text = "+ Resumen adicional";
		this.CHResumen2.UseVisualStyleBackColor = true;
		this.CHResumen.AutoSize = true;
		System.Windows.Forms.CheckBox cHResumen3 = this.CHResumen;
		location = new System.Drawing.Point(30, 90);
		cHResumen3.Location = location;
		this.CHResumen.Name = "CHResumen";
		System.Windows.Forms.CheckBox cHResumen4 = this.CHResumen;
		size = new System.Drawing.Size(92, 17);
		cHResumen4.Size = size;
		this.CHResumen.TabIndex = 78;
		this.CHResumen.Text = "+ Resumen";
		this.CHResumen.UseVisualStyleBackColor = true;
		this._CHDia.AutoSize = true;
		System.Windows.Forms.CheckBox cHDia = this._CHDia;
		location = new System.Drawing.Point(82, 163);
		cHDia.Location = location;
		this._CHDia.Name = "CHDia";
		System.Windows.Forms.CheckBox cHDia2 = this._CHDia;
		size = new System.Drawing.Size(74, 17);
		cHDia2.Size = size;
		this._CHDia.TabIndex = 76;
		this._CHDia.Text = "sólo hoy";
		this._CHDia.UseVisualStyleBackColor = true;
		this.CHImprRP.AutoSize = true;
		System.Windows.Forms.CheckBox cHImprRP = this.CHImprRP;
		location = new System.Drawing.Point(6, 105);
		cHImprRP.Location = location;
		this.CHImprRP.Name = "CHImprRP";
		System.Windows.Forms.CheckBox cHImprRP2 = this.CHImprRP;
		size = new System.Drawing.Size(254, 17);
		cHImprRP2.Size = size;
		this.CHImprRP.TabIndex = 77;
		this.CHImprRP.Text = "Impresión de Recibo al Grabar Paciente";
		this.CHImprRP.UseVisualStyleBackColor = true;
		this.CHSIng.AutoSize = true;
		System.Windows.Forms.CheckBox cHSIng = this.CHSIng;
		location = new System.Drawing.Point(6, 28);
		cHSIng.Location = location;
		this.CHSIng.Name = "CHSIng";
		System.Windows.Forms.CheckBox cHSIng2 = this.CHSIng;
		size = new System.Drawing.Size(220, 17);
		cHSIng2.Size = size;
		this.CHSIng.TabIndex = 55;
		this.CHSIng.Text = "Sgte. Paciente al Grabar Ingresos";
		this.CHSIng.UseVisualStyleBackColor = true;
		this.CHImprE.AutoSize = true;
		System.Windows.Forms.CheckBox cHImprE = this.CHImprE;
		location = new System.Drawing.Point(6, 76);
		cHImprE.Location = location;
		this.CHImprE.Name = "CHImprE";
		System.Windows.Forms.CheckBox cHImprE2 = this.CHImprE;
		size = new System.Drawing.Size(216, 17);
		cHImprE2.Size = size;
		this.CHImprE.TabIndex = 54;
		this.CHImprE.Text = "Impresión de Etiquetas al Grabar";
		this.CHImprE.UseVisualStyleBackColor = true;
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Label8);
		this.Panel3.Controls.Add(this.CBSeleccion);
		this.Panel3.Controls.Add(this._BMemorizar);
		this.Panel3.Controls.Add(this._BSeleccionar);
		this.Panel3.Controls.Add(this._BCambiar);
		this.Panel3.Controls.Add(this.TBUbicacion);
		this.Panel3.Controls.Add(this.TBBase);
		this.Panel3.Controls.Add(this.Label9);
		this.Panel3.Controls.Add(this.Label3);
		this.Panel3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel9 = this.Panel3;
		location = new System.Drawing.Point(11, 162);
		panel9.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel10 = this.Panel3;
		size = new System.Drawing.Size(409, 94);
		panel10.Size = size;
		this.Panel3.TabIndex = 63;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label8;
		location = new System.Drawing.Point(14, 39);
		label39.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label40 = this.Label8;
		size = new System.Drawing.Size(74, 13);
		label40.Size = size;
		this.Label8.TabIndex = 69;
		this.Label8.Text = "Portabilidad";
		this.CBSeleccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeleccion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBSeleccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeleccion = this.CBSeleccion;
		location = new System.Drawing.Point(98, 35);
		cBSeleccion.Location = location;
		this.CBSeleccion.Name = "CBSeleccion";
		System.Windows.Forms.ComboBox cBSeleccion2 = this.CBSeleccion;
		size = new System.Drawing.Size(155, 21);
		cBSeleccion2.Size = size;
		this.CBSeleccion.TabIndex = 76;
		System.Windows.Forms.Button bMemorizar = this._BMemorizar;
		location = new System.Drawing.Point(173, 62);
		bMemorizar.Location = location;
		this._BMemorizar.Name = "BMemorizar";
		System.Windows.Forms.Button bMemorizar2 = this._BMemorizar;
		size = new System.Drawing.Size(81, 24);
		bMemorizar2.Size = size;
		this._BMemorizar.TabIndex = 44;
		this._BMemorizar.Text = "Memorizar";
		this._BMemorizar.UseVisualStyleBackColor = true;
		this._BMemorizar.Visible = false;
		System.Windows.Forms.Button bSeleccionar = this._BSeleccionar;
		location = new System.Drawing.Point(267, 34);
		bSeleccionar.Location = location;
		this._BSeleccionar.Name = "BSeleccionar";
		System.Windows.Forms.Button bSeleccionar2 = this._BSeleccionar;
		size = new System.Drawing.Size(81, 24);
		bSeleccionar2.Size = size;
		this._BSeleccionar.TabIndex = 43;
		this._BSeleccionar.Text = "Seleccionar";
		this._BSeleccionar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiar = this._BCambiar;
		location = new System.Drawing.Point(69, 62);
		bCambiar.Location = location;
		this._BCambiar.Name = "BCambiar";
		System.Windows.Forms.Button bCambiar2 = this._BCambiar;
		size = new System.Drawing.Size(81, 24);
		bCambiar2.Size = size;
		this._BCambiar.TabIndex = 42;
		this._BCambiar.Text = "Renunciar";
		this._BCambiar.UseVisualStyleBackColor = true;
		this.TBUbicacion.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacion.Enabled = false;
		this.TBUbicacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacion = this.TBUbicacion;
		location = new System.Drawing.Point(268, 8);
		tBUbicacion.Location = location;
		this.TBUbicacion.MaxLength = 50;
		this.TBUbicacion.Name = "TBUbicacion";
		System.Windows.Forms.TextBox tBUbicacion2 = this.TBUbicacion;
		size = new System.Drawing.Size(126, 23);
		tBUbicacion2.Size = size;
		this.TBUbicacion.TabIndex = 18;
		this.TBBase.BackColor = System.Drawing.SystemColors.Control;
		this.TBBase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBBase.Enabled = false;
		this.TBBase.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBBase = this.TBBase;
		location = new System.Drawing.Point(69, 8);
		tBBase.Location = location;
		this.TBBase.MaxLength = 50;
		this.TBBase.Name = "TBBase";
		System.Windows.Forms.TextBox tBBase2 = this.TBBase;
		size = new System.Drawing.Size(130, 23);
		tBBase2.Size = size;
		this.TBBase.TabIndex = 17;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label9;
		location = new System.Drawing.Point(206, 12);
		label41.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label42 = this.Label9;
		size = new System.Drawing.Size(61, 13);
		label42.Size = size;
		this.Label9.TabIndex = 3;
		this.Label9.Text = "Ubicación";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label3;
		location = new System.Drawing.Point(14, 12);
		label43.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label44 = this.Label3;
		size = new System.Drawing.Size(52, 13);
		label44.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Nombre";
		this.Label20.AutoSize = true;
		this.Label20.BackColor = System.Drawing.Color.Transparent;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label20;
		location = new System.Drawing.Point(22, 155);
		label45.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label46 = this.Label20;
		size = new System.Drawing.Size(99, 13);
		label46.Size = size;
		this.Label20.TabIndex = 64;
		this.Label20.Text = "Base de Datos";
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.BModificarP);
		this.Panel2.Controls.Add(this.BCancelarP);
		this.Panel2.Controls.Add(this.BAceptarP);
		this.Panel2.Controls.Add(this.GroupBox1);
		this.Panel2.Enabled = false;
		System.Windows.Forms.Panel panel11 = this.Panel2;
		location = new System.Drawing.Point(435, 37);
		panel11.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel12 = this.Panel2;
		size = new System.Drawing.Size(248, 266);
		panel12.Size = size;
		this.Panel2.TabIndex = 66;
		System.Windows.Forms.Button bModificarP = this.BModificarP;
		location = new System.Drawing.Point(12, 235);
		bModificarP.Location = location;
		this.BModificarP.Name = "BModificarP";
		System.Windows.Forms.Button bModificarP2 = this.BModificarP;
		size = new System.Drawing.Size(69, 24);
		bModificarP2.Size = size;
		this.BModificarP.TabIndex = 63;
		this.BModificarP.Text = "Modificar";
		this.BModificarP.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarP = this.BCancelarP;
		location = new System.Drawing.Point(167, 235);
		bCancelarP.Location = location;
		this.BCancelarP.Name = "BCancelarP";
		System.Windows.Forms.Button bCancelarP2 = this.BCancelarP;
		size = new System.Drawing.Size(69, 24);
		bCancelarP2.Size = size;
		this.BCancelarP.TabIndex = 62;
		this.BCancelarP.Text = "Cancelar";
		this.BCancelarP.UseVisualStyleBackColor = true;
		this.BCancelarP.Visible = false;
		System.Windows.Forms.Button bAceptarP = this.BAceptarP;
		location = new System.Drawing.Point(92, 235);
		bAceptarP.Location = location;
		this.BAceptarP.Name = "BAceptarP";
		System.Windows.Forms.Button bAceptarP2 = this.BAceptarP;
		size = new System.Drawing.Size(69, 24);
		bAceptarP2.Size = size;
		this.BAceptarP.TabIndex = 61;
		this.BAceptarP.Text = "Aceptar";
		this.BAceptarP.UseVisualStyleBackColor = true;
		this.BAceptarP.Visible = false;
		this.GroupBox1.Controls.Add(this.PBFondo);
		this.GroupBox1.Controls.Add(this.TBArchivo);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.BRuta);
		this.GroupBox1.Controls.Add(this.TBRuta);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(10, 5);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(226, 226);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 59;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Imagen de Fondo";
		this.PBFondo.BackColor = System.Drawing.Color.WhiteSmoke;
		this.PBFondo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBFondo = this.PBFondo;
		location = new System.Drawing.Point(18, 18);
		pBFondo.Location = location;
		this.PBFondo.Name = "PBFondo";
		System.Windows.Forms.PictureBox pBFondo2 = this.PBFondo;
		size = new System.Drawing.Size(190, 123);
		pBFondo2.Size = size;
		this.PBFondo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.PBFondo.TabIndex = 52;
		this.PBFondo.TabStop = false;
		this.TBArchivo.BackColor = System.Drawing.SystemColors.Window;
		this.TBArchivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBArchivo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBArchivo = this.TBArchivo;
		location = new System.Drawing.Point(18, 157);
		tBArchivo.Location = location;
		this.TBArchivo.MaxLength = 50;
		this.TBArchivo.Name = "TBArchivo";
		System.Windows.Forms.TextBox tBArchivo2 = this.TBArchivo;
		size = new System.Drawing.Size(166, 23);
		tBArchivo2.Size = size;
		this.TBArchivo.TabIndex = 58;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label6;
		location = new System.Drawing.Point(15, 143);
		label47.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label48 = this.Label6;
		size = new System.Drawing.Size(117, 13);
		label48.Size = size;
		this.Label6.TabIndex = 57;
		this.Label6.Text = "Nombre de Archivo";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label10;
		location = new System.Drawing.Point(15, 182);
		label49.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label50 = this.Label10;
		size = new System.Drawing.Size(61, 13);
		label50.Size = size;
		this.Label10.TabIndex = 54;
		this.Label10.Text = "Ubicación";
		this.BRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRuta = this.BRuta;
		location = new System.Drawing.Point(190, 195);
		bRuta.Location = location;
		this.BRuta.Name = "BRuta";
		System.Windows.Forms.Button bRuta2 = this.BRuta;
		size = new System.Drawing.Size(28, 25);
		bRuta2.Size = size;
		this.BRuta.TabIndex = 56;
		this.BRuta.Text = "...";
		this.BRuta.UseVisualStyleBackColor = true;
		this.TBRuta.BackColor = System.Drawing.SystemColors.Window;
		this.TBRuta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(18, 196);
		tBRuta.Location = location;
		this.TBRuta.MaxLength = 50;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(166, 23);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 55;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label5;
		location = new System.Drawing.Point(447, 30);
		label51.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label52 = this.Label5;
		size = new System.Drawing.Size(92, 13);
		label52.Size = size;
		this.Label5.TabIndex = 67;
		this.Label5.Text = "Presentación";
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.TabControl1);
		System.Windows.Forms.Panel panel13 = this.Panel4;
		location = new System.Drawing.Point(11, 267);
		panel13.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel14 = this.Panel4;
		size = new System.Drawing.Size(409, 167);
		panel14.Size = size;
		this.Panel4.TabIndex = 60;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(29, 6);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(355, 155);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 77;
		this.TabPage1.Controls.Add(this.DataGridView2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(347, 129);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Registro";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.DataGridView2.AllowUserToAddRows = false;
		this.DataGridView2.AllowUserToDeleteRows = false;
		this.DataGridView2.BackgroundColor = System.Drawing.Color.Ivory;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(11, 3);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.RowHeadersVisible = false;
		this.DataGridView2.RowHeadersWidth = 24;
		this.DataGridView2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(323, 124);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 56;
		this.TabPage2.Controls.Add(this.GBPredet);
		this.TabPage2.Controls.Add(this._BModificarO);
		this.TabPage2.Controls.Add(this._BCancelarO);
		this.TabPage2.Controls.Add(this._BAceptarO);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(347, 129);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Predeterminado";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GBPredet.Controls.Add(this.RB41);
		this.GBPredet.Controls.Add(this.RB00);
		this.GBPredet.Controls.Add(this.RB12);
		this.GBPredet.Controls.Add(this.RB44);
		this.GBPredet.Controls.Add(this.RB11);
		this.GBPredet.Controls.Add(this.RB43);
		this.GBPredet.Controls.Add(this.RB22);
		this.GBPredet.Controls.Add(this.RB42);
		this.GBPredet.Controls.Add(this.RB21);
		this.GBPredet.Controls.Add(this.RB23);
		this.GBPredet.Enabled = false;
		System.Windows.Forms.GroupBox gBPredet = this.GBPredet;
		location = new System.Drawing.Point(6, -2);
		gBPredet.Location = location;
		this.GBPredet.Name = "GBPredet";
		System.Windows.Forms.GroupBox gBPredet2 = this.GBPredet;
		size = new System.Drawing.Size(333, 101);
		gBPredet2.Size = size;
		this.GBPredet.TabIndex = 77;
		this.GBPredet.TabStop = false;
		this.RB41.AutoSize = true;
		System.Windows.Forms.RadioButton rB = this.RB41;
		location = new System.Drawing.Point(181, 28);
		rB.Location = location;
		this.RB41.Name = "RB41";
		System.Windows.Forms.RadioButton rB2 = this.RB41;
		size = new System.Drawing.Size(134, 17);
		rB2.Size = size;
		this.RB41.TabIndex = 6;
		this.RB41.Text = "Estadística General";
		this.RB41.UseVisualStyleBackColor = true;
		this.RB00.AutoSize = true;
		this.RB00.Checked = true;
		System.Windows.Forms.RadioButton rB3 = this.RB00;
		location = new System.Drawing.Point(7, 8);
		rB3.Location = location;
		this.RB00.Name = "RB00";
		System.Windows.Forms.RadioButton rB4 = this.RB00;
		size = new System.Drawing.Size(107, 17);
		rB4.Size = size;
		this.RB00.TabIndex = 0;
		this.RB00.TabStop = true;
		this.RB00.Text = "Menú Principal";
		this.RB00.UseVisualStyleBackColor = true;
		this.RB12.AutoSize = true;
		System.Windows.Forms.RadioButton rB5 = this.RB12;
		location = new System.Drawing.Point(181, 9);
		rB5.Location = location;
		this.RB12.Name = "RB12";
		System.Windows.Forms.RadioButton rB6 = this.RB12;
		size = new System.Drawing.Size(97, 17);
		rB6.Size = size;
		this.RB12.TabIndex = 1;
		this.RB12.Text = "Cotizaciones";
		this.RB12.UseVisualStyleBackColor = true;
		this.RB44.AutoSize = true;
		System.Windows.Forms.RadioButton rB7 = this.RB44;
		location = new System.Drawing.Point(181, 82);
		rB7.Location = location;
		this.RB44.Name = "RB44";
		System.Windows.Forms.RadioButton rB8 = this.RB44;
		size = new System.Drawing.Size(132, 17);
		rB8.Size = size;
		this.RB44.TabIndex = 9;
		this.RB44.Text = "Control de Calidad";
		this.RB44.UseVisualStyleBackColor = true;
		this.RB11.AutoSize = true;
		System.Windows.Forms.RadioButton rB9 = this.RB11;
		location = new System.Drawing.Point(7, 28);
		rB9.Location = location;
		this.RB11.Name = "RB11";
		System.Windows.Forms.RadioButton rB10 = this.RB11;
		size = new System.Drawing.Size(84, 17);
		rB10.Size = size;
		this.RB11.TabIndex = 2;
		this.RB11.Text = "Citaciones";
		this.RB11.UseVisualStyleBackColor = true;
		this.RB43.AutoSize = true;
		System.Windows.Forms.RadioButton rB11 = this.RB43;
		location = new System.Drawing.Point(181, 64);
		rB11.Location = location;
		this.RB43.Name = "RB43";
		System.Windows.Forms.RadioButton rB12 = this.RB43;
		size = new System.Drawing.Size(148, 17);
		rB12.Size = size;
		this.RB43.TabIndex = 8;
		this.RB43.Text = "Estadística Valorizada";
		this.RB43.UseVisualStyleBackColor = true;
		this.RB22.AutoSize = true;
		System.Windows.Forms.RadioButton rB13 = this.RB22;
		location = new System.Drawing.Point(7, 64);
		rB13.Location = location;
		this.RB22.Name = "RB22";
		System.Windows.Forms.RadioButton rB14 = this.RB22;
		size = new System.Drawing.Size(156, 17);
		rB14.Size = size;
		this.RB22.TabIndex = 3;
		this.RB22.Text = "Recepción de Muestras";
		this.RB22.UseVisualStyleBackColor = true;
		this.RB42.AutoSize = true;
		System.Windows.Forms.RadioButton rB15 = this.RB42;
		location = new System.Drawing.Point(181, 46);
		rB15.Location = location;
		this.RB42.Name = "RB42";
		System.Windows.Forms.RadioButton rB16 = this.RB42;
		size = new System.Drawing.Size(145, 17);
		rB16.Size = size;
		this.RB42.TabIndex = 7;
		this.RB42.Text = "Estadística Específica";
		this.RB42.UseVisualStyleBackColor = true;
		this.RB21.AutoSize = true;
		System.Windows.Forms.RadioButton rB17 = this.RB21;
		location = new System.Drawing.Point(7, 46);
		rB17.Location = location;
		this.RB21.Name = "RB21";
		System.Windows.Forms.RadioButton rB18 = this.RB21;
		size = new System.Drawing.Size(129, 17);
		rB18.Size = size;
		this.RB21.TabIndex = 4;
		this.RB21.Text = "Toma de Muestras";
		this.RB21.UseVisualStyleBackColor = true;
		this.RB23.AutoSize = true;
		System.Windows.Forms.RadioButton rB19 = this.RB23;
		location = new System.Drawing.Point(7, 82);
		rB19.Location = location;
		this.RB23.Name = "RB23";
		System.Windows.Forms.RadioButton rB20 = this.RB23;
		size = new System.Drawing.Size(124, 17);
		rB20.Size = size;
		this.RB23.TabIndex = 5;
		this.RB23.Text = "Atención (Rutina)";
		this.RB23.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificarO = this._BModificarO;
		location = new System.Drawing.Point(30, 102);
		bModificarO.Location = location;
		this._BModificarO.Name = "BModificarO";
		System.Windows.Forms.Button bModificarO2 = this._BModificarO;
		size = new System.Drawing.Size(69, 24);
		bModificarO2.Size = size;
		this._BModificarO.TabIndex = 54;
		this._BModificarO.Text = "Modificar";
		this._BModificarO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarO = this._BCancelarO;
		location = new System.Drawing.Point(251, 102);
		bCancelarO.Location = location;
		this._BCancelarO.Name = "BCancelarO";
		System.Windows.Forms.Button bCancelarO2 = this._BCancelarO;
		size = new System.Drawing.Size(69, 24);
		bCancelarO2.Size = size;
		this._BCancelarO.TabIndex = 53;
		this._BCancelarO.Text = "Cancelar";
		this._BCancelarO.UseVisualStyleBackColor = true;
		this._BCancelarO.Visible = false;
		System.Windows.Forms.Button bAceptarO = this._BAceptarO;
		location = new System.Drawing.Point(176, 102);
		bAceptarO.Location = location;
		this._BAceptarO.Name = "BAceptarO";
		System.Windows.Forms.Button bAceptarO2 = this._BAceptarO;
		size = new System.Drawing.Size(69, 24);
		bAceptarO2.Size = size;
		this._BAceptarO.TabIndex = 52;
		this._BAceptarO.Text = "Aceptar";
		this._BAceptarO.UseVisualStyleBackColor = true;
		this._BAceptarO.Visible = false;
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
		this.Panel5.BackColor = System.Drawing.Color.Transparent;
		this.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel5.Controls.Add(this._BLimpiarDat);
		this.Panel5.Controls.Add(this._BTraerCon);
		this.Panel5.Controls.Add(this._BSubirCon);
		this.Panel5.Controls.Add(this._BLimpiarCon);
		this.Panel5.Controls.Add(this._BLimpiarCor);
		this.Panel5.Controls.Add(this._BLimpiarInf);
		System.Windows.Forms.Panel panel15 = this.Panel5;
		location = new System.Drawing.Point(435, 333);
		panel15.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel16 = this.Panel5;
		size = new System.Drawing.Size(248, 101);
		panel16.Size = size;
		this.Panel5.TabIndex = 184;
		System.Windows.Forms.Button bLimpiarDat = this._BLimpiarDat;
		location = new System.Drawing.Point(2, 65);
		bLimpiarDat.Location = location;
		this._BLimpiarDat.Name = "BLimpiarDat";
		System.Windows.Forms.Button bLimpiarDat2 = this._BLimpiarDat;
		size = new System.Drawing.Size(113, 24);
		bLimpiarDat2.Size = size;
		this._BLimpiarDat.TabIndex = 60;
		this._BLimpiarDat.Text = "Limpiar Data";
		this._BLimpiarDat.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bTraerCon = this._BTraerCon;
		location = new System.Drawing.Point(116, 65);
		bTraerCon.Location = location;
		this._BTraerCon.Name = "BTraerCon";
		System.Windows.Forms.Button bTraerCon2 = this._BTraerCon;
		size = new System.Drawing.Size(128, 24);
		bTraerCon2.Size = size;
		this._BTraerCon.TabIndex = 59;
		this._BTraerCon.Text = "Traer Conexiones";
		this._BTraerCon.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSubirCon = this._BSubirCon;
		location = new System.Drawing.Point(116, 38);
		bSubirCon.Location = location;
		this._BSubirCon.Name = "BSubirCon";
		System.Windows.Forms.Button bSubirCon2 = this._BSubirCon;
		size = new System.Drawing.Size(128, 24);
		bSubirCon2.Size = size;
		this._BSubirCon.TabIndex = 58;
		this._BSubirCon.Text = "Subir Conexiones";
		this._BSubirCon.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiarCon = this._BLimpiarCon;
		location = new System.Drawing.Point(116, 11);
		bLimpiarCon.Location = location;
		this._BLimpiarCon.Name = "BLimpiarCon";
		System.Windows.Forms.Button bLimpiarCon2 = this._BLimpiarCon;
		size = new System.Drawing.Size(128, 24);
		bLimpiarCon2.Size = size;
		this._BLimpiarCon.TabIndex = 57;
		this._BLimpiarCon.Text = "Limpiar Conexiones";
		this._BLimpiarCon.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiarCor = this._BLimpiarCor;
		location = new System.Drawing.Point(2, 38);
		bLimpiarCor.Location = location;
		this._BLimpiarCor.Name = "BLimpiarCor";
		System.Windows.Forms.Button bLimpiarCor2 = this._BLimpiarCor;
		size = new System.Drawing.Size(113, 24);
		bLimpiarCor2.Size = size;
		this._BLimpiarCor.TabIndex = 56;
		this._BLimpiarCor.Text = "Limpiar Correos";
		this._BLimpiarCor.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiarInf = this._BLimpiarInf;
		location = new System.Drawing.Point(2, 11);
		bLimpiarInf.Location = location;
		this._BLimpiarInf.Name = "BLimpiarInf";
		System.Windows.Forms.Button bLimpiarInf2 = this._BLimpiarInf;
		size = new System.Drawing.Size(113, 24);
		bLimpiarInf2.Size = size;
		this._BLimpiarInf.TabIndex = 52;
		this._BLimpiarInf.Text = "Limpiar Informes";
		this._BLimpiarInf.UseVisualStyleBackColor = true;
		this.Label16.AutoSize = true;
		this.Label16.BackColor = System.Drawing.Color.Transparent;
		this.Label16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label16;
		location = new System.Drawing.Point(447, 325);
		label53.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label54 = this.Label16;
		size = new System.Drawing.Size(65, 13);
		label54.Size = size;
		this.Label16.TabIndex = 185;
		this.Label16.Text = "Carpetas";
		this._BMenuP.BackColor = System.Drawing.Color.Beige;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 1);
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
		location = new System.Drawing.Point(941, 1);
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
		this.Label17.AutoSize = true;
		this.Label17.BackColor = System.Drawing.Color.Transparent;
		this.Label17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label17;
		location = new System.Drawing.Point(711, 263);
		label55.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label56 = this.Label17;
		size = new System.Drawing.Size(161, 13);
		label56.Size = size;
		this.Label17.TabIndex = 59;
		this.Label17.Text = "Impresora de Etiquetas";
		this.Panel9.BackColor = System.Drawing.Color.Transparent;
		this.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel9.Controls.Add(this.GBPrueba);
		this.Panel9.Controls.Add(this.GBInterfaz);
		this.Panel9.Controls.Add(this.CBEstacionB);
		this.Panel9.Controls.Add(this.Label29);
		this.Panel9.Controls.Add(this.Label19);
		this.Panel9.Controls.Add(this._BAceptarB);
		this.Panel9.Controls.Add(this._BSeleccionarB);
		this.Panel9.Controls.Add(this._BCancelarB);
		this.Panel9.Controls.Add(this.GroupBox7);
		this.Panel9.Controls.Add(this.CBFormato);
		this.Panel9.Controls.Add(this._BModificarB);
		System.Windows.Forms.Panel panel17 = this.Panel9;
		location = new System.Drawing.Point(693, 271);
		panel17.Location = location;
		this.Panel9.Name = "Panel9";
		System.Windows.Forms.Panel panel18 = this.Panel9;
		size = new System.Drawing.Size(304, 277);
		panel18.Size = size;
		this.Panel9.TabIndex = 57;
		this.Panel7.BackColor = System.Drawing.Color.Transparent;
		this.Panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel7.Controls.Add(this.TBUsb2);
		this.Panel7.Controls.Add(this.RBUsb2);
		this.Panel7.Controls.Add(this.CBEstacionR);
		this.Panel7.Controls.Add(this.Label27);
		this.Panel7.Controls.Add(this.TBParalelo2);
		this.Panel7.Controls.Add(this._BAceptarR);
		this.Panel7.Controls.Add(this.RBParalelo2);
		this.Panel7.Controls.Add(this.TBSerial2);
		this.Panel7.Controls.Add(this._BSeleccionarR);
		this.Panel7.Controls.Add(this._BCancelarR);
		this.Panel7.Controls.Add(this.RBSerial2);
		this.Panel7.Controls.Add(this._BModificarR);
		System.Windows.Forms.Panel panel19 = this.Panel7;
		location = new System.Drawing.Point(693, 561);
		panel19.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel20 = this.Panel7;
		size = new System.Drawing.Size(304, 110);
		panel20.Size = size;
		this.Panel7.TabIndex = 225;
		this.TBUsb2.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsb2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsb2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsb3 = this.TBUsb2;
		location = new System.Drawing.Point(118, 55);
		tBUsb3.Location = location;
		this.TBUsb2.MaxLength = 50;
		this.TBUsb2.Name = "TBUsb2";
		System.Windows.Forms.TextBox tBUsb4 = this.TBUsb2;
		size = new System.Drawing.Size(162, 23);
		tBUsb4.Size = size;
		this.TBUsb2.TabIndex = 232;
		this.TBUsb2.Text = "USB2";
		this.RBUsb2.AutoSize = true;
		this.RBUsb2.Checked = true;
		System.Windows.Forms.RadioButton rBUsb3 = this.RBUsb2;
		location = new System.Drawing.Point(28, 56);
		rBUsb3.Location = location;
		this.RBUsb2.Name = "RBUsb2";
		System.Windows.Forms.RadioButton rBUsb4 = this.RBUsb2;
		size = new System.Drawing.Size(86, 17);
		rBUsb4.Size = size;
		this.RBUsb2.TabIndex = 231;
		this.RBUsb2.TabStop = true;
		this.RBUsb2.Text = "puerto usb";
		this.RBUsb2.UseVisualStyleBackColor = true;
		this.CBEstacionR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEstacionR.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEstacionR.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEstacionR = this.CBEstacionR;
		location = new System.Drawing.Point(69, 82);
		cBEstacionR.Location = location;
		this.CBEstacionR.Name = "CBEstacionR";
		System.Windows.Forms.ComboBox cBEstacionR2 = this.CBEstacionR;
		size = new System.Drawing.Size(47, 22);
		cBEstacionR2.Size = size;
		this.CBEstacionR.TabIndex = 86;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label27;
		location = new System.Drawing.Point(13, 86);
		label57.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label58 = this.Label27;
		size = new System.Drawing.Size(54, 13);
		label58.Size = size;
		this.Label27.TabIndex = 85;
		this.Label27.Text = "Estación";
		this.TBParalelo2.BackColor = System.Drawing.SystemColors.Control;
		this.TBParalelo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParalelo2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParalelo3 = this.TBParalelo2;
		location = new System.Drawing.Point(176, 30);
		tBParalelo3.Location = location;
		this.TBParalelo2.MaxLength = 4;
		this.TBParalelo2.Name = "TBParalelo2";
		System.Windows.Forms.TextBox tBParalelo4 = this.TBParalelo2;
		size = new System.Drawing.Size(60, 23);
		tBParalelo4.Size = size;
		this.TBParalelo2.TabIndex = 230;
		this.TBParalelo2.Text = "LPT2";
		System.Windows.Forms.Button bAceptarR = this._BAceptarR;
		location = new System.Drawing.Point(145, 81);
		bAceptarR.Location = location;
		this._BAceptarR.Name = "BAceptarR";
		System.Windows.Forms.Button bAceptarR2 = this._BAceptarR;
		size = new System.Drawing.Size(69, 24);
		bAceptarR2.Size = size;
		this._BAceptarR.TabIndex = 81;
		this._BAceptarR.Text = "Aceptar";
		this._BAceptarR.UseVisualStyleBackColor = true;
		this._BAceptarR.Visible = false;
		this.RBParalelo2.AutoSize = true;
		System.Windows.Forms.RadioButton rBParalelo3 = this.RBParalelo2;
		location = new System.Drawing.Point(28, 31);
		rBParalelo3.Location = location;
		this.RBParalelo2.Name = "RBParalelo2";
		System.Windows.Forms.RadioButton rBParalelo4 = this.RBParalelo2;
		size = new System.Drawing.Size(112, 17);
		rBParalelo4.Size = size;
		this.RBParalelo2.TabIndex = 228;
		this.RBParalelo2.Text = "puerto paralelo";
		this.RBParalelo2.UseVisualStyleBackColor = true;
		this.TBSerial2.BackColor = System.Drawing.SystemColors.Control;
		this.TBSerial2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSerial2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSerial3 = this.TBSerial2;
		location = new System.Drawing.Point(176, 5);
		tBSerial3.Location = location;
		this.TBSerial2.MaxLength = 4;
		this.TBSerial2.Name = "TBSerial2";
		System.Windows.Forms.TextBox tBSerial4 = this.TBSerial2;
		size = new System.Drawing.Size(60, 23);
		tBSerial4.Size = size;
		this.TBSerial2.TabIndex = 229;
		this.TBSerial2.Text = "COM2";
		System.Windows.Forms.Button bSeleccionarR = this._BSeleccionarR;
		location = new System.Drawing.Point(118, 81);
		bSeleccionarR.Location = location;
		this._BSeleccionarR.Name = "BSeleccionarR";
		System.Windows.Forms.Button bSeleccionarR2 = this._BSeleccionarR;
		size = new System.Drawing.Size(81, 24);
		bSeleccionarR2.Size = size;
		this._BSeleccionarR.TabIndex = 84;
		this._BSeleccionarR.Text = "Seleccionar";
		this._BSeleccionarR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarR = this._BCancelarR;
		location = new System.Drawing.Point(220, 81);
		bCancelarR.Location = location;
		this._BCancelarR.Name = "BCancelarR";
		System.Windows.Forms.Button bCancelarR2 = this._BCancelarR;
		size = new System.Drawing.Size(69, 24);
		bCancelarR2.Size = size;
		this._BCancelarR.TabIndex = 82;
		this._BCancelarR.Text = "Cancelar";
		this._BCancelarR.UseVisualStyleBackColor = true;
		this._BCancelarR.Visible = false;
		this.RBSerial2.AutoSize = true;
		System.Windows.Forms.RadioButton rBSerial3 = this.RBSerial2;
		location = new System.Drawing.Point(28, 7);
		rBSerial3.Location = location;
		this.RBSerial2.Name = "RBSerial2";
		System.Windows.Forms.RadioButton rBSerial4 = this.RBSerial2;
		size = new System.Drawing.Size(97, 17);
		rBSerial4.Size = size;
		this.RBSerial2.TabIndex = 227;
		this.RBSerial2.Text = "puerto serial";
		this.RBSerial2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificarR = this._BModificarR;
		location = new System.Drawing.Point(213, 81);
		bModificarR.Location = location;
		this._BModificarR.Name = "BModificarR";
		System.Windows.Forms.Button bModificarR2 = this._BModificarR;
		size = new System.Drawing.Size(69, 24);
		bModificarR2.Size = size;
		this._BModificarR.TabIndex = 83;
		this._BModificarR.Text = "Modificar";
		this._BModificarR.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		this.Label26.BackColor = System.Drawing.Color.Transparent;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label26;
		location = new System.Drawing.Point(711, 553);
		label59.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label60 = this.Label26;
		size = new System.Drawing.Size(150, 13);
		label60.Size = size;
		this.Label26.TabIndex = 226;
		this.Label26.Text = "Impresora de Recibos";
		this.Label30.AutoSize = true;
		this.Label30.BackColor = System.Drawing.Color.Transparent;
		this.Label30.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label30;
		location = new System.Drawing.Point(26, 438);
		label61.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label62 = this.Label30;
		size = new System.Drawing.Size(153, 13);
		label62.Size = size;
		this.Label30.TabIndex = 227;
		this.Label30.Text = "Comportamiento Local";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.Label23);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Panel10);
		this.Controls.Add(this.Label30);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.Panel7);
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel9);
		this.Controls.Add(this.Panel6);
		this.Controls.Add(this.Panel8);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu52_ParametrizacionLocal";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Configuración de Parámetros Locales]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GBPrueba.ResumeLayout(false);
		this.GBPrueba.PerformLayout();
		this.GBInterfaz.ResumeLayout(false);
		this.GBInterfaz.PerformLayout();
		this.Panel8.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVImpresoras).EndInit();
		this.Panel6.ResumeLayout(false);
		this.Panel6.PerformLayout();
		this.Panel10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVIngresos).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GBComportamiento.ResumeLayout(false);
		this.GBComportamiento.PerformLayout();
		this.GBRutaME.ResumeLayout(false);
		this.GBRutaME.PerformLayout();
		this.GBIngreso.ResumeLayout(false);
		this.GBIngreso.PerformLayout();
		this.GBHistorico.ResumeLayout(false);
		this.GBHistorico.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PBFondo).EndInit();
		this.Panel4.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.TabPage2.ResumeLayout(false);
		this.GBPredet.ResumeLayout(false);
		this.GBPredet.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel9.ResumeLayout(false);
		this.Panel9.PerformLayout();
		this.Panel7.ResumeLayout(false);
		this.Panel7.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Configuracion_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Configuración de Parámetros Locales]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Configuración de Parámetros Locales]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		FijarColumnas();
		LeerBase();
		CBSeleccion.Items.Clear();
		if (admin)
		{
			BCambiar.Visible = true;
			BSeleccionar.Visible = true;
			LeerSeleccion();
		}
		else
		{
			BCambiar.Visible = false;
			BMemorizar.Visible = false;
			BSeleccionar.Visible = false;
		}
		LeerAtributos(perfil);
		LeerProcedencias();
		LeerFormatos();
		LeerEstaciones();
		LeerIngresos(TSSLEstacion.Text);
		LeerEstacion(CBEstacionE.Text);
		LeerParametrizacionB(CBEstacionB.Text);
		LeerParametrizacionC(CBEstacionC.Text);
		LeerParametrizacionR(CBEstacionR.Text);
		LeerParametrizacion();
		LeerFormatoEtiquetas();
		BuscarImpresoras();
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

	private void ParamLocal_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		LeerAtributos(perfil);
	}

	public void Refrescar()
	{
		LeerBase();
		if (admin)
		{
			BCambiar.Visible = true;
		}
		else
		{
			BCambiar.Visible = false;
		}
		LeerAtributos(perfil);
		LeerEstaciones();
		LeerIngresos(TSSLEstacion.Text);
		LeerEstacion(CBEstacionE.Text);
		LeerParametrizacionB(CBEstacionB.Text);
		LeerParametrizacionC(CBEstacionC.Text);
		LeerParametrizacionR(CBEstacionR.Text);
		LeerParametrizacion();
		LeerFormatoEtiquetas();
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
			TSMILocal.Enabled = false;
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

	private void BSeleccionarE_Click(object sender, EventArgs e)
	{
		LeerEstacion(CBEstacionE.Text);
	}

	private void BSeleccionarC_Click(object sender, EventArgs e)
	{
		LeerParametrizacionC(CBEstacionC.Text);
	}

	private void BSeleccionarB_Click(object sender, EventArgs e)
	{
		LeerParametrizacionB(CBEstacionB.Text);
	}

	private void BSeleccionarR_Click(object sender, EventArgs e)
	{
		LeerParametrizacionR(CBEstacionR.Text);
	}

	private void BModificarB_Click(object sender, EventArgs e)
	{
		LeerParametrizacionB(CBEstacionB.Text);
		DesHabilitarBotonesB();
		HabilitarTextosB();
		TBSerial.Focus();
	}

	private void BModificarC_Click(object sender, EventArgs e)
	{
		LeerParametrizacionC(CBEstacionC.Text);
		DesHabilitarBotonesC();
		HabilitarTextosC();
	}

	private void BModificarR_Click(object sender, EventArgs e)
	{
		LeerParametrizacionR(CBEstacionB.Text);
		DesHabilitarBotonesR();
		HabilitarTextosR();
		TBSerial2.Focus();
	}

	private void BModificarO_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesO();
		HabilitarTextosO();
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		if (admin)
		{
			if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
			{
				MessageBox.Show("Antes debe ser establecida la ubicación de la base de datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			nuevo = false;
			LeerEstacion(CBEstacionE.Text);
			DesHabilitarBotonesE();
			HabilitarTextosE();
			TBNumero.Focus();
		}
		else
		{
			MessageBox.Show(TSSLUsuario.Text + " no está autorizado a Modificar Configuración", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void BCrearE_Click(object sender, EventArgs e)
	{
		nuevo = true;
		DesHabilitarBotonesE();
		LimpiarTextosE();
		HabilitarTextosE();
		TBNumero.Focus();
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		if (TBNumero.Enabled & (Operators.CompareString(TBNumero.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("Falta designación de Número de Estación", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNumero.Focus();
			return;
		}
		string text = "";
		string text2 = CBEstacionE.Text;
		string text3 = TBNumero.Text;
		if (nuevo)
		{
			if (ExisteEstacion(TBNumero.Text))
			{
				MessageBox.Show("este Número de Estación ya está definido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNumero.Focus();
				return;
			}
		}
		else if (Operators.CompareString(text3, text2, TextCompare: false) != 0)
		{
			if (ExisteEstacion(TBNumero.Text))
			{
				MessageBox.Show("este Número de Estación ya está definido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNumero.Focus();
				return;
			}
			if (MessageBox.Show("dejar estación como número " + TBNumero.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE parametroslocL SET estacion= '" + text3 + "' WHERE estacion= '" + text2 + "'";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				text2 = text3;
			}
		}
		int num = 0;
		if (CHParcial.Checked)
		{
			num = 1;
		}
		if (Operators.CompareString(CBElemento1.Text, "", TextCompare: false) == 0)
		{
			num = 0;
		}
		string text4 = Class4.CodigoDe("E1", CBElemento1.Text);
		string text5;
		if (nuevo)
		{
			text5 = "INSERT INTO parametroslocL (version, estacion, nombre, descripcion, serie, servidor, selmultiple, bonounico, impretiq, puerto, formato, ancho, margen1, margen2, margen3, separacion, ingunico, satelite, auto, dedicado, ingreso, red, parcial, predeterminado, interaccion, propio, externo, recepcion, puerto2, historico, virtual) ";
			text5 = text5 + "VALUES ('', '" + text3 + "', '" + TBNombre.Text + "', '" + TBDescripcion.Text + "', '', 0, 1, 0, 0, 'R', 1, 0, 0, 0, 0, 0, 0, 0, 0, '" + text4 + "', 0, 1, " + Conversions.ToString(num) + ", 0, '000000000000000000000000000000', '', '', 0, '', 0, '')";
		}
		else
		{
			text5 = "UPDATE parametroslocL SET descripcion= '" + TBDescripcion.Text + "', dedicado= '" + text4 + "', parcial= " + Conversions.ToString(num) + ", propio= '" + TBCliente.Text + "' WHERE estacion= '" + text2 + "'";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(text5, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		if (!CHServidor.Checked)
		{
			if (!ServidorDefinido())
			{
				MessageBox.Show("No hay definido ningún Servidor", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		else
		{
			string left = ServidorRegistrado();
			if (Operators.CompareString(left, "?", TextCompare: false) == 0)
			{
				text = Class4.LeerSerieLogica();
				int num2 = 0;
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				string text6 = "INSERT INTO parametrosgloL (laboratorio, licencia, serie, servidor, instancia1, instancia2, instancia3, ayuda, bloqueo, digito, cedulaobl, centroobl, sexoobl, edadobl, idpac, prestacion, generico, docpago, docingreso, numeracion, orden, enter, valor, recepcion, planillah, mayusculas, iniciales, compuesto, satelite, subcarpetas, alternativo, nopagos, alterados, tipobloqueo, distribucion, redundantes, sinexs, vih, logo, frecuencias, alterI, alterS, criticoI, criticoS, marca, pagodirecto, acumulativo, version, actualizada, revision, finicio, multiple, integracion, auto, sinbd, especifico, volumen, ipwebalt, usuariowebalt, accesowebalt, marcas, bdweb, bdweb2, ftpweb, ftpweb2, incorporacion, web) VALUES ('";
				text6 = text6 + "', '', '" + text + "', '" + text3 + "', 0, 0, 0, '', 0, 1, 0, 0, 0, 0, '?', 'Examen', 'Fonasa', 'Bono', 'Orden', 'sistema', 'ganual', 0, 1, 0, 1, 0, 0, '1', " + Conversions.ToString(num2) + ", 0, 0, 0, 0, 1, '1202526702351120125018001740150', 0, 1, 0, 1, '0000000000000000', '(<)', '(>)', '(<<)', '(>>)', '>', 0, 1, '', 0, 0, '" + Class4.FechaInicio() + "', 0, 0, 1, 0, '1', 0, '', '', '', ';|>|(<)|(>)|(<<)|(>>)', '', '', '', '', 0, 0)";
				OleDbCommand oleDbCommand3 = new OleDbCommand(text6, oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
			}
			else if (Operators.CompareString(left, text3, TextCompare: false) != 0)
			{
				if (EsAlternativo())
				{
					MessageBox.Show("Ya existe un Servidor definido en el Sistema", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					CHServidor.Checked = false;
				}
				else if (MessageBox.Show("Ya existe un servidor definido en el Sistema, \rdesignar este como nuevo servidor?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("UPDATE parametrosgloL SET servidor= '" + text3 + "', serie= '" + text + "'", oleDbConnection4);
					oleDbConnection4.Open();
					object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbConnection4.Close();
					MessageBox.Show("debe reiniciar el Sistema", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.EndApp();
				}
				else
				{
					CHServidor.Checked = false;
				}
			}
		}
		TBDedicado.Text = CBElemento1.Text;
		InHabilitarTextosE();
		HabilitarBotonesE();
		if (nuevo)
		{
			LeerEstaciones();
		}
		else
		{
			Class4.ActivarCambio();
		}
		if (!nuevo & (Operators.CompareString(text2, text3, TextCompare: false) != 0))
		{
			MessageBox.Show("debe reiniciar el Sistema", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.EndApp();
		}
	}

	private void BAceptarB_Click(object sender, EventArgs e)
	{
		string text = default;
		if (RBSerial.Checked)
		{
			text = "COM" + Strings.Right(TBSerial.Text, 1);
		}
		if (RBParalelo.Checked)
		{
			text = "LPT" + Strings.Right(TBParalelo.Text, 1);
		}
		if (RBUsb.Checked)
		{
			text = ((TBUsb.Text.Length <= 5) ? ("USB" + Strings.Right(TBUsb.Text, 1)) : TBUsb.Text);
		}
		if (RBRed.Checked)
		{
			text = (Versioned.IsNumeric(TBPto.Text) ? ("R" + TBPto.Text) : "R1");
		}
		if (Operators.CompareString(TBAncho.Text, "", TextCompare: false) == 0)
		{
			TBAncho.Text = "0";
		}
		if (Operators.CompareString(CBFormato.Text, "", TextCompare: false) == 0)
		{
			CBFormato.Text = "1";
		}
		if (Operators.CompareString(TBMargen1.Text, "", TextCompare: false) == 0)
		{
			TBMargen1.Text = "0";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametroslocL SET puerto= '" + text + "', virtual= '" + TBVirtual.Text + "', formato= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + ", ancho= " + Conversions.ToString(Conversions.ToInteger(TBAncho.Text)) + ", margen1= " + Conversions.ToString(Conversions.ToInteger(TBMargen1.Text)) + " WHERE estacion= '" + CBEstacionB.Text + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosB();
		HabilitarBotonesB();
		Class4.ActivarCambio();
	}

	private void BAceptarR_Click(object sender, EventArgs e)
	{
		string text = default;
		if (RBSerial2.Checked)
		{
			text = "COM" + Strings.Right(TBSerial2.Text, 1);
		}
		if (RBParalelo2.Checked)
		{
			text = "LPT" + Strings.Right(TBParalelo2.Text, 1);
		}
		if (RBUsb2.Checked)
		{
			text = ((TBUsb2.Text.Length <= 5) ? ("USB" + Strings.Right(TBUsb2.Text, 1)) : TBUsb2.Text);
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametroslocL SET puerto2= '" + text + "' WHERE estacion= '" + CBEstacionR.Text + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosR();
		HabilitarBotonesR();
		Class4.ActivarCambio();
	}

	private void BAceptarC_Click(object sender, EventArgs e)
	{
		int num = (CHDia.Checked ? 1 : 0);
		if (CHPost.Checked)
		{
			num = 2;
		}
		int num2 = (CHSelM.Checked ? 1 : 0);
		int num3 = ((!CHSgte.Checked) ? 1 : 0);
		int num4 = default;
		if (CHImprE.Checked)
		{
			if (!CHResumen.Checked & !CHResumen2.Checked)
			{
				num4 = 10;
			}
			if (CHResumen.Checked & !CHResumen2.Checked)
			{
				num4 = 11;
			}
			if (CHResumen2.Checked)
			{
				num4 = 12;
			}
		}
		else
		{
			num4 = 0;
		}
		int num5 = default;
		if (!CHImprRP.Checked & !CHRecVPP.Checked & !CHRecPdfP.Checked)
		{
			num5 = 0;
		}
		if (!CHImprRP.Checked & !CHRecVPP.Checked & CHRecPdfP.Checked)
		{
			num5 = 1;
		}
		if (!CHImprRP.Checked & CHRecVPP.Checked & !CHRecPdfP.Checked)
		{
			num5 = 2;
		}
		if (!CHImprRP.Checked & CHRecVPP.Checked & CHRecPdfP.Checked)
		{
			num5 = 3;
		}
		if (CHImprRP.Checked & !CHRecVPP.Checked & !CHRecPdfP.Checked)
		{
			num5 = 4;
		}
		if (CHImprRP.Checked & !CHRecVPP.Checked & CHRecPdfP.Checked)
		{
			num5 = 5;
		}
		if (CHImprRP.Checked & CHRecVPP.Checked & !CHRecPdfP.Checked)
		{
			num5 = 6;
		}
		if (CHImprRP.Checked & CHRecVPP.Checked & CHRecPdfP.Checked)
		{
			num5 = 7;
		}
		checked
		{
			if (!CHImprRC.Checked & !CHRecVPC.Checked & !CHRecPdfC.Checked)
			{
				num5 += 0;
			}
			if (!CHImprRC.Checked & !CHRecVPC.Checked & CHRecPdfC.Checked)
			{
				num5 += 10;
			}
			if (!CHImprRC.Checked & CHRecVPC.Checked & !CHRecPdfC.Checked)
			{
				num5 += 20;
			}
			if (!CHImprRC.Checked & CHRecVPC.Checked & CHRecPdfC.Checked)
			{
				num5 += 30;
			}
			if (CHImprRC.Checked & !CHRecVPC.Checked & !CHRecPdfC.Checked)
			{
				num5 += 40;
			}
			if (CHImprRC.Checked & !CHRecVPC.Checked & CHRecPdfC.Checked)
			{
				num5 += 50;
			}
			if (CHImprRC.Checked & CHRecVPC.Checked & !CHRecPdfC.Checked)
			{
				num5 += 60;
			}
			if (CHImprRC.Checked & CHRecVPC.Checked & CHRecPdfC.Checked)
			{
				num5 += 70;
			}
			int num6 = default;
			if (!CHSCon.Checked & !CHSCit.Checked & !CHSIng.Checked)
			{
				num6 = 0;
			}
			if (!CHSCon.Checked & !CHSCit.Checked & CHSIng.Checked)
			{
				num6 = 1;
			}
			if (!CHSCon.Checked & CHSCit.Checked & !CHSIng.Checked)
			{
				num6 = 2;
			}
			if (!CHSCon.Checked & CHSCit.Checked & CHSIng.Checked)
			{
				num6 = 3;
			}
			if (CHSCon.Checked & !CHSCit.Checked & !CHSIng.Checked)
			{
				num6 = 4;
			}
			if (CHSCon.Checked & !CHSCit.Checked & CHSIng.Checked)
			{
				num6 = 5;
			}
			if (CHSCon.Checked & CHSCit.Checked & !CHSIng.Checked)
			{
				num6 = 6;
			}
			if (CHSCon.Checked & CHSCit.Checked & CHSIng.Checked)
			{
				num6 = 7;
			}
			int num7 = (CHRecep.Checked ? 1 : 0);
			string sDest = "00000000000000000000000000000000";
			if (CHC1.Checked)
			{
				StringType.MidStmtStr(ref sDest, 1, 1, "1");
			}
			if (CHC2.Checked)
			{
				StringType.MidStmtStr(ref sDest, 2, 1, "1");
			}
			if (CHC3.Checked)
			{
				StringType.MidStmtStr(ref sDest, 3, 1, "1");
			}
			if (CHC4.Checked)
			{
				StringType.MidStmtStr(ref sDest, 4, 1, "1");
			}
			if (CHC5.Checked)
			{
				StringType.MidStmtStr(ref sDest, 5, 1, "1");
			}
			if (CHC10.Checked)
			{
				StringType.MidStmtStr(ref sDest, 10, 1, "1");
			}
			if (CHC11.Checked)
			{
				StringType.MidStmtStr(ref sDest, 11, 1, "1");
			}
			if (CHC12.Checked)
			{
				StringType.MidStmtStr(ref sDest, 12, 1, "1");
			}
			if (CHC14.Checked)
			{
				StringType.MidStmtStr(ref sDest, 14, 1, "1");
			}
			if (CHC20.Checked)
			{
				StringType.MidStmtStr(ref sDest, 20, 1, "1");
			}
			if (CHC21.Checked)
			{
				StringType.MidStmtStr(ref sDest, 21, 1, "1");
			}
			if (CHC22.Checked)
			{
				StringType.MidStmtStr(ref sDest, 22, 1, "1");
			}
			if (CHC23.Checked)
			{
				StringType.MidStmtStr(ref sDest, 23, 1, "1");
			}
			if (CHC24.Checked)
			{
				StringType.MidStmtStr(ref sDest, 24, 1, "1");
			}
			if (CHC25.Checked)
			{
				StringType.MidStmtStr(ref sDest, 25, 1, "1");
			}
			if (CHC26.Checked)
			{
				StringType.MidStmtStr(ref sDest, 26, 1, "1");
			}
			if (CHC27.Checked)
			{
				StringType.MidStmtStr(ref sDest, 27, 1, "1");
			}
			if (CHC29.Checked)
			{
				StringType.MidStmtStr(ref sDest, 29, 1, "1");
			}
			if (CHC30.Checked)
			{
				StringType.MidStmtStr(ref sDest, 30, 1, "1");
			}
			if (CHDual.Checked)
			{
				StringType.MidStmtStr(ref sDest, 31, 1, "1");
			}
			int num8 = default;
			if (!CHCRed.Checked & !CHCWeb.Checked)
			{
				num8 = 0;
			}
			if (CHCRed.Checked)
			{
				num8 = 0;
			}
			if (CHCWeb.Checked)
			{
				num8 = 1;
			}
			int num9 = default;
			if (!CHHR.Checked & RBHF.Checked)
			{
				num9 = 0;
			}
			if (!CHHR.Checked & RBHC.Checked)
			{
				num9 = 1;
			}
			if (CHHR.Checked & RBHF.Checked)
			{
				num9 = 2;
			}
			if (CHHR.Checked & RBHC.Checked)
			{
				num9 = 3;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE parametroslocL SET impretiq= " + Conversions.ToString(num4) + ", selmultiple= " + Conversions.ToString(num2) + ", bonounico= " + Conversions.ToString(num5) + ", ingunico= " + Conversions.ToString(num6) + ", interaccion= '" + sDest + "', ingreso= " + Conversions.ToString(num) + ", externo= '" + TBRutaME.Text + "', recepcion= " + Conversions.ToString(num7) + ", margen2= " + Conversions.ToString(num3) + ", margen3= " + Conversions.ToString(num8) + ", historico= " + Conversions.ToString(num9) + " WHERE estacion= '" + CBEstacionC.Text + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			InHabilitarTextosC();
			HabilitarBotonesC();
			Class4.ActivarCambio();
		}
	}

	private void BAceptarO_Click(object sender, EventArgs e)
	{
		int num = default;
		if (RB00.Checked)
		{
			num = 0;
		}
		if (RB11.Checked)
		{
			num = 11;
		}
		if (RB12.Checked)
		{
			num = 12;
		}
		if (RB21.Checked)
		{
			num = 21;
		}
		if (RB22.Checked)
		{
			num = 22;
		}
		if (RB23.Checked)
		{
			num = 23;
		}
		if (RB41.Checked)
		{
			num = 41;
		}
		if (RB42.Checked)
		{
			num = 42;
		}
		if (RB43.Checked)
		{
			num = 43;
		}
		if (RB44.Checked)
		{
			num = 44;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametroslocL SET predeterminado= " + Conversions.ToString(num) + " WHERE estacion= '" + TSSLEstacion.Text + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		InHabilitarTextosO();
		HabilitarBotonesO();
		Class4.ActivarCambio();
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		InHabilitarTextosE();
		HabilitarBotonesE();
		LeerEstacion(CBEstacionE.Text);
	}

	private void BCancelarB_Click(object sender, EventArgs e)
	{
		InHabilitarTextosB();
		HabilitarBotonesB();
		LeerParametrizacionB(CBEstacionB.Text);
	}

	private void BCancelarC_Click(object sender, EventArgs e)
	{
		InHabilitarTextosC();
		HabilitarBotonesC();
		LeerParametrizacionC(CBEstacionC.Text);
	}

	private void BCancelarR_Click(object sender, EventArgs e)
	{
		InHabilitarTextosR();
		HabilitarBotonesR();
		LeerParametrizacionR(CBEstacionR.Text);
	}

	private void BCancelarO_Click(object sender, EventArgs e)
	{
		InHabilitarTextosO();
		HabilitarBotonesO();
		LeerParametrizacionO(TSSLEstacion.Text);
	}

	private void BDes_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("desconectar estación de '" + TBBase.Text + "'", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string text = default;
			string text2 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text = "c:\\nobel1.0\\";
				text2 = "nobel.lab";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text = "c:\\neolab2.0\\";
				text2 = "neolab.lab";
			}
			try
			{
				((ServerComputer)MyProject.Computer).FileSystem.DeleteFile(text + text2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción en proceso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			ProjectData.EndApp();
		}
	}

	private void BMem_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("memorizar y desconectar estación de '" + TBBase.Text + "'", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string text = default;
			string text2 = default;
			string text3 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text = "c:\\nobel1.0\\";
				text2 = "nobel.lab";
				text3 = "nobel[" + MyProject.Forms.Menu00_Base.LCliente.Text + "].lab";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text = "c:\\neolab2.0\\";
				text2 = "neolab.lab";
				text3 = "neolab[" + MyProject.Forms.Menu00_Base.LCliente.Text + "].lab";
			}
			try
			{
				((ServerComputer)MyProject.Computer).FileSystem.RenameFile(text + text2, text3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción en proceso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			ProjectData.EndApp();
		}
	}

	private void BSel_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBSeleccion.Text, "", TextCompare: false) == 0 || MessageBox.Show("conectar estación a '" + CBSeleccion.Text + "'", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		int length = servidorlab.Length;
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
				if (Operators.CompareString(Strings.Mid(servidorlab, num, 12), "data source=", TextCompare: false) == 0)
				{
					int num4 = num + 12;
					int length2 = servidorlab.Length;
					int num5 = num4;
					while (true)
					{
						int num6 = num5;
						num3 = length2;
						if (num6 <= num3 && Operators.CompareString(Strings.Mid(servidorlab, num5, 1), ";", TextCompare: false) != 0)
						{
							text += Strings.Mid(servidorlab, num5, 1);
							num5++;
							continue;
						}
						break;
					}
				}
				if (Operators.CompareString(Strings.Mid(servidorlab, num, 8), "user id=", TextCompare: false) == 0)
				{
					int num7 = num + 8;
					int length3 = servidorlab.Length;
					int num8 = num7;
					while (true)
					{
						int num9 = num8;
						num3 = length3;
						if (num9 <= num3 && Operators.CompareString(Strings.Mid(servidorlab, num8, 1), ";", TextCompare: false) != 0)
						{
							text3 += Strings.Mid(servidorlab, num8, 1);
							num8++;
							continue;
						}
						break;
					}
				}
				if (Operators.CompareString(Strings.Mid(servidorlab, num, 9), "password=", TextCompare: false) == 0)
				{
					int num10 = num + 9;
					int length4 = servidorlab.Length;
					int num11 = num10;
					while (true)
					{
						int num12 = num11;
						num3 = length4;
						if (num12 <= num3 && Operators.CompareString(Strings.Mid(servidorlab, num11, 1), ";", TextCompare: false) != 0)
						{
							text4 += Strings.Mid(servidorlab, num11, 1);
							num11++;
							continue;
						}
						break;
					}
				}
				num++;
			}
			text2 = CBSeleccion.Text;
			string ruta = default;
			string archivo = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				ruta = MyProject.Forms.Menu00_Base.LUnidad.Text + ":\\nobel1.0";
				archivo = "nobel.lab";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				ruta = MyProject.Forms.Menu00_Base.LUnidad.Text + ":\\neolab2.0";
				archivo = "neolab.lab";
			}
			Class4.EscribirUbicacion2(ruta, archivo, "SQL", text, text2, text3, text4);
			ProjectData.EndApp();
		}
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(TBEtiqueta.Text))
		{
			return;
		}
		string str = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		string text = Strings.Format(DateAndTime.Now.Hour, "00") + ":" + Strings.Format(DateAndTime.Now.Minute, "00");
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		string text2 = default;
		if (RBSerial.Checked)
		{
			flag = true;
			flag2 = false;
			flag3 = false;
			flag4 = false;
			text2 = TBSerial.Text;
		}
		if (RBParalelo.Checked)
		{
			flag = false;
			flag2 = true;
			flag3 = false;
			flag4 = false;
			text2 = TBParalelo.Text;
		}
		if (RBUsb.Checked)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			flag4 = true;
			text2 = TBUsb.Text;
		}
		string text3 = default;
		if (RBRed.Checked)
		{
			flag = false;
			flag2 = false;
			flag3 = true;
			flag4 = false;
			text3 = TBPto.Text;
		}
		if (Operators.CompareString(Strings.Mid(text2, 1, 3), "USB", TextCompare: false) == 0)
		{
			text2 = "LPT" + Strings.Right(text2, 1);
		}
		string[] array = new string[11];
		int num = 0;
		array[num] = "N\n";
		checked
		{
			num++;
			if (e_hab[0] == 1)
			{
				string text4 = TBEtiqueta.Text;
				array[num] = "B" + e_posX[0] + "," + e_posY[0] + ",0,1," + e_expX[0] + "," + e_expX[0] + "," + e_expY[0] + "," + e_rot[0] + ",\"" + text4 + "\"\n";
				num++;
			}
			if ((e_hab[1] == 1) & !CHSoloCB.Checked)
			{
				string text5 = Strings.UCase(Strings.Left("procedencia", e_max[1]));
				array[num] = "A" + e_posX[1] + "," + e_posY[1] + "," + e_rot[1] + ",1," + e_expX[1] + "," + e_expY[1] + ",N,\"" + text5 + "\"\n";
				num++;
			}
			if ((e_hab[24] == 1) & !CHSoloCB.Checked)
			{
				string text6 = Strings.UCase(Strings.Left("sexo", e_max[24]));
				array[num] = "A" + e_posX[24] + "," + e_posY[24] + "," + e_rot[24] + ",1," + e_expX[24] + "," + e_expY[24] + ",N,\"" + text6 + "\"\n";
				num++;
			}
			if ((e_hab[25] == 1) & !CHSoloCB.Checked)
			{
				string text7 = Strings.UCase(Strings.Left("edad", e_max[25]));
				array[num] = "A" + e_posX[25] + "," + e_posY[25] + "," + e_rot[25] + ",1," + e_expX[25] + "," + e_expY[25] + ",N,\"" + text7 + "\"\n";
				num++;
			}
			if ((e_hab[27] == 1) & !CHSoloCB.Checked)
			{
				string text8 = Strings.UCase(Strings.Left(str, e_max[27]));
				array[num] = "A" + e_posX[27] + "," + e_posY[27] + "," + e_rot[27] + ",1," + e_expX[27] + "," + e_expY[27] + ",N,\"" + text8 + "\"\n";
				num++;
			}
			if ((e_hab[30] == 1) & !CHSoloCB.Checked)
			{
				string text9 = Strings.UCase(Strings.Left(TBEtiqueta.Text, e_max[30]));
				array[num] = "A" + e_posX[30] + "," + e_posY[30] + "," + e_rot[30] + ",1," + e_expX[30] + "," + e_expY[30] + ",N,\"" + text9 + "\"\n";
				num++;
			}
			if ((e_hab[31] == 1) & !CHSoloCB.Checked)
			{
				string text10 = Strings.UCase(Strings.Left("nombre de paciente", e_max[31]));
				array[num] = "A" + e_posX[31] + "," + e_posY[31] + "," + e_rot[31] + ",1," + e_expX[31] + "," + e_expY[31] + ",N,\"" + text10 + "\"\n";
				num++;
			}
			if ((e_hab[32] == 1) & !CHSoloCB.Checked)
			{
				string text11 = Strings.UCase(Strings.Left("cedula", e_max[32]));
				array[num] = "A" + e_posX[32] + "," + e_posY[32] + "," + e_rot[32] + ",1," + e_expX[32] + "," + e_expY[32] + ",N,\"" + text11 + "\"\n";
				num++;
			}
			if ((e_hab[4] == 1) & !CHSoloCB.Checked)
			{
				string text12 = Strings.UCase(Strings.Left("tipo", e_max[4]));
				array[num] = "A" + e_posX[4] + "," + e_posY[4] + "," + e_rot[4] + ",1," + e_expX[4] + "," + e_expY[4] + ",N,\"" + text12 + "\"\n";
				num++;
			}
			if ((e_hab[33] == 1) & !CHSoloCB.Checked)
			{
				string text13 = Strings.UCase(Strings.Left("subtipo", e_max[33]));
				array[num] = "A" + e_posX[33] + "," + e_posY[33] + "," + e_rot[33] + ",1," + e_expX[33] + "," + e_expY[33] + ",N,\"" + text13 + "\"\n";
				num++;
			}
			if ((e_hab[39] == 1) & !CHSoloCB.Checked)
			{
				string text14 = Strings.UCase(Strings.Left("exámenes", e_max[39]));
				array[num] = "A" + e_posX[39] + "," + e_posY[39] + "," + e_rot[39] + ",1," + e_expX[39] + "," + e_expY[39] + ",N,\"" + text14 + "\"\n";
				num++;
			}
			array[num] = "P\n";
			if (flag)
			{
				Habilitar(text2);
			}
			object objectValue2 = default;
			if (flag2 | flag4)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
				object instance = objectValue;
				object[] array2 = new object[1] { text2 };
				object[] arguments = array2;
				bool[] array3 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "CreateTextFile", arguments, null, null, array3);
				if (array3[0])
				{
					text2 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
				}
				objectValue2 = RuntimeHelpers.GetObjectValue(obj);
			}
			string text15 = default;
			string text16 = default;
			if (flag3)
			{
				text15 = "INSERT INTO etiquetasL (";
				text16 = "VALUES (";
			}
			int num2 = num;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (flag)
				{
					SerialPort1.Write(array[num3]);
				}
				else if (flag2)
				{
					object instance2 = objectValue2;
					object[] array2 = new object[1];
					object[] array4 = array2;
					int num6 = num3;
					array4[0] = array[num6];
					object[] array5 = array2;
					object[] arguments2 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance2, null, "Writeline", arguments2, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else if (flag4)
				{
					object instance3 = objectValue2;
					object[] array2 = new object[1];
					object[] array6 = array2;
					int num6 = num3;
					array6[0] = array[num6];
					object[] array5 = array2;
					object[] arguments3 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance3, null, "Writeline", arguments3, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else
				{
					text15 = text15 + "cmd" + (num3 + 1) + ", ";
					text16 = text16 + "'" + array[num3] + "', ";
				}
				num3++;
			}
			if (flag3)
			{
				int num7 = num + 1;
				while (true)
				{
					int num8 = num7;
					int num5 = 10;
					if (num8 > num5)
					{
						break;
					}
					text15 = text15 + "cmd" + (num7 + 1) + ", ";
					text16 += "'', ";
					num7++;
				}
				text15 += "n, procedencia) ";
				text16 = text16 + "1, '" + text3 + "')";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(text15 + text16, oleDbConnection);
				oleDbConnection.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			if (flag)
			{
				DesHabilitar();
			}
			if (flag2 | flag4)
			{
				NewLateBinding.LateCall(objectValue2, null, "Close", new object[0], null, null, null, IgnoreReturn: true);
				object objectValue = null;
				objectValue2 = null;
			}
		}
	}

	private void BBuscarI_Click(object sender, EventArgs e)
	{
		BuscarImpresoras();
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		DGVImpresoras.ReadOnly = false;
		BModificarI.Visible = false;
		BBuscarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
		DGVImpresoras.Focus();
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			int num = DGVImpresoras.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectNotEqual(DGVImpresoras.Rows[num2].Cells[1].Value, DGVImpresoras.Rows[num2].Cells[4].Value, TextCompare: false))
				{
					string cmdText = ((!ExisteImpresora(TSSLEstacion.Text, Conversions.ToString(DGVImpresoras.Rows[num2].Cells[0].Value))) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("INSERT INTO impresorasL (estacion, nombre, funcion, puerto) VALUES ('" + TSSLEstacion.Text, "', '"), DGVImpresoras.Rows[num2].Cells[0].Value), "', '"), DGVImpresoras.Rows[num2].Cells[1].Value), "', '"), DGVImpresoras.Rows[num2].Cells[3].Value), "')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE impresorasL SET funcion= '", DGVImpresoras.Rows[num2].Cells[1].Value), "', puerto= '"), DGVImpresoras.Rows[num2].Cells[3].Value), "' WHERE nombre= '"), DGVImpresoras.Rows[num2].Cells[0].Value), "' AND estacion= '"), TSSLEstacion.Text), "'")));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				}
				if (Operators.ConditionalCompareObjectEqual(DGVImpresoras.Rows[num2].Cells[2].Value, true, TextCompare: false))
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("WScript.Network"));
					object instance = objectValue2;
					object[] array = new object[1];
					DataGridViewCell dataGridViewCell = DGVImpresoras.Rows[num2].Cells[0];
					array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
					object[] array2 = array;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance, null, "SetDefaultPrinter", array2, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					objectValue2 = null;
				}
				num2++;
			}
			oleDbConnection.Close();
			DGVImpresoras.ReadOnly = true;
			BModificarI.Visible = true;
			BBuscarI.Visible = true;
			BAceptarI.Visible = false;
			BCancelarI.Visible = false;
			BuscarImpresoras();
		}
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		DGVImpresoras.ReadOnly = true;
		BModificarI.Visible = true;
		BBuscarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		BuscarImpresoras();
	}

	private void BLimpiarInf_Click(object sender, EventArgs e)
	{
		BLimpiarInf.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\informes";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\informes";
		}
		if (MessageBox.Show("limpiar carpeta 'Informes'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, DeleteDirectoryOption.DeleteAllContents);
			Directory.CreateDirectory(text);
		}
		BLimpiarInf.Enabled = true;
	}

	private void BLimpiarCor_Click(object sender, EventArgs e)
	{
		BLimpiarCor.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\correos";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\correos";
		}
		if (MessageBox.Show("limpiar carpeta 'Correos'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, DeleteDirectoryOption.DeleteAllContents);
			Directory.CreateDirectory(text);
		}
		BLimpiarCor.Enabled = true;
	}

	private void BLimpiarDat_Click(object sender, EventArgs e)
	{
		BLimpiarDat.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\data";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\data";
		}
		if (MessageBox.Show("limpiar carpeta 'Data'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, DeleteDirectoryOption.DeleteAllContents);
			Directory.CreateDirectory(text);
		}
		BLimpiarDat.Enabled = true;
	}

	private void BLimpiarCon_Click(object sender, EventArgs e)
	{
		BLimpiarCon.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\conexiones";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\conexiones";
		}
		if (MessageBox.Show("limpiar carpeta 'Conexiones'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, DeleteDirectoryOption.DeleteAllContents);
			Directory.CreateDirectory(text);
		}
		BLimpiarCon.Enabled = true;
	}

	private void BSubirCon_Click(object sender, EventArgs e)
	{
		BSubirCon.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\conexiones";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\conexiones";
		}
		string text2 = "conexiones.dat";
		if (MessageBox.Show("subir a web contenido de carpeta 'Conexiones'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			StreamWriter streamWriter = new StreamWriter(text + "\\" + text2);
			try
			{
				ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, petterns);
				foreach (string item in files)
				{
					string text3 = item.Substring(checked(item.LastIndexOf('\\') + 1));
					((ServerComputer)MyProject.Computer).Network.UploadFile(text + "\\" + text3, "ftp://" + ipftp + "/conexiones/" + text3, usuarioftp, claveftp, false, 5000, UICancelOption.DoNothing);
					streamWriter.WriteLine(text3);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			((ServerComputer)MyProject.Computer).Network.UploadFile(text + "\\" + text2, "ftp://" + ipftp + "/conexiones/" + text2, usuarioftp, claveftp, true, 5000, UICancelOption.DoNothing);
		}
		BSubirCon.Enabled = true;
	}

	private void BTraerCon_Click(object sender, EventArgs e)
	{
		BTraerCon.Enabled = false;
		string text = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text = "c:\\nobel1.0\\conexiones";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text = "c:\\neolab2.0\\conexiones";
		}
		string text2 = "conexiones.dat";
		if (MessageBox.Show("traer desde web contenido para carpeta 'Conexiones'?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			((ServerComputer)MyProject.Computer).Network.DownloadFile("ftp://" + ipftp + "/conexiones/" + text2, text + "\\" + text2, usuarioftp, claveftp, false, 5000, true, UICancelOption.DoNothing);
			StreamReader streamReader = new StreamReader(text + "\\" + text2);
			string text3 = "";
			for (text3 = streamReader.ReadLine(); text3 != null; text3 = streamReader.ReadLine())
			{
				text2 = text3;
				((ServerComputer)MyProject.Computer).Network.DownloadFile("ftp://" + ipftp + "/conexiones/" + text2, text + "\\" + text2, usuarioftp, claveftp, false, 5000, true, UICancelOption.DoNothing);
			}
			streamReader.Close();
			streamReader.Dispose();
		}
		BTraerCon.Enabled = true;
	}

	private void BRutaME_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBRutaME.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
	}

	private void CHIP_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void CHES_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void CHDia_CheckedChanged(object sender, EventArgs e)
	{
		if (CHDia.Checked)
		{
			CHPost.Checked = false;
		}
	}

	private void CHPost_CheckedChanged(object sender, EventArgs e)
	{
		if (CHPost.Checked)
		{
			CHDia.Checked = false;
		}
	}

	private void CHC2_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC2.Checked)
		{
			CHC3.Checked = false;
		}
	}

	private void CHC3_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC3.Checked)
		{
			CHC2.Checked = false;
		}
	}

	private void CHC4_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC4.Checked)
		{
			CHC5.Checked = false;
		}
	}

	private void CHC5_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC5.Checked)
		{
			CHC4.Checked = false;
		}
	}

	private void CHC12_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC12.Checked)
		{
			CHC14.Checked = false;
		}
	}

	private void CHC14_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC14.Checked)
		{
			CHC12.Checked = false;
		}
	}

	private void CHC22_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC22.Checked)
		{
			CHC24.Checked = false;
			CHC25.Checked = false;
		}
	}

	private void CHC23_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC23.Checked)
		{
			CHC24.Checked = false;
			CHC25.Checked = false;
		}
	}

	private void CHC24_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC24.Checked)
		{
			CHC22.Checked = false;
			CHC23.Checked = false;
		}
	}

	private void CHC25_CheckedChanged(object sender, EventArgs e)
	{
		if (CHC25.Checked)
		{
			CHC22.Checked = false;
			CHC23.Checked = false;
		}
	}

	private void CHCRed_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCRed.Checked)
		{
			CHCWeb.Checked = false;
		}
	}

	private void CHCWeb_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCWeb.Checked)
		{
			CHCRed.Checked = false;
		}
	}

	private void DGVImpresoras_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			e.Cancel = true;
		}
	}

	public void Habilitar(string puerto)
	{
		try
		{
			SerialPort1.PortName = puerto;
			SerialPort1.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void DesHabilitar()
	{
		SerialPort1.Close();
	}

	public void FijarColumnas()
	{
		DataGridView dGVIngresos = DGVIngresos;
		dGVIngresos.Columns.Clear();
		dGVIngresos.Columns.Add("Fecha", "Fecha");
		dGVIngresos.Columns.Add("Hora", "Hora");
		dGVIngresos.Columns.Add("Usuario", "Usuario");
		dGVIngresos.Columns.Add("Instancia", "Instancia");
		dGVIngresos.Columns[0].Width = 70;
		dGVIngresos.Columns[1].Width = 50;
		dGVIngresos.Columns[2].Width = 100;
		dGVIngresos.Columns[3].Width = 80;
		dGVIngresos.Columns.Add("", "");
		dGVIngresos.Columns[4].Width = 30;
		dGVIngresos = null;
		DataGridView dGVImpresoras = DGVImpresoras;
		dGVImpresoras.Columns.Clear();
		dGVImpresoras.Columns.Add("Nombre", "Nombre");
		dGVImpresoras.Columns.Add("Funcion", "Funcion");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "PW";
		dataGridViewCheckBoxColumn.HeaderText = "PW";
		dGVImpresoras.Columns.Add(dataGridViewCheckBoxColumn);
		dGVImpresoras.Columns.Add("Puerto", "Puerto");
		dGVImpresoras.Columns.Add("pre", "pre");
		dGVImpresoras.Columns[0].Width = 80;
		dGVImpresoras.Columns[1].Width = 60;
		dGVImpresoras.Columns[2].Width = 28;
		dGVImpresoras.Columns[3].Width = 60;
		dGVImpresoras.Columns[4].Visible = false;
		dGVImpresoras.Columns.Add("", "");
		dGVImpresoras.Columns[5].Width = 18;
		dGVImpresoras = null;
	}

	private void LeerBase()
	{
		if (Operators.CompareString(Strings.Mid(servidorlab, 1, 17), "Provider=SQLOLEDB", TextCompare: false) != 0)
		{
			return;
		}
		int length = servidorlab.Length;
		int num = 18;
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
				if (Operators.CompareString(Strings.Mid(servidorlab, num, 12), "data source=", TextCompare: false) == 0)
				{
					string text = "";
					int num4 = num + 12;
					int length2 = servidorlab.Length;
					int num5 = num4;
					while (true)
					{
						int num6 = num5;
						num3 = length2;
						if (num6 > num3)
						{
							break;
						}
						if (Operators.CompareString(Strings.Mid(servidorlab, num5, 1), ";", TextCompare: false) != 0)
						{
							text += Strings.Mid(servidorlab, num5, 1);
							num5++;
							continue;
						}
						num = num5;
						TBUbicacion.Text = text;
						break;
					}
				}
				if (Operators.CompareString(Strings.Mid(servidorlab, num, 16), "initial catalog=", TextCompare: false) == 0)
				{
					string text2 = "";
					int num7 = num + 16;
					int length3 = servidorlab.Length;
					int num8 = num7;
					while (true)
					{
						int num9 = num8;
						num3 = length3;
						if (num9 > num3)
						{
							break;
						}
						if (Operators.CompareString(Strings.Mid(servidorlab, num8, 1), ";", TextCompare: false) != 0)
						{
							text2 += Strings.Mid(servidorlab, num8, 1);
							num8++;
							continue;
						}
						num = servidorlab.Length;
						TBBase.Text = text2;
						break;
					}
				}
				num++;
			}
		}
	}

	private void LeerSeleccion()
	{
		CBSeleccion.Items.Clear();
		if (!servidorlab.Contains("SQL"))
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM master..sysdatabases", oleDbConnection);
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
				object obj = oleDbDataReader["name"].ToString();
				if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.NotObject(Operators.CompareObjectEqual(obj, "master", TextCompare: false)), Operators.NotObject(Operators.CompareObjectEqual(obj, "tempdb", TextCompare: false))), Operators.NotObject(Operators.CompareObjectEqual(obj, "model", TextCompare: false))), Operators.NotObject(Operators.CompareObjectEqual(obj, "msdb", TextCompare: false)))))
				{
					CBSeleccion.Items.Add(RuntimeHelpers.GetObjectValue(obj));
				}
			}
		}
	}

	private void LeerSeleccion0()
	{
		string[] array = new string[1] { "nobel*.lab" };
		string text = "c:\\nobel1.0\\";
		checked
		{
			try
			{
				ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, array);
				foreach (string item in files)
				{
					string text2 = item.Substring(item.LastIndexOf('\\') + 1);
					CBSeleccion.Items.Add(Strings.Mid(text2, 6, text2.Length - 9));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Debug.Print(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void LeerIngresos(string estacion)
	{
		if (!admin)
		{
			return;
		}
		try
		{
			DGVIngresos.Rows.Clear();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ingresosL WHERE estacion= '" + estacion + "' ORDER BY fechahora DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string str = Strings.Mid(oleDbDataReader["fechahora"].ToString(), 1, 6);
						string str2 = Strings.Mid(oleDbDataReader["fechahora"].ToString(), 7, 4);
						str = Strings.Mid(str, 5, 2) + "." + Strings.Mid(str, 3, 2) + ".20" + Strings.Mid(str, 1, 2);
						str2 = Strings.Mid(str2, 1, 2) + ":" + Strings.Mid(str2, 3, 2);
						DGVIngresos.Rows.Add(str, str2, oleDbDataReader["usuario"].ToString());
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LeerEstaciones()
	{
		CBEstacionB.Items.Clear();
		CBEstacionC.Items.Clear();
		CBEstacionE.Items.Clear();
		CBEstacionR.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE red= 1 ORDER BY estacion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBEstacionB.Items.Add(oleDbDataReader["estacion"].ToString());
					CBEstacionC.Items.Add(oleDbDataReader["estacion"].ToString());
					CBEstacionE.Items.Add(oleDbDataReader["estacion"].ToString());
					CBEstacionR.Items.Add(oleDbDataReader["estacion"].ToString());
				}
			}
		}
		CBEstacionB.Text = TSSLEstacion.Text;
		CBEstacionC.Text = TSSLEstacion.Text;
		CBEstacionE.Text = TSSLEstacion.Text;
		CBEstacionR.Text = TSSLEstacion.Text;
	}

	private void LeerEstacion(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			oleDbDataReader.Read();
			TBNumero.Text = oleDbDataReader["estacion"].ToString();
			TBSerie.Text = oleDbDataReader["serie"].ToString();
			TBNombre.Text = oleDbDataReader["nombre"].ToString();
			TBDescripcion.Text = oleDbDataReader["descripcion"].ToString();
			TBCliente.Text = oleDbDataReader["propio"].ToString();
			TBVersion.Text = oleDbDataReader["version"].ToString();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					if (Operators.CompareString(oleDbDataReader2["servidor"].ToString(), estacion, TextCompare: false) == 0)
					{
						CHServidor.Checked = true;
					}
					else
					{
						CHServidor.Checked = false;
					}
				}
			}
			TBDedicado.Text = Class4.NombreDe("E1", oleDbDataReader["dedicado"].ToString());
			if (Conversions.ToInteger(oleDbDataReader["parcial"]) == 1)
			{
				CHParcial.Checked = true;
			}
			else
			{
				CHParcial.Checked = false;
			}
		}
	}

	private void LeerParametrizacionB(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBSerial.Text = "";
				TBParalelo.Text = "";
				TBUsb.Text = "";
				TBPto.Text = "";
				TBVirtual.Text = "";
				string str = oleDbDataReader["puerto"].ToString();
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "C", TextCompare: false) == 0)
				{
					TBSerial.Text = str;
					RBSerial.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "L", TextCompare: false) == 0)
				{
					TBParalelo.Text = str;
					RBParalelo.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "U", TextCompare: false) == 0)
				{
					TBUsb.Text = str;
					RBUsb.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "\\", TextCompare: false) == 0)
				{
					TBUsb.Text = str;
					RBUsb.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "R", TextCompare: false) == 0)
				{
					TBPto.Text = Strings.Mid(str, 2);
					RBRed.Checked = true;
				}
				TBVirtual.Text = oleDbDataReader["virtual"].ToString();
				CBFormato.Text = oleDbDataReader["formato"].ToString();
				TBAncho.Text = oleDbDataReader["ancho"].ToString();
				TBMargen1.Text = oleDbDataReader["margen1"].ToString();
			}
		}
	}

	private void LeerParametrizacionR(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBSerial2.Text = "";
				TBParalelo2.Text = "";
				TBUsb2.Text = "";
				string str = oleDbDataReader["puerto2"].ToString();
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "C", TextCompare: false) == 0)
				{
					TBSerial2.Text = str;
					RBSerial2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "L", TextCompare: false) == 0)
				{
					TBParalelo2.Text = str;
					RBParalelo2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "U", TextCompare: false) == 0)
				{
					TBUsb2.Text = str;
					RBUsb2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "\\", TextCompare: false) == 0)
				{
					TBUsb2.Text = str;
					RBUsb2.Checked = true;
				}
			}
		}
	}

	private void LeerParametrizacionC(string estacion)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				oleDbDataReader.Read();
				CBFormato.Text = oleDbDataReader["formato"].ToString();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["impretiq"])))
				{
					if (Conversions.ToInteger(oleDbDataReader["impretiq"]) == 10)
					{
						CHImprE.Checked = true;
						CHResumen.Checked = false;
						CHResumen2.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["impretiq"]) == 11)
					{
						CHImprE.Checked = true;
						CHResumen.Checked = true;
						CHResumen2.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["impretiq"]) == 12)
					{
						CHImprE.Checked = true;
						CHResumen.Checked = true;
						CHResumen2.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["impretiq"]) == 0)
					{
						CHImprE.Checked = false;
						CHResumen.Checked = false;
						CHResumen2.Checked = false;
					}
				}
				string text = oleDbDataReader["bonounico"].ToString();
				string left = Strings.Right(text, 1);
				string left2 = Strings.Left(text, 1);
				if (Conversions.ToInteger(text) < 10)
				{
					left2 = "0";
				}
				if (Operators.CompareString(left, "0", TextCompare: false) == 0)
				{
					CHImprRP.Checked = false;
					CHRecVPP.Checked = false;
					CHRecPdfP.Checked = false;
				}
				if (Operators.CompareString(left, "1", TextCompare: false) == 0)
				{
					CHImprRP.Checked = false;
					CHRecVPP.Checked = false;
					CHRecPdfP.Checked = true;
				}
				if (Operators.CompareString(left, "2", TextCompare: false) == 0)
				{
					CHImprRP.Checked = false;
					CHRecVPP.Checked = true;
					CHRecPdfP.Checked = false;
				}
				if (Operators.CompareString(left, "3", TextCompare: false) == 0)
				{
					CHImprRP.Checked = false;
					CHRecVPP.Checked = true;
					CHRecPdfP.Checked = true;
				}
				if (Operators.CompareString(left, "4", TextCompare: false) == 0)
				{
					CHImprRP.Checked = true;
					CHRecVPP.Checked = false;
					CHRecPdfP.Checked = false;
				}
				if (Operators.CompareString(left, "5", TextCompare: false) == 0)
				{
					CHImprRP.Checked = true;
					CHRecVPP.Checked = false;
					CHRecPdfP.Checked = true;
				}
				if (Operators.CompareString(left, "6", TextCompare: false) == 0)
				{
					CHImprRP.Checked = true;
					CHRecVPP.Checked = true;
					CHRecPdfP.Checked = false;
				}
				if (Operators.CompareString(left, "7", TextCompare: false) == 0)
				{
					CHImprRP.Checked = true;
					CHRecVPP.Checked = true;
					CHRecPdfP.Checked = true;
				}
				if (Operators.CompareString(left2, "0", TextCompare: false) == 0)
				{
					CHImprRC.Checked = false;
					CHRecVPC.Checked = false;
					CHRecPdfC.Checked = false;
				}
				if (Operators.CompareString(left2, "1", TextCompare: false) == 0)
				{
					CHImprRC.Checked = false;
					CHRecVPC.Checked = false;
					CHRecPdfC.Checked = true;
				}
				if (Operators.CompareString(left2, "2", TextCompare: false) == 0)
				{
					CHImprRC.Checked = false;
					CHRecVPC.Checked = true;
					CHRecPdfC.Checked = false;
				}
				if (Operators.CompareString(left2, "3", TextCompare: false) == 0)
				{
					CHImprRC.Checked = false;
					CHRecVPC.Checked = true;
					CHRecPdfC.Checked = true;
				}
				if (Operators.CompareString(left2, "4", TextCompare: false) == 0)
				{
					CHImprRC.Checked = true;
					CHRecVPC.Checked = false;
					CHRecPdfC.Checked = false;
				}
				if (Operators.CompareString(left2, "5", TextCompare: false) == 0)
				{
					CHImprRC.Checked = true;
					CHRecVPC.Checked = false;
					CHRecPdfC.Checked = true;
				}
				if (Operators.CompareString(left2, "6", TextCompare: false) == 0)
				{
					CHImprRC.Checked = true;
					CHRecVPC.Checked = true;
					CHRecPdfC.Checked = false;
				}
				if (Operators.CompareString(left2, "7", TextCompare: false) == 0)
				{
					CHImprRC.Checked = true;
					CHRecVPC.Checked = true;
					CHRecPdfC.Checked = true;
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["selmultiple"])))
				{
					if (Conversions.ToInteger(oleDbDataReader["selmultiple"]) == 1)
					{
						CHSelM.Checked = true;
					}
					else
					{
						CHSelM.Checked = false;
					}
				}
				if (Conversions.ToInteger(oleDbDataReader["margen2"]) == 0)
				{
					CHSgte.Checked = true;
				}
				else
				{
					CHSgte.Checked = false;
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["ingunico"])))
				{
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 0)
					{
						CHSCon.Checked = false;
						CHSCit.Checked = false;
						CHSIng.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 1)
					{
						CHSCon.Checked = false;
						CHSCit.Checked = false;
						CHSIng.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 2)
					{
						CHSCon.Checked = false;
						CHSCit.Checked = true;
						CHSIng.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 3)
					{
						CHSCon.Checked = false;
						CHSCit.Checked = true;
						CHSIng.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 4)
					{
						CHSCon.Checked = true;
						CHSCit.Checked = false;
						CHSIng.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 5)
					{
						CHSCon.Checked = true;
						CHSCit.Checked = false;
						CHSIng.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 6)
					{
						CHSCon.Checked = true;
						CHSCit.Checked = true;
						CHSIng.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["ingunico"]) == 7)
					{
						CHSCon.Checked = true;
						CHSCit.Checked = true;
						CHSIng.Checked = true;
					}
				}
				if (Conversions.ToInteger(oleDbDataReader["recepcion"]) == 1)
				{
					CHRecep.Checked = true;
				}
				else
				{
					CHRecep.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["ingreso"]) == 1)
				{
					CHDia.Checked = true;
				}
				else
				{
					CHDia.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["ingreso"]) == 2)
				{
					CHPost.Checked = true;
				}
				else
				{
					CHPost.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["historico"]) == 0)
				{
					CHHR.Checked = false;
					RBHF.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["historico"]) == 1)
				{
					CHHR.Checked = false;
					RBHC.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["historico"]) == 2)
				{
					CHHR.Checked = true;
					RBHF.Checked = true;
				}
				if (Conversions.ToInteger(oleDbDataReader["historico"]) == 3)
				{
					CHHR.Checked = true;
					RBHC.Checked = true;
				}
				string str = oleDbDataReader["interaccion"].ToString();
				if (Operators.CompareString(Strings.Mid(str, 1, 1), "1", TextCompare: false) == 0)
				{
					CHC1.Checked = true;
				}
				else
				{
					CHC1.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 2, 1), "1", TextCompare: false) == 0)
				{
					CHC2.Checked = true;
				}
				else
				{
					CHC2.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 3, 1), "1", TextCompare: false) == 0)
				{
					CHC3.Checked = true;
				}
				else
				{
					CHC3.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 4, 1), "1", TextCompare: false) == 0)
				{
					CHC4.Checked = true;
				}
				else
				{
					CHC4.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
				{
					CHC5.Checked = true;
				}
				else
				{
					CHC5.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 10, 1), "1", TextCompare: false) == 0)
				{
					CHC10.Checked = true;
				}
				else
				{
					CHC10.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 11, 1), "1", TextCompare: false) == 0)
				{
					CHC11.Checked = true;
				}
				else
				{
					CHC11.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 12, 1), "1", TextCompare: false) == 0)
				{
					CHC12.Checked = true;
				}
				else
				{
					CHC12.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 14, 1), "1", TextCompare: false) == 0)
				{
					CHC14.Checked = true;
				}
				else
				{
					CHC14.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 20, 1), "1", TextCompare: false) == 0)
				{
					CHC20.Checked = true;
				}
				else
				{
					CHC20.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 21, 1), "1", TextCompare: false) == 0)
				{
					CHC21.Checked = true;
				}
				else
				{
					CHC21.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 22, 1), "1", TextCompare: false) == 0)
				{
					CHC22.Checked = true;
				}
				else
				{
					CHC22.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 23, 1), "1", TextCompare: false) == 0)
				{
					CHC23.Checked = true;
				}
				else
				{
					CHC23.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 24, 1), "1", TextCompare: false) == 0)
				{
					CHC24.Checked = true;
				}
				else
				{
					CHC24.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "1", TextCompare: false) == 0)
				{
					CHC25.Checked = true;
				}
				else
				{
					CHC25.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 26, 1), "1", TextCompare: false) == 0)
				{
					CHC26.Checked = true;
				}
				else
				{
					CHC26.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 27, 1), "1", TextCompare: false) == 0)
				{
					CHC27.Checked = true;
				}
				else
				{
					CHC27.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 29, 1), "1", TextCompare: false) == 0)
				{
					CHC29.Checked = true;
				}
				else
				{
					CHC29.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 30, 1), "1", TextCompare: false) == 0)
				{
					CHC30.Checked = true;
				}
				else
				{
					CHC30.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 31, 1), "1", TextCompare: false) == 0)
				{
					CHDual.Checked = true;
				}
				else
				{
					CHDual.Checked = false;
				}
				TBRutaME.Text = oleDbDataReader["externo"].ToString();
				if (Conversions.ToInteger(oleDbDataReader["margen3"]) == 0)
				{
					CHCRed.Checked = true;
					CHCWeb.Checked = false;
				}
				if (Conversions.ToInteger(oleDbDataReader["margen3"]) == 1)
				{
					CHCRed.Checked = false;
					CHCWeb.Checked = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Leer datos locales", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void LeerParametrizacionO(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				switch (Conversions.ToInteger(oleDbDataReader["predeterminado"]))
				{
				case 0:
					RB00.Checked = true;
					break;
				case 11:
					RB11.Checked = true;
					break;
				case 12:
					RB12.Checked = true;
					break;
				case 21:
					RB21.Checked = true;
					break;
				case 22:
					RB22.Checked = true;
					break;
				case 23:
					RB23.Checked = true;
					break;
				case 41:
					RB41.Checked = true;
					break;
				case 42:
					RB42.Checked = true;
					break;
				case 43:
					RB43.Checked = true;
					break;
				case 44:
					RB44.Checked = true;
					break;
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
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
					break;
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
				if (Conversions.ToInteger(oleDbDataReader["enter"]) == 1)
				{
					enter = true;
				}
				else
				{
					enter = false;
				}
				ipftp = oleDbDataReader["ipftp"].ToString();
				usuarioftp = oleDbDataReader["usuarioftp"].ToString();
				claveftp = oleDbDataReader["accesoftp"].ToString();
				if (Operators.CompareString(Strings.Left(claveftp, 4), "****", TextCompare: false) == 0)
				{
					StringType.MidStmtStr(ref claveftp, 1, 4, "eirl");
				}
			}
		}
	}

	public void LeerProcedencias()
	{
		CBElemento1.Items.Clear();
		CBElemento1.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBElemento1.Items.Add(oleDbDataReader["nombre"].ToString());
				}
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

	public void LeerFormatoEtiquetas()
	{
		checked
		{
			try
			{
				int num = Conversions.ToInteger(FormatoDe(TSSLEstacion.Text));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(num) + " ORDER BY elemento", oleDbConnection);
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
						int num2 = Conversions.ToInteger(oleDbDataReader["numero"]);
						int num3 = Conversions.ToInteger(oleDbDataReader["elemento"]);
						if (!((num2 > 0) | ((num2 == 0) & ((num3 == 0) | (num3 == 10) | (num3 == 20) | (num3 == 30) | (num3 == 40) | (num3 == 50) | (num3 == 60) | (num3 == 70) | (num3 == 80) | (num3 == 90) | (num3 == 100)))))
						{
							continue;
						}
						e_hab[num2] = (byte)Conversions.ToInteger(oleDbDataReader["habilitado"]);
						if (Conversions.ToInteger(oleDbDataReader["habilitado"]) != 1)
						{
							continue;
						}
						string text = oleDbDataReader["formato"].ToString();
						e_posX[num2] = oleDbDataReader["posicionx"].ToString();
						e_posY[num2] = oleDbDataReader["posiciony"].ToString();
						string left = oleDbDataReader["tipo"].ToString();
						if (Operators.CompareString(left, "T", TextCompare: false) == 0)
						{
							if (text.Length == 5)
							{
								e_rot[num2] = Strings.Mid(text, 1, 1);
								e_expX[num2] = Strings.Mid(text, 2, 1);
								e_expY[num2] = Strings.Mid(text, 3, 1);
								e_max[num2] = (byte)Conversions.ToInteger(Strings.Mid(text, 4, 2));
							}
							else
							{
								e_rot[num2] = "0";
								e_expX[num2] = "2";
								e_expY[num2] = "1";
								e_max[num2] = 20;
							}
						}
						if (Operators.CompareString(left, "C", TextCompare: false) != 0)
						{
							continue;
						}
						if (text.Length == 7)
						{
							e_expX[num2] = Strings.Mid(text, 1, 1);
							if (Operators.CompareString(Strings.Mid(text, 2, 1), "1", TextCompare: false) == 0)
							{
								e_rot[num2] = "B";
							}
							else
							{
								e_rot[num2] = "N";
							}
							e_expY[num2] = Strings.Format(Conversions.ToInteger(Strings.Mid(text, 3, 3)));
							e_max[num2] = (byte)Conversions.ToInteger(Strings.Mid(text, 6, 2));
						}
						else
						{
							e_expX[num2] = "2";
							e_rot[num2] = "B";
							e_expY[num2] = "80";
							e_max[num2] = 8;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al leer Formato de Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void LeerImpresoras()
	{
	}

	private void BuscarImpresoras()
	{
		DGVImpresoras.Rows.Clear();
		ListBox1.Items.Clear();
		PrintDocument printDocument = new PrintDocument();
		string printerName = printDocument.PrinterSettings.PrinterName;
		foreach (object installedPrinter in PrinterSettings.InstalledPrinters)
		{
			string text = Conversions.ToString(installedPrinter);
			string text2 = text.ToString();
			bool flag = Operators.CompareString(text2, printerName, TextCompare: false) == 0;
			string text3 = FuncionDe(TSSLEstacion.Text, text2);
			string text4 = PuertoDe(TSSLEstacion.Text, text2);
			DGVImpresoras.Rows.Add(text2, text3, flag, text4, text3);
		}
		foreach (string serialPortName in ((Computer)MyProject.Computer).Ports.SerialPortNames)
		{
			ListBox1.Items.Add(serialPortName);
		}
		if (ListBox1.Items.Count == 0)
		{
			ListBox1.Items.Add("(no hay)");
		}
	}

	private void FijarImpresora(string estacion, string tipo)
	{
		if (Operators.CompareString(tipo, "bonos", TextCompare: false) == 0)
		{
			Class4.Pausa(2);
		}
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM impresorasL WHERE estacion= '" + estacion + "' AND funcion= '" + tipo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("WScript.Network"));
					NewLateBinding.LateCall(objectValue, null, "SetDefaultPrinter", new object[1] { oleDbDataReader["nombre"].ToString() }, null, null, null, IgnoreReturn: true);
					objectValue = null;
				}
			}
			BuscarImpresoras();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void HabilitarBotonesE()
	{
		BModificarE.Visible = true;
		BCrearE.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
		BSeleccionarE.Visible = true;
	}

	private void HabilitarBotonesB()
	{
		BModificarB.Visible = true;
		BAceptarB.Visible = false;
		BCancelarB.Visible = false;
		BSeleccionarB.Visible = true;
	}

	private void HabilitarBotonesR()
	{
		BModificarR.Visible = true;
		BAceptarR.Visible = false;
		BCancelarR.Visible = false;
		BSeleccionarR.Visible = true;
	}

	private void HabilitarBotonesC()
	{
		BModificarC.Visible = true;
		BAceptarC.Visible = false;
		BCancelarC.Visible = false;
		BSeleccionarC.Visible = true;
	}

	private void HabilitarBotonesO()
	{
		BModificarO.Visible = true;
		BAceptarO.Visible = false;
		BCancelarO.Visible = false;
	}

	private void DesHabilitarBotonesE()
	{
		BModificarE.Visible = false;
		BCrearE.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
		BSeleccionarE.Visible = false;
	}

	private void DesHabilitarBotonesB()
	{
		BModificarB.Visible = false;
		BAceptarB.Visible = true;
		BCancelarB.Visible = true;
		BSeleccionarB.Visible = false;
	}

	private void DesHabilitarBotonesR()
	{
		BModificarR.Visible = false;
		BAceptarR.Visible = true;
		BCancelarR.Visible = true;
		BSeleccionarR.Visible = false;
	}

	private void DesHabilitarBotonesO()
	{
		BModificarO.Visible = false;
		BAceptarO.Visible = true;
		BCancelarO.Visible = true;
	}

	private void DesHabilitarBotonesC()
	{
		BModificarC.Visible = false;
		BAceptarC.Visible = true;
		BCancelarC.Visible = true;
		BSeleccionarC.Visible = false;
	}

	private void HabilitarTextosE()
	{
		if ((Operators.CompareString(TBNumero.Text, TSSLEstacion.Text, TextCompare: false) == 0) | nuevo)
		{
			TBNumero.Enabled = true;
		}
		if (nuevo)
		{
			TBNombre.Enabled = true;
		}
		CHServidor.Enabled = true;
		TBCliente.Enabled = true;
		TBDescripcion.Enabled = true;
		CBElemento1.Text = TBDedicado.Text;
		TBDedicado.Visible = false;
		CBElemento1.Visible = true;
		CBEstacionE.Enabled = false;
	}

	private void HabilitarTextosB()
	{
		GBInterfaz.Enabled = true;
		CBFormato.Enabled = true;
		TBAncho.ReadOnly = false;
		TBMargen1.ReadOnly = false;
		CBEstacionB.Enabled = false;
	}

	private void HabilitarTextosR()
	{
		RBSerial2.Enabled = true;
		RBParalelo2.Enabled = true;
		RBUsb2.Enabled = true;
		TBSerial2.ReadOnly = false;
		TBParalelo2.ReadOnly = false;
		TBUsb2.ReadOnly = false;
	}

	private void HabilitarTextosC()
	{
		GBComportamiento.Enabled = true;
		GBIngreso.Enabled = true;
		GBRutaME.Enabled = true;
		CBEstacionC.Enabled = false;
	}

	private void HabilitarTextosO()
	{
		GBPredet.Enabled = true;
	}

	private void InHabilitarTextosE()
	{
		TBNumero.Enabled = false;
		TBNombre.Enabled = false;
		CHServidor.Enabled = false;
		TBCliente.Enabled = false;
		TBDescripcion.Enabled = false;
		TBDedicado.Visible = true;
		CBElemento1.Visible = false;
		CBEstacionE.Enabled = true;
	}

	private void InHabilitarTextosB()
	{
		GBInterfaz.Enabled = false;
		CBFormato.Enabled = false;
		TBAncho.ReadOnly = true;
		TBMargen1.ReadOnly = true;
		CBEstacionB.Enabled = true;
	}

	private void InHabilitarTextosR()
	{
		RBSerial2.Enabled = false;
		RBParalelo2.Enabled = false;
		RBUsb2.Enabled = false;
		TBSerial2.ReadOnly = true;
		TBParalelo2.ReadOnly = true;
		TBUsb2.ReadOnly = true;
	}

	private void InHabilitarTextosC()
	{
		GBComportamiento.Enabled = false;
		GBIngreso.Enabled = false;
		GBRutaME.Enabled = false;
		CBEstacionC.Enabled = true;
	}

	private void InHabilitarTextosO()
	{
		GBPredet.Enabled = false;
	}

	private void LimpiarTextosE()
	{
		TBNumero.Text = "";
		TBNombre.Text = "";
		CHServidor.Checked = false;
		CHParcial.Checked = false;
		TBCliente.Text = "";
		TBDescripcion.Text = "";
		TBVersion.Text = "";
		TBSerie.Text = "";
		CBElemento1.Text = "";
	}

	public bool ServidorDefinido()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteEstacion(string estacion)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ExisteNumero(string serie, string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + estacion + "' AND serie<> '" + serie + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteImpresora(string estacion, string impresora)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM impresorasL WHERE nombre= '" + impresora + "' AND estacion= '" + estacion + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string ServidorRegistrado()
	{
		string result;
		try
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
					result = oleDbDataReader["servidor"].ToString();
				}
				else
				{
					result = "?";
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

	public string FormatoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT formato FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToInteger(oleDbDataReader["formato"]));
			}
			return Conversions.ToString(0);
		}
	}

	public string FuncionDe(string estacion, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT funcion FROM impresorasL WHERE estacion= '" + estacion + "' AND nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["funcion"].ToString();
			}
			return string.Empty;
		}
	}

	public string PuertoDe(string estacion, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT puerto FROM impresorasL WHERE estacion= '" + estacion + "' AND nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["puerto"].ToString();
			}
			return string.Empty;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//Discarded unreachable code: IL_0096, IL_00e2
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Shell.Application"));
		NewLateBinding.LateCall(objectValue, null, "ShellExecute", new object[5] { "c:\\nobel1.0\\etiquetas.txt", "", "", "print", 1 }, null, null, null, IgnoreReturn: true);
		objectValue = null;
	}

	private void ImprimirBoleta(object sender, PrintPageEventArgs e)
	{
		Font font = new Font("Code 128", 20f);
		Font font2 = new Font("Arial", 8f);
		e.Graphics.DrawString("20001001", font, Brushes.Black, 25f, 0f);
		e.Graphics.DrawString("*20001001*", font2, Brushes.Black, 30f, 30f);
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CreateFile([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName, int dwDesiredAccess, int dwShareMode, IntPtr lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile);

	public StreamWriter GetStreamWriter(string port)
	{
		StreamWriter result = default;
		if (0 == 0)
		{
			try
			{
				string lpFileName = "\\\\PC\\impresora";
				IntPtr handle = CreateFile(ref lpFileName, 1073741824, 0, IntPtr.Zero, 3, 0, IntPtr.Zero);
				FileStream stream = new FileStream(handle, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(stream);
				bool flag = true;
				result = streamWriter;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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
