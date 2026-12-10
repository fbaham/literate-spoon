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
public class Menu21_TomadeMuestras : Form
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

	[AccessedThroughProperty("TSMICertificados")]
	private ToolStripMenuItem _TSMICertificados;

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

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("DGVMuestras")]
	private DataGridView _DGVMuestras;

	[AccessedThroughProperty("GBCodBar")]
	private GroupBox _GBCodBar;

	[AccessedThroughProperty("TBCodBar")]
	private TextBox _TBCodBar;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("PIngreso")]
	private Panel _PIngreso;

	[AccessedThroughProperty("TBCE16")]
	private TextBox _TBCE16;

	[AccessedThroughProperty("TBCE10")]
	private TextBox _TBCE10;

	[AccessedThroughProperty("TBCE9")]
	private TextBox _TBCE9;

	[AccessedThroughProperty("TBCE8")]
	private TextBox _TBCE8;

	[AccessedThroughProperty("TBCE7")]
	private TextBox _TBCE7;

	[AccessedThroughProperty("TBCE6")]
	private TextBox _TBCE6;

	[AccessedThroughProperty("TBCE5")]
	private TextBox _TBCE5;

	[AccessedThroughProperty("TBCE1")]
	private TextBox _TBCE1;

	[AccessedThroughProperty("LE16")]
	private Label _LE16;

	[AccessedThroughProperty("LCEle16")]
	private Label _LCEle16;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBGE")]
	private TextBox _TBGE;

	[AccessedThroughProperty("LId")]
	private Label _LId;

	[AccessedThroughProperty("LUnico")]
	private Label _LUnico;

	[AccessedThroughProperty("TBOrden")]
	private TextBox _TBOrden;

	[AccessedThroughProperty("TBFNac")]
	private MaskedTextBox _TBFNac;

	[AccessedThroughProperty("LHoraT")]
	private Label _LHoraT;

	[AccessedThroughProperty("LHoraA")]
	private Label _LHoraA;

	[AccessedThroughProperty("TBHAtencion")]
	private TextBox _TBHAtencion;

	[AccessedThroughProperty("TBUnico")]
	private TextBox _TBUnico;

	[AccessedThroughProperty("LFRecepcion")]
	private Label _LFRecepcion;

	[AccessedThroughProperty("TBHRecepcion")]
	private TextBox _TBHRecepcion;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("LTMuestra")]
	private Label _LTMuestra;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("LHoraR")]
	private Label _LHoraR;

	[AccessedThroughProperty("TBEdad")]
	private TextBox _TBEdad;

	[AccessedThroughProperty("CHUrgente")]
	private CheckBox _CHUrgente;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("TBSexo")]
	private TextBox _TBSexo;

	[AccessedThroughProperty("TBFAtencion")]
	private TextBox _TBFAtencion;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("LIngreso")]
	private Label _LIngreso;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("LAtencion")]
	private Label _LAtencion;

	[AccessedThroughProperty("LEle11")]
	private Label _LEle11;

	[AccessedThroughProperty("LEle12")]
	private Label _LEle12;

	[AccessedThroughProperty("LEle13")]
	private Label _LEle13;

	[AccessedThroughProperty("LEle14")]
	private Label _LEle14;

	[AccessedThroughProperty("LEle15")]
	private Label _LEle15;

	[AccessedThroughProperty("TBEle11")]
	private TextBox _TBEle11;

	[AccessedThroughProperty("TBEle12")]
	private TextBox _TBEle12;

	[AccessedThroughProperty("TBTMuestra")]
	private TextBox _TBTMuestra;

	[AccessedThroughProperty("TBEle13")]
	private TextBox _TBEle13;

	[AccessedThroughProperty("TBEle14")]
	private TextBox _TBEle14;

	[AccessedThroughProperty("TBFRecepcion")]
	private TextBox _TBFRecepcion;

	[AccessedThroughProperty("TBEle15")]
	private TextBox _TBEle15;

	[AccessedThroughProperty("TBHTomaM")]
	private TextBox _TBHTomaM;

	[AccessedThroughProperty("LE11")]
	private Label _LE11;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("LE12")]
	private Label _LE12;

	[AccessedThroughProperty("LE13")]
	private Label _LE13;

	[AccessedThroughProperty("LCEle8")]
	private Label _LCEle8;

	[AccessedThroughProperty("LE14")]
	private Label _LE14;

	[AccessedThroughProperty("TBCtaCte")]
	private TextBox _TBCtaCte;

	[AccessedThroughProperty("LE15")]
	private Label _LE15;

	[AccessedThroughProperty("LCEle7")]
	private Label _LCEle7;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("LE10")]
	private Label _LE10;

	[AccessedThroughProperty("LCEle9")]
	private Label _LCEle9;

	[AccessedThroughProperty("LCEle6")]
	private Label _LCEle6;

	[AccessedThroughProperty("LCEle10")]
	private Label _LCEle10;

	[AccessedThroughProperty("LCEle5")]
	private Label _LCEle5;

	[AccessedThroughProperty("LE9")]
	private Label _LE9;

	[AccessedThroughProperty("LE8")]
	private Label _LE8;

	[AccessedThroughProperty("LCEle1")]
	private Label _LCEle1;

	[AccessedThroughProperty("LE7")]
	private Label _LE7;

	[AccessedThroughProperty("LE6")]
	private Label _LE6;

	[AccessedThroughProperty("LEleA")]
	private Label _LEleA;

	[AccessedThroughProperty("CHDV")]
	private CheckBox _CHDV;

	[AccessedThroughProperty("LE5")]
	private Label _LE5;

	[AccessedThroughProperty("LE1")]
	private Label _LE1;

	[AccessedThroughProperty("LEle6")]
	private Label _LEle6;

	[AccessedThroughProperty("LEle0")]
	private Label _LEle0;

	[AccessedThroughProperty("LEle7")]
	private Label _LEle7;

	[AccessedThroughProperty("LEle8")]
	private Label _LEle8;

	[AccessedThroughProperty("TBObs")]
	private TextBox _TBObs;

	[AccessedThroughProperty("LEle9")]
	private Label _LEle9;

	[AccessedThroughProperty("LObs")]
	private Label _LObs;

	[AccessedThroughProperty("LEle1")]
	private Label _LEle1;

	[AccessedThroughProperty("LEle10")]
	private Label _LEle10;

	[AccessedThroughProperty("LEle16")]
	private Label _LEle16;

	[AccessedThroughProperty("LEle5")]
	private Label _LEle5;

	[AccessedThroughProperty("TBEle1")]
	private TextBox _TBEle1;

	[AccessedThroughProperty("TBEle5")]
	private TextBox _TBEle5;

	[AccessedThroughProperty("TBEle6")]
	private TextBox _TBEle6;

	[AccessedThroughProperty("TBEle7")]
	private TextBox _TBEle7;

	[AccessedThroughProperty("TBEle8")]
	private TextBox _TBEle8;

	[AccessedThroughProperty("TBEle9")]
	private TextBox _TBEle9;

	[AccessedThroughProperty("TBEle10")]
	private TextBox _TBEle10;

	[AccessedThroughProperty("TBEle16")]
	private TextBox _TBEle16;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("GBObs")]
	private GroupBox _GBObs;

	[AccessedThroughProperty("TBCom")]
	private TextBox _TBCom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("BProcesar")]
	private Button _BProcesar;

	[AccessedThroughProperty("BGrabar")]
	private Button _BGrabar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("GBFecha")]
	private GroupBox _GBFecha;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBHoraTM")]
	private TextBox _TBHoraTM;

	[AccessedThroughProperty("DTPFechaTM")]
	private DateTimePicker _DTPFechaTM;

	[AccessedThroughProperty("TSMICitaciones")]
	private ToolStripMenuItem _TSMICitaciones;

	private string servidorlab;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string sel;

	private bool volumen;

	private bool dual;

	private bool admin;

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

	internal virtual DataGridView DGVMuestras
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVMuestras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVMuestras = value;
		}
	}

	internal virtual GroupBox GBCodBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCodBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCodBar = value;
		}
	}

	internal virtual TextBox TBCodBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCodBar != null)
			{
				_TBCodBar.KeyPress -= TBCodBar_KeyPress;
			}
			_TBCodBar = value;
			if (_TBCodBar != null)
			{
				_TBCodBar.KeyPress += TBCodBar_KeyPress;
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

	internal virtual Panel PIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _PIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PIngreso = value;
		}
	}

	internal virtual TextBox TBCE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE16 = value;
		}
	}

	internal virtual TextBox TBCE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE10 = value;
		}
	}

	internal virtual TextBox TBCE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE9 = value;
		}
	}

	internal virtual TextBox TBCE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE8 = value;
		}
	}

	internal virtual TextBox TBCE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE7 = value;
		}
	}

	internal virtual TextBox TBCE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE6 = value;
		}
	}

	internal virtual TextBox TBCE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE5 = value;
		}
	}

	internal virtual TextBox TBCE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCE1 = value;
		}
	}

	internal virtual Label LE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE16 = value;
		}
	}

	internal virtual Label LCEle16
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle16 = value;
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

	internal virtual TextBox TBGE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBGE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBGE = value;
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

	internal virtual Label LUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUnico = value;
		}
	}

	internal virtual TextBox TBOrden
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOrden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOrden = value;
		}
	}

	internal virtual MaskedTextBox TBFNac
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFNac;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFNac = value;
		}
	}

	internal virtual Label LHoraT
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHoraT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHoraT = value;
		}
	}

	internal virtual Label LHoraA
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHoraA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHoraA = value;
		}
	}

	internal virtual TextBox TBHAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHAtencion = value;
		}
	}

	internal virtual TextBox TBUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUnico = value;
		}
	}

	internal virtual Label LFRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFRecepcion = value;
		}
	}

	internal virtual TextBox TBHRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHRecepcion = value;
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

	internal virtual Label LTMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTMuestra = value;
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

	internal virtual Label LHoraR
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHoraR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHoraR = value;
		}
	}

	internal virtual TextBox TBEdad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEdad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEdad = value;
		}
	}

	internal virtual CheckBox CHUrgente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUrgente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHUrgente = value;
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

	internal virtual TextBox TBSexo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSexo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSexo = value;
		}
	}

	internal virtual TextBox TBFAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFAtencion = value;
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

	internal virtual Label LIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _LIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LIngreso = value;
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

	internal virtual Label LEle11
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle11 = value;
		}
	}

	internal virtual Label LEle12
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle12 = value;
		}
	}

	internal virtual Label LEle13
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle13 = value;
		}
	}

	internal virtual Label LEle14
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle14 = value;
		}
	}

	internal virtual Label LEle15
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle15 = value;
		}
	}

	internal virtual TextBox TBEle11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle11 = value;
		}
	}

	internal virtual TextBox TBEle12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle12 = value;
		}
	}

	internal virtual TextBox TBTMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTMuestra = value;
		}
	}

	internal virtual TextBox TBEle13
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle13 = value;
		}
	}

	internal virtual TextBox TBEle14
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle14 = value;
		}
	}

	internal virtual TextBox TBFRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFRecepcion = value;
		}
	}

	internal virtual TextBox TBEle15
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle15 = value;
		}
	}

	internal virtual TextBox TBHTomaM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHTomaM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHTomaM = value;
		}
	}

	internal virtual Label LE11
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE11 = value;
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

	internal virtual Label LE12
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE12 = value;
		}
	}

	internal virtual Label LE13
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE13 = value;
		}
	}

	internal virtual Label LCEle8
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle8 = value;
		}
	}

	internal virtual Label LE14
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE14 = value;
		}
	}

	internal virtual TextBox TBCtaCte
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCtaCte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCtaCte = value;
		}
	}

	internal virtual Label LE15
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE15 = value;
		}
	}

	internal virtual Label LCEle7
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle7 = value;
		}
	}

	internal virtual TextBox TBCedula
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCedula;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCedula = value;
		}
	}

	internal virtual Label LE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE10 = value;
		}
	}

	internal virtual Label LCEle9
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle9 = value;
		}
	}

	internal virtual Label LCEle6
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle6 = value;
		}
	}

	internal virtual Label LCEle10
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle10 = value;
		}
	}

	internal virtual Label LCEle5
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle5 = value;
		}
	}

	internal virtual Label LE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE9 = value;
		}
	}

	internal virtual Label LE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE8 = value;
		}
	}

	internal virtual Label LCEle1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCEle1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCEle1 = value;
		}
	}

	internal virtual Label LE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE7 = value;
		}
	}

	internal virtual Label LE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE6 = value;
		}
	}

	internal virtual Label LEleA
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEleA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEleA = value;
		}
	}

	internal virtual CheckBox CHDV
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDV = value;
		}
	}

	internal virtual Label LE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE5 = value;
		}
	}

	internal virtual Label LE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE1 = value;
		}
	}

	internal virtual Label LEle6
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle6 = value;
		}
	}

	internal virtual Label LEle0
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle0 = value;
		}
	}

	internal virtual Label LEle7
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle7 = value;
		}
	}

	internal virtual Label LEle8
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle8 = value;
		}
	}

	internal virtual TextBox TBObs
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBObs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBObs = value;
		}
	}

	internal virtual Label LEle9
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle9 = value;
		}
	}

	internal virtual Label LObs
	{
		[DebuggerNonUserCode]
		get
		{
			return _LObs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LObs = value;
		}
	}

	internal virtual Label LEle1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle1 = value;
		}
	}

	internal virtual Label LEle10
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle10 = value;
		}
	}

	internal virtual Label LEle16
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle16 = value;
		}
	}

	internal virtual Label LEle5
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle5 = value;
		}
	}

	internal virtual TextBox TBEle1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle1 = value;
		}
	}

	internal virtual TextBox TBEle5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle5 = value;
		}
	}

	internal virtual TextBox TBEle6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle6 = value;
		}
	}

	internal virtual TextBox TBEle7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle7 = value;
		}
	}

	internal virtual TextBox TBEle8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle8 = value;
		}
	}

	internal virtual TextBox TBEle9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle9 = value;
		}
	}

	internal virtual TextBox TBEle10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle10 = value;
		}
	}

	internal virtual TextBox TBEle16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle16 = value;
		}
	}

	internal virtual DataGridView DGVExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVExamenes = value;
		}
	}

	internal virtual GroupBox GBObs
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBObs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBObs = value;
		}
	}

	internal virtual TextBox TBCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCom = value;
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

	internal virtual Button BProcesar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BProcesar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BProcesar != null)
			{
				_BProcesar.Click -= BProcesar_Click;
			}
			_BProcesar = value;
			if (_BProcesar != null)
			{
				_BProcesar.Click += BProcesar_Click;
			}
		}
	}

	internal virtual Button BGrabar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGrabar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGrabar != null)
			{
				_BGrabar.Click -= BGrabar_Click;
			}
			_BGrabar = value;
			if (_BGrabar != null)
			{
				_BGrabar.Click += BGrabar_Click;
			}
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

	internal virtual GroupBox GBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBFecha = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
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

	internal virtual TextBox TBHoraTM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHoraTM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHoraTM = value;
		}
	}

	internal virtual DateTimePicker DTPFechaTM
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaTM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaTM = value;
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

	[DebuggerNonUserCode]
	public Menu21_TomadeMuestras()
	{
		FormClosing += Me_FormClosing;
		Load += TomadeMuestras_Load;
		Activated += Toma_Activated;
		__ENCList.Add(new WeakReference(this));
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu21_TomadeMuestras));
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMICertificados = new System.Windows.Forms.ToolStripMenuItem();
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.DGVMuestras = new System.Windows.Forms.DataGridView();
		this.GBCodBar = new System.Windows.Forms.GroupBox();
		this._TBCodBar = new System.Windows.Forms.TextBox();
		this._TBCodBar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCodBar_KeyPress);
		this.Label2 = new System.Windows.Forms.Label();
		this.PIngreso = new System.Windows.Forms.Panel();
		this.TBCE16 = new System.Windows.Forms.TextBox();
		this.TBCE10 = new System.Windows.Forms.TextBox();
		this.TBCE9 = new System.Windows.Forms.TextBox();
		this.TBCE8 = new System.Windows.Forms.TextBox();
		this.TBCE7 = new System.Windows.Forms.TextBox();
		this.TBCE6 = new System.Windows.Forms.TextBox();
		this.TBCE5 = new System.Windows.Forms.TextBox();
		this.TBCE1 = new System.Windows.Forms.TextBox();
		this.LE16 = new System.Windows.Forms.Label();
		this.LCEle16 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBGE = new System.Windows.Forms.TextBox();
		this.LId = new System.Windows.Forms.Label();
		this.LUnico = new System.Windows.Forms.Label();
		this.TBOrden = new System.Windows.Forms.TextBox();
		this.TBFNac = new System.Windows.Forms.MaskedTextBox();
		this.LHoraT = new System.Windows.Forms.Label();
		this.LHoraA = new System.Windows.Forms.Label();
		this.TBHAtencion = new System.Windows.Forms.TextBox();
		this.TBUnico = new System.Windows.Forms.TextBox();
		this.LFRecepcion = new System.Windows.Forms.Label();
		this.TBHRecepcion = new System.Windows.Forms.TextBox();
		this.Label45 = new System.Windows.Forms.Label();
		this.LTMuestra = new System.Windows.Forms.Label();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.LHoraR = new System.Windows.Forms.Label();
		this.TBEdad = new System.Windows.Forms.TextBox();
		this.CHUrgente = new System.Windows.Forms.CheckBox();
		this.Label44 = new System.Windows.Forms.Label();
		this.TBSexo = new System.Windows.Forms.TextBox();
		this.TBFAtencion = new System.Windows.Forms.TextBox();
		this.Label43 = new System.Windows.Forms.Label();
		this.LIngreso = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.LAtencion = new System.Windows.Forms.Label();
		this.LEle11 = new System.Windows.Forms.Label();
		this.LEle12 = new System.Windows.Forms.Label();
		this.LEle13 = new System.Windows.Forms.Label();
		this.LEle14 = new System.Windows.Forms.Label();
		this.LEle15 = new System.Windows.Forms.Label();
		this.TBEle11 = new System.Windows.Forms.TextBox();
		this.TBEle12 = new System.Windows.Forms.TextBox();
		this.TBTMuestra = new System.Windows.Forms.TextBox();
		this.TBEle13 = new System.Windows.Forms.TextBox();
		this.TBEle14 = new System.Windows.Forms.TextBox();
		this.TBFRecepcion = new System.Windows.Forms.TextBox();
		this.TBEle15 = new System.Windows.Forms.TextBox();
		this.TBHTomaM = new System.Windows.Forms.TextBox();
		this.LE11 = new System.Windows.Forms.Label();
		this.TBId = new System.Windows.Forms.TextBox();
		this.LE12 = new System.Windows.Forms.Label();
		this.LE13 = new System.Windows.Forms.Label();
		this.LCEle8 = new System.Windows.Forms.Label();
		this.LE14 = new System.Windows.Forms.Label();
		this.TBCtaCte = new System.Windows.Forms.TextBox();
		this.LE15 = new System.Windows.Forms.Label();
		this.LCEle7 = new System.Windows.Forms.Label();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.LE10 = new System.Windows.Forms.Label();
		this.LCEle9 = new System.Windows.Forms.Label();
		this.LCEle6 = new System.Windows.Forms.Label();
		this.LCEle10 = new System.Windows.Forms.Label();
		this.LCEle5 = new System.Windows.Forms.Label();
		this.LE9 = new System.Windows.Forms.Label();
		this.LE8 = new System.Windows.Forms.Label();
		this.LCEle1 = new System.Windows.Forms.Label();
		this.LE7 = new System.Windows.Forms.Label();
		this.LE6 = new System.Windows.Forms.Label();
		this.LEleA = new System.Windows.Forms.Label();
		this.CHDV = new System.Windows.Forms.CheckBox();
		this.LE5 = new System.Windows.Forms.Label();
		this.LE1 = new System.Windows.Forms.Label();
		this.LEle6 = new System.Windows.Forms.Label();
		this.LEle0 = new System.Windows.Forms.Label();
		this.LEle7 = new System.Windows.Forms.Label();
		this.LEle8 = new System.Windows.Forms.Label();
		this.TBObs = new System.Windows.Forms.TextBox();
		this.LEle9 = new System.Windows.Forms.Label();
		this.LObs = new System.Windows.Forms.Label();
		this.LEle1 = new System.Windows.Forms.Label();
		this.LEle10 = new System.Windows.Forms.Label();
		this.LEle16 = new System.Windows.Forms.Label();
		this.LEle5 = new System.Windows.Forms.Label();
		this.TBEle1 = new System.Windows.Forms.TextBox();
		this.TBEle5 = new System.Windows.Forms.TextBox();
		this.TBEle6 = new System.Windows.Forms.TextBox();
		this.TBEle7 = new System.Windows.Forms.TextBox();
		this.TBEle8 = new System.Windows.Forms.TextBox();
		this.TBEle9 = new System.Windows.Forms.TextBox();
		this.TBEle10 = new System.Windows.Forms.TextBox();
		this.TBEle16 = new System.Windows.Forms.TextBox();
		this.DGVExamenes = new System.Windows.Forms.DataGridView();
		this.GBObs = new System.Windows.Forms.GroupBox();
		this.TBCom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BProcesar = new System.Windows.Forms.Button();
		this._BProcesar.Click += new System.EventHandler(this.BProcesar_Click);
		this._BGrabar = new System.Windows.Forms.Button();
		this._BGrabar.Click += new System.EventHandler(this.BGrabar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this.GBFecha = new System.Windows.Forms.GroupBox();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBHoraTM = new System.Windows.Forms.TextBox();
		this.DTPFechaTM = new System.Windows.Forms.DateTimePicker();
		this._TSMICitaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones.Click += new System.EventHandler(this.TSMICitaciones_Click);
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVMuestras).BeginInit();
		this.GBCodBar.SuspendLayout();
		this.PIngreso.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).BeginInit();
		this.GBObs.SuspendLayout();
		this.GBFecha.SuspendLayout();
		this.GroupBox1.SuspendLayout();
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
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICotizaciones, this.TSMICertificados });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this.TSMICertificados.Name = "TSMICertificados";
		System.Windows.Forms.ToolStripMenuItem tSMICertificados = this.TSMICertificados;
		size = new System.Drawing.Size(153, 22);
		tSMICertificados.Size = size;
		this.TSMICertificados.Text = "Certificados";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMICitaciones, this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Enabled = false;
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(221, 22);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(221, 22);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(221, 22);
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
		this._TSMIEspecifica.Text = "Especifica";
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
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.DGVMuestras);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(558, 449);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(403, 193);
		panel2.Size = size;
		this.Panel2.TabIndex = 221;
		this.DGVMuestras.AllowUserToAddRows = false;
		this.DGVMuestras.AllowUserToDeleteRows = false;
		this.DGVMuestras.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVMuestras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVMuestras = this.DGVMuestras;
		location = new System.Drawing.Point(18, 12);
		dGVMuestras.Location = location;
		this.DGVMuestras.Name = "DGVMuestras";
		this.DGVMuestras.ReadOnly = true;
		this.DGVMuestras.RowHeadersWidth = 24;
		this.DGVMuestras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVMuestras2 = this.DGVMuestras;
		size = new System.Drawing.Size(366, 166);
		dGVMuestras2.Size = size;
		this.DGVMuestras.TabIndex = 59;
		this.GBCodBar.BackColor = System.Drawing.Color.Transparent;
		this.GBCodBar.Controls.Add(this._TBCodBar);
		this.GBCodBar.Controls.Add(this.Label2);
		this.GBCodBar.Enabled = false;
		System.Windows.Forms.GroupBox gBCodBar = this.GBCodBar;
		location = new System.Drawing.Point(558, 308);
		gBCodBar.Location = location;
		this.GBCodBar.Name = "GBCodBar";
		System.Windows.Forms.GroupBox gBCodBar2 = this.GBCodBar;
		size = new System.Drawing.Size(403, 65);
		gBCodBar2.Size = size;
		this.GBCodBar.TabIndex = 223;
		this.GBCodBar.TabStop = false;
		this._TBCodBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodBar.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodBar = this._TBCodBar;
		location = new System.Drawing.Point(149, 23);
		tBCodBar.Location = location;
		this._TBCodBar.MaxLength = 12;
		this._TBCodBar.Name = "TBCodBar";
		System.Windows.Forms.TextBox tBCodBar2 = this._TBCodBar;
		size = new System.Drawing.Size(201, 27);
		tBCodBar2.Size = size;
		this._TBCodBar.TabIndex = 8;
		this._TBCodBar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(16, 30);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(107, 13);
		label2.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Código de Barras";
		this.PIngreso.BackColor = System.Drawing.Color.Transparent;
		this.PIngreso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PIngreso.Controls.Add(this.TBCE16);
		this.PIngreso.Controls.Add(this.TBCE10);
		this.PIngreso.Controls.Add(this.TBCE9);
		this.PIngreso.Controls.Add(this.TBCE8);
		this.PIngreso.Controls.Add(this.TBCE7);
		this.PIngreso.Controls.Add(this.TBCE6);
		this.PIngreso.Controls.Add(this.TBCE5);
		this.PIngreso.Controls.Add(this.TBCE1);
		this.PIngreso.Controls.Add(this.LE16);
		this.PIngreso.Controls.Add(this.LCEle16);
		this.PIngreso.Controls.Add(this.Label5);
		this.PIngreso.Controls.Add(this.TBGE);
		this.PIngreso.Controls.Add(this.LId);
		this.PIngreso.Controls.Add(this.LUnico);
		this.PIngreso.Controls.Add(this.TBOrden);
		this.PIngreso.Controls.Add(this.TBFNac);
		this.PIngreso.Controls.Add(this.LHoraT);
		this.PIngreso.Controls.Add(this.LHoraA);
		this.PIngreso.Controls.Add(this.TBHAtencion);
		this.PIngreso.Controls.Add(this.TBUnico);
		this.PIngreso.Controls.Add(this.LFRecepcion);
		this.PIngreso.Controls.Add(this.TBHRecepcion);
		this.PIngreso.Controls.Add(this.Label45);
		this.PIngreso.Controls.Add(this.LTMuestra);
		this.PIngreso.Controls.Add(this.TBNombre);
		this.PIngreso.Controls.Add(this.LHoraR);
		this.PIngreso.Controls.Add(this.TBEdad);
		this.PIngreso.Controls.Add(this.CHUrgente);
		this.PIngreso.Controls.Add(this.Label44);
		this.PIngreso.Controls.Add(this.TBSexo);
		this.PIngreso.Controls.Add(this.TBFAtencion);
		this.PIngreso.Controls.Add(this.Label43);
		this.PIngreso.Controls.Add(this.LIngreso);
		this.PIngreso.Controls.Add(this.Label42);
		this.PIngreso.Controls.Add(this.LAtencion);
		this.PIngreso.Controls.Add(this.LEle11);
		this.PIngreso.Controls.Add(this.LEle12);
		this.PIngreso.Controls.Add(this.LEle13);
		this.PIngreso.Controls.Add(this.LEle14);
		this.PIngreso.Controls.Add(this.LEle15);
		this.PIngreso.Controls.Add(this.TBEle11);
		this.PIngreso.Controls.Add(this.TBEle12);
		this.PIngreso.Controls.Add(this.TBTMuestra);
		this.PIngreso.Controls.Add(this.TBEle13);
		this.PIngreso.Controls.Add(this.TBEle14);
		this.PIngreso.Controls.Add(this.TBFRecepcion);
		this.PIngreso.Controls.Add(this.TBEle15);
		this.PIngreso.Controls.Add(this.TBHTomaM);
		this.PIngreso.Controls.Add(this.LE11);
		this.PIngreso.Controls.Add(this.TBId);
		this.PIngreso.Controls.Add(this.LE12);
		this.PIngreso.Controls.Add(this.LE13);
		this.PIngreso.Controls.Add(this.LCEle8);
		this.PIngreso.Controls.Add(this.LE14);
		this.PIngreso.Controls.Add(this.TBCtaCte);
		this.PIngreso.Controls.Add(this.LE15);
		this.PIngreso.Controls.Add(this.LCEle7);
		this.PIngreso.Controls.Add(this.TBCedula);
		this.PIngreso.Controls.Add(this.LE10);
		this.PIngreso.Controls.Add(this.LCEle9);
		this.PIngreso.Controls.Add(this.LCEle6);
		this.PIngreso.Controls.Add(this.LCEle10);
		this.PIngreso.Controls.Add(this.LCEle5);
		this.PIngreso.Controls.Add(this.LE9);
		this.PIngreso.Controls.Add(this.LE8);
		this.PIngreso.Controls.Add(this.LCEle1);
		this.PIngreso.Controls.Add(this.LE7);
		this.PIngreso.Controls.Add(this.LE6);
		this.PIngreso.Controls.Add(this.LEleA);
		this.PIngreso.Controls.Add(this.CHDV);
		this.PIngreso.Controls.Add(this.LE5);
		this.PIngreso.Controls.Add(this.LE1);
		this.PIngreso.Controls.Add(this.LEle6);
		this.PIngreso.Controls.Add(this.LEle0);
		this.PIngreso.Controls.Add(this.LEle7);
		this.PIngreso.Controls.Add(this.LEle8);
		this.PIngreso.Controls.Add(this.TBObs);
		this.PIngreso.Controls.Add(this.LEle9);
		this.PIngreso.Controls.Add(this.LObs);
		this.PIngreso.Controls.Add(this.LEle1);
		this.PIngreso.Controls.Add(this.LEle10);
		this.PIngreso.Controls.Add(this.LEle16);
		this.PIngreso.Controls.Add(this.LEle5);
		this.PIngreso.Controls.Add(this.TBEle1);
		this.PIngreso.Controls.Add(this.TBEle5);
		this.PIngreso.Controls.Add(this.TBEle6);
		this.PIngreso.Controls.Add(this.TBEle7);
		this.PIngreso.Controls.Add(this.TBEle8);
		this.PIngreso.Controls.Add(this.TBEle9);
		this.PIngreso.Controls.Add(this.TBEle10);
		this.PIngreso.Controls.Add(this.TBEle16);
		this.PIngreso.Enabled = false;
		System.Windows.Forms.Panel pIngreso = this.PIngreso;
		location = new System.Drawing.Point(12, 31);
		pIngreso.Location = location;
		this.PIngreso.Name = "PIngreso";
		System.Windows.Forms.Panel pIngreso2 = this.PIngreso;
		size = new System.Drawing.Size(986, 263);
		pIngreso2.Size = size;
		this.PIngreso.TabIndex = 225;
		this.TBCE16.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE = this.TBCE16;
		location = new System.Drawing.Point(312, 208);
		tBCE.Location = location;
		this.TBCE16.MaxLength = 50;
		this.TBCE16.Name = "TBCE16";
		System.Windows.Forms.TextBox tBCE2 = this.TBCE16;
		size = new System.Drawing.Size(42, 23);
		tBCE2.Size = size;
		this.TBCE16.TabIndex = 242;
		this.TBCE16.Visible = false;
		this.TBCE10.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE3 = this.TBCE10;
		location = new System.Drawing.Point(312, 183);
		tBCE3.Location = location;
		this.TBCE10.MaxLength = 50;
		this.TBCE10.Name = "TBCE10";
		System.Windows.Forms.TextBox tBCE4 = this.TBCE10;
		size = new System.Drawing.Size(42, 23);
		tBCE4.Size = size;
		this.TBCE10.TabIndex = 241;
		this.TBCE10.Visible = false;
		this.TBCE9.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE5 = this.TBCE9;
		location = new System.Drawing.Point(312, 158);
		tBCE5.Location = location;
		this.TBCE9.MaxLength = 50;
		this.TBCE9.Name = "TBCE9";
		System.Windows.Forms.TextBox tBCE6 = this.TBCE9;
		size = new System.Drawing.Size(42, 23);
		tBCE6.Size = size;
		this.TBCE9.TabIndex = 240;
		this.TBCE9.Visible = false;
		this.TBCE8.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE7 = this.TBCE8;
		location = new System.Drawing.Point(312, 133);
		tBCE7.Location = location;
		this.TBCE8.MaxLength = 50;
		this.TBCE8.Name = "TBCE8";
		System.Windows.Forms.TextBox tBCE8 = this.TBCE8;
		size = new System.Drawing.Size(42, 23);
		tBCE8.Size = size;
		this.TBCE8.TabIndex = 239;
		this.TBCE8.Visible = false;
		this.TBCE7.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE9 = this.TBCE7;
		location = new System.Drawing.Point(312, 108);
		tBCE9.Location = location;
		this.TBCE7.MaxLength = 50;
		this.TBCE7.Name = "TBCE7";
		System.Windows.Forms.TextBox tBCE10 = this.TBCE7;
		size = new System.Drawing.Size(42, 23);
		tBCE10.Size = size;
		this.TBCE7.TabIndex = 238;
		this.TBCE7.Visible = false;
		this.TBCE6.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE11 = this.TBCE6;
		location = new System.Drawing.Point(312, 83);
		tBCE11.Location = location;
		this.TBCE6.MaxLength = 50;
		this.TBCE6.Name = "TBCE6";
		System.Windows.Forms.TextBox tBCE12 = this.TBCE6;
		size = new System.Drawing.Size(42, 23);
		tBCE12.Size = size;
		this.TBCE6.TabIndex = 237;
		this.TBCE6.Visible = false;
		this.TBCE5.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE13 = this.TBCE5;
		location = new System.Drawing.Point(312, 58);
		tBCE13.Location = location;
		this.TBCE5.MaxLength = 50;
		this.TBCE5.Name = "TBCE5";
		System.Windows.Forms.TextBox tBCE14 = this.TBCE5;
		size = new System.Drawing.Size(42, 23);
		tBCE14.Size = size;
		this.TBCE5.TabIndex = 236;
		this.TBCE5.Visible = false;
		this.TBCE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBCE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCE15 = this.TBCE1;
		location = new System.Drawing.Point(312, 31);
		tBCE15.Location = location;
		this.TBCE1.MaxLength = 50;
		this.TBCE1.Name = "TBCE1";
		System.Windows.Forms.TextBox tBCE16 = this.TBCE1;
		size = new System.Drawing.Size(42, 23);
		tBCE16.Size = size;
		this.TBCE1.TabIndex = 235;
		this.TBCE1.Visible = false;
		this.LE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE = this.LE16;
		location = new System.Drawing.Point(316, 208);
		lE.Location = location;
		this.LE16.Name = "LE16";
		System.Windows.Forms.Label lE2 = this.LE16;
		size = new System.Drawing.Size(32, 23);
		lE2.Size = size;
		this.LE16.TabIndex = 229;
		this.LE16.Text = "E16";
		this.LE16.Visible = false;
		this.LCEle16.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle = this.LCEle16;
		location = new System.Drawing.Point(336, 211);
		lCEle.Location = location;
		this.LCEle16.Name = "LCEle16";
		System.Windows.Forms.Label lCEle2 = this.LCEle16;
		size = new System.Drawing.Size(10, 13);
		lCEle2.Size = size;
		this.LCEle16.TabIndex = 234;
		this.LCEle16.Text = ">";
		this.LCEle16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle16.Visible = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(795, 62);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(57, 13);
		label4.Size = size;
		this.Label5.TabIndex = 226;
		this.Label5.Text = "G. Etario";
		this.TBGE.BackColor = System.Drawing.SystemColors.Control;
		this.TBGE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGE = this.TBGE;
		location = new System.Drawing.Point(854, 57);
		tBGE.Location = location;
		this.TBGE.MaxLength = 50;
		this.TBGE.Name = "TBGE";
		this.TBGE.ReadOnly = true;
		System.Windows.Forms.TextBox tBGE2 = this.TBGE;
		size = new System.Drawing.Size(94, 23);
		tBGE2.Size = size;
		this.TBGE.TabIndex = 225;
		this.LId.AutoSize = true;
		System.Windows.Forms.Label lId = this.LId;
		location = new System.Drawing.Point(853, 9);
		lId.Location = location;
		this.LId.Name = "LId";
		System.Windows.Forms.Label lId2 = this.LId;
		size = new System.Drawing.Size(16, 13);
		lId2.Size = size;
		this.LId.TabIndex = 224;
		this.LId.Text = "#";
		this.LId.Visible = false;
		this.LUnico.AutoSize = true;
		System.Windows.Forms.Label lUnico = this.LUnico;
		location = new System.Drawing.Point(75, 39);
		lUnico.Location = location;
		this.LUnico.Name = "LUnico";
		System.Windows.Forms.Label lUnico2 = this.LUnico;
		size = new System.Drawing.Size(38, 13);
		lUnico2.Size = size;
		this.LUnico.TabIndex = 223;
		this.LUnico.Text = "Unico";
		this.LUnico.Visible = false;
		this.TBOrden.BackColor = System.Drawing.SystemColors.Control;
		this.TBOrden.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBOrden.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBOrden = this.TBOrden;
		location = new System.Drawing.Point(116, 5);
		tBOrden.Location = location;
		this.TBOrden.MaxLength = 8;
		this.TBOrden.Name = "TBOrden";
		this.TBOrden.ReadOnly = true;
		System.Windows.Forms.TextBox tBOrden2 = this.TBOrden;
		size = new System.Drawing.Size(91, 27);
		tBOrden2.Size = size;
		this.TBOrden.TabIndex = 47;
		this.TBOrden.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBFNac.BackColor = System.Drawing.SystemColors.Control;
		this.TBFNac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFNac.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox tBFNac = this.TBFNac;
		location = new System.Drawing.Point(670, 83);
		tBFNac.Location = location;
		this.TBFNac.Mask = "00,00,0000";
		this.TBFNac.Name = "TBFNac";
		this.TBFNac.PromptChar = ' ';
		System.Windows.Forms.MaskedTextBox tBFNac2 = this.TBFNac;
		size = new System.Drawing.Size(90, 23);
		tBFNac2.Size = size;
		this.TBFNac.TabIndex = 213;
		this.LHoraT.AutoSize = true;
		System.Windows.Forms.Label lHoraT = this.LHoraT;
		location = new System.Drawing.Point(141, 116);
		lHoraT.Location = location;
		this.LHoraT.Name = "LHoraT";
		System.Windows.Forms.Label lHoraT2 = this.LHoraT;
		size = new System.Drawing.Size(34, 13);
		lHoraT2.Size = size;
		this.LHoraT.TabIndex = 200;
		this.LHoraT.Text = "Hora";
		this.LHoraA.AutoSize = true;
		System.Windows.Forms.Label lHoraA = this.LHoraA;
		location = new System.Drawing.Point(141, 65);
		lHoraA.Location = location;
		this.LHoraA.Name = "LHoraA";
		System.Windows.Forms.Label lHoraA2 = this.LHoraA;
		size = new System.Drawing.Size(34, 13);
		lHoraA2.Size = size;
		this.LHoraA.TabIndex = 198;
		this.LHoraA.Text = "Hora";
		this.TBHAtencion.BackColor = System.Drawing.SystemColors.Control;
		this.TBHAtencion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHAtencion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHAtencion = this.TBHAtencion;
		location = new System.Drawing.Point(134, 84);
		tBHAtencion.Location = location;
		this.TBHAtencion.MaxLength = 50;
		this.TBHAtencion.Name = "TBHAtencion";
		this.TBHAtencion.ReadOnly = true;
		System.Windows.Forms.TextBox tBHAtencion2 = this.TBHAtencion;
		size = new System.Drawing.Size(49, 23);
		tBHAtencion2.Size = size;
		this.TBHAtencion.TabIndex = 197;
		this.TBHAtencion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBUnico.BackColor = System.Drawing.SystemColors.Control;
		this.TBUnico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUnico.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUnico = this.TBUnico;
		location = new System.Drawing.Point(116, 35);
		tBUnico.Location = location;
		this.TBUnico.MaxLength = 8;
		this.TBUnico.Name = "TBUnico";
		this.TBUnico.ReadOnly = true;
		System.Windows.Forms.TextBox tBUnico2 = this.TBUnico;
		size = new System.Drawing.Size(91, 23);
		tBUnico2.Size = size;
		this.TBUnico.TabIndex = 170;
		this.TBUnico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBUnico.Visible = false;
		this.LFRecepcion.AutoSize = true;
		System.Windows.Forms.Label lFRecepcion = this.LFRecepcion;
		location = new System.Drawing.Point(16, 166);
		lFRecepcion.Location = location;
		this.LFRecepcion.Name = "LFRecepcion";
		System.Windows.Forms.Label lFRecepcion2 = this.LFRecepcion;
		size = new System.Drawing.Size(102, 13);
		lFRecepcion2.Size = size;
		this.LFRecepcion.TabIndex = 201;
		this.LFRecepcion.Text = "Fecha Recepción";
		this.TBHRecepcion.BackColor = System.Drawing.SystemColors.Control;
		this.TBHRecepcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHRecepcion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHRecepcion = this.TBHRecepcion;
		location = new System.Drawing.Point(134, 184);
		tBHRecepcion.Location = location;
		this.TBHRecepcion.MaxLength = 50;
		this.TBHRecepcion.Name = "TBHRecepcion";
		this.TBHRecepcion.ReadOnly = true;
		System.Windows.Forms.TextBox tBHRecepcion2 = this.TBHRecepcion;
		size = new System.Drawing.Size(49, 23);
		tBHRecepcion2.Size = size;
		this.TBHRecepcion.TabIndex = 204;
		this.TBHRecepcion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label45.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label45;
		location = new System.Drawing.Point(605, 35);
		label5.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label6 = this.Label45;
		size = new System.Drawing.Size(52, 13);
		label6.Size = size;
		this.Label45.TabIndex = 81;
		this.Label45.Text = "Nombre";
		this.LTMuestra.AutoSize = true;
		System.Windows.Forms.Label lTMuestra = this.LTMuestra;
		location = new System.Drawing.Point(17, 116);
		lTMuestra.Location = location;
		this.LTMuestra.Name = "LTMuestra";
		System.Windows.Forms.Label lTMuestra2 = this.LTMuestra;
		size = new System.Drawing.Size(108, 13);
		lTMuestra2.Size = size;
		this.LTMuestra.TabIndex = 146;
		this.LTMuestra.Text = "Fecha T. Muestras";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(670, 31);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(278, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 82;
		this.LHoraR.AutoSize = true;
		System.Windows.Forms.Label lHoraR = this.LHoraR;
		location = new System.Drawing.Point(141, 166);
		lHoraR.Location = location;
		this.LHoraR.Name = "LHoraR";
		System.Windows.Forms.Label lHoraR2 = this.LHoraR;
		size = new System.Drawing.Size(34, 13);
		lHoraR2.Size = size;
		this.LHoraR.TabIndex = 205;
		this.LHoraR.Text = "Hora";
		this.TBEdad.BackColor = System.Drawing.SystemColors.Control;
		this.TBEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEdad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEdad = this.TBEdad;
		location = new System.Drawing.Point(809, 83);
		tBEdad.Location = location;
		this.TBEdad.MaxLength = 50;
		this.TBEdad.Name = "TBEdad";
		this.TBEdad.ReadOnly = true;
		System.Windows.Forms.TextBox tBEdad2 = this.TBEdad;
		size = new System.Drawing.Size(139, 23);
		tBEdad2.Size = size;
		this.TBEdad.TabIndex = 88;
		this.CHUrgente.AutoSize = true;
		this.CHUrgente.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHUrgente = this.CHUrgente;
		location = new System.Drawing.Point(128, 237);
		cHUrgente.Location = location;
		this.CHUrgente.Name = "CHUrgente";
		System.Windows.Forms.CheckBox cHUrgente2 = this.CHUrgente;
		size = new System.Drawing.Size(79, 17);
		cHUrgente2.Size = size;
		this.CHUrgente.TabIndex = 208;
		this.CHUrgente.Text = "Urgente  ";
		this.CHUrgente.UseVisualStyleBackColor = true;
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label44;
		location = new System.Drawing.Point(621, 61);
		label7.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label8 = this.Label44;
		size = new System.Drawing.Size(36, 13);
		label8.Size = size;
		this.Label44.TabIndex = 83;
		this.Label44.Text = "Sexo";
		this.TBSexo.BackColor = System.Drawing.SystemColors.Control;
		this.TBSexo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSexo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSexo = this.TBSexo;
		location = new System.Drawing.Point(670, 57);
		tBSexo.Location = location;
		this.TBSexo.MaxLength = 50;
		this.TBSexo.Name = "TBSexo";
		this.TBSexo.ReadOnly = true;
		System.Windows.Forms.TextBox tBSexo2 = this.TBSexo;
		size = new System.Drawing.Size(100, 23);
		tBSexo2.Size = size;
		this.TBSexo.TabIndex = 85;
		this.TBFAtencion.BackColor = System.Drawing.SystemColors.Control;
		this.TBFAtencion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFAtencion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFAtencion = this.TBFAtencion;
		location = new System.Drawing.Point(27, 84);
		tBFAtencion.Location = location;
		this.TBFAtencion.MaxLength = 50;
		this.TBFAtencion.Name = "TBFAtencion";
		this.TBFAtencion.ReadOnly = true;
		System.Windows.Forms.TextBox tBFAtencion2 = this.TBFAtencion;
		size = new System.Drawing.Size(91, 23);
		tBFAtencion2.Size = size;
		this.TBFAtencion.TabIndex = 46;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label43;
		location = new System.Drawing.Point(615, 87);
		label9.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label10 = this.Label43;
		size = new System.Drawing.Size(44, 13);
		label10.Size = size;
		this.Label43.TabIndex = 84;
		this.Label43.Text = "F. Nac.";
		this.LIngreso.AutoSize = true;
		System.Windows.Forms.Label lIngreso = this.LIngreso;
		location = new System.Drawing.Point(3, 11);
		lIngreso.Location = location;
		this.LIngreso.Name = "LIngreso";
		System.Windows.Forms.Label lIngreso2 = this.LIngreso;
		size = new System.Drawing.Size(109, 13);
		lIngreso2.Size = size;
		this.LIngreso.TabIndex = 2;
		this.LIngreso.Text = "Número de Orden";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label42;
		location = new System.Drawing.Point(762, 87);
		label11.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label12 = this.Label42;
		size = new System.Drawing.Size(35, 13);
		label12.Size = size;
		this.Label42.TabIndex = 87;
		this.Label42.Text = "Edad";
		this.LAtencion.AutoSize = true;
		System.Windows.Forms.Label lAtencion = this.LAtencion;
		location = new System.Drawing.Point(19, 65);
		lAtencion.Location = location;
		this.LAtencion.Name = "LAtencion";
		System.Windows.Forms.Label lAtencion2 = this.LAtencion;
		size = new System.Drawing.Size(111, 13);
		lAtencion2.Size = size;
		this.LAtencion.TabIndex = 0;
		this.LAtencion.Text = "Fecha de Atención";
		this.LEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle = this.LEle11;
		location = new System.Drawing.Point(618, 109);
		lEle.Location = location;
		this.LEle11.Name = "LEle11";
		System.Windows.Forms.Label lEle2 = this.LEle11;
		size = new System.Drawing.Size(114, 23);
		lEle2.Size = size;
		this.LEle11.TabIndex = 89;
		this.LEle11.Text = "Elemento11";
		this.LEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle3 = this.LEle12;
		location = new System.Drawing.Point(618, 134);
		lEle3.Location = location;
		this.LEle12.Name = "LEle12";
		System.Windows.Forms.Label lEle4 = this.LEle12;
		size = new System.Drawing.Size(114, 23);
		lEle4.Size = size;
		this.LEle12.TabIndex = 90;
		this.LEle12.Text = "Elemento12";
		this.LEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle5 = this.LEle13;
		location = new System.Drawing.Point(618, 159);
		lEle5.Location = location;
		this.LEle13.Name = "LEle13";
		System.Windows.Forms.Label lEle6 = this.LEle13;
		size = new System.Drawing.Size(114, 23);
		lEle6.Size = size;
		this.LEle13.TabIndex = 91;
		this.LEle13.Text = "Elemento13";
		this.LEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle7 = this.LEle14;
		location = new System.Drawing.Point(618, 184);
		lEle7.Location = location;
		this.LEle14.Name = "LEle14";
		System.Windows.Forms.Label lEle8 = this.LEle14;
		size = new System.Drawing.Size(114, 23);
		lEle8.Size = size;
		this.LEle14.TabIndex = 92;
		this.LEle14.Text = "Elemento14";
		this.LEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle9 = this.LEle15;
		location = new System.Drawing.Point(618, 209);
		lEle9.Location = location;
		this.LEle15.Name = "LEle15";
		System.Windows.Forms.Label lEle10 = this.LEle15;
		size = new System.Drawing.Size(114, 23);
		lEle10.Size = size;
		this.LEle15.TabIndex = 93;
		this.LEle15.Text = "Elemento15";
		this.TBEle11.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle11.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle = this.TBEle11;
		location = new System.Drawing.Point(732, 109);
		tBEle.Location = location;
		this.TBEle11.MaxLength = 50;
		this.TBEle11.Name = "TBEle11";
		this.TBEle11.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle2 = this.TBEle11;
		size = new System.Drawing.Size(216, 23);
		tBEle2.Size = size;
		this.TBEle11.TabIndex = 94;
		this.TBEle12.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle12.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle3 = this.TBEle12;
		location = new System.Drawing.Point(732, 134);
		tBEle3.Location = location;
		this.TBEle12.MaxLength = 50;
		this.TBEle12.Name = "TBEle12";
		this.TBEle12.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle4 = this.TBEle12;
		size = new System.Drawing.Size(216, 23);
		tBEle4.Size = size;
		this.TBEle12.TabIndex = 95;
		this.TBTMuestra.BackColor = System.Drawing.SystemColors.Control;
		this.TBTMuestra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBTMuestra.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTMuestra = this.TBTMuestra;
		location = new System.Drawing.Point(26, 134);
		tBTMuestra.Location = location;
		this.TBTMuestra.MaxLength = 50;
		this.TBTMuestra.Name = "TBTMuestra";
		this.TBTMuestra.ReadOnly = true;
		System.Windows.Forms.TextBox tBTMuestra2 = this.TBTMuestra;
		size = new System.Drawing.Size(91, 23);
		tBTMuestra2.Size = size;
		this.TBTMuestra.TabIndex = 206;
		this.TBEle13.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle5 = this.TBEle13;
		location = new System.Drawing.Point(732, 159);
		tBEle5.Location = location;
		this.TBEle13.MaxLength = 50;
		this.TBEle13.Name = "TBEle13";
		this.TBEle13.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle6 = this.TBEle13;
		size = new System.Drawing.Size(216, 23);
		tBEle6.Size = size;
		this.TBEle13.TabIndex = 96;
		this.TBEle14.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle7 = this.TBEle14;
		location = new System.Drawing.Point(732, 184);
		tBEle7.Location = location;
		this.TBEle14.MaxLength = 50;
		this.TBEle14.Name = "TBEle14";
		this.TBEle14.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle8 = this.TBEle14;
		size = new System.Drawing.Size(216, 23);
		tBEle8.Size = size;
		this.TBEle14.TabIndex = 97;
		this.TBFRecepcion.BackColor = System.Drawing.SystemColors.Control;
		this.TBFRecepcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFRecepcion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFRecepcion = this.TBFRecepcion;
		location = new System.Drawing.Point(26, 184);
		tBFRecepcion.Location = location;
		this.TBFRecepcion.MaxLength = 50;
		this.TBFRecepcion.Name = "TBFRecepcion";
		this.TBFRecepcion.ReadOnly = true;
		System.Windows.Forms.TextBox tBFRecepcion2 = this.TBFRecepcion;
		size = new System.Drawing.Size(91, 23);
		tBFRecepcion2.Size = size;
		this.TBFRecepcion.TabIndex = 207;
		this.TBEle15.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle9 = this.TBEle15;
		location = new System.Drawing.Point(732, 209);
		tBEle9.Location = location;
		this.TBEle15.MaxLength = 50;
		this.TBEle15.Name = "TBEle15";
		this.TBEle15.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle10 = this.TBEle15;
		size = new System.Drawing.Size(216, 23);
		tBEle10.Size = size;
		this.TBEle15.TabIndex = 98;
		this.TBHTomaM.BackColor = System.Drawing.SystemColors.Control;
		this.TBHTomaM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHTomaM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHTomaM = this.TBHTomaM;
		location = new System.Drawing.Point(134, 134);
		tBHTomaM.Location = location;
		this.TBHTomaM.MaxLength = 50;
		this.TBHTomaM.Name = "TBHTomaM";
		this.TBHTomaM.ReadOnly = true;
		System.Windows.Forms.TextBox tBHTomaM2 = this.TBHTomaM;
		size = new System.Drawing.Size(49, 23);
		tBHTomaM2.Size = size;
		this.TBHTomaM.TabIndex = 199;
		this.TBHTomaM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LE11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE3 = this.LE11;
		location = new System.Drawing.Point(700, 109);
		lE3.Location = location;
		this.LE11.Name = "LE11";
		System.Windows.Forms.Label lE4 = this.LE11;
		size = new System.Drawing.Size(32, 23);
		lE4.Size = size;
		this.LE11.TabIndex = 113;
		this.LE11.Text = "E11";
		this.LE11.Visible = false;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(871, 5);
		tBId.Location = location;
		this.TBId.MaxLength = 50;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(77, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 144;
		this.TBId.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBId.Visible = false;
		this.LE12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE5 = this.LE12;
		location = new System.Drawing.Point(700, 134);
		lE5.Location = location;
		this.LE12.Name = "LE12";
		System.Windows.Forms.Label lE6 = this.LE12;
		size = new System.Drawing.Size(32, 23);
		lE6.Size = size;
		this.LE12.TabIndex = 114;
		this.LE12.Text = "E12";
		this.LE12.Visible = false;
		this.LE13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE7 = this.LE13;
		location = new System.Drawing.Point(700, 159);
		lE7.Location = location;
		this.LE13.Name = "LE13";
		System.Windows.Forms.Label lE8 = this.LE13;
		size = new System.Drawing.Size(32, 23);
		lE8.Size = size;
		this.LE13.TabIndex = 115;
		this.LE13.Text = "E13";
		this.LE13.Visible = false;
		this.LCEle8.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle3 = this.LCEle8;
		location = new System.Drawing.Point(336, 136);
		lCEle3.Location = location;
		this.LCEle8.Name = "LCEle8";
		System.Windows.Forms.Label lCEle4 = this.LCEle8;
		size = new System.Drawing.Size(10, 13);
		lCEle4.Size = size;
		this.LCEle8.TabIndex = 184;
		this.LCEle8.Text = ">";
		this.LCEle8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle8.Visible = false;
		this.LE14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE9 = this.LE14;
		location = new System.Drawing.Point(700, 184);
		lE9.Location = location;
		this.LE14.Name = "LE14";
		System.Windows.Forms.Label lE10 = this.LE14;
		size = new System.Drawing.Size(32, 23);
		lE10.Size = size;
		this.LE14.TabIndex = 116;
		this.LE14.Text = "E14";
		this.LE14.Visible = false;
		this.TBCtaCte.BackColor = System.Drawing.SystemColors.Control;
		this.TBCtaCte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCtaCte.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCtaCte = this.TBCtaCte;
		location = new System.Drawing.Point(499, 5);
		tBCtaCte.Location = location;
		this.TBCtaCte.MaxLength = 15;
		this.TBCtaCte.Name = "TBCtaCte";
		this.TBCtaCte.ReadOnly = true;
		System.Windows.Forms.TextBox tBCtaCte2 = this.TBCtaCte;
		size = new System.Drawing.Size(84, 23);
		tBCtaCte2.Size = size;
		this.TBCtaCte.TabIndex = 215;
		this.TBCtaCte.Visible = false;
		this.LE15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE11 = this.LE15;
		location = new System.Drawing.Point(700, 209);
		lE11.Location = location;
		this.LE15.Name = "LE15";
		System.Windows.Forms.Label lE12 = this.LE15;
		size = new System.Drawing.Size(32, 23);
		lE12.Size = size;
		this.LE15.TabIndex = 117;
		this.LE15.Text = "E15";
		this.LE15.Visible = false;
		this.LCEle7.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle5 = this.LCEle7;
		location = new System.Drawing.Point(336, 111);
		lCEle5.Location = location;
		this.LCEle7.Name = "LCEle7";
		System.Windows.Forms.Label lCEle6 = this.LCEle7;
		size = new System.Drawing.Size(10, 13);
		lCEle6.Size = size;
		this.LCEle7.TabIndex = 183;
		this.LCEle7.Text = ">";
		this.LCEle7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle7.Visible = false;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(670, 5);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 15;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(120, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 65;
		this.LE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE13 = this.LE10;
		location = new System.Drawing.Point(316, 183);
		lE13.Location = location;
		this.LE10.Name = "LE10";
		System.Windows.Forms.Label lE14 = this.LE10;
		size = new System.Drawing.Size(32, 23);
		lE14.Size = size;
		this.LE10.TabIndex = 121;
		this.LE10.Text = "E10";
		this.LE10.Visible = false;
		this.LCEle9.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle7 = this.LCEle9;
		location = new System.Drawing.Point(336, 161);
		lCEle7.Location = location;
		this.LCEle9.Name = "LCEle9";
		System.Windows.Forms.Label lCEle8 = this.LCEle9;
		size = new System.Drawing.Size(10, 13);
		lCEle8.Size = size;
		this.LCEle9.TabIndex = 185;
		this.LCEle9.Text = ">";
		this.LCEle9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle9.Visible = false;
		this.LCEle6.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle9 = this.LCEle6;
		location = new System.Drawing.Point(336, 86);
		lCEle9.Location = location;
		this.LCEle6.Name = "LCEle6";
		System.Windows.Forms.Label lCEle10 = this.LCEle6;
		size = new System.Drawing.Size(10, 13);
		lCEle10.Size = size;
		this.LCEle6.TabIndex = 182;
		this.LCEle6.Text = ">";
		this.LCEle6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle6.Visible = false;
		this.LCEle10.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle11 = this.LCEle10;
		location = new System.Drawing.Point(336, 186);
		lCEle11.Location = location;
		this.LCEle10.Name = "LCEle10";
		System.Windows.Forms.Label lCEle12 = this.LCEle10;
		size = new System.Drawing.Size(10, 13);
		lCEle12.Size = size;
		this.LCEle10.TabIndex = 186;
		this.LCEle10.Text = ">";
		this.LCEle10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle10.Visible = false;
		this.LCEle5.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle13 = this.LCEle5;
		location = new System.Drawing.Point(336, 61);
		lCEle13.Location = location;
		this.LCEle5.Name = "LCEle5";
		System.Windows.Forms.Label lCEle14 = this.LCEle5;
		size = new System.Drawing.Size(10, 13);
		lCEle14.Size = size;
		this.LCEle5.TabIndex = 181;
		this.LCEle5.Text = ">";
		this.LCEle5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle5.Visible = false;
		this.LE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE15 = this.LE9;
		location = new System.Drawing.Point(316, 158);
		lE15.Location = location;
		this.LE9.Name = "LE9";
		System.Windows.Forms.Label lE16 = this.LE9;
		size = new System.Drawing.Size(32, 23);
		lE16.Size = size;
		this.LE9.TabIndex = 111;
		this.LE9.Text = "E9";
		this.LE9.Visible = false;
		this.LE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE17 = this.LE8;
		location = new System.Drawing.Point(316, 133);
		lE17.Location = location;
		this.LE8.Name = "LE8";
		System.Windows.Forms.Label lE18 = this.LE8;
		size = new System.Drawing.Size(32, 23);
		lE18.Size = size;
		this.LE8.TabIndex = 110;
		this.LE8.Text = "E8";
		this.LE8.Visible = false;
		this.LCEle1.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCEle15 = this.LCEle1;
		location = new System.Drawing.Point(336, 34);
		lCEle15.Location = location;
		this.LCEle1.Name = "LCEle1";
		System.Windows.Forms.Label lCEle16 = this.LCEle1;
		size = new System.Drawing.Size(10, 13);
		lCEle16.Size = size;
		this.LCEle1.TabIndex = 180;
		this.LCEle1.Text = ">";
		this.LCEle1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LCEle1.Visible = false;
		this.LE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE19 = this.LE7;
		location = new System.Drawing.Point(316, 108);
		lE19.Location = location;
		this.LE7.Name = "LE7";
		System.Windows.Forms.Label lE20 = this.LE7;
		size = new System.Drawing.Size(32, 23);
		lE20.Size = size;
		this.LE7.TabIndex = 109;
		this.LE7.Text = "E7";
		this.LE7.Visible = false;
		this.LE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE21 = this.LE6;
		location = new System.Drawing.Point(316, 83);
		lE21.Location = location;
		this.LE6.Name = "LE6";
		System.Windows.Forms.Label lE22 = this.LE6;
		size = new System.Drawing.Size(32, 23);
		lE22.Size = size;
		this.LE6.TabIndex = 108;
		this.LE6.Text = "E6";
		this.LE6.Visible = false;
		this.LEleA.AutoSize = true;
		System.Windows.Forms.Label lEleA = this.LEleA;
		location = new System.Drawing.Point(413, 10);
		lEleA.Location = location;
		this.LEleA.Name = "LEleA";
		System.Windows.Forms.Label lEleA2 = this.LEleA;
		size = new System.Drawing.Size(59, 13);
		lEleA2.Size = size;
		this.LEleA.TabIndex = 217;
		this.LEleA.Text = "Cta. Cte.";
		this.LEleA.Visible = false;
		this.CHDV.AutoSize = true;
		System.Windows.Forms.CheckBox cHDV = this.CHDV;
		location = new System.Drawing.Point(608, 10);
		cHDV.Location = location;
		this.CHDV.Name = "CHDV";
		System.Windows.Forms.CheckBox cHDV2 = this.CHDV;
		size = new System.Drawing.Size(15, 14);
		cHDV2.Size = size;
		this.CHDV.TabIndex = 169;
		this.CHDV.UseVisualStyleBackColor = true;
		this.CHDV.Visible = false;
		this.LE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE23 = this.LE5;
		location = new System.Drawing.Point(316, 58);
		lE23.Location = location;
		this.LE5.Name = "LE5";
		System.Windows.Forms.Label lE24 = this.LE5;
		size = new System.Drawing.Size(32, 23);
		lE24.Size = size;
		this.LE5.TabIndex = 107;
		this.LE5.Text = "E5";
		this.LE5.Visible = false;
		this.LE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE25 = this.LE1;
		location = new System.Drawing.Point(316, 31);
		lE25.Location = location;
		this.LE1.Name = "LE1";
		System.Windows.Forms.Label lE26 = this.LE1;
		size = new System.Drawing.Size(32, 23);
		lE26.Size = size;
		this.LE1.TabIndex = 106;
		this.LE1.Text = "E1";
		this.LE1.Visible = false;
		this.LEle6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle11 = this.LEle6;
		location = new System.Drawing.Point(230, 83);
		lEle11.Location = location;
		this.LEle6.Name = "LEle6";
		System.Windows.Forms.Label lEle12 = this.LEle6;
		size = new System.Drawing.Size(124, 23);
		lEle12.Size = size;
		this.LEle6.TabIndex = 57;
		this.LEle6.Text = "Elemento6";
		System.Windows.Forms.Label lEle13 = this.LEle0;
		location = new System.Drawing.Point(612, 9);
		lEle13.Location = location;
		this.LEle0.Name = "LEle0";
		System.Windows.Forms.Label lEle14 = this.LEle0;
		size = new System.Drawing.Size(45, 13);
		lEle14.Size = size;
		this.LEle0.TabIndex = 64;
		this.LEle0.Text = "Id";
		this.LEle0.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.LEle7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle15 = this.LEle7;
		location = new System.Drawing.Point(230, 108);
		lEle15.Location = location;
		this.LEle7.Name = "LEle7";
		System.Windows.Forms.Label lEle16 = this.LEle7;
		size = new System.Drawing.Size(124, 23);
		lEle16.Size = size;
		this.LEle7.TabIndex = 58;
		this.LEle7.Text = "Elemento7";
		this.LEle8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle17 = this.LEle8;
		location = new System.Drawing.Point(230, 133);
		lEle17.Location = location;
		this.LEle8.Name = "LEle8";
		System.Windows.Forms.Label lEle18 = this.LEle8;
		size = new System.Drawing.Size(124, 23);
		lEle18.Size = size;
		this.LEle8.TabIndex = 59;
		this.LEle8.Text = "Elemento8";
		this.TBObs.BackColor = System.Drawing.SystemColors.Control;
		this.TBObs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBObs.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBObs = this.TBObs;
		location = new System.Drawing.Point(354, 234);
		tBObs.Location = location;
		this.TBObs.MaxLength = 50;
		this.TBObs.Name = "TBObs";
		this.TBObs.ReadOnly = true;
		System.Windows.Forms.TextBox tBObs2 = this.TBObs;
		size = new System.Drawing.Size(249, 23);
		tBObs2.Size = size;
		this.TBObs.TabIndex = 63;
		this.LEle9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle19 = this.LEle9;
		location = new System.Drawing.Point(230, 158);
		lEle19.Location = location;
		this.LEle9.Name = "LEle9";
		System.Windows.Forms.Label lEle20 = this.LEle9;
		size = new System.Drawing.Size(124, 23);
		lEle20.Size = size;
		this.LEle9.TabIndex = 60;
		this.LEle9.Text = "Elemento9";
		this.LObs.AutoSize = true;
		System.Windows.Forms.Label lObs = this.LObs;
		location = new System.Drawing.Point(226, 238);
		lObs.Location = location;
		this.LObs.Name = "LObs";
		System.Windows.Forms.Label lObs2 = this.LObs;
		size = new System.Drawing.Size(78, 13);
		lObs2.Size = size;
		this.LObs.TabIndex = 62;
		this.LObs.Text = "Observación";
		this.LEle1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle21 = this.LEle1;
		location = new System.Drawing.Point(230, 31);
		lEle21.Location = location;
		this.LEle1.Name = "LEle1";
		System.Windows.Forms.Label lEle22 = this.LEle1;
		size = new System.Drawing.Size(124, 23);
		lEle22.Size = size;
		this.LEle1.TabIndex = 48;
		this.LEle1.Text = "Elemento1";
		this.LEle10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle23 = this.LEle10;
		location = new System.Drawing.Point(230, 183);
		lEle23.Location = location;
		this.LEle10.Name = "LEle10";
		System.Windows.Forms.Label lEle24 = this.LEle10;
		size = new System.Drawing.Size(124, 23);
		lEle24.Size = size;
		this.LEle10.TabIndex = 119;
		this.LEle10.Text = "Elemento10";
		this.LEle16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle25 = this.LEle16;
		location = new System.Drawing.Point(230, 208);
		lEle25.Location = location;
		this.LEle16.Name = "LEle16";
		System.Windows.Forms.Label lEle26 = this.LEle16;
		size = new System.Drawing.Size(124, 23);
		lEle26.Size = size;
		this.LEle16.TabIndex = 228;
		this.LEle16.Text = "Elemento16";
		this.LEle5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle27 = this.LEle5;
		location = new System.Drawing.Point(230, 58);
		lEle27.Location = location;
		this.LEle5.Name = "LEle5";
		System.Windows.Forms.Label lEle28 = this.LEle5;
		size = new System.Drawing.Size(124, 23);
		lEle28.Size = size;
		this.LEle5.TabIndex = 49;
		this.LEle5.Text = "Elemento5";
		this.TBEle1.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle11 = this.TBEle1;
		location = new System.Drawing.Point(354, 31);
		tBEle11.Location = location;
		this.TBEle1.MaxLength = 50;
		this.TBEle1.Name = "TBEle1";
		this.TBEle1.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle12 = this.TBEle1;
		size = new System.Drawing.Size(229, 23);
		tBEle12.Size = size;
		this.TBEle1.TabIndex = 50;
		this.TBEle5.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle13 = this.TBEle5;
		location = new System.Drawing.Point(354, 58);
		tBEle13.Location = location;
		this.TBEle5.MaxLength = 50;
		this.TBEle5.Name = "TBEle5";
		this.TBEle5.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle14 = this.TBEle5;
		size = new System.Drawing.Size(229, 23);
		tBEle14.Size = size;
		this.TBEle5.TabIndex = 51;
		this.TBEle6.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle15 = this.TBEle6;
		location = new System.Drawing.Point(354, 83);
		tBEle15.Location = location;
		this.TBEle6.MaxLength = 50;
		this.TBEle6.Name = "TBEle6";
		this.TBEle6.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle16 = this.TBEle6;
		size = new System.Drawing.Size(229, 23);
		tBEle16.Size = size;
		this.TBEle6.TabIndex = 52;
		this.TBEle7.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle17 = this.TBEle7;
		location = new System.Drawing.Point(354, 108);
		tBEle17.Location = location;
		this.TBEle7.MaxLength = 50;
		this.TBEle7.Name = "TBEle7";
		this.TBEle7.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle18 = this.TBEle7;
		size = new System.Drawing.Size(229, 23);
		tBEle18.Size = size;
		this.TBEle7.TabIndex = 53;
		this.TBEle8.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle19 = this.TBEle8;
		location = new System.Drawing.Point(354, 133);
		tBEle19.Location = location;
		this.TBEle8.MaxLength = 50;
		this.TBEle8.Name = "TBEle8";
		this.TBEle8.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle20 = this.TBEle8;
		size = new System.Drawing.Size(229, 23);
		tBEle20.Size = size;
		this.TBEle8.TabIndex = 54;
		this.TBEle9.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle21 = this.TBEle9;
		location = new System.Drawing.Point(354, 158);
		tBEle21.Location = location;
		this.TBEle9.MaxLength = 50;
		this.TBEle9.Name = "TBEle9";
		this.TBEle9.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle22 = this.TBEle9;
		size = new System.Drawing.Size(229, 23);
		tBEle22.Size = size;
		this.TBEle9.TabIndex = 55;
		this.TBEle10.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle23 = this.TBEle10;
		location = new System.Drawing.Point(354, 183);
		tBEle23.Location = location;
		this.TBEle10.MaxLength = 50;
		this.TBEle10.Name = "TBEle10";
		this.TBEle10.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle24 = this.TBEle10;
		size = new System.Drawing.Size(229, 23);
		tBEle24.Size = size;
		this.TBEle10.TabIndex = 118;
		this.TBEle16.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle25 = this.TBEle16;
		location = new System.Drawing.Point(354, 208);
		tBEle25.Location = location;
		this.TBEle16.MaxLength = 50;
		this.TBEle16.Name = "TBEle16";
		this.TBEle16.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle26 = this.TBEle16;
		size = new System.Drawing.Size(229, 23);
		tBEle26.Size = size;
		this.TBEle16.TabIndex = 227;
		this.DGVExamenes.AllowUserToAddRows = false;
		this.DGVExamenes.AllowUserToDeleteRows = false;
		this.DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this.DGVExamenes;
		location = new System.Drawing.Point(12, 308);
		dGVExamenes.Location = location;
		this.DGVExamenes.Name = "DGVExamenes";
		this.DGVExamenes.RowHeadersWidth = 24;
		this.DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVExamenes2 = this.DGVExamenes;
		size = new System.Drawing.Size(340, 330);
		dGVExamenes2.Size = size;
		this.DGVExamenes.TabIndex = 226;
		this.GBObs.BackColor = System.Drawing.Color.Transparent;
		this.GBObs.Controls.Add(this.TBCom);
		this.GBObs.Controls.Add(this.Label1);
		this.GBObs.Enabled = false;
		System.Windows.Forms.GroupBox gBObs = this.GBObs;
		location = new System.Drawing.Point(558, 364);
		gBObs.Location = location;
		this.GBObs.Name = "GBObs";
		System.Windows.Forms.GroupBox gBObs2 = this.GBObs;
		size = new System.Drawing.Size(403, 71);
		gBObs2.Size = size;
		this.GBObs.TabIndex = 227;
		this.GBObs.TabStop = false;
		this.TBCom.BackColor = System.Drawing.SystemColors.Control;
		this.TBCom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCom = this.TBCom;
		location = new System.Drawing.Point(100, 20);
		tBCom.Location = location;
		this.TBCom.MaxLength = 50;
		this.TBCom.Multiline = true;
		this.TBCom.Name = "TBCom";
		System.Windows.Forms.TextBox tBCom2 = this.TBCom;
		size = new System.Drawing.Size(285, 38);
		tBCom2.Size = size;
		this.TBCom.TabIndex = 83;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(16, 31);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(78, 13);
		label14.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Observación";
		this._BProcesar.BackColor = System.Drawing.Color.Lavender;
		this._BProcesar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bProcesar = this._BProcesar;
		location = new System.Drawing.Point(577, 648);
		bProcesar.Location = location;
		this._BProcesar.Name = "BProcesar";
		System.Windows.Forms.Button bProcesar2 = this._BProcesar;
		size = new System.Drawing.Size(90, 24);
		bProcesar2.Size = size;
		this._BProcesar.TabIndex = 229;
		this._BProcesar.Text = "Procesar";
		this._BProcesar.UseVisualStyleBackColor = false;
		this._BGrabar.BackColor = System.Drawing.Color.LightGoldenrodYellow;
		this._BGrabar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGrabar = this._BGrabar;
		location = new System.Drawing.Point(783, 648);
		bGrabar.Location = location;
		this._BGrabar.Name = "BGrabar";
		System.Windows.Forms.Button bGrabar2 = this._BGrabar;
		size = new System.Drawing.Size(76, 24);
		bGrabar2.Size = size;
		this._BGrabar.TabIndex = 228;
		this._BGrabar.Text = "Grabar";
		this._BGrabar.UseVisualStyleBackColor = false;
		this._BGrabar.Visible = false;
		this._BCancelar.BackColor = System.Drawing.Color.AliceBlue;
		this._BCancelar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
		this._BCancelar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(867, 648);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(76, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 230;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = false;
		this._BCancelar.Visible = false;
		this.GBFecha.BackColor = System.Drawing.Color.Transparent;
		this.GBFecha.Controls.Add(this.DTPFecha);
		this.GBFecha.Enabled = false;
		System.Windows.Forms.GroupBox gBFecha = this.GBFecha;
		location = new System.Drawing.Point(404, 308);
		gBFecha.Location = location;
		this.GBFecha.Name = "GBFecha";
		System.Windows.Forms.GroupBox gBFecha2 = this.GBFecha;
		size = new System.Drawing.Size(155, 65);
		gBFecha2.Size = size;
		this.GBFecha.TabIndex = 231;
		this.GBFecha.TabStop = false;
		this.GBFecha.Text = "Fecha de Atención";
		this.DTPFecha.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(17, 25);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(122, 22);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 1;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.TBHoraTM);
		this.GroupBox1.Controls.Add(this.DTPFechaTM);
		this.GroupBox1.Enabled = false;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(404, 364);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(155, 71);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 232;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Fecha T. Muestras";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(28, 46);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(34, 13);
		label16.Size = size;
		this.Label3.TabIndex = 199;
		this.Label3.Text = "Hora";
		this.TBHoraTM.BackColor = System.Drawing.SystemColors.Control;
		this.TBHoraTM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHoraTM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHoraTM = this.TBHoraTM;
		location = new System.Drawing.Point(68, 42);
		tBHoraTM.Location = location;
		this.TBHoraTM.MaxLength = 50;
		this.TBHoraTM.Name = "TBHoraTM";
		this.TBHoraTM.ReadOnly = true;
		System.Windows.Forms.TextBox tBHoraTM2 = this.TBHoraTM;
		size = new System.Drawing.Size(49, 23);
		tBHoraTM2.Size = size;
		this.TBHoraTM.TabIndex = 198;
		this.TBHoraTM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DTPFechaTM.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaTM.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaTM.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaTM = this.DTPFechaTM;
		location = new System.Drawing.Point(17, 17);
		dTPFechaTM.Location = location;
		this.DTPFechaTM.Name = "DTPFechaTM";
		System.Windows.Forms.DateTimePicker dTPFechaTM2 = this.DTPFechaTM;
		size = new System.Drawing.Size(122, 22);
		dTPFechaTM2.Size = size;
		this.DTPFechaTM.TabIndex = 1;
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(221, 22);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones de Pacientes";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GBFecha);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BProcesar);
		this.Controls.Add(this._BGrabar);
		this.Controls.Add(this.DGVExamenes);
		this.Controls.Add(this.PIngreso);
		this.Controls.Add(this.GBCodBar);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.GBObs);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu21_TomadeMuestras";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Toma de Muestras]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVMuestras).EndInit();
		this.GBCodBar.ResumeLayout(false);
		this.GBCodBar.PerformLayout();
		this.PIngreso.ResumeLayout(false);
		this.PIngreso.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).EndInit();
		this.GBObs.ResumeLayout(false);
		this.GBObs.PerformLayout();
		this.GBFecha.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void TomadeMuestras_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Toma de Muestras]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Toma de Muestras]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		LeerAtributos(perfil);
		LeerParametrizacion();
		LeerElementos();
		FijarColumnas();
		TBHoraTM.Text = Strings.Format(DateAndTime.Now.Hour, "00") + ":" + Strings.Format(DateAndTime.Now.Minute, "00");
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

	private void Toma_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void LeerAtributos(string atributo)
	{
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
				TSMICitaciones.Enabled = false;
			}
			else
			{
				TSMICitaciones.Enabled = true;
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

	private void BProcesar_Click(object sender, EventArgs e)
	{
		LimpiarPaciente();
		GBCodBar.Enabled = true;
		GBObs.Enabled = true;
		GBFecha.Enabled = true;
		BProcesar.Visible = false;
		BGrabar.Visible = true;
		BCancelar.Visible = true;
		TBCodBar.Focus();
	}

	private void BGrabar_Click(object sender, EventArgs e)
	{
		TBTMuestra.Text = DTPFechaTM.Value.Day.ToString("00") + "." + DTPFechaTM.Value.Month.ToString("00") + "." + DTPFechaTM.Value.Year;
		TBHTomaM.Text = TBHoraTM.Text;
		string text = Strings.Mid(TBHAtencion.Text, 1, 2) + Strings.Mid(TBHAtencion.Text, 4, 2) + Class4.FAbsoluta(TBTMuestra.Text) + Strings.Mid(TBHTomaM.Text, 1, 2) + Strings.Mid(TBHTomaM.Text, 4, 2) + Class4.FAbsoluta(TBFRecepcion.Text) + Strings.Mid(TBHRecepcion.Text, 1, 2) + Strings.Mid(TBHRecepcion.Text, 4, 2);
		string text2 = TablaDe(Conversions.ToInteger(TBUnico.Text));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE ordenesL" + text2 + " SET fh3d= '" + text + "' WHERE unico= " + TBUnico.Text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		GBCodBar.Enabled = false;
		GBObs.Enabled = false;
		GBFecha.Enabled = false;
		BProcesar.Visible = true;
		BGrabar.Visible = false;
		BCancelar.Visible = false;
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LimpiarPaciente();
		GBCodBar.Enabled = false;
		GBObs.Enabled = false;
		GBFecha.Enabled = false;
		BProcesar.Visible = true;
		BGrabar.Visible = false;
		BCancelar.Visible = false;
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
			}
		}
	}

	public void LeerElementos()
	{
		LE1.Text = "0";
		LE5.Text = "0";
		LE6.Text = "0";
		LE7.Text = "0";
		LE8.Text = "0";
		LE9.Text = "0";
		LE10.Text = "0";
		LE16.Text = "0";
		LEle1.Visible = false;
		TBEle1.Visible = false;
		LEle5.Visible = false;
		TBEle5.Visible = false;
		LEle6.Visible = false;
		TBEle6.Visible = false;
		LEle7.Visible = false;
		TBEle7.Visible = false;
		LEle8.Visible = false;
		TBEle8.Visible = false;
		LEle9.Visible = false;
		TBEle9.Visible = false;
		LEle10.Visible = false;
		TBEle10.Visible = false;
		LEle16.Visible = false;
		TBEle16.Visible = false;
		LEle11.Visible = false;
		TBEle11.Visible = false;
		LEle12.Visible = false;
		TBEle12.Visible = false;
		LEle13.Visible = false;
		TBEle13.Visible = false;
		LEle14.Visible = false;
		TBEle14.Visible = false;
		LEle15.Visible = false;
		TBEle15.Visible = false;
		CHDV.Checked = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Conversions.ToInteger(oleDbDataReader["digito"]) == 1)
				{
					CHDV.Checked = true;
				}
			}
		}
		int num = 1;
		int num2;
		int num3;
		do
		{
			if (num == 17)
			{
				num = 24;
			}
			if (num == 27)
			{
				num = 32;
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= " + Conversions.ToString(num), oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "E", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 1))
					{
						LEle1.Text = oleDbDataReader2["nombre"].ToString();
						LE1.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle1.Visible = true;
							TBEle1.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 1))
					{
						LEle5.Text = oleDbDataReader2["nombre"].ToString();
						LE5.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle5.Visible = true;
							TBEle5.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 2))
					{
						LEle6.Text = oleDbDataReader2["nombre"].ToString();
						LE6.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle6.Visible = true;
							TBEle6.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 3))
					{
						LEle7.Text = oleDbDataReader2["nombre"].ToString();
						LE7.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle7.Visible = true;
							TBEle7.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 4))
					{
						LEle8.Text = oleDbDataReader2["nombre"].ToString();
						LE8.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle8.Visible = true;
							TBEle8.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 5))
					{
						LEle9.Text = oleDbDataReader2["nombre"].ToString();
						LE9.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle9.Visible = true;
							TBEle9.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 6))
					{
						LEle10.Text = oleDbDataReader2["nombre"].ToString();
						LE10.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle10.Visible = true;
							TBEle10.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "O", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 7))
					{
						LEle16.Text = oleDbDataReader2["nombre"].ToString();
						LE16.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle16.Visible = true;
							TBEle16.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 1))
					{
						LEle11.Text = oleDbDataReader2["nombre"].ToString();
						LE11.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle11.Visible = true;
							TBEle11.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 2))
					{
						LEle12.Text = oleDbDataReader2["nombre"].ToString();
						LE12.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle12.Visible = true;
							TBEle12.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 3))
					{
						LEle13.Text = oleDbDataReader2["nombre"].ToString();
						LE13.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle13.Visible = true;
							TBEle13.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 4))
					{
						LEle14.Text = oleDbDataReader2["nombre"].ToString();
						LE14.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle14.Visible = true;
							TBEle14.Visible = true;
						}
					}
					if ((Operators.CompareString(oleDbDataReader2["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader2["posicion"]) == 5))
					{
						LEle15.Text = oleDbDataReader2["nombre"].ToString();
						LE15.Text = Conversions.ToString(num);
						if (Operators.ConditionalCompareObjectEqual(oleDbDataReader2["activo"], 1, TextCompare: false))
						{
							LEle15.Visible = true;
							TBEle15.Visible = true;
						}
					}
					if (Conversions.ToInteger(oleDbDataReader2["numero"]) == 32)
					{
						LEle0.Text = oleDbDataReader2["nombre"].ToString();
					}
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 32;
		}
		while (num2 <= num3);
	}

	public void FijarColumnas()
	{
		DataGridView dGVMuestras = DGVMuestras;
		dGVMuestras.Columns.Clear();
		dGVMuestras.Columns.Add("C. Barra", "C. Barra");
		dGVMuestras.Columns.Add("Contenido", "Contenido");
		dGVMuestras.Columns.Add("Estado", "Estado");
		dGVMuestras.Columns[0].Width = 90;
		dGVMuestras.Columns[1].Width = 170;
		dGVMuestras.Columns[2].Width = 60;
		dGVMuestras.Columns.Add("", "");
		dGVMuestras.Columns[3].Width = 20;
		dGVMuestras.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVMuestras = null;
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("#", "#");
		dGVExamenes.Columns.Add("Examen", "Examen");
		dGVExamenes.Columns.Add("codigo", "codigo");
		dGVExamenes.Columns.Add("Seccion", "Seccion");
		dGVExamenes.Columns[0].Width = 25;
		dGVExamenes.Columns[1].Width = 150;
		dGVExamenes.Columns[2].Visible = false;
		dGVExamenes.Columns[3].Width = 120;
		dGVExamenes.Columns.Add("", "");
		dGVExamenes.Columns[4].Width = 20;
		dGVExamenes = null;
	}

	public void LimpiarPaciente()
	{
		TBUnico.Text = "0";
		TBOrden.Text = "";
		TBFAtencion.Text = "";
		TBHAtencion.Text = "";
		TBTMuestra.Text = "";
		TBHTomaM.Text = "";
		TBFRecepcion.Text = "";
		TBHRecepcion.Text = "";
		TBId.Text = "0";
		TBCedula.Text = "";
		TBNombre.Text = "";
		TBSexo.Text = "";
		TBFNac.Text = "";
		TBEdad.Text = "";
		TBEle11.Text = "";
		TBEle12.Text = "";
		TBEle13.Text = "";
		TBEle14.Text = "";
		TBEle15.Text = "";
		TBEle1.Text = "";
		TBEle5.Text = "";
		TBEle6.Text = "";
		TBEle7.Text = "";
		TBEle8.Text = "";
		TBEle9.Text = "";
		TBEle10.Text = "";
		TBEle16.Text = "";
		TBObs.Text = "";
		CHUrgente.Checked = false;
		TBCtaCte.Text = "";
		DGVExamenes.Rows.Clear();
		DGVMuestras.Rows.Clear();
	}

	public void MostrarPaciente(int interno, string tabla)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (Operators.CompareString(ncorrel, "diario", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["diario"].ToString();
					}
					if (Operators.CompareString(ncorrel, "semanal", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["semanal"].ToString();
					}
					if (Operators.CompareString(ncorrel, "mensual", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["mensual"].ToString();
					}
					if (Operators.CompareString(ncorrel, "anual", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["anual"].ToString();
					}
					if (Operators.CompareString(ncorrel, "unico", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["interno"].ToString();
					}
					if (Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["gdiario"].ToString();
					}
					if (Operators.CompareString(ncorrel, "gmensual", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["gmensual"].ToString();
					}
					if (Operators.CompareString(ncorrel, "gsemanal", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["gsemanal"].ToString();
					}
					if (Operators.CompareString(ncorrel, "ganual", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["ganual"].ToString();
					}
					if (Operators.CompareString(ncorrel, "gunico", TextCompare: false) == 0)
					{
						TBOrden.Text = oleDbDataReader["gunico"].ToString();
					}
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					TBUnico.Text = Conversions.ToString(interno);
					TBFAtencion.Text = Class4.FechaLegible(oleDbDataReader2["fatencion"].ToString());
					TBHAtencion.Text = Class4.HoraLegible(Strings.Mid(oleDbDataReader2["fh3d"].ToString(), 1, 4));
					TBTMuestra.Text = Class4.FechaLegible(Strings.Mid(oleDbDataReader2["fh3d"].ToString(), 5, 8));
					TBHTomaM.Text = Class4.HoraLegible(Strings.Mid(oleDbDataReader2["fh3d"].ToString(), 13, 4));
					TBFRecepcion.Text = Class4.FechaLegible(Strings.Mid(oleDbDataReader2["fh3d"].ToString(), 17, 8));
					TBHRecepcion.Text = Class4.HoraLegible(Strings.Mid(oleDbDataReader2["fh3d"].ToString(), 25, 4));
					TBId.Text = oleDbDataReader2["idpaciente"].ToString();
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + TBId.Text, oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							oleDbDataReader3.Read();
							TBCedula.Text = oleDbDataReader3["cedula"].ToString();
							TBNombre.Text = oleDbDataReader3["nombre"].ToString();
							TBSexo.Text = oleDbDataReader3["sexo"].ToString();
							if (Information.IsDate(oleDbDataReader3["fnacimiento"].ToString()))
							{
								TBFNac.Text = oleDbDataReader3["fnacimiento"].ToString();
								TBEdad.Text = Class4.EdadActual(TBFNac.Text);
							}
							else
							{
								TBEdad.Text = oleDbDataReader3["edad"].ToString();
							}
							string text = oleDbDataReader3["elemento11"].ToString();
							if (Operators.CompareString(LE11.Text, "11", TextCompare: false) == 0)
							{
								TBEle11.Text = text;
							}
							if (Operators.CompareString(LE12.Text, "11", TextCompare: false) == 0)
							{
								TBEle12.Text = text;
							}
							if (Operators.CompareString(LE13.Text, "11", TextCompare: false) == 0)
							{
								TBEle13.Text = text;
							}
							if (Operators.CompareString(LE14.Text, "11", TextCompare: false) == 0)
							{
								TBEle14.Text = text;
							}
							if (Operators.CompareString(LE15.Text, "11", TextCompare: false) == 0)
							{
								TBEle15.Text = text;
							}
							string text2 = oleDbDataReader3["elemento12"].ToString();
							if (Operators.CompareString(LE11.Text, "12", TextCompare: false) == 0)
							{
								TBEle11.Text = text2;
							}
							if (Operators.CompareString(LE12.Text, "12", TextCompare: false) == 0)
							{
								TBEle12.Text = text2;
							}
							if (Operators.CompareString(LE13.Text, "12", TextCompare: false) == 0)
							{
								TBEle13.Text = text2;
							}
							if (Operators.CompareString(LE14.Text, "12", TextCompare: false) == 0)
							{
								TBEle14.Text = text2;
							}
							if (Operators.CompareString(LE15.Text, "12", TextCompare: false) == 0)
							{
								TBEle15.Text = text2;
							}
							string text3 = oleDbDataReader3["elemento13"].ToString();
							if (Operators.CompareString(LE11.Text, "13", TextCompare: false) == 0)
							{
								TBEle11.Text = text3;
							}
							if (Operators.CompareString(LE12.Text, "13", TextCompare: false) == 0)
							{
								TBEle12.Text = text3;
							}
							if (Operators.CompareString(LE13.Text, "13", TextCompare: false) == 0)
							{
								TBEle13.Text = text3;
							}
							if (Operators.CompareString(LE14.Text, "13", TextCompare: false) == 0)
							{
								TBEle14.Text = text3;
							}
							if (Operators.CompareString(LE15.Text, "13", TextCompare: false) == 0)
							{
								TBEle15.Text = text3;
							}
							string text4 = oleDbDataReader3["elemento14"].ToString();
							if (Operators.CompareString(LE11.Text, "14", TextCompare: false) == 0)
							{
								TBEle11.Text = text4;
							}
							if (Operators.CompareString(LE12.Text, "14", TextCompare: false) == 0)
							{
								TBEle12.Text = text4;
							}
							if (Operators.CompareString(LE13.Text, "14", TextCompare: false) == 0)
							{
								TBEle13.Text = text4;
							}
							if (Operators.CompareString(LE14.Text, "14", TextCompare: false) == 0)
							{
								TBEle14.Text = text4;
							}
							if (Operators.CompareString(LE15.Text, "14", TextCompare: false) == 0)
							{
								TBEle15.Text = text4;
							}
							string text5 = oleDbDataReader3["elemento15"].ToString();
							if (Operators.CompareString(LE11.Text, "15", TextCompare: false) == 0)
							{
								TBEle11.Text = text5;
							}
							if (Operators.CompareString(LE12.Text, "15", TextCompare: false) == 0)
							{
								TBEle12.Text = text5;
							}
							if (Operators.CompareString(LE13.Text, "15", TextCompare: false) == 0)
							{
								TBEle13.Text = text5;
							}
							if (Operators.CompareString(LE14.Text, "15", TextCompare: false) == 0)
							{
								TBEle14.Text = text5;
							}
							if (Operators.CompareString(LE15.Text, "15", TextCompare: false) == 0)
							{
								TBEle15.Text = text5;
							}
						}
					}
					TBEle1.Text = Class4.NombreDe("E1", oleDbDataReader2["elemento1"].ToString());
					string codigo = oleDbDataReader2["elemento5"].ToString();
					if (Operators.CompareString(LE5.Text, "5", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE6.Text, "5", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE7.Text, "5", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE8.Text, "5", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE9.Text, "5", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE10.Text, "5", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E5", codigo);
					}
					if (Operators.CompareString(LE16.Text, "5", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E5", codigo);
					}
					string codigo2 = oleDbDataReader2["elemento6"].ToString();
					if (Operators.CompareString(LE5.Text, "6", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE6.Text, "6", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE7.Text, "6", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE8.Text, "6", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE9.Text, "6", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE10.Text, "6", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E6", codigo2);
					}
					if (Operators.CompareString(LE16.Text, "6", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E6", codigo2);
					}
					string codigo3 = oleDbDataReader2["elemento7"].ToString();
					if (Operators.CompareString(LE5.Text, "7", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE6.Text, "7", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE7.Text, "7", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE8.Text, "7", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE9.Text, "7", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE10.Text, "7", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E7", codigo3);
					}
					if (Operators.CompareString(LE16.Text, "7", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E7", codigo3);
					}
					string codigo4 = oleDbDataReader2["elemento8"].ToString();
					if (Operators.CompareString(LE5.Text, "8", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE6.Text, "8", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE7.Text, "8", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE8.Text, "8", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE9.Text, "8", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE10.Text, "8", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E8", codigo4);
					}
					if (Operators.CompareString(LE16.Text, "8", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E8", codigo4);
					}
					string codigo5 = oleDbDataReader2["elemento9"].ToString();
					if (Operators.CompareString(LE5.Text, "9", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE6.Text, "9", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE7.Text, "9", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE8.Text, "9", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE9.Text, "9", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE10.Text, "9", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E9", codigo5);
					}
					if (Operators.CompareString(LE16.Text, "9", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E9", codigo5);
					}
					string codigo6 = oleDbDataReader2["elemento10"].ToString();
					if (Operators.CompareString(LE5.Text, "10", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE6.Text, "10", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE7.Text, "10", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE8.Text, "10", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE9.Text, "10", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE10.Text, "10", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E10", codigo6);
					}
					if (Operators.CompareString(LE16.Text, "10", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E10", codigo6);
					}
					string codigo7 = oleDbDataReader2["elemento16"].ToString();
					if (Operators.CompareString(LE5.Text, "16", TextCompare: false) == 0)
					{
						TBEle5.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE6.Text, "16", TextCompare: false) == 0)
					{
						TBEle6.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE7.Text, "16", TextCompare: false) == 0)
					{
						TBEle7.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE8.Text, "16", TextCompare: false) == 0)
					{
						TBEle8.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE9.Text, "16", TextCompare: false) == 0)
					{
						TBEle9.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE10.Text, "16", TextCompare: false) == 0)
					{
						TBEle10.Text = Class4.NombreDe("E16", codigo7);
					}
					if (Operators.CompareString(LE16.Text, "16", TextCompare: false) == 0)
					{
						TBEle16.Text = Class4.NombreDe("E16", codigo7);
					}
					TBObs.Text = oleDbDataReader2["obs"].ToString();
					if (Operators.CompareString(oleDbDataReader2["urgente"].ToString(), "0", TextCompare: false) == 0)
					{
						CHUrgente.Checked = false;
					}
					else
					{
						CHUrgente.Checked = true;
					}
					TBCtaCte.Text = oleDbDataReader2["cuenta"].ToString();
				}
			}
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND estado<> 'Eliminado' ORDER BY linea", oleDbConnection4);
			using (oleDbConnection4)
			{
				oleDbConnection4.Open();
				OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
				if (oleDbDataReader4.HasRows)
				{
					DGVExamenes.Rows.Clear();
					while (oleDbDataReader4.Read())
					{
						DGVExamenes.Rows.Add(oleDbDataReader4["linea"].ToString(), NombreDe(oleDbDataReader4["examen"].ToString()), oleDbDataReader4["examen"].ToString(), Class4.NombreDe("seccion", ElementoDe("seccion", oleDbDataReader4["examen"].ToString())));
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Mostrar Datos de la Orden", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void BuscarPaciente()
	{
		string text = TBCodBar.Text;
		if (text.Length <= 2)
		{
			return;
		}
		checked
		{
			text = Strings.Right(text, text.Length - 2);
			string text2 = "";
			int num = 0;
			int year = DTPFecha.Value.Year;
			int month = DTPFecha.Value.Month;
			int day = DTPFecha.Value.Day;
			switch (ncorrel)
			{
			case "ganual":
				sel = "SELECT * FROM ordenesL WHERE ganual= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND aa= " + Conversions.ToString(year);
				break;
			case "gmensual":
				sel = "SELECT * FROM ordenesL WHERE gmensual= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
				break;
			case "gdiario":
				sel = "SELECT * FROM ordenesL WHERE gdiario= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
				break;
			case "gunico":
				sel = "SELECT * FROM ordenesL WHERE gunico= " + Conversions.ToString(Conversions.ToInteger(text));
				break;
			case "anual":
				sel = "SELECT * FROM ordenesL WHERE anual= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND aa= " + Conversions.ToString(year);
				break;
			case "mensual":
				sel = "SELECT * FROM ordenesL WHERE mensual= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
				break;
			case "diario":
				sel = "SELECT * FROM ordenesL WHERE diario= " + Conversions.ToString(Conversions.ToInteger(text)) + " AND dd= " + Conversions.ToString(day) + " AND mm= " + Conversions.ToString(month) + " AND aa= " + Conversions.ToString(year);
				break;
			case "unico":
				sel = "SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(Conversions.ToInteger(text));
				break;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["unico"]);
					text2 = oleDbDataReader["tabla"].ToString();
				}
			}
			if (!((num > 0) & Versioned.IsNumeric(text2)))
			{
				return;
			}
			if (DGVMuestras.RowCount == 0)
			{
				MostrarPaciente(num, text2);
				string fecha = TBFAtencion.Text;
				string text3 = TBOrden.Text;
				int conjunto = 1;
				int dig = DigitosDe(conjunto) - 2;
				GenerarEtiquetas(text2, num, Conversions.ToInteger(text3), dig);
				MostrarEtiquetas(num, text2, fecha, text3);
			}
			bool flag = false;
			int num2 = DGVMuestras.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVMuestras.Rows[num3].Cells[0].Value, TBCodBar.Text, TextCompare: false))
				{
					DGVMuestras.Rows[num3].Cells[2].Value = "tomando";
					flag = true;
				}
				num3++;
			}
			if (!flag)
			{
				MessageBox.Show("este código pertenece a otro paciente!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	public void MostrarEtiquetas(int interno, string tabla, string fecha, string orden)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea, examen, etiquetas FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND (estado<> 'Validado' AND estado<> 'Eliminado') ORDER BY linea", oleDbConnection);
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
				string[] array = new string[25];
				int num = 0;
				string[] array2 = (string[])Utils.CopyArray(array2, new string[1]);
				string[] array3 = (string[])Utils.CopyArray(array3, new string[1]);
				string[] array4 = (string[])Utils.CopyArray(array4, new string[1]);
				array2[0] = "";
				array3[0] = "";
				array4[0] = "";
				while (oleDbDataReader.Read())
				{
					int num2 = Conversions.ToInteger(oleDbDataReader["linea"]);
					string[] array5 = new string[5];
					string str = oleDbDataReader["etiquetas"].ToString();
					array5[0] = Strings.Mid(str, 1, 10).Trim();
					array5[1] = Strings.Mid(str, 13, 10).Trim();
					array5[2] = Strings.Mid(str, 25, 10).Trim();
					array5[3] = Strings.Mid(str, 37, 10).Trim();
					array5[4] = Strings.Mid(str, 49, 10).Trim();
					int num3 = 0;
					while (Operators.CompareString(array5[num3], "", TextCompare: false) != 0)
					{
						int num4 = Array.IndexOf(array2, array5[num3]);
						if (num4 == -1)
						{
							num++;
							array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
							array3 = (string[])Utils.CopyArray(array3, new string[num + 1]);
							array4 = (string[])Utils.CopyArray(array4, new string[num + 1]);
							array2[num] = array5[num3];
							array3[num] = num2.ToString("00");
							string categoria = Strings.Left(array5[num3], 2);
							array4[num] = DescripcionDe(categoria);
							num4 = num;
						}
						else
						{
							string[] array6 = array3;
							int num5 = num4;
							array6[num5] = array3[num5] + num2.ToString("00");
						}
						num3++;
						int num6 = num3;
						int num7 = 4;
						if (num6 > num7)
						{
							break;
						}
					}
				}
				if (num == 0)
				{
					DGVMuestras.Rows.Add("", "", "");
					return;
				}
				int num8 = num;
				int num9 = 1;
				while (true)
				{
					int num10 = num9;
					int num7 = num8;
					if (num10 <= num7)
					{
						DGVMuestras.Rows.Add(array2[num9], array4[num9], "");
						num9++;
						continue;
					}
					break;
				}
			}
		}
	}

	public void GenerarEtiquetas(string tabla, int interno, int folio, int dig)
	{
		checked
		{
			try
			{
				string[] array = new string[11];
				object[] array2 = new object[16];
				int num = 0;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND estado<> 'Eliminado'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						return;
					}
					string fecha = default;
					while (oleDbDataReader.Read())
					{
						string text = oleDbDataReader["examen"].ToString();
						int linea = Conversions.ToInteger(oleDbDataReader["linea"]);
						bool flag = false;
						BorrarEtiquetas(tabla, interno, linea);
						string text2 = CategoriaDe(text);
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							bool flag2 = true;
							int num2 = 0;
							int num3;
							int num4;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(array2[num2], text2, TextCompare: false))
								{
									flag2 = false;
									break;
								}
								num2++;
								num3 = num2;
								num4 = 14;
							}
							while (num3 <= num4);
							if (flag2)
							{
								array2[num] = text2;
								num++;
								string barra = text2 + Strings.Right("0000000000000000" + folio, dig);
								if (Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0)
								{
									barra = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
								}
								GrabarEtiqueta(tabla, interno, linea, barra);
								flag = true;
							}
							else
							{
								string barra2 = text2 + Strings.Right("0000000000000000" + folio, dig);
								GrabarEtiqueta(tabla, interno, linea, barra2);
							}
						}
						if (flag)
						{
							continue;
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND tipo= 'Prestación'", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								continue;
							}
							while (oleDbDataReader2.Read())
							{
								text2 = CategoriaDe(oleDbDataReader2["texto1"].ToString());
								if (Operators.CompareString(text2, "", TextCompare: false) == 0)
								{
									continue;
								}
								bool flag3 = true;
								int num5 = 0;
								int num6;
								int num4;
								do
								{
									if (Operators.ConditionalCompareObjectEqual(array2[num5], text2, TextCompare: false))
									{
										flag3 = false;
										break;
									}
									num5++;
									num6 = num5;
									num4 = 14;
								}
								while (num6 <= num4);
								if (flag3)
								{
									array2[num] = text2;
									num++;
									string barra3 = text2 + Strings.Right("0000000000000000" + folio, dig);
									if (Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0)
									{
										barra3 = text2 + Class4.NumeroDeDiaDe(fecha) + Strings.Format(folio, "000");
									}
									GrabarEtiqueta(tabla, interno, linea, barra3);
								}
								else
								{
									string barra4 = text2 + Strings.Right("0000000000000000" + folio, dig);
									GrabarEtiqueta(tabla, interno, linea, barra4);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Reparar Generación de Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GrabarEtiqueta(string tabla, int interno, int linea, string barra)
	{
		try
		{
			bool flag = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					string[] array = new string[5];
					string str = oleDbDataReader["etiquetas"].ToString();
					array[0] = Strings.Mid(str, 1, 10).Trim();
					array[1] = Strings.Mid(str, 13, 10).Trim();
					array[2] = Strings.Mid(str, 25, 10).Trim();
					array[3] = Strings.Mid(str, 37, 10).Trim();
					array[4] = Strings.Mid(str, 49, 10).Trim();
					if ((Operators.CompareString(array[0], barra, TextCompare: false) == 0) | (Operators.CompareString(array[1], barra, TextCompare: false) == 0) | (Operators.CompareString(array[2], barra, TextCompare: false) == 0) | (Operators.CompareString(array[3], barra, TextCompare: false) == 0) | (Operators.CompareString(array[4], barra, TextCompare: false) == 0))
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				barra = Strings.Left(barra + "            ", 12);
				string cmdText = "UPDATE peticionesL" + tabla + " SET etiquetas= etiquetas + '" + barra + "' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea);
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void BorrarEtiquetas(string tabla, int interno, int linea)
	{
		string cmdText = "UPDATE peticionesL" + tabla + " SET etiquetas= '' WHERE unico= " + Conversions.ToString(interno) + " AND linea= " + Conversions.ToString(linea);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	private void TBCodBar_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			BuscarPaciente();
			TBCodBar.Text = "";
			TBCodBar.Focus();
		}
	}

	public string NombreDe(string codigo)
	{
		string cmdText = "SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "' AND (tipo= 'P' OR tipo= 'I')";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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

	public string ElementoDe(string campo, string codigo)
	{
		string cmdText = "SELECT " + campo + " FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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
			if (Operators.CompareString(campo, "seccion", TextCompare: false) == 0)
			{
				result = oleDbDataReader["seccion"].ToString();
				return result;
			}
			if (Operators.CompareString(campo, "muestra", TextCompare: false) == 0)
			{
				result = oleDbDataReader["muestra"].ToString();
				return result;
			}
		}
		return result;
	}

	public string DescripcionDe(string categoria)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4 AND codigo= '" + categoria + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = oleDbDataReader["nombre"].ToString();
				string text2 = oleDbDataReader["compacto"].ToString();
				if (Operators.CompareString(text2, "", TextCompare: false) == 0)
				{
					result = text;
					return result;
				}
				result = text + " [" + text2 + "]";
				return result;
			}
		}
		return result;
	}

	public string CategoriaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT categoria FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["categoria"].ToString();
			}
			return string.Empty;
		}
	}

	public int DigitosDe(int conjunto)
	{
		int result = default;
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(conjunto) + " AND numero= 0", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					result = Conversions.ToInteger(Strings.Mid(oleDbDataReader["formato"].ToString(), 6, 2));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 6;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string TablaDe(int interno)
	{
		string result = default;
		if (!volumen)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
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
			TBHoraTM.Text = Strings.Format(DateAndTime.Now.Hour, "00") + ":" + Strings.Format(DateAndTime.Now.Minute, "00");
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
