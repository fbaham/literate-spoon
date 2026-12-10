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
public class Menu65_DefinicionesComplementarias : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PEle8")]
	private Panel _PEle8;

	[AccessedThroughProperty("L8")]
	private Label _L8;

	[AccessedThroughProperty("BModificarE8")]
	private Button _BModificarE8;

	[AccessedThroughProperty("BCambiarE8")]
	private Button _BCambiarE8;

	[AccessedThroughProperty("DGVElemento8")]
	private DataGridView _DGVElemento8;

	[AccessedThroughProperty("BCrearE8")]
	private Button _BCrearE8;

	[AccessedThroughProperty("GBElemento8")]
	private GroupBox _GBElemento8;

	[AccessedThroughProperty("TBAccesoE8")]
	private TextBox _TBAccesoE8;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("CHBSE8")]
	private CheckBox _CHBSE8;

	[AccessedThroughProperty("CHBE8")]
	private CheckBox _CHBE8;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TBIdE8")]
	private TextBox _TBIdE8;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TBNombreE8")]
	private TextBox _TBNombreE8;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBCodigoE8")]
	private TextBox _TBCodigoE8;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TBElemento8")]
	private TextBox _TBElemento8;

	[AccessedThroughProperty("BListarE8")]
	private Button _BListarE8;

	[AccessedThroughProperty("BEliminarE8")]
	private Button _BEliminarE8;

	[AccessedThroughProperty("BCancelarE8")]
	private Button _BCancelarE8;

	[AccessedThroughProperty("BAceptarE8")]
	private Button _BAceptarE8;

	[AccessedThroughProperty("PEle9")]
	private Panel _PEle9;

	[AccessedThroughProperty("L9")]
	private Label _L9;

	[AccessedThroughProperty("BModificarE9")]
	private Button _BModificarE9;

	[AccessedThroughProperty("BCambiarE9")]
	private Button _BCambiarE9;

	[AccessedThroughProperty("DGVElemento9")]
	private DataGridView _DGVElemento9;

	[AccessedThroughProperty("BCrearE9")]
	private Button _BCrearE9;

	[AccessedThroughProperty("GBElemento9")]
	private GroupBox _GBElemento9;

	[AccessedThroughProperty("TBAccesoE9")]
	private TextBox _TBAccesoE9;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("CHBSE9")]
	private CheckBox _CHBSE9;

	[AccessedThroughProperty("CHBE9")]
	private CheckBox _CHBE9;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("TBIdE9")]
	private TextBox _TBIdE9;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBNombreE9")]
	private TextBox _TBNombreE9;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBCodigoE9")]
	private TextBox _TBCodigoE9;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TBElemento9")]
	private TextBox _TBElemento9;

	[AccessedThroughProperty("BListarE9")]
	private Button _BListarE9;

	[AccessedThroughProperty("BEliminarE9")]
	private Button _BEliminarE9;

	[AccessedThroughProperty("BCancelarE9")]
	private Button _BCancelarE9;

	[AccessedThroughProperty("BAceptarE9")]
	private Button _BAceptarE9;

	[AccessedThroughProperty("PEle10")]
	private Panel _PEle10;

	[AccessedThroughProperty("L10")]
	private Label _L10;

	[AccessedThroughProperty("BModificarE10")]
	private Button _BModificarE10;

	[AccessedThroughProperty("BCambiarE10")]
	private Button _BCambiarE10;

	[AccessedThroughProperty("DGVElemento10")]
	private DataGridView _DGVElemento10;

	[AccessedThroughProperty("BCrearE10")]
	private Button _BCrearE10;

	[AccessedThroughProperty("GBElemento10")]
	private GroupBox _GBElemento10;

	[AccessedThroughProperty("TBAccesoE10")]
	private TextBox _TBAccesoE10;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("CHBSE10")]
	private CheckBox _CHBSE10;

	[AccessedThroughProperty("CHBE10")]
	private CheckBox _CHBE10;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("TBIdE10")]
	private TextBox _TBIdE10;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TBNombreE10")]
	private TextBox _TBNombreE10;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("TBCodigoE10")]
	private TextBox _TBCodigoE10;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("TBElemento10")]
	private TextBox _TBElemento10;

	[AccessedThroughProperty("BListarE10")]
	private Button _BListarE10;

	[AccessedThroughProperty("BEliminarE10")]
	private Button _BEliminarE10;

	[AccessedThroughProperty("BCancelarE10")]
	private Button _BCancelarE10;

	[AccessedThroughProperty("BAceptarE10")]
	private Button _BAceptarE10;

	[AccessedThroughProperty("PEle16")]
	private Panel _PEle16;

	[AccessedThroughProperty("L16")]
	private Label _L16;

	[AccessedThroughProperty("BModificarE16")]
	private Button _BModificarE16;

	[AccessedThroughProperty("BCambiarE16")]
	private Button _BCambiarE16;

	[AccessedThroughProperty("DGVElemento16")]
	private DataGridView _DGVElemento16;

	[AccessedThroughProperty("BCrearE16")]
	private Button _BCrearE16;

	[AccessedThroughProperty("GBElemento16")]
	private GroupBox _GBElemento16;

	[AccessedThroughProperty("TBAccesoE16")]
	private TextBox _TBAccesoE16;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CHBSE16")]
	private CheckBox _CHBSE16;

	[AccessedThroughProperty("CHBE16")]
	private CheckBox _CHBE16;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBIdE16")]
	private TextBox _TBIdE16;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBNombreE16")]
	private TextBox _TBNombreE16;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBCodigoE16")]
	private TextBox _TBCodigoE16;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBElemento16")]
	private TextBox _TBElemento16;

	[AccessedThroughProperty("BListarE16")]
	private Button _BListarE16;

	[AccessedThroughProperty("BEliminarE16")]
	private Button _BEliminarE16;

	[AccessedThroughProperty("BCancelarE16")]
	private Button _BCancelarE16;

	[AccessedThroughProperty("BAceptarE16")]
	private Button _BAceptarE16;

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

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMICostos")]
	private ToolStripMenuItem _TSMICostos;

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

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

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

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBPlural8")]
	private TextBox _TBPlural8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBPlural9")]
	private TextBox _TBPlural9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBPlural10")]
	private TextBox _TBPlural10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBPlural16")]
	private TextBox _TBPlural16;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("CBElemento8")]
	private ComboBox _CBElemento8;

	[AccessedThroughProperty("CBElemento9")]
	private ComboBox _CBElemento9;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CBElemento10")]
	private ComboBox _CBElemento10;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("CBElemento16")]
	private ComboBox _CBElemento16;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	private string servidorlab;

	private string servidorweb;

	private string perfil;

	private string idweb;

	private string codigoE8;

	private string codigoE9;

	private string codigoE10;

	private string codigoE16;

	private bool nuevo8;

	private bool nuevo9;

	private bool nuevo10;

	private bool nuevo16;

	private bool renombrar8;

	private bool renombrar9;

	private bool renombrar10;

	private bool renombrar16;

	private bool proceso8;

	private bool proceso9;

	private bool proceso10;

	private bool proceso16;

	private bool admin;

	private bool soporte;

	private bool activoweb;

	private DateTime finicio;

	internal virtual Panel PEle8
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle8 = value;
		}
	}

	internal virtual Label L8
	{
		[DebuggerNonUserCode]
		get
		{
			return _L8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L8 = value;
		}
	}

	internal virtual Button BModificarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE8 != null)
			{
				_BModificarE8.Click -= BModificarE8_Click;
			}
			_BModificarE8 = value;
			if (_BModificarE8 != null)
			{
				_BModificarE8.Click += BModificarE8_Click;
			}
		}
	}

	internal virtual Button BCambiarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE8 != null)
			{
				_BCambiarE8.Click -= BCambiarE8_Click;
			}
			_BCambiarE8 = value;
			if (_BCambiarE8 != null)
			{
				_BCambiarE8.Click += BCambiarE8_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento8 != null)
			{
				_DGVElemento8.CurrentCellChanged -= DGVElemento8_CurrentCellChanged;
			}
			_DGVElemento8 = value;
			if (_DGVElemento8 != null)
			{
				_DGVElemento8.CurrentCellChanged += DGVElemento8_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE8 != null)
			{
				_BCrearE8.Click -= BCrearE8_Click;
			}
			_BCrearE8 = value;
			if (_BCrearE8 != null)
			{
				_BCrearE8.Click += BCrearE8_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento8 = value;
		}
	}

	internal virtual TextBox TBAccesoE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE8 = value;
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

	internal virtual CheckBox CHBSE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE8 = value;
		}
	}

	internal virtual CheckBox CHBE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE8 = value;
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

	internal virtual TextBox TBIdE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE8 = value;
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

	internal virtual TextBox TBNombreE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE8 = value;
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

	internal virtual TextBox TBCodigoE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE8 = value;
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

	internal virtual TextBox TBElemento8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento8 = value;
		}
	}

	internal virtual Button BListarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE8 != null)
			{
				_BListarE8.Click -= BListarE8_Click;
			}
			_BListarE8 = value;
			if (_BListarE8 != null)
			{
				_BListarE8.Click += BListarE8_Click;
			}
		}
	}

	internal virtual Button BEliminarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE8 != null)
			{
				_BEliminarE8.MouseDown -= BEliminarE8_MouseDown;
				_BEliminarE8.Click -= BEliminarE8_Click;
			}
			_BEliminarE8 = value;
			if (_BEliminarE8 != null)
			{
				_BEliminarE8.MouseDown += BEliminarE8_MouseDown;
				_BEliminarE8.Click += BEliminarE8_Click;
			}
		}
	}

	internal virtual Button BCancelarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE8 != null)
			{
				_BCancelarE8.Click -= BCancelarE8_Click;
			}
			_BCancelarE8 = value;
			if (_BCancelarE8 != null)
			{
				_BCancelarE8.Click += BCancelarE8_Click;
			}
		}
	}

	internal virtual Button BAceptarE8
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE8 != null)
			{
				_BAceptarE8.Click -= BAceptarE8_Click;
			}
			_BAceptarE8 = value;
			if (_BAceptarE8 != null)
			{
				_BAceptarE8.Click += BAceptarE8_Click;
			}
		}
	}

	internal virtual Panel PEle9
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle9 = value;
		}
	}

	internal virtual Label L9
	{
		[DebuggerNonUserCode]
		get
		{
			return _L9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L9 = value;
		}
	}

	internal virtual Button BModificarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE9 != null)
			{
				_BModificarE9.Click -= BModificarE9_Click;
			}
			_BModificarE9 = value;
			if (_BModificarE9 != null)
			{
				_BModificarE9.Click += BModificarE9_Click;
			}
		}
	}

	internal virtual Button BCambiarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE9 != null)
			{
				_BCambiarE9.Click -= BCambiarE9_Click;
			}
			_BCambiarE9 = value;
			if (_BCambiarE9 != null)
			{
				_BCambiarE9.Click += BCambiarE9_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento9 != null)
			{
				_DGVElemento9.CurrentCellChanged -= DGVElemento9_CurrentCellChanged;
			}
			_DGVElemento9 = value;
			if (_DGVElemento9 != null)
			{
				_DGVElemento9.CurrentCellChanged += DGVElemento9_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE9 != null)
			{
				_BCrearE9.Click -= BCrearE9_Click;
			}
			_BCrearE9 = value;
			if (_BCrearE9 != null)
			{
				_BCrearE9.Click += BCrearE9_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento9 = value;
		}
	}

	internal virtual TextBox TBAccesoE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE9 = value;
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

	internal virtual CheckBox CHBSE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE9 = value;
		}
	}

	internal virtual CheckBox CHBE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE9 = value;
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

	internal virtual TextBox TBIdE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE9 = value;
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

	internal virtual TextBox TBNombreE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE9 = value;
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

	internal virtual TextBox TBCodigoE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE9 = value;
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

	internal virtual TextBox TBElemento9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento9 = value;
		}
	}

	internal virtual Button BListarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE9 != null)
			{
				_BListarE9.Click -= BListarE9_Click;
			}
			_BListarE9 = value;
			if (_BListarE9 != null)
			{
				_BListarE9.Click += BListarE9_Click;
			}
		}
	}

	internal virtual Button BEliminarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE9 != null)
			{
				_BEliminarE9.MouseDown -= BEliminarE9_MouseDown;
				_BEliminarE9.Click -= BEliminarE9_Click;
			}
			_BEliminarE9 = value;
			if (_BEliminarE9 != null)
			{
				_BEliminarE9.MouseDown += BEliminarE9_MouseDown;
				_BEliminarE9.Click += BEliminarE9_Click;
			}
		}
	}

	internal virtual Button BCancelarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE9 != null)
			{
				_BCancelarE9.Click -= BCancelarE9_Click;
			}
			_BCancelarE9 = value;
			if (_BCancelarE9 != null)
			{
				_BCancelarE9.Click += BCancelarE9_Click;
			}
		}
	}

	internal virtual Button BAceptarE9
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE9 != null)
			{
				_BAceptarE9.Click -= BAceptarE9_Click;
			}
			_BAceptarE9 = value;
			if (_BAceptarE9 != null)
			{
				_BAceptarE9.Click += BAceptarE9_Click;
			}
		}
	}

	internal virtual Panel PEle10
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle10 = value;
		}
	}

	internal virtual Label L10
	{
		[DebuggerNonUserCode]
		get
		{
			return _L10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L10 = value;
		}
	}

	internal virtual Button BModificarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE10 != null)
			{
				_BModificarE10.Click -= BModificarE10_Click;
			}
			_BModificarE10 = value;
			if (_BModificarE10 != null)
			{
				_BModificarE10.Click += BModificarE10_Click;
			}
		}
	}

	internal virtual Button BCambiarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE10 != null)
			{
				_BCambiarE10.Click -= BCambiarE10_Click;
			}
			_BCambiarE10 = value;
			if (_BCambiarE10 != null)
			{
				_BCambiarE10.Click += BCambiarE10_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento10 != null)
			{
				_DGVElemento10.CurrentCellChanged -= DGVElemento10_CurrentCellChanged;
			}
			_DGVElemento10 = value;
			if (_DGVElemento10 != null)
			{
				_DGVElemento10.CurrentCellChanged += DGVElemento10_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE10 != null)
			{
				_BCrearE10.Click -= BCrearE10_Click;
			}
			_BCrearE10 = value;
			if (_BCrearE10 != null)
			{
				_BCrearE10.Click += BCrearE10_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento10 = value;
		}
	}

	internal virtual TextBox TBAccesoE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE10 = value;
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

	internal virtual CheckBox CHBSE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE10 = value;
		}
	}

	internal virtual CheckBox CHBE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE10 = value;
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

	internal virtual TextBox TBIdE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE10 = value;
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

	internal virtual TextBox TBNombreE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE10 = value;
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

	internal virtual TextBox TBCodigoE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE10 = value;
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

	internal virtual TextBox TBElemento10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento10 = value;
		}
	}

	internal virtual Button BListarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE10 != null)
			{
				_BListarE10.Click -= BListarE10_Click;
			}
			_BListarE10 = value;
			if (_BListarE10 != null)
			{
				_BListarE10.Click += BListarE10_Click;
			}
		}
	}

	internal virtual Button BEliminarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE10 != null)
			{
				_BEliminarE10.MouseDown -= BEliminarE10_MouseDown;
				_BEliminarE10.Click -= BEliminarE10_Click;
			}
			_BEliminarE10 = value;
			if (_BEliminarE10 != null)
			{
				_BEliminarE10.MouseDown += BEliminarE10_MouseDown;
				_BEliminarE10.Click += BEliminarE10_Click;
			}
		}
	}

	internal virtual Button BCancelarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE10 != null)
			{
				_BCancelarE10.Click -= BCancelarE10_Click;
			}
			_BCancelarE10 = value;
			if (_BCancelarE10 != null)
			{
				_BCancelarE10.Click += BCancelarE10_Click;
			}
		}
	}

	internal virtual Button BAceptarE10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE10 != null)
			{
				_BAceptarE10.Click -= BAceptarE10_Click;
			}
			_BAceptarE10 = value;
			if (_BAceptarE10 != null)
			{
				_BAceptarE10.Click += BAceptarE10_Click;
			}
		}
	}

	internal virtual Panel PEle16
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle16 = value;
		}
	}

	internal virtual Label L16
	{
		[DebuggerNonUserCode]
		get
		{
			return _L16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L16 = value;
		}
	}

	internal virtual Button BModificarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE16 != null)
			{
				_BModificarE16.Click -= BModificarE16_Click;
			}
			_BModificarE16 = value;
			if (_BModificarE16 != null)
			{
				_BModificarE16.Click += BModificarE16_Click;
			}
		}
	}

	internal virtual Button BCambiarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE16 != null)
			{
				_BCambiarE16.Click -= BCambiarE16_Click;
			}
			_BCambiarE16 = value;
			if (_BCambiarE16 != null)
			{
				_BCambiarE16.Click += BCambiarE16_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento16
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento16 != null)
			{
				_DGVElemento16.CurrentCellChanged -= DGVElemento16_CurrentCellChanged;
			}
			_DGVElemento16 = value;
			if (_DGVElemento16 != null)
			{
				_DGVElemento16.CurrentCellChanged += DGVElemento16_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE16 != null)
			{
				_BCrearE16.Click -= BCrearE16_Click;
			}
			_BCrearE16 = value;
			if (_BCrearE16 != null)
			{
				_BCrearE16.Click += BCrearE16_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento16 = value;
		}
	}

	internal virtual TextBox TBAccesoE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE16 = value;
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

	internal virtual CheckBox CHBSE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE16 = value;
		}
	}

	internal virtual CheckBox CHBE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE16 = value;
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

	internal virtual TextBox TBIdE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE16 = value;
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

	internal virtual TextBox TBNombreE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE16 = value;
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

	internal virtual TextBox TBCodigoE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE16 = value;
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

	internal virtual TextBox TBElemento16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento16 = value;
		}
	}

	internal virtual Button BListarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE16 != null)
			{
				_BListarE16.Click -= BListarE16_Click;
			}
			_BListarE16 = value;
			if (_BListarE16 != null)
			{
				_BListarE16.Click += BListarE16_Click;
			}
		}
	}

	internal virtual Button BEliminarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE16 != null)
			{
				_BEliminarE16.MouseDown -= BEliminarE16_MouseDown;
				_BEliminarE16.Click -= BEliminarE16_Click;
			}
			_BEliminarE16 = value;
			if (_BEliminarE16 != null)
			{
				_BEliminarE16.MouseDown += BEliminarE16_MouseDown;
				_BEliminarE16.Click += BEliminarE16_Click;
			}
		}
	}

	internal virtual Button BCancelarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE16 != null)
			{
				_BCancelarE16.Click -= BCancelarE16_Click;
			}
			_BCancelarE16 = value;
			if (_BCancelarE16 != null)
			{
				_BCancelarE16.Click += BCancelarE16_Click;
			}
		}
	}

	internal virtual Button BAceptarE16
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE16 != null)
			{
				_BAceptarE16.Click -= BAceptarE16_Click;
			}
			_BAceptarE16 = value;
			if (_BAceptarE16 != null)
			{
				_BAceptarE16.Click += BAceptarE16_Click;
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
				_TSMIAdicionales.Click -= TSMIComplementarios_Click;
				_TSMIAdicionales.Click -= TSMIAdicionales_Click;
			}
			_TSMIAdicionales = value;
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click += TSMIComplementarios_Click;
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
			_TSMIComplementarios = value;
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

	internal virtual TextBox TBPlural8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural8 = value;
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

	internal virtual TextBox TBPlural9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural9 = value;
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

	internal virtual TextBox TBPlural10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural10 = value;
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

	internal virtual TextBox TBPlural16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural16 = value;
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

	internal virtual ComboBox CBElemento8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBElemento8 = value;
		}
	}

	internal virtual ComboBox CBElemento9
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBElemento9 = value;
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

	internal virtual ComboBox CBElemento10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBElemento10 = value;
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

	internal virtual ComboBox CBElemento16
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBElemento16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBElemento16 = value;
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

	[DebuggerNonUserCode]
	public Menu65_DefinicionesComplementarias()
	{
		FormClosing += Me_FormClosing;
		Load += DefinicionesAdi_Load;
		Activated += DefinAdi_Activated;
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
		this.PEle8 = new System.Windows.Forms.Panel();
		this.CBElemento8 = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBPlural8 = new System.Windows.Forms.TextBox();
		this.L8 = new System.Windows.Forms.Label();
		this._BModificarE8 = new System.Windows.Forms.Button();
		this._BModificarE8.Click += new System.EventHandler(this.BModificarE8_Click);
		this._BCambiarE8 = new System.Windows.Forms.Button();
		this._BCambiarE8.Click += new System.EventHandler(this.BCambiarE8_Click);
		this._DGVElemento8 = new System.Windows.Forms.DataGridView();
		this._DGVElemento8.CurrentCellChanged += new System.EventHandler(this.DGVElemento8_CurrentCellChanged);
		this._BCrearE8 = new System.Windows.Forms.Button();
		this._BCrearE8.Click += new System.EventHandler(this.BCrearE8_Click);
		this.GBElemento8 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE8 = new System.Windows.Forms.TextBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.CHBSE8 = new System.Windows.Forms.CheckBox();
		this.CHBE8 = new System.Windows.Forms.CheckBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBIdE8 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBNombreE8 = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBCodigoE8 = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBElemento8 = new System.Windows.Forms.TextBox();
		this._BListarE8 = new System.Windows.Forms.Button();
		this._BListarE8.Click += new System.EventHandler(this.BListarE8_Click);
		this._BEliminarE8 = new System.Windows.Forms.Button();
		this._BEliminarE8.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE8_MouseDown);
		this._BEliminarE8.Click += new System.EventHandler(this.BEliminarE8_Click);
		this._BCancelarE8 = new System.Windows.Forms.Button();
		this._BCancelarE8.Click += new System.EventHandler(this.BCancelarE8_Click);
		this._BAceptarE8 = new System.Windows.Forms.Button();
		this._BAceptarE8.Click += new System.EventHandler(this.BAceptarE8_Click);
		this.PEle9 = new System.Windows.Forms.Panel();
		this.CBElemento9 = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBPlural9 = new System.Windows.Forms.TextBox();
		this.L9 = new System.Windows.Forms.Label();
		this._BModificarE9 = new System.Windows.Forms.Button();
		this._BModificarE9.Click += new System.EventHandler(this.BModificarE9_Click);
		this._BCambiarE9 = new System.Windows.Forms.Button();
		this._BCambiarE9.Click += new System.EventHandler(this.BCambiarE9_Click);
		this._DGVElemento9 = new System.Windows.Forms.DataGridView();
		this._DGVElemento9.CurrentCellChanged += new System.EventHandler(this.DGVElemento9_CurrentCellChanged);
		this._BCrearE9 = new System.Windows.Forms.Button();
		this._BCrearE9.Click += new System.EventHandler(this.BCrearE9_Click);
		this.GBElemento9 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE9 = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.CHBSE9 = new System.Windows.Forms.CheckBox();
		this.CHBE9 = new System.Windows.Forms.CheckBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.TBIdE9 = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.TBNombreE9 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.TBCodigoE9 = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.TBElemento9 = new System.Windows.Forms.TextBox();
		this._BListarE9 = new System.Windows.Forms.Button();
		this._BListarE9.Click += new System.EventHandler(this.BListarE9_Click);
		this._BEliminarE9 = new System.Windows.Forms.Button();
		this._BEliminarE9.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE9_MouseDown);
		this._BEliminarE9.Click += new System.EventHandler(this.BEliminarE9_Click);
		this._BCancelarE9 = new System.Windows.Forms.Button();
		this._BCancelarE9.Click += new System.EventHandler(this.BCancelarE9_Click);
		this._BAceptarE9 = new System.Windows.Forms.Button();
		this._BAceptarE9.Click += new System.EventHandler(this.BAceptarE9_Click);
		this.PEle10 = new System.Windows.Forms.Panel();
		this.CBElemento10 = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBPlural10 = new System.Windows.Forms.TextBox();
		this.L10 = new System.Windows.Forms.Label();
		this._BModificarE10 = new System.Windows.Forms.Button();
		this._BModificarE10.Click += new System.EventHandler(this.BModificarE10_Click);
		this._BCambiarE10 = new System.Windows.Forms.Button();
		this._BCambiarE10.Click += new System.EventHandler(this.BCambiarE10_Click);
		this._DGVElemento10 = new System.Windows.Forms.DataGridView();
		this._DGVElemento10.CurrentCellChanged += new System.EventHandler(this.DGVElemento10_CurrentCellChanged);
		this._BCrearE10 = new System.Windows.Forms.Button();
		this._BCrearE10.Click += new System.EventHandler(this.BCrearE10_Click);
		this.GBElemento10 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE10 = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.CHBSE10 = new System.Windows.Forms.CheckBox();
		this.CHBE10 = new System.Windows.Forms.CheckBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.TBIdE10 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBNombreE10 = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.TBCodigoE10 = new System.Windows.Forms.TextBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.TBElemento10 = new System.Windows.Forms.TextBox();
		this._BListarE10 = new System.Windows.Forms.Button();
		this._BListarE10.Click += new System.EventHandler(this.BListarE10_Click);
		this._BEliminarE10 = new System.Windows.Forms.Button();
		this._BEliminarE10.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE10_MouseDown);
		this._BEliminarE10.Click += new System.EventHandler(this.BEliminarE10_Click);
		this._BCancelarE10 = new System.Windows.Forms.Button();
		this._BCancelarE10.Click += new System.EventHandler(this.BCancelarE10_Click);
		this._BAceptarE10 = new System.Windows.Forms.Button();
		this._BAceptarE10.Click += new System.EventHandler(this.BAceptarE10_Click);
		this.PEle16 = new System.Windows.Forms.Panel();
		this.CBElemento16 = new System.Windows.Forms.ComboBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBPlural16 = new System.Windows.Forms.TextBox();
		this.L16 = new System.Windows.Forms.Label();
		this._BModificarE16 = new System.Windows.Forms.Button();
		this._BModificarE16.Click += new System.EventHandler(this.BModificarE16_Click);
		this._BCambiarE16 = new System.Windows.Forms.Button();
		this._BCambiarE16.Click += new System.EventHandler(this.BCambiarE16_Click);
		this._DGVElemento16 = new System.Windows.Forms.DataGridView();
		this._DGVElemento16.CurrentCellChanged += new System.EventHandler(this.DGVElemento16_CurrentCellChanged);
		this._BCrearE16 = new System.Windows.Forms.Button();
		this._BCrearE16.Click += new System.EventHandler(this.BCrearE16_Click);
		this.GBElemento16 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE16 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.CHBSE16 = new System.Windows.Forms.CheckBox();
		this.CHBE16 = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBIdE16 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBNombreE16 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBCodigoE16 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBElemento16 = new System.Windows.Forms.TextBox();
		this._BListarE16 = new System.Windows.Forms.Button();
		this._BListarE16.Click += new System.EventHandler(this.BListarE16_Click);
		this._BEliminarE16 = new System.Windows.Forms.Button();
		this._BEliminarE16.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE16_MouseDown);
		this._BEliminarE16.Click += new System.EventHandler(this.BEliminarE16_Click);
		this._BAceptarE16 = new System.Windows.Forms.Button();
		this._BAceptarE16.Click += new System.EventHandler(this.BAceptarE16_Click);
		this._BCancelarE16 = new System.Windows.Forms.Button();
		this._BCancelarE16.Click += new System.EventHandler(this.BCancelarE16_Click);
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
		this._TSMIAdicionales.Click += new System.EventHandler(this.TSMIComplementarios_Click);
		this._TSMIAdicionales.Click += new System.EventHandler(this.TSMIAdicionales_Click);
		this.TSMIComplementarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos.Click += new System.EventHandler(this.TSMICostos_Click);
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
		this.PEle8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento8).BeginInit();
		this.GBElemento8.SuspendLayout();
		this.PEle9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento9).BeginInit();
		this.GBElemento9.SuspendLayout();
		this.PEle10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento10).BeginInit();
		this.GBElemento10.SuspendLayout();
		this.PEle16.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento16).BeginInit();
		this.GBElemento16.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.PEle8.BackColor = System.Drawing.Color.Transparent;
		this.PEle8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle8.Controls.Add(this.CBElemento8);
		this.PEle8.Controls.Add(this.Label10);
		this.PEle8.Controls.Add(this.Label1);
		this.PEle8.Controls.Add(this.TBPlural8);
		this.PEle8.Controls.Add(this.L8);
		this.PEle8.Controls.Add(this._BModificarE8);
		this.PEle8.Controls.Add(this._BCambiarE8);
		this.PEle8.Controls.Add(this._DGVElemento8);
		this.PEle8.Controls.Add(this._BCrearE8);
		this.PEle8.Controls.Add(this.GBElemento8);
		this.PEle8.Controls.Add(this.Label16);
		this.PEle8.Controls.Add(this.TBElemento8);
		this.PEle8.Controls.Add(this._BListarE8);
		this.PEle8.Controls.Add(this._BCancelarE8);
		this.PEle8.Controls.Add(this._BAceptarE8);
		this.PEle8.Controls.Add(this._BEliminarE8);
		System.Windows.Forms.Panel pEle = this.PEle8;
		System.Drawing.Point location = new System.Drawing.Point(59, 31);
		pEle.Location = location;
		this.PEle8.Name = "PEle8";
		System.Windows.Forms.Panel pEle2 = this.PEle8;
		System.Drawing.Size size = new System.Drawing.Size(309, 318);
		pEle2.Size = size;
		this.PEle8.TabIndex = 50;
		this.CBElemento8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento8.Enabled = false;
		this.CBElemento8.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento = this.CBElemento8;
		location = new System.Drawing.Point(111, 57);
		cBElemento.Location = location;
		this.CBElemento8.Name = "CBElemento8";
		System.Windows.Forms.ComboBox cBElemento2 = this.CBElemento8;
		size = new System.Drawing.Size(180, 21);
		cBElemento2.Size = size;
		this.CBElemento8.TabIndex = 69;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label = this.Label10;
		location = new System.Drawing.Point(12, 61);
		label.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label2 = this.Label10;
		size = new System.Drawing.Size(99, 13);
		label2.Size = size;
		this.Label10.TabIndex = 68;
		this.Label10.Text = "Obligatorio para";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(27, 35);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.Label1.TabIndex = 156;
		this.Label1.Text = "Plural";
		this.TBPlural8.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural = this.TBPlural8;
		location = new System.Drawing.Point(70, 31);
		tBPlural.Location = location;
		this.TBPlural8.MaxLength = 50;
		this.TBPlural8.Name = "TBPlural8";
		this.TBPlural8.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural2 = this.TBPlural8;
		size = new System.Drawing.Size(151, 23);
		tBPlural2.Size = size;
		this.TBPlural8.TabIndex = 155;
		this.L8.AutoSize = true;
		this.L8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l = this.L8;
		location = new System.Drawing.Point(14, 166);
		l.Location = location;
		this.L8.Name = "L8";
		System.Windows.Forms.Label l2 = this.L8;
		size = new System.Drawing.Size(16, 13);
		l2.Size = size;
		this.L8.TabIndex = 145;
		this.L8.Text = "#";
		System.Windows.Forms.Button bModificarE = this._BModificarE8;
		location = new System.Drawing.Point(84, 288);
		bModificarE.Location = location;
		this._BModificarE8.Name = "BModificarE8";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE8;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE8.TabIndex = 61;
		this._BModificarE8.Text = "Modificar";
		this._BModificarE8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE = this._BCambiarE8;
		location = new System.Drawing.Point(230, 6);
		bCambiarE.Location = location;
		this._BCambiarE8.Name = "BCambiarE8";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE8;
		size = new System.Drawing.Size(67, 24);
		bCambiarE2.Size = size;
		this._BCambiarE8.TabIndex = 60;
		this._BCambiarE8.Text = "Cambiar";
		this._BCambiarE8.UseVisualStyleBackColor = true;
		this._DGVElemento8.AllowUserToAddRows = false;
		this._DGVElemento8.AllowUserToDeleteRows = false;
		this._DGVElemento8.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this._DGVElemento8;
		location = new System.Drawing.Point(11, 180);
		dGVElemento.Location = location;
		this._DGVElemento8.Name = "DGVElemento8";
		this._DGVElemento8.RowHeadersWidth = 24;
		this._DGVElemento8.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento2 = this._DGVElemento8;
		size = new System.Drawing.Size(283, 103);
		dGVElemento2.Size = size;
		this._DGVElemento8.TabIndex = 59;
		System.Windows.Forms.Button bCrearE = this._BCrearE8;
		location = new System.Drawing.Point(11, 288);
		bCrearE.Location = location;
		this._BCrearE8.Name = "BCrearE8";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE8;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE8.TabIndex = 58;
		this._BCrearE8.Text = "Crear";
		this._BCrearE8.UseVisualStyleBackColor = true;
		this.GBElemento8.Controls.Add(this.TBAccesoE8);
		this.GBElemento8.Controls.Add(this.Label30);
		this.GBElemento8.Controls.Add(this.CHBSE8);
		this.GBElemento8.Controls.Add(this.CHBE8);
		this.GBElemento8.Controls.Add(this.Label13);
		this.GBElemento8.Controls.Add(this.TBIdE8);
		this.GBElemento8.Controls.Add(this.Label14);
		this.GBElemento8.Controls.Add(this.TBNombreE8);
		this.GBElemento8.Controls.Add(this.Label15);
		this.GBElemento8.Controls.Add(this.TBCodigoE8);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento8;
		location = new System.Drawing.Point(9, 77);
		gBElemento.Location = location;
		this.GBElemento8.Name = "GBElemento8";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento8;
		size = new System.Drawing.Size(289, 96);
		gBElemento2.Size = size;
		this.GBElemento8.TabIndex = 55;
		this.GBElemento8.TabStop = false;
		this.TBAccesoE8.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE = this.TBAccesoE8;
		location = new System.Drawing.Point(214, 65);
		tBAccesoE.Location = location;
		this.TBAccesoE8.MaxLength = 10;
		this.TBAccesoE8.Name = "TBAccesoE8";
		this.TBAccesoE8.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE2 = this.TBAccesoE8;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE2.Size = size;
		this.TBAccesoE8.TabIndex = 67;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label30;
		location = new System.Drawing.Point(165, 69);
		label5.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label6 = this.Label30;
		size = new System.Drawing.Size(47, 13);
		label6.Size = size;
		this.Label30.TabIndex = 66;
		this.Label30.Text = "Acceso";
		this.CHBSE8.AutoSize = true;
		this.CHBSE8.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE = this.CHBSE8;
		location = new System.Drawing.Point(214, 18);
		cHBSE.Location = location;
		this.CHBSE8.Name = "CHBSE8";
		System.Windows.Forms.CheckBox cHBSE2 = this.CHBSE8;
		size = new System.Drawing.Size(68, 17);
		cHBSE2.Size = size;
		this.CHBSE8.TabIndex = 63;
		this.CHBSE8.Text = "Selecto";
		this.CHBSE8.UseVisualStyleBackColor = true;
		this.CHBE8.AutoSize = true;
		this.CHBE8.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE = this.CHBE8;
		location = new System.Drawing.Point(123, 18);
		cHBE.Location = location;
		this.CHBE8.Name = "CHBE8";
		System.Windows.Forms.CheckBox cHBE2 = this.CHBE8;
		size = new System.Drawing.Size(82, 17);
		cHBE2.Size = size;
		this.CHBE8.TabIndex = 62;
		this.CHBE8.Text = "Habilitado";
		this.CHBE8.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label13;
		location = new System.Drawing.Point(2, 69);
		label7.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label8 = this.Label13;
		size = new System.Drawing.Size(56, 13);
		label8.Size = size;
		this.Label13.TabIndex = 60;
		this.Label13.Text = "Id/Desc.";
		this.TBIdE8.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE = this.TBIdE8;
		location = new System.Drawing.Point(61, 65);
		tBIdE.Location = location;
		this.TBIdE8.MaxLength = 25;
		this.TBIdE8.Name = "TBIdE8";
		this.TBIdE8.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE2 = this.TBIdE8;
		size = new System.Drawing.Size(97, 23);
		tBIdE2.Size = size;
		this.TBIdE8.TabIndex = 59;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label14;
		location = new System.Drawing.Point(2, 44);
		label9.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label10 = this.Label14;
		size = new System.Drawing.Size(52, 13);
		label10.Size = size;
		this.Label14.TabIndex = 58;
		this.Label14.Text = "Nombre";
		this.TBNombreE8.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE = this.TBNombreE8;
		location = new System.Drawing.Point(61, 40);
		tBNombreE.Location = location;
		this.TBNombreE8.MaxLength = 50;
		this.TBNombreE8.Name = "TBNombreE8";
		this.TBNombreE8.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE2 = this.TBNombreE8;
		size = new System.Drawing.Size(220, 23);
		tBNombreE2.Size = size;
		this.TBNombreE8.TabIndex = 57;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label15;
		location = new System.Drawing.Point(2, 19);
		label11.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label12 = this.Label15;
		size = new System.Drawing.Size(47, 13);
		label12.Size = size;
		this.Label15.TabIndex = 56;
		this.Label15.Text = "Código";
		this.TBCodigoE8.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE8;
		location = new System.Drawing.Point(61, 15);
		tBCodigoE.Location = location;
		this.TBCodigoE8.MaxLength = 5;
		this.TBCodigoE8.Name = "TBCodigoE8";
		this.TBCodigoE8.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE8;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE8.TabIndex = 55;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label16;
		location = new System.Drawing.Point(6, 10);
		label13.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label14 = this.Label16;
		size = new System.Drawing.Size(60, 13);
		label14.Size = size;
		this.Label16.TabIndex = 54;
		this.Label16.Text = "Elemento";
		this.TBElemento8.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento = this.TBElemento8;
		location = new System.Drawing.Point(70, 6);
		tBElemento.Location = location;
		this.TBElemento8.MaxLength = 50;
		this.TBElemento8.Name = "TBElemento8";
		this.TBElemento8.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento2 = this.TBElemento8;
		size = new System.Drawing.Size(151, 23);
		tBElemento2.Size = size;
		this.TBElemento8.TabIndex = 53;
		System.Windows.Forms.Button bListarE = this._BListarE8;
		location = new System.Drawing.Point(230, 288);
		bListarE.Location = location;
		this._BListarE8.Name = "BListarE8";
		System.Windows.Forms.Button bListarE2 = this._BListarE8;
		size = new System.Drawing.Size(67, 24);
		bListarE2.Size = size;
		this._BListarE8.TabIndex = 63;
		this._BListarE8.Text = "Fusionar";
		this._BListarE8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE8;
		location = new System.Drawing.Point(157, 288);
		bEliminarE.Location = location;
		this._BEliminarE8.Name = "BEliminarE8";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE8;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE8.TabIndex = 62;
		this._BEliminarE8.Text = "Eliminar";
		this._BEliminarE8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE8;
		location = new System.Drawing.Point(230, 288);
		bCancelarE.Location = location;
		this._BCancelarE8.Name = "BCancelarE8";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE8;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE8.TabIndex = 57;
		this._BCancelarE8.Text = "Cancelar";
		this._BCancelarE8.UseVisualStyleBackColor = true;
		this._BCancelarE8.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE8;
		location = new System.Drawing.Point(157, 288);
		bAceptarE.Location = location;
		this._BAceptarE8.Name = "BAceptarE8";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE8;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE8.TabIndex = 56;
		this._BAceptarE8.Text = "Aceptar";
		this._BAceptarE8.UseVisualStyleBackColor = true;
		this._BAceptarE8.Visible = false;
		this.PEle9.BackColor = System.Drawing.Color.Transparent;
		this.PEle9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle9.Controls.Add(this.CBElemento9);
		this.PEle9.Controls.Add(this.Label11);
		this.PEle9.Controls.Add(this.Label7);
		this.PEle9.Controls.Add(this.TBPlural9);
		this.PEle9.Controls.Add(this.L9);
		this.PEle9.Controls.Add(this._BModificarE9);
		this.PEle9.Controls.Add(this._BCambiarE9);
		this.PEle9.Controls.Add(this._DGVElemento9);
		this.PEle9.Controls.Add(this._BCrearE9);
		this.PEle9.Controls.Add(this.GBElemento9);
		this.PEle9.Controls.Add(this.Label20);
		this.PEle9.Controls.Add(this.TBElemento9);
		this.PEle9.Controls.Add(this._BListarE9);
		this.PEle9.Controls.Add(this._BEliminarE9);
		this.PEle9.Controls.Add(this._BCancelarE9);
		this.PEle9.Controls.Add(this._BAceptarE9);
		System.Windows.Forms.Panel pEle3 = this.PEle9;
		location = new System.Drawing.Point(532, 31);
		pEle3.Location = location;
		this.PEle9.Name = "PEle9";
		System.Windows.Forms.Panel pEle4 = this.PEle9;
		size = new System.Drawing.Size(309, 318);
		pEle4.Size = size;
		this.PEle9.TabIndex = 51;
		this.CBElemento9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento9.Enabled = false;
		this.CBElemento9.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento3 = this.CBElemento9;
		location = new System.Drawing.Point(110, 57);
		cBElemento3.Location = location;
		this.CBElemento9.Name = "CBElemento9";
		System.Windows.Forms.ComboBox cBElemento4 = this.CBElemento9;
		size = new System.Drawing.Size(180, 21);
		cBElemento4.Size = size;
		this.CBElemento9.TabIndex = 71;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(12, 61);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(99, 13);
		label16.Size = size;
		this.Label11.TabIndex = 70;
		this.Label11.Text = "Obligatorio para";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(27, 35);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(39, 13);
		label18.Size = size;
		this.Label7.TabIndex = 156;
		this.Label7.Text = "Plural";
		this.TBPlural9.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural3 = this.TBPlural9;
		location = new System.Drawing.Point(70, 31);
		tBPlural3.Location = location;
		this.TBPlural9.MaxLength = 50;
		this.TBPlural9.Name = "TBPlural9";
		this.TBPlural9.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural4 = this.TBPlural9;
		size = new System.Drawing.Size(151, 23);
		tBPlural4.Size = size;
		this.TBPlural9.TabIndex = 155;
		this.L9.AutoSize = true;
		this.L9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l3 = this.L9;
		location = new System.Drawing.Point(15, 166);
		l3.Location = location;
		this.L9.Name = "L9";
		System.Windows.Forms.Label l4 = this.L9;
		size = new System.Drawing.Size(16, 13);
		l4.Size = size;
		this.L9.TabIndex = 145;
		this.L9.Text = "#";
		System.Windows.Forms.Button bModificarE3 = this._BModificarE9;
		location = new System.Drawing.Point(84, 288);
		bModificarE3.Location = location;
		this._BModificarE9.Name = "BModificarE9";
		System.Windows.Forms.Button bModificarE4 = this._BModificarE9;
		size = new System.Drawing.Size(67, 24);
		bModificarE4.Size = size;
		this._BModificarE9.TabIndex = 61;
		this._BModificarE9.Text = "Modificar";
		this._BModificarE9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE3 = this._BCambiarE9;
		location = new System.Drawing.Point(230, 6);
		bCambiarE3.Location = location;
		this._BCambiarE9.Name = "BCambiarE9";
		System.Windows.Forms.Button bCambiarE4 = this._BCambiarE9;
		size = new System.Drawing.Size(67, 24);
		bCambiarE4.Size = size;
		this._BCambiarE9.TabIndex = 60;
		this._BCambiarE9.Text = "Cambiar";
		this._BCambiarE9.UseVisualStyleBackColor = true;
		this._DGVElemento9.AllowUserToAddRows = false;
		this._DGVElemento9.AllowUserToDeleteRows = false;
		this._DGVElemento9.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento3 = this._DGVElemento9;
		location = new System.Drawing.Point(9, 180);
		dGVElemento3.Location = location;
		this._DGVElemento9.Name = "DGVElemento9";
		this._DGVElemento9.RowHeadersWidth = 24;
		this._DGVElemento9.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento4 = this._DGVElemento9;
		size = new System.Drawing.Size(285, 104);
		dGVElemento4.Size = size;
		this._DGVElemento9.TabIndex = 59;
		System.Windows.Forms.Button bCrearE3 = this._BCrearE9;
		location = new System.Drawing.Point(11, 288);
		bCrearE3.Location = location;
		this._BCrearE9.Name = "BCrearE9";
		System.Windows.Forms.Button bCrearE4 = this._BCrearE9;
		size = new System.Drawing.Size(67, 24);
		bCrearE4.Size = size;
		this._BCrearE9.TabIndex = 58;
		this._BCrearE9.Text = "Crear";
		this._BCrearE9.UseVisualStyleBackColor = true;
		this.GBElemento9.Controls.Add(this.TBAccesoE9);
		this.GBElemento9.Controls.Add(this.Label29);
		this.GBElemento9.Controls.Add(this.CHBSE9);
		this.GBElemento9.Controls.Add(this.CHBE9);
		this.GBElemento9.Controls.Add(this.Label17);
		this.GBElemento9.Controls.Add(this.TBIdE9);
		this.GBElemento9.Controls.Add(this.Label18);
		this.GBElemento9.Controls.Add(this.TBNombreE9);
		this.GBElemento9.Controls.Add(this.Label19);
		this.GBElemento9.Controls.Add(this.TBCodigoE9);
		System.Windows.Forms.GroupBox gBElemento3 = this.GBElemento9;
		location = new System.Drawing.Point(9, 76);
		gBElemento3.Location = location;
		this.GBElemento9.Name = "GBElemento9";
		System.Windows.Forms.GroupBox gBElemento4 = this.GBElemento9;
		size = new System.Drawing.Size(289, 97);
		gBElemento4.Size = size;
		this.GBElemento9.TabIndex = 55;
		this.GBElemento9.TabStop = false;
		this.TBAccesoE9.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE3 = this.TBAccesoE9;
		location = new System.Drawing.Point(214, 65);
		tBAccesoE3.Location = location;
		this.TBAccesoE9.MaxLength = 10;
		this.TBAccesoE9.Name = "TBAccesoE9";
		this.TBAccesoE9.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE4 = this.TBAccesoE9;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE4.Size = size;
		this.TBAccesoE9.TabIndex = 67;
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label29;
		location = new System.Drawing.Point(165, 69);
		label19.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label20 = this.Label29;
		size = new System.Drawing.Size(47, 13);
		label20.Size = size;
		this.Label29.TabIndex = 66;
		this.Label29.Text = "Acceso";
		this.CHBSE9.AutoSize = true;
		this.CHBSE9.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE3 = this.CHBSE9;
		location = new System.Drawing.Point(214, 18);
		cHBSE3.Location = location;
		this.CHBSE9.Name = "CHBSE9";
		System.Windows.Forms.CheckBox cHBSE4 = this.CHBSE9;
		size = new System.Drawing.Size(68, 17);
		cHBSE4.Size = size;
		this.CHBSE9.TabIndex = 63;
		this.CHBSE9.Text = "Selecto";
		this.CHBSE9.UseVisualStyleBackColor = true;
		this.CHBE9.AutoSize = true;
		this.CHBE9.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE3 = this.CHBE9;
		location = new System.Drawing.Point(123, 18);
		cHBE3.Location = location;
		this.CHBE9.Name = "CHBE9";
		System.Windows.Forms.CheckBox cHBE4 = this.CHBE9;
		size = new System.Drawing.Size(82, 17);
		cHBE4.Size = size;
		this.CHBE9.TabIndex = 62;
		this.CHBE9.Text = "Habilitado";
		this.CHBE9.UseVisualStyleBackColor = true;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label17;
		location = new System.Drawing.Point(2, 69);
		label21.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label22 = this.Label17;
		size = new System.Drawing.Size(56, 13);
		label22.Size = size;
		this.Label17.TabIndex = 60;
		this.Label17.Text = "Id/Desc.";
		this.TBIdE9.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE3 = this.TBIdE9;
		location = new System.Drawing.Point(61, 65);
		tBIdE3.Location = location;
		this.TBIdE9.MaxLength = 25;
		this.TBIdE9.Name = "TBIdE9";
		this.TBIdE9.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE4 = this.TBIdE9;
		size = new System.Drawing.Size(97, 23);
		tBIdE4.Size = size;
		this.TBIdE9.TabIndex = 59;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label18;
		location = new System.Drawing.Point(2, 44);
		label23.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label24 = this.Label18;
		size = new System.Drawing.Size(52, 13);
		label24.Size = size;
		this.Label18.TabIndex = 58;
		this.Label18.Text = "Nombre";
		this.TBNombreE9.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE3 = this.TBNombreE9;
		location = new System.Drawing.Point(61, 40);
		tBNombreE3.Location = location;
		this.TBNombreE9.MaxLength = 50;
		this.TBNombreE9.Name = "TBNombreE9";
		this.TBNombreE9.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE4 = this.TBNombreE9;
		size = new System.Drawing.Size(220, 23);
		tBNombreE4.Size = size;
		this.TBNombreE9.TabIndex = 57;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label19;
		location = new System.Drawing.Point(2, 19);
		label25.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label26 = this.Label19;
		size = new System.Drawing.Size(47, 13);
		label26.Size = size;
		this.Label19.TabIndex = 56;
		this.Label19.Text = "Código";
		this.TBCodigoE9.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE3 = this.TBCodigoE9;
		location = new System.Drawing.Point(61, 15);
		tBCodigoE3.Location = location;
		this.TBCodigoE9.MaxLength = 5;
		this.TBCodigoE9.Name = "TBCodigoE9";
		this.TBCodigoE9.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE4 = this.TBCodigoE9;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE4.Size = size;
		this.TBCodigoE9.TabIndex = 55;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label20;
		location = new System.Drawing.Point(6, 10);
		label27.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label28 = this.Label20;
		size = new System.Drawing.Size(60, 13);
		label28.Size = size;
		this.Label20.TabIndex = 54;
		this.Label20.Text = "Elemento";
		this.TBElemento9.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento3 = this.TBElemento9;
		location = new System.Drawing.Point(70, 6);
		tBElemento3.Location = location;
		this.TBElemento9.MaxLength = 50;
		this.TBElemento9.Name = "TBElemento9";
		this.TBElemento9.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento4 = this.TBElemento9;
		size = new System.Drawing.Size(151, 23);
		tBElemento4.Size = size;
		this.TBElemento9.TabIndex = 53;
		System.Windows.Forms.Button bListarE3 = this._BListarE9;
		location = new System.Drawing.Point(230, 288);
		bListarE3.Location = location;
		this._BListarE9.Name = "BListarE9";
		System.Windows.Forms.Button bListarE4 = this._BListarE9;
		size = new System.Drawing.Size(67, 24);
		bListarE4.Size = size;
		this._BListarE9.TabIndex = 63;
		this._BListarE9.Text = "Fusionar";
		this._BListarE9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE3 = this._BEliminarE9;
		location = new System.Drawing.Point(157, 288);
		bEliminarE3.Location = location;
		this._BEliminarE9.Name = "BEliminarE9";
		System.Windows.Forms.Button bEliminarE4 = this._BEliminarE9;
		size = new System.Drawing.Size(67, 24);
		bEliminarE4.Size = size;
		this._BEliminarE9.TabIndex = 62;
		this._BEliminarE9.Text = "Eliminar";
		this._BEliminarE9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE3 = this._BCancelarE9;
		location = new System.Drawing.Point(230, 288);
		bCancelarE3.Location = location;
		this._BCancelarE9.Name = "BCancelarE9";
		System.Windows.Forms.Button bCancelarE4 = this._BCancelarE9;
		size = new System.Drawing.Size(67, 24);
		bCancelarE4.Size = size;
		this._BCancelarE9.TabIndex = 57;
		this._BCancelarE9.Text = "Cancelar";
		this._BCancelarE9.UseVisualStyleBackColor = true;
		this._BCancelarE9.Visible = false;
		System.Windows.Forms.Button bAceptarE3 = this._BAceptarE9;
		location = new System.Drawing.Point(157, 288);
		bAceptarE3.Location = location;
		this._BAceptarE9.Name = "BAceptarE9";
		System.Windows.Forms.Button bAceptarE4 = this._BAceptarE9;
		size = new System.Drawing.Size(67, 24);
		bAceptarE4.Size = size;
		this._BAceptarE9.TabIndex = 56;
		this._BAceptarE9.Text = "Aceptar";
		this._BAceptarE9.UseVisualStyleBackColor = true;
		this._BAceptarE9.Visible = false;
		this.PEle10.BackColor = System.Drawing.Color.Transparent;
		this.PEle10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle10.Controls.Add(this.CBElemento10);
		this.PEle10.Controls.Add(this.Label12);
		this.PEle10.Controls.Add(this.Label8);
		this.PEle10.Controls.Add(this.TBPlural10);
		this.PEle10.Controls.Add(this.L10);
		this.PEle10.Controls.Add(this._BModificarE10);
		this.PEle10.Controls.Add(this._BCambiarE10);
		this.PEle10.Controls.Add(this._DGVElemento10);
		this.PEle10.Controls.Add(this._BCrearE10);
		this.PEle10.Controls.Add(this.GBElemento10);
		this.PEle10.Controls.Add(this.Label24);
		this.PEle10.Controls.Add(this.TBElemento10);
		this.PEle10.Controls.Add(this._BListarE10);
		this.PEle10.Controls.Add(this._BEliminarE10);
		this.PEle10.Controls.Add(this._BCancelarE10);
		this.PEle10.Controls.Add(this._BAceptarE10);
		System.Windows.Forms.Panel pEle5 = this.PEle10;
		location = new System.Drawing.Point(160, 355);
		pEle5.Location = location;
		this.PEle10.Name = "PEle10";
		System.Windows.Forms.Panel pEle6 = this.PEle10;
		size = new System.Drawing.Size(309, 319);
		pEle6.Size = size;
		this.PEle10.TabIndex = 52;
		this.CBElemento10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento10.Enabled = false;
		this.CBElemento10.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento5 = this.CBElemento10;
		location = new System.Drawing.Point(110, 56);
		cBElemento5.Location = location;
		this.CBElemento10.Name = "CBElemento10";
		System.Windows.Forms.ComboBox cBElemento6 = this.CBElemento10;
		size = new System.Drawing.Size(180, 21);
		cBElemento6.Size = size;
		this.CBElemento10.TabIndex = 71;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label12;
		location = new System.Drawing.Point(11, 60);
		label29.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label30 = this.Label12;
		size = new System.Drawing.Size(99, 13);
		label30.Size = size;
		this.Label12.TabIndex = 70;
		this.Label12.Text = "Obligatorio para";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label8;
		location = new System.Drawing.Point(27, 35);
		label31.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label32 = this.Label8;
		size = new System.Drawing.Size(39, 13);
		label32.Size = size;
		this.Label8.TabIndex = 156;
		this.Label8.Text = "Plural";
		this.TBPlural10.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural5 = this.TBPlural10;
		location = new System.Drawing.Point(70, 31);
		tBPlural5.Location = location;
		this.TBPlural10.MaxLength = 50;
		this.TBPlural10.Name = "TBPlural10";
		this.TBPlural10.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural6 = this.TBPlural10;
		size = new System.Drawing.Size(151, 23);
		tBPlural6.Size = size;
		this.TBPlural10.TabIndex = 155;
		this.L10.AutoSize = true;
		this.L10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l5 = this.L10;
		location = new System.Drawing.Point(14, 161);
		l5.Location = location;
		this.L10.Name = "L10";
		System.Windows.Forms.Label l6 = this.L10;
		size = new System.Drawing.Size(16, 13);
		l6.Size = size;
		this.L10.TabIndex = 145;
		this.L10.Text = "#";
		System.Windows.Forms.Button bModificarE5 = this._BModificarE10;
		location = new System.Drawing.Point(84, 288);
		bModificarE5.Location = location;
		this._BModificarE10.Name = "BModificarE10";
		System.Windows.Forms.Button bModificarE6 = this._BModificarE10;
		size = new System.Drawing.Size(67, 24);
		bModificarE6.Size = size;
		this._BModificarE10.TabIndex = 61;
		this._BModificarE10.Text = "Modificar";
		this._BModificarE10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE5 = this._BCambiarE10;
		location = new System.Drawing.Point(230, 6);
		bCambiarE5.Location = location;
		this._BCambiarE10.Name = "BCambiarE10";
		System.Windows.Forms.Button bCambiarE6 = this._BCambiarE10;
		size = new System.Drawing.Size(67, 24);
		bCambiarE6.Size = size;
		this._BCambiarE10.TabIndex = 60;
		this._BCambiarE10.Text = "Cambiar";
		this._BCambiarE10.UseVisualStyleBackColor = true;
		this._DGVElemento10.AllowUserToAddRows = false;
		this._DGVElemento10.AllowUserToDeleteRows = false;
		this._DGVElemento10.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento5 = this._DGVElemento10;
		location = new System.Drawing.Point(11, 174);
		dGVElemento5.Location = location;
		this._DGVElemento10.Name = "DGVElemento10";
		this._DGVElemento10.RowHeadersWidth = 24;
		this._DGVElemento10.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento10.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento6 = this._DGVElemento10;
		size = new System.Drawing.Size(285, 110);
		dGVElemento6.Size = size;
		this._DGVElemento10.TabIndex = 59;
		System.Windows.Forms.Button bCrearE5 = this._BCrearE10;
		location = new System.Drawing.Point(11, 288);
		bCrearE5.Location = location;
		this._BCrearE10.Name = "BCrearE10";
		System.Windows.Forms.Button bCrearE6 = this._BCrearE10;
		size = new System.Drawing.Size(67, 24);
		bCrearE6.Size = size;
		this._BCrearE10.TabIndex = 58;
		this._BCrearE10.Text = "Crear";
		this._BCrearE10.UseVisualStyleBackColor = true;
		this.GBElemento10.Controls.Add(this.TBAccesoE10);
		this.GBElemento10.Controls.Add(this.Label28);
		this.GBElemento10.Controls.Add(this.CHBSE10);
		this.GBElemento10.Controls.Add(this.CHBE10);
		this.GBElemento10.Controls.Add(this.Label21);
		this.GBElemento10.Controls.Add(this.TBIdE10);
		this.GBElemento10.Controls.Add(this.Label22);
		this.GBElemento10.Controls.Add(this.TBNombreE10);
		this.GBElemento10.Controls.Add(this.Label23);
		this.GBElemento10.Controls.Add(this.TBCodigoE10);
		System.Windows.Forms.GroupBox gBElemento5 = this.GBElemento10;
		location = new System.Drawing.Point(9, 73);
		gBElemento5.Location = location;
		this.GBElemento10.Name = "GBElemento10";
		System.Windows.Forms.GroupBox gBElemento6 = this.GBElemento10;
		size = new System.Drawing.Size(289, 96);
		gBElemento6.Size = size;
		this.GBElemento10.TabIndex = 55;
		this.GBElemento10.TabStop = false;
		this.TBAccesoE10.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE5 = this.TBAccesoE10;
		location = new System.Drawing.Point(214, 65);
		tBAccesoE5.Location = location;
		this.TBAccesoE10.MaxLength = 10;
		this.TBAccesoE10.Name = "TBAccesoE10";
		this.TBAccesoE10.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE6 = this.TBAccesoE10;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE6.Size = size;
		this.TBAccesoE10.TabIndex = 67;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label28;
		location = new System.Drawing.Point(165, 69);
		label33.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label34 = this.Label28;
		size = new System.Drawing.Size(47, 13);
		label34.Size = size;
		this.Label28.TabIndex = 66;
		this.Label28.Text = "Acceso";
		this.CHBSE10.AutoSize = true;
		this.CHBSE10.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE5 = this.CHBSE10;
		location = new System.Drawing.Point(215, 18);
		cHBSE5.Location = location;
		this.CHBSE10.Name = "CHBSE10";
		System.Windows.Forms.CheckBox cHBSE6 = this.CHBSE10;
		size = new System.Drawing.Size(68, 17);
		cHBSE6.Size = size;
		this.CHBSE10.TabIndex = 63;
		this.CHBSE10.Text = "Selecto";
		this.CHBSE10.UseVisualStyleBackColor = true;
		this.CHBE10.AutoSize = true;
		this.CHBE10.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE5 = this.CHBE10;
		location = new System.Drawing.Point(123, 18);
		cHBE5.Location = location;
		this.CHBE10.Name = "CHBE10";
		System.Windows.Forms.CheckBox cHBE6 = this.CHBE10;
		size = new System.Drawing.Size(82, 17);
		cHBE6.Size = size;
		this.CHBE10.TabIndex = 62;
		this.CHBE10.Text = "Habilitado";
		this.CHBE10.UseVisualStyleBackColor = true;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label21;
		location = new System.Drawing.Point(2, 69);
		label35.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label36 = this.Label21;
		size = new System.Drawing.Size(56, 13);
		label36.Size = size;
		this.Label21.TabIndex = 60;
		this.Label21.Text = "Id/Desc.";
		this.TBIdE10.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE5 = this.TBIdE10;
		location = new System.Drawing.Point(61, 65);
		tBIdE5.Location = location;
		this.TBIdE10.MaxLength = 25;
		this.TBIdE10.Name = "TBIdE10";
		this.TBIdE10.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE6 = this.TBIdE10;
		size = new System.Drawing.Size(97, 23);
		tBIdE6.Size = size;
		this.TBIdE10.TabIndex = 59;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label22;
		location = new System.Drawing.Point(2, 44);
		label37.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label38 = this.Label22;
		size = new System.Drawing.Size(52, 13);
		label38.Size = size;
		this.Label22.TabIndex = 58;
		this.Label22.Text = "Nombre";
		this.TBNombreE10.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE5 = this.TBNombreE10;
		location = new System.Drawing.Point(61, 40);
		tBNombreE5.Location = location;
		this.TBNombreE10.MaxLength = 50;
		this.TBNombreE10.Name = "TBNombreE10";
		this.TBNombreE10.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE6 = this.TBNombreE10;
		size = new System.Drawing.Size(220, 23);
		tBNombreE6.Size = size;
		this.TBNombreE10.TabIndex = 57;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label23;
		location = new System.Drawing.Point(2, 19);
		label39.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label40 = this.Label23;
		size = new System.Drawing.Size(47, 13);
		label40.Size = size;
		this.Label23.TabIndex = 56;
		this.Label23.Text = "Código";
		this.TBCodigoE10.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE5 = this.TBCodigoE10;
		location = new System.Drawing.Point(61, 15);
		tBCodigoE5.Location = location;
		this.TBCodigoE10.MaxLength = 5;
		this.TBCodigoE10.Name = "TBCodigoE10";
		this.TBCodigoE10.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE6 = this.TBCodigoE10;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE6.Size = size;
		this.TBCodigoE10.TabIndex = 55;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label24;
		location = new System.Drawing.Point(6, 10);
		label41.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label42 = this.Label24;
		size = new System.Drawing.Size(60, 13);
		label42.Size = size;
		this.Label24.TabIndex = 54;
		this.Label24.Text = "Elemento";
		this.TBElemento10.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento5 = this.TBElemento10;
		location = new System.Drawing.Point(70, 6);
		tBElemento5.Location = location;
		this.TBElemento10.MaxLength = 50;
		this.TBElemento10.Name = "TBElemento10";
		this.TBElemento10.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento6 = this.TBElemento10;
		size = new System.Drawing.Size(151, 23);
		tBElemento6.Size = size;
		this.TBElemento10.TabIndex = 53;
		System.Windows.Forms.Button bListarE5 = this._BListarE10;
		location = new System.Drawing.Point(231, 288);
		bListarE5.Location = location;
		this._BListarE10.Name = "BListarE10";
		System.Windows.Forms.Button bListarE6 = this._BListarE10;
		size = new System.Drawing.Size(67, 24);
		bListarE6.Size = size;
		this._BListarE10.TabIndex = 63;
		this._BListarE10.Text = "Fusionar";
		this._BListarE10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE5 = this._BEliminarE10;
		location = new System.Drawing.Point(158, 288);
		bEliminarE5.Location = location;
		this._BEliminarE10.Name = "BEliminarE10";
		System.Windows.Forms.Button bEliminarE6 = this._BEliminarE10;
		size = new System.Drawing.Size(67, 24);
		bEliminarE6.Size = size;
		this._BEliminarE10.TabIndex = 62;
		this._BEliminarE10.Text = "Eliminar";
		this._BEliminarE10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE5 = this._BCancelarE10;
		location = new System.Drawing.Point(230, 288);
		bCancelarE5.Location = location;
		this._BCancelarE10.Name = "BCancelarE10";
		System.Windows.Forms.Button bCancelarE6 = this._BCancelarE10;
		size = new System.Drawing.Size(67, 24);
		bCancelarE6.Size = size;
		this._BCancelarE10.TabIndex = 57;
		this._BCancelarE10.Text = "Cancelar";
		this._BCancelarE10.UseVisualStyleBackColor = true;
		this._BCancelarE10.Visible = false;
		System.Windows.Forms.Button bAceptarE5 = this._BAceptarE10;
		location = new System.Drawing.Point(157, 288);
		bAceptarE5.Location = location;
		this._BAceptarE10.Name = "BAceptarE10";
		System.Windows.Forms.Button bAceptarE6 = this._BAceptarE10;
		size = new System.Drawing.Size(67, 24);
		bAceptarE6.Size = size;
		this._BAceptarE10.TabIndex = 56;
		this._BAceptarE10.Text = "Aceptar";
		this._BAceptarE10.UseVisualStyleBackColor = true;
		this._BAceptarE10.Visible = false;
		this.PEle16.BackColor = System.Drawing.Color.Transparent;
		this.PEle16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle16.Controls.Add(this.CBElemento16);
		this.PEle16.Controls.Add(this.Label25);
		this.PEle16.Controls.Add(this.Label9);
		this.PEle16.Controls.Add(this.TBPlural16);
		this.PEle16.Controls.Add(this.L16);
		this.PEle16.Controls.Add(this._BModificarE16);
		this.PEle16.Controls.Add(this._BCambiarE16);
		this.PEle16.Controls.Add(this._DGVElemento16);
		this.PEle16.Controls.Add(this._BCrearE16);
		this.PEle16.Controls.Add(this.GBElemento16);
		this.PEle16.Controls.Add(this.Label6);
		this.PEle16.Controls.Add(this.TBElemento16);
		this.PEle16.Controls.Add(this._BListarE16);
		this.PEle16.Controls.Add(this._BEliminarE16);
		this.PEle16.Controls.Add(this._BAceptarE16);
		this.PEle16.Controls.Add(this._BCancelarE16);
		System.Windows.Forms.Panel pEle7 = this.PEle16;
		location = new System.Drawing.Point(631, 355);
		pEle7.Location = location;
		this.PEle16.Name = "PEle16";
		System.Windows.Forms.Panel pEle8 = this.PEle16;
		size = new System.Drawing.Size(309, 319);
		pEle8.Size = size;
		this.PEle16.TabIndex = 53;
		this.CBElemento16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBElemento16.Enabled = false;
		this.CBElemento16.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBElemento7 = this.CBElemento16;
		location = new System.Drawing.Point(110, 56);
		cBElemento7.Location = location;
		this.CBElemento16.Name = "CBElemento16";
		System.Windows.Forms.ComboBox cBElemento8 = this.CBElemento16;
		size = new System.Drawing.Size(180, 21);
		cBElemento8.Size = size;
		this.CBElemento16.TabIndex = 71;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label25;
		location = new System.Drawing.Point(11, 60);
		label43.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label44 = this.Label25;
		size = new System.Drawing.Size(99, 13);
		label44.Size = size;
		this.Label25.TabIndex = 70;
		this.Label25.Text = "Obligatorio para";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label9;
		location = new System.Drawing.Point(27, 35);
		label45.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label46 = this.Label9;
		size = new System.Drawing.Size(39, 13);
		label46.Size = size;
		this.Label9.TabIndex = 156;
		this.Label9.Text = "Plural";
		this.TBPlural16.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural7 = this.TBPlural16;
		location = new System.Drawing.Point(70, 31);
		tBPlural7.Location = location;
		this.TBPlural16.MaxLength = 50;
		this.TBPlural16.Name = "TBPlural16";
		this.TBPlural16.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural8 = this.TBPlural16;
		size = new System.Drawing.Size(151, 23);
		tBPlural8.Size = size;
		this.TBPlural16.TabIndex = 155;
		this.L16.AutoSize = true;
		this.L16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l7 = this.L16;
		location = new System.Drawing.Point(14, 161);
		l7.Location = location;
		this.L16.Name = "L16";
		System.Windows.Forms.Label l8 = this.L16;
		size = new System.Drawing.Size(16, 13);
		l8.Size = size;
		this.L16.TabIndex = 145;
		this.L16.Text = "#";
		System.Windows.Forms.Button bModificarE7 = this._BModificarE16;
		location = new System.Drawing.Point(84, 289);
		bModificarE7.Location = location;
		this._BModificarE16.Name = "BModificarE16";
		System.Windows.Forms.Button bModificarE8 = this._BModificarE16;
		size = new System.Drawing.Size(67, 24);
		bModificarE8.Size = size;
		this._BModificarE16.TabIndex = 61;
		this._BModificarE16.Text = "Modificar";
		this._BModificarE16.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE7 = this._BCambiarE16;
		location = new System.Drawing.Point(230, 6);
		bCambiarE7.Location = location;
		this._BCambiarE16.Name = "BCambiarE16";
		System.Windows.Forms.Button bCambiarE8 = this._BCambiarE16;
		size = new System.Drawing.Size(67, 24);
		bCambiarE8.Size = size;
		this._BCambiarE16.TabIndex = 60;
		this._BCambiarE16.Text = "Cambiar";
		this._BCambiarE16.UseVisualStyleBackColor = true;
		this._DGVElemento16.AllowUserToAddRows = false;
		this._DGVElemento16.AllowUserToDeleteRows = false;
		this._DGVElemento16.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento16.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento7 = this._DGVElemento16;
		location = new System.Drawing.Point(11, 174);
		dGVElemento7.Location = location;
		this._DGVElemento16.Name = "DGVElemento16";
		this._DGVElemento16.RowHeadersWidth = 24;
		this._DGVElemento16.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento16.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento8 = this._DGVElemento16;
		size = new System.Drawing.Size(285, 111);
		dGVElemento8.Size = size;
		this._DGVElemento16.TabIndex = 59;
		System.Windows.Forms.Button bCrearE7 = this._BCrearE16;
		location = new System.Drawing.Point(11, 289);
		bCrearE7.Location = location;
		this._BCrearE16.Name = "BCrearE16";
		System.Windows.Forms.Button bCrearE8 = this._BCrearE16;
		size = new System.Drawing.Size(67, 24);
		bCrearE8.Size = size;
		this._BCrearE16.TabIndex = 58;
		this._BCrearE16.Text = "Crear";
		this._BCrearE16.UseVisualStyleBackColor = true;
		this.GBElemento16.Controls.Add(this.TBAccesoE16);
		this.GBElemento16.Controls.Add(this.Label2);
		this.GBElemento16.Controls.Add(this.CHBSE16);
		this.GBElemento16.Controls.Add(this.CHBE16);
		this.GBElemento16.Controls.Add(this.Label3);
		this.GBElemento16.Controls.Add(this.TBIdE16);
		this.GBElemento16.Controls.Add(this.Label4);
		this.GBElemento16.Controls.Add(this.TBNombreE16);
		this.GBElemento16.Controls.Add(this.Label5);
		this.GBElemento16.Controls.Add(this.TBCodigoE16);
		System.Windows.Forms.GroupBox gBElemento7 = this.GBElemento16;
		location = new System.Drawing.Point(9, 73);
		gBElemento7.Location = location;
		this.GBElemento16.Name = "GBElemento16";
		System.Windows.Forms.GroupBox gBElemento8 = this.GBElemento16;
		size = new System.Drawing.Size(289, 95);
		gBElemento8.Size = size;
		this.GBElemento16.TabIndex = 55;
		this.GBElemento16.TabStop = false;
		this.TBAccesoE16.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE7 = this.TBAccesoE16;
		location = new System.Drawing.Point(214, 65);
		tBAccesoE7.Location = location;
		this.TBAccesoE16.MaxLength = 10;
		this.TBAccesoE16.Name = "TBAccesoE16";
		this.TBAccesoE16.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE8 = this.TBAccesoE16;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE8.Size = size;
		this.TBAccesoE16.TabIndex = 67;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label2;
		location = new System.Drawing.Point(165, 69);
		label47.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label48 = this.Label2;
		size = new System.Drawing.Size(47, 13);
		label48.Size = size;
		this.Label2.TabIndex = 66;
		this.Label2.Text = "Acceso";
		this.CHBSE16.AutoSize = true;
		this.CHBSE16.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE7 = this.CHBSE16;
		location = new System.Drawing.Point(215, 18);
		cHBSE7.Location = location;
		this.CHBSE16.Name = "CHBSE16";
		System.Windows.Forms.CheckBox cHBSE8 = this.CHBSE16;
		size = new System.Drawing.Size(68, 17);
		cHBSE8.Size = size;
		this.CHBSE16.TabIndex = 63;
		this.CHBSE16.Text = "Selecto";
		this.CHBSE16.UseVisualStyleBackColor = true;
		this.CHBE16.AutoSize = true;
		this.CHBE16.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE7 = this.CHBE16;
		location = new System.Drawing.Point(123, 18);
		cHBE7.Location = location;
		this.CHBE16.Name = "CHBE16";
		System.Windows.Forms.CheckBox cHBE8 = this.CHBE16;
		size = new System.Drawing.Size(82, 17);
		cHBE8.Size = size;
		this.CHBE16.TabIndex = 62;
		this.CHBE16.Text = "Habilitado";
		this.CHBE16.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label3;
		location = new System.Drawing.Point(2, 69);
		label49.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label50 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label50.Size = size;
		this.Label3.TabIndex = 60;
		this.Label3.Text = "Id/Desc.";
		this.TBIdE16.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE7 = this.TBIdE16;
		location = new System.Drawing.Point(61, 65);
		tBIdE7.Location = location;
		this.TBIdE16.MaxLength = 25;
		this.TBIdE16.Name = "TBIdE16";
		this.TBIdE16.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE8 = this.TBIdE16;
		size = new System.Drawing.Size(97, 23);
		tBIdE8.Size = size;
		this.TBIdE16.TabIndex = 59;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label4;
		location = new System.Drawing.Point(2, 44);
		label51.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label52 = this.Label4;
		size = new System.Drawing.Size(52, 13);
		label52.Size = size;
		this.Label4.TabIndex = 58;
		this.Label4.Text = "Nombre";
		this.TBNombreE16.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE7 = this.TBNombreE16;
		location = new System.Drawing.Point(61, 40);
		tBNombreE7.Location = location;
		this.TBNombreE16.MaxLength = 50;
		this.TBNombreE16.Name = "TBNombreE16";
		this.TBNombreE16.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE8 = this.TBNombreE16;
		size = new System.Drawing.Size(220, 23);
		tBNombreE8.Size = size;
		this.TBNombreE16.TabIndex = 57;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label5;
		location = new System.Drawing.Point(2, 19);
		label53.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label54 = this.Label5;
		size = new System.Drawing.Size(47, 13);
		label54.Size = size;
		this.Label5.TabIndex = 56;
		this.Label5.Text = "Código";
		this.TBCodigoE16.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE7 = this.TBCodigoE16;
		location = new System.Drawing.Point(61, 15);
		tBCodigoE7.Location = location;
		this.TBCodigoE16.MaxLength = 5;
		this.TBCodigoE16.Name = "TBCodigoE16";
		this.TBCodigoE16.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE8 = this.TBCodigoE16;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE8.Size = size;
		this.TBCodigoE16.TabIndex = 55;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label6;
		location = new System.Drawing.Point(6, 10);
		label55.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label56 = this.Label6;
		size = new System.Drawing.Size(60, 13);
		label56.Size = size;
		this.Label6.TabIndex = 54;
		this.Label6.Text = "Elemento";
		this.TBElemento16.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento7 = this.TBElemento16;
		location = new System.Drawing.Point(70, 6);
		tBElemento7.Location = location;
		this.TBElemento16.MaxLength = 50;
		this.TBElemento16.Name = "TBElemento16";
		this.TBElemento16.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento8 = this.TBElemento16;
		size = new System.Drawing.Size(151, 23);
		tBElemento8.Size = size;
		this.TBElemento16.TabIndex = 53;
		System.Windows.Forms.Button bListarE7 = this._BListarE16;
		location = new System.Drawing.Point(231, 289);
		bListarE7.Location = location;
		this._BListarE16.Name = "BListarE16";
		System.Windows.Forms.Button bListarE8 = this._BListarE16;
		size = new System.Drawing.Size(67, 24);
		bListarE8.Size = size;
		this._BListarE16.TabIndex = 63;
		this._BListarE16.Text = "Fusionar";
		this._BListarE16.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE7 = this._BEliminarE16;
		location = new System.Drawing.Point(158, 289);
		bEliminarE7.Location = location;
		this._BEliminarE16.Name = "BEliminarE16";
		System.Windows.Forms.Button bEliminarE8 = this._BEliminarE16;
		size = new System.Drawing.Size(67, 24);
		bEliminarE8.Size = size;
		this._BEliminarE16.TabIndex = 62;
		this._BEliminarE16.Text = "Eliminar";
		this._BEliminarE16.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarE7 = this._BAceptarE16;
		location = new System.Drawing.Point(157, 289);
		bAceptarE7.Location = location;
		this._BAceptarE16.Name = "BAceptarE16";
		System.Windows.Forms.Button bAceptarE8 = this._BAceptarE16;
		size = new System.Drawing.Size(67, 24);
		bAceptarE8.Size = size;
		this._BAceptarE16.TabIndex = 56;
		this._BAceptarE16.Text = "Aceptar";
		this._BAceptarE16.UseVisualStyleBackColor = true;
		this._BAceptarE16.Visible = false;
		System.Windows.Forms.Button bCancelarE7 = this._BCancelarE16;
		location = new System.Drawing.Point(230, 289);
		bCancelarE7.Location = location;
		this._BCancelarE16.Name = "BCancelarE16";
		System.Windows.Forms.Button bCancelarE8 = this._BCancelarE16;
		size = new System.Drawing.Size(67, 24);
		bCancelarE8.Size = size;
		this._BCancelarE16.TabIndex = 57;
		this._BCancelarE16.Text = "Cancelar";
		this._BCancelarE16.UseVisualStyleBackColor = true;
		this._BCancelarE16.Visible = false;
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
		this.MSPrincipal.TabIndex = 54;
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
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this.TSMIComplementarios, this._TSMICostos, this._TSMIUsuarios, this._TSMIPacientes });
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
		this.TSMIComplementarios.Enabled = false;
		this.TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this.TSMIComplementarios;
		size = new System.Drawing.Size(249, 22);
		tSMIComplementarios.Size = size;
		this.TSMIComplementarios.Text = "Elementos Complementarios";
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.PEle16);
		this.Controls.Add(this.PEle10);
		this.Controls.Add(this.PEle9);
		this.Controls.Add(this.PEle8);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Menu65_DefinicionesComplementarias";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Definiciones Complementarias";
		this.PEle8.ResumeLayout(false);
		this.PEle8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento8).EndInit();
		this.GBElemento8.ResumeLayout(false);
		this.GBElemento8.PerformLayout();
		this.PEle9.ResumeLayout(false);
		this.PEle9.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento9).EndInit();
		this.GBElemento9.ResumeLayout(false);
		this.GBElemento9.PerformLayout();
		this.PEle10.ResumeLayout(false);
		this.PEle10.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento10).EndInit();
		this.GBElemento10.ResumeLayout(false);
		this.GBElemento10.PerformLayout();
		this.PEle16.ResumeLayout(false);
		this.PEle16.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento16).EndInit();
		this.GBElemento16.ResumeLayout(false);
		this.GBElemento16.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DefinicionesAdi_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Elementos Complementarios]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Elementos Complementarios]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		idweb = MyProject.Forms.Menu00_Base.LId.Text;
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		finicio = Conversions.ToDate(Class4.FechaInicio());
		FijarColumnas();
		LeerParametrizacion();
		LeerExamenes();
		LeerNombres();
		LeerElemento8();
		LeerElemento9();
		LeerElemento10();
		LeerElemento16();
		if (Operators.CompareString(Strings.Mid(perfil, 43, 1), "1", TextCompare: false) == 0)
		{
			PEle8.Enabled = true;
		}
		else
		{
			PEle8.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 44, 1), "1", TextCompare: false) == 0)
		{
			PEle9.Enabled = true;
		}
		else
		{
			PEle9.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 45, 1), "1", TextCompare: false) == 0)
		{
			PEle10.Enabled = true;
		}
		else
		{
			PEle10.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 46, 1), "1", TextCompare: false) == 0)
		{
			PEle16.Enabled = true;
		}
		else
		{
			PEle16.Enabled = false;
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

	private void DefinAdi_Activated(object sender, EventArgs e)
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
			TSMIComplementarios.Enabled = false;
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
		LeerNombres();
		proceso8 = true;
		LeerElemento8();
		HabilitarBotones8();
		DesHabilitarTextos8();
		proceso8 = false;
		proceso9 = true;
		LeerElemento9();
		HabilitarBotones9();
		DesHabilitarTextos9();
		proceso9 = false;
		proceso10 = true;
		LeerElemento10();
		HabilitarBotones10();
		DesHabilitarTextos10();
		proceso10 = false;
		proceso16 = true;
		LeerElemento16();
		HabilitarBotones16();
		DesHabilitarTextos16();
		proceso16 = false;
	}

	public void FijarColumnas()
	{
		DataGridView dGVElemento = DGVElemento8;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("I/D", "I/D");
		dGVElemento.Columns.Add("hab", "hab");
		dGVElemento.Columns.Add("sel", "sel");
		dGVElemento.Columns.Add("base", "base");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "+";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVElemento.Columns.Add(dataGridViewCheckBoxColumn);
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[0].ReadOnly = true;
		dGVElemento.Columns[1].Width = 110;
		dGVElemento.Columns[1].ReadOnly = true;
		dGVElemento.Columns[2].Width = 50;
		dGVElemento.Columns[2].ReadOnly = true;
		dGVElemento.Columns[3].Visible = false;
		dGVElemento.Columns[4].Visible = false;
		dGVElemento.Columns[5].Visible = false;
		dGVElemento.Columns[6].Width = 25;
		dGVElemento = null;
		DataGridView dGVElemento2 = DGVElemento9;
		dGVElemento2.Columns.Clear();
		dGVElemento2.Columns.Add("Codigo", "Codigo");
		dGVElemento2.Columns.Add("Nombre", "Nombre");
		dGVElemento2.Columns.Add("I/D", "I/D");
		dGVElemento2.Columns.Add("hab", "hab");
		dGVElemento2.Columns.Add("sel", "sel");
		dGVElemento2.Columns.Add("base", "base");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "+";
		dataGridViewCheckBoxColumn2.HeaderText = "+";
		dGVElemento2.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVElemento2.Columns[0].Width = 50;
		dGVElemento2.Columns[0].ReadOnly = true;
		dGVElemento2.Columns[1].Width = 110;
		dGVElemento2.Columns[1].ReadOnly = true;
		dGVElemento2.Columns[2].Width = 50;
		dGVElemento2.Columns[2].ReadOnly = true;
		dGVElemento2.Columns[3].Visible = false;
		dGVElemento2.Columns[4].Visible = false;
		dGVElemento2.Columns[5].Visible = false;
		dGVElemento2.Columns[6].Width = 25;
		dGVElemento2 = null;
		DataGridView dGVElemento3 = DGVElemento10;
		dGVElemento3.Columns.Clear();
		dGVElemento3.Columns.Add("Codigo", "Codigo");
		dGVElemento3.Columns.Add("Nombre", "Nombre");
		dGVElemento3.Columns.Add("I/D", "I/D");
		dGVElemento3.Columns.Add("hab", "hab");
		dGVElemento3.Columns.Add("sel", "sel");
		dGVElemento3.Columns.Add("base", "base");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn3.Name = "+";
		dataGridViewCheckBoxColumn3.HeaderText = "+";
		dGVElemento3.Columns.Add(dataGridViewCheckBoxColumn3);
		dGVElemento3.Columns[0].Width = 50;
		dGVElemento3.Columns[0].ReadOnly = true;
		dGVElemento3.Columns[1].Width = 110;
		dGVElemento3.Columns[1].ReadOnly = true;
		dGVElemento3.Columns[2].Width = 50;
		dGVElemento3.Columns[2].ReadOnly = true;
		dGVElemento3.Columns[3].Visible = false;
		dGVElemento3.Columns[4].Visible = false;
		dGVElemento3.Columns[5].Visible = false;
		dGVElemento3.Columns[6].Width = 25;
		dGVElemento3 = null;
		DataGridView dGVElemento4 = DGVElemento16;
		dGVElemento4.Columns.Clear();
		dGVElemento4.Columns.Add("Codigo", "Codigo");
		dGVElemento4.Columns.Add("Nombre", "Nombre");
		dGVElemento4.Columns.Add("I/D", "I/D");
		dGVElemento4.Columns.Add("hab", "hab");
		dGVElemento4.Columns.Add("sel", "sel");
		dGVElemento4.Columns.Add("base", "base");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn4.Name = "+";
		dataGridViewCheckBoxColumn4.HeaderText = "+";
		dGVElemento4.Columns.Add(dataGridViewCheckBoxColumn4);
		dGVElemento4.Columns[0].Width = 50;
		dGVElemento4.Columns[0].ReadOnly = true;
		dGVElemento4.Columns[1].Width = 110;
		dGVElemento4.Columns[1].ReadOnly = true;
		dGVElemento4.Columns[2].Width = 50;
		dGVElemento4.Columns[2].ReadOnly = true;
		dGVElemento4.Columns[3].Visible = false;
		dGVElemento4.Columns[4].Visible = false;
		dGVElemento4.Columns[5].Visible = false;
		dGVElemento4.Columns[6].Width = 25;
		dGVElemento4 = null;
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
				activoweb = false;
			}
		}
	}

	private void LeerNombres()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero>=8 AND numero<= 16 ORDER BY numero", oleDbConnection);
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
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 8)
				{
					TBElemento8.Text = oleDbDataReader["nombre"].ToString();
					TBPlural8.Text = oleDbDataReader["plural"].ToString();
					CBElemento8.Text = Class4.NombreDe("P", oleDbDataReader["asociados"].ToString(), "compacto");
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 9)
				{
					TBElemento9.Text = oleDbDataReader["nombre"].ToString();
					TBPlural9.Text = oleDbDataReader["plural"].ToString();
					CBElemento9.Text = Class4.NombreDe("P", oleDbDataReader["asociados"].ToString(), "compacto");
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 10)
				{
					TBElemento10.Text = oleDbDataReader["nombre"].ToString();
					TBPlural10.Text = oleDbDataReader["plural"].ToString();
					CBElemento10.Text = Class4.NombreDe("P", oleDbDataReader["asociados"].ToString(), "compacto");
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 16)
				{
					TBElemento16.Text = oleDbDataReader["nombre"].ToString();
					TBPlural16.Text = oleDbDataReader["plural"].ToString();
					CBElemento16.Text = Class4.NombreDe("P", oleDbDataReader["asociados"].ToString(), "compacto");
				}
			}
		}
	}

	public void LeerExamenes()
	{
		CBElemento8.Items.Clear();
		CBElemento9.Items.Clear();
		CBElemento10.Items.Clear();
		CBElemento16.Items.Clear();
		CBElemento8.Items.Add("");
		CBElemento9.Items.Add("");
		CBElemento10.Items.Add("");
		CBElemento16.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE habilitado= 1 ORDER BY compacto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBElemento8.Items.Add(oleDbDataReader["compacto"].ToString());
					CBElemento9.Items.Add(oleDbDataReader["compacto"].ToString());
					CBElemento10.Items.Add(oleDbDataReader["compacto"].ToString());
					CBElemento16.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerElemento8()
	{
		DGVElemento8.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 8 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento8.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["base"].ToString());
				}
			}
		}
		L8.Text = DGVElemento8.Rows.Count.ToString();
	}

	public void LeerElemento9()
	{
		DGVElemento9.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 9 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento9.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["base"].ToString());
				}
			}
		}
		L9.Text = DGVElemento9.Rows.Count.ToString();
	}

	public void LeerElemento10()
	{
		DGVElemento10.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 10 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento10.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["base"].ToString());
				}
			}
		}
		L10.Text = DGVElemento10.Rows.Count.ToString();
	}

	public void LeerElemento16()
	{
		DGVElemento16.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 16 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento16.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["base"].ToString());
				}
			}
		}
		L16.Text = DGVElemento16.Rows.Count.ToString();
	}

	private void BCambiarE8_Click(object sender, EventArgs e)
	{
		GBElemento8.Enabled = false;
		DGVElemento8.Enabled = false;
		TBElemento8.ReadOnly = false;
		TBPlural8.ReadOnly = false;
		CBElemento8.Enabled = true;
		DesHabilitarBotones8();
		renombrar8 = true;
		TBElemento8.Focus();
	}

	private void BCambiarE9_Click(object sender, EventArgs e)
	{
		GBElemento9.Enabled = false;
		DGVElemento9.Enabled = false;
		TBElemento9.ReadOnly = false;
		TBPlural9.ReadOnly = false;
		CBElemento9.Enabled = true;
		DesHabilitarBotones9();
		renombrar9 = true;
		TBElemento9.Focus();
	}

	private void BCambiarE10_Click(object sender, EventArgs e)
	{
		GBElemento10.Enabled = false;
		DGVElemento10.Enabled = false;
		TBElemento10.ReadOnly = false;
		TBPlural10.ReadOnly = false;
		CBElemento10.Enabled = true;
		DesHabilitarBotones10();
		renombrar10 = true;
		TBElemento10.Focus();
	}

	private void BCambiarE16_Click(object sender, EventArgs e)
	{
		GBElemento16.Enabled = false;
		DGVElemento16.Enabled = false;
		TBElemento16.ReadOnly = false;
		TBPlural16.ReadOnly = false;
		CBElemento16.Enabled = true;
		DesHabilitarBotones16();
		renombrar16 = true;
		TBElemento16.Focus();
	}

	private void BCrearE8_Click(object sender, EventArgs e)
	{
		proceso8 = true;
		DesHabilitarBotones8();
		renombrar8 = false;
		nuevo8 = true;
		LimpiarTextos8();
		HabilitarTextos8();
		TBCodigoE8.Focus();
	}

	private void BCrearE9_Click(object sender, EventArgs e)
	{
		proceso9 = true;
		DesHabilitarBotones9();
		renombrar9 = false;
		nuevo9 = true;
		LimpiarTextos9();
		HabilitarTextos9();
		TBCodigoE9.Focus();
	}

	private void BCrearE10_Click(object sender, EventArgs e)
	{
		proceso10 = true;
		DesHabilitarBotones10();
		renombrar10 = false;
		nuevo10 = true;
		LimpiarTextos10();
		HabilitarTextos10();
		TBCodigoE10.Focus();
	}

	private void BCrearE16_Click(object sender, EventArgs e)
	{
		proceso16 = true;
		DesHabilitarBotones16();
		renombrar16 = false;
		nuevo16 = true;
		LimpiarTextos16();
		HabilitarTextos16();
		TBCodigoE16.Focus();
	}

	private void BModificarE8_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones8();
				nuevo8 = false;
				HabilitarTextos8();
				proceso8 = true;
				LeerContenidoElemento8();
				TBNombreE8.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE9_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones9();
				nuevo9 = false;
				HabilitarTextos9();
				proceso9 = true;
				LeerContenidoElemento9();
				TBNombreE9.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE10_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones10();
				nuevo10 = false;
				HabilitarTextos10();
				proceso10 = true;
				LeerContenidoElemento10();
				TBNombreE10.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE16_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones16();
				nuevo16 = false;
				HabilitarTextos16();
				proceso16 = true;
				LeerContenidoElemento16();
				TBNombreE16.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptarE8_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar8)
			{
				if (Operators.CompareString(TBElemento8.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento8.Focus();
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento8.Text + "', plural= '" + TBPlural8.Text + "', asociados= '" + Class4.CodigoDe("P", CBElemento8.Text, "compacto") + "' WHERE numero= 8";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else
			{
				if (Operators.CompareString(TBCodigoE8.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE8.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE8.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE8.Focus();
					return;
				}
				if (nuevo8 & ExisteElemento(8, TBCodigoE8.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE8.Focus();
					return;
				}
				if (nuevo8 & ExisteNombre(8, TBNombreE8.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE8.Focus();
					return;
				}
				if ((!nuevo8 & (Operators.CompareString(TBCodigoE8.Text, codigoE8, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE8 + " por nuevo código " + TBCodigoE8.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE8.Text + "' WHERE numero= 8 AND codigo= '" + codigoE8 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num = 0;
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT tabla FROM ordenesL GROUP BY tabla", oleDbConnection3);
					string[] array = default;
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento8= '" + TBCodigoE8.Text + "' WHERE elemento8= '" + codigoE8 + "'";
								num++;
							}
						}
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num2 = num - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num3], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num3++;
						}
						oleDbConnection4.Close();
					}
				}
				int num6 = 0;
				int num7 = 0;
				if (CHBE8.Checked)
				{
					num6 = 1;
				}
				if (CHBSE8.Checked)
				{
					num7 = 1;
				}
				string text;
				if (nuevo8)
				{
					text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base) VALUES (8, '" + TBCodigoE8.Text + "', '" + TBNombreE8.Text + "', '', '" + TBIdE8.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE8.Text + "')";
				}
				else
				{
					text = "UPDATE elementosdetL SET nombre= '" + TBNombreE8.Text + "', compacto= '" + TBIdE8.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE8.Text + "' WHERE numero= 8 AND codigo= '" + TBCodigoE8.Text + "'";
				}
				if (nuevo8)
				{
					if (Operators.CompareString(CBElemento8.Text, "", TextCompare: false) == 0)
					{
						text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base) VALUES (8, '" + TBCodigoE8.Text + "', '" + TBNombreE8.Text + "', '', '" + TBIdE8.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE8.Text + "')";
					}
					else
					{
						if (!Versioned.IsNumeric(TBIdE8.Text))
						{
							TBIdE8.Text = "0";
						}
						text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base, posicion) VALUES (8, '" + TBCodigoE8.Text + "', '" + TBNombreE8.Text + "', '', '" + TBIdE8.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE8.Text + "', " + TBIdE8.Text + ")";
					}
				}
				else if (Operators.CompareString(CBElemento8.Text, "", TextCompare: false) == 0)
				{
					text = "UPDATE elementosdetL SET nombre= '" + TBNombreE8.Text + "', compacto= '" + TBIdE8.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE8.Text + "' WHERE numero= 8 AND codigo= '" + TBCodigoE8.Text + "'";
				}
				else
				{
					if (!Versioned.IsNumeric(TBIdE8.Text))
					{
						TBIdE8.Text = "0";
					}
					text = "UPDATE elementosdetL SET nombre= '" + TBNombreE8.Text + "', compacto= '" + TBIdE8.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE8.Text + "', posicion= " + TBIdE8.Text + " WHERE numero= 8 AND codigo= '" + TBCodigoE8.Text + "'";
				}
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(text, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText2 = ((!ExisteEnWeb("elementos8L", TBCodigoE8.Text)) ? ("INSERT INTO elementos8L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE8.Text + "', '" + TBNombreE8.Text + "', '" + TBIdE8.Text + "', '" + TBAccesoE8.Text + "')") : ("UPDATE elementos8L SET acceso= '" + TBAccesoE8.Text + "', compacto= '" + TBIdE8.Text + "' WHERE codigo= '" + TBCodigoE8.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento8();
				DesHabilitarTextos8();
			}
			GBElemento8.Enabled = true;
			DGVElemento8.Enabled = true;
			TBElemento8.ReadOnly = true;
			TBPlural8.ReadOnly = true;
			CBElemento8.Enabled = false;
			HabilitarBotones8();
			renombrar8 = false;
			proceso8 = false;
		}
	}

	private void BAceptarE9_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar9)
			{
				if (Operators.CompareString(TBElemento9.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento9.Focus();
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento9.Text + "', plural= '" + TBPlural9.Text + "', asociados= '" + Class4.CodigoDe("P", CBElemento9.Text, "compacto") + "' WHERE numero= 9";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else
			{
				if (Operators.CompareString(TBCodigoE9.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE9.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE9.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE9.Focus();
					return;
				}
				if (nuevo9 & ExisteElemento(9, TBCodigoE9.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE9.Focus();
					return;
				}
				if (nuevo9 & ExisteNombre(9, TBNombreE9.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE9.Focus();
					return;
				}
				if ((!nuevo9 & (Operators.CompareString(TBCodigoE9.Text, codigoE9, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE9 + " por nuevo código " + TBCodigoE9.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE9.Text + "' WHERE numero= 9 AND codigo= '" + codigoE9 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num = 0;
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT tabla FROM ordenesL GROUP BY tabla", oleDbConnection3);
					string[] array = default;
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento9= '" + TBCodigoE9.Text + "' WHERE elemento9= '" + codigoE9 + "'";
								num++;
							}
						}
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num2 = num - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num3], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num3++;
						}
						oleDbConnection4.Close();
					}
				}
				int num6 = 0;
				int num7 = 0;
				if (CHBE9.Checked)
				{
					num6 = 1;
				}
				if (CHBSE9.Checked)
				{
					num7 = 1;
				}
				string cmdText2;
				if (nuevo9)
				{
					if (Operators.CompareString(CBElemento9.Text, "", TextCompare: false) == 0)
					{
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base) VALUES (9, '" + TBCodigoE9.Text + "', '" + TBNombreE9.Text + "', '', '" + TBIdE9.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE9.Text + "')";
					}
					else
					{
						if (!Versioned.IsNumeric(TBIdE9.Text))
						{
							TBIdE9.Text = "0";
						}
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base, posicion) VALUES (9, '" + TBCodigoE9.Text + "', '" + TBNombreE9.Text + "', '', '" + TBIdE9.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE9.Text + "', " + TBIdE9.Text + ")";
					}
				}
				else if (Operators.CompareString(CBElemento9.Text, "", TextCompare: false) == 0)
				{
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE9.Text + "', compacto= '" + TBIdE9.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE9.Text + "' WHERE numero= 9 AND codigo= '" + TBCodigoE9.Text + "'";
				}
				else
				{
					if (!Versioned.IsNumeric(TBIdE9.Text))
					{
						TBIdE9.Text = "0";
					}
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE9.Text + "', compacto= '" + TBIdE9.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE9.Text + "', posicion= " + TBIdE9.Text + " WHERE numero= 9 AND codigo= '" + TBCodigoE9.Text + "'";
				}
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos9L", TBCodigoE9.Text)) ? ("INSERT INTO elementos9L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE9.Text + "', '" + TBNombreE9.Text + "', '" + TBIdE9.Text + "', '" + TBAccesoE9.Text + "')") : ("UPDATE elementos9L SET acceso= '" + TBAccesoE9.Text + "', compacto= '" + TBIdE9.Text + "' WHERE codigo= '" + TBCodigoE9.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento9();
				DesHabilitarTextos9();
			}
			GBElemento9.Enabled = true;
			DGVElemento9.Enabled = true;
			TBElemento9.ReadOnly = true;
			TBPlural9.ReadOnly = true;
			CBElemento9.Enabled = false;
			HabilitarBotones9();
			renombrar9 = false;
			proceso9 = false;
		}
	}

	private void BAceptarE10_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar10)
			{
				if (Operators.CompareString(TBElemento10.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento10.Focus();
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento10.Text + "', plural= '" + TBPlural10.Text + "', asociados= '" + Class4.CodigoDe("P", CBElemento10.Text, "compacto") + "' WHERE numero= 10";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else
			{
				if (Operators.CompareString(TBCodigoE10.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE10.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE10.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE10.Focus();
					return;
				}
				if (nuevo10 & ExisteElemento(10, TBCodigoE10.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE10.Focus();
					return;
				}
				if (nuevo10 & ExisteNombre(10, TBNombreE10.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE10.Focus();
					return;
				}
				if ((!nuevo10 & (Operators.CompareString(TBCodigoE10.Text, codigoE10, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE10 + " por nuevo código " + TBCodigoE10.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE10.Text + "' WHERE numero= 10 AND codigo= '" + codigoE10 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num = 0;
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT tabla FROM ordenesL GROUP BY tabla", oleDbConnection3);
					string[] array = default;
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento10= '" + TBCodigoE10.Text + "' WHERE elemento10= '" + codigoE10 + "'";
								num++;
							}
						}
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num2 = num - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num3], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num3++;
						}
						oleDbConnection4.Close();
					}
				}
				int num6 = 0;
				int num7 = 0;
				if (CHBE10.Checked)
				{
					num6 = 1;
				}
				if (CHBSE10.Checked)
				{
					num7 = 1;
				}
				string cmdText2;
				if (nuevo10)
				{
					if (Operators.CompareString(CBElemento10.Text, "", TextCompare: false) == 0)
					{
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base) VALUES (10, '" + TBCodigoE10.Text + "', '" + TBNombreE10.Text + "', '', '" + TBIdE10.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE10.Text + "')";
					}
					else
					{
						if (!Versioned.IsNumeric(TBIdE10.Text))
						{
							TBIdE10.Text = "0";
						}
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base, posicion) VALUES (10, '" + TBCodigoE10.Text + "', '" + TBNombreE10.Text + "', '', '" + TBIdE10.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE10.Text + "', " + TBIdE10.Text + ")";
					}
				}
				else if (Operators.CompareString(CBElemento10.Text, "", TextCompare: false) == 0)
				{
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE10.Text + "', compacto= '" + TBIdE10.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE10.Text + "' WHERE numero= 10 AND codigo= '" + TBCodigoE10.Text + "'";
				}
				else
				{
					if (!Versioned.IsNumeric(TBIdE10.Text))
					{
						TBIdE10.Text = "0";
					}
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE10.Text + "', compacto= '" + TBIdE10.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE10.Text + "', posicion= " + TBIdE10.Text + " WHERE numero= 10 AND codigo= '" + TBCodigoE10.Text + "'";
				}
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos10L", TBCodigoE10.Text)) ? ("INSERT INTO elementos10L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE10.Text + "', '" + TBNombreE10.Text + "', '" + TBIdE10.Text + "', '" + TBAccesoE10.Text + "')") : ("UPDATE elementos10L SET acceso= '" + TBAccesoE10.Text + "', compacto= '" + TBIdE10.Text + "' WHERE codigo= '" + TBCodigoE10.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento10();
				DesHabilitarTextos10();
			}
			GBElemento10.Enabled = true;
			DGVElemento10.Enabled = true;
			TBElemento10.ReadOnly = true;
			TBPlural10.ReadOnly = true;
			CBElemento10.Enabled = false;
			HabilitarBotones10();
			renombrar10 = false;
			proceso10 = false;
		}
	}

	private void BAceptarE16_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar16)
			{
				if (Operators.CompareString(TBElemento16.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento16.Focus();
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento16.Text + "', plural= '" + TBPlural16.Text + "', asociados= '" + Class4.CodigoDe("P", CBElemento16.Text, "compacto") + "' WHERE numero= 16";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else
			{
				if (Operators.CompareString(TBCodigoE16.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE16.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE16.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE16.Focus();
					return;
				}
				if (nuevo16 & ExisteElemento(16, TBCodigoE16.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE16.Focus();
					return;
				}
				if (nuevo16 & ExisteNombre(16, TBNombreE16.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE16.Focus();
					return;
				}
				if ((!nuevo16 & (Operators.CompareString(TBCodigoE16.Text, codigoE16, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE16 + " por nuevo código " + TBCodigoE16.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE16.Text + "' WHERE numero= 16 AND codigo= '" + codigoE16 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num = 0;
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT tabla FROM ordenesL GROUP BY tabla", oleDbConnection3);
					string[] array = default;
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader.HasRows)
						{
							while (oleDbDataReader.Read())
							{
								array = (string[])Utils.CopyArray(array, new string[num + 1]);
								array[num] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento16= '" + TBCodigoE16.Text + "' WHERE elemento16= '" + codigoE16 + "'";
								num++;
							}
						}
					}
					if (num > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num2 = num - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num3], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num3++;
						}
						oleDbConnection4.Close();
					}
				}
				int num6 = 0;
				int num7 = 0;
				if (CHBE16.Checked)
				{
					num6 = 1;
				}
				if (CHBSE16.Checked)
				{
					num7 = 1;
				}
				string cmdText2;
				if (nuevo16)
				{
					if (Operators.CompareString(CBElemento16.Text, "", TextCompare: false) == 0)
					{
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base) VALUES (16, '" + TBCodigoE16.Text + "', '" + TBNombreE16.Text + "', '', '" + TBIdE16.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE16.Text + "')";
					}
					else
					{
						if (!Versioned.IsNumeric(TBIdE16.Text))
						{
							TBIdE16.Text = "0";
						}
						cmdText2 = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, base, posicion) VALUES (16, '" + TBCodigoE16.Text + "', '" + TBNombreE16.Text + "', '', '" + TBIdE16.Text + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + TBAccesoE16.Text + "', " + TBIdE16.Text + ")";
					}
				}
				else if (Operators.CompareString(CBElemento16.Text, "", TextCompare: false) == 0)
				{
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE16.Text + "', compacto= '" + TBIdE16.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE16.Text + "' WHERE numero= 16 AND codigo= '" + TBCodigoE16.Text + "'";
				}
				else
				{
					if (!Versioned.IsNumeric(TBIdE16.Text))
					{
						TBIdE16.Text = "0";
					}
					cmdText2 = "UPDATE elementosdetL SET nombre= '" + TBNombreE16.Text + "', compacto= '" + TBIdE16.Text + "', habilitado= " + Conversions.ToString(num6) + ", selecto= " + Conversions.ToString(num7) + ", base= '" + TBAccesoE16.Text + "', posicion= " + TBIdE16.Text + " WHERE numero= 16 AND codigo= '" + TBCodigoE16.Text + "'";
				}
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos16L", TBCodigoE16.Text)) ? ("INSERT INTO elementos16L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE16.Text + "', '" + TBNombreE16.Text + "', '" + TBIdE16.Text + "', '" + TBAccesoE16.Text + "')") : ("UPDATE elementos16L SET acceso= '" + TBAccesoE16.Text + "', compacto= '" + TBIdE16.Text + "' WHERE codigo= '" + TBCodigoE16.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento16();
				DesHabilitarTextos16();
			}
			GBElemento16.Enabled = true;
			DGVElemento16.Enabled = true;
			TBElemento16.ReadOnly = true;
			TBPlural16.ReadOnly = true;
			CBElemento16.Enabled = false;
			HabilitarBotones16();
			renombrar16 = false;
			proceso16 = false;
		}
	}

	private void BCancelarE8_Click(object sender, EventArgs e)
	{
		if (!renombrar8)
		{
			LeerContenidoElemento8();
		}
		DesHabilitarTextos8();
		GBElemento8.Enabled = true;
		DGVElemento8.Enabled = true;
		TBElemento8.ReadOnly = true;
		TBPlural8.ReadOnly = true;
		CBElemento8.Enabled = false;
		HabilitarBotones8();
		renombrar8 = false;
		proceso8 = false;
	}

	private void BCancelarE9_Click(object sender, EventArgs e)
	{
		if (!renombrar9)
		{
			LeerContenidoElemento9();
		}
		DesHabilitarTextos9();
		GBElemento9.Enabled = true;
		DGVElemento9.Enabled = true;
		TBElemento9.ReadOnly = true;
		TBPlural9.ReadOnly = true;
		CBElemento9.Enabled = false;
		HabilitarBotones9();
		renombrar9 = false;
		proceso9 = false;
	}

	private void BCancelarE10_Click(object sender, EventArgs e)
	{
		if (!renombrar10)
		{
			LeerContenidoElemento10();
		}
		DesHabilitarTextos10();
		GBElemento10.Enabled = true;
		DGVElemento10.Enabled = true;
		TBElemento10.ReadOnly = true;
		TBPlural10.ReadOnly = true;
		CBElemento10.Enabled = false;
		HabilitarBotones10();
		renombrar10 = false;
		proceso10 = false;
	}

	private void BCancelarE16_Click(object sender, EventArgs e)
	{
		if (!renombrar16)
		{
			LeerContenidoElemento16();
		}
		DesHabilitarTextos16();
		GBElemento16.Enabled = true;
		DGVElemento16.Enabled = true;
		TBElemento16.ReadOnly = true;
		TBPlural16.ReadOnly = true;
		CBElemento16.Enabled = false;
		HabilitarBotones16();
		renombrar16 = false;
		proceso16 = false;
	}

	private void BEliminarE8_Click(object sender, EventArgs e)
	{
		if (DGVElemento8.Rows.Count != 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso8 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 8 AND codigo= '", DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento8();
			proceso8 = false;
		}
	}

	private void BEliminarE8_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento8.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento8.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 8", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso8 = true;
			LimpiarTextos8();
			LeerElemento8();
			proceso8 = false;
		}
	}

	private void BEliminarE9_Click(object sender, EventArgs e)
	{
		if (DGVElemento9.Rows.Count != 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso9 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 9 AND codigo= '", DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento9();
			proceso9 = false;
		}
	}

	private void BEliminarE9_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento9.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento9.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 9", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso9 = true;
			LimpiarTextos9();
			LeerElemento9();
			proceso9 = false;
		}
	}

	private void BEliminarE10_Click(object sender, EventArgs e)
	{
		if (DGVElemento10.Rows.Count != 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso10 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 10 AND codigo= '", DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento10();
			proceso10 = false;
		}
	}

	private void BEliminarE10_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento10.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento10.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 10", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso10 = true;
			LimpiarTextos10();
			LeerElemento10();
			proceso10 = false;
		}
	}

	private void BEliminarE16_Click(object sender, EventArgs e)
	{
		if (DGVElemento16.Rows.Count != 0 && MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso16 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 16 AND codigo= '", DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento16();
			proceso16 = false;
		}
	}

	private void BEliminarE16_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento16.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento16.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 16", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso16 = true;
			LimpiarTextos16();
			LeerElemento16();
			proceso16 = false;
		}
	}

	private void BListarE8_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento8.Rows.Count - 1;
			int num4 = 0;
			string[] array = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento8.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento8.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento8.Rows[num4].Cells[0].Value, ", ")));
				}
				num4++;
			}
			if (Operators.CompareString(Strings.Right(text, 2), ", ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 2);
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text2 = Conversions.ToString(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[0].Value);
			if (Operators.CompareString(text, text2, TextCompare: false) == 0 || MessageBox.Show("fusionar códigos " + text + " como código " + text2 + "?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
			{
				return;
			}
			text = "";
			int num7 = Information.UBound(array);
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num8], text2, TextCompare: false) != 0)
				{
					text = text + "elemento8= '" + array[num8] + "' OR ";
				}
				num8++;
			}
			if (Operators.CompareString(Strings.Right(text, 4), " OR ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 4);
			}
			int num10 = finicio.Year * 100 + finicio.Month;
			int num11 = DateAndTime.Now.Year * 100 + DateAndTime.Now.Month;
			int num12 = num10;
			string[] array2 = default;
			while (num12 <= num11)
			{
				array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento8= '" + text2 + "' WHERE " + text;
				num2++;
				num12++;
				if (Operators.CompareString(Strings.Mid(num12.ToString(), 5, 2), "13", TextCompare: false) == 0)
				{
					num12 += 88;
				}
			}
			int num13 = Information.UBound(array);
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num6 = num13;
				if (num15 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num14], text2, TextCompare: false) != 0)
				{
					array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 8 AND codigo= '" + array[num14] + "'";
					num2++;
				}
				num14++;
			}
			if (num2 > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num16 = num2 - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num6 = num16;
					if (num18 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array2[num17], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num17++;
				}
				oleDbConnection.Close();
			}
			LeerElemento8();
		}
	}

	private void BListarE9_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento9.Rows.Count - 1;
			int num4 = 0;
			string[] array = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento9.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento9.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento9.Rows[num4].Cells[0].Value, ", ")));
				}
				num4++;
			}
			if (Operators.CompareString(Strings.Right(text, 2), ", ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 2);
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text2 = Conversions.ToString(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[0].Value);
			if (Operators.CompareString(text, text2, TextCompare: false) == 0 || MessageBox.Show("fusionar códigos " + text + " como código " + text2 + "?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
			{
				return;
			}
			text = "";
			int num7 = Information.UBound(array);
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num8], text2, TextCompare: false) != 0)
				{
					text = text + "elemento9= '" + array[num8] + "' OR ";
				}
				num8++;
			}
			if (Operators.CompareString(Strings.Right(text, 4), " OR ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 4);
			}
			int num10 = finicio.Year * 100 + finicio.Month;
			int num11 = DateAndTime.Now.Year * 100 + DateAndTime.Now.Month;
			int num12 = num10;
			string[] array2 = default;
			while (num12 <= num11)
			{
				array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento9= '" + text2 + "' WHERE " + text;
				num2++;
				num12++;
				if (Operators.CompareString(Strings.Mid(num12.ToString(), 5, 2), "13", TextCompare: false) == 0)
				{
					num12 += 88;
				}
			}
			int num13 = Information.UBound(array);
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num6 = num13;
				if (num15 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num14], text2, TextCompare: false) != 0)
				{
					array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 9 AND codigo= '" + array[num14] + "'";
					num2++;
				}
				num14++;
			}
			if (num2 > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num16 = num2 - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num6 = num16;
					if (num18 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array2[num17], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num17++;
				}
				oleDbConnection.Close();
			}
			LeerElemento9();
		}
	}

	private void BListarE10_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento10.Rows.Count - 1;
			int num4 = 0;
			string[] array = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento10.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento10.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento10.Rows[num4].Cells[0].Value, ", ")));
				}
				num4++;
			}
			if (Operators.CompareString(Strings.Right(text, 2), ", ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 2);
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text2 = Conversions.ToString(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[0].Value);
			if (Operators.CompareString(text, text2, TextCompare: false) == 0 || MessageBox.Show("fusionar códigos " + text + " como código " + text2 + "?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
			{
				return;
			}
			text = "";
			int num7 = Information.UBound(array);
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num8], text2, TextCompare: false) != 0)
				{
					text = text + "elemento10= '" + array[num8] + "' OR ";
				}
				num8++;
			}
			if (Operators.CompareString(Strings.Right(text, 4), " OR ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 4);
			}
			int num10 = finicio.Year * 100 + finicio.Month;
			int num11 = DateAndTime.Now.Year * 100 + DateAndTime.Now.Month;
			int num12 = num10;
			string[] array2 = default;
			while (num12 <= num11)
			{
				array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento10= '" + text2 + "' WHERE " + text;
				num2++;
				num12++;
				if (Operators.CompareString(Strings.Mid(num12.ToString(), 5, 2), "13", TextCompare: false) == 0)
				{
					num12 += 88;
				}
			}
			int num13 = Information.UBound(array);
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num6 = num13;
				if (num15 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num14], text2, TextCompare: false) != 0)
				{
					array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 10 AND codigo= '" + array[num14] + "'";
					num2++;
				}
				num14++;
			}
			if (num2 > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num16 = num2 - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num6 = num16;
					if (num18 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array2[num17], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num17++;
				}
				oleDbConnection.Close();
			}
			LeerElemento10();
		}
	}

	private void BListarE16_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento16.Rows.Count - 1;
			int num4 = 0;
			string[] array = default;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento16.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento16.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento16.Rows[num4].Cells[0].Value, ", ")));
				}
				num4++;
			}
			if (Operators.CompareString(Strings.Right(text, 2), ", ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 2);
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			string text2 = Conversions.ToString(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[0].Value);
			if (Operators.CompareString(text, text2, TextCompare: false) == 0 || MessageBox.Show("fusionar códigos " + text + " como código " + text2 + "?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
			{
				return;
			}
			text = "";
			int num7 = Information.UBound(array);
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num8], text2, TextCompare: false) != 0)
				{
					text = text + "elemento16= '" + array[num8] + "' OR ";
				}
				num8++;
			}
			if (Operators.CompareString(Strings.Right(text, 4), " OR ", TextCompare: false) == 0)
			{
				text = Strings.Left(text, text.Length - 4);
			}
			int num10 = finicio.Year * 100 + finicio.Month;
			int num11 = DateAndTime.Now.Year * 100 + DateAndTime.Now.Month;
			int num12 = num10;
			string[] array2 = default;
			while (num12 <= num11)
			{
				array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento16= '" + text2 + "' WHERE " + text;
				num2++;
				num12++;
				if (Operators.CompareString(Strings.Mid(num12.ToString(), 5, 2), "13", TextCompare: false) == 0)
				{
					num12 += 88;
				}
			}
			int num13 = Information.UBound(array);
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num6 = num13;
				if (num15 > num6)
				{
					break;
				}
				if (Operators.CompareString(array[num14], text2, TextCompare: false) != 0)
				{
					array2 = (string[])Utils.CopyArray(array2, new string[num2 + 1]);
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 16 AND codigo= '" + array[num14] + "'";
					num2++;
				}
				num14++;
			}
			if (num2 > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num16 = num2 - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num6 = num16;
					if (num18 > num6)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array2[num17], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num17++;
				}
				oleDbConnection.Close();
			}
			LeerElemento16();
		}
	}

	private void DGVElemento8_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso8)
		{
			LeerContenidoElemento8();
		}
	}

	private void DGVElemento9_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso9)
		{
			LeerContenidoElemento9();
		}
	}

	private void DGVElemento10_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso10)
		{
			LeerContenidoElemento10();
		}
	}

	private void DGVElemento16_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso16)
		{
			LeerContenidoElemento16();
		}
	}

	private void DesHabilitarBotones8()
	{
		BCambiarE8.Visible = false;
		BCrearE8.Visible = false;
		BModificarE8.Visible = false;
		BEliminarE8.Visible = false;
		BListarE8.Visible = false;
		BAceptarE8.Visible = true;
		BCancelarE8.Visible = true;
	}

	private void DesHabilitarBotones9()
	{
		BCambiarE9.Visible = false;
		BCrearE9.Visible = false;
		BModificarE9.Visible = false;
		BEliminarE9.Visible = false;
		BListarE9.Visible = false;
		BAceptarE9.Visible = true;
		BCancelarE9.Visible = true;
	}

	private void DesHabilitarBotones10()
	{
		BCambiarE10.Visible = false;
		BCrearE10.Visible = false;
		BModificarE10.Visible = false;
		BEliminarE10.Visible = false;
		BListarE10.Visible = false;
		BAceptarE10.Visible = true;
		BCancelarE10.Visible = true;
	}

	private void DesHabilitarBotones16()
	{
		BCambiarE16.Visible = false;
		BCrearE16.Visible = false;
		BModificarE16.Visible = false;
		BEliminarE16.Visible = false;
		BListarE16.Visible = false;
		BAceptarE16.Visible = true;
		BCancelarE16.Visible = true;
	}

	private void HabilitarBotones8()
	{
		BCambiarE8.Visible = true;
		BCrearE8.Visible = true;
		BModificarE8.Visible = true;
		BEliminarE8.Visible = true;
		BListarE8.Visible = true;
		BAceptarE8.Visible = false;
		BCancelarE8.Visible = false;
	}

	private void HabilitarBotones9()
	{
		BCambiarE9.Visible = true;
		BCrearE9.Visible = true;
		BModificarE9.Visible = true;
		BEliminarE9.Visible = true;
		BListarE9.Visible = true;
		BAceptarE9.Visible = false;
		BCancelarE9.Visible = false;
	}

	private void HabilitarBotones10()
	{
		BCambiarE10.Visible = true;
		BCrearE10.Visible = true;
		BModificarE10.Visible = true;
		BEliminarE10.Visible = true;
		BListarE10.Visible = true;
		BAceptarE10.Visible = false;
		BCancelarE10.Visible = false;
	}

	private void HabilitarBotones16()
	{
		BCambiarE16.Visible = true;
		BCrearE16.Visible = true;
		BModificarE16.Visible = true;
		BEliminarE16.Visible = true;
		BListarE16.Visible = true;
		BAceptarE16.Visible = false;
		BCancelarE16.Visible = false;
	}

	private void DesHabilitarTextos8()
	{
		TBCodigoE8.ReadOnly = true;
		TBNombreE8.ReadOnly = true;
		TBIdE8.ReadOnly = true;
		CHBE8.Enabled = false;
		CHBSE8.Enabled = false;
		TBAccesoE8.ReadOnly = true;
	}

	private void DesHabilitarTextos9()
	{
		TBCodigoE9.ReadOnly = true;
		TBNombreE9.ReadOnly = true;
		TBIdE9.ReadOnly = true;
		CHBE9.Enabled = false;
		CHBSE9.Enabled = false;
		TBAccesoE9.ReadOnly = true;
	}

	private void DesHabilitarTextos10()
	{
		TBCodigoE10.ReadOnly = true;
		TBNombreE10.ReadOnly = true;
		TBIdE10.ReadOnly = true;
		CHBE10.Enabled = false;
		CHBSE10.Enabled = false;
		TBAccesoE10.ReadOnly = true;
	}

	private void DesHabilitarTextos16()
	{
		TBCodigoE16.ReadOnly = true;
		TBNombreE16.ReadOnly = true;
		TBIdE16.ReadOnly = true;
		CHBE16.Enabled = false;
		CHBSE16.Enabled = false;
		TBAccesoE16.ReadOnly = true;
	}

	private void HabilitarTextos8()
	{
		TBCodigoE8.ReadOnly = false;
		TBNombreE8.ReadOnly = false;
		TBIdE8.ReadOnly = false;
		CHBE8.Enabled = true;
		CHBSE8.Enabled = true;
		TBAccesoE8.ReadOnly = false;
		codigoE8 = TBCodigoE8.Text;
	}

	private void HabilitarTextos9()
	{
		TBCodigoE9.ReadOnly = false;
		TBNombreE9.ReadOnly = false;
		TBIdE9.ReadOnly = false;
		CHBE9.Enabled = true;
		CHBSE9.Enabled = true;
		TBAccesoE9.ReadOnly = false;
		codigoE9 = TBCodigoE9.Text;
	}

	private void HabilitarTextos10()
	{
		TBCodigoE10.ReadOnly = false;
		TBNombreE10.ReadOnly = false;
		TBIdE10.ReadOnly = false;
		CHBE10.Enabled = true;
		CHBSE10.Enabled = true;
		TBAccesoE10.ReadOnly = false;
		codigoE10 = TBCodigoE10.Text;
	}

	private void HabilitarTextos16()
	{
		TBCodigoE16.ReadOnly = false;
		TBNombreE16.ReadOnly = false;
		TBIdE16.ReadOnly = false;
		CHBE16.Enabled = true;
		CHBSE16.Enabled = true;
		TBAccesoE16.ReadOnly = false;
		codigoE16 = TBCodigoE16.Text;
	}

	public void LimpiarTextos8()
	{
		TBCodigoE8.Text = "";
		TBNombreE8.Text = "";
		TBIdE8.Text = "";
		CHBE8.Checked = false;
		CHBSE8.Checked = false;
		TBAccesoE8.Text = "";
	}

	public void LimpiarTextos9()
	{
		TBCodigoE9.Text = "";
		TBNombreE9.Text = "";
		TBIdE9.Text = "";
		CHBE9.Checked = false;
		CHBSE9.Checked = false;
		TBAccesoE9.Text = "";
	}

	public void LimpiarTextos10()
	{
		TBCodigoE10.Text = "";
		TBNombreE10.Text = "";
		TBIdE10.Text = "";
		CHBE10.Checked = false;
		CHBSE10.Checked = false;
		TBAccesoE10.Text = "";
	}

	public void LimpiarTextos16()
	{
		TBCodigoE16.Text = "";
		TBNombreE16.Text = "";
		TBIdE16.Text = "";
		CHBE16.Checked = false;
		CHBSE16.Checked = false;
		TBAccesoE16.Text = "";
	}

	public void LeerContenidoElemento8()
	{
		try
		{
			TBCodigoE8.Text = Conversions.ToString(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[0].Value);
			TBNombreE8.Text = Conversions.ToString(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[1].Value);
			TBIdE8.Text = Conversions.ToString(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[2].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
			{
				CHBE8.Checked = true;
			}
			else
			{
				CHBE8.Checked = false;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVElemento8.Rows[DGVElemento8.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
			{
				CHBSE8.Checked = true;
			}
			else
			{
				CHBSE8.Checked = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void LeerContenidoElemento9()
	{
		try
		{
			TBCodigoE9.Text = Conversions.ToString(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[0].Value);
			TBNombreE9.Text = Conversions.ToString(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[1].Value);
			TBIdE9.Text = Conversions.ToString(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[2].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
			{
				CHBE9.Checked = true;
			}
			else
			{
				CHBE9.Checked = false;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVElemento9.Rows[DGVElemento9.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
			{
				CHBSE9.Checked = true;
			}
			else
			{
				CHBSE9.Checked = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void LeerContenidoElemento10()
	{
		try
		{
			TBCodigoE10.Text = Conversions.ToString(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[0].Value);
			TBNombreE10.Text = Conversions.ToString(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[1].Value);
			TBIdE10.Text = Conversions.ToString(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[2].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
			{
				CHBE10.Checked = true;
			}
			else
			{
				CHBE10.Checked = false;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVElemento10.Rows[DGVElemento10.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
			{
				CHBSE10.Checked = true;
			}
			else
			{
				CHBSE10.Checked = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void LeerContenidoElemento16()
	{
		try
		{
			TBCodigoE16.Text = Conversions.ToString(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[0].Value);
			TBNombreE16.Text = Conversions.ToString(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[1].Value);
			TBIdE16.Text = Conversions.ToString(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[2].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
			{
				CHBE16.Checked = true;
			}
			else
			{
				CHBE16.Checked = false;
			}
			if (Operators.ConditionalCompareObjectEqual(DGVElemento16.Rows[DGVElemento16.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
			{
				CHBSE16.Checked = true;
			}
			else
			{
				CHBSE16.Checked = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private string NombreDeElemento(int numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'O' AND posicion= " + Conversions.ToString(numero), oleDbConnection);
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

	private string CodigoAgrupacionDe(string pertenencia)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM agrupacionesL WHERE numero= 1 AND nombre= '" + pertenencia + "'", oleDbConnection);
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

	private string NombreAgrupacionDe(string pertenencia)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM agrupacionesL WHERE numero= 1 AND codigo= '" + pertenencia + "'", oleDbConnection);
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

	public bool ExisteNombre(int numero, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteEnWeb(string tabla, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM " + tabla + " WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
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
