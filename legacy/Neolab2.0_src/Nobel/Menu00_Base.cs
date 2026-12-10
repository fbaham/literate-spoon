using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;
using Nobel.cl.weblab.www.il;

namespace Nobel;

[DesignerGenerated]
public class Menu00_Base : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("MSPrincipal")]
	private MenuStrip _MSPrincipal;

	[AccessedThroughProperty("TSMIRutina")]
	private ToolStripMenuItem _TSMIRutina;

	[AccessedThroughProperty("TSMIFlujo")]
	private ToolStripMenuItem _TSMIFlujo;

	[AccessedThroughProperty("TSMIEstadistica")]
	private ToolStripMenuItem _TSMIEstadistica;

	[AccessedThroughProperty("TSMIParametrizacion")]
	private ToolStripMenuItem _TSMIParametrizacion;

	[AccessedThroughProperty("TSMIDefiniciones")]
	private ToolStripMenuItem _TSMIDefiniciones;

	[AccessedThroughProperty("TSMISesion")]
	private ToolStripMenuItem _TSMISesion;

	[AccessedThroughProperty("TSMIInicio")]
	private ToolStripMenuItem _TSMIInicio;

	[AccessedThroughProperty("TSMICierre")]
	private ToolStripMenuItem _TSMICierre;

	[AccessedThroughProperty("TSMISalida")]
	private ToolStripMenuItem _TSMISalida;

	[AccessedThroughProperty("GBSesion")]
	private GroupBox _GBSesion;

	[AccessedThroughProperty("TBAcceso")]
	private TextBox _TBAcceso;

	[AccessedThroughProperty("LAcceso")]
	private Label _LAcceso;

	[AccessedThroughProperty("LUsuario")]
	private Label _LUsuario;

	[AccessedThroughProperty("CBUsuario")]
	private ComboBox _CBUsuario;

	[AccessedThroughProperty("TSMIConexion")]
	private ToolStripMenuItem _TSMIConexion;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIAyuda")]
	private ToolStripMenuItem _TSMIAyuda;

	[AccessedThroughProperty("Panel")]
	private Panel _Panel;

	[AccessedThroughProperty("LAllsysnet")]
	private Label _LAllsysnet;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("LServidor")]
	private Label _LServidor;

	[AccessedThroughProperty("TSMISistema")]
	private ToolStripMenuItem _TSMISistema;

	[AccessedThroughProperty("TSMIFormatos")]
	private ToolStripMenuItem _TSMIFormatos;

	[AccessedThroughProperty("LPerfil")]
	private Label _LPerfil;

	[AccessedThroughProperty("TSMIBasicos")]
	private ToolStripMenuItem _TSMIBasicos;

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMICostos")]
	private ToolStripMenuItem _TSMICostos;

	[AccessedThroughProperty("GBLicencia")]
	private GroupBox _GBLicencia;

	[AccessedThroughProperty("LCliente")]
	private Label _LCliente;

	[AccessedThroughProperty("LUnidad")]
	private Label _LUnidad;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBCliente")]
	private TextBox _TBCliente;

	[AccessedThroughProperty("BRegistrar")]
	private Button _BRegistrar;

	[AccessedThroughProperty("GBBase")]
	private GroupBox _GBBase;

	[AccessedThroughProperty("BUtilizar")]
	private Button _BUtilizar;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("TBClave")]
	private TextBox _TBClave;

	[AccessedThroughProperty("TBUsuario")]
	private TextBox _TBUsuario;

	[AccessedThroughProperty("TBBase")]
	private TextBox _TBBase;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("CBTipo")]
	private ComboBox _CBTipo;

	[AccessedThroughProperty("TBUbicacion")]
	private TextBox _TBUbicacion;

	[AccessedThroughProperty("BIngresar")]
	private Button _BIngresar;

	[AccessedThroughProperty("CHServidor")]
	private CheckBox _CHServidor;

	[AccessedThroughProperty("TBNumero")]
	private TextBox _TBNumero;

	[AccessedThroughProperty("TBDescripcion")]
	private TextBox _TBDescripcion;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("BDefinir")]
	private Button _BDefinir;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("GBEstacion")]
	private GroupBox _GBEstacion;

	[AccessedThroughProperty("GBUsuario")]
	private GroupBox _GBUsuario;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("TBClaveAdm")]
	private TextBox _TBClaveAdm;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBAdmin")]
	private TextBox _TBAdmin;

	[AccessedThroughProperty("PanelInst")]
	private Panel _PanelInst;

	[AccessedThroughProperty("CHBNetFr")]
	private CheckBox _CHBNetFr;

	[AccessedThroughProperty("LEstadoInst")]
	private Label _LEstadoInst;

	[AccessedThroughProperty("CHBEstacion")]
	private CheckBox _CHBEstacion;

	[AccessedThroughProperty("CHBBase")]
	private CheckBox _CHBBase;

	[AccessedThroughProperty("CHBAplicacion")]
	private CheckBox _CHBAplicacion;

	[AccessedThroughProperty("CHBAdmin")]
	private CheckBox _CHBAdmin;

	[AccessedThroughProperty("CHBRegistro")]
	private CheckBox _CHBRegistro;

	[AccessedThroughProperty("BRuta")]
	private Button _BRuta;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBInstancia")]
	private ComboBox _CBInstancia;

	[AccessedThroughProperty("TBConfirmacion")]
	private TextBox _TBConfirmacion;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("BContinuar")]
	private Button _BContinuar;

	[AccessedThroughProperty("TSMITransferencias")]
	private ToolStripMenuItem _TSMITransferencias;

	[AccessedThroughProperty("TSMIRespaldos")]
	private ToolStripMenuItem _TSMIRespaldos;

	[AccessedThroughProperty("TSMIGeneral")]
	private ToolStripMenuItem _TSMIGeneral;

	[AccessedThroughProperty("TSMIValorizada")]
	private ToolStripMenuItem _TSMIValorizada;

	[AccessedThroughProperty("TSMIPre")]
	private ToolStripMenuItem _TSMIPre;

	[AccessedThroughProperty("TSMICertificados")]
	private ToolStripMenuItem _TSMICertificados;

	[AccessedThroughProperty("TSMICotizaciones")]
	private ToolStripMenuItem _TSMICotizaciones;

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMICalidad")]
	private ToolStripMenuItem _TSMICalidad;

	[AccessedThroughProperty("BRayen")]
	private Button _BRayen;

	[AccessedThroughProperty("TSMIFormatosInf")]
	private ToolStripMenuItem _TSMIFormatosInf;

	[AccessedThroughProperty("TSMIPlanillas")]
	private ToolStripMenuItem _TSMIPlanillas;

	[AccessedThroughProperty("TSMIRecibos")]
	private ToolStripMenuItem _TSMIRecibos;

	[AccessedThroughProperty("TSMIEtiquetas")]
	private ToolStripMenuItem _TSMIEtiquetas;

	[AccessedThroughProperty("TSMIToma")]
	private ToolStripMenuItem _TSMIToma;

	[AccessedThroughProperty("TSMIRecepcion")]
	private ToolStripMenuItem _TSMIRecepcion;

	[AccessedThroughProperty("TSMIAtencion")]
	private ToolStripMenuItem _TSMIAtencion;

	[AccessedThroughProperty("TSMIGlobal")]
	private ToolStripMenuItem _TSMIGlobal;

	[AccessedThroughProperty("TSMILocal")]
	private ToolStripMenuItem _TSMILocal;

	[AccessedThroughProperty("LEstado")]
	private Label _LEstado;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("LAtencion")]
	private Label _LAtencion;

	[AccessedThroughProperty("LWeb0")]
	private Label _LWeb0;

	[AccessedThroughProperty("LWeb")]
	private Label _LWeb;

	[AccessedThroughProperty("LId")]
	private Label _LId;

	[AccessedThroughProperty("BTemp")]
	private Button _BTemp;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("TSMIProcedimientos")]
	private ToolStripMenuItem _TSMIProcedimientos;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("PBLogo")]
	private PictureBox _PBLogo;

	[AccessedThroughProperty("LIp")]
	private Label _LIp;

	[AccessedThroughProperty("LSubD")]
	private Label _LSubD;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("CHSatelite")]
	private CheckBox _CHSatelite;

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

	[AccessedThroughProperty("LVersion")]
	private Label _LVersion;

	[AccessedThroughProperty("LUsFtp")]
	private Label _LUsFtp;

	[AccessedThroughProperty("LAcFtp")]
	private Label _LAcFtp;

	[AccessedThroughProperty("TSMIReparacion")]
	private ToolStripMenuItem _TSMIReparacion;

	[AccessedThroughProperty("LExtension")]
	private Label _LExtension;

	[AccessedThroughProperty("PMenuP")]
	private Panel _PMenuP;

	[AccessedThroughProperty("BInicioSesion")]
	private Button _BInicioSesion;

	[AccessedThroughProperty("BEstadisticaE")]
	private Button _BEstadisticaE;

	[AccessedThroughProperty("BEstadisticaG")]
	private Button _BEstadisticaG;

	[AccessedThroughProperty("BIntercambios")]
	private Button _BIntercambios;

	[AccessedThroughProperty("BRespaldos")]
	private Button _BRespaldos;

	[AccessedThroughProperty("BTransferencias")]
	private Button _BTransferencias;

	[AccessedThroughProperty("BRutinaAtencion")]
	private Button _BRutinaAtencion;

	[AccessedThroughProperty("BRecepcionM")]
	private Button _BRecepcionM;

	[AccessedThroughProperty("BTomaM")]
	private Button _BTomaM;

	[AccessedThroughProperty("BSalida")]
	private Button _BSalida;

	[AccessedThroughProperty("BCierreSesion")]
	private Button _BCierreSesion;

	[AccessedThroughProperty("BControlCalidad")]
	private Button _BControlCalidad;

	[AccessedThroughProperty("BEstadisticaV")]
	private Button _BEstadisticaV;

	[AccessedThroughProperty("BDefinicionesE")]
	private Button _BDefinicionesE;

	[AccessedThroughProperty("BDefinicionesC")]
	private Button _BDefinicionesC;

	[AccessedThroughProperty("BDefinicionesA")]
	private Button _BDefinicionesA;

	[AccessedThroughProperty("BDefinicionesB")]
	private Button _BDefinicionesB;

	[AccessedThroughProperty("BFormatoL")]
	private Button _BFormatoL;

	[AccessedThroughProperty("BFormatoE")]
	private Button _BFormatoE;

	[AccessedThroughProperty("BFormatoP")]
	private Button _BFormatoP;

	[AccessedThroughProperty("BFormatoI")]
	private Button _BFormatoI;

	[AccessedThroughProperty("BConfiguracionL")]
	private Button _BConfiguracionL;

	[AccessedThroughProperty("BConfiguracionG")]
	private Button _BConfiguracionG;

	[AccessedThroughProperty("BValorizacionP")]
	private Button _BValorizacionP;

	[AccessedThroughProperty("BDefinicionesP")]
	private Button _BDefinicionesP;

	[AccessedThroughProperty("BMonitorC")]
	private Button _BMonitorC;

	[AccessedThroughProperty("BRegistroC")]
	private Button _BRegistroC;

	[AccessedThroughProperty("BConfiguracionA")]
	private Button _BConfiguracionA;

	[AccessedThroughProperty("BPacientes")]
	private Button _BPacientes;

	[AccessedThroughProperty("BUsuarios")]
	private Button _BUsuarios;

	[AccessedThroughProperty("LSistema")]
	private Label _LSistema;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("PNombre")]
	private Panel _PNombre;

	[AccessedThroughProperty("BActualizaciones")]
	private Button _BActualizaciones;

	[AccessedThroughProperty("BCitaciones")]
	private Button _BCitaciones;

	[AccessedThroughProperty("BCotizaciones")]
	private Button _BCotizaciones;

	[AccessedThroughProperty("BAyuda")]
	private Button _BAyuda;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("BDefinicionesS")]
	private Button _BDefinicionesS;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("BFormatoR")]
	private Button _BFormatoR;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("TSMIDefinicionesN")]
	private ToolStripMenuItem _TSMIDefinicionesN;

	[AccessedThroughProperty("TSMIPeriodoActualN")]
	private ToolStripMenuItem _TSMIPeriodoActualN;

	[AccessedThroughProperty("TSMIPeriodoAnteriorN")]
	private ToolStripMenuItem _TSMIPeriodoAnteriorN;

	[AccessedThroughProperty("TSMIActualizacion")]
	private ToolStripMenuItem _TSMIActualizacion;

	[AccessedThroughProperty("TSMIPartesE")]
	private ToolStripMenuItem _TSMIPartesE;

	[AccessedThroughProperty("TSMIPartesO")]
	private ToolStripMenuItem _TSMIPartesO;

	[AccessedThroughProperty("TSMIPartesP")]
	private ToolStripMenuItem _TSMIPartesP;

	[AccessedThroughProperty("TSMICitacion")]
	private ToolStripMenuItem _TSMICitacion;

	[AccessedThroughProperty("TSMIDuplicados")]
	private ToolStripMenuItem _TSMIDuplicados;

	[AccessedThroughProperty("CHDebug")]
	private CheckBox _CHDebug;

	[AccessedThroughProperty("TBU")]
	private TextBox _TBU;

	[AccessedThroughProperty("TBC")]
	private TextBox _TBC;

	[AccessedThroughProperty("LVersionNeo")]
	private Label _LVersionNeo;

	[AccessedThroughProperty("BSoporte")]
	private Button _BSoporte;

	[AccessedThroughProperty("TSMISoporte")]
	private ToolStripMenuItem _TSMISoporte;

	[AccessedThroughProperty("TSMIPartes")]
	private ToolStripMenuItem _TSMIPartes;

	[AccessedThroughProperty("LTipo")]
	private Label _LTipo;

	[AccessedThroughProperty("BEstaciones")]
	private Button _BEstaciones;

	[AccessedThroughProperty("TSMIPrestaciones")]
	private ToolStripMenuItem _TSMIPrestaciones;

	[AccessedThroughProperty("TSMIPrestacionesDef")]
	private ToolStripMenuItem _TSMIPrestacionesDef;

	[AccessedThroughProperty("TSMIPrestacionesVal")]
	private ToolStripMenuItem _TSMIPrestacionesVal;

	[AccessedThroughProperty("TSMSPrestacionesDef")]
	private ToolStripMenuItem _TSMSPrestacionesDef;

	[AccessedThroughProperty("TSMSPrestacionesVal")]
	private ToolStripMenuItem _TSMSPrestacionesVal;

	[AccessedThroughProperty("TBClaveAct")]
	private TextBox _TBClaveAct;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("LSesion")]
	private Label _LSesion;

	[AccessedThroughProperty("BAuditoria")]
	private Button _BAuditoria;

	[AccessedThroughProperty("TSMIRegistroS")]
	private ToolStripMenuItem _TSMIRegistroS;

	[AccessedThroughProperty("LAlcance")]
	private Label _LAlcance;

	[AccessedThroughProperty("LExt")]
	private Label _LExt;

	private string version;

	private Class1 oClass;

	private string servidorweb0;

	private string servidorweb;

	private string servidorlab;

	private string licencia;

	private string registro;

	private string estacion;

	private string admin;

	private string ruta;

	private string archivo;

	private string archivoa;

	private string archivow;

	private string archivo2;

	private string archivon;

	private bool maestra;

	private bool demo;

	private int veces;

	private string[] elemento;

	private string[] instancia;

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
			if (_TSMIInicio != null)
			{
				_TSMIInicio.Click -= TSMIInicio_Click;
			}
			_TSMIInicio = value;
			if (_TSMIInicio != null)
			{
				_TSMIInicio.Click += TSMIInicio_Click;
			}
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

	internal virtual GroupBox GBSesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSesion = value;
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
				_TBAcceso.TextChanged -= TBAcceso_TextChanged;
				_TBAcceso.GotFocus -= TBAcceso_GotFocus;
			}
			_TBAcceso = value;
			if (_TBAcceso != null)
			{
				_TBAcceso.KeyPress += TBAcceso_KeyPress;
				_TBAcceso.TextChanged += TBAcceso_TextChanged;
				_TBAcceso.GotFocus += TBAcceso_GotFocus;
			}
		}
	}

	internal virtual Label LAcceso
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAcceso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAcceso = value;
		}
	}

	internal virtual Label LUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUsuario = value;
		}
	}

	internal virtual ComboBox CBUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBUsuario != null)
			{
				_CBUsuario.KeyPress -= CBUsuario_KeyPress;
			}
			_CBUsuario = value;
			if (_CBUsuario != null)
			{
				_CBUsuario.KeyPress += CBUsuario_KeyPress;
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

	internal virtual Panel Panel
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel = value;
		}
	}

	internal virtual Label LAllsysnet
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAllsysnet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LAllsysnet != null)
			{
				_LAllsysnet.Click -= Label2_Click;
			}
			_LAllsysnet = value;
			if (_LAllsysnet != null)
			{
				_LAllsysnet.Click += Label2_Click;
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

	internal virtual Label LServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _LServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LServidor = value;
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

	internal virtual Label LPerfil
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPerfil;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPerfil = value;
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

	internal virtual GroupBox GBLicencia
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBLicencia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBLicencia = value;
		}
	}

	internal virtual Label LCliente
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCliente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LCliente != null)
			{
				_LCliente.Click -= LCliente_Click;
			}
			_LCliente = value;
			if (_LCliente != null)
			{
				_LCliente.Click += LCliente_Click;
			}
		}
	}

	internal virtual Label LUnidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUnidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUnidad = value;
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

	internal virtual Button BRegistrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRegistrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRegistrar != null)
			{
				_BRegistrar.Click -= BRegistrar_Click;
			}
			_BRegistrar = value;
			if (_BRegistrar != null)
			{
				_BRegistrar.Click += BRegistrar_Click;
			}
		}
	}

	internal virtual GroupBox GBBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBBase = value;
		}
	}

	internal virtual Button BUtilizar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BUtilizar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BUtilizar != null)
			{
				_BUtilizar.Click -= BUtilizar_Click;
			}
			_BUtilizar = value;
			if (_BUtilizar != null)
			{
				_BUtilizar.Click += BUtilizar_Click;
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
			_TBClave = value;
		}
	}

	internal virtual TextBox TBUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuario = value;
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

	internal virtual Button BIngresar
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
			if (_TBNumero != null)
			{
				_TBNumero.KeyPress -= TBNumero_KeyPress;
			}
			_TBNumero = value;
			if (_TBNumero != null)
			{
				_TBNumero.KeyPress += TBNumero_KeyPress;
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

	internal virtual Button BDefinir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinir != null)
			{
				_BDefinir.Click -= BDefinir_Click;
			}
			_BDefinir = value;
			if (_BDefinir != null)
			{
				_BDefinir.Click += BDefinir_Click;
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

	internal virtual GroupBox GBEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBEstacion = value;
		}
	}

	internal virtual GroupBox GBUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBUsuario = value;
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

	internal virtual TextBox TBClaveAdm
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClaveAdm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClaveAdm = value;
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

	internal virtual TextBox TBAdmin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAdmin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAdmin = value;
		}
	}

	internal virtual Panel PanelInst
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelInst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelInst = value;
		}
	}

	internal virtual CheckBox CHBNetFr
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBNetFr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBNetFr = value;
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

	internal virtual CheckBox CHBEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBEstacion = value;
		}
	}

	internal virtual CheckBox CHBBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBBase = value;
		}
	}

	internal virtual CheckBox CHBAplicacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBAplicacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBAplicacion = value;
		}
	}

	internal virtual CheckBox CHBAdmin
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBAdmin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBAdmin = value;
		}
	}

	internal virtual CheckBox CHBRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBRegistro = value;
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

	internal virtual TextBox TBConfirmacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBConfirmacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBConfirmacion = value;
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

	internal virtual Button BContinuar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BContinuar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BContinuar != null)
			{
				_BContinuar.Click -= BContinuar_Click;
			}
			_BContinuar = value;
			if (_BContinuar != null)
			{
				_BContinuar.Click += BContinuar_Click;
			}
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

	internal virtual ToolStripMenuItem TSMICertificados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICertificados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMICertificados = value;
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

	internal virtual Button BRayen
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRayen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRayen != null)
			{
				_BRayen.Click -= Button1_Click;
			}
			_BRayen = value;
			if (_BRayen != null)
			{
				_BRayen.Click += Button1_Click;
			}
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

	internal virtual Label LAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAtencion = value;
		}
	}

	internal virtual Label LWeb0
	{
		[DebuggerNonUserCode]
		get
		{
			return _LWeb0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LWeb0 = value;
		}
	}

	internal virtual Label LWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _LWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LWeb = value;
		}
	}

	internal virtual Label LId
	{
		[DebuggerNonUserCode]
		get
		{
			return _LId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LId = value;
		}
	}

	internal virtual Button BTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTemp != null)
			{
				_BTemp.Click -= BTemp_Click;
			}
			_BTemp = value;
			if (_BTemp != null)
			{
				_BTemp.Click += BTemp_Click;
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

	internal virtual ToolStripMenuItem TSMIProcedimientos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIProcedimientos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIProcedimientos = value;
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
			_TSMIRefresco = value;
		}
	}

	internal virtual PictureBox PBLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBLogo = value;
		}
	}

	internal virtual Label LIp
	{
		[DebuggerNonUserCode]
		get
		{
			return _LIp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LIp = value;
		}
	}

	internal virtual Label LSubD
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSubD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSubD = value;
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

	internal virtual CheckBox CHSatelite
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSatelite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSatelite = value;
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

	internal virtual Label LVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LVersion = value;
		}
	}

	internal virtual Label LUsFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUsFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUsFtp = value;
		}
	}

	internal virtual Label LAcFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAcFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAcFtp = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIReparacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIReparacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIReparacion = value;
		}
	}

	internal virtual Label LExtension
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExtension;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExtension = value;
		}
	}

	internal virtual Panel PMenuP
	{
		[DebuggerNonUserCode]
		get
		{
			return _PMenuP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PMenuP = value;
		}
	}

	internal virtual Button BInicioSesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _BInicioSesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BInicioSesion != null)
			{
				_BInicioSesion.Click -= BInicioSesion_Click;
			}
			_BInicioSesion = value;
			if (_BInicioSesion != null)
			{
				_BInicioSesion.Click += BInicioSesion_Click;
			}
		}
	}

	internal virtual Button BEstadisticaE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEstadisticaE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEstadisticaE != null)
			{
				_BEstadisticaE.Click -= BEstadisticaE_Click;
			}
			_BEstadisticaE = value;
			if (_BEstadisticaE != null)
			{
				_BEstadisticaE.Click += BEstadisticaE_Click;
			}
		}
	}

	internal virtual Button BEstadisticaG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEstadisticaG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEstadisticaG != null)
			{
				_BEstadisticaG.Click -= BEstadisticaG_Click;
			}
			_BEstadisticaG = value;
			if (_BEstadisticaG != null)
			{
				_BEstadisticaG.Click += BEstadisticaG_Click;
			}
		}
	}

	internal virtual Button BIntercambios
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIntercambios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIntercambios != null)
			{
				_BIntercambios.Click -= BIntercambios_Click;
			}
			_BIntercambios = value;
			if (_BIntercambios != null)
			{
				_BIntercambios.Click += BIntercambios_Click;
			}
		}
	}

	internal virtual Button BRespaldos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRespaldos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRespaldos != null)
			{
				_BRespaldos.Click -= BRespaldos_Click;
			}
			_BRespaldos = value;
			if (_BRespaldos != null)
			{
				_BRespaldos.Click += BRespaldos_Click;
			}
		}
	}

	internal virtual Button BTransferencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTransferencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTransferencias != null)
			{
				_BTransferencias.Click -= BTransferencias_Click;
			}
			_BTransferencias = value;
			if (_BTransferencias != null)
			{
				_BTransferencias.Click += BTransferencias_Click;
			}
		}
	}

	internal virtual Button BRutinaAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutinaAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutinaAtencion != null)
			{
				_BRutinaAtencion.Click -= BRutinaAtencion_Click;
			}
			_BRutinaAtencion = value;
			if (_BRutinaAtencion != null)
			{
				_BRutinaAtencion.Click += BRutinaAtencion_Click;
			}
		}
	}

	internal virtual Button BRecepcionM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecepcionM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecepcionM != null)
			{
				_BRecepcionM.Click -= BRecepcionM_Click;
			}
			_BRecepcionM = value;
			if (_BRecepcionM != null)
			{
				_BRecepcionM.Click += BRecepcionM_Click;
			}
		}
	}

	internal virtual Button BTomaM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTomaM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTomaM != null)
			{
				_BTomaM.Click -= BTomaM_Click;
			}
			_BTomaM = value;
			if (_BTomaM != null)
			{
				_BTomaM.Click += BTomaM_Click;
			}
		}
	}

	internal virtual Button BSalida
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSalida;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSalida != null)
			{
				_BSalida.Click -= BSalida_Click;
			}
			_BSalida = value;
			if (_BSalida != null)
			{
				_BSalida.Click += BSalida_Click;
			}
		}
	}

	internal virtual Button BCierreSesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCierreSesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCierreSesion != null)
			{
				_BCierreSesion.Click -= BCierreSesion_Click;
			}
			_BCierreSesion = value;
			if (_BCierreSesion != null)
			{
				_BCierreSesion.Click += BCierreSesion_Click;
			}
		}
	}

	internal virtual Button BControlCalidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _BControlCalidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BControlCalidad != null)
			{
				_BControlCalidad.Click -= BControlCalidad_Click;
			}
			_BControlCalidad = value;
			if (_BControlCalidad != null)
			{
				_BControlCalidad.Click += BControlCalidad_Click;
			}
		}
	}

	internal virtual Button BEstadisticaV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEstadisticaV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEstadisticaV != null)
			{
				_BEstadisticaV.Click -= BEstadisticaV_Click;
			}
			_BEstadisticaV = value;
			if (_BEstadisticaV != null)
			{
				_BEstadisticaV.Click += BEstadisticaV_Click;
			}
		}
	}

	internal virtual Button BDefinicionesE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesE != null)
			{
				_BDefinicionesE.Click -= BDefinicionesE_Click;
			}
			_BDefinicionesE = value;
			if (_BDefinicionesE != null)
			{
				_BDefinicionesE.Click += BDefinicionesE_Click;
			}
		}
	}

	internal virtual Button BDefinicionesC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesC != null)
			{
				_BDefinicionesC.Click -= BDefinicionesC_Click;
			}
			_BDefinicionesC = value;
			if (_BDefinicionesC != null)
			{
				_BDefinicionesC.Click += BDefinicionesC_Click;
			}
		}
	}

	internal virtual Button BDefinicionesA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesA != null)
			{
				_BDefinicionesA.Click -= BDefinicionesA_Click;
			}
			_BDefinicionesA = value;
			if (_BDefinicionesA != null)
			{
				_BDefinicionesA.Click += BDefinicionesA_Click;
			}
		}
	}

	internal virtual Button BDefinicionesB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesB != null)
			{
				_BDefinicionesB.Click -= BDefinicionesB_Click;
			}
			_BDefinicionesB = value;
			if (_BDefinicionesB != null)
			{
				_BDefinicionesB.Click += BDefinicionesB_Click;
			}
		}
	}

	internal virtual Button BFormatoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFormatoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFormatoL != null)
			{
				_BFormatoL.Click -= BFormatoL_Click;
			}
			_BFormatoL = value;
			if (_BFormatoL != null)
			{
				_BFormatoL.Click += BFormatoL_Click;
			}
		}
	}

	internal virtual Button BFormatoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFormatoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFormatoE != null)
			{
				_BFormatoE.Click -= BFormatoE_Click;
			}
			_BFormatoE = value;
			if (_BFormatoE != null)
			{
				_BFormatoE.Click += BFormatoE_Click;
			}
		}
	}

	internal virtual Button BFormatoP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFormatoP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFormatoP != null)
			{
				_BFormatoP.Click -= BFormatoP_Click;
			}
			_BFormatoP = value;
			if (_BFormatoP != null)
			{
				_BFormatoP.Click += BFormatoP_Click;
			}
		}
	}

	internal virtual Button BFormatoI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFormatoI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFormatoI != null)
			{
				_BFormatoI.Click -= BFormatoI_Click;
			}
			_BFormatoI = value;
			if (_BFormatoI != null)
			{
				_BFormatoI.Click += BFormatoI_Click;
			}
		}
	}

	internal virtual Button BConfiguracionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfiguracionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfiguracionL != null)
			{
				_BConfiguracionL.Click -= BConfiguracionL_Click;
			}
			_BConfiguracionL = value;
			if (_BConfiguracionL != null)
			{
				_BConfiguracionL.Click += BConfiguracionL_Click;
			}
		}
	}

	internal virtual Button BConfiguracionG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfiguracionG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfiguracionG != null)
			{
				_BConfiguracionG.Click -= BConfiguracionG_Click;
			}
			_BConfiguracionG = value;
			if (_BConfiguracionG != null)
			{
				_BConfiguracionG.Click += BConfiguracionG_Click;
			}
		}
	}

	internal virtual Button BValorizacionP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BValorizacionP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BValorizacionP != null)
			{
				_BValorizacionP.Click -= BValorizacionP_Click;
			}
			_BValorizacionP = value;
			if (_BValorizacionP != null)
			{
				_BValorizacionP.Click += BValorizacionP_Click;
			}
		}
	}

	internal virtual Button BDefinicionesP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesP != null)
			{
				_BDefinicionesP.Click -= BDefinicionesP_Click;
			}
			_BDefinicionesP = value;
			if (_BDefinicionesP != null)
			{
				_BDefinicionesP.Click += BDefinicionesP_Click;
			}
		}
	}

	internal virtual Button BMonitorC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMonitorC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMonitorC != null)
			{
				_BMonitorC.Click -= BMonitorC_Click;
			}
			_BMonitorC = value;
			if (_BMonitorC != null)
			{
				_BMonitorC.Click += BMonitorC_Click;
			}
		}
	}

	internal virtual Button BRegistroC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRegistroC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRegistroC != null)
			{
				_BRegistroC.Click -= BRegistroC_Click;
			}
			_BRegistroC = value;
			if (_BRegistroC != null)
			{
				_BRegistroC.Click += BRegistroC_Click;
			}
		}
	}

	internal virtual Button BConfiguracionA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfiguracionA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfiguracionA != null)
			{
				_BConfiguracionA.Click -= BConfiguracionA_Click;
			}
			_BConfiguracionA = value;
			if (_BConfiguracionA != null)
			{
				_BConfiguracionA.Click += BConfiguracionA_Click;
			}
		}
	}

	internal virtual Button BPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPacientes != null)
			{
				_BPacientes.Click -= BPacientes_Click;
			}
			_BPacientes = value;
			if (_BPacientes != null)
			{
				_BPacientes.Click += BPacientes_Click;
			}
		}
	}

	internal virtual Button BUsuarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _BUsuarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BUsuarios != null)
			{
				_BUsuarios.Click -= BUsuarios_Click;
			}
			_BUsuarios = value;
			if (_BUsuarios != null)
			{
				_BUsuarios.Click += BUsuarios_Click;
			}
		}
	}

	internal virtual Label LSistema
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSistema;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSistema = value;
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

	internal virtual Panel PNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _PNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PNombre = value;
		}
	}

	internal virtual Button BActualizaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _BActualizaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BActualizaciones != null)
			{
				_BActualizaciones.Click -= BActualizaciones_Click;
			}
			_BActualizaciones = value;
			if (_BActualizaciones != null)
			{
				_BActualizaciones.Click += BActualizaciones_Click;
			}
		}
	}

	internal virtual Button BCitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCitaciones != null)
			{
				_BCitaciones.Click -= BCitaciones_Click;
			}
			_BCitaciones = value;
			if (_BCitaciones != null)
			{
				_BCitaciones.Click += BCitaciones_Click;
			}
		}
	}

	internal virtual Button BCotizaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCotizaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCotizaciones != null)
			{
				_BCotizaciones.Click -= BCotizaciones_Click;
			}
			_BCotizaciones = value;
			if (_BCotizaciones != null)
			{
				_BCotizaciones.Click += BCotizaciones_Click;
			}
		}
	}

	internal virtual Button BAyuda
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAyuda;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAyuda != null)
			{
				_BAyuda.Click -= BAyuda_Click;
			}
			_BAyuda = value;
			if (_BAyuda != null)
			{
				_BAyuda.Click += BAyuda_Click;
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

	internal virtual Button BDefinicionesS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDefinicionesS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDefinicionesS != null)
			{
				_BDefinicionesS.Click -= BDefinicionesS_Click;
			}
			_BDefinicionesS = value;
			if (_BDefinicionesS != null)
			{
				_BDefinicionesS.Click += BDefinicionesS_Click;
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
				_TSMIComplementarios.Click -= TSMComplementarios_Click;
			}
			_TSMIComplementarios = value;
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click += TSMComplementarios_Click;
			}
		}
	}

	internal virtual Button BFormatoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFormatoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFormatoR != null)
			{
				_BFormatoR.Click -= BFormatoR_Click;
			}
			_BFormatoR = value;
			if (_BFormatoR != null)
			{
				_BFormatoR.Click += BFormatoR_Click;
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

	internal virtual ToolStripMenuItem TSMIDefinicionesN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIDefinicionesN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIDefinicionesN != null)
			{
				_TSMIDefinicionesN.Click -= TSMIDefinicionesN_Click;
			}
			_TSMIDefinicionesN = value;
			if (_TSMIDefinicionesN != null)
			{
				_TSMIDefinicionesN.Click += TSMIDefinicionesN_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPeriodoActualN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPeriodoActualN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPeriodoActualN != null)
			{
				_TSMIPeriodoActualN.Click -= TSMIPeriodoActualN_Click;
			}
			_TSMIPeriodoActualN = value;
			if (_TSMIPeriodoActualN != null)
			{
				_TSMIPeriodoActualN.Click += TSMIPeriodoActualN_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPeriodoAnteriorN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPeriodoAnteriorN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPeriodoAnteriorN != null)
			{
				_TSMIPeriodoAnteriorN.Click -= TSMIPeriodoAnteriorN_Click;
			}
			_TSMIPeriodoAnteriorN = value;
			if (_TSMIPeriodoAnteriorN != null)
			{
				_TSMIPeriodoAnteriorN.Click += TSMIPeriodoAnteriorN_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIActualizacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIActualizacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIActualizacion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPartesE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPartesE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPartesE != null)
			{
				_TSMIPartesE.Click -= TSMIParte1_Click;
			}
			_TSMIPartesE = value;
			if (_TSMIPartesE != null)
			{
				_TSMIPartesE.Click += TSMIParte1_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPartesO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPartesO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPartesO != null)
			{
				_TSMIPartesO.Click -= TSMIParte2_Click;
			}
			_TSMIPartesO = value;
			if (_TSMIPartesO != null)
			{
				_TSMIPartesO.Click += TSMIParte2_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPartesP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPartesP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPartesP != null)
			{
				_TSMIPartesP.Click -= TSMIParte3_Click;
			}
			_TSMIPartesP = value;
			if (_TSMIPartesP != null)
			{
				_TSMIPartesP.Click += TSMIParte3_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICitacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICitacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICitacion != null)
			{
				_TSMICitacion.Click -= TSMICitacion_Click;
			}
			_TSMICitacion = value;
			if (_TSMICitacion != null)
			{
				_TSMICitacion.Click += TSMICitacion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIDuplicados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIDuplicados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIDuplicados != null)
			{
				_TSMIDuplicados.Click -= TSMIDuplicados_Click;
			}
			_TSMIDuplicados = value;
			if (_TSMIDuplicados != null)
			{
				_TSMIDuplicados.Click += TSMIDuplicados_Click;
			}
		}
	}

	internal virtual CheckBox CHDebug
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDebug;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDebug = value;
		}
	}

	internal virtual TextBox TBU
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBU = value;
		}
	}

	internal virtual TextBox TBC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBC = value;
		}
	}

	internal virtual Label LVersionNeo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LVersionNeo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LVersionNeo = value;
		}
	}

	internal virtual Button BSoporte
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSoporte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSoporte != null)
			{
				_BSoporte.Click -= BSoporte_Click;
			}
			_BSoporte = value;
			if (_BSoporte != null)
			{
				_BSoporte.Click += BSoporte_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMISoporte
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISoporte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMISoporte != null)
			{
				_TSMISoporte.Click -= TSMISoporte_Click;
			}
			_TSMISoporte = value;
			if (_TSMISoporte != null)
			{
				_TSMISoporte.Click += TSMISoporte_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPartes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPartes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPartes != null)
			{
				_TSMIPartes.Click -= TSMIPartes_Click;
			}
			_TSMIPartes = value;
			if (_TSMIPartes != null)
			{
				_TSMIPartes.Click += TSMIPartes_Click;
			}
		}
	}

	internal virtual Label LTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTipo = value;
		}
	}

	internal virtual Button BEstaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEstaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEstaciones != null)
			{
				_BEstaciones.Click -= BEstaciones_Click;
			}
			_BEstaciones = value;
			if (_BEstaciones != null)
			{
				_BEstaciones.Click += BEstaciones_Click;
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
			_TSMIPrestacionesDef = value;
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
			_TSMIPrestacionesVal = value;
		}
	}

	internal virtual ToolStripMenuItem TSMSPrestacionesDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMSPrestacionesDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMSPrestacionesDef != null)
			{
				_TSMSPrestacionesDef.Click -= TSMIPrestacionesDef_Click;
			}
			_TSMSPrestacionesDef = value;
			if (_TSMSPrestacionesDef != null)
			{
				_TSMSPrestacionesDef.Click += TSMIPrestacionesDef_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMSPrestacionesVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMSPrestacionesVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMSPrestacionesVal != null)
			{
				_TSMSPrestacionesVal.Click -= TSMIPrestacionesVal_Click;
			}
			_TSMSPrestacionesVal = value;
			if (_TSMSPrestacionesVal != null)
			{
				_TSMSPrestacionesVal.Click += TSMIPrestacionesVal_Click;
			}
		}
	}

	internal virtual TextBox TBClaveAct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClaveAct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClaveAct = value;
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

	internal virtual Label LSesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSesion = value;
		}
	}

	internal virtual Button BAuditoria
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAuditoria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAuditoria != null)
			{
				_BAuditoria.Click -= BAuditoria_Click;
			}
			_BAuditoria = value;
			if (_BAuditoria != null)
			{
				_BAuditoria.Click += BAuditoria_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRegistroS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRegistroS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRegistroS != null)
			{
				_TSMIRegistroS.Click -= TSMIRegistroSesiones_Click;
			}
			_TSMIRegistroS = value;
			if (_TSMIRegistroS != null)
			{
				_TSMIRegistroS.Click += TSMIRegistroSesiones_Click;
			}
		}
	}

	internal virtual Label LAlcance
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAlcance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAlcance = value;
		}
	}

	internal virtual Label LExt
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExt = value;
		}
	}

	public Menu00_Base()
	{
		FormClosing += Me_FormClosing;
		Load += Base_Load;
		Activated += Base_Activated;
		__ENCList.Add(new WeakReference(this));
		veces = 0;
		elemento = new string[11];
		instancia = new string[16];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu00_Base));
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIInicio.Click += new System.EventHandler(this.TSMIInicio_Click);
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this._TSMIRegistroS = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRegistroS.Click += new System.EventHandler(this.TSMIRegistroSesiones_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones.Click += new System.EventHandler(this.TSMICotizaciones_Click);
		this.TSMICertificados = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIRutina = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitacion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitacion.Click += new System.EventHandler(this.TSMICitacion_Click);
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
		this._TSMIComplementarios.Click += new System.EventHandler(this.TSMComplementarios_Click);
		this._TSMICostos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos.Click += new System.EventHandler(this.TSMICostos_Click);
		this._TSMIUsuarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click);
		this._TSMIPacientes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPacientes.Click += new System.EventHandler(this.TSMIPacientes_Click);
		this.TSMIPrestaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMSPrestacionesDef = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMSPrestacionesDef.Click += new System.EventHandler(this.TSMIPrestacionesDef_Click);
		this._TSMSPrestacionesVal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMSPrestacionesVal.Click += new System.EventHandler(this.TSMIPrestacionesVal_Click);
		this.TSMIConexion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion.Click += new System.EventHandler(this.TSMIConfiguracion_Click);
		this._TSMIRegistro = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRegistro.Click += new System.EventHandler(this.TSMIRegistro_Click);
		this.TSMIProcedimientos = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIActualizacion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPartesE = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPartesE.Click += new System.EventHandler(this.TSMIParte1_Click);
		this._TSMIPartesO = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPartesO.Click += new System.EventHandler(this.TSMIParte2_Click);
		this._TSMIPartesP = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPartesP.Click += new System.EventHandler(this.TSMIParte3_Click);
		this._TSMIPartes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPartes.Click += new System.EventHandler(this.TSMIPartes_Click);
		this.TSMIReparacion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIDefinicionesN = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIDefinicionesN.Click += new System.EventHandler(this.TSMIDefinicionesN_Click);
		this._TSMIPeriodoActualN = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPeriodoActualN.Click += new System.EventHandler(this.TSMIPeriodoActualN_Click);
		this._TSMIPeriodoAnteriorN = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPeriodoAnteriorN.Click += new System.EventHandler(this.TSMIPeriodoAnteriorN_Click);
		this._TSMIDuplicados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIDuplicados.Click += new System.EventHandler(this.TSMIDuplicados_Click);
		this._TSMISoporte = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISoporte.Click += new System.EventHandler(this.TSMISoporte_Click);
		this._TSMIAyuda = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAyuda.Click += new System.EventHandler(this.TSMIAyuda_Click);
		this.TSMIRefresco = new System.Windows.Forms.ToolStripMenuItem();
		this.GBSesion = new System.Windows.Forms.GroupBox();
		this.TBU = new System.Windows.Forms.TextBox();
		this.TBC = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.CBInstancia = new System.Windows.Forms.ComboBox();
		this._BIngresar = new System.Windows.Forms.Button();
		this._BIngresar.Click += new System.EventHandler(this.BIngresar_Click);
		this._TBAcceso = new System.Windows.Forms.TextBox();
		this._TBAcceso.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAcceso_KeyPress);
		this._TBAcceso.TextChanged += new System.EventHandler(this.TBAcceso_TextChanged);
		this._TBAcceso.GotFocus += new System.EventHandler(this.TBAcceso_GotFocus);
		this.LAcceso = new System.Windows.Forms.Label();
		this.LUsuario = new System.Windows.Forms.Label();
		this._CBUsuario = new System.Windows.Forms.ComboBox();
		this._CBUsuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CBUsuario_KeyPress);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.Panel = new System.Windows.Forms.Panel();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._LAllsysnet = new System.Windows.Forms.Label();
		this._LAllsysnet.Click += new System.EventHandler(this.Label2_Click);
		this.LServidor = new System.Windows.Forms.Label();
		this.LPerfil = new System.Windows.Forms.Label();
		this.GBLicencia = new System.Windows.Forms.GroupBox();
		this.TBClaveAct = new System.Windows.Forms.TextBox();
		this._BTemp = new System.Windows.Forms.Button();
		this._BTemp.Click += new System.EventHandler(this.BTemp_Click);
		this._BRegistrar = new System.Windows.Forms.Button();
		this._BRegistrar.Click += new System.EventHandler(this.BRegistrar_Click);
		this.Label5 = new System.Windows.Forms.Label();
		this.TBCliente = new System.Windows.Forms.TextBox();
		this._LCliente = new System.Windows.Forms.Label();
		this._LCliente.Click += new System.EventHandler(this.LCliente_Click);
		this.LUnidad = new System.Windows.Forms.Label();
		this.GBBase = new System.Windows.Forms.GroupBox();
		this._BRuta = new System.Windows.Forms.Button();
		this._BRuta.Click += new System.EventHandler(this.BRuta_Click);
		this._BUtilizar = new System.Windows.Forms.Button();
		this._BUtilizar.Click += new System.EventHandler(this.BUtilizar_Click);
		this.Label17 = new System.Windows.Forms.Label();
		this.TBClave = new System.Windows.Forms.TextBox();
		this.TBUsuario = new System.Windows.Forms.TextBox();
		this.TBBase = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.CBTipo = new System.Windows.Forms.ComboBox();
		this.TBUbicacion = new System.Windows.Forms.TextBox();
		this.CHServidor = new System.Windows.Forms.CheckBox();
		this._TBNumero = new System.Windows.Forms.TextBox();
		this._TBNumero.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBNumero_KeyPress);
		this.TBDescripcion = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this._BDefinir = new System.Windows.Forms.Button();
		this._BDefinir.Click += new System.EventHandler(this.BDefinir_Click);
		this.Label11 = new System.Windows.Forms.Label();
		this.GBEstacion = new System.Windows.Forms.GroupBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._BEstaciones = new System.Windows.Forms.Button();
		this._BEstaciones.Click += new System.EventHandler(this.BEstaciones_Click);
		this.CHSatelite = new System.Windows.Forms.CheckBox();
		this.GBUsuario = new System.Windows.Forms.GroupBox();
		this.TBConfirmacion = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBAdmin = new System.Windows.Forms.TextBox();
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this.TBClaveAdm = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.PanelInst = new System.Windows.Forms.Panel();
		this.CHBRegistro = new System.Windows.Forms.CheckBox();
		this.CHBAdmin = new System.Windows.Forms.CheckBox();
		this.CHBEstacion = new System.Windows.Forms.CheckBox();
		this.CHBBase = new System.Windows.Forms.CheckBox();
		this.CHBAplicacion = new System.Windows.Forms.CheckBox();
		this.CHBNetFr = new System.Windows.Forms.CheckBox();
		this.LExtension = new System.Windows.Forms.Label();
		this.LEstadoInst = new System.Windows.Forms.Label();
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
		this._BContinuar = new System.Windows.Forms.Button();
		this._BContinuar.Click += new System.EventHandler(this.BContinuar_Click);
		this._BRayen = new System.Windows.Forms.Button();
		this._BRayen.Click += new System.EventHandler(this.Button1_Click);
		this.LEstado = new System.Windows.Forms.Label();
		this.LAtencion = new System.Windows.Forms.Label();
		this.LWeb0 = new System.Windows.Forms.Label();
		this.LWeb = new System.Windows.Forms.Label();
		this.LId = new System.Windows.Forms.Label();
		this.PBLogo = new System.Windows.Forms.PictureBox();
		this.LIp = new System.Windows.Forms.Label();
		this.LSubD = new System.Windows.Forms.Label();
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
		this.LVersion = new System.Windows.Forms.Label();
		this.LUsFtp = new System.Windows.Forms.Label();
		this.LAcFtp = new System.Windows.Forms.Label();
		this.PMenuP = new System.Windows.Forms.Panel();
		this.LExt = new System.Windows.Forms.Label();
		this.LAlcance = new System.Windows.Forms.Label();
		this._BAuditoria = new System.Windows.Forms.Button();
		this._BAuditoria.Click += new System.EventHandler(this.BAuditoria_Click);
		this.LSesion = new System.Windows.Forms.Label();
		this.PNombre = new System.Windows.Forms.Panel();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.LTipo = new System.Windows.Forms.Label();
		this._BSoporte = new System.Windows.Forms.Button();
		this._BSoporte.Click += new System.EventHandler(this.BSoporte_Click);
		this.LVersionNeo = new System.Windows.Forms.Label();
		this._BFormatoR = new System.Windows.Forms.Button();
		this._BFormatoR.Click += new System.EventHandler(this.BFormatoR_Click);
		this._BDefinicionesS = new System.Windows.Forms.Button();
		this._BDefinicionesS.Click += new System.EventHandler(this.BDefinicionesS_Click);
		this._BAyuda = new System.Windows.Forms.Button();
		this._BAyuda.Click += new System.EventHandler(this.BAyuda_Click);
		this._BCotizaciones = new System.Windows.Forms.Button();
		this._BCotizaciones.Click += new System.EventHandler(this.BCotizaciones_Click);
		this._BCitaciones = new System.Windows.Forms.Button();
		this._BCitaciones.Click += new System.EventHandler(this.BCitaciones_Click);
		this._BActualizaciones = new System.Windows.Forms.Button();
		this._BActualizaciones.Click += new System.EventHandler(this.BActualizaciones_Click);
		this.LSistema = new System.Windows.Forms.Label();
		this._BMonitorC = new System.Windows.Forms.Button();
		this._BMonitorC.Click += new System.EventHandler(this.BMonitorC_Click);
		this._BRegistroC = new System.Windows.Forms.Button();
		this._BRegistroC.Click += new System.EventHandler(this.BRegistroC_Click);
		this._BConfiguracionA = new System.Windows.Forms.Button();
		this._BConfiguracionA.Click += new System.EventHandler(this.BConfiguracionA_Click);
		this._BPacientes = new System.Windows.Forms.Button();
		this._BPacientes.Click += new System.EventHandler(this.BPacientes_Click);
		this._BUsuarios = new System.Windows.Forms.Button();
		this._BUsuarios.Click += new System.EventHandler(this.BUsuarios_Click);
		this._BValorizacionP = new System.Windows.Forms.Button();
		this._BValorizacionP.Click += new System.EventHandler(this.BValorizacionP_Click);
		this._BDefinicionesP = new System.Windows.Forms.Button();
		this._BDefinicionesP.Click += new System.EventHandler(this.BDefinicionesP_Click);
		this._BDefinicionesE = new System.Windows.Forms.Button();
		this._BDefinicionesE.Click += new System.EventHandler(this.BDefinicionesE_Click);
		this._BDefinicionesC = new System.Windows.Forms.Button();
		this._BDefinicionesC.Click += new System.EventHandler(this.BDefinicionesC_Click);
		this._BDefinicionesA = new System.Windows.Forms.Button();
		this._BDefinicionesA.Click += new System.EventHandler(this.BDefinicionesA_Click);
		this._BDefinicionesB = new System.Windows.Forms.Button();
		this._BDefinicionesB.Click += new System.EventHandler(this.BDefinicionesB_Click);
		this._BFormatoL = new System.Windows.Forms.Button();
		this._BFormatoL.Click += new System.EventHandler(this.BFormatoL_Click);
		this._BFormatoE = new System.Windows.Forms.Button();
		this._BFormatoE.Click += new System.EventHandler(this.BFormatoE_Click);
		this._BFormatoP = new System.Windows.Forms.Button();
		this._BFormatoP.Click += new System.EventHandler(this.BFormatoP_Click);
		this._BFormatoI = new System.Windows.Forms.Button();
		this._BFormatoI.Click += new System.EventHandler(this.BFormatoI_Click);
		this._BConfiguracionL = new System.Windows.Forms.Button();
		this._BConfiguracionL.Click += new System.EventHandler(this.BConfiguracionL_Click);
		this._BConfiguracionG = new System.Windows.Forms.Button();
		this._BConfiguracionG.Click += new System.EventHandler(this.BConfiguracionG_Click);
		this._BControlCalidad = new System.Windows.Forms.Button();
		this._BControlCalidad.Click += new System.EventHandler(this.BControlCalidad_Click);
		this._BEstadisticaV = new System.Windows.Forms.Button();
		this._BEstadisticaV.Click += new System.EventHandler(this.BEstadisticaV_Click);
		this._BEstadisticaE = new System.Windows.Forms.Button();
		this._BEstadisticaE.Click += new System.EventHandler(this.BEstadisticaE_Click);
		this._BEstadisticaG = new System.Windows.Forms.Button();
		this._BEstadisticaG.Click += new System.EventHandler(this.BEstadisticaG_Click);
		this._BIntercambios = new System.Windows.Forms.Button();
		this._BIntercambios.Click += new System.EventHandler(this.BIntercambios_Click);
		this._BRespaldos = new System.Windows.Forms.Button();
		this._BRespaldos.Click += new System.EventHandler(this.BRespaldos_Click);
		this._BTransferencias = new System.Windows.Forms.Button();
		this._BTransferencias.Click += new System.EventHandler(this.BTransferencias_Click);
		this._BRutinaAtencion = new System.Windows.Forms.Button();
		this._BRutinaAtencion.Click += new System.EventHandler(this.BRutinaAtencion_Click);
		this._BRecepcionM = new System.Windows.Forms.Button();
		this._BRecepcionM.Click += new System.EventHandler(this.BRecepcionM_Click);
		this._BTomaM = new System.Windows.Forms.Button();
		this._BTomaM.Click += new System.EventHandler(this.BTomaM_Click);
		this._BSalida = new System.Windows.Forms.Button();
		this._BSalida.Click += new System.EventHandler(this.BSalida_Click);
		this._BCierreSesion = new System.Windows.Forms.Button();
		this._BCierreSesion.Click += new System.EventHandler(this.BCierreSesion_Click);
		this._BInicioSesion = new System.Windows.Forms.Button();
		this._BInicioSesion.Click += new System.EventHandler(this.BInicioSesion_Click);
		this.CHDebug = new System.Windows.Forms.CheckBox();
		this.TSMIPrestacionesDef = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIPrestacionesVal = new System.Windows.Forms.ToolStripMenuItem();
		this.MSPrincipal.SuspendLayout();
		this.GBSesion.SuspendLayout();
		this.Panel.SuspendLayout();
		this.GBLicencia.SuspendLayout();
		this.GBBase.SuspendLayout();
		this.GBEstacion.SuspendLayout();
		this.GBUsuario.SuspendLayout();
		this.PanelInst.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PBLogo).BeginInit();
		this.STSPrincipal.SuspendLayout();
		this.PMenuP.SuspendLayout();
		this.PNombre.SuspendLayout();
		this.SuspendLayout();
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this.TSMIProcedimientos,
			this._TSMIAyuda, this.TSMIRefresco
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
		this.MSPrincipal.TabIndex = 44;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIInicio, this._TSMICierre, this._TSMISalida, this._TSMIRegistroS });
		this.TSMISesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(62, 20);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this._TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this._TSMIInicio;
		size = new System.Drawing.Size(127, 22);
		tSMIInicio.Size = size;
		this._TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(127, 22);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(127, 22);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this._TSMIRegistroS.Name = "TSMIRegistroS";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistroS = this._TSMIRegistroS;
		size = new System.Drawing.Size(127, 22);
		tSMIRegistroS.Size = size;
		this._TSMIRegistroS.Text = "Registro";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICotizaciones, this.TSMICertificados });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMICertificados.Name = "TSMICertificados";
		System.Windows.Forms.ToolStripMenuItem tSMICertificados = this.TSMICertificados;
		size = new System.Drawing.Size(153, 22);
		tSMICertificados.Size = size;
		this.TSMICertificados.Text = "Certificados";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMICitacion, this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMICitacion.Name = "TSMICitacion";
		System.Windows.Forms.ToolStripMenuItem tSMICitacion = this._TSMICitacion;
		size = new System.Drawing.Size(219, 22);
		tSMICitacion.Size = size;
		this._TSMICitacion.Text = "Citación de Pacientes";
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
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this._TSMIUsuarios, this._TSMIPacientes });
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
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMSPrestacionesDef, this._TSMSPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(99, 20);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMSPrestacionesDef.Name = "TSMSPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMSPrestacionesDef = this._TSMSPrestacionesDef;
		size = new System.Drawing.Size(150, 22);
		tSMSPrestacionesDef.Size = size;
		this._TSMSPrestacionesDef.Text = "Definición";
		this._TSMSPrestacionesVal.Name = "TSMSPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMSPrestacionesVal = this._TSMSPrestacionesVal;
		size = new System.Drawing.Size(150, 22);
		tSMSPrestacionesVal.Size = size;
		this._TSMSPrestacionesVal.Text = "Valorización";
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
		this.TSMIProcedimientos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIActualizacion, this.TSMIReparacion, this._TSMISoporte });
		this.TSMIProcedimientos.Name = "TSMIProcedimientos";
		System.Windows.Forms.ToolStripMenuItem tSMIProcedimientos = this.TSMIProcedimientos;
		size = new System.Drawing.Size(114, 20);
		tSMIProcedimientos.Size = size;
		this.TSMIProcedimientos.Text = "Procedimientos";
		this.TSMIActualizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIPartesE, this._TSMIPartesO, this._TSMIPartesP, this._TSMIPartes });
		this.TSMIActualizacion.Name = "TSMIActualizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIActualizacion = this.TSMIActualizacion;
		size = new System.Drawing.Size(155, 22);
		tSMIActualizacion.Size = size;
		this.TSMIActualizacion.Text = "Actualización";
		this._TSMIPartesE.Name = "TSMIPartesE";
		System.Windows.Forms.ToolStripMenuItem tSMIPartesE = this._TSMIPartesE;
		size = new System.Drawing.Size(236, 22);
		tSMIPartesE.Size = size;
		this._TSMIPartesE.Text = "solo Partes Estructurales";
		this._TSMIPartesO.Name = "TSMIPartesO";
		System.Windows.Forms.ToolStripMenuItem tSMIPartesO = this._TSMIPartesO;
		size = new System.Drawing.Size(236, 22);
		tSMIPartesO.Size = size;
		this._TSMIPartesO.Text = "solo Partes Operacionales";
		this._TSMIPartesP.Name = "TSMIPartesP";
		System.Windows.Forms.ToolStripMenuItem tSMIPartesP = this._TSMIPartesP;
		size = new System.Drawing.Size(236, 22);
		tSMIPartesP.Size = size;
		this._TSMIPartesP.Text = "solo Partes Periódicas";
		this._TSMIPartes.Name = "TSMIPartes";
		System.Windows.Forms.ToolStripMenuItem tSMIPartes = this._TSMIPartes;
		size = new System.Drawing.Size(236, 22);
		tSMIPartes.Size = size;
		this._TSMIPartes.Text = "Todas las Partes";
		this.TSMIReparacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIDefinicionesN, this._TSMIPeriodoActualN, this._TSMIPeriodoAnteriorN, this._TSMIDuplicados });
		this.TSMIReparacion.Name = "TSMIReparacion";
		System.Windows.Forms.ToolStripMenuItem tSMIReparacion = this.TSMIReparacion;
		size = new System.Drawing.Size(155, 22);
		tSMIReparacion.Size = size;
		this.TSMIReparacion.Text = "Reparación";
		this._TSMIDefinicionesN.Name = "TSMIDefinicionesN";
		System.Windows.Forms.ToolStripMenuItem tSMIDefinicionesN = this._TSMIDefinicionesN;
		size = new System.Drawing.Size(173, 22);
		tSMIDefinicionesN.Size = size;
		this._TSMIDefinicionesN.Text = "Definiciones";
		this._TSMIPeriodoActualN.Name = "TSMIPeriodoActualN";
		System.Windows.Forms.ToolStripMenuItem tSMIPeriodoActualN = this._TSMIPeriodoActualN;
		size = new System.Drawing.Size(173, 22);
		tSMIPeriodoActualN.Size = size;
		this._TSMIPeriodoActualN.Text = "Periodo Actual";
		this._TSMIPeriodoAnteriorN.Name = "TSMIPeriodoAnteriorN";
		System.Windows.Forms.ToolStripMenuItem tSMIPeriodoAnteriorN = this._TSMIPeriodoAnteriorN;
		size = new System.Drawing.Size(173, 22);
		tSMIPeriodoAnteriorN.Size = size;
		this._TSMIPeriodoAnteriorN.Text = "Periodo Anterior";
		this._TSMIDuplicados.Name = "TSMIDuplicados";
		System.Windows.Forms.ToolStripMenuItem tSMIDuplicados = this._TSMIDuplicados;
		size = new System.Drawing.Size(173, 22);
		tSMIDuplicados.Size = size;
		this._TSMIDuplicados.Text = "Duplicados";
		this._TSMISoporte.Name = "TSMISoporte";
		System.Windows.Forms.ToolStripMenuItem tSMISoporte = this._TSMISoporte;
		size = new System.Drawing.Size(155, 22);
		tSMISoporte.Size = size;
		this._TSMISoporte.Text = "Soporte";
		this._TSMISoporte.Visible = false;
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(59, 20);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this.TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this.TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this.TSMIRefresco.Text = "@";
		this.TSMIRefresco.Visible = false;
		this.GBSesion.BackColor = System.Drawing.Color.Transparent;
		this.GBSesion.Controls.Add(this.TBU);
		this.GBSesion.Controls.Add(this.TBC);
		this.GBSesion.Controls.Add(this.Label1);
		this.GBSesion.Controls.Add(this.CBInstancia);
		this.GBSesion.Controls.Add(this._BIngresar);
		this.GBSesion.Controls.Add(this._TBAcceso);
		this.GBSesion.Controls.Add(this.LAcceso);
		this.GBSesion.Controls.Add(this.LUsuario);
		this.GBSesion.Controls.Add(this._CBUsuario);
		this.GBSesion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBSesion = this.GBSesion;
		location = new System.Drawing.Point(708, 330);
		gBSesion.Location = location;
		this.GBSesion.Name = "GBSesion";
		System.Windows.Forms.GroupBox gBSesion2 = this.GBSesion;
		size = new System.Drawing.Size(273, 137);
		gBSesion2.Size = size;
		this.GBSesion.TabIndex = 46;
		this.GBSesion.TabStop = false;
		this.GBSesion.Text = "Inicio de Sesión";
		this.GBSesion.Visible = false;
		this.TBU.BackColor = System.Drawing.SystemColors.Window;
		this.TBU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBU.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBU = this.TBU;
		location = new System.Drawing.Point(212, 75);
		tBU.Location = location;
		this.TBU.MaxLength = 0;
		this.TBU.Name = "TBU";
		System.Windows.Forms.TextBox tBU2 = this.TBU;
		size = new System.Drawing.Size(37, 23);
		tBU2.Size = size;
		this.TBU.TabIndex = 45;
		this.TBU.Visible = false;
		this.TBC.BackColor = System.Drawing.SystemColors.Window;
		this.TBC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBC = this.TBC;
		location = new System.Drawing.Point(172, 75);
		tBC.Location = location;
		this.TBC.MaxLength = 0;
		this.TBC.Name = "TBC";
		System.Windows.Forms.TextBox tBC2 = this.TBC;
		size = new System.Drawing.Size(37, 23);
		tBC2.Size = size;
		this.TBC.TabIndex = 44;
		this.TBC.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(13, 24);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label2.Size = size;
		this.Label1.TabIndex = 42;
		this.Label1.Text = "Instancia";
		this.CBInstancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBInstancia.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBInstancia.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBInstancia.FormattingEnabled = true;
		this.CBInstancia.Items.AddRange(new object[16]
		{
			"Primera", "Segunda", "Tercera", "Cuarta", "Quinta", "Sexta", "Séptima", "Octava", "Novena", "Décima",
			"Décimo Primera", "Décimo Segunda", "Décimo Tercera", "Décimo Cuarta", "Décimo Quinta", "Décimo Sexta"
		});
		System.Windows.Forms.ComboBox cBInstancia = this.CBInstancia;
		location = new System.Drawing.Point(77, 19);
		cBInstancia.Location = location;
		this.CBInstancia.Name = "CBInstancia";
		System.Windows.Forms.ComboBox cBInstancia2 = this.CBInstancia;
		size = new System.Drawing.Size(172, 24);
		cBInstancia2.Size = size;
		this.CBInstancia.TabIndex = 43;
		this._BIngresar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bIngresar = this._BIngresar;
		location = new System.Drawing.Point(126, 104);
		bIngresar.Location = location;
		this._BIngresar.Name = "BIngresar";
		System.Windows.Forms.Button bIngresar2 = this._BIngresar;
		size = new System.Drawing.Size(69, 24);
		bIngresar2.Size = size;
		this._BIngresar.TabIndex = 41;
		this._BIngresar.Text = "Ingresar";
		this._BIngresar.UseVisualStyleBackColor = true;
		this._TBAcceso.BackColor = System.Drawing.SystemColors.Window;
		this._TBAcceso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAcceso.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAcceso = this._TBAcceso;
		location = new System.Drawing.Point(77, 75);
		tBAcceso.Location = location;
		this._TBAcceso.MaxLength = 10;
		this._TBAcceso.Name = "TBAcceso";
		System.Windows.Forms.TextBox tBAcceso2 = this._TBAcceso;
		size = new System.Drawing.Size(90, 23);
		tBAcceso2.Size = size;
		this._TBAcceso.TabIndex = 22;
		this._TBAcceso.UseSystemPasswordChar = true;
		this.LAcceso.AutoSize = true;
		this.LAcceso.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lAcceso = this.LAcceso;
		location = new System.Drawing.Point(13, 79);
		lAcceso.Location = location;
		this.LAcceso.Name = "LAcceso";
		System.Windows.Forms.Label lAcceso2 = this.LAcceso;
		size = new System.Drawing.Size(47, 13);
		lAcceso2.Size = size;
		this.LAcceso.TabIndex = 21;
		this.LAcceso.Text = "Acceso";
		this.LUsuario.AutoSize = true;
		this.LUsuario.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lUsuario = this.LUsuario;
		location = new System.Drawing.Point(13, 52);
		lUsuario.Location = location;
		this.LUsuario.Name = "LUsuario";
		System.Windows.Forms.Label lUsuario2 = this.LUsuario;
		size = new System.Drawing.Size(50, 13);
		lUsuario2.Size = size;
		this.LUsuario.TabIndex = 19;
		this.LUsuario.Text = "Usuario";
		this._CBUsuario.BackColor = System.Drawing.SystemColors.Window;
		this._CBUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBUsuario.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._CBUsuario.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBUsuario.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBUsuario = this._CBUsuario;
		location = new System.Drawing.Point(77, 47);
		cBUsuario.Location = location;
		this._CBUsuario.Name = "CBUsuario";
		System.Windows.Forms.ComboBox cBUsuario2 = this._CBUsuario;
		size = new System.Drawing.Size(172, 24);
		cBUsuario2.Size = size;
		this._CBUsuario.TabIndex = 20;
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.Panel.BackColor = System.Drawing.Color.Transparent;
		this.Panel.Controls.Add(this.Label23);
		this.Panel.Controls.Add(this.Label4);
		this.Panel.Controls.Add(this.Label3);
		this.Panel.Controls.Add(this._LAllsysnet);
		System.Windows.Forms.Panel panel = this.Panel;
		location = new System.Drawing.Point(724, 566);
		panel.Location = location;
		this.Panel.Name = "Panel";
		System.Windows.Forms.Panel panel2 = this.Panel;
		size = new System.Drawing.Size(254, 98);
		panel2.Size = size;
		this.Panel.TabIndex = 47;
		this.Label23.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Comic Sans MS", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label23.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label3 = this.Label23;
		location = new System.Drawing.Point(101, 57);
		label3.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label4 = this.Label23;
		size = new System.Drawing.Size(153, 21);
		label4.Size = size;
		this.Label23.TabIndex = 3;
		this.Label23.Text = "PracSys 2012/2019";
		this.Label4.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Comic Sans MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(120, 76);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(133, 15);
		label6.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "Derechos Reservados (c)";
		this.Label3.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Comic Sans MS", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.SlateGray;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(166, 35);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(88, 23);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Nobel 1.0";
		this._LAllsysnet.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._LAllsysnet.AutoSize = true;
		this._LAllsysnet.Font = new System.Drawing.Font("Comic Sans MS", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LAllsysnet.ForeColor = System.Drawing.Color.Maroon;
		System.Windows.Forms.Label lAllsysnet = this._LAllsysnet;
		location = new System.Drawing.Point(127, 1);
		lAllsysnet.Location = location;
		this._LAllsysnet.Name = "LAllsysnet";
		System.Windows.Forms.Label lAllsysnet2 = this._LAllsysnet;
		size = new System.Drawing.Size(130, 33);
		lAllsysnet2.Size = size;
		this._LAllsysnet.TabIndex = 0;
		this._LAllsysnet.Text = "AllSysNet";
		this.LServidor.AutoSize = true;
		System.Windows.Forms.Label lServidor = this.LServidor;
		location = new System.Drawing.Point(14, 622);
		lServidor.Location = location;
		this.LServidor.Name = "LServidor";
		System.Windows.Forms.Label lServidor2 = this.LServidor;
		size = new System.Drawing.Size(13, 13);
		lServidor2.Size = size;
		this.LServidor.TabIndex = 49;
		this.LServidor.Text = "?";
		this.LServidor.Visible = false;
		this.LPerfil.AutoSize = true;
		System.Windows.Forms.Label lPerfil = this.LPerfil;
		location = new System.Drawing.Point(14, 641);
		lPerfil.Location = location;
		this.LPerfil.Name = "LPerfil";
		System.Windows.Forms.Label lPerfil2 = this.LPerfil;
		size = new System.Drawing.Size(13, 13);
		lPerfil2.Size = size;
		this.LPerfil.TabIndex = 54;
		this.LPerfil.Text = "?";
		this.LPerfil.Visible = false;
		this.GBLicencia.BackColor = System.Drawing.Color.Transparent;
		this.GBLicencia.Controls.Add(this.TBClaveAct);
		this.GBLicencia.Controls.Add(this._BTemp);
		this.GBLicencia.Controls.Add(this._BRegistrar);
		this.GBLicencia.Controls.Add(this.Label5);
		this.GBLicencia.Controls.Add(this.TBCliente);
		this.GBLicencia.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBLicencia = this.GBLicencia;
		location = new System.Drawing.Point(360, 541);
		gBLicencia.Location = location;
		this.GBLicencia.Name = "GBLicencia";
		System.Windows.Forms.GroupBox gBLicencia2 = this.GBLicencia;
		size = new System.Drawing.Size(358, 116);
		gBLicencia2.Size = size;
		this.GBLicencia.TabIndex = 55;
		this.GBLicencia.TabStop = false;
		this.GBLicencia.Text = "Registro del Sistema";
		this.GBLicencia.Visible = false;
		this.TBClaveAct.BackColor = System.Drawing.SystemColors.Window;
		this.TBClaveAct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBClaveAct.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBClaveAct = this.TBClaveAct;
		location = new System.Drawing.Point(102, 82);
		tBClaveAct.Location = location;
		this.TBClaveAct.MaxLength = 10;
		this.TBClaveAct.Name = "TBClaveAct";
		System.Windows.Forms.TextBox tBClaveAct2 = this.TBClaveAct;
		size = new System.Drawing.Size(85, 23);
		tBClaveAct2.Size = size;
		this.TBClaveAct.TabIndex = 131;
		this.TBClaveAct.UseSystemPasswordChar = true;
		this._BTemp.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bTemp = this._BTemp;
		location = new System.Drawing.Point(190, 82);
		bTemp.Location = location;
		this._BTemp.Name = "BTemp";
		System.Windows.Forms.Button bTemp2 = this._BTemp;
		size = new System.Drawing.Size(69, 24);
		bTemp2.Size = size;
		this._BTemp.TabIndex = 130;
		this._BTemp.Text = "Activar";
		this._BTemp.UseVisualStyleBackColor = true;
		this._BRegistrar.Enabled = false;
		this._BRegistrar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRegistrar = this._BRegistrar;
		location = new System.Drawing.Point(190, 57);
		bRegistrar.Location = location;
		this._BRegistrar.Name = "BRegistrar";
		System.Windows.Forms.Button bRegistrar2 = this._BRegistrar;
		size = new System.Drawing.Size(69, 24);
		bRegistrar2.Size = size;
		this._BRegistrar.TabIndex = 40;
		this._BRegistrar.Text = "Registrar";
		this._BRegistrar.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(13, 30);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(83, 13);
		label10.Size = size;
		this.Label5.TabIndex = 28;
		this.Label5.Text = "Identificación";
		this.TBCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCliente.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCliente = this.TBCliente;
		location = new System.Drawing.Point(102, 26);
		tBCliente.Location = location;
		this.TBCliente.MaxLength = 50;
		this.TBCliente.Name = "TBCliente";
		System.Windows.Forms.TextBox tBCliente2 = this.TBCliente;
		size = new System.Drawing.Size(238, 23);
		tBCliente2.Size = size;
		this.TBCliente.TabIndex = 25;
		this._LCliente.BackColor = System.Drawing.Color.Transparent;
		this._LCliente.Font = new System.Drawing.Font("Comic Sans MS", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LCliente.ForeColor = System.Drawing.Color.MidnightBlue;
		System.Windows.Forms.Label lCliente = this._LCliente;
		location = new System.Drawing.Point(321, 45);
		lCliente.Location = location;
		this._LCliente.Name = "LCliente";
		System.Windows.Forms.Label lCliente2 = this._LCliente;
		size = new System.Drawing.Size(639, 35);
		lCliente2.Size = size;
		this._LCliente.TabIndex = 56;
		this._LCliente.Text = "?";
		this._LCliente.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.LUnidad.AutoSize = true;
		this.LUnidad.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lUnidad = this.LUnidad;
		location = new System.Drawing.Point(12, 306);
		lUnidad.Location = location;
		this.LUnidad.Name = "LUnidad";
		System.Windows.Forms.Label lUnidad2 = this.LUnidad;
		size = new System.Drawing.Size(14, 13);
		lUnidad2.Size = size;
		this.LUnidad.TabIndex = 57;
		this.LUnidad.Text = "C";
		this.LUnidad.Visible = false;
		this.GBBase.BackColor = System.Drawing.Color.Transparent;
		this.GBBase.Controls.Add(this._BRuta);
		this.GBBase.Controls.Add(this._BUtilizar);
		this.GBBase.Controls.Add(this.Label17);
		this.GBBase.Controls.Add(this.TBClave);
		this.GBBase.Controls.Add(this.TBUsuario);
		this.GBBase.Controls.Add(this.TBBase);
		this.GBBase.Controls.Add(this.Label18);
		this.GBBase.Controls.Add(this.Label21);
		this.GBBase.Controls.Add(this.Label20);
		this.GBBase.Controls.Add(this.Label19);
		this.GBBase.Controls.Add(this.CBTipo);
		this.GBBase.Controls.Add(this.TBUbicacion);
		this.GBBase.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBBase = this.GBBase;
		location = new System.Drawing.Point(360, 133);
		gBBase.Location = location;
		this.GBBase.Name = "GBBase";
		System.Windows.Forms.GroupBox gBBase2 = this.GBBase;
		size = new System.Drawing.Size(289, 186);
		gBBase2.Size = size;
		this.GBBase.TabIndex = 67;
		this.GBBase.TabStop = false;
		this.GBBase.Text = "Base de Datos";
		this.GBBase.Visible = false;
		this._BRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRuta = this._BRuta;
		location = new System.Drawing.Point(100, 149);
		bRuta.Location = location;
		this._BRuta.Name = "BRuta";
		System.Windows.Forms.Button bRuta2 = this._BRuta;
		size = new System.Drawing.Size(28, 24);
		bRuta2.Size = size;
		this._BRuta.TabIndex = 47;
		this._BRuta.Text = "...";
		this._BRuta.UseVisualStyleBackColor = true;
		this._BUtilizar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bUtilizar = this._BUtilizar;
		location = new System.Drawing.Point(160, 149);
		bUtilizar.Location = location;
		this._BUtilizar.Name = "BUtilizar";
		System.Windows.Forms.Button bUtilizar2 = this._BUtilizar;
		size = new System.Drawing.Size(71, 24);
		bUtilizar2.Size = size;
		this._BUtilizar.TabIndex = 39;
		this._BUtilizar.Text = "Utilizar";
		this._BUtilizar.UseVisualStyleBackColor = true;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label17;
		location = new System.Drawing.Point(25, 124);
		label11.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label12 = this.Label17;
		size = new System.Drawing.Size(40, 13);
		label12.Size = size;
		this.Label17.TabIndex = 46;
		this.Label17.Text = "Clave";
		this.TBClave.BackColor = System.Drawing.SystemColors.Window;
		this.TBClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBClave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBClave = this.TBClave;
		location = new System.Drawing.Point(100, 120);
		tBClave.Location = location;
		this.TBClave.MaxLength = 50;
		this.TBClave.Name = "TBClave";
		System.Windows.Forms.TextBox tBClave2 = this.TBClave;
		size = new System.Drawing.Size(107, 23);
		tBClave2.Size = size;
		this.TBClave.TabIndex = 45;
		this.TBClave.UseSystemPasswordChar = true;
		this.TBUsuario.BackColor = System.Drawing.SystemColors.Window;
		this.TBUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuario.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuario = this.TBUsuario;
		location = new System.Drawing.Point(100, 95);
		tBUsuario.Location = location;
		this.TBUsuario.MaxLength = 50;
		this.TBUsuario.Name = "TBUsuario";
		System.Windows.Forms.TextBox tBUsuario2 = this.TBUsuario;
		size = new System.Drawing.Size(107, 23);
		tBUsuario2.Size = size;
		this.TBUsuario.TabIndex = 44;
		this.TBBase.BackColor = System.Drawing.SystemColors.Window;
		this.TBBase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBBase.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBBase = this.TBBase;
		location = new System.Drawing.Point(100, 45);
		tBBase.Location = location;
		this.TBBase.MaxLength = 50;
		this.TBBase.Name = "TBBase";
		System.Windows.Forms.TextBox tBBase2 = this.TBBase;
		size = new System.Drawing.Size(159, 23);
		tBBase2.Size = size;
		this.TBBase.TabIndex = 17;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label18;
		location = new System.Drawing.Point(25, 99);
		label13.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label14 = this.Label18;
		size = new System.Drawing.Size(50, 13);
		label14.Size = size;
		this.Label18.TabIndex = 43;
		this.Label18.Text = "Usuario";
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label21;
		location = new System.Drawing.Point(25, 25);
		label15.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label16 = this.Label21;
		size = new System.Drawing.Size(31, 13);
		label16.Size = size;
		this.Label21.TabIndex = 2;
		this.Label21.Text = "Tipo";
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label20;
		location = new System.Drawing.Point(25, 49);
		label17.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label18 = this.Label20;
		size = new System.Drawing.Size(52, 13);
		label18.Size = size;
		this.Label20.TabIndex = 1;
		this.Label20.Text = "Nombre";
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label19;
		location = new System.Drawing.Point(25, 74);
		label19.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label20 = this.Label19;
		size = new System.Drawing.Size(56, 13);
		label20.Size = size;
		this.Label19.TabIndex = 3;
		this.Label19.Text = "Servidor";
		this.CBTipo.BackColor = System.Drawing.SystemColors.Window;
		this.CBTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo.FormattingEnabled = true;
		this.CBTipo.Items.AddRange(new object[4] { "MDB", "SQL", "MYS", "ORA" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo;
		location = new System.Drawing.Point(100, 22);
		cBTipo.Location = location;
		this.CBTipo.Name = "CBTipo";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo;
		size = new System.Drawing.Size(57, 21);
		cBTipo2.Size = size;
		this.CBTipo.TabIndex = 20;
		this.TBUbicacion.BackColor = System.Drawing.SystemColors.Window;
		this.TBUbicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacion = this.TBUbicacion;
		location = new System.Drawing.Point(100, 70);
		tBUbicacion.Location = location;
		this.TBUbicacion.MaxLength = 50;
		this.TBUbicacion.Name = "TBUbicacion";
		System.Windows.Forms.TextBox tBUbicacion2 = this.TBUbicacion;
		size = new System.Drawing.Size(159, 23);
		tBUbicacion2.Size = size;
		this.TBUbicacion.TabIndex = 18;
		this.CHServidor.AutoSize = true;
		this.CHServidor.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHServidor.FlatAppearance.CheckedBackColor = System.Drawing.SystemColors.Control;
		this.CHServidor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHServidor = this.CHServidor;
		location = new System.Drawing.Point(168, 22);
		cHServidor.Location = location;
		this.CHServidor.Name = "CHServidor";
		System.Windows.Forms.CheckBox cHServidor2 = this.CHServidor;
		size = new System.Drawing.Size(72, 17);
		cHServidor2.Size = size;
		this.CHServidor.TabIndex = 19;
		this.CHServidor.Text = "Servidor";
		this.CHServidor.UseVisualStyleBackColor = true;
		this._TBNumero.BackColor = System.Drawing.SystemColors.Window;
		this._TBNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNumero.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNumero = this._TBNumero;
		location = new System.Drawing.Point(93, 20);
		tBNumero.Location = location;
		this._TBNumero.MaxLength = 2;
		this._TBNumero.Name = "TBNumero";
		System.Windows.Forms.TextBox tBNumero2 = this._TBNumero;
		size = new System.Drawing.Size(37, 23);
		tBNumero2.Size = size;
		this._TBNumero.TabIndex = 18;
		this.TBDescripcion.BackColor = System.Drawing.SystemColors.Window;
		this.TBDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDescripcion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDescripcion = this.TBDescripcion;
		location = new System.Drawing.Point(93, 70);
		tBDescripcion.Location = location;
		this.TBDescripcion.MaxLength = 50;
		this.TBDescripcion.Name = "TBDescripcion";
		System.Windows.Forms.TextBox tBDescripcion2 = this.TBDescripcion;
		size = new System.Drawing.Size(199, 23);
		tBDescripcion2.Size = size;
		this.TBDescripcion.TabIndex = 17;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(15, 73);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(73, 13);
		label22.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Descripción";
		System.Windows.Forms.Button bDefinir = this._BDefinir;
		location = new System.Drawing.Point(138, 99);
		bDefinir.Location = location;
		this._BDefinir.Name = "BDefinir";
		System.Windows.Forms.Button bDefinir2 = this._BDefinir;
		size = new System.Drawing.Size(71, 24);
		bDefinir2.Size = size;
		this._BDefinir.TabIndex = 39;
		this._BDefinir.Text = "Definir";
		this._BDefinir.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(15, 24);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(52, 13);
		label24.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Número";
		this.GBEstacion.BackColor = System.Drawing.Color.Transparent;
		this.GBEstacion.Controls.Add(this.TBNombre);
		this.GBEstacion.Controls.Add(this.Label2);
		this.GBEstacion.Controls.Add(this._BEstaciones);
		this.GBEstacion.Controls.Add(this.CHSatelite);
		this.GBEstacion.Controls.Add(this.CHServidor);
		this.GBEstacion.Controls.Add(this._TBNumero);
		this.GBEstacion.Controls.Add(this.Label11);
		this.GBEstacion.Controls.Add(this.TBDescripcion);
		this.GBEstacion.Controls.Add(this._BDefinir);
		this.GBEstacion.Controls.Add(this.Label10);
		this.GBEstacion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBEstacion = this.GBEstacion;
		location = new System.Drawing.Point(382, 321);
		gBEstacion.Location = location;
		this.GBEstacion.Name = "GBEstacion";
		System.Windows.Forms.GroupBox gBEstacion2 = this.GBEstacion;
		size = new System.Drawing.Size(308, 132);
		gBEstacion2.Size = size;
		this.GBEstacion.TabIndex = 69;
		this.GBEstacion.TabStop = false;
		this.GBEstacion.Text = "Estación de Trabajo";
		this.GBEstacion.Visible = false;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Window;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Enabled = false;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(93, 45);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(199, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 50;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label2;
		location = new System.Drawing.Point(15, 48);
		label25.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label26 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label26.Size = size;
		this.Label2.TabIndex = 49;
		this.Label2.Text = "Nombre";
		this._BEstaciones.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEstaciones = this._BEstaciones;
		location = new System.Drawing.Point(132, 19);
		bEstaciones.Location = location;
		this._BEstaciones.Name = "BEstaciones";
		System.Windows.Forms.Button bEstaciones2 = this._BEstaciones;
		size = new System.Drawing.Size(28, 24);
		bEstaciones2.Size = size;
		this._BEstaciones.TabIndex = 48;
		this._BEstaciones.Text = "...";
		this._BEstaciones.UseVisualStyleBackColor = true;
		this.CHSatelite.AutoSize = true;
		this.CHSatelite.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHSatelite.FlatAppearance.CheckedBackColor = System.Drawing.SystemColors.Control;
		this.CHSatelite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox cHSatelite = this.CHSatelite;
		location = new System.Drawing.Point(240, 22);
		cHSatelite.Location = location;
		this.CHSatelite.Name = "CHSatelite";
		System.Windows.Forms.CheckBox cHSatelite2 = this.CHSatelite;
		size = new System.Drawing.Size(66, 17);
		cHSatelite2.Size = size;
		this.CHSatelite.TabIndex = 40;
		this.CHSatelite.Text = "Satélite";
		this.CHSatelite.UseVisualStyleBackColor = true;
		this.CHSatelite.Visible = false;
		this.GBUsuario.BackColor = System.Drawing.Color.Transparent;
		this.GBUsuario.Controls.Add(this.TBConfirmacion);
		this.GBUsuario.Controls.Add(this.Label13);
		this.GBUsuario.Controls.Add(this.TBAdmin);
		this.GBUsuario.Controls.Add(this._BCrear);
		this.GBUsuario.Controls.Add(this.TBClaveAdm);
		this.GBUsuario.Controls.Add(this.Label14);
		this.GBUsuario.Controls.Add(this.Label15);
		this.GBUsuario.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBUsuario = this.GBUsuario;
		location = new System.Drawing.Point(404, 434);
		gBUsuario.Location = location;
		this.GBUsuario.Name = "GBUsuario";
		System.Windows.Forms.GroupBox gBUsuario2 = this.GBUsuario;
		size = new System.Drawing.Size(260, 135);
		gBUsuario2.Size = size;
		this.GBUsuario.TabIndex = 70;
		this.GBUsuario.TabStop = false;
		this.GBUsuario.Text = "Primer Usuario";
		this.GBUsuario.Visible = false;
		this.TBConfirmacion.BackColor = System.Drawing.SystemColors.Window;
		this.TBConfirmacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBConfirmacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBConfirmacion = this.TBConfirmacion;
		location = new System.Drawing.Point(102, 71);
		tBConfirmacion.Location = location;
		this.TBConfirmacion.MaxLength = 10;
		this.TBConfirmacion.Name = "TBConfirmacion";
		System.Windows.Forms.TextBox tBConfirmacion2 = this.TBConfirmacion;
		size = new System.Drawing.Size(90, 23);
		tBConfirmacion2.Size = size;
		this.TBConfirmacion.TabIndex = 44;
		this.TBConfirmacion.UseSystemPasswordChar = true;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label13;
		location = new System.Drawing.Point(13, 75);
		label27.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label28 = this.Label13;
		size = new System.Drawing.Size(83, 13);
		label28.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "Confirmación";
		this.TBAdmin.BackColor = System.Drawing.SystemColors.Window;
		this.TBAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAdmin.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAdmin = this.TBAdmin;
		location = new System.Drawing.Point(102, 21);
		tBAdmin.Location = location;
		this.TBAdmin.MaxLength = 50;
		this.TBAdmin.Name = "TBAdmin";
		System.Windows.Forms.TextBox tBAdmin2 = this.TBAdmin;
		size = new System.Drawing.Size(143, 23);
		tBAdmin2.Size = size;
		this.TBAdmin.TabIndex = 42;
		this._BCrear.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(112, 101);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(69, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 41;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		this.TBClaveAdm.BackColor = System.Drawing.SystemColors.Window;
		this.TBClaveAdm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBClaveAdm.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBClaveAdm = this.TBClaveAdm;
		location = new System.Drawing.Point(102, 46);
		tBClaveAdm.Location = location;
		this.TBClaveAdm.MaxLength = 10;
		this.TBClaveAdm.Name = "TBClaveAdm";
		System.Windows.Forms.TextBox tBClaveAdm2 = this.TBClaveAdm;
		size = new System.Drawing.Size(90, 23);
		tBClaveAdm2.Size = size;
		this.TBClaveAdm.TabIndex = 22;
		this.TBClaveAdm.UseSystemPasswordChar = true;
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label14;
		location = new System.Drawing.Point(13, 50);
		label29.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label30 = this.Label14;
		size = new System.Drawing.Size(40, 13);
		label30.Size = size;
		this.Label14.TabIndex = 21;
		this.Label14.Text = "Clave";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label15;
		location = new System.Drawing.Point(13, 25);
		label31.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label32 = this.Label15;
		size = new System.Drawing.Size(50, 13);
		label32.Size = size;
		this.Label15.TabIndex = 19;
		this.Label15.Text = "Usuario";
		this.PanelInst.BackColor = System.Drawing.Color.Transparent;
		this.PanelInst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelInst.Controls.Add(this.CHBRegistro);
		this.PanelInst.Controls.Add(this.CHBAdmin);
		this.PanelInst.Controls.Add(this.CHBEstacion);
		this.PanelInst.Controls.Add(this.CHBBase);
		this.PanelInst.Controls.Add(this.CHBAplicacion);
		this.PanelInst.Controls.Add(this.CHBNetFr);
		this.PanelInst.Enabled = false;
		this.PanelInst.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panelInst = this.PanelInst;
		location = new System.Drawing.Point(46, 310);
		panelInst.Location = location;
		this.PanelInst.Name = "PanelInst";
		System.Windows.Forms.Panel panelInst2 = this.PanelInst;
		size = new System.Drawing.Size(215, 245);
		panelInst2.Size = size;
		this.PanelInst.TabIndex = 71;
		this.CHBRegistro.AutoSize = true;
		this.CHBRegistro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBRegistro.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBRegistro = this.CHBRegistro;
		location = new System.Drawing.Point(31, 201);
		cHBRegistro.Location = location;
		this.CHBRegistro.Name = "CHBRegistro";
		System.Windows.Forms.CheckBox cHBRegistro2 = this.CHBRegistro;
		size = new System.Drawing.Size(152, 17);
		cHBRegistro2.Size = size;
		this.CHBRegistro.TabIndex = 6;
		this.CHBRegistro.Text = "Activación del Sistema";
		this.CHBRegistro.UseVisualStyleBackColor = true;
		this.CHBAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBAdmin.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBAdmin = this.CHBAdmin;
		location = new System.Drawing.Point(31, 125);
		cHBAdmin.Location = location;
		this.CHBAdmin.Name = "CHBAdmin";
		System.Windows.Forms.CheckBox cHBAdmin2 = this.CHBAdmin;
		size = new System.Drawing.Size(161, 31);
		cHBAdmin2.Size = size;
		this.CHBAdmin.TabIndex = 5;
		this.CHBAdmin.Text = "Creación de Usuario Administrador";
		this.CHBAdmin.UseVisualStyleBackColor = true;
		this.CHBEstacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBEstacion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBEstacion = this.CHBEstacion;
		location = new System.Drawing.Point(31, 159);
		cHBEstacion.Location = location;
		this.CHBEstacion.Name = "CHBEstacion";
		System.Windows.Forms.CheckBox cHBEstacion2 = this.CHBEstacion;
		size = new System.Drawing.Size(161, 34);
		cHBEstacion2.Size = size;
		this.CHBEstacion.TabIndex = 4;
		this.CHBEstacion.Text = "Definición de Estación de Trabajo";
		this.CHBEstacion.UseVisualStyleBackColor = true;
		this.CHBBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBBase.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBBase = this.CHBBase;
		location = new System.Drawing.Point(31, 89);
		cHBBase.Location = location;
		this.CHBBase.Name = "CHBBase";
		System.Windows.Forms.CheckBox cHBBase2 = this.CHBBase;
		size = new System.Drawing.Size(161, 33);
		cHBBase2.Size = size;
		this.CHBBase.TabIndex = 3;
		this.CHBBase.Text = "Identificación de Base de Datos Principal";
		this.CHBBase.UseVisualStyleBackColor = true;
		this.CHBAplicacion.Checked = true;
		this.CHBAplicacion.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHBAplicacion.FlatAppearance.CheckedBackColor = System.Drawing.SystemColors.ControlDark;
		this.CHBAplicacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBAplicacion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBAplicacion = this.CHBAplicacion;
		location = new System.Drawing.Point(31, 51);
		cHBAplicacion.Location = location;
		this.CHBAplicacion.Name = "CHBAplicacion";
		System.Windows.Forms.CheckBox cHBAplicacion2 = this.CHBAplicacion;
		size = new System.Drawing.Size(169, 38);
		cHBAplicacion2.Size = size;
		this.CHBAplicacion.TabIndex = 1;
		this.CHBAplicacion.Text = "Aplicación Local e Icono de Acceso Directo";
		this.CHBAplicacion.UseVisualStyleBackColor = true;
		this.CHBNetFr.Checked = true;
		this.CHBNetFr.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHBNetFr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.CHBNetFr.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHBNetFr = this.CHBNetFr;
		location = new System.Drawing.Point(31, 19);
		cHBNetFr.Location = location;
		this.CHBNetFr.Name = "CHBNetFr";
		System.Windows.Forms.CheckBox cHBNetFr2 = this.CHBNetFr;
		size = new System.Drawing.Size(161, 30);
		cHBNetFr2.Size = size;
		this.CHBNetFr.TabIndex = 0;
		this.CHBNetFr.Text = "Plataforma de Trabajo para 'Windows'";
		this.CHBNetFr.UseVisualStyleBackColor = true;
		this.LExtension.AutoSize = true;
		this.LExtension.BackColor = System.Drawing.Color.Transparent;
		this.LExtension.ForeColor = System.Drawing.Color.DarkGray;
		System.Windows.Forms.Label lExtension = this.LExtension;
		location = new System.Drawing.Point(982, 649);
		lExtension.Location = location;
		this.LExtension.Name = "LExtension";
		System.Windows.Forms.Label lExtension2 = this.LExtension;
		size = new System.Drawing.Size(14, 13);
		lExtension2.Size = size;
		this.LExtension.TabIndex = 187;
		this.LExtension.Text = "B";
		this.LExtension.Visible = false;
		this.LEstadoInst.AutoSize = true;
		this.LEstadoInst.BackColor = System.Drawing.Color.Transparent;
		this.LEstadoInst.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lEstadoInst = this.LEstadoInst;
		location = new System.Drawing.Point(63, 300);
		lEstadoInst.Location = location;
		this.LEstadoInst.Name = "LEstadoInst";
		System.Windows.Forms.Label lEstadoInst2 = this.LEstadoInst;
		size = new System.Drawing.Size(182, 16);
		lEstadoInst2.Size = size;
		this.LEstadoInst.TabIndex = 1;
		this.LEstadoInst.Text = "Estado de la Instalación";
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
		this._BContinuar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bContinuar = this._BContinuar;
		location = new System.Drawing.Point(114, 568);
		bContinuar.Location = location;
		this._BContinuar.Name = "BContinuar";
		System.Windows.Forms.Button bContinuar2 = this._BContinuar;
		size = new System.Drawing.Size(76, 24);
		bContinuar2.Size = size;
		this._BContinuar.TabIndex = 74;
		this._BContinuar.Text = "Continuar";
		this._BContinuar.UseVisualStyleBackColor = true;
		this._BContinuar.Visible = false;
		this._BRayen.BackColor = System.Drawing.Color.Linen;
		System.Windows.Forms.Button bRayen = this._BRayen;
		location = new System.Drawing.Point(21, 605);
		bRayen.Location = location;
		this._BRayen.Name = "BRayen";
		System.Windows.Forms.Button bRayen2 = this._BRayen;
		size = new System.Drawing.Size(76, 28);
		bRayen2.Size = size;
		this._BRayen.TabIndex = 76;
		this._BRayen.Text = "Visor Rayen";
		this._BRayen.UseVisualStyleBackColor = false;
		this._BRayen.Visible = false;
		this.LEstado.AutoSize = true;
		this.LEstado.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lEstado = this.LEstado;
		location = new System.Drawing.Point(12, 329);
		lEstado.Location = location;
		this.LEstado.Name = "LEstado";
		System.Windows.Forms.Label lEstado2 = this.LEstado;
		size = new System.Drawing.Size(13, 13);
		lEstado2.Size = size;
		this.LEstado.TabIndex = 77;
		this.LEstado.Text = "?";
		this.LEstado.Visible = false;
		this.LAtencion.AutoSize = true;
		this.LAtencion.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lAtencion = this.LAtencion;
		location = new System.Drawing.Point(12, 350);
		lAtencion.Location = location;
		this.LAtencion.Name = "LAtencion";
		System.Windows.Forms.Label lAtencion2 = this.LAtencion;
		size = new System.Drawing.Size(22, 13);
		lAtencion2.Size = size;
		this.LAtencion.TabIndex = 78;
		this.LAtencion.Text = "SG";
		this.LAtencion.Visible = false;
		this.LWeb0.AutoSize = true;
		System.Windows.Forms.Label lWeb = this.LWeb0;
		location = new System.Drawing.Point(14, 599);
		lWeb.Location = location;
		this.LWeb0.Name = "LWeb0";
		System.Windows.Forms.Label lWeb2 = this.LWeb0;
		size = new System.Drawing.Size(13, 13);
		lWeb2.Size = size;
		this.LWeb0.TabIndex = 79;
		this.LWeb0.Text = "?";
		this.LWeb0.Visible = false;
		this.LWeb.AutoSize = true;
		System.Windows.Forms.Label lWeb3 = this.LWeb;
		location = new System.Drawing.Point(2, 551);
		lWeb3.Location = location;
		this.LWeb.Name = "LWeb";
		System.Windows.Forms.Label lWeb4 = this.LWeb;
		size = new System.Drawing.Size(13, 13);
		lWeb4.Size = size;
		this.LWeb.TabIndex = 80;
		this.LWeb.Text = "?";
		this.LWeb.Visible = false;
		this.LId.AutoSize = true;
		System.Windows.Forms.Label lId = this.LId;
		location = new System.Drawing.Point(129, 597);
		lId.Location = location;
		this.LId.Name = "LId";
		System.Windows.Forms.Label lId2 = this.LId;
		size = new System.Drawing.Size(13, 13);
		lId2.Size = size;
		this.LId.TabIndex = 81;
		this.LId.Text = "?";
		this.LId.Visible = false;
		this.PBLogo.Image = Nobel.My.Resources.Resources.allsys;
		System.Windows.Forms.PictureBox pBLogo = this.PBLogo;
		location = new System.Drawing.Point(2, 28);
		pBLogo.Location = location;
		this.PBLogo.Name = "PBLogo";
		System.Windows.Forms.PictureBox pBLogo2 = this.PBLogo;
		size = new System.Drawing.Size(301, 192);
		pBLogo2.Size = size;
		this.PBLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PBLogo.TabIndex = 82;
		this.PBLogo.TabStop = false;
		this.LIp.AutoSize = true;
		System.Windows.Forms.Label lIp = this.LIp;
		location = new System.Drawing.Point(148, 597);
		lIp.Location = location;
		this.LIp.Name = "LIp";
		System.Windows.Forms.Label lIp2 = this.LIp;
		size = new System.Drawing.Size(13, 13);
		lIp2.Size = size;
		this.LIp.TabIndex = 83;
		this.LIp.Text = "?";
		this.LIp.Visible = false;
		this.LSubD.AutoSize = true;
		System.Windows.Forms.Label lSubD = this.LSubD;
		location = new System.Drawing.Point(165, 597);
		lSubD.Location = location;
		this.LSubD.Name = "LSubD";
		System.Windows.Forms.Label lSubD2 = this.LSubD;
		size = new System.Drawing.Size(13, 13);
		lSubD2.Size = size;
		this.LSubD.TabIndex = 84;
		this.LSubD.Text = "?";
		this.LSubD.Visible = false;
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
		this.LVersion.AutoSize = true;
		System.Windows.Forms.Label lVersion = this.LVersion;
		location = new System.Drawing.Point(18, 202);
		lVersion.Location = location;
		this.LVersion.Name = "LVersion";
		System.Windows.Forms.Label lVersion2 = this.LVersion;
		size = new System.Drawing.Size(60, 13);
		lVersion2.Size = size;
		this.LVersion.TabIndex = 184;
		this.LVersion.Text = "1.0.9049 O";
		this.LVersion.Visible = false;
		this.LUsFtp.AutoSize = true;
		System.Windows.Forms.Label lUsFtp = this.LUsFtp;
		location = new System.Drawing.Point(141, 609);
		lUsFtp.Location = location;
		this.LUsFtp.Name = "LUsFtp";
		System.Windows.Forms.Label lUsFtp2 = this.LUsFtp;
		size = new System.Drawing.Size(13, 13);
		lUsFtp2.Size = size;
		this.LUsFtp.TabIndex = 185;
		this.LUsFtp.Text = "?";
		this.LUsFtp.Visible = false;
		this.LAcFtp.AutoSize = true;
		System.Windows.Forms.Label lAcFtp = this.LAcFtp;
		location = new System.Drawing.Point(177, 609);
		lAcFtp.Location = location;
		this.LAcFtp.Name = "LAcFtp";
		System.Windows.Forms.Label lAcFtp2 = this.LAcFtp;
		size = new System.Drawing.Size(13, 13);
		lAcFtp2.Size = size;
		this.LAcFtp.TabIndex = 186;
		this.LAcFtp.Text = "?";
		this.LAcFtp.Visible = false;
		this.PMenuP.BackColor = System.Drawing.Color.Transparent;
		this.PMenuP.Controls.Add(this.LExt);
		this.PMenuP.Controls.Add(this.LAlcance);
		this.PMenuP.Controls.Add(this._BAuditoria);
		this.PMenuP.Controls.Add(this.LSesion);
		this.PMenuP.Controls.Add(this.PNombre);
		this.PMenuP.Controls.Add(this.LTipo);
		this.PMenuP.Controls.Add(this._BSoporte);
		this.PMenuP.Controls.Add(this.LVersionNeo);
		this.PMenuP.Controls.Add(this._BFormatoR);
		this.PMenuP.Controls.Add(this.LVersion);
		this.PMenuP.Controls.Add(this.LSubD);
		this.PMenuP.Controls.Add(this._BDefinicionesS);
		this.PMenuP.Controls.Add(this.LIp);
		this.PMenuP.Controls.Add(this._BAyuda);
		this.PMenuP.Controls.Add(this._BCotizaciones);
		this.PMenuP.Controls.Add(this.LId);
		this.PMenuP.Controls.Add(this._BCitaciones);
		this.PMenuP.Controls.Add(this._BActualizaciones);
		this.PMenuP.Controls.Add(this.LSistema);
		this.PMenuP.Controls.Add(this._BMonitorC);
		this.PMenuP.Controls.Add(this.LWeb);
		this.PMenuP.Controls.Add(this._BRegistroC);
		this.PMenuP.Controls.Add(this._BConfiguracionA);
		this.PMenuP.Controls.Add(this._BPacientes);
		this.PMenuP.Controls.Add(this._BUsuarios);
		this.PMenuP.Controls.Add(this._BValorizacionP);
		this.PMenuP.Controls.Add(this._BRayen);
		this.PMenuP.Controls.Add(this._BDefinicionesP);
		this.PMenuP.Controls.Add(this._BDefinicionesE);
		this.PMenuP.Controls.Add(this._BDefinicionesC);
		this.PMenuP.Controls.Add(this._BDefinicionesA);
		this.PMenuP.Controls.Add(this._BDefinicionesB);
		this.PMenuP.Controls.Add(this._BFormatoL);
		this.PMenuP.Controls.Add(this._BFormatoE);
		this.PMenuP.Controls.Add(this._BFormatoP);
		this.PMenuP.Controls.Add(this._BFormatoI);
		this.PMenuP.Controls.Add(this._BConfiguracionL);
		this.PMenuP.Controls.Add(this._BConfiguracionG);
		this.PMenuP.Controls.Add(this._BControlCalidad);
		this.PMenuP.Controls.Add(this._BEstadisticaV);
		this.PMenuP.Controls.Add(this._BEstadisticaE);
		this.PMenuP.Controls.Add(this._BEstadisticaG);
		this.PMenuP.Controls.Add(this._BIntercambios);
		this.PMenuP.Controls.Add(this._BRespaldos);
		this.PMenuP.Controls.Add(this._BTransferencias);
		this.PMenuP.Controls.Add(this._BRutinaAtencion);
		this.PMenuP.Controls.Add(this._BRecepcionM);
		this.PMenuP.Controls.Add(this._BTomaM);
		this.PMenuP.Controls.Add(this._BSalida);
		this.PMenuP.Controls.Add(this._BCierreSesion);
		this.PMenuP.Controls.Add(this._BInicioSesion);
		System.Windows.Forms.Panel pMenuP = this.PMenuP;
		location = new System.Drawing.Point(12, 28);
		pMenuP.Location = location;
		this.PMenuP.Name = "PMenuP";
		System.Windows.Forms.Panel pMenuP2 = this.PMenuP;
		size = new System.Drawing.Size(984, 649);
		pMenuP2.Size = size;
		this.PMenuP.TabIndex = 189;
		this.LExt.AutoSize = true;
		System.Windows.Forms.Label lExt = this.LExt;
		location = new System.Drawing.Point(52, 635);
		lExt.Location = location;
		this.LExt.Name = "LExt";
		System.Windows.Forms.Label lExt2 = this.LExt;
		size = new System.Drawing.Size(10, 13);
		lExt2.Size = size;
		this.LExt.TabIndex = 203;
		this.LExt.Text = "-";
		this.LExt.Visible = false;
		this.LAlcance.AutoSize = true;
		System.Windows.Forms.Label lAlcance = this.LAlcance;
		location = new System.Drawing.Point(639, 634);
		lAlcance.Location = location;
		this.LAlcance.Name = "LAlcance";
		System.Windows.Forms.Label lAlcance2 = this.LAlcance;
		size = new System.Drawing.Size(13, 13);
		lAlcance2.Size = size;
		this.LAlcance.TabIndex = 202;
		this.LAlcance.Text = "?";
		this.LAlcance.Visible = false;
		this._BAuditoria.BackColor = System.Drawing.Color.MistyRose;
		this._BAuditoria.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BAuditoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BAuditoria.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAuditoria = this._BAuditoria;
		location = new System.Drawing.Point(60, 453);
		bAuditoria.Location = location;
		this._BAuditoria.Name = "BAuditoria";
		System.Windows.Forms.Button bAuditoria2 = this._BAuditoria;
		size = new System.Drawing.Size(128, 44);
		bAuditoria2.Size = size;
		this._BAuditoria.TabIndex = 201;
		this._BAuditoria.Text = "Registro de Sesiones";
		this._BAuditoria.UseVisualStyleBackColor = false;
		this._BAuditoria.Visible = false;
		System.Windows.Forms.Label lSesion = this.LSesion;
		location = new System.Drawing.Point(503, 636);
		lSesion.Location = location;
		this.LSesion.Name = "LSesion";
		System.Windows.Forms.Label lSesion2 = this.LSesion;
		size = new System.Drawing.Size(61, 13);
		lSesion2.Size = size;
		this.LSesion.TabIndex = 200;
		this.LSesion.Text = "?";
		this.LSesion.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.LSesion.Visible = false;
		this.PNombre.Controls.Add(this.Label22);
		this.PNombre.Controls.Add(this.Label12);
		this.PNombre.Controls.Add(this.Label16);
		System.Windows.Forms.Panel pNombre = this.PNombre;
		location = new System.Drawing.Point(823, 587);
		pNombre.Location = location;
		this.PNombre.Name = "PNombre";
		System.Windows.Forms.Panel pNombre2 = this.PNombre;
		size = new System.Drawing.Size(160, 61);
		pNombre2.Size = size;
		this.PNombre.TabIndex = 58;
		this.PNombre.Visible = false;
		this.Label22.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Comic Sans MS", 15.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label22.ForeColor = System.Drawing.Color.Maroon;
		System.Windows.Forms.Label label33 = this.Label22;
		location = new System.Drawing.Point(31, -1);
		label33.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label34 = this.Label22;
		size = new System.Drawing.Size(129, 29);
		label34.Size = size;
		this.Label22.TabIndex = 0;
		this.Label22.Text = "Neo Lab 2.0";
		this.Label12.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Comic Sans MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label35 = this.Label12;
		location = new System.Drawing.Point(22, 45);
		label35.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label36 = this.Label12;
		size = new System.Drawing.Size(133, 15);
		label36.Size = size;
		this.Label12.TabIndex = 2;
		this.Label12.Text = "Derechos Reservados (c)";
		this.Label16.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Comic Sans MS", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label16.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label37 = this.Label16;
		location = new System.Drawing.Point(4, 26);
		label37.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label38 = this.Label16;
		size = new System.Drawing.Size(153, 21);
		label38.Size = size;
		this.Label16.TabIndex = 1;
		this.Label16.Text = "PracSys 2012/2019";
		this.LTipo.AutoSize = true;
		System.Windows.Forms.Label lTipo = this.LTipo;
		location = new System.Drawing.Point(84, 634);
		lTipo.Location = location;
		this.LTipo.Name = "LTipo";
		System.Windows.Forms.Label lTipo2 = this.LTipo;
		size = new System.Drawing.Size(13, 13);
		lTipo2.Size = size;
		this.LTipo.TabIndex = 199;
		this.LTipo.Text = "L";
		this.LTipo.Visible = false;
		this._BSoporte.BackColor = System.Drawing.Color.AliceBlue;
		this._BSoporte.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BSoporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BSoporte.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSoporte = this._BSoporte;
		location = new System.Drawing.Point(800, 30);
		bSoporte.Location = location;
		this._BSoporte.Name = "BSoporte";
		System.Windows.Forms.Button bSoporte2 = this._BSoporte;
		size = new System.Drawing.Size(128, 44);
		bSoporte2.Size = size;
		this._BSoporte.TabIndex = 198;
		this._BSoporte.Text = "Soporte";
		this._BSoporte.UseVisualStyleBackColor = false;
		this._BSoporte.Visible = false;
		this.LVersionNeo.AutoSize = true;
		System.Windows.Forms.Label lVersionNeo = this.LVersionNeo;
		location = new System.Drawing.Point(82, 202);
		lVersionNeo.Location = location;
		this.LVersionNeo.Name = "LVersionNeo";
		System.Windows.Forms.Label lVersionNeo2 = this.LVersionNeo;
		size = new System.Drawing.Size(49, 13);
		lVersionNeo2.Size = size;
		this.LVersionNeo.TabIndex = 197;
		this.LVersionNeo.Text = "2.0.1091";
		this.LVersionNeo.Visible = false;
		this._BFormatoR.BackColor = System.Drawing.Color.AntiqueWhite;
		this._BFormatoR.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BFormatoR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BFormatoR.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFormatoR = this._BFormatoR;
		location = new System.Drawing.Point(430, 312);
		bFormatoR.Location = location;
		this._BFormatoR.Name = "BFormatoR";
		System.Windows.Forms.Button bFormatoR2 = this._BFormatoR;
		size = new System.Drawing.Size(128, 44);
		bFormatoR2.Size = size;
		this._BFormatoR.TabIndex = 196;
		this._BFormatoR.Text = "Formato de Recibos";
		this._BFormatoR.UseVisualStyleBackColor = false;
		this._BFormatoR.Visible = false;
		this._BDefinicionesS.BackColor = System.Drawing.Color.Cornsilk;
		this._BDefinicionesS.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesS.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesS = this._BDefinicionesS;
		location = new System.Drawing.Point(615, 171);
		bDefinicionesS.Location = location;
		this._BDefinicionesS.Name = "BDefinicionesS";
		System.Windows.Forms.Button bDefinicionesS2 = this._BDefinicionesS;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesS2.Size = size;
		this._BDefinicionesS.TabIndex = 195;
		this._BDefinicionesS.Text = "Definiciones Complementarias";
		this._BDefinicionesS.UseVisualStyleBackColor = false;
		this._BDefinicionesS.Visible = false;
		this._BAyuda.BackColor = System.Drawing.Color.LightCyan;
		this._BAyuda.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BAyuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BAyuda.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAyuda = this._BAyuda;
		location = new System.Drawing.Point(800, 500);
		bAyuda.Location = location;
		this._BAyuda.Name = "BAyuda";
		System.Windows.Forms.Button bAyuda2 = this._BAyuda;
		size = new System.Drawing.Size(128, 44);
		bAyuda2.Size = size;
		this._BAyuda.TabIndex = 194;
		this._BAyuda.Text = "Ayuda";
		this._BAyuda.UseVisualStyleBackColor = false;
		this._BAyuda.Visible = false;
		this._BCotizaciones.BackColor = System.Drawing.Color.SeaShell;
		this._BCotizaciones.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BCotizaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BCotizaciones.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCotizaciones = this._BCotizaciones;
		location = new System.Drawing.Point(245, 30);
		bCotizaciones.Location = location;
		this._BCotizaciones.Name = "BCotizaciones";
		System.Windows.Forms.Button bCotizaciones2 = this._BCotizaciones;
		size = new System.Drawing.Size(128, 44);
		bCotizaciones2.Size = size;
		this._BCotizaciones.TabIndex = 193;
		this._BCotizaciones.Text = "Cotizaciones";
		this._BCotizaciones.UseVisualStyleBackColor = false;
		this._BCotizaciones.Visible = false;
		this._BCitaciones.BackColor = System.Drawing.Color.SeaShell;
		this._BCitaciones.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BCitaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BCitaciones.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCitaciones = this._BCitaciones;
		location = new System.Drawing.Point(245, 77);
		bCitaciones.Location = location;
		this._BCitaciones.Name = "BCitaciones";
		System.Windows.Forms.Button bCitaciones2 = this._BCitaciones;
		size = new System.Drawing.Size(128, 44);
		bCitaciones2.Size = size;
		this._BCitaciones.TabIndex = 192;
		this._BCitaciones.Text = "Citaciones (Agendamiento)";
		this._BCitaciones.UseVisualStyleBackColor = false;
		this._BCitaciones.Visible = false;
		this._BActualizaciones.BackColor = System.Drawing.Color.AliceBlue;
		this._BActualizaciones.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BActualizaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BActualizaciones.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bActualizaciones = this._BActualizaciones;
		location = new System.Drawing.Point(60, 500);
		bActualizaciones.Location = location;
		this._BActualizaciones.Name = "BActualizaciones";
		System.Windows.Forms.Button bActualizaciones2 = this._BActualizaciones;
		size = new System.Drawing.Size(128, 44);
		bActualizaciones2.Size = size;
		this._BActualizaciones.TabIndex = 191;
		this._BActualizaciones.Text = "Actualizaciones";
		this._BActualizaciones.UseVisualStyleBackColor = false;
		this._BActualizaciones.Visible = false;
		this.LSistema.AutoSize = true;
		System.Windows.Forms.Label lSistema = this.LSistema;
		location = new System.Drawing.Point(6, 635);
		lSistema.Location = location;
		this.LSistema.Name = "LSistema";
		System.Windows.Forms.Label lSistema2 = this.LSistema;
		size = new System.Drawing.Size(39, 13);
		lSistema2.Size = size;
		this.LSistema.TabIndex = 190;
		this.LSistema.Text = "neolab";
		this.LSistema.Visible = false;
		this._BMonitorC.BackColor = System.Drawing.Color.LavenderBlush;
		this._BMonitorC.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BMonitorC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BMonitorC.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMonitorC = this._BMonitorC;
		location = new System.Drawing.Point(800, 171);
		bMonitorC.Location = location;
		this._BMonitorC.Name = "BMonitorC";
		System.Windows.Forms.Button bMonitorC2 = this._BMonitorC;
		size = new System.Drawing.Size(128, 44);
		bMonitorC2.Size = size;
		this._BMonitorC.TabIndex = 29;
		this._BMonitorC.Text = "Monitor de Comunicaciones";
		this._BMonitorC.UseVisualStyleBackColor = false;
		this._BMonitorC.Visible = false;
		this._BRegistroC.BackColor = System.Drawing.Color.LavenderBlush;
		this._BRegistroC.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BRegistroC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BRegistroC.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._BRegistroC.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button bRegistroC = this._BRegistroC;
		location = new System.Drawing.Point(800, 124);
		bRegistroC.Location = location;
		this._BRegistroC.Name = "BRegistroC";
		System.Windows.Forms.Button bRegistroC2 = this._BRegistroC;
		size = new System.Drawing.Size(128, 44);
		bRegistroC2.Size = size;
		this._BRegistroC.TabIndex = 28;
		this._BRegistroC.Text = "Registro de Comunicaciones";
		this._BRegistroC.UseVisualStyleBackColor = false;
		this._BRegistroC.Visible = false;
		this._BConfiguracionA.BackColor = System.Drawing.Color.LavenderBlush;
		this._BConfiguracionA.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BConfiguracionA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BConfiguracionA.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConfiguracionA = this._BConfiguracionA;
		location = new System.Drawing.Point(800, 77);
		bConfiguracionA.Location = location;
		this._BConfiguracionA.Name = "BConfiguracionA";
		System.Windows.Forms.Button bConfiguracionA2 = this._BConfiguracionA;
		size = new System.Drawing.Size(128, 44);
		bConfiguracionA2.Size = size;
		this._BConfiguracionA.TabIndex = 27;
		this._BConfiguracionA.Text = "Configuración de AutoAnalizadores";
		this._BConfiguracionA.UseVisualStyleBackColor = false;
		this._BConfiguracionA.Visible = false;
		this._BPacientes.BackColor = System.Drawing.Color.LemonChiffon;
		this._BPacientes.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BPacientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BPacientes.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPacientes = this._BPacientes;
		location = new System.Drawing.Point(615, 500);
		bPacientes.Location = location;
		this._BPacientes.Name = "BPacientes";
		System.Windows.Forms.Button bPacientes2 = this._BPacientes;
		size = new System.Drawing.Size(128, 44);
		bPacientes2.Size = size;
		this._BPacientes.TabIndex = 26;
		this._BPacientes.Text = "Definición de Pacientes";
		this._BPacientes.UseVisualStyleBackColor = false;
		this._BPacientes.Visible = false;
		this._BUsuarios.BackColor = System.Drawing.Color.LemonChiffon;
		this._BUsuarios.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BUsuarios.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bUsuarios = this._BUsuarios;
		location = new System.Drawing.Point(615, 453);
		bUsuarios.Location = location;
		this._BUsuarios.Name = "BUsuarios";
		System.Windows.Forms.Button bUsuarios2 = this._BUsuarios;
		size = new System.Drawing.Size(128, 44);
		bUsuarios2.Size = size;
		this._BUsuarios.TabIndex = 25;
		this._BUsuarios.Text = "Definición de Usuarios";
		this._BUsuarios.UseVisualStyleBackColor = false;
		this._BUsuarios.Visible = false;
		this._BValorizacionP.BackColor = System.Drawing.Color.Azure;
		this._BValorizacionP.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BValorizacionP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BValorizacionP.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bValorizacionP = this._BValorizacionP;
		location = new System.Drawing.Point(615, 359);
		bValorizacionP.Location = location;
		this._BValorizacionP.Name = "BValorizacionP";
		System.Windows.Forms.Button bValorizacionP2 = this._BValorizacionP;
		size = new System.Drawing.Size(128, 44);
		bValorizacionP2.Size = size;
		this._BValorizacionP.TabIndex = 24;
		this._BValorizacionP.Text = "Valorización de Prestaciones";
		this._BValorizacionP.UseVisualStyleBackColor = false;
		this._BValorizacionP.Visible = false;
		this._BDefinicionesP.BackColor = System.Drawing.Color.Azure;
		this._BDefinicionesP.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesP.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesP = this._BDefinicionesP;
		location = new System.Drawing.Point(615, 312);
		bDefinicionesP.Location = location;
		this._BDefinicionesP.Name = "BDefinicionesP";
		System.Windows.Forms.Button bDefinicionesP2 = this._BDefinicionesP;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesP2.Size = size;
		this._BDefinicionesP.TabIndex = 23;
		this._BDefinicionesP.Text = "Definición de Prestaciones";
		this._BDefinicionesP.UseVisualStyleBackColor = false;
		this._BDefinicionesP.Visible = false;
		this._BDefinicionesE.BackColor = System.Drawing.Color.Cornsilk;
		this._BDefinicionesE.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesE.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesE = this._BDefinicionesE;
		location = new System.Drawing.Point(615, 218);
		bDefinicionesE.Location = location;
		this._BDefinicionesE.Name = "BDefinicionesE";
		System.Windows.Forms.Button bDefinicionesE2 = this._BDefinicionesE;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesE2.Size = size;
		this._BDefinicionesE.TabIndex = 22;
		this._BDefinicionesE.Text = "Definiciones de Elementos de Costos";
		this._BDefinicionesE.UseVisualStyleBackColor = false;
		this._BDefinicionesE.Visible = false;
		this._BDefinicionesC.BackColor = System.Drawing.Color.Cornsilk;
		this._BDefinicionesC.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesC.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesC = this._BDefinicionesC;
		location = new System.Drawing.Point(615, 77);
		bDefinicionesC.Location = location;
		this._BDefinicionesC.Name = "BDefinicionesC";
		System.Windows.Forms.Button bDefinicionesC2 = this._BDefinicionesC;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesC2.Size = size;
		this._BDefinicionesC.TabIndex = 21;
		this._BDefinicionesC.Text = "Definiciones Constituyentes";
		this._BDefinicionesC.UseVisualStyleBackColor = false;
		this._BDefinicionesC.Visible = false;
		this._BDefinicionesA.BackColor = System.Drawing.Color.Cornsilk;
		this._BDefinicionesA.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesA.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesA = this._BDefinicionesA;
		location = new System.Drawing.Point(615, 124);
		bDefinicionesA.Location = location;
		this._BDefinicionesA.Name = "BDefinicionesA";
		System.Windows.Forms.Button bDefinicionesA2 = this._BDefinicionesA;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesA2.Size = size;
		this._BDefinicionesA.TabIndex = 20;
		this._BDefinicionesA.Text = "Definiciones Adicionales";
		this._BDefinicionesA.UseVisualStyleBackColor = false;
		this._BDefinicionesA.Visible = false;
		this._BDefinicionesB.BackColor = System.Drawing.Color.Cornsilk;
		this._BDefinicionesB.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BDefinicionesB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BDefinicionesB.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bDefinicionesB = this._BDefinicionesB;
		location = new System.Drawing.Point(615, 30);
		bDefinicionesB.Location = location;
		this._BDefinicionesB.Name = "BDefinicionesB";
		System.Windows.Forms.Button bDefinicionesB2 = this._BDefinicionesB;
		size = new System.Drawing.Size(128, 44);
		bDefinicionesB2.Size = size;
		this._BDefinicionesB.TabIndex = 19;
		this._BDefinicionesB.Text = "Definiciones Básicas";
		this._BDefinicionesB.UseVisualStyleBackColor = false;
		this._BDefinicionesB.Visible = false;
		this._BFormatoL.BackColor = System.Drawing.Color.AntiqueWhite;
		this._BFormatoL.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BFormatoL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BFormatoL.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFormatoL = this._BFormatoL;
		location = new System.Drawing.Point(430, 265);
		bFormatoL.Location = location;
		this._BFormatoL.Name = "BFormatoL";
		System.Windows.Forms.Button bFormatoL2 = this._BFormatoL;
		size = new System.Drawing.Size(128, 44);
		bFormatoL2.Size = size;
		this._BFormatoL.TabIndex = 18;
		this._BFormatoL.Text = "Formato de Listados";
		this._BFormatoL.UseVisualStyleBackColor = false;
		this._BFormatoL.Visible = false;
		this._BFormatoE.BackColor = System.Drawing.Color.AntiqueWhite;
		this._BFormatoE.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BFormatoE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BFormatoE.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFormatoE = this._BFormatoE;
		location = new System.Drawing.Point(430, 359);
		bFormatoE.Location = location;
		this._BFormatoE.Name = "BFormatoE";
		System.Windows.Forms.Button bFormatoE2 = this._BFormatoE;
		size = new System.Drawing.Size(128, 44);
		bFormatoE2.Size = size;
		this._BFormatoE.TabIndex = 17;
		this._BFormatoE.Text = "Formato de Etiquetas";
		this._BFormatoE.UseVisualStyleBackColor = false;
		this._BFormatoE.Visible = false;
		this._BFormatoP.BackColor = System.Drawing.Color.AntiqueWhite;
		this._BFormatoP.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BFormatoP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BFormatoP.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFormatoP = this._BFormatoP;
		location = new System.Drawing.Point(430, 218);
		bFormatoP.Location = location;
		this._BFormatoP.Name = "BFormatoP";
		System.Windows.Forms.Button bFormatoP2 = this._BFormatoP;
		size = new System.Drawing.Size(128, 44);
		bFormatoP2.Size = size;
		this._BFormatoP.TabIndex = 16;
		this._BFormatoP.Text = "Formato de Planillas";
		this._BFormatoP.UseVisualStyleBackColor = false;
		this._BFormatoP.Visible = false;
		this._BFormatoI.BackColor = System.Drawing.Color.AntiqueWhite;
		this._BFormatoI.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BFormatoI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BFormatoI.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFormatoI = this._BFormatoI;
		location = new System.Drawing.Point(430, 171);
		bFormatoI.Location = location;
		this._BFormatoI.Name = "BFormatoI";
		System.Windows.Forms.Button bFormatoI2 = this._BFormatoI;
		size = new System.Drawing.Size(128, 44);
		bFormatoI2.Size = size;
		this._BFormatoI.TabIndex = 15;
		this._BFormatoI.Text = "Formato de Informes";
		this._BFormatoI.UseVisualStyleBackColor = false;
		this._BFormatoI.Visible = false;
		this._BConfiguracionL.BackColor = System.Drawing.Color.MintCream;
		this._BConfiguracionL.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BConfiguracionL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BConfiguracionL.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConfiguracionL = this._BConfiguracionL;
		location = new System.Drawing.Point(430, 77);
		bConfiguracionL.Location = location;
		this._BConfiguracionL.Name = "BConfiguracionL";
		System.Windows.Forms.Button bConfiguracionL2 = this._BConfiguracionL;
		size = new System.Drawing.Size(128, 44);
		bConfiguracionL2.Size = size;
		this._BConfiguracionL.TabIndex = 14;
		this._BConfiguracionL.Text = "Configuración Local";
		this._BConfiguracionL.UseVisualStyleBackColor = false;
		this._BConfiguracionL.Visible = false;
		this._BConfiguracionG.BackColor = System.Drawing.Color.MintCream;
		this._BConfiguracionG.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BConfiguracionG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BConfiguracionG.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConfiguracionG = this._BConfiguracionG;
		location = new System.Drawing.Point(430, 30);
		bConfiguracionG.Location = location;
		this._BConfiguracionG.Name = "BConfiguracionG";
		System.Windows.Forms.Button bConfiguracionG2 = this._BConfiguracionG;
		size = new System.Drawing.Size(128, 44);
		bConfiguracionG2.Size = size;
		this._BConfiguracionG.TabIndex = 13;
		this._BConfiguracionG.Text = "Configuración Global";
		this._BConfiguracionG.UseVisualStyleBackColor = false;
		this._BConfiguracionG.Visible = false;
		this._BControlCalidad.BackColor = System.Drawing.Color.PaleTurquoise;
		this._BControlCalidad.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BControlCalidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BControlCalidad.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bControlCalidad = this._BControlCalidad;
		location = new System.Drawing.Point(245, 500);
		bControlCalidad.Location = location;
		this._BControlCalidad.Name = "BControlCalidad";
		System.Windows.Forms.Button bControlCalidad2 = this._BControlCalidad;
		size = new System.Drawing.Size(128, 44);
		bControlCalidad2.Size = size;
		this._BControlCalidad.TabIndex = 12;
		this._BControlCalidad.Text = "Control de Calidad";
		this._BControlCalidad.UseVisualStyleBackColor = false;
		this._BControlCalidad.Visible = false;
		this._BEstadisticaV.BackColor = System.Drawing.Color.Honeydew;
		this._BEstadisticaV.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BEstadisticaV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BEstadisticaV.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEstadisticaV = this._BEstadisticaV;
		location = new System.Drawing.Point(245, 453);
		bEstadisticaV.Location = location;
		this._BEstadisticaV.Name = "BEstadisticaV";
		System.Windows.Forms.Button bEstadisticaV2 = this._BEstadisticaV;
		size = new System.Drawing.Size(128, 44);
		bEstadisticaV2.Size = size;
		this._BEstadisticaV.TabIndex = 11;
		this._BEstadisticaV.Text = "Estadística Valorizada";
		this._BEstadisticaV.UseVisualStyleBackColor = false;
		this._BEstadisticaV.Visible = false;
		this._BEstadisticaE.BackColor = System.Drawing.Color.Honeydew;
		this._BEstadisticaE.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BEstadisticaE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BEstadisticaE.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEstadisticaE = this._BEstadisticaE;
		location = new System.Drawing.Point(245, 406);
		bEstadisticaE.Location = location;
		this._BEstadisticaE.Name = "BEstadisticaE";
		System.Windows.Forms.Button bEstadisticaE2 = this._BEstadisticaE;
		size = new System.Drawing.Size(128, 44);
		bEstadisticaE2.Size = size;
		this._BEstadisticaE.TabIndex = 10;
		this._BEstadisticaE.Text = "Estadística Específica";
		this._BEstadisticaE.UseVisualStyleBackColor = false;
		this._BEstadisticaE.Visible = false;
		this._BEstadisticaG.BackColor = System.Drawing.Color.Honeydew;
		this._BEstadisticaG.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BEstadisticaG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BEstadisticaG.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEstadisticaG = this._BEstadisticaG;
		location = new System.Drawing.Point(245, 359);
		bEstadisticaG.Location = location;
		this._BEstadisticaG.Name = "BEstadisticaG";
		System.Windows.Forms.Button bEstadisticaG2 = this._BEstadisticaG;
		size = new System.Drawing.Size(128, 44);
		bEstadisticaG2.Size = size;
		this._BEstadisticaG.TabIndex = 9;
		this._BEstadisticaG.Text = "Estadística General";
		this._BEstadisticaG.UseVisualStyleBackColor = false;
		this._BEstadisticaG.Visible = false;
		this._BIntercambios.BackColor = System.Drawing.Color.Beige;
		this._BIntercambios.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BIntercambios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BIntercambios.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bIntercambios = this._BIntercambios;
		location = new System.Drawing.Point(800, 406);
		bIntercambios.Location = location;
		this._BIntercambios.Name = "BIntercambios";
		System.Windows.Forms.Button bIntercambios2 = this._BIntercambios;
		size = new System.Drawing.Size(128, 44);
		bIntercambios2.Size = size;
		this._BIntercambios.TabIndex = 8;
		this._BIntercambios.Text = "Intercambios";
		this._BIntercambios.UseVisualStyleBackColor = false;
		this._BIntercambios.Visible = false;
		this._BRespaldos.BackColor = System.Drawing.Color.Beige;
		this._BRespaldos.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BRespaldos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BRespaldos.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRespaldos = this._BRespaldos;
		location = new System.Drawing.Point(800, 359);
		bRespaldos.Location = location;
		this._BRespaldos.Name = "BRespaldos";
		System.Windows.Forms.Button bRespaldos2 = this._BRespaldos;
		size = new System.Drawing.Size(128, 44);
		bRespaldos2.Size = size;
		this._BRespaldos.TabIndex = 7;
		this._BRespaldos.Text = "Respaldos";
		this._BRespaldos.UseVisualStyleBackColor = false;
		this._BRespaldos.Visible = false;
		this._BTransferencias.BackColor = System.Drawing.Color.Beige;
		this._BTransferencias.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BTransferencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BTransferencias.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bTransferencias = this._BTransferencias;
		location = new System.Drawing.Point(800, 312);
		bTransferencias.Location = location;
		this._BTransferencias.Name = "BTransferencias";
		System.Windows.Forms.Button bTransferencias2 = this._BTransferencias;
		size = new System.Drawing.Size(128, 44);
		bTransferencias2.Size = size;
		this._BTransferencias.TabIndex = 6;
		this._BTransferencias.Text = "Transferencias";
		this._BTransferencias.UseVisualStyleBackColor = false;
		this._BTransferencias.Visible = false;
		this._BRutinaAtencion.BackColor = System.Drawing.Color.Khaki;
		this._BRutinaAtencion.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BRutinaAtencion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BRutinaAtencion.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutinaAtencion = this._BRutinaAtencion;
		location = new System.Drawing.Point(245, 265);
		bRutinaAtencion.Location = location;
		this._BRutinaAtencion.Name = "BRutinaAtencion";
		System.Windows.Forms.Button bRutinaAtencion2 = this._BRutinaAtencion;
		size = new System.Drawing.Size(128, 44);
		bRutinaAtencion2.Size = size;
		this._BRutinaAtencion.TabIndex = 5;
		this._BRutinaAtencion.Text = "Atención de Rutina";
		this._BRutinaAtencion.UseVisualStyleBackColor = false;
		this._BRutinaAtencion.Visible = false;
		this._BRecepcionM.BackColor = System.Drawing.Color.LightYellow;
		this._BRecepcionM.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BRecepcionM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BRecepcionM.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecepcionM = this._BRecepcionM;
		location = new System.Drawing.Point(245, 218);
		bRecepcionM.Location = location;
		this._BRecepcionM.Name = "BRecepcionM";
		System.Windows.Forms.Button bRecepcionM2 = this._BRecepcionM;
		size = new System.Drawing.Size(128, 44);
		bRecepcionM2.Size = size;
		this._BRecepcionM.TabIndex = 4;
		this._BRecepcionM.Text = "Recepción de Muestras";
		this._BRecepcionM.UseVisualStyleBackColor = false;
		this._BRecepcionM.Visible = false;
		this._BTomaM.BackColor = System.Drawing.Color.LightYellow;
		this._BTomaM.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BTomaM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BTomaM.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bTomaM = this._BTomaM;
		location = new System.Drawing.Point(245, 171);
		bTomaM.Location = location;
		this._BTomaM.Name = "BTomaM";
		System.Windows.Forms.Button bTomaM2 = this._BTomaM;
		size = new System.Drawing.Size(128, 44);
		bTomaM2.Size = size;
		this._BTomaM.TabIndex = 3;
		this._BTomaM.Text = "Toma de Muestras";
		this._BTomaM.UseVisualStyleBackColor = false;
		this._BTomaM.Visible = false;
		this._BSalida.BackColor = System.Drawing.Color.Lavender;
		this._BSalida.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BSalida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BSalida.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSalida = this._BSalida;
		location = new System.Drawing.Point(60, 124);
		bSalida.Location = location;
		this._BSalida.Name = "BSalida";
		System.Windows.Forms.Button bSalida2 = this._BSalida;
		size = new System.Drawing.Size(128, 44);
		bSalida2.Size = size;
		this._BSalida.TabIndex = 2;
		this._BSalida.Text = "Salida";
		this._BSalida.UseVisualStyleBackColor = false;
		this._BSalida.Visible = false;
		this._BCierreSesion.BackColor = System.Drawing.Color.Lavender;
		this._BCierreSesion.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BCierreSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BCierreSesion.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCierreSesion = this._BCierreSesion;
		location = new System.Drawing.Point(60, 77);
		bCierreSesion.Location = location;
		this._BCierreSesion.Name = "BCierreSesion";
		System.Windows.Forms.Button bCierreSesion2 = this._BCierreSesion;
		size = new System.Drawing.Size(128, 44);
		bCierreSesion2.Size = size;
		this._BCierreSesion.TabIndex = 1;
		this._BCierreSesion.Text = "Cierre de Sesión";
		this._BCierreSesion.UseVisualStyleBackColor = false;
		this._BCierreSesion.Visible = false;
		this._BInicioSesion.BackColor = System.Drawing.Color.Lavender;
		this._BInicioSesion.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
		this._BInicioSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BInicioSesion.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._BInicioSesion.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button bInicioSesion = this._BInicioSesion;
		location = new System.Drawing.Point(60, 30);
		bInicioSesion.Location = location;
		this._BInicioSesion.Name = "BInicioSesion";
		System.Windows.Forms.Button bInicioSesion2 = this._BInicioSesion;
		size = new System.Drawing.Size(128, 44);
		bInicioSesion2.Size = size;
		this._BInicioSesion.TabIndex = 0;
		this._BInicioSesion.Text = "Inicio de Sesión";
		this._BInicioSesion.UseVisualStyleBackColor = false;
		this._BInicioSesion.Visible = false;
		this.CHDebug.AutoSize = true;
		System.Windows.Forms.CheckBox cHDebug = this.CHDebug;
		location = new System.Drawing.Point(1, 664);
		cHDebug.Location = location;
		this.CHDebug.Name = "CHDebug";
		System.Windows.Forms.CheckBox cHDebug2 = this.CHDebug;
		size = new System.Drawing.Size(15, 14);
		cHDebug2.Size = size;
		this.CHDebug.TabIndex = 197;
		this.CHDebug.UseVisualStyleBackColor = true;
		this.CHDebug.Visible = false;
		this.TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this.TSMIPrestacionesDef;
		size = new System.Drawing.Size(137, 22);
		tSMIPrestacionesDef.Size = size;
		this.TSMIPrestacionesDef.Text = "Definición";
		this.TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this.TSMIPrestacionesVal;
		size = new System.Drawing.Size(137, 22);
		tSMIPrestacionesVal.Size = size;
		this.TSMIPrestacionesVal.Text = "Valorización";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GBEstacion);
		this.Controls.Add(this.CHDebug);
		this.Controls.Add(this.LExtension);
		this.Controls.Add(this.LAcFtp);
		this.Controls.Add(this.LUsFtp);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.PBLogo);
		this.Controls.Add(this.LWeb0);
		this.Controls.Add(this.LAtencion);
		this.Controls.Add(this.LEstado);
		this.Controls.Add(this._BContinuar);
		this.Controls.Add(this.LEstadoInst);
		this.Controls.Add(this.PanelInst);
		this.Controls.Add(this.GBUsuario);
		this.Controls.Add(this.GBBase);
		this.Controls.Add(this.LUnidad);
		this.Controls.Add(this._LCliente);
		this.Controls.Add(this.GBLicencia);
		this.Controls.Add(this.LPerfil);
		this.Controls.Add(this.LServidor);
		this.Controls.Add(this.GBSesion);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Panel);
		this.Controls.Add(this.PMenuP);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.Name = "Menu00_Base";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "[Menú Principal]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GBSesion.ResumeLayout(false);
		this.GBSesion.PerformLayout();
		this.Panel.ResumeLayout(false);
		this.Panel.PerformLayout();
		this.GBLicencia.ResumeLayout(false);
		this.GBLicencia.PerformLayout();
		this.GBBase.ResumeLayout(false);
		this.GBBase.PerformLayout();
		this.GBEstacion.ResumeLayout(false);
		this.GBEstacion.PerformLayout();
		this.GBUsuario.ResumeLayout(false);
		this.GBUsuario.PerformLayout();
		this.PanelInst.ResumeLayout(false);
		this.PanelInst.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PBLogo).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.PMenuP.ResumeLayout(false);
		this.PMenuP.PerformLayout();
		this.PNombre.ResumeLayout(false);
		this.PNombre.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Base_Load(object sender, EventArgs e)
	{
		oClass = new Class1();
		oClass.Comenzar(this);
		int num = Screen.PrimaryScreen.Bounds.Width;
		int num2 = Screen.PrimaryScreen.Bounds.Height;
		if ((num < 1024) | (num2 < 768))
		{
			MessageBox.Show("La Resolución actual de Pantalla es de " + num + " por " + num2 + " pixeles.\r\rEl Sistema requiere 1024 por 768 o superior!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			string text = Interaction.Command();
			if (Operators.CompareString(LExt.Text, "-", TextCompare: false) != 0)
			{
				text = LExt.Text;
			}
			version = LVersion.Text;
			MSPrincipal.Visible = true;
			OcultarBotones();
			Text = "A L L S Y S N E T    " + version + "    [Menú de Ingreso]";
			ruta = LUnidad.Text + ":\\nobel1.0";
			archivo = "data.lab";
			archivo2 = "nobel.lab";
			if (Operators.CompareString(LExt.Text, "-", TextCompare: false) != 0)
			{
				archivo2 = "nobel" + LExt.Text + ".lab";
			}
			archivoa = "nobel.txt";
			archivow = "nobel.web";
			archivon = "id.lab";
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				archivo2 = "nobel" + text + ".lab";
			}
			if (!Directory.Exists("c:\\nobel1.0\\conexiones"))
			{
				Directory.CreateDirectory("c:\\nobel1.0\\conexiones");
			}
			if (!Directory.Exists("c:\\nobel1.0\\informes"))
			{
				Directory.CreateDirectory("c:\\nobel1.0\\informes");
			}
			if (!Directory.Exists("c:\\nobel1.0\\correos"))
			{
				Directory.CreateDirectory("c:\\nobel1.0\\correos");
			}
			if (!Directory.Exists("c:\\nobel1.0\\data"))
			{
				Directory.CreateDirectory("c:\\nobel1.0\\data");
			}
			if (!Directory.Exists("c:\\nobel1.0\\imagenes"))
			{
				Directory.CreateDirectory("c:\\nobel1.0\\imagenes");
			}
			DesHabilitarMenuD();
			Label lCliente = LCliente;
			Point location = new Point(321, 45);
			lCliente.Location = location;
		}
		if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			string text2 = Interaction.Command();
			if (Operators.CompareString(LExt.Text, "-", TextCompare: false) != 0)
			{
				text2 = LExt.Text;
			}
			version = LVersionNeo.Text;
			MSPrincipal.Visible = false;
			PBLogo.Visible = false;
			Panel.Visible = false;
			PNombre.Visible = true;
			Text = "N E O L A B    " + version + "    [Menú de Ingreso]";
			ruta = LUnidad.Text + ":\\neolab2.0";
			archivo = "data.lab";
			archivo2 = "neolab.lab";
			archivoa = "neolab.txt";
			archivow = "neolab.web";
			archivon = "id.lab";
			if (Operators.CompareString(LTipo.Text, "H", TextCompare: false) == 0)
			{
				archivo2 = "neolabH.lab";
			}
			else if (Operators.CompareString(text2, "", TextCompare: false) != 0)
			{
				archivo2 = "neolab" + text2 + ".lab";
			}
			if (!Directory.Exists("c:\\neolab2.0\\conexiones"))
			{
				Directory.CreateDirectory("c:\\neolab2.0\\conexiones");
			}
			if (!Directory.Exists("c:\\neolab2.0\\informes"))
			{
				Directory.CreateDirectory("c:\\neolab2.0\\informes");
			}
			if (!Directory.Exists("c:\\neolab2.0\\correos"))
			{
				Directory.CreateDirectory("c:\\neolab2.0\\correos");
			}
			if (!Directory.Exists("c:\\neolab2.0\\data"))
			{
				Directory.CreateDirectory("c:\\neolab2.0\\data");
			}
			if (!Directory.Exists("c:\\neolab2.0\\imagenes"))
			{
				Directory.CreateDirectory("c:\\neolab2.0\\imagenes");
			}
			OcultarBotones();
			Label lCliente2 = LCliente;
			Point location = new Point(344, 2);
			lCliente2.Location = location;
		}
		elemento[1] = "Centro";
		elemento[2] = "Sección";
		elemento[3] = "SubSección";
		elemento[4] = "Categoría";
		elemento[5] = "Programa";
		elemento[6] = "Previsión";
		elemento[7] = "Médico";
		elemento[8] = "Servicio";
		elemento[9] = "Toma de Muestra";
		elemento[10] = "Convenio";
		instancia[1] = "Primera";
		instancia[2] = "Segunda";
		instancia[3] = "Tercera";
		instancia[4] = "Cuarta";
		instancia[5] = "Quinta";
		instancia[6] = "Sexta";
		instancia[7] = "Séptima";
		instancia[8] = "Octava";
		instancia[9] = "Novena";
		instancia[10] = "Décima";
		instancia[11] = "Décimo Primera";
		instancia[12] = "Décimo Segunda";
		instancia[13] = "Décimo Tercera";
		instancia[14] = "Décimo Cuarta";
		instancia[15] = "Décimo Quinta";
		LCliente.Text = "";
		TSSLEstacion.Text = "";
		TSSLUsuario.Text = "";
		TSSLFecha.Text = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		TSSLHora.Text = "-0:00:00";
		TSSLEstado.Text = "Comprobando Sistema...";
		PanelInst.Visible = true;
		servidorlab = Class4.LeerUbicacion2(ruta, archivo2);
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
		{
			servidorlab = Class4.LeerUbicacion2(ruta, archivoa);
		}
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) != 0)
		{
			CHBBase.Checked = true;
		}
		checked
		{
			if (CHBBase.Checked && !TieneRegistros("parametrosgloL", "lab"))
			{
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				int length = servidorlab.Length;
				int num3 = 1;
				while (true)
				{
					int num4 = num3;
					int num5 = length;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(servidorlab, num3, 12), "data source=", TextCompare: false) == 0)
					{
						int num6 = num3 + 12;
						int length2 = servidorlab.Length;
						int num7 = num6;
						while (true)
						{
							int num8 = num7;
							num5 = length2;
							if (num8 <= num5 && Operators.CompareString(Strings.Mid(servidorlab, num7, 1), ";", TextCompare: false) != 0)
							{
								text3 += Strings.Mid(servidorlab, num7, 1);
								num7++;
								continue;
							}
							break;
						}
					}
					if (Operators.CompareString(Strings.Mid(servidorlab, num3, 16), "initial catalog=", TextCompare: false) == 0)
					{
						int num9 = num3 + 16;
						int length3 = servidorlab.Length;
						int num10 = num9;
						while (true)
						{
							int num11 = num10;
							num5 = length3;
							if (num11 <= num5 && Operators.CompareString(Strings.Mid(servidorlab, num10, 1), ";", TextCompare: false) != 0)
							{
								text4 += Strings.Mid(servidorlab, num10, 1);
								num10++;
								continue;
							}
							break;
						}
					}
					if (Operators.CompareString(Strings.Mid(servidorlab, num3, 8), "user id=", TextCompare: false) == 0)
					{
						int num12 = num3 + 8;
						int length4 = servidorlab.Length;
						int num13 = num12;
						while (true)
						{
							int num14 = num13;
							num5 = length4;
							if (num14 <= num5 && Operators.CompareString(Strings.Mid(servidorlab, num13, 1), ";", TextCompare: false) != 0)
							{
								text5 += Strings.Mid(servidorlab, num13, 1);
								num13++;
								continue;
							}
							break;
						}
					}
					if (Operators.CompareString(Strings.Mid(servidorlab, num3, 9), "password=", TextCompare: false) == 0)
					{
						int num15 = num3 + 9;
						int length5 = servidorlab.Length;
						int num16 = num15;
						while (true)
						{
							int num17 = num16;
							num5 = length5;
							if (num17 <= num5 && Operators.CompareString(Strings.Mid(servidorlab, num16, 1), ";", TextCompare: false) != 0)
							{
								text6 += Strings.Mid(servidorlab, num16, 1);
								num16++;
								continue;
							}
							break;
						}
					}
					num3++;
				}
				if (MessageBox.Show("No hay conexión con la base de datos del Sistema!\r\rreintentar?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					ProjectData.EndApp();
				}
				if (!TieneRegistros("elementosdefL", "lab"))
				{
					if (MessageBox.Show("No hay conexión con la base de datos del Sistema ubicada en " + text3 + "\r\n\r\nhubo cambio de Servidor?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
					{
						MessageBox.Show("informe a soporte de la red de datos...", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.EndApp();
					}
					else
					{
						MyProject.Forms.Ventana_Servidor.TBOk.Text = "";
						MyProject.Forms.Ventana_Servidor.TBBase.Text = text4;
						MyProject.Forms.Ventana_Servidor.TBUsuario.Text = text5;
						MyProject.Forms.Ventana_Servidor.TBClave.Text = text6;
						MyProject.Forms.Ventana_Servidor.ShowDialog();
						if (Operators.CompareString(MyProject.Forms.Ventana_Servidor.TBOk.Text, "ok", TextCompare: false) == 0)
						{
							servidorlab = Class4.LeerUbicacion2(ruta, archivo2);
						}
						else
						{
							ProjectData.EndApp();
						}
					}
				}
			}
			if ((Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0) & !LogoVisible())
			{
				PBLogo.Visible = false;
				LAllsysnet.Visible = false;
				string text7 = "N O B E L   1 . 0    ";
				Text = text7 + "[Menú Principal]";
				MyProject.Forms.Menu23_Atencion.Text = text7 + "[Operaciones con Ordenes de Exámenes]";
			}
			LServidor.Text = servidorlab;
			if (servidorlab.Contains("SQL") & !HayIngresos(version))
			{
				if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					MessageBox.Show("es necesario actualizar base de datos por única vez después de haber actualizado Nobel1.0\r\n\r\nel Sistema retomará su ejecución después de finalizar dicho proceso...", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					MessageBox.Show("es necesario actualizar base de datos por única vez después de haber actualizado Neolab2.0\r\n\r\nel Sistema retomará su ejecución después de finalizar dicho proceso...", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				ActualizarP1(msg: false);
				ActualizarP2(msg: false);
				ActualizarP3(msg: false);
			}
			admin = BuscarAdmin();
			if (Operators.CompareString(admin, "?", TextCompare: false) != 0)
			{
				CHBAdmin.Checked = true;
			}
			string hostName = Dns.GetHostName();
			TBNombre.Text = hostName;
			estacion = BuscarNombreEstacion(hostName);
			if (Operators.CompareString(estacion, "?", TextCompare: false) == 0)
			{
				object obj = Class4.LeerEstacion(ruta, archivon);
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(obj)) && ExisteEstacion(Conversions.ToString(obj)))
				{
					estacion = Conversions.ToString(obj);
					ActualizarP0();
					ActualizarNombre(estacion, hostName);
				}
			}
			if (Operators.CompareString(estacion, "?", TextCompare: false) != 0)
			{
				CHBEstacion.Checked = true;
			}
			TSSLEstacion.Text = estacion;
			if (EsServidor(estacion))
			{
				TSSLServidor.Text = "(S)";
			}
			if (servidorlab.Contains("SQL"))
			{
				registro = BuscarLicencia();
				ComprobarRegistro();
				if ((Operators.CompareString(registro, "?", TextCompare: false) != 0) & (Operators.CompareString(registro, ">", TextCompare: false) != 0))
				{
					CHBRegistro.Checked = true;
				}
				if (Operators.CompareString(registro, "?", TextCompare: false) != 0)
				{
					LCliente.Text = NombreDeCliente();
				}
				demo = false;
			}
			if (servidorlab.Contains("Jet"))
			{
				LCliente.Text = NombreDeCliente();
				demo = true;
				if ((Versioned.IsNumeric(estacion) && Conversions.ToInteger(estacion) >= 10) ? true : false)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					string cmdText = "UPDATE parametrosgloL SET dedicado= '" + estacion + "' WHERE estacion= '" + estacion + "' AND red= 1";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					demo = false;
				}
			}
			switch (EstadoCliente())
			{
			case "0":
				ActivarModoConsulta(consulta: false);
				break;
			case "1":
				ActivarModoConsulta(consulta: true);
				break;
			}
			string text8 = InteraccionDe(estacion);
			if (Operators.CompareString(text8, "", TextCompare: false) != 0 && ((Operators.CompareString(Strings.Mid(text8, 1, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text8, 11, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text8, 21, 1), "1", TextCompare: false) == 0)))
			{
				servidorweb = LeerServidorWeb(1);
				if (Operators.CompareString(servidorweb, "?", TextCompare: false) == 0)
				{
					servidorweb = LeerServidorWeb(2);
				}
				LWeb.Text = servidorweb;
			}
			LWeb0.Text = LeerServidorWeb(0);
			if (CHBBase.Checked & CHBAdmin.Checked & CHBEstacion.Checked & CHBRegistro.Checked)
			{
				PanelInst.Visible = false;
				LEstadoInst.Visible = false;
				try
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							oleDbDataReader.Read();
							if (Conversions.ToInteger(oleDbDataReader["acceso"]) == 1)
							{
								maestra = true;
							}
							else
							{
								maestra = false;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				string left = Class4.LeerUbicacion0(ruta, "lab.lab");
				if (Operators.CompareString(left, "ok", TextCompare: false) == 0)
				{
					if (MessageBox.Show("iniciar sesión como '" + LSistema.Text + "'?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						GBSesion.Visible = false;
						LPerfil.Text = "111111111111111111111111111111111111111111111111111111111111111111";
						TSSLUsuario.Text = LSistema.Text;
						TSSLEstado.Text = "Sesión iniciada";
						TSSLHora.Text = "0:00:00";
						LSesion.Text = Conversions.ToString(SgteSesion(TSSLEstacion.Text));
						string text9 = default;
						if (Operators.CompareString(LSistema.Text.ToLower(), "nobel", TextCompare: false) == 0)
						{
							text9 = "Nobel";
						}
						if (Operators.CompareString(LSistema.Text.ToLower(), "neolab", TextCompare: false) == 0)
						{
							text9 = "Neolb";
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						string text10 = "INSERT INTO ingresosL (fechahora, estacion, usuario, version, sesion, condicion, estado, cierre) ";
						text10 = text10 + "VALUES ('" + (DateAndTime.Now.Year - 2000).ToString("00") + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00") + "', ";
						text10 = text10 + "'" + TSSLEstacion.Text + "', '" + text9 + "', '" + version + "', " + LSesion.Text + ", 1, 0, 0)";
						OleDbCommand oleDbCommand3 = new OleDbCommand(text10, oleDbConnection3);
						oleDbConnection3.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
						{
							TSMICierre.Enabled = true;
							TSMIRutina.Visible = true;
							TSMIPre.Visible = true;
							TSMIFlujo.Visible = true;
							TSMIEstadistica.Visible = true;
							TSMIParametrizacion.Visible = true;
							TSMIPrestaciones.Visible = true;
							TSMIDefiniciones.Visible = true;
							TSMIConexion.Visible = true;
							TSMISoporte.Visible = true;
						}
						if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
						{
							BCierreSesion.Visible = true;
							BSalida.Visible = true;
							BActualizaciones.Visible = true;
							BAyuda.Visible = true;
							BSoporte.Visible = true;
							LeerAtributosB(LPerfil.Text, TSSLUsuario.Text);
						}
					}
					else
					{
						if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
						{
							HabilitarSesionD();
						}
						if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
						{
							HabilitarSesionB();
						}
					}
					return;
				}
				string text11 = " ";
				string[] array = Interaction.Command().Split(text11.ToCharArray());
				switch (array[0])
				{
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
				case "10":
				case "11":
				case "12":
				case "13":
				case "14":
				case "15":
					if (true)
					{
						Hide();
						return;
					}
					break;
				}
				if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					HabilitarSesionD();
				}
				if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					HabilitarSesionB();
				}
			}
			else
			{
				BContinuar.Visible = true;
			}
		}
	}

	private void Base_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(LEstado.Text, "N", TextCompare: false) == 0)
		{
			LEstado.Text = "?";
			if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				DesHabilitarMenuD();
				HabilitarSesionD();
			}
			if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				OcultarBotones();
				HabilitarSesionB();
			}
			LeerInstancias();
			LeerUsuarios();
			TBAcceso.Text = "";
			PedirSesion();
		}
	}

	private void Me_FormClosing(object sender, FormClosingEventArgs e)
	{
		Class4.CerrarSesion();
	}

	public void ActualizarP1(bool msg)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "CREATE TABLE predefinidosL (precodigo NVarChar(15), codigo NVarChar(15), resultado NVarChar(250), posicion SmallInt)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				string cmdText2 = "CREATE TABLE predefinidostmpL (codigo NVarChar(15), resultado NVarChar(250), posicion SmallInt)";
				oleDbConnection2.Open();
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbCommand2.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				string cmdText3 = "CREATE TABLE coloresL (formulario NVarChar(50), control NVarChar(25), valor NVarChar(50), texto NVarChar(50), estacion NVarChar(5))";
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				string cmdText4 = "CREATE TABLE instanciasdefL (instancia SmallInt, estacion NvarChar(5), analizador NVarChar(25), conexion NVarChar(25))";
				oleDbConnection4.Open();
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
				oleDbCommand4.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				string cmdText5 = "CREATE TABLE instanciasdetL (instancia SmallInt, estacion NvarChar(5), linea SmallInt, parametro NVarChar(25), codigo NVarChar(20), posicion Int, caracteres SmallInt, idtec NVarChar(5), habilitado SmallInt)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
				oleDbCommand5.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
				string cmdText6 = "CREATE TABLE instanciastmpL (linea SmallInt, parametro NVarChar(25), codigo NVarChar(20), posicion Int, caracteres SmallInt, idtec NVarChar(5), carga NVarChar(5), resultado NVarChar(15), formato NVarChar(10), categoria NVarChar(5), habilitado SmallInt)";
				oleDbConnection6.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection6);
				oleDbCommand6.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
				string cmdText7 = "CREATE TABLE respaldosL (fechahora NvarChar(12), usuario NVarChar(25), respaldo NVarChar(50))";
				oleDbConnection7.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection7);
				oleDbCommand7.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
				string cmdText8 = "CREATE TABLE programacionesL (codigo NvarChar(5), item1 NVarChar(50), item2 NVarChar(50), item3 NVarChar(50), item4 NVarChar(50), item5 NVarChar(50), item6 NVarChar(50), item7 NVarChar(50), item8 NVarChar(50), item9 NVarChar(50), item10 NVarChar(50), item11 NVarChar(50), item12 NVarChar(50), item13 NVarChar(50), item14 NVarChar(50), item15 NVarChar(50), item16 NVarChar(50), item17 NVarChar(50), item18 NVarChar(50), item19 NVarChar(50), item20 NVarChar(50))";
				oleDbConnection8.Open();
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection8);
				oleDbCommand8.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex15)
			{
				ProjectData.SetProjectError(ex15);
				Exception ex16 = ex15;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
				string cmdText9 = "CREATE TABLE agrupacionesL (codigo NvarChar(5), nombre NVarChar(50), contenido NVarChar(150))";
				oleDbConnection9.Open();
				OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, oleDbConnection9);
				oleDbCommand9.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex17)
			{
				ProjectData.SetProjectError(ex17);
				Exception ex18 = ex17;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
				string cmdText10 = "CREATE TABLE impresorasL (estacion NVarChar(5), nombre NVarChar(50), funcion NVarChar(10))";
				oleDbConnection10.Open();
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection10);
				oleDbCommand10.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
				string cmdText11 = "CREATE TABLE controlesdefL (lote NVarChar(25), examen NVarChar(15), nivel NvarChar(15), habilitado SmallInt, fvencimiento NVarChar(10), inferior NVarChar(10), superior NVarChar(10), media NVarChar(10), desviacion NvarChar(10), fecha BigInt, limite1 NVarChar(50), inferior1 NVarChar(10), superior1 NVarChar(10), media1 NVarChar(10), desviacion1 NvarChar(10), limite2 NVarChar(50), inferior2 NVarChar(10), superior2 NVarChar(10), media2 NVarChar(10), desviacion2 NvarChar(10), limite3 NVarChar(50), inferior3 NVarChar(10), superior3 NVarChar(10), media3 NVarChar(10), desviacion3 NvarChar(10), limite4 NVarChar(50), inferior4 NVarChar(10), superior4 NVarChar(10), media4 NVarChar(10), desviacion4 NvarChar(10), limite5 NVarChar(50), inferior5 NVarChar(10), superior5 NVarChar(10), media5 NVarChar(10), desviacion5 NvarChar(10), limite6 NVarChar(50), inferior6 NVarChar(10), superior6 NVarChar(10), media6 NVarChar(10), desviacion6 NvarChar(10), limite7 NVarChar(50), inferior7 NVarChar(10), superior7 NVarChar(10), media7 NVarChar(10), desviacion7 NvarChar(10), limite8 NVarChar(50), inferior8 NVarChar(10), superior8 NVarChar(10), media8 NVarChar(10), desviacion8 NvarChar(10), limite9 NVarChar(50), inferior9 NVarChar(10), superior9 NVarChar(10), media9 NVarChar(10), desviacion9 NvarChar(10), limite10 NVarChar(50), inferior10 NVarChar(10), superior10 NVarChar(10), media10 NVarChar(10), desviacion10 NvarChar(10))";
				oleDbConnection11.Open();
				OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText11, oleDbConnection11);
				oleDbCommand11.ExecuteNonQuery();
				cmdText11 = "INSERT INTO controlesdefL SELECT * FROM lotesL";
				oleDbCommand11.CommandText = cmdText11;
				oleDbCommand11.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex21)
			{
				ProjectData.SetProjectError(ex21);
				Exception ex22 = ex21;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
				string cmdText12 = "CREATE TABLE controlesdetL (fecha BigInt, hora Int, lote NVarChar(25), examen NVarChar(15), nivel NvarChar(15), linea SmallInt, valor NVarChar(10), obs NVarChar(50), habilitado SmallInt)";
				oleDbConnection12.Open();
				OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText12, oleDbConnection12);
				oleDbCommand12.ExecuteNonQuery();
				cmdText12 = "INSERT INTO controlesdetL SELECT * FROM controlesL";
				oleDbCommand12.CommandText = cmdText12;
				oleDbCommand12.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex23)
			{
				ProjectData.SetProjectError(ex23);
				Exception ex24 = ex23;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
				string cmdText13 = "CREATE TABLE controlesgruL (codigo NVarChar(5), perfil NVarChar(5), nivel NVarChar(15), cbarra NVarChar(10))";
				oleDbConnection13.Open();
				OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection13);
				oleDbCommand13.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex25)
			{
				ProjectData.SetProjectError(ex25);
				Exception ex26 = ex25;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
				string cmdText14 = "CREATE TABLE exclusionesL (fecha BigInt, dia SmallInt)";
				oleDbConnection14.Open();
				OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText14, oleDbConnection14);
				oleDbCommand14.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex27)
			{
				ProjectData.SetProjectError(ex27);
				Exception ex28 = ex27;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
				string cmdText15 = "CREATE TABLE condicionesL (codigo NVarChar(5), descripcion NvarChar(50))";
				oleDbConnection15.Open();
				OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText15, oleDbConnection15);
				oleDbCommand15.ExecuteNonQuery();
				cmdText15 = "INSERT INTO condicionesL (codigo, descripcion) VALUES ('01', 'Recepcionado')";
				oleDbCommand15.CommandText = cmdText15;
				oleDbCommand15.ExecuteNonQuery();
				cmdText15 = "INSERT INTO condicionesL (codigo, descripcion) VALUES ('02', 'Rechazado')";
				oleDbCommand15.CommandText = cmdText15;
				oleDbCommand15.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex29)
			{
				ProjectData.SetProjectError(ex29);
				Exception ex30 = ex29;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
				string cmdText16 = "CREATE TABLE equivalenciasL (codigo NVarChar(5), linea SmallInt, recepcion NVarChar(50), interpretacion NVarChar(50))";
				oleDbConnection16.Open();
				OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText16, oleDbConnection16);
				oleDbCommand16.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex31)
			{
				ProjectData.SetProjectError(ex31);
				Exception ex32 = ex31;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection17 = new OleDbConnection(servidorlab);
				string text = "CREATE TABLE citacionesL (idpaciente BigInt, unico BigInt, citacion BigInt, fcitacion BigInt, fatencion BigInt, frecepcion BigInt, hcitacion NVarChar(5), hatencion NVarChar(5), hrecepcion NVarChar(5), orden BigInt, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), obs NVarChar(50), estado NVarChar(10), lineas SmallInt, ";
				text += "examen1 NVarChar(15), examen2 NVarChar(15), examen3 NVarChar(15), examen4 NVarChar(15), examen5 NVarChar(15), examen6 NVarChar(15), examen7 NVarChar(15), examen8 NVarChar(15), examen9 NVarChar(15), examen10 NVarChar(15), ";
				text += "examen11 NVarChar(15), examen12 NVarChar(15), examen13 NVarChar(15), examen14 NVarChar(15), examen15 NVarChar(15), examen16 NVarChar(15), examen17 NVarChar(15), examen18 NVarChar(15), examen19 NVarChar(15), examen20 NVarChar(15), ";
				text += "examen21 NVarChar(15), examen22 NVarChar(15), examen23 NVarChar(15), examen24 NVarChar(15), examen25 NVarChar(15), examen26 NVarChar(15), examen27 NVarChar(15), examen28 NVarChar(15), examen29 NVarChar(15), examen30 NVarChar(15), ";
				text += "examen31 NVarChar(15), examen32 NVarChar(15), examen33 NVarChar(15), examen34 NVarChar(15), examen35 NVarChar(15), examen36 NVarChar(15), examen37 NVarChar(15), examen38 NVarChar(15), examen39 NVarChar(15), examen40 NVarChar(15), ";
				text += "examen41 NVarChar(15), examen42 NVarChar(15), examen43 NVarChar(15), examen44 NVarChar(15), examen45 NVarChar(15), examen46 NVarChar(15), examen47 NVarChar(15), examen48 NVarChar(15), examen49 NVarChar(15), examen50 NVarChar(15))";
				oleDbConnection17.Open();
				OleDbCommand oleDbCommand17 = new OleDbCommand(text, oleDbConnection17);
				oleDbCommand17.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex33)
			{
				ProjectData.SetProjectError(ex33);
				Exception ex34 = ex33;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection18 = new OleDbConnection(servidorlab);
				string cmdText17 = "CREATE TABLE elementostmpL (conjunto SmallInt, elemento SmallInt, numero SmallInt, nombre NVarChar(50), posicionx SmallInt, posiciony SmallInt, seccion NVarChar(1), tipo NVarChar(1), habilitado SmallInt, formato NVarChar(50), ajustex SmallInt, ajustey SmallInt, contenido NVarChar(250), ubicacion NVarChar(50), imagen Image)";
				oleDbConnection18.Open();
				OleDbCommand oleDbCommand18 = new OleDbCommand(cmdText17, oleDbConnection18);
				oleDbCommand18.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex35)
			{
				ProjectData.SetProjectError(ex35);
				Exception ex36 = ex35;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
				string cmdText18 = "CREATE TABLE pacientesregL (id BigInt, cedula NVarChar(15), nombre NVarChar(50), sexo NVarChar(10), fnacimiento NvarChar(10), edad NVarChar(20), getario NVarChar(5), alternativo NVarChar(15), elemento11 NVarChar(50), elemento12 NVarChar(50), elemento13 NVarChar(50), elemento14 NVarChar(50), elemento15 NVarChar(50), fingreso NVarChar(10))";
				oleDbConnection19.Open();
				OleDbCommand oleDbCommand19 = new OleDbCommand(cmdText18, oleDbConnection19);
				oleDbCommand19.ExecuteNonQuery();
				OleDbConnection oleDbConnection20 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand20 = new OleDbCommand("SELECT idpaciente FROM ordenesL GROUP BY idpaciente", oleDbConnection20);
				using (oleDbConnection20)
				{
					oleDbConnection20.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand20.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							cmdText18 = "INSERT INTO pacientesregL SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"]));
							oleDbCommand19.CommandText = cmdText18;
							oleDbCommand19.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex37)
			{
				ProjectData.SetProjectError(ex37);
				Exception ex38 = ex37;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				int num3 = 1;
				OleDbConnection oleDbConnection21 = new OleDbConnection(servidorlab);
				string cmdText19 = "CREATE TABLE imagenesL (id BigInt, tipo NVarChar(10), descripcion NVarChar(15), imagen Image)";
				oleDbConnection21.Open();
				OleDbCommand oleDbCommand21 = new OleDbCommand(cmdText19, oleDbConnection21);
				oleDbCommand21.ExecuteNonQuery();
				OleDbConnection oleDbConnection22 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand22 = new OleDbCommand("SELECT * FROM elementosinfL ORDER BY conjunto, elemento", oleDbConnection22);
				string[] array2 = default;
				using (oleDbConnection22)
				{
					oleDbConnection22.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand22.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["imagen"])))
							{
								cmdText19 = ((Operators.CompareString(oleDbDataReader2["seccion"].ToString(), "R", TextCompare: false) == 0) ? ("INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(num3) + ", 'recibo', 'recibo')") : ("INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(num3) + ", 'formato', '" + oleDbDataReader2["conjunto"].ToString() + "-" + oleDbDataReader2["elemento"].ToString() + "')"));
								oleDbCommand21.CommandText = cmdText19;
								oleDbCommand21.ExecuteNonQuery();
								byte[] array = (byte[])oleDbDataReader2["imagen"];
								cmdText19 = "UPDATE imagenesL SET imagen = ? WHERE id= " + Conversions.ToString(num3);
								oleDbCommand21.CommandText = cmdText19;
								oleDbCommand21.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, array.Length)).Value = array;
								oleDbCommand21.ExecuteNonQuery();
								oleDbCommand21.Parameters.Clear();
								array2 = (string[])Utils.CopyArray(array2, new string[num3 + 1]);
								array2[num3] = "UPDATE elementosinfL SET ubicacion= '#" + num3 + "' WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["conjunto"])) + " AND elemento= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["elemento"])) + " AND seccion= '" + oleDbDataReader2["seccion"].ToString() + "'";
								num3++;
							}
						}
					}
				}
				OleDbConnection oleDbConnection23 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand23 = new OleDbCommand("SELECT * FROM usuariosL", oleDbConnection23);
				using (oleDbConnection23)
				{
					oleDbConnection23.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand23.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						while (oleDbDataReader3.Read())
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["imagen"])))
							{
								cmdText19 = "INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(num3) + ", 'usuario', '" + oleDbDataReader3["codigo"].ToString() + "')";
								oleDbCommand21.CommandText = cmdText19;
								oleDbCommand21.ExecuteNonQuery();
								byte[] array3 = (byte[])oleDbDataReader3["imagen"];
								cmdText19 = "UPDATE imagenesL SET imagen = ? WHERE id= " + Conversions.ToString(num3);
								oleDbCommand21.CommandText = cmdText19;
								oleDbCommand21.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, array3.Length)).Value = array3;
								oleDbCommand21.ExecuteNonQuery();
								oleDbCommand21.Parameters.Clear();
								array2 = (string[])Utils.CopyArray(array2, new string[num3 + 1]);
								array2[num3] = "UPDATE usuariosL SET ubicacion= '#" + num3 + "' WHERE codigo= '" + oleDbDataReader3["codigo"].ToString() + "'";
								num3++;
							}
						}
					}
				}
				num3--;
				int num4 = num3;
				int num5 = 1;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					oleDbCommand21.CommandText = array2[num5];
					oleDbCommand21.ExecuteNonQuery();
					num5++;
				}
				cmdText19 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('I', " + Conversions.ToString(num3) + ", 0, 0, 0, '')";
				oleDbCommand21.CommandText = cmdText19;
				oleDbCommand21.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex39)
			{
				ProjectData.SetProjectError(ex39);
				Exception ex40 = ex39;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection24 = new OleDbConnection(servidorlab);
				string cmdText20 = "CREATE TABLE controlesrefL (examen NVarChar(15), nivel NVarChar(15), tipo NVarChar(1), finicio BigInt, ftermino BigInt, valor NVarChar(15), obs NVarChar(50), cvamax NVarChar(5), errormax NVarChar(5), cvbmin NVarChar(5), cvbmax NVarChar(5))";
				oleDbConnection24.Open();
				OleDbCommand oleDbCommand24 = new OleDbCommand(cmdText20, oleDbConnection24);
				oleDbCommand24.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex41)
			{
				ProjectData.SetProjectError(ex41);
				Exception ex42 = ex41;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection25 = new OleDbConnection(servidorlab);
				string cmdText21 = "ALTER TABLE examenesdetL ADD texto5 NvarChar(30)";
				oleDbConnection25.Open();
				OleDbCommand oleDbCommand25 = new OleDbCommand(cmdText21, oleDbConnection25);
				oleDbCommand25.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex43)
			{
				ProjectData.SetProjectError(ex43);
				Exception ex44 = ex43;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection26 = new OleDbConnection(servidorlab);
				string cmdText22 = "ALTER TABLE examenestmpL ADD texto5 NvarChar(30)";
				oleDbConnection26.Open();
				OleDbCommand oleDbCommand26 = new OleDbCommand(cmdText22, oleDbConnection26);
				oleDbCommand26.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex45)
			{
				ProjectData.SetProjectError(ex45);
				Exception ex46 = ex45;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection27 = new OleDbConnection(servidorlab);
				string cmdText23 = "ALTER TABLE examenesdefL ADD categoria NVarChar(5)";
				oleDbConnection27.Open();
				OleDbCommand oleDbCommand27 = new OleDbCommand(cmdText23, oleDbConnection27);
				oleDbCommand27.ExecuteNonQuery();
				cmdText23 = "UPDATE examenesdefL SET categoria= categoria1";
				oleDbCommand27.CommandText = cmdText23;
				oleDbCommand27.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex47)
			{
				ProjectData.SetProjectError(ex47);
				Exception ex48 = ex47;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection28 = new OleDbConnection(servidorlab);
				string cmdText24 = "ALTER TABLE examenesdefL DROP COLUMN categoria1, categoria2, categoria3";
				oleDbConnection28.Open();
				OleDbCommand oleDbCommand28 = new OleDbCommand(cmdText24, oleDbConnection28);
				oleDbCommand28.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex49)
			{
				ProjectData.SetProjectError(ex49);
				Exception ex50 = ex49;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection29 = new OleDbConnection(servidorlab);
				string cmdText25 = "ALTER TABLE examenesdefL DROP COLUMN insumo";
				oleDbConnection29.Open();
				OleDbCommand oleDbCommand29 = new OleDbCommand(cmdText25, oleDbConnection29);
				oleDbCommand29.ExecuteNonQuery();
				cmdText25 = "ALTER TABLE examenesdefL ADD adjunto NVarChar(15), costoadj SmallInt, comunicable SmallInt";
				oleDbCommand29.CommandText = cmdText25;
				oleDbCommand29.ExecuteNonQuery();
				cmdText25 = "UPDATE examenesdefL SET comunicable= 0, costoadj= 1";
				oleDbCommand29.CommandText = cmdText25;
				oleDbCommand29.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex51)
			{
				ProjectData.SetProjectError(ex51);
				Exception ex52 = ex51;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection30 = new OleDbConnection(servidorlab);
				string cmdText26 = "ALTER TABLE usuariosL ADD formato NVarChar(5)";
				oleDbConnection30.Open();
				OleDbCommand oleDbCommand30 = new OleDbCommand(cmdText26, oleDbConnection30);
				oleDbCommand30.ExecuteNonQuery();
				cmdText26 = "UPDATE usuariosL SET formato= 100";
				oleDbCommand30.CommandText = cmdText26;
				oleDbCommand30.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex53)
			{
				ProjectData.SetProjectError(ex53);
				Exception ex54 = ex53;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection31 = new OleDbConnection(servidorlab);
				string cmdText27 = "ALTER TABLE instanciasdetL ADD carga NVarChar(5), resultado NVarChar(5), formato NVarChar(10), categoria NVarChar(5)";
				oleDbConnection31.Open();
				OleDbCommand oleDbCommand31 = new OleDbCommand(cmdText27, oleDbConnection31);
				oleDbCommand31.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex55)
			{
				ProjectData.SetProjectError(ex55);
				Exception ex56 = ex55;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection32 = new OleDbConnection(servidorlab);
				string cmdText28 = "ALTER TABLE ordenesL ADD tabla NVarChar(6)";
				oleDbConnection32.Open();
				OleDbCommand oleDbCommand32 = new OleDbCommand(cmdText28, oleDbConnection32);
				oleDbCommand32.ExecuteNonQuery();
				cmdText28 = "UPDATE ordenesL SET tabla= aa * 100 + mm";
				oleDbCommand32.CommandText = cmdText28;
				oleDbCommand32.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex57)
			{
				ProjectData.SetProjectError(ex57);
				Exception ex58 = ex57;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection33 = new OleDbConnection(servidorlab);
				string cmdText29 = "ALTER TABLE examenesdefL ADD tipo NVarChar(1)";
				oleDbConnection33.Open();
				OleDbCommand oleDbCommand33 = new OleDbCommand(cmdText29, oleDbConnection33);
				oleDbCommand33.ExecuteNonQuery();
				cmdText29 = "UPDATE examenesdefL SET tipo= 'P'";
				oleDbCommand33.CommandText = cmdText29;
				oleDbCommand33.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex59)
			{
				ProjectData.SetProjectError(ex59);
				Exception ex60 = ex59;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection34 = new OleDbConnection(servidorlab);
				string cmdText30 = "ALTER TABLE ordenesL ADD fabsoluta BigInt";
				oleDbConnection34.Open();
				OleDbCommand oleDbCommand34 = new OleDbCommand(cmdText30, oleDbConnection34);
				oleDbCommand34.ExecuteNonQuery();
				cmdText30 = "UPDATE ordenesL SET fabsoluta= aa*10000+mm*100+dd";
				oleDbCommand34.CommandText = cmdText30;
				oleDbCommand34.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex61)
			{
				ProjectData.SetProjectError(ex61);
				Exception ex62 = ex61;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection35 = new OleDbConnection(servidorlab);
				string cmdText31 = "ALTER TABLE elementosinfL ADD imagen Image";
				oleDbConnection35.Open();
				OleDbCommand oleDbCommand35 = new OleDbCommand(cmdText31, oleDbConnection35);
				oleDbCommand35.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex63)
			{
				ProjectData.SetProjectError(ex63);
				Exception ex64 = ex63;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection36 = new OleDbConnection(servidorlab);
				string cmdText32 = "ALTER TABLE usuariosL ADD imagen Image";
				oleDbConnection36.Open();
				OleDbCommand oleDbCommand36 = new OleDbCommand(cmdText32, oleDbConnection36);
				oleDbCommand36.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex65)
			{
				ProjectData.SetProjectError(ex65);
				Exception ex66 = ex65;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection37 = new OleDbConnection(servidorlab);
				string cmdText33 = "ALTER TABLE examenesdefL ADD prioridad Int";
				oleDbConnection37.Open();
				OleDbCommand oleDbCommand37 = new OleDbCommand(cmdText33, oleDbConnection37);
				oleDbCommand37.ExecuteNonQuery();
				cmdText33 = "UPDATE examenesdefL SET prioridad= 0";
				oleDbCommand37.CommandText = cmdText33;
				oleDbCommand37.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex67)
			{
				ProjectData.SetProjectError(ex67);
				Exception ex68 = ex67;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection38 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand38 = new OleDbCommand("SELECT SUM(prioridad) AS suma FROM examenesdefL", oleDbConnection38);
				using (oleDbConnection38)
				{
					oleDbConnection38.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand38.ExecuteReader();
					if (oleDbDataReader4.HasRows)
					{
						oleDbDataReader4.Read();
						if (Conversions.ToInteger(oleDbDataReader4["suma"]) == 0)
						{
							OleDbConnection oleDbConnection39 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand39 = new OleDbCommand("SELECT * FROM examenesdefL ORDER BY nombre", oleDbConnection39);
							using (oleDbConnection39)
							{
								oleDbConnection39.Open();
								OleDbDataReader oleDbDataReader5 = oleDbCommand39.ExecuteReader();
								if (oleDbDataReader5.HasRows)
								{
									int num8 = 1;
									OleDbConnection oleDbConnection40 = new OleDbConnection(servidorlab);
									oleDbConnection40.Open();
									while (oleDbDataReader5.Read())
									{
										string cmdText34 = "UPDATE examenesdefL SET prioridad= " + Conversions.ToString(num8) + " WHERE codigo= '" + oleDbDataReader5["codigo"].ToString() + "'";
										OleDbCommand oleDbCommand40 = new OleDbCommand(cmdText34, oleDbConnection40);
										oleDbCommand40.ExecuteNonQuery();
										num8++;
									}
									oleDbConnection40.Close();
									num++;
								}
							}
						}
					}
				}
			}
			catch (Exception ex69)
			{
				ProjectData.SetProjectError(ex69);
				Exception ex70 = ex69;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection41 = new OleDbConnection(servidorlab);
				string cmdText35 = "ALTER TABLE instanciasdefL ADD numero SmallInt";
				oleDbConnection41.Open();
				OleDbCommand oleDbCommand41 = new OleDbCommand(cmdText35, oleDbConnection41);
				oleDbCommand41.ExecuteNonQuery();
				cmdText35 = "UPDATE instanciasdefL SET numero= 1";
				oleDbCommand41.CommandText = cmdText35;
				oleDbCommand41.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex71)
			{
				ProjectData.SetProjectError(ex71);
				Exception ex72 = ex71;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection42 = new OleDbConnection(servidorlab);
				string cmdText36 = "CREATE TABLE analizadoresL (nombre NVarChar(50), tipo SmallInt)";
				oleDbConnection42.Open();
				OleDbCommand oleDbCommand42 = new OleDbCommand(cmdText36, oleDbConnection42);
				oleDbCommand42.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex73)
			{
				ProjectData.SetProjectError(ex73);
				Exception ex74 = ex73;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection43 = new OleDbConnection(servidorlab);
				string cmdText37 = "CREATE TABLE instanciaslogL (fecha NVarChar(15), linea SmallInt, unico BigInt, instancia SmallInt, agente NVarChar(5), accion NVarChar(25), registro NVarChar(250), secuencia Int)";
				oleDbConnection43.Open();
				OleDbCommand oleDbCommand43 = new OleDbCommand(cmdText37, oleDbConnection43);
				oleDbCommand43.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex75)
			{
				ProjectData.SetProjectError(ex75);
				Exception ex76 = ex75;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection44 = new OleDbConnection(servidorlab);
				string cmdText38 = "ALTER TABLE instanciasdefL ADD digitos SmallInt";
				oleDbConnection44.Open();
				OleDbCommand oleDbCommand44 = new OleDbCommand(cmdText38, oleDbConnection44);
				oleDbCommand44.ExecuteNonQuery();
				cmdText38 = "UPDATE instanciasdefL SET digitos= 5";
				oleDbCommand44.CommandText = cmdText38;
				oleDbCommand44.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex77)
			{
				ProjectData.SetProjectError(ex77);
				Exception ex78 = ex77;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection45 = new OleDbConnection(servidorlab);
				string cmdText39 = "ALTER TABLE examenesdefL ADD plazo NVarChar(25)";
				oleDbConnection45.Open();
				OleDbCommand oleDbCommand45 = new OleDbCommand(cmdText39, oleDbConnection45);
				oleDbCommand45.ExecuteNonQuery();
				cmdText39 = "UPDATE examenesdefL SET plazo= ''";
				oleDbCommand45.CommandText = cmdText39;
				oleDbCommand45.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex79)
			{
				ProjectData.SetProjectError(ex79);
				Exception ex80 = ex79;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection46 = new OleDbConnection(servidorlab);
				string cmdText40 = "ALTER TABLE elementosdefL ADD listado SmallInt";
				oleDbConnection46.Open();
				OleDbCommand oleDbCommand46 = new OleDbCommand(cmdText40, oleDbConnection46);
				oleDbCommand46.ExecuteNonQuery();
				cmdText40 = "UPDATE elementosdefL SET listado= 0";
				oleDbCommand46.CommandText = cmdText40;
				oleDbCommand46.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex81)
			{
				ProjectData.SetProjectError(ex81);
				Exception ex82 = ex81;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection47 = new OleDbConnection(servidorlab);
				string cmdText41 = "ALTER TABLE examenesdefL ADD planilla SmallInt";
				oleDbConnection47.Open();
				OleDbCommand oleDbCommand47 = new OleDbCommand(cmdText41, oleDbConnection47);
				oleDbCommand47.ExecuteNonQuery();
				cmdText41 = "UPDATE examenesdefL SET planilla= 1";
				oleDbCommand47.CommandText = cmdText41;
				oleDbCommand47.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex83)
			{
				ProjectData.SetProjectError(ex83);
				Exception ex84 = ex83;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection48 = new OleDbConnection(servidorlab);
				string text2 = "ALTER TABLE examenesdetL ADD predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				text2 += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				text2 += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				text2 += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				text2 += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100)";
				oleDbConnection48.Open();
				OleDbCommand oleDbCommand48 = new OleDbCommand(text2, oleDbConnection48);
				oleDbCommand48.ExecuteNonQuery();
				text2 = "ALTER TABLE examenestmpL ADD predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				text2 += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				text2 += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				text2 += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				text2 += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100)";
				oleDbCommand48.CommandText = text2;
				oleDbCommand48.ExecuteNonQuery();
				OleDbConnection oleDbConnection49 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand49 = new OleDbCommand("SELECT * FROM predefinidosL", oleDbConnection49);
				using (oleDbConnection49)
				{
					oleDbConnection49.Open();
					OleDbDataReader oleDbDataReader6 = oleDbCommand49.ExecuteReader();
					if (oleDbDataReader6.HasRows)
					{
						OleDbConnection oleDbConnection50 = new OleDbConnection(servidorlab);
						oleDbConnection50.Open();
						while (oleDbDataReader6.Read())
						{
							OleDbConnection oleDbConnection51 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand50 = new OleDbCommand("SELECT elemento FROM examenesdetL WHERE codigo= '" + oleDbDataReader6["precodigo"].ToString() + "' AND texto1= '" + oleDbDataReader6["codigo"].ToString() + "'", oleDbConnection51);
							using (oleDbConnection51)
							{
								oleDbConnection51.Open();
								OleDbDataReader oleDbDataReader7 = oleDbCommand50.ExecuteReader();
								if (oleDbDataReader7.HasRows)
								{
									oleDbDataReader7.Read();
									text2 = "UPDATE examenesdetL SET predef" + oleDbDataReader6["posicion"].ToString() + "= '" + oleDbDataReader6["resultado"].ToString() + "' WHERE codigo= '" + oleDbDataReader6["precodigo"].ToString() + "' AND tipo= 'Resultado' AND texto1= 'Texto' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader7["elemento"]));
									OleDbCommand oleDbCommand51 = new OleDbCommand(text2, oleDbConnection50);
									object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand51.ExecuteScalar());
								}
							}
						}
						oleDbConnection50.Close();
					}
				}
				num++;
			}
			catch (Exception ex85)
			{
				ProjectData.SetProjectError(ex85);
				Exception ex86 = ex85;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection52 = new OleDbConnection(servidorlab);
				string text3 = "ALTER TABLE examenesdetL ADD predef51 NVarChar(100), predef52 NVarChar(100), predef53 NVarChar(100), predef54 NVarChar(100), predef55 NVarChar(100), predef56 NVarChar(100), predef57 NVarChar(100), predef58 NVarChar(100), predef59 NVarChar(100), predef60 NVarChar(100), ";
				text3 += "predef61 NVarChar(100), predef62 NVarChar(100), predef63 NVarChar(100), predef64 NVarChar(100), predef65 NVarChar(100), predef66 NVarChar(100), predef67 NVarChar(100), predef68 NVarChar(100), predef69 NVarChar(100), predef70 NVarChar(100), ";
				text3 += "predef71 NVarChar(100), predef72 NVarChar(100), predef73 NVarChar(100), predef74 NVarChar(100), predef75 NVarChar(100), predef76 NVarChar(100), predef77 NVarChar(100), predef78 NVarChar(100), predef79 NVarChar(100), predef80 NVarChar(100), ";
				text3 += "predef81 NVarChar(100), predef82 NVarChar(100), predef83 NVarChar(100), predef84 NVarChar(100), predef85 NVarChar(100), predef86 NVarChar(100), predef87 NVarChar(100), predef88 NVarChar(100), predef89 NVarChar(100), predef90 NVarChar(100), ";
				text3 += "predef91 NVarChar(100), predef92 NVarChar(100), predef93 NVarChar(100), predef94 NVarChar(100), predef95 NVarChar(100), predef96 NVarChar(100), predef97 NVarChar(100), predef98 NVarChar(100), predef99 NVarChar(100), predef100 NVarChar(100)";
				oleDbConnection52.Open();
				OleDbCommand oleDbCommand52 = new OleDbCommand(text3, oleDbConnection52);
				oleDbCommand52.ExecuteNonQuery();
				text3 = "ALTER TABLE examenestmpL ADD predef51 NVarChar(100), predef52 NVarChar(100), predef53 NVarChar(100), predef54 NVarChar(100), predef55 NVarChar(100), predef56 NVarChar(100), predef57 NVarChar(100), predef58 NVarChar(100), predef59 NVarChar(100), predef60 NVarChar(100), ";
				text3 += "predef61 NVarChar(100), predef62 NVarChar(100), predef63 NVarChar(100), predef64 NVarChar(100), predef65 NVarChar(100), predef66 NVarChar(100), predef67 NVarChar(100), predef68 NVarChar(100), predef69 NVarChar(100), predef70 NVarChar(100), ";
				text3 += "predef71 NVarChar(100), predef72 NVarChar(100), predef73 NVarChar(100), predef74 NVarChar(100), predef75 NVarChar(100), predef76 NVarChar(100), predef77 NVarChar(100), predef78 NVarChar(100), predef79 NVarChar(100), predef80 NVarChar(100), ";
				text3 += "predef81 NVarChar(100), predef82 NVarChar(100), predef83 NVarChar(100), predef84 NVarChar(100), predef85 NVarChar(100), predef86 NVarChar(100), predef87 NVarChar(100), predef88 NVarChar(100), predef89 NVarChar(100), predef90 NVarChar(100), ";
				text3 += "predef91 NVarChar(100), predef92 NVarChar(100), predef93 NVarChar(100), predef94 NVarChar(100), predef95 NVarChar(100), predef96 NVarChar(100), predef97 NVarChar(100), predef98 NVarChar(100), predef99 NVarChar(100), predef100 NVarChar(100)";
				oleDbCommand52.CommandText = text3;
				oleDbCommand52.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex87)
			{
				ProjectData.SetProjectError(ex87);
				Exception ex88 = ex87;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection53 = new OleDbConnection(servidorlab);
				string cmdText42 = "ALTER TABLE parametroslocL ADD auto SmallInt";
				oleDbConnection53.Open();
				OleDbCommand oleDbCommand53 = new OleDbCommand(cmdText42, oleDbConnection53);
				oleDbCommand53.ExecuteNonQuery();
				cmdText42 = "UPDATE parametroslocL SET auto= 0";
				oleDbCommand53.CommandText = cmdText42;
				oleDbCommand53.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex89)
			{
				ProjectData.SetProjectError(ex89);
				Exception ex90 = ex89;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection54 = new OleDbConnection(servidorlab);
				string cmdText43 = "ALTER TABLE pacientesL ADD getario NVarChar(5)";
				oleDbConnection54.Open();
				OleDbCommand oleDbCommand54 = new OleDbCommand(cmdText43, oleDbConnection54);
				oleDbCommand54.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex91)
			{
				ProjectData.SetProjectError(ex91);
				Exception ex92 = ex91;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection55 = new OleDbConnection(servidorlab);
				string cmdText44 = "ALTER TABLE parametrosgloL ADD redundantes SmallInt";
				oleDbConnection55.Open();
				OleDbCommand oleDbCommand55 = new OleDbCommand(cmdText44, oleDbConnection55);
				oleDbCommand55.ExecuteNonQuery();
				cmdText44 = "UPDATE parametrosgloL SET redundantes= 0";
				oleDbCommand55.CommandText = cmdText44;
				oleDbCommand55.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex93)
			{
				ProjectData.SetProjectError(ex93);
				Exception ex94 = ex93;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection56 = new OleDbConnection(servidorlab);
				string cmdText45 = "ALTER TABLE parametroslocL ADD dedicado NVarChar(5)";
				oleDbConnection56.Open();
				OleDbCommand oleDbCommand56 = new OleDbCommand(cmdText45, oleDbConnection56);
				oleDbCommand56.ExecuteNonQuery();
				cmdText45 = "UPDATE parametroslocL SET dedicado= ''";
				oleDbCommand56.CommandText = cmdText45;
				oleDbCommand56.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex95)
			{
				ProjectData.SetProjectError(ex95);
				Exception ex96 = ex95;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection57 = new OleDbConnection(servidorlab);
				string cmdText46 = "ALTER TABLE parametrosgloL ADD sinexs SmallInt";
				oleDbConnection57.Open();
				OleDbCommand oleDbCommand57 = new OleDbCommand(cmdText46, oleDbConnection57);
				oleDbCommand57.ExecuteNonQuery();
				cmdText46 = "UPDATE parametrosgloL SET sinexs= 1";
				oleDbCommand57.CommandText = cmdText46;
				oleDbCommand57.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex97)
			{
				ProjectData.SetProjectError(ex97);
				Exception ex98 = ex97;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection58 = new OleDbConnection(servidorlab);
				string cmdText47 = "ALTER TABLE elementosdetL ADD grupo NVarChar(5)";
				oleDbConnection58.Open();
				OleDbCommand oleDbCommand58 = new OleDbCommand(cmdText47, oleDbConnection58);
				oleDbCommand58.ExecuteNonQuery();
				cmdText47 = "UPDATE elementosdetL SET grupo= ''";
				oleDbCommand58.CommandText = cmdText47;
				oleDbCommand58.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex99)
			{
				ProjectData.SetProjectError(ex99);
				Exception ex100 = ex99;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection59 = new OleDbConnection(servidorlab);
				string cmdText48 = "ALTER TABLE agrupacionesL ADD numero SmallInt, asociado NVarChar(5)";
				oleDbConnection59.Open();
				OleDbCommand oleDbCommand59 = new OleDbCommand(cmdText48, oleDbConnection59);
				oleDbCommand59.ExecuteNonQuery();
				cmdText48 = "UPDATE agrupacionesL SET numero= 1, asociado= ''";
				oleDbCommand59.CommandText = cmdText48;
				oleDbCommand59.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex101)
			{
				ProjectData.SetProjectError(ex101);
				Exception ex102 = ex101;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection60 = new OleDbConnection(servidorlab);
				string cmdText49 = "ALTER TABLE parametrosgloL ADD vih SmallInt";
				oleDbConnection60.Open();
				OleDbCommand oleDbCommand60 = new OleDbCommand(cmdText49, oleDbConnection60);
				oleDbCommand60.ExecuteNonQuery();
				cmdText49 = "UPDATE parametrosgloL SET vih= 0";
				oleDbCommand60.CommandText = cmdText49;
				oleDbCommand60.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex103)
			{
				ProjectData.SetProjectError(ex103);
				Exception ex104 = ex103;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection61 = new OleDbConnection(servidorlab);
				string cmdText50 = "ALTER TABLE parametrosgloL ADD ipweb NVarChar(15), usuarioweb NVarChar(15), accesoweb NVarChar(15), idweb NVarChar(5), subdominioweb NVarChar(50), ipftp NVarChar(50), usuarioftp NVarChar(15), accesoftp NVarChar(15)";
				oleDbConnection61.Open();
				OleDbCommand oleDbCommand61 = new OleDbCommand(cmdText50, oleDbConnection61);
				oleDbCommand61.ExecuteNonQuery();
				cmdText50 = "UPDATE parametrosgloL SET ipweb= '190.107.176.21', usuarioweb= 'sa', accesoweb= '****2000', idweb= idpac, subdominioweb= 'subdominio_', ipftp= '190.107.176.21', usuarioftp= 'pracsys', accesoftp= '****1776'";
				oleDbCommand61.CommandText = cmdText50;
				oleDbCommand61.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex105)
			{
				ProjectData.SetProjectError(ex105);
				Exception ex106 = ex105;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection62 = new OleDbConnection(servidorlab);
				string cmdText51 = "ALTER TABLE examenesdetL ADD num3 NVarChar(10), num4 NVarChar(10)";
				oleDbConnection62.Open();
				OleDbCommand oleDbCommand62 = new OleDbCommand(cmdText51, oleDbConnection62);
				oleDbCommand62.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex107)
			{
				ProjectData.SetProjectError(ex107);
				Exception ex108 = ex107;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection63 = new OleDbConnection(servidorlab);
				string cmdText52 = "ALTER TABLE examenestmpL ADD num3 NVarChar(10), num4 NVarChar(10)";
				oleDbConnection63.Open();
				OleDbCommand oleDbCommand63 = new OleDbCommand(cmdText52, oleDbConnection63);
				oleDbCommand63.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex109)
			{
				ProjectData.SetProjectError(ex109);
				Exception ex110 = ex109;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection64 = new OleDbConnection(servidorlab);
				string cmdText53 = "ALTER TABLE instanciasdefL ADD registro SmallInt";
				oleDbConnection64.Open();
				OleDbCommand oleDbCommand64 = new OleDbCommand(cmdText53, oleDbConnection64);
				oleDbCommand64.ExecuteNonQuery();
				cmdText53 = "UPDATE instanciasdefL SET registro= 0";
				oleDbCommand64.CommandText = cmdText53;
				oleDbCommand64.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex111)
			{
				ProjectData.SetProjectError(ex111);
				Exception ex112 = ex111;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection65 = new OleDbConnection(servidorlab);
				string cmdText54 = "ALTER TABLE parametrosgloL ADD logo SmallInt";
				oleDbConnection65.Open();
				OleDbCommand oleDbCommand65 = new OleDbCommand(cmdText54, oleDbConnection65);
				oleDbCommand65.ExecuteNonQuery();
				cmdText54 = "UPDATE parametrosgloL SET logo= 1";
				oleDbCommand65.CommandText = cmdText54;
				oleDbCommand65.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex113)
			{
				ProjectData.SetProjectError(ex113);
				Exception ex114 = ex113;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection66 = new OleDbConnection(servidorlab);
				string cmdText55 = "ALTER TABLE parametrosgloL ADD frecuencia SmallInt";
				oleDbConnection66.Open();
				OleDbCommand oleDbCommand66 = new OleDbCommand(cmdText55, oleDbConnection66);
				oleDbCommand66.ExecuteNonQuery();
				cmdText55 = "UPDATE parametrosgloL SET frecuencia= 15";
				oleDbCommand66.CommandText = cmdText55;
				oleDbCommand66.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex115)
			{
				ProjectData.SetProjectError(ex115);
				Exception ex116 = ex115;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection67 = new OleDbConnection(servidorlab);
				string cmdText56 = "ALTER TABLE usuariosL ADD ingreso SmallInt";
				oleDbConnection67.Open();
				OleDbCommand oleDbCommand67 = new OleDbCommand(cmdText56, oleDbConnection67);
				oleDbCommand67.ExecuteNonQuery();
				cmdText56 = "UPDATE usuariosL SET ingreso= 0";
				oleDbCommand67.CommandText = cmdText56;
				oleDbCommand67.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex117)
			{
				ProjectData.SetProjectError(ex117);
				Exception ex118 = ex117;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection68 = new OleDbConnection(servidorlab);
				string cmdText57 = "ALTER TABLE examenesdetL ADD col SmallInt";
				oleDbConnection68.Open();
				OleDbCommand oleDbCommand68 = new OleDbCommand(cmdText57, oleDbConnection68);
				oleDbCommand68.ExecuteNonQuery();
				cmdText57 = "UPDATE examenesdetL SET col= 1";
				oleDbCommand68.CommandText = cmdText57;
				oleDbCommand68.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex119)
			{
				ProjectData.SetProjectError(ex119);
				Exception ex120 = ex119;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection69 = new OleDbConnection(servidorlab);
				string cmdText58 = "ALTER TABLE examenestmpL ADD col SmallInt";
				oleDbConnection69.Open();
				OleDbCommand oleDbCommand69 = new OleDbCommand(cmdText58, oleDbConnection69);
				oleDbCommand69.ExecuteNonQuery();
				cmdText58 = "UPDATE examenestmpL SET col= 1";
				oleDbCommand69.CommandText = cmdText58;
				oleDbCommand69.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex121)
			{
				ProjectData.SetProjectError(ex121);
				Exception ex122 = ex121;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection70 = new OleDbConnection(servidorlab);
				string cmdText59 = "ALTER TABLE parametrosgloL ADD alterI NVarChar(5), alterS NVarChar(5), criticoI NVarChar(5), criticoS NVarChar(5), marca NVarChar(1), maxHT1 SmallInt, maxHT2 SmallInt, maxHL1 SmallInt, maxHC2 SmallInt";
				oleDbConnection70.Open();
				OleDbCommand oleDbCommand70 = new OleDbCommand(cmdText59, oleDbConnection70);
				oleDbCommand70.ExecuteNonQuery();
				cmdText59 = "UPDATE parametrosgloL SET alterI= '(<)', alterS= '(>)', criticoI= '(<<)', criticoS= '(>>)', marca= '>', maxHT1= 54, maxHT2= 50, maxHL1= 54, maxHC2= 25";
				oleDbCommand70.CommandText = cmdText59;
				oleDbCommand70.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex123)
			{
				ProjectData.SetProjectError(ex123);
				Exception ex124 = ex123;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection71 = new OleDbConnection(servidorlab);
				string cmdText60 = "ALTER TABLE parametrosgloL ADD pagodirecto SmallInt, acumulativo SmallInt";
				oleDbConnection71.Open();
				OleDbCommand oleDbCommand71 = new OleDbCommand(cmdText60, oleDbConnection71);
				oleDbCommand71.ExecuteNonQuery();
				cmdText60 = "UPDATE parametrosgloL SET pagodirecto= 0, acumulativo= 1";
				oleDbCommand71.CommandText = cmdText60;
				oleDbCommand71.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex125)
			{
				ProjectData.SetProjectError(ex125);
				Exception ex126 = ex125;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection72 = new OleDbConnection(servidorlab);
				string cmdText61 = "ALTER TABLE parametrosgloL ADD version NVarChar(10), actualizada SmallInt";
				oleDbConnection72.Open();
				OleDbCommand oleDbCommand72 = new OleDbCommand(cmdText61, oleDbConnection72);
				oleDbCommand72.ExecuteNonQuery();
				cmdText61 = "UPDATE parametrosgloL SET version= '', actualizada= 0";
				oleDbCommand72.CommandText = cmdText61;
				oleDbCommand72.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex127)
			{
				ProjectData.SetProjectError(ex127);
				Exception ex128 = ex127;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection73 = new OleDbConnection(servidorlab);
				string cmdText62 = "ALTER TABLE parametrosgloL ADD revision SmallInt";
				oleDbConnection73.Open();
				OleDbCommand oleDbCommand73 = new OleDbCommand(cmdText62, oleDbConnection73);
				oleDbCommand73.ExecuteNonQuery();
				cmdText62 = "UPDATE parametrosgloL SET revision= 0";
				oleDbCommand73.CommandText = cmdText62;
				oleDbCommand73.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex129)
			{
				ProjectData.SetProjectError(ex129);
				Exception ex130 = ex129;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection74 = new OleDbConnection(servidorlab);
				string cmdText63 = "ALTER TABLE programacionesL ADD item21 NVarChar(50), item22 NVarChar(50), item23 NVarChar(50), item24 NVarChar(50), item25 NVarChar(50), item26 NVarChar(50), item27 NVarChar(50), item28 NVarChar(50), item29 NVarChar(50), item30 NVarChar(50)";
				oleDbConnection74.Open();
				OleDbCommand oleDbCommand74 = new OleDbCommand(cmdText63, oleDbConnection74);
				oleDbCommand74.ExecuteNonQuery();
				cmdText63 = "DELETE FROM programacionesL";
				oleDbCommand74.CommandText = cmdText63;
				oleDbCommand74.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex131)
			{
				ProjectData.SetProjectError(ex131);
				Exception ex132 = ex131;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection75 = new OleDbConnection(servidorlab);
				string cmdText64 = "ALTER TABLE programacionesL ADD item31 NVarChar(50), item32 NVarChar(50)";
				oleDbConnection75.Open();
				OleDbCommand oleDbCommand75 = new OleDbCommand(cmdText64, oleDbConnection75);
				oleDbCommand75.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex133)
			{
				ProjectData.SetProjectError(ex133);
				Exception ex134 = ex133;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection76 = new OleDbConnection(servidorlab);
				string cmdText65 = "ALTER TABLE programacionesL ADD item33 NVarChar(50)";
				oleDbConnection76.Open();
				OleDbCommand oleDbCommand76 = new OleDbCommand(cmdText65, oleDbConnection76);
				oleDbCommand76.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex135)
			{
				ProjectData.SetProjectError(ex135);
				Exception ex136 = ex135;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection77 = new OleDbConnection(servidorlab);
				string cmdText66 = "ALTER TABLE programacionesL ADD item34 NVarChar(50), item35 NVarChar(50), item36 NVarChar(50), item37 NVarChar(50), item38 NVarChar(50), item39 NVarChar(50), item40 NVarChar(50), item41 NVarChar(50), item42 NVarChar(50), item43 NVarChar(50), item44 NVarChar(50), item45 NVarChar(50), item46 NVarChar(50), item47 NVarChar(50), item48 NVarChar(50), item49 NVarChar(50), item50 NVarChar(50)";
				oleDbConnection77.Open();
				OleDbCommand oleDbCommand77 = new OleDbCommand(cmdText66, oleDbConnection77);
				oleDbCommand77.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex137)
			{
				ProjectData.SetProjectError(ex137);
				Exception ex138 = ex137;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection78 = new OleDbConnection(servidorlab);
				string cmdText67 = "ALTER TABLE elementosdetL ADD alternativa BigInt";
				oleDbConnection78.Open();
				OleDbCommand oleDbCommand78 = new OleDbCommand(cmdText67, oleDbConnection78);
				oleDbCommand78.ExecuteNonQuery();
				cmdText67 = "UPDATE elementosdetL SET alternativa= 0";
				oleDbCommand78.CommandText = cmdText67;
				oleDbCommand78.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex139)
			{
				ProjectData.SetProjectError(ex139);
				Exception ex140 = ex139;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection79 = new OleDbConnection(servidorlab);
				string cmdText68 = "ALTER TABLE examenesdetL ADD ajusteX SmallInt, ajusteY SmallInt";
				oleDbConnection79.Open();
				OleDbCommand oleDbCommand79 = new OleDbCommand(cmdText68, oleDbConnection79);
				oleDbCommand79.ExecuteNonQuery();
				cmdText68 = "UPDATE examenesdetL SET ajusteX= 0, ajusteY= 0";
				oleDbCommand79.CommandText = cmdText68;
				oleDbCommand79.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex141)
			{
				ProjectData.SetProjectError(ex141);
				Exception ex142 = ex141;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection80 = new OleDbConnection(servidorlab);
				string cmdText69 = "ALTER TABLE examenestmpL ADD ajusteX SmallInt, ajusteY SmallInt";
				oleDbConnection80.Open();
				OleDbCommand oleDbCommand80 = new OleDbCommand(cmdText69, oleDbConnection80);
				oleDbCommand80.ExecuteNonQuery();
				cmdText69 = "UPDATE examenestmpL SET ajusteX= 0, ajusteY= 0";
				oleDbCommand80.CommandText = cmdText69;
				oleDbCommand80.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex143)
			{
				ProjectData.SetProjectError(ex143);
				Exception ex144 = ex143;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection81 = new OleDbConnection(servidorlab);
				string cmdText70 = "ALTER TABLE examenesdefL ADD columnas SmallInt";
				oleDbConnection81.Open();
				OleDbCommand oleDbCommand81 = new OleDbCommand(cmdText70, oleDbConnection81);
				oleDbCommand81.ExecuteNonQuery();
				cmdText70 = "UPDATE examenesdefL SET columnas= 1";
				oleDbCommand81.CommandText = cmdText70;
				oleDbCommand81.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex145)
			{
				ProjectData.SetProjectError(ex145);
				Exception ex146 = ex145;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection82 = new OleDbConnection(servidorlab);
				string cmdText71 = "ALTER TABLE analizadoresL ADD formato NVarChar(10)";
				oleDbConnection82.Open();
				OleDbCommand oleDbCommand82 = new OleDbCommand(cmdText71, oleDbConnection82);
				oleDbCommand82.ExecuteNonQuery();
				cmdText71 = "UPDATE analizadoresL SET formato= '0010011'";
				oleDbCommand82.CommandText = cmdText71;
				oleDbCommand82.ExecuteNonQuery();
				OleDbConnection oleDbConnection83 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand83 = new OleDbCommand("SELECT * FROM analizadoresL", oleDbConnection83);
				using (oleDbConnection83)
				{
					oleDbConnection83.Open();
					OleDbDataReader oleDbDataReader8 = oleDbCommand83.ExecuteReader();
					if (oleDbDataReader8.HasRows)
					{
						OleDbConnection oleDbConnection84;
						OleDbCommand oleDbCommand84;
						string text4;
						object objectValue2;
						for (; oleDbDataReader8.Read(); oleDbConnection84 = new OleDbConnection(servidorlab), oleDbCommand84 = new OleDbCommand("UPDATE analizadoresL SET formato= '" + text4 + "' WHERE nombre= '" + oleDbDataReader8["nombre"].ToString() + "'", oleDbConnection84), oleDbConnection84.Open(), objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand84.ExecuteScalar()), oleDbConnection84.Close())
						{
							text4 = "";
							int num9 = Conversions.ToInteger(oleDbDataReader8["tipo"]);
							if ((num9 == 10 || num9 == 20 || num9 == 30 || num9 == 40 || num9 == 90) ? true : false)
							{
								text4 = "0010011";
								continue;
							}
							switch (num9)
							{
							case 91:
								text4 = "1001100";
								continue;
							case 11:
								text4 = "1100011";
								continue;
							case 21:
								text4 = "0001111";
								continue;
							case 22:
								text4 = "0011011";
								continue;
							case 23:
								text4 = "0011111";
								continue;
							default:
								if (0 == 0)
								{
									continue;
								}
								break;
							case 32:
							case 92:
								break;
							}
							text4 = "0010111";
						}
					}
				}
				num++;
			}
			catch (Exception ex147)
			{
				ProjectData.SetProjectError(ex147);
				Exception ex148 = ex147;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection85 = new OleDbConnection(servidorlab);
				string cmdText72 = "ALTER TABLE elementosdefL ADD columna SmallInt, estadistica SmallInt";
				oleDbConnection85.Open();
				OleDbCommand oleDbCommand85 = new OleDbCommand(cmdText72, oleDbConnection85);
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 0, estadistica= 0";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 14, estadistica= 1 WHERE numero= 1";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 15, estadistica= 1 WHERE numero= 5";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 16, estadistica= 1 WHERE numero= 6";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 17, estadistica= 1 WHERE numero= 7";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 18, estadistica= 1 WHERE numero= 8";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 19, estadistica= 1 WHERE numero= 9";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 20, estadistica= 1 WHERE numero= 10";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 9, estadistica= 1 WHERE numero= 11";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 10, estadistica= 1 WHERE numero= 12";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 11, estadistica= 1 WHERE numero= 13";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 12, estadistica= 1 WHERE numero= 14";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 13, estadistica= 1 WHERE numero= 15";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 5, estadistica= 1 WHERE numero= 24";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 7, estadistica= 1 WHERE numero= 25";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 6, estadistica= 1 WHERE numero= 26";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 1, estadistica= 1 WHERE numero= 27";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 2, estadistica= 1 WHERE numero= 30";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 4, estadistica= 1 WHERE numero= 31";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 3, estadistica= 1 WHERE numero= 32";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 21, estadistica= 1 WHERE numero= 37";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				cmdText72 = "UPDATE elementosdefL SET columna= 8, estadistica= 1 WHERE numero= 45";
				oleDbCommand85.CommandText = cmdText72;
				oleDbCommand85.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex149)
			{
				ProjectData.SetProjectError(ex149);
				Exception ex150 = ex149;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection86 = new OleDbConnection(servidorlab);
				string cmdText73 = "ALTER TABLE parametrosgloL ADD finicio NVarChar(10)";
				oleDbConnection86.Open();
				OleDbCommand oleDbCommand86 = new OleDbCommand(cmdText73, oleDbConnection86);
				oleDbCommand86.ExecuteNonQuery();
				cmdText73 = "UPDATE parametrosgloL SET finicio= '" + Class4.FechaInicio() + "'";
				oleDbCommand86.CommandText = cmdText73;
				oleDbCommand86.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex151)
			{
				ProjectData.SetProjectError(ex151);
				Exception ex152 = ex151;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection87 = new OleDbConnection(servidorlab);
				string cmdText74 = "ALTER TABLE parametroslocL ADD ingreso SmallInt";
				oleDbConnection87.Open();
				OleDbCommand oleDbCommand87 = new OleDbCommand(cmdText74, oleDbConnection87);
				oleDbCommand87.ExecuteNonQuery();
				cmdText74 = "UPDATE parametroslocL SET ingreso= 0";
				oleDbCommand87.CommandText = cmdText74;
				oleDbCommand87.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex153)
			{
				ProjectData.SetProjectError(ex153);
				Exception ex154 = ex153;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection88 = new OleDbConnection(servidorlab);
				string cmdText75 = "ALTER TABLE pacientesL ADD alternativo NVarChar(15)";
				oleDbConnection88.Open();
				OleDbCommand oleDbCommand88 = new OleDbCommand(cmdText75, oleDbConnection88);
				oleDbCommand88.ExecuteNonQuery();
				cmdText75 = "UPDATE pacientesL SET alternativo= ''";
				oleDbCommand88.CommandText = cmdText75;
				oleDbCommand88.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex155)
			{
				ProjectData.SetProjectError(ex155);
				Exception ex156 = ex155;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection89 = new OleDbConnection(servidorlab);
				string cmdText76 = "ALTER TABLE examenesdefL ADD controlable SmallInt";
				oleDbConnection89.Open();
				OleDbCommand oleDbCommand89 = new OleDbCommand(cmdText76, oleDbConnection89);
				oleDbCommand89.ExecuteNonQuery();
				cmdText76 = "UPDATE examenesdefL SET controlable= 0";
				oleDbCommand89.CommandText = cmdText76;
				oleDbCommand89.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex157)
			{
				ProjectData.SetProjectError(ex157);
				Exception ex158 = ex157;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection90 = new OleDbConnection(servidorlab);
				string cmdText77 = "ALTER TABLE examenesdefL ADD recepcionable SmallInt";
				oleDbConnection90.Open();
				OleDbCommand oleDbCommand90 = new OleDbCommand(cmdText77, oleDbConnection90);
				oleDbCommand90.ExecuteNonQuery();
				cmdText77 = "UPDATE examenesdefL SET recepcionable= 0";
				oleDbCommand90.CommandText = cmdText77;
				oleDbCommand90.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex159)
			{
				ProjectData.SetProjectError(ex159);
				Exception ex160 = ex159;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection91 = new OleDbConnection(servidorlab);
				string cmdText78 = "ALTER TABLE examenesdefL ADD repetible SmallInt";
				oleDbConnection91.Open();
				OleDbCommand oleDbCommand91 = new OleDbCommand(cmdText78, oleDbConnection91);
				oleDbCommand91.ExecuteNonQuery();
				cmdText78 = "UPDATE examenesdefL SET repetible= planilla";
				oleDbCommand91.CommandText = cmdText78;
				oleDbCommand91.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex161)
			{
				ProjectData.SetProjectError(ex161);
				Exception ex162 = ex161;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection92 = new OleDbConnection(servidorlab);
				string cmdText79 = "ALTER TABLE examenesdefL ADD externalizable SmallInt";
				oleDbConnection92.Open();
				OleDbCommand oleDbCommand92 = new OleDbCommand(cmdText79, oleDbConnection92);
				oleDbCommand92.ExecuteNonQuery();
				cmdText79 = "UPDATE examenesdefL SET externalizable= asociado1";
				oleDbCommand92.CommandText = cmdText79;
				oleDbCommand92.ExecuteNonQuery();
				cmdText79 = "UPDATE examenesdefL SET asociado1= asociado2";
				oleDbCommand92.CommandText = cmdText79;
				oleDbCommand92.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex163)
			{
				ProjectData.SetProjectError(ex163);
				Exception ex164 = ex163;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection93 = new OleDbConnection(servidorlab);
				string cmdText80 = "ALTER TABLE examenesdetL ADD texto6 NVarChar(15), texto7 NVarChar(15)";
				oleDbConnection93.Open();
				OleDbCommand oleDbCommand93 = new OleDbCommand(cmdText80, oleDbConnection93);
				oleDbCommand93.ExecuteNonQuery();
				cmdText80 = "UPDATE examenesdetL SET texto6= '', texto7= ''";
				oleDbCommand93.CommandText = cmdText80;
				oleDbCommand93.ExecuteNonQuery();
				cmdText80 = "ALTER TABLE examenestmpL ADD texto6 NVarChar(15), texto7 NVarChar(15)";
				oleDbCommand93.CommandText = cmdText80;
				oleDbCommand93.ExecuteNonQuery();
				cmdText80 = "UPDATE examenestmpL SET texto6= '', texto7= ''";
				oleDbCommand93.CommandText = cmdText80;
				oleDbCommand93.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex165)
			{
				ProjectData.SetProjectError(ex165);
				Exception ex166 = ex165;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection94 = new OleDbConnection(servidorlab);
				string cmdText81 = "ALTER TABLE examenesdefL ADD factor SmallInt";
				oleDbConnection94.Open();
				OleDbCommand oleDbCommand94 = new OleDbCommand(cmdText81, oleDbConnection94);
				oleDbCommand94.ExecuteNonQuery();
				cmdText81 = "UPDATE examenesdefL SET factor= 1";
				oleDbCommand94.CommandText = cmdText81;
				oleDbCommand94.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex167)
			{
				ProjectData.SetProjectError(ex167);
				Exception ex168 = ex167;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection95 = new OleDbConnection(servidorlab);
				string cmdText82 = "ALTER TABLE parametrosgloL ADD multiple SmallInt";
				oleDbConnection95.Open();
				OleDbCommand oleDbCommand95 = new OleDbCommand(cmdText82, oleDbConnection95);
				oleDbCommand95.ExecuteNonQuery();
				cmdText82 = "UPDATE parametrosgloL SET multiple= 0";
				oleDbCommand95.CommandText = cmdText82;
				oleDbCommand95.ExecuteNonQuery();
				cmdText82 = "UPDATE elementosdetL SET formato= 0 WHERE numero= 2";
				oleDbCommand95.CommandText = cmdText82;
				oleDbCommand95.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex169)
			{
				ProjectData.SetProjectError(ex169);
				Exception ex170 = ex169;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection96 = new OleDbConnection(servidorlab);
				string cmdText83 = "ALTER TABLE parametrosgloL ADD integracion SmallInt";
				oleDbConnection96.Open();
				OleDbCommand oleDbCommand96 = new OleDbCommand(cmdText83, oleDbConnection96);
				oleDbCommand96.ExecuteNonQuery();
				cmdText83 = "UPDATE parametrosgloL SET integracion= 0";
				oleDbCommand96.CommandText = cmdText83;
				oleDbCommand96.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex171)
			{
				ProjectData.SetProjectError(ex171);
				Exception ex172 = ex171;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection97 = new OleDbConnection(servidorlab);
				string cmdText84 = "ALTER TABLE etiquetasL ADD procedencia NVarChar(5)";
				oleDbConnection97.Open();
				OleDbCommand oleDbCommand97 = new OleDbCommand(cmdText84, oleDbConnection97);
				oleDbCommand97.ExecuteNonQuery();
				cmdText84 = "UPDATE etiquetasL SET procedencia= ''";
				oleDbCommand97.CommandText = cmdText84;
				oleDbCommand97.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex173)
			{
				ProjectData.SetProjectError(ex173);
				Exception ex174 = ex173;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection98 = new OleDbConnection(servidorlab);
				string cmdText85 = "ALTER TABLE parametrosgloL ADD frecuencias NVarChar(25)";
				oleDbConnection98.Open();
				OleDbCommand oleDbCommand98 = new OleDbCommand(cmdText85, oleDbConnection98);
				oleDbCommand98.ExecuteNonQuery();
				cmdText85 = "UPDATE parametrosgloL SET frecuencias= '0000000000000000000000000'";
				oleDbCommand98.CommandText = cmdText85;
				oleDbCommand98.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex175)
			{
				ProjectData.SetProjectError(ex175);
				Exception ex176 = ex175;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection99 = new OleDbConnection(servidorlab);
				string cmdText86 = "ALTER TABLE usuariosL ADD ingresos SmallInt";
				oleDbConnection99.Open();
				OleDbCommand oleDbCommand99 = new OleDbCommand(cmdText86, oleDbConnection99);
				oleDbCommand99.ExecuteNonQuery();
				cmdText86 = "UPDATE usuariosL SET ingresos= ingreso + 10";
				oleDbCommand99.CommandText = cmdText86;
				oleDbCommand99.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex177)
			{
				ProjectData.SetProjectError(ex177);
				Exception ex178 = ex177;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection100 = new OleDbConnection(servidorlab);
				string text5 = "ALTER TABLE elementosdetL ADD ";
				text5 += "asociado1 NVarChar(15), asociado2 NVarChar(15), asociado3 NVarChar(15), asociado4 NVarChar(15), asociado5 NVarChar(15), asociado6 NVarChar(15), asociado7 NVarChar(15), asociado8 NVarChar(15), asociado9 NVarChar(15), asociado10 NVarChar(15), ";
				text5 += "asociado11 NVarChar(15), asociado12 NVarChar(15), asociado13 NVarChar(15), asociado14 NVarChar(15), asociado15 NVarChar(15), asociado16 NVarChar(15), asociado17 NVarChar(15), asociado18 NVarChar(15), asociado19 NVarChar(15), asociado20 NVarChar(15), ";
				text5 += "asociado21 NVarChar(15), asociado22 NVarChar(15), asociado23 NVarChar(15), asociado24 NVarChar(15), asociado25 NVarChar(15), asociado26 NVarChar(15), asociado27 NVarChar(15), asociado28 NVarChar(15), asociado29 NVarChar(15), asociado30 NVarChar(15), ";
				text5 += "asociado31 NVarChar(15), asociado32 NVarChar(15), asociado33 NVarChar(15), asociado34 NVarChar(15), asociado35 NVarChar(15), asociado36 NVarChar(15), asociado37 NVarChar(15), asociado38 NVarChar(15), asociado39 NVarChar(15), asociado40 NVarChar(15), ";
				text5 += "asociado41 NVarChar(15), asociado42 NVarChar(15), asociado43 NVarChar(15), asociado44 NVarChar(15), asociado45 NVarChar(15), asociado46 NVarChar(15), asociado47 NVarChar(15), asociado48 NVarChar(15), asociado49 NVarChar(15), asociado50 NVarChar(15)";
				oleDbConnection100.Open();
				OleDbCommand oleDbCommand100 = new OleDbCommand(text5, oleDbConnection100);
				oleDbCommand100.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex179)
			{
				ProjectData.SetProjectError(ex179);
				Exception ex180 = ex179;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection101 = new OleDbConnection(servidorlab);
				string cmdText87 = "ALTER TABLE examenesdetL ADD numero4 SmallInt";
				oleDbConnection101.Open();
				OleDbCommand oleDbCommand101 = new OleDbCommand(cmdText87, oleDbConnection101);
				oleDbCommand101.ExecuteNonQuery();
				cmdText87 = "UPDATE examenesdetL SET numero4= 0";
				oleDbCommand101.CommandText = cmdText87;
				oleDbCommand101.ExecuteNonQuery();
				cmdText87 = "ALTER TABLE examenestmpL ADD numero4 SmallInt";
				oleDbCommand101.CommandText = cmdText87;
				oleDbCommand101.ExecuteNonQuery();
				cmdText87 = "UPDATE examenestmpL SET numero4= 0";
				oleDbCommand101.CommandText = cmdText87;
				oleDbCommand101.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex181)
			{
				ProjectData.SetProjectError(ex181);
				Exception ex182 = ex181;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection102 = new OleDbConnection(servidorlab);
				string cmdText88 = "ALTER TABLE elementosdefL ADD asociados NVarChar(15)";
				oleDbConnection102.Open();
				OleDbCommand oleDbCommand102 = new OleDbCommand(cmdText88, oleDbConnection102);
				oleDbCommand102.ExecuteNonQuery();
				cmdText88 = "UPDATE elementosdefL SET asociados= ''";
				oleDbCommand102.CommandText = cmdText88;
				oleDbCommand102.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex183)
			{
				ProjectData.SetProjectError(ex183);
				Exception ex184 = ex183;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection103 = new OleDbConnection(servidorlab);
				string cmdText89 = "ALTER TABLE parametrosgloL ADD auto SmallInt";
				oleDbConnection103.Open();
				OleDbCommand oleDbCommand103 = new OleDbCommand(cmdText89, oleDbConnection103);
				oleDbCommand103.ExecuteNonQuery();
				cmdText89 = "UPDATE parametrosgloL SET auto= 1";
				oleDbCommand103.CommandText = cmdText89;
				oleDbCommand103.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex185)
			{
				ProjectData.SetProjectError(ex185);
				Exception ex186 = ex185;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection104 = new OleDbConnection(servidorlab);
				string cmdText90 = "ALTER TABLE usuariosL ADD habilitado SmallInt";
				oleDbConnection104.Open();
				OleDbCommand oleDbCommand104 = new OleDbCommand(cmdText90, oleDbConnection104);
				oleDbCommand104.ExecuteNonQuery();
				cmdText90 = "UPDATE usuariosL SET habilitado= 1";
				oleDbCommand104.CommandText = cmdText90;
				oleDbCommand104.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex187)
			{
				ProjectData.SetProjectError(ex187);
				Exception ex188 = ex187;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection105 = new OleDbConnection(servidorlab);
				string cmdText91 = "ALTER TABLE examenesdefL ADD desvalidable SmallInt";
				oleDbConnection105.Open();
				OleDbCommand oleDbCommand105 = new OleDbCommand(cmdText91, oleDbConnection105);
				oleDbCommand105.ExecuteNonQuery();
				cmdText91 = "UPDATE examenesdefL SET desvalidable= 0";
				oleDbCommand105.CommandText = cmdText91;
				oleDbCommand105.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex189)
			{
				ProjectData.SetProjectError(ex189);
				Exception ex190 = ex189;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection106 = new OleDbConnection(servidorlab);
				string text6 = "CREATE TABLE examenesgruL (codigo NVarChar(5), nombre NVarChar(50), habilitado SmallInt, ";
				text6 += "codigo1 NVarChar(15), codigo2 NVarChar(15), codigo3 NVarChar(15), codigo4 NVarChar(15), codigo5 NVarChar(15), codigo6 NVarChar(15), codigo7 NVarChar(15), codigo8 NVarChar(15), codigo9 NVarChar(15), codigo10 NVarChar(15), ";
				text6 += "codigo11 NVarChar(15), codigo12 NVarChar(15), codigo13 NVarChar(15), codigo14 NVarChar(15), codigo15 NVarChar(15), codigo16 NVarChar(15), codigo17 NVarChar(15), codigo18 NVarChar(15), codigo19 NVarChar(15), codigo20 NVarChar(15), ";
				text6 += "codigo21 NVarChar(15), codigo22 NVarChar(15), codigo23 NVarChar(15), codigo24 NVarChar(15), codigo25 NVarChar(15), codigo26 NVarChar(15), codigo27 NVarChar(15), codigo28 NVarChar(15), codigo29 NVarChar(15), codigo30 NVarChar(15), ";
				text6 += "codigo31 NVarChar(15), codigo32 NVarChar(15), codigo33 NVarChar(15), codigo34 NVarChar(15), codigo35 NVarChar(15), codigo36 NVarChar(15), codigo37 NVarChar(15), codigo38 NVarChar(15), codigo39 NVarChar(15), codigo40 NVarChar(15), ";
				text6 += "codigo41 NVarChar(15), codigo42 NVarChar(15), codigo43 NVarChar(15), codigo44 NVarChar(15), codigo45 NVarChar(15), codigo46 NVarChar(15), codigo47 NVarChar(15), codigo48 NVarChar(15), codigo49 NVarChar(15), codigo50 NVarChar(15))";
				oleDbConnection106.Open();
				OleDbCommand oleDbCommand106 = new OleDbCommand(text6, oleDbConnection106);
				oleDbCommand106.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex191)
			{
				ProjectData.SetProjectError(ex191);
				Exception ex192 = ex191;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection107 = new OleDbConnection(servidorlab);
				string text7 = "ALTER TABLE examenesgruL ADD codigo51 NVarChar(15), codigo52 NVarChar(15), codigo53 NVarChar(15), codigo54 NVarChar(15), codigo55 NVarChar(15), codigo56 NVarChar(15), codigo57 NVarChar(15), codigo58 NVarChar(15), codigo59 NVarChar(15), codigo60 NVarChar(15), ";
				text7 += "codigo61 NVarChar(15), codigo62 NVarChar(15), codigo63 NVarChar(15), codigo64 NVarChar(15), codigo65 NVarChar(15), codigo66 NVarChar(15), codigo67 NVarChar(15), codigo68 NVarChar(15), codigo69 NVarChar(15), codigo70 NVarChar(15), ";
				text7 += "codigo71 NVarChar(15), codigo72 NVarChar(15), codigo73 NVarChar(15), codigo74 NVarChar(15), codigo75 NVarChar(15), codigo76 NVarChar(15), codigo77 NVarChar(15), codigo78 NVarChar(15), codigo79 NVarChar(15), codigo80 NVarChar(15), ";
				text7 += "codigo81 NVarChar(15), codigo82 NVarChar(15), codigo83 NVarChar(15), codigo84 NVarChar(15), codigo85 NVarChar(15), codigo86 NVarChar(15), codigo87 NVarChar(15), codigo88 NVarChar(15), codigo89 NVarChar(15), codigo90 NVarChar(15), ";
				text7 += "codigo91 NVarChar(15), codigo92 NVarChar(15), codigo93 NVarChar(15), codigo94 NVarChar(15), codigo95 NVarChar(15), codigo96 NVarChar(15), codigo97 NVarChar(15), codigo98 NVarChar(15), codigo99 NVarChar(15), codigo100 NVarChar(15)";
				oleDbConnection107.Open();
				OleDbCommand oleDbCommand107 = new OleDbCommand(text7, oleDbConnection107);
				oleDbCommand107.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex193)
			{
				ProjectData.SetProjectError(ex193);
				Exception ex194 = ex193;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection108 = new OleDbConnection(servidorlab);
				string cmdText92 = "ALTER TABLE etiquetasL ADD cmd12 NVarChar(100), cmd13 NVarChar(100), cmd14 NVarChar(15), cmd15 NVarChar(15)";
				oleDbConnection108.Open();
				OleDbCommand oleDbCommand108 = new OleDbCommand(cmdText92, oleDbConnection108);
				oleDbCommand108.ExecuteNonQuery();
				cmdText92 = "ALTER TABLE etiquetasL DROP COLUMN n, procedencia";
				oleDbCommand108.CommandText = cmdText92;
				oleDbCommand108.ExecuteNonQuery();
				cmdText92 = "ALTER TABLE etiquetasL ADD n Int, procedencia NVarChar(5)";
				oleDbCommand108.CommandText = cmdText92;
				oleDbCommand108.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex195)
			{
				ProjectData.SetProjectError(ex195);
				Exception ex196 = ex195;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection109 = new OleDbConnection(servidorlab);
				string cmdText93 = "ALTER TABLE examenesdefL ADD replicas SmallInt";
				oleDbConnection109.Open();
				OleDbCommand oleDbCommand109 = new OleDbCommand(cmdText93, oleDbConnection109);
				oleDbCommand109.ExecuteNonQuery();
				cmdText93 = "UPDATE examenesdefL SET replicas= 1";
				oleDbCommand109.CommandText = cmdText93;
				oleDbCommand109.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex197)
			{
				ProjectData.SetProjectError(ex197);
				Exception ex198 = ex197;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection110 = new OleDbConnection(servidorlab);
				string cmdText94 = "ALTER TABLE parametrosgloL ADD sinbd SmallInt";
				oleDbConnection110.Open();
				OleDbCommand oleDbCommand110 = new OleDbCommand(cmdText94, oleDbConnection110);
				oleDbCommand110.ExecuteNonQuery();
				cmdText94 = "UPDATE parametrosgloL SET sinbd= 0";
				oleDbCommand110.CommandText = cmdText94;
				oleDbCommand110.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex199)
			{
				ProjectData.SetProjectError(ex199);
				Exception ex200 = ex199;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection111 = new OleDbConnection(servidorlab);
				string cmdText95 = "ALTER TABLE parametroslocL ADD red SmallInt";
				oleDbConnection111.Open();
				OleDbCommand oleDbCommand111 = new OleDbCommand(cmdText95, oleDbConnection111);
				oleDbCommand111.ExecuteNonQuery();
				cmdText95 = "UPDATE parametroslocL SET red= 1";
				oleDbCommand111.CommandText = cmdText95;
				oleDbCommand111.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex201)
			{
				ProjectData.SetProjectError(ex201);
				Exception ex202 = ex201;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection112 = new OleDbConnection(servidorlab);
				string cmdText96 = "ALTER TABLE parametrosgloL ADD especifico NVarChar(5)";
				oleDbConnection112.Open();
				OleDbCommand oleDbCommand112 = new OleDbCommand(cmdText96, oleDbConnection112);
				oleDbCommand112.ExecuteNonQuery();
				cmdText96 = "UPDATE parametrosgloL SET especifico= '1'";
				oleDbCommand112.CommandText = cmdText96;
				oleDbCommand112.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex203)
			{
				ProjectData.SetProjectError(ex203);
				Exception ex204 = ex203;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection113 = new OleDbConnection(servidorlab);
				string cmdText97 = "ALTER TABLE parametrosgloL ADD volumen SmallInt";
				oleDbConnection113.Open();
				OleDbCommand oleDbCommand113 = new OleDbCommand(cmdText97, oleDbConnection113);
				oleDbCommand113.ExecuteNonQuery();
				cmdText97 = "UPDATE parametrosgloL SET volumen= 0";
				oleDbCommand113.CommandText = cmdText97;
				oleDbCommand113.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex205)
			{
				ProjectData.SetProjectError(ex205);
				Exception ex206 = ex205;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection114 = new OleDbConnection(servidorlab);
				string cmdText98 = "ALTER TABLE parametrosgloL ADD ipwebalt NVarChar(15), usuariowebalt NVarChar(15), accesowebalt NVarChar(15)";
				oleDbConnection114.Open();
				OleDbCommand oleDbCommand114 = new OleDbCommand(cmdText98, oleDbConnection114);
				oleDbCommand114.ExecuteNonQuery();
				cmdText98 = "UPDATE parametrosgloL SET ipwebalt= '', usuariowebalt= '', accesowebalt= ''";
				oleDbCommand114.CommandText = cmdText98;
				oleDbCommand114.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex207)
			{
				ProjectData.SetProjectError(ex207);
				Exception ex208 = ex207;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection115 = new OleDbConnection(servidorlab);
				string cmdText99 = "ALTER TABLE examenesdefL ADD indicaciones NVarChar(50)";
				oleDbConnection115.Open();
				OleDbCommand oleDbCommand115 = new OleDbCommand(cmdText99, oleDbConnection115);
				oleDbCommand115.ExecuteNonQuery();
				cmdText99 = "UPDATE examenesdefL SET indicaciones= ''";
				oleDbCommand115.CommandText = cmdText99;
				oleDbCommand115.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex209)
			{
				ProjectData.SetProjectError(ex209);
				Exception ex210 = ex209;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection116 = new OleDbConnection(servidorlab);
				string cmdText100 = "ALTER TABLE parametrosgloL ADD marcas NVarChar(25)";
				oleDbConnection116.Open();
				OleDbCommand oleDbCommand116 = new OleDbCommand(cmdText100, oleDbConnection116);
				oleDbCommand116.ExecuteNonQuery();
				cmdText100 = "UPDATE parametrosgloL SET marcas= ';|' + marca + '|' + alteri + '|' + alters + '|' + criticoi + '|' + criticos";
				oleDbCommand116.CommandText = cmdText100;
				oleDbCommand116.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex211)
			{
				ProjectData.SetProjectError(ex211);
				Exception ex212 = ex211;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection117 = new OleDbConnection(servidorlab);
				string cmdText101 = "ALTER TABLE parametroslocL ADD parcial SmallInt";
				oleDbConnection117.Open();
				OleDbCommand oleDbCommand117 = new OleDbCommand(cmdText101, oleDbConnection117);
				oleDbCommand117.ExecuteNonQuery();
				cmdText101 = "UPDATE parametroslocL SET parcial= 0";
				oleDbCommand117.CommandText = cmdText101;
				oleDbCommand117.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex213)
			{
				ProjectData.SetProjectError(ex213);
				Exception ex214 = ex213;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection118 = new OleDbConnection(servidorlab);
				string cmdText102 = "ALTER TABLE elementosdefL ADD resultados SmallInt";
				oleDbConnection118.Open();
				OleDbCommand oleDbCommand118 = new OleDbCommand(cmdText102, oleDbConnection118);
				oleDbCommand118.ExecuteNonQuery();
				cmdText102 = "UPDATE elementosdefL SET resultados= 0";
				oleDbCommand118.CommandText = cmdText102;
				oleDbCommand118.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex215)
			{
				ProjectData.SetProjectError(ex215);
				Exception ex216 = ex215;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection119 = new OleDbConnection(servidorlab);
				string cmdText103 = "ALTER TABLE parametroslocL ADD predeterminado SmallInt";
				oleDbConnection119.Open();
				OleDbCommand oleDbCommand119 = new OleDbCommand(cmdText103, oleDbConnection119);
				oleDbCommand119.ExecuteNonQuery();
				cmdText103 = "UPDATE parametroslocL SET predeterminado= 0";
				oleDbCommand119.CommandText = cmdText103;
				oleDbCommand119.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex217)
			{
				ProjectData.SetProjectError(ex217);
				Exception ex218 = ex217;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection120 = new OleDbConnection(servidorlab);
				string cmdText104 = "ALTER TABLE elementosdefL ADD ingreso SmallInt, plural NVarChar(50)";
				oleDbConnection120.Open();
				OleDbCommand oleDbCommand120 = new OleDbCommand(cmdText104, oleDbConnection120);
				oleDbCommand120.ExecuteNonQuery();
				cmdText104 = "UPDATE elementosdefL SET ingreso= 0, plural= nombre";
				oleDbCommand120.CommandText = cmdText104;
				oleDbCommand120.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex219)
			{
				ProjectData.SetProjectError(ex219);
				Exception ex220 = ex219;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection121 = new OleDbConnection(servidorlab);
				string cmdText105 = "ALTER TABLE citacionesL ADD elemento16 NVarChar(5)";
				oleDbConnection121.Open();
				OleDbCommand oleDbCommand121 = new OleDbCommand(cmdText105, oleDbConnection121);
				oleDbCommand121.ExecuteNonQuery();
				cmdText105 = "UPDATE citacionesL SET elemento16= ''";
				oleDbCommand121.CommandText = cmdText105;
				oleDbCommand121.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex221)
			{
				ProjectData.SetProjectError(ex221);
				Exception ex222 = ex221;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection122 = new OleDbConnection(servidorlab);
				string cmdText106 = "ALTER TABLE parametrosgloL ADD bdweb NVarChar(100), bdweb2 NVarChar(100), ftpweb NVarChar(100), ftpweb2 NVarChar(100)";
				oleDbConnection122.Open();
				OleDbCommand oleDbCommand122 = new OleDbCommand(cmdText106, oleDbConnection122);
				oleDbCommand122.ExecuteNonQuery();
				OleDbConnection oleDbConnection123 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand123 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection123);
				string text8 = default;
				string text9 = default;
				string text10 = default;
				string text11 = default;
				using (oleDbConnection123)
				{
					oleDbConnection123.Open();
					OleDbDataReader oleDbDataReader9 = oleDbCommand123.ExecuteReader();
					if (oleDbDataReader9.HasRows)
					{
						oleDbDataReader9.Read();
						text8 = oleDbDataReader9["ipweb"].ToString() + ";lab" + oleDbDataReader9["idweb"].ToString() + ";" + oleDbDataReader9["usuarioweb"].ToString() + ";" + oleDbDataReader9["accesoweb"].ToString();
						text9 = ((Operators.CompareString(oleDbDataReader9["ipwebalt"].ToString(), "", TextCompare: false) == 0) ? ";;;" : (oleDbDataReader9["ipwebalt"].ToString() + ";lab" + oleDbDataReader9["idweb"].ToString() + ";" + oleDbDataReader9["usuariowebalt"].ToString() + ";" + oleDbDataReader9["accesowebalt"].ToString()));
						text10 = oleDbDataReader9["ipftp"].ToString() + ";" + oleDbDataReader9["subdominioweb"].ToString() + ";" + oleDbDataReader9["usuarioftp"].ToString() + ";" + oleDbDataReader9["accesoftp"].ToString();
						text11 = ";;;";
					}
				}
				cmdText106 = "UPDATE parametrosgloL SET bdweb= '" + text8 + "', bdweb2= '" + text9 + "', ftpweb= '" + text10 + "', ftpweb2= '" + text11 + "'";
				oleDbCommand122.CommandText = cmdText106;
				oleDbCommand122.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex223)
			{
				ProjectData.SetProjectError(ex223);
				Exception ex224 = ex223;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection124 = new OleDbConnection(servidorlab);
				string cmdText107 = "ALTER TABLE parametrosgloL ADD bdweb0 NVarChar(100), ftpweb0 NVarChar(100)";
				oleDbConnection124.Open();
				OleDbCommand oleDbCommand124 = new OleDbCommand(cmdText107, oleDbConnection124);
				oleDbCommand124.ExecuteNonQuery();
				cmdText107 = "UPDATE parametrosgloL SET bdweb0= ';;;', ftpweb0= ';;;'";
				oleDbCommand124.CommandText = cmdText107;
				oleDbCommand124.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex225)
			{
				ProjectData.SetProjectError(ex225);
				Exception ex226 = ex225;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection125 = new OleDbConnection(servidorlab);
				string cmdText108 = "ALTER TABLE parametroslocL ADD comportamiento NVarChar(15), propio NVarChar(10), externo NVarChar(50)";
				oleDbConnection125.Open();
				OleDbCommand oleDbCommand125 = new OleDbCommand(cmdText108, oleDbConnection125);
				oleDbCommand125.ExecuteNonQuery();
				cmdText108 = "UPDATE parametroslocL SET comportamiento= '000000000000000', propio= '', externo= ''";
				oleDbCommand125.CommandText = cmdText108;
				oleDbCommand125.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex227)
			{
				ProjectData.SetProjectError(ex227);
				Exception ex228 = ex227;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection126 = new OleDbConnection(servidorlab);
				string cmdText109 = "ALTER TABLE parametrosgloL ADD incorporacion SmallInt, web SmallInt";
				oleDbConnection126.Open();
				OleDbCommand oleDbCommand126 = new OleDbCommand(cmdText109, oleDbConnection126);
				oleDbCommand126.ExecuteNonQuery();
				cmdText109 = "UPDATE parametrosgloL SET incorporacion= 0, web= 0";
				oleDbCommand126.CommandText = cmdText109;
				oleDbCommand126.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex229)
			{
				ProjectData.SetProjectError(ex229);
				Exception ex230 = ex229;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection127 = new OleDbConnection(servidorlab);
				string cmdText110 = "ALTER TABLE elementosdetL ADD posicion BigInt";
				oleDbConnection127.Open();
				OleDbCommand oleDbCommand127 = new OleDbCommand(cmdText110, oleDbConnection127);
				oleDbCommand127.ExecuteNonQuery();
				cmdText110 = "UPDATE elementosdetL SET posicion= 0, formato= 0, habilitado= 1";
				oleDbCommand127.CommandText = cmdText110;
				oleDbCommand127.ExecuteNonQuery();
				cmdText110 = "UPDATE examenesdetL SET numero1= 1 WHERE tipo= 'Literal'";
				oleDbCommand127.CommandText = cmdText110;
				oleDbCommand127.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex231)
			{
				ProjectData.SetProjectError(ex231);
				Exception ex232 = ex231;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection128 = new OleDbConnection(servidorlab);
				string text12 = "CREATE TABLE elementos1L (codigo NVarChar(5), nombre NvarChar(50), sigla NVarChar(5), compacto NVarChar(50), habilitado SmallInt, selecto SmallInt, inicial BigInt, cupo BigInt, formato SmallInt, base NVarChar(100), grupo NVarChar(5), alternativa BigInt, bloqueo TinyInt, ";
				text12 += "asociado1 NVarChar(15), asociado2 NVarChar(15), asociado3 NVarChar(15), asociado4 NVarChar(15), asociado5 NVarChar(15), asociado6 NVarChar(15), asociado7 NVarChar(15), asociado8 NVarChar(15), asociado9 NVarChar(15), asociado10 NVarChar(15), ";
				text12 += "asociado11 NVarChar(15), asociado12 NVarChar(15), asociado13 NVarChar(15), asociado14 NVarChar(15), asociado15 NVarChar(15), asociado16 NVarChar(15), asociado17 NVarChar(15), asociado18 NVarChar(15), asociado19 NVarChar(15), asociado20 NVarChar(15), ";
				text12 += "asociado21 NVarChar(15), asociado22 NVarChar(15), asociado23 NVarChar(15), asociado24 NVarChar(15), asociado25 NVarChar(15), asociado26 NVarChar(15), asociado27 NVarChar(15), asociado28 NVarChar(15), asociado29 NVarChar(15), asociado30 NVarChar(15), ";
				text12 += "asociado31 NVarChar(15), asociado32 NVarChar(15), asociado33 NVarChar(15), asociado34 NVarChar(15), asociado35 NVarChar(15), asociado36 NVarChar(15), asociado37 NVarChar(15), asociado38 NVarChar(15), asociado39 NVarChar(15), asociado40 NVarChar(15), ";
				text12 += "asociado41 NVarChar(15), asociado42 NVarChar(15), asociado43 NVarChar(15), asociado44 NVarChar(15), asociado45 NVarChar(15), asociado46 NVarChar(15), asociado47 NVarChar(15), asociado48 NVarChar(15), asociado49 NVarChar(15), asociado50 NVarChar(15))";
				oleDbConnection128.Open();
				OleDbCommand oleDbCommand128 = new OleDbCommand(text12, oleDbConnection128);
				oleDbCommand128.ExecuteNonQuery();
				OleDbConnection oleDbConnection129 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand129 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 1 ORDER BY codigo", oleDbConnection129);
				using (oleDbConnection129)
				{
					oleDbConnection129.Open();
					OleDbDataReader oleDbDataReader10 = oleDbCommand129.ExecuteReader();
					if (oleDbDataReader10.HasRows)
					{
						while (oleDbDataReader10.Read())
						{
							text12 = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo, alternativa, bloqueo, ";
							text12 += "asociado1, asociado2, asociado3, asociado4, asociado5, asociado6, asociado7, asociado8, asociado9, asociado10, ";
							text12 += "asociado11, asociado12, asociado13, asociado14, asociado15, asociado16, asociado17, asociado18, asociado19, asociado20, ";
							text12 += "asociado21, asociado22, asociado23, asociado24, asociado25, asociado26, asociado27, asociado28, asociado29, asociado30, ";
							text12 += "asociado31, asociado32, asociado33, asociado34, asociado35, asociado36, asociado37, asociado38, asociado39, asociado40, ";
							text12 += "asociado41, asociado42, asociado43, asociado44, asociado45, asociado46, asociado47, asociado48, asociado49, asociado50) VALUES ('";
							text12 = text12 + oleDbDataReader10["codigo"].ToString() + "', '" + oleDbDataReader10["nombre"].ToString() + "', '" + oleDbDataReader10["sigla"].ToString() + "', '" + oleDbDataReader10["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["habilitado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["selecto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["cupo"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["formato"])) + ", '" + oleDbDataReader10["base"].ToString() + "', '" + oleDbDataReader10["grupo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["alternativa"])) + ", 0, '";
							text12 = text12 + oleDbDataReader10["asociado1"].ToString() + "', '" + oleDbDataReader10["asociado2"].ToString() + "', '" + oleDbDataReader10["asociado3"].ToString() + "', '" + oleDbDataReader10["asociado4"].ToString() + "', '" + oleDbDataReader10["asociado5"].ToString() + "', '" + oleDbDataReader10["asociado6"].ToString() + "', '" + oleDbDataReader10["asociado7"].ToString() + "', '" + oleDbDataReader10["asociado8"].ToString() + "', '" + oleDbDataReader10["asociado9"].ToString() + "', '" + oleDbDataReader10["asociado10"].ToString() + "', '";
							text12 = text12 + oleDbDataReader10["asociado11"].ToString() + "', '" + oleDbDataReader10["asociado12"].ToString() + "', '" + oleDbDataReader10["asociado13"].ToString() + "', '" + oleDbDataReader10["asociado14"].ToString() + "', '" + oleDbDataReader10["asociado15"].ToString() + "', '" + oleDbDataReader10["asociado16"].ToString() + "', '" + oleDbDataReader10["asociado17"].ToString() + "', '" + oleDbDataReader10["asociado18"].ToString() + "', '" + oleDbDataReader10["asociado19"].ToString() + "', '" + oleDbDataReader10["asociado20"].ToString() + "', '";
							text12 = text12 + oleDbDataReader10["asociado21"].ToString() + "', '" + oleDbDataReader10["asociado22"].ToString() + "', '" + oleDbDataReader10["asociado23"].ToString() + "', '" + oleDbDataReader10["asociado24"].ToString() + "', '" + oleDbDataReader10["asociado25"].ToString() + "', '" + oleDbDataReader10["asociado26"].ToString() + "', '" + oleDbDataReader10["asociado27"].ToString() + "', '" + oleDbDataReader10["asociado28"].ToString() + "', '" + oleDbDataReader10["asociado29"].ToString() + "', '" + oleDbDataReader10["asociado30"].ToString() + "', '";
							text12 = text12 + oleDbDataReader10["asociado31"].ToString() + "', '" + oleDbDataReader10["asociado32"].ToString() + "', '" + oleDbDataReader10["asociado33"].ToString() + "', '" + oleDbDataReader10["asociado34"].ToString() + "', '" + oleDbDataReader10["asociado35"].ToString() + "', '" + oleDbDataReader10["asociado36"].ToString() + "', '" + oleDbDataReader10["asociado37"].ToString() + "', '" + oleDbDataReader10["asociado38"].ToString() + "', '" + oleDbDataReader10["asociado39"].ToString() + "', '" + oleDbDataReader10["asociado40"].ToString() + "', '";
							text12 = text12 + oleDbDataReader10["asociado41"].ToString() + "', '" + oleDbDataReader10["asociado42"].ToString() + "', '" + oleDbDataReader10["asociado43"].ToString() + "', '" + oleDbDataReader10["asociado44"].ToString() + "', '" + oleDbDataReader10["asociado45"].ToString() + "', '" + oleDbDataReader10["asociado46"].ToString() + "', '" + oleDbDataReader10["asociado47"].ToString() + "', '" + oleDbDataReader10["asociado48"].ToString() + "', '" + oleDbDataReader10["asociado49"].ToString() + "', '" + oleDbDataReader10["asociado50"].ToString() + "')";
							oleDbCommand128.CommandText = text12;
							oleDbCommand128.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex233)
			{
				ProjectData.SetProjectError(ex233);
				Exception ex234 = ex233;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection130 = new OleDbConnection(servidorlab);
				string cmdText111 = "ALTER TABLE instanciasdefL ADD carga SmallInt";
				oleDbConnection130.Open();
				OleDbCommand oleDbCommand130 = new OleDbCommand(cmdText111, oleDbConnection130);
				oleDbCommand130.ExecuteNonQuery();
				cmdText111 = "UPDATE instanciasdefL SET carga= 0";
				oleDbCommand130.CommandText = cmdText111;
				oleDbCommand130.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex235)
			{
				ProjectData.SetProjectError(ex235);
				Exception ex236 = ex235;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection131 = new OleDbConnection(servidorlab);
				string cmdText112 = "ALTER TABLE parametroslocL ADD recepcion SmallInt";
				oleDbConnection131.Open();
				OleDbCommand oleDbCommand131 = new OleDbCommand(cmdText112, oleDbConnection131);
				oleDbCommand131.ExecuteNonQuery();
				cmdText112 = "UPDATE parametroslocL SET recepcion= 0";
				oleDbCommand131.CommandText = cmdText112;
				oleDbCommand131.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex237)
			{
				ProjectData.SetProjectError(ex237);
				Exception ex238 = ex237;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection132 = new OleDbConnection(servidorlab);
				string cmdText113 = "ALTER TABLE elementosdefL ADD ingresos SmallInt";
				oleDbConnection132.Open();
				OleDbCommand oleDbCommand132 = new OleDbCommand(cmdText113, oleDbConnection132);
				oleDbCommand132.ExecuteNonQuery();
				cmdText113 = "UPDATE elementosdefL SET ingresos= 0";
				oleDbCommand132.CommandText = cmdText113;
				oleDbCommand132.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex239)
			{
				ProjectData.SetProjectError(ex239);
				Exception ex240 = ex239;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection133 = new OleDbConnection(servidorlab);
				string cmdText114 = "ALTER TABLE agrupacionesL ADD subcarpeta NVarChar(15)";
				oleDbConnection133.Open();
				OleDbCommand oleDbCommand133 = new OleDbCommand(cmdText114, oleDbConnection133);
				oleDbCommand133.ExecuteNonQuery();
				cmdText114 = "UPDATE agrupacionesL SET subcarpeta= ''";
				oleDbCommand133.CommandText = cmdText114;
				oleDbCommand133.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex241)
			{
				ProjectData.SetProjectError(ex241);
				Exception ex242 = ex241;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection134 = new OleDbConnection(servidorlab);
				string cmdText115 = "ALTER TABLE analizadoresL ADD sigla NVarChar(5)";
				oleDbConnection134.Open();
				OleDbCommand oleDbCommand134 = new OleDbCommand(cmdText115, oleDbConnection134);
				oleDbCommand134.ExecuteNonQuery();
				cmdText115 = "UPDATE analizadoresL SET sigla= ''";
				oleDbCommand134.CommandText = cmdText115;
				oleDbCommand134.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex243)
			{
				ProjectData.SetProjectError(ex243);
				Exception ex244 = ex243;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection135 = new OleDbConnection(servidorlab);
				string cmdText116 = "ALTER TABLE instanciasdetL ADD tipo NVarChar(15), examen NVarChar(15)";
				oleDbConnection135.Open();
				OleDbCommand oleDbCommand135 = new OleDbCommand(cmdText116, oleDbConnection135);
				oleDbCommand135.ExecuteNonQuery();
				OleDbConnection oleDbConnection136 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand136 = new OleDbCommand("SELECT * FROM instanciasdetL", oleDbConnection136);
				using (oleDbConnection136)
				{
					oleDbConnection136.Open();
					OleDbDataReader oleDbDataReader11 = oleDbCommand136.ExecuteReader();
					if (oleDbDataReader11.HasRows)
					{
						while (oleDbDataReader11.Read())
						{
							string text13 = oleDbDataReader11["codigo"].ToString();
							cmdText116 = "UPDATE instanciasdetL SET tipo= '', examen= '" + Strings.Mid(text13, 5, 15).Trim() + "' WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader11["instancia"])) + " AND codigo= '" + text13 + "'";
							oleDbCommand135.CommandText = cmdText116;
							oleDbCommand135.ExecuteNonQuery();
						}
					}
				}
				cmdText116 = "ALTER TABLE instanciastmpL ADD tipo NVarChar(15), examen NVarChar(15)";
				oleDbCommand135.CommandText = cmdText116;
				oleDbCommand135.ExecuteNonQuery();
				cmdText116 = "DELETE FROM instanciastmpL";
				oleDbCommand135.CommandText = cmdText116;
				oleDbCommand135.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex245)
			{
				ProjectData.SetProjectError(ex245);
				Exception ex246 = ex245;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection137 = new OleDbConnection(servidorlab);
				string cmdText117 = "ALTER TABLE instanciasdetL ADD validable SmallInt";
				oleDbConnection137.Open();
				OleDbCommand oleDbCommand137 = new OleDbCommand(cmdText117, oleDbConnection137);
				oleDbCommand137.ExecuteNonQuery();
				cmdText117 = "UPDATE instanciasdetL SET validable= 1";
				oleDbCommand137.CommandText = cmdText117;
				oleDbCommand137.ExecuteNonQuery();
				cmdText117 = "ALTER TABLE instanciastmpL ADD validable SmallInt";
				oleDbCommand137.CommandText = cmdText117;
				oleDbCommand137.ExecuteNonQuery();
				cmdText117 = "DELETE FROM instanciastmpL";
				oleDbCommand137.CommandText = cmdText117;
				oleDbCommand137.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex247)
			{
				ProjectData.SetProjectError(ex247);
				Exception ex248 = ex247;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection138 = new OleDbConnection(servidorlab);
				string cmdText118 = "ALTER TABLE instanciasdefL ADD protocolo SmallInt, puerto BigInt, parametros NVarChar(15), ubicacion NVarChar(50), posicion NVarChar(10)";
				oleDbConnection138.Open();
				OleDbCommand oleDbCommand138 = new OleDbCommand(cmdText118, oleDbConnection138);
				oleDbCommand138.ExecuteNonQuery();
				OleDbConnection oleDbConnection139 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand139 = new OleDbCommand("SELECT * FROM instanciasdefL", oleDbConnection139);
				using (oleDbConnection139)
				{
					oleDbConnection139.Open();
					OleDbDataReader oleDbDataReader12 = oleDbCommand139.ExecuteReader();
					if (oleDbDataReader12.HasRows)
					{
						while (oleDbDataReader12.Read())
						{
							string sDest = oleDbDataReader12["conexion"].ToString();
							int num10 = Conversions.ToInteger(Strings.Mid(sDest, 1, 1));
							int num11 = Conversions.ToInteger(Strings.Mid(sDest, 2, 1));
							int num12 = 0;
							if (num10 != 4)
							{
								num12 = Conversions.ToInteger(Strings.Mid(sDest, 3, 5));
							}
							if (num12 == 11520)
							{
								num12 = 115200;
							}
							if (Operators.CompareString(Strings.Mid(sDest, 8, 1), "s", TextCompare: false) == 0)
							{
								StringType.MidStmtStr(ref sDest, 8, 1, "n");
							}
							string text14 = num12 + "," + Strings.Mid(sDest, 8, 1) + "," + Strings.Mid(sDest, 9, 1) + "," + Strings.Mid(sDest, 10, 1);
							cmdText118 = "UPDATE instanciasdefL SET protocolo= " + Conversions.ToString(num10) + ", puerto= " + Conversions.ToString(num11) + ", parametros= '" + text14 + "', ubicacion= '', posicion= ';' WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["instancia"]));
							oleDbCommand138.CommandText = cmdText118;
							oleDbCommand138.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex249)
			{
				ProjectData.SetProjectError(ex249);
				Exception ex250 = ex249;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection140 = new OleDbConnection(servidorlab);
				string cmdText119 = "ALTER TABLE examenesdefL ADD letra NVarChar(1)";
				oleDbConnection140.Open();
				OleDbCommand oleDbCommand140 = new OleDbCommand(cmdText119, oleDbConnection140);
				oleDbCommand140.ExecuteNonQuery();
				OleDbConnection oleDbConnection141 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand141 = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection141);
				using (oleDbConnection141)
				{
					oleDbConnection141.Open();
					OleDbDataReader oleDbDataReader13 = oleDbCommand141.ExecuteReader();
					if (oleDbDataReader13.HasRows)
					{
						string text15;
						for (; oleDbDataReader13.Read(); cmdText119 = "UPDATE examenesdefL SET letra= '" + text15 + "' WHERE codigo= '" + oleDbDataReader13["codigo"].ToString() + "'", oleDbCommand140.CommandText = cmdText119, oleDbCommand140.ExecuteNonQuery())
						{
							text15 = "";
							string str = oleDbDataReader13["nombre"].ToString();
							switch (Strings.Mid(str, 1, 1).ToUpper())
							{
							case "A":
							case "B":
							case "C":
							case "D":
							case "E":
							case "F":
							case "G":
							case "H":
							case "I":
							case "J":
							case "K":
							case "L":
							case "M":
							case "N":
							case "O":
							case "P":
							case "Q":
							case "R":
							case "S":
							case "T":
							case "U":
							case "V":
							case "W":
							case "X":
							case "Y":
							case "Z":
								if (true)
								{
									text15 = Strings.Mid(str, 1, 1).ToUpper();
									continue;
								}
								break;
							}
							text15 = "#";
						}
					}
				}
				num++;
			}
			catch (Exception ex251)
			{
				ProjectData.SetProjectError(ex251);
				Exception ex252 = ex251;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection142 = new OleDbConnection(servidorlab);
				string cmdText120 = "ALTER TABLE pacientesL ADD iniciales NVarChar(5)";
				oleDbConnection142.Open();
				OleDbCommand oleDbCommand142 = new OleDbCommand(cmdText120, oleDbConnection142);
				oleDbCommand142.ExecuteNonQuery();
				cmdText120 = "UPDATE pacientesL SET iniciales= ''";
				oleDbCommand142.CommandText = cmdText120;
				oleDbCommand142.ExecuteNonQuery();
				cmdText120 = "ALTER TABLE pacientesregL ADD iniciales NVarChar(5)";
				oleDbCommand142.CommandText = cmdText120;
				oleDbCommand142.ExecuteNonQuery();
				cmdText120 = "UPDATE pacientesregL SET iniciales= ''";
				oleDbCommand142.CommandText = cmdText120;
				oleDbCommand142.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex253)
			{
				ProjectData.SetProjectError(ex253);
				Exception ex254 = ex253;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection143 = new OleDbConnection(servidorlab);
				string cmdText121 = "ALTER TABLE examenesdefL ADD urgente SmallInt";
				oleDbConnection143.Open();
				OleDbCommand oleDbCommand143 = new OleDbCommand(cmdText121, oleDbConnection143);
				oleDbCommand143.ExecuteNonQuery();
				cmdText121 = "UPDATE examenesdefL SET urgente= 0";
				oleDbCommand143.CommandText = cmdText121;
				oleDbCommand143.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex255)
			{
				ProjectData.SetProjectError(ex255);
				Exception ex256 = ex255;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection144 = new OleDbConnection(servidorlab);
				string cmdText122 = "ALTER TABLE parametrosgloL ADD hoja1 NVarChar(10), hoja2 NVarChar(10), listado1 NVarChar(10)";
				oleDbConnection144.Open();
				OleDbCommand oleDbCommand144 = new OleDbCommand(cmdText122, oleDbConnection144);
				oleDbCommand144.ExecuteNonQuery();
				cmdText122 = "UPDATE parametrosgloL SET hoja1= '54|2|C', hoja2= '50|1|C', listado1= '54|1|12'";
				oleDbCommand144.CommandText = cmdText122;
				oleDbCommand144.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex257)
			{
				ProjectData.SetProjectError(ex257);
				Exception ex258 = ex257;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection145 = new OleDbConnection(servidorlab);
				string cmdText123 = "ALTER TABLE parametrosgloL ADD recibo1 NVarChar(10)";
				oleDbConnection145.Open();
				OleDbCommand oleDbCommand145 = new OleDbCommand(cmdText123, oleDbConnection145);
				oleDbCommand145.ExecuteNonQuery();
				cmdText123 = "UPDATE parametrosgloL SET recibo1= '50|0'";
				oleDbCommand145.CommandText = cmdText123;
				oleDbCommand145.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex259)
			{
				ProjectData.SetProjectError(ex259);
				Exception ex260 = ex259;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection146 = new OleDbConnection(servidorlab);
				string cmdText124 = "ALTER TABLE usuariosL ADD funcion NVarChar(5), correo NVarChar(50), clave NVarChar(25)";
				oleDbConnection146.Open();
				OleDbCommand oleDbCommand146 = new OleDbCommand(cmdText124, oleDbConnection146);
				oleDbCommand146.ExecuteNonQuery();
				cmdText124 = "UPDATE usuariosL SET funcion= '', correo= '', clave= ''";
				oleDbCommand146.CommandText = cmdText124;
				oleDbCommand146.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex261)
			{
				ProjectData.SetProjectError(ex261);
				Exception ex262 = ex261;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection147 = new OleDbConnection(servidorlab);
				string cmdText125 = "ALTER TABLE instanciaslogL ADD agente NVarChar(5), accion NVarChar(25), unico BigInt";
				oleDbConnection147.Open();
				OleDbCommand oleDbCommand147 = new OleDbCommand(cmdText125, oleDbConnection147);
				oleDbCommand147.ExecuteNonQuery();
				cmdText125 = "UPDATE instanciaslogL SET agente= '', accion= '', unico= 0";
				oleDbCommand147.CommandText = cmdText125;
				oleDbCommand147.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex263)
			{
				ProjectData.SetProjectError(ex263);
				Exception ex264 = ex263;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection148 = new OleDbConnection(servidorlab);
				string cmdText126 = "ALTER TABLE programacionesL ADD numero SmallInt";
				oleDbConnection148.Open();
				OleDbCommand oleDbCommand148 = new OleDbCommand(cmdText126, oleDbConnection148);
				oleDbCommand148.ExecuteNonQuery();
				cmdText126 = "DELETE FROM programacionesL";
				oleDbCommand148.CommandText = cmdText126;
				oleDbCommand148.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex265)
			{
				ProjectData.SetProjectError(ex265);
				Exception ex266 = ex265;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection149 = new OleDbConnection(servidorlab);
				string cmdText127 = "ALTER TABLE ordenesL ADD semanal BigInt, gsemanal BigInt, ss SmallInt";
				oleDbConnection149.Open();
				OleDbCommand oleDbCommand149 = new OleDbCommand(cmdText127, oleDbConnection149);
				oleDbCommand149.ExecuteNonQuery();
				cmdText127 = "UPDATE ordenesL SET semanal= 0, gsemanal= 0, ss= 0";
				oleDbCommand149.CommandText = cmdText127;
				oleDbCommand149.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex267)
			{
				ProjectData.SetProjectError(ex267);
				Exception ex268 = ex267;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection150 = new OleDbConnection(servidorlab);
				string cmdText128 = "ALTER TABLE correlativosL ADD ss SmallInt";
				oleDbConnection150.Open();
				OleDbCommand oleDbCommand150 = new OleDbCommand(cmdText128, oleDbConnection150);
				oleDbCommand150.ExecuteNonQuery();
				cmdText128 = "UPDATE correlativosL SET ss= 0";
				oleDbCommand150.CommandText = cmdText128;
				oleDbCommand150.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex269)
			{
				ProjectData.SetProjectError(ex269);
				Exception ex270 = ex269;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection151 = new OleDbConnection(servidorlab);
				string cmdText129 = "ALTER TABLE elementosinfL ADD lineas SmallInt";
				oleDbConnection151.Open();
				OleDbCommand oleDbCommand151 = new OleDbCommand(cmdText129, oleDbConnection151);
				oleDbCommand151.ExecuteNonQuery();
				cmdText129 = "UPDATE elementosinfL SET lineas= 0";
				oleDbCommand151.CommandText = cmdText129;
				oleDbCommand151.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex271)
			{
				ProjectData.SetProjectError(ex271);
				Exception ex272 = ex271;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection152 = new OleDbConnection(servidorlab);
				string cmdText130 = "ALTER TABLE elementostmpL ADD lineas SmallInt";
				oleDbConnection152.Open();
				OleDbCommand oleDbCommand152 = new OleDbCommand(cmdText130, oleDbConnection152);
				oleDbCommand152.ExecuteNonQuery();
				cmdText130 = "UPDATE elementostmpL SET lineas= 0";
				oleDbCommand152.CommandText = cmdText130;
				oleDbCommand152.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex273)
			{
				ProjectData.SetProjectError(ex273);
				Exception ex274 = ex273;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection153 = new OleDbConnection(servidorlab);
				string cmdText131 = "ALTER TABLE parametroslocL ADD interaccion NVarChar(30)";
				oleDbConnection153.Open();
				OleDbCommand oleDbCommand153 = new OleDbCommand(cmdText131, oleDbConnection153);
				oleDbCommand153.ExecuteNonQuery();
				cmdText131 = "UPDATE parametroslocL SET interaccion= '000000000000000000000000000000'";
				oleDbCommand153.CommandText = cmdText131;
				oleDbCommand153.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex275)
			{
				ProjectData.SetProjectError(ex275);
				Exception ex276 = ex275;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection154 = new OleDbConnection(servidorlab);
				string cmdText132 = "CREATE TABLE elementosestL (conjunto SmallInt, numero SmallInt, columna SmallInt, estadistica SmallInt)";
				oleDbConnection154.Open();
				OleDbCommand oleDbCommand154 = new OleDbCommand(cmdText132, oleDbConnection154);
				oleDbCommand154.ExecuteNonQuery();
				cmdText132 = "INSERT INTO formatosL (numero, tipo) VALUES (1, 'estadisticas')";
				oleDbCommand154.CommandText = cmdText132;
				oleDbCommand154.ExecuteNonQuery();
				OleDbConnection oleDbConnection155 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand155 = new OleDbCommand("SELECT * FROM elementosdefL WHERE columna> 0", oleDbConnection155);
				using (oleDbConnection155)
				{
					oleDbConnection155.Open();
					OleDbDataReader oleDbDataReader14 = oleDbCommand155.ExecuteReader();
					if (oleDbDataReader14.HasRows)
					{
						while (oleDbDataReader14.Read())
						{
							cmdText132 = "INSERT INTO elementosestL (conjunto, numero, columna, estadistica) VALUES(1," + Conversions.ToString(Conversions.ToInteger(oleDbDataReader14["numero"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader14["columna"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader14["estadistica"])) + ")";
							oleDbCommand154.CommandText = cmdText132;
							oleDbCommand154.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex277)
			{
				ProjectData.SetProjectError(ex277);
				Exception ex278 = ex277;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection156 = new OleDbConnection(servidorlab);
				string cmdText133 = "ALTER TABLE controlesdefL ADD seccion NVarChar(5)";
				oleDbConnection156.Open();
				OleDbCommand oleDbCommand156 = new OleDbCommand(cmdText133, oleDbConnection156);
				oleDbCommand156.ExecuteNonQuery();
				OleDbConnection oleDbConnection157 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand157 = new OleDbCommand("SELECT examen FROM controlesdefL GROUP BY examen", oleDbConnection157);
				using (oleDbConnection157)
				{
					oleDbConnection157.Open();
					OleDbDataReader oleDbDataReader15 = oleDbCommand157.ExecuteReader();
					if (oleDbDataReader15.HasRows)
					{
						while (oleDbDataReader15.Read())
						{
							OleDbConnection oleDbConnection158 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand158 = new OleDbCommand("SELECT seccion FROM examenesdefL WHERE codigo= '" + oleDbDataReader15["examen"].ToString() + "'", oleDbConnection158);
							using (oleDbConnection158)
							{
								oleDbConnection158.Open();
								OleDbDataReader oleDbDataReader16 = oleDbCommand158.ExecuteReader();
								if (oleDbDataReader16.HasRows)
								{
									oleDbDataReader16.Read();
									cmdText133 = "UPDATE controlesdefL SET seccion= '" + oleDbDataReader16["seccion"].ToString() + "' WHERE examen= '" + oleDbDataReader15["examen"].ToString() + "'";
									oleDbCommand156.CommandText = cmdText133;
									oleDbCommand156.ExecuteNonQuery();
								}
							}
						}
					}
				}
				num++;
			}
			catch (Exception ex279)
			{
				ProjectData.SetProjectError(ex279);
				Exception ex280 = ex279;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection159 = new OleDbConnection(servidorlab);
				string cmdText134 = "ALTER TABLE controlesdefL ADD tecnica NVarChar(5)";
				oleDbConnection159.Open();
				OleDbCommand oleDbCommand159 = new OleDbCommand(cmdText134, oleDbConnection159);
				oleDbCommand159.ExecuteNonQuery();
				OleDbConnection oleDbConnection160 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand160 = new OleDbCommand("SELECT examen FROM controlesdefL GROUP BY examen", oleDbConnection160);
				using (oleDbConnection160)
				{
					oleDbConnection160.Open();
					OleDbDataReader oleDbDataReader17 = oleDbCommand160.ExecuteReader();
					if (oleDbDataReader17.HasRows)
					{
						while (oleDbDataReader17.Read())
						{
							OleDbConnection oleDbConnection161 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand161 = new OleDbCommand("SELECT sigla FROM examenesdefL WHERE codigo= '" + oleDbDataReader17["examen"].ToString() + "'", oleDbConnection161);
							using (oleDbConnection161)
							{
								oleDbConnection161.Open();
								OleDbDataReader oleDbDataReader18 = oleDbCommand161.ExecuteReader();
								if (oleDbDataReader18.HasRows)
								{
									oleDbDataReader18.Read();
									cmdText134 = "UPDATE controlesdefL SET tecnica= '" + oleDbDataReader18["sigla"].ToString() + "' WHERE examen= '" + oleDbDataReader17["examen"].ToString() + "'";
									oleDbCommand159.CommandText = cmdText134;
									oleDbCommand159.ExecuteNonQuery();
								}
							}
						}
					}
				}
				num++;
			}
			catch (Exception ex281)
			{
				ProjectData.SetProjectError(ex281);
				Exception ex282 = ex281;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection162 = new OleDbConnection(servidorlab);
				string cmdText135 = "ALTER TABLE instanciasdefL ADD control1 NVarChar(10), control2 NVarChar(10), control3 NVarChar(10)";
				oleDbConnection162.Open();
				OleDbCommand oleDbCommand162 = new OleDbCommand(cmdText135, oleDbConnection162);
				oleDbCommand162.ExecuteNonQuery();
				cmdText135 = "UPDATE instanciasdefL SET control1= '', control2= '', control3= ''";
				oleDbCommand162.CommandText = cmdText135;
				oleDbCommand162.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex283)
			{
				ProjectData.SetProjectError(ex283);
				Exception ex284 = ex283;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection163 = new OleDbConnection(servidorlab);
				string cmdText136 = "ALTER TABLE parametrosgloL ADD modo SmallInt, posiciones SmallInt";
				oleDbConnection163.Open();
				OleDbCommand oleDbCommand163 = new OleDbCommand(cmdText136, oleDbConnection163);
				oleDbCommand163.ExecuteNonQuery();
				cmdText136 = "UPDATE parametrosgloL SET modo= 0, posiciones= 1";
				oleDbCommand163.CommandText = cmdText136;
				oleDbCommand163.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex285)
			{
				ProjectData.SetProjectError(ex285);
				Exception ex286 = ex285;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection164 = new OleDbConnection(servidorlab);
				string cmdText137 = "ALTER TABLE parametrosgloL ADD ftermino NVarChar(10)";
				oleDbConnection164.Open();
				OleDbCommand oleDbCommand164 = new OleDbCommand(cmdText137, oleDbConnection164);
				oleDbCommand164.ExecuteNonQuery();
				cmdText137 = "UPDATE parametrosgloL SET ftermino= ''";
				oleDbCommand164.CommandText = cmdText137;
				oleDbCommand164.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex287)
			{
				ProjectData.SetProjectError(ex287);
				Exception ex288 = ex287;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection165 = new OleDbConnection(servidorlab);
				string cmdText138 = "ALTER TABLE ordenesL ADD interno BigInt";
				oleDbConnection165.Open();
				OleDbCommand oleDbCommand165 = new OleDbCommand(cmdText138, oleDbConnection165);
				oleDbCommand165.ExecuteNonQuery();
				cmdText138 = "UPDATE ordenesL SET interno= 0";
				oleDbCommand165.CommandText = cmdText138;
				oleDbCommand165.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex289)
			{
				ProjectData.SetProjectError(ex289);
				Exception ex290 = ex289;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection166 = new OleDbConnection(servidorlab);
				string cmdText139 = "ALTER TABLE controlesdefL ADD predeterminado SmallInt";
				oleDbConnection166.Open();
				OleDbCommand oleDbCommand166 = new OleDbCommand(cmdText139, oleDbConnection166);
				oleDbCommand166.ExecuteNonQuery();
				cmdText139 = "UPDATE controlesdefL SET predeterminado= 0";
				oleDbCommand166.CommandText = cmdText139;
				oleDbCommand166.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex291)
			{
				ProjectData.SetProjectError(ex291);
				Exception ex292 = ex291;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection167 = new OleDbConnection(servidorlab);
				string cmdText140 = "ALTER TABLE elementos1L ADD formatoweb SmallInt";
				oleDbConnection167.Open();
				OleDbCommand oleDbCommand167 = new OleDbCommand(cmdText140, oleDbConnection167);
				oleDbCommand167.ExecuteNonQuery();
				cmdText140 = "UPDATE elementos1L SET formatoweb= formato";
				oleDbCommand167.CommandText = cmdText140;
				oleDbCommand167.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex293)
			{
				ProjectData.SetProjectError(ex293);
				Exception ex294 = ex293;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection168 = new OleDbConnection(servidorlab);
				string cmdText141 = "ALTER TABLE examenesdefL ADD excluido SmallInt";
				oleDbConnection168.Open();
				OleDbCommand oleDbCommand168 = new OleDbCommand(cmdText141, oleDbConnection168);
				oleDbCommand168.ExecuteNonQuery();
				cmdText141 = "UPDATE examenesdefL SET excluido= 0";
				oleDbCommand168.CommandText = cmdText141;
				oleDbCommand168.ExecuteNonQuery();
				cmdText141 = "UPDATE examenesdefL SET excluido= derivado*16 + derivado*8 + restringido";
				oleDbCommand168.CommandText = cmdText141;
				oleDbCommand168.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex295)
			{
				ProjectData.SetProjectError(ex295);
				Exception ex296 = ex295;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection169 = new OleDbConnection(servidorlab);
				string cmdText142 = "ALTER TABLE elementosestL ADD ancho Integer";
				oleDbConnection169.Open();
				OleDbCommand oleDbCommand169 = new OleDbCommand(cmdText142, oleDbConnection169);
				oleDbCommand169.ExecuteNonQuery();
				cmdText142 = "UPDATE elementosestL SET ancho= 10";
				oleDbCommand169.CommandText = cmdText142;
				oleDbCommand169.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex297)
			{
				ProjectData.SetProjectError(ex297);
				Exception ex298 = ex297;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection170 = new OleDbConnection(servidorlab);
				string cmdText143 = "ALTER TABLE elementosestL ADD contenido NVarChar(25)";
				oleDbConnection170.Open();
				OleDbCommand oleDbCommand170 = new OleDbCommand(cmdText143, oleDbConnection170);
				oleDbCommand170.ExecuteNonQuery();
				cmdText143 = "UPDATE elementosestL SET contenido= ''";
				oleDbCommand170.CommandText = cmdText143;
				oleDbCommand170.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex299)
			{
				ProjectData.SetProjectError(ex299);
				Exception ex300 = ex299;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection171 = new OleDbConnection(servidorlab);
				string cmdText144 = "ALTER TABLE citacionesL ADD cuenta NVarChar(25)";
				oleDbConnection171.Open();
				OleDbCommand oleDbCommand171 = new OleDbCommand(cmdText144, oleDbConnection171);
				oleDbCommand171.ExecuteNonQuery();
				cmdText144 = "UPDATE citacionesL SET cuenta= ''";
				oleDbCommand171.CommandText = cmdText144;
				oleDbCommand171.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex301)
			{
				ProjectData.SetProjectError(ex301);
				Exception ex302 = ex301;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection172 = new OleDbConnection(servidorlab);
				string cmdText145 = "ALTER TABLE parametrosgloL ADD origen SmallInt";
				oleDbConnection172.Open();
				OleDbCommand oleDbCommand172 = new OleDbCommand(cmdText145, oleDbConnection172);
				oleDbCommand172.ExecuteNonQuery();
				cmdText145 = "UPDATE parametrosgloL SET origen= 0";
				oleDbCommand172.CommandText = cmdText145;
				oleDbCommand172.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex303)
			{
				ProjectData.SetProjectError(ex303);
				Exception ex304 = ex303;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection173 = new OleDbConnection(servidorlab);
				string cmdText146 = "ALTER TABLE parametrosgloL ADD preferencia SmallInt";
				oleDbConnection173.Open();
				OleDbCommand oleDbCommand173 = new OleDbCommand(cmdText146, oleDbConnection173);
				oleDbCommand173.ExecuteNonQuery();
				cmdText146 = "UPDATE parametrosgloL SET preferencia= 32";
				oleDbCommand173.CommandText = cmdText146;
				oleDbCommand173.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex305)
			{
				ProjectData.SetProjectError(ex305);
				Exception ex306 = ex305;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection174 = new OleDbConnection(servidorlab);
				string cmdText147 = "ALTER TABLE impresorasL ADD puerto NVarChar(50)";
				oleDbConnection174.Open();
				OleDbCommand oleDbCommand174 = new OleDbCommand(cmdText147, oleDbConnection174);
				oleDbCommand174.ExecuteNonQuery();
				cmdText147 = "UPDATE impresorasL SET puerto= ''";
				oleDbCommand174.CommandText = cmdText147;
				oleDbCommand174.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex307)
			{
				ProjectData.SetProjectError(ex307);
				Exception ex308 = ex307;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection175 = new OleDbConnection(servidorlab);
				string cmdText148 = "ALTER TABLE parametrosgloL ADD cupos Int";
				oleDbConnection175.Open();
				OleDbCommand oleDbCommand175 = new OleDbCommand(cmdText148, oleDbConnection175);
				oleDbCommand175.ExecuteNonQuery();
				cmdText148 = "UPDATE parametrosgloL SET cupos= -1";
				oleDbCommand175.CommandText = cmdText148;
				oleDbCommand175.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex309)
			{
				ProjectData.SetProjectError(ex309);
				Exception ex310 = ex309;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection176 = new OleDbConnection(servidorlab);
				string cmdText149 = "ALTER TABLE examenesdefL ADD cupos Int, subgrupo NVarChar(5)";
				oleDbConnection176.Open();
				OleDbCommand oleDbCommand176 = new OleDbCommand(cmdText149, oleDbConnection176);
				oleDbCommand176.ExecuteNonQuery();
				cmdText149 = "UPDATE examenesdefL SET cupos= 0, subgrupo= ''";
				oleDbCommand176.CommandText = cmdText149;
				oleDbCommand176.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex311)
			{
				ProjectData.SetProjectError(ex311);
				Exception ex312 = ex311;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection177 = new OleDbConnection(servidorlab);
				string cmdText150 = "ALTER TABLE examenesgruL ADD tipo NVarChar(5), seccion NVarChar(5)";
				oleDbConnection177.Open();
				OleDbCommand oleDbCommand177 = new OleDbCommand(cmdText150, oleDbConnection177);
				oleDbCommand177.ExecuteNonQuery();
				cmdText150 = "UPDATE examenesgruL SET tipo= 'G', seccion= ''";
				oleDbCommand177.CommandText = cmdText150;
				oleDbCommand177.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex313)
			{
				ProjectData.SetProjectError(ex313);
				Exception ex314 = ex313;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection178 = new OleDbConnection(servidorlab);
				string cmdText151 = "ALTER TABLE parametrosgloL ADD central SmallInt";
				oleDbConnection178.Open();
				OleDbCommand oleDbCommand178 = new OleDbCommand(cmdText151, oleDbConnection178);
				oleDbCommand178.ExecuteNonQuery();
				cmdText151 = "UPDATE parametrosgloL SET central= 1";
				oleDbCommand178.CommandText = cmdText151;
				oleDbCommand178.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex315)
			{
				ProjectData.SetProjectError(ex315);
				Exception ex316 = ex315;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection179 = new OleDbConnection(servidorlab);
				string cmdText152 = "ALTER TABLE controlesdefL ADD alias NVarChar(25)";
				oleDbConnection179.Open();
				OleDbCommand oleDbCommand179 = new OleDbCommand(cmdText152, oleDbConnection179);
				oleDbCommand179.ExecuteNonQuery();
				cmdText152 = "UPDATE controlesdefL SET alias= lote";
				oleDbCommand179.CommandText = cmdText152;
				oleDbCommand179.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex317)
			{
				ProjectData.SetProjectError(ex317);
				Exception ex318 = ex317;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection180 = new OleDbConnection(servidorlab);
				string cmdText153 = "ALTER TABLE citacionesL ADD urgente SmallInt";
				oleDbConnection180.Open();
				OleDbCommand oleDbCommand180 = new OleDbCommand(cmdText153, oleDbConnection180);
				oleDbCommand180.ExecuteNonQuery();
				cmdText153 = "UPDATE citacionesL SET urgente= 0";
				oleDbCommand180.CommandText = cmdText153;
				oleDbCommand180.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex319)
			{
				ProjectData.SetProjectError(ex319);
				Exception ex320 = ex319;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection181 = new OleDbConnection(servidorlab);
				string cmdText154 = "ALTER TABLE examenesdetL ADD num5 NVarChar(10), num6 NVarChar(10)";
				oleDbConnection181.Open();
				OleDbCommand oleDbCommand181 = new OleDbCommand(cmdText154, oleDbConnection181);
				oleDbCommand181.ExecuteNonQuery();
				cmdText154 = "ALTER TABLE examenestmpL ADD num5 NVarChar(10), num6 NVarChar(10)";
				oleDbCommand181.CommandText = cmdText154;
				oleDbCommand181.ExecuteNonQuery();
				cmdText154 = "UPDATE examenesdetL SET num5= '', num6= ''";
				oleDbCommand181.CommandText = cmdText154;
				oleDbCommand181.ExecuteNonQuery();
				cmdText154 = "UPDATE examenestmpL SET num5= '', num6= ''";
				oleDbCommand181.CommandText = cmdText154;
				oleDbCommand181.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex321)
			{
				ProjectData.SetProjectError(ex321);
				Exception ex322 = ex321;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection182 = new OleDbConnection(servidorlab);
				string cmdText155 = "CREATE TABLE relacionesestL (item Int, codigo NVarChar(15), examen1 NVarChar(15), cantidad1 NVarChar(5), examen2 NVarChar(15), cantidad2 NVarChar(5), examen3 NVarChar(15), cantidad3 NVarChar(5), examen4 NVarChar(15), cantidad4 NVarChar(5), examen5 NVarChar(15), cantidad5 NVarChar(5), examen6 NVarChar(15), cantidad6 NVarChar(5), examen7 NVarChar(15), cantidad7 NVarChar(5), examen8 NVarChar(15), cantidad8 NVarChar(5), examen9 NVarChar(15), cantidad9 NVarChar(5), examen10 NVarChar(15), cantidad10 NVarChar(5), examen11 NVarChar(15), cantidad11 NVarChar(5), examen12 NVarChar(15), cantidad12 NVarChar(5), examen13 NVarChar(15), cantidad13 NVarChar(5), examen14 NVarChar(15), cantidad14 NVarChar(5), examen15 NVarChar(15), cantidad15 NVarChar(5), examen16 NVarChar(15), cantidad16 NVarChar(5), examen17 NVarChar(15), cantidad17 NVarChar(5), examen18 NVarChar(15), cantidad18 NVarChar(5), examen19 NVarChar(15), cantidad19 NVarChar(5), examen20 NVarChar(15), cantidad20 NVarChar(5), examen21 NVarChar(15), cantidad21 NVarChar(5), examen22 NVarChar(15), cantidad22 NVarChar(5), examen23 NVarChar(15), cantidad23 NVarChar(5), examen24 NVarChar(15), cantidad24 NVarChar(5), examen25 NVarChar(15), cantidad25 NVarChar(5), habilitado SmallInt)";
				oleDbConnection182.Open();
				OleDbCommand oleDbCommand182 = new OleDbCommand(cmdText155, oleDbConnection182);
				oleDbCommand182.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex323)
			{
				ProjectData.SetProjectError(ex323);
				Exception ex324 = ex323;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection183 = new OleDbConnection(servidorlab);
				string cmdText156 = "ALTER TABLE relacionesestL ADD habilitado SmallInt Default 0";
				oleDbConnection183.Open();
				OleDbCommand oleDbCommand183 = new OleDbCommand(cmdText156, oleDbConnection183);
				oleDbCommand183.ExecuteNonQuery();
				cmdText156 = "UPDATE relacionesestL SET habilitado= 0";
				oleDbCommand183.CommandText = cmdText156;
				oleDbCommand183.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex325)
			{
				ProjectData.SetProjectError(ex325);
				Exception ex326 = ex325;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection184 = new OleDbConnection(servidorlab);
				string cmdText157 = "ALTER TABLE pacientesL ADD propio NVarChar(15) Default ''";
				oleDbConnection184.Open();
				OleDbCommand oleDbCommand184 = new OleDbCommand(cmdText157, oleDbConnection184);
				oleDbCommand184.ExecuteNonQuery();
				cmdText157 = "UPDATE pacientesL SET propio= ''";
				oleDbCommand184.CommandText = cmdText157;
				oleDbCommand184.ExecuteNonQuery();
				cmdText157 = "ALTER TABLE pacientesregL ADD propio NVarChar(15) Default ''";
				oleDbCommand184.CommandText = cmdText157;
				oleDbCommand184.ExecuteNonQuery();
				cmdText157 = "UPDATE pacientesregL SET propio= ''";
				oleDbCommand184.CommandText = cmdText157;
				oleDbCommand184.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex327)
			{
				ProjectData.SetProjectError(ex327);
				Exception ex328 = ex327;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection185 = new OleDbConnection(servidorlab);
				string cmdText158 = "ALTER TABLE examenesdefL ADD estadistica NVarChar(250) Default ''";
				oleDbConnection185.Open();
				OleDbCommand oleDbCommand185 = new OleDbCommand(cmdText158, oleDbConnection185);
				oleDbCommand185.ExecuteNonQuery();
				cmdText158 = "UPDATE examenesdefL SET estadistica= ''";
				oleDbCommand185.CommandText = cmdText158;
				oleDbCommand185.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex329)
			{
				ProjectData.SetProjectError(ex329);
				Exception ex330 = ex329;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection186 = new OleDbConnection(servidorlab);
				string cmdText159 = "ALTER TABLE parametroslocL ADD puerto2 NVarChar(50) Default ''";
				oleDbConnection186.Open();
				OleDbCommand oleDbCommand186 = new OleDbCommand(cmdText159, oleDbConnection186);
				oleDbCommand186.ExecuteNonQuery();
				cmdText159 = "UPDATE parametroslocL SET puerto2= ''";
				oleDbCommand186.CommandText = cmdText159;
				oleDbCommand186.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex331)
			{
				ProjectData.SetProjectError(ex331);
				Exception ex332 = ex331;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection187 = new OleDbConnection(servidorlab);
				string cmdText160 = "ALTER TABLE parametrosgloL ADD critico SmallInt Default 1";
				oleDbConnection187.Open();
				OleDbCommand oleDbCommand187 = new OleDbCommand(cmdText160, oleDbConnection187);
				oleDbCommand187.ExecuteNonQuery();
				cmdText160 = "UPDATE parametrosgloL SET critico= 1";
				oleDbCommand187.CommandText = cmdText160;
				oleDbCommand187.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex333)
			{
				ProjectData.SetProjectError(ex333);
				Exception ex334 = ex333;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection188 = new OleDbConnection(servidorlab);
				string cmdText161 = "ALTER TABLE instanciasdefL ADD adicional NVarChar(50) Default ';;;;'";
				oleDbConnection188.Open();
				OleDbCommand oleDbCommand188 = new OleDbCommand(cmdText161, oleDbConnection188);
				oleDbCommand188.ExecuteNonQuery();
				cmdText161 = "UPDATE instanciasdefL SET adicional= ';;;;'";
				oleDbCommand188.CommandText = cmdText161;
				oleDbCommand188.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex335)
			{
				ProjectData.SetProjectError(ex335);
				Exception ex336 = ex335;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection189 = new OleDbConnection(servidorlab);
				string cmdText162 = "ALTER TABLE parametroslocL ADD historico SmallInt Default 0";
				oleDbConnection189.Open();
				OleDbCommand oleDbCommand189 = new OleDbCommand(cmdText162, oleDbConnection189);
				oleDbCommand189.ExecuteNonQuery();
				cmdText162 = "UPDATE parametroslocL SET historico= 0";
				oleDbCommand189.CommandText = cmdText162;
				oleDbCommand189.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex337)
			{
				ProjectData.SetProjectError(ex337);
				Exception ex338 = ex337;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection190 = new OleDbConnection(servidorlab);
				string cmdText163 = "ALTER TABLE parametroslocL ADD virtual NVarChar(50) Default ''";
				oleDbConnection190.Open();
				OleDbCommand oleDbCommand190 = new OleDbCommand(cmdText163, oleDbConnection190);
				oleDbCommand190.ExecuteNonQuery();
				cmdText163 = "UPDATE parametroslocL SET virtual= ''";
				oleDbCommand190.CommandText = cmdText163;
				oleDbCommand190.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex339)
			{
				ProjectData.SetProjectError(ex339);
				Exception ex340 = ex339;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection191 = new OleDbConnection(servidorlab);
				string cmdText164 = "ALTER TABLE parametrosgloL ADD id NVarChar(1) Default ''";
				oleDbConnection191.Open();
				OleDbCommand oleDbCommand191 = new OleDbCommand(cmdText164, oleDbConnection191);
				oleDbCommand191.ExecuteNonQuery();
				cmdText164 = "UPDATE parametrosgloL SET id= ''";
				oleDbCommand191.CommandText = cmdText164;
				oleDbCommand191.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex341)
			{
				ProjectData.SetProjectError(ex341);
				Exception ex342 = ex341;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection192 = new OleDbConnection(servidorlab);
				string cmdText165 = "ALTER TABLE parametrosgloL ADD confirmado NVarChar(25) Default 'valor confirmado!'";
				oleDbConnection192.Open();
				OleDbCommand oleDbCommand192 = new OleDbCommand(cmdText165, oleDbConnection192);
				oleDbCommand192.ExecuteNonQuery();
				cmdText165 = "UPDATE parametrosgloL SET confirmado= 'valor confirmado!'";
				oleDbCommand192.CommandText = cmdText165;
				oleDbCommand192.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex343)
			{
				ProjectData.SetProjectError(ex343);
				Exception ex344 = ex343;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection193 = new OleDbConnection(servidorlab);
				string cmdText166 = "ALTER TABLE parametrosgloL ADD pendientes SmallInt Default 0";
				oleDbConnection193.Open();
				OleDbCommand oleDbCommand193 = new OleDbCommand(cmdText166, oleDbConnection193);
				oleDbCommand193.ExecuteNonQuery();
				cmdText166 = "UPDATE parametrosgloL SET pendientes= 0";
				oleDbCommand193.CommandText = cmdText166;
				oleDbCommand193.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex345)
			{
				ProjectData.SetProjectError(ex345);
				Exception ex346 = ex345;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection194 = new OleDbConnection(servidorlab);
				string cmdText167 = "ALTER TABLE parametrosgloL ADD acceso SmallInt Default 1";
				oleDbConnection194.Open();
				OleDbCommand oleDbCommand194 = new OleDbCommand(cmdText167, oleDbConnection194);
				oleDbCommand194.ExecuteNonQuery();
				maestra = true;
				cmdText167 = "UPDATE parametrosgloL SET acceso= 1";
				oleDbCommand194.CommandText = cmdText167;
				oleDbCommand194.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex347)
			{
				ProjectData.SetProjectError(ex347);
				Exception ex348 = ex347;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection195 = new OleDbConnection(servidorlab);
				string cmdText168 = "ALTER TABLE parametroslocL ADD nombre NVarChar(50) Not Null Default ''";
				oleDbConnection195.Open();
				OleDbCommand oleDbCommand195 = new OleDbCommand(cmdText168, oleDbConnection195);
				oleDbCommand195.ExecuteNonQuery();
				cmdText168 = "UPDATE parametroslocL SET nombre= ''";
				oleDbCommand195.CommandText = cmdText168;
				oleDbCommand195.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex349)
			{
				ProjectData.SetProjectError(ex349);
				Exception ex350 = ex349;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection196 = new OleDbConnection(servidorlab);
				string cmdText169 = "ALTER TABLE instanciasdefL ADD perfil NVarChar(5) Default ''";
				oleDbConnection196.Open();
				OleDbCommand oleDbCommand196 = new OleDbCommand(cmdText169, oleDbConnection196);
				oleDbCommand196.ExecuteNonQuery();
				cmdText169 = "UPDATE instanciasdefL SET perfil= ''";
				oleDbCommand196.CommandText = cmdText169;
				oleDbCommand196.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex351)
			{
				ProjectData.SetProjectError(ex351);
				Exception ex352 = ex351;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection197 = new OleDbConnection(servidorlab);
				string cmdText170 = "ALTER TABLE usuariosL ADD predeterminado SmallInt Default 0";
				oleDbConnection197.Open();
				OleDbCommand oleDbCommand197 = new OleDbCommand(cmdText170, oleDbConnection197);
				oleDbCommand197.ExecuteNonQuery();
				cmdText170 = "UPDATE usuariosL SET predeterminado= 0";
				oleDbCommand197.CommandText = cmdText170;
				oleDbCommand197.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex353)
			{
				ProjectData.SetProjectError(ex353);
				Exception ex354 = ex353;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection198 = new OleDbConnection(servidorlab);
				string cmdText171 = "ALTER TABLE examenesdefL ADD restringidosel SmallInt Default 0, restringidores SmallInt Default 0, restringidoimp SmallInt Default 0, restringidoest SmallInt Default 0, restringidoweb SmallInt Default 0";
				oleDbConnection198.Open();
				OleDbCommand oleDbCommand198 = new OleDbCommand(cmdText171, oleDbConnection198);
				oleDbCommand198.ExecuteNonQuery();
				OleDbConnection oleDbConnection199 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand199 = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection199);
				using (oleDbConnection199)
				{
					oleDbConnection199.Open();
					OleDbDataReader oleDbDataReader19 = oleDbCommand199.ExecuteReader();
					if (oleDbDataReader19.HasRows)
					{
						while (oleDbDataReader19.Read())
						{
							int num13 = 0;
							int num14 = 0;
							int num15 = 0;
							int num16 = 0;
							int num17 = 0;
							if ((Conversions.ToInteger(oleDbDataReader19["excluido"]) == 8) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 9) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 10) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 11) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 12) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 13) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 14) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 15) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 24) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 25) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 26) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 27) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 28) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 29) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 30) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 31) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 40) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 41) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 42) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 43) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 44) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 45) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 46) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 47) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 56) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 57) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 58) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 59) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 60) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 61) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 62) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 63))
							{
								num14 = 1;
							}
							if ((Conversions.ToInteger(oleDbDataReader19["excluido"]) == 2) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 3) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 6) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 7) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 10) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 11) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 14) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 15) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 18) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 19) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 22) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 23) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 26) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 27) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 30) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 31) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 34) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 35) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 38) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 39) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 42) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 43) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 46) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 47) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 50) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 51) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 54) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 55) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 58) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 59) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 62) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 63))
							{
								num15 = 1;
							}
							if ((Conversions.ToInteger(oleDbDataReader19["excluido"]) == 1) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 3) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 5) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 7) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 9) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 11) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 13) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 15) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 17) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 19) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 21) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 23) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 25) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 27) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 29) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 31) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 33) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 35) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 37) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 39) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 41) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 43) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 45) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 47) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 49) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 51) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 53) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 55) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 57) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 59) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 61) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 63))
							{
								num17 = 1;
							}
							if ((Conversions.ToInteger(oleDbDataReader19["excluido"]) == 32) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 33) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 34) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 35) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 36) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 37) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 38) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 39) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 40) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 41) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 42) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 43) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 44) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 45) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 46) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 47) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 48) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 49) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 50) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 51) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 52) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 53) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 54) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 55) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 56) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 57) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 58) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 59) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 60) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 61) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 62) | (Conversions.ToInteger(oleDbDataReader19["excluido"]) == 63))
							{
								num17 += 4;
							}
							OleDbConnection oleDbConnection200 = new OleDbConnection(servidorlab);
							string cmdText172 = "UPDATE examenesdefL SET restringidosel= " + Conversions.ToString(num13) + ", restringidores= " + Conversions.ToString(num14) + ", restringidoimp= " + Conversions.ToString(num15) + ", restringidoest= " + Conversions.ToString(num16) + ", restringidoweb= " + Conversions.ToString(num17) + " WHERE codigo= '" + oleDbDataReader19["codigo"].ToString() + "'";
							oleDbConnection200.Open();
							OleDbCommand oleDbCommand200 = new OleDbCommand(cmdText172, oleDbConnection200);
							oleDbCommand200.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex355)
			{
				ProjectData.SetProjectError(ex355);
				Exception ex356 = ex355;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection201 = new OleDbConnection(servidorlab);
				string cmdText173 = "ALTER TABLE parametrosgloL ADD exclusiones NVarChar(50) Default ''";
				oleDbConnection201.Open();
				OleDbCommand oleDbCommand201 = new OleDbCommand(cmdText173, oleDbConnection201);
				oleDbCommand201.ExecuteNonQuery();
				cmdText173 = "UPDATE parametrosgloL SET exclusiones= ''";
				oleDbCommand201.CommandText = cmdText173;
				oleDbCommand201.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex357)
			{
				ProjectData.SetProjectError(ex357);
				Exception ex358 = ex357;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection202 = new OleDbConnection(servidorlab);
				string cmdText174 = "ALTER TABLE examenesdefL ADD rango NVarChar(10) Default '', integral SmallInt Default 0";
				oleDbConnection202.Open();
				OleDbCommand oleDbCommand202 = new OleDbCommand(cmdText174, oleDbConnection202);
				oleDbCommand202.ExecuteNonQuery();
				num++;
				cmdText174 = "UPDATE examenesdefL SET rango= '', integral= 0";
				oleDbCommand202.CommandText = cmdText174;
				oleDbCommand202.ExecuteNonQuery();
			}
			catch (Exception ex359)
			{
				ProjectData.SetProjectError(ex359);
				Exception ex360 = ex359;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection203 = new OleDbConnection(servidorlab);
				string cmdText175 = "ALTER TABLE parametrosgloL ADD contenido SmallInt Default 0";
				oleDbConnection203.Open();
				OleDbCommand oleDbCommand203 = new OleDbCommand(cmdText175, oleDbConnection203);
				oleDbCommand203.ExecuteNonQuery();
				cmdText175 = "UPDATE parametrosgloL SET contenido= 0";
				oleDbCommand203.CommandText = cmdText175;
				oleDbCommand203.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex361)
			{
				ProjectData.SetProjectError(ex361);
				Exception ex362 = ex361;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection204 = new OleDbConnection(servidorlab);
				string cmdText176 = "ALTER TABLE parametrosgloL ADD recepcion SmallInt Default 0";
				oleDbConnection204.Open();
				OleDbCommand oleDbCommand204 = new OleDbCommand(cmdText176, oleDbConnection204);
				oleDbCommand204.ExecuteNonQuery();
				cmdText176 = "UPDATE parametrosgloL SET recepcion= 0";
				oleDbCommand204.CommandText = cmdText176;
				oleDbCommand204.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex363)
			{
				ProjectData.SetProjectError(ex363);
				Exception ex364 = ex363;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection205 = new OleDbConnection(servidorlab);
				string cmdText177 = "ALTER TABLE parametrosgloL ADD resiguales SmallInt Default 0";
				oleDbConnection205.Open();
				OleDbCommand oleDbCommand205 = new OleDbCommand(cmdText177, oleDbConnection205);
				oleDbCommand205.ExecuteNonQuery();
				cmdText177 = "UPDATE parametrosgloL SET resiguales= 0";
				oleDbCommand205.CommandText = cmdText177;
				oleDbCommand205.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex365)
			{
				ProjectData.SetProjectError(ex365);
				Exception ex366 = ex365;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection206 = new OleDbConnection(servidorlab);
				string cmdText178 = "ALTER TABLE formatosL ADD distribucion NVarChar(50) Default ''";
				oleDbConnection206.Open();
				OleDbCommand oleDbCommand206 = new OleDbCommand(cmdText178, oleDbConnection206);
				oleDbCommand206.ExecuteNonQuery();
				cmdText178 = "UPDATE formatosL SET distribucion= '" + Distribucion() + "' WHERE tipo= 'procedencias'";
				oleDbCommand206.CommandText = cmdText178;
				oleDbCommand206.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex367)
			{
				ProjectData.SetProjectError(ex367);
				Exception ex368 = ex367;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection207 = new OleDbConnection(servidorlab);
				string cmdText179 = "ALTER TABLE parametrosgloL ADD eliminacion SmallInt Default 0";
				oleDbConnection207.Open();
				OleDbCommand oleDbCommand207 = new OleDbCommand(cmdText179, oleDbConnection207);
				oleDbCommand207.ExecuteNonQuery();
				cmdText179 = "UPDATE parametrosgloL SET eliminacion= 0";
				oleDbCommand207.CommandText = cmdText179;
				oleDbCommand207.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex369)
			{
				ProjectData.SetProjectError(ex369);
				Exception ex370 = ex369;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection208 = new OleDbConnection(servidorlab);
				string cmdText180 = "ALTER TABLE ingresosL ADD version NVarChar(15) Default '', sesion BigInt Default 0, estado SmallInt Default 0";
				oleDbConnection208.Open();
				OleDbCommand oleDbCommand208 = new OleDbCommand(cmdText180, oleDbConnection208);
				oleDbCommand208.ExecuteNonQuery();
				cmdText180 = "UPDATE ingresosL SET version= '', sesion= 0, estado= 0";
				oleDbCommand208.CommandText = cmdText180;
				oleDbCommand208.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex371)
			{
				ProjectData.SetProjectError(ex371);
				Exception ex372 = ex371;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection209 = new OleDbConnection(servidorlab);
				string cmdText181 = "ALTER TABLE ingresosL ADD condicion SmallInt Default 1, cierre SmallInt Default 0";
				oleDbConnection209.Open();
				OleDbCommand oleDbCommand209 = new OleDbCommand(cmdText181, oleDbConnection209);
				oleDbCommand209.ExecuteNonQuery();
				cmdText181 = "UPDATE ingresosL SET condicion= 1, cierre= 0";
				oleDbCommand209.CommandText = cmdText181;
				oleDbCommand209.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex373)
			{
				ProjectData.SetProjectError(ex373);
				Exception ex374 = ex373;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection210 = new OleDbConnection(servidorlab);
				string cmdText182 = "ALTER TABLE parametrosgloL ADD colinf SmallInt Default 9, encabezados NVarChar(100) Default 'Parámetro;Resultado;Unidad;Valor de Referencia;Método;Res. Anterior'";
				oleDbConnection210.Open();
				OleDbCommand oleDbCommand210 = new OleDbCommand(cmdText182, oleDbConnection210);
				oleDbCommand210.ExecuteNonQuery();
				cmdText182 = "UPDATE parametrosgloL SET colinf= 9, encabezados= 'Parámetro;Resultado;Unidad;Valor de Referencia;Método;Res. Anterior'";
				oleDbCommand210.CommandText = cmdText182;
				oleDbCommand210.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex375)
			{
				ProjectData.SetProjectError(ex375);
				Exception ex376 = ex375;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection211 = new OleDbConnection(servidorlab);
				string cmdText183 = "ALTER TABLE examenesdefL ADD seleccion NVarChar(5) Default ''";
				oleDbConnection211.Open();
				OleDbCommand oleDbCommand211 = new OleDbCommand(cmdText183, oleDbConnection211);
				oleDbCommand211.ExecuteNonQuery();
				cmdText183 = "UPDATE examenesdefL SET seleccion= ''";
				oleDbCommand211.CommandText = cmdText183;
				oleDbCommand211.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex377)
			{
				ProjectData.SetProjectError(ex377);
				Exception ex378 = ex377;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection212 = new OleDbConnection(servidorlab);
				string cmdText184 = "ALTER TABLE elementos1L ADD comportamientoweb NVarChar(5) Default '00000'";
				oleDbConnection212.Open();
				OleDbCommand oleDbCommand212 = new OleDbCommand(cmdText184, oleDbConnection212);
				oleDbCommand212.ExecuteNonQuery();
				cmdText184 = "UPDATE elementos1L SET comportamientoweb= '00000'";
				oleDbCommand212.CommandText = cmdText184;
				oleDbCommand212.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex379)
			{
				ProjectData.SetProjectError(ex379);
				Exception ex380 = ex379;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection213 = new OleDbConnection(servidorlab);
				string cmdText185 = "ALTER TABLE relacionesL ADD tipo NVarChar(1) Default 'R', costo1 BigInt Default 0, costo2 BigInt Default 0";
				oleDbConnection213.Open();
				OleDbCommand oleDbCommand213 = new OleDbCommand(cmdText185, oleDbConnection213);
				oleDbCommand213.ExecuteNonQuery();
				cmdText185 = "UPDATE relacionesL SET tipo= 'R', costo1= 0, costo2= 0";
				oleDbCommand213.CommandText = cmdText185;
				oleDbCommand213.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex381)
			{
				ProjectData.SetProjectError(ex381);
				Exception ex382 = ex381;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection214 = new OleDbConnection(servidorlab);
				string cmdText186 = "ALTER TABLE parametrosgloL ADD alcance SmallInt Default 0";
				oleDbConnection214.Open();
				OleDbCommand oleDbCommand214 = new OleDbCommand(cmdText186, oleDbConnection214);
				oleDbCommand214.ExecuteNonQuery();
				cmdText186 = "UPDATE parametrosgloL SET alcance= 0";
				oleDbCommand214.CommandText = cmdText186;
				oleDbCommand214.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex383)
			{
				ProjectData.SetProjectError(ex383);
				Exception ex384 = ex383;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection215 = new OleDbConnection(servidorlab);
				string cmdText187 = "ALTER TABLE parametrosgloL ADD separados SmallInt Default 0";
				oleDbConnection215.Open();
				OleDbCommand oleDbCommand215 = new OleDbCommand(cmdText187, oleDbConnection215);
				oleDbCommand215.ExecuteNonQuery();
				cmdText187 = "UPDATE parametrosgloL SET separados= 0";
				oleDbCommand215.CommandText = cmdText187;
				oleDbCommand215.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex385)
			{
				ProjectData.SetProjectError(ex385);
				Exception ex386 = ex385;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection216 = new OleDbConnection(servidorlab);
				string cmdText188 = "ALTER TABLE parametrosgloL ADD externo SmallInt Default 0";
				oleDbConnection216.Open();
				OleDbCommand oleDbCommand216 = new OleDbCommand(cmdText188, oleDbConnection216);
				oleDbCommand216.ExecuteNonQuery();
				cmdText188 = "UPDATE parametrosgloL SET externo= 0";
				oleDbCommand216.CommandText = cmdText188;
				oleDbCommand216.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex387)
			{
				ProjectData.SetProjectError(ex387);
				Exception ex388 = ex387;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection217 = new OleDbConnection(servidorlab);
				string cmdText189 = "ALTER TABLE listasL ADD dual SmallInt Default 0";
				oleDbConnection217.Open();
				OleDbCommand oleDbCommand217 = new OleDbCommand(cmdText189, oleDbConnection217);
				oleDbCommand217.ExecuteNonQuery();
				cmdText189 = "UPDATE listasL SET dual= 0";
				oleDbCommand217.CommandText = cmdText189;
				oleDbCommand217.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex389)
			{
				ProjectData.SetProjectError(ex389);
				Exception ex390 = ex389;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection218 = new OleDbConnection(servidorlab);
				string cmdText190 = "ALTER TABLE parametrosgloL ADD pre SmallInt Default 0";
				oleDbConnection218.Open();
				OleDbCommand oleDbCommand218 = new OleDbCommand(cmdText190, oleDbConnection218);
				oleDbCommand218.ExecuteNonQuery();
				cmdText190 = "UPDATE parametrosgloL SET pre= 0";
				oleDbCommand218.CommandText = cmdText190;
				oleDbCommand218.ExecuteNonQuery();
				cmdText190 = "UPDATE examenesdefL SET planilla= 0";
				oleDbCommand218.CommandText = cmdText190;
				oleDbCommand218.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex391)
			{
				ProjectData.SetProjectError(ex391);
				Exception ex392 = ex391;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection connection = new OleDbConnection(servidorlab);
				string cmdText191 = "CREATE TABLE ordenesdelL (idpaciente BigInt, fatencion BigInt, fh3d NVarChar(28), fecha NVarChar(10), unico BigInt, orden BigInt, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), cuenta NVarChar(15), obs NVarChar(50), urgente SmallInt, estado NVarChar(10), examenes SmallInt, validados SmallInt, transmitidos SmallInt, indiceweb Int, indiceweb2 Int, elemento16 NVarChar(5), lista SmallInt, eliminacion NVarChar(25))";
				OleDbCommand oleDbCommand219 = new OleDbCommand(cmdText191, connection);
				oleDbCommand219.ExecuteNonQuery();
				cmdText191 = "CREATE TABLE peticionesdelL (unico BigInt, linea SmallInt, examen NvarChar(15), obs NVarChar(50), muestra NVarChar(5), estado NVarChar(15), impreso SmallInt, transmitido SmallInt, costo BigInt, pago BigInt, forma NVarChar(5), prestador NVarChar(5), documento NVarChar(50), fpago NVarChar(12), registro NVarChar(50), alterado SmallInt, lineas SmallInt, ";
				cmdText191 += "resultado1 NVarChar(250), resultado2 NVarChar(250), resultado3 NVarChar(250), resultado4 NVarChar(250), resultado5 NVarChar(250), resultado6 NVarChar(250), resultado7 NVarChar(250), resultado8 NVarChar(250), resultado9 NVarChar(250), resultado10 NVarChar(250), ";
				cmdText191 += "resultado11 NVarChar(250), resultado12 NVarChar(250), resultado13 NVarChar(250), resultado14 NVarChar(250), resultado15 NVarChar(250), resultado16 NVarChar(250), resultado17 NVarChar(250), resultado18 NVarChar(250), resultado19 NVarChar(250), resultado20 NVarChar(250), ";
				cmdText191 += "resultado21 NVarChar(250), resultado22 NVarChar(250), resultado23 NVarChar(250), resultado24 NVarChar(250), resultado25 NVarChar(250), resultado26 NVarChar(250), resultado27 NVarChar(250), resultado28 NVarChar(250), resultado29 NVarChar(250), resultado30 NVarChar(250), ";
				cmdText191 += "resultado31 NVarChar(250), resultado32 NVarChar(250), resultado33 NVarChar(250), resultado34 NVarChar(250), resultado35 NVarChar(250), resultado36 NVarChar(250), resultado37 NVarChar(250), resultado38 NVarChar(250), resultado39 NVarChar(250), resultado40 NVarChar(250), ";
				cmdText191 += "resultado41 NVarChar(250), resultado42 NVarChar(250), resultado43 NVarChar(250), resultado44 NVarChar(250), resultado45 NVarChar(250), resultado46 NVarChar(250), resultado47 NVarChar(250), resultado48 NVarChar(250), resultado49 NVarChar(250), resultado50 NVarChar(250), etiquetas NVarChar(100), condicion NVarChar(15), eliminacion NVarChar(25))";
				oleDbCommand219.CommandText = cmdText191;
				oleDbCommand219.ExecuteNonQuery();
				cmdText191 = "CREATE TABLE logsdelL (fecha NvarChar(15), hora NVarChar(5), accion NVarChar(100), detalle NVarChar(500), unico Int, linea SmallInt, usuario NVarChar(5), estacion NVarChar(5), version NVarChar(10), secuencia Int, eliminacion NVarChar(25))";
				oleDbCommand219.CommandText = cmdText191;
				oleDbCommand219.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex393)
			{
				ProjectData.SetProjectError(ex393);
				Exception ex394 = ex393;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection219 = new OleDbConnection(servidorlab);
				string cmdText192 = "ALTER TABLE logsdelL ADD version NVarChar(10)";
				oleDbConnection219.Open();
				OleDbCommand oleDbCommand220 = new OleDbCommand(cmdText192, oleDbConnection219);
				oleDbCommand220.ExecuteNonQuery();
				cmdText192 = "UPDATE logsdelL SET version= ''";
				oleDbCommand220.CommandText = cmdText192;
				oleDbCommand220.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex395)
			{
				ProjectData.SetProjectError(ex395);
				Exception ex396 = ex395;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection220 = new OleDbConnection(servidorlab);
				string cmdText193 = "ALTER TABLE pacientesL ADD nombres NVarChar(50), apellidos NVarChar(50)";
				oleDbConnection220.Open();
				OleDbCommand oleDbCommand221 = new OleDbCommand(cmdText193, oleDbConnection220);
				oleDbCommand221.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex397)
			{
				ProjectData.SetProjectError(ex397);
				Exception ex398 = ex397;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection221 = new OleDbConnection(servidorlab);
				string cmdText194 = "ALTER TABLE examenesdefL ADD estructura SmallInt Default 0";
				oleDbConnection221.Open();
				OleDbCommand oleDbCommand222 = new OleDbCommand(cmdText194, oleDbConnection221);
				oleDbCommand222.ExecuteNonQuery();
				cmdText194 = "UPDATE examenesdefL SET estructura= 0";
				oleDbCommand222.CommandText = cmdText194;
				oleDbCommand222.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex399)
			{
				ProjectData.SetProjectError(ex399);
				Exception ex400 = ex399;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection222 = new OleDbConnection(servidorlab);
				string text16 = "CREATE TABLE examenesestL (codigo NVarChar(15), elemento SmallInt, posicionx Int, posiciony Int, posicioni Int, posicionp Int, estructura SmallInt, interno NVarChar(15), informe NVarChar(50), habilitado SmallInt, comportamiento NVarChar(10), tipores NVarChar(10), decimales SmallInt, caracteres SmallInt, predeterminado NVarChar(250), imagen NVarChar(50), formula NVarChar(250), unidad NVarChar(15), metodo NVarChar(50), texto NVarChar(500), borde NVarChar(50), ";
				text16 += "referencia1 NVarChar(50), referencia2 NVarChar(50), referencia3 NVarChar(50), referencia4 NVarChar(50), referencia5 NVarChar(50), referencia6 NVarChar(50), referencia7 NVarChar(50), referencia8 NVarChar(50), referencia9 NVarChar(50), referencia10 NVarChar(50), ";
				text16 += "referencia11 NVarChar(50), referencia12 NVarChar(50), referencia13 NVarChar(50), referencia14 NVarChar(50), referencia15 NVarChar(50), referencia16 NVarChar(50), referencia17 NVarChar(50), referencia18 NVarChar(50), referencia19 NVarChar(50), referencia20 NVarChar(50), ";
				text16 += "referencia21 NVarChar(50), referencia22 NVarChar(50), referencia23 NVarChar(50), referencia24 NVarChar(50), referencia25 NVarChar(50), referencia26 NVarChar(50), referencia27 NVarChar(50), referencia28 NVarChar(50), referencia29 NVarChar(50), referencia30 NVarChar(50), ";
				text16 += "referencia31 NVarChar(50), referencia32 NVarChar(50), referencia33 NVarChar(50), referencia34 NVarChar(50), referencia35 NVarChar(50), referencia36 NVarChar(50), referencia37 NVarChar(50), referencia38 NVarChar(50), referencia39 NVarChar(50), referencia40 NVarChar(50), ";
				text16 += "referencia41 NVarChar(50), referencia42 NVarChar(50), referencia43 NVarChar(50), referencia44 NVarChar(50), referencia45 NVarChar(50), referencia46 NVarChar(50), referencia47 NVarChar(50), referencia48 NVarChar(50), referencia49 NVarChar(50), referencia50 NVarChar(50), ";
				text16 += "predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				text16 += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				text16 += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				text16 += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				text16 += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100), ";
				text16 += "predef51 NVarChar(100), predef52 NVarChar(100), predef53 NVarChar(100), predef54 NVarChar(100), predef55 NVarChar(100), predef56 NVarChar(100), predef57 NVarChar(100), predef58 NVarChar(100), predef59 NVarChar(100), predef60 NVarChar(100), ";
				text16 += "predef61 NVarChar(100), predef62 NVarChar(100), predef63 NVarChar(100), predef64 NVarChar(100), predef65 NVarChar(100), predef66 NVarChar(100), predef67 NVarChar(100), predef68 NVarChar(100), predef69 NVarChar(100), predef70 NVarChar(100), ";
				text16 += "predef71 NVarChar(100), predef72 NVarChar(100), predef73 NVarChar(100), predef74 NVarChar(100), predef75 NVarChar(100), predef76 NVarChar(100), predef77 NVarChar(100), predef78 NVarChar(100), predef79 NVarChar(100), predef80 NVarChar(100), ";
				text16 += "predef81 NVarChar(100), predef82 NVarChar(100), predef83 NVarChar(100), predef84 NVarChar(100), predef85 NVarChar(100), predef86 NVarChar(100), predef87 NVarChar(100), predef88 NVarChar(100), predef89 NVarChar(100), predef90 NVarChar(100), ";
				text16 += "predef91 NVarChar(100), predef92 NVarChar(100), predef93 NVarChar(100), predef94 NVarChar(100), predef95 NVarChar(100), predef96 NVarChar(100), predef97 NVarChar(100), predef98 NVarChar(100), predef99 NVarChar(100), predef100 NVarChar(100))";
				oleDbConnection222.Open();
				OleDbCommand oleDbCommand223 = new OleDbCommand(text16, oleDbConnection222);
				oleDbCommand223.ExecuteNonQuery();
				text16 = "CREATE TABLE examenesdupL (codigo NVarChar(15), elemento SmallInt, posicionx Int, posiciony Int, posicioni Int, posicionp Int, estructura SmallInt, interno NVarChar(15), informe NVarChar(50), habilitado SmallInt, comportamiento NVarChar(10), tipores NVarChar(10), decimales SmallInt, caracteres SmallInt, predeterminado NVarChar(250), imagen NVarChar(50), formula NVarChar(250), unidad NVarChar(15), metodo NVarChar(50), texto NVarChar(500), borde NVarChar(50), ";
				text16 += "referencia1 NVarChar(50), referencia2 NVarChar(50), referencia3 NVarChar(50), referencia4 NVarChar(50), referencia5 NVarChar(50), referencia6 NVarChar(50), referencia7 NVarChar(50), referencia8 NVarChar(50), referencia9 NVarChar(50), referencia10 NVarChar(50), ";
				text16 += "referencia11 NVarChar(50), referencia12 NVarChar(50), referencia13 NVarChar(50), referencia14 NVarChar(50), referencia15 NVarChar(50), referencia16 NVarChar(50), referencia17 NVarChar(50), referencia18 NVarChar(50), referencia19 NVarChar(50), referencia20 NVarChar(50), ";
				text16 += "referencia21 NVarChar(50), referencia22 NVarChar(50), referencia23 NVarChar(50), referencia24 NVarChar(50), referencia25 NVarChar(50), referencia26 NVarChar(50), referencia27 NVarChar(50), referencia28 NVarChar(50), referencia29 NVarChar(50), referencia30 NVarChar(50), ";
				text16 += "referencia31 NVarChar(50), referencia32 NVarChar(50), referencia33 NVarChar(50), referencia34 NVarChar(50), referencia35 NVarChar(50), referencia36 NVarChar(50), referencia37 NVarChar(50), referencia38 NVarChar(50), referencia39 NVarChar(50), referencia40 NVarChar(50), ";
				text16 += "referencia41 NVarChar(50), referencia42 NVarChar(50), referencia43 NVarChar(50), referencia44 NVarChar(50), referencia45 NVarChar(50), referencia46 NVarChar(50), referencia47 NVarChar(50), referencia48 NVarChar(50), referencia49 NVarChar(50), referencia50 NVarChar(50), ";
				text16 += "predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				text16 += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				text16 += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				text16 += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				text16 += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100), ";
				text16 += "predef51 NVarChar(100), predef52 NVarChar(100), predef53 NVarChar(100), predef54 NVarChar(100), predef55 NVarChar(100), predef56 NVarChar(100), predef57 NVarChar(100), predef58 NVarChar(100), predef59 NVarChar(100), predef60 NVarChar(100), ";
				text16 += "predef61 NVarChar(100), predef62 NVarChar(100), predef63 NVarChar(100), predef64 NVarChar(100), predef65 NVarChar(100), predef66 NVarChar(100), predef67 NVarChar(100), predef68 NVarChar(100), predef69 NVarChar(100), predef70 NVarChar(100), ";
				text16 += "predef71 NVarChar(100), predef72 NVarChar(100), predef73 NVarChar(100), predef74 NVarChar(100), predef75 NVarChar(100), predef76 NVarChar(100), predef77 NVarChar(100), predef78 NVarChar(100), predef79 NVarChar(100), predef80 NVarChar(100), ";
				text16 += "predef81 NVarChar(100), predef82 NVarChar(100), predef83 NVarChar(100), predef84 NVarChar(100), predef85 NVarChar(100), predef86 NVarChar(100), predef87 NVarChar(100), predef88 NVarChar(100), predef89 NVarChar(100), predef90 NVarChar(100), ";
				text16 += "predef91 NVarChar(100), predef92 NVarChar(100), predef93 NVarChar(100), predef94 NVarChar(100), predef95 NVarChar(100), predef96 NVarChar(100), predef97 NVarChar(100), predef98 NVarChar(100), predef99 NVarChar(100), predef100 NVarChar(100))";
				oleDbCommand223.CommandText = text16;
				oleDbCommand223.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex401)
			{
				ProjectData.SetProjectError(ex401);
				Exception ex402 = ex401;
				num2++;
				ProjectData.ClearProjectError();
			}
			if (msg)
			{
				MessageBox.Show("Parte 1:\ractualizaciones nuevas efectuadas= " + num + "\ractualizaciones ya efectuadas= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			if (flag)
			{
				ProjectData.EndApp();
			}
		}
	}

	public void ActualizarP2(bool msg)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "ALTER TABLE examenesdetL ALTER COLUMN ingresox Int";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				string cmdText2 = "ALTER TABLE examenesdetL ALTER COLUMN codigo NvarChar(15)";
				oleDbConnection2.Open();
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbCommand2.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				string cmdText3 = "ALTER TABLE examenestmpL ALTER COLUMN codigo NvarChar(15)";
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				string cmdText4 = "ALTER TABLE elementosdetL ALTER COLUMN inicial BigInt";
				oleDbConnection4.Open();
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
				oleDbCommand4.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				string cmdText5 = "ALTER TABLE pacientesL ALTER COLUMN edad NVarChar(20)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
				oleDbCommand5.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
				string cmdText6 = "ALTER TABLE examenesdefL ALTER COLUMN sigla NVarChar(15)";
				oleDbConnection6.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection6);
				oleDbCommand6.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
				string cmdText7 = "ALTER TABLE instanciasdetL ALTER COLUMN idtec NVarChar(15)";
				oleDbConnection7.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection7);
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciasdetL ALTER COLUMN carga NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciasdetL ALTER COLUMN resultado NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciasdetL ALTER COLUMN formato NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciastmpL ALTER COLUMN idtec NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciastmpL ALTER COLUMN carga NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciastmpL ALTER COLUMN resultado NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				cmdText7 = "ALTER TABLE instanciastmpL ALTER COLUMN formato NVarChar(15)";
				oleDbCommand7.CommandText = cmdText7;
				oleDbCommand7.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM elementosinfL WHERE tipo= 'F'", oleDbConnection8);
				using (oleDbConnection8)
				{
					oleDbConnection8.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand8.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
						string cmdText8 = "UPDATE elementosinfL SET tipo= 'F' WHERE elemento= 30 AND seccion= 'P'";
						oleDbConnection9.Open();
						OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText8, oleDbConnection9);
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "UPDATE elementosinfL SET tipo= 'D' WHERE (elemento= 31 OR elemento= 32 or elemento= 33) AND seccion= 'P'";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 37, 0, 'literal1firma2', 1, 4, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 38, 0, 'literal2firma2', 1, 5, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 39, 0, 'literal3firma2', 1, 6, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 40, 0, 'firma2', 1, 1, 'P', 'I', 0, '100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "1, 37, 0, 'literal1firma2', 1, 4, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "1, 38, 0, 'literal2firma2', 1, 5, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "1, 39, 0, 'literal3firma2', 1, 6, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "1, 40, 0, 'firma2', 1, 1, 'P', 'I', 0, '100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 11, 11, 'contenido1', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 12, 12, 'contenido1', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 13, 13, 'contenido2', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 14, 14, 'contenido3', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 15, 15, 'contenido4', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						cmdText8 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						cmdText8 += "0, 16, 16, 'contenido5', 1, 1, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
						oleDbCommand9.CommandText = cmdText8;
						oleDbCommand9.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
				try
				{
					OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
					string cmdText9 = "UPDATE elementosinfL SET numero= 4 WHERE nombre= 'literal1pie' AND seccion ='P'";
					oleDbConnection10.Open();
					OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText9, oleDbConnection10);
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 5 WHERE nombre= 'literal2pie' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 6 WHERE nombre= 'literal3pie' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 7 WHERE nombre= 'firma2' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 8 WHERE nombre= 'literal1firma2' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 9 WHERE nombre= 'literal2firma2' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					cmdText9 = "UPDATE elementosinfL SET numero= 10 WHERE nombre= 'literal3firma2' AND seccion ='P'";
					oleDbCommand10.CommandText = cmdText9;
					oleDbCommand10.ExecuteNonQuery();
					num3++;
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					num2++;
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex17)
			{
				ProjectData.SetProjectError(ex17);
				Exception ex18 = ex17;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'I' AND elemento= 6", oleDbConnection11);
				using (oleDbConnection11)
				{
					oleDbConnection11.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand11.ExecuteReader();
					if (!oleDbDataReader2.HasRows)
					{
						OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
						string text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text += "0, 6, 0, 'linea6', 5, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbConnection12.Open();
						OleDbCommand oleDbCommand12 = new OleDbCommand(text, oleDbConnection12);
						oleDbCommand12.ExecuteNonQuery();
						text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text += "0, 7, 0, 'linea7', 5, 2, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand12.CommandText = text;
						oleDbCommand12.ExecuteNonQuery();
						text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text += "0, 8, 0, 'linea8', 5, 3, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand12.CommandText = text;
						oleDbCommand12.ExecuteNonQuery();
						text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text += "0, 9, 0, 'linea9', 5, 4, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
						oleDbCommand12.CommandText = text;
						oleDbCommand12.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
				string cmdText10 = "ALTER TABLE examenestmpL ALTER COLUMN num1 NVarChar(100)";
				oleDbConnection13.Open();
				OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText10, oleDbConnection13);
				oleDbCommand13.ExecuteNonQuery();
				cmdText10 = "ALTER TABLE examenestmpL ALTER COLUMN num2 NVarChar(100)";
				oleDbCommand13.CommandText = cmdText10;
				oleDbCommand13.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex21)
			{
				ProjectData.SetProjectError(ex21);
				Exception ex22 = ex21;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand14 = new OleDbCommand("SELECT * FROM usuariosL WHERE admin= 2", oleDbConnection14);
				using (oleDbConnection14)
				{
					oleDbConnection14.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand14.ExecuteReader();
					if (!oleDbDataReader3.HasRows)
					{
						OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
						string cmdText11 = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, admin) VALUES ('nobel', 'Nobel', '####', '1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111', 2)";
						oleDbConnection15.Open();
						OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText11, oleDbConnection15);
						oleDbCommand15.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex23)
			{
				ProjectData.SetProjectError(ex23);
				Exception ex24 = ex23;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand16 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'H' AND elemento= 1", oleDbConnection16);
				using (oleDbConnection16)
				{
					oleDbConnection16.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand16.ExecuteReader();
					if (!oleDbDataReader4.HasRows)
					{
						OleDbConnection oleDbConnection17 = new OleDbConnection(servidorlab);
						string cmdText12 = "DELETE FROM elementosinfL WHERE seccion= 'H'";
						oleDbConnection17.Open();
						OleDbCommand oleDbCommand17 = new OleDbCommand(cmdText12, oleDbConnection17);
						oleDbCommand17.ExecuteNonQuery();
						OleDbConnection oleDbConnection18 = new OleDbConnection(servidorlab);
						string text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 1, 1, 'contenido1', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbConnection18.Open();
						OleDbCommand oleDbCommand18 = new OleDbCommand(text2, oleDbConnection18);
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 2, 2, 'contenido2', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 3, 3, 'contenido3', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 4, 4, 'contenido4', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 5, 5, 'contenido5', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 6, 6, 'contenido6', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 7, 7, 'contenido7', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 8, 8, 'contenido8', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 9, 9, 'contenido9', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 10, 10, 'contenido10', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 11, 11, 'contenido11', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 12, 12, 'contenido12', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 13, 13, 'contenido13', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 14, 46, 'texto1', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 15, 47, 'texto2', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 16, 48, 'texto3', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 17, 49, 'texto4', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 18, 18, 'detalle1', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 19, 19, 'detalle2', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 20, 20, 'detalle3', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 21, 21, 'contenido1', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 22, 22, 'contenido2', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 23, 23, 'contenido3', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 24, 24, 'contenido4', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 25, 25, 'contenido5', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 26, 26, 'contenido6', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 27, 27, 'contenido7', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 28, 28, 'contenido8', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 29, 29, 'contenido9', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 30, 30, 'contenido10', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 31, 31, 'contenido11', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 32, 32, 'contenido12', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 33, 33, 'contenido13', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 34, 46, 'texto1', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 35, 47, 'texto2', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 36, 48, 'texto3', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 37, 49, 'texto4', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 38, 38, 'detalle1', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 39, 39, 'detalle2', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text2 += "0, 40, 40, 'detalle3', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand18.CommandText = text2;
						oleDbCommand18.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex25)
			{
				ProjectData.SetProjectError(ex25);
				Exception ex26 = ex25;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
				string cmdText13 = "UPDATE elementosdefL SET listado= 10 WHERE numero= 1 OR numero= 2 OR (numero>= 5 AND numero<= 15) OR (numero>= 24 AND numero<= 27) OR (numero>= 30 AND numero<= 32)";
				oleDbConnection19.Open();
				OleDbCommand oleDbCommand19 = new OleDbCommand(cmdText13, oleDbConnection19);
				oleDbCommand19.ExecuteNonQuery();
				cmdText13 = "UPDATE elementosdefL SET listado= 12 WHERE numero= 21 OR numero= 22";
				oleDbCommand19.CommandText = cmdText13;
				oleDbCommand19.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex27)
			{
				ProjectData.SetProjectError(ex27);
				Exception ex28 = ex27;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection20 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand20 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 36", oleDbConnection20);
				using (oleDbConnection20)
				{
					oleDbConnection20.Open();
					OleDbDataReader oleDbDataReader5 = oleDbCommand20.ExecuteReader();
					if (!oleDbDataReader5.HasRows)
					{
						OleDbConnection oleDbConnection21 = new OleDbConnection(servidorlab);
						string text3 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text3 += "36, 'Urgente', '', 0, 0, 0, 0, 0, 0, 10)";
						oleDbConnection21.Open();
						OleDbCommand oleDbCommand21 = new OleDbCommand(text3, oleDbConnection21);
						oleDbCommand21.ExecuteNonQuery();
						text3 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text3 += "37, 'Observación', '', 0, 0, 0, 0, 0, 0, 10)";
						oleDbCommand21.CommandText = text3;
						oleDbCommand21.ExecuteNonQuery();
						text3 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text3 += "38, 'Código Prestación', '', 0, 0, 0, 0, 0, 0, 11)";
						oleDbCommand21.CommandText = text3;
						oleDbCommand21.ExecuteNonQuery();
						text3 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text3 += "39, 'Prestación', '', 0, 0, 0, 0, 0, 1, 11)";
						oleDbCommand21.CommandText = text3;
						oleDbCommand21.ExecuteNonQuery();
						text3 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text3 += "40, 'Estado', '', 0, 0, 0, 0, 0, 0, 11)";
						oleDbCommand21.CommandText = text3;
						oleDbCommand21.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex29)
			{
				ProjectData.SetProjectError(ex29);
				Exception ex30 = ex29;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection22 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand22 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 50", oleDbConnection22);
				using (oleDbConnection22)
				{
					oleDbConnection22.Open();
					OleDbDataReader oleDbDataReader6 = oleDbCommand22.ExecuteReader();
					if (!oleDbDataReader6.HasRows)
					{
						OleDbConnection oleDbConnection23 = new OleDbConnection(servidorlab);
						string text4 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text4 += "41, 'Costo', '', 0, 0, 0, 0, 0, 0, 12)";
						oleDbConnection23.Open();
						OleDbCommand oleDbCommand23 = new OleDbCommand(text4, oleDbConnection23);
						oleDbCommand23.ExecuteNonQuery();
						text4 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text4 += "42, 'Pago', '', 0, 0, 0, 0, 0, 0, 12)";
						oleDbCommand23.CommandText = text4;
						oleDbCommand23.ExecuteNonQuery();
						text4 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text4 += "43, 'Documento', '', 0, 0, 0, 0, 0, 0, 12)";
						oleDbCommand23.CommandText = text4;
						oleDbCommand23.ExecuteNonQuery();
						text4 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text4 += "44, 'Fecha Pago', '', 0, 0, 0, 0, 0, 0, 12)";
						oleDbCommand23.CommandText = text4;
						oleDbCommand23.ExecuteNonQuery();
						text4 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text4 += "50, 'Número Unico', '', 0, 0, 0, 1, 0, 0, 10)";
						oleDbCommand23.CommandText = text4;
						oleDbCommand23.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex31)
			{
				ProjectData.SetProjectError(ex31);
				Exception ex32 = ex31;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection24 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand24 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'H' AND conjunto= 1", oleDbConnection24);
				using (oleDbConnection24)
				{
					oleDbConnection24.Open();
					OleDbDataReader oleDbDataReader7 = oleDbCommand24.ExecuteReader();
					if (!oleDbDataReader7.HasRows)
					{
						OleDbConnection oleDbConnection25 = new OleDbConnection(servidorlab);
						string text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 1, 1, 'contenido1', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbConnection25.Open();
						OleDbCommand oleDbCommand25 = new OleDbCommand(text5, oleDbConnection25);
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 2, 2, 'contenido2', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 3, 3, 'contenido3', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 4, 4, 'contenido4', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 5, 5, 'contenido5', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 6, 6, 'contenido6', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 7, 7, 'contenido7', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 8, 8, 'contenido8', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 9, 9, 'contenido9', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 10, 10, 'contenido10', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 11, 11, 'contenido11', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 12, 12, 'contenido12', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 13, 13, 'contenido13', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 14, 46, 'texto1', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 15, 47, 'texto2', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 16, 48, 'texto3', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 17, 49, 'texto4', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 18, 18, 'detalle1', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 19, 19, 'detalle2', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						text5 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text5 += "1, 20, 20, 'detalle3', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand25.CommandText = text5;
						oleDbCommand25.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex33)
			{
				ProjectData.SetProjectError(ex33);
				Exception ex34 = ex33;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection26 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand26 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'R' AND elemento= 41", oleDbConnection26);
				using (oleDbConnection26)
				{
					oleDbConnection26.Open();
					OleDbDataReader oleDbDataReader8 = oleDbCommand26.ExecuteReader();
					if (!oleDbDataReader8.HasRows)
					{
						OleDbConnection oleDbConnection27 = new OleDbConnection(servidorlab);
						string text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 41, 41, 'contenido1', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbConnection27.Open();
						OleDbCommand oleDbCommand27 = new OleDbCommand(text6, oleDbConnection27);
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 42, 42, 'contenido2', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 43, 43, 'contenido3', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 44, 44, 'contenido4', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 45, 45, 'contenido5', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 46, 46, 'contenido6', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 47, 47, 'contenido7', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 48, 48, 'contenido8', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 49, 49, 'contenido9', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 50, 50, 'contenido10', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 51, 51, 'contenido11', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 52, 52, 'contenido12', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 53, 53, 'contenido13', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 54, 54, 'contenido14', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 55, 55, 'contenido15', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 56, 46, 'texto1', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 57, 47, 'texto2', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 58, 48, 'texto3', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 59, 49, 'texto4', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 60, 49, 'texto5', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 61, 49, 'texto6', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 62, 49, 'texto7', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 63, 63, 'detalle1', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 64, 64, 'detalle2', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 65, 65, 'detalle3', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 66, 66, 'detalle4', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 67, 67, 'detalle5', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 68, 68, 'detalle6', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 69, 69, 'detalle7', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						text6 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text6 += "0, 70, 70, 'detalle8', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
						oleDbCommand27.CommandText = text6;
						oleDbCommand27.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex35)
			{
				ProjectData.SetProjectError(ex35);
				Exception ex36 = ex35;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection28 = new OleDbConnection(servidorlab);
				string cmdText14 = "UPDATE elementosdefL SET informe= 1 WHERE numero= 37";
				oleDbConnection28.Open();
				OleDbCommand oleDbCommand28 = new OleDbCommand(cmdText14, oleDbConnection28);
				oleDbCommand28.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex37)
			{
				ProjectData.SetProjectError(ex37);
				Exception ex38 = ex37;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection29 = new OleDbConnection(servidorlab);
				string cmdText15 = "UPDATE elementosdefL SET barra= 1 WHERE numero= 39";
				oleDbConnection29.Open();
				OleDbCommand oleDbCommand29 = new OleDbCommand(cmdText15, oleDbConnection29);
				oleDbCommand29.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex39)
			{
				ProjectData.SetProjectError(ex39);
				Exception ex40 = ex39;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection30 = new OleDbConnection(servidorlab);
				string cmdText16 = "UPDATE elementosdefL SET listado= 10 WHERE numero= 29";
				oleDbConnection30.Open();
				OleDbCommand oleDbCommand30 = new OleDbCommand(cmdText16, oleDbConnection30);
				oleDbCommand30.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex41)
			{
				ProjectData.SetProjectError(ex41);
				Exception ex42 = ex41;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection31 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand31 = new OleDbCommand("SELECT * FROM examenesdefL WHERE tipo= 'C'", oleDbConnection31);
				using (oleDbConnection31)
				{
					oleDbConnection31.Open();
					OleDbDataReader oleDbDataReader9 = oleDbCommand31.ExecuteReader();
					if (!oleDbDataReader9.HasRows)
					{
						OleDbConnection oleDbConnection32 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand32 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 16", oleDbConnection32);
						using (oleDbConnection32)
						{
							oleDbConnection32.Open();
							OleDbDataReader oleDbDataReader10 = oleDbCommand32.ExecuteReader();
							if (oleDbDataReader10.HasRows)
							{
								OleDbConnection oleDbConnection33 = new OleDbConnection(servidorlab);
								oleDbConnection33.Open();
								while (oleDbDataReader10.Read())
								{
									int num4 = 0;
									int num5 = SgtePrioridad();
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader10["selecto"])))
									{
										num4 = Conversions.ToInteger(oleDbDataReader10["selecto"]);
									}
									string cmdText17 = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, habilitado, comunicable, tipo, generico, seccion, subseccion, categoria, adjunto, informe, muestra, derivado, valorizado, restringido, desglosable, entrega, aviso, costoadj, parametros, elementos, plazo, prioridad, planilla, controlable, recepcionable, columnas) VALUES ('" + oleDbDataReader10["codigo"].ToString() + "', '" + oleDbDataReader10["nombre"].ToString() + "', '" + oleDbDataReader10["sigla"].ToString() + "', '" + oleDbDataReader10["compacto"].ToString() + "', 0, " + Conversions.ToString(num4) + ", 'C', '', '', '', '', '', 0, '', 0, 0, 0, 0, 0, 0, 1, 0, 0, '', " + Conversions.ToString(num5) + ", 1, 0, 0, 1)";
									OleDbCommand oleDbCommand33 = new OleDbCommand(cmdText17, oleDbConnection33);
									oleDbCommand33.ExecuteNonQuery();
								}
							}
						}
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex43)
			{
				ProjectData.SetProjectError(ex43);
				Exception ex44 = ex43;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection34 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand34 = new OleDbCommand("SELECT * FROM examenesdefL WHERE tipo= 'A'", oleDbConnection34);
				using (oleDbConnection34)
				{
					oleDbConnection34.Open();
					OleDbDataReader oleDbDataReader11 = oleDbCommand34.ExecuteReader();
					if (!oleDbDataReader11.HasRows)
					{
						OleDbConnection oleDbConnection35 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand35 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 19", oleDbConnection35);
						using (oleDbConnection35)
						{
							oleDbConnection35.Open();
							OleDbDataReader oleDbDataReader12 = oleDbCommand35.ExecuteReader();
							if (oleDbDataReader12.HasRows)
							{
								OleDbConnection oleDbConnection36 = new OleDbConnection(servidorlab);
								oleDbConnection36.Open();
								while (oleDbDataReader12.Read())
								{
									int num6 = 0;
									int num7 = SgtePrioridad();
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader12["selecto"])))
									{
										num6 = Conversions.ToInteger(oleDbDataReader12["selecto"]);
									}
									string cmdText18 = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, habilitado, comunicable, tipo, generico, seccion, subseccion, categoria, adjunto, informe, muestra, derivado, valorizado, restringido, desglosable, entrega, aviso, costoadj, parametros, elementos, plazo, prioridad, planilla, controlable, recepcionable, columnas) VALUES ('" + oleDbDataReader12["codigo"].ToString() + "', '" + oleDbDataReader12["nombre"].ToString() + "', '" + oleDbDataReader12["sigla"].ToString() + "', '" + oleDbDataReader12["compacto"].ToString() + "', 0, " + Conversions.ToString(num6) + ", 'A', '', '', '', '', '', 0, '', 0, 0, 0, 0, 0, 0, 1, 0, 0, '', " + Conversions.ToString(num7) + ", 1, 0, 0, 1)";
									OleDbCommand oleDbCommand36 = new OleDbCommand(cmdText18, oleDbConnection36);
									oleDbCommand36.ExecuteNonQuery();
								}
							}
						}
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex45)
			{
				ProjectData.SetProjectError(ex45);
				Exception ex46 = ex45;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection37 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand37 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 45", oleDbConnection37);
				using (oleDbConnection37)
				{
					oleDbConnection37.Open();
					OleDbDataReader oleDbDataReader13 = oleDbCommand37.ExecuteReader();
					if (!oleDbDataReader13.HasRows)
					{
						OleDbConnection oleDbConnection38 = new OleDbConnection(servidorlab);
						string text7 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado) VALUES (";
						text7 += "45, 'Grupo Etario', '', 0, 0, 0, 0, 0, 0, 0)";
						oleDbConnection38.Open();
						OleDbCommand oleDbCommand38 = new OleDbCommand(text7, oleDbConnection38);
						oleDbCommand38.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex47)
			{
				ProjectData.SetProjectError(ex47);
				Exception ex48 = ex47;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection39 = new OleDbConnection(servidorlab);
				string cmdText19 = "ALTER TABLE parametroslocL ALTER COLUMN puerto NVarChar(50)";
				oleDbConnection39.Open();
				OleDbCommand oleDbCommand39 = new OleDbCommand(cmdText19, oleDbConnection39);
				oleDbCommand39.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex49)
			{
				ProjectData.SetProjectError(ex49);
				Exception ex50 = ex49;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection40 = new OleDbConnection(servidorlab);
				string cmdText20 = "UPDATE examenesdetL SET num1= '1' WHERE (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico') AND num1<> '0'";
				oleDbConnection40.Open();
				OleDbCommand oleDbCommand40 = new OleDbCommand(cmdText20, oleDbConnection40);
				oleDbCommand40.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex51)
			{
				ProjectData.SetProjectError(ex51);
				Exception ex52 = ex51;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection41 = new OleDbConnection(servidorlab);
				string cmdText21 = "ALTER TABLE usuariosL ALTER COLUMN perfil NVarChar(100)";
				oleDbConnection41.Open();
				OleDbCommand oleDbCommand41 = new OleDbCommand(cmdText21, oleDbConnection41);
				oleDbCommand41.ExecuteNonQuery();
				cmdText21 = "UPDATE usuariosL SET perfil= '1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111' WHERE admin> 0";
				oleDbCommand41.CommandText = cmdText21;
				oleDbCommand41.ExecuteNonQuery();
				OleDbConnection oleDbConnection42 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand42 = new OleDbCommand("SELECT * FROM usuariosL", oleDbConnection42);
				using (oleDbConnection42)
				{
					oleDbConnection42.Open();
					OleDbDataReader oleDbDataReader14 = oleDbCommand42.ExecuteReader();
					if (oleDbDataReader14.HasRows)
					{
						while (oleDbDataReader14.Read())
						{
							string text8 = oleDbDataReader14["codigo"].ToString();
							string str = oleDbDataReader14["perfil"].ToString();
							if (Operators.CompareString(Strings.Mid(str, 100, 1), "1", TextCompare: false) != 0)
							{
								string sDest = "0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001";
								if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 7, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 6, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 8, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 7, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 9, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 8, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 10, 2, "11");
								}
								if (Operators.CompareString(Strings.Mid(str, 9, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 13, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 11, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 22, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 12, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 19, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 14, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 14, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 15, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 59, 2, "11");
								}
								if (Operators.CompareString(Strings.Mid(str, 16, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 61, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 17, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 29, 2, "11");
								}
								if (Operators.CompareString(Strings.Mid(str, 18, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 28, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 19, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 54, 4, "1111");
								}
								if (Operators.CompareString(Strings.Mid(str, 20, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 36, 4, "1111");
								}
								if (Operators.CompareString(Strings.Mid(str, 21, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 53, 1, "1");
								}
								if (Operators.CompareString(Strings.Mid(str, 22, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 32, 4, "1111");
								}
								if (Operators.CompareString(Strings.Mid(str, 24, 1), "1", TextCompare: false) == 0)
								{
									StringType.MidStmtStr(ref sDest, 18, 1, "1");
								}
								StringType.MidStmtStr(ref sDest, 100, 1, "1");
								OleDbConnection oleDbConnection43 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand43 = new OleDbCommand("UPDATE usuariosL SET perfil= '" + sDest + "' WHERE codigo= '" + text8 + "'", oleDbConnection43);
								oleDbConnection43.Open();
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand43.ExecuteScalar());
								oleDbConnection43.Close();
							}
						}
					}
				}
				num3++;
			}
			catch (Exception ex53)
			{
				ProjectData.SetProjectError(ex53);
				Exception ex54 = ex53;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection44 = new OleDbConnection(servidorlab);
				string cmdText22 = "ALTER TABLE examenesdefL ALTER COLUMN asociado2 NVarChar(50)";
				oleDbConnection44.Open();
				OleDbCommand oleDbCommand44 = new OleDbCommand(cmdText22, oleDbConnection44);
				oleDbCommand44.ExecuteNonQuery();
				cmdText22 = "UPDATE examenesdefL SET asociado2= nombre WHERE asociado2= ''";
				oleDbCommand44.CommandText = cmdText22;
				oleDbCommand44.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex55)
			{
				ProjectData.SetProjectError(ex55);
				Exception ex56 = ex55;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection45 = new OleDbConnection(servidorlab);
				string cmdText23 = "ALTER TABLE examenesdefL ALTER COLUMN asociado1 NVarChar(50)";
				oleDbConnection45.Open();
				OleDbCommand oleDbCommand45 = new OleDbCommand(cmdText23, oleDbConnection45);
				oleDbCommand45.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex57)
			{
				ProjectData.SetProjectError(ex57);
				Exception ex58 = ex57;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection46 = new OleDbConnection(servidorlab);
				string cmdText24 = "ALTER TABLE elementosdetL ALTER COLUMN cupo BigInt";
				oleDbConnection46.Open();
				OleDbCommand oleDbCommand46 = new OleDbCommand(cmdText24, oleDbConnection46);
				oleDbCommand46.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex59)
			{
				ProjectData.SetProjectError(ex59);
				Exception ex60 = ex59;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection47 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand47 = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'etiquetas'", oleDbConnection47);
				using (oleDbConnection47)
				{
					oleDbConnection47.Open();
					OleDbDataReader oleDbDataReader15 = oleDbCommand47.ExecuteReader();
					if (!oleDbDataReader15.HasRows)
					{
						OleDbConnection oleDbConnection48 = new OleDbConnection(servidorlab);
						string cmdText25 = "INSERT INTO formatosL (numero, tipo) VALUES (1, 'etiquetas')";
						oleDbConnection48.Open();
						OleDbCommand oleDbCommand48 = new OleDbCommand(cmdText25, oleDbConnection48);
						oleDbCommand48.ExecuteNonQuery();
						cmdText25 = "INSERT INTO formatosL (numero, tipo) VALUES (2, 'etiquetas')";
						oleDbCommand48.CommandText = cmdText25;
						oleDbCommand48.ExecuteNonQuery();
						cmdText25 = "INSERT INTO formatosL (numero, tipo) VALUES (3, 'etiquetas')";
						oleDbCommand48.CommandText = cmdText25;
						oleDbCommand48.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex61)
			{
				ProjectData.SetProjectError(ex61);
				Exception ex62 = ex61;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection49 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand49 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4 AND inicial= 0", oleDbConnection49);
				using (oleDbConnection49)
				{
					oleDbConnection49.Open();
					OleDbDataReader oleDbDataReader16 = oleDbCommand49.ExecuteReader();
					if (oleDbDataReader16.HasRows)
					{
						int num8 = default;
						int num9 = default;
						while (oleDbDataReader16.Read())
						{
							string text9 = oleDbDataReader16["codigo"].ToString();
							string text10 = oleDbDataReader16["formato"].ToString();
							string left = text10;
							if (Operators.CompareString(left, Conversions.ToString(1), TextCompare: false) == 0)
							{
								num8 = 0;
								num9 = 1;
							}
							else if (Operators.CompareString(left, Conversions.ToString(2), TextCompare: false) == 0)
							{
								num8 = 2;
								num9 = 1;
							}
							else if (Operators.CompareString(left, Conversions.ToString(3), TextCompare: false) == 0)
							{
								num8 = 3;
								num9 = 1;
							}
							else if (Operators.CompareString(left, Conversions.ToString(4), TextCompare: false) == 0)
							{
								num8 = 0;
								num9 = 3;
							}
							else if (Operators.CompareString(left, Conversions.ToString(5), TextCompare: false) == 0)
							{
								num8 = 0;
								num9 = 0;
							}
							int num10 = 3;
							OleDbConnection oleDbConnection50 = new OleDbConnection(servidorlab);
							string cmdText26 = "UPDATE elementosdetL SET selecto= 0, inicial= " + Conversions.ToString(num10) + ", alternativa= " + Conversions.ToString(num9) + ", base= '" + Conversions.ToString(num8) + "' WHERE numero= 4 AND codigo= '" + text9 + "'";
							oleDbConnection50.Open();
							OleDbCommand oleDbCommand50 = new OleDbCommand(cmdText26, oleDbConnection50);
							oleDbCommand50.ExecuteNonQuery();
						}
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex63)
			{
				ProjectData.SetProjectError(ex63);
				Exception ex64 = ex63;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection51 = new OleDbConnection(servidorlab);
				string cmdText27 = "ALTER TABLE examenesdetL ALTER COLUMN texto2 NvarChar(500)";
				oleDbConnection51.Open();
				OleDbCommand oleDbCommand51 = new OleDbCommand(cmdText27, oleDbConnection51);
				oleDbCommand51.ExecuteNonQuery();
				cmdText27 = "ALTER TABLE examenestmpL ALTER COLUMN texto2 NvarChar(500)";
				oleDbCommand51.CommandText = cmdText27;
				oleDbCommand51.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex65)
			{
				ProjectData.SetProjectError(ex65);
				Exception ex66 = ex65;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection52 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand52 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection52);
				using (oleDbConnection52)
				{
					oleDbConnection52.Open();
					OleDbDataReader oleDbDataReader17 = oleDbCommand52.ExecuteReader();
					if (oleDbDataReader17.HasRows)
					{
						oleDbDataReader17.Read();
						string text11 = oleDbDataReader17["distribucion"].ToString();
						if (Operators.CompareString(Strings.Mid(text11, 32, 1), "", TextCompare: false) == 0)
						{
							text11 += "2";
							OleDbConnection oleDbConnection53 = new OleDbConnection(servidorlab);
							string cmdText28 = "UPDATE parametrosgloL SET distribucion= '" + text11 + "'";
							oleDbConnection53.Open();
							OleDbCommand oleDbCommand53 = new OleDbCommand(cmdText28, oleDbConnection53);
							oleDbCommand53.ExecuteNonQuery();
							num++;
						}
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex67)
			{
				ProjectData.SetProjectError(ex67);
				Exception ex68 = ex67;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection54 = new OleDbConnection(servidorlab);
				string cmdText29 = "UPDATE elementosdetL SET sigla= '0' WHERE sigla= '' AND numero= 4";
				oleDbConnection54.Open();
				OleDbCommand oleDbCommand54 = new OleDbCommand(cmdText29, oleDbConnection54);
				oleDbCommand54.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex69)
			{
				ProjectData.SetProjectError(ex69);
				Exception ex70 = ex69;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection55 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand55 = new OleDbCommand("SELECT * FROM instanciasdefL ORDER BY instancia", oleDbConnection55);
				using (oleDbConnection55)
				{
					oleDbConnection55.Open();
					OleDbDataReader oleDbDataReader18 = oleDbCommand55.ExecuteReader();
					if (oleDbDataReader18.HasRows)
					{
						int num11 = 0;
						int num12 = 6;
						while (oleDbDataReader18.Read())
						{
							int num13 = Conversions.ToInteger(oleDbDataReader18["instancia"]);
							string text12 = oleDbDataReader18["estacion"].ToString();
							if ((num11 > 0) & (num13 == num11))
							{
								OleDbConnection oleDbConnection56 = new OleDbConnection(servidorlab);
								string cmdText30 = "UPDATE instanciasdefL SET instancia= " + Conversions.ToString(num12) + " WHERE instancia= " + Conversions.ToString(num13) + " AND estacion= '" + text12 + "'";
								oleDbConnection56.Open();
								OleDbCommand oleDbCommand56 = new OleDbCommand(cmdText30, oleDbConnection56);
								oleDbCommand56.ExecuteNonQuery();
								cmdText30 = "UPDATE instanciasdetL SET instancia= " + Conversions.ToString(num12) + " WHERE instancia= " + Conversions.ToString(num13) + " AND estacion= '" + text12 + "'";
								oleDbCommand56.CommandText = cmdText30;
								oleDbCommand56.ExecuteNonQuery();
								num12++;
							}
							num11 = num13;
						}
						if (num12 > 6)
						{
							num++;
						}
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex71)
			{
				ProjectData.SetProjectError(ex71);
				Exception ex72 = ex71;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection57 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand57 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 51", oleDbConnection57);
				using (oleDbConnection57)
				{
					oleDbConnection57.Open();
					OleDbDataReader oleDbDataReader19 = oleDbCommand57.ExecuteReader();
					if (!oleDbDataReader19.HasRows)
					{
						OleDbConnection oleDbConnection58 = new OleDbConnection(servidorlab);
						string text13 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados) VALUES (";
						text13 += "51, 'Aviso', '', 0, 0, 0, 1, 0, 0, 0, 0, 0, '')";
						oleDbConnection58.Open();
						OleDbCommand oleDbCommand58 = new OleDbCommand(text13, oleDbConnection58);
						oleDbCommand58.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex73)
			{
				ProjectData.SetProjectError(ex73);
				Exception ex74 = ex73;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection59 = new OleDbConnection(servidorlab);
				string cmdText31 = "ALTER TABLE examenesdetL ALTER COLUMN num1 NvarChar(100)";
				oleDbConnection59.Open();
				OleDbCommand oleDbCommand59 = new OleDbCommand(cmdText31, oleDbConnection59);
				oleDbCommand59.ExecuteNonQuery();
				cmdText31 = "ALTER TABLE examenestmpL ALTER COLUMN num1 NvarChar(100)";
				oleDbCommand59.CommandText = cmdText31;
				oleDbCommand59.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex75)
			{
				ProjectData.SetProjectError(ex75);
				Exception ex76 = ex75;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection60 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand60 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 46", oleDbConnection60);
				using (oleDbConnection60)
				{
					oleDbConnection60.Open();
					OleDbDataReader oleDbDataReader20 = oleDbCommand60.ExecuteReader();
					if (!oleDbDataReader20.HasRows)
					{
						OleDbConnection oleDbConnection61 = new OleDbConnection(servidorlab);
						string text14 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados) VALUES (";
						text14 += "46, 'Característica', 'I', 1, 1, 0, 0, 0, 0, 0, 0, 0, '', 0)";
						oleDbConnection61.Open();
						OleDbCommand oleDbCommand61 = new OleDbCommand(text14, oleDbConnection61);
						oleDbCommand61.ExecuteNonQuery();
						text14 = "UPDATE elementosdefL SET nombre= 'Pesquisa', tipo= 'O', posicion= 7, activo= 1, obligatorio= 0, informe=1, costo= 1, barra= 0, listado= 10, columna= 21, estadistica= 0, resultados= 0 ";
						text14 += "WHERE numero= 16";
						oleDbCommand61.CommandText = text14;
						oleDbCommand61.ExecuteNonQuery();
						text14 = "DELETE FROM elementosdetL WHERE numero= 16";
						oleDbCommand61.CommandText = text14;
						oleDbCommand61.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex77)
			{
				ProjectData.SetProjectError(ex77);
				Exception ex78 = ex77;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection62 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand62 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 52", oleDbConnection62);
				using (oleDbConnection62)
				{
					oleDbConnection62.Open();
					OleDbDataReader oleDbDataReader21 = oleDbCommand62.ExecuteReader();
					if (!oleDbDataReader21.HasRows)
					{
						OleDbConnection oleDbConnection63 = new OleDbConnection(servidorlab);
						string text15 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados) VALUES (";
						text15 += "52, 'Plazo Días', '', 0, 0, 0, 0, 0, 0, 11, 0, 0, '', 0)";
						oleDbConnection63.Open();
						OleDbCommand oleDbCommand63 = new OleDbCommand(text15, oleDbConnection63);
						oleDbCommand63.ExecuteNonQuery();
						text15 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados) VALUES (";
						text15 += "53, 'Plazo Fecha', '', 0, 0, 0, 0, 0, 0, 11, 0, 0, '', 0)";
						oleDbCommand63.CommandText = text15;
						oleDbCommand63.ExecuteNonQuery();
						text15 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados) VALUES (";
						text15 += "54, 'Fecha Entrega', '', 0, 0, 0, 0, 0, 0, 11, 0, 0, '', 0)";
						oleDbCommand63.CommandText = text15;
						oleDbCommand63.ExecuteNonQuery();
						text15 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados) VALUES (";
						text15 += "55, 'Usuario', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, '', 0)";
						oleDbCommand63.CommandText = text15;
						oleDbCommand63.ExecuteNonQuery();
						int num14 = 1;
						int num15;
						int num16;
						do
						{
							text15 = "UPDATE elementosinfL SET numero= " + Conversions.ToString(num14 + 89) + " WHERE seccion= 'R' AND nombre= 'texto" + Conversions.ToString(num14) + "'";
							oleDbCommand63.CommandText = text15;
							oleDbCommand63.ExecuteNonQuery();
							num14++;
							num15 = num14;
							num16 = 7;
						}
						while (num15 <= num16);
						int num17 = 6;
						int num18;
						do
						{
							text15 = "UPDATE elementosinfL SET elemento= " + Conversions.ToString(num17 + 57) + ", numero= " + Conversions.ToString(num17 + 91) + ", nombre= 'texto" + Conversions.ToString(num17 + 2) + "', tipo= 'T', formato= 'cursiva   verdana   1000' WHERE seccion= 'R' AND nombre= 'detalle" + Conversions.ToString(num17) + "'";
							oleDbCommand63.CommandText = text15;
							oleDbCommand63.ExecuteNonQuery();
							num17++;
							num18 = num17;
							num16 = 8;
						}
						while (num18 <= num16);
						int num19 = 1;
						int num20;
						do
						{
							text15 = "UPDATE elementosinfL SET elemento= " + Conversions.ToString(num19 + 65) + " WHERE seccion= 'R' AND nombre= 'detalle" + Conversions.ToString(num19) + "'";
							oleDbCommand63.CommandText = text15;
							oleDbCommand63.ExecuteNonQuery();
							num19++;
							num20 = num19;
							num16 = 5;
						}
						while (num20 <= num16);
						text15 = "UPDATE elementosinfL SET numero= 0, nombre= 'imagen1', tipo= 'I', habilitado= 0, formato= 50 WHERE seccion= 'R' AND elemento= 41";
						oleDbCommand63.CommandText = text15;
						oleDbCommand63.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex79)
			{
				ProjectData.SetProjectError(ex79);
				Exception ex80 = ex79;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection64 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand64 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'R' AND elemento= 71", oleDbConnection64);
				using (oleDbConnection64)
				{
					oleDbConnection64.Open();
					OleDbDataReader oleDbDataReader22 = oleDbCommand64.ExecuteReader();
					if (!oleDbDataReader22.HasRows)
					{
						OleDbConnection oleDbConnection65 = new OleDbConnection(servidorlab);
						string text16 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text16 += "0, 71, 71, 'linea1', 1, 21, 'R', 'L', 0, '0800.5', 0, 0, '', '')";
						oleDbConnection65.Open();
						OleDbCommand oleDbCommand65 = new OleDbCommand(text16, oleDbConnection65);
						oleDbCommand65.ExecuteNonQuery();
						text16 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text16 += "0, 72, 72, 'linea2', 1, 21, 'R', 'L', 0, '0800.5', 0, 0, '', '')";
						oleDbCommand65.CommandText = text16;
						oleDbCommand65.ExecuteNonQuery();
						text16 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text16 += "0, 73, 73, 'linea3', 1, 21, 'R', 'L', 0, '0800.5', 0, 0, '', '')";
						oleDbCommand65.CommandText = text16;
						oleDbCommand65.ExecuteNonQuery();
						text16 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text16 += "0, 74, 74, 'linea4', 1, 21, 'R', 'L', 0, '0800.5', 0, 0, '', '')";
						oleDbCommand65.CommandText = text16;
						oleDbCommand65.ExecuteNonQuery();
						text16 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
						text16 += "0, 75, 75, 'linea5', 1, 21, 'R', 'L', 0, '0800.5', 0, 0, '', '')";
						oleDbCommand65.CommandText = text16;
						oleDbCommand65.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex81)
			{
				ProjectData.SetProjectError(ex81);
				Exception ex82 = ex81;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection66 = new OleDbConnection(servidorlab);
				string cmdText32 = "ALTER TABLE examenesdetL ALTER COLUMN num2 NvarChar(100)";
				oleDbConnection66.Open();
				OleDbCommand oleDbCommand66 = new OleDbCommand(cmdText32, oleDbConnection66);
				oleDbCommand66.ExecuteNonQuery();
				cmdText32 = "ALTER TABLE examenesdetL ALTER COLUMN texto1 NVarChar(100)";
				oleDbCommand66.CommandText = cmdText32;
				oleDbCommand66.ExecuteNonQuery();
				cmdText32 = "ALTER TABLE examenestmpL ALTER COLUMN num2 NvarChar(100)";
				oleDbCommand66.CommandText = cmdText32;
				oleDbCommand66.ExecuteNonQuery();
				cmdText32 = "ALTER TABLE examenestmpL ALTER COLUMN texto1 NVarChar(100)";
				oleDbCommand66.CommandText = cmdText32;
				oleDbCommand66.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex83)
			{
				ProjectData.SetProjectError(ex83);
				Exception ex84 = ex83;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection67 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand67 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 47", oleDbConnection67);
				using (oleDbConnection67)
				{
					oleDbConnection67.Open();
					OleDbDataReader oleDbDataReader23 = oleDbCommand67.ExecuteReader();
					if (!oleDbDataReader23.HasRows)
					{
						OleDbConnection oleDbConnection68 = new OleDbConnection(servidorlab);
						string text17 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados, resultados, ingreso, plural) VALUES (";
						text17 += "47, 'Fecha Publicación', '', 0, 1, 0, 1, 0, 0, 0, 0, 0, '', 0, 0, '')";
						oleDbConnection68.Open();
						OleDbCommand oleDbCommand68 = new OleDbCommand(text17, oleDbConnection68);
						oleDbCommand68.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex85)
			{
				ProjectData.SetProjectError(ex85);
				Exception ex86 = ex85;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection69 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand69 = new OleDbCommand("SELECT * FROM elementosinfL WHERE elemento= 16 AND seccion= 'H' AND tipo= 'L'", oleDbConnection69);
				using (oleDbConnection69)
				{
					oleDbConnection69.Open();
					OleDbDataReader oleDbDataReader24 = oleDbCommand69.ExecuteReader();
					if (!oleDbDataReader24.HasRows)
					{
						OleDbConnection oleDbConnection70 = new OleDbConnection(servidorlab);
						string cmdText33 = "UPDATE elementosinfL SET nombre= 'linea1', tipo= 'L', numero= 48, habilitado= 0 WHERE elemento= 16 AND seccion= 'H'";
						oleDbConnection70.Open();
						OleDbCommand oleDbCommand70 = new OleDbCommand(cmdText33, oleDbConnection70);
						oleDbCommand70.ExecuteNonQuery();
						cmdText33 = "UPDATE elementosinfL SET nombre= 'linea2', tipo= 'L', numero= 49, habilitado= 0 WHERE elemento= 17 AND seccion= 'H'";
						oleDbCommand70.CommandText = cmdText33;
						oleDbCommand70.ExecuteNonQuery();
						cmdText33 = "UPDATE elementosinfL SET nombre= 'linea1', tipo= 'L', numero= 48, habilitado= 0 WHERE elemento= 36 AND seccion= 'H'";
						oleDbCommand70.CommandText = cmdText33;
						oleDbCommand70.ExecuteNonQuery();
						cmdText33 = "UPDATE elementosinfL SET nombre= 'linea2', tipo= 'L', numero= 49, habilitado= 0 WHERE elemento= 37 AND seccion= 'H'";
						oleDbCommand70.CommandText = cmdText33;
						oleDbCommand70.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex87)
			{
				ProjectData.SetProjectError(ex87);
				Exception ex88 = ex87;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection71 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand71 = new OleDbCommand("SELECT * FROM elementosinfL WHERE elemento= 36 AND seccion= 'L' AND tipo= 'L'", oleDbConnection71);
				using (oleDbConnection71)
				{
					oleDbConnection71.Open();
					OleDbDataReader oleDbDataReader25 = oleDbCommand71.ExecuteReader();
					if (!oleDbDataReader25.HasRows)
					{
						OleDbConnection oleDbConnection72 = new OleDbConnection(servidorlab);
						string cmdText34 = "UPDATE elementosinfL SET nombre= 'linea1', tipo= 'L', habilitado= 0 WHERE elemento= 36 AND seccion= 'L'";
						oleDbConnection72.Open();
						OleDbCommand oleDbCommand72 = new OleDbCommand(cmdText34, oleDbConnection72);
						oleDbCommand72.ExecuteNonQuery();
						cmdText34 = "UPDATE elementosinfL SET nombre= 'linea2', tipo= 'L', habilitado= 0 WHERE elemento= 37 AND seccion= 'L'";
						oleDbCommand72.CommandText = cmdText34;
						oleDbCommand72.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex89)
			{
				ProjectData.SetProjectError(ex89);
				Exception ex90 = ex89;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection73 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand73 = new OleDbCommand("SELECT * FROM elementosinfL WHERE elemento= 36 AND seccion= 'P' AND tipo= 'I'", oleDbConnection73);
				using (oleDbConnection73)
				{
					oleDbConnection73.Open();
					OleDbDataReader oleDbDataReader26 = oleDbCommand73.ExecuteReader();
					if (!oleDbDataReader26.HasRows)
					{
						OleDbConnection oleDbConnection74 = new OleDbConnection(servidorlab);
						string cmdText35 = "UPDATE elementosinfL SET nombre= 'direccion', tipo= 'I', formato= '50', habilitado= 0 WHERE elemento= 36 AND seccion= 'P'";
						oleDbConnection74.Open();
						OleDbCommand oleDbCommand74 = new OleDbCommand(cmdText35, oleDbConnection74);
						oleDbCommand74.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex91)
			{
				ProjectData.SetProjectError(ex91);
				Exception ex92 = ex91;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection75 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand75 = new OleDbCommand("SELECT * FROM elementosinfL WHERE elemento= 9 AND seccion= 'I' AND tipo= 'I'", oleDbConnection75);
				using (oleDbConnection75)
				{
					oleDbConnection75.Open();
					OleDbDataReader oleDbDataReader27 = oleDbCommand75.ExecuteReader();
					if (!oleDbDataReader27.HasRows)
					{
						OleDbConnection oleDbConnection76 = new OleDbConnection(servidorlab);
						string cmdText36 = "UPDATE elementosinfL SET nombre= 'direccion', tipo= 'I', formato= '50', habilitado= 0 WHERE elemento= 9 AND seccion= 'I'";
						oleDbConnection76.Open();
						OleDbCommand oleDbCommand76 = new OleDbCommand(cmdText36, oleDbConnection76);
						oleDbCommand76.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex93)
			{
				ProjectData.SetProjectError(ex93);
				Exception ex94 = ex93;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection77 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand77 = new OleDbCommand("SELECT * FROM elementosinfL WHERE elemento= 40 AND seccion= 'P' AND tipo= 'F'", oleDbConnection77);
				using (oleDbConnection77)
				{
					oleDbConnection77.Open();
					OleDbDataReader oleDbDataReader28 = oleDbCommand77.ExecuteReader();
					if (!oleDbDataReader28.HasRows)
					{
						OleDbConnection oleDbConnection78 = new OleDbConnection(servidorlab);
						string cmdText37 = "UPDATE elementosinfL SET tipo= 'F', habilitado= 0 WHERE elemento= 40 AND seccion= 'P'";
						oleDbConnection78.Open();
						OleDbCommand oleDbCommand78 = new OleDbCommand(cmdText37, oleDbConnection78);
						oleDbCommand78.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex95)
			{
				ProjectData.SetProjectError(ex95);
				Exception ex96 = ex95;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection79 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand79 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 56", oleDbConnection79);
				using (oleDbConnection79)
				{
					oleDbConnection79.Open();
					OleDbDataReader oleDbDataReader29 = oleDbCommand79.ExecuteReader();
					if (!oleDbDataReader29.HasRows)
					{
						OleDbConnection oleDbConnection80 = new OleDbConnection(servidorlab);
						string text18 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados) VALUES (";
						text18 += "56, 'Acceso', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, '')";
						oleDbConnection80.Open();
						OleDbCommand oleDbCommand80 = new OleDbCommand(text18, oleDbConnection80);
						oleDbCommand80.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex97)
			{
				ProjectData.SetProjectError(ex97);
				Exception ex98 = ex97;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection81 = new OleDbConnection(servidorlab);
				string cmdText38 = "ALTER TABLE parametrosgloL ALTER COLUMN bdweb NVarChar(100), bdweb2 NVarChar(100), ftpweb NVarChar(100), ftpweb2 NVarChar(100)";
				oleDbConnection81.Open();
				OleDbCommand oleDbCommand81 = new OleDbCommand(cmdText38, oleDbConnection81);
				oleDbCommand81.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex99)
			{
				ProjectData.SetProjectError(ex99);
				Exception ex100 = ex99;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection82 = new OleDbConnection(servidorlab);
				string cmdText39 = "ALTER TABLE elementosdetL ALTER COLUMN nombre NvarChar(100)";
				oleDbConnection82.Open();
				OleDbCommand oleDbCommand82 = new OleDbCommand(cmdText39, oleDbConnection82);
				oleDbCommand82.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex101)
			{
				ProjectData.SetProjectError(ex101);
				Exception ex102 = ex101;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection83 = new OleDbConnection(servidorlab);
				string cmdText40 = "ALTER TABLE instanciaslogL DROP COLUMN equipo, ente, estacion, orden";
				oleDbConnection83.Open();
				OleDbCommand oleDbCommand83 = new OleDbCommand(cmdText40, oleDbConnection83);
				oleDbCommand83.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex103)
			{
				ProjectData.SetProjectError(ex103);
				Exception ex104 = ex103;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection84 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand84 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'R' AND conjunto= 1", oleDbConnection84);
				using (oleDbConnection84)
				{
					oleDbConnection84.Open();
					OleDbDataReader oleDbDataReader30 = oleDbCommand84.ExecuteReader();
					if (!oleDbDataReader30.HasRows)
					{
						int num21 = 0;
						OleDbConnection oleDbConnection85 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand85 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'R' ORDER BY elemento", oleDbConnection85);
						string[] array = default;
						using (oleDbConnection85)
						{
							oleDbConnection85.Open();
							OleDbDataReader oleDbDataReader31 = oleDbCommand85.ExecuteReader();
							if (oleDbDataReader31.HasRows)
							{
								while (oleDbDataReader31.Read())
								{
									array = (string[])Utils.CopyArray(array, new string[num21 + 1]);
									array[num21] = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion, lineas) VALUES (";
									string[] array2 = array;
									int num22 = num21;
									array2[num22] = array[num22] + "1, " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["elemento"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["numero"])) + ", '" + oleDbDataReader31["nombre"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["posiciony"])) + ", 'R', '" + oleDbDataReader31["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["habilitado"])) + ", '" + oleDbDataReader31["formato"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["ajustey"])) + ", '" + oleDbDataReader31["contenido"].ToString() + "', '" + oleDbDataReader31["ubicacion"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader31["lineas"])) + ")";
									num21++;
								}
							}
						}
						if (num21 > 0)
						{
							OleDbConnection oleDbConnection86 = new OleDbConnection(servidorlab);
							oleDbConnection86.Open();
							int num23 = num21 - 1;
							int num24 = 0;
							while (true)
							{
								int num25 = num24;
								int num16 = num23;
								if (num25 > num16)
								{
									break;
								}
								OleDbCommand oleDbCommand86 = new OleDbCommand(array[num24], oleDbConnection86);
								oleDbCommand86.ExecuteNonQuery();
								num24++;
							}
							oleDbConnection86.Close();
						}
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex105)
			{
				ProjectData.SetProjectError(ex105);
				Exception ex106 = ex105;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection87 = new OleDbConnection(servidorlab);
				string cmdText41 = "ALTER TABLE parametrosgloL ALTER COLUMN recibo1 NvarChar(15)";
				oleDbConnection87.Open();
				OleDbCommand oleDbCommand87 = new OleDbCommand(cmdText41, oleDbConnection87);
				oleDbCommand87.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex107)
			{
				ProjectData.SetProjectError(ex107);
				Exception ex108 = ex107;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection88 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand88 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 57", oleDbConnection88);
				using (oleDbConnection88)
				{
					oleDbConnection88.Open();
					OleDbDataReader oleDbDataReader32 = oleDbCommand88.ExecuteReader();
					if (!oleDbDataReader32.HasRows)
					{
						OleDbConnection oleDbConnection89 = new OleDbConnection(servidorlab);
						string text19 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, resultados, ingresos, ingreso) VALUES (";
						text19 += "57, 'Citación', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, 0, 0, 0)";
						oleDbConnection89.Open();
						OleDbCommand oleDbCommand89 = new OleDbCommand(text19, oleDbConnection89);
						oleDbCommand89.ExecuteNonQuery();
						text19 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, resultados, ingresos, ingreso) VALUES (";
						text19 += "58, 'Fecha Citación', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, 0, 0, 0)";
						oleDbCommand89.CommandText = text19;
						oleDbCommand89.ExecuteNonQuery();
						text19 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, resultados, ingresos, ingreso) VALUES (";
						text19 += "59, 'Fecha Presentación', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, 0, 0, 0)";
						oleDbCommand89.CommandText = text19;
						oleDbCommand89.ExecuteNonQuery();
						text19 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, resultados, ingresos, ingreso) VALUES (";
						text19 += "60, 'Indicaciones', '', 0, 0, 0, 0, 0, 0, 12, 0, 0, 0, 0, 0)";
						oleDbCommand89.CommandText = text19;
						oleDbCommand89.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex109)
			{
				ProjectData.SetProjectError(ex109);
				Exception ex110 = ex109;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection90 = new OleDbConnection(servidorlab);
				string cmdText42 = "ALTER TABLE examenesdefL ALTER COLUMN indicaciones NvarChar(100)";
				oleDbConnection90.Open();
				OleDbCommand oleDbCommand90 = new OleDbCommand(cmdText42, oleDbConnection90);
				oleDbCommand90.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex111)
			{
				ProjectData.SetProjectError(ex111);
				Exception ex112 = ex111;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection91 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand91 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 61", oleDbConnection91);
				using (oleDbConnection91)
				{
					oleDbConnection91.Open();
					OleDbDataReader oleDbDataReader33 = oleDbCommand91.ExecuteReader();
					if (!oleDbDataReader33.HasRows)
					{
						OleDbConnection oleDbConnection92 = new OleDbConnection(servidorlab);
						string text20 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, resultados, ingresos, ingreso) VALUES (";
						text20 += "61, 'Cuenta', '', 0, 0, 0, 1, 0, 0, 10, 0, 0, 0, 0, 0)";
						oleDbConnection92.Open();
						OleDbCommand oleDbCommand92 = new OleDbCommand(text20, oleDbConnection92);
						oleDbCommand92.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex113)
			{
				ProjectData.SetProjectError(ex113);
				Exception ex114 = ex113;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection93 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand93 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= 61 AND columna> 0", oleDbConnection93);
				using (oleDbConnection93)
				{
					oleDbConnection93.Open();
					OleDbDataReader oleDbDataReader34 = oleDbCommand93.ExecuteReader();
					if (!oleDbDataReader34.HasRows)
					{
						OleDbConnection oleDbConnection94 = new OleDbConnection(servidorlab);
						string cmdText43 = "UPDATE elementosdefL SET columna= 25 WHERE numero= 61";
						oleDbConnection94.Open();
						OleDbCommand oleDbCommand94 = new OleDbCommand(cmdText43, oleDbConnection94);
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "UPDATE elementosdefL SET columna= 24 WHERE numero= 28";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "UPDATE elementosdefL SET columna= 23 WHERE numero= 34";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "UPDATE elementosdefL SET columna= 22 WHERE numero= 37";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "INSERT INTO elementosestL (conjunto, numero, columna, estadistica, ancho, contenido) VALUES (1, 34, 23, 0, 10, '')";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "INSERT INTO elementosestL (conjunto, numero, columna, estadistica, ancho, contenido) VALUES (1, 28, 24, 0, 10, '')";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						cmdText43 = "INSERT INTO elementosestL (conjunto, numero, columna, estadistica, ancho, contenido) VALUES (1, 61, 25, 0, 10, '')";
						oleDbCommand94.CommandText = cmdText43;
						oleDbCommand94.ExecuteNonQuery();
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			catch (Exception ex115)
			{
				ProjectData.SetProjectError(ex115);
				Exception ex116 = ex115;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection95 = new OleDbConnection(servidorlab);
				string cmdText44 = "ALTER TABLE parametrosgloL ALTER COLUMN listado1 NvarChar(75)";
				oleDbConnection95.Open();
				OleDbCommand oleDbCommand95 = new OleDbCommand(cmdText44, oleDbConnection95);
				oleDbCommand95.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex117)
			{
				ProjectData.SetProjectError(ex117);
				Exception ex118 = ex117;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection96 = new OleDbConnection(servidorlab);
				string cmdText45 = "ALTER TABLE etiquetasL ALTER COLUMN n BigInt";
				oleDbConnection96.Open();
				OleDbCommand oleDbCommand96 = new OleDbCommand(cmdText45, oleDbConnection96);
				oleDbCommand96.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex119)
			{
				ProjectData.SetProjectError(ex119);
				Exception ex120 = ex119;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection97 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand97 = new OleDbCommand("SELECT conjunto FROM elementosinfL WHERE seccion= 'E' AND elemento= 25 GROUP BY conjunto", oleDbConnection97);
				using (oleDbConnection97)
				{
					oleDbConnection97.Open();
					OleDbDataReader oleDbDataReader35 = oleDbCommand97.ExecuteReader();
					if (oleDbDataReader35.HasRows)
					{
						while (oleDbDataReader35.Read())
						{
							int num26 = Conversions.ToInteger(oleDbDataReader35["conjunto"]);
							OleDbConnection oleDbConnection98 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand98 = new OleDbCommand("SELECT * FROM elementosinfL WHERE conjunto= " + Conversions.ToString(num26) + " AND seccion= 'E' AND elemento= 28", oleDbConnection98);
							using (oleDbConnection98)
							{
								oleDbConnection98.Open();
								OleDbDataReader oleDbDataReader36 = oleDbCommand98.ExecuteReader();
								if (!oleDbDataReader36.HasRows)
								{
									OleDbConnection oleDbConnection99 = new OleDbConnection(servidorlab);
									string text21 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
									text21 = text21 + num26 + ", 28, 0, 'marco1', 5, 1, 'E', 'L', 0, '', 0, 0, '', '')";
									oleDbConnection99.Open();
									OleDbCommand oleDbCommand99 = new OleDbCommand(text21, oleDbConnection99);
									oleDbCommand99.ExecuteNonQuery();
									text21 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
									text21 = text21 + num26 + ", 29, 0, 'marco2', 5, 1, 'E', 'L', 0, '', 0, 0, '', '')";
									oleDbCommand99.CommandText = text21;
									oleDbCommand99.ExecuteNonQuery();
									num++;
								}
								else
								{
									num2++;
								}
							}
						}
					}
				}
			}
			catch (Exception ex121)
			{
				ProjectData.SetProjectError(ex121);
				Exception ex122 = ex121;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection100 = new OleDbConnection(servidorlab);
				string cmdText46 = "ALTER TABLE correlativosL ALTER COLUMN tipo NVarChar(3)";
				oleDbConnection100.Open();
				OleDbCommand oleDbCommand100 = new OleDbCommand(cmdText46, oleDbConnection100);
				oleDbCommand100.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex123)
			{
				ProjectData.SetProjectError(ex123);
				Exception ex124 = ex123;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection101 = new OleDbConnection(servidorlab);
				string cmdText47 = "ALTER TABLE elementosinfL ALTER COLUMN formato NVarChar(100)";
				oleDbConnection101.Open();
				OleDbCommand oleDbCommand101 = new OleDbCommand(cmdText47, oleDbConnection101);
				oleDbCommand101.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex125)
			{
				ProjectData.SetProjectError(ex125);
				Exception ex126 = ex125;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection102 = new OleDbConnection(servidorlab);
				string cmdText48 = "ALTER TABLE parametroslocL ALTER COLUMN interaccion NVarChar(32)";
				oleDbConnection102.Open();
				OleDbCommand oleDbCommand102 = new OleDbCommand(cmdText48, oleDbConnection102);
				oleDbCommand102.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex127)
			{
				ProjectData.SetProjectError(ex127);
				Exception ex128 = ex127;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection103 = new OleDbConnection(servidorlab);
				string cmdText49 = "ALTER TABLE parametrosgloL ALTER COLUMN confirmado NVarChar(50)";
				oleDbConnection103.Open();
				OleDbCommand oleDbCommand103 = new OleDbCommand(cmdText49, oleDbConnection103);
				oleDbCommand103.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex129)
			{
				ProjectData.SetProjectError(ex129);
				Exception ex130 = ex129;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection104 = new OleDbConnection(servidorlab);
				string cmdText50 = "ALTER TABLE relacionesL ALTER COLUMN valor1 NVarChar(15)";
				oleDbConnection104.Open();
				OleDbCommand oleDbCommand104 = new OleDbCommand(cmdText50, oleDbConnection104);
				oleDbCommand104.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex131)
			{
				ProjectData.SetProjectError(ex131);
				Exception ex132 = ex131;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection105 = new OleDbConnection(servidorlab);
				string cmdText51 = "ALTER TABLE relacionesL ALTER COLUMN valor2 NVarChar(15)";
				oleDbConnection105.Open();
				OleDbCommand oleDbCommand105 = new OleDbCommand(cmdText51, oleDbConnection105);
				oleDbCommand105.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex133)
			{
				ProjectData.SetProjectError(ex133);
				Exception ex134 = ex133;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection106 = new OleDbConnection(servidorlab);
				string cmdText52 = "ALTER TABLE relacionesL ALTER COLUMN valor3 NVarChar(15)";
				oleDbConnection106.Open();
				OleDbCommand oleDbCommand106 = new OleDbCommand(cmdText52, oleDbConnection106);
				oleDbCommand106.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex135)
			{
				ProjectData.SetProjectError(ex135);
				Exception ex136 = ex135;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection107 = new OleDbConnection(servidorlab);
				string cmdText53 = "ALTER TABLE examenesdetL ALTER COLUMN texto5 NVarChar(50)";
				oleDbConnection107.Open();
				OleDbCommand oleDbCommand107 = new OleDbCommand(cmdText53, oleDbConnection107);
				oleDbCommand107.ExecuteNonQuery();
				cmdText53 = "ALTER TABLE examenestmpL ALTER COLUMN texto5 NVarChar(50)";
				oleDbCommand107.CommandText = cmdText53;
				oleDbCommand107.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex137)
			{
				ProjectData.SetProjectError(ex137);
				Exception ex138 = ex137;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection108 = new OleDbConnection(servidorlab);
				string cmdText54 = "ALTER TABLE ordenesdelL DROP COLUMN feliminacion";
				oleDbConnection108.Open();
				OleDbCommand oleDbCommand108 = new OleDbCommand(cmdText54, oleDbConnection108);
				oleDbCommand108.ExecuteNonQuery();
				cmdText54 = "ALTER TABLE peticionesdelL DROP COLUMN feliminacion";
				oleDbCommand108.CommandText = cmdText54;
				oleDbCommand108.ExecuteNonQuery();
				cmdText54 = "ALTER TABLE logsdelL DROP COLUMN feliminacion";
				oleDbCommand108.CommandText = cmdText54;
				oleDbCommand108.ExecuteNonQuery();
				cmdText54 = "ALTER TABLE ordenesdelL ADD eliminacion NVarChar(25)";
				oleDbCommand108.CommandText = cmdText54;
				oleDbCommand108.ExecuteNonQuery();
				cmdText54 = "ALTER TABLE peticionesdelL ADD eliminacion NVarChar(25)";
				oleDbCommand108.CommandText = cmdText54;
				oleDbCommand108.ExecuteNonQuery();
				cmdText54 = "ALTER TABLE logsdelL ADD eliminacion NVarChar(25)";
				oleDbCommand108.CommandText = cmdText54;
				oleDbCommand108.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex139)
			{
				ProjectData.SetProjectError(ex139);
				Exception ex140 = ex139;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection109 = new OleDbConnection(servidorlab);
				string cmdText55 = "ALTER TABLE elementosinfL ALTER COLUMN formato NVarChar(100)";
				oleDbConnection109.Open();
				OleDbCommand oleDbCommand109 = new OleDbCommand(cmdText55, oleDbConnection109);
				oleDbCommand109.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex141)
			{
				ProjectData.SetProjectError(ex141);
				Exception ex142 = ex141;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection110 = new OleDbConnection(servidorlab);
				string cmdText56 = "ALTER TABLE elementosinfL ALTER COLUMN tipo NVarChar(25)";
				oleDbConnection110.Open();
				OleDbCommand oleDbCommand110 = new OleDbCommand(cmdText56, oleDbConnection110);
				oleDbCommand110.ExecuteNonQuery();
				num3++;
			}
			catch (Exception ex143)
			{
				ProjectData.SetProjectError(ex143);
				Exception ex144 = ex143;
				num2++;
				ProjectData.ClearProjectError();
			}
			if (msg)
			{
				MessageBox.Show("Parte 2:\ractualizaciones nuevas efectuadas= " + num + "\ractualizaciones ya efectuadas= " + num2 + "\rreactualizaciones= " + num3, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void ActualizarP3(bool msg)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num3 = 12;
		checked
		{
			int num7;
			int num6;
			do
			{
				int num4 = 1;
				int num5;
				do
				{
					try
					{
						string cmdText = "ALTER TABLE ordenesL20" + num3 + num4.ToString("00") + " ADD indiceweb2 Int";
						OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbCommand.ExecuteNonQuery();
						cmdText = "UPDATE ordenesL20" + num3 + num4.ToString("00") + " SET indiceweb2= 0";
						oleDbCommand.CommandText = cmdText;
						oleDbCommand.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						num2++;
						ProjectData.ClearProjectError();
					}
					num4++;
					num5 = num4;
					num6 = 12;
				}
				while (num5 <= num6);
				num3++;
				num7 = num3;
				num6 = 20;
			}
			while (num7 <= num6);
			oleDbConnection.Close();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			int num8 = 12;
			int num11;
			do
			{
				int num9 = 1;
				int num10;
				do
				{
					try
					{
						string cmdText2 = "ALTER TABLE ordenesL20" + num8 + num9.ToString("00") + " ADD orden BigInt";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbCommand2.ExecuteNonQuery();
						cmdText2 = "UPDATE ordenesL20" + num8 + num9.ToString("00") + " SET orden= 0";
						oleDbCommand2.CommandText = cmdText2;
						oleDbCommand2.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						num2++;
						ProjectData.ClearProjectError();
					}
					num9++;
					num10 = num9;
					num6 = 12;
				}
				while (num10 <= num6);
				num8++;
				num11 = num8;
				num6 = 20;
			}
			while (num11 <= num6);
			oleDbConnection2.Close();
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num12 = 12;
			int num15;
			do
			{
				int num13 = 1;
				int num14;
				do
				{
					try
					{
						string cmdText3 = "ALTER TABLE ordenesL20" + num12 + num13.ToString("00") + " ADD lista SmallInt Default 0";
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbCommand3.ExecuteNonQuery();
						cmdText3 = "UPDATE ordenesL20" + num12 + num13.ToString("00") + " SET lista= 0";
						oleDbCommand3.CommandText = cmdText3;
						oleDbCommand3.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						num2++;
						ProjectData.ClearProjectError();
					}
					num13++;
					num14 = num13;
					num6 = 12;
				}
				while (num14 <= num6);
				num12++;
				num15 = num12;
				num6 = 20;
			}
			while (num15 <= num6);
			oleDbConnection3.Close();
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			oleDbConnection4.Open();
			int num16 = 12;
			int num19;
			do
			{
				int num17 = 1;
				int num18;
				do
				{
					try
					{
						string cmdText4 = "ALTER TABLE ordenesL20" + num16 + num17.ToString("00") + " DROP COLUMN feliminacion";
						OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
						oleDbCommand4.ExecuteNonQuery();
						cmdText4 = "ALTER TABLE peticionesL20" + num16 + num17.ToString("00") + " DROP COLUMN feliminacion";
						oleDbCommand4.CommandText = cmdText4;
						oleDbCommand4.ExecuteNonQuery();
						cmdText4 = "ALTER TABLE logsL20" + num16 + num17.ToString("00") + " DROP COLUMN feliminacion";
						oleDbCommand4.CommandText = cmdText4;
						oleDbCommand4.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						num2++;
						ProjectData.ClearProjectError();
					}
					num17++;
					num18 = num17;
					num6 = 12;
				}
				while (num18 <= num6);
				num16++;
				num19 = num16;
				num6 = 20;
			}
			while (num19 <= num6);
			oleDbConnection4.Close();
			OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
			oleDbConnection5.Open();
			int num20 = 12;
			int num23;
			do
			{
				int num21 = 1;
				int num22;
				do
				{
					try
					{
						string cmdText5 = "ALTER TABLE ordenesL20" + num20 + num21.ToString("00") + " ADD eliminacion NVarChar(25) Default ''";
						OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "UPDATE ordenesL20" + num20 + num21.ToString("00") + " SET eliminacion= ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "ALTER TABLE peticionesL20" + num20 + num21.ToString("00") + " ADD eliminacion NVarChar(25) Default ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "UPDATE peticionesL20" + num20 + num21.ToString("00") + " SET eliminacion= ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "ALTER TABLE logsL20" + num20 + num21.ToString("00") + " ADD eliminacion NVarChar(25) Default ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "UPDATE logsL20" + num20 + num21.ToString("00") + " SET eliminacion= ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						num2++;
						ProjectData.ClearProjectError();
					}
					num21++;
					num22 = num21;
					num6 = 12;
				}
				while (num22 <= num6);
				num20++;
				num23 = num20;
				num6 = 20;
			}
			while (num23 <= num6);
			oleDbConnection5.Close();
			OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
			oleDbConnection6.Open();
			int num24 = 12;
			int num27;
			do
			{
				int num25 = 1;
				int num26;
				do
				{
					try
					{
						string cmdText6 = "ALTER TABLE logsL20" + num24 + num25.ToString("00") + " ADD version NVarChar(10) Default ''";
						OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection6);
						oleDbCommand6.ExecuteNonQuery();
						cmdText6 = "UPDATE logsL20" + num24 + num25.ToString("00") + " SET version= ''";
						oleDbCommand6.CommandText = cmdText6;
						oleDbCommand6.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						num2++;
						ProjectData.ClearProjectError();
					}
					num25++;
					num26 = num25;
					num6 = 12;
				}
				while (num26 <= num6);
				num24++;
				num27 = num24;
				num6 = 20;
			}
			while (num27 <= num6);
			oleDbConnection6.Close();
			if (msg)
			{
				MessageBox.Show("Parte 3:\ractualizaciones nuevas efectuadas= " + num + "\ractualizaciones no o ya efectuadas= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void ActualizarP3reciente(bool msg)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num3 = 12;
		checked
		{
			int num7;
			int num6;
			do
			{
				int num4 = 1;
				int num5;
				do
				{
					try
					{
						string cmdText = "ALTER TABLE peticionesL20" + num3 + num4.ToString("00") + " ADD etiquetas NVarChar(50)";
						OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbCommand.ExecuteNonQuery();
						cmdText = "UPDATE peticionesL20" + num3 + num4.ToString("00") + " SET etiquetas= ''";
						oleDbCommand.CommandText = cmdText;
						oleDbCommand.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						num2++;
						ProjectData.ClearProjectError();
					}
					num4++;
					num5 = num4;
					num6 = 12;
				}
				while (num5 <= num6);
				num3++;
				num7 = num3;
				num6 = 17;
			}
			while (num7 <= num6);
			oleDbConnection.Close();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			int num8 = 12;
			int num11;
			do
			{
				int num9 = 1;
				int num10;
				do
				{
					try
					{
						string cmdText2 = "ALTER TABLE logsL20" + num8 + num9.ToString("00") + " ALTER COLUMN detalle NVarChar(500)";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbCommand2.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						num2++;
						ProjectData.ClearProjectError();
					}
					num9++;
					num10 = num9;
					num6 = 12;
				}
				while (num10 <= num6);
				num8++;
				num11 = num8;
				num6 = 17;
			}
			while (num11 <= num6);
			oleDbConnection2.Close();
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			int num12 = 12;
			int num15;
			do
			{
				int num13 = 1;
				int num14;
				do
				{
					try
					{
						string cmdText3 = "ALTER TABLE logsL20" + num12 + num13.ToString("00") + " ADD secuencia Int";
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbCommand3.ExecuteNonQuery();
						cmdText3 = "UPDATE logsL20" + num12 + num13.ToString("00") + " SET secuencia= 1";
						oleDbCommand3.CommandText = cmdText3;
						oleDbCommand3.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						num2++;
						ProjectData.ClearProjectError();
					}
					num13++;
					num14 = num13;
					num6 = 12;
				}
				while (num14 <= num6);
				num12++;
				num15 = num12;
				num6 = 17;
			}
			while (num15 <= num6);
			oleDbConnection3.Close();
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			oleDbConnection4.Open();
			int num16 = 12;
			int num19;
			do
			{
				int num17 = 1;
				int num18;
				do
				{
					try
					{
						string cmdText4 = "ALTER TABLE peticionesL20" + num16 + num17.ToString("00") + " ALTER COLUMN estado NVarChar(15)";
						OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
						oleDbCommand4.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						num2++;
						ProjectData.ClearProjectError();
					}
					num17++;
					num18 = num17;
					num6 = 12;
				}
				while (num18 <= num6);
				num16++;
				num19 = num16;
				num6 = 17;
			}
			while (num19 <= num6);
			oleDbConnection4.Close();
			OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
			oleDbConnection5.Open();
			int num20 = 12;
			int num23;
			do
			{
				int num21 = 1;
				int num22;
				do
				{
					try
					{
						string cmdText5 = "ALTER TABLE peticionesL20" + num20 + num21.ToString("00") + " ADD condicion NVarChar(15)";
						OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
						oleDbCommand5.ExecuteNonQuery();
						cmdText5 = "UPDATE peticionesL20" + num20 + num21.ToString("00") + " SET condicion= ''";
						oleDbCommand5.CommandText = cmdText5;
						oleDbCommand5.ExecuteNonQuery();
						if (TieneRecepcionables())
						{
							cmdText5 = "UPDATE peticionesL20" + num20 + num21.ToString("00") + " SET condicion= estado WHERE (estado= 'Recepcionado' OR estado= 'Intermedio' OR estado= 'Rechazado')";
							oleDbCommand5.CommandText = cmdText5;
							oleDbCommand5.ExecuteNonQuery();
							cmdText5 = "UPDATE peticionesL20" + num20 + num21.ToString("00") + " SET condicion= 'Recepcionado' WHERE estado= 'Digitado' OR estado= 'Recibido' OR estado= 'Validado'";
							oleDbCommand5.CommandText = cmdText5;
							oleDbCommand5.ExecuteNonQuery();
						}
						num++;
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						num2++;
						ProjectData.ClearProjectError();
					}
					num21++;
					num22 = num21;
					num6 = 12;
				}
				while (num22 <= num6);
				num20++;
				num23 = num20;
				num6 = 17;
			}
			while (num23 <= num6);
			oleDbConnection5.Close();
			OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
			oleDbConnection6.Open();
			int num24 = 12;
			int num27;
			do
			{
				int num25 = 1;
				int num26;
				do
				{
					try
					{
						string cmdText6 = "ALTER TABLE ordenesL20" + num24 + num25.ToString("00") + " ADD indiceweb Int";
						OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection6);
						oleDbCommand6.ExecuteNonQuery();
						cmdText6 = "UPDATE ordenesL20" + num24 + num25.ToString("00") + " SET indiceweb= 0";
						oleDbCommand6.CommandText = cmdText6;
						oleDbCommand6.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						num2++;
						ProjectData.ClearProjectError();
					}
					num25++;
					num26 = num25;
					num6 = 12;
				}
				while (num26 <= num6);
				num24++;
				num27 = num24;
				num6 = 17;
			}
			while (num27 <= num6);
			oleDbConnection6.Close();
			string value = Class4.AdeInicio();
			OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
			oleDbConnection7.Open();
			int num28 = Conversions.ToInteger(value);
			int year = DateAndTime.Now.Year;
			int num29 = num28;
			while (true)
			{
				int num30 = num29;
				num6 = year;
				if (num30 > num6)
				{
					break;
				}
				try
				{
					string cmdText7 = "CREATE TABLE ordenesL" + num29 + " (interno BigInt, diario BigInt, mensual BigInt, anual BigInt, unico BigInt, gdiario BigInt, gmensual BigInt, ganual BigInt, gunico BigInt, externo BigInt, manual BigInt, dd SmallInt, mm SmallInt, aa Int, idpaciente BigInt, tabla NVarchar(6), fabsoluta BigInt)";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection7);
					oleDbCommand7.ExecuteNonQuery();
					cmdText7 = "INSERT INTO ordenesL" + num29 + " SELECT * FROM ordenesL WHERE aa= " + Conversions.ToString(num29);
					oleDbCommand7.CommandText = cmdText7;
					oleDbCommand7.ExecuteNonQuery();
					num++;
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					num2++;
					ProjectData.ClearProjectError();
				}
				num29++;
			}
			oleDbConnection7.Close();
			OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
			oleDbConnection8.Open();
			int num31 = Conversions.ToInteger(value);
			int year2 = DateAndTime.Now.Year;
			int num32 = num31;
			while (true)
			{
				int num33 = num32;
				num6 = year2;
				if (num33 > num6)
				{
					break;
				}
				try
				{
					string cmdText8 = "ALTER TABLE ordenesL" + num32 + " ADD semanal BigInt, gsemanal BigInt";
					OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection8);
					oleDbCommand8.ExecuteNonQuery();
					cmdText8 = "UPDATE ordenesL" + num32 + " SET semanal= 0, gsemanal= 0";
					oleDbCommand8.CommandText = cmdText8;
					oleDbCommand8.ExecuteNonQuery();
					num++;
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					num2++;
					ProjectData.ClearProjectError();
				}
				num32++;
			}
			oleDbConnection8.Close();
			OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
			oleDbConnection9.Open();
			int num34 = Conversions.ToInteger(value);
			int year3 = DateAndTime.Now.Year;
			int num35 = num34;
			while (true)
			{
				int num36 = num35;
				num6 = year3;
				if (num36 > num6)
				{
					break;
				}
				try
				{
					string cmdText9 = "ALTER TABLE ordenesL" + num35 + " ADD interno BigInt";
					OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, oleDbConnection9);
					oleDbCommand9.ExecuteNonQuery();
					cmdText9 = "UPDATE ordenesL" + num35 + " SET interno= 0";
					oleDbCommand9.CommandText = cmdText9;
					oleDbCommand9.ExecuteNonQuery();
					num++;
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					num2++;
					ProjectData.ClearProjectError();
				}
				num35++;
			}
			oleDbConnection9.Close();
			OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
			oleDbConnection10.Open();
			int num37 = 12;
			int num40;
			do
			{
				int num38 = 1;
				int num39;
				do
				{
					try
					{
						string cmdText10 = "ALTER TABLE ordenesL20" + num37 + num38.ToString("00") + " ADD elemento16 NVarChar(5)";
						OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection10);
						oleDbCommand10.ExecuteNonQuery();
						cmdText10 = "UPDATE ordenesL20" + num37 + num38.ToString("00") + " SET elemento16= ''";
						oleDbCommand10.CommandText = cmdText10;
						oleDbCommand10.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						num2++;
						ProjectData.ClearProjectError();
					}
					num38++;
					num39 = num38;
					num6 = 12;
				}
				while (num39 <= num6);
				num37++;
				num40 = num37;
				num6 = 17;
			}
			while (num40 <= num6);
			oleDbConnection10.Close();
			OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
			oleDbConnection11.Open();
			int num41 = 12;
			int num44;
			do
			{
				int num42 = 1;
				int num43;
				do
				{
					try
					{
						string cmdText11 = "ALTER TABLE peticionesL20" + num41 + num42.ToString("00") + " ALTER COLUMN etiquetas NVarChar(100)";
						OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText11, oleDbConnection11);
						oleDbCommand11.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						num2++;
						ProjectData.ClearProjectError();
					}
					num42++;
					num43 = num42;
					num6 = 12;
				}
				while (num43 <= num6);
				num41++;
				num44 = num41;
				num6 = 17;
			}
			while (num44 <= num6);
			oleDbConnection11.Close();
			OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
			oleDbConnection12.Open();
			int num45 = 16;
			int num48;
			do
			{
				int num46 = 1;
				int num47;
				do
				{
					try
					{
						string cmdText12 = "CREATE TABLE instanciaslogL20" + num45 + num46.ToString("00") + " (fecha NVarChar(15), linea SmallInt, unico BigInt, instancia SmallInt, agente NVarChar(5), accion NVarChar(25), registro NVarChar(250), secuencia Int)";
						OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText12, oleDbConnection12);
						oleDbCommand12.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						num2++;
						ProjectData.ClearProjectError();
					}
					num46++;
					num47 = num46;
					num6 = 12;
				}
				while (num47 <= num6);
				num45++;
				num48 = num45;
				num6 = 16;
			}
			while (num48 <= num6);
			oleDbConnection12.Close();
			string text = "";
			OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand13 = new OleDbCommand("SELECT orden FROM parametrosgloL", oleDbConnection13);
			using (oleDbConnection13)
			{
				oleDbConnection13.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand13.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					text = oleDbDataReader["orden"].ToString();
				}
			}
			OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
			oleDbConnection14.Open();
			int num49 = 12;
			int num52;
			do
			{
				int num50 = 1;
				int num51;
				do
				{
					try
					{
						string cmdText13 = "ALTER TABLE ordenesL20" + num49 + num50.ToString("00") + " ADD orden BigInt NOT NULL DEFAULT 0";
						OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection14);
						oleDbCommand14.ExecuteNonQuery();
						num++;
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						num2++;
						ProjectData.ClearProjectError();
					}
					num50++;
					num51 = num50;
					num6 = 12;
				}
				while (num51 <= num6);
				num49++;
				num52 = num49;
				num6 = 18;
			}
			while (num52 <= num6);
			OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
			oleDbConnection15.Open();
			int num53 = 17;
			string[] array = default;
			int num60;
			do
			{
				int num54 = 10;
				int num59;
				do
				{
					try
					{
						int num55 = 0;
						OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand15 = new OleDbCommand("SELECT unico FROM ordenesL20" + num53 + num54.ToString("00") + " WHERE orden= 0", oleDbConnection16);
						using (oleDbConnection16)
						{
							oleDbConnection16.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand15.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									OleDbConnection oleDbConnection17 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand16 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + oleDbDataReader2["unico"].ToString(), oleDbConnection17);
									using (oleDbConnection17)
									{
										oleDbConnection17.Open();
										OleDbDataReader oleDbDataReader3 = oleDbCommand16.ExecuteReader();
										if (oleDbDataReader3.HasRows)
										{
											oleDbDataReader3.Read();
											array = (string[])Utils.CopyArray(array, new string[num55 + 1]);
											switch (text)
											{
											case "diario":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["diario"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "gdiario":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["gdiario"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "semanal":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["semanal"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "gsemanal":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["gsemanal"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "mensual":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["mensual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "gmensual":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["gmensual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "anual":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["anual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "ganual":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["ganual"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "unico":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["interno"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											case "gunico":
												array[num55] = "UPDATE ordenesL20" + num53 + num54.ToString("00") + " SET orden= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["gunico"])) + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
												break;
											}
											num55++;
										}
									}
								}
							}
						}
						if (num55 > 0)
						{
							OleDbConnection oleDbConnection18 = new OleDbConnection(servidorlab);
							oleDbConnection18.Open();
							int num56 = num55 - 1;
							int num57 = 0;
							while (true)
							{
								int num58 = num57;
								num6 = num56;
								if (num58 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand17 = new OleDbCommand(array[num57], oleDbConnection18);
								oleDbCommand17.ExecuteNonQuery();
								num57++;
							}
							oleDbConnection18.Close();
						}
						num++;
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						num2++;
						ProjectData.ClearProjectError();
					}
					num54++;
					num59 = num54;
					num6 = 12;
				}
				while (num59 <= num6);
				num53++;
				num60 = num53;
				num6 = 17;
			}
			while (num60 <= num6);
			oleDbConnection15.Close();
			OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
			oleDbConnection19.Open();
			int num61 = 17;
			int num71;
			do
			{
				int num62 = 10;
				int num70;
				do
				{
					try
					{
						int num63 = 0;
						OleDbConnection oleDbConnection20 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand18 = new OleDbCommand("SELECT * FROM peticionesL20" + num61 + num62.ToString("00") + " WHERE alterado>= 1", oleDbConnection20);
						using (oleDbConnection20)
						{
							oleDbConnection20.Open();
							OleDbDataReader oleDbDataReader4 = oleDbCommand18.ExecuteReader();
							if (oleDbDataReader4.HasRows)
							{
								while (oleDbDataReader4.Read())
								{
									int num64 = Conversions.ToInteger(oleDbDataReader4["lineas"]);
									int num65 = 1;
									while (true)
									{
										int num66 = num65;
										num6 = num64;
										if (num66 > num6)
										{
											break;
										}
										if (oleDbDataReader4[num65 + 16].ToString().Contains("<<") | oleDbDataReader4[num65 + 16].ToString().Contains(">>"))
										{
											array = (string[])Utils.CopyArray(array, new string[num63 + 1]);
											array[num63] = "UPDATE peticionesL20" + num61 + num62.ToString("00") + " SET alterado= 3 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["linea"]));
											num63++;
										}
										num65++;
									}
								}
							}
						}
						if (num63 > 0)
						{
							OleDbConnection oleDbConnection21 = new OleDbConnection(servidorlab);
							oleDbConnection21.Open();
							int num67 = num63 - 1;
							int num68 = 0;
							while (true)
							{
								int num69 = num68;
								num6 = num67;
								if (num69 > num6)
								{
									break;
								}
								OleDbCommand oleDbCommand19 = new OleDbCommand(array[num68], oleDbConnection21);
								oleDbCommand19.ExecuteNonQuery();
								num68++;
							}
							oleDbConnection21.Close();
						}
						num++;
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						num2++;
						ProjectData.ClearProjectError();
					}
					num62++;
					num70 = num62;
					num6 = 12;
				}
				while (num70 <= num6);
				num61++;
				num71 = num61;
				num6 = 17;
			}
			while (num71 <= num6);
			oleDbConnection19.Close();
			if (msg)
			{
				MessageBox.Show("Parte 3:\ractualizaciones nuevas efectuadas= " + num + "\ractualizaciones no o ya efectuadas= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void ActualizarP3pasado()
	{
		int num = 0;
		int num2 = 0;
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "ALTER TABLE ordenesL201210 ADD estado NVarChar(10)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "UPDATE ordenesL201210 SET estado= 'Procesado'";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				string cmdText2 = "ALTER TABLE ordenesL201211 ADD estado NVarChar(10)";
				oleDbConnection2.Open();
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbCommand2.ExecuteNonQuery();
				cmdText2 = "UPDATE ordenesL201211 SET estado= 'Procesado'";
				oleDbCommand2.CommandText = cmdText2;
				oleDbCommand2.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				string cmdText3 = "ALTER TABLE ordenesL201210 ADD examenes SmallInt, fecha NVarChar(10)";
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "UPDATE ordenesL201210 SET examenes= 0";
				oleDbCommand3.CommandText = cmdText3;
				oleDbCommand3.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				string cmdText4 = "ALTER TABLE ordenesL201211 ADD examenes SmallInt, fecha NVarChar(10)";
				oleDbConnection4.Open();
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
				oleDbCommand4.ExecuteNonQuery();
				cmdText4 = "UPDATE ordenesL201211 SET examenes= 0";
				oleDbCommand4.CommandText = cmdText4;
				oleDbCommand4.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				string cmdText5 = "UPDATE peticionesL201210 SET muestra= '1' WHERE examen= '07011' OR examen= '07012' OR examen= '02047'";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
				oleDbCommand5.ExecuteNonQuery();
				cmdText5 = "UPDATE peticionesL201211 SET muestra= '1' WHERE examen= '07011' OR examen= '07012' OR examen= '02047'";
				oleDbCommand5.CommandText = cmdText5;
				oleDbCommand5.ExecuteNonQuery();
				num++;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM ordenesL201210", oleDbConnection6);
				using (oleDbConnection6)
				{
					oleDbConnection6.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand6.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num3 = Conversions.ToInteger(oleDbDataReader["unico"]);
							string str = oleDbDataReader["fatencion"].ToString();
							str = Strings.Mid(str, 7, 2) + "." + Strings.Mid(str, 5, 2) + "." + Strings.Mid(str, 1, 4);
							OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
							string cmdText6 = "UPDATE ordenesL201210 SET fecha= '" + str + "' WHERE unico= " + Conversions.ToString(num3);
							oleDbConnection7.Open();
							OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText6, oleDbConnection7);
							oleDbCommand7.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM ordenesL201210", oleDbConnection8);
				using (oleDbConnection8)
				{
					oleDbConnection8.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand8.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							int num4 = 0;
							int num5 = Conversions.ToInteger(oleDbDataReader2["unico"]);
							OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT Count(linea) AS cantidad FROM peticionesL201210 WHERE unico= " + Conversions.ToString(num5) + " AND muestra<> '1' AND estado<> 'Eliminado'", oleDbConnection9);
							using (oleDbConnection9)
							{
								oleDbConnection9.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand9.ExecuteReader();
								if (oleDbDataReader3.HasRows)
								{
									oleDbDataReader3.Read();
									num4 = Conversions.ToInteger(oleDbDataReader3["cantidad"]);
								}
							}
							OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand10 = new OleDbCommand("UPDATE ordenesL201210 SET examenes= " + Conversions.ToString(num4) + " WHERE unico= " + Conversions.ToString(num5), oleDbConnection10);
							oleDbConnection10.Open();
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
							oleDbConnection10.Close();
						}
					}
				}
				num++;
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM ordenesL201211", oleDbConnection11);
				using (oleDbConnection11)
				{
					oleDbConnection11.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand11.ExecuteReader();
					if (oleDbDataReader4.HasRows)
					{
						while (oleDbDataReader4.Read())
						{
							int num6 = Conversions.ToInteger(oleDbDataReader4["unico"]);
							string str2 = oleDbDataReader4["fatencion"].ToString();
							str2 = Strings.Mid(str2, 7, 2) + "." + Strings.Mid(str2, 5, 2) + "." + Strings.Mid(str2, 1, 4);
							OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
							string cmdText7 = "UPDATE ordenesL201211 SET fecha= '" + str2 + "' WHERE unico= " + Conversions.ToString(num6);
							oleDbConnection12.Open();
							OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText7, oleDbConnection12);
							oleDbCommand12.ExecuteNonQuery();
						}
					}
				}
				num++;
			}
			catch (Exception ex15)
			{
				ProjectData.SetProjectError(ex15);
				Exception ex16 = ex15;
				num2++;
				ProjectData.ClearProjectError();
			}
			try
			{
				OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand13 = new OleDbCommand("SELECT * FROM ordenesL201211", oleDbConnection13);
				using (oleDbConnection13)
				{
					oleDbConnection13.Open();
					OleDbDataReader oleDbDataReader5 = oleDbCommand13.ExecuteReader();
					if (oleDbDataReader5.HasRows)
					{
						while (oleDbDataReader5.Read())
						{
							int num7 = 0;
							int num8 = Conversions.ToInteger(oleDbDataReader5["unico"]);
							OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand14 = new OleDbCommand("SELECT Count(linea) AS cantidad FROM peticionesL201211 WHERE unico= " + Conversions.ToString(num8) + " AND muestra<> '1' AND estado<> 'Eliminado'", oleDbConnection14);
							using (oleDbConnection14)
							{
								oleDbConnection14.Open();
								OleDbDataReader oleDbDataReader6 = oleDbCommand14.ExecuteReader();
								if (oleDbDataReader6.HasRows)
								{
									oleDbDataReader6.Read();
									num7 = Conversions.ToInteger(oleDbDataReader6["cantidad"]);
								}
							}
							OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand15 = new OleDbCommand("UPDATE ordenesL201211 SET examenes= " + Conversions.ToString(num7) + " WHERE unico= " + Conversions.ToString(num8), oleDbConnection15);
							oleDbConnection15.Open();
							object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand15.ExecuteScalar());
							oleDbConnection15.Close();
						}
					}
				}
				num++;
			}
			catch (Exception ex17)
			{
				ProjectData.SetProjectError(ex17);
				Exception ex18 = ex17;
				num2++;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void ActualizarP4(bool msg)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 15;
		checked
		{
			int num9;
			int num7;
			do
			{
				int num4 = 4;
				int num8;
				do
				{
					try
					{
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL20" + num3 + num4.ToString("00"), oleDbConnection);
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
									string sDest = oleDbDataReader["detalle"].ToString();
									string text = sDest;
									int length = sDest.Length;
									int num5 = 1;
									while (true)
									{
										int num6 = num5;
										num7 = length;
										if (num6 > num7)
										{
											break;
										}
										if (Operators.CompareString(Strings.Mid(sDest, num5, 1), ";", TextCompare: false) == 0)
										{
											StringType.MidStmtStr(ref sDest, num5, 1, ",");
										}
										num5++;
									}
									if (Operators.CompareString(sDest, text, TextCompare: false) != 0)
									{
										OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE logsL20" + num3 + num4.ToString("00") + " SET detalle= '" + sDest + "' WHERE detalle= '" + text + "'", oleDbConnection2);
										object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
										num++;
									}
								}
								oleDbConnection2.Close();
							}
						}
						num++;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Interaction.MsgBox(ex2.Message);
						num2++;
						ProjectData.ClearProjectError();
					}
					num4++;
					num8 = num4;
					num7 = 5;
				}
				while (num8 <= num7);
				num3++;
				num9 = num3;
				num7 = 15;
			}
			while (num9 <= num7);
			if (msg)
			{
				MessageBox.Show("Parte 4:\ractualizaciones efectuadas= " + num, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void ActualizarP0()
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "ALTER TABLE parametroslocL ADD interaccion NVarChar(30)";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "UPDATE parametroslocL SET interaccion= '000000000000000000000000000000'";
			oleDbCommand.CommandText = cmdText;
			oleDbCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "ALTER TABLE parametroslocL ADD puerto2 NVarChar(50) Not Null Default ''";
			oleDbConnection2.Open();
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbCommand2.ExecuteNonQuery();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
		try
		{
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			string cmdText3 = "ALTER TABLE parametroslocL ADD historico SmallInt Not Null Default 0";
			oleDbConnection3.Open();
			OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
			oleDbCommand3.ExecuteNonQuery();
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		try
		{
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			string cmdText4 = "ALTER TABLE parametroslocL ADD virtual NVarChar(50) Not Null Default ''";
			oleDbConnection4.Open();
			OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
			oleDbCommand4.ExecuteNonQuery();
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ProjectData.ClearProjectError();
		}
		try
		{
			OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
			string cmdText5 = "ALTER TABLE parametroslocL ADD nombre NVarChar(50) Not Null Default ''";
			oleDbConnection5.Open();
			OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
			oleDbCommand5.ExecuteNonQuery();
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			ProjectData.ClearProjectError();
		}
	}

	public void DesActivarActualizaciones()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametrosgloL SET actualizada= 0";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	public void RepararNulosDef(bool msg)
	{
		int num = 0;
		int num2 = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection);
		checked
		{
			string[] array = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["replicas"])))
						{
							text += "replicas= 1, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["nombre"])))
						{
							text += "nombre= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["sigla"])))
						{
							text += "sigla= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["compacto"])))
						{
							text += "compacto= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["generico"])))
						{
							text += "generico= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["seccion"])))
						{
							text += "seccion= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["subseccion"])))
						{
							text += "subseccion= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["categoria"])))
						{
							text += "categoria= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["adjunto"])))
						{
							text += "adjunto= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["informe"])))
						{
							text += "informe= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["asociado1"])))
						{
							text += "asociado1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["asociado2"])))
						{
							text += "asociado2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["muestra"])))
						{
							text += "muestra= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["habilitado"])))
						{
							text += "habilitado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["derivado"])))
						{
							text += "derivado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["valorizado"])))
						{
							text += "valorizado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["restringido"])))
						{
							text += "restringido= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["desglosable"])))
						{
							text += "desglosable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["comunicable"])))
						{
							text += "comunicable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["entrega"])))
						{
							text += "entrega= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["plazo"])))
						{
							text += "plazo= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["aviso"])))
						{
							text += "aviso= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["costoadj"])))
						{
							text += "costoadj= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["parametros"])))
						{
							text += "parametros= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elementos"])))
						{
							text += "elementos= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["columnas"])))
						{
							text += "columnas= 1, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["tipo"])))
						{
							text += "tipo= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["prioridad"])))
						{
							text += "prioridad= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["repetible"])))
						{
							text += "repetible= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["externalizable"])))
						{
							text += "externalizable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["controlable"])))
						{
							text += "controlable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["recepcionable"])))
						{
							text += "recepcionable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["desvalidable"])))
						{
							text += "desvalidable= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["factor"])))
						{
							text += "factor= 1, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["planilla"])))
						{
							text += "planilla= 0, ";
						}
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							try
							{
								text = Strings.Left(text, text.Length - 2);
								text = "UPDATE examenesdefL SET " + text + " WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "'";
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text;
								num++;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						string text = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["tipo"])))
						{
							text += "tipo= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["posicionx"])))
						{
							text += "posicionx= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["posiciony"])))
						{
							text += "posiciony= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["ingresox"])))
						{
							text += "ingresox= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["ingresoy"])))
						{
							text += "ingresoy= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["pertenencia"])))
						{
							text += "pertenencia= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto1"])))
						{
							text += "texto1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto2"])))
						{
							text += "texto2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto3"])))
						{
							text += "texto3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["numero1"])))
						{
							text += "numero1= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["numero2"])))
						{
							text += "numero2= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["numero3"])))
						{
							text += "numero3= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["txt1"])))
						{
							text += "txt1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["txt2"])))
						{
							text += "txt2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["txt3"])))
						{
							text += "txt3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["txt4"])))
						{
							text += "txt4= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["num1"])))
						{
							text += "num1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["num2"])))
						{
							text += "num2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto4"])))
						{
							text += "texto4= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto5"])))
						{
							text += "texto5= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["num3"])))
						{
							text += "num3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["num4"])))
						{
							text += "num4= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["col"])))
						{
							text += "col= 1, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["ajustex"])))
						{
							text += "ajustex= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["ajustey"])))
						{
							text += "ajustey= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto6"])))
						{
							text += "texto6= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["texto7"])))
						{
							text += "texto7= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["numero4"])))
						{
							text += "numero4= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef1"])))
						{
							text += "predef1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef2"])))
						{
							text += "predef2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef3"])))
						{
							text += "predef3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef4"])))
						{
							text += "predef4= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef5"])))
						{
							text += "predef5= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef6"])))
						{
							text += "predef6= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef7"])))
						{
							text += "predef7= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef8"])))
						{
							text += "predef8= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef9"])))
						{
							text += "predef9= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef10"])))
						{
							text += "predef10= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef11"])))
						{
							text += "predef11= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef12"])))
						{
							text += "predef12= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef13"])))
						{
							text += "predef13= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef14"])))
						{
							text += "predef14= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef15"])))
						{
							text += "predef15= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef16"])))
						{
							text += "predef16= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef17"])))
						{
							text += "predef17= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef18"])))
						{
							text += "predef18= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef19"])))
						{
							text += "predef19= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef20"])))
						{
							text += "predef20= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef21"])))
						{
							text += "predef21= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef22"])))
						{
							text += "predef22= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef23"])))
						{
							text += "predef23= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef24"])))
						{
							text += "predef24= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef25"])))
						{
							text += "predef25= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef26"])))
						{
							text += "predef26= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef27"])))
						{
							text += "predef27= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef28"])))
						{
							text += "predef28= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef29"])))
						{
							text += "predef29= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef30"])))
						{
							text += "predef30= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef31"])))
						{
							text += "predef31= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef32"])))
						{
							text += "predef32= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef33"])))
						{
							text += "predef33= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef34"])))
						{
							text += "predef34= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef35"])))
						{
							text += "predef35= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef36"])))
						{
							text += "predef36= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef37"])))
						{
							text += "predef37= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef38"])))
						{
							text += "predef38= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef39"])))
						{
							text += "predef39= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef40"])))
						{
							text += "predef40= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef41"])))
						{
							text += "predef41= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef42"])))
						{
							text += "predef42= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef43"])))
						{
							text += "predef43= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef44"])))
						{
							text += "predef44= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef45"])))
						{
							text += "predef45= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef46"])))
						{
							text += "predef46= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef47"])))
						{
							text += "predef47= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef48"])))
						{
							text += "predef48= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef49"])))
						{
							text += "predef49= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["predef50"])))
						{
							text += "predef50= '', ";
						}
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							try
							{
								text = Strings.Left(text, text.Length - 2);
								text = "UPDATE examenesdetL SET " + text + " WHERE codigo= '" + oleDbDataReader2["codigo"].ToString() + "' AND elemento= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["elemento"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["linea"]));
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text;
								num++;
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM elementosdetL", oleDbConnection3);
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					while (oleDbDataReader3.Read())
					{
						string text = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["nombre"])))
						{
							text += "nombre= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["sigla"])))
						{
							text += "sigla= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["compacto"])))
						{
							text += "compacto= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["habilitado"])))
						{
							text += "habilitado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["selecto"])))
						{
							text += "selecto= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["inicial"])))
						{
							text += "inicial= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["cupo"])))
						{
							text += "cupo= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["alternativa"])))
						{
							text += "alternativa= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["formato"])))
						{
							text += "formato= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["base"])))
						{
							text += "base= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["grupo"])))
						{
							text += "grupo= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado1"])))
						{
							text += "asociado1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado2"])))
						{
							text += "asociado2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado3"])))
						{
							text += "asociado3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado4"])))
						{
							text += "asociado4= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado5"])))
						{
							text += "asociado5= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado6"])))
						{
							text += "asociado6= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado7"])))
						{
							text += "asociado7= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado8"])))
						{
							text += "asociado8= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado9"])))
						{
							text += "asociado9= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado10"])))
						{
							text += "asociado10= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado11"])))
						{
							text += "asociado11= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado12"])))
						{
							text += "asociado12= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado13"])))
						{
							text += "asociado13= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado14"])))
						{
							text += "asociado14= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado15"])))
						{
							text += "asociado15= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado16"])))
						{
							text += "asociado16= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado17"])))
						{
							text += "asociado17= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado18"])))
						{
							text += "asociado18= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado19"])))
						{
							text += "asociado19= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado20"])))
						{
							text += "asociado20= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado21"])))
						{
							text += "asociado21= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado22"])))
						{
							text += "asociado22= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado23"])))
						{
							text += "asociado23= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado24"])))
						{
							text += "asociado24= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado25"])))
						{
							text += "asociado25= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado26"])))
						{
							text += "asociado26= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado27"])))
						{
							text += "asociado27= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado28"])))
						{
							text += "asociado28= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado29"])))
						{
							text += "asociado29= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado30"])))
						{
							text += "asociado30= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado31"])))
						{
							text += "asociado31= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado32"])))
						{
							text += "asociado32= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado33"])))
						{
							text += "asociado33= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado34"])))
						{
							text += "asociado34= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado35"])))
						{
							text += "asociado35= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado36"])))
						{
							text += "asociado36= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado37"])))
						{
							text += "asociado37= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado38"])))
						{
							text += "asociado38= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado39"])))
						{
							text += "asociado39= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado40"])))
						{
							text += "asociado40= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado41"])))
						{
							text += "asociado41= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado42"])))
						{
							text += "asociado42= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado43"])))
						{
							text += "asociado43= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado44"])))
						{
							text += "asociado44= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado45"])))
						{
							text += "asociado45= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado46"])))
						{
							text += "asociado46= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado47"])))
						{
							text += "asociado47= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado48"])))
						{
							text += "asociado48= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado49"])))
						{
							text += "asociado49= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["asociado50"])))
						{
							text += "asociado50= '', ";
						}
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							try
							{
								text = Strings.Left(text, text.Length - 2);
								text = "UPDATE elementosdetL SET " + text + " WHERE codigo= '" + oleDbDataReader3["codigo"].ToString() + "' AND numero= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero"]));
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text;
								num++;
							}
							catch (Exception ex5)
							{
								ProjectData.SetProjectError(ex5);
								Exception ex6 = ex5;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM parametroslocL", oleDbConnection4);
			using (oleDbConnection4)
			{
				oleDbConnection4.Open();
				OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
				if (oleDbDataReader4.HasRows)
				{
					while (oleDbDataReader4.Read())
					{
						string text = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["version"])))
						{
							text += "version= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["descripcion"])))
						{
							text += "descripcion= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["serie"])))
						{
							text += "serie= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["servidor"])))
						{
							text += "servidor= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["selmultiple"])))
						{
							text += "selmultiple= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["bonounico"])))
						{
							text += "bonounico= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["impretiq"])))
						{
							text += "impretiq= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["puerto"])))
						{
							text += "puerto= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["formato"])))
						{
							text += "formato= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["ancho"])))
						{
							text += "ancho= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["margen1"])))
						{
							text += "margen1= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["margen2"])))
						{
							text += "margen2= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["margen3"])))
						{
							text += "margen3= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["separacion"])))
						{
							text += "separacion= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["ingunico"])))
						{
							text += "ingunico= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["satelite"])))
						{
							text += "satelite= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["auto"])))
						{
							text += "auto= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["dedicado"])))
						{
							text += "dedicado= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["ingreso"])))
						{
							text += "ingreso= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["red"])))
						{
							text += "red= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["parcial"])))
						{
							text += "parcial= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["predeterminado"])))
						{
							text += "predeterminado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["comportamiento"])))
						{
							text += "comportamiento= '0000000000', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["propio"])))
						{
							text += "propio= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["externo"])))
						{
							text += "externo= '', ";
						}
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							try
							{
								text = Strings.Left(text, text.Length - 2);
								text = "UPDATE parametroslocL SET " + text + " WHERE estacion= '" + oleDbDataReader4["estacion"].ToString() + "'";
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text;
								num++;
							}
							catch (Exception ex7)
							{
								ProjectData.SetProjectError(ex7);
								Exception ex8 = ex7;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM usuariosL", oleDbConnection5);
			using (oleDbConnection5)
			{
				oleDbConnection5.Open();
				OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
				if (oleDbDataReader5.HasRows)
				{
					while (oleDbDataReader5.Read())
					{
						string text = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["nombre"])))
						{
							text += "nombre= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["acceso"])))
						{
							text += "acceso= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["admin"])))
						{
							text += "admin= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["perfil"])))
						{
							text += "perfil= '0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["registro1"])))
						{
							text += "registro1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["registro2"])))
						{
							text += "registro2= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["registro3"])))
						{
							text += "registro3= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["firma"])))
						{
							text += "firma= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["ubicacion"])))
						{
							text += "ubicacion= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["archivo"])))
						{
							text += "archivo= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["formato"])))
						{
							text += "formato= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["ingreso"])))
						{
							text += "ingreso= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["ingresos"])))
						{
							text += "ingresos= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["habilitado"])))
						{
							text += "habilitado= 0, ";
						}
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							try
							{
								text = Strings.Left(text, text.Length - 2);
								text = "UPDATE usuariosL SET " + text + " WHERE codigo= '" + oleDbDataReader5["codigo"].ToString() + "'";
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text;
								num++;
							}
							catch (Exception ex9)
							{
								ProjectData.SetProjectError(ex9);
								Exception ex10 = ex9;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
				oleDbConnection6.Open();
				int num3 = num - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand6 = new OleDbCommand(array[num4], oleDbConnection6);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					num4++;
				}
				oleDbConnection6.Close();
			}
			if (num2 == 0)
			{
				MessageBox.Show("registros reparados= " + num, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("registros reparados= " + num + "\r\nregistros aún dañados= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	public void RepararNulosPeriodo(int periodo, bool msg)
	{
		string text = default;
		if (periodo == 0)
		{
			text = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00");
		}
		checked
		{
			if (periodo == -1)
			{
				text = ((DateAndTime.Now.Month != 1) ? (DateAndTime.Now.Year + (DateAndTime.Now.Month - 1).ToString("00")) : (DateAndTime.Now.Year - 1 + "12"));
			}
			int num = 0;
			int num2 = 0;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + text, oleDbConnection);
			string[] array = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text2 = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["idpaciente"])))
						{
							text2 += "idpaciente= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fatencion"])))
						{
							text2 += "fatencion= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fh3d"])))
						{
							text2 += "fh3d= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["fecha"])))
						{
							text2 += "fecha= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento1"])))
						{
							text2 += "elemento1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento5"])))
						{
							text2 += "elemento5= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento6"])))
						{
							text2 += "elemento6= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento7"])))
						{
							text2 += "elemento7= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento8"])))
						{
							text2 += "elemento8= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento9"])))
						{
							text2 += "elemento9= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento10"])))
						{
							text2 += "elemento10= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["elemento16"])))
						{
							text2 += "elemento16= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["cuenta"])))
						{
							text2 += "cuenta= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["obs"])))
						{
							text2 += "obs= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["urgente"])))
						{
							text2 += "urgente= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["estado"])))
						{
							text2 += "estado= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["examenes"])))
						{
							text2 += "examenes= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["validados"])))
						{
							text2 += "validados= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["transmitidos"])))
						{
							text2 += "transmitidos= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["indiceweb"])))
						{
							text2 += "indiceweb= 0, ";
						}
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							try
							{
								text2 = Strings.Left(text2, text2.Length - 2);
								text2 = "UPDATE ordenesL" + text + " SET " + text2 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"]));
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text2;
								num++;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + text, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						string text2 = "";
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["examen"])))
						{
							text2 += "examen= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["obs"])))
						{
							text2 += "obs= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["muestra"])))
						{
							text2 += "muestra= '0', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["estado"])))
						{
							text2 += "estado= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["impreso"])))
						{
							text2 += "impreso= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["transmitido"])))
						{
							text2 += "transmitido= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["costo"])))
						{
							text2 += "costo= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["pago"])))
						{
							text2 += "pago= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["forma"])))
						{
							text2 += "forma= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["prestador"])))
						{
							text2 += "prestador= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["documento"])))
						{
							text2 += "documento= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["fpago"])))
						{
							text2 += "fpago= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["registro"])))
						{
							text2 += "registro= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["alterado"])))
						{
							text2 += "alterado= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["lineas"])))
						{
							text2 += "lineas= 0, ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["resultado1"])))
						{
							text2 += "resultado1= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["etiquetas"])))
						{
							text2 += "etiquetas= '', ";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["condicion"])))
						{
							text2 += "condicion= '', ";
						}
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							try
							{
								text2 = Strings.Left(text2, text2.Length - 2);
								text2 = "UPDATE peticionesL" + text + " SET " + text2 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["linea"]));
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = text2;
								num++;
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								num2++;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				oleDbConnection3.Open();
				int num3 = num - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand3 = new OleDbCommand(array[num4], oleDbConnection3);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					num4++;
				}
				oleDbConnection3.Close();
			}
			if (msg)
			{
				if (num2 == 0)
				{
					MessageBox.Show("registros reparados= " + num, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("registros reparados= " + num + "\r\nregistros aún dañados= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}
	}

	public void EliminarDuplicados(bool msg)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM ordenesL WHERE unico= 0 AND idpaciente= 0", oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		int num = 16;
		string text = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00");
		int num2 = 0;
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT unico, COUNT(unico) AS cantidad FROM ordenesL GROUP BY unico ORDER BY unico", oleDbConnection2);
		checked
		{
			string[] array = default;
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (Conversions.ToInteger(oleDbDataReader["cantidad"]) <= 1)
						{
							continue;
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "INSERT INTO ordenesL (diario, mensual, anual, unico, gdiario, gmensual, ganual, gunico, externo, manual, dd, mm, aa, idpaciente, tabla, fabsoluta) VALUES (";
								string[] array2 = array;
								int num3 = num2;
								array2[num3] = array[num3] + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["diario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["mensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["anual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]) + 9000000) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gdiario"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gmensual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ganual"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["gunico"])) + ", ";
								string[] array3 = array;
								num3 = num2;
								array3[num3] = Conversions.ToString(Operators.AddObject(array[num3], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["externo"])) + ", ", Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["manual"]))), ", "), Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["dd"]))), ", "), Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["mm"]))), ", "), Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["aa"]))), ", "), Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["idpaciente"]))), ", '"), oleDbDataReader2["tabla"]), "', "), Conversions.ToInteger(oleDbDataReader2["fabsoluta"])), ")")));
								num2++;
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "DELETE FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]));
								num2++;
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "UPDATE ordenesL SET unico= unico-9000000 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["unico"]) + 9000000);
								num2++;
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT unico, COUNT(unico) AS cantidad FROM ordenesL" + text + " GROUP BY unico ORDER BY unico", oleDbConnection4);
			using (oleDbConnection4)
			{
				oleDbConnection4.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand4.ExecuteReader();
				if (oleDbDataReader3.HasRows)
				{
					while (oleDbDataReader3.Read())
					{
						if (Conversions.ToInteger(oleDbDataReader3["cantidad"]) <= 1)
						{
							continue;
						}
						OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])), oleDbConnection5);
						using (oleDbConnection5)
						{
							oleDbConnection5.Open();
							OleDbDataReader oleDbDataReader4 = oleDbCommand5.ExecuteReader();
							if (oleDbDataReader4.HasRows)
							{
								oleDbDataReader4.Read();
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "INSERT INTO ordenesL" + text + " (unico, idpaciente, fatencion, fh3d, fecha, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, obs, urgente, estado, examenes, validados, transmitidos, indiceweb) VALUES (";
								string[] array4 = array;
								int num3 = num2;
								array4[num3] = array[num3] + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"]) + 9000000) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["idpaciente"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["fatencion"])) + ", '" + oleDbDataReader4["fh3d"].ToString() + "', '" + oleDbDataReader4["fecha"].ToString() + "', '" + oleDbDataReader4["elemento1"].ToString() + "', '" + oleDbDataReader4["elemento5"].ToString() + "', '" + oleDbDataReader4["elemento6"].ToString() + "', '";
								string[] array5 = array;
								num3 = num2;
								array5[num3] = array[num3] + oleDbDataReader4["elemento7"].ToString() + "', '" + oleDbDataReader4["elemento8"].ToString() + "', '" + oleDbDataReader4["elemento9"].ToString() + "', '" + oleDbDataReader4["elemento10"].ToString() + "', '" + oleDbDataReader4["elemento16"].ToString() + "', '" + oleDbDataReader4["cuenta"].ToString() + "', '" + oleDbDataReader4["obs"].ToString() + "', ";
								string[] array6 = array;
								num3 = num2;
								array6[num3] = array[num3] + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["urgente"])) + ", '" + oleDbDataReader4["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["examenes"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["validados"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["transmitidos"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["indiceweb"])) + ")";
								num2++;
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "DELETE FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"]));
								num2++;
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "UPDATE ordenesL" + text + " SET unico= unico-9000000 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"]) + 9000000);
								num2++;
							}
						}
					}
				}
			}
			OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT unico, linea, COUNT(unico) AS cantidadu, COUNT(linea) AS cantidadl FROM peticionesL" + text + " GROUP BY unico, linea ORDER BY unico, linea", oleDbConnection6);
			using (oleDbConnection6)
			{
				oleDbConnection6.Open();
				OleDbDataReader oleDbDataReader5 = oleDbCommand6.ExecuteReader();
				if (oleDbDataReader5.HasRows)
				{
					while (oleDbDataReader5.Read())
					{
						if (!((Conversions.ToInteger(oleDbDataReader5["cantidadu"]) > 1) & (Conversions.ToInteger(oleDbDataReader5["cantidadl"]) > 1)))
						{
							continue;
						}
						OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader5["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader5["linea"])), oleDbConnection7);
						using (oleDbConnection7)
						{
							oleDbConnection7.Open();
							OleDbDataReader oleDbDataReader6 = oleDbCommand7.ExecuteReader();
							if (!oleDbDataReader6.HasRows)
							{
								continue;
							}
							oleDbDataReader6.Read();
							string text2 = "INSERT INTO peticionesL" + text + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, registro, alterado, lineas, ";
							string text3 = "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["unico"]) + 9000000) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["linea"])) + ", '" + oleDbDataReader6["examen"].ToString() + "', '" + oleDbDataReader6["obs"].ToString() + "', '" + oleDbDataReader6["muestra"].ToString() + "', '";
							text3 = text3 + oleDbDataReader6["estado"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["impreso"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["transmitido"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["costo"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["pago"])) + ", '" + oleDbDataReader6["forma"].ToString() + "', '";
							text3 = Conversions.ToString(Operators.AddObject(text3, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(oleDbDataReader6["prestador"].ToString() + "', '", oleDbDataReader6["documento"].ToString()), "', '"), oleDbDataReader6["fpago"].ToString()), "', '"), oleDbDataReader6["registro"]), "', "), Conversions.ToInteger(oleDbDataReader6["alterado"])), ", "), Conversions.ToInteger(oleDbDataReader6["lineas"])), ", '")));
							int num4 = Conversions.ToInteger(oleDbDataReader6["lineas"]);
							int num5 = 1;
							while (true)
							{
								int num6 = num5;
								int num7 = num4;
								if (num6 > num7)
								{
									break;
								}
								text2 = text2 + "resultado" + num5 + ", ";
								text3 = text3 + oleDbDataReader6[num5 + num].ToString() + "', '";
								num5++;
							}
							text2 += "etiquetas, condicion) ";
							text3 = text3 + oleDbDataReader6["etiquetas"].ToString() + "', '" + oleDbDataReader6["condicion"].ToString() + "')";
							array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
							array[num2] = text2 + text3;
							num2++;
							array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
							array[num2] = "DELETE FROM peticionesL" + text + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["linea"]));
							num2++;
							array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
							array[num2] = "UPDATE peticionesL" + text + " SET unico=unico-9000000 WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["unico"]) + 9000000);
							num2++;
						}
					}
				}
			}
			if (num2 > 0)
			{
				OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
				oleDbConnection8.Open();
				int num8 = num2 - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num7 = num8;
					if (num10 > num7)
					{
						break;
					}
					OleDbCommand oleDbCommand8 = new OleDbCommand(array[num9], oleDbConnection8);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
					num9++;
				}
				oleDbConnection8.Close();
			}
			if (msg)
			{
				MessageBox.Show("registros eliminados= " + num2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
	}

	private void MostrarBotones()
	{
		BInicioSesion.Visible = true;
		BCierreSesion.Visible = true;
		BSalida.Visible = true;
		BAuditoria.Visible = true;
		BActualizaciones.Visible = true;
		BCotizaciones.Visible = true;
		BCitaciones.Visible = true;
		BTomaM.Visible = true;
		BRecepcionM.Visible = true;
		BRutinaAtencion.Visible = true;
		BEstadisticaG.Visible = true;
		BEstadisticaE.Visible = true;
		BEstadisticaV.Visible = true;
		BControlCalidad.Visible = true;
		BTransferencias.Visible = true;
		BRespaldos.Visible = true;
		BIntercambios.Visible = true;
		BAuditoria.Visible = true;
		BConfiguracionG.Visible = true;
		BConfiguracionL.Visible = true;
		BFormatoI.Visible = true;
		BFormatoP.Visible = true;
		BFormatoL.Visible = true;
		BFormatoR.Visible = true;
		BFormatoE.Visible = true;
		BDefinicionesB.Visible = true;
		BDefinicionesA.Visible = true;
		BDefinicionesS.Visible = true;
		BDefinicionesC.Visible = true;
		BDefinicionesE.Visible = true;
		BDefinicionesP.Visible = true;
		BValorizacionP.Visible = true;
		BUsuarios.Visible = true;
		BPacientes.Visible = true;
		BConfiguracionA.Visible = true;
		BRegistroC.Visible = true;
		BMonitorC.Visible = true;
		BSoporte.Visible = true;
		BAyuda.Visible = true;
	}

	private void OcultarBotones()
	{
		BInicioSesion.Visible = false;
		BCierreSesion.Visible = false;
		BSalida.Visible = false;
		BAuditoria.Visible = false;
		BActualizaciones.Visible = false;
		BCotizaciones.Visible = false;
		BCitaciones.Visible = false;
		BTomaM.Visible = false;
		BRecepcionM.Visible = false;
		BRutinaAtencion.Visible = false;
		BEstadisticaG.Visible = false;
		BEstadisticaE.Visible = false;
		BEstadisticaV.Visible = false;
		BControlCalidad.Visible = false;
		BTransferencias.Visible = false;
		BRespaldos.Visible = false;
		BIntercambios.Visible = false;
		BAuditoria.Visible = false;
		BConfiguracionG.Visible = false;
		BConfiguracionL.Visible = false;
		BFormatoI.Visible = false;
		BFormatoP.Visible = false;
		BFormatoL.Visible = false;
		BFormatoR.Visible = false;
		BFormatoE.Visible = false;
		BDefinicionesB.Visible = false;
		BDefinicionesA.Visible = false;
		BDefinicionesS.Visible = false;
		BDefinicionesC.Visible = false;
		BDefinicionesE.Visible = false;
		BDefinicionesP.Visible = false;
		BValorizacionP.Visible = false;
		BUsuarios.Visible = false;
		BPacientes.Visible = false;
		BConfiguracionA.Visible = false;
		BRegistroC.Visible = false;
		BMonitorC.Visible = false;
		BSoporte.Visible = false;
		BAyuda.Visible = false;
	}

	private void DesHabilitarMenuD()
	{
		TSMISesion.Visible = false;
		TSMIRutina.Visible = false;
		TSMIPre.Visible = false;
		TSMIFlujo.Visible = false;
		TSMIEstadistica.Visible = false;
		TSMIParametrizacion.Visible = false;
		TSMIPrestaciones.Visible = false;
		TSMIDefiniciones.Visible = false;
		TSMIConexion.Visible = false;
		TSMIAyuda.Visible = true;
	}

	private void DesHabilitarMenuB()
	{
		BInicioSesion.Enabled = false;
		BInicioSesion.Text = "";
		BCierreSesion.Enabled = false;
		BCierreSesion.Text = "";
		BSalida.Enabled = false;
		BSalida.Text = "";
		BActualizaciones.Enabled = false;
		BActualizaciones.Text = "";
		BCotizaciones.Enabled = false;
		BCotizaciones.Text = "";
		BCitaciones.Enabled = false;
		BCitaciones.Text = "";
		BTomaM.Enabled = false;
		BTomaM.Text = "";
		BRecepcionM.Enabled = false;
		BRecepcionM.Text = "";
		BRutinaAtencion.Enabled = false;
		BRutinaAtencion.Text = "";
		BEstadisticaG.Enabled = false;
		BEstadisticaG.Text = "";
		BEstadisticaE.Enabled = false;
		BEstadisticaE.Text = "";
		BEstadisticaV.Enabled = false;
		BEstadisticaV.Text = "";
		BControlCalidad.Enabled = false;
		BControlCalidad.Text = "";
		BTransferencias.Enabled = false;
		BTransferencias.Text = "";
		BRespaldos.Enabled = false;
		BRespaldos.Text = "";
		BIntercambios.Enabled = false;
		BIntercambios.Text = "";
		BAuditoria.Enabled = false;
		BAuditoria.Text = "";
		BConfiguracionG.Enabled = false;
		BConfiguracionG.Text = "";
		BConfiguracionL.Enabled = false;
		BConfiguracionL.Text = "";
		BFormatoI.Enabled = false;
		BFormatoI.Text = "";
		BFormatoP.Enabled = false;
		BFormatoP.Text = "";
		BFormatoL.Enabled = false;
		BFormatoL.Text = "";
		BFormatoR.Enabled = false;
		BFormatoR.Text = "";
		BFormatoE.Enabled = false;
		BFormatoE.Text = "";
		BDefinicionesB.Enabled = false;
		BDefinicionesB.Text = "";
		BDefinicionesA.Enabled = false;
		BDefinicionesA.Text = "";
		BDefinicionesS.Enabled = false;
		BDefinicionesS.Text = "";
		BDefinicionesC.Enabled = false;
		BDefinicionesC.Text = "";
		BDefinicionesE.Enabled = false;
		BDefinicionesE.Text = "";
		BDefinicionesP.Enabled = false;
		BDefinicionesP.Text = "";
		BValorizacionP.Enabled = false;
		BValorizacionP.Text = "";
		BUsuarios.Enabled = false;
		BUsuarios.Text = "";
		BPacientes.Enabled = false;
		BPacientes.Text = "";
		BConfiguracionA.Enabled = false;
		BConfiguracionA.Text = "";
		BRegistroC.Enabled = false;
		BRegistroC.Text = "";
		BMonitorC.Enabled = false;
		BMonitorC.Text = "";
		BAyuda.Enabled = false;
		BAyuda.Text = "";
	}

	private void HabilitarSesionD()
	{
		TSMISesion.Visible = true;
		TSMIInicio.Enabled = true;
		TSMICierre.Enabled = false;
		TSMISalida.Enabled = true;
		TSMIRegistroS.Enabled = false;
		TSSLUsuario.Text = "";
		TSSLEstado.Text = "Sesión no iniciada";
	}

	private void HabilitarSesionB()
	{
		BInicioSesion.Visible = true;
		BActualizaciones.Visible = true;
		BAyuda.Visible = true;
		TSSLUsuario.Text = "";
		TSSLEstado.Text = "Sesión no iniciada";
	}

	private void LeerUsuarios()
	{
		CBUsuario.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE habilitado= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBUsuario.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	private void LeerInstancias()
	{
		string[] array = new string[17]
		{
			null, null, "Segunda", "Tercera", "Cuarta", "Quinta", "Sexta", "Séptima", "Octava", "Novena",
			"Décima", "Décimo Primera", "Décimo Segunda", "Décimo Tercera", "Décimo Cuarta", "Décimo Quinta", "Décimo Sexta"
		};
		CBInstancia.Items.Clear();
		CBInstancia.Items.Add("Primera [Sistema]");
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
					CBInstancia.Items.Add(array[Conversions.ToInteger(oleDbDataReader["instancia"])] + " [" + oleDbDataReader["analizador"].ToString() + "]");
				}
			}
		}
	}

	public void LeerAtributosD(string atributo, string usuario)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 66, 1), "1", TextCompare: false) == 0)
		{
			TSMIRegistroS.Enabled = true;
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 64, 1), "0", TextCompare: false) == 0))
		{
			TSMIPre.Enabled = false;
		}
		else
		{
			TSMIPre.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
			{
				TSMICotizaciones.Enabled = false;
			}
			else
			{
				TSMICotizaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 64, 1), "0", TextCompare: false) == 0)
			{
				TSMICertificados.Enabled = false;
			}
			else
			{
				TSMICertificados.Enabled = true;
			}
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0))
		{
			TSMIRutina.Enabled = false;
		}
		else
		{
			TSMIRutina.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
			{
				TSMICitacion.Enabled = false;
			}
			else
			{
				TSMICitacion.Enabled = true;
			}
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
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario, "NEOLAB", TextCompare: false) == 0))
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
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario, "NEOLAB", TextCompare: false) == 0))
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

	public void LeerAtributosB(string atributo, string usuario)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
		{
			BCitaciones.Visible = false;
		}
		else
		{
			BCitaciones.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
		{
			BCotizaciones.Visible = false;
		}
		else
		{
			BCotizaciones.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
		{
			BTomaM.Visible = false;
		}
		else
		{
			BTomaM.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
		{
			BRecepcionM.Visible = false;
		}
		else
		{
			BRecepcionM.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0)
		{
			BRutinaAtencion.Visible = false;
		}
		else
		{
			BRutinaAtencion.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 28, 1), "1", TextCompare: false) == 0)
		{
			BTransferencias.Visible = true;
		}
		else
		{
			BTransferencias.Visible = false;
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 29, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(atributo, 68, 1), "1", TextCompare: false) == 0))
		{
			BRespaldos.Visible = true;
		}
		else
		{
			BRespaldos.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 30, 1), "1", TextCompare: false) == 0)
		{
			BIntercambios.Visible = true;
		}
		else
		{
			BIntercambios.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 59, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaG.Visible = true;
		}
		else
		{
			BEstadisticaG.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 60, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaE.Visible = true;
		}
		else
		{
			BEstadisticaE.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 61, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaV.Visible = true;
		}
		else
		{
			BEstadisticaV.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 62, 1), "1", TextCompare: false) == 0)
		{
			BControlCalidad.Visible = true;
		}
		else
		{
			BControlCalidad.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 66, 1), "1", TextCompare: false) == 0)
		{
			BAuditoria.Visible = true;
		}
		else
		{
			BAuditoria.Visible = false;
		}
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario.ToUpper(), "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario.ToUpper(), "NEOLAB", TextCompare: false) == 0))
		{
			BConfiguracionG.Visible = true;
			BConfiguracionL.Visible = true;
		}
		else
		{
			BConfiguracionG.Visible = false;
			BConfiguracionL.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 32, 1), "1", TextCompare: false) == 0)
		{
			BFormatoI.Visible = true;
		}
		else
		{
			BFormatoI.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 33, 1), "1", TextCompare: false) == 0)
		{
			BFormatoP.Visible = true;
		}
		else
		{
			BFormatoP.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
		{
			BFormatoL.Visible = true;
		}
		else
		{
			BFormatoL.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 48, 1), "1", TextCompare: false) == 0)
		{
			BFormatoR.Visible = true;
		}
		else
		{
			BFormatoR.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 35, 1), "1", TextCompare: false) == 0)
		{
			BFormatoE.Visible = true;
		}
		else
		{
			BFormatoE.Visible = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 36, 1), "0", TextCompare: false) == 0)
		{
			BDefinicionesB.Visible = false;
		}
		else
		{
			BDefinicionesB.Visible = true;
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 37, 3), "000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 47, 1), "0", TextCompare: false) == 0))
		{
			BDefinicionesC.Visible = false;
		}
		else
		{
			BDefinicionesC.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 40, 3), "000", TextCompare: false) == 0)
		{
			BDefinicionesA.Visible = false;
		}
		else
		{
			BDefinicionesA.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 43, 4), "0000", TextCompare: false) == 0)
		{
			BDefinicionesS.Visible = false;
		}
		else
		{
			BDefinicionesS.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 51, 1), "0", TextCompare: false) == 0)
		{
			BDefinicionesE.Visible = false;
		}
		else
		{
			BDefinicionesE.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 52, 1), "0", TextCompare: false) == 0)
		{
			BUsuarios.Visible = false;
		}
		else
		{
			BUsuarios.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 53, 1), "0", TextCompare: false) == 0)
		{
			BPacientes.Visible = false;
		}
		else
		{
			BPacientes.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 54, 4), "0000", TextCompare: false) == 0)
		{
			BDefinicionesP.Visible = false;
		}
		else
		{
			BDefinicionesP.Visible = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 58, 1), "0", TextCompare: false) == 0)
		{
			BValorizacionP.Visible = false;
		}
		else
		{
			BValorizacionP.Visible = true;
		}
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario.ToUpper(), "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario.ToUpper(), "NEOLAB", TextCompare: false) == 0))
		{
			BConfiguracionA.Visible = true;
			BRegistroC.Visible = true;
			BMonitorC.Visible = true;
		}
		else
		{
			BConfiguracionA.Visible = false;
			BRegistroC.Visible = false;
			BMonitorC.Visible = false;
		}
	}

	public void LeerAtributosB0(string atributo, string usuario)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
		{
			BCitaciones.Enabled = false;
		}
		else
		{
			BCitaciones.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
		{
			BCotizaciones.Enabled = false;
		}
		else
		{
			BCotizaciones.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
		{
			BTomaM.Enabled = false;
		}
		else
		{
			BTomaM.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
		{
			BRecepcionM.Enabled = false;
		}
		else
		{
			BRecepcionM.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0)
		{
			BRutinaAtencion.Enabled = false;
		}
		else
		{
			BRutinaAtencion.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 28, 1), "1", TextCompare: false) == 0)
		{
			BTransferencias.Enabled = true;
		}
		else
		{
			BTransferencias.Enabled = false;
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 29, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(atributo, 68, 1), "1", TextCompare: false) == 0))
		{
			BRespaldos.Enabled = true;
		}
		else
		{
			BRespaldos.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 30, 1), "1", TextCompare: false) == 0)
		{
			BIntercambios.Enabled = true;
		}
		else
		{
			BIntercambios.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 59, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaG.Enabled = true;
		}
		else
		{
			BEstadisticaG.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 60, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaE.Enabled = true;
		}
		else
		{
			BEstadisticaE.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 61, 1), "1", TextCompare: false) == 0)
		{
			BEstadisticaV.Enabled = true;
		}
		else
		{
			BEstadisticaV.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 62, 1), "1", TextCompare: false) == 0)
		{
			BControlCalidad.Enabled = true;
		}
		else
		{
			BControlCalidad.Enabled = false;
		}
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario.ToUpper(), "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario.ToUpper(), "NEOLAB", TextCompare: false) == 0))
		{
			BConfiguracionG.Enabled = true;
			BConfiguracionL.Enabled = true;
		}
		else
		{
			BConfiguracionG.Enabled = false;
			BConfiguracionL.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 32, 1), "1", TextCompare: false) == 0)
		{
			BFormatoI.Enabled = true;
		}
		else
		{
			BFormatoI.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 33, 1), "1", TextCompare: false) == 0)
		{
			BFormatoP.Enabled = true;
		}
		else
		{
			BFormatoP.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
		{
			BFormatoL.Enabled = true;
		}
		else
		{
			BFormatoL.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 48, 1), "1", TextCompare: false) == 0)
		{
			BFormatoR.Enabled = true;
		}
		else
		{
			BFormatoR.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 35, 1), "1", TextCompare: false) == 0)
		{
			BFormatoE.Enabled = true;
		}
		else
		{
			BFormatoE.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 36, 1), "0", TextCompare: false) == 0)
		{
			BDefinicionesB.Enabled = false;
		}
		else
		{
			BDefinicionesB.Enabled = true;
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 37, 3), "000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 47, 1), "0", TextCompare: false) == 0))
		{
			BDefinicionesC.Enabled = false;
		}
		else
		{
			BDefinicionesC.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 40, 3), "000", TextCompare: false) == 0)
		{
			BDefinicionesA.Enabled = false;
		}
		else
		{
			BDefinicionesA.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 43, 4), "0000", TextCompare: false) == 0)
		{
			BDefinicionesS.Enabled = false;
		}
		else
		{
			BDefinicionesS.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 51, 1), "0", TextCompare: false) == 0)
		{
			BDefinicionesE.Enabled = false;
		}
		else
		{
			BDefinicionesE.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 52, 1), "0", TextCompare: false) == 0)
		{
			BUsuarios.Enabled = false;
		}
		else
		{
			BUsuarios.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 53, 1), "0", TextCompare: false) == 0)
		{
			BPacientes.Enabled = false;
		}
		else
		{
			BPacientes.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 54, 4), "0000", TextCompare: false) == 0)
		{
			BDefinicionesP.Enabled = false;
		}
		else
		{
			BDefinicionesP.Enabled = true;
		}
		if (Operators.CompareString(Strings.Mid(atributo, 58, 1), "0", TextCompare: false) == 0)
		{
			BValorizacionP.Enabled = false;
		}
		else
		{
			BValorizacionP.Enabled = true;
		}
		if (Class4.EsAdmin(usuario) | (Operators.CompareString(usuario.ToUpper(), "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(usuario.ToUpper(), "NEOLAB", TextCompare: false) == 0))
		{
			BConfiguracionA.Enabled = true;
			BRegistroC.Enabled = true;
			BMonitorC.Enabled = true;
		}
		else
		{
			BConfiguracionA.Enabled = false;
			BRegistroC.Enabled = false;
			BMonitorC.Enabled = false;
		}
		if (BCotizaciones.Enabled)
		{
			BCotizaciones.Text = "Cotizaciones";
		}
		else
		{
			BCotizaciones.Text = "";
		}
		if (BCitaciones.Enabled)
		{
			BCitaciones.Text = "Citaciones (Agendamiento)";
		}
		else
		{
			BCitaciones.Text = "";
		}
		if (BTomaM.Enabled)
		{
			BTomaM.Text = "Toma de Muestras";
		}
		else
		{
			BTomaM.Text = "";
		}
		if (BRecepcionM.Enabled)
		{
			BRecepcionM.Text = "Recepción de Muestras";
		}
		else
		{
			BRecepcionM.Text = "";
		}
		if (BRutinaAtencion.Enabled)
		{
			BRutinaAtencion.Text = "Atención de Rutina";
		}
		else
		{
			BRutinaAtencion.Text = "";
		}
		if (BEstadisticaG.Enabled)
		{
			BEstadisticaG.Text = "Estadística General";
		}
		else
		{
			BEstadisticaG.Text = "";
		}
		if (BEstadisticaE.Enabled)
		{
			BEstadisticaE.Text = "Estadística Específica";
		}
		else
		{
			BEstadisticaE.Text = "";
		}
		if (BEstadisticaV.Enabled)
		{
			BEstadisticaV.Text = "Estadística Valorizada";
		}
		else
		{
			BEstadisticaV.Text = "";
		}
		if (BControlCalidad.Enabled)
		{
			BControlCalidad.Text = "Control de Calidad";
		}
		else
		{
			BControlCalidad.Text = "";
		}
		if (BTransferencias.Enabled)
		{
			BTransferencias.Text = "Transferencias";
		}
		else
		{
			BTransferencias.Text = "";
		}
		if (BRespaldos.Enabled)
		{
			BRespaldos.Text = "Respaldos";
		}
		else
		{
			BRespaldos.Text = "";
		}
		if (BIntercambios.Enabled)
		{
			BIntercambios.Text = "Intercambios";
		}
		else
		{
			BIntercambios.Text = "";
		}
		if (BConfiguracionG.Enabled)
		{
			BConfiguracionG.Text = "Configuración Global";
		}
		else
		{
			BConfiguracionG.Text = "";
		}
		if (BConfiguracionL.Enabled)
		{
			BConfiguracionL.Text = "Configuración Local";
		}
		else
		{
			BConfiguracionL.Text = "";
		}
		if (BFormatoI.Enabled)
		{
			BFormatoI.Text = "Formato Informes";
		}
		else
		{
			BFormatoI.Text = "";
		}
		if (BFormatoP.Enabled)
		{
			BFormatoP.Text = "Formato Planillas";
		}
		else
		{
			BFormatoP.Text = "";
		}
		if (BFormatoL.Enabled)
		{
			BFormatoL.Text = "Formato Listados";
		}
		else
		{
			BFormatoL.Text = "";
		}
		if (BFormatoR.Enabled)
		{
			BFormatoR.Text = "Formato Recibos";
		}
		else
		{
			BFormatoR.Text = "";
		}
		if (BFormatoE.Enabled)
		{
			BFormatoE.Text = "Formato Etiquetas";
		}
		else
		{
			BFormatoE.Text = "";
		}
		if (BDefinicionesB.Enabled)
		{
			BDefinicionesB.Text = "Definiciones Básicas";
		}
		else
		{
			BDefinicionesB.Text = "";
		}
		if (BDefinicionesA.Enabled)
		{
			BDefinicionesA.Text = "Definiciones Adicionales";
		}
		else
		{
			BDefinicionesA.Text = "";
		}
		if (BDefinicionesC.Enabled)
		{
			BDefinicionesC.Text = "Definiciones Constituyentes";
		}
		else
		{
			BDefinicionesC.Text = "";
		}
		if (BDefinicionesS.Enabled)
		{
			BDefinicionesS.Text = "Definiciones Complementarias";
		}
		else
		{
			BDefinicionesS.Text = "";
		}
		if (BDefinicionesE.Enabled)
		{
			BDefinicionesE.Text = "Definiciones de Elementos de Costos";
		}
		else
		{
			BDefinicionesE.Text = "";
		}
		if (BDefinicionesP.Enabled)
		{
			BDefinicionesP.Text = "Definición de Prestaciones";
		}
		else
		{
			BDefinicionesP.Text = "";
		}
		if (BValorizacionP.Enabled)
		{
			BValorizacionP.Text = "Valorización de Prestaciones";
		}
		else
		{
			BValorizacionP.Text = "";
		}
		if (BUsuarios.Enabled)
		{
			BUsuarios.Text = "Definición de Usuarios";
		}
		else
		{
			BUsuarios.Text = "";
		}
		if (BPacientes.Enabled)
		{
			BPacientes.Text = "Definición de Pacientes";
		}
		else
		{
			BPacientes.Text = "";
		}
		if (BConfiguracionA.Enabled)
		{
			BConfiguracionA.Text = "Configuración de AutoAnalizadores";
		}
		else
		{
			BConfiguracionA.Text = "";
		}
		if (BRegistroC.Enabled)
		{
			BRegistroC.Text = "Registro de Comunicaciones";
		}
		else
		{
			BRegistroC.Text = "";
		}
		if (BMonitorC.Enabled)
		{
			BMonitorC.Text = "Monitor de Comunicaciones";
		}
		else
		{
			BMonitorC.Text = "";
		}
	}

	private void IniciarSesion()
	{
		try
		{
			TSSLUsuario.Text = CBUsuario.Text;
			string text = CodigoDe("usuariosL", TSSLUsuario.Text);
			LAlcance.Text = AlcanceDe();
			TSSLEstado.Text = LAlcance.Text;
			TSSLHora.Text = "0:00:00";
			LSesion.Text = Conversions.ToString(SgteSesion(TSSLEstacion.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text2 = "INSERT INTO ingresosL (fechahora, estacion, usuario, version, sesion, condicion, estado, cierre) ";
			text2 = text2 + "VALUES ('" + checked(DateAndTime.Now.Year - 2000).ToString("00") + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00") + "', ";
			text2 = text2 + "'" + TSSLEstacion.Text + "', '" + text + "', '" + version + "', " + LSesion.Text + ", 1, 0, 0)";
			OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			if (Operators.CompareString(Strings.Mid(LPerfil.Text, 30, 1), "1", TextCompare: false) == 0)
			{
				BuscarPeriodo(DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00"));
			}
			GBSesion.Visible = false;
			if ((Integracion() == 4) | (Integracion() == 14))
			{
				BRayen.Visible = true;
			}
			else
			{
				BRayen.Visible = false;
			}
			if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				Text = "A L L S Y S N E T    " + version + "    [Menú Principal]";
				TSMICierre.Enabled = true;
				TSMIRutina.Visible = true;
				TSMIPre.Visible = true;
				TSMIFlujo.Visible = true;
				TSMIEstadistica.Visible = true;
				TSMIParametrizacion.Visible = true;
				TSMIPrestaciones.Visible = true;
				TSMIDefiniciones.Visible = true;
				TSMIConexion.Visible = true;
				TSMIProcedimientos.Visible = false;
				if (Operators.CompareString(TSSLUsuario.Text.ToLower(), "nobel", TextCompare: false) == 0)
				{
					TSMISoporte.Visible = true;
				}
				else
				{
					TSMISoporte.Visible = false;
				}
				LeerAtributosD(LPerfil.Text, TSSLUsuario.Text);
			}
			if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				Text = "N E O L A B   2 . 0    [Menú Principal]";
				BInicioSesion.Visible = false;
				BCierreSesion.Visible = true;
				BSalida.Visible = true;
				BActualizaciones.Visible = false;
				if (Operators.CompareString(TSSLUsuario.Text.ToLower(), "neolab", TextCompare: false) == 0)
				{
					BSoporte.Visible = true;
				}
				else
				{
					BSoporte.Visible = false;
				}
				LeerAtributosB(LPerfil.Text, TSSLUsuario.Text);
			}
			if (Operators.CompareString(CBInstancia.Text, "Primera [Sistema]", TextCompare: false) == 0)
			{
				switch (IngresoPredet(text))
				{
				case 11:
					MyProject.Forms.Menu11_Citaciones.Show();
					Hide();
					break;
				case 12:
					MyProject.Forms.Menu12_Cotizaciones.Show();
					Hide();
					break;
				case 21:
					MyProject.Forms.Menu21_TomadeMuestras.Show();
					Hide();
					break;
				case 22:
					MyProject.Forms.Menu22_Recepcion.Show();
					Hide();
					break;
				case 23:
					MyProject.Forms.Menu23_Atencion.Show();
					Hide();
					break;
				case 41:
					MyProject.Forms.Menu41_EstadisticaGeneral.Show();
					Hide();
					break;
				case 42:
					MyProject.Forms.Menu42_EstadisticaEspecifica.Show();
					Hide();
					break;
				case 43:
					MyProject.Forms.Menu43_EstadisticaValorizada.Show();
					Hide();
					break;
				case 44:
					MyProject.Forms.Menu44_ControldeCalidad.Show();
					Hide();
					break;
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
			else
			{
				Hide();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Iniciar Sesión", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void PedirBase()
	{
		MessageBox.Show("Iniciando el Sistema por primera vez en este computador.\r\nEs necesario definir la Base de Datos Principal que utilizará el Sistema...", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		GroupBox gBBase = GBBase;
		Point location = new Point(375, 300);
		gBBase.Location = location;
		CBTipo.Text = "SQL";
		TBBase.Text = "laboratorio";
		TBUbicacion.Text = Dns.GetHostName();
		TBUsuario.Text = "sa";
		TBClave.Text = "";
		GBBase.Visible = true;
		TBBase.Focus();
	}

	private void PedirAdmin()
	{
		MessageBox.Show("Es necesario definir un Administrador para el Sistema...", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		GroupBox gBUsuario = GBUsuario;
		Point location = new Point(375, 300);
		gBUsuario.Location = location;
		GBUsuario.Visible = true;
		TBAdmin.Focus();
	}

	private void PedirEstacion()
	{
		MessageBox.Show("Es necesario identificar este computador en el Sistema...", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		GroupBox gBEstacion = GBEstacion;
		Point location = new Point(350, 300);
		gBEstacion.Location = location;
		if (!ServidorDefinido())
		{
			CHServidor.Checked = true;
		}
		else
		{
			CHServidor.Checked = false;
		}
		GBEstacion.Visible = true;
		TBNumero.Text = SgteNumero();
		TBDescripcion.Focus();
	}

	private void PedirRegistro()
	{
		GroupBox gBLicencia = GBLicencia;
		Point location = new Point(350, 300);
		gBLicencia.Location = location;
		string text = Class4.LeerSerieLogica();
		TBCliente.Text = NombreDeCliente();
		string text2 = ((Operators.CompareString(TBCliente.Text, "", TextCompare: false) != 0) ? "La Instalación podrá ser finalizada si el código de activación ha sido generado..." : "Para completar la Instalación es necesario registrar la Licencia de Utlización del Programa...\r\nPara solicitar el Registro, el computador debe estar conectado a Internet.\r(Puede ser llevado a cabo posteriormente)");
		MessageBox.Show(text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		GBLicencia.Visible = true;
		if (TBCliente.ReadOnly)
		{
			BRegistrar.Focus();
		}
		else
		{
			TBCliente.Focus();
		}
	}

	private void PedirSesion()
	{
		GroupBox gBSesion = GBSesion;
		Point location = new Point(350, 300);
		gBSesion.Location = location;
		CBInstancia.Text = "Primera [Sistema]";
		GBSesion.Visible = true;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ingresosL WHERE estacion= '" + TSSLEstacion.Text + "' ORDER BY fechahora DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				CBUsuario.Text = NombreDe("usuariosL", oleDbDataReader["usuario"].ToString());
			}
		}
		if (Operators.CompareString(CBUsuario.Text, "", TextCompare: false) == 0)
		{
			CBUsuario.Focus();
		}
		else
		{
			TBAcceso.Focus();
		}
	}

	private void ComprobarDesActivacion()
	{
		try
		{
			IntercambiosLocales intercambiosLocales = new IntercambiosLocales();
			string[] array = intercambiosLocales.TraerDesdeLab("data", "exclusiones.txt");
			if (array == null)
			{
				return;
			}
			string nombre = NombreDeCliente();
			nombre = Class4.NombreLegible(nombre);
			int num = Information.UBound(array);
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (Operators.CompareString(array[num2], nombre, TextCompare: false) == 0)
					{
						registro = "x";
						break;
					}
					num2 = checked(num2 + 1);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ComprobarRegistro()
	{
		if (Operators.CompareString(registro, "", TextCompare: false) == 0)
		{
			registro = "?";
			return;
		}
		if (!Versioned.IsNumeric(registro))
		{
			registro = "?";
			return;
		}
		string text = Strings.Mid(registro, 6, 1) + Strings.Mid(registro, 12, 1) + "-" + Strings.Mid(registro, 4, 1) + Strings.Mid(registro, 10, 1) + "-" + Strings.Mid(registro, 2, 1) + Strings.Mid(registro, 8, 1);
		string right = Strings.Mid(registro, 1, 1) + Strings.Mid(registro, 3, 1) + Strings.Mid(registro, 5, 1) + Strings.Mid(registro, 7, 1) + Strings.Mid(registro, 9, 1) + Strings.Mid(registro, 11, 1);
		string text2 = NombreDeCliente() + SerieDeServidor();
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
			string left = Strings.Left(Strings.Format(num2), 3) + Strings.Right(Strings.Format(num, "000"), 3);
			if (Operators.CompareString(left, right, TextCompare: false) != 0)
			{
				registro = "?";
			}
			string fecha = Strings.Format(DateAndTime.Now.Day, "00") + "-" + Strings.Format(DateAndTime.Now.Month, "00") + "-" + Strings.Format(DateAndTime.Now.Year - 2000, "00");
			if ((Operators.CompareString(text, "00-00-00", TextCompare: false) != 0 && Class4.FAbsoluta(text) < Class4.FAbsoluta(fecha)) ? true : false)
			{
				registro = ">";
			}
		}
	}

	private void ActualizarRegistro()
	{
		string str = checked((DateAndTime.Now.Day - 1).ToString("00") + "-" + DateAndTime.Now.Month.ToString("00") + "-" + (DateAndTime.Now.Year - 2000).ToString("00"));
		StringType.MidStmtStr(ref registro, 2, 1, Strings.Mid(str, 7, 1));
		StringType.MidStmtStr(ref registro, 4, 1, Strings.Mid(str, 4, 1));
		StringType.MidStmtStr(ref registro, 6, 1, Strings.Mid(str, 1, 1));
		StringType.MidStmtStr(ref registro, 8, 1, Strings.Mid(str, 8, 1));
		StringType.MidStmtStr(ref registro, 10, 1, Strings.Mid(str, 5, 1));
		StringType.MidStmtStr(ref registro, 12, 1, Strings.Mid(str, 2, 1));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "UPDATE parametrosgloL SET licencia= '" + registro + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	private void GenerarRegistro()
	{
		string text = Class4.LeerSerieLogica();
		string text2 = NombreDeCliente() + text;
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
			string str2 = "31-12-99";
			string prompt = Strings.Mid(str, 1, 1) + Strings.Mid(str2, 7, 1) + Strings.Mid(str, 2, 1) + Strings.Mid(str2, 4, 1) + Strings.Mid(str, 3, 1) + Strings.Mid(str2, 1, 1) + Strings.Mid(str, 4, 1) + Strings.Mid(str2, 8, 1) + Strings.Mid(str, 5, 1) + Strings.Mid(str2, 5, 1) + Strings.Mid(str, 6, 1) + Strings.Mid(str2, 2, 1);
			Interaction.MsgBox(prompt);
		}
	}

	private void PedirActivacion(string cliente, string serie)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
		string cmdText = "INSERT INTO clientesL (cliente, serie, vencimiento, licencia) VALUES ('" + cliente + "', '" + serie + "', '?', '??')";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	private void ActualizarNombre(string estacion, string nombre)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) != 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE parametroslocL SET nombre= '" + nombre + "' WHERE estacion= '" + estacion + "' AND red= 1";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
	}

	private void ActivarModoConsulta(bool consulta)
	{
		if (Operators.CompareString(servidorlab, "?", TextCompare: false) != 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = ((!consulta) ? "UPDATE parametrosgloL SET alcance= 0" : "UPDATE parametrosgloL SET alcance= 1");
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
	}

	private void BuscarPeriodo(string periodo)
	{
		try
		{
			if (servidorlab.Contains("SQL"))
			{
				bool flag = false;
				if (!ExisteTabla("logsL" + periodo, "lab"))
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					string cmdText = "CREATE TABLE logsL" + periodo + " (fecha NvarChar(15), hora NVarChar(5), accion NVarChar(100), detalle NVarChar(500), unico Int, linea SmallInt, usuario NVarChar(5), estacion NVarChar(5), version NVarChar(10), secuencia Int, eliminacion NVarChar(25))";
					oleDbConnection.Open();
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					flag = true;
				}
				if (!ExisteTabla("ordenesL" + periodo, "lab"))
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					string cmdText2 = "CREATE TABLE ordenesL" + periodo + " (idpaciente BigInt, fatencion BigInt, fh3d NVarChar(28), fecha NVarChar(10), unico BigInt, orden BigInt NOT NULL DEFAULT 0, elemento1 NVarChar(5), elemento5 NVarChar(5), elemento6 NVarChar(5), elemento7 NVarChar(5), elemento8 NVarChar(5), elemento9 NVarChar(5), elemento10 NVarChar(5), cuenta NVarChar(15), obs NVarChar(50), urgente SmallInt, estado NVarChar(10), examenes SmallInt, validados SmallInt, transmitidos SmallInt, indiceweb Int, indiceweb2 Int, elemento16 NVarChar(5), lista SmallInt, eliminacion NVarChar(25))";
					oleDbConnection2.Open();
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbCommand2.ExecuteNonQuery();
					flag = true;
				}
				if (!ExisteTabla("peticionesL" + periodo, "lab"))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					string text = "CREATE TABLE peticionesL" + periodo + " (unico BigInt, linea SmallInt, examen NvarChar(15), obs NVarChar(50), muestra NVarChar(5), estado NVarChar(15), impreso SmallInt, transmitido SmallInt, costo BigInt, pago BigInt, forma NVarChar(5), prestador NVarChar(5), documento NVarChar(50), fpago NVarChar(12), registro NVarChar(50), alterado SmallInt, lineas SmallInt, ";
					text += "resultado1 NVarChar(250), resultado2 NVarChar(250), resultado3 NVarChar(250), resultado4 NVarChar(250), resultado5 NVarChar(250), resultado6 NVarChar(250), resultado7 NVarChar(250), resultado8 NVarChar(250), resultado9 NVarChar(250), resultado10 NVarChar(250), ";
					text += "resultado11 NVarChar(250), resultado12 NVarChar(250), resultado13 NVarChar(250), resultado14 NVarChar(250), resultado15 NVarChar(250), resultado16 NVarChar(250), resultado17 NVarChar(250), resultado18 NVarChar(250), resultado19 NVarChar(250), resultado20 NVarChar(250), ";
					text += "resultado21 NVarChar(250), resultado22 NVarChar(250), resultado23 NVarChar(250), resultado24 NVarChar(250), resultado25 NVarChar(250), resultado26 NVarChar(250), resultado27 NVarChar(250), resultado28 NVarChar(250), resultado29 NVarChar(250), resultado30 NVarChar(250), ";
					text += "resultado31 NVarChar(250), resultado32 NVarChar(250), resultado33 NVarChar(250), resultado34 NVarChar(250), resultado35 NVarChar(250), resultado36 NVarChar(250), resultado37 NVarChar(250), resultado38 NVarChar(250), resultado39 NVarChar(250), resultado40 NVarChar(250), ";
					text += "resultado41 NVarChar(250), resultado42 NVarChar(250), resultado43 NVarChar(250), resultado44 NVarChar(250), resultado45 NVarChar(250), resultado46 NVarChar(250), resultado47 NVarChar(250), resultado48 NVarChar(250), resultado49 NVarChar(250), resultado50 NVarChar(250), etiquetas NVarChar(100), condicion NVarChar(15), eliminacion NVarChar(25))";
					oleDbConnection3.Open();
					OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
					oleDbCommand3.ExecuteNonQuery();
					flag = true;
				}
				if (!ExisteTabla("instanciaslogL" + periodo, "lab"))
				{
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					string cmdText3 = "CREATE TABLE instanciaslogL" + periodo + " (fecha NVarChar(15), linea SmallInt, unico BigInt, instancia SmallInt, agente NVarChar(5), accion NVarChar(25), registro NVarChar(250), secuencia Int)";
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection4);
					oleDbCommand4.ExecuteNonQuery();
					flag = true;
				}
				if (flag)
				{
					MessageBox.Show("Periodo " + periodo + " ha sido creado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "error en periodo " + periodo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BuscarActualizaciones()
	{
		string text = UltimaVersion();
		string left = VersionServidor();
		if (Operators.CompareString(text, "?", TextCompare: false) == 0 || Operators.CompareString(text, version, TextCompare: false) <= 0 || MessageBox.Show("está disponible una versión más actualizada del Sistema, \r\n\r\nproceder a descargar e instalar?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			string text2 = default;
			if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text2 = "c:\\nobel1.0\\";
			}
			if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text2 = "c:\\neolab2.0\\";
			}
			string text3 = "InstaladordeNobel" + text + ".msi";
			string text4 = "ftp://" + LIp.Text + "/archivos";
			string text5 = LUsFtp.Text;
			string sDest = LAcFtp.Text;
			if (Operators.CompareString(Strings.Mid(sDest, 1, 4), "****", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref sDest, 1, 4, "eirl");
			}
			((ServerComputer)MyProject.Computer).Network.DownloadFile(text4 + "/" + text3, text2 + text3, text5, sDest, true, 5000, true, UICancelOption.DoNothing);
			if (File.Exists(text2 + text3) && Microsoft.VisualBasic.FileSystem.FileLen(text2 + text3) > 0)
			{
				MessageBox.Show("para completar la actualización debe confirmar los siguientes pasos\r\ny luego reiniciar el sistema.\r\nluego, una vez que aparezca el menú principal la actualización quedará terminada", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (Operators.CompareString(left, text, TextCompare: false) < 0)
				{
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET version= '" + text + "', actualizada= 0", oleDbConnection);
					oleDbConnection.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					oleDbConnection.Close();
				}
				object objectValue2 = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Shell.Application"));
				NewLateBinding.LateCall(objectValue2, null, "ShellExecute", new object[5]
				{
					text2 + text3,
					"",
					"",
					"open",
					1
				}, null, null, null, IgnoreReturn: true);
				objectValue2 = null;
				ProjectData.EndApp();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BContinuar_Click(object sender, EventArgs e)
	{
		TSSLEstado.Text = "Instalación en curso...";
		BContinuar.Visible = false;
		if (!CHBBase.Checked)
		{
			PedirBase();
		}
		else if (!CHBAdmin.Checked)
		{
			PedirAdmin();
		}
		else if (!CHBEstacion.Checked)
		{
			PedirEstacion();
		}
		else if (!CHBRegistro.Checked)
		{
			PedirRegistro();
		}
	}

	private void BUtilizar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBTipo.Text, "SQL", TextCompare: false) == 0)
		{
			try
			{
				bool flag = true;
				servidorlab = "Provider=SQLOLEDB; data source=" + TBUbicacion.Text + "; initial catalog= " + TBBase.Text + "; user id= " + TBUsuario.Text + "; password= " + TBClave.Text + ";";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT table_name FROM information_schema.tables WHERE table_type= 'base table'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string left = oleDbDataReader["table_name"].ToString();
							if (Operators.CompareString(left, "parametrosgloL", TextCompare: false) == 0)
							{
								flag = false;
								break;
							}
						}
					}
				}
				Class4.EscribirUbicacion2(ruta, archivo2, CBTipo.Text, TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
				if (flag)
				{
					MessageBox.Show("Será creada la estructura de la Base de Datos indicada", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					CrearBaseSql(TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Error en la base de datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				if (MessageBox.Show("Dejar creado archivo de conexión?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					Class4.EscribirUbicacion2(ruta, archivo2, CBTipo.Text, TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
					ProjectData.EndApp();
				}
				servidorlab = "?";
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (Operators.CompareString(CBTipo.Text, "MDB", TextCompare: false) == 0)
		{
			try
			{
				servidorlab = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + TBUbicacion.Text + "\\" + TBBase.Text + ".mdb";
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
						}
					}
				}
				Class4.EscribirUbicacion2(ruta, archivo2, CBTipo.Text, TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (MessageBox.Show("No existe una Base de Datos definida con los parámetros indicados.\r\nCrear nueva Base de Datos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					servidorlab = "?";
					ProjectData.ClearProjectError();
					return;
				}
				CrearBaseMdb(TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
				ProjectData.ClearProjectError();
			}
		}
		if ((Operators.CompareString(CBTipo.Text, "MYS", TextCompare: false) == 0) | (Operators.CompareString(CBTipo.Text, "ORA", TextCompare: false) == 0))
		{
			MessageBox.Show("Tipo de Base de Datos aún no implementado en esta versión del Sistema", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBTipo.Focus();
			return;
		}
		GBBase.Visible = false;
		CHBBase.Checked = true;
		LServidor.Text = servidorlab;
		admin = BuscarAdmin();
		if (Operators.CompareString(admin, "?", TextCompare: false) != 0)
		{
			CHBAdmin.Checked = true;
		}
		estacion = Class4.LeerEstacion(ruta, archivon);
		if (Operators.CompareString(estacion, "?", TextCompare: false) != 0 && !ExisteEstacion(estacion))
		{
			estacion = "?";
		}
		if (Operators.CompareString(estacion, "?", TextCompare: false) != 0)
		{
			CHBEstacion.Checked = true;
		}
		TSSLEstacion.Text = estacion;
		if (EsServidor(estacion))
		{
			TSSLServidor.Text = "(S)";
		}
		registro = BuscarLicencia();
		ComprobarRegistro();
		if ((Operators.CompareString(registro, "?", TextCompare: false) != 0) & (Operators.CompareString(registro, ">", TextCompare: false) != 0))
		{
			CHBRegistro.Checked = true;
		}
		if (Operators.CompareString(registro, "?", TextCompare: false) != 0)
		{
			LCliente.Text = NombreDeCliente();
		}
		switch (EstadoCliente())
		{
		case "0":
			ActivarModoConsulta(consulta: false);
			break;
		case "1":
			ActivarModoConsulta(consulta: true);
			break;
		}
		if (!CHBAdmin.Checked)
		{
			PedirAdmin();
			return;
		}
		if (!CHBEstacion.Checked)
		{
			PedirEstacion();
			return;
		}
		if (!CHBRegistro.Checked)
		{
			PedirRegistro();
			return;
		}
		PanelInst.Visible = false;
		LEstadoInst.Visible = false;
		BContinuar.Visible = false;
		if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			HabilitarSesionD();
		}
		if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			HabilitarSesionB();
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBAdmin.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación del Nombre", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBAdmin.Focus();
			return;
		}
		if (Operators.CompareString(TBClaveAdm.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Clave de Acceso", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBClaveAdm.Focus();
			return;
		}
		if (TBClaveAdm.TextLength < 4)
		{
			MessageBox.Show("La Clave de Acceso debe tener 4 caracteres como mínimo (máximo 10)", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBClaveAdm.Focus();
			return;
		}
		if (Operators.CompareString(TBClaveAdm.Text, TBConfirmacion.Text, TextCompare: false) != 0)
		{
			MessageBox.Show("La Clave no concuerda con la Confirmación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBClaveAdm.Focus();
			return;
		}
		if (ExisteUsuario("nombre", TBAdmin.Text))
		{
			MessageBox.Show("Ya existe Usuario con este nombre", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBClaveAdm.Focus();
			return;
		}
		string text = "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, admin, formato, ingreso, ingresos, habilitado) VALUES ('admin', '" + TBAdmin.Text + "', '" + TBClaveAdm.Text + "', '" + text + "', 1, '100', 1, 10, 1)";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			cmdText = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, admin, formato, ingreso, ingresos, habilitado) VALUES ('nobel', 'Nobel', '####', '" + text + "', 2, '100', 1, 10, 1)";
		}
		if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			cmdText = "INSERT INTO usuariosL (codigo, nombre, acceso, perfil, admin, formato, ingreso, ingresos, habilitado) VALUES ('neolb', 'NeoLab', '####', '" + text + "', 2, '100', 1, 10, 1)";
		}
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		GBUsuario.Visible = false;
		CHBAdmin.Checked = true;
		estacion = Class4.LeerEstacion(ruta, archivon);
		if (Operators.CompareString(estacion, "?", TextCompare: false) != 0 && !ExisteEstacion(estacion))
		{
			estacion = "?";
		}
		if (Operators.CompareString(estacion, "?", TextCompare: false) != 0)
		{
			CHBEstacion.Checked = true;
		}
		TSSLEstacion.Text = estacion;
		if (EsServidor(estacion))
		{
			TSSLServidor.Text = "(S)";
		}
		registro = BuscarLicencia();
		ComprobarRegistro();
		if ((Operators.CompareString(registro, "?", TextCompare: false) != 0) & (Operators.CompareString(registro, ">", TextCompare: false) != 0))
		{
			CHBRegistro.Checked = true;
		}
		if (Operators.CompareString(registro, "?", TextCompare: false) != 0)
		{
			LCliente.Text = NombreDeCliente();
		}
		switch (EstadoCliente())
		{
		case "0":
			ActivarModoConsulta(consulta: false);
			break;
		case "1":
			ActivarModoConsulta(consulta: true);
			break;
		}
		if (!CHBEstacion.Checked)
		{
			PedirEstacion();
			return;
		}
		if (!CHBRegistro.Checked)
		{
			PedirRegistro();
			return;
		}
		PanelInst.Visible = false;
		LEstadoInst.Visible = false;
		BContinuar.Visible = false;
		if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			HabilitarSesionD();
		}
		if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			HabilitarSesionB();
		}
	}

	private void BDefinir_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBDescripcion.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta Descripción de la Estación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBDescripcion.Focus();
			return;
		}
		if (!Versioned.IsNumeric(TBNumero.Text))
		{
			TBNumero.Text = SgteNumero();
		}
		while (ExisteEstacion(TBNumero.Text))
		{
			if (Operators.CompareString(TBNumero.Text, "99", TextCompare: false) == 0)
			{
				TBNumero.Text = "01";
			}
			else
			{
				TBNumero.Text = checked(Conversions.ToInteger(TBNumero.Text) + 1).ToString("00");
			}
		}
		bool flag = true;
		string text = "";
		string text2 = TBNumero.Text;
		int num = 0;
		if (CHSatelite.Checked)
		{
			num = 1;
		}
		int num2 = 0;
		if (CHServidor.Checked)
		{
			text = Class4.LeerSerieLogica();
			string left = ServidorRegistrado();
			if (Operators.CompareString(left, "?", TextCompare: false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string text3 = "INSERT INTO parametrosgloL (laboratorio, licencia, serie, servidor, instancia1, instancia2, instancia3, ayuda, bloqueo, digito, cedulaobl, centroobl, sexoobl, edadobl, idpac, prestacion, generico, docpago, docingreso, numeracion, orden, enter, valor, recepcion0, planillah, mayusculas, iniciales, compuesto, satelite, subcarpetas, alternativo, nopagos, alterados, tipobloqueo, distribucion, redundantes, sinexs, vih, logo, frecuencias, alterI, alterS, criticoI, criticoS, marca, pagodirecto, acumulativo, version, actualizada, revision, finicio, ftermino, multiple, integracion, auto, sinbd, especifico, volumen, ipwebalt, usuariowebalt, accesowebalt, marcas, bdweb, bdweb2, bdweb0, ftpweb, ftpweb2, ftpweb0, incorporacion, web, hoja1, hoja2, listado1, recibo1, modo, posiciones, origen, preferencia, cupos, central, critico, id, externo, pendientes, confirmado, exclusiones, contenido, recepcion, resiguales, eliminacion, colinf, encabezados, alcance, separados, externo, pre) VALUES ('";
				text3 = text3 + "', '', '" + text + "', '" + text2 + "', 0, 0, 0, '', 0, 1, 0, 0, 0, 0, '?', 'Examen', 'Fonasa', 'Bono', 'Orden', 'sistema', 'ganual', 0, 1, 0, 1, 0, 0, '1', " + Conversions.ToString(num) + ", 0, 0, 0, 0, 1, '1202526702351120125018001740150', 0, 1, 0, 1, '0000000000000000', '(<)', '(>)', '(<<)', '(>>)', '>', 0, 1, '', 0, 0, '" + Class4.FechaInicio() + "', '', 0, 0, 1, 0, '1', 0, '', '', '', ';|>|(<)|(>)|(<<)|(>>)', ';;;', ';;;', ';;;', ';;;', ';;;', ';;;', 0, 0, '54|2|C', '50|1|C', '54|1', '0', 0, 1, 0, 32, -1, 0, 1, '', 1, 0, '', '', 0, 0, 0, 0, 9, ';;;;;', 0, 0, 0, 0)";
				OleDbCommand oleDbCommand = new OleDbCommand(text3, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else if (Operators.CompareString(left, text2, TextCompare: false) != 0)
			{
				if (EsAlternativo())
				{
					MessageBox.Show("Ya existe un Servidor definido en el Sistema", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					CHServidor.Checked = false;
				}
				else if (MessageBox.Show("Ya existe un servidor definido en el Sistema, \rdesignar esta estación como nuevo servidor?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE parametrosgloL SET servidor= '" + text2 + "', serie= '" + text + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
				}
				else
				{
					CHServidor.Checked = false;
				}
			}
		}
		if (flag)
		{
			ActualizarP0();
			if (CHServidor.Checked)
			{
				num2 = 1;
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			string text4 = "INSERT INTO parametroslocL (version, estacion, nombre, descripcion, serie, servidor, selmultiple, bonounico, impretiq, puerto, formato, ancho, margen1, margen2, margen3, separacion, ingunico, satelite, auto, dedicado, ingreso, red, parcial, predeterminado, interaccion, propio, externo, recepcion, puerto2, historico, virtual) VALUES ('";
			text4 = text4 + "', '" + text2 + "', '" + TBNombre.Text + "', '" + TBDescripcion.Text + "', '" + text + "', " + Conversions.ToString(num2) + ", 1, 0, 0, 'R', 1, 0, 0, 0, 0, 0, 0, " + Conversions.ToString(num) + ", 0, '', 0, 1, 0, 0, '000000000000000000000000000000', '', '', 0, '', 0, '')";
			OleDbCommand oleDbCommand3 = new OleDbCommand(text4, oleDbConnection3);
			oleDbConnection3.Open();
			object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			oleDbConnection3.Close();
		}
		GBEstacion.Visible = false;
		CHBEstacion.Checked = true;
		TSSLEstacion.Text = text2;
		if (CHServidor.Checked)
		{
			TSSLServidor.Text = "(S)";
		}
		else
		{
			TSSLServidor.Text = "";
		}
		registro = BuscarLicencia();
		ComprobarRegistro();
		if ((Operators.CompareString(registro, "?", TextCompare: false) != 0) & (Operators.CompareString(registro, ">", TextCompare: false) != 0))
		{
			CHBRegistro.Checked = true;
		}
		if (Operators.CompareString(registro, "?", TextCompare: false) != 0)
		{
			LCliente.Text = NombreDeCliente();
		}
		switch (EstadoCliente())
		{
		case "0":
			ActivarModoConsulta(consulta: false);
			break;
		case "1":
			ActivarModoConsulta(consulta: true);
			break;
		}
		if (!CHBRegistro.Checked)
		{
			PedirRegistro();
			return;
		}
		PanelInst.Visible = false;
		LEstadoInst.Visible = false;
		BContinuar.Visible = false;
		if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			HabilitarSesionD();
		}
		if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			HabilitarSesionB();
		}
		maestra = true;
	}

	private void BRegistrar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCliente.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ingresar Nombre del Laboratorio", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCliente.Focus();
			return;
		}
		string serie = SerieDeServidor();
		licencia = BuscarActivacion(TBCliente.Text, serie);
		if (Operators.CompareString(licencia, "?", TextCompare: false) == 0)
		{
			PedirActivacion(TBCliente.Text, serie);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE parametrosgloL SET laboratorio= '" + TBCliente.Text + "', licencia= ''";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			MessageBox.Show("El Código de Activación ha sido solicitado.\rla instalación concluirá cuando el código sea generado...", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (Operators.CompareString(licencia, "??", TextCompare: false) == 0)
		{
			MessageBox.Show("Aún no ha sido generado Código de Activación para " + TBCliente.Text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "UPDATE parametrosgloL SET laboratorio= '" + TBCliente.Text + "', licencia= '" + licencia + "'";
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			CHBRegistro.Checked = true;
			GBLicencia.Visible = false;
			TSSLEstado.Text = "Instalación finalizada";
			MessageBox.Show("Sistema activado para " + TBCliente.Text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		PanelInst.Visible = false;
		LEstadoInst.Visible = false;
		BContinuar.Visible = false;
		if (CHBRegistro.Checked)
		{
			if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				HabilitarSesionD();
			}
			if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				HabilitarSesionB();
			}
		}
	}

	private void BTemp_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCliente.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ingresar Nombre del Laboratorio", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCliente.Focus();
			return;
		}
		string right = AccesoDe(LSistema.Text);
		string text = DateAndTime.Now.Year.ToString();
		text = text.Substring(3, 1) + text.Substring(2, 1) + text.Substring(1, 1) + text.Substring(0, 1);
		if ((Operators.CompareString(TBClaveAct.Text, right, TextCompare: false) != 0) & (Operators.CompareString(TBClaveAct.Text, text, TextCompare: false) != 0))
		{
			MessageBox.Show("clave de activación no válida!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.EndApp();
		}
		string text2 = SerieDeServidor();
		string text3 = TBCliente.Text + text2;
		int num = 0;
		int num2 = 1;
		int length = text3.Length;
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
				num += Strings.Asc(Strings.Mid(text3, num3, 1));
				if (num2 < 10000000)
				{
					num2 *= Strings.Asc(Strings.Mid(text3, num3, 1));
				}
				num3++;
			}
			string str = Strings.Left(Strings.Format(num2), 3) + Strings.Right(Strings.Format(num, "000"), 3);
			string str2 = "31-12-19";
			string text4 = Strings.Mid(str, 1, 1) + Strings.Mid(str2, 7, 1) + Strings.Mid(str, 2, 1) + Strings.Mid(str2, 4, 1) + Strings.Mid(str, 3, 1) + Strings.Mid(str2, 1, 1) + Strings.Mid(str, 4, 1) + Strings.Mid(str2, 8, 1) + Strings.Mid(str, 5, 1) + Strings.Mid(str2, 5, 1) + Strings.Mid(str, 6, 1) + Strings.Mid(str2, 2, 1);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE parametrosgloL SET laboratorio= '" + TBCliente.Text + "', licencia= '" + text4 + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			CHBRegistro.Checked = true;
			GBLicencia.Visible = false;
			TSSLEstado.Text = "Instalación finalizada";
			LCliente.Text = TBCliente.Text;
			MessageBox.Show("Sistema activado para " + TBCliente.Text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			PanelInst.Visible = false;
			LEstadoInst.Visible = false;
			BContinuar.Visible = false;
			if (CHBRegistro.Checked)
			{
				if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					HabilitarSesionD();
				}
				if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					HabilitarSesionB();
				}
			}
		}
	}

	private void BIngresar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBAcceso.Text, "", TextCompare: false) == 0)
		{
			CBUsuario.Focus();
			return;
		}
		string text = DateAndTime.Now.Year.ToString();
		text = text.Substring(3, 1) + text.Substring(2, 1) + text.Substring(1, 1) + text.Substring(0, 1);
		bool flag = false;
		checked
		{
			if ((Operators.CompareString(TBAcceso.Text.ToLower(), AccesoDe(CBUsuario.Text).ToLower(), TextCompare: false) == 0) | ((Operators.CompareString(TBAcceso.Text, text, TextCompare: false) == 0) & maestra))
			{
				flag = true;
				LPerfil.Text = PerfilDe(CBUsuario.Text);
			}
			else
			{
				MessageBox.Show("código de acceso no válido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
				veces++;
				if (veces == 3)
				{
					ProjectData.EndApp();
				}
			}
			if (flag)
			{
				IniciarSesion();
				return;
			}
			TBAcceso.Text = "";
			TBAcceso.Focus();
		}
	}

	private void BRuta_Click(object sender, EventArgs e)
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
				string text = Class4.LeerUbicacion2(folderBrowserDialog.SelectedPath, archivo2, datos4: true);
				if (Operators.CompareString(text, "?", TextCompare: false) != 0)
				{
					TBUbicacion.Text = Strings.Mid(text, 1, 15).Trim();
					TBBase.Text = Strings.Mid(text, 16, 15).Trim();
					TBUsuario.Text = Strings.Mid(text, 31, 15).Trim();
					TBClave.Text = Strings.Mid(text, 46, 15).Trim();
				}
				else
				{
					TBUbicacion.Text = "";
					TBBase.Text = "";
					TBUsuario.Text = "";
					TBClave.Text = "";
				}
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

	private void BEstaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Estaciones.ShowDialog();
	}

	private void CBUsuario_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBAcceso.Focus();
		}
	}

	private void TBAcceso_GotFocus(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBUsuario.Text, "", TextCompare: false) != 0)
		{
			TBC.Text = AccesoDe(CBUsuario.Text).ToLower();
			string text = DateAndTime.Now.Year.ToString();
			TBU.Text = text.Substring(3, 1) + text.Substring(2, 1) + text.Substring(1, 1) + text.Substring(0, 1);
		}
	}

	private void TBAcceso_TextChanged(object sender, EventArgs e)
	{
		bool flag = false;
		checked
		{
			if ((Operators.CompareString(TBAcceso.Text.ToLower(), TBC.Text, TextCompare: false) == 0) | ((Operators.CompareString(TBAcceso.Text, TBU.Text, TextCompare: false) == 0) & maestra))
			{
				flag = true;
				LPerfil.Text = PerfilDe(CBUsuario.Text);
			}
			else if (TBAcceso.Text.Length == TBC.Text.Length)
			{
				veces++;
				if (veces == 5)
				{
					ProjectData.EndApp();
				}
			}
			if (flag)
			{
				IniciarSesion();
			}
		}
	}

	private void TBAcceso_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void TBNumero_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void CrearBaseSql(string ubicacion, string catalogo, string usuario, string clave)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=SQLOLEDB; data source= " + ubicacion + "; initial catalog= " + catalogo + "; user id= " + usuario + "; password= " + clave + ";");
		checked
		{
			try
			{
				string text = Strings.Format(DateAndTime.Now.Year, "0000") + Strings.Format(DateAndTime.Now.Month, "00");
				string[] array = new string[157];
				string cmdText = "USE " + catalogo + "\r\nCREATE TABLE agrupacionesL (numero SmallInt, codigo NvarChar(5), nombre NVarChar(50), contenido NVarChar(150), asociado NVarChar(5))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE analizadoresL (nombre NVarChar(50), tipo SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE condicionesL (codigo NVarChar(15), descripcion NvarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE controlesdefL (lote NVarChar(25), examen NVarChar(15), nivel NVarChar(15), habilitado SmallInt, fvencimiento NVarChar(10), fecha BigInt, inferior NVarChar(10), superior NVarChar(10), media NVarChar(10), desviacion NvarChar(10), limite1 NVarChar(50), inferior1 NVarChar(10), superior1 NVarChar(10), media1 NVarChar(10), desviacion1 NvarChar(10), limite2 NVarChar(50), inferior2 NVarChar(10), superior2 NVarChar(10), media2 NVarChar(10), desviacion2 NvarChar(10), limite3 NVarChar(50), inferior3 NVarChar(10), superior3 NVarChar(10), media3 NVarChar(10), desviacion3 NvarChar(10), limite4 NVarChar(50), inferior4 NVarChar(10), superior4 NVarChar(10), media4 NVarChar(10), desviacion4 NvarChar(10), limite5 NVarChar(50), inferior5 NVarChar(10), superior5 NVarChar(10), media5 NVarChar(10), desviacion5 NvarChar(10), limite6 NVarChar(50), inferior6 NVarChar(10), superior6 NVarChar(10), media6 NVarChar(10), desviacion6 NvarChar(10), limite7 NVarChar(50), inferior7 NVarChar(10), superior7 NVarChar(10), media7 NVarChar(10), desviacion7 NvarChar(10), limite8 NVarChar(50), inferior8 NVarChar(10), superior8 NVarChar(10), media8 NVarChar(10), desviacion8 NvarChar(10), limite9 NVarChar(50), inferior9 NVarChar(10), superior9 NVarChar(10), media9 NVarChar(10), desviacion9 NvarChar(10), limite10 NVarChar(50), inferior10 NVarChar(10), superior10 NVarChar(10), media10 NVarChar(10), desviacion10 NvarChar(10))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE controlesdetL (fecha BigInt, hora Int, lote NVarChar(25), examen NVarChar(15), nivel NvarChar(15), linea SmallInt, valor NVarChar(10), obs NVarChar(50), habilitado SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE controlesgruL (codigo NVarChar(5), perfil NVarChar(5), nivel NVarChar(15), cbarra NVarChar(10))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE correlativosL (tipo NvarChar(2), correlativo BigInt, dd SmallInt, mm SmallInt, aa Int, elemento NVarChar(5))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE elementosdefL (numero SmallInt, nombre NVarChar(50), tipo NVarChar(1), posicion SmallInt, activo SmallInt, obligatorio SmallInt, informe SmallInt, costo SmallInt, barra SmallInt, listado SmallInt, columna SmallInt, estadistica SmallInt, asociados NVarChar(15))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				string text2 = "INSERT INTO elementosdefL (numero, nombre, tipo, posicion, activo, obligatorio, informe, costo, barra, listado, columna, estadistica, asociados) VALUES (";
				array[0] = text2 + "1, 'Centro', 'E', 1, 1, 0, 1, 1, 1, 10, 14, 1, '')";
				array[1] = text2 + "2, 'Sección', 'E', 2, 1, 0, 0, 0, 0, 10, 0, 0, '')";
				array[2] = text2 + "3, 'SubSección', 'E', 3, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[3] = text2 + "4, 'Segmento', 'E', 4, 1, 0, 0, 0, 1, 0, 0, 0, '')";
				array[4] = text2 + "5, 'Programa', 'O', 1, 1, 0, 1, 1, 0, 10, 15, 1, '')";
				array[5] = text2 + "6, 'Previsión', 'O', 2, 1, 0, 1, 1, 0, 10, 16, 1, '')";
				array[6] = text2 + "7, 'Médico', 'O', 3, 1, 0, 1, 1, 0, 10, 17, 1, '')";
				array[7] = text2 + "8, 'Servicio', 'O', 4, 1, 0, 1, 1, 0, 10, 18, 1, '')";
				array[8] = text2 + "9, 'Sector', 'O', 5, 1, 0, 1, 1, 0, 10, 19, 1, '')";
				array[9] = text2 + "10, 'Convenio', 'O', 6, 1, 0, 1, 1, 0, 10, 20, 1, '')";
				array[10] = text2 + "11, 'Expediente', 'P', 1, 1, 0, 1, 0, 0, 10, 9, 1, '')";
				array[11] = text2 + "12, 'Antecedentes', 'P', 2, 1, 0, 1, 0, 0, 10, 10, 1, '')";
				array[12] = text2 + "13, 'Dirección', 'P', 3, 1, 0, 1, 0, 0, 0, 11, 1, '')";
				array[13] = text2 + "14, 'Fono', 'P', 4, 1, 0, 1, 0, 0, 0, 12, 1, '')";
				array[14] = text2 + "15, 'Apoderado', 'P', 5, 1, 0, 1, 0, 0, 0, 13, 1, '')";
				array[15] = text2 + "16, 'Característica', 'I', 1, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[16] = text2 + "17, 'Tipo de Muestra', 'I', 2, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[17] = text2 + "18, 'Insumo', 'I', 3, 1, 0, 0, 0, 1, 0, 0, 0, '')";
				array[18] = text2 + "19, 'Antibiótico', 'I', 4, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[19] = text2 + "20, 'Bacteria', 'I', 5, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[20] = text2 + "21, 'Prestador', 'C', 1, 1, 0, 0, 0, 0, 12, 0, 0, '')";
				array[21] = text2 + "22, 'Forma', 'C', 2, 1, 0, 0, 0, 0, 12, 0, 0, '')";
				array[22] = text2 + "23, '(no definido)', 'C', 3, 1, 0, 0, 0, 0, 0, 0, 0, '')";
				array[23] = text2 + "24, 'Sexo', '', 0, 1, 0, 1, 0, 1, 10, 5, 1, '')";
				array[24] = text2 + "25, 'Edad', '', 0, 1, 0, 1, 0, 1, 10, 7, 1, '')";
				array[25] = text2 + "26, 'Fecha Nacimiento', '', 0, 1, 0, 1, 0, 0, 10, 6, 1, '')";
				array[26] = text2 + "27, 'Fecha Ingreso', '', 0, 1, 0, 1, 0, 1, 10, 1, 1, '')";
				array[27] = text2 + "28, 'Fecha Análisis', '', 0, 1, 0, 1, 0, 0, 0, 0, 0, '')";
				array[28] = text2 + "29, 'Fecha Impresión', '', 0, 1, 0, 1, 0, 0, 0, 0, 0, '')";
				array[29] = text2 + "30, 'Orden', '', 0, 1, 0, 1, 0, 1, 10, 2, 1, '')";
				array[30] = text2 + "31, 'Nombre', '', 0, 1, 0, 1, 0, 1, 10, 4, 1, '')";
				array[31] = text2 + "32, 'Rut', '', 0, 1, 0, 1, 0, 1, 10, 3, 1, '')";
				array[32] = text2 + "33, 'SubSegmento', '', 0, 1, 0, 0, 0, 1, 0, 0, 0, '')";
				array[33] = text2 + "34, 'Fecha T. Muestra', '', 0, 1, 0, 1, 0, 0, 0, 0, 0, '')";
				array[34] = text2 + "35, 'Fecha Recepción', '', 0, 1, 0, 1, 0, 0, 0, 0, 0, '')";
				array[35] = text2 + "36, 'Urgente', '', 0, 0, 0, 0, 0, 0, 10, 0, 0, '')";
				array[36] = text2 + "37, 'Observación', '', 0, 0, 0, 1, 0, 0, 10, 21, 1, '')";
				array[37] = text2 + "38, 'Código Prestación', '', 0, 0, 0, 0, 0, 0, 11, 0, 0, '')";
				array[38] = text2 + "39, 'Prestación', '', 0, 0, 0, 0, 0, 1, 11, 0, 0, '')";
				array[39] = text2 + "40, 'Estado', '', 0, 0, 0, 0, 0, 0, 11, 0, 0, '')";
				array[40] = text2 + "41, 'Costo', '', 0, 0, 0, 0, 0, 0, 12, 0, 0, '')";
				array[41] = text2 + "42, 'Pago', '', 0, 0, 0, 0, 0, 0, 12, 0, 0, '')";
				array[42] = text2 + "43, 'Documento', '', 0, 0, 0, 0, 0, 0, 12, 0, 0, '')";
				array[43] = text2 + "44, 'Fecha Pago', '', 0, 0, 0, 0, 0, 0, 12, 0, 0, '')";
				array[44] = text2 + "45, 'Grupo Etario', '', 0, 0, 0, 0, 0, 0, 0, 8, 1, '')";
				array[45] = text2 + "50, 'Número Unico', '', 0, 0, 0, 1, 0, 0, 10, 0, 0, '')";
				array[46] = text2 + "51, 'Aviso', '', 0, 0, 0, 1, 0, 0, 10, 0, 0, '')";
				int num = 0;
				int num2;
				int num3;
				do
				{
					oleDbCommand.CommandText = array[num];
					oleDbCommand.ExecuteNonQuery();
					num++;
					num2 = num;
					num3 = 46;
				}
				while (num2 <= num3);
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE elementosdetL (numero SmallInt, codigo NvarChar(5), nombre NVarChar(50), sigla NVarChar(5), compacto NVarChar(50), habilitado SmallInt, selecto SmallInt, inicial BigInt, cupo BigInt, alternativa BigInt, formato SmallInt, base NVarChar(100), grupo NVarChar(5), ";
				cmdText += "asociado1 NVarChar(15), asociado2 NVarChar(15), asociado3 NVarChar(15), asociado4 NVarChar(15), asociado5 NVarChar(15), asociado6 NVarChar(15), asociado7 NVarChar(15), asociado8 NVarChar(15), asociado9 NVarChar(15), asociado10 NVarChar(15), ";
				cmdText += "asociado11 NVarChar(15), asociado12 NVarChar(15), asociado13 NVarChar(15), asociado14 NVarChar(15), asociado15 NVarChar(15), asociado16 NVarChar(15), asociado17 NVarChar(15), asociado18 NVarChar(15), asociado19 NVarChar(15), asociado20 NVarChar(15), ";
				cmdText += "asociado21 NVarChar(15), asociado22 NVarChar(15), asociado23 NVarChar(15), asociado24 NVarChar(15), asociado25 NVarChar(15), asociado26 NVarChar(15), asociado27 NVarChar(15), asociado28 NVarChar(15), asociado29 NVarChar(15), asociado30 NVarChar(15), ";
				cmdText += "asociado31 NVarChar(15), asociado32 NVarChar(15), asociado33 NVarChar(15), asociado34 NVarChar(15), asociado35 NVarChar(15), asociado36 NVarChar(15), asociado37 NVarChar(15), asociado38 NVarChar(15), asociado39 NVarChar(15), asociado40 NVarChar(15), ";
				cmdText += "asociado41 NVarChar(15), asociado42 NVarChar(15), asociado43 NVarChar(15), asociado44 NVarChar(15), asociado45 NVarChar(15), asociado46 NVarChar(15), asociado47 NVarChar(15), asociado48 NVarChar(15), asociado49 NVarChar(15), asociado50 NVarChar(15))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE elementosinfL (conjunto SmallInt, elemento SmallInt, numero SmallInt, nombre NVarChar(50), posicionx SmallInt, posiciony SmallInt, seccion NVarChar(1), tipo NVarChar(1), habilitado SmallInt, formato NVarChar(50), ajustex SmallInt, ajustey SmallInt, contenido NVarChar(250), ubicacion NVarChar(50), imagen Image)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				text2 = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
				array[0] = text2 + "0, 0, 0, 'logo', 1, 1, 'I', 'I', 0, '100', 0, 0, '', '')";
				array[1] = text2 + "0, 1, 0, 'linea1', 1, 1, 'I', 'T', 0, 'negrita   verdana   1400', 0, 0, '', '')";
				array[2] = text2 + "0, 2, 0, 'linea2', 1, 1, 'I', 'T', 0, 'normal    verdana   1200', 0, 0, '', '')";
				array[3] = text2 + "0, 3, 0, 'linea3', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[4] = text2 + "0, 4, 0, 'linea4', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[5] = text2 + "0, 5, 0, 'linea5', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[6] = text2 + "0, 6, 0, 'linea6', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[7] = text2 + "0, 7, 0, 'linea7', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[8] = text2 + "0, 8, 0, 'linea8', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[9] = text2 + "0, 9, 0, 'linea9', 1, 1, 'I', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[10] = text2 + "0, 10, 0, 'subtitA', 1, 1, 'E', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[11] = text2 + "0, 11, 0, 'subtitB', 1, 1, 'E', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[12] = text2 + "0, 12, 1, 'parametro1', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[13] = text2 + "0, 13, 5, 'parametro2', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[14] = text2 + "0, 14, 6, 'parametro3', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[15] = text2 + "0, 15, 7, 'parametro4', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[16] = text2 + "0, 16, 8, 'parametro5', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[17] = text2 + "0, 17, 9, 'parametro6', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[18] = text2 + "0, 18, 10, 'parametro7', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[19] = text2 + "0, 19, 30, 'parametro8', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[20] = text2 + "0, 20, 27, 'parametro9', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[21] = text2 + "0, 21, 28, 'parametro10', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[22] = text2 + "0, 22, 29, 'parametro11', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[23] = text2 + "0, 23, 31, 'parametro12', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[24] = text2 + "0, 24, 32, 'parametro13', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[25] = text2 + "0, 25, 24, 'parametro14', 1, 1, 'E', 'R', 0, 'cursiva   verdana   100|normal    verdana   100', 0, 0, '', '')";
				array[26] = text2 + "0, 30, 0, 'firma', 1, 1, 'P', 'F', 0, '100', 0, 0, '', '')";
				array[27] = text2 + "0, 31, 1, 'literal1firma', 4, 4, 'P', 'D', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[28] = text2 + "0, 32, 2, 'literal2firma', 4, 5, 'P', 'D', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[29] = text2 + "0, 33, 3, 'literal3firma', 4, 6, 'P', 'D', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[30] = text2 + "0, 34, 0, 'literal1pie', 1, 7, 'P', 'T', 0, 'normal    verdana   0800', 0, 0, '', '')";
				array[31] = text2 + "0, 35, 0, 'literal2pie', 1, 8, 'P', 'T', 0, 'normal    verdana   0800', 0, 0, '', '')";
				array[32] = text2 + "0, 36, 0, 'literal3pie', 1, 9, 'P', 'T', 0, 'normal    verdana   0800', 0, 0, '', '')";
				array[33] = text2 + "0, 37, 0, 'literal1firma2', 1, 4, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[34] = text2 + "0, 38, 0, 'literal2firma2', 1, 5, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[35] = text2 + "0, 39, 0, 'literal3firma2', 1, 6, 'P', 'T', 0, 'normal    verdana   1000', 0, 0, '', '')";
				array[36] = text2 + "0, 40, 0, 'firma2', 1, 1, 'P', 'I', 0, '100', 0, 0, '', '')";
				array[37] = text2 + "1, 0, 0, 'codigob', 1, 1, 'B', 'C', 0, '2108008', 0, 0, '', '')";
				array[38] = text2 + "1, 1, 0, 'texto1', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[39] = text2 + "1, 2, 0, 'texto2', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[40] = text2 + "1, 3, 0, 'texto3', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[41] = text2 + "1, 4, 0, 'texto4', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[42] = text2 + "1, 5, 0, 'texto5', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[43] = text2 + "1, 6, 0, 'texto6', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[44] = text2 + "1, 7, 0, 'texto7', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[45] = text2 + "1, 8, 0, 'texto8', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[46] = text2 + "1, 9, 0, 'texto9', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[47] = text2 + "2, 10, 0, 'codigob', 1, 1, 'B', 'C', 0, '2108008', 0, 0, '', '')";
				array[48] = text2 + "2, 11, 0, 'texto1', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[49] = text2 + "2, 12, 0, 'texto2', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[50] = text2 + "2, 13, 0, 'texto3', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[51] = text2 + "2, 14, 0, 'texto4', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[52] = text2 + "2, 15, 0, 'texto5', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[53] = text2 + "2, 16, 0, 'texto6', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[54] = text2 + "2, 17, 0, 'texto7', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[55] = text2 + "2, 18, 0, 'texto8', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[56] = text2 + "2, 19, 0, 'texto9', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[57] = text2 + "3, 20, 0, 'codigob', 1, 1, 'B', 'C', 0, '2108008', 0, 0, '', '')";
				array[58] = text2 + "3, 21, 0, 'texto1', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[59] = text2 + "3, 22, 0, 'texto2', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[60] = text2 + "3, 23, 0, 'texto3', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[61] = text2 + "3, 24, 0, 'texto4', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[62] = text2 + "3, 25, 0, 'texto5', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[63] = text2 + "3, 26, 0, 'texto6', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[64] = text2 + "3, 27, 0, 'texto7', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[65] = text2 + "3, 28, 0, 'texto8', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[66] = text2 + "3, 29, 0, 'texto9', 1, 1, 'B', 'T', 0, '02120', 0, 0, '', '')";
				array[67] = text2 + "0, 1, 1, 'contenido1', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[68] = text2 + "0, 2, 2, 'contenido2', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[69] = text2 + "0, 3, 3, 'contenido3', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[70] = text2 + "0, 4, 4, 'contenido4', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[71] = text2 + "0, 5, 5, 'contenido5', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[72] = text2 + "0, 6, 6, 'contenido6', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[73] = text2 + "0, 7, 7, 'contenido7', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[74] = text2 + "0, 8, 8, 'contenido8', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[75] = text2 + "0, 9, 9, 'contenido9', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[76] = text2 + "0, 10, 10, 'contenido10', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[77] = text2 + "0, 11, 11, 'contenido11', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[78] = text2 + "0, 12, 12, 'contenido12', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[79] = text2 + "0, 13, 13, 'contenido13', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[80] = text2 + "0, 14, 46, 'texto1', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[81] = text2 + "0, 15, 47, 'texto2', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[82] = text2 + "0, 16, 48, 'texto3', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[83] = text2 + "0, 17, 49, 'texto4', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[84] = text2 + "0, 18, 18, 'detalle1', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[85] = text2 + "0, 19, 19, 'detalle2', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[86] = text2 + "0, 20, 20, 'detalle3', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[87] = text2 + "1, 1, 1, 'contenido1', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[88] = text2 + "1, 2, 2, 'contenido2', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[89] = text2 + "1, 3, 3, 'contenido3', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[90] = text2 + "1, 4, 4, 'contenido4', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[91] = text2 + "1, 5, 5, 'contenido5', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[92] = text2 + "1, 6, 6, 'contenido6', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[93] = text2 + "1, 7, 7, 'contenido7', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[94] = text2 + "1, 8, 8, 'contenido8', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[95] = text2 + "1, 9, 9, 'contenido9', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[96] = text2 + "1, 10, 10, 'contenido10', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[97] = text2 + "1, 11, 11, 'contenido11', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[98] = text2 + "1, 12, 12, 'contenido12', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[99] = text2 + "1, 13, 13, 'contenido13', 8, 9, 'H', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[100] = text2 + "1, 14, 46, 'texto1', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[101] = text2 + "1, 15, 47, 'texto2', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[102] = text2 + "1, 16, 48, 'texto3', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[103] = text2 + "1, 17, 49, 'texto4', 9, 9, 'H', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[104] = text2 + "1, 18, 18, 'detalle1', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[105] = text2 + "1, 19, 19, 'detalle2', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[106] = text2 + "1, 20, 20, 'detalle3', 10, 9, 'H', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[107] = text2 + "0, 21, 21, 'contenido1', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[108] = text2 + "0, 22, 22, 'contenido2', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[109] = text2 + "0, 23, 23, 'contenido3', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[110] = text2 + "0, 24, 24, 'contenido4', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[111] = text2 + "0, 25, 25, 'contenido5', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[112] = text2 + "0, 26, 26, 'contenido6', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[113] = text2 + "0, 27, 27, 'contenido7', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[114] = text2 + "0, 28, 28, 'contenido8', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[115] = text2 + "0, 29, 29, 'contenido9', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[116] = text2 + "0, 30, 30, 'contenido10', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[117] = text2 + "0, 31, 31, 'contenido11', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[118] = text2 + "0, 32, 32, 'contenido12', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[119] = text2 + "0, 33, 33, 'contenido13', 8, 9, 'L', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[120] = text2 + "0, 34, 46, 'texto1', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[121] = text2 + "0, 35, 47, 'texto2', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[122] = text2 + "0, 36, 48, 'texto3', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[123] = text2 + "0, 37, 49, 'texto4', 9, 9, 'L', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[124] = text2 + "0, 38, 38, 'detalle1', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[125] = text2 + "0, 39, 39, 'detalle2', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[126] = text2 + "0, 40, 40, 'detalle3', 10, 9, 'L', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[127] = text2 + "0, 41, 41, 'contenido1', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[128] = text2 + "0, 42, 42, 'contenido2', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[129] = text2 + "0, 43, 43, 'contenido3', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[130] = text2 + "0, 44, 44, 'contenido4', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[131] = text2 + "0, 45, 45, 'contenido5', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[132] = text2 + "0, 46, 46, 'contenido6', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[133] = text2 + "0, 47, 47, 'contenido7', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[134] = text2 + "0, 48, 48, 'contenido8', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[135] = text2 + "0, 49, 49, 'contenido9', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[136] = text2 + "0, 50, 50, 'contenido10', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[137] = text2 + "0, 51, 51, 'contenido11', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[138] = text2 + "0, 52, 52, 'contenido12', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[139] = text2 + "0, 53, 53, 'contenido13', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[140] = text2 + "0, 54, 54, 'contenido14', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[141] = text2 + "0, 55, 55, 'contenido15', 8, 9, 'R', 'R', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[142] = text2 + "0, 56, 46, 'texto1', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[143] = text2 + "0, 57, 47, 'texto2', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[144] = text2 + "0, 58, 48, 'texto3', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[145] = text2 + "0, 59, 49, 'texto4', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[146] = text2 + "0, 60, 49, 'texto5', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[147] = text2 + "0, 61, 49, 'texto6', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[148] = text2 + "0, 62, 49, 'texto7', 9, 9, 'R', 'T', 0, 'cursiva   verdana   1000', 0, 0, '', '')";
				array[149] = text2 + "0, 63, 63, 'detalle1', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[150] = text2 + "0, 64, 64, 'detalle2', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[151] = text2 + "0, 65, 65, 'detalle3', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[152] = text2 + "0, 66, 66, 'detalle4', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[153] = text2 + "0, 67, 67, 'detalle5', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[154] = text2 + "0, 68, 68, 'detalle6', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[155] = text2 + "0, 69, 69, 'detalle7', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				array[156] = text2 + "0, 70, 70, 'detalle8', 10, 9, 'R', 'D', 0, 'cursiva   verdana   100|normal    verdana   10010H', 0, 0, '', '')";
				int num4 = 0;
				int num5;
				do
				{
					oleDbCommand.CommandText = array[num4];
					oleDbCommand.ExecuteNonQuery();
					num4++;
					num5 = num4;
					num3 = 156;
				}
				while (num5 <= num3);
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE equivalenciasL (codigo NVarChar(5), linea SmallInt, recepcion NVarChar(50), interpretacion NVarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE etiquetasL (cmd1 NvarChar(100), cmd2 NVarChar(100), cmd3 NVarChar(100), cmd4 NVarChar(100), cmd5 NVarChar(100), cmd6 NVarChar(100), cmd7 NVarChar(100), cmd8 NVarChar(100), cmd9 NVarChar(100), cmd10 NVarChar(100), cmd11 NVarChar(100), cmd12 NVarChar(100), cmd13 NVarChar(100), cmd14 NVarChar(100), cmd15 NVarChar(100), n Int, procedencia NVarChar(5))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE examenescosL (codigo NvarChar(15), lista SmallInt, valor BigInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE examenesdefL (codigo NvarChar(15) NOT NULL, nombre NVarChar(50), sigla NVarChar(15), compacto NVarChar(50), generico NVarChar(50), seccion NVarChar(5), subseccion NVarChar(5), categoria NVarChar(5), adjunto NVarChar(15), informe SmallInt, asociado1 NVarChar(50), asociado2 NVarChar(50), muestra NVarChar(5), ";
				cmdText += "habilitado SmallInt, derivado SmallInt, valorizado SmallInt, restringido SmallInt, desglosable SmallInt, comunicable SmallInt, entrega SmallInt, plazo NVarChar(25), aviso SmallInt, costoadj SmallInt, parametros SmallInt, elementos SmallInt, columnas SmallInt, tipo NVarChar(1), prioridad Int, repetible SmallInt, externalizable SmallInt, controlable SmallInt, recepcionable SmallInt, desvalidable SmallInt, factor SmallInt, replicas SmallInt, indicaciones NVarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE examenesdetL (codigo NvarChar(15), elemento SmallInt, tipo NVarChar(25), posicionx SmallInt, posiciony SmallInt, ingresox Int, ingresoy SmallInt, pertenencia SmallInt, texto1 NVarChar(100), texto2 NVarChar(500), texto3 NVarChar(50), numero1 SmallInt, numero2 SmallInt, numero3 SmallInt, linea SmallInt, ";
				cmdText += "txt1 NVarChar(100), txt2 NVarChar(100), txt3 NVarChar(100), txt4 NVarChar(100), num1 NVarChar(10), num2 NVarChar(100), texto4 NVarChar(25), texto5 NVarChar(30), ";
				cmdText += "predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				cmdText += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				cmdText += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				cmdText += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				cmdText += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100), num3 NVarChar(10), num4 NVarChar(10), col SmallInt, ajusteX SmallInt, ajusteY SmallInt, texto6 NVarChar(15), texto7 NVarChar(15), numero4 SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE examenesgruL (codigo NVarChar(5), nombre NVarChar(50), habilitado SmallInt, ";
				cmdText += "codigo1 NVarChar(15), codigo2 NVarChar(15), codigo3 NVarChar(15), codigo4 NVarChar(15), codigo5 NVarChar(15), codigo6 NVarChar(15), codigo7 NVarChar(15), codigo8 NVarChar(15), codigo9 NVarChar(15), codigo10 NVarChar(15), ";
				cmdText += "codigo11 NVarChar(15), codigo12 NVarChar(15), codigo13 NVarChar(15), codigo14 NVarChar(15), codigo15 NVarChar(15), codigo16 NVarChar(15), codigo17 NVarChar(15), codigo18 NVarChar(15), codigo19 NVarChar(15), codigo20 NVarChar(15), ";
				cmdText += "codigo21 NVarChar(15), codigo22 NVarChar(15), codigo23 NVarChar(15), codigo24 NVarChar(15), codigo25 NVarChar(15), codigo26 NVarChar(15), codigo27 NVarChar(15), codigo28 NVarChar(15), codigo29 NVarChar(15), codigo30 NVarChar(15), ";
				cmdText += "codigo31 NVarChar(15), codigo32 NVarChar(15), codigo33 NVarChar(15), codigo34 NVarChar(15), codigo35 NVarChar(15), codigo36 NVarChar(15), codigo37 NVarChar(15), codigo38 NVarChar(15), codigo39 NVarChar(15), codigo40 NVarChar(15), ";
				cmdText += "codigo41 NVarChar(15), codigo42 NVarChar(15), codigo43 NVarChar(15), codigo44 NVarChar(15), codigo45 NVarChar(15), codigo46 NVarChar(15), codigo47 NVarChar(15), codigo48 NVarChar(15), codigo49 NVarChar(15), codigo50 NVarChar(15))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE examenestmpL (codigo NvarChar(15), elemento SmallInt, tipo NVarChar(25), posicionx SmallInt, posiciony SmallInt, pertenencia SmallInt, texto1 NVarChar(50), texto2 NVarChar(500), texto3 NVarChar(50), numero1 SmallInt, numero2 SmallInt, numero3 SmallInt, linea SmallInt, ";
				cmdText += "txt1 NVarChar(50), txt2 NVarChar(50), txt3 NVarChar(50), txt4 NVarChar(50), num1 NVarChar(10), num2 NVarChar(10), texto4 NVarChar(25), texto5 NVarChar(30), ";
				cmdText += "predef1 NVarChar(100), predef2 NVarChar(100), predef3 NVarChar(100), predef4 NVarChar(100), predef5 NVarChar(100), predef6 NVarChar(100), predef7 NVarChar(100), predef8 NVarChar(100), predef9 NVarChar(100), predef10 NVarChar(100), ";
				cmdText += "predef11 NVarChar(100), predef12 NVarChar(100), predef13 NVarChar(100), predef14 NVarChar(100), predef15 NVarChar(100), predef16 NVarChar(100), predef17 NVarChar(100), predef18 NVarChar(100), predef19 NVarChar(100), predef20 NVarChar(100), ";
				cmdText += "predef21 NVarChar(100), predef22 NVarChar(100), predef23 NVarChar(100), predef24 NVarChar(100), predef25 NVarChar(100), predef26 NVarChar(100), predef27 NVarChar(100), predef28 NVarChar(100), predef29 NVarChar(100), predef30 NVarChar(100), ";
				cmdText += "predef31 NVarChar(100), predef32 NVarChar(100), predef33 NVarChar(100), predef34 NVarChar(100), predef35 NVarChar(100), predef36 NVarChar(100), predef37 NVarChar(100), predef38 NVarChar(100), predef39 NVarChar(100), predef40 NVarChar(100), ";
				cmdText += "predef41 NVarChar(100), predef42 NVarChar(100), predef43 NVarChar(100), predef44 NVarChar(100), predef45 NVarChar(100), predef46 NVarChar(100), predef47 NVarChar(100), predef48 NVarChar(100), predef49 NVarChar(100), predef50 NVarChar(100), num3 NVarChar(10), num4 NVarChar(10), col SmallInt, ajusteX SmallInt, ajusteY SmallInt, texto6 NVarChar(15), texto7 NVarChar(15), numero4 SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE exclusionesL (fecha BigInt, dia SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE formatosL (numero SmallInt, tipo NVarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "INSERT INTO formatosL (numero, tipo) VALUES(0, 'procedencias')";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE impresorasL (estacion NvarChar(5), nombre NVarChar(50), funcion NVarChar(10))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE ingresosL (fechahora NvarChar(10), estacion NVarChar(5), instancia Smallint, usuario NVarChar(5), version NVarChar(15))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE instanciasdefL (instancia SmallInt, estacion NvarChar(5), analizador NVarChar(25), numero SmallInt, conexion NVarChar(25), digitos SmallInt, registro SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE instanciasdetL (instancia SmallInt, estacion NvarChar(5), linea SmallInt, parametro NVarChar(25), codigo NVarChar(20), posicion Int, caracteres SmallInt, idtec NVarChar(5), carga NVarChar(5), resultado NVarChar(15), formato NVarChar(10), categoria NVarChar(5), habilitado SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE instanciastmpL (linea SmallInt, parametro NVarChar(25), codigo NVarChar(20), posicion Int, caracteres SmallInt, idtec NVarChar(5), carga NVarChar(5), resultado NVarChar(15), formato NVarChar(10), categoria NVarChar(5), habilitado SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE instanciaslogL (equipo NVarChar(25), fecha NVarChar(15), linea SmallInt, estacion NvarChar(5), instancia SmallInt, ente NVarChar(5), registro NVarChar(250), orden BigInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE listasL (numero SmallInt, nombre NVarChar(50), dependencia SmallInt, primario NVarChar(10), secundario NVarChar(5), decenas SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE ordenesL (diario BigInt, mensual BigInt, anual BigInt, unico BigInt, gdiario BigInt, gmensual BigInt, ganual BigInt, gunico BigInt, externo BigInt, manual BigInt, dd SmallInt, mm SmallInt, aa Int, idpaciente BigInt, tabla NVarchar(6), fabsoluta BigInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE pacientesL (id BigInt, cedula NVarChar(15), nombre NVarChar(50), sexo NVarChar(10), fnacimiento NvarChar(10), edad NVarChar(20), getario NVarChar(5), alternativo NVarChar(15), elemento11 NVarChar(50), elemento12 NVarChar(50), elemento13 NVarChar(50), elemento14 NVarChar(50), elemento15 NVarChar(50), fingreso NVarChar(10))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE parametrosgloL (laboratorio NvarChar(50) NOT NULL, licencia NVarChar(50), serie NVarChar(50), servidor NVarChar(5), instancia1 SmallInt, instancia2 SmallInt, instancia3 SmallInt, ";
				cmdText += "ayuda NVarChar(100), bloqueo SmallInt, digito SmallInt, cedulaobl SmallInt, centroobl SmallInt, sexoobl SmallInt, edadobl SmallInt, idpac NVarChar(15), prestacion NVarChar(15), generico NVarChar(15), docpago NVarChar(15), docingreso NVarChar(15), numeracion NVarChar(10), orden NVarChar(10), enter SmallInt, valor SmallInt, recepcion SmallInt, planillah SmallInt, mayusculas SmallInt, iniciales SmallInt, compuesto NVarChar(10), satelite SmallInt, subcarpetas SmallInt, alternativo SmallInt, nopagos SmallInt, tipobloqueo SmallInt, distribucion NVarChar(50), redundantes SmallInt, sinexs SmallInt, vih SmallInt, ipweb NVarChar(15), usuarioweb NVarChar(15), accesoweb NVarChar(15), idweb NVarChar(5), subdominioweb NVarChar(50), ipftp NVarChar(50), usuarioftp NVarChar(15), accesoftp NVarChar(15), logo SmallInt, frecuencias NVarChar(25), alterI NVarChar(5), alterS NVarChar(5), criticoI NVarChar(5), criticoS NVarChar(5), marca NVarChar(1), maxHT1 SmallInt, maxHT2 SmallInt, maxHL1 SmallInt, maxHC2 SmallInt, pagodirecto SmallInt, acumulativo SmallInt, version NVarChar(10), actualizada SmallInt, revision SmallInt, finicio NVarChar(10), multiple SmallInt, integracion SmallInt, auto SmallInt, sinbd SmallInt, especifico NVarChar(5), volumen SmallInt, ipwebalt NVarChar(15), usuariowebalt NVarChar(15), accesowebalt NVarChar(15), marcas NVarChar(25), criticos SmallInt)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE parametroslocL (estacion NVarChar(5), version NVarChar(10), descripcion NVarChar(50), serie NVarChar(50), servidor SmallInt, ";
				cmdText += "selmultiple SmallInt, bonounico SmallInt, impretiq SmallInt, puerto NVarChar(5), formato SmallInt, ancho Int, margen1 SmallInt, margen2 Int, margen3 Int, separacion SmallInt, ingunico SmallInt, satelite SmallInt, auto SmallInt, dedicado NVarChar(5), ingreso SmallInt, red SmallInt, parcial SmallInt, predeterminado SmallInt, puerto2 NVarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE programacionesL (codigo NvarChar(5), item1 NVarChar(50), item2 NVarChar(50), item3 NVarChar(50), item4 NVarChar(50), item5 NVarChar(50), item6 NVarChar(50), item7 NVarChar(50), item8 NVarChar(50), item9 NVarChar(50), item10 NVarChar(50), item11 NVarChar(50), item12 NVarChar(50), item13 NVarChar(50), item14 NVarChar(50), item15 NVarChar(50), item16 NVarChar(50), item17 NVarChar(50), item18 NVarChar(50), item19 NVarChar(50), item20 NVarChar(50), item21 NVarChar(50), item22 NVarChar(50), item23 NVarChar(50), item24 NVarChar(50), item25 NVarChar(50), item26 NVarChar(50), item27 NVarChar(50), item28 NVarChar(50), item29 NVarChar(50), item30 NVarChar(50), item31 NVarChar(50), item32 NVarChar(50))";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE relacionesL (condicion1 SmallInt, valor1 NVarChar(5), condicion2 SmallInt, valor2 NVarChar(5), condicion3 SmallInt, valor3 NvarChar(5), lista SmallInt, indice Int)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
				cmdText = "USE " + catalogo + "\r\nCREATE TABLE usuariosL (codigo NvarChar(5), nombre NVarChar(50), acceso NVarChar(10), admin SmallInt, perfil NVarChar(100), registro1 NVarChar(50), registro2 NVarChar(50), registro3 NVarChar(50), firma NVarChar(50), ubicacion NVarChar(50), archivo NVarChar(15), formato NvarChar(5), ingresos SmallInt, habilitado SmallInt, imagen Image)";
				oleDbCommand.CommandText = cmdText;
				oleDbCommand.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (oleDbConnection.State == ConnectionState.Open)
				{
					oleDbConnection.Close();
				}
			}
		}
	}

	private void CrearBaseMdb(string ubicacion, string catalogo, string usuario, string clave)
	{
	}

	public string BuscarEstacion(string serie)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE serie= '" + serie + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = ((Conversions.ToInteger(oleDbDataReader["servidor"]) != 1) ? oleDbDataReader["estacion"].ToString() : ("S:" + oleDbDataReader["estacion"].ToString()));
				}
				else
				{
					result = "?";
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string BuscarNumeroEstacion(string serie)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT estacion FROM parametroslocL WHERE serie= '" + serie + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["estacion"].ToString();
				}
				else
				{
					result = "?";
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string BuscarNombreEstacion(string nombre)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT estacion FROM parametroslocL WHERE nombre= '" + nombre + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["estacion"].ToString();
				}
				else
				{
					result = "?";
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int IngresoPred(string estacion)
	{
		int result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT predeterminado FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(oleDbDataReader["predeterminado"]);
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

	public int IngresoPredet(string usuario)
	{
		int result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT predeterminado FROM usuariosL WHERE codigo= '" + usuario + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(oleDbDataReader["predeterminado"]);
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

	public bool EsServidor(string estacion)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL WHERE servidor= '" + estacion + "'", oleDbConnection);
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

	public bool SinBaseWeb()
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT sinbd FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(oleDbDataReader["sinbd"]) == 1;
				}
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

	public string SgteNumero()
	{
		string result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT estacion FROM parametroslocL WHERE red= 1 ORDER BY estacion DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = ((Conversions.ToInteger(oleDbDataReader["estacion"]) != 99) ? checked(Conversions.ToInteger(oleDbDataReader["estacion"]) + 1).ToString("00") : "01");
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = Conversions.ToString(Value: false);
			ProjectData.ClearProjectError();
		}
		return result;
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

	public bool ExisteEstacion(string serie, string estacion)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE serie= '" + serie + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(estacion, oleDbDataReader["estacion"].ToString(), TextCompare: false) != 0)
						{
							continue;
						}
						result = true;
						goto end_IL_002a;
					}
				}
				result = false;
				end_IL_002a:;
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

	public string InteraccionDe(string estacion)
	{
		string result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT interaccion FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["interaccion"].ToString();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string AccesoDe(string nombre)
	{
		checked
		{
			string result = default;
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT acceso, admin FROM usuariosL WHERE nombre= '" + nombre + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["admin"])))
						{
							switch (Conversions.ToInteger(oleDbDataReader["admin"]))
							{
							case 0:
								result = oleDbDataReader["acceso"].ToString();
								break;
							case 1:
								result = ((oleDbDataReader["acceso"].ToString().Length >= 4) ? oleDbDataReader["acceso"].ToString() : (oleDbDataReader["acceso"].ToString() + Strings.Format(DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day, "0000")));
								break;
							case 2:
								result = Strings.Format(DateTime.Now.Year - DateTime.Now.Month - DateTime.Now.Day, "0000");
								break;
							}
						}
						else
						{
							result = oleDbDataReader["acceso"].ToString();
						}
					}
					else
					{
						result = "????";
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
	}

	public string PerfilDe(string nombre)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT perfil FROM usuariosL WHERE nombre= '" + nombre + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["perfil"].ToString();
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

	public bool ExisteNumero(string serie, string numero)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + numero + "' AND serie<> '" + serie + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public bool ExisteUsuario(string campo, string dato)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE " + campo + "= '" + dato + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public bool ServidorDefinido()
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = (oleDbDataReader.HasRows ? true : false);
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

	public string BuscarLicencia()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT licencia FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["licencia"].ToString();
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

	public string BuscarAdmin()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM usuariosL WHERE admin= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["nombre"].ToString();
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

	public string BuscarActivacion(string cliente, string serie)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT licencia FROM clientesL WHERE cliente= '" + cliente + "' AND serie= '" + serie + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["licencia"].ToString();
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

	public string UltimaVersion()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT version FROM clientesL WHERE cliente= 'allsys'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["version"].ToString();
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

	public string VersionServidor()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT version FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["version"].ToString();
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

	public string NombreDeCliente()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT laboratorio FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["laboratorio"].ToString();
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

	public string SerieDe(string estacion)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT serie FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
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
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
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

	public bool OtroEsServidor(string estacion)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL WHERE servidor= '" + estacion + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Operators.CompareString(oleDbDataReader["servidor"].ToString(), estacion, TextCompare: false) != 0;
				}
				else
				{
					result = false;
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

	public string LeerServidorWeb(int n)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT bdweb0, bdweb, bdweb2 FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					goto end_IL_001f;
				}
				oleDbDataReader.Read();
				string[] array = oleDbDataReader["bdweb0"].ToString().Split(';');
				if ((Operators.CompareString(array[0], "", TextCompare: false) != 0) & (n == 0))
				{
					result = "Provider=SQLOLEDB;data source=" + array[0] + "; initial catalog=" + array[1] + "; user id=" + array[2] + "; password=" + array[3] + ";";
				}
				else
				{
					string[] array2 = oleDbDataReader["bdweb"].ToString().Split(';');
					if ((Operators.CompareString(array2[0], "", TextCompare: false) != 0) & (n == 1))
					{
						result = "Provider=SQLOLEDB;data source=" + array2[0] + "; initial catalog=" + array2[1] + "; user id=" + array2[2] + "; password=" + array2[3] + ";";
					}
					else
					{
						string[] array3 = oleDbDataReader["bdweb2"].ToString().Split(';');
						if (!((Operators.CompareString(array3[0], "", TextCompare: false) != 0) & (n == 2)))
						{
							goto end_IL_001f;
						}
						result = "Provider=SQLOLEDB;data source=" + array3[0] + "; initial catalog=" + array3[1] + "; user id=" + array3[2] + "; password=" + array3[3] + ";";
					}
				}
				goto end_IL_0002;
				end_IL_001f:;
			}
			result = "?";
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "?";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string BuscarIpWeb()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT ipweb FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["ipweb"].ToString();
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

	public string BuscarIdWeb()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT idweb FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["idweb"].ToString();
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

	public string BuscarSubDomWeb()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT subdominioweb FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["subdominioweb"].ToString();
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

	public string BuscarDatosWeb(string web)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT subdominio FROM clientesL WHERE id= '" + web + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["subdominio"].ToString();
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
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ConectarConWeb()
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT instancia1 FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Operators.CompareString(oleDbDataReader["instancia1"].ToString(), "1", TextCompare: false) == 0;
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

	public bool ConexionWeb(string estacion)
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT separacion FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Operators.CompareString(oleDbDataReader["separacion"].ToString(), "1", TextCompare: false) == 0;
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

	public bool SinBDWeb()
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT sinbd FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Operators.CompareString(oleDbDataReader["sinbd"].ToString(), "1", TextCompare: false) == 0;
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

	public bool WebHabilitado()
	{
		bool result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT web FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Operators.CompareString(oleDbDataReader["web"].ToString(), "1", TextCompare: false) == 0;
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

	public string BuscarIpFtp()
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT ipftp, usuarioftp, accesoftp FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					LUsFtp.Text = oleDbDataReader["usuarioftp"].ToString();
					LAcFtp.Text = oleDbDataReader["accesoftp"].ToString();
					result = oleDbDataReader["ipftp"].ToString();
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

	public bool LogoVisible()
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT logo FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(oleDbDataReader["logo"]) == 1;
				}
				else
				{
					result = false;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = true;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string AlcanceDe()
	{
		string result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT alcance FROM parametrosgloL", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (Conversions.ToInteger(oleDbDataReader["alcance"]) == 1)
					{
						result = "Solo Consultas";
						return result;
					}
					result = "Operación Completa";
					return result;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string CodigoDe(string tabla, string nombre)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM " + tabla + " WHERE nombre= '" + nombre + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["codigo"].ToString();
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

	public string NombreDe(string tabla, string codigo)
	{
		string result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM " + tabla + " WHERE codigo= '" + codigo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = oleDbDataReader["nombre"].ToString();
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

	public bool ExisteTabla(string tabla, string ubicacion)
	{
		bool result;
		try
		{
			string connectionString = default;
			if (Operators.CompareString(ubicacion, "lab", TextCompare: false) == 0)
			{
				connectionString = servidorlab;
			}
			if (Operators.CompareString(ubicacion, "web", TextCompare: false) == 0)
			{
				connectionString = servidorweb;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM " + tabla, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = true;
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

	public bool TieneRegistros(string tabla, string ubicacion)
	{
		bool result;
		try
		{
			string connectionString = default;
			if (Operators.CompareString(ubicacion, "lab", TextCompare: false) == 0)
			{
				connectionString = servidorlab;
			}
			if (Operators.CompareString(ubicacion, "web", TextCompare: false) == 0)
			{
				connectionString = servidorweb;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM " + tabla, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public int SgtePrioridad()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT prioridad FROM examenesdefL ORDER BY prioridad DESC";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = checked(Conversions.ToInteger(oleDbDataReader["prioridad"]) + 1);
				return result;
			}
		}
		return result;
	}

	public int SgteSesion(object estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT sesion FROM ingresosL WHERE estacion= '", estacion), "' ORDER BY sesion DESC"));
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["sesion"])))
				{
					result = checked(Conversions.ToInteger(oleDbDataReader["sesion"]) + 1);
					return result;
				}
			}
		}
		return result;
	}

	public bool Buscar_Aplicacion(string titulo_ventana, bool bNombre_Exacto)
	{
		Process process = new Process();
		string empty = string.Empty;
		Process[] processes = Process.GetProcesses();
		bool result = default;
		for (int i = 0; i < processes.Length; i = checked(i + 1))
		{
			process = processes[i];
			try
			{
				empty = process.MainWindowTitle.ToLower();
				if (bNombre_Exacto)
				{
					if (Operators.CompareString(empty, titulo_ventana.ToLower(), TextCompare: false) == 0)
					{
						result = true;
						return result;
					}
				}
				else if (empty.Contains(titulo_ventana.ToLower()))
				{
					result = true;
					return result;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public int UnicoDe(int orden)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT unico FROM ordenesL WHERE ganual= " + Conversions.ToString(orden);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["unico"]);
				return result;
			}
		}
		return result;
	}

	public string TablaDe(int orden)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT tabla FROM ordenesL WHERE ganual= " + Conversions.ToString(orden);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["tabla"].ToString();
				return result;
			}
		}
		return result;
	}

	public bool HayIngresos(string nueva)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ingresosL WHERE version= '" + nueva + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public bool ExisteDiagnostico(string codigo)
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 10 AND codigo= '" + codigo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public bool TieneRecepcionables()
	{
		bool result;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE recepcionable= 1 AND habilitado= 1", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				result = oleDbDataReader.HasRows;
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

	public int Integracion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT integracion FROM parametrosgloL", oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["integracion"]);
				return result;
			}
		}
		return result;
	}

	public string Distribucion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT distribucion FROM parametrosgloL", oleDbConnection);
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

	public bool ClienteExcluido()
	{
		bool result = default;
		try
		{
			IntercambiosLocales intercambiosLocales = new IntercambiosLocales();
			string[] array = intercambiosLocales.TraerDesdeLab("data", "exclusiones.txt");
			if (array != null)
			{
				string nombre = NombreDeCliente();
				nombre = Class4.NombreLegible(nombre);
				int num = Information.UBound(array);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(array[num2], nombre, TextCompare: false) == 0)
					{
						result = true;
						return result;
					}
					num2 = checked(num2 + 1);
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string EstadoCliente()
	{
		string result;
		try
		{
			IntercambiosLocales intercambiosLocales = new IntercambiosLocales();
			string[] array = intercambiosLocales.TraerDesdeLab("data", "exclusiones.txt");
			if (array != null)
			{
				string nombre = NombreDeCliente();
				nombre = Class4.NombreLegible(nombre);
				int num = Information.UBound(array);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Operators.CompareString(array[num2], nombre, TextCompare: false) == 0)
						{
							result = "1";
							break;
						}
						num2 = checked(num2 + 1);
						continue;
					}
					result = "0";
					break;
				}
			}
			else
			{
				result = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT propio FROM parametroslocL WHERE estacion= '" + TSSLEstacion.Text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				MyProject.Forms.Ventana_Rayen.TBEstab.Text = oleDbDataReader["propio"].ToString();
			}
		}
		MyProject.Forms.Ventana_Rayen.ShowDialog();
	}

	private void Label2_Click(object sender, EventArgs e)
	{
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		string right = TSSLFecha.Text;
		TSSLFecha.Text = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		string text = TSSLHora.Text;
		checked
		{
			if (Operators.CompareString(Strings.Left(text, 1), "-", TextCompare: false) == 0)
			{
				text = Strings.Right(text, text.Length - 1);
			}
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
			if (Operators.CompareString(TSSLUsuario.Text, "", TextCompare: false) == 0)
			{
				TSSLHora.Text = "-" + TSSLHora.Text;
			}
			if (Visible && Versioned.IsNumeric(LSesion.Text) && ((Operators.CompareString(TSSLFecha.Text, right, TextCompare: false) != 0) | Class4.CierrePara(TSSLEstacion.Text, Conversions.ToInteger(LSesion.Text))))
			{
				Class4.CerrarSesion();
				DesHabilitarMenuD();
				if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					DesHabilitarMenuD();
					HabilitarSesionD();
				}
				if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					OcultarBotones();
					HabilitarSesionB();
				}
				LeerUsuarios();
				TBAcceso.Text = "";
				PedirSesion();
			}
		}
	}

	private void TSMIInicio_Click(object sender, EventArgs e)
	{
		TSMIInicio.Enabled = false;
		TSMICierre.Enabled = false;
		TSMISalida.Enabled = true;
		LeerInstancias();
		LeerUsuarios();
		if (CBUsuario.Items.Count == 0)
		{
			PedirAdmin();
		}
		else
		{
			PedirSesion();
		}
	}

	private void TSMICierre_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión Usuario " + TSSLUsuario.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			DesHabilitarMenuD();
			if (Operators.CompareString(LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				DesHabilitarMenuD();
				HabilitarSesionD();
			}
			if (Operators.CompareString(LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				OcultarBotones();
				HabilitarSesionB();
			}
			LeerUsuarios();
			TBAcceso.Text = "";
			PedirSesion();
		}
	}

	private void TSMISalida_Click(object sender, EventArgs e)
	{
		ProjectData.EndApp();
	}

	private void TSMIRegistroSesiones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu35_AuditoriaSesiones.Show();
		Hide();
	}

	private void TSMICotizaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu12_Cotizaciones.Show();
		Hide();
	}

	private void TSMICitacion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu11_Citaciones.Show();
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

	private void TSMComplementarios_Click(object sender, EventArgs e)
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

	private void TSMIParte1_Click(object sender, EventArgs e)
	{
		ActualizarP1(msg: true);
	}

	private void TSMIParte2_Click(object sender, EventArgs e)
	{
		ActualizarP2(msg: true);
	}

	private void TSMIParte3_Click(object sender, EventArgs e)
	{
		ActualizarP3(msg: true);
	}

	private void TSMIPartes_Click(object sender, EventArgs e)
	{
		ActualizarP1(msg: true);
		ActualizarP2(msg: true);
		ActualizarP3(msg: true);
	}

	private void TSMIDefinicionesN_Click(object sender, EventArgs e)
	{
		RepararNulosDef(msg: true);
	}

	private void TSMIPeriodoActualN_Click(object sender, EventArgs e)
	{
		RepararNulosPeriodo(0, msg: true);
	}

	private void TSMIPeriodoAnteriorN_Click(object sender, EventArgs e)
	{
		RepararNulosPeriodo(-1, msg: true);
	}

	private void TSMIDuplicados_Click(object sender, EventArgs e)
	{
		EliminarDuplicados(msg: true);
	}

	private void TSMISoporte_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Soporte.ShowDialog();
	}

	private void BInicioSesion_Click(object sender, EventArgs e)
	{
		OcultarBotones();
		LeerInstancias();
		LeerUsuarios();
		if (CBUsuario.Items.Count == 0)
		{
			PedirAdmin();
		}
		else
		{
			PedirSesion();
		}
	}

	private void BCierreSesion_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión Usuario " + TSSLUsuario.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			OcultarBotones();
			LeerUsuarios();
			TBAcceso.Text = "";
			PedirSesion();
		}
	}

	private void BActualizaciones_Click(object sender, EventArgs e)
	{
		ActualizarP1(msg: true);
		ActualizarP2(msg: true);
		ActualizarP3(msg: true);
	}

	private void BCotizaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu12_Cotizaciones.Show();
		Hide();
	}

	private void BCitaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu11_Citaciones.Show();
		Hide();
	}

	private void BTomaM_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu21_TomadeMuestras.Show();
		Hide();
	}

	private void BRecepcionM_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu22_Recepcion.Show();
		Hide();
	}

	private void BRutinaAtencion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu23_Atencion.Show();
		Hide();
	}

	private void BTransferencias_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu31_Transferencias.Show();
		Hide();
	}

	private void BRespaldos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu32_Respaldos.Show();
		Hide();
	}

	private void BIntercambios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu33_Intercambios.Show();
		Hide();
	}

	private void BEstadisticaG_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu41_EstadisticaGeneral.Show();
		Hide();
	}

	private void BEstadisticaE_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu42_EstadisticaEspecifica.Show();
		Hide();
	}

	private void BEstadisticaV_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu43_EstadisticaValorizada.Show();
		Hide();
	}

	private void BControlCalidad_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu44_ControldeCalidad.Show();
		Hide();
	}

	private void BAuditoria_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu35_AuditoriaSesiones.Show();
		Hide();
	}

	private void BConfiguracionG_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu51_ParametrizacionSistema.Show();
		Hide();
	}

	private void BConfiguracionL_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu52_ParametrizacionLocal.Show();
		Hide();
	}

	private void BFormatoI_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu54_FormatoInformes.Show();
		Hide();
	}

	private void BFormatoP_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu55_FormatoPlanillas.Show();
		Hide();
	}

	private void BFormatoL_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu56_FormatoListados.Show();
		Hide();
	}

	private void BFormatoR_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu58_FormatoComprobantes.Show();
		Hide();
	}

	private void BFormatoE_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu57_FormatoEtiquetas.Show();
		Hide();
	}

	private void BDefinicionesB_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu61_DefinicionesBasicas.Show();
		Hide();
	}

	private void BDefinicionesA_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu62_DefinicionesAdicionales.Show();
		Hide();
	}

	private void BDefinicionesS_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu65_DefinicionesComplementarias.Show();
		Hide();
	}

	private void BDefinicionesC_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu63_DefinicionesConstituyentes.Show();
		Hide();
	}

	private void BDefinicionesE_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu64_DefinicionesdeCostos.Show();
		Hide();
	}

	private void BUsuarios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu66_Usuarios.Show();
		Hide();
	}

	private void BPacientes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu67_Pacientes.Show();
		Hide();
	}

	private void BDefinicionesP_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu71_PrestacionesDefinicion.Show();
		Hide();
	}

	private void BValorizacionP_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu72_PrestacionesValorizacion.Show();
		Hide();
	}

	private void BConfiguracionA_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu81_ConexionEquipos.Show();
		Hide();
	}

	private void BRegistroC_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu82_ComunicacionEquipos.Show();
		Hide();
	}

	private void BMonitorC_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BAyuda_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu91_Ayuda.Show();
		Hide();
	}

	private void BSoporte_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Soporte.ShowDialog();
	}

	private void BSalida_Click(object sender, EventArgs e)
	{
		ProjectData.EndApp();
	}

	private void LCliente_Click(object sender, EventArgs e)
	{
		int num = Screen.PrimaryScreen.Bounds.Width;
		int num2 = Screen.PrimaryScreen.Bounds.Height;
		MessageBox.Show("La Resolución actual de Pantalla es de " + num + " por " + num2 + " pixeles.", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}
}
