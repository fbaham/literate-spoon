using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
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
public class Menu67_Pacientes : Form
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

	[AccessedThroughProperty("GBSeleccion")]
	private GroupBox _GBSeleccion;

	[AccessedThroughProperty("TBNombreS")]
	private TextBox _TBNombreS;

	[AccessedThroughProperty("TBCedulaS")]
	private TextBox _TBCedulaS;

	[AccessedThroughProperty("RBPacNom")]
	private RadioButton _RBPacNom;

	[AccessedThroughProperty("RBPacCed")]
	private RadioButton _RBPacCed;

	[AccessedThroughProperty("RBPacTod")]
	private RadioButton _RBPacTod;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("LRegistros")]
	private Label _LRegistros;

	[AccessedThroughProperty("DGVSeleccion")]
	private DataGridView _DGVSeleccion;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("CBSexo")]
	private ComboBox _CBSexo;

	[AccessedThroughProperty("BEdad")]
	private Button _BEdad;

	[AccessedThroughProperty("TBEle15")]
	private TextBox _TBEle15;

	[AccessedThroughProperty("TBEle14")]
	private TextBox _TBEle14;

	[AccessedThroughProperty("TBEle13")]
	private TextBox _TBEle13;

	[AccessedThroughProperty("TBEle12")]
	private TextBox _TBEle12;

	[AccessedThroughProperty("TBEle11")]
	private TextBox _TBEle11;

	[AccessedThroughProperty("LEle15")]
	private Label _LEle15;

	[AccessedThroughProperty("LEle14")]
	private Label _LEle14;

	[AccessedThroughProperty("LEle13")]
	private Label _LEle13;

	[AccessedThroughProperty("LEle12")]
	private Label _LEle12;

	[AccessedThroughProperty("LEle11")]
	private Label _LEle11;

	[AccessedThroughProperty("TBEdad")]
	private TextBox _TBEdad;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("TBFNac")]
	private TextBox _TBFNac;

	[AccessedThroughProperty("BImportar")]
	private Button _BImportar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("BRuta")]
	private Button _BRuta;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("CBTipo")]
	private ComboBox _CBTipo;

	[AccessedThroughProperty("BRut")]
	private Button _BRut;

	[AccessedThroughProperty("LE15")]
	private Label _LE15;

	[AccessedThroughProperty("LE14")]
	private Label _LE14;

	[AccessedThroughProperty("LE13")]
	private Label _LE13;

	[AccessedThroughProperty("LE12")]
	private Label _LE12;

	[AccessedThroughProperty("LE11")]
	private Label _LE11;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("BUnificar")]
	private Button _BUnificar;

	[AccessedThroughProperty("TBSexo")]
	private TextBox _TBSexo;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TBDesde")]
	private TextBox _TBDesde;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombreG")]
	private TextBox _TBNombreG;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigoG")]
	private TextBox _TBCodigoG;

	[AccessedThroughProperty("BModificarG")]
	private Button _BModificarG;

	[AccessedThroughProperty("DGVGrupos")]
	private DataGridView _DGVGrupos;

	[AccessedThroughProperty("BCrearG")]
	private Button _BCrearG;

	[AccessedThroughProperty("BListarG")]
	private Button _BListarG;

	[AccessedThroughProperty("BEliminarG")]
	private Button _BEliminarG;

	[AccessedThroughProperty("BCancelarG")]
	private Button _BCancelarG;

	[AccessedThroughProperty("BAceptarG")]
	private Button _BAceptarG;

	[AccessedThroughProperty("TBHasta")]
	private TextBox _TBHasta;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BCalcular")]
	private Button _BCalcular;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	[AccessedThroughProperty("BFusionar")]
	private Button _BFusionar;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBGE")]
	private TextBox _TBGE;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CBRango")]
	private ComboBox _CBRango;

	private string servidorlab;

	private string perfil;

	private string sel;

	private bool nuevo;

	private bool nuevoG;

	private bool digitover;

	private bool proceso;

	private bool procesoG;

	private bool admin;

	private bool volumen;

	private bool dual;

	private DateTime finicio;

	private BindingSource BindingSourceSel;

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

	internal virtual GroupBox GBSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSeleccion = value;
		}
	}

	internal virtual TextBox TBNombreS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBNombreS != null)
			{
				_TBNombreS.TextChanged -= TBNombreS_TextChanged;
			}
			_TBNombreS = value;
			if (_TBNombreS != null)
			{
				_TBNombreS.TextChanged += TBNombreS_TextChanged;
			}
		}
	}

	internal virtual TextBox TBCedulaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCedulaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCedulaS != null)
			{
				_TBCedulaS.TextChanged -= TBCedulaS_TextChanged;
			}
			_TBCedulaS = value;
			if (_TBCedulaS != null)
			{
				_TBCedulaS.TextChanged += TBCedulaS_TextChanged;
			}
		}
	}

	internal virtual RadioButton RBPacNom
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPacNom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPacNom = value;
		}
	}

	internal virtual RadioButton RBPacCed
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPacCed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPacCed = value;
		}
	}

	internal virtual RadioButton RBPacTod
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPacTod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPacTod = value;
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

	internal virtual Label LRegistros
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegistros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegistros = value;
		}
	}

	internal virtual DataGridView DGVSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CurrentCellChanged -= DGVseleccion_CurrentCellChanged;
				_DGVSeleccion.CellBeginEdit -= DGVSeleccion_CellBeginEdit;
			}
			_DGVSeleccion = value;
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CurrentCellChanged += DGVseleccion_CurrentCellChanged;
				_DGVSeleccion.CellBeginEdit += DGVSeleccion_CellBeginEdit;
			}
		}
	}

	internal virtual Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
			}
		}
	}

	internal virtual ComboBox CBSexo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSexo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSexo = value;
		}
	}

	internal virtual Button BEdad
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEdad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEdad != null)
			{
				_BEdad.Click -= BEdad_Click;
			}
			_BEdad = value;
			if (_BEdad != null)
			{
				_BEdad.Click += BEdad_Click;
			}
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

	internal virtual TextBox TBFNac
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

	internal virtual Button BImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImportar != null)
			{
				_BImportar.Click -= BImportar_Click;
			}
			_BImportar = value;
			if (_BImportar != null)
			{
				_BImportar.Click += BImportar_Click;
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
				_BEliminar.Click -= BEliminar_Click;
				_BEliminar.MouseDown -= BEliminar_MouseDown;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
				_BEliminar.MouseDown += BEliminar_MouseDown;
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

	internal virtual Button BRut
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRut != null)
			{
				_BRut.Click -= BRut_Click;
			}
			_BRut = value;
			if (_BRut != null)
			{
				_BRut.Click += BRut_Click;
			}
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

	internal virtual Button BUnificar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BUnificar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BUnificar != null)
			{
				_BUnificar.Click -= BUnificar_Click;
			}
			_BUnificar = value;
			if (_BUnificar != null)
			{
				_BUnificar.Click += BUnificar_Click;
			}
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

	internal virtual TextBox TBDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDesde = value;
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

	internal virtual TextBox TBNombreG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreG = value;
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

	internal virtual TextBox TBCodigoG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoG = value;
		}
	}

	internal virtual Button BModificarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarG != null)
			{
				_BModificarG.Click -= BModificarG_Click;
			}
			_BModificarG = value;
			if (_BModificarG != null)
			{
				_BModificarG.Click += BModificarG_Click;
			}
		}
	}

	internal virtual DataGridView DGVGrupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVGrupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVGrupos != null)
			{
				_DGVGrupos.CurrentCellChanged -= DGVGrupos_CurrentCellChanged;
			}
			_DGVGrupos = value;
			if (_DGVGrupos != null)
			{
				_DGVGrupos.CurrentCellChanged += DGVGrupos_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearG != null)
			{
				_BCrearG.Click -= BCrearG_Click;
			}
			_BCrearG = value;
			if (_BCrearG != null)
			{
				_BCrearG.Click += BCrearG_Click;
			}
		}
	}

	internal virtual Button BListarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarG != null)
			{
				_BListarG.Click -= BListarG_Click;
			}
			_BListarG = value;
			if (_BListarG != null)
			{
				_BListarG.Click += BListarG_Click;
			}
		}
	}

	internal virtual Button BEliminarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarG != null)
			{
				_BEliminarG.MouseDown -= BEliminarG_MouseDown;
				_BEliminarG.Click -= BEliminarG_Click;
			}
			_BEliminarG = value;
			if (_BEliminarG != null)
			{
				_BEliminarG.MouseDown += BEliminarG_MouseDown;
				_BEliminarG.Click += BEliminarG_Click;
			}
		}
	}

	internal virtual Button BCancelarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarG != null)
			{
				_BCancelarG.Click -= BCancelarG_Click;
			}
			_BCancelarG = value;
			if (_BCancelarG != null)
			{
				_BCancelarG.Click += BCancelarG_Click;
			}
		}
	}

	internal virtual Button BAceptarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarG != null)
			{
				_BAceptarG.Click -= BAceptarG_Click;
			}
			_BAceptarG = value;
			if (_BAceptarG != null)
			{
				_BAceptarG.Click += BAceptarG_Click;
			}
		}
	}

	internal virtual TextBox TBHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHasta = value;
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

	internal virtual Button BCalcular
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCalcular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCalcular != null)
			{
				_BCalcular.Click -= BCalcular_Click;
			}
			_BCalcular = value;
			if (_BCalcular != null)
			{
				_BCalcular.Click += BCalcular_Click;
			}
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
			if (_Button2 != null)
			{
				_Button2.Click -= Button2_Click;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += Button2_Click;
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

	internal virtual Button BFusionar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFusionar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFusionar != null)
			{
				_BFusionar.Click -= BFusionar_Click;
			}
			_BFusionar = value;
			if (_BFusionar != null)
			{
				_BFusionar.Click += BFusionar_Click;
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

	internal virtual ComboBox CBRango
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBRango;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBRango = value;
		}
	}

	public Menu67_Pacientes()
	{
		FormClosing += Me_FormClosing;
		Load += Pacientes_Load;
		Activated += DefinPac_Activated;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu67_Pacientes));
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
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this._TBNombreS = new System.Windows.Forms.TextBox();
		this._TBNombreS.TextChanged += new System.EventHandler(this.TBNombreS_TextChanged);
		this._TBCedulaS = new System.Windows.Forms.TextBox();
		this._TBCedulaS.TextChanged += new System.EventHandler(this.TBCedulaS_TextChanged);
		this.RBPacNom = new System.Windows.Forms.RadioButton();
		this.RBPacCed = new System.Windows.Forms.RadioButton();
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.RBPacTod = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BFusionar = new System.Windows.Forms.Button();
		this._BFusionar.Click += new System.EventHandler(this.BFusionar_Click);
		this._Button2 = new System.Windows.Forms.Button();
		this._Button2.Click += new System.EventHandler(this.Button2_Click);
		this.CBTipo = new System.Windows.Forms.ComboBox();
		this._BRuta = new System.Windows.Forms.Button();
		this._BRuta.Click += new System.EventHandler(this.BRuta_Click);
		this._BImportar = new System.Windows.Forms.Button();
		this._BImportar.Click += new System.EventHandler(this.BImportar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BEliminar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminar_MouseDown);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.LRegistros = new System.Windows.Forms.Label();
		this._DGVSeleccion = new System.Windows.Forms.DataGridView();
		this._DGVSeleccion.CurrentCellChanged += new System.EventHandler(this.DGVseleccion_CurrentCellChanged);
		this._DGVSeleccion.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVSeleccion_CellBeginEdit);
		this._BUnificar = new System.Windows.Forms.Button();
		this._BUnificar.Click += new System.EventHandler(this.BUnificar_Click);
		this.TBSexo = new System.Windows.Forms.TextBox();
		this.LE15 = new System.Windows.Forms.Label();
		this.LE14 = new System.Windows.Forms.Label();
		this.LE13 = new System.Windows.Forms.Label();
		this.LE12 = new System.Windows.Forms.Label();
		this.LE11 = new System.Windows.Forms.Label();
		this._BRut = new System.Windows.Forms.Button();
		this._BRut.Click += new System.EventHandler(this.BRut_Click);
		this.TBId = new System.Windows.Forms.TextBox();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.CBSexo = new System.Windows.Forms.ComboBox();
		this._BEdad = new System.Windows.Forms.Button();
		this._BEdad.Click += new System.EventHandler(this.BEdad_Click);
		this.TBEle15 = new System.Windows.Forms.TextBox();
		this.TBEle14 = new System.Windows.Forms.TextBox();
		this.TBEle13 = new System.Windows.Forms.TextBox();
		this.TBEle12 = new System.Windows.Forms.TextBox();
		this.TBEle11 = new System.Windows.Forms.TextBox();
		this.LEle15 = new System.Windows.Forms.Label();
		this.LEle14 = new System.Windows.Forms.Label();
		this.LEle13 = new System.Windows.Forms.Label();
		this.LEle12 = new System.Windows.Forms.Label();
		this.LEle11 = new System.Windows.Forms.Label();
		this.TBEdad = new System.Windows.Forms.TextBox();
		this.Label42 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label45 = new System.Windows.Forms.Label();
		this.TBFNac = new System.Windows.Forms.TextBox();
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBGE = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TBHasta = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBDesde = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBNombreG = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigoG = new System.Windows.Forms.TextBox();
		this._BModificarG = new System.Windows.Forms.Button();
		this._BModificarG.Click += new System.EventHandler(this.BModificarG_Click);
		this._DGVGrupos = new System.Windows.Forms.DataGridView();
		this._DGVGrupos.CurrentCellChanged += new System.EventHandler(this.DGVGrupos_CurrentCellChanged);
		this._BCrearG = new System.Windows.Forms.Button();
		this._BCrearG.Click += new System.EventHandler(this.BCrearG_Click);
		this._BListarG = new System.Windows.Forms.Button();
		this._BListarG.Click += new System.EventHandler(this.BListarG_Click);
		this._BEliminarG = new System.Windows.Forms.Button();
		this._BEliminarG.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarG_MouseDown);
		this._BEliminarG.Click += new System.EventHandler(this.BEliminarG_Click);
		this._BCancelarG = new System.Windows.Forms.Button();
		this._BCancelarG.Click += new System.EventHandler(this.BCancelarG_Click);
		this._BAceptarG = new System.Windows.Forms.Button();
		this._BAceptarG.Click += new System.EventHandler(this.BAceptarG_Click);
		this._BCalcular = new System.Windows.Forms.Button();
		this._BCalcular.Click += new System.EventHandler(this.BCalcular_Click);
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
		this.CBRango = new System.Windows.Forms.ComboBox();
		this.MSPrincipal.SuspendLayout();
		this.GBSeleccion.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVGrupos).BeginInit();
		this.STSPrincipal.SuspendLayout();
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
		this.MSPrincipal.TabIndex = 49;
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
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(249, 22);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Enabled = false;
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
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this._TBNombreS);
		this.GBSeleccion.Controls.Add(this._TBCedulaS);
		this.GBSeleccion.Controls.Add(this.RBPacNom);
		this.GBSeleccion.Controls.Add(this.RBPacCed);
		this.GBSeleccion.Controls.Add(this._BAplicar);
		this.GBSeleccion.Controls.Add(this.RBPacTod);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		location = new System.Drawing.Point(128, 261);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		size = new System.Drawing.Size(395, 110);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 88;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this._TBNombreS.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombreS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombreS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreS = this._TBNombreS;
		location = new System.Drawing.Point(103, 74);
		tBNombreS.Location = location;
		this._TBNombreS.MaxLength = 50;
		this._TBNombreS.Name = "TBNombreS";
		System.Windows.Forms.TextBox tBNombreS2 = this._TBNombreS;
		size = new System.Drawing.Size(251, 23);
		tBNombreS2.Size = size;
		this._TBNombreS.TabIndex = 50;
		this._TBCedulaS.BackColor = System.Drawing.SystemColors.Control;
		this._TBCedulaS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCedulaS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedulaS = this._TBCedulaS;
		location = new System.Drawing.Point(103, 45);
		tBCedulaS.Location = location;
		this._TBCedulaS.MaxLength = 50;
		this._TBCedulaS.Name = "TBCedulaS";
		System.Windows.Forms.TextBox tBCedulaS2 = this._TBCedulaS;
		size = new System.Drawing.Size(107, 23);
		tBCedulaS2.Size = size;
		this._TBCedulaS.TabIndex = 49;
		this.RBPacNom.AutoSize = true;
		System.Windows.Forms.RadioButton rBPacNom = this.RBPacNom;
		location = new System.Drawing.Point(31, 76);
		rBPacNom.Location = location;
		this.RBPacNom.Name = "RBPacNom";
		System.Windows.Forms.RadioButton rBPacNom2 = this.RBPacNom;
		size = new System.Drawing.Size(70, 17);
		rBPacNom2.Size = size;
		this.RBPacNom.TabIndex = 2;
		this.RBPacNom.Text = "Nombre";
		this.RBPacNom.UseVisualStyleBackColor = true;
		this.RBPacCed.AutoSize = true;
		System.Windows.Forms.RadioButton rBPacCed = this.RBPacCed;
		location = new System.Drawing.Point(31, 47);
		rBPacCed.Location = location;
		this.RBPacCed.Name = "RBPacCed";
		System.Windows.Forms.RadioButton rBPacCed2 = this.RBPacCed;
		size = new System.Drawing.Size(65, 17);
		rBPacCed2.Size = size;
		this.RBPacCed.TabIndex = 1;
		this.RBPacCed.Text = "Cédula";
		this.RBPacCed.UseVisualStyleBackColor = true;
		this._BAplicar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(309, 15);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(76, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 119;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.RBPacTod.AutoSize = true;
		this.RBPacTod.Checked = true;
		System.Windows.Forms.RadioButton rBPacTod = this.RBPacTod;
		location = new System.Drawing.Point(31, 19);
		rBPacTod.Location = location;
		this.RBPacTod.Name = "RBPacTod";
		System.Windows.Forms.RadioButton rBPacTod2 = this.RBPacTod;
		size = new System.Drawing.Size(58, 17);
		rBPacTod2.Size = size;
		this.RBPacTod.TabIndex = 0;
		this.RBPacTod.TabStop = true;
		this.RBPacTod.Text = "Todos";
		this.RBPacTod.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BFusionar);
		this.GroupBox1.Controls.Add(this._Button2);
		this.GroupBox1.Controls.Add(this.CBTipo);
		this.GroupBox1.Controls.Add(this._BRuta);
		this.GroupBox1.Controls.Add(this._BImportar);
		this.GroupBox1.Controls.Add(this._BCancelar);
		this.GroupBox1.Controls.Add(this._BAceptar);
		this.GroupBox1.Controls.Add(this._BEliminar);
		this.GroupBox1.Controls.Add(this._BModificar);
		this.GroupBox1.Controls.Add(this._BCrear);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.LRegistros);
		this.GroupBox1.Controls.Add(this._DGVSeleccion);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(128, 373);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(835, 302);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 89;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Pacientes";
		System.Windows.Forms.Button bFusionar = this._BFusionar;
		location = new System.Drawing.Point(357, 269);
		bFusionar.Location = location;
		this._BFusionar.Name = "BFusionar";
		System.Windows.Forms.Button bFusionar2 = this._BFusionar;
		size = new System.Drawing.Size(80, 24);
		bFusionar2.Size = size;
		this._BFusionar.TabIndex = 132;
		this._BFusionar.Text = "Fusionar";
		this._BFusionar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this._Button2;
		location = new System.Drawing.Point(52, 17);
		button.Location = location;
		this._Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this._Button2;
		size = new System.Drawing.Size(19, 17);
		button2.Size = size;
		this._Button2.TabIndex = 131;
		this._Button2.Text = ".";
		this._Button2.UseVisualStyleBackColor = true;
		this.CBTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTipo.FormattingEnabled = true;
		this.CBTipo.Items.AddRange(new object[4] { "1", "2", "3", "4" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo;
		location = new System.Drawing.Point(475, 270);
		cBTipo.Location = location;
		this.CBTipo.Name = "CBTipo";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo;
		size = new System.Drawing.Size(40, 22);
		cBTipo2.Size = size;
		this.CBTipo.TabIndex = 130;
		this.CBTipo.Visible = false;
		this._BRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRuta = this._BRuta;
		location = new System.Drawing.Point(602, 269);
		bRuta.Location = location;
		this._BRuta.Name = "BRuta";
		System.Windows.Forms.Button bRuta2 = this._BRuta;
		size = new System.Drawing.Size(28, 25);
		bRuta2.Size = size;
		this._BRuta.TabIndex = 129;
		this._BRuta.Text = "...";
		this._BRuta.UseVisualStyleBackColor = true;
		this._BRuta.Visible = false;
		System.Windows.Forms.Button bImportar = this._BImportar;
		location = new System.Drawing.Point(519, 269);
		bImportar.Location = location;
		this._BImportar.Name = "BImportar";
		System.Windows.Forms.Button bImportar2 = this._BImportar;
		size = new System.Drawing.Size(80, 24);
		bImportar2.Size = size;
		this._BImportar.TabIndex = 128;
		this._BImportar.Text = "Importar";
		this._BImportar.UseVisualStyleBackColor = true;
		this._BImportar.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(719, 269);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(80, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 126;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(633, 269);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(80, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 125;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(209, 269);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(80, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 127;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(123, 269);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(80, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 124;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(35, 269);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(80, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 123;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		this.Label2.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(687, 11);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(53, 15);
		label2.Size = size;
		this.Label2.TabIndex = 122;
		this.Label2.Text = "Registros";
		this.Label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.LRegistros.BackColor = System.Drawing.Color.Transparent;
		this.LRegistros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lRegistros = this.LRegistros;
		location = new System.Drawing.Point(747, 14);
		lRegistros.Location = location;
		this.LRegistros.Name = "LRegistros";
		System.Windows.Forms.Label lRegistros2 = this.LRegistros;
		size = new System.Drawing.Size(52, 23);
		lRegistros2.Size = size;
		this.LRegistros.TabIndex = 121;
		this.LRegistros.Text = "0";
		this.LRegistros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._DGVSeleccion.AllowUserToAddRows = false;
		this._DGVSeleccion.AllowUserToDeleteRows = false;
		this._DGVSeleccion.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccion = this._DGVSeleccion;
		location = new System.Drawing.Point(26, 42);
		dGVSeleccion.Location = location;
		this._DGVSeleccion.Name = "DGVSeleccion";
		this._DGVSeleccion.RowHeadersWidth = 24;
		this._DGVSeleccion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVSeleccion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccion2 = this._DGVSeleccion;
		size = new System.Drawing.Size(786, 222);
		dGVSeleccion2.Size = size;
		this._DGVSeleccion.TabIndex = 120;
		System.Windows.Forms.Button bUnificar = this._BUnificar;
		location = new System.Drawing.Point(39, 642);
		bUnificar.Location = location;
		this._BUnificar.Name = "BUnificar";
		System.Windows.Forms.Button bUnificar2 = this._BUnificar;
		size = new System.Drawing.Size(80, 24);
		bUnificar2.Size = size;
		this._BUnificar.TabIndex = 128;
		this._BUnificar.Text = "Unificar";
		this._BUnificar.UseVisualStyleBackColor = true;
		this.TBSexo.BackColor = System.Drawing.SystemColors.Control;
		this.TBSexo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSexo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSexo = this.TBSexo;
		location = new System.Drawing.Point(135, 70);
		tBSexo.Location = location;
		this.TBSexo.MaxLength = 50;
		this.TBSexo.Name = "TBSexo";
		this.TBSexo.ReadOnly = true;
		System.Windows.Forms.TextBox tBSexo2 = this.TBSexo;
		size = new System.Drawing.Size(100, 23);
		tBSexo2.Size = size;
		this.TBSexo.TabIndex = 122;
		this.LE15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE = this.LE15;
		location = new System.Drawing.Point(103, 274);
		lE.Location = location;
		this.LE15.Name = "LE15";
		System.Windows.Forms.Label lE2 = this.LE15;
		size = new System.Drawing.Size(32, 23);
		lE2.Size = size;
		this.LE15.TabIndex = 162;
		this.LE15.Text = "E15";
		this.LE15.Visible = false;
		this.LE14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE3 = this.LE14;
		location = new System.Drawing.Point(103, 249);
		lE3.Location = location;
		this.LE14.Name = "LE14";
		System.Windows.Forms.Label lE4 = this.LE14;
		size = new System.Drawing.Size(32, 23);
		lE4.Size = size;
		this.LE14.TabIndex = 161;
		this.LE14.Text = "E14";
		this.LE14.Visible = false;
		this.LE13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE5 = this.LE13;
		location = new System.Drawing.Point(103, 224);
		lE5.Location = location;
		this.LE13.Name = "LE13";
		System.Windows.Forms.Label lE6 = this.LE13;
		size = new System.Drawing.Size(32, 23);
		lE6.Size = size;
		this.LE13.TabIndex = 160;
		this.LE13.Text = "E13";
		this.LE13.Visible = false;
		this.LE12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE7 = this.LE12;
		location = new System.Drawing.Point(103, 199);
		lE7.Location = location;
		this.LE12.Name = "LE12";
		System.Windows.Forms.Label lE8 = this.LE12;
		size = new System.Drawing.Size(32, 23);
		lE8.Size = size;
		this.LE12.TabIndex = 159;
		this.LE12.Text = "E12";
		this.LE12.Visible = false;
		this.LE11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE9 = this.LE11;
		location = new System.Drawing.Point(103, 174);
		lE9.Location = location;
		this.LE11.Name = "LE11";
		System.Windows.Forms.Label lE10 = this.LE11;
		size = new System.Drawing.Size(32, 23);
		lE10.Size = size;
		this.LE11.TabIndex = 158;
		this.LE11.Text = "E11";
		this.LE11.Visible = false;
		this._BRut.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRut = this._BRut;
		location = new System.Drawing.Point(260, 43);
		bRut.Location = location;
		this._BRut.Name = "BRut";
		System.Windows.Forms.Button bRut2 = this._BRut;
		size = new System.Drawing.Size(18, 25);
		bRut2.Size = size;
		this._BRut.TabIndex = 157;
		this._BRut.Text = "?";
		this._BRut.UseVisualStyleBackColor = true;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(284, 44);
		tBId.Location = location;
		this.TBId.MaxLength = 50;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(110, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 156;
		this.TBId.Visible = false;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(134, 44);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(121, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 155;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(73, 48);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label4.Size = size;
		this.Label1.TabIndex = 154;
		this.Label1.Text = "Cédula";
		this.CBSexo.BackColor = System.Drawing.SystemColors.Window;
		this.CBSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSexo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBSexo.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBSexo.FormattingEnabled = true;
		this.CBSexo.Items.AddRange(new object[3] { "", "Masculino", "Femenino" });
		System.Windows.Forms.ComboBox cBSexo = this.CBSexo;
		location = new System.Drawing.Point(134, 70);
		cBSexo.Location = location;
		this.CBSexo.Name = "CBSexo";
		System.Windows.Forms.ComboBox cBSexo2 = this.CBSexo;
		size = new System.Drawing.Size(121, 22);
		cBSexo2.Size = size;
		this.CBSexo.TabIndex = 142;
		this.CBSexo.Visible = false;
		this._BEdad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEdad = this._BEdad;
		location = new System.Drawing.Point(282, 121);
		bEdad.Location = location;
		this._BEdad.Name = "BEdad";
		System.Windows.Forms.Button bEdad2 = this._BEdad;
		size = new System.Drawing.Size(17, 25);
		bEdad2.Size = size;
		this._BEdad.TabIndex = 134;
		this._BEdad.Text = "!";
		this._BEdad.UseVisualStyleBackColor = true;
		this.TBEle15.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle = this.TBEle15;
		location = new System.Drawing.Point(135, 274);
		tBEle.Location = location;
		this.TBEle15.MaxLength = 50;
		this.TBEle15.Name = "TBEle15";
		this.TBEle15.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle2 = this.TBEle15;
		size = new System.Drawing.Size(204, 23);
		tBEle2.Size = size;
		this.TBEle15.TabIndex = 98;
		this.TBEle14.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle3 = this.TBEle14;
		location = new System.Drawing.Point(135, 249);
		tBEle3.Location = location;
		this.TBEle14.MaxLength = 50;
		this.TBEle14.Name = "TBEle14";
		this.TBEle14.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle4 = this.TBEle14;
		size = new System.Drawing.Size(204, 23);
		tBEle4.Size = size;
		this.TBEle14.TabIndex = 97;
		this.TBEle13.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle5 = this.TBEle13;
		location = new System.Drawing.Point(135, 224);
		tBEle5.Location = location;
		this.TBEle13.MaxLength = 50;
		this.TBEle13.Name = "TBEle13";
		this.TBEle13.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle6 = this.TBEle13;
		size = new System.Drawing.Size(204, 23);
		tBEle6.Size = size;
		this.TBEle13.TabIndex = 96;
		this.TBEle12.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle12.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle7 = this.TBEle12;
		location = new System.Drawing.Point(135, 199);
		tBEle7.Location = location;
		this.TBEle12.MaxLength = 50;
		this.TBEle12.Name = "TBEle12";
		this.TBEle12.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle8 = this.TBEle12;
		size = new System.Drawing.Size(204, 23);
		tBEle8.Size = size;
		this.TBEle12.TabIndex = 95;
		this.TBEle11.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle11.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle9 = this.TBEle11;
		location = new System.Drawing.Point(135, 174);
		tBEle9.Location = location;
		this.TBEle11.MaxLength = 50;
		this.TBEle11.Name = "TBEle11";
		this.TBEle11.ReadOnly = true;
		System.Windows.Forms.TextBox tBEle10 = this.TBEle11;
		size = new System.Drawing.Size(204, 23);
		tBEle10.Size = size;
		this.TBEle11.TabIndex = 94;
		this.LEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle = this.LEle15;
		location = new System.Drawing.Point(17, 274);
		lEle.Location = location;
		this.LEle15.Name = "LEle15";
		System.Windows.Forms.Label lEle2 = this.LEle15;
		size = new System.Drawing.Size(118, 23);
		lEle2.Size = size;
		this.LEle15.TabIndex = 93;
		this.LEle15.Text = "Elemento15";
		this.LEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle3 = this.LEle14;
		location = new System.Drawing.Point(17, 249);
		lEle3.Location = location;
		this.LEle14.Name = "LEle14";
		System.Windows.Forms.Label lEle4 = this.LEle14;
		size = new System.Drawing.Size(118, 23);
		lEle4.Size = size;
		this.LEle14.TabIndex = 92;
		this.LEle14.Text = "Elemento14";
		this.LEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle5 = this.LEle13;
		location = new System.Drawing.Point(17, 224);
		lEle5.Location = location;
		this.LEle13.Name = "LEle13";
		System.Windows.Forms.Label lEle6 = this.LEle13;
		size = new System.Drawing.Size(118, 23);
		lEle6.Size = size;
		this.LEle13.TabIndex = 91;
		this.LEle13.Text = "Elemento13";
		this.LEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle7 = this.LEle12;
		location = new System.Drawing.Point(17, 199);
		lEle7.Location = location;
		this.LEle12.Name = "LEle12";
		System.Windows.Forms.Label lEle8 = this.LEle12;
		size = new System.Drawing.Size(118, 23);
		lEle8.Size = size;
		this.LEle12.TabIndex = 90;
		this.LEle12.Text = "Elemento12";
		this.LEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle9 = this.LEle11;
		location = new System.Drawing.Point(17, 174);
		lEle9.Location = location;
		this.LEle11.Name = "LEle11";
		System.Windows.Forms.Label lEle10 = this.LEle11;
		size = new System.Drawing.Size(118, 23);
		lEle10.Size = size;
		this.LEle11.TabIndex = 89;
		this.LEle11.Text = "Elemento11";
		this.TBEdad.BackColor = System.Drawing.SystemColors.Control;
		this.TBEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEdad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEdad = this.TBEdad;
		location = new System.Drawing.Point(134, 122);
		tBEdad.Location = location;
		this.TBEdad.MaxLength = 50;
		this.TBEdad.Name = "TBEdad";
		this.TBEdad.ReadOnly = true;
		System.Windows.Forms.TextBox tBEdad2 = this.TBEdad;
		size = new System.Drawing.Size(144, 23);
		tBEdad2.Size = size;
		this.TBEdad.TabIndex = 88;
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label42;
		location = new System.Drawing.Point(86, 127);
		label5.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label6 = this.Label42;
		size = new System.Drawing.Size(35, 13);
		label6.Size = size;
		this.Label42.TabIndex = 87;
		this.Label42.Text = "Edad";
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label43;
		location = new System.Drawing.Point(14, 101);
		label7.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label8 = this.Label43;
		size = new System.Drawing.Size(107, 13);
		label8.Size = size;
		this.Label43.TabIndex = 84;
		this.Label43.Text = "Fecha Nacimiento";
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label44;
		location = new System.Drawing.Point(84, 74);
		label9.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label10 = this.Label44;
		size = new System.Drawing.Size(36, 13);
		label10.Size = size;
		this.Label44.TabIndex = 83;
		this.Label44.Text = "Sexo";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(134, 17);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(260, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 82;
		this.Label45.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label45;
		location = new System.Drawing.Point(68, 21);
		label11.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label12 = this.Label45;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label45.TabIndex = 81;
		this.Label45.Text = "Nombre";
		this.TBFNac.BackColor = System.Drawing.SystemColors.Control;
		this.TBFNac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFNac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFNac = this.TBFNac;
		location = new System.Drawing.Point(134, 96);
		tBFNac.Location = location;
		this.TBFNac.MaxLength = 50;
		this.TBFNac.Name = "TBFNac";
		this.TBFNac.ReadOnly = true;
		System.Windows.Forms.TextBox tBFNac2 = this.TBFNac;
		size = new System.Drawing.Size(100, 23);
		tBFNac2.Size = size;
		this.TBFNac.TabIndex = 86;
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.TBGE);
		this.GroupBox2.Controls.Add(this.LE15);
		this.GroupBox2.Controls.Add(this.LE14);
		this.GroupBox2.Controls.Add(this.TBNombre);
		this.GroupBox2.Controls.Add(this.LE13);
		this.GroupBox2.Controls.Add(this.TBFNac);
		this.GroupBox2.Controls.Add(this.TBEle15);
		this.GroupBox2.Controls.Add(this.Label45);
		this.GroupBox2.Controls.Add(this.TBEle14);
		this.GroupBox2.Controls.Add(this.Label44);
		this.GroupBox2.Controls.Add(this.TBEle13);
		this.GroupBox2.Controls.Add(this.LEle15);
		this.GroupBox2.Controls.Add(this.LE12);
		this.GroupBox2.Controls.Add(this.LEle14);
		this.GroupBox2.Controls.Add(this.Label43);
		this.GroupBox2.Controls.Add(this.LEle13);
		this.GroupBox2.Controls.Add(this.LE11);
		this.GroupBox2.Controls.Add(this.Label42);
		this.GroupBox2.Controls.Add(this._BRut);
		this.GroupBox2.Controls.Add(this.TBEdad);
		this.GroupBox2.Controls.Add(this.TBId);
		this.GroupBox2.Controls.Add(this.LEle11);
		this.GroupBox2.Controls.Add(this.TBCedula);
		this.GroupBox2.Controls.Add(this.LEle12);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.TBEle11);
		this.GroupBox2.Controls.Add(this.TBEle12);
		this.GroupBox2.Controls.Add(this._BEdad);
		this.GroupBox2.Controls.Add(this.TBSexo);
		this.GroupBox2.Controls.Add(this.CBSexo);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(556, 64);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(407, 307);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 121;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Contenido";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(64, 153);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(57, 13);
		label14.Size = size;
		this.Label6.TabIndex = 228;
		this.Label6.Text = "G. Etario";
		this.TBGE.BackColor = System.Drawing.SystemColors.Control;
		this.TBGE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGE = this.TBGE;
		location = new System.Drawing.Point(134, 148);
		tBGE.Location = location;
		this.TBGE.MaxLength = 50;
		this.TBGE.Name = "TBGE";
		this.TBGE.ReadOnly = true;
		System.Windows.Forms.TextBox tBGE2 = this.TBGE;
		size = new System.Drawing.Size(94, 23);
		tBGE2.Size = size;
		this.TBGE.TabIndex = 227;
		this.Label18.AutoSize = true;
		this.Label18.BackColor = System.Drawing.Color.Transparent;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label18;
		location = new System.Drawing.Point(53, 33);
		label15.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label16 = this.Label18;
		size = new System.Drawing.Size(103, 13);
		label16.Size = size;
		this.Label18.TabIndex = 123;
		this.Label18.Text = "Grupos Etarios";
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.CBRango);
		this.Panel1.Controls.Add(this.TBHasta);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.Label22);
		this.Panel1.Controls.Add(this.TBDesde);
		this.Panel1.Controls.Add(this.Label5);
		this.Panel1.Controls.Add(this.TBNombreG);
		this.Panel1.Controls.Add(this.Label7);
		this.Panel1.Controls.Add(this.TBCodigoG);
		this.Panel1.Controls.Add(this._BModificarG);
		this.Panel1.Controls.Add(this._DGVGrupos);
		this.Panel1.Controls.Add(this._BCrearG);
		this.Panel1.Controls.Add(this._BListarG);
		this.Panel1.Controls.Add(this._BEliminarG);
		this.Panel1.Controls.Add(this._BCancelarG);
		this.Panel1.Controls.Add(this._BAceptarG);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(39, 40);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(391, 200);
		panel2.Size = size;
		this.Panel1.TabIndex = 122;
		this.TBHasta.BackColor = System.Drawing.SystemColors.Control;
		this.TBHasta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHasta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHasta = this.TBHasta;
		location = new System.Drawing.Point(205, 41);
		tBHasta.Location = location;
		this.TBHasta.MaxLength = 50;
		this.TBHasta.Name = "TBHasta";
		this.TBHasta.ReadOnly = true;
		System.Windows.Forms.TextBox tBHasta2 = this.TBHasta;
		size = new System.Drawing.Size(45, 23);
		tBHasta2.Size = size;
		this.TBHasta.TabIndex = 77;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(185, 45);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(14, 13);
		label18.Size = size;
		this.Label3.TabIndex = 76;
		this.Label3.Text = "a";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label22;
		location = new System.Drawing.Point(81, 45);
		label19.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label20 = this.Label22;
		size = new System.Drawing.Size(43, 13);
		label20.Size = size;
		this.Label22.TabIndex = 75;
		this.Label22.Text = "Rango";
		this.TBDesde.BackColor = System.Drawing.SystemColors.Control;
		this.TBDesde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDesde.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDesde = this.TBDesde;
		location = new System.Drawing.Point(134, 41);
		tBDesde.Location = location;
		this.TBDesde.MaxLength = 50;
		this.TBDesde.Name = "TBDesde";
		this.TBDesde.ReadOnly = true;
		System.Windows.Forms.TextBox tBDesde2 = this.TBDesde;
		size = new System.Drawing.Size(45, 23);
		tBDesde2.Size = size;
		this.TBDesde.TabIndex = 74;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label5;
		location = new System.Drawing.Point(146, 17);
		label21.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label22 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label22.Size = size;
		this.Label5.TabIndex = 67;
		this.Label5.Text = "Nombre";
		this.TBNombreG.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreG = this.TBNombreG;
		location = new System.Drawing.Point(205, 13);
		tBNombreG.Location = location;
		this.TBNombreG.MaxLength = 50;
		this.TBNombreG.Name = "TBNombreG";
		this.TBNombreG.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreG2 = this.TBNombreG;
		size = new System.Drawing.Size(159, 23);
		tBNombreG2.Size = size;
		this.TBNombreG.TabIndex = 66;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(25, 17);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label24.Size = size;
		this.Label7.TabIndex = 65;
		this.Label7.Text = "Código";
		this.TBCodigoG.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoG = this.TBCodigoG;
		location = new System.Drawing.Point(78, 13);
		tBCodigoG.Location = location;
		this.TBCodigoG.MaxLength = 5;
		this.TBCodigoG.Name = "TBCodigoG";
		this.TBCodigoG.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoG2 = this.TBCodigoG;
		size = new System.Drawing.Size(57, 23);
		tBCodigoG2.Size = size;
		this.TBCodigoG.TabIndex = 64;
		System.Windows.Forms.Button bModificarG = this._BModificarG;
		location = new System.Drawing.Point(92, 168);
		bModificarG.Location = location;
		this._BModificarG.Name = "BModificarG";
		System.Windows.Forms.Button bModificarG2 = this._BModificarG;
		size = new System.Drawing.Size(67, 24);
		bModificarG2.Size = size;
		this._BModificarG.TabIndex = 61;
		this._BModificarG.Text = "Modificar";
		this._BModificarG.UseVisualStyleBackColor = true;
		this._DGVGrupos.AllowUserToAddRows = false;
		this._DGVGrupos.AllowUserToDeleteRows = false;
		this._DGVGrupos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVGrupos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVGrupos = this._DGVGrupos;
		location = new System.Drawing.Point(28, 72);
		dGVGrupos.Location = location;
		this._DGVGrupos.Name = "DGVGrupos";
		this._DGVGrupos.ReadOnly = true;
		this._DGVGrupos.RowHeadersWidth = 24;
		this._DGVGrupos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVGrupos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVGrupos2 = this._DGVGrupos;
		size = new System.Drawing.Size(335, 90);
		dGVGrupos2.Size = size;
		this._DGVGrupos.TabIndex = 59;
		System.Windows.Forms.Button bCrearG = this._BCrearG;
		location = new System.Drawing.Point(21, 168);
		bCrearG.Location = location;
		this._BCrearG.Name = "BCrearG";
		System.Windows.Forms.Button bCrearG2 = this._BCrearG;
		size = new System.Drawing.Size(67, 24);
		bCrearG2.Size = size;
		this._BCrearG.TabIndex = 58;
		this._BCrearG.Text = "Crear";
		this._BCrearG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bListarG = this._BListarG;
		location = new System.Drawing.Point(306, 168);
		bListarG.Location = location;
		this._BListarG.Name = "BListarG";
		System.Windows.Forms.Button bListarG2 = this._BListarG;
		size = new System.Drawing.Size(67, 24);
		bListarG2.Size = size;
		this._BListarG.TabIndex = 63;
		this._BListarG.Text = "Listar";
		this._BListarG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarG = this._BEliminarG;
		location = new System.Drawing.Point(163, 168);
		bEliminarG.Location = location;
		this._BEliminarG.Name = "BEliminarG";
		System.Windows.Forms.Button bEliminarG2 = this._BEliminarG;
		size = new System.Drawing.Size(67, 24);
		bEliminarG2.Size = size;
		this._BEliminarG.TabIndex = 62;
		this._BEliminarG.Text = "Eliminar";
		this._BEliminarG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarG = this._BCancelarG;
		location = new System.Drawing.Point(266, 168);
		bCancelarG.Location = location;
		this._BCancelarG.Name = "BCancelarG";
		System.Windows.Forms.Button bCancelarG2 = this._BCancelarG;
		size = new System.Drawing.Size(67, 24);
		bCancelarG2.Size = size;
		this._BCancelarG.TabIndex = 57;
		this._BCancelarG.Text = "Cancelar";
		this._BCancelarG.UseVisualStyleBackColor = true;
		this._BCancelarG.Visible = false;
		System.Windows.Forms.Button bAceptarG = this._BAceptarG;
		location = new System.Drawing.Point(193, 168);
		bAceptarG.Location = location;
		this._BAceptarG.Name = "BAceptarG";
		System.Windows.Forms.Button bAceptarG2 = this._BAceptarG;
		size = new System.Drawing.Size(67, 24);
		bAceptarG2.Size = size;
		this._BAceptarG.TabIndex = 56;
		this._BAceptarG.Text = "Aceptar";
		this._BAceptarG.UseVisualStyleBackColor = true;
		this._BAceptarG.Visible = false;
		System.Windows.Forms.Button bCalcular = this._BCalcular;
		location = new System.Drawing.Point(446, 209);
		bCalcular.Location = location;
		this._BCalcular.Name = "BCalcular";
		System.Windows.Forms.Button bCalcular2 = this._BCalcular;
		size = new System.Drawing.Size(77, 24);
		bCalcular2.Size = size;
		this._BCalcular.TabIndex = 79;
		this._BCalcular.Text = "ReAsignar";
		this._BCalcular.UseVisualStyleBackColor = true;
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
		this.CBRango.BackColor = System.Drawing.SystemColors.Window;
		this.CBRango.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBRango.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBRango.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBRango.FormattingEnabled = true;
		this.CBRango.Items.AddRange(new object[5] { "", "días", "semanas", "meses", "años" });
		System.Windows.Forms.ComboBox cBRango = this.CBRango;
		location = new System.Drawing.Point(266, 42);
		cBRango.Location = location;
		this.CBRango.Name = "CBRango";
		System.Windows.Forms.ComboBox cBRango2 = this.CBRango;
		size = new System.Drawing.Size(98, 22);
		cBRango2.Size = size;
		this.CBRango.TabIndex = 143;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BCalcular);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this._BUnificar);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GBSeleccion);
		this.Controls.Add(this.MSPrincipal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu67_Pacientes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Pacientes]";
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVGrupos).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Pacientes_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Pacientes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Pacientes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		FijarColumnas();
		LeerParametrizacion();
		LeerGrupos();
		LeerElementos();
		if (admin)
		{
			CBTipo.Visible = true;
			BImportar.Visible = true;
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

	private void DefinPac_Activated(object sender, EventArgs e)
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
			TSMIPacientes.Enabled = false;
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

	private void BAplicar_Click(object sender, EventArgs e)
	{
		LeerSeleccion();
		LimpiarTextos();
	}

	private void BEdad_Click(object sender, EventArgs e)
	{
		TBEdad.Text = Class4.EdadActual(TBFNac.Text);
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones();
		nuevo = true;
		proceso = true;
		LimpiarTextos();
		HabilitarTextos();
		TBNombre.Focus();
	}

	private void BCrearG_Click(object sender, EventArgs e)
	{
		procesoG = true;
		DesHabilitarBotonesG();
		nuevoG = true;
		LimpiarTextosGrupos();
		HabilitarTextosG();
		TBCodigoG.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (DGVSeleccion.CurrentRow.Index >= 0)
		{
			DesHabilitarBotones();
			nuevo = false;
			proceso = true;
			HabilitarTextos();
			LeerContenidoPaciente();
			TBNombre.Focus();
		}
	}

	private void BModificarG_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesG();
		nuevoG = false;
		procesoG = true;
		HabilitarTextosG();
		LeerContenidoG();
		TBNombreG.Focus();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("Falta designación de Nombre", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombre.Focus();
				return;
			}
			if (Operators.CompareString(TBCedula.Text, "", TextCompare: false) != 0)
			{
				if (digitover)
				{
					TBCedula.Text = Class4.RutconFormato(TBCedula.Text);
				}
				if (nuevo & ExisteCedula(TBCedula.Text))
				{
					MessageBox.Show("esta Cédula ya está asignada", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCedula.Focus();
					return;
				}
			}
			if (Operators.CompareString(TBFNac.Text, "", TextCompare: false) != 0)
			{
				if (!Information.IsDate(TBFNac.Text) & (Operators.CompareString(TBFNac.Text, "  .  .", TextCompare: false) != 0))
				{
					MessageBox.Show("Fecha de Nacimiento no válida", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					TBFNac.Focus();
					return;
				}
				if (Information.IsDate(TBFNac.Text))
				{
					DateTime dateTime = Conversions.ToDate(TBFNac.Text);
					if ((dateTime.Year > DateAndTime.Now.Year) | ((dateTime.Year == DateAndTime.Now.Year) & (dateTime.Month > DateAndTime.Now.Month)) | ((dateTime.Year == DateAndTime.Now.Year) & (dateTime.Month == DateAndTime.Now.Month) & (dateTime.Day > DateAndTime.Now.Day)))
					{
						MessageBox.Show("la fecha de nacimiento no puede ser posterior a la fecha actual!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						TBFNac.Focus();
						return;
					}
				}
			}
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			if (nuevo)
			{
				string text6 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
				TBId.Text = SgteId().ToString();
				sel = "INSERT INTO pacientesL (id, nombre, cedula, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
				sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(TBId.Text)) + ", '" + TBNombre.Text + "', '" + TBCedula.Text + "', '" + CBSexo.Text + "', '" + TBFNac.Text + "', '" + TBEdad.Text + "', ";
				if (Operators.CompareString(LE11.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle15.Text;
				}
				sel = sel + "'" + text + "', ";
				if (Operators.CompareString(LE11.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle15.Text;
				}
				sel = sel + "'" + text2 + "', ";
				if (Operators.CompareString(LE11.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle15.Text;
				}
				sel = sel + "'" + text3 + "', ";
				if (Operators.CompareString(LE11.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle15.Text;
				}
				sel = sel + "'" + text4 + "', ";
				if (Operators.CompareString(LE11.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle15.Text;
				}
				sel = sel + "'" + text5 + "', '" + text6 + "')";
			}
			else
			{
				sel = "UPDATE pacientesL SET nombre= '" + TBNombre.Text + "', cedula= '" + TBCedula.Text + "', sexo= '" + CBSexo.Text + "', edad= '" + TBEdad.Text + "', fnacimiento= '" + TBFNac.Text + "', ";
				if (Operators.CompareString(LE11.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "11", TextCompare: false) == 0)
				{
					text = TBEle15.Text;
				}
				sel = sel + "elemento11= '" + text + "', ";
				if (Operators.CompareString(LE11.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "12", TextCompare: false) == 0)
				{
					text2 = TBEle15.Text;
				}
				sel = sel + "elemento12= '" + text2 + "', ";
				if (Operators.CompareString(LE11.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "13", TextCompare: false) == 0)
				{
					text3 = TBEle15.Text;
				}
				sel = sel + "elemento13= '" + text3 + "', ";
				if (Operators.CompareString(LE11.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "14", TextCompare: false) == 0)
				{
					text4 = TBEle15.Text;
				}
				sel = sel + "elemento14= '" + text4 + "', ";
				if (Operators.CompareString(LE11.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle11.Text;
				}
				if (Operators.CompareString(LE12.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle12.Text;
				}
				if (Operators.CompareString(LE13.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle13.Text;
				}
				if (Operators.CompareString(LE14.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle14.Text;
				}
				if (Operators.CompareString(LE15.Text, "15", TextCompare: false) == 0)
				{
					text5 = TBEle15.Text;
				}
				sel = sel + "elemento15= '" + text5 + "' WHERE id= " + Conversions.ToString(Conversions.ToInteger(TBId.Text));
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			DesHabilitarTextos();
			HabilitarBotones();
			LeerSeleccion();
			proceso = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Paciente", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptarG_Click(object sender, EventArgs e)
	{
		if (nuevoG & (Operators.CompareString(TBCodigoG.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigoG.Focus();
			return;
		}
		if (Operators.CompareString(TBNombreG.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreG.Focus();
			return;
		}
		if (nuevoG & ExisteElemento(45, TBCodigoG.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigoG.Focus();
			return;
		}
		if (!Versioned.IsNumeric(TBDesde.Text))
		{
			TBDesde.Text = "0";
		}
		if (!Versioned.IsNumeric(TBHasta.Text))
		{
			TBHasta.Text = "0";
		}
		if (Operators.CompareString(CBRango.Text, "", TextCompare: false) == 0)
		{
			CBRango.Text = "años";
		}
		string cmdText = ((!nuevoG) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreG.Text + "', compacto= '" + CBRango.Text + "', inicial= " + Conversions.ToString(Conversions.ToInteger(TBDesde.Text)) + ", cupo= " + Conversions.ToString(Conversions.ToInteger(TBHasta.Text)) + " WHERE numero= 45 AND codigo= '" + TBCodigoG.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, compacto, inicial, cupo) VALUES (45, '" + TBCodigoG.Text + "', '" + TBNombreG.Text + "', '" + CBRango.Text + "', " + Conversions.ToString(Conversions.ToInteger(TBDesde.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(TBHasta.Text)) + ")"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LeerGrupos();
		HabilitarBotonesG();
		DesHabilitarTextosG();
		procesoG = false;
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		HabilitarBotones();
		DesHabilitarTextos();
		LeerContenidoPaciente();
		proceso = false;
	}

	private void BCancelarG_Click(object sender, EventArgs e)
	{
		HabilitarBotonesG();
		DesHabilitarTextosG();
		procesoG = false;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		try
		{
			if (DGVSeleccion.CurrentRow.Index >= 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar Paciente ", DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject("DELETE FROM pacientesL WHERE id= ", DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[0].Value));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LeerSeleccion();
				LimpiarTextos();
				proceso = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Eliminar Paciente", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminar_MouseDown(object sender, MouseEventArgs e)
	{
		if (admin && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de Pacientes?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de Pacientes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			proceso = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM pacientesL", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM correlativosL WHERE tipo= 'P'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerSeleccion();
			LimpiarTextos();
			proceso = false;
		}
	}

	private void BEliminarG_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			procesoG = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 45 AND codigo= '", DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerGrupos();
			procesoG = false;
		}
	}

	private void BEliminarG_MouseDown(object sender, MouseEventArgs e)
	{
		if (admin && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de Grupos Etarios?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de Grupos Etarios?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			procesoG = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 45", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerGrupos();
			procesoG = false;
		}
	}

	private void BListarG_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Opción en preparación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BUnificar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("fusionar pacientes con el mismo rut?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		BUnificar.Enabled = false;
		int num = 0;
		proceso = true;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula, Count(cedula) AS cantidad FROM pacientesL GROUP BY cedula", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int[] array = default;
					while (oleDbDataReader.Read())
					{
						if (!((Conversions.ToInteger(oleDbDataReader["cantidad"]) > 1) & (Operators.CompareString(oleDbDataReader["cedula"].ToString(), "", TextCompare: false) != 0)))
						{
							continue;
						}
						num += 10;
						if (num == 110)
						{
							num = 10;
						}
						TSPB.Value = num;
						int num2 = 0;
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM pacientesL WHERE cedula= '" + oleDbDataReader["cedula"].ToString() + "' ORDER BY id", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									array = (int[])Utils.CopyArray(array, new int[num2 + 1]);
									array[num2] = Conversions.ToInteger(oleDbDataReader2["id"]);
									num2++;
								}
							}
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						oleDbConnection3.Open();
						int num3 = num2 - 2;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							if (!volumen)
							{
								OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(array[num4]), oleDbConnection4);
								using (oleDbConnection4)
								{
									oleDbConnection4.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
									if (oleDbDataReader3.HasRows)
									{
										while (oleDbDataReader3.Read())
										{
											string cmdText = "UPDATE ordenesL" + oleDbDataReader3["tabla"].ToString() + " SET idpaciente= " + Conversions.ToString(array[num2 - 1]) + " WHERE idpaciente= " + Conversions.ToString(array[num4]);
											OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection3);
											object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
										}
									}
								}
								string cmdText2 = "UPDATE ordenesL SET idpaciente= " + Conversions.ToString(array[num2 - 1]) + " WHERE idpaciente= " + Conversions.ToString(array[num4]);
								OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection3);
								object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
								cmdText2 = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(array[num4]);
								oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection3);
								objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
							}
							else
							{
								int year = finicio.Year;
								int year2 = DateTime.Now.Year;
								for (int i = year; i <= year2; i++)
								{
									string text = i.ToString();
									if (dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
									{
										text = "";
									}
									OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE idpaciente= " + Conversions.ToString(array[num4]), oleDbConnection5);
									using (oleDbConnection5)
									{
										oleDbConnection5.Open();
										OleDbDataReader oleDbDataReader4 = oleDbCommand6.ExecuteReader();
										if (oleDbDataReader4.HasRows)
										{
											while (oleDbDataReader4.Read())
											{
												string cmdText3 = "UPDATE ordenesL" + oleDbDataReader4["tabla"].ToString() + " SET idpaciente= " + Conversions.ToString(array[num2 - 1]) + " WHERE idpaciente= " + Conversions.ToString(array[num4]);
												OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText3, oleDbConnection3);
												object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
											}
										}
									}
									string cmdText4 = "UPDATE ordenesL" + text + " SET idpaciente= " + Conversions.ToString(array[num2 - 1]) + " WHERE idpaciente= " + Conversions.ToString(array[num4]);
									OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText4, oleDbConnection3);
									object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
									cmdText4 = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(array[num4]);
									oleDbCommand8 = new OleDbCommand(cmdText4, oleDbConnection3);
									objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
								}
							}
							num4++;
						}
						oleDbConnection3.Close();
					}
				}
			}
			LeerSeleccion();
			proceso = false;
			TSPB.Value = 0;
			BUnificar.Enabled = true;
		}
	}

	private void BCalcular_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("reasignar grupo etario a los pacientes registrados en el sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		BCalcular.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id, fnacimiento, edad FROM pacientesL", oleDbConnection);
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
					string edadactual = Conversions.ToString(Class4.DiasCumplidos(oleDbDataReader["fnacimiento"].ToString(), oleDbDataReader["edad"].ToString()));
					string cmdText = "UPDATE pacientesL SET getario= '" + GrupoDe(edadactual) + "' WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["id"]));
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				}
				oleDbConnection2.Close();
			}
		}
		BCalcular.Enabled = true;
	}

	private void BFusionar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("fusionar pacientes seleccionados?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		BFusionar.Enabled = false;
		proceso = true;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		int num = 0;
		checked
		{
			int num2 = DGVSeleccion.RowCount - 1;
			int num3 = 0;
			int[] array = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVSeleccion.Rows[num3].Cells[12].Value, true, TextCompare: false))
				{
					array = (int[])Utils.CopyArray(array, new int[num + 1]);
					array[num] = Conversions.ToInteger(DGVSeleccion.Rows[num3].Cells[0].Value);
					num++;
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[1].Value, "", TextCompare: false))))
					{
						text = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[1].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[2].Value, "", TextCompare: false))))
					{
						text2 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[2].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[3].Value, "", TextCompare: false))))
					{
						text4 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[3].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[4].Value, "", TextCompare: false))))
					{
						text5 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[4].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[5].Value, "", TextCompare: false))))
					{
						text3 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[5].Value);
					}
					if (Operators.CompareString(text11, "", TextCompare: false) == 0)
					{
						text11 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[6].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[7].Value, "", TextCompare: false))))
					{
						text6 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[7].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[8].Value, "", TextCompare: false))))
					{
						text7 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[8].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[9].Value, "", TextCompare: false))))
					{
						text8 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[9].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[10].Value, "", TextCompare: false))))
					{
						text9 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[10].Value);
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(DGVSeleccion.Rows[num3].Cells[11].Value, "", TextCompare: false))))
					{
						text10 = Conversions.ToString(DGVSeleccion.Rows[num3].Cells[11].Value);
					}
				}
				num3++;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			int num6 = num - 1;
			int num7 = 1;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				if (!volumen)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(array[num7]), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								string cmdText = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET idpaciente= " + Conversions.ToString(array[0]) + " WHERE idpaciente= " + Conversions.ToString(array[num7]);
								OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
							}
						}
					}
					string cmdText2 = "UPDATE ordenesL SET idpaciente= " + Conversions.ToString(array[0]) + " WHERE idpaciente= " + Conversions.ToString(array[num7]);
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					cmdText2 = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(array[num7]);
					oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection);
					objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				}
				else
				{
					int year = finicio.Year;
					int year2 = DateTime.Now.Year;
					for (int i = year; i <= year2; i++)
					{
						string text12 = i.ToString();
						if (dual & (Operators.CompareString(text12, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
						{
							text12 = "";
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL" + text12 + " WHERE idpaciente= " + Conversions.ToString(array[num7]), oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand4.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									string cmdText3 = "UPDATE ordenesL" + oleDbDataReader2["tabla"].ToString() + " SET idpaciente= " + Conversions.ToString(array[0]) + " WHERE idpaciente= " + Conversions.ToString(array[num7]);
									OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText3, oleDbConnection);
									object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
								}
							}
						}
						string cmdText4 = "UPDATE ordenesL" + text12 + " SET idpaciente= " + Conversions.ToString(array[0]) + " WHERE idpaciente= " + Conversions.ToString(array[num7]);
						OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
						object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
						cmdText4 = "DELETE FROM pacientesL WHERE id= " + Conversions.ToString(array[num7]);
						oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
						objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					}
				}
				num7++;
			}
			oleDbConnection.Close();
			if (num > 0)
			{
				string text13 = "UPDATE pacientesL SET nombre= '" + text + "', cedula= '" + text2 + "', sexo= '" + text3 + "', fnacimiento= '" + text4 + "', edad= '" + text5 + "', fingreso= '" + text11 + "', ";
				text13 = text13 + "elemento11= '" + text6 + "', elemento12= '" + text7 + "', elemento13= '" + text8 + "', elemento14= '" + text9 + "', elemento15= '" + text10 + "' ";
				text13 = text13 + "WHERE id= " + Conversions.ToString(array[0]);
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand7 = new OleDbCommand(text13, oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
				oleDbConnection4.Close();
			}
			LeerSeleccion();
			proceso = false;
			BFusionar.Enabled = true;
		}
	}

	private void BRut_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TBCedula.Text, "", TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Right(TBCedula.Text, 1), Class4.DigitoVerificador(TBCedula.Text), TextCompare: false) == 0)
				{
					MessageBox.Show("Rut válido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("Rut no válido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Verificar Dígito", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BImportar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(CBTipo.Text, "", TextCompare: false) == 0)
				{
					CBTipo.Text = "1";
				}
				string text = "La planilla Excel debe tener como estructura: \r1° columna: cédula\r2° columna: dígito verificador\r3° columna: nombres\r4° columna: apellido paterno\r5° columna: apellido materno\r6° columna: sexo\r7° columna: fecha nacimiento";
				text += "\r\rel nombre del paciente quedará con:\rformato 1= nombre completo viene en 1 columna\rformato 2= nombres + apellidos\rformato 3= apellidos + nombres\rformato 4= apellidos, nombres";
				text += "\r\rproceder?";
				if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					return;
				}
				proceso = true;
				int num = 0;
				int num2 = 0;
				MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
				MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
				MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
				MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
				MyProject.Forms.Ventana_Archivos.ShowDialog();
				if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
				{
					BImportar.Enabled = false;
					string text2 = MyProject.Forms.Ventana_Archivos.TBRuta.Text + "\\" + MyProject.Forms.Ventana_Archivos.TBImagen.Text;
					string text3 = "hoja1";
					string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text2 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
					OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
					OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text3 + "$]", oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							oleDbConnection2.Open();
							string sDest = default;
							while (oleDbDataReader.Read())
							{
								string text4 = oleDbDataReader[0].ToString();
								string text5 = oleDbDataReader[1].ToString();
								string text6 = oleDbDataReader[2].ToString();
								string text7 = oleDbDataReader[3].ToString();
								string text8 = oleDbDataReader[4].ToString();
								string text9 = oleDbDataReader[5].ToString();
								string text10 = oleDbDataReader[6].ToString();
								bool flag = false;
								if (Operators.CompareString(text4, "", TextCompare: false) != 0)
								{
									text4 = ((!digitover) ? (text4 + text5) : Class4.RutconFormato(text4 + text5));
									if (!ExisteCedula(text4))
									{
										flag = true;
									}
								}
								else
								{
									flag = true;
								}
								if (flag)
								{
									int num3 = SgteId();
									if (Operators.CompareString(CBTipo.Text, "1", TextCompare: false) == 0)
									{
										sDest = text6;
									}
									if (Operators.CompareString(CBTipo.Text, "2", TextCompare: false) == 0)
									{
										sDest = text6 + " " + text7 + " " + text8;
									}
									if (Operators.CompareString(CBTipo.Text, "3", TextCompare: false) == 0)
									{
										sDest = text7 + " " + text8 + " " + text6;
									}
									if (Operators.CompareString(CBTipo.Text, "4", TextCompare: false) == 0)
									{
										sDest = text7 + " " + text8 + ", " + text6;
									}
									if (Operators.CompareString(text9.ToLower(), "hombre", TextCompare: false) == 0)
									{
										text9 = "Masculino";
									}
									if (Operators.CompareString(text9, "1", TextCompare: false) == 0)
									{
										text9 = "Masculino";
									}
									if (Operators.CompareString(text9.ToLower(), "mujer", TextCompare: false) == 0)
									{
										text9 = "Femenino";
									}
									if (Operators.CompareString(text9, "2", TextCompare: false) == 0)
									{
										text9 = "Femenino";
									}
									if ((Operators.CompareString(text9, "Masculino", TextCompare: false) != 0) & (Operators.CompareString(text9, "Femenino", TextCompare: false) != 0))
									{
										text9 = "";
									}
									string text11 = "";
									if (Information.IsDate(text10))
									{
										DateTime dateTime = Conversions.ToDate(text10);
										text11 = Strings.Format(dateTime.Day, "00") + "." + Strings.Format(dateTime.Month, "00") + "." + Strings.Format(dateTime.Year, "0000");
									}
									string text12 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									sDest = sDest.ToUpper().Trim();
									sDest = Strings.Left(sDest, 50);
									if (sDest.Contains("'"))
									{
										int length = sDest.Length;
										int num4 = 1;
										while (true)
										{
											int num5 = num4;
											int num6 = length;
											if (num5 > num6)
											{
												break;
											}
											if (Operators.CompareString(Strings.Mid(sDest, num4, 1), "'", TextCompare: false) == 0)
											{
												StringType.MidStmtStr(ref sDest, num4, 1, " ");
											}
											num4++;
										}
									}
									sel = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									sel = sel + "VALUES (" + Conversions.ToString(num3) + ", '" + text4 + "', '" + sDest + "', '" + text9 + "', '" + text11 + "', '', '', '', '', '', '', '" + text12 + "')";
									OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
									object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
									num++;
								}
								num2++;
							}
							oleDbConnection2.Close();
						}
					}
					BImportar.Enabled = true;
				}
				MyProject.Forms.Ventana_Archivos.Dispose();
				MessageBox.Show("de " + num2 + " registros encontrados fueron incorporados " + num + " pacientes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (num > 0)
				{
					LeerSeleccion();
				}
				proceso = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Importar Pacientes", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BImportar.Enabled = true;
				proceso = false;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BRuta_Click(object sender, EventArgs e)
	{
		string text = "";
		try
		{
			FolderBrowserDialog folderBrowserDialog = FolderBrowserDialog;
			folderBrowserDialog.Reset();
			folderBrowserDialog.ShowNewFolderButton = false;
			folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
			DialogResult dialogResult = folderBrowserDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				text = folderBrowserDialog.SelectedPath;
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

	private void Button2_Click(object sender, EventArgs e)
	{
		Button2.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id, nombre FROM pacientesL", oleDbConnection);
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
					if (Strings.InStr(1, oleDbDataReader["nombre"].ToString(), "?") != 0)
					{
						OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE pacientesL SET nombre= '" + NombreOk(oleDbDataReader["nombre"].ToString()) + "' WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["id"])), oleDbConnection2);
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					}
				}
				oleDbConnection2.Close();
			}
		}
		Button2.Enabled = true;
	}

	private void DGVSeleccion_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex != 12)
		{
			e.Cancel = true;
		}
	}

	private void DGVseleccion_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerContenidoPaciente();
		}
	}

	private void DGVGrupos_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoG)
		{
			LeerContenidoG();
		}
	}

	private void TBNombreS_TextChanged(object sender, EventArgs e)
	{
		RBPacNom.Checked = true;
	}

	private void TBCedulaS_TextChanged(object sender, EventArgs e)
	{
		RBPacCed.Checked = true;
	}

	public void FijarColumnas()
	{
		DataGridView dGVGrupos = DGVGrupos;
		dGVGrupos.Columns.Clear();
		dGVGrupos.Columns.Add("Codigo", "Codigo");
		dGVGrupos.Columns.Add("Nombre", "Nombre");
		dGVGrupos.Columns.Add("Desde", "Desde");
		dGVGrupos.Columns.Add("Hasta", "Hasta");
		dGVGrupos.Columns.Add("Rango", "Rango");
		dGVGrupos.Columns.Add("", "");
		dGVGrupos.Columns[0].Width = 52;
		dGVGrupos.Columns[1].Width = 90;
		dGVGrupos.Columns[2].Width = 50;
		dGVGrupos.Columns[3].Width = 50;
		dGVGrupos.Columns[4].Width = 50;
		dGVGrupos.Columns[5].Width = 20;
		dGVGrupos.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVGrupos = null;
		DataGridView dGVSeleccion = DGVSeleccion;
		dGVSeleccion.Columns.Clear();
		dGVSeleccion.RowsDefaultCellStyle.BackColor = Color.White;
		dGVSeleccion.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVSeleccion.Columns.Add("Codigo", "Codigo");
		dGVSeleccion.Columns.Add("Nombre", "Nombre");
		dGVSeleccion.Columns.Add("Cedula", "Cedula");
		dGVSeleccion.Columns.Add("Fecha Nac.", "Fecha Nac.");
		dGVSeleccion.Columns.Add("Edad", "Edad");
		dGVSeleccion.Columns.Add("Sexo", "Sexo");
		dGVSeleccion.Columns.Add("Fecha Inc.", "Fecha Inc.");
		dGVSeleccion.Columns[0].Width = 80;
		dGVSeleccion.Columns[1].Width = 200;
		dGVSeleccion.Columns[2].Width = 100;
		dGVSeleccion.Columns[3].Width = 95;
		dGVSeleccion.Columns[4].Width = 95;
		dGVSeleccion.Columns[5].Width = 75;
		dGVSeleccion.Columns[6].Width = 95;
		dGVSeleccion.Columns.Add("elemento11", "elemento11");
		dGVSeleccion.Columns.Add("elemento12", "elemento12");
		dGVSeleccion.Columns.Add("elemento13", "elemento13");
		dGVSeleccion.Columns.Add("elemento14", "elemento14");
		dGVSeleccion.Columns.Add("elemento15", "elemento15");
		dGVSeleccion.Columns[7].Visible = false;
		dGVSeleccion.Columns[8].Visible = false;
		dGVSeleccion.Columns[9].Visible = false;
		dGVSeleccion.Columns[10].Visible = false;
		dGVSeleccion.Columns[11].Visible = false;
		dGVSeleccion = null;
	}

	public void CompletarColumnas()
	{
		DataGridView dGVSeleccion = DGVSeleccion;
		dGVSeleccion.RowsDefaultCellStyle.BackColor = Color.White;
		dGVSeleccion.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVSeleccion.Columns[0].Width = 80;
		dGVSeleccion.Columns[1].Width = 200;
		dGVSeleccion.Columns[2].Width = 100;
		dGVSeleccion.Columns[3].Width = 85;
		dGVSeleccion.Columns[4].Width = 95;
		dGVSeleccion.Columns[5].Width = 75;
		dGVSeleccion.Columns[6].Width = 85;
		dGVSeleccion.Columns[7].Visible = false;
		dGVSeleccion.Columns[8].Visible = false;
		dGVSeleccion.Columns[9].Visible = false;
		dGVSeleccion.Columns[10].Visible = false;
		dGVSeleccion.Columns[11].Visible = false;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Marcar";
		dataGridViewCheckBoxColumn.HeaderText = " ";
		dGVSeleccion.Columns.Add(dataGridViewCheckBoxColumn);
		dGVSeleccion.Columns[12].Width = 20;
		dGVSeleccion.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVSeleccion = null;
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
				if (Conversions.ToInteger(oleDbDataReader["digito"]) == 1)
				{
					digitover = true;
				}
				else
				{
					digitover = false;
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
				finicio = Conversions.ToDate(Class4.FechaInicio());
			}
		}
	}

	public void LeerGrupos()
	{
		DGVGrupos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 45 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVGrupos.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["inicial"].ToString(), oleDbDataReader["cupo"].ToString(), oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerElementos()
	{
		int num = 11;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= " + Conversions.ToString(num), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if ((Operators.CompareString(oleDbDataReader["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader["posicion"]) == 1))
					{
						LEle11.Text = oleDbDataReader["nombre"].ToString();
						LE11.Text = Conversions.ToString(num);
					}
					if ((Operators.CompareString(oleDbDataReader["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader["posicion"]) == 2))
					{
						LEle12.Text = oleDbDataReader["nombre"].ToString();
						LE12.Text = Conversions.ToString(num);
					}
					if ((Operators.CompareString(oleDbDataReader["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader["posicion"]) == 3))
					{
						LEle13.Text = oleDbDataReader["nombre"].ToString();
						LE13.Text = Conversions.ToString(num);
					}
					if ((Operators.CompareString(oleDbDataReader["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader["posicion"]) == 4))
					{
						LEle14.Text = oleDbDataReader["nombre"].ToString();
						LE14.Text = Conversions.ToString(num);
					}
					if ((Operators.CompareString(oleDbDataReader["tipo"].ToString(), "P", TextCompare: false) == 0) & (Conversions.ToInteger(oleDbDataReader["posicion"]) == 5))
					{
						LEle15.Text = oleDbDataReader["nombre"].ToString();
						LE15.Text = Conversions.ToString(num);
					}
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 15;
		}
		while (num2 <= num3);
	}

	public void LeerSeleccion()
	{
		proceso = true;
		if (RBPacCed.Checked)
		{
			TBCedulaS.Text = Class4.RutconFormato(TBCedulaS.Text);
		}
		if (RBPacTod.Checked)
		{
			sel = "SELECT id AS Id, nombre AS Nombre, cedula AS Cedula, fnacimiento AS FNacimiento, edad AS Edad, sexo AS Sexo, fingreso, elemento11, elemento12, elemento13, elemento14, elemento15 FROM pacientesL ORDER BY nombre, id";
		}
		if (RBPacCed.Checked)
		{
			sel = "SELECT id AS Id, nombre AS Nombre, cedula AS Cedula, fnacimiento AS FNacimiento, edad AS Edad, sexo AS Sexo, fingreso, elemento11, elemento12, elemento13, elemento14, elemento15 FROM pacientesL WHERE cedula= '" + TBCedulaS.Text + "' ORDER BY id";
		}
		checked
		{
			if (RBPacNom.Checked)
			{
				string[] array = new string[11];
				string text = "";
				int num = 0;
				string text2 = TBNombreS.Text + " ";
				int length = text2.Length;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = length;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(Strings.Mid(text2, num2, 1), " ", TextCompare: false) == 0)
					{
						array[num] = text;
						text = "";
						num++;
					}
					else
					{
						text += Strings.Mid(text2, num2, 1);
					}
					num2++;
				}
				sel = "SELECT id AS Id, nombre AS Nombre, cedula AS Cedula, fnacimiento AS FNacimiento, edad AS Edad, sexo AS Sexo, fingreso, elemento11, elemento12, elemento13, elemento14, elemento15 FROM pacientesL WHERE ";
				int num5 = num - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					sel = sel + "nombre LIKE '%" + array[num6] + "%' AND ";
					num6++;
				}
				sel = Strings.Left(sel, sel.Length - 4);
				sel += " ORDER BY nombre, id";
			}
			using (OleDbConnection oleDbConnection = new OleDbConnection(servidorlab))
			{
				oleDbConnection.Open();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(sel, oleDbConnection);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
				BindingSourceSel.DataSource = dataTable;
				DGVSeleccion.Columns.Clear();
				DGVSeleccion.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
				LRegistros.Text = BindingSourceSel.Count.ToString();
				CompletarColumnas();
			}
			proceso = false;
		}
	}

	public void LeerSeleccion0()
	{
		proceso = true;
		int num = 1000;
		int num2 = 0;
		DGVSeleccion.Rows.Clear();
		if (RBPacTod.Checked)
		{
			sel = "SELECT * FROM pacientesL ORDER BY nombre";
		}
		if (RBPacCed.Checked)
		{
			sel = "SELECT * FROM pacientesL WHERE cedula= '" + TBCedulaS.Text + "'";
		}
		if (RBPacNom.Checked)
		{
			sel = "SELECT * FROM pacientesL WHERE nombre LIKE '%" + TBNombreS.Text + "%' ORDER BY nombre";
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
					if (num2 < num)
					{
						DGVSeleccion.Rows.Add(oleDbDataReader["id"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["cedula"].ToString(), oleDbDataReader["fnacimiento"].ToString(), oleDbDataReader["edad"].ToString(), oleDbDataReader["sexo"].ToString(), oleDbDataReader["fingreso"].ToString(), oleDbDataReader["elemento11"].ToString(), oleDbDataReader["elemento12"].ToString(), oleDbDataReader["elemento13"].ToString(), oleDbDataReader["elemento14"].ToString(), oleDbDataReader["elemento15"].ToString());
					}
					num2 = checked(num2 + 1);
				}
			}
		}
		LRegistros.Text = num2.ToString();
		proceso = false;
	}

	public void LeerContenidoPaciente()
	{
		try
		{
			TBId.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[0].Value);
			TBNombre.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[1].Value);
			TBCedula.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[2].Value);
			if (Information.IsDate(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[3].Value)))
			{
				TBFNac.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[3].Value);
				TBEdad.Text = Class4.EdadActual(TBFNac.Text);
			}
			else
			{
				TBFNac.Text = "";
				TBEdad.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[4].Value);
			}
			TBSexo.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[5].Value);
			string text = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[7].Value)))
			{
				text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[7].Value);
			}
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
			string text2 = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[8].Value)))
			{
				text2 = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[8].Value);
			}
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
			string text3 = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[9].Value)))
			{
				text3 = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[9].Value);
			}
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
			string text4 = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[10].Value)))
			{
				text4 = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[10].Value);
			}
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
			string text5 = "";
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[11].Value)))
			{
				text5 = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[11].Value);
			}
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void LeerContenidoG()
	{
		TBCodigoG.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[0].Value);
		TBNombreG.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[1].Value);
		TBDesde.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[2].Value);
		TBHasta.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[3].Value);
		CBRango.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[4].Value);
	}

	private void HabilitarBotones()
	{
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BFusionar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void HabilitarBotonesG()
	{
		BCrearG.Visible = true;
		BModificarG.Visible = true;
		BEliminarG.Visible = true;
		BListarG.Visible = true;
		BCalcular.Visible = true;
		BAceptarG.Visible = false;
		BCancelarG.Visible = false;
	}

	private void DesHabilitarBotones()
	{
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BFusionar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void DesHabilitarBotonesG()
	{
		BCrearG.Visible = false;
		BModificarG.Visible = false;
		BEliminarG.Visible = false;
		BListarG.Visible = false;
		BCalcular.Visible = false;
		BAceptarG.Visible = true;
		BCancelarG.Visible = true;
	}

	private void LimpiarTextos()
	{
		TBId.Text = "";
		TBNombre.Text = "";
		TBCedula.Text = "";
		TBFNac.Text = "";
		TBEdad.Text = "";
		TBSexo.Text = "";
		CBSexo.Text = "";
		TBEle11.Text = "";
		TBEle12.Text = "";
		TBEle13.Text = "";
		TBEle14.Text = "";
		TBEle15.Text = "";
	}

	public void LimpiarTextosGrupos()
	{
		TBCodigoG.Text = "";
		TBNombreG.Text = "";
		TBDesde.Text = "";
		TBHasta.Text = "";
	}

	private void HabilitarTextos()
	{
		TBNombre.ReadOnly = false;
		TBCedula.ReadOnly = false;
		TBFNac.ReadOnly = false;
		TBEdad.ReadOnly = false;
		TBSexo.Visible = false;
		CBSexo.Text = TBSexo.Text;
		CBSexo.Visible = true;
		TBEle11.ReadOnly = false;
		TBEle12.ReadOnly = false;
		TBEle13.ReadOnly = false;
		TBEle14.ReadOnly = false;
		TBEle15.ReadOnly = false;
		GBSeleccion.Enabled = false;
		DGVSeleccion.Enabled = false;
	}

	private void HabilitarTextosG()
	{
		if (nuevoG)
		{
			TBCodigoG.ReadOnly = false;
		}
		else
		{
			TBCodigoG.ReadOnly = true;
		}
		TBNombreG.ReadOnly = false;
		TBDesde.ReadOnly = false;
		TBHasta.ReadOnly = false;
		DGVGrupos.Enabled = false;
	}

	private void DesHabilitarTextos()
	{
		TBNombre.ReadOnly = true;
		TBCedula.ReadOnly = true;
		TBFNac.ReadOnly = true;
		TBEdad.ReadOnly = true;
		TBSexo.Text = CBSexo.Text;
		CBSexo.Visible = false;
		TBSexo.Visible = true;
		TBEle11.ReadOnly = true;
		TBEle12.ReadOnly = true;
		TBEle13.ReadOnly = true;
		TBEle14.ReadOnly = true;
		TBEle15.ReadOnly = true;
		GBSeleccion.Enabled = true;
		DGVSeleccion.Enabled = true;
	}

	private void DesHabilitarTextosG()
	{
		TBCodigoG.ReadOnly = true;
		TBNombreG.ReadOnly = true;
		TBDesde.ReadOnly = true;
		TBHasta.ReadOnly = true;
		DGVGrupos.Enabled = true;
	}

	public void Cargar(DataGridView dgView, string SLibro, string sHoja)
	{
		string text = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + SLibro + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			if (!File.Exists(SLibro))
			{
				Interaction.MsgBox("No se encontró el Libro:" + SLibro, MsgBoxStyle.Critical, "Ruta inválida");
				return;
			}
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From [" + sHoja + "$]", text);
			DataSet dataSet = new DataSet();
			oleDbDataAdapter.Fill(dataSet);
			DataGridView dataGridView = dgView;
			dataGridView.DataSource = dataSet.Tables[0];
			dataGridView.Columns[1].DefaultCellStyle.Format = "c";
			dataGridView.Columns[2].DefaultCellStyle.Format = "c";
			dataGridView.Columns[3].DefaultCellStyle.Format = "c";
			dataGridView = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	public string NombreOk(string nombre)
	{
		int length = nombre.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(nombre, num, 1), "?", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref nombre, num, 1, "Ñ");
			}
			num = checked(num + 1);
		}
		return nombre;
	}

	public bool ExisteCedula(string cedula)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE cedula= '" + cedula + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteElemento(int numero, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgteId()
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text = "";
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'P'", oleDbConnection);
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
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		string text2 = "";
		if (num == 0)
		{
			num = 1;
			text2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
		}
		else
		{
			text2 = "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'P' AND elemento= ''";
		}
		OleDbCommand oleDbCommand2 = new OleDbCommand(text2, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}

	public int SgteId0()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL ORDER BY id DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["id"]) + 1);
			}
			return 1;
		}
	}

	public int SoloNum(string cedula)
	{
		string text = "";
		int length = cedula.Length;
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
				if (Versioned.IsNumeric(Strings.Mid(cedula, num, 1)) | (Operators.CompareString(Strings.Mid(cedula, num, 1), "K", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(cedula, num, 1), "k", TextCompare: false) == 0))
				{
					text += Strings.Mid(cedula, num, 1);
				}
				num++;
			}
			return Conversions.ToInteger(Strings.Mid(text, 1, text.Length - 1));
		}
	}

	public string GrupoDe(string edadactual)
	{
		checked
		{
			if (Versioned.IsNumeric(edadactual))
			{
				int num = Conversions.ToInteger(edadactual);
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 45", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num2 = Conversions.ToInteger(oleDbDataReader["inicial"]);
							int num3 = Conversions.ToInteger(oleDbDataReader["cupo"]);
							string left = oleDbDataReader["compacto"].ToString();
							if (Operators.CompareString(left, "semanas", TextCompare: false) == 0)
							{
								num2 *= 7;
								num3 *= 7;
							}
							if (Operators.CompareString(left, "meses", TextCompare: false) == 0)
							{
								num2 *= 30;
								num3 *= 30;
							}
							if (Operators.CompareString(left, "años", TextCompare: false) == 0)
							{
								num2 *= 365;
								num3 *= 365;
							}
							if ((num >= num2) & (num <= num3))
							{
								return oleDbDataReader["codigo"].ToString();
							}
						}
					}
				}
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
