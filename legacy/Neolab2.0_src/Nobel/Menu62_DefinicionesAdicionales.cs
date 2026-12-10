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
public class Menu62_DefinicionesAdicionales : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PEle5")]
	private Panel _PEle5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBElemento5")]
	private TextBox _TBElemento5;

	[AccessedThroughProperty("GBElemento5")]
	private GroupBox _GBElemento5;

	[AccessedThroughProperty("BListarE5")]
	private Button _BListarE5;

	[AccessedThroughProperty("BEliminarE5")]
	private Button _BEliminarE5;

	[AccessedThroughProperty("BModificarE5")]
	private Button _BModificarE5;

	[AccessedThroughProperty("BCambiarE5")]
	private Button _BCambiarE5;

	[AccessedThroughProperty("DGVElemento5")]
	private DataGridView _DGVElemento5;

	[AccessedThroughProperty("BCrearE5")]
	private Button _BCrearE5;

	[AccessedThroughProperty("BCancelarE5")]
	private Button _BCancelarE5;

	[AccessedThroughProperty("BAceptarE5")]
	private Button _BAceptarE5;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNombreE5")]
	private TextBox _TBNombreE5;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBCodigoE5")]
	private TextBox _TBCodigoE5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBIdE5")]
	private TextBox _TBIdE5;

	[AccessedThroughProperty("PEle6")]
	private Panel _PEle6;

	[AccessedThroughProperty("BModificarE6")]
	private Button _BModificarE6;

	[AccessedThroughProperty("BCambiarE6")]
	private Button _BCambiarE6;

	[AccessedThroughProperty("DGVElemento6")]
	private DataGridView _DGVElemento6;

	[AccessedThroughProperty("BCrearE6")]
	private Button _BCrearE6;

	[AccessedThroughProperty("GBElemento6")]
	private GroupBox _GBElemento6;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBIdE6")]
	private TextBox _TBIdE6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombreE6")]
	private TextBox _TBNombreE6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigoE6")]
	private TextBox _TBCodigoE6;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBElemento6")]
	private TextBox _TBElemento6;

	[AccessedThroughProperty("BlistarE6")]
	private Button _BlistarE6;

	[AccessedThroughProperty("BEliminarE6")]
	private Button _BEliminarE6;

	[AccessedThroughProperty("BCancelarE6")]
	private Button _BCancelarE6;

	[AccessedThroughProperty("BAceptarE6")]
	private Button _BAceptarE6;

	[AccessedThroughProperty("PEle7")]
	private Panel _PEle7;

	[AccessedThroughProperty("BModificarE7")]
	private Button _BModificarE7;

	[AccessedThroughProperty("BCambiarE7")]
	private Button _BCambiarE7;

	[AccessedThroughProperty("DGVElemento7")]
	private DataGridView _DGVElemento7;

	[AccessedThroughProperty("BCrearE7")]
	private Button _BCrearE7;

	[AccessedThroughProperty("GBElemento7")]
	private GroupBox _GBElemento7;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBIdE7")]
	private TextBox _TBIdE7;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBNombreE7")]
	private TextBox _TBNombreE7;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TBCodigoE7")]
	private TextBox _TBCodigoE7;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TBElemento7")]
	private TextBox _TBElemento7;

	[AccessedThroughProperty("BlistarE7")]
	private Button _BlistarE7;

	[AccessedThroughProperty("BEliminarE7")]
	private Button _BEliminarE7;

	[AccessedThroughProperty("BCancelarE7")]
	private Button _BCancelarE7;

	[AccessedThroughProperty("BAceptarE7")]
	private Button _BAceptarE7;

	[AccessedThroughProperty("CHBE5")]
	private CheckBox _CHBE5;

	[AccessedThroughProperty("CHBE6")]
	private CheckBox _CHBE6;

	[AccessedThroughProperty("CHBE7")]
	private CheckBox _CHBE7;

	[AccessedThroughProperty("CHBSE5")]
	private CheckBox _CHBSE5;

	[AccessedThroughProperty("CHBSE6")]
	private CheckBox _CHBSE6;

	[AccessedThroughProperty("CHBSE7")]
	private CheckBox _CHBSE7;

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

	[AccessedThroughProperty("TBAccesoE5")]
	private TextBox _TBAccesoE5;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("TBAccesoE6")]
	private TextBox _TBAccesoE6;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("TBAccesoE7")]
	private TextBox _TBAccesoE7;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("LTipo5")]
	private Label _LTipo5;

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

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("LTipo7")]
	private Label _LTipo7;

	[AccessedThroughProperty("DGVAgrupacion6")]
	private DataGridView _DGVAgrupacion6;

	[AccessedThroughProperty("LTipo6")]
	private Label _LTipo6;

	[AccessedThroughProperty("CBTipo6")]
	private ComboBox _CBTipo6;

	[AccessedThroughProperty("CBTipo5")]
	private ComboBox _CBTipo5;

	[AccessedThroughProperty("DGVAgrupacion5")]
	private DataGridView _DGVAgrupacion5;

	[AccessedThroughProperty("CBTipo7")]
	private ComboBox _CBTipo7;

	[AccessedThroughProperty("DGVAgrupacion7")]
	private DataGridView _DGVAgrupacion7;

	[AccessedThroughProperty("L6")]
	private Label _L6;

	[AccessedThroughProperty("L5")]
	private Label _L5;

	[AccessedThroughProperty("L7")]
	private Label _L7;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("RBLetra5")]
	private RadioButton _RBLetra5;

	[AccessedThroughProperty("RBNombre5")]
	private RadioButton _RBNombre5;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("RBLetra6")]
	private RadioButton _RBLetra6;

	[AccessedThroughProperty("RBNombre6")]
	private RadioButton _RBNombre6;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("RBLetra7")]
	private RadioButton _RBLetra7;

	[AccessedThroughProperty("RBNombre7")]
	private RadioButton _RBNombre7;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBPlural5")]
	private TextBox _TBPlural5;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TBPlural6")]
	private TextBox _TBPlural6;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TBPlural7")]
	private TextBox _TBPlural7;

	[AccessedThroughProperty("BWeb")]
	private Button _BWeb;

	private string servidorlab;

	private string servidorweb;

	private string perfil;

	private string idweb;

	private string codigoE5;

	private string codigoE6;

	private string codigoE7;

	private bool nuevo5;

	private bool nuevo6;

	private bool nuevo7;

	private bool renombrar5;

	private bool renombrar6;

	private bool renombrar7;

	private bool proceso5;

	private bool proceso6;

	private bool proceso7;

	private bool admin;

	private bool soporte;

	private bool activoweb;

	private DateTime finicio;

	internal virtual Panel PEle5
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle5 = value;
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

	internal virtual TextBox TBElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento5 = value;
		}
	}

	internal virtual GroupBox GBElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento5 = value;
		}
	}

	internal virtual Button BListarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE5 != null)
			{
				_BListarE5.Click -= BListarE5_Click;
			}
			_BListarE5 = value;
			if (_BListarE5 != null)
			{
				_BListarE5.Click += BListarE5_Click;
			}
		}
	}

	internal virtual Button BEliminarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE5 != null)
			{
				_BEliminarE5.MouseDown -= BEliminarE5_MouseDown;
				_BEliminarE5.Click -= BEliminarE5_Click;
			}
			_BEliminarE5 = value;
			if (_BEliminarE5 != null)
			{
				_BEliminarE5.MouseDown += BEliminarE5_MouseDown;
				_BEliminarE5.Click += BEliminarE5_Click;
			}
		}
	}

	internal virtual Button BModificarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE5 != null)
			{
				_BModificarE5.Click -= BModificarE5_Click;
			}
			_BModificarE5 = value;
			if (_BModificarE5 != null)
			{
				_BModificarE5.Click += BModificarE5_Click;
			}
		}
	}

	internal virtual Button BCambiarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE5 != null)
			{
				_BCambiarE5.Click -= BCambiarE5_Click;
			}
			_BCambiarE5 = value;
			if (_BCambiarE5 != null)
			{
				_BCambiarE5.Click += BCambiarE5_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento5 != null)
			{
				_DGVElemento5.CurrentCellChanged -= DGVElemento5_CurrentCellChanged;
			}
			_DGVElemento5 = value;
			if (_DGVElemento5 != null)
			{
				_DGVElemento5.CurrentCellChanged += DGVElemento5_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE5 != null)
			{
				_BCrearE5.Click -= BCrearE5_Click;
			}
			_BCrearE5 = value;
			if (_BCrearE5 != null)
			{
				_BCrearE5.Click += BCrearE5_Click;
			}
		}
	}

	internal virtual Button BCancelarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE5 != null)
			{
				_BCancelarE5.Click -= BCancelarE5_Click;
			}
			_BCancelarE5 = value;
			if (_BCancelarE5 != null)
			{
				_BCancelarE5.Click += BCancelarE5_Click;
			}
		}
	}

	internal virtual Button BAceptarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE5 != null)
			{
				_BAceptarE5.Click -= BAceptarE5_Click;
			}
			_BAceptarE5 = value;
			if (_BAceptarE5 != null)
			{
				_BAceptarE5.Click += BAceptarE5_Click;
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

	internal virtual TextBox TBNombreE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE5 = value;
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

	internal virtual TextBox TBCodigoE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE5 = value;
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

	internal virtual TextBox TBIdE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE5 = value;
		}
	}

	internal virtual Panel PEle6
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle6 = value;
		}
	}

	internal virtual Button BModificarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE6 != null)
			{
				_BModificarE6.Click -= BModificarE6_Click;
			}
			_BModificarE6 = value;
			if (_BModificarE6 != null)
			{
				_BModificarE6.Click += BModificarE6_Click;
			}
		}
	}

	internal virtual Button BCambiarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE6 != null)
			{
				_BCambiarE6.Click -= BCambiarE6_Click;
			}
			_BCambiarE6 = value;
			if (_BCambiarE6 != null)
			{
				_BCambiarE6.Click += BCambiarE6_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento6 != null)
			{
				_DGVElemento6.CurrentCellChanged -= DGVElemento6_CurrentCellChanged;
			}
			_DGVElemento6 = value;
			if (_DGVElemento6 != null)
			{
				_DGVElemento6.CurrentCellChanged += DGVElemento6_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE6 != null)
			{
				_BCrearE6.Click -= BCrearE6_Click;
			}
			_BCrearE6 = value;
			if (_BCrearE6 != null)
			{
				_BCrearE6.Click += BCrearE6_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento6 = value;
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

	internal virtual TextBox TBIdE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE6 = value;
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

	internal virtual TextBox TBNombreE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE6 = value;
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

	internal virtual TextBox TBCodigoE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE6 = value;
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

	internal virtual TextBox TBElemento6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento6 = value;
		}
	}

	internal virtual Button BlistarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BlistarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BlistarE6 != null)
			{
				_BlistarE6.Click -= BListarE6_Click;
			}
			_BlistarE6 = value;
			if (_BlistarE6 != null)
			{
				_BlistarE6.Click += BListarE6_Click;
			}
		}
	}

	internal virtual Button BEliminarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE6 != null)
			{
				_BEliminarE6.MouseDown -= BEliminarE6_MouseDown;
				_BEliminarE6.Click -= BEliminarE6_Click;
			}
			_BEliminarE6 = value;
			if (_BEliminarE6 != null)
			{
				_BEliminarE6.MouseDown += BEliminarE6_MouseDown;
				_BEliminarE6.Click += BEliminarE6_Click;
			}
		}
	}

	internal virtual Button BCancelarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE6 != null)
			{
				_BCancelarE6.Click -= BCancelarE6_Click;
			}
			_BCancelarE6 = value;
			if (_BCancelarE6 != null)
			{
				_BCancelarE6.Click += BCancelarE6_Click;
			}
		}
	}

	internal virtual Button BAceptarE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE6 != null)
			{
				_BAceptarE6.Click -= BAceptarE6_Click;
			}
			_BAceptarE6 = value;
			if (_BAceptarE6 != null)
			{
				_BAceptarE6.Click += BAceptarE6_Click;
			}
		}
	}

	internal virtual Panel PEle7
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle7 = value;
		}
	}

	internal virtual Button BModificarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE7 != null)
			{
				_BModificarE7.Click -= BModificarE7_Click;
			}
			_BModificarE7 = value;
			if (_BModificarE7 != null)
			{
				_BModificarE7.Click += BModificarE7_Click;
			}
		}
	}

	internal virtual Button BCambiarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE7 != null)
			{
				_BCambiarE7.Click -= BCambiarE7_Click;
			}
			_BCambiarE7 = value;
			if (_BCambiarE7 != null)
			{
				_BCambiarE7.Click += BCambiarE7_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento7 != null)
			{
				_DGVElemento7.CurrentCellChanged -= DGVElemento7_CurrentCellChanged;
			}
			_DGVElemento7 = value;
			if (_DGVElemento7 != null)
			{
				_DGVElemento7.CurrentCellChanged += DGVElemento7_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE7 != null)
			{
				_BCrearE7.Click -= BCrearE7_Click;
			}
			_BCrearE7 = value;
			if (_BCrearE7 != null)
			{
				_BCrearE7.Click += BCrearE7_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento7 = value;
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

	internal virtual TextBox TBIdE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE7 = value;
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

	internal virtual TextBox TBNombreE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE7 = value;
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

	internal virtual TextBox TBCodigoE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE7 = value;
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

	internal virtual TextBox TBElemento7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento7 = value;
		}
	}

	internal virtual Button BlistarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BlistarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BlistarE7 != null)
			{
				_BlistarE7.Click -= BListarE7_Click;
			}
			_BlistarE7 = value;
			if (_BlistarE7 != null)
			{
				_BlistarE7.Click += BListarE7_Click;
			}
		}
	}

	internal virtual Button BEliminarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE7 != null)
			{
				_BEliminarE7.MouseDown -= BEliminarE7_MouseDown;
				_BEliminarE7.Click -= BEliminarE7_Click;
			}
			_BEliminarE7 = value;
			if (_BEliminarE7 != null)
			{
				_BEliminarE7.MouseDown += BEliminarE7_MouseDown;
				_BEliminarE7.Click += BEliminarE7_Click;
			}
		}
	}

	internal virtual Button BCancelarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE7 != null)
			{
				_BCancelarE7.Click -= BCancelarE7_Click;
			}
			_BCancelarE7 = value;
			if (_BCancelarE7 != null)
			{
				_BCancelarE7.Click += BCancelarE7_Click;
			}
		}
	}

	internal virtual Button BAceptarE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE7 != null)
			{
				_BAceptarE7.Click -= BAceptarE7_Click;
			}
			_BAceptarE7 = value;
			if (_BAceptarE7 != null)
			{
				_BAceptarE7.Click += BAceptarE7_Click;
			}
		}
	}

	internal virtual CheckBox CHBE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE5 = value;
		}
	}

	internal virtual CheckBox CHBE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE6 = value;
		}
	}

	internal virtual CheckBox CHBE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE7 = value;
		}
	}

	internal virtual CheckBox CHBSE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE5 = value;
		}
	}

	internal virtual CheckBox CHBSE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE6 = value;
		}
	}

	internal virtual CheckBox CHBSE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE7 = value;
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

	internal virtual TextBox TBAccesoE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE5 = value;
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

	internal virtual TextBox TBAccesoE6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE6 = value;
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

	internal virtual TextBox TBAccesoE7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccesoE7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccesoE7 = value;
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

	internal virtual Label LTipo5
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTipo5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTipo5 = value;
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

	internal virtual Label LTipo7
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTipo7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTipo7 = value;
		}
	}

	internal virtual DataGridView DGVAgrupacion6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVAgrupacion6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVAgrupacion6 != null)
			{
				_DGVAgrupacion6.CellBeginEdit -= DGVAgrupacion_CellBeginEdit;
			}
			_DGVAgrupacion6 = value;
			if (_DGVAgrupacion6 != null)
			{
				_DGVAgrupacion6.CellBeginEdit += DGVAgrupacion_CellBeginEdit;
			}
		}
	}

	internal virtual Label LTipo6
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTipo6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTipo6 = value;
		}
	}

	internal virtual ComboBox CBTipo6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo6 = value;
		}
	}

	internal virtual ComboBox CBTipo5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo5 = value;
		}
	}

	internal virtual DataGridView DGVAgrupacion5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVAgrupacion5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVAgrupacion5 != null)
			{
				_DGVAgrupacion5.CellBeginEdit -= DGVAgrupacion_CellBeginEdit;
			}
			_DGVAgrupacion5 = value;
			if (_DGVAgrupacion5 != null)
			{
				_DGVAgrupacion5.CellBeginEdit += DGVAgrupacion_CellBeginEdit;
			}
		}
	}

	internal virtual ComboBox CBTipo7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo7 = value;
		}
	}

	internal virtual DataGridView DGVAgrupacion7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVAgrupacion7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVAgrupacion7 != null)
			{
				_DGVAgrupacion7.CellBeginEdit -= DGVAgrupacion_CellBeginEdit;
			}
			_DGVAgrupacion7 = value;
			if (_DGVAgrupacion7 != null)
			{
				_DGVAgrupacion7.CellBeginEdit += DGVAgrupacion_CellBeginEdit;
			}
		}
	}

	internal virtual Label L6
	{
		[DebuggerNonUserCode]
		get
		{
			return _L6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L6 = value;
		}
	}

	internal virtual Label L5
	{
		[DebuggerNonUserCode]
		get
		{
			return _L5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L5 = value;
		}
	}

	internal virtual Label L7
	{
		[DebuggerNonUserCode]
		get
		{
			return _L7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L7 = value;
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

	internal virtual RadioButton RBLetra5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBLetra5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBLetra5 = value;
		}
	}

	internal virtual RadioButton RBNombre5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNombre5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNombre5 = value;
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

	internal virtual RadioButton RBLetra6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBLetra6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBLetra6 = value;
		}
	}

	internal virtual RadioButton RBNombre6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNombre6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNombre6 = value;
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

	internal virtual RadioButton RBLetra7
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBLetra7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBLetra7 = value;
		}
	}

	internal virtual RadioButton RBNombre7
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNombre7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNombre7 = value;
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

	internal virtual TextBox TBPlural5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural5 = value;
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

	internal virtual TextBox TBPlural6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural6 = value;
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

	internal virtual TextBox TBPlural7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural7 = value;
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

	[DebuggerNonUserCode]
	public Menu62_DefinicionesAdicionales()
	{
		Load += DefinicionesAdi_Load;
		Activated += DefinAdi_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu62_DefinicionesAdicionales));
		this.PEle5 = new System.Windows.Forms.Panel();
		this.Label18 = new System.Windows.Forms.Label();
		this.TBPlural5 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.RBLetra5 = new System.Windows.Forms.RadioButton();
		this.RBNombre5 = new System.Windows.Forms.RadioButton();
		this.Label13 = new System.Windows.Forms.Label();
		this.L5 = new System.Windows.Forms.Label();
		this.CBTipo5 = new System.Windows.Forms.ComboBox();
		this._DGVAgrupacion5 = new System.Windows.Forms.DataGridView();
		this._DGVAgrupacion5.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVAgrupacion_CellBeginEdit);
		this.LTipo5 = new System.Windows.Forms.Label();
		this._BModificarE5 = new System.Windows.Forms.Button();
		this._BModificarE5.Click += new System.EventHandler(this.BModificarE5_Click);
		this._BCambiarE5 = new System.Windows.Forms.Button();
		this._BCambiarE5.Click += new System.EventHandler(this.BCambiarE5_Click);
		this._DGVElemento5 = new System.Windows.Forms.DataGridView();
		this._DGVElemento5.CurrentCellChanged += new System.EventHandler(this.DGVElemento5_CurrentCellChanged);
		this._BCrearE5 = new System.Windows.Forms.Button();
		this._BCrearE5.Click += new System.EventHandler(this.BCrearE5_Click);
		this.GBElemento5 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE5 = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.CHBSE5 = new System.Windows.Forms.CheckBox();
		this.CHBE5 = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBIdE5 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBNombreE5 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBCodigoE5 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBElemento5 = new System.Windows.Forms.TextBox();
		this._BListarE5 = new System.Windows.Forms.Button();
		this._BListarE5.Click += new System.EventHandler(this.BListarE5_Click);
		this._BCancelarE5 = new System.Windows.Forms.Button();
		this._BCancelarE5.Click += new System.EventHandler(this.BCancelarE5_Click);
		this._BAceptarE5 = new System.Windows.Forms.Button();
		this._BAceptarE5.Click += new System.EventHandler(this.BAceptarE5_Click);
		this._BEliminarE5 = new System.Windows.Forms.Button();
		this._BEliminarE5.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE5_MouseDown);
		this._BEliminarE5.Click += new System.EventHandler(this.BEliminarE5_Click);
		this.PEle6 = new System.Windows.Forms.Panel();
		this.Label20 = new System.Windows.Forms.Label();
		this.TBPlural6 = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.RBLetra6 = new System.Windows.Forms.RadioButton();
		this.RBNombre6 = new System.Windows.Forms.RadioButton();
		this.Label15 = new System.Windows.Forms.Label();
		this.L6 = new System.Windows.Forms.Label();
		this.LTipo6 = new System.Windows.Forms.Label();
		this.CBTipo6 = new System.Windows.Forms.ComboBox();
		this._BModificarE6 = new System.Windows.Forms.Button();
		this._BModificarE6.Click += new System.EventHandler(this.BModificarE6_Click);
		this._BCambiarE6 = new System.Windows.Forms.Button();
		this._BCambiarE6.Click += new System.EventHandler(this.BCambiarE6_Click);
		this._DGVAgrupacion6 = new System.Windows.Forms.DataGridView();
		this._DGVAgrupacion6.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVAgrupacion_CellBeginEdit);
		this._DGVElemento6 = new System.Windows.Forms.DataGridView();
		this._DGVElemento6.CurrentCellChanged += new System.EventHandler(this.DGVElemento6_CurrentCellChanged);
		this._BCrearE6 = new System.Windows.Forms.Button();
		this._BCrearE6.Click += new System.EventHandler(this.BCrearE6_Click);
		this.GBElemento6 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE6 = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.CHBSE6 = new System.Windows.Forms.CheckBox();
		this.CHBE6 = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBIdE6 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBNombreE6 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigoE6 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBElemento6 = new System.Windows.Forms.TextBox();
		this._BEliminarE6 = new System.Windows.Forms.Button();
		this._BEliminarE6.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE6_MouseDown);
		this._BEliminarE6.Click += new System.EventHandler(this.BEliminarE6_Click);
		this._BlistarE6 = new System.Windows.Forms.Button();
		this._BlistarE6.Click += new System.EventHandler(this.BListarE6_Click);
		this._BCancelarE6 = new System.Windows.Forms.Button();
		this._BCancelarE6.Click += new System.EventHandler(this.BCancelarE6_Click);
		this._BAceptarE6 = new System.Windows.Forms.Button();
		this._BAceptarE6.Click += new System.EventHandler(this.BAceptarE6_Click);
		this.PEle7 = new System.Windows.Forms.Panel();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBPlural7 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.RBLetra7 = new System.Windows.Forms.RadioButton();
		this.RBNombre7 = new System.Windows.Forms.RadioButton();
		this.Label16 = new System.Windows.Forms.Label();
		this.L7 = new System.Windows.Forms.Label();
		this.CBTipo7 = new System.Windows.Forms.ComboBox();
		this._DGVAgrupacion7 = new System.Windows.Forms.DataGridView();
		this._DGVAgrupacion7.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVAgrupacion_CellBeginEdit);
		this.LTipo7 = new System.Windows.Forms.Label();
		this._BModificarE7 = new System.Windows.Forms.Button();
		this._BModificarE7.Click += new System.EventHandler(this.BModificarE7_Click);
		this._BCambiarE7 = new System.Windows.Forms.Button();
		this._BCambiarE7.Click += new System.EventHandler(this.BCambiarE7_Click);
		this._DGVElemento7 = new System.Windows.Forms.DataGridView();
		this._DGVElemento7.CurrentCellChanged += new System.EventHandler(this.DGVElemento7_CurrentCellChanged);
		this._BCrearE7 = new System.Windows.Forms.Button();
		this._BCrearE7.Click += new System.EventHandler(this.BCrearE7_Click);
		this.GBElemento7 = new System.Windows.Forms.GroupBox();
		this.TBAccesoE7 = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.CHBSE7 = new System.Windows.Forms.CheckBox();
		this.CHBE7 = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBIdE7 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBNombreE7 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.TBCodigoE7 = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.TBElemento7 = new System.Windows.Forms.TextBox();
		this._BEliminarE7 = new System.Windows.Forms.Button();
		this._BEliminarE7.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE7_MouseDown);
		this._BEliminarE7.Click += new System.EventHandler(this.BEliminarE7_Click);
		this._BlistarE7 = new System.Windows.Forms.Button();
		this._BlistarE7.Click += new System.EventHandler(this.BListarE7_Click);
		this._BAceptarE7 = new System.Windows.Forms.Button();
		this._BAceptarE7.Click += new System.EventHandler(this.BAceptarE7_Click);
		this._BCancelarE7 = new System.Windows.Forms.Button();
		this._BCancelarE7.Click += new System.EventHandler(this.BCancelarE7_Click);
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
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BWeb = new System.Windows.Forms.Button();
		this._BWeb.Click += new System.EventHandler(this.BWeb_Click);
		this.PEle5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento5).BeginInit();
		this.GBElemento5.SuspendLayout();
		this.PEle6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento6).BeginInit();
		this.GBElemento6.SuspendLayout();
		this.PEle7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento7).BeginInit();
		this.GBElemento7.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.PEle5.BackColor = System.Drawing.Color.Transparent;
		this.PEle5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle5.Controls.Add(this.Label18);
		this.PEle5.Controls.Add(this.TBPlural5);
		this.PEle5.Controls.Add(this.Label14);
		this.PEle5.Controls.Add(this.RBLetra5);
		this.PEle5.Controls.Add(this.RBNombre5);
		this.PEle5.Controls.Add(this.Label13);
		this.PEle5.Controls.Add(this.L5);
		this.PEle5.Controls.Add(this.CBTipo5);
		this.PEle5.Controls.Add(this._DGVAgrupacion5);
		this.PEle5.Controls.Add(this.LTipo5);
		this.PEle5.Controls.Add(this._BModificarE5);
		this.PEle5.Controls.Add(this._BCambiarE5);
		this.PEle5.Controls.Add(this._DGVElemento5);
		this.PEle5.Controls.Add(this._BCrearE5);
		this.PEle5.Controls.Add(this.GBElemento5);
		this.PEle5.Controls.Add(this.Label6);
		this.PEle5.Controls.Add(this.TBElemento5);
		this.PEle5.Controls.Add(this._BListarE5);
		this.PEle5.Controls.Add(this._BCancelarE5);
		this.PEle5.Controls.Add(this._BAceptarE5);
		this.PEle5.Controls.Add(this._BEliminarE5);
		System.Windows.Forms.Panel pEle = this.PEle5;
		System.Drawing.Point location = new System.Drawing.Point(15, 35);
		pEle.Location = location;
		this.PEle5.Name = "PEle5";
		System.Windows.Forms.Panel pEle2 = this.PEle5;
		System.Drawing.Size size = new System.Drawing.Size(309, 629);
		pEle2.Size = size;
		this.PEle5.TabIndex = 46;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label = this.Label18;
		location = new System.Drawing.Point(34, 35);
		label.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label2 = this.Label18;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.Label18.TabIndex = 152;
		this.Label18.Text = "Plural";
		this.TBPlural5.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural = this.TBPlural5;
		location = new System.Drawing.Point(74, 31);
		tBPlural.Location = location;
		this.TBPlural5.MaxLength = 50;
		this.TBPlural5.Name = "TBPlural5";
		this.TBPlural5.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural2 = this.TBPlural5;
		size = new System.Drawing.Size(151, 23);
		tBPlural2.Size = size;
		this.TBPlural5.TabIndex = 151;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label14;
		location = new System.Drawing.Point(6, 66);
		label3.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label4 = this.Label14;
		size = new System.Drawing.Size(67, 13);
		label4.Size = size;
		this.Label14.TabIndex = 150;
		this.Label14.Text = "Asociación";
		this.RBLetra5.AutoSize = true;
		this.RBLetra5.Enabled = false;
		System.Windows.Forms.RadioButton rBLetra = this.RBLetra5;
		location = new System.Drawing.Point(227, 88);
		rBLetra.Location = location;
		this.RBLetra5.Name = "RBLetra5";
		System.Windows.Forms.RadioButton rBLetra2 = this.RBLetra5;
		size = new System.Drawing.Size(68, 17);
		rBLetra2.Size = size;
		this.RBLetra5.TabIndex = 149;
		this.RBLetra5.Text = "1° letra";
		this.RBLetra5.UseVisualStyleBackColor = true;
		this.RBNombre5.AutoSize = true;
		this.RBNombre5.Checked = true;
		this.RBNombre5.Enabled = false;
		System.Windows.Forms.RadioButton rBNombre = this.RBNombre5;
		location = new System.Drawing.Point(74, 88);
		rBNombre.Location = location;
		this.RBNombre5.Name = "RBNombre5";
		System.Windows.Forms.RadioButton rBNombre2 = this.RBNombre5;
		size = new System.Drawing.Size(134, 17);
		rBNombre2.Size = size;
		this.RBNombre5.TabIndex = 148;
		this.RBNombre5.TabStop = true;
		this.RBNombre5.Text = "Completar Nombre";
		this.RBNombre5.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label13;
		location = new System.Drawing.Point(7, 90);
		label5.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label6 = this.Label13;
		size = new System.Drawing.Size(51, 13);
		label6.Size = size;
		this.Label13.TabIndex = 147;
		this.Label13.Text = "Ingreso";
		this.L5.AutoSize = true;
		this.L5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l = this.L5;
		location = new System.Drawing.Point(12, 355);
		l.Location = location;
		this.L5.Name = "L5";
		System.Windows.Forms.Label l2 = this.L5;
		size = new System.Drawing.Size(16, 13);
		l2.Size = size;
		this.L5.TabIndex = 146;
		this.L5.Text = "#";
		this.CBTipo5.BackColor = System.Drawing.SystemColors.Window;
		this.CBTipo5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo5.Enabled = false;
		this.CBTipo5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBTipo5.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTipo5.FormattingEnabled = true;
		this.CBTipo5.Items.AddRange(new object[2] { "Prestaciones", "Sucursales" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo5;
		location = new System.Drawing.Point(74, 62);
		cBTipo.Location = location;
		this.CBTipo5.Name = "CBTipo5";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo5;
		size = new System.Drawing.Size(113, 22);
		cBTipo2.Size = size;
		this.CBTipo5.TabIndex = 145;
		this._DGVAgrupacion5.AllowUserToAddRows = false;
		this._DGVAgrupacion5.AllowUserToDeleteRows = false;
		this._DGVAgrupacion5.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVAgrupacion5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVAgrupacion = this._DGVAgrupacion5;
		location = new System.Drawing.Point(91, 208);
		dGVAgrupacion.Location = location;
		this._DGVAgrupacion5.MultiSelect = false;
		this._DGVAgrupacion5.Name = "DGVAgrupacion5";
		this._DGVAgrupacion5.ReadOnly = true;
		this._DGVAgrupacion5.RowHeadersVisible = false;
		this._DGVAgrupacion5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVAgrupacion5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVAgrupacion2 = this._DGVAgrupacion5;
		size = new System.Drawing.Size(206, 154);
		dGVAgrupacion2.Size = size;
		this._DGVAgrupacion5.TabIndex = 144;
		this.LTipo5.AutoSize = true;
		System.Windows.Forms.Label lTipo = this.LTipo5;
		location = new System.Drawing.Point(14, 212);
		lTipo.Location = location;
		this.LTipo5.Name = "LTipo5";
		System.Windows.Forms.Label lTipo2 = this.LTipo5;
		size = new System.Drawing.Size(64, 13);
		lTipo2.Size = size;
		this.LTipo5.TabIndex = 69;
		this.LTipo5.Text = "Asociados";
		System.Windows.Forms.Button bModificarE = this._BModificarE5;
		location = new System.Drawing.Point(84, 598);
		bModificarE.Location = location;
		this._BModificarE5.Name = "BModificarE5";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE5;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE5.TabIndex = 61;
		this._BModificarE5.Text = "Modificar";
		this._BModificarE5.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE = this._BCambiarE5;
		location = new System.Drawing.Point(230, 6);
		bCambiarE.Location = location;
		this._BCambiarE5.Name = "BCambiarE5";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE5;
		size = new System.Drawing.Size(67, 24);
		bCambiarE2.Size = size;
		this._BCambiarE5.TabIndex = 60;
		this._BCambiarE5.Text = "Cambiar";
		this._BCambiarE5.UseVisualStyleBackColor = true;
		this._DGVElemento5.AllowUserToAddRows = false;
		this._DGVElemento5.AllowUserToDeleteRows = false;
		this._DGVElemento5.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this._DGVElemento5;
		location = new System.Drawing.Point(11, 371);
		dGVElemento.Location = location;
		this._DGVElemento5.Name = "DGVElemento5";
		this._DGVElemento5.RowHeadersWidth = 24;
		this._DGVElemento5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento2 = this._DGVElemento5;
		size = new System.Drawing.Size(285, 221);
		dGVElemento2.Size = size;
		this._DGVElemento5.TabIndex = 59;
		System.Windows.Forms.Button bCrearE = this._BCrearE5;
		location = new System.Drawing.Point(11, 598);
		bCrearE.Location = location;
		this._BCrearE5.Name = "BCrearE5";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE5;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE5.TabIndex = 58;
		this._BCrearE5.Text = "Crear";
		this._BCrearE5.UseVisualStyleBackColor = true;
		this.GBElemento5.Controls.Add(this.TBAccesoE5);
		this.GBElemento5.Controls.Add(this.Label27);
		this.GBElemento5.Controls.Add(this.CHBSE5);
		this.GBElemento5.Controls.Add(this.CHBE5);
		this.GBElemento5.Controls.Add(this.Label3);
		this.GBElemento5.Controls.Add(this.TBIdE5);
		this.GBElemento5.Controls.Add(this.Label2);
		this.GBElemento5.Controls.Add(this.TBNombreE5);
		this.GBElemento5.Controls.Add(this.Label1);
		this.GBElemento5.Controls.Add(this.TBCodigoE5);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento5;
		location = new System.Drawing.Point(9, 106);
		gBElemento.Location = location;
		this.GBElemento5.Name = "GBElemento5";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento5;
		size = new System.Drawing.Size(289, 93);
		gBElemento2.Size = size;
		this.GBElemento5.TabIndex = 55;
		this.GBElemento5.TabStop = false;
		this.TBAccesoE5.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE = this.TBAccesoE5;
		location = new System.Drawing.Point(214, 64);
		tBAccesoE.Location = location;
		this.TBAccesoE5.MaxLength = 10;
		this.TBAccesoE5.Name = "TBAccesoE5";
		this.TBAccesoE5.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE2 = this.TBAccesoE5;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE2.Size = size;
		this.TBAccesoE5.TabIndex = 67;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label27;
		location = new System.Drawing.Point(165, 68);
		label7.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label8 = this.Label27;
		size = new System.Drawing.Size(47, 13);
		label8.Size = size;
		this.Label27.TabIndex = 66;
		this.Label27.Text = "Acceso";
		this.CHBSE5.AutoSize = true;
		this.CHBSE5.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE = this.CHBSE5;
		location = new System.Drawing.Point(213, 18);
		cHBSE.Location = location;
		this.CHBSE5.Name = "CHBSE5";
		System.Windows.Forms.CheckBox cHBSE2 = this.CHBSE5;
		size = new System.Drawing.Size(68, 17);
		cHBSE2.Size = size;
		this.CHBSE5.TabIndex = 63;
		this.CHBSE5.Text = "Selecto";
		this.CHBSE5.UseVisualStyleBackColor = true;
		this.CHBE5.AutoSize = true;
		this.CHBE5.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE = this.CHBE5;
		location = new System.Drawing.Point(127, 18);
		cHBE.Location = location;
		this.CHBE5.Name = "CHBE5";
		System.Windows.Forms.CheckBox cHBE2 = this.CHBE5;
		size = new System.Drawing.Size(82, 17);
		cHBE2.Size = size;
		this.CHBE5.TabIndex = 61;
		this.CHBE5.Text = "Habilitado";
		this.CHBE5.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(3, 69);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label10.Size = size;
		this.Label3.TabIndex = 60;
		this.Label3.Text = "Id/Desc.";
		this.TBIdE5.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE = this.TBIdE5;
		location = new System.Drawing.Point(65, 64);
		tBIdE.Location = location;
		this.TBIdE5.MaxLength = 25;
		this.TBIdE5.Name = "TBIdE5";
		this.TBIdE5.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE2 = this.TBIdE5;
		size = new System.Drawing.Size(97, 23);
		tBIdE2.Size = size;
		this.TBIdE5.TabIndex = 59;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(3, 44);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label2.TabIndex = 58;
		this.Label2.Text = "Nombre";
		this.TBNombreE5.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE = this.TBNombreE5;
		location = new System.Drawing.Point(65, 39);
		tBNombreE.Location = location;
		this.TBNombreE5.MaxLength = 50;
		this.TBNombreE5.Name = "TBNombreE5";
		this.TBNombreE5.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE2 = this.TBNombreE5;
		size = new System.Drawing.Size(216, 23);
		tBNombreE2.Size = size;
		this.TBNombreE5.TabIndex = 57;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(3, 19);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label14.Size = size;
		this.Label1.TabIndex = 56;
		this.Label1.Text = "Código";
		this.TBCodigoE5.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE5;
		location = new System.Drawing.Point(65, 14);
		tBCodigoE.Location = location;
		this.TBCodigoE5.MaxLength = 5;
		this.TBCodigoE5.Name = "TBCodigoE5";
		this.TBCodigoE5.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE5;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE5.TabIndex = 55;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label6;
		location = new System.Drawing.Point(13, 10);
		label15.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label16 = this.Label6;
		size = new System.Drawing.Size(60, 13);
		label16.Size = size;
		this.Label6.TabIndex = 54;
		this.Label6.Text = "Elemento";
		this.TBElemento5.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento = this.TBElemento5;
		location = new System.Drawing.Point(74, 6);
		tBElemento.Location = location;
		this.TBElemento5.MaxLength = 50;
		this.TBElemento5.Name = "TBElemento5";
		this.TBElemento5.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento2 = this.TBElemento5;
		size = new System.Drawing.Size(151, 23);
		tBElemento2.Size = size;
		this.TBElemento5.TabIndex = 53;
		System.Windows.Forms.Button bListarE = this._BListarE5;
		location = new System.Drawing.Point(230, 598);
		bListarE.Location = location;
		this._BListarE5.Name = "BListarE5";
		System.Windows.Forms.Button bListarE2 = this._BListarE5;
		size = new System.Drawing.Size(67, 24);
		bListarE2.Size = size;
		this._BListarE5.TabIndex = 63;
		this._BListarE5.Text = "Fusionar";
		this._BListarE5.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE5;
		location = new System.Drawing.Point(230, 598);
		bCancelarE.Location = location;
		this._BCancelarE5.Name = "BCancelarE5";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE5;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE5.TabIndex = 57;
		this._BCancelarE5.Text = "Cancelar";
		this._BCancelarE5.UseVisualStyleBackColor = true;
		this._BCancelarE5.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE5;
		location = new System.Drawing.Point(157, 598);
		bAceptarE.Location = location;
		this._BAceptarE5.Name = "BAceptarE5";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE5;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE5.TabIndex = 56;
		this._BAceptarE5.Text = "Aceptar";
		this._BAceptarE5.UseVisualStyleBackColor = true;
		this._BAceptarE5.Visible = false;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE5;
		location = new System.Drawing.Point(157, 598);
		bEliminarE.Location = location;
		this._BEliminarE5.Name = "BEliminarE5";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE5;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE5.TabIndex = 62;
		this._BEliminarE5.Text = "Eliminar";
		this._BEliminarE5.UseVisualStyleBackColor = true;
		this.PEle6.BackColor = System.Drawing.Color.Transparent;
		this.PEle6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle6.Controls.Add(this.Label20);
		this.PEle6.Controls.Add(this.TBPlural6);
		this.PEle6.Controls.Add(this.Label17);
		this.PEle6.Controls.Add(this.RBLetra6);
		this.PEle6.Controls.Add(this.RBNombre6);
		this.PEle6.Controls.Add(this.Label15);
		this.PEle6.Controls.Add(this.L6);
		this.PEle6.Controls.Add(this.LTipo6);
		this.PEle6.Controls.Add(this.CBTipo6);
		this.PEle6.Controls.Add(this._BModificarE6);
		this.PEle6.Controls.Add(this._BCambiarE6);
		this.PEle6.Controls.Add(this._DGVAgrupacion6);
		this.PEle6.Controls.Add(this._DGVElemento6);
		this.PEle6.Controls.Add(this._BCrearE6);
		this.PEle6.Controls.Add(this.GBElemento6);
		this.PEle6.Controls.Add(this.Label8);
		this.PEle6.Controls.Add(this.TBElemento6);
		this.PEle6.Controls.Add(this._BEliminarE6);
		this.PEle6.Controls.Add(this._BlistarE6);
		this.PEle6.Controls.Add(this._BCancelarE6);
		this.PEle6.Controls.Add(this._BAceptarE6);
		System.Windows.Forms.Panel pEle3 = this.PEle6;
		location = new System.Drawing.Point(345, 43);
		pEle3.Location = location;
		this.PEle6.Name = "PEle6";
		System.Windows.Forms.Panel pEle4 = this.PEle6;
		size = new System.Drawing.Size(313, 629);
		pEle4.Size = size;
		this.PEle6.TabIndex = 47;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label20;
		location = new System.Drawing.Point(33, 35);
		label17.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label18 = this.Label20;
		size = new System.Drawing.Size(39, 13);
		label18.Size = size;
		this.Label20.TabIndex = 155;
		this.Label20.Text = "Plural";
		this.TBPlural6.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural3 = this.TBPlural6;
		location = new System.Drawing.Point(73, 31);
		tBPlural3.Location = location;
		this.TBPlural6.MaxLength = 50;
		this.TBPlural6.Name = "TBPlural6";
		this.TBPlural6.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural4 = this.TBPlural6;
		size = new System.Drawing.Size(151, 23);
		tBPlural4.Size = size;
		this.TBPlural6.TabIndex = 154;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label17;
		location = new System.Drawing.Point(6, 65);
		label19.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label20 = this.Label17;
		size = new System.Drawing.Size(67, 13);
		label20.Size = size;
		this.Label17.TabIndex = 153;
		this.Label17.Text = "Asociación";
		this.RBLetra6.AutoSize = true;
		this.RBLetra6.Enabled = false;
		System.Windows.Forms.RadioButton rBLetra3 = this.RBLetra6;
		location = new System.Drawing.Point(227, 87);
		rBLetra3.Location = location;
		this.RBLetra6.Name = "RBLetra6";
		System.Windows.Forms.RadioButton rBLetra4 = this.RBLetra6;
		size = new System.Drawing.Size(68, 17);
		rBLetra4.Size = size;
		this.RBLetra6.TabIndex = 152;
		this.RBLetra6.Text = "1° letra";
		this.RBLetra6.UseVisualStyleBackColor = true;
		this.RBNombre6.AutoSize = true;
		this.RBNombre6.Checked = true;
		this.RBNombre6.Enabled = false;
		System.Windows.Forms.RadioButton rBNombre3 = this.RBNombre6;
		location = new System.Drawing.Point(74, 87);
		rBNombre3.Location = location;
		this.RBNombre6.Name = "RBNombre6";
		System.Windows.Forms.RadioButton rBNombre4 = this.RBNombre6;
		size = new System.Drawing.Size(134, 17);
		rBNombre4.Size = size;
		this.RBNombre6.TabIndex = 151;
		this.RBNombre6.TabStop = true;
		this.RBNombre6.Text = "Completar Nombre";
		this.RBNombre6.UseVisualStyleBackColor = true;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label15;
		location = new System.Drawing.Point(7, 89);
		label21.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label22 = this.Label15;
		size = new System.Drawing.Size(51, 13);
		label22.Size = size;
		this.Label15.TabIndex = 150;
		this.Label15.Text = "Ingreso";
		this.L6.AutoSize = true;
		this.L6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l3 = this.L6;
		location = new System.Drawing.Point(12, 355);
		l3.Location = location;
		this.L6.Name = "L6";
		System.Windows.Forms.Label l4 = this.L6;
		size = new System.Drawing.Size(16, 13);
		l4.Size = size;
		this.L6.TabIndex = 144;
		this.L6.Text = "#";
		this.LTipo6.AutoSize = true;
		System.Windows.Forms.Label lTipo3 = this.LTipo6;
		location = new System.Drawing.Point(12, 212);
		lTipo3.Location = location;
		this.LTipo6.Name = "LTipo6";
		System.Windows.Forms.Label lTipo4 = this.LTipo6;
		size = new System.Drawing.Size(64, 13);
		lTipo4.Size = size;
		this.LTipo6.TabIndex = 70;
		this.LTipo6.Text = "Asociados";
		this.CBTipo6.BackColor = System.Drawing.SystemColors.Window;
		this.CBTipo6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo6.Enabled = false;
		this.CBTipo6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBTipo6.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTipo6.FormattingEnabled = true;
		this.CBTipo6.Items.AddRange(new object[2] { "Prestaciones", "Sucursales" });
		System.Windows.Forms.ComboBox cBTipo3 = this.CBTipo6;
		location = new System.Drawing.Point(74, 61);
		cBTipo3.Location = location;
		this.CBTipo6.Name = "CBTipo6";
		System.Windows.Forms.ComboBox cBTipo4 = this.CBTipo6;
		size = new System.Drawing.Size(113, 22);
		cBTipo4.Size = size;
		this.CBTipo6.TabIndex = 143;
		System.Windows.Forms.Button bModificarE3 = this._BModificarE6;
		location = new System.Drawing.Point(84, 598);
		bModificarE3.Location = location;
		this._BModificarE6.Name = "BModificarE6";
		System.Windows.Forms.Button bModificarE4 = this._BModificarE6;
		size = new System.Drawing.Size(67, 24);
		bModificarE4.Size = size;
		this._BModificarE6.TabIndex = 61;
		this._BModificarE6.Text = "Modificar";
		this._BModificarE6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE3 = this._BCambiarE6;
		location = new System.Drawing.Point(230, 6);
		bCambiarE3.Location = location;
		this._BCambiarE6.Name = "BCambiarE6";
		System.Windows.Forms.Button bCambiarE4 = this._BCambiarE6;
		size = new System.Drawing.Size(67, 24);
		bCambiarE4.Size = size;
		this._BCambiarE6.TabIndex = 60;
		this._BCambiarE6.Text = "Cambiar";
		this._BCambiarE6.UseVisualStyleBackColor = true;
		this._DGVAgrupacion6.AllowUserToAddRows = false;
		this._DGVAgrupacion6.AllowUserToDeleteRows = false;
		this._DGVAgrupacion6.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVAgrupacion6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVAgrupacion3 = this._DGVAgrupacion6;
		location = new System.Drawing.Point(90, 208);
		dGVAgrupacion3.Location = location;
		this._DGVAgrupacion6.MultiSelect = false;
		this._DGVAgrupacion6.Name = "DGVAgrupacion6";
		this._DGVAgrupacion6.ReadOnly = true;
		this._DGVAgrupacion6.RowHeadersVisible = false;
		this._DGVAgrupacion6.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVAgrupacion6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVAgrupacion4 = this._DGVAgrupacion6;
		size = new System.Drawing.Size(206, 155);
		dGVAgrupacion4.Size = size;
		this._DGVAgrupacion6.TabIndex = 68;
		this._DGVElemento6.AllowUserToAddRows = false;
		this._DGVElemento6.AllowUserToDeleteRows = false;
		this._DGVElemento6.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento3 = this._DGVElemento6;
		location = new System.Drawing.Point(11, 371);
		dGVElemento3.Location = location;
		this._DGVElemento6.Name = "DGVElemento6";
		this._DGVElemento6.RowHeadersWidth = 24;
		this._DGVElemento6.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento4 = this._DGVElemento6;
		size = new System.Drawing.Size(285, 221);
		dGVElemento4.Size = size;
		this._DGVElemento6.TabIndex = 59;
		System.Windows.Forms.Button bCrearE3 = this._BCrearE6;
		location = new System.Drawing.Point(11, 598);
		bCrearE3.Location = location;
		this._BCrearE6.Name = "BCrearE6";
		System.Windows.Forms.Button bCrearE4 = this._BCrearE6;
		size = new System.Drawing.Size(67, 24);
		bCrearE4.Size = size;
		this._BCrearE6.TabIndex = 58;
		this._BCrearE6.Text = "Crear";
		this._BCrearE6.UseVisualStyleBackColor = true;
		this.GBElemento6.Controls.Add(this.TBAccesoE6);
		this.GBElemento6.Controls.Add(this.Label26);
		this.GBElemento6.Controls.Add(this.CHBSE6);
		this.GBElemento6.Controls.Add(this.CHBE6);
		this.GBElemento6.Controls.Add(this.Label4);
		this.GBElemento6.Controls.Add(this.TBIdE6);
		this.GBElemento6.Controls.Add(this.Label5);
		this.GBElemento6.Controls.Add(this.TBNombreE6);
		this.GBElemento6.Controls.Add(this.Label7);
		this.GBElemento6.Controls.Add(this.TBCodigoE6);
		System.Windows.Forms.GroupBox gBElemento3 = this.GBElemento6;
		location = new System.Drawing.Point(9, 107);
		gBElemento3.Location = location;
		this.GBElemento6.Name = "GBElemento6";
		System.Windows.Forms.GroupBox gBElemento4 = this.GBElemento6;
		size = new System.Drawing.Size(293, 93);
		gBElemento4.Size = size;
		this.GBElemento6.TabIndex = 55;
		this.GBElemento6.TabStop = false;
		this.TBAccesoE6.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE3 = this.TBAccesoE6;
		location = new System.Drawing.Point(220, 63);
		tBAccesoE3.Location = location;
		this.TBAccesoE6.MaxLength = 10;
		this.TBAccesoE6.Name = "TBAccesoE6";
		this.TBAccesoE6.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE4 = this.TBAccesoE6;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE4.Size = size;
		this.TBAccesoE6.TabIndex = 67;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label26;
		location = new System.Drawing.Point(171, 67);
		label23.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label24 = this.Label26;
		size = new System.Drawing.Size(47, 13);
		label24.Size = size;
		this.Label26.TabIndex = 66;
		this.Label26.Text = "Acceso";
		this.CHBSE6.AutoSize = true;
		this.CHBSE6.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE3 = this.CHBSE6;
		location = new System.Drawing.Point(220, 16);
		cHBSE3.Location = location;
		this.CHBSE6.Name = "CHBSE6";
		System.Windows.Forms.CheckBox cHBSE4 = this.CHBSE6;
		size = new System.Drawing.Size(68, 17);
		cHBSE4.Size = size;
		this.CHBSE6.TabIndex = 63;
		this.CHBSE6.Text = "Selecto";
		this.CHBSE6.UseVisualStyleBackColor = true;
		this.CHBE6.AutoSize = true;
		this.CHBE6.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE3 = this.CHBE6;
		location = new System.Drawing.Point(125, 16);
		cHBE3.Location = location;
		this.CHBE6.Name = "CHBE6";
		System.Windows.Forms.CheckBox cHBE4 = this.CHBE6;
		size = new System.Drawing.Size(82, 17);
		cHBE4.Size = size;
		this.CHBE6.TabIndex = 62;
		this.CHBE6.Text = "Habilitado";
		this.CHBE6.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label4;
		location = new System.Drawing.Point(3, 67);
		label25.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label26 = this.Label4;
		size = new System.Drawing.Size(56, 13);
		label26.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Id/Desc.";
		this.TBIdE6.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE3 = this.TBIdE6;
		location = new System.Drawing.Point(65, 63);
		tBIdE3.Location = location;
		this.TBIdE6.MaxLength = 25;
		this.TBIdE6.Name = "TBIdE6";
		this.TBIdE6.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE4 = this.TBIdE6;
		size = new System.Drawing.Size(97, 23);
		tBIdE4.Size = size;
		this.TBIdE6.TabIndex = 59;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label5;
		location = new System.Drawing.Point(3, 42);
		label27.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label28 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label28.Size = size;
		this.Label5.TabIndex = 58;
		this.Label5.Text = "Nombre";
		this.TBNombreE6.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE3 = this.TBNombreE6;
		location = new System.Drawing.Point(65, 38);
		tBNombreE3.Location = location;
		this.TBNombreE6.MaxLength = 50;
		this.TBNombreE6.Name = "TBNombreE6";
		this.TBNombreE6.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE4 = this.TBNombreE6;
		size = new System.Drawing.Size(222, 23);
		tBNombreE4.Size = size;
		this.TBNombreE6.TabIndex = 57;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label7;
		location = new System.Drawing.Point(3, 17);
		label29.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label30 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label30.Size = size;
		this.Label7.TabIndex = 56;
		this.Label7.Text = "Código";
		this.TBCodigoE6.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE3 = this.TBCodigoE6;
		location = new System.Drawing.Point(65, 13);
		tBCodigoE3.Location = location;
		this.TBCodigoE6.MaxLength = 5;
		this.TBCodigoE6.Name = "TBCodigoE6";
		this.TBCodigoE6.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE4 = this.TBCodigoE6;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE4.Size = size;
		this.TBCodigoE6.TabIndex = 55;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label8;
		location = new System.Drawing.Point(13, 10);
		label31.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label32 = this.Label8;
		size = new System.Drawing.Size(60, 13);
		label32.Size = size;
		this.Label8.TabIndex = 54;
		this.Label8.Text = "Elemento";
		this.TBElemento6.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento3 = this.TBElemento6;
		location = new System.Drawing.Point(74, 6);
		tBElemento3.Location = location;
		this.TBElemento6.MaxLength = 50;
		this.TBElemento6.Name = "TBElemento6";
		this.TBElemento6.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento4 = this.TBElemento6;
		size = new System.Drawing.Size(151, 23);
		tBElemento4.Size = size;
		this.TBElemento6.TabIndex = 53;
		System.Windows.Forms.Button bEliminarE3 = this._BEliminarE6;
		location = new System.Drawing.Point(157, 598);
		bEliminarE3.Location = location;
		this._BEliminarE6.Name = "BEliminarE6";
		System.Windows.Forms.Button bEliminarE4 = this._BEliminarE6;
		size = new System.Drawing.Size(67, 24);
		bEliminarE4.Size = size;
		this._BEliminarE6.TabIndex = 62;
		this._BEliminarE6.Text = "Eliminar";
		this._BEliminarE6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button blistarE = this._BlistarE6;
		location = new System.Drawing.Point(230, 598);
		blistarE.Location = location;
		this._BlistarE6.Name = "BlistarE6";
		System.Windows.Forms.Button blistarE2 = this._BlistarE6;
		size = new System.Drawing.Size(67, 24);
		blistarE2.Size = size;
		this._BlistarE6.TabIndex = 63;
		this._BlistarE6.Text = "Fusionar";
		this._BlistarE6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE3 = this._BCancelarE6;
		location = new System.Drawing.Point(230, 598);
		bCancelarE3.Location = location;
		this._BCancelarE6.Name = "BCancelarE6";
		System.Windows.Forms.Button bCancelarE4 = this._BCancelarE6;
		size = new System.Drawing.Size(67, 24);
		bCancelarE4.Size = size;
		this._BCancelarE6.TabIndex = 57;
		this._BCancelarE6.Text = "Cancelar";
		this._BCancelarE6.UseVisualStyleBackColor = true;
		this._BCancelarE6.Visible = false;
		System.Windows.Forms.Button bAceptarE3 = this._BAceptarE6;
		location = new System.Drawing.Point(157, 598);
		bAceptarE3.Location = location;
		this._BAceptarE6.Name = "BAceptarE6";
		System.Windows.Forms.Button bAceptarE4 = this._BAceptarE6;
		size = new System.Drawing.Size(67, 24);
		bAceptarE4.Size = size;
		this._BAceptarE6.TabIndex = 56;
		this._BAceptarE6.Text = "Aceptar";
		this._BAceptarE6.UseVisualStyleBackColor = true;
		this._BAceptarE6.Visible = false;
		this.PEle7.BackColor = System.Drawing.Color.Transparent;
		this.PEle7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle7.Controls.Add(this._BWeb);
		this.PEle7.Controls.Add(this.Label22);
		this.PEle7.Controls.Add(this.TBPlural7);
		this.PEle7.Controls.Add(this.Label19);
		this.PEle7.Controls.Add(this.RBLetra7);
		this.PEle7.Controls.Add(this.RBNombre7);
		this.PEle7.Controls.Add(this.Label16);
		this.PEle7.Controls.Add(this.L7);
		this.PEle7.Controls.Add(this.CBTipo7);
		this.PEle7.Controls.Add(this._DGVAgrupacion7);
		this.PEle7.Controls.Add(this.LTipo7);
		this.PEle7.Controls.Add(this._BModificarE7);
		this.PEle7.Controls.Add(this._BCambiarE7);
		this.PEle7.Controls.Add(this._DGVElemento7);
		this.PEle7.Controls.Add(this._BCrearE7);
		this.PEle7.Controls.Add(this.GBElemento7);
		this.PEle7.Controls.Add(this.Label12);
		this.PEle7.Controls.Add(this.TBElemento7);
		this.PEle7.Controls.Add(this._BEliminarE7);
		this.PEle7.Controls.Add(this._BlistarE7);
		this.PEle7.Controls.Add(this._BAceptarE7);
		this.PEle7.Controls.Add(this._BCancelarE7);
		System.Windows.Forms.Panel pEle5 = this.PEle7;
		location = new System.Drawing.Point(680, 35);
		pEle5.Location = location;
		this.PEle7.Name = "PEle7";
		System.Windows.Forms.Panel pEle6 = this.PEle7;
		size = new System.Drawing.Size(309, 629);
		pEle6.Size = size;
		this.PEle7.TabIndex = 48;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label22;
		location = new System.Drawing.Point(34, 35);
		label33.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label34 = this.Label22;
		size = new System.Drawing.Size(39, 13);
		label34.Size = size;
		this.Label22.TabIndex = 158;
		this.Label22.Text = "Plural";
		this.TBPlural7.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural5 = this.TBPlural7;
		location = new System.Drawing.Point(74, 31);
		tBPlural5.Location = location;
		this.TBPlural7.MaxLength = 50;
		this.TBPlural7.Name = "TBPlural7";
		this.TBPlural7.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural6 = this.TBPlural7;
		size = new System.Drawing.Size(151, 23);
		tBPlural6.Size = size;
		this.TBPlural7.TabIndex = 157;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label19;
		location = new System.Drawing.Point(6, 65);
		label35.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label36 = this.Label19;
		size = new System.Drawing.Size(67, 13);
		label36.Size = size;
		this.Label19.TabIndex = 154;
		this.Label19.Text = "Asociación";
		this.RBLetra7.AutoSize = true;
		this.RBLetra7.Enabled = false;
		System.Windows.Forms.RadioButton rBLetra5 = this.RBLetra7;
		location = new System.Drawing.Point(227, 87);
		rBLetra5.Location = location;
		this.RBLetra7.Name = "RBLetra7";
		System.Windows.Forms.RadioButton rBLetra6 = this.RBLetra7;
		size = new System.Drawing.Size(68, 17);
		rBLetra6.Size = size;
		this.RBLetra7.TabIndex = 152;
		this.RBLetra7.Text = "1° letra";
		this.RBLetra7.UseVisualStyleBackColor = true;
		this.RBNombre7.AutoSize = true;
		this.RBNombre7.Checked = true;
		this.RBNombre7.Enabled = false;
		System.Windows.Forms.RadioButton rBNombre5 = this.RBNombre7;
		location = new System.Drawing.Point(74, 87);
		rBNombre5.Location = location;
		this.RBNombre7.Name = "RBNombre7";
		System.Windows.Forms.RadioButton rBNombre6 = this.RBNombre7;
		size = new System.Drawing.Size(134, 17);
		rBNombre6.Size = size;
		this.RBNombre7.TabIndex = 151;
		this.RBNombre7.TabStop = true;
		this.RBNombre7.Text = "Completar Nombre";
		this.RBNombre7.UseVisualStyleBackColor = true;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label16;
		location = new System.Drawing.Point(7, 89);
		label37.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label38 = this.Label16;
		size = new System.Drawing.Size(51, 13);
		label38.Size = size;
		this.Label16.TabIndex = 150;
		this.Label16.Text = "Ingreso";
		this.L7.AutoSize = true;
		this.L7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l5 = this.L7;
		location = new System.Drawing.Point(14, 355);
		l5.Location = location;
		this.L7.Name = "L7";
		System.Windows.Forms.Label l6 = this.L7;
		size = new System.Drawing.Size(16, 13);
		l6.Size = size;
		this.L7.TabIndex = 146;
		this.L7.Text = "#";
		this.CBTipo7.BackColor = System.Drawing.SystemColors.Window;
		this.CBTipo7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo7.Enabled = false;
		this.CBTipo7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBTipo7.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTipo7.FormattingEnabled = true;
		this.CBTipo7.Items.AddRange(new object[2] { "Prestaciones", "Sucursales" });
		System.Windows.Forms.ComboBox cBTipo5 = this.CBTipo7;
		location = new System.Drawing.Point(74, 61);
		cBTipo5.Location = location;
		this.CBTipo7.Name = "CBTipo7";
		System.Windows.Forms.ComboBox cBTipo6 = this.CBTipo7;
		size = new System.Drawing.Size(113, 22);
		cBTipo6.Size = size;
		this.CBTipo7.TabIndex = 145;
		this._DGVAgrupacion7.AllowUserToAddRows = false;
		this._DGVAgrupacion7.AllowUserToDeleteRows = false;
		this._DGVAgrupacion7.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVAgrupacion7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVAgrupacion5 = this._DGVAgrupacion7;
		location = new System.Drawing.Point(91, 208);
		dGVAgrupacion5.Location = location;
		this._DGVAgrupacion7.MultiSelect = false;
		this._DGVAgrupacion7.Name = "DGVAgrupacion7";
		this._DGVAgrupacion7.ReadOnly = true;
		this._DGVAgrupacion7.RowHeadersVisible = false;
		this._DGVAgrupacion7.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVAgrupacion7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVAgrupacion6 = this._DGVAgrupacion7;
		size = new System.Drawing.Size(206, 155);
		dGVAgrupacion6.Size = size;
		this._DGVAgrupacion7.TabIndex = 144;
		this.LTipo7.AutoSize = true;
		System.Windows.Forms.Label lTipo5 = this.LTipo7;
		location = new System.Drawing.Point(8, 212);
		lTipo5.Location = location;
		this.LTipo7.Name = "LTipo7";
		System.Windows.Forms.Label lTipo6 = this.LTipo7;
		size = new System.Drawing.Size(64, 13);
		lTipo6.Size = size;
		this.LTipo7.TabIndex = 71;
		this.LTipo7.Text = "Asociados";
		System.Windows.Forms.Button bModificarE5 = this._BModificarE7;
		location = new System.Drawing.Point(84, 598);
		bModificarE5.Location = location;
		this._BModificarE7.Name = "BModificarE7";
		System.Windows.Forms.Button bModificarE6 = this._BModificarE7;
		size = new System.Drawing.Size(67, 24);
		bModificarE6.Size = size;
		this._BModificarE7.TabIndex = 61;
		this._BModificarE7.Text = "Modificar";
		this._BModificarE7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE5 = this._BCambiarE7;
		location = new System.Drawing.Point(230, 6);
		bCambiarE5.Location = location;
		this._BCambiarE7.Name = "BCambiarE7";
		System.Windows.Forms.Button bCambiarE6 = this._BCambiarE7;
		size = new System.Drawing.Size(67, 24);
		bCambiarE6.Size = size;
		this._BCambiarE7.TabIndex = 60;
		this._BCambiarE7.Text = "Cambiar";
		this._BCambiarE7.UseVisualStyleBackColor = true;
		this._DGVElemento7.AllowUserToAddRows = false;
		this._DGVElemento7.AllowUserToDeleteRows = false;
		this._DGVElemento7.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento5 = this._DGVElemento7;
		location = new System.Drawing.Point(11, 371);
		dGVElemento5.Location = location;
		this._DGVElemento7.Name = "DGVElemento7";
		this._DGVElemento7.RowHeadersWidth = 24;
		this._DGVElemento7.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento6 = this._DGVElemento7;
		size = new System.Drawing.Size(285, 221);
		dGVElemento6.Size = size;
		this._DGVElemento7.TabIndex = 59;
		System.Windows.Forms.Button bCrearE5 = this._BCrearE7;
		location = new System.Drawing.Point(11, 598);
		bCrearE5.Location = location;
		this._BCrearE7.Name = "BCrearE7";
		System.Windows.Forms.Button bCrearE6 = this._BCrearE7;
		size = new System.Drawing.Size(67, 24);
		bCrearE6.Size = size;
		this._BCrearE7.TabIndex = 58;
		this._BCrearE7.Text = "Crear";
		this._BCrearE7.UseVisualStyleBackColor = true;
		this.GBElemento7.Controls.Add(this.TBAccesoE7);
		this.GBElemento7.Controls.Add(this.Label25);
		this.GBElemento7.Controls.Add(this.CHBSE7);
		this.GBElemento7.Controls.Add(this.CHBE7);
		this.GBElemento7.Controls.Add(this.Label9);
		this.GBElemento7.Controls.Add(this.TBIdE7);
		this.GBElemento7.Controls.Add(this.Label10);
		this.GBElemento7.Controls.Add(this.TBNombreE7);
		this.GBElemento7.Controls.Add(this.Label11);
		this.GBElemento7.Controls.Add(this.TBCodigoE7);
		System.Windows.Forms.GroupBox gBElemento5 = this.GBElemento7;
		location = new System.Drawing.Point(9, 107);
		gBElemento5.Location = location;
		this.GBElemento7.Name = "GBElemento7";
		System.Windows.Forms.GroupBox gBElemento6 = this.GBElemento7;
		size = new System.Drawing.Size(289, 93);
		gBElemento6.Size = size;
		this.GBElemento7.TabIndex = 55;
		this.GBElemento7.TabStop = false;
		this.TBAccesoE7.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccesoE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccesoE7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccesoE5 = this.TBAccesoE7;
		location = new System.Drawing.Point(214, 64);
		tBAccesoE5.Location = location;
		this.TBAccesoE7.MaxLength = 10;
		this.TBAccesoE7.Name = "TBAccesoE7";
		this.TBAccesoE7.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccesoE6 = this.TBAccesoE7;
		size = new System.Drawing.Size(67, 23);
		tBAccesoE6.Size = size;
		this.TBAccesoE7.TabIndex = 65;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label25;
		location = new System.Drawing.Point(165, 68);
		label39.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label40 = this.Label25;
		size = new System.Drawing.Size(47, 13);
		label40.Size = size;
		this.Label25.TabIndex = 64;
		this.Label25.Text = "Acceso";
		this.CHBSE7.AutoSize = true;
		this.CHBSE7.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE5 = this.CHBSE7;
		location = new System.Drawing.Point(214, 17);
		cHBSE5.Location = location;
		this.CHBSE7.Name = "CHBSE7";
		System.Windows.Forms.CheckBox cHBSE6 = this.CHBSE7;
		size = new System.Drawing.Size(68, 17);
		cHBSE6.Size = size;
		this.CHBSE7.TabIndex = 63;
		this.CHBSE7.Text = "Selecto";
		this.CHBSE7.UseVisualStyleBackColor = true;
		this.CHBE7.AutoSize = true;
		this.CHBE7.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE5 = this.CHBE7;
		location = new System.Drawing.Point(127, 17);
		cHBE5.Location = location;
		this.CHBE7.Name = "CHBE7";
		System.Windows.Forms.CheckBox cHBE6 = this.CHBE7;
		size = new System.Drawing.Size(82, 17);
		cHBE6.Size = size;
		this.CHBE7.TabIndex = 62;
		this.CHBE7.Text = "Habilitado";
		this.CHBE7.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label9;
		location = new System.Drawing.Point(3, 69);
		label41.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label42 = this.Label9;
		size = new System.Drawing.Size(56, 13);
		label42.Size = size;
		this.Label9.TabIndex = 60;
		this.Label9.Text = "Id/Desc.";
		this.TBIdE7.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE5 = this.TBIdE7;
		location = new System.Drawing.Point(65, 64);
		tBIdE5.Location = location;
		this.TBIdE7.MaxLength = 25;
		this.TBIdE7.Name = "TBIdE7";
		this.TBIdE7.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE6 = this.TBIdE7;
		size = new System.Drawing.Size(97, 23);
		tBIdE6.Size = size;
		this.TBIdE7.TabIndex = 59;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label10;
		location = new System.Drawing.Point(3, 44);
		label43.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label44 = this.Label10;
		size = new System.Drawing.Size(52, 13);
		label44.Size = size;
		this.Label10.TabIndex = 58;
		this.Label10.Text = "Nombre";
		this.TBNombreE7.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE5 = this.TBNombreE7;
		location = new System.Drawing.Point(65, 39);
		tBNombreE5.Location = location;
		this.TBNombreE7.MaxLength = 50;
		this.TBNombreE7.Name = "TBNombreE7";
		this.TBNombreE7.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE6 = this.TBNombreE7;
		size = new System.Drawing.Size(216, 23);
		tBNombreE6.Size = size;
		this.TBNombreE7.TabIndex = 57;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label11;
		location = new System.Drawing.Point(3, 19);
		label45.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label46 = this.Label11;
		size = new System.Drawing.Size(47, 13);
		label46.Size = size;
		this.Label11.TabIndex = 56;
		this.Label11.Text = "Código";
		this.TBCodigoE7.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE5 = this.TBCodigoE7;
		location = new System.Drawing.Point(65, 14);
		tBCodigoE5.Location = location;
		this.TBCodigoE7.MaxLength = 5;
		this.TBCodigoE7.Name = "TBCodigoE7";
		this.TBCodigoE7.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE6 = this.TBCodigoE7;
		size = new System.Drawing.Size(56, 23);
		tBCodigoE6.Size = size;
		this.TBCodigoE7.TabIndex = 55;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label12;
		location = new System.Drawing.Point(13, 10);
		label47.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label48 = this.Label12;
		size = new System.Drawing.Size(60, 13);
		label48.Size = size;
		this.Label12.TabIndex = 54;
		this.Label12.Text = "Elemento";
		this.TBElemento7.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento5 = this.TBElemento7;
		location = new System.Drawing.Point(74, 6);
		tBElemento5.Location = location;
		this.TBElemento7.MaxLength = 50;
		this.TBElemento7.Name = "TBElemento7";
		this.TBElemento7.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento6 = this.TBElemento7;
		size = new System.Drawing.Size(151, 23);
		tBElemento6.Size = size;
		this.TBElemento7.TabIndex = 53;
		System.Windows.Forms.Button bEliminarE5 = this._BEliminarE7;
		location = new System.Drawing.Point(157, 598);
		bEliminarE5.Location = location;
		this._BEliminarE7.Name = "BEliminarE7";
		System.Windows.Forms.Button bEliminarE6 = this._BEliminarE7;
		size = new System.Drawing.Size(67, 24);
		bEliminarE6.Size = size;
		this._BEliminarE7.TabIndex = 62;
		this._BEliminarE7.Text = "Eliminar";
		this._BEliminarE7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button blistarE3 = this._BlistarE7;
		location = new System.Drawing.Point(230, 598);
		blistarE3.Location = location;
		this._BlistarE7.Name = "BlistarE7";
		System.Windows.Forms.Button blistarE4 = this._BlistarE7;
		size = new System.Drawing.Size(67, 24);
		blistarE4.Size = size;
		this._BlistarE7.TabIndex = 63;
		this._BlistarE7.Text = "Fusionar";
		this._BlistarE7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarE5 = this._BAceptarE7;
		location = new System.Drawing.Point(157, 598);
		bAceptarE5.Location = location;
		this._BAceptarE7.Name = "BAceptarE7";
		System.Windows.Forms.Button bAceptarE6 = this._BAceptarE7;
		size = new System.Drawing.Size(67, 24);
		bAceptarE6.Size = size;
		this._BAceptarE7.TabIndex = 56;
		this._BAceptarE7.Text = "Aceptar";
		this._BAceptarE7.UseVisualStyleBackColor = true;
		this._BAceptarE7.Visible = false;
		System.Windows.Forms.Button bCancelarE5 = this._BCancelarE7;
		location = new System.Drawing.Point(230, 598);
		bCancelarE5.Location = location;
		this._BCancelarE7.Name = "BCancelarE7";
		System.Windows.Forms.Button bCancelarE6 = this._BCancelarE7;
		size = new System.Drawing.Size(67, 24);
		bCancelarE6.Size = size;
		this._BCancelarE7.TabIndex = 57;
		this._BCancelarE7.Text = "Cancelar";
		this._BCancelarE7.UseVisualStyleBackColor = true;
		this._BCancelarE7.Visible = false;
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
		this.MSPrincipal.TabIndex = 53;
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
		this._TSMIAdicionales.Enabled = false;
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
		System.Windows.Forms.Button bWeb = this._BWeb;
		location = new System.Drawing.Point(254, 60);
		bWeb.Location = location;
		this._BWeb.Name = "BWeb";
		System.Windows.Forms.Button bWeb2 = this._BWeb;
		size = new System.Drawing.Size(43, 24);
		bWeb2.Size = size;
		this._BWeb.TabIndex = 159;
		this._BWeb.Text = "Web";
		this._BWeb.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.PEle7);
		this.Controls.Add(this.PEle6);
		this.Controls.Add(this.PEle5);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu62_DefinicionesAdicionales";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definiciones Adicionales]";
		this.PEle5.ResumeLayout(false);
		this.PEle5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion5).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento5).EndInit();
		this.GBElemento5.ResumeLayout(false);
		this.GBElemento5.PerformLayout();
		this.PEle6.ResumeLayout(false);
		this.PEle6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion6).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento6).EndInit();
		this.GBElemento6.ResumeLayout(false);
		this.GBElemento6.PerformLayout();
		this.PEle7.ResumeLayout(false);
		this.PEle7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion7).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento7).EndInit();
		this.GBElemento7.ResumeLayout(false);
		this.GBElemento7.PerformLayout();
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
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Elementos Adicionales]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Elementos Adicionales]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		LeerNombres();
		LeerAsociados(LTipo5.Text, 5);
		LeerAsociados(LTipo6.Text, 6);
		LeerAsociados(LTipo7.Text, 7);
		LeerElemento5();
		LeerElemento6();
		LeerElemento7();
		if (Operators.CompareString(Strings.Mid(perfil, 40, 1), "1", TextCompare: false) == 0)
		{
			PEle5.Enabled = true;
		}
		else
		{
			PEle5.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 41, 1), "1", TextCompare: false) == 0)
		{
			PEle6.Enabled = true;
		}
		else
		{
			PEle6.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 42, 1), "1", TextCompare: false) == 0)
		{
			PEle7.Enabled = true;
		}
		else
		{
			PEle7.Enabled = false;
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
			TSMIAdicionales.Enabled = false;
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
		LeerNombres();
		proceso5 = true;
		LeerElemento5();
		HabilitarBotones5();
		DesHabilitarTextos5();
		proceso5 = false;
		proceso6 = true;
		LeerElemento6();
		HabilitarBotones6();
		DesHabilitarTextos6();
		proceso6 = false;
		proceso7 = true;
		LeerElemento7();
		HabilitarBotones7();
		DesHabilitarTextos7();
		proceso7 = false;
	}

	public void FijarColumnas()
	{
		DataGridView dGVElemento = DGVElemento5;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("I/D", "I/D");
		dGVElemento.Columns.Add("hab", "hab");
		dGVElemento.Columns.Add("sel", "sel");
		dGVElemento.Columns.Add("grupo", "grupo");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "+";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVElemento.Columns.Add(dataGridViewCheckBoxColumn);
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[0].ReadOnly = true;
		dGVElemento.Columns[1].Width = 120;
		dGVElemento.Columns[1].ReadOnly = true;
		dGVElemento.Columns[2].Width = 50;
		dGVElemento.Columns[2].ReadOnly = true;
		dGVElemento.Columns[3].Visible = false;
		dGVElemento.Columns[4].Visible = false;
		dGVElemento.Columns[5].Visible = false;
		dGVElemento.Columns[6].Width = 25;
		dGVElemento = null;
		DataGridView dGVElemento2 = DGVElemento6;
		dGVElemento2.Columns.Clear();
		dGVElemento2.Columns.Add("Codigo", "Codigo");
		dGVElemento2.Columns.Add("Nombre", "Nombre");
		dGVElemento2.Columns.Add("I/D", "I/D");
		dGVElemento2.Columns.Add("hab", "hab");
		dGVElemento2.Columns.Add("sel", "sel");
		dGVElemento2.Columns.Add("grupo", "grupo");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "+";
		dataGridViewCheckBoxColumn2.HeaderText = "+";
		dGVElemento2.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVElemento2.Columns[0].Width = 50;
		dGVElemento2.Columns[0].ReadOnly = true;
		dGVElemento2.Columns[1].Width = 120;
		dGVElemento2.Columns[1].ReadOnly = true;
		dGVElemento2.Columns[2].Width = 50;
		dGVElemento2.Columns[2].ReadOnly = true;
		dGVElemento2.Columns[3].Visible = false;
		dGVElemento2.Columns[4].Visible = false;
		dGVElemento2.Columns[5].Visible = false;
		dGVElemento2.Columns[6].Width = 25;
		dGVElemento2 = null;
		DataGridView dGVElemento3 = DGVElemento7;
		dGVElemento3.Columns.Clear();
		dGVElemento3.Columns.Add("Codigo", "Codigo");
		dGVElemento3.Columns.Add("Nombre", "Nombre");
		dGVElemento3.Columns.Add("I/D", "I/D");
		dGVElemento3.Columns.Add("hab", "hab");
		dGVElemento3.Columns.Add("sel", "sel");
		dGVElemento3.Columns.Add("grupo", "grupo");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn3.Name = "+";
		dataGridViewCheckBoxColumn3.HeaderText = "+";
		dGVElemento3.Columns.Add(dataGridViewCheckBoxColumn3);
		dGVElemento3.Columns[0].Width = 50;
		dGVElemento3.Columns[0].ReadOnly = true;
		dGVElemento3.Columns[1].Width = 120;
		dGVElemento3.Columns[1].ReadOnly = true;
		dGVElemento3.Columns[2].Width = 50;
		dGVElemento3.Columns[2].ReadOnly = true;
		dGVElemento3.Columns[3].Visible = false;
		dGVElemento3.Columns[4].Visible = false;
		dGVElemento3.Columns[5].Visible = false;
		dGVElemento3.Columns[6].Width = 25;
		dGVElemento3 = null;
		DataGridView dGVAgrupacion = DGVAgrupacion5;
		dGVAgrupacion.Columns.Clear();
		dGVAgrupacion.Columns.Add("codigo", "codigo");
		dGVAgrupacion.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn4.Name = "Marcar";
		dataGridViewCheckBoxColumn4.HeaderText = "+";
		dGVAgrupacion.Columns.Add(dataGridViewCheckBoxColumn4);
		dGVAgrupacion.Columns[2].Width = 20;
		dGVAgrupacion.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVAgrupacion.Columns[0].Visible = false;
		dGVAgrupacion.Columns[1].Width = 165;
		dGVAgrupacion.Columns.Add("", "");
		dGVAgrupacion.Columns[3].Width = 15;
		dGVAgrupacion = null;
		DataGridView dGVAgrupacion2 = DGVAgrupacion6;
		dGVAgrupacion2.Columns.Clear();
		dGVAgrupacion2.Columns.Add("codigo", "codigo");
		dGVAgrupacion2.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn5 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn5.Name = "Marcar";
		dataGridViewCheckBoxColumn5.HeaderText = "+";
		dGVAgrupacion2.Columns.Add(dataGridViewCheckBoxColumn5);
		dGVAgrupacion2.Columns[2].Width = 20;
		dGVAgrupacion2.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVAgrupacion2.Columns[0].Visible = false;
		dGVAgrupacion2.Columns[1].Width = 165;
		dGVAgrupacion2.Columns.Add("", "");
		dGVAgrupacion2.Columns[3].Width = 15;
		dGVAgrupacion2 = null;
		DataGridView dGVAgrupacion3 = DGVAgrupacion7;
		dGVAgrupacion3.Columns.Clear();
		dGVAgrupacion3.Columns.Add("codigo", "codigo");
		dGVAgrupacion3.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn6 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn6.Name = "Marcar";
		dataGridViewCheckBoxColumn6.HeaderText = "+";
		dGVAgrupacion3.Columns.Add(dataGridViewCheckBoxColumn6);
		dGVAgrupacion3.Columns[2].Width = 20;
		dGVAgrupacion3.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVAgrupacion3.Columns[0].Visible = false;
		dGVAgrupacion3.Columns[1].Width = 165;
		dGVAgrupacion3.Columns.Add("", "");
		dGVAgrupacion3.Columns[3].Width = 15;
		dGVAgrupacion3 = null;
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

	private void LeerNombres()
	{
		CBTipo5.Items.Clear();
		CBTipo6.Items.Clear();
		CBTipo7.Items.Clear();
		CBTipo5.Items.Add("Prestación");
		CBTipo6.Items.Add("Prestación");
		CBTipo7.Items.Add("Prestación");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero>=1 AND numero<= 7 ORDER BY numero", oleDbConnection);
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
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 1)
				{
					CBTipo5.Items.Add(oleDbDataReader["nombre"].ToString());
					CBTipo6.Items.Add(oleDbDataReader["nombre"].ToString());
					CBTipo7.Items.Add(oleDbDataReader["nombre"].ToString());
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 5)
				{
					TBElemento5.Text = oleDbDataReader["nombre"].ToString();
					TBPlural5.Text = oleDbDataReader["plural"].ToString();
					CBTipo5.Text = oleDbDataReader["asociados"].ToString();
					LTipo5.Text = CBTipo5.Text;
					if (Conversions.ToInteger(oleDbDataReader["ingreso"]) == 1)
					{
						RBNombre5.Checked = true;
					}
					else
					{
						RBLetra5.Checked = true;
					}
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 6)
				{
					TBElemento6.Text = oleDbDataReader["nombre"].ToString();
					TBPlural6.Text = oleDbDataReader["plural"].ToString();
					CBTipo6.Text = oleDbDataReader["asociados"].ToString();
					LTipo6.Text = CBTipo6.Text;
					if (Conversions.ToInteger(oleDbDataReader["ingreso"]) == 1)
					{
						RBNombre6.Checked = true;
					}
					else
					{
						RBLetra6.Checked = true;
					}
				}
				if (Conversions.ToInteger(oleDbDataReader["numero"]) == 7)
				{
					TBElemento7.Text = oleDbDataReader["nombre"].ToString();
					TBPlural7.Text = oleDbDataReader["plural"].ToString();
					CBTipo7.Text = oleDbDataReader["asociados"].ToString();
					LTipo7.Text = CBTipo7.Text;
					if (Conversions.ToInteger(oleDbDataReader["ingreso"]) == 1)
					{
						RBNombre7.Checked = true;
					}
					else
					{
						RBLetra7.Checked = true;
					}
				}
			}
		}
	}

	public void LeerAsociados(string a, int g)
	{
		if (g == 5)
		{
			DGVAgrupacion5.Rows.Clear();
		}
		if (g == 6)
		{
			DGVAgrupacion6.Rows.Clear();
		}
		if (g == 7)
		{
			DGVAgrupacion7.Rows.Clear();
		}
		switch (a)
		{
		case "":
			return;
		case "Prestación":
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE habilitado= 1 ORDER BY nombre", oleDbConnection);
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
					if (g == 5)
					{
						DGVAgrupacion5.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
					}
					if (g == 6)
					{
						DGVAgrupacion6.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
					}
					if (g == 7)
					{
						DGVAgrupacion7.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
					}
				}
				return;
			}
		}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementos1L ORDER BY nombre", oleDbConnection2);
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
				if (g == 5)
				{
					DGVAgrupacion5.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), false);
				}
				if (g == 6)
				{
					DGVAgrupacion6.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), false);
				}
				if (g == 7)
				{
					DGVAgrupacion7.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), false);
				}
			}
		}
	}

	public void LeerElemento5()
	{
		DGVElemento5.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 5 ORDER BY nombre", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = "";
						int num = 0;
						int num2;
						int num3;
						do
						{
							text += Strings.Left(oleDbDataReader[num + 13].ToString() + "               ", 15);
							num++;
							num2 = num;
							num3 = 49;
						}
						while (num2 <= num3);
						DGVElemento5.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), text);
					}
				}
			}
			L5.Text = DGVElemento5.Rows.Count.ToString();
		}
	}

	public void LeerElemento6()
	{
		DGVElemento6.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 6 ORDER BY nombre", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = "";
						int num = 0;
						int num2;
						int num3;
						do
						{
							text += Strings.Left(oleDbDataReader[num + 13].ToString() + "               ", 15);
							num++;
							num2 = num;
							num3 = 49;
						}
						while (num2 <= num3);
						DGVElemento6.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), text);
					}
				}
			}
			L6.Text = DGVElemento6.Rows.Count.ToString();
		}
	}

	public void LeerElemento7()
	{
		DGVElemento7.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 7 ORDER BY nombre", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = "";
						int num = 0;
						int num2;
						int num3;
						do
						{
							text += Strings.Left(oleDbDataReader[num + 13].ToString() + "               ", 15);
							num++;
							num2 = num;
							num3 = 49;
						}
						while (num2 <= num3);
						DGVElemento7.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), text);
					}
				}
			}
			L7.Text = DGVElemento7.Rows.Count.ToString();
		}
	}

	private void BCambiarE5_Click(object sender, EventArgs e)
	{
		GBElemento5.Enabled = false;
		DGVElemento5.Enabled = false;
		TBElemento5.ReadOnly = false;
		TBPlural5.ReadOnly = false;
		CBTipo5.Enabled = true;
		RBNombre5.Enabled = true;
		RBLetra5.Enabled = true;
		DesHabilitarBotones5();
		renombrar5 = true;
		TBElemento5.Focus();
	}

	private void BCambiarE6_Click(object sender, EventArgs e)
	{
		GBElemento6.Enabled = false;
		DGVElemento6.Enabled = false;
		TBElemento6.ReadOnly = false;
		TBPlural6.ReadOnly = false;
		CBTipo6.Enabled = true;
		RBNombre6.Enabled = true;
		RBLetra6.Enabled = true;
		DesHabilitarBotones6();
		renombrar6 = true;
		TBElemento6.Focus();
	}

	private void BCambiarE7_Click(object sender, EventArgs e)
	{
		GBElemento7.Enabled = false;
		DGVElemento7.Enabled = false;
		TBElemento7.ReadOnly = false;
		TBPlural7.ReadOnly = false;
		CBTipo7.Enabled = true;
		RBNombre7.Enabled = true;
		RBLetra7.Enabled = true;
		DesHabilitarBotones7();
		renombrar7 = true;
		TBElemento7.Focus();
	}

	private void BCrearE5_Click(object sender, EventArgs e)
	{
		proceso5 = true;
		DesHabilitarBotones5();
		renombrar5 = false;
		nuevo5 = true;
		LimpiarTextos5();
		HabilitarTextos5();
		TBCodigoE5.Focus();
	}

	private void BCrearE6_Click(object sender, EventArgs e)
	{
		proceso6 = true;
		DesHabilitarBotones6();
		renombrar6 = false;
		nuevo6 = true;
		LimpiarTextos6();
		HabilitarTextos6();
		TBCodigoE6.Focus();
	}

	private void BCrearE7_Click(object sender, EventArgs e)
	{
		proceso7 = true;
		DesHabilitarBotones7();
		renombrar7 = false;
		nuevo7 = true;
		LimpiarTextos7();
		HabilitarTextos7();
		TBCodigoE7.Focus();
	}

	private void BModificarE5_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones5();
				nuevo5 = false;
				HabilitarTextos5();
				proceso5 = true;
				LeerContenidoElemento5();
				TBNombreE5.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE6_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones6();
				nuevo6 = false;
				HabilitarTextos6();
				proceso6 = true;
				LeerContenidoElemento6();
				TBNombreE6.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE7_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones7();
				nuevo7 = false;
				HabilitarTextos7();
				proceso7 = true;
				LeerContenidoElemento7();
				TBNombreE7.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptarE5_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar5)
			{
				if (Operators.CompareString(TBElemento5.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento5.Focus();
					return;
				}
				int num = 0;
				if (RBNombre5.Checked)
				{
					num = 1;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento5.Text + "', plural= '" + TBPlural5.Text + "', asociados= '" + CBTipo5.Text + "', ingreso= " + Conversions.ToString(num) + " WHERE numero= 5";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LTipo5.Text = CBTipo5.Text;
				LeerAsociados(LTipo5.Text, 5);
			}
			else
			{
				if (Operators.CompareString(TBCodigoE5.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE5.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE5.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE5.Focus();
					return;
				}
				if (nuevo5 & ExisteElemento(5, TBCodigoE5.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE5.Focus();
					return;
				}
				if (nuevo5 & ExisteNombre(5, TBNombreE5.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE5.Focus();
					return;
				}
				if ((!nuevo5 & (Operators.CompareString(TBCodigoE5.Text, codigoE5, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE5 + " por nuevo código " + TBCodigoE5.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE5.Text + "' WHERE numero= 5 AND codigo= '" + codigoE5 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num2 = 0;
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
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento5= '" + TBCodigoE5.Text + "' WHERE elemento5= '" + codigoE5 + "'";
								num2++;
							}
						}
					}
					if (num2 > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num3 = num2 - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num4], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num4++;
						}
						oleDbConnection4.Close();
					}
				}
				int num7 = 0;
				int num8 = 0;
				if (CHBE5.Checked)
				{
					num7 = 1;
				}
				if (CHBSE5.Checked)
				{
					num8 = 1;
				}
				int num9 = 1;
				string text = "";
				string text2 = "";
				string text3 = "";
				int num10 = DGVAgrupacion5.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVAgrupacion5.Rows[num11].Cells[2].Value, true, TextCompare: false))
					{
						if (nuevo5)
						{
							text = text + ", asociado" + num9;
							text2 = Conversions.ToString(Operators.AddObject(text2, Operators.ConcatenateObject(Operators.ConcatenateObject(", '", DGVAgrupacion5.Rows[num11].Cells[0].Value), "'")));
						}
						else
						{
							text3 = Conversions.ToString(Operators.AddObject(text3, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(", asociado" + num9, "= '"), DGVAgrupacion5.Rows[num11].Cells[0].Value), "'")));
						}
						num9++;
					}
					num11++;
				}
				int num13 = num9;
				while (true)
				{
					int num14 = num13;
					int num6 = 50;
					if (num14 > num6)
					{
						break;
					}
					if (nuevo5)
					{
						text = text + ", asociado" + num13;
						text2 += ", ''";
					}
					else
					{
						text3 = text3 + ", asociado" + num13 + "= ''";
					}
					num13++;
				}
				string cmdText2 = ((!nuevo5) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE5.Text + "', compacto= '" + TBIdE5.Text + "', habilitado= " + Conversions.ToString(num7) + ", selecto= " + Conversions.ToString(num8) + text3 + " WHERE numero= 5 AND codigo= '" + TBCodigoE5.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto" + text + ") VALUES (5, '" + TBCodigoE5.Text + "', '" + TBNombreE5.Text + "', '', '" + TBIdE5.Text + "', " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + text2 + ")"));
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos5L", TBCodigoE5.Text)) ? ("INSERT INTO elementos5L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE5.Text + "', '" + TBNombreE5.Text + "', '" + TBIdE5.Text + "', '" + TBAccesoE5.Text + "')") : ("UPDATE elementos5L SET acceso= '" + TBAccesoE5.Text + "', compacto= '" + TBIdE5.Text + "' WHERE codigo= '" + TBCodigoE5.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento5();
				DesHabilitarTextos5();
			}
			GBElemento5.Enabled = true;
			DGVElemento5.Enabled = true;
			TBElemento5.ReadOnly = true;
			TBPlural5.ReadOnly = true;
			CBTipo5.Enabled = false;
			RBNombre5.Enabled = false;
			RBLetra5.Enabled = false;
			HabilitarBotones5();
			Class4.ActivarCambio();
			renombrar5 = false;
			proceso5 = false;
		}
	}

	private void BAceptarE6_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar6)
			{
				if (Operators.CompareString(TBElemento6.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento6.Focus();
					return;
				}
				int num = 0;
				if (RBNombre6.Checked)
				{
					num = 1;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento6.Text + "', plural= '" + TBPlural6.Text + "', asociados= '" + CBTipo6.Text + "', ingreso= " + Conversions.ToString(num) + " WHERE numero= 6";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LTipo6.Text = CBTipo6.Text;
				LeerAsociados(LTipo6.Text, 6);
			}
			else
			{
				if (Operators.CompareString(TBCodigoE6.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE6.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE6.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE6.Focus();
					return;
				}
				if (nuevo6 & ExisteElemento(6, TBCodigoE6.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE6.Focus();
					return;
				}
				if (nuevo6 & ExisteNombre(6, TBNombreE6.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE6.Focus();
					return;
				}
				if ((!nuevo6 & (Operators.CompareString(TBCodigoE6.Text, codigoE6, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE6 + " por nuevo código " + TBCodigoE6.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE6.Text + "' WHERE numero= 6 AND codigo= '" + codigoE6 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num2 = 0;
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
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento6= '" + TBCodigoE6.Text + "' WHERE elemento6= '" + codigoE6 + "'";
								num2++;
							}
						}
					}
					if (num2 > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num3 = num2 - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num4], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num4++;
						}
						oleDbConnection4.Close();
					}
				}
				int num7 = 0;
				int num8 = 0;
				if (CHBE6.Checked)
				{
					num7 = 1;
				}
				if (CHBSE6.Checked)
				{
					num8 = 1;
				}
				int num9 = 1;
				string text = "";
				string text2 = "";
				string text3 = "";
				int num10 = DGVAgrupacion6.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVAgrupacion6.Rows[num11].Cells[2].Value, true, TextCompare: false))
					{
						if (nuevo6)
						{
							text = text + ", asociado" + num9;
							text2 = Conversions.ToString(Operators.AddObject(text2, Operators.ConcatenateObject(Operators.ConcatenateObject(", '", DGVAgrupacion6.Rows[num11].Cells[0].Value), "'")));
						}
						else
						{
							text3 = Conversions.ToString(Operators.AddObject(text3, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(", asociado" + num9, "= '"), DGVAgrupacion6.Rows[num11].Cells[0].Value), "'")));
						}
						num9++;
					}
					num11++;
				}
				int num13 = num9;
				while (true)
				{
					int num14 = num13;
					int num6 = 50;
					if (num14 > num6)
					{
						break;
					}
					if (nuevo6)
					{
						text = text + ", asociado" + num13;
						text2 += ", ''";
					}
					else
					{
						text3 = text3 + ", asociado" + num13 + "= ''";
					}
					num13++;
				}
				string cmdText2 = ((!nuevo6) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE6.Text + "', compacto= '" + TBIdE6.Text + "', habilitado= " + Conversions.ToString(num7) + ", selecto= " + Conversions.ToString(num8) + text3 + " WHERE numero= 6 AND codigo= '" + TBCodigoE6.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto" + text + ") VALUES (6, '" + TBCodigoE6.Text + "', '" + TBNombreE6.Text + "', '', '" + TBIdE6.Text + "', " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + text2 + ")"));
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos6L", TBCodigoE6.Text)) ? ("INSERT INTO elementos6L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE6.Text + "', '" + TBNombreE6.Text + "', '" + TBIdE6.Text + "', '" + TBAccesoE6.Text + "')") : ("UPDATE elementos6L SET acceso= '" + TBAccesoE6.Text + "', compacto= '" + TBIdE6.Text + "' WHERE codigo= '" + TBCodigoE6.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento6();
				DesHabilitarTextos6();
			}
			GBElemento6.Enabled = true;
			DGVElemento6.Enabled = true;
			TBElemento6.ReadOnly = true;
			TBPlural6.ReadOnly = true;
			CBTipo6.Enabled = false;
			RBNombre6.Enabled = false;
			RBLetra6.Enabled = false;
			HabilitarBotones6();
			Class4.ActivarCambio();
			renombrar6 = false;
			proceso6 = false;
		}
	}

	private void BAceptarE7_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar7)
			{
				if (Operators.CompareString(TBElemento7.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento7.Focus();
					return;
				}
				int num = 0;
				if (RBNombre7.Checked)
				{
					num = 1;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento7.Text + "', plural= '" + TBPlural7.Text + "', asociados= '" + CBTipo7.Text + "', ingreso= " + Conversions.ToString(num) + " WHERE numero= 7";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LTipo7.Text = CBTipo7.Text;
				LeerAsociados(LTipo7.Text, 7);
			}
			else
			{
				if (Operators.CompareString(TBCodigoE7.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE7.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE7.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE7.Focus();
					return;
				}
				if (nuevo7 & ExisteElemento(7, TBCodigoE7.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE7.Focus();
					return;
				}
				if (nuevo7 & ExisteNombre(7, TBNombreE7.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE7.Focus();
					return;
				}
				if ((!nuevo7 & (Operators.CompareString(TBCodigoE7.Text, codigoE7, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + codigoE7 + " por nuevo código " + TBCodigoE7.Text + " permanentemente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE elementosdetL SET codigo= '" + TBCodigoE7.Text + "' WHERE numero= 7 AND codigo= '" + codigoE7 + "'", oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					oleDbConnection2.Close();
					int num2 = 0;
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
								array = (string[])Utils.CopyArray(array, new string[num2 + 1]);
								array[num2] = "UPDATE ordenesL" + oleDbDataReader["tabla"].ToString() + " SET elemento7= '" + TBCodigoE7.Text + "' WHERE elemento7= '" + codigoE7 + "'";
								num2++;
							}
						}
					}
					if (num2 > 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						oleDbConnection4.Open();
						int num3 = num2 - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							OleDbCommand oleDbCommand4 = new OleDbCommand(array[num4], oleDbConnection4);
							object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							num4++;
						}
						oleDbConnection4.Close();
					}
				}
				int num7 = 0;
				int num8 = 0;
				if (CHBE7.Checked)
				{
					num7 = 1;
				}
				if (CHBSE7.Checked)
				{
					num8 = 1;
				}
				int num9 = 1;
				string text = "";
				string text2 = "";
				string text3 = "";
				int num10 = DGVAgrupacion7.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVAgrupacion7.Rows[num11].Cells[2].Value, true, TextCompare: false))
					{
						if (nuevo7)
						{
							text = text + ", asociado" + num9;
							text2 = Conversions.ToString(Operators.AddObject(text2, Operators.ConcatenateObject(Operators.ConcatenateObject(", '", DGVAgrupacion7.Rows[num11].Cells[0].Value), "'")));
						}
						else
						{
							text3 = Conversions.ToString(Operators.AddObject(text3, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(", asociado" + num9, "= '"), DGVAgrupacion7.Rows[num11].Cells[0].Value), "'")));
						}
						num9++;
					}
					num11++;
				}
				int num13 = num9;
				while (true)
				{
					int num14 = num13;
					int num6 = 50;
					if (num14 > num6)
					{
						break;
					}
					if (nuevo7)
					{
						text = text + ", asociado" + num13;
						text2 += ", ''";
					}
					else
					{
						text3 = text3 + ", asociado" + num13 + "= ''";
					}
					num13++;
				}
				string cmdText2 = ((!nuevo7) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE7.Text + "', compacto= '" + TBIdE7.Text + "', habilitado= " + Conversions.ToString(num7) + ", selecto= " + Conversions.ToString(num8) + text3 + " WHERE numero= 7 AND codigo= '" + TBCodigoE7.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto" + text + ") VALUES (7, '" + TBCodigoE7.Text + "', '" + TBNombreE7.Text + "', '', '" + TBIdE7.Text + "', " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + text2 + ")"));
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection5);
				oleDbConnection5.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
				oleDbConnection5.Close();
				if (activoweb)
				{
					string cmdText3 = ((!ExisteEnWeb("elementos7L", TBCodigoE7.Text)) ? ("INSERT INTO elementos7L (codigo, nombre, compacto, acceso) VALUES ('" + TBCodigoE7.Text + "', '" + TBNombreE7.Text + "', '" + TBIdE7.Text + "', '" + TBAccesoE7.Text + "')") : ("UPDATE elementos7L SET acceso= '" + TBAccesoE7.Text + "', compacto= '" + TBIdE7.Text + "' WHERE codigo= '" + TBCodigoE7.Text + "'"));
					OleDbConnection oleDbConnection6 = new OleDbConnection(servidorweb);
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText3, oleDbConnection6);
					oleDbConnection6.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
					oleDbConnection6.Close();
				}
				LeerElemento7();
				DesHabilitarTextos7();
			}
			GBElemento7.Enabled = true;
			DGVElemento7.Enabled = true;
			TBElemento7.ReadOnly = true;
			TBPlural7.ReadOnly = true;
			CBTipo7.Enabled = false;
			RBNombre7.Enabled = false;
			RBLetra7.Enabled = false;
			HabilitarBotones7();
			Class4.ActivarCambio();
			renombrar7 = false;
			proceso7 = false;
		}
	}

	private void BCancelarE5_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento5();
		DesHabilitarTextos5();
		GBElemento5.Enabled = true;
		DGVElemento5.Enabled = true;
		TBElemento5.ReadOnly = true;
		TBPlural5.ReadOnly = true;
		CBTipo5.Enabled = false;
		RBNombre5.Enabled = false;
		RBLetra5.Enabled = false;
		HabilitarBotones5();
		renombrar5 = false;
		proceso5 = false;
	}

	private void BCancelarE6_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento6();
		DesHabilitarTextos6();
		GBElemento6.Enabled = true;
		DGVElemento6.Enabled = true;
		TBElemento6.ReadOnly = true;
		TBPlural6.ReadOnly = true;
		CBTipo6.Enabled = false;
		RBNombre6.Enabled = false;
		RBLetra6.Enabled = false;
		HabilitarBotones6();
		renombrar6 = false;
		proceso6 = false;
	}

	private void BCancelarE7_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento7();
		DesHabilitarTextos7();
		GBElemento7.Enabled = true;
		DGVElemento7.Enabled = true;
		TBElemento7.ReadOnly = true;
		TBPlural7.ReadOnly = true;
		CBTipo7.Enabled = false;
		RBNombre7.Enabled = false;
		RBLetra7.Enabled = false;
		HabilitarBotones7();
		renombrar7 = false;
		proceso7 = false;
	}

	private void BEliminarE5_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso5 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 5 AND codigo= '", DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento5();
			proceso5 = false;
		}
	}

	private void BEliminarE5_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento5.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento5.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 5", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso5 = true;
			LimpiarTextos5();
			LeerElemento5();
			proceso5 = false;
		}
	}

	private void BEliminarE6_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso6 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 6 AND codigo= '", DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento6();
			proceso6 = false;
		}
	}

	private void BEliminarE6_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento6.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento6.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 6", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso6 = true;
			LimpiarTextos6();
			LeerElemento6();
			proceso6 = false;
		}
	}

	private void BEliminarE7_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso7 = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 7 AND codigo= '", DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento7();
			proceso7 = false;
		}
	}

	private void BEliminarE7_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento7.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento7.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 7", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso7 = true;
			LimpiarTextos7();
			LeerElemento7();
			proceso7 = false;
		}
	}

	private void BListarE5_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento5.Rows.Count - 1;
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
				if (Operators.ConditionalCompareObjectEqual(DGVElemento5.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento5.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento5.Rows[num4].Cells[0].Value, ", ")));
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
			string text2 = Conversions.ToString(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[0].Value);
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
					text = text + "elemento5= '" + array[num8] + "' OR ";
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
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento5= '" + text2 + "' WHERE " + text;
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
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 5 AND codigo= '" + array[num14] + "'";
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
			LeerElemento5();
		}
	}

	private void BListarE6_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento6.Rows.Count - 1;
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
				if (Operators.ConditionalCompareObjectEqual(DGVElemento6.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento6.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento6.Rows[num4].Cells[0].Value, ", ")));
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
			string text2 = Conversions.ToString(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[0].Value);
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
					text = text + "elemento6= '" + array[num8] + "' OR ";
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
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento6= '" + text2 + "' WHERE " + text;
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
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 6 AND codigo= '" + array[num14] + "'";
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
			LeerElemento6();
		}
	}

	private void BListarE7_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento7.Rows.Count - 1;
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
				if (Operators.ConditionalCompareObjectEqual(DGVElemento7.Rows[num4].Cells[6].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento7.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento7.Rows[num4].Cells[0].Value, ", ")));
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
			string text2 = Conversions.ToString(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[0].Value);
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
					text = text + "elemento7= '" + array[num8] + "' OR ";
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
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento7= '" + text2 + "' WHERE " + text;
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
					array2[num2] = "DELETE FROM elementosdetL WHERE numero= 7 AND codigo= '" + array[num14] + "'";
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
			LeerElemento7();
		}
	}

	private void BWeb_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_MedicosWeb.ShowDialog();
	}

	private void DGVElemento5_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso5)
			{
				LeerContenidoElemento5();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVElemento6_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso6)
			{
				LeerContenidoElemento6();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVElemento7_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso7)
			{
				LeerContenidoElemento7();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVAgrupacion_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
	}

	private void DesHabilitarBotones5()
	{
		BCambiarE5.Visible = false;
		BCrearE5.Visible = false;
		BModificarE5.Visible = false;
		BEliminarE5.Visible = false;
		BListarE5.Visible = false;
		BAceptarE5.Visible = true;
		BCancelarE5.Visible = true;
	}

	private void DesHabilitarBotones6()
	{
		BCambiarE6.Visible = false;
		BCrearE6.Visible = false;
		BModificarE6.Visible = false;
		BEliminarE6.Visible = false;
		BlistarE6.Visible = false;
		BAceptarE6.Visible = true;
		BCancelarE6.Visible = true;
	}

	private void DesHabilitarBotones7()
	{
		BCambiarE7.Visible = false;
		BCrearE7.Visible = false;
		BModificarE7.Visible = false;
		BEliminarE7.Visible = false;
		BlistarE7.Visible = false;
		BAceptarE7.Visible = true;
		BCancelarE7.Visible = true;
	}

	private void HabilitarBotones5()
	{
		BCambiarE5.Visible = true;
		BCrearE5.Visible = true;
		BModificarE5.Visible = true;
		BEliminarE5.Visible = true;
		BListarE5.Visible = true;
		BAceptarE5.Visible = false;
		BCancelarE5.Visible = false;
	}

	private void HabilitarBotones6()
	{
		BCambiarE6.Visible = true;
		BCrearE6.Visible = true;
		BModificarE6.Visible = true;
		BEliminarE6.Visible = true;
		BlistarE6.Visible = true;
		BAceptarE6.Visible = false;
		BCancelarE6.Visible = false;
	}

	private void HabilitarBotones7()
	{
		BCambiarE7.Visible = true;
		BCrearE7.Visible = true;
		BModificarE7.Visible = true;
		BEliminarE7.Visible = true;
		BlistarE7.Visible = true;
		BAceptarE7.Visible = false;
		BCancelarE7.Visible = false;
	}

	private void DesHabilitarTextos5()
	{
		TBCodigoE5.ReadOnly = true;
		TBNombreE5.ReadOnly = true;
		TBIdE5.ReadOnly = true;
		CHBE5.Enabled = false;
		CHBSE5.Enabled = false;
		TBAccesoE5.ReadOnly = true;
		DGVAgrupacion5.ReadOnly = true;
	}

	private void DesHabilitarTextos6()
	{
		TBCodigoE6.ReadOnly = true;
		TBNombreE6.ReadOnly = true;
		TBIdE6.ReadOnly = true;
		CHBE6.Enabled = false;
		CHBSE6.Enabled = false;
		TBAccesoE6.ReadOnly = true;
		DGVAgrupacion6.ReadOnly = true;
	}

	private void DesHabilitarTextos7()
	{
		TBCodigoE7.ReadOnly = true;
		TBNombreE7.ReadOnly = true;
		TBIdE7.ReadOnly = true;
		CHBE7.Enabled = false;
		CHBSE7.Enabled = false;
		TBAccesoE7.ReadOnly = true;
		DGVAgrupacion7.ReadOnly = true;
	}

	private void HabilitarTextos5()
	{
		TBCodigoE5.ReadOnly = false;
		TBNombreE5.ReadOnly = false;
		TBIdE5.ReadOnly = false;
		CHBE5.Enabled = true;
		CHBSE5.Enabled = true;
		TBAccesoE5.ReadOnly = false;
		DGVAgrupacion5.ReadOnly = false;
		codigoE5 = TBCodigoE5.Text;
	}

	private void HabilitarTextos6()
	{
		TBCodigoE6.ReadOnly = false;
		TBNombreE6.ReadOnly = false;
		TBIdE6.ReadOnly = false;
		CHBE6.Enabled = true;
		CHBSE6.Enabled = true;
		TBAccesoE6.ReadOnly = false;
		DGVAgrupacion6.ReadOnly = false;
		codigoE6 = TBCodigoE6.Text;
	}

	private void HabilitarTextos7()
	{
		TBCodigoE7.ReadOnly = false;
		TBNombreE7.ReadOnly = false;
		TBIdE7.ReadOnly = false;
		CHBE7.Enabled = true;
		CHBSE7.Enabled = true;
		TBAccesoE7.ReadOnly = false;
		DGVAgrupacion7.ReadOnly = false;
		codigoE7 = TBCodigoE7.Text;
	}

	public void LimpiarTextos5()
	{
		TBCodigoE5.Text = "";
		TBNombreE5.Text = "";
		TBIdE5.Text = "";
		CHBE5.Checked = false;
		CHBSE5.Checked = false;
		TBAccesoE5.Text = "";
		checked
		{
			int num = DGVAgrupacion5.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DGVAgrupacion5.Rows[num2].Cells[2].Value = false;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void LimpiarTextos6()
	{
		TBCodigoE6.Text = "";
		TBNombreE6.Text = "";
		TBIdE6.Text = "";
		CHBE6.Checked = false;
		CHBSE6.Checked = false;
		TBAccesoE6.Text = "";
		checked
		{
			int num = DGVAgrupacion6.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DGVAgrupacion6.Rows[num2].Cells[2].Value = false;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void LimpiarTextos7()
	{
		TBCodigoE7.Text = "";
		TBNombreE7.Text = "";
		TBIdE7.Text = "";
		CHBE7.Checked = false;
		CHBSE7.Checked = false;
		TBAccesoE7.Text = "";
		checked
		{
			int num = DGVAgrupacion7.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DGVAgrupacion7.Rows[num2].Cells[2].Value = false;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void LeerContenidoElemento5()
	{
		checked
		{
			try
			{
				TBCodigoE5.Text = Conversions.ToString(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[0].Value);
				TBNombreE5.Text = Conversions.ToString(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[1].Value);
				TBIdE5.Text = Conversions.ToString(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[2].Value);
				if (Operators.ConditionalCompareObjectEqual(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
				{
					CHBE5.Checked = true;
				}
				else
				{
					CHBE5.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
				{
					CHBSE5.Checked = true;
				}
				else
				{
					CHBSE5.Checked = false;
				}
				string str = Conversions.ToString(DGVElemento5.Rows[DGVElemento5.CurrentRow.Index].Cells[5].Value);
				string right = Strings.Mid(str, 1, 15).Trim();
				string right2 = Strings.Mid(str, 16, 15).Trim();
				string right3 = Strings.Mid(str, 31, 15).Trim();
				string right4 = Strings.Mid(str, 46, 15).Trim();
				string right5 = Strings.Mid(str, 61, 15).Trim();
				string right6 = Strings.Mid(str, 76, 15).Trim();
				string right7 = Strings.Mid(str, 91, 15).Trim();
				string right8 = Strings.Mid(str, 106, 15).Trim();
				string right9 = Strings.Mid(str, 121, 15).Trim();
				string right10 = Strings.Mid(str, 136, 15).Trim();
				string right11 = Strings.Mid(str, 151, 15).Trim();
				string right12 = Strings.Mid(str, 166, 15).Trim();
				string right13 = Strings.Mid(str, 181, 15).Trim();
				string right14 = Strings.Mid(str, 196, 15).Trim();
				string right15 = Strings.Mid(str, 211, 15).Trim();
				string right16 = Strings.Mid(str, 226, 15).Trim();
				string right17 = Strings.Mid(str, 241, 15).Trim();
				string right18 = Strings.Mid(str, 256, 15).Trim();
				string right19 = Strings.Mid(str, 271, 15).Trim();
				string right20 = Strings.Mid(str, 286, 15).Trim();
				string right21 = Strings.Mid(str, 301, 15).Trim();
				string right22 = Strings.Mid(str, 316, 15).Trim();
				string right23 = Strings.Mid(str, 331, 15).Trim();
				string right24 = Strings.Mid(str, 346, 15).Trim();
				string right25 = Strings.Mid(str, 361, 15).Trim();
				string right26 = Strings.Mid(str, 376, 15).Trim();
				string right27 = Strings.Mid(str, 391, 15).Trim();
				string right28 = Strings.Mid(str, 406, 15).Trim();
				string right29 = Strings.Mid(str, 421, 15).Trim();
				string right30 = Strings.Mid(str, 436, 15).Trim();
				string right31 = Strings.Mid(str, 451, 15).Trim();
				string right32 = Strings.Mid(str, 466, 15).Trim();
				string right33 = Strings.Mid(str, 481, 15).Trim();
				string right34 = Strings.Mid(str, 496, 15).Trim();
				string right35 = Strings.Mid(str, 511, 15).Trim();
				string right36 = Strings.Mid(str, 526, 15).Trim();
				string right37 = Strings.Mid(str, 541, 15).Trim();
				string right38 = Strings.Mid(str, 556, 15).Trim();
				string right39 = Strings.Mid(str, 571, 15).Trim();
				string right40 = Strings.Mid(str, 586, 15).Trim();
				string right41 = Strings.Mid(str, 601, 15).Trim();
				string right42 = Strings.Mid(str, 616, 15).Trim();
				string right43 = Strings.Mid(str, 631, 15).Trim();
				string right44 = Strings.Mid(str, 646, 15).Trim();
				string right45 = Strings.Mid(str, 661, 15).Trim();
				string right46 = Strings.Mid(str, 676, 15).Trim();
				string right47 = Strings.Mid(str, 691, 15).Trim();
				string right48 = Strings.Mid(str, 706, 15).Trim();
				string right49 = Strings.Mid(str, 721, 15).Trim();
				string right50 = Strings.Mid(str, 736, 15).Trim();
				int num = DGVAgrupacion5.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion5.Rows[num2].Cells[0].Value, right50, TextCompare: false))))
						{
							DGVAgrupacion5.Rows[num2].Cells[2].Value = true;
						}
						else
						{
							DGVAgrupacion5.Rows[num2].Cells[2].Value = false;
						}
						num2++;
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
	}

	public void LeerContenidoElemento6()
	{
		checked
		{
			try
			{
				TBCodigoE6.Text = Conversions.ToString(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[0].Value);
				TBNombreE6.Text = Conversions.ToString(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[1].Value);
				TBIdE6.Text = Conversions.ToString(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[2].Value);
				if (Operators.ConditionalCompareObjectEqual(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
				{
					CHBE6.Checked = true;
				}
				else
				{
					CHBE6.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
				{
					CHBSE6.Checked = true;
				}
				else
				{
					CHBSE6.Checked = false;
				}
				string str = Conversions.ToString(DGVElemento6.Rows[DGVElemento6.CurrentRow.Index].Cells[5].Value);
				string right = Strings.Mid(str, 1, 15).Trim();
				string right2 = Strings.Mid(str, 16, 15).Trim();
				string right3 = Strings.Mid(str, 31, 15).Trim();
				string right4 = Strings.Mid(str, 46, 15).Trim();
				string right5 = Strings.Mid(str, 61, 15).Trim();
				string right6 = Strings.Mid(str, 76, 15).Trim();
				string right7 = Strings.Mid(str, 91, 15).Trim();
				string right8 = Strings.Mid(str, 106, 15).Trim();
				string right9 = Strings.Mid(str, 121, 15).Trim();
				string right10 = Strings.Mid(str, 136, 15).Trim();
				string right11 = Strings.Mid(str, 151, 15).Trim();
				string right12 = Strings.Mid(str, 166, 15).Trim();
				string right13 = Strings.Mid(str, 181, 15).Trim();
				string right14 = Strings.Mid(str, 196, 15).Trim();
				string right15 = Strings.Mid(str, 211, 15).Trim();
				string right16 = Strings.Mid(str, 226, 15).Trim();
				string right17 = Strings.Mid(str, 241, 15).Trim();
				string right18 = Strings.Mid(str, 256, 15).Trim();
				string right19 = Strings.Mid(str, 271, 15).Trim();
				string right20 = Strings.Mid(str, 286, 15).Trim();
				string right21 = Strings.Mid(str, 301, 15).Trim();
				string right22 = Strings.Mid(str, 316, 15).Trim();
				string right23 = Strings.Mid(str, 331, 15).Trim();
				string right24 = Strings.Mid(str, 346, 15).Trim();
				string right25 = Strings.Mid(str, 361, 15).Trim();
				string right26 = Strings.Mid(str, 376, 15).Trim();
				string right27 = Strings.Mid(str, 391, 15).Trim();
				string right28 = Strings.Mid(str, 406, 15).Trim();
				string right29 = Strings.Mid(str, 421, 15).Trim();
				string right30 = Strings.Mid(str, 436, 15).Trim();
				string right31 = Strings.Mid(str, 451, 15).Trim();
				string right32 = Strings.Mid(str, 466, 15).Trim();
				string right33 = Strings.Mid(str, 481, 15).Trim();
				string right34 = Strings.Mid(str, 496, 15).Trim();
				string right35 = Strings.Mid(str, 511, 15).Trim();
				string right36 = Strings.Mid(str, 526, 15).Trim();
				string right37 = Strings.Mid(str, 541, 15).Trim();
				string right38 = Strings.Mid(str, 556, 15).Trim();
				string right39 = Strings.Mid(str, 571, 15).Trim();
				string right40 = Strings.Mid(str, 586, 15).Trim();
				string right41 = Strings.Mid(str, 601, 15).Trim();
				string right42 = Strings.Mid(str, 616, 15).Trim();
				string right43 = Strings.Mid(str, 631, 15).Trim();
				string right44 = Strings.Mid(str, 646, 15).Trim();
				string right45 = Strings.Mid(str, 661, 15).Trim();
				string right46 = Strings.Mid(str, 676, 15).Trim();
				string right47 = Strings.Mid(str, 691, 15).Trim();
				string right48 = Strings.Mid(str, 706, 15).Trim();
				string right49 = Strings.Mid(str, 721, 15).Trim();
				string right50 = Strings.Mid(str, 736, 15).Trim();
				int num = DGVAgrupacion6.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion6.Rows[num2].Cells[0].Value, right50, TextCompare: false))))
						{
							DGVAgrupacion6.Rows[num2].Cells[2].Value = true;
						}
						else
						{
							DGVAgrupacion6.Rows[num2].Cells[2].Value = false;
						}
						num2++;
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
	}

	public void LeerContenidoElemento7()
	{
		checked
		{
			try
			{
				TBCodigoE7.Text = Conversions.ToString(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[0].Value);
				TBNombreE7.Text = Conversions.ToString(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[1].Value);
				TBIdE7.Text = Conversions.ToString(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[2].Value);
				if (Operators.ConditionalCompareObjectEqual(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
				{
					CHBE7.Checked = true;
				}
				else
				{
					CHBE7.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
				{
					CHBSE7.Checked = true;
				}
				else
				{
					CHBSE7.Checked = false;
				}
				string str = Conversions.ToString(DGVElemento7.Rows[DGVElemento7.CurrentRow.Index].Cells[5].Value);
				string right = Strings.Mid(str, 1, 15).Trim();
				string right2 = Strings.Mid(str, 16, 15).Trim();
				string right3 = Strings.Mid(str, 31, 15).Trim();
				string right4 = Strings.Mid(str, 46, 15).Trim();
				string right5 = Strings.Mid(str, 61, 15).Trim();
				string right6 = Strings.Mid(str, 76, 15).Trim();
				string right7 = Strings.Mid(str, 91, 15).Trim();
				string right8 = Strings.Mid(str, 106, 15).Trim();
				string right9 = Strings.Mid(str, 121, 15).Trim();
				string right10 = Strings.Mid(str, 136, 15).Trim();
				string right11 = Strings.Mid(str, 151, 15).Trim();
				string right12 = Strings.Mid(str, 166, 15).Trim();
				string right13 = Strings.Mid(str, 181, 15).Trim();
				string right14 = Strings.Mid(str, 196, 15).Trim();
				string right15 = Strings.Mid(str, 211, 15).Trim();
				string right16 = Strings.Mid(str, 226, 15).Trim();
				string right17 = Strings.Mid(str, 241, 15).Trim();
				string right18 = Strings.Mid(str, 256, 15).Trim();
				string right19 = Strings.Mid(str, 271, 15).Trim();
				string right20 = Strings.Mid(str, 286, 15).Trim();
				string right21 = Strings.Mid(str, 301, 15).Trim();
				string right22 = Strings.Mid(str, 316, 15).Trim();
				string right23 = Strings.Mid(str, 331, 15).Trim();
				string right24 = Strings.Mid(str, 346, 15).Trim();
				string right25 = Strings.Mid(str, 361, 15).Trim();
				string right26 = Strings.Mid(str, 376, 15).Trim();
				string right27 = Strings.Mid(str, 391, 15).Trim();
				string right28 = Strings.Mid(str, 406, 15).Trim();
				string right29 = Strings.Mid(str, 421, 15).Trim();
				string right30 = Strings.Mid(str, 436, 15).Trim();
				string right31 = Strings.Mid(str, 451, 15).Trim();
				string right32 = Strings.Mid(str, 466, 15).Trim();
				string right33 = Strings.Mid(str, 481, 15).Trim();
				string right34 = Strings.Mid(str, 496, 15).Trim();
				string right35 = Strings.Mid(str, 511, 15).Trim();
				string right36 = Strings.Mid(str, 526, 15).Trim();
				string right37 = Strings.Mid(str, 541, 15).Trim();
				string right38 = Strings.Mid(str, 556, 15).Trim();
				string right39 = Strings.Mid(str, 571, 15).Trim();
				string right40 = Strings.Mid(str, 586, 15).Trim();
				string right41 = Strings.Mid(str, 601, 15).Trim();
				string right42 = Strings.Mid(str, 616, 15).Trim();
				string right43 = Strings.Mid(str, 631, 15).Trim();
				string right44 = Strings.Mid(str, 646, 15).Trim();
				string right45 = Strings.Mid(str, 661, 15).Trim();
				string right46 = Strings.Mid(str, 676, 15).Trim();
				string right47 = Strings.Mid(str, 691, 15).Trim();
				string right48 = Strings.Mid(str, 706, 15).Trim();
				string right49 = Strings.Mid(str, 721, 15).Trim();
				string right50 = Strings.Mid(str, 736, 15).Trim();
				int num = DGVAgrupacion7.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion7.Rows[num2].Cells[0].Value, right50, TextCompare: false))))
						{
							DGVAgrupacion7.Rows[num2].Cells[2].Value = true;
						}
						else
						{
							DGVAgrupacion7.Rows[num2].Cells[2].Value = false;
						}
						num2++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al leer contenido!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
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
