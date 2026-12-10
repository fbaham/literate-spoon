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
public class Menu33_Intercambios : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("BImportar")]
	private Button _BImportar;

	[AccessedThroughProperty("GBImportar")]
	private GroupBox _GBImportar;

	[AccessedThroughProperty("BRutaO")]
	private Button _BRutaO;

	[AccessedThroughProperty("TBUbicacionO")]
	private TextBox _TBUbicacionO;

	[AccessedThroughProperty("TBNombreO")]
	private TextBox _TBNombreO;

	[AccessedThroughProperty("LUbicacionO")]
	private Label _LUbicacionO;

	[AccessedThroughProperty("LNombreO")]
	private Label _LNombreO;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CBOrigen")]
	private ComboBox _CBOrigen;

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

	[AccessedThroughProperty("LFormato")]
	private Label _LFormato;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("TBWebIdO")]
	private TextBox _TBWebIdO;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("GBExportar")]
	private GroupBox _GBExportar;

	[AccessedThroughProperty("TBWebIdD")]
	private TextBox _TBWebIdD;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("CBDestino")]
	private ComboBox _CBDestino;

	[AccessedThroughProperty("DGVImportaciones")]
	private DataGridView _DGVImportaciones;

	[AccessedThroughProperty("BExportar")]
	private Button _BExportar;

	[AccessedThroughProperty("DGVExportaciones")]
	private DataGridView _DGVExportaciones;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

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

	[AccessedThroughProperty("LBExpLog")]
	private ListBox _LBExpLog;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("LBImpLog")]
	private ListBox _LBImpLog;

	private string servidorlab;

	private string servidorweb0;

	private string servidorweb;

	private string servidorwebD;

	private string perfil;

	private string ruta;

	private string archivo;

	private string usuario;

	private string sel;

	private string msg;

	private string numeracion;

	private string ncorrel;

	private string sc;

	private string sl;

	private string subdominio;

	private bool admin;

	private bool digitover;

	private bool mayusculas;

	private bool volumen;

	private bool dual;

	private const int indice = 16;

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

	internal virtual GroupBox GBImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBImportar = value;
		}
	}

	internal virtual Button BRutaO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaO != null)
			{
				_BRutaO.Click -= BRuta_Click;
			}
			_BRutaO = value;
			if (_BRutaO != null)
			{
				_BRutaO.Click += BRuta_Click;
			}
		}
	}

	internal virtual TextBox TBUbicacionO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacionO = value;
		}
	}

	internal virtual TextBox TBNombreO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreO = value;
		}
	}

	internal virtual Label LUbicacionO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUbicacionO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUbicacionO = value;
		}
	}

	internal virtual Label LNombreO
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNombreO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNombreO = value;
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

	internal virtual ComboBox CBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigen != null)
			{
				_CBOrigen.SelectedIndexChanged -= CBOrigen_SelectedIndexChanged;
			}
			_CBOrigen = value;
			if (_CBOrigen != null)
			{
				_CBOrigen.SelectedIndexChanged += CBOrigen_SelectedIndexChanged;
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

	internal virtual Label LFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFormato = value;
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

	internal virtual TextBox TBWebIdO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWebIdO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWebIdO = value;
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

	internal virtual GroupBox GBExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBExportar = value;
		}
	}

	internal virtual TextBox TBWebIdD
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWebIdD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWebIdD = value;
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

	internal virtual ComboBox CBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBDestino != null)
			{
				_CBDestino.SelectedIndexChanged -= CBDestino_SelectedIndexChanged;
			}
			_CBDestino = value;
			if (_CBDestino != null)
			{
				_CBDestino.SelectedIndexChanged += CBDestino_SelectedIndexChanged;
			}
		}
	}

	internal virtual DataGridView DGVImportaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVImportaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVImportaciones != null)
			{
				_DGVImportaciones.CellBeginEdit -= DGVImportaciones_CellBeginEdit;
			}
			_DGVImportaciones = value;
			if (_DGVImportaciones != null)
			{
				_DGVImportaciones.CellBeginEdit += DGVImportaciones_CellBeginEdit;
			}
		}
	}

	internal virtual Button BExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExportar != null)
			{
				_BExportar.Click -= BExportar_Click;
			}
			_BExportar = value;
			if (_BExportar != null)
			{
				_BExportar.Click += BExportar_Click;
			}
		}
	}

	internal virtual DataGridView DGVExportaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExportaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVExportaciones != null)
			{
				_DGVExportaciones.CellBeginEdit -= DGVExportaciones_CellBeginEdit;
			}
			_DGVExportaciones = value;
			if (_DGVExportaciones != null)
			{
				_DGVExportaciones.CellBeginEdit += DGVExportaciones_CellBeginEdit;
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

	internal virtual ListBox LBExpLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBExpLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBExpLog = value;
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

	internal virtual ListBox LBImpLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBImpLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBImpLog = value;
		}
	}

	[DebuggerNonUserCode]
	public Menu33_Intercambios()
	{
		Load += Configuracion_Load;
		FormClosing += Me_FormClosing;
		Activated += Intercambios_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu33_Intercambios));
		this.Label4 = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this._DGVImportaciones = new System.Windows.Forms.DataGridView();
		this._DGVImportaciones.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVImportaciones_CellBeginEdit);
		this.GBImportar = new System.Windows.Forms.GroupBox();
		this._BImportar = new System.Windows.Forms.Button();
		this._BImportar.Click += new System.EventHandler(this.BImportar_Click);
		this.TBWebIdO = new System.Windows.Forms.TextBox();
		this.LFormato = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this._BRutaO = new System.Windows.Forms.Button();
		this._BRutaO.Click += new System.EventHandler(this.BRuta_Click);
		this.TBUbicacionO = new System.Windows.Forms.TextBox();
		this.TBNombreO = new System.Windows.Forms.TextBox();
		this.LUbicacionO = new System.Windows.Forms.Label();
		this.LNombreO = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this._CBOrigen = new System.Windows.Forms.ComboBox();
		this._CBOrigen.SelectedIndexChanged += new System.EventHandler(this.CBOrigen_SelectedIndexChanged);
		this._BExportar = new System.Windows.Forms.Button();
		this._BExportar.Click += new System.EventHandler(this.BExportar_Click);
		this._DGVExportaciones = new System.Windows.Forms.DataGridView();
		this._DGVExportaciones.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVExportaciones_CellBeginEdit);
		this.GBExportar = new System.Windows.Forms.GroupBox();
		this.LBExpLog = new System.Windows.Forms.ListBox();
		this.TBWebIdD = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this._CBDestino = new System.Windows.Forms.ComboBox();
		this._CBDestino.SelectedIndexChanged += new System.EventHandler(this.CBDestino_SelectedIndexChanged);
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.LBImpLog = new System.Windows.Forms.ListBox();
		this.Panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVImportaciones).BeginInit();
		this.GBImportar.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExportaciones).BeginInit();
		this.GBExportar.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		System.Drawing.Point location = new System.Drawing.Point(53, 41);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		System.Drawing.Size size = new System.Drawing.Size(87, 13);
		label2.Size = size;
		this.Label4.TabIndex = 111;
		this.Label4.Text = "Importación";
		this.Panel4.BackColor = System.Drawing.Color.Transparent;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this._DGVImportaciones);
		this.Panel4.Controls.Add(this.GBImportar);
		System.Windows.Forms.Panel panel = this.Panel4;
		location = new System.Drawing.Point(43, 49);
		panel.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel2 = this.Panel4;
		size = new System.Drawing.Size(451, 613);
		panel2.Size = size;
		this.Panel4.TabIndex = 110;
		this._DGVImportaciones.AllowUserToAddRows = false;
		this._DGVImportaciones.AllowUserToDeleteRows = false;
		this._DGVImportaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVImportaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVImportaciones = this._DGVImportaciones;
		location = new System.Drawing.Point(105, 13);
		dGVImportaciones.Location = location;
		this._DGVImportaciones.Name = "DGVImportaciones";
		this._DGVImportaciones.RowHeadersVisible = false;
		this._DGVImportaciones.RowHeadersWidth = 24;
		this._DGVImportaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVImportaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVImportaciones2 = this._DGVImportaciones;
		size = new System.Drawing.Size(304, 419);
		dGVImportaciones2.Size = size;
		this._DGVImportaciones.TabIndex = 97;
		this.GBImportar.Controls.Add(this.LBImpLog);
		this.GBImportar.Controls.Add(this._BImportar);
		this.GBImportar.Controls.Add(this.TBWebIdO);
		this.GBImportar.Controls.Add(this.LFormato);
		this.GBImportar.Controls.Add(this.CBFormato);
		this.GBImportar.Controls.Add(this._BRutaO);
		this.GBImportar.Controls.Add(this.TBUbicacionO);
		this.GBImportar.Controls.Add(this.TBNombreO);
		this.GBImportar.Controls.Add(this.LUbicacionO);
		this.GBImportar.Controls.Add(this.LNombreO);
		this.GBImportar.Controls.Add(this.Label11);
		this.GBImportar.Controls.Add(this._CBOrigen);
		System.Windows.Forms.GroupBox gBImportar = this.GBImportar;
		location = new System.Drawing.Point(29, 438);
		gBImportar.Location = location;
		this.GBImportar.Name = "GBImportar";
		System.Windows.Forms.GroupBox gBImportar2 = this.GBImportar;
		size = new System.Drawing.Size(392, 159);
		gBImportar2.Size = size;
		this.GBImportar.TabIndex = 91;
		this.GBImportar.TabStop = false;
		this._BImportar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bImportar = this._BImportar;
		location = new System.Drawing.Point(304, 20);
		bImportar.Location = location;
		this._BImportar.Name = "BImportar";
		System.Windows.Forms.Button bImportar2 = this._BImportar;
		size = new System.Drawing.Size(76, 24);
		bImportar2.Size = size;
		this._BImportar.TabIndex = 93;
		this._BImportar.Text = "Importar";
		this._BImportar.UseVisualStyleBackColor = true;
		this.TBWebIdO.BackColor = System.Drawing.SystemColors.Control;
		this.TBWebIdO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBWebIdO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBWebIdO = this.TBWebIdO;
		location = new System.Drawing.Point(260, 21);
		tBWebIdO.Location = location;
		this.TBWebIdO.MaxLength = 2;
		this.TBWebIdO.Name = "TBWebIdO";
		this.TBWebIdO.ReadOnly = true;
		System.Windows.Forms.TextBox tBWebIdO2 = this.TBWebIdO;
		size = new System.Drawing.Size(29, 23);
		tBWebIdO2.Size = size;
		this.TBWebIdO.TabIndex = 65;
		this.TBWebIdO.Visible = false;
		this.LFormato.AutoSize = true;
		System.Windows.Forms.Label lFormato = this.LFormato;
		location = new System.Drawing.Point(11, 100);
		lFormato.Location = location;
		this.LFormato.Name = "LFormato";
		System.Windows.Forms.Label lFormato2 = this.LFormato;
		size = new System.Drawing.Size(54, 13);
		lFormato2.Size = size;
		this.LFormato.TabIndex = 64;
		this.LFormato.Text = "Formato";
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormato.FormattingEnabled = true;
		this.CBFormato.Items.AddRange(new object[4] { "Nombre completo en una columna", "Nombres + Apellidos", "Apellidos + Nombres", "Apellidos, Nombres" });
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(76, 97);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(212, 22);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 63;
		this._BRutaO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaO = this._BRutaO;
		location = new System.Drawing.Point(261, 70);
		bRutaO.Location = location;
		this._BRutaO.Name = "BRutaO";
		System.Windows.Forms.Button bRutaO2 = this._BRutaO;
		size = new System.Drawing.Size(28, 25);
		bRutaO2.Size = size;
		this._BRutaO.TabIndex = 62;
		this._BRutaO.Text = "...";
		this._BRutaO.UseVisualStyleBackColor = true;
		this.TBUbicacionO.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacionO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacionO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionO = this.TBUbicacionO;
		location = new System.Drawing.Point(76, 71);
		tBUbicacionO.Location = location;
		this.TBUbicacionO.MaxLength = 50;
		this.TBUbicacionO.Name = "TBUbicacionO";
		System.Windows.Forms.TextBox tBUbicacionO2 = this.TBUbicacionO;
		size = new System.Drawing.Size(179, 23);
		tBUbicacionO2.Size = size;
		this.TBUbicacionO.TabIndex = 51;
		this.TBNombreO.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreO.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreO = this.TBNombreO;
		location = new System.Drawing.Point(76, 46);
		tBNombreO.Location = location;
		this.TBNombreO.MaxLength = 50;
		this.TBNombreO.Name = "TBNombreO";
		System.Windows.Forms.TextBox tBNombreO2 = this.TBNombreO;
		size = new System.Drawing.Size(159, 23);
		tBNombreO2.Size = size;
		this.TBNombreO.TabIndex = 50;
		this.LUbicacionO.AutoSize = true;
		System.Windows.Forms.Label lUbicacionO = this.LUbicacionO;
		location = new System.Drawing.Point(11, 75);
		lUbicacionO.Location = location;
		this.LUbicacionO.Name = "LUbicacionO";
		System.Windows.Forms.Label lUbicacionO2 = this.LUbicacionO;
		size = new System.Drawing.Size(61, 13);
		lUbicacionO2.Size = size;
		this.LUbicacionO.TabIndex = 49;
		this.LUbicacionO.Text = "Ubicación";
		this.LNombreO.AutoSize = true;
		System.Windows.Forms.Label lNombreO = this.LNombreO;
		location = new System.Drawing.Point(11, 50);
		lNombreO.Location = location;
		this.LNombreO.Name = "LNombreO";
		System.Windows.Forms.Label lNombreO2 = this.LNombreO;
		size = new System.Drawing.Size(52, 13);
		lNombreO2.Size = size;
		this.LNombreO.TabIndex = 47;
		this.LNombreO.Text = "Nombre";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label11;
		location = new System.Drawing.Point(11, 25);
		label3.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label4 = this.Label11;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.Label11.TabIndex = 23;
		this.Label11.Text = "Origen";
		this._CBOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigen.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigen.FormattingEnabled = true;
		this._CBOrigen.Items.AddRange(new object[7] { "Portapapeles Web", "Base de Datos Web", "Base de Datos Access", "Base de Datos Sql", "Planilla Excel", "Carpeta Local", "Carpeta Web" });
		System.Windows.Forms.ComboBox cBOrigen = this._CBOrigen;
		location = new System.Drawing.Point(76, 21);
		cBOrigen.Location = location;
		this._CBOrigen.Name = "CBOrigen";
		System.Windows.Forms.ComboBox cBOrigen2 = this._CBOrigen;
		size = new System.Drawing.Size(179, 22);
		cBOrigen2.Size = size;
		this._CBOrigen.TabIndex = 22;
		this._BExportar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bExportar = this._BExportar;
		location = new System.Drawing.Point(293, 20);
		bExportar.Location = location;
		this._BExportar.Name = "BExportar";
		System.Windows.Forms.Button bExportar2 = this._BExportar;
		size = new System.Drawing.Size(76, 24);
		bExportar2.Size = size;
		this._BExportar.TabIndex = 101;
		this._BExportar.Text = "Exportar";
		this._BExportar.UseVisualStyleBackColor = true;
		this._DGVExportaciones.AllowUserToAddRows = false;
		this._DGVExportaciones.AllowUserToDeleteRows = false;
		this._DGVExportaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExportaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExportaciones = this._DGVExportaciones;
		location = new System.Drawing.Point(94, 13);
		dGVExportaciones.Location = location;
		this._DGVExportaciones.Name = "DGVExportaciones";
		this._DGVExportaciones.RowHeadersVisible = false;
		this._DGVExportaciones.RowHeadersWidth = 24;
		this._DGVExportaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExportaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExportaciones2 = this._DGVExportaciones;
		size = new System.Drawing.Size(303, 419);
		dGVExportaciones2.Size = size;
		this._DGVExportaciones.TabIndex = 99;
		this.GBExportar.Controls.Add(this.LBExpLog);
		this.GBExportar.Controls.Add(this.TBWebIdD);
		this.GBExportar.Controls.Add(this._BExportar);
		this.GBExportar.Controls.Add(this.Label5);
		this.GBExportar.Controls.Add(this._CBDestino);
		System.Windows.Forms.GroupBox gBExportar = this.GBExportar;
		location = new System.Drawing.Point(28, 438);
		gBExportar.Location = location;
		this.GBExportar.Name = "GBExportar";
		System.Windows.Forms.GroupBox gBExportar2 = this.GBExportar;
		size = new System.Drawing.Size(382, 159);
		gBExportar2.Size = size;
		this.GBExportar.TabIndex = 96;
		this.GBExportar.TabStop = false;
		this.LBExpLog.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBExpLog = this.LBExpLog;
		location = new System.Drawing.Point(65, 53);
		lBExpLog.Location = location;
		this.LBExpLog.Name = "LBExpLog";
		System.Windows.Forms.ListBox lBExpLog2 = this.LBExpLog;
		size = new System.Drawing.Size(214, 95);
		lBExpLog2.Size = size;
		this.LBExpLog.TabIndex = 102;
		this.TBWebIdD.BackColor = System.Drawing.SystemColors.Control;
		this.TBWebIdD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBWebIdD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBWebIdD = this.TBWebIdD;
		location = new System.Drawing.Point(250, 20);
		tBWebIdD.Location = location;
		this.TBWebIdD.MaxLength = 2;
		this.TBWebIdD.Name = "TBWebIdD";
		this.TBWebIdD.ReadOnly = true;
		System.Windows.Forms.TextBox tBWebIdD2 = this.TBWebIdD;
		size = new System.Drawing.Size(29, 23);
		tBWebIdD2.Size = size;
		this.TBWebIdD.TabIndex = 65;
		this.TBWebIdD.Visible = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(7, 25);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(50, 13);
		label6.Size = size;
		this.Label5.TabIndex = 23;
		this.Label5.Text = "Destino";
		this._CBDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBDestino.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBDestino.FormattingEnabled = true;
		this._CBDestino.Items.AddRange(new object[4] { "Portapapeles Web", "Base de Datos Web", "Carpeta Web", "Carpeta Local" });
		System.Windows.Forms.ComboBox cBDestino = this._CBDestino;
		location = new System.Drawing.Point(65, 21);
		cBDestino.Location = location;
		this._CBDestino.Name = "CBDestino";
		System.Windows.Forms.ComboBox cBDestino2 = this._CBDestino;
		size = new System.Drawing.Size(179, 22);
		cBDestino2.Size = size;
		this._CBDestino.TabIndex = 22;
		this.MSPrincipal.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
		size = new System.Drawing.Size(1008, 27);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 112;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIInicio, this._TSMICierre, this._TSMISalida });
		this.TSMISesion.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(64, 23);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this.TSMIInicio.Enabled = false;
		this.TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this.TSMIInicio;
		size = new System.Drawing.Size(117, 24);
		tSMIInicio.Size = size;
		this.TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(117, 24);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(117, 24);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICitaciones, this._TSMICotizaciones });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(108, 23);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(159, 24);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(159, 24);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(62, 23);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(239, 24);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(239, 24);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(239, 24);
		tSMIAtencion.Size = size;
		this._TSMIAtencion.Text = "Atención";
		this.TSMIFlujo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMITransferencias, this._TSMIRespaldos, this._TSMIIntercambios });
		this.TSMIFlujo.Name = "TSMIFlujo";
		System.Windows.Forms.ToolStripMenuItem tSMIFlujo = this.TSMIFlujo;
		size = new System.Drawing.Size(92, 23);
		tSMIFlujo.Size = size;
		this.TSMIFlujo.Text = "Movimiento";
		this._TSMITransferencias.Name = "TSMITransferencias";
		System.Windows.Forms.ToolStripMenuItem tSMITransferencias = this._TSMITransferencias;
		size = new System.Drawing.Size(172, 24);
		tSMITransferencias.Size = size;
		this._TSMITransferencias.Text = "Transferencias";
		this._TSMIRespaldos.Name = "TSMIRespaldos";
		System.Windows.Forms.ToolStripMenuItem tSMIRespaldos = this._TSMIRespaldos;
		size = new System.Drawing.Size(172, 24);
		tSMIRespaldos.Size = size;
		this._TSMIRespaldos.Text = "Respaldos";
		this._TSMIIntercambios.Enabled = false;
		this._TSMIIntercambios.Name = "TSMIIntercambios";
		System.Windows.Forms.ToolStripMenuItem tSMIIntercambios = this._TSMIIntercambios;
		size = new System.Drawing.Size(172, 24);
		tSMIIntercambios.Size = size;
		this._TSMIIntercambios.Text = "Intercambios";
		this.TSMIEstadistica.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIGeneral, this._TSMIEspecifica, this._TSMIValorizada, this._TSMICalidad });
		this.TSMIEstadistica.Name = "TSMIEstadistica";
		System.Windows.Forms.ToolStripMenuItem tSMIEstadistica = this.TSMIEstadistica;
		size = new System.Drawing.Size(89, 23);
		tSMIEstadistica.Size = size;
		this.TSMIEstadistica.Text = "Estadística";
		this._TSMIGeneral.Name = "TSMIGeneral";
		System.Windows.Forms.ToolStripMenuItem tSMIGeneral = this._TSMIGeneral;
		size = new System.Drawing.Size(208, 24);
		tSMIGeneral.Size = size;
		this._TSMIGeneral.Text = "General";
		this._TSMIEspecifica.Name = "TSMIEspecifica";
		System.Windows.Forms.ToolStripMenuItem tSMIEspecifica = this._TSMIEspecifica;
		size = new System.Drawing.Size(208, 24);
		tSMIEspecifica.Size = size;
		this._TSMIEspecifica.Text = "Específica";
		this._TSMIValorizada.Name = "TSMIValorizada";
		System.Windows.Forms.ToolStripMenuItem tSMIValorizada = this._TSMIValorizada;
		size = new System.Drawing.Size(208, 24);
		tSMIValorizada.Size = size;
		this._TSMIValorizada.Text = "Valorizada";
		this._TSMICalidad.Name = "TSMICalidad";
		System.Windows.Forms.ToolStripMenuItem tSMICalidad = this._TSMICalidad;
		size = new System.Drawing.Size(208, 24);
		tSMICalidad.Size = size;
		this._TSMICalidad.Text = "Control de Calidad";
		this.TSMIParametrizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.TSMISistema, this.TSMIFormatos });
		this.TSMIParametrizacion.Name = "TSMIParametrizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIParametrizacion = this.TSMIParametrizacion;
		size = new System.Drawing.Size(123, 23);
		tSMIParametrizacion.Size = size;
		this.TSMIParametrizacion.Text = "Parametrización";
		this.TSMISistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIGlobal, this._TSMILocal });
		this.TSMISistema.Name = "TSMISistema";
		System.Windows.Forms.ToolStripMenuItem tSMISistema = this.TSMISistema;
		size = new System.Drawing.Size(137, 24);
		tSMISistema.Size = size;
		this.TSMISistema.Text = "Sistema";
		this._TSMIGlobal.Name = "TSMIGlobal";
		System.Windows.Forms.ToolStripMenuItem tSMIGlobal = this._TSMIGlobal;
		size = new System.Drawing.Size(216, 24);
		tSMIGlobal.Size = size;
		this._TSMIGlobal.Text = "Configuración Global";
		this._TSMILocal.Name = "TSMILocal";
		System.Windows.Forms.ToolStripMenuItem tSMILocal = this._TSMILocal;
		size = new System.Drawing.Size(216, 24);
		tSMILocal.Size = size;
		this._TSMILocal.Text = "Configuración Local";
		this.TSMIFormatos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._TSMIFormatosInf, this._TSMIPlanillas, this._TSMIListados, this._TSMIRecibos, this._TSMIEtiquetas });
		this.TSMIFormatos.Name = "TSMIFormatos";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatos = this.TSMIFormatos;
		size = new System.Drawing.Size(137, 24);
		tSMIFormatos.Size = size;
		this.TSMIFormatos.Text = "Formatos";
		this._TSMIFormatosInf.Name = "TSMIFormatosInf";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatosInf = this._TSMIFormatosInf;
		size = new System.Drawing.Size(240, 24);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(240, 24);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(240, 24);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(240, 24);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(240, 24);
		tSMIEtiquetas.Size = size;
		this._TSMIEtiquetas.Text = "Etiquetas";
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this.TSMIPredefinidos, this._TSMIUsuarios, this._TSMIPacientes });
		this.TSMIDefiniciones.Name = "TSMIDefiniciones";
		System.Windows.Forms.ToolStripMenuItem tSMIDefiniciones = this.TSMIDefiniciones;
		size = new System.Drawing.Size(98, 23);
		tSMIDefiniciones.Size = size;
		this.TSMIDefiniciones.Text = "Definiciones";
		this._TSMIBasicos.Name = "TSMIBasicos";
		System.Windows.Forms.ToolStripMenuItem tSMIBasicos = this._TSMIBasicos;
		size = new System.Drawing.Size(264, 24);
		tSMIBasicos.Size = size;
		this._TSMIBasicos.Text = "Elementos Básicos";
		this._TSMIConstituyentes.Name = "TSMIConstituyentes";
		System.Windows.Forms.ToolStripMenuItem tSMIConstituyentes = this._TSMIConstituyentes;
		size = new System.Drawing.Size(264, 24);
		tSMIConstituyentes.Size = size;
		this._TSMIConstituyentes.Text = "Elementos Constituyentes";
		this._TSMIAdicionales.Name = "TSMIAdicionales";
		System.Windows.Forms.ToolStripMenuItem tSMIAdicionales = this._TSMIAdicionales;
		size = new System.Drawing.Size(264, 24);
		tSMIAdicionales.Size = size;
		this._TSMIAdicionales.Text = "Elementos Adicionales";
		this._TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this._TSMIComplementarios;
		size = new System.Drawing.Size(264, 24);
		tSMIComplementarios.Size = size;
		this._TSMIComplementarios.Text = "Elementos Complementarios";
		this._TSMICostos.Name = "TSMICostos";
		System.Windows.Forms.ToolStripMenuItem tSMICostos = this._TSMICostos;
		size = new System.Drawing.Size(264, 24);
		tSMICostos.Size = size;
		this._TSMICostos.Text = "Elementos de Costos";
		this.TSMIPredefinidos.Name = "TSMIPredefinidos";
		System.Windows.Forms.ToolStripMenuItem tSMIPredefinidos = this.TSMIPredefinidos;
		size = new System.Drawing.Size(264, 24);
		tSMIPredefinidos.Size = size;
		this.TSMIPredefinidos.Text = "Resultados Predefinidos";
		this.TSMIPredefinidos.Visible = false;
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(264, 24);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Name = "TSMIPacientes";
		System.Windows.Forms.ToolStripMenuItem tSMIPacientes = this._TSMIPacientes;
		size = new System.Drawing.Size(264, 24);
		tSMIPacientes.Size = size;
		this._TSMIPacientes.Text = "Pacientes";
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIPrestacionesDef, this._TSMIPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(103, 23);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this._TSMIPrestacionesDef;
		size = new System.Drawing.Size(155, 24);
		tSMIPrestacionesDef.Size = size;
		this._TSMIPrestacionesDef.Text = "Definición";
		this._TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this._TSMIPrestacionesVal;
		size = new System.Drawing.Size(155, 24);
		tSMIPrestacionesVal.Size = size;
		this._TSMIPrestacionesVal.Text = "Valorización";
		this.TSMIConexion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIConfiguracion, this._TSMIRegistro });
		this.TSMIConexion.Name = "TSMIConexion";
		System.Windows.Forms.ToolStripMenuItem tSMIConexion = this.TSMIConexion;
		size = new System.Drawing.Size(132, 23);
		tSMIConexion.Size = size;
		this.TSMIConexion.Text = "AutoAnalizadores";
		this._TSMIConfiguracion.Name = "TSMIConfiguracion";
		System.Windows.Forms.ToolStripMenuItem tSMIConfiguracion = this._TSMIConfiguracion;
		size = new System.Drawing.Size(256, 24);
		tSMIConfiguracion.Size = size;
		this._TSMIConfiguracion.Text = "Configuración";
		this._TSMIRegistro.Name = "TSMIRegistro";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistro = this._TSMIRegistro;
		size = new System.Drawing.Size(256, 24);
		tSMIRegistro.Size = size;
		this._TSMIRegistro.Text = "Registro de Comunicación";
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(61, 23);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(35, 23);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this._DGVExportaciones);
		this.Panel1.Controls.Add(this.GBExportar);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(507, 49);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(451, 613);
		panel4.Size = size;
		this.Panel1.TabIndex = 102;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(517, 41);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(85, 13);
		label8.Size = size;
		this.Label2.TabIndex = 114;
		this.Label2.Text = "Exportación";
		this.STSPrincipal.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLEstacionL.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacionL.Name = "TSSLEstacionL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacionL = this.TSSLEstacionL;
		size = new System.Drawing.Size(65, 20);
		tSSLEstacionL.Size = size;
		this.TSSLEstacionL.Text = "Estación:";
		this.TSSLEstacionL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstacion.AutoSize = false;
		this.TSSLEstacion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacion.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacion.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacion.Name = "TSSLEstacion";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacion = this.TSSLEstacion;
		size = new System.Drawing.Size(30, 20);
		tSSLEstacion.Size = size;
		this.TSSLEstacion.Text = "nn";
		this.TSSLEstacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLServidor.AutoSize = false;
		this.TSSLServidor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLServidor.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLServidor.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLUsuario.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLFecha.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLHora.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.TSSLEstado.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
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
		this.LBImpLog.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBImpLog = this.LBImpLog;
		location = new System.Drawing.Point(75, 53);
		lBImpLog.Location = location;
		this.LBImpLog.Name = "LBImpLog";
		System.Windows.Forms.ListBox lBImpLog2 = this.LBImpLog;
		size = new System.Drawing.Size(214, 95);
		lBImpLog2.Size = size;
		this.LBImpLog.TabIndex = 103;
		this.LBImpLog.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Panel4);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu33_Intercambios";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Importación y Exportación de Definiciones";
		this.Panel4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVImportaciones).EndInit();
		this.GBImportar.ResumeLayout(false);
		this.GBImportar.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExportaciones).EndInit();
		this.GBExportar.ResumeLayout(false);
		this.GBExportar.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Configuracion_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Intercambio de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Intercambio de Datos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb0 = MyProject.Forms.Menu00_Base.LWeb0.Text;
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			ruta = "c:\\nobel1.0\\data\\";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			ruta = "c:\\neolab2.0\\data\\";
		}
		sc = ";";
		sl = "\r\n";
		LeerAtributos(perfil);
		FijarColumnas();
		LeerElementos();
		LeerParametrizacion();
		if (Operators.CompareString(Strings.Mid(perfil, 29, 1), "1", TextCompare: false) == 0)
		{
			BImportar.Enabled = true;
		}
		else
		{
			BImportar.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 30, 1), "1", TextCompare: false) == 0)
		{
			BExportar.Enabled = true;
		}
		else
		{
			BExportar.Enabled = false;
		}
		CBOrigen.Text = "Portapapeles Web";
		CBDestino.Text = "Portapapeles Web";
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

	private void Intercambios_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void Refrescar()
	{
		LeerParametrizacion();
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
			TSMIIntercambios.Enabled = false;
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

	private void BImportar_Click(object sender, EventArgs e)
	{
		LBImpLog.Items.Clear();
		string text = "";
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[num].Cells[0].Value, true, TextCompare: false))
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += ", ";
					}
					text = Conversions.ToString(Operators.AddObject(text, DGVImportaciones.Rows[num].Cells[1].Value));
				}
				num++;
				num2 = num;
				num3 = 10;
			}
			while (num2 <= num3);
			BImportar.Enabled = false;
			bool flag = false;
			int num4 = 0;
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[0].Cells[0].Value, true, TextCompare: false))
			{
				if (Operators.CompareString(CBOrigen.Text, "Planilla Excel", TextCompare: false) == 0)
				{
					if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
					{
						MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						TBUbicacionO.Focus();
						return;
					}
					text = "La planilla Excel debe tener como estructura en 'Hoja1': \r1° columna: código de prestación (7 dígitos)\r2° columna: nombre de prestación";
					text += "\r\rproceder?";
					if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						int num5 = 0;
						int num6 = 0;
						string text2 = TBUbicacionO.Text + "\\" + TBNombreO.Text;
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
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								oleDbConnection3.Open();
								while (oleDbDataReader.Read())
								{
									string text4 = oleDbDataReader[0].ToString();
									string str = oleDbDataReader[1].ToString();
									string text5 = "";
									if (text4.Length != 7)
									{
										continue;
									}
									text5 = Conversions.ToInteger(Strings.Mid(text4, 3, 2)).ToString();
									string left = CodigoDe("examenesdefL", text4);
									if (Operators.CompareString(left, "", TextCompare: false) == 0)
									{
										str = Strings.Left(str, 50);
										sel = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, entrega, costoadj, plazo, aviso, parametros, elementos, tipo, prioridad, repetible) ";
										sel = sel + "VALUES ('" + text4 + "', '" + str + "', '" + Strings.Mid(str, 1, 5) + "', '" + str + "', '" + text4 + "', '" + text5 + "', '', '', '', 2, '', '', '', 1, 0, 1, 0, 0, 0, 0, 0, '', 0, 1, 10, 'P', 0, 1)";
										OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
										object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 1, 'Prestación', 1, 2, 1, 1, 1, '" + text4 + "', '" + str + "', '" + str + "', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000')";
										OleDbCommand oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 2, 'Resultado', 4, 2, 1, 0, 1, 'Numérico', '', '', 0, 1, 2, 1, '', '', '', '', '', '', 'normal    Verdana   1000')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 3, 'Unidad', 6, 2, 1, 0, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 4, 'Valor de Referencia', 7, 2, 1, 0, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 5, 'Método', 9, 2, 1, 0, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 6, 'Literal', 1, 1, 1, 0, 1, 'SubTítulo', 'Parámetro', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 7, 'Literal', 4, 1, 1, 0, 1, 'SubTítulo', 'Resultado', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 8, 'Literal', 6, 1, 1, 0, 1, 'SubTítulo', 'Unidad', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 9, 'Literal', 7, 1, 1, 0, 1, 'SubTítulo', 'Valor de Referencia', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4)";
										sel = sel + "VALUES ('" + text4 + "', 10, 'Literal', 9, 1, 1, 0, 1, 'SubTítulo', 'Método', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   0900')";
										oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
										objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
										num5++;
										num4 += 10;
										if (num4 == 110)
										{
											num4 = 10;
										}
										TSPB.Value = num4;
									}
								}
								oleDbConnection2.Close();
								oleDbConnection2.Close();
								TSPB.Value = 0;
							}
						}
						MessageBox.Show("fueron incorporados " + num5 + " registros", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						flag = true;
					}
				}
				if (Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb0;
				}
				if (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb;
				}
				if (((Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[0].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[0].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand4 = new OleDbCommand("DELETE FROM examenesdefL", oleDbConnection4);
					oleDbConnection4.Open();
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbCommand4 = new OleDbCommand("DELETE FROM examenesdetL", oleDbConnection4);
					objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbCommand4 = new OleDbCommand("DELETE FROM examenescosL", oleDbConnection4);
					objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbCommand4 = new OleDbCommand("DELETE FROM examenesgruL", oleDbConnection4);
					objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
					oleDbConnection4.Close();
					OleDbConnection oleDbConnection5 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection5);
					using (oleDbConnection5)
					{
						oleDbConnection5.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand5.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
							oleDbConnection6.Open();
							while (oleDbDataReader2.Read())
							{
								sel = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, columnas, tipo, prioridad, repetible, externalizable, controlable, recepcionable, desvalidable, factor, replicas) ";
								sel = sel + "VALUES ('" + oleDbDataReader2["codigo"].ToString() + "', '" + oleDbDataReader2["nombre"].ToString() + "', '" + oleDbDataReader2["sigla"].ToString() + "', '" + oleDbDataReader2["compacto"].ToString() + "', '" + oleDbDataReader2["generico"].ToString() + "', '" + oleDbDataReader2["seccion"].ToString() + "', '" + oleDbDataReader2["subseccion"].ToString() + "', ";
								sel = sel + "'" + oleDbDataReader2["categoria"].ToString() + "', '" + oleDbDataReader2["adjunto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["informe"])) + ", '" + oleDbDataReader2["asociado1"].ToString() + "', '" + oleDbDataReader2["asociado2"].ToString() + "', '" + oleDbDataReader2["muestra"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["habilitado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["derivado"])) + ", ";
								sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["valorizado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["restringido"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["desglosable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["comunicable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["entrega"])) + ", '" + oleDbDataReader2["plazo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["aviso"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["costoadj"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["parametros"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["elementos"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["columnas"])) + ", '" + oleDbDataReader2["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["prioridad"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["repetible"])) + ", ";
								sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["externalizable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["controlable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["recepcionable"])) + "," + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["desvalidable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["factor"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["replicas"])) + ")";
								OleDbCommand oleDbCommand6 = new OleDbCommand(sel, oleDbConnection6);
								object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection6.Close();
						}
					}
					OleDbConnection oleDbConnection7 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM examenesdetL", oleDbConnection7);
					using (oleDbConnection7)
					{
						oleDbConnection7.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand7.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
							oleDbConnection8.Open();
							while (oleDbDataReader3.Read())
							{
								sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, numero4, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, texto6, texto7, num3, num4, col, ajustex, ajustey, ";
								sel += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
								sel += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
								sel += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
								sel += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
								sel += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50) ";
								sel = sel + "VALUES ('" + oleDbDataReader3["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["elemento"])) + ", '" + oleDbDataReader3["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["posiciony"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["ingresox"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["ingresoy"])) + ", ";
								sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["pertenencia"])) + ", '" + oleDbDataReader3["texto1"].ToString() + "', '" + oleDbDataReader3["texto2"].ToString() + "', '" + oleDbDataReader3["texto3"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero1"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero2"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero3"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["numero4"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"])) + ", ";
								sel = sel + "'" + oleDbDataReader3["txt1"].ToString() + "', '" + oleDbDataReader3["txt2"].ToString() + "', '" + oleDbDataReader3["txt3"].ToString() + "', '" + oleDbDataReader3["txt4"].ToString() + "', '" + oleDbDataReader3["num1"].ToString() + "', '" + oleDbDataReader3["num2"].ToString() + "', '" + oleDbDataReader3["texto4"].ToString() + "', '" + oleDbDataReader3["texto5"].ToString() + "', '" + oleDbDataReader3["texto6"].ToString() + "', '" + oleDbDataReader3["texto7"].ToString() + "', '" + oleDbDataReader3["num3"].ToString() + "', '" + oleDbDataReader3["num4"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["col"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["ajustey"])) + ", '";
								sel = sel + oleDbDataReader3["predef1"].ToString() + "', '" + oleDbDataReader3["predef2"].ToString() + "', '" + oleDbDataReader3["predef3"].ToString() + "', '" + oleDbDataReader3["predef4"].ToString() + "', '" + oleDbDataReader3["predef5"].ToString() + "', '" + oleDbDataReader3["predef6"].ToString() + "', '" + oleDbDataReader3["predef7"].ToString() + "', '" + oleDbDataReader3["predef8"].ToString() + "', '" + oleDbDataReader3["predef9"].ToString() + "', '" + oleDbDataReader3["predef10"].ToString() + "', '";
								sel = sel + oleDbDataReader3["predef11"].ToString() + "', '" + oleDbDataReader3["predef12"].ToString() + "', '" + oleDbDataReader3["predef13"].ToString() + "', '" + oleDbDataReader3["predef14"].ToString() + "', '" + oleDbDataReader3["predef15"].ToString() + "', '" + oleDbDataReader3["predef16"].ToString() + "', '" + oleDbDataReader3["predef17"].ToString() + "', '" + oleDbDataReader3["predef18"].ToString() + "', '" + oleDbDataReader3["predef19"].ToString() + "', '" + oleDbDataReader3["predef20"].ToString() + "', '";
								sel = sel + oleDbDataReader3["predef21"].ToString() + "', '" + oleDbDataReader3["predef22"].ToString() + "', '" + oleDbDataReader3["predef23"].ToString() + "', '" + oleDbDataReader3["predef24"].ToString() + "', '" + oleDbDataReader3["predef25"].ToString() + "', '" + oleDbDataReader3["predef26"].ToString() + "', '" + oleDbDataReader3["predef27"].ToString() + "', '" + oleDbDataReader3["predef28"].ToString() + "', '" + oleDbDataReader3["predef29"].ToString() + "', '" + oleDbDataReader3["predef30"].ToString() + "', '";
								sel = sel + oleDbDataReader3["predef31"].ToString() + "', '" + oleDbDataReader3["predef32"].ToString() + "', '" + oleDbDataReader3["predef33"].ToString() + "', '" + oleDbDataReader3["predef34"].ToString() + "', '" + oleDbDataReader3["predef35"].ToString() + "', '" + oleDbDataReader3["predef36"].ToString() + "', '" + oleDbDataReader3["predef37"].ToString() + "', '" + oleDbDataReader3["predef38"].ToString() + "', '" + oleDbDataReader3["predef39"].ToString() + "', '" + oleDbDataReader3["predef40"].ToString() + "', '";
								sel = sel + oleDbDataReader3["predef41"].ToString() + "', '" + oleDbDataReader3["predef42"].ToString() + "', '" + oleDbDataReader3["predef43"].ToString() + "', '" + oleDbDataReader3["predef44"].ToString() + "', '" + oleDbDataReader3["predef45"].ToString() + "', '" + oleDbDataReader3["predef46"].ToString() + "', '" + oleDbDataReader3["predef47"].ToString() + "', '" + oleDbDataReader3["predef48"].ToString() + "', '" + oleDbDataReader3["predef49"].ToString() + "', '" + oleDbDataReader3["predef50"].ToString() + "')";
								OleDbCommand oleDbCommand8 = new OleDbCommand(sel, oleDbConnection8);
								object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand8.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection8.Close();
						}
					}
					OleDbConnection oleDbConnection9 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM examenescosL", oleDbConnection9);
					using (oleDbConnection9)
					{
						oleDbConnection9.Open();
						OleDbDataReader oleDbDataReader4 = oleDbCommand9.ExecuteReader();
						if (oleDbDataReader4.HasRows)
						{
							OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
							oleDbConnection10.Open();
							while (oleDbDataReader4.Read())
							{
								sel = "INSERT INTO examenescosL (codigo, lista, valor) ";
								sel = sel + "VALUES ('" + oleDbDataReader4["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["lista"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["valor"])) + " )";
								OleDbCommand oleDbCommand10 = new OleDbCommand(sel, oleDbConnection10);
								object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection10.Close();
						}
					}
					OleDbConnection oleDbConnection11 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM examenesgruL", oleDbConnection11);
					using (oleDbConnection11)
					{
						oleDbConnection11.Open();
						OleDbDataReader oleDbDataReader5 = oleDbCommand11.ExecuteReader();
						if (oleDbDataReader5.HasRows)
						{
							string text6 = "";
							OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
							oleDbConnection12.Open();
							while (oleDbDataReader5.Read())
							{
								sel = "INSERT INTO examenesgruL (codigo, nombre, habilitado, ";
								sel += "codigo1, codigo2, codigo3, codigo4, codigo5, codigo6, codigo7, codigo8, codigo9, codigo10, ";
								sel += "codigo11, codigo12, codigo13, codigo14, codigo15, codigo16, codigo17, codigo18, codigo19, codigo20, ";
								sel += "codigo21, codigo22, codigo23, codigo24, codigo25, codigo26, codigo27, codigo28, codigo29, codigo30, ";
								sel += "codigo31, codigo32, codigo33, codigo34, codigo35, codigo36, codigo37, codigo38, codigo39, codigo40, ";
								sel += "codigo41, codigo42, codigo43, codigo44, codigo45, codigo46, codigo47, codigo48, codigo49, codigo50) ";
								sel = sel + "VALUES ('" + oleDbDataReader5["codigo"].ToString() + "', '" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader5["nombre"])) + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader5["habilitado"]));
								int num7 = 0;
								int num8;
								do
								{
									sel = sel + ", '" + oleDbDataReader5[num7 + 3].ToString() + "'";
									num7++;
									num8 = num7;
									num3 = 49;
								}
								while (num8 <= num3);
								sel += ")";
								OleDbCommand oleDbCommand12 = new OleDbCommand(sel, oleDbConnection12);
								object objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand12.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection12.Close();
						}
					}
					flag = true;
				}
				if (Operators.CompareString(CBOrigen.Text, "Carpeta Web", TextCompare: false) == 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[0].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[0].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand13 = new OleDbCommand("DELETE FROM examenesdefL", oleDbConnection13);
					oleDbConnection13.Open();
					object objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
					oleDbCommand13 = new OleDbCommand("DELETE FROM examenesdetL", oleDbConnection13);
					objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
					oleDbCommand13 = new OleDbCommand("DELETE FROM examenescosL", oleDbConnection13);
					objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
					oleDbCommand13 = new OleDbCommand("DELETE FROM examenesgruL", oleDbConnection13);
					objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand13.ExecuteScalar());
					oleDbConnection13.Close();
					OleDbConnection oleDbConnection14 = new OleDbConnection(servidorlab);
					oleDbConnection14.Open();
					string[] array = default;
					int num9 = Information.UBound(array);
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num3 = num9;
						if (num11 > num3)
						{
							break;
						}
						string[] array2 = array[num10].Split(';');
						sel = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, columnas, tipo, prioridad, repetible, externalizable, controlable, recepcionable, desvalidable, factor, replicas) ";
						sel = sel + "VALUES ('" + array2[0] + "', '" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', ";
						sel = sel + "'" + array2[7] + "', '" + array2[8] + "', " + array2[9] + ", '" + array2[10] + "', '" + array2[11] + "', '" + array2[12] + "', " + array2[13] + ", " + array2[14] + ", ";
						sel = sel + array2[15] + ", " + array2[16] + ", " + array2[17] + ", " + array2[18] + ", " + array2[19] + ", '" + array2[20] + "', " + array2[21] + ", " + array2[22] + ", " + array2[23] + ", " + array2[24] + ", " + array2[25] + ", '" + array2[26] + "', " + array2[27] + ", " + array2[28] + ", ";
						sel = sel + array2[29] + ", " + array2[30] + ", " + array2[31] + ", " + array2[32] + ", " + array2[33] + ", " + array2[34] + ")";
						OleDbCommand oleDbCommand14 = new OleDbCommand(sel, oleDbConnection14);
						object objectValue9 = RuntimeHelpers.GetObjectValue(oleDbCommand14.ExecuteScalar());
						num4 += 10;
						if (num4 == 110)
						{
							num4 = 10;
						}
						TSPB.Value = num4;
						num10++;
					}
					oleDbConnection14.Close();
					OleDbConnection oleDbConnection15 = new OleDbConnection(servidorlab);
					oleDbConnection15.Open();
					int num12 = Information.UBound(array);
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						num3 = num12;
						if (num14 > num3)
						{
							break;
						}
						string[] array3 = array[num13].Split(';');
						sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, numero4, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, texto6, texto7, num3, num4, col, ajustex, ajustey, ";
						sel += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
						sel += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
						sel += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
						sel += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
						sel += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50) ";
						sel = sel + "VALUES ('" + array3[0] + "', " + array3[1] + ", '" + array3[2] + "', " + array3[3] + ", " + array3[4] + ", " + array3[5] + ", " + array3[6] + ", ";
						sel = sel + array3[7] + ", '" + array3[8] + "', '" + array3[9] + "', '" + array3[10] + "', " + array3[11] + ", " + array3[12] + ", " + array3[13] + ", " + array3[14] + ", " + array3[15] + ", ";
						sel = sel + "'" + array3[16] + "', '" + array3[17] + "', '" + array3[18] + "', '" + array3[19] + "', '" + array3[20] + "', '" + array3[21] + "', '" + array3[22] + "', '" + array3[23] + "', '" + array3[24] + "', '" + array3[25] + "', '" + array3[26] + "', '" + array3[27] + "', " + array3[28] + ", " + array3[29] + ", " + array3[30] + ", '";
						sel = sel + array3[31] + "', '" + array3[32] + "', '" + array3[33] + "', '" + array3[34] + "', '" + array3[35] + "', '" + array3[36] + "', '" + array3[37] + "', '" + array3[38] + "', '" + array3[39] + "', '" + array3[40] + "', '";
						sel = sel + array3[41] + "', '" + array3[42] + "', '" + array3[43] + "', '" + array3[44] + "', '" + array3[45] + "', '" + array3[46] + "', '" + array3[47] + "', '" + array3[48] + "', '" + array3[49] + "', '" + array3[50] + "', '";
						sel = sel + array3[51] + "', '" + array3[52] + "', '" + array3[53] + "', '" + array3[54] + "', '" + array3[55] + "', '" + array3[56] + "', '" + array3[57] + "', '" + array3[58] + "', '" + array3[59] + "', '" + array3[60] + "', '";
						sel = sel + array3[61] + "', '" + array3[62] + "', '" + array3[63] + "', '" + array3[64] + "', '" + array3[65] + "', '" + array3[66] + "', '" + array3[67] + "', '" + array3[68] + "', '" + array3[69] + "', '" + array3[70] + "', '";
						sel = sel + array3[71] + "', '" + array3[72] + "', '" + array3[73] + "', '" + array3[74] + "', '" + array3[75] + "', '" + array3[76] + "', '" + array3[77] + "', '" + array3[78] + "', '" + array3[79] + "', '" + array3[80] + "')";
						OleDbCommand oleDbCommand15 = new OleDbCommand(sel, oleDbConnection15);
						object objectValue10 = RuntimeHelpers.GetObjectValue(oleDbCommand15.ExecuteScalar());
						num4 += 10;
						if (num4 == 110)
						{
							num4 = 10;
						}
						TSPB.Value = num4;
						num13++;
					}
					oleDbConnection15.Close();
					OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
					oleDbConnection16.Open();
					int num15 = Information.UBound(array);
					int num16 = 0;
					while (true)
					{
						int num17 = num16;
						num3 = num15;
						if (num17 > num3)
						{
							break;
						}
						string[] array4 = array[num16].Split(';');
						sel = "INSERT INTO examenescosL (codigo, lista, valor) ";
						sel = sel + "VALUES ('" + array4[0] + "', " + array4[1] + ", " + array4[2] + " )";
						OleDbCommand oleDbCommand16 = new OleDbCommand(sel, oleDbConnection16);
						object objectValue11 = RuntimeHelpers.GetObjectValue(oleDbCommand16.ExecuteScalar());
						num4 += 10;
						if (num4 == 110)
						{
							num4 = 10;
						}
						TSPB.Value = num4;
						num16++;
					}
					oleDbConnection16.Close();
					OleDbConnection oleDbConnection17 = new OleDbConnection(servidorlab);
					oleDbConnection17.Open();
					int num18 = Information.UBound(array);
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						num3 = num18;
						if (num20 > num3)
						{
							break;
						}
						string[] array5 = array[num19].Split(';');
						sel = "INSERT INTO examenesgruL (codigo, nombre, habilitado, ";
						sel += "codigo1, codigo2, codigo3, codigo4, codigo5, codigo6, codigo7, codigo8, codigo9, codigo10, ";
						sel += "codigo11, codigo12, codigo13, codigo14, codigo15, codigo16, codigo17, codigo18, codigo19, codigo20, ";
						sel += "codigo21, codigo22, codigo23, codigo24, codigo25, codigo26, codigo27, codigo28, codigo29, codigo30, ";
						sel += "codigo31, codigo32, codigo33, codigo34, codigo35, codigo36, codigo37, codigo38, codigo39, codigo40, ";
						sel += "codigo41, codigo42, codigo43, codigo44, codigo45, codigo46, codigo47, codigo48, codigo49, codigo50) ";
						sel = sel + "VALUES ('" + array5[0] + "', '" + array5[1] + "', " + array5[2] + ", '";
						sel = sel + array5[3] + "', '" + array5[4] + "', '" + array5[5] + "', '" + array5[6] + "', '" + array5[7] + "', '" + array5[8] + "', '" + array5[9] + "', '" + array5[10] + "', '" + array5[11] + "', '" + array5[12] + "', '";
						sel = sel + array5[13] + "', '" + array5[14] + "', '" + array5[15] + "', '" + array5[16] + "', '" + array5[17] + "', '" + array5[18] + "', '" + array5[19] + "', '" + array5[20] + "', '" + array5[21] + "', '" + array5[22] + "', '";
						sel = sel + array5[23] + "', '" + array5[24] + "', '" + array5[25] + "', '" + array5[26] + "', '" + array5[27] + "', '" + array5[28] + "', '" + array5[29] + "', '" + array5[30] + "', '" + array5[31] + "', '" + array5[32] + "', '";
						sel = sel + array5[33] + "', '" + array5[34] + "', '" + array5[35] + "', '" + array5[36] + "', '" + array5[37] + "', '" + array5[38] + "', '" + array5[39] + "', '" + array5[40] + "', '" + array5[41] + "', '" + array5[42] + "', '";
						sel = sel + array5[43] + "', '" + array5[44] + "', '" + array5[45] + "', '" + array5[46] + "', '" + array5[47] + "', '" + array5[48] + "', '" + array5[49] + "', '" + array5[50] + "', '" + array5[51] + "', '" + array5[52] + "')";
						OleDbCommand oleDbCommand17 = new OleDbCommand(sel, oleDbConnection17);
						object objectValue12 = RuntimeHelpers.GetObjectValue(oleDbCommand17.ExecuteScalar());
						num4 += 10;
						if (num4 == 110)
						{
							num4 = 10;
						}
						TSPB.Value = num4;
						num19++;
					}
					oleDbConnection17.Close();
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[1].Cells[0].Value, true, TextCompare: false) && Operators.CompareString(CBOrigen.Text, "Planilla Excel", TextCompare: false) == 0)
			{
				if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBUbicacionO.Focus();
					return;
				}
				if (Operators.CompareString(CBFormato.Text, "", TextCompare: false) == 0)
				{
					CBFormato.Text = "Nombres + Apellidos";
				}
				text = "La planilla Excel debe tener como estructura en 'Hoja1': \r2° columna: cédula\r3° columna: nombre completo\r5° columna: fecha de nacimiento\r6° columna: edad\r4° columna: fono\r9° columna: dirección";
				text += "\r\rproceder?";
				if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					int num21 = 0;
					int num22 = 0;
					string text7 = TBUbicacionO.Text + "\\" + TBNombreO.Text;
					string text8 = "hoja1";
					string connectionString2 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text7 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
					OleDbConnection oleDbConnection18 = new OleDbConnection(connectionString2);
					OleDbCommand oleDbCommand18 = new OleDbCommand("SELECT * FROM [" + text8 + "$]", oleDbConnection18);
					using (oleDbConnection18)
					{
						oleDbConnection18.Open();
						OleDbDataReader oleDbDataReader6 = oleDbCommand18.ExecuteReader();
						if (oleDbDataReader6.HasRows)
						{
							OleDbConnection oleDbConnection19 = new OleDbConnection(servidorlab);
							oleDbConnection19.Open();
							while (oleDbDataReader6.Read())
							{
								string txt = oleDbDataReader6[1].ToString();
								txt = Class4.RutconFormato(txt);
								string text9 = oleDbDataReader6[2].ToString();
								string text10 = oleDbDataReader6[4].ToString();
								string text11 = oleDbDataReader6[5].ToString();
								string text12 = "";
								int length = text9.Length;
								int num23 = 1;
								while (true)
								{
									int num24 = num23;
									num3 = length;
									if (num24 > num3)
									{
										break;
									}
									if (Operators.CompareString(Strings.Mid(text9, num23, 1), " ", TextCompare: false) == 0)
									{
										if (Operators.CompareString(Strings.Mid(text9, num23 - 1, 1), "A", TextCompare: false) == 0)
										{
											text12 = "F";
										}
										if (Operators.CompareString(Strings.Mid(text9, num23 - 1, 1), "O", TextCompare: false) == 0)
										{
											text12 = "M";
										}
										break;
									}
									num23++;
								}
								string text13 = oleDbDataReader6[3].ToString();
								string text14 = oleDbDataReader6[8].ToString();
								bool flag2 = false;
								if ((Operators.CompareString(txt, "", TextCompare: false) == 0) | (Operators.CompareString(txt, "0", TextCompare: false) == 0))
								{
									flag2 = true;
								}
								else if (!ExisteCedula(txt))
								{
									flag2 = true;
								}
								if (flag2)
								{
									int num25 = SgteId();
									string text15 = "";
									if (Information.IsDate(text10))
									{
										DateTime dateTime = Conversions.ToDate(text10);
										text15 = Strings.Format(dateTime.Day, "00") + "." + Strings.Format(dateTime.Month, "00") + "." + Strings.Format(dateTime.Year, "0000");
										if ((dateTime.Year < 1900) & (Operators.CompareString(text11, "", TextCompare: false) != 0))
										{
											text15 = "";
										}
									}
									text9 = Class4.NombreFiltrado(Strings.Left(text9, 50));
									if (Operators.CompareString(txt, "0", TextCompare: false) == 0)
									{
										txt = "";
									}
									string text16 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									sel = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									sel = sel + "VALUES (" + Conversions.ToString(num25) + ", '" + txt + "', '" + text9 + "', '" + text12 + "', '" + text15 + "', '" + text11 + "', '" + text13 + "', '" + text14 + "', '', '', '', '" + text16 + "')";
									OleDbCommand oleDbCommand19 = new OleDbCommand(sel, oleDbConnection19);
									object objectValue13 = RuntimeHelpers.GetObjectValue(oleDbCommand19.ExecuteScalar());
									num4 += 10;
									if (num4 == 110)
									{
										num4 = 10;
									}
									TSPB.Value = num4;
									num21++;
								}
								num22++;
							}
							oleDbConnection19.Close();
						}
					}
					MessageBox.Show("de " + num22 + " registros encontrados fueron incorporados " + num21 + " pacientes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[4].Cells[0].Value, true, TextCompare: false))
			{
				if (Operators.CompareString(CBOrigen.Text, "Planilla Excel", TextCompare: false) == 0)
				{
					if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
					{
						MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						TBUbicacionO.Focus();
						return;
					}
					text = "La planilla Excel debe tener como estructura en 'Hoja1': \r1° columna: código\r2° columna: nombre";
					text += "\r\rproceder?";
					if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						int num26 = 0;
						int num27 = 0;
						string text17 = TBUbicacionO.Text + "\\" + TBNombreO.Text;
						string text18 = "hoja1";
						string connectionString3 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text17 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
						OleDbConnection oleDbConnection20 = new OleDbConnection(connectionString3);
						OleDbCommand oleDbCommand20 = new OleDbCommand("SELECT * FROM [" + text18 + "$]", oleDbConnection20);
						using (oleDbConnection20)
						{
							oleDbConnection20.Open();
							OleDbDataReader oleDbDataReader7 = oleDbCommand20.ExecuteReader();
							if (oleDbDataReader7.HasRows)
							{
								OleDbConnection oleDbConnection21 = new OleDbConnection(servidorlab);
								oleDbConnection21.Open();
								while (oleDbDataReader7.Read())
								{
									string text19 = oleDbDataReader7[0].ToString();
									string text20 = oleDbDataReader7[1].ToString();
									sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) ";
									sel = sel + "VALUES (2, '" + text19 + "', '" + text20 + "', '', '', 1, 0)";
									OleDbCommand oleDbCommand21 = new OleDbCommand(sel, oleDbConnection21);
									object objectValue14 = RuntimeHelpers.GetObjectValue(oleDbCommand21.ExecuteScalar());
									num4 += 10;
									if (num4 == 110)
									{
										num4 = 10;
									}
									TSPB.Value = num4;
									num27++;
								}
								oleDbConnection21.Close();
							}
						}
						flag = true;
					}
				}
				if (Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb0;
				}
				if (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb;
				}
				if (((Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[4].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[4].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection22 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand22 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 2", oleDbConnection22);
					oleDbConnection22.Open();
					object objectValue15 = RuntimeHelpers.GetObjectValue(oleDbCommand22.ExecuteScalar());
					oleDbConnection22.Close();
					OleDbConnection oleDbConnection23 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand23 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2", oleDbConnection23);
					using (oleDbConnection23)
					{
						oleDbConnection23.Open();
						OleDbDataReader oleDbDataReader8 = oleDbCommand23.ExecuteReader();
						if (oleDbDataReader8.HasRows)
						{
							OleDbConnection oleDbConnection24 = new OleDbConnection(servidorlab);
							oleDbConnection24.Open();
							while (oleDbDataReader8.Read())
							{
								sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto) ";
								sel = sel + "VALUES ( 2, '" + oleDbDataReader8["codigo"].ToString() + "', '" + oleDbDataReader8["nombre"].ToString() + "', '" + oleDbDataReader8["sigla"].ToString() + "', '" + oleDbDataReader8["compacto"].ToString() + "' )";
								OleDbCommand oleDbCommand24 = new OleDbCommand(sel, oleDbConnection24);
								object objectValue16 = RuntimeHelpers.GetObjectValue(oleDbCommand24.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection24.Close();
						}
					}
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[5].Cells[0].Value, true, TextCompare: false))
			{
				if (Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb0;
				}
				if (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb;
				}
				if (((Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[5].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[5].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection25 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand25 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 4", oleDbConnection25);
					oleDbConnection25.Open();
					object objectValue17 = RuntimeHelpers.GetObjectValue(oleDbCommand25.ExecuteScalar());
					oleDbConnection25.Close();
					OleDbConnection oleDbConnection26 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand26 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4", oleDbConnection26);
					using (oleDbConnection26)
					{
						oleDbConnection26.Open();
						OleDbDataReader oleDbDataReader9 = oleDbCommand26.ExecuteReader();
						if (oleDbDataReader9.HasRows)
						{
							OleDbConnection oleDbConnection27 = new OleDbConnection(servidorlab);
							oleDbConnection27.Open();
							while (oleDbDataReader9.Read())
							{
								sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, inicial, cupo, formato) ";
								sel = sel + "VALUES ( 4, '" + oleDbDataReader9["codigo"].ToString() + "', '" + oleDbDataReader9["nombre"].ToString() + "', '" + oleDbDataReader9["sigla"].ToString() + "', '" + oleDbDataReader9["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader9["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader9["cupo"])) + ", '" + oleDbDataReader9["formato"].ToString() + "' )";
								OleDbCommand oleDbCommand27 = new OleDbCommand(sel, oleDbConnection27);
								object objectValue18 = RuntimeHelpers.GetObjectValue(oleDbCommand27.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection27.Close();
						}
					}
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[8].Cells[0].Value, true, TextCompare: false))
			{
				if (Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb0;
				}
				if (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb;
				}
				if (((Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[8].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[8].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection28 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand28 = new OleDbCommand("DELETE FROM elementosinfL WHERE (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection28);
					oleDbConnection28.Open();
					object objectValue19 = RuntimeHelpers.GetObjectValue(oleDbCommand28.ExecuteScalar());
					oleDbCommand28 = new OleDbCommand("DELETE FROM formatosL", oleDbConnection28);
					objectValue19 = RuntimeHelpers.GetObjectValue(oleDbCommand28.ExecuteScalar());
					oleDbConnection28.Close();
					OleDbConnection oleDbConnection29 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand29 = new OleDbCommand("SELECT * FROM elementosinfL WHERE (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection29);
					using (oleDbConnection29)
					{
						oleDbConnection29.Open();
						OleDbDataReader oleDbDataReader10 = oleDbCommand29.ExecuteReader();
						if (oleDbDataReader10.HasRows)
						{
							OleDbConnection oleDbConnection30 = new OleDbConnection(servidorlab);
							oleDbConnection30.Open();
							while (oleDbDataReader10.Read())
							{
								sel = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) ";
								sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["conjunto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["elemento"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["numero"])) + ", '" + oleDbDataReader10["nombre"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["posiciony"])) + ", '" + oleDbDataReader10["seccion"].ToString() + "', '" + oleDbDataReader10["tipo"].ToString() + "', ";
								sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["habilitado"])) + ", '" + oleDbDataReader10["formato"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader10["ajustey"])) + ", '" + oleDbDataReader10["contenido"].ToString() + "', '" + oleDbDataReader10["ubicacion"].ToString() + "')";
								OleDbCommand oleDbCommand30 = new OleDbCommand(sel, oleDbConnection30);
								object objectValue20 = RuntimeHelpers.GetObjectValue(oleDbCommand30.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection30.Close();
						}
					}
					OleDbConnection oleDbConnection31 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand31 = new OleDbCommand("SELECT * FROM formatosL", oleDbConnection31);
					using (oleDbConnection31)
					{
						oleDbConnection31.Open();
						OleDbDataReader oleDbDataReader11 = oleDbCommand31.ExecuteReader();
						if (oleDbDataReader11.HasRows)
						{
							OleDbConnection oleDbConnection32 = new OleDbConnection(servidorlab);
							oleDbConnection32.Open();
							while (oleDbDataReader11.Read())
							{
								sel = "INSERT INTO formatosL (numero, tipo) ";
								sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader11["numero"])) + ", '" + oleDbDataReader11["tipo"].ToString() + "')";
								OleDbCommand oleDbCommand32 = new OleDbCommand(sel, oleDbConnection32);
								object objectValue21 = RuntimeHelpers.GetObjectValue(oleDbCommand32.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection32.Close();
						}
					}
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[9].Cells[0].Value, true, TextCompare: false))
			{
				if (Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb0;
				}
				if (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)
				{
					servidorwebD = servidorweb;
				}
				if (((Operators.CompareString(CBOrigen.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBOrigen.Text, "Base de Datos Web", TextCompare: false) == 0)) && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("traer definiciones de ", DGVImportaciones.Rows[9].Cells[1].Value), " desde "), CBOrigen.Text), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("la definición actual de ", DGVImportaciones.Rows[9].Cells[1].Value), " será reemplazada definitivamente!. Proceder?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					OleDbConnection oleDbConnection33 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand33 = new OleDbCommand("DELETE FROM elementosinfL WHERE seccion= 'B'", oleDbConnection33);
					oleDbConnection33.Open();
					object objectValue22 = RuntimeHelpers.GetObjectValue(oleDbCommand33.ExecuteScalar());
					oleDbConnection33.Close();
					OleDbConnection oleDbConnection34 = new OleDbConnection(servidorwebD);
					OleDbCommand oleDbCommand34 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B'", oleDbConnection34);
					using (oleDbConnection34)
					{
						oleDbConnection34.Open();
						OleDbDataReader oleDbDataReader12 = oleDbCommand34.ExecuteReader();
						if (oleDbDataReader12.HasRows)
						{
							OleDbConnection oleDbConnection35 = new OleDbConnection(servidorlab);
							oleDbConnection35.Open();
							while (oleDbDataReader12.Read())
							{
								sel = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) ";
								sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["conjunto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["elemento"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["numero"])) + ", '" + oleDbDataReader12["nombre"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["posiciony"])) + ", '" + oleDbDataReader12["seccion"].ToString() + "', '" + oleDbDataReader12["tipo"].ToString() + "', ";
								sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["habilitado"])) + ", '" + oleDbDataReader12["formato"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader12["ajustey"])) + ", '" + oleDbDataReader12["contenido"].ToString() + "', '" + oleDbDataReader12["ubicacion"].ToString() + "')";
								OleDbCommand oleDbCommand35 = new OleDbCommand(sel, oleDbConnection35);
								object objectValue23 = RuntimeHelpers.GetObjectValue(oleDbCommand35.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
							}
							oleDbConnection35.Close();
						}
					}
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[6].Cells[0].Value, true, TextCompare: false) && Operators.CompareString(CBOrigen.Text, "Planilla Excel", TextCompare: false) == 0)
			{
				if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBUbicacionO.Focus();
					return;
				}
				text = "La planilla Excel debe tener como estructura en 'Hoja1': \r1° columna: código\r2° columna: nombre";
				text += "\r\rproceder?";
				if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					int num28 = 0;
					int num29 = 0;
					string text21 = TBUbicacionO.Text + "\\" + TBNombreO.Text;
					string text22 = "hoja1";
					string connectionString4 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text21 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
					OleDbConnection oleDbConnection36 = new OleDbConnection(connectionString4);
					OleDbCommand oleDbCommand36 = new OleDbCommand("SELECT * FROM [" + text22 + "$]", oleDbConnection36);
					using (oleDbConnection36)
					{
						oleDbConnection36.Open();
						OleDbDataReader oleDbDataReader13 = oleDbCommand36.ExecuteReader();
						if (oleDbDataReader13.HasRows)
						{
							OleDbConnection oleDbConnection37 = new OleDbConnection(servidorlab);
							oleDbConnection37.Open();
							while (oleDbDataReader13.Read())
							{
								string text23 = oleDbDataReader13[0].ToString();
								string text24 = oleDbDataReader13[1].ToString();
								if (Versioned.IsNumeric(text23))
								{
									text23 = Conversions.ToInteger(text23).ToString("00000");
								}
								sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) ";
								sel = sel + "VALUES (7, '" + text23 + "', '" + text24 + "', '', '', 1, 0)";
								OleDbCommand oleDbCommand37 = new OleDbCommand(sel, oleDbConnection37);
								object objectValue24 = RuntimeHelpers.GetObjectValue(oleDbCommand37.ExecuteScalar());
								num4 += 10;
								if (num4 == 110)
								{
									num4 = 10;
								}
								TSPB.Value = num4;
								num29++;
							}
							oleDbConnection37.Close();
						}
					}
					flag = true;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[11].Cells[0].Value, true, TextCompare: false) && Operators.CompareString(CBOrigen.Text, "Planilla Excel", TextCompare: false) == 0)
			{
				if ((Operators.CompareString(TBNombreO.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBUbicacionO.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("falta indicar archivo de origen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBUbicacionO.Focus();
					return;
				}
				text = "La planilla Excel debe tener como estructura en 'Hoja1': \r1° columna: orden\r2° columna: fecha de atención\r3° columna: rut\r4° columna: dígito verificador\r5° columna: fecha de nacimiento\r6° columna: edad\r7° columna: sexo\r8° columna: nombre ...";
				text += "\r\rproceder?";
				if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					int num30 = 0;
					string text25 = TBUbicacionO.Text + "\\" + TBNombreO.Text;
					string text26 = "hoja1";
					string connectionString5 = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text25 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
					OleDbConnection oleDbConnection38 = new OleDbConnection(connectionString5);
					OleDbCommand oleDbCommand38 = new OleDbCommand("SELECT * FROM [" + text26 + "$]", oleDbConnection38);
					using (oleDbConnection38)
					{
						oleDbConnection38.Open();
						OleDbDataReader oleDbDataReader14 = oleDbCommand38.ExecuteReader();
						if (oleDbDataReader14.HasRows)
						{
							OleDbConnection oleDbConnection39 = new OleDbConnection(servidorlab);
							oleDbConnection39.Open();
							while (oleDbDataReader14.Read())
							{
								string text27 = oleDbDataReader14[7].ToString();
								string txt2 = oleDbDataReader14[2].ToString() + oleDbDataReader14[3].ToString();
								txt2 = Class4.RutconFormato(txt2);
								string str2 = oleDbDataReader14[4].ToString();
								str2 = Strings.Mid(str2, 1, 2) + "." + Strings.Mid(str2, 4, 2) + "." + Strings.Mid(str2, 7, 4);
								string text28 = oleDbDataReader14[6].ToString();
								if (Operators.CompareString(text28, "1", TextCompare: false) == 0)
								{
									text28 = "Masculino";
								}
								if (Operators.CompareString(text28, "2", TextCompare: false) == 0)
								{
									text28 = "Femenino";
								}
								string text29 = oleDbDataReader14[5].ToString();
								if (Information.IsDate(str2))
								{
									text29 = Class4.EdadActual(str2);
								}
								int num31 = IdDe("cedula", txt2);
								string text30 = "01";
								if (num31 == 0)
								{
									num31 = SiguienteCorrelativo("paciente", 0, 0, 0, text30);
									string text31 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
									if (mayusculas)
									{
										text27 = text27.ToUpper();
									}
									OleDbConnection oleDbConnection40 = new OleDbConnection(servidorlab);
									string text32 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
									text32 = text32 + "VALUES (" + Conversions.ToString(num31) + ", '" + txt2 + "', '" + text27 + "', '" + text28 + "', '" + str2 + "', '" + text29 + "', '', '', '', '', '', '" + text31 + "')";
									OleDbCommand oleDbCommand39 = new OleDbCommand(text32, oleDbConnection40);
									oleDbConnection40.Open();
									object objectValue25 = RuntimeHelpers.GetObjectValue(oleDbCommand39.ExecuteScalar());
									oleDbConnection40.Close();
								}
								else
								{
									if (mayusculas)
									{
										text27 = text27.ToUpper();
									}
									OleDbConnection oleDbConnection41 = new OleDbConnection(servidorlab);
									string cmdText = "UPDATE pacientesL SET nombre= '" + text27 + "', cedula= '" + txt2 + "', sexo= '" + text28 + "', fnacimiento= '" + str2 + "', edad= '" + text29 + "' WHERE id= " + Conversions.ToString(num31);
									OleDbCommand oleDbCommand40 = new OleDbCommand(cmdText, oleDbConnection41);
									oleDbConnection41.Open();
									object objectValue26 = RuntimeHelpers.GetObjectValue(oleDbCommand40.ExecuteScalar());
									oleDbConnection41.Close();
								}
								int num32 = Conversions.ToInteger(oleDbDataReader14[0].ToString());
								num32 *= -1;
								string str3 = oleDbDataReader14[1].ToString();
								str3 = Strings.Mid(str3, 1, 2) + "." + Strings.Mid(str3, 4, 2) + "." + Strings.Mid(str3, 7, 4);
								int num33 = Conversions.ToInteger(Strings.Mid(str3, 7, 4)) * 10000 + Conversions.ToInteger(Strings.Mid(str3, 4, 2)) * 100 + Conversions.ToInteger(Strings.Mid(str3, 1, 2));
								int num34 = 0;
								int num35 = 0;
								int num36 = 0;
								int num37 = 0;
								int num38 = 0;
								int num39 = 0;
								int num40 = 0;
								int num41 = 0;
								int num42 = 0;
								int num43 = 0;
								num34 = num32;
								num43 = num32;
								num35 = num32;
								string text33 = Strings.Mid(str3, 7, 4) + Strings.Mid(str3, 4, 2);
								string text34 = Strings.Left(text33, 4);
								if (!volumen | (volumen & dual & (Operators.CompareString(text34, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
								{
									text34 = "";
								}
								if (!ExisteOrden(Conversions.ToDate(str3), num32))
								{
									int num44 = num33;
									string text35 = Strings.Format(DateTime.Now.Hour, "00") + ":" + Strings.Format(DateTime.Now.Minute, "00");
									string text36 = Strings.Format(num33);
									string str4 = text35;
									string text37 = Strings.Format(num33);
									string str5 = text35;
									string text38 = Strings.Mid(text35, 1, 2) + Strings.Mid(text35, 4, 2) + text36 + Strings.Mid(str4, 1, 2) + Strings.Mid(str4, 4, 2) + text37 + Strings.Mid(str5, 1, 2) + Strings.Mid(str5, 4, 2);
									int num45 = Conversions.ToInteger(Strings.Mid(str3, 1, 2));
									int num46 = Conversions.ToInteger(Strings.Mid(str3, 4, 2));
									int num47 = Conversions.ToInteger(Strings.Mid(str3, 7, 4));
									int num48 = num47 * 10000 + num46 * 100 + num45;
									string text39 = oleDbDataReader14[20].ToString();
									string text40 = Class4.CodigoDe("E7", text39);
									if (Operators.CompareString(text40, "", TextCompare: false) == 0)
									{
										text40 = SgteMedico();
										OleDbConnection oleDbConnection42 = new OleDbConnection(servidorlab);
										string text41 = "INSERT INTO elementosdetL (numero, codigo, nombre) ";
										text41 = text41 + "VALUES (7, '" + text40 + "', '" + text39 + "')";
										OleDbCommand oleDbCommand41 = new OleDbCommand(text41, oleDbConnection42);
										oleDbConnection42.Open();
										object objectValue27 = RuntimeHelpers.GetObjectValue(oleDbCommand41.ExecuteScalar());
										oleDbConnection42.Close();
									}
									string nombre = oleDbDataReader14[18].ToString();
									string text42 = Class4.CodigoDe("E5", nombre);
									OleDbConnection oleDbConnection43 = new OleDbConnection(servidorlab);
									string text43 = "INSERT INTO ordenesL" + text34 + " (unico, diario, mensual, anual, gunico, gdiario, gmensual, ganual, externo, manual, dd, mm, aa, idpaciente, tabla, fabsoluta) ";
									text43 = text43 + "VALUES (" + Conversions.ToString(num35) + ", " + Conversions.ToString(num36) + ", " + Conversions.ToString(num37) + ", " + Conversions.ToString(num38) + ", " + Conversions.ToString(num39) + ", " + Conversions.ToString(num40) + ", " + Conversions.ToString(num41) + ", " + Conversions.ToString(num42) + ", " + Conversions.ToString(num34) + ", " + Conversions.ToString(num43) + ", " + Conversions.ToString(num45) + ", " + Conversions.ToString(num46) + ", " + Conversions.ToString(num47) + ", " + Conversions.ToString(num31) + ", '" + text33 + "', " + Conversions.ToString(num48) + ")";
									OleDbCommand oleDbCommand42 = new OleDbCommand(text43, oleDbConnection43);
									oleDbConnection43.Open();
									object objectValue28 = RuntimeHelpers.GetObjectValue(oleDbCommand42.ExecuteScalar());
									oleDbConnection43.Close();
									string text44 = "INSERT INTO ordenesL" + text33 + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, cuenta, obs, urgente, estado, examenes, transmitidos, validados) ";
									text44 = text44 + "VALUES (" + Conversions.ToString(num31) + ", " + Conversions.ToString(num44) + ", '" + text38 + "', '" + str3 + "', " + Conversions.ToString(num35) + ", '" + text30 + "', '" + text42;
									text44 = text44 + "', '', '" + text40 + "', '', '', '', '', '";
									text44 += "', 0, 'Validado', 0, 0, 0)";
									OleDbConnection oleDbConnection44 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand43 = new OleDbCommand(text44, oleDbConnection44);
									oleDbConnection44.Open();
									object objectValue29 = RuntimeHelpers.GetObjectValue(oleDbCommand43.ExecuteScalar());
									oleDbConnection44.Close();
								}
								string examen = oleDbDataReader14[11].ToString();
								examen = AsociadoDe(examen);
								if (Operators.CompareString(examen, "", TextCompare: false) != 0)
								{
									int num49 = 0;
									if (!ExistePacienteExamen(text33, num35, examen))
									{
										num49 = Conversions.ToInteger(SgteLinea(text33, num35));
										GrabarLineaHistorico(examen, num35, num49, text33);
										int num50 = CantidadDeExamenes(text33, num35);
										if (num50 > 0)
										{
											OleDbConnection oleDbConnection45 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand44 = new OleDbCommand("UPDATE ordenesL" + text33 + " SET examenes= " + Conversions.ToString(num50) + ", validados= " + Conversions.ToString(num50) + " WHERE unico= " + Conversions.ToString(num35), oleDbConnection45);
											oleDbConnection45.Open();
											object objectValue30 = RuntimeHelpers.GetObjectValue(oleDbCommand44.ExecuteScalar());
											oleDbConnection45.Close();
										}
										num30++;
									}
									else
									{
										num49 = LineaPrestacion(text33, num35, examen);
									}
									string examen2 = oleDbDataReader14[12].ToString();
									examen2 = AsociadoDe(examen2);
									if (!ExistePacienteExamen(text33, num35, examen, examen2))
									{
										string resultado = oleDbDataReader14[13].ToString() + oleDbDataReader14[15].ToString();
										string unidad = oleDbDataReader14[14].ToString();
										GrabarResultadoHistorico(text33, num35, num49, examen2, resultado, unidad);
										num4 += 10;
										if (num4 == 110)
										{
											num4 = 10;
										}
										TSPB.Value = num4;
									}
								}
								else
								{
									MessageBox.Show(oleDbDataReader14[11].ToString() + " no está definido como examen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								}
							}
						}
					}
					MessageBox.Show(num30 + " registros procesados", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			TSPB.Value = 0;
			if (flag)
			{
				MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			BImportar.Enabled = true;
		}
	}

	private void BExportar_Click(object sender, EventArgs e)
	{
		LBExpLog.Items.Clear();
		BExportar.Enabled = false;
		string text = "";
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[num].Cells[0].Value, true, TextCompare: false))
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += ", ";
					}
					text = Conversions.ToString(Operators.AddObject(text, DGVExportaciones.Rows[num].Cells[1].Value));
				}
				num++;
				num2 = num;
				num3 = 10;
			}
			while (num2 <= num3);
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				text = "enviar definiciones de " + text + " a " + CBDestino.Text + "?";
				if (MessageBox.Show(text, "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					try
					{
						int num4 = 0;
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[0].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM examenesdefL", oleDbConnection);
								oleDbConnection.Open();
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
								oleDbCommand = new OleDbCommand("DELETE FROM examenesdetL", oleDbConnection);
								objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
								oleDbCommand = new OleDbCommand("DELETE FROM examenescosL", oleDbConnection);
								objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
								oleDbConnection.Close();
								OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection2);
								using (oleDbConnection2)
								{
									oleDbConnection2.Open();
									OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
									if (oleDbDataReader.HasRows)
									{
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorwebD);
										oleDbConnection3.Open();
										while (oleDbDataReader.Read())
										{
											sel = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, columnas, tipo, prioridad, repetible, externalizable, controlable, recepcionable, desvalidable, factor, replicas) ";
											sel = sel + "VALUES ('" + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["nombre"].ToString() + "', '" + oleDbDataReader["sigla"].ToString() + "', '" + oleDbDataReader["compacto"].ToString() + "', '" + oleDbDataReader["generico"].ToString() + "', '" + oleDbDataReader["seccion"].ToString() + "', '" + oleDbDataReader["subseccion"].ToString() + "', ";
											sel = sel + "'" + oleDbDataReader["categoria"].ToString() + "', '" + oleDbDataReader["adjunto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["informe"])) + ", '" + oleDbDataReader["asociado1"].ToString() + "', '" + oleDbDataReader["asociado2"].ToString() + "', '" + oleDbDataReader["muestra"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["habilitado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["derivado"])) + ", ";
											sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["valorizado"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["restringido"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["desglosable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["comunicable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["entrega"])) + ", '" + oleDbDataReader["plazo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["aviso"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["costoadj"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["parametros"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["elementos"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["columnas"])) + ", '" + oleDbDataReader["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["prioridad"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["repetible"])) + ", ";
											sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["externalizable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["controlable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["recepcionable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["desvalidable"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["factor"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["replicas"])) + ")";
											OleDbCommand oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
											object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection3.Close();
									}
								}
								OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM examenesdetL", oleDbConnection4);
								using (oleDbConnection4)
								{
									oleDbConnection4.Open();
									OleDbDataReader oleDbDataReader2 = oleDbCommand4.ExecuteReader();
									if (oleDbDataReader2.HasRows)
									{
										OleDbConnection oleDbConnection5 = new OleDbConnection(servidorwebD);
										oleDbConnection5.Open();
										while (oleDbDataReader2.Read())
										{
											sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, numero4, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, texto6, texto7, num3, num4, col, ajustex, ajustey, ";
											sel += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
											sel += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
											sel += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
											sel += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
											sel += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50) ";
											sel = sel + "VALUES ('" + oleDbDataReader2["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["elemento"])) + ", '" + oleDbDataReader2["tipo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["posiciony"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ingresox"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ingresoy"])) + ", ";
											sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["pertenencia"])) + ", '" + oleDbDataReader2["texto1"].ToString() + "', '" + oleDbDataReader2["texto2"].ToString() + "', '" + oleDbDataReader2["texto3"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["numero1"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["numero2"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["numero3"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["numero4"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["linea"])) + ", ";
											sel = sel + "'" + oleDbDataReader2["txt1"].ToString() + "', '" + oleDbDataReader2["txt2"].ToString() + "', '" + oleDbDataReader2["txt3"].ToString() + "', '" + oleDbDataReader2["txt4"].ToString() + "', '" + oleDbDataReader2["num1"].ToString() + "', '" + oleDbDataReader2["num2"].ToString() + "', '" + oleDbDataReader2["texto4"].ToString() + "', '" + oleDbDataReader2["texto5"].ToString() + "', '" + oleDbDataReader2["texto6"].ToString() + "', '" + oleDbDataReader2["texto7"].ToString() + "', '" + oleDbDataReader2["num3"].ToString() + "', '" + oleDbDataReader2["num4"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["col"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["ajustey"])) + ", '";
											sel = sel + oleDbDataReader2["predef1"].ToString() + "', '" + oleDbDataReader2["predef2"].ToString() + "', '" + oleDbDataReader2["predef3"].ToString() + "', '" + oleDbDataReader2["predef4"].ToString() + "', '" + oleDbDataReader2["predef5"].ToString() + "', '" + oleDbDataReader2["predef6"].ToString() + "', '" + oleDbDataReader2["predef7"].ToString() + "', '" + oleDbDataReader2["predef8"].ToString() + "', '" + oleDbDataReader2["predef9"].ToString() + "', '" + oleDbDataReader2["predef10"].ToString() + "', '";
											sel = sel + oleDbDataReader2["predef11"].ToString() + "', '" + oleDbDataReader2["predef12"].ToString() + "', '" + oleDbDataReader2["predef13"].ToString() + "', '" + oleDbDataReader2["predef14"].ToString() + "', '" + oleDbDataReader2["predef15"].ToString() + "', '" + oleDbDataReader2["predef16"].ToString() + "', '" + oleDbDataReader2["predef17"].ToString() + "', '" + oleDbDataReader2["predef18"].ToString() + "', '" + oleDbDataReader2["predef19"].ToString() + "', '" + oleDbDataReader2["predef20"].ToString() + "', '";
											sel = sel + oleDbDataReader2["predef21"].ToString() + "', '" + oleDbDataReader2["predef22"].ToString() + "', '" + oleDbDataReader2["predef23"].ToString() + "', '" + oleDbDataReader2["predef24"].ToString() + "', '" + oleDbDataReader2["predef25"].ToString() + "', '" + oleDbDataReader2["predef26"].ToString() + "', '" + oleDbDataReader2["predef27"].ToString() + "', '" + oleDbDataReader2["predef28"].ToString() + "', '" + oleDbDataReader2["predef29"].ToString() + "', '" + oleDbDataReader2["predef30"].ToString() + "', '";
											sel = sel + oleDbDataReader2["predef31"].ToString() + "', '" + oleDbDataReader2["predef32"].ToString() + "', '" + oleDbDataReader2["predef33"].ToString() + "', '" + oleDbDataReader2["predef34"].ToString() + "', '" + oleDbDataReader2["predef35"].ToString() + "', '" + oleDbDataReader2["predef36"].ToString() + "', '" + oleDbDataReader2["predef37"].ToString() + "', '" + oleDbDataReader2["predef38"].ToString() + "', '" + oleDbDataReader2["predef39"].ToString() + "', '" + oleDbDataReader2["predef40"].ToString() + "', '";
											sel = sel + oleDbDataReader2["predef41"].ToString() + "', '" + oleDbDataReader2["predef42"].ToString() + "', '" + oleDbDataReader2["predef43"].ToString() + "', '" + oleDbDataReader2["predef44"].ToString() + "', '" + oleDbDataReader2["predef45"].ToString() + "', '" + oleDbDataReader2["predef46"].ToString() + "', '" + oleDbDataReader2["predef47"].ToString() + "', '" + oleDbDataReader2["predef48"].ToString() + "', '" + oleDbDataReader2["predef49"].ToString() + "', '" + oleDbDataReader2["predef50"].ToString() + "')";
											OleDbCommand oleDbCommand5 = new OleDbCommand(sel, oleDbConnection5);
											object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection5.Close();
									}
								}
								OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM examenescosL", oleDbConnection6);
								using (oleDbConnection6)
								{
									oleDbConnection6.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand6.ExecuteReader();
									if (oleDbDataReader3.HasRows)
									{
										OleDbConnection oleDbConnection7 = new OleDbConnection(servidorwebD);
										oleDbConnection7.Open();
										while (oleDbDataReader3.Read())
										{
											sel = "INSERT INTO examenescosL (codigo, lista, valor) ";
											sel = sel + "VALUES ('" + oleDbDataReader3["codigo"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["lista"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["valor"])) + " )";
											OleDbCommand oleDbCommand7 = new OleDbCommand(sel, oleDbConnection7);
											object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection7.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM examenesdefL", oleDbConnection8);
								using (oleDbConnection8)
								{
									oleDbConnection8.Open();
									OleDbDataReader oleDbDataReader4 = oleDbCommand8.ExecuteReader();
									if (oleDbDataReader4.HasRows)
									{
										int num5 = 0;
										string[] array = default;
										while (oleDbDataReader4.Read())
										{
											array = (string[])Utils.CopyArray(array, new string[num5 + 1]);
											array[num5] = oleDbDataReader4["codigo"].ToString() + sc + oleDbDataReader4["nombre"].ToString() + sc + oleDbDataReader4["sigla"].ToString() + sc + Legible(oleDbDataReader4["compacto"].ToString()) + sc + oleDbDataReader4["generico"].ToString() + sc + oleDbDataReader4["seccion"].ToString() + sc + oleDbDataReader4["subseccion"].ToString() + sc;
											string[] array2 = array;
											int num6 = num5;
											array2[num6] = array[num6] + oleDbDataReader4["categoria"].ToString() + sc + oleDbDataReader4["adjunto"].ToString() + sc + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["informe"])) + sc + oleDbDataReader4["asociado1"].ToString() + sc + oleDbDataReader4["asociado2"].ToString() + sc + oleDbDataReader4["muestra"].ToString() + sc + oleDbDataReader4["habilitado"].ToString() + sc + oleDbDataReader4["derivado"].ToString() + sc;
											string[] array3 = array;
											num6 = num5;
											array3[num6] = array[num6] + oleDbDataReader4["valorizado"].ToString() + sc + oleDbDataReader4["restringido"].ToString() + sc + oleDbDataReader4["desglosable"].ToString() + sc + oleDbDataReader4["comunicable"].ToString() + sc + oleDbDataReader4["entrega"].ToString() + sc + oleDbDataReader4["plazo"].ToString() + sc + oleDbDataReader4["aviso"].ToString() + sc + oleDbDataReader4["costoadj"].ToString() + sc + oleDbDataReader4["parametros"].ToString() + sc + oleDbDataReader4["elementos"].ToString() + sc + oleDbDataReader4["columnas"].ToString() + sc + oleDbDataReader4["tipo"].ToString() + sc + oleDbDataReader4["prioridad"].ToString() + sc + oleDbDataReader4["repetible"].ToString() + sc;
											string[] array4 = array;
											num6 = num5;
											array4[num6] = array[num6] + oleDbDataReader4["externalizable"].ToString() + sc + oleDbDataReader4["controlable"].ToString() + sc + oleDbDataReader4["recepcionable"].ToString() + sc + oleDbDataReader4["desvalidable"].ToString() + sc + oleDbDataReader4["factor"].ToString() + sc + oleDbDataReader4["replicas"].ToString();
											num5++;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (array != null)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0)
											{
											}
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllLines(ruta + "examenesdef.lab", array);
												LBExpLog.Items.Add("examenesdef.lab exportado");
											}
										}
									}
								}
								OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM examenesdetL", oleDbConnection9);
								using (oleDbConnection9)
								{
									oleDbConnection9.Open();
									OleDbDataReader oleDbDataReader5 = oleDbCommand9.ExecuteReader();
									if (oleDbDataReader5.HasRows)
									{
										int num7 = 0;
										string[] array5 = default;
										while (oleDbDataReader5.Read())
										{
											array5 = (string[])Utils.CopyArray(array5, new string[num7 + 1]);
											array5[num7] = oleDbDataReader5["codigo"].ToString() + sc + oleDbDataReader5["elemento"].ToString() + sc + oleDbDataReader5["tipo"].ToString() + sc + oleDbDataReader5["posicionx"].ToString() + sc + oleDbDataReader5["posiciony"].ToString() + sc + oleDbDataReader5["ingresox"].ToString() + sc + oleDbDataReader5["ingresoy"].ToString() + sc;
											string[] array6 = array5;
											int num6 = num7;
											array6[num6] = array5[num6] + oleDbDataReader5["pertenencia"].ToString() + sc + oleDbDataReader5["texto1"].ToString() + sc + oleDbDataReader5["texto2"].ToString() + sc + oleDbDataReader5["texto3"].ToString() + sc + oleDbDataReader5["numero1"].ToString() + sc + oleDbDataReader5["numero2"].ToString() + sc + oleDbDataReader5["numero3"].ToString() + sc + oleDbDataReader5["numero4"].ToString() + sc + oleDbDataReader5["linea"].ToString() + sc;
											string[] array7 = array5;
											num6 = num7;
											array7[num6] = array5[num6] + oleDbDataReader5["txt1"].ToString() + sc + oleDbDataReader5["txt2"].ToString() + sc + oleDbDataReader5["txt3"].ToString() + sc + oleDbDataReader5["txt4"].ToString() + sc + oleDbDataReader5["num1"].ToString() + sc + oleDbDataReader5["num2"].ToString() + sc + oleDbDataReader5["texto4"].ToString() + sc + oleDbDataReader5["texto5"].ToString() + sc + oleDbDataReader5["texto6"].ToString() + sc + oleDbDataReader5["texto7"].ToString() + sc + oleDbDataReader5["num3"].ToString() + sc + oleDbDataReader5["num4"].ToString() + sc + oleDbDataReader5["col"].ToString() + sc + oleDbDataReader5["ajustex"].ToString() + sc + oleDbDataReader5["ajustey"].ToString() + sc;
											string[] array8 = array5;
											num6 = num7;
											array8[num6] = array5[num6] + oleDbDataReader5["predef1"].ToString() + sc + oleDbDataReader5["predef2"].ToString() + sc + oleDbDataReader5["predef3"].ToString() + sc + oleDbDataReader5["predef4"].ToString() + sc + oleDbDataReader5["predef5"].ToString() + sc + oleDbDataReader5["predef6"].ToString() + sc + oleDbDataReader5["predef7"].ToString() + sc + oleDbDataReader5["predef8"].ToString() + sc + oleDbDataReader5["predef9"].ToString() + sc + oleDbDataReader5["predef10"].ToString() + sc;
											string[] array9 = array5;
											num6 = num7;
											array9[num6] = array5[num6] + oleDbDataReader5["predef11"].ToString() + sc + oleDbDataReader5["predef12"].ToString() + sc + oleDbDataReader5["predef13"].ToString() + sc + oleDbDataReader5["predef14"].ToString() + sc + oleDbDataReader5["predef15"].ToString() + sc + oleDbDataReader5["predef16"].ToString() + sc + oleDbDataReader5["predef17"].ToString() + sc + oleDbDataReader5["predef18"].ToString() + sc + oleDbDataReader5["predef19"].ToString() + sc + oleDbDataReader5["predef20"].ToString() + sc;
											string[] array10 = array5;
											num6 = num7;
											array10[num6] = array5[num6] + oleDbDataReader5["predef21"].ToString() + sc + oleDbDataReader5["predef22"].ToString() + sc + oleDbDataReader5["predef23"].ToString() + sc + oleDbDataReader5["predef24"].ToString() + sc + oleDbDataReader5["predef25"].ToString() + sc + oleDbDataReader5["predef26"].ToString() + sc + oleDbDataReader5["predef27"].ToString() + sc + oleDbDataReader5["predef28"].ToString() + sc + oleDbDataReader5["predef29"].ToString() + sc + oleDbDataReader5["predef30"].ToString() + sc;
											string[] array11 = array5;
											num6 = num7;
											array11[num6] = array5[num6] + oleDbDataReader5["predef31"].ToString() + sc + oleDbDataReader5["predef32"].ToString() + sc + oleDbDataReader5["predef33"].ToString() + sc + oleDbDataReader5["predef34"].ToString() + sc + oleDbDataReader5["predef35"].ToString() + sc + oleDbDataReader5["predef36"].ToString() + sc + oleDbDataReader5["predef37"].ToString() + sc + oleDbDataReader5["predef38"].ToString() + sc + oleDbDataReader5["predef39"].ToString() + sc + oleDbDataReader5["predef40"].ToString() + sc;
											string[] array12 = array5;
											num6 = num7;
											array12[num6] = array5[num6] + oleDbDataReader5["predef41"].ToString() + sc + oleDbDataReader5["predef42"].ToString() + sc + oleDbDataReader5["predef43"].ToString() + sc + oleDbDataReader5["predef44"].ToString() + sc + oleDbDataReader5["predef45"].ToString() + sc + oleDbDataReader5["predef46"].ToString() + sc + oleDbDataReader5["predef47"].ToString() + sc + oleDbDataReader5["predef48"].ToString() + sc + oleDbDataReader5["predef49"].ToString() + sc + oleDbDataReader5["predef50"].ToString();
											num7++;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (array5 != null)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0)
											{
											}
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllLines(ruta + "examenesdet.lab", array5);
												LBExpLog.Items.Add("examenesdet.lab exportado");
											}
										}
									}
								}
								OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand10 = new OleDbCommand("SELECT * FROM examenescosL", oleDbConnection10);
								using (oleDbConnection10)
								{
									oleDbConnection10.Open();
									OleDbDataReader oleDbDataReader6 = oleDbCommand10.ExecuteReader();
									if (oleDbDataReader6.HasRows)
									{
										int num8 = 0;
										string[] array13 = default;
										while (oleDbDataReader6.Read())
										{
											array13 = (string[])Utils.CopyArray(array13, new string[num8 + 1]);
											array13[num8] = oleDbDataReader6["codigo"].ToString() + sc + oleDbDataReader6["lista"].ToString() + sc + oleDbDataReader6["valor"].ToString();
											num8++;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (array13 != null)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0)
											{
											}
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllLines(ruta + "examenescos.lab", array13);
												LBExpLog.Items.Add("examenescos.lab exportado");
											}
										}
									}
								}
								OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand11 = new OleDbCommand("SELECT * FROM examenesgruL", oleDbConnection11);
								using (oleDbConnection11)
								{
									oleDbConnection11.Open();
									OleDbDataReader oleDbDataReader7 = oleDbCommand11.ExecuteReader();
									if (oleDbDataReader7.HasRows)
									{
										int num9 = 0;
										string[] array14 = default;
										while (oleDbDataReader7.Read())
										{
											array14 = (string[])Utils.CopyArray(array14, new string[num9 + 1]);
											array14[num9] = oleDbDataReader7["codigo"].ToString() + sc + oleDbDataReader7["nombre"].ToString() + sc + oleDbDataReader7["habilitado"].ToString();
											int num10 = 0;
											int num11;
											do
											{
												if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader7[num10 + 3])))
												{
													string[] array15 = array14;
													int num6 = num9;
													array15[num6] = array14[num6] + sc + oleDbDataReader7[num10 + 3].ToString();
												}
												else
												{
													string[] array16 = array14;
													int num6 = num9;
													array16[num6] = array14[num6] + sc;
												}
												num10++;
												num11 = num10;
												num3 = 49;
											}
											while (num11 <= num3);
											num9++;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (array14 != null)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0)
											{
											}
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllLines(ruta + "examenesgru.lab", array14);
												LBExpLog.Items.Add("examenesgru.lab exportado");
											}
										}
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[1].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection12 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand12 = new OleDbCommand("DELETE FROM pacientesL", oleDbConnection12);
								oleDbConnection12.Open();
								object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand12.ExecuteScalar());
								oleDbConnection12.Close();
								OleDbConnection oleDbConnection13 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand13 = new OleDbCommand("SELECT * FROM pacientesL", oleDbConnection13);
								using (oleDbConnection13)
								{
									oleDbConnection13.Open();
									OleDbDataReader oleDbDataReader8 = oleDbCommand13.ExecuteReader();
									if (oleDbDataReader8.HasRows)
									{
										OleDbConnection oleDbConnection14 = new OleDbConnection(servidorwebD);
										oleDbConnection14.Open();
										while (oleDbDataReader8.Read())
										{
											sel = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad) ";
											sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader8["id"])) + ", '" + oleDbDataReader8["cedula"].ToString() + "', '" + oleDbDataReader8["nombre"].ToString() + "', '" + oleDbDataReader8["sexo"].ToString() + "', '" + oleDbDataReader8["fnacimiento"].ToString() + "', '" + oleDbDataReader8["edad"].ToString() + "')";
											OleDbCommand oleDbCommand14 = new OleDbCommand(sel, oleDbConnection14);
											object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand14.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection14.Close();
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[3].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection15 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand15 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 1", oleDbConnection15);
								oleDbConnection15.Open();
								object objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand15.ExecuteScalar());
								oleDbConnection15.Close();
								OleDbConnection oleDbConnection16 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand16 = new OleDbCommand("SELECT * FROM elementos1L", oleDbConnection16);
								using (oleDbConnection16)
								{
									oleDbConnection16.Open();
									OleDbDataReader oleDbDataReader9 = oleDbCommand16.ExecuteReader();
									if (oleDbDataReader9.HasRows)
									{
										OleDbConnection oleDbConnection17 = new OleDbConnection(servidorwebD);
										oleDbConnection17.Open();
										while (oleDbDataReader9.Read())
										{
											sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, inicial, cupo, formato) ";
											sel = sel + "VALUES ( 1, '" + oleDbDataReader9["codigo"].ToString() + "', '" + oleDbDataReader9["nombre"].ToString() + "', '" + oleDbDataReader9["sigla"].ToString() + "', '" + oleDbDataReader9["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader9["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader9["cupo"])) + ", '" + oleDbDataReader9["formato"].ToString() + "' )";
											OleDbCommand oleDbCommand17 = new OleDbCommand(sel, oleDbConnection17);
											object objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand17.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection17.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection18 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand18 = new OleDbCommand("SELECT * FROM elementos1L", oleDbConnection18);
								using (oleDbConnection18)
								{
									oleDbConnection18.Open();
									OleDbDataReader oleDbDataReader10 = oleDbCommand18.ExecuteReader();
									if (oleDbDataReader10.HasRows)
									{
										string text2 = "";
										while (oleDbDataReader10.Read())
										{
											text2 = text2 + "1" + sc + oleDbDataReader10["codigo"].ToString() + sc + oleDbDataReader10["nombre"].ToString() + sc + oleDbDataReader10["sigla"].ToString() + sc + oleDbDataReader10["compacto"].ToString() + sc + oleDbDataReader10["inicial"].ToString() + sc + oleDbDataReader10["cupo"].ToString() + sc + oleDbDataReader10["formato"].ToString() + sl;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (Operators.CompareString(text2, "", TextCompare: false) != 0)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllText(ruta + "elementosdet1.lab", text2);
											}
											LBExpLog.Items.Add("elementosdet1.lab exportado");
										}
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[4].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection19 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand19 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 2 OR numero= 3", oleDbConnection19);
								oleDbConnection19.Open();
								object objectValue9 = RuntimeHelpers.GetObjectValue(oleDbCommand19.ExecuteScalar());
								oleDbConnection19.Close();
								OleDbConnection oleDbConnection20 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand20 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2 OR numero= 3", oleDbConnection20);
								using (oleDbConnection20)
								{
									oleDbConnection20.Open();
									OleDbDataReader oleDbDataReader11 = oleDbCommand20.ExecuteReader();
									if (oleDbDataReader11.HasRows)
									{
										OleDbConnection oleDbConnection21 = new OleDbConnection(servidorwebD);
										oleDbConnection21.Open();
										while (oleDbDataReader11.Read())
										{
											sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, inicial, cupo, formato) ";
											sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader11["numero"])) + ", '" + oleDbDataReader11["codigo"].ToString() + "', '" + oleDbDataReader11["nombre"].ToString() + "', '" + oleDbDataReader11["sigla"].ToString() + "', '" + oleDbDataReader11["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader11["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader11["cupo"])) + ", '" + oleDbDataReader11["formato"].ToString() + "' )";
											OleDbCommand oleDbCommand21 = new OleDbCommand(sel, oleDbConnection21);
											object objectValue10 = RuntimeHelpers.GetObjectValue(oleDbCommand21.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection21.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection22 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand22 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2 OR numero= 3", oleDbConnection22);
								using (oleDbConnection22)
								{
									oleDbConnection22.Open();
									OleDbDataReader oleDbDataReader12 = oleDbCommand22.ExecuteReader();
									if (oleDbDataReader12.HasRows)
									{
										string text3 = "";
										while (oleDbDataReader12.Read())
										{
											text3 = text3 + oleDbDataReader12["numero"].ToString() + sc + oleDbDataReader12["codigo"].ToString() + sc + oleDbDataReader12["nombre"].ToString() + sc + oleDbDataReader12["sigla"].ToString() + sc + oleDbDataReader12["compacto"].ToString() + sc + oleDbDataReader12["inicial"].ToString() + sc + oleDbDataReader12["cupo"].ToString() + sc + oleDbDataReader12["formato"].ToString() + sl;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (Operators.CompareString(text3, "", TextCompare: false) != 0)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllText(ruta + "elementosdet2.lab", text3);
											}
											LBExpLog.Items.Add("elementosdet2.lab exportado");
										}
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[5].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection23 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand23 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 4", oleDbConnection23);
								oleDbConnection23.Open();
								object objectValue11 = RuntimeHelpers.GetObjectValue(oleDbCommand23.ExecuteScalar());
								oleDbConnection23.Close();
								OleDbConnection oleDbConnection24 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand24 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4", oleDbConnection24);
								using (oleDbConnection24)
								{
									oleDbConnection24.Open();
									OleDbDataReader oleDbDataReader13 = oleDbCommand24.ExecuteReader();
									if (oleDbDataReader13.HasRows)
									{
										OleDbConnection oleDbConnection25 = new OleDbConnection(servidorwebD);
										oleDbConnection25.Open();
										while (oleDbDataReader13.Read())
										{
											sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, inicial, cupo, formato) ";
											sel = sel + "VALUES ( 4, '" + oleDbDataReader13["codigo"].ToString() + "', '" + oleDbDataReader13["nombre"].ToString() + "', '" + oleDbDataReader13["sigla"].ToString() + "', '" + oleDbDataReader13["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader13["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader13["cupo"])) + ", '" + oleDbDataReader13["formato"].ToString() + "' )";
											OleDbCommand oleDbCommand25 = new OleDbCommand(sel, oleDbConnection25);
											object objectValue12 = RuntimeHelpers.GetObjectValue(oleDbCommand25.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection25.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection26 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand26 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4", oleDbConnection26);
								using (oleDbConnection26)
								{
									oleDbConnection26.Open();
									OleDbDataReader oleDbDataReader14 = oleDbCommand26.ExecuteReader();
									if (oleDbDataReader14.HasRows)
									{
										string text4 = "";
										while (oleDbDataReader14.Read())
										{
											text4 = text4 + "4" + sc + oleDbDataReader14["codigo"].ToString() + sc + oleDbDataReader14["nombre"].ToString() + sc + oleDbDataReader14["sigla"].ToString() + sc + oleDbDataReader14["compacto"].ToString() + sc + oleDbDataReader14["inicial"].ToString() + sc + oleDbDataReader14["cupo"].ToString() + sc + oleDbDataReader14["formato"].ToString() + sl;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (Operators.CompareString(text4, "", TextCompare: false) != 0)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllText(ruta + "elementosdet4.lab", text4);
											}
											LBExpLog.Items.Add("elementosdet4.lab exportado");
										}
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[6].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection27 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand27 = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 5 OR numero= 6 OR numero= 7 OR numero= 8 OR numero= 9 OR numero= 10 OR numero= 16", oleDbConnection27);
								oleDbConnection27.Open();
								object objectValue13 = RuntimeHelpers.GetObjectValue(oleDbCommand27.ExecuteScalar());
								oleDbConnection27.Close();
								OleDbConnection oleDbConnection28 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand28 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 5 OR numero= 6 OR numero= 7 OR numero= 8 OR numero= 9 OR numero= 10 OR numero= 16", oleDbConnection28);
								using (oleDbConnection28)
								{
									oleDbConnection28.Open();
									OleDbDataReader oleDbDataReader15 = oleDbCommand28.ExecuteReader();
									if (oleDbDataReader15.HasRows)
									{
										OleDbConnection oleDbConnection29 = new OleDbConnection(servidorwebD);
										oleDbConnection29.Open();
										while (oleDbDataReader15.Read())
										{
											sel = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, inicial, cupo, formato) ";
											sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader15["numero"])) + ", '" + oleDbDataReader15["codigo"].ToString() + "', '" + oleDbDataReader15["nombre"].ToString() + "', '" + oleDbDataReader15["sigla"].ToString() + "', '" + oleDbDataReader15["compacto"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader15["inicial"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader15["cupo"])) + ", '" + oleDbDataReader15["formato"].ToString() + "' )";
											OleDbCommand oleDbCommand29 = new OleDbCommand(sel, oleDbConnection29);
											object objectValue14 = RuntimeHelpers.GetObjectValue(oleDbCommand29.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection29.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection30 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand30 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 5 OR numero= 6 OR numero= 7 OR numero= 8 OR numero= 9 OR numero= 10 OR numero= 16", oleDbConnection30);
								using (oleDbConnection30)
								{
									oleDbConnection30.Open();
									OleDbDataReader oleDbDataReader16 = oleDbCommand30.ExecuteReader();
									if (oleDbDataReader16.HasRows)
									{
										string text5 = "";
										while (oleDbDataReader16.Read())
										{
											text5 = text5 + oleDbDataReader16["numero"].ToString() + sc + oleDbDataReader16["codigo"].ToString() + sc + oleDbDataReader16["nombre"].ToString() + sc + oleDbDataReader16["sigla"].ToString() + sc + oleDbDataReader16["compacto"].ToString() + sc + oleDbDataReader16["inicial"].ToString() + sc + oleDbDataReader16["cupo"].ToString() + sc + oleDbDataReader16["formato"].ToString() + sl;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (Operators.CompareString(text5, "", TextCompare: false) != 0)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllText(ruta + "elementosdet5.lab", text5);
											}
											LBExpLog.Items.Add("elementosdet5.lab exportado");
										}
									}
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[8].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							OleDbConnection oleDbConnection31 = new OleDbConnection(servidorwebD);
							OleDbCommand oleDbCommand31 = new OleDbCommand("DELETE FROM elementosinfL WHERE (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection31);
							oleDbConnection31.Open();
							object objectValue15 = RuntimeHelpers.GetObjectValue(oleDbCommand31.ExecuteScalar());
							oleDbCommand31 = new OleDbCommand("DELETE FROM formatosL", oleDbConnection31);
							objectValue15 = RuntimeHelpers.GetObjectValue(oleDbCommand31.ExecuteScalar());
							oleDbConnection31.Close();
							OleDbConnection oleDbConnection32 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand32 = new OleDbCommand("SELECT * FROM elementosinfL WHERE (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection32);
							using (oleDbConnection32)
							{
								oleDbConnection32.Open();
								OleDbDataReader oleDbDataReader17 = oleDbCommand32.ExecuteReader();
								if (oleDbDataReader17.HasRows)
								{
									OleDbConnection oleDbConnection33 = new OleDbConnection(servidorwebD);
									oleDbConnection33.Open();
									while (oleDbDataReader17.Read())
									{
										sel = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) ";
										sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["conjunto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["elemento"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["numero"])) + ", '" + oleDbDataReader17["nombre"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["posiciony"])) + ", '" + oleDbDataReader17["seccion"].ToString() + "', '" + oleDbDataReader17["tipo"].ToString() + "', ";
										sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["habilitado"])) + ", '" + oleDbDataReader17["formato"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader17["ajustey"])) + ", '" + oleDbDataReader17["contenido"].ToString() + "', '" + oleDbDataReader17["ubicacion"].ToString() + "')";
										OleDbCommand oleDbCommand33 = new OleDbCommand(sel, oleDbConnection33);
										object objectValue16 = RuntimeHelpers.GetObjectValue(oleDbCommand33.ExecuteScalar());
										num4 += 10;
										if (num4 == 110)
										{
											num4 = 10;
										}
										TSPB.Value = num4;
									}
									oleDbConnection33.Close();
								}
							}
							OleDbConnection oleDbConnection34 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand34 = new OleDbCommand("SELECT * FROM formatosL", oleDbConnection34);
							using (oleDbConnection34)
							{
								oleDbConnection34.Open();
								OleDbDataReader oleDbDataReader18 = oleDbCommand34.ExecuteReader();
								if (oleDbDataReader18.HasRows)
								{
									OleDbConnection oleDbConnection35 = new OleDbConnection(servidorwebD);
									oleDbConnection35.Open();
									while (oleDbDataReader18.Read())
									{
										sel = "INSERT INTO formatosL (numero, tipo) ";
										sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader18["numero"])) + ", '" + oleDbDataReader18["tipo"].ToString() + "')";
										OleDbCommand oleDbCommand35 = new OleDbCommand(sel, oleDbConnection35);
										object objectValue17 = RuntimeHelpers.GetObjectValue(oleDbCommand35.ExecuteScalar());
										num4 += 10;
										if (num4 == 110)
										{
											num4 = 10;
										}
										TSPB.Value = num4;
									}
									oleDbConnection35.Close();
								}
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExportaciones.Rows[9].Cells[0].Value, true, TextCompare: false))
						{
							if (Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb0;
							}
							if (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0)
							{
								servidorwebD = servidorweb;
							}
							if ((Operators.CompareString(CBDestino.Text, "Portapapeles Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Base de Datos Web", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection36 = new OleDbConnection(servidorwebD);
								OleDbCommand oleDbCommand36 = new OleDbCommand("DELETE FROM elementosinfL WHERE seccion= 'B'", oleDbConnection36);
								oleDbConnection36.Open();
								object objectValue18 = RuntimeHelpers.GetObjectValue(oleDbCommand36.ExecuteScalar());
								oleDbConnection36.Close();
								OleDbConnection oleDbConnection37 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand37 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B'", oleDbConnection37);
								using (oleDbConnection37)
								{
									oleDbConnection37.Open();
									OleDbDataReader oleDbDataReader19 = oleDbCommand37.ExecuteReader();
									if (oleDbDataReader19.HasRows)
									{
										OleDbConnection oleDbConnection38 = new OleDbConnection(servidorwebD);
										oleDbConnection38.Open();
										while (oleDbDataReader19.Read())
										{
											sel = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) ";
											sel = sel + "VALUES (" + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["conjunto"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["elemento"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["numero"])) + ", '" + oleDbDataReader19["nombre"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["posicionx"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["posiciony"])) + ", '" + oleDbDataReader19["seccion"].ToString() + "', '" + oleDbDataReader19["tipo"].ToString() + "', ";
											sel = sel + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["habilitado"])) + ", '" + oleDbDataReader19["formato"].ToString() + "', " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["ajustex"])) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader19["ajustey"])) + ", '" + oleDbDataReader19["contenido"].ToString() + "', '" + oleDbDataReader19["ubicacion"].ToString() + "')";
											OleDbCommand oleDbCommand38 = new OleDbCommand(sel, oleDbConnection38);
											object objectValue19 = RuntimeHelpers.GetObjectValue(oleDbCommand38.ExecuteScalar());
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										oleDbConnection38.Close();
									}
								}
							}
							if ((Operators.CompareString(CBDestino.Text, "Carpeta Web", TextCompare: false) == 0) | (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0))
							{
								OleDbConnection oleDbConnection39 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand39 = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B'", oleDbConnection39);
								using (oleDbConnection39)
								{
									oleDbConnection39.Open();
									OleDbDataReader oleDbDataReader20 = oleDbCommand39.ExecuteReader();
									if (oleDbDataReader20.HasRows)
									{
										string text6 = "";
										while (oleDbDataReader20.Read())
										{
											text6 = text6 + oleDbDataReader20["conjunto"].ToString() + sc + oleDbDataReader20["elemento"].ToString() + sc + oleDbDataReader20["numero"].ToString() + sc + oleDbDataReader20["nombre"].ToString() + sc + oleDbDataReader20["posicionx"].ToString() + sc + oleDbDataReader20["posiciony"].ToString() + sc + oleDbDataReader20["seccion"].ToString() + sc + oleDbDataReader20["tipo"].ToString() + sc;
											text6 = text6 + oleDbDataReader20["habilitado"].ToString() + sc + oleDbDataReader20["formato"].ToString() + sc + oleDbDataReader20["ajustex"].ToString() + sc + oleDbDataReader20["ajustey"].ToString() + sc + oleDbDataReader20["contenido"].ToString() + sc + oleDbDataReader20["ubicacion"].ToString() + sl;
											num4 += 10;
											if (num4 == 110)
											{
												num4 = 10;
											}
											TSPB.Value = num4;
										}
										if (Operators.CompareString(text6, "", TextCompare: false) != 0)
										{
											if (Operators.CompareString(CBDestino.Text, "Carpeta Local", TextCompare: false) == 0)
											{
												File.WriteAllText(ruta + "elementosinf14.lab", text6);
											}
											LBExpLog.Items.Add("elementosinf14.lab exportado");
										}
									}
								}
							}
						}
						TSPB.Value = 0;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show(Information.Err().Description, "Interrupción al Exportar Registros", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
				}
			}
			BExportar.Enabled = true;
		}
	}

	private void BRuta_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Archivos.TBOk.Text = "";
		MyProject.Forms.Ventana_Archivos.TBRuta.Text = "";
		MyProject.Forms.Ventana_Archivos.TBImagen.Text = "";
		MyProject.Forms.Ventana_Archivos.ListBox1.Items.Clear();
		MyProject.Forms.Ventana_Archivos.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Archivos.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBUbicacionO.Text = MyProject.Forms.Ventana_Archivos.TBRuta.Text;
			TBNombreO.Text = MyProject.Forms.Ventana_Archivos.TBImagen.Text;
		}
		MyProject.Forms.Ventana_Archivos.Dispose();
	}

	private void CBOrigen_SelectedIndexChanged(object sender, EventArgs e)
	{
		LNombreO.Visible = false;
		TBNombreO.Visible = false;
		TBWebIdO.Visible = false;
		LUbicacionO.Visible = false;
		TBUbicacionO.Visible = false;
		BRutaO.Visible = false;
		LFormato.Visible = false;
		CBFormato.Visible = false;
		switch (CBOrigen.Text)
		{
		case "Base de Datos Web":
			TBWebIdO.Visible = true;
			break;
		case "Base de Datos Access":
			break;
		case "Base de Datos Sql":
			break;
		case "Planilla Excel":
			LNombreO.Visible = true;
			TBNombreO.Visible = true;
			LUbicacionO.Visible = true;
			TBUbicacionO.Visible = true;
			BRutaO.Visible = true;
			if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[9].Cells[0].Value, true, TextCompare: false))
			{
				LFormato.Visible = true;
				CBFormato.Visible = true;
			}
			break;
		case "Carpeta Local":
			LNombreO.Visible = true;
			TBNombreO.Visible = true;
			LUbicacionO.Visible = true;
			TBUbicacionO.Visible = true;
			BRutaO.Visible = true;
			break;
		case "Carpeta Web":
			LNombreO.Visible = true;
			TBNombreO.Visible = true;
			LUbicacionO.Visible = true;
			TBUbicacionO.Visible = true;
			BRutaO.Visible = true;
			break;
		}
	}

	private void CBDestino_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	public void FijarColumnas()
	{
		DataGridView dGVImportaciones = DGVImportaciones;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "+";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVImportaciones.Columns.Add(dataGridViewCheckBoxColumn);
		dGVImportaciones.Columns.Add("Elemento", "Elemento");
		dGVImportaciones.RowsDefaultCellStyle.BackColor = Color.White;
		dGVImportaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVImportaciones.Columns[0].Width = 30;
		dGVImportaciones.Columns[1].Width = 280;
		dGVImportaciones = null;
		DataGridView dGVExportaciones = DGVExportaciones;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "+";
		dataGridViewCheckBoxColumn2.HeaderText = "+";
		dGVExportaciones.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVExportaciones.Columns.Add("Elemento", "Elemento");
		dGVExportaciones.Columns[0].Width = 30;
		dGVExportaciones.Columns[1].Width = 280;
		dGVExportaciones.RowsDefaultCellStyle.BackColor = Color.White;
		dGVExportaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVExportaciones = null;
	}

	public void LeerElementos()
	{
		DataGridView dGVImportaciones = DGVImportaciones;
		dGVImportaciones.Rows.Add(false, "Prestaciones");
		dGVImportaciones.Rows.Add(false, "Pacientes");
		dGVImportaciones.Rows.Add(false, "Usuarios");
		dGVImportaciones.Rows.Add(false, PluralDe(Conversions.ToString(1)));
		dGVImportaciones.Rows.Add(false, PluralDe(Conversions.ToString(2)) + " y " + PluralDe(Conversions.ToString(3)));
		dGVImportaciones.Rows.Add(false, PluralDe(Conversions.ToString(4)));
		dGVImportaciones.Rows.Add(false, "Elementos Adicionales y Complementarios");
		dGVImportaciones.Rows.Add(false, "Tipos de Muestra");
		dGVImportaciones.Rows.Add(false, "Formatos Informe");
		dGVImportaciones.Rows.Add(false, "Formatos Etiqueta");
		dGVImportaciones.Rows.Add(false, "Formatos Planilla, Listados, Recibos");
		dGVImportaciones.Rows.Add(false, "Resultados");
		dGVImportaciones = null;
		DataGridView dGVExportaciones = DGVExportaciones;
		dGVExportaciones.Rows.Add(false, "Prestaciones");
		dGVExportaciones.Rows.Add(false, "Pacientes");
		dGVExportaciones.Rows.Add(false, "Usuarios");
		dGVExportaciones.Rows.Add(false, PluralDe(Conversions.ToString(1)));
		dGVExportaciones.Rows.Add(false, PluralDe(Conversions.ToString(2)) + " y " + PluralDe(Conversions.ToString(3)));
		dGVExportaciones.Rows.Add(false, PluralDe(Conversions.ToString(4)));
		dGVExportaciones.Rows.Add(false, "Elementos Adicionales y Complementarios");
		dGVExportaciones.Rows.Add(false, "Tipos de Muestra");
		dGVExportaciones.Rows.Add(false, "Formatos Informe");
		dGVExportaciones.Rows.Add(false, "Formatos Etiqueta");
		dGVExportaciones.Rows.Add(false, "Formatos Planilla, Listados, Recibos");
		dGVExportaciones = null;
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
				TBWebIdO.Text = oleDbDataReader["idweb"].ToString();
				TBWebIdD.Text = TBWebIdO.Text;
				if (Conversions.ToInteger(oleDbDataReader["mayusculas"]) == 1)
				{
					mayusculas = true;
				}
				else
				{
					mayusculas = false;
				}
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
				string[] array = oleDbDataReader["ftpweb"].ToString().Split(';');
				if (Operators.CompareString(array[0], "", TextCompare: false) != 0)
				{
					subdominio = array[1];
				}
			}
		}
	}

	private void DGVImportaciones_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
		if (e.ColumnIndex == 3)
		{
			if ((e.RowIndex == 1) | (e.RowIndex == 10) | (e.RowIndex == 11) | (e.RowIndex == 12) | (e.RowIndex == 13))
			{
				e.Cancel = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[e.RowIndex].Cells[2].Value, true, TextCompare: false))
			{
				DGVImportaciones.Rows[e.RowIndex].Cells[2].Value = false;
			}
		}
		if (e.ColumnIndex == 2 && Operators.ConditionalCompareObjectEqual(DGVImportaciones.Rows[e.RowIndex].Cells[3].Value, true, TextCompare: false))
		{
			DGVImportaciones.Rows[e.RowIndex].Cells[3].Value = false;
		}
		if (e.RowIndex == 2)
		{
			e.Cancel = true;
		}
		if (e.RowIndex == 8)
		{
			e.Cancel = true;
		}
	}

	private void DGVExportaciones_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
	}

	public string Legible(string txt)
	{
		int length = txt.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			switch (Strings.Mid(txt, num, 1))
			{
			case "á":
				StringType.MidStmtStr(ref txt, num, 1, "a");
				break;
			case "é":
				StringType.MidStmtStr(ref txt, num, 1, "e");
				break;
			case "í":
				StringType.MidStmtStr(ref txt, num, 1, "i");
				break;
			case "ó":
				StringType.MidStmtStr(ref txt, num, 1, "o");
				break;
			case "ú":
				StringType.MidStmtStr(ref txt, num, 1, "u");
				break;
			case "Á":
				StringType.MidStmtStr(ref txt, num, 1, "A");
				break;
			case "É":
				StringType.MidStmtStr(ref txt, num, 1, "E");
				break;
			case "Í":
				StringType.MidStmtStr(ref txt, num, 1, "I");
				break;
			case "Ó":
				StringType.MidStmtStr(ref txt, num, 1, "O");
				break;
			case "Ú":
				StringType.MidStmtStr(ref txt, num, 1, "U");
				break;
			case "ñ":
				StringType.MidStmtStr(ref txt, num, 1, "ñ");
				break;
			case "Ñ":
				StringType.MidStmtStr(ref txt, num, 1, "Ñ");
				break;
			}
			num = checked(num + 1);
		}
		return txt;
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

	public string PluralDe(string numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT plural FROM elementosdefL WHERE numero= " + numero, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["plural"].ToString();
			}
			return string.Empty;
		}
	}

	public string CodigoDe(string tabla, string nombre)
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
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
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

	public bool ExistePosicion(string tabla, string grupo, int posicion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM " + tabla + " WHERE grupo= '" + grupo + "' AND posicion= " + Conversions.ToString(posicion), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int PosicionDe(string tabla, string grupo, int posicion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM " + tabla + " WHERE grupo= '" + grupo + "' AND posicion= " + Conversions.ToString(posicion), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["posicion"]);
			}
			return 0;
		}
	}

	public int SgteId()
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text = "";
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'P' and elemento= ''", oleDbConnection);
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

	public string SgteCodigo(string tabla)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM " + tabla + " ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(oleDbDataReader["codigo"])))
				{
					return Conversions.ToString(checked(Conversions.ToInteger(oleDbDataReader["codigo"]) + 1));
				}
				return "10";
			}
			return "10";
		}
	}

	public int SgtePos(string tabla, string grupo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT posicion FROM " + tabla + " WHERE grupo= '" + grupo + "' ORDER BY posicion DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["posicion"]) + 1);
			}
			return 1;
		}
	}

	public void GrabarLineaHistorico(string codigo, int unico, int linea, string tabla)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string text = "INSERT INTO peticionesL" + tabla + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas) ";
		text = text + "VALUES (" + Conversions.ToString(unico) + ", " + Conversions.ToString(linea) + ", '" + codigo + "', '', '0', 'Ingresado', 0, 0, 0, 0, '', '', '', '', 0, 0)";
		OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
	}

	public void GrabarResultadoHistorico(string tabla, int unico, int linea, string parametro, string resultado, string unidad)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT lineas FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = Conversions.ToInteger(oleDbDataReader["lineas"]);
			}
		}
		num = checked(num + 1);
		string text = "UPDATE peticionesL" + tabla + " SET resultado" + num + "= '";
		text = text + "1|P|" + Strings.Left(parametro + "               ", 15) + "|" + resultado + "|" + unidad + "||||| |', estado= 'Validado', lineas= " + Conversions.ToString(num);
		text = text + " WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(linea);
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
	}

	public int IdDe(string campo, string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE " + campo + "= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["id"]);
			}
			return 0;
		}
	}

	public int SiguienteCorrelativo(string tipo, int dd = 0, int mm = 0, int aa = 0, string codigo = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "";
		if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
		{
			cmdText = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? "SELECT correlativo FROM correlativosL WHERE tipo= 'P'" : ("SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1;
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "";
			if (num == 0)
			{
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					num = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? 1 : (Conversions.ToInteger(codigo) * 1000000 + 1));
				}
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '')") : ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')"));
				}
			}
			else if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
			{
				cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? "UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'P'" : ("UPDATE correlativosL SET correlativo= correlativo + 1 WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
			}
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			return num;
		}
	}

	public string SgteLinea(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " ORDER BY linea DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["linea"]) + 1).ToString();
			}
			return "1";
		}
	}

	public string SgteMedico()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 7 ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["codigo"]) + 1).ToString();
			}
			return "1";
		}
	}

	public bool ExisteOrden(DateTime fecha, int orden)
	{
		string text = fecha.Year.ToString();
		if (!volumen | (volumen & dual & (Operators.CompareString(text, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0)))
		{
			text = "";
		}
		string cmdText = default;
		if (Operators.CompareString(ncorrel, "diario", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(fecha.Day) + " AND mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND diario= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "mensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND mensual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "anual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE aa=" + Conversions.ToString(fecha.Year) + " AND anual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "unico", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE unico= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(fecha.Day) + " AND mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND gdiario= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gmensual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE mm= " + Conversions.ToString(fecha.Month) + " AND aa= " + Conversions.ToString(fecha.Year) + " AND gmensual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "ganual", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE aa=" + Conversions.ToString(fecha.Year) + " AND ganual= " + Conversions.ToString(orden);
		}
		if (Operators.CompareString(ncorrel, "gunico", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM ordenesL" + text + " WHERE gunico= " + Conversions.ToString(orden);
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExistePacienteExamen(string tabla, int unico, string examen)
	{
		string cmdText = "SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND examen= '" + examen + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExistePacienteExamen(string tabla, int unico, string examen, string parametro)
	{
		string cmdText = "SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND examen= '" + examen + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					int num = Conversions.ToInteger(oleDbDataReader["lineas"]) - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							string str = oleDbDataReader[num2 + 16].ToString();
							if (Operators.CompareString(parametro, Strings.Mid(str, 5, 15).Trim(), TextCompare: false) == 0)
							{
								return true;
							}
							num2++;
							continue;
						}
						break;
					}
				}
			}
			return false;
		}
	}

	public int LineaPrestacion(string tabla, int unico, string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND examen= '" + examen + "' AND estado<> 'Eliminado'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["linea"]);
			}
			return 0;
		}
	}

	public string AsociadoDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE asociado2= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public int CantidadDeExamenes(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT Count(linea) AS cantidad FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND muestra<> '1' AND estado<> 'Eliminado'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["cantidad"]);
			}
			return 0;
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
