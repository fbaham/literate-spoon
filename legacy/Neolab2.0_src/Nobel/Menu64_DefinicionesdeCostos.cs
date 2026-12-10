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
public class Menu64_DefinicionesdeCostos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PEle23")]
	private Panel _PEle23;

	[AccessedThroughProperty("BModificarE23")]
	private Button _BModificarE23;

	[AccessedThroughProperty("BCambiarE23")]
	private Button _BCambiarE23;

	[AccessedThroughProperty("DGVElemento23")]
	private DataGridView _DGVElemento23;

	[AccessedThroughProperty("BCrearE23")]
	private Button _BCrearE23;

	[AccessedThroughProperty("GBElemento23")]
	private GroupBox _GBElemento23;

	[AccessedThroughProperty("CHBSE23")]
	private CheckBox _CHBSE23;

	[AccessedThroughProperty("CHBE23")]
	private CheckBox _CHBE23;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBIdE23")]
	private TextBox _TBIdE23;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBNombreE23")]
	private TextBox _TBNombreE23;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TBCodigoE23")]
	private TextBox _TBCodigoE23;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TBElemento23")]
	private TextBox _TBElemento23;

	[AccessedThroughProperty("BListarE23")]
	private Button _BListarE23;

	[AccessedThroughProperty("BEliminarE23")]
	private Button _BEliminarE23;

	[AccessedThroughProperty("BCancelarE23")]
	private Button _BCancelarE23;

	[AccessedThroughProperty("BAceptarE23")]
	private Button _BAceptarE23;

	[AccessedThroughProperty("PEle22")]
	private Panel _PEle22;

	[AccessedThroughProperty("BModificarE22")]
	private Button _BModificarE22;

	[AccessedThroughProperty("BCambiarE22")]
	private Button _BCambiarE22;

	[AccessedThroughProperty("DGVElemento22")]
	private DataGridView _DGVElemento22;

	[AccessedThroughProperty("BCrearE22")]
	private Button _BCrearE22;

	[AccessedThroughProperty("GBElemento22")]
	private GroupBox _GBElemento22;

	[AccessedThroughProperty("CHBSE22")]
	private CheckBox _CHBSE22;

	[AccessedThroughProperty("CHBE22")]
	private CheckBox _CHBE22;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBIdE22")]
	private TextBox _TBIdE22;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombreE22")]
	private TextBox _TBNombreE22;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigoE22")]
	private TextBox _TBCodigoE22;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBElemento22")]
	private TextBox _TBElemento22;

	[AccessedThroughProperty("BListarE22")]
	private Button _BListarE22;

	[AccessedThroughProperty("BEliminarE22")]
	private Button _BEliminarE22;

	[AccessedThroughProperty("BCancelarE22")]
	private Button _BCancelarE22;

	[AccessedThroughProperty("BAceptarE22")]
	private Button _BAceptarE22;

	[AccessedThroughProperty("PEle21")]
	private Panel _PEle21;

	[AccessedThroughProperty("BModificarE21")]
	private Button _BModificarE21;

	[AccessedThroughProperty("BCambiarE21")]
	private Button _BCambiarE21;

	[AccessedThroughProperty("DGVElemento21")]
	private DataGridView _DGVElemento21;

	[AccessedThroughProperty("BCrearE21")]
	private Button _BCrearE21;

	[AccessedThroughProperty("GBElemento21")]
	private GroupBox _GBElemento21;

	[AccessedThroughProperty("CHBSE21")]
	private CheckBox _CHBSE21;

	[AccessedThroughProperty("CHBE21")]
	private CheckBox _CHBE21;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBIdE21")]
	private TextBox _TBIdE21;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNombreE21")]
	private TextBox _TBNombreE21;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBCodigoE21")]
	private TextBox _TBCodigoE21;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBElemento21")]
	private TextBox _TBElemento21;

	[AccessedThroughProperty("BListarE21")]
	private Button _BListarE21;

	[AccessedThroughProperty("BEliminarE21")]
	private Button _BEliminarE21;

	[AccessedThroughProperty("BCancelarE21")]
	private Button _BCancelarE21;

	[AccessedThroughProperty("BAceptarE21")]
	private Button _BAceptarE21;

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

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	private string servidorlab;

	private string perfil;

	private bool renombrar21;

	private bool renombrar22;

	private bool renombrar23;

	private bool nuevo21;

	private bool nuevo22;

	private bool nuevo23;

	private bool admin;

	internal virtual Panel PEle23
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle23 = value;
		}
	}

	internal virtual Button BModificarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE23 != null)
			{
				_BModificarE23.Click -= BModificarE23_Click;
			}
			_BModificarE23 = value;
			if (_BModificarE23 != null)
			{
				_BModificarE23.Click += BModificarE23_Click;
			}
		}
	}

	internal virtual Button BCambiarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE23 != null)
			{
				_BCambiarE23.Click -= BCambiarE23_Click;
			}
			_BCambiarE23 = value;
			if (_BCambiarE23 != null)
			{
				_BCambiarE23.Click += BCambiarE23_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento23
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVElemento23 = value;
		}
	}

	internal virtual Button BCrearE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE23 != null)
			{
				_BCrearE23.Click -= BCrearE23_Click;
			}
			_BCrearE23 = value;
			if (_BCrearE23 != null)
			{
				_BCrearE23.Click += BCrearE23_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento23
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento23 = value;
		}
	}

	internal virtual CheckBox CHBSE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE23 = value;
		}
	}

	internal virtual CheckBox CHBE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE23 = value;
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

	internal virtual TextBox TBIdE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE23 = value;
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

	internal virtual TextBox TBNombreE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE23 = value;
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

	internal virtual TextBox TBCodigoE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE23 = value;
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

	internal virtual TextBox TBElemento23
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento23 = value;
		}
	}

	internal virtual Button BListarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE23 != null)
			{
				_BListarE23.Click -= BListarE21_Click;
			}
			_BListarE23 = value;
			if (_BListarE23 != null)
			{
				_BListarE23.Click += BListarE21_Click;
			}
		}
	}

	internal virtual Button BEliminarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE23 != null)
			{
				_BEliminarE23.Click -= BEliminarE23_Click;
			}
			_BEliminarE23 = value;
			if (_BEliminarE23 != null)
			{
				_BEliminarE23.Click += BEliminarE23_Click;
			}
		}
	}

	internal virtual Button BCancelarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE23 != null)
			{
				_BCancelarE23.Click -= BCancelarE23_Click;
			}
			_BCancelarE23 = value;
			if (_BCancelarE23 != null)
			{
				_BCancelarE23.Click += BCancelarE23_Click;
			}
		}
	}

	internal virtual Button BAceptarE23
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE23 != null)
			{
				_BAceptarE23.Click -= BAceptarE23_Click;
			}
			_BAceptarE23 = value;
			if (_BAceptarE23 != null)
			{
				_BAceptarE23.Click += BAceptarE23_Click;
			}
		}
	}

	internal virtual Panel PEle22
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle22 = value;
		}
	}

	internal virtual Button BModificarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE22 != null)
			{
				_BModificarE22.Click -= BModificarE22_Click;
			}
			_BModificarE22 = value;
			if (_BModificarE22 != null)
			{
				_BModificarE22.Click += BModificarE22_Click;
			}
		}
	}

	internal virtual Button BCambiarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE22 != null)
			{
				_BCambiarE22.Click -= BCambiarE22_Click;
			}
			_BCambiarE22 = value;
			if (_BCambiarE22 != null)
			{
				_BCambiarE22.Click += BCambiarE22_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento22
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVElemento22 = value;
		}
	}

	internal virtual Button BCrearE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE22 != null)
			{
				_BCrearE22.Click -= BCrearE22_Click;
			}
			_BCrearE22 = value;
			if (_BCrearE22 != null)
			{
				_BCrearE22.Click += BCrearE22_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento22
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento22 = value;
		}
	}

	internal virtual CheckBox CHBSE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE22 = value;
		}
	}

	internal virtual CheckBox CHBE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE22 = value;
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

	internal virtual TextBox TBIdE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE22 = value;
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

	internal virtual TextBox TBNombreE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE22 = value;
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

	internal virtual TextBox TBCodigoE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE22 = value;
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

	internal virtual TextBox TBElemento22
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento22 = value;
		}
	}

	internal virtual Button BListarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE22 != null)
			{
				_BListarE22.Click -= BListarE21_Click;
			}
			_BListarE22 = value;
			if (_BListarE22 != null)
			{
				_BListarE22.Click += BListarE21_Click;
			}
		}
	}

	internal virtual Button BEliminarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE22 != null)
			{
				_BEliminarE22.Click -= BEliminarE22_Click;
			}
			_BEliminarE22 = value;
			if (_BEliminarE22 != null)
			{
				_BEliminarE22.Click += BEliminarE22_Click;
			}
		}
	}

	internal virtual Button BCancelarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE22 != null)
			{
				_BCancelarE22.Click -= BCancelarE22_Click;
			}
			_BCancelarE22 = value;
			if (_BCancelarE22 != null)
			{
				_BCancelarE22.Click += BCancelarE22_Click;
			}
		}
	}

	internal virtual Button BAceptarE22
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE22 != null)
			{
				_BAceptarE22.Click -= BAceptarE22_Click;
			}
			_BAceptarE22 = value;
			if (_BAceptarE22 != null)
			{
				_BAceptarE22.Click += BAceptarE22_Click;
			}
		}
	}

	internal virtual Panel PEle21
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle21 = value;
		}
	}

	internal virtual Button BModificarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE21 != null)
			{
				_BModificarE21.Click -= BModificarE21_Click;
			}
			_BModificarE21 = value;
			if (_BModificarE21 != null)
			{
				_BModificarE21.Click += BModificarE21_Click;
			}
		}
	}

	internal virtual Button BCambiarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE21 != null)
			{
				_BCambiarE21.Click -= BCambiarE21_Click;
			}
			_BCambiarE21 = value;
			if (_BCambiarE21 != null)
			{
				_BCambiarE21.Click += BCambiarE21_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento21
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVElemento21 = value;
		}
	}

	internal virtual Button BCrearE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE21 != null)
			{
				_BCrearE21.Click -= BCrearE21_Click;
			}
			_BCrearE21 = value;
			if (_BCrearE21 != null)
			{
				_BCrearE21.Click += BCrearE21_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento21 = value;
		}
	}

	internal virtual CheckBox CHBSE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE21 = value;
		}
	}

	internal virtual CheckBox CHBE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE21 = value;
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

	internal virtual TextBox TBIdE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE21 = value;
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

	internal virtual TextBox TBNombreE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE21 = value;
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

	internal virtual TextBox TBCodigoE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE21 = value;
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

	internal virtual TextBox TBElemento21
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento21 = value;
		}
	}

	internal virtual Button BListarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE21 != null)
			{
				_BListarE21.Click -= BListarE21_Click;
			}
			_BListarE21 = value;
			if (_BListarE21 != null)
			{
				_BListarE21.Click += BListarE21_Click;
			}
		}
	}

	internal virtual Button BEliminarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE21 != null)
			{
				_BEliminarE21.Click -= BEliminarE21_Click;
			}
			_BEliminarE21 = value;
			if (_BEliminarE21 != null)
			{
				_BEliminarE21.Click += BEliminarE21_Click;
			}
		}
	}

	internal virtual Button BCancelarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE21 != null)
			{
				_BCancelarE21.Click -= BCancelarE21_Click;
			}
			_BCancelarE21 = value;
			if (_BCancelarE21 != null)
			{
				_BCancelarE21.Click += BCancelarE21_Click;
			}
		}
	}

	internal virtual Button BAceptarE21
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE21 != null)
			{
				_BAceptarE21.Click -= BAceptarE21_Click;
			}
			_BAceptarE21 = value;
			if (_BAceptarE21 != null)
			{
				_BAceptarE21.Click += BAceptarE21_Click;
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

	[DebuggerNonUserCode]
	public Menu64_DefinicionesdeCostos()
	{
		Load += DefinicionesCos_Load;
		Activated += DefinCos_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu64_DefinicionesdeCostos));
		this.PEle23 = new System.Windows.Forms.Panel();
		this._BModificarE23 = new System.Windows.Forms.Button();
		this._BModificarE23.Click += new System.EventHandler(this.BModificarE23_Click);
		this._BCambiarE23 = new System.Windows.Forms.Button();
		this._BCambiarE23.Click += new System.EventHandler(this.BCambiarE23_Click);
		this.DGVElemento23 = new System.Windows.Forms.DataGridView();
		this._BCrearE23 = new System.Windows.Forms.Button();
		this._BCrearE23.Click += new System.EventHandler(this.BCrearE23_Click);
		this.GBElemento23 = new System.Windows.Forms.GroupBox();
		this.CHBSE23 = new System.Windows.Forms.CheckBox();
		this.CHBE23 = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBIdE23 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBNombreE23 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.TBCodigoE23 = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.TBElemento23 = new System.Windows.Forms.TextBox();
		this._BListarE23 = new System.Windows.Forms.Button();
		this._BListarE23.Click += new System.EventHandler(this.BListarE21_Click);
		this._BEliminarE23 = new System.Windows.Forms.Button();
		this._BEliminarE23.Click += new System.EventHandler(this.BEliminarE23_Click);
		this._BCancelarE23 = new System.Windows.Forms.Button();
		this._BCancelarE23.Click += new System.EventHandler(this.BCancelarE23_Click);
		this._BAceptarE23 = new System.Windows.Forms.Button();
		this._BAceptarE23.Click += new System.EventHandler(this.BAceptarE23_Click);
		this.PEle22 = new System.Windows.Forms.Panel();
		this._BModificarE22 = new System.Windows.Forms.Button();
		this._BModificarE22.Click += new System.EventHandler(this.BModificarE22_Click);
		this._BCambiarE22 = new System.Windows.Forms.Button();
		this._BCambiarE22.Click += new System.EventHandler(this.BCambiarE22_Click);
		this.DGVElemento22 = new System.Windows.Forms.DataGridView();
		this._BCrearE22 = new System.Windows.Forms.Button();
		this._BCrearE22.Click += new System.EventHandler(this.BCrearE22_Click);
		this.GBElemento22 = new System.Windows.Forms.GroupBox();
		this.CHBSE22 = new System.Windows.Forms.CheckBox();
		this.CHBE22 = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBIdE22 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBNombreE22 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigoE22 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBElemento22 = new System.Windows.Forms.TextBox();
		this._BListarE22 = new System.Windows.Forms.Button();
		this._BListarE22.Click += new System.EventHandler(this.BListarE21_Click);
		this._BEliminarE22 = new System.Windows.Forms.Button();
		this._BEliminarE22.Click += new System.EventHandler(this.BEliminarE22_Click);
		this._BCancelarE22 = new System.Windows.Forms.Button();
		this._BCancelarE22.Click += new System.EventHandler(this.BCancelarE22_Click);
		this._BAceptarE22 = new System.Windows.Forms.Button();
		this._BAceptarE22.Click += new System.EventHandler(this.BAceptarE22_Click);
		this.PEle21 = new System.Windows.Forms.Panel();
		this._BModificarE21 = new System.Windows.Forms.Button();
		this._BModificarE21.Click += new System.EventHandler(this.BModificarE21_Click);
		this._BCambiarE21 = new System.Windows.Forms.Button();
		this._BCambiarE21.Click += new System.EventHandler(this.BCambiarE21_Click);
		this.DGVElemento21 = new System.Windows.Forms.DataGridView();
		this._BCrearE21 = new System.Windows.Forms.Button();
		this._BCrearE21.Click += new System.EventHandler(this.BCrearE21_Click);
		this.GBElemento21 = new System.Windows.Forms.GroupBox();
		this.CHBSE21 = new System.Windows.Forms.CheckBox();
		this.CHBE21 = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBIdE21 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBNombreE21 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBCodigoE21 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBElemento21 = new System.Windows.Forms.TextBox();
		this._BListarE21 = new System.Windows.Forms.Button();
		this._BListarE21.Click += new System.EventHandler(this.BListarE21_Click);
		this._BEliminarE21 = new System.Windows.Forms.Button();
		this._BEliminarE21.Click += new System.EventHandler(this.BEliminarE21_Click);
		this._BCancelarE21 = new System.Windows.Forms.Button();
		this._BCancelarE21.Click += new System.EventHandler(this.BCancelarE21_Click);
		this._BAceptarE21 = new System.Windows.Forms.Button();
		this._BAceptarE21.Click += new System.EventHandler(this.BAceptarE21_Click);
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
		this._TSMIListados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIListados.Click += new System.EventHandler(this.TSMIListados_Click);
		this.PEle23.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento23).BeginInit();
		this.GBElemento23.SuspendLayout();
		this.PEle22.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento22).BeginInit();
		this.GBElemento22.SuspendLayout();
		this.PEle21.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento21).BeginInit();
		this.GBElemento21.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.PEle23.BackColor = System.Drawing.Color.Transparent;
		this.PEle23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle23.Controls.Add(this._BModificarE23);
		this.PEle23.Controls.Add(this._BCambiarE23);
		this.PEle23.Controls.Add(this.DGVElemento23);
		this.PEle23.Controls.Add(this._BCrearE23);
		this.PEle23.Controls.Add(this.GBElemento23);
		this.PEle23.Controls.Add(this.Label12);
		this.PEle23.Controls.Add(this.TBElemento23);
		this.PEle23.Controls.Add(this._BListarE23);
		this.PEle23.Controls.Add(this._BEliminarE23);
		this.PEle23.Controls.Add(this._BCancelarE23);
		this.PEle23.Controls.Add(this._BAceptarE23);
		System.Windows.Forms.Panel pEle = this.PEle23;
		System.Drawing.Point location = new System.Drawing.Point(678, 204);
		pEle.Location = location;
		this.PEle23.Name = "PEle23";
		System.Windows.Forms.Panel pEle2 = this.PEle23;
		System.Drawing.Size size = new System.Drawing.Size(309, 295);
		pEle2.Size = size;
		this.PEle23.TabIndex = 52;
		System.Windows.Forms.Button bModificarE = this._BModificarE23;
		location = new System.Drawing.Point(84, 265);
		bModificarE.Location = location;
		this._BModificarE23.Name = "BModificarE23";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE23;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE23.TabIndex = 61;
		this._BModificarE23.Text = "Modificar";
		this._BModificarE23.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE = this._BCambiarE23;
		location = new System.Drawing.Point(230, 6);
		bCambiarE.Location = location;
		this._BCambiarE23.Name = "BCambiarE23";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE23;
		size = new System.Drawing.Size(67, 24);
		bCambiarE2.Size = size;
		this._BCambiarE23.TabIndex = 60;
		this._BCambiarE23.Text = "Cambiar";
		this._BCambiarE23.UseVisualStyleBackColor = true;
		this.DGVElemento23.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this.DGVElemento23;
		location = new System.Drawing.Point(11, 129);
		dGVElemento.Location = location;
		this.DGVElemento23.Name = "DGVElemento23";
		this.DGVElemento23.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVElemento2 = this.DGVElemento23;
		size = new System.Drawing.Size(285, 130);
		dGVElemento2.Size = size;
		this.DGVElemento23.TabIndex = 59;
		System.Windows.Forms.Button bCrearE = this._BCrearE23;
		location = new System.Drawing.Point(11, 265);
		bCrearE.Location = location;
		this._BCrearE23.Name = "BCrearE23";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE23;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE23.TabIndex = 58;
		this._BCrearE23.Text = "Crear";
		this._BCrearE23.UseVisualStyleBackColor = true;
		this.GBElemento23.Controls.Add(this.CHBSE23);
		this.GBElemento23.Controls.Add(this.CHBE23);
		this.GBElemento23.Controls.Add(this.Label9);
		this.GBElemento23.Controls.Add(this.TBIdE23);
		this.GBElemento23.Controls.Add(this.Label10);
		this.GBElemento23.Controls.Add(this.TBNombreE23);
		this.GBElemento23.Controls.Add(this.Label11);
		this.GBElemento23.Controls.Add(this.TBCodigoE23);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento23;
		location = new System.Drawing.Point(11, 29);
		gBElemento.Location = location;
		this.GBElemento23.Name = "GBElemento23";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento23;
		size = new System.Drawing.Size(285, 94);
		gBElemento2.Size = size;
		this.GBElemento23.TabIndex = 55;
		this.GBElemento23.TabStop = false;
		this.CHBSE23.AutoSize = true;
		this.CHBSE23.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE = this.CHBSE23;
		location = new System.Drawing.Point(204, 68);
		cHBSE.Location = location;
		this.CHBSE23.Name = "CHBSE23";
		System.Windows.Forms.CheckBox cHBSE2 = this.CHBSE23;
		size = new System.Drawing.Size(68, 17);
		cHBSE2.Size = size;
		this.CHBSE23.TabIndex = 63;
		this.CHBSE23.Text = "Selecto";
		this.CHBSE23.UseVisualStyleBackColor = true;
		this.CHBE23.AutoSize = true;
		this.CHBE23.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE = this.CHBE23;
		location = new System.Drawing.Point(190, 18);
		cHBE.Location = location;
		this.CHBE23.Name = "CHBE23";
		System.Windows.Forms.CheckBox cHBE2 = this.CHBE23;
		size = new System.Drawing.Size(82, 17);
		cHBE2.Size = size;
		this.CHBE23.TabIndex = 62;
		this.CHBE23.Text = "Habilitado";
		this.CHBE23.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label = this.Label9;
		location = new System.Drawing.Point(11, 69);
		label.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label2 = this.Label9;
		size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label9.TabIndex = 60;
		this.Label9.Text = "Id/Desc.";
		this.TBIdE23.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE = this.TBIdE23;
		location = new System.Drawing.Point(75, 65);
		tBIdE.Location = location;
		this.TBIdE23.MaxLength = 25;
		this.TBIdE23.Name = "TBIdE23";
		this.TBIdE23.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE2 = this.TBIdE23;
		size = new System.Drawing.Size(123, 23);
		tBIdE2.Size = size;
		this.TBIdE23.TabIndex = 59;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label10;
		location = new System.Drawing.Point(11, 44);
		label3.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label4 = this.Label10;
		size = new System.Drawing.Size(52, 13);
		label4.Size = size;
		this.Label10.TabIndex = 58;
		this.Label10.Text = "Nombre";
		this.TBNombreE23.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE = this.TBNombreE23;
		location = new System.Drawing.Point(75, 40);
		tBNombreE.Location = location;
		this.TBNombreE23.MaxLength = 50;
		this.TBNombreE23.Name = "TBNombreE23";
		this.TBNombreE23.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE2 = this.TBNombreE23;
		size = new System.Drawing.Size(197, 23);
		tBNombreE2.Size = size;
		this.TBNombreE23.TabIndex = 57;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label11;
		location = new System.Drawing.Point(11, 19);
		label5.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label6 = this.Label11;
		size = new System.Drawing.Size(47, 13);
		label6.Size = size;
		this.Label11.TabIndex = 56;
		this.Label11.Text = "Código";
		this.TBCodigoE23.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE23;
		location = new System.Drawing.Point(75, 15);
		tBCodigoE.Location = location;
		this.TBCodigoE23.MaxLength = 5;
		this.TBCodigoE23.Name = "TBCodigoE23";
		this.TBCodigoE23.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE23;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE23.TabIndex = 55;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label12;
		location = new System.Drawing.Point(6, 10);
		label7.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label8 = this.Label12;
		size = new System.Drawing.Size(60, 13);
		label8.Size = size;
		this.Label12.TabIndex = 54;
		this.Label12.Text = "Elemento";
		this.TBElemento23.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento = this.TBElemento23;
		location = new System.Drawing.Point(70, 6);
		tBElemento.Location = location;
		this.TBElemento23.MaxLength = 50;
		this.TBElemento23.Name = "TBElemento23";
		this.TBElemento23.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento2 = this.TBElemento23;
		size = new System.Drawing.Size(151, 23);
		tBElemento2.Size = size;
		this.TBElemento23.TabIndex = 53;
		System.Windows.Forms.Button bListarE = this._BListarE23;
		location = new System.Drawing.Point(230, 265);
		bListarE.Location = location;
		this._BListarE23.Name = "BListarE23";
		System.Windows.Forms.Button bListarE2 = this._BListarE23;
		size = new System.Drawing.Size(67, 24);
		bListarE2.Size = size;
		this._BListarE23.TabIndex = 63;
		this._BListarE23.Text = "Listar";
		this._BListarE23.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE23;
		location = new System.Drawing.Point(157, 265);
		bEliminarE.Location = location;
		this._BEliminarE23.Name = "BEliminarE23";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE23;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE23.TabIndex = 62;
		this._BEliminarE23.Text = "Eliminar";
		this._BEliminarE23.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE23;
		location = new System.Drawing.Point(230, 265);
		bCancelarE.Location = location;
		this._BCancelarE23.Name = "BCancelarE23";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE23;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE23.TabIndex = 57;
		this._BCancelarE23.Text = "Cancelar";
		this._BCancelarE23.UseVisualStyleBackColor = true;
		this._BCancelarE23.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE23;
		location = new System.Drawing.Point(157, 265);
		bAceptarE.Location = location;
		this._BAceptarE23.Name = "BAceptarE23";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE23;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE23.TabIndex = 56;
		this._BAceptarE23.Text = "Aceptar";
		this._BAceptarE23.UseVisualStyleBackColor = true;
		this._BAceptarE23.Visible = false;
		this.PEle22.BackColor = System.Drawing.Color.Transparent;
		this.PEle22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle22.Controls.Add(this._BModificarE22);
		this.PEle22.Controls.Add(this._BCambiarE22);
		this.PEle22.Controls.Add(this.DGVElemento22);
		this.PEle22.Controls.Add(this._BCrearE22);
		this.PEle22.Controls.Add(this.GBElemento22);
		this.PEle22.Controls.Add(this.Label8);
		this.PEle22.Controls.Add(this.TBElemento22);
		this.PEle22.Controls.Add(this._BListarE22);
		this.PEle22.Controls.Add(this._BEliminarE22);
		this.PEle22.Controls.Add(this._BCancelarE22);
		this.PEle22.Controls.Add(this._BAceptarE22);
		System.Windows.Forms.Panel pEle3 = this.PEle22;
		location = new System.Drawing.Point(351, 234);
		pEle3.Location = location;
		this.PEle22.Name = "PEle22";
		System.Windows.Forms.Panel pEle4 = this.PEle22;
		size = new System.Drawing.Size(309, 295);
		pEle4.Size = size;
		this.PEle22.TabIndex = 51;
		System.Windows.Forms.Button bModificarE3 = this._BModificarE22;
		location = new System.Drawing.Point(84, 265);
		bModificarE3.Location = location;
		this._BModificarE22.Name = "BModificarE22";
		System.Windows.Forms.Button bModificarE4 = this._BModificarE22;
		size = new System.Drawing.Size(67, 24);
		bModificarE4.Size = size;
		this._BModificarE22.TabIndex = 61;
		this._BModificarE22.Text = "Modificar";
		this._BModificarE22.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE3 = this._BCambiarE22;
		location = new System.Drawing.Point(230, 6);
		bCambiarE3.Location = location;
		this._BCambiarE22.Name = "BCambiarE22";
		System.Windows.Forms.Button bCambiarE4 = this._BCambiarE22;
		size = new System.Drawing.Size(67, 24);
		bCambiarE4.Size = size;
		this._BCambiarE22.TabIndex = 60;
		this._BCambiarE22.Text = "Cambiar";
		this._BCambiarE22.UseVisualStyleBackColor = true;
		this.DGVElemento22.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento3 = this.DGVElemento22;
		location = new System.Drawing.Point(11, 129);
		dGVElemento3.Location = location;
		this.DGVElemento22.Name = "DGVElemento22";
		this.DGVElemento22.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVElemento4 = this.DGVElemento22;
		size = new System.Drawing.Size(285, 130);
		dGVElemento4.Size = size;
		this.DGVElemento22.TabIndex = 59;
		System.Windows.Forms.Button bCrearE3 = this._BCrearE22;
		location = new System.Drawing.Point(11, 265);
		bCrearE3.Location = location;
		this._BCrearE22.Name = "BCrearE22";
		System.Windows.Forms.Button bCrearE4 = this._BCrearE22;
		size = new System.Drawing.Size(67, 24);
		bCrearE4.Size = size;
		this._BCrearE22.TabIndex = 58;
		this._BCrearE22.Text = "Crear";
		this._BCrearE22.UseVisualStyleBackColor = true;
		this.GBElemento22.Controls.Add(this.CHBSE22);
		this.GBElemento22.Controls.Add(this.CHBE22);
		this.GBElemento22.Controls.Add(this.Label4);
		this.GBElemento22.Controls.Add(this.TBIdE22);
		this.GBElemento22.Controls.Add(this.Label5);
		this.GBElemento22.Controls.Add(this.TBNombreE22);
		this.GBElemento22.Controls.Add(this.Label7);
		this.GBElemento22.Controls.Add(this.TBCodigoE22);
		System.Windows.Forms.GroupBox gBElemento3 = this.GBElemento22;
		location = new System.Drawing.Point(11, 29);
		gBElemento3.Location = location;
		this.GBElemento22.Name = "GBElemento22";
		System.Windows.Forms.GroupBox gBElemento4 = this.GBElemento22;
		size = new System.Drawing.Size(285, 94);
		gBElemento4.Size = size;
		this.GBElemento22.TabIndex = 55;
		this.GBElemento22.TabStop = false;
		this.CHBSE22.AutoSize = true;
		this.CHBSE22.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE3 = this.CHBSE22;
		location = new System.Drawing.Point(204, 68);
		cHBSE3.Location = location;
		this.CHBSE22.Name = "CHBSE22";
		System.Windows.Forms.CheckBox cHBSE4 = this.CHBSE22;
		size = new System.Drawing.Size(68, 17);
		cHBSE4.Size = size;
		this.CHBSE22.TabIndex = 63;
		this.CHBSE22.Text = "Selecto";
		this.CHBSE22.UseVisualStyleBackColor = true;
		this.CHBE22.AutoSize = true;
		this.CHBE22.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE3 = this.CHBE22;
		location = new System.Drawing.Point(190, 18);
		cHBE3.Location = location;
		this.CHBE22.Name = "CHBE22";
		System.Windows.Forms.CheckBox cHBE4 = this.CHBE22;
		size = new System.Drawing.Size(82, 17);
		cHBE4.Size = size;
		this.CHBE22.TabIndex = 62;
		this.CHBE22.Text = "Habilitado";
		this.CHBE22.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(11, 69);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(56, 13);
		label10.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Id/Desc.";
		this.TBIdE22.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE22.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE3 = this.TBIdE22;
		location = new System.Drawing.Point(75, 65);
		tBIdE3.Location = location;
		this.TBIdE22.MaxLength = 25;
		this.TBIdE22.Name = "TBIdE22";
		this.TBIdE22.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE4 = this.TBIdE22;
		size = new System.Drawing.Size(123, 23);
		tBIdE4.Size = size;
		this.TBIdE22.TabIndex = 59;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(11, 44);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label5.TabIndex = 58;
		this.Label5.Text = "Nombre";
		this.TBNombreE22.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE22.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE3 = this.TBNombreE22;
		location = new System.Drawing.Point(75, 40);
		tBNombreE3.Location = location;
		this.TBNombreE22.MaxLength = 50;
		this.TBNombreE22.Name = "TBNombreE22";
		this.TBNombreE22.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE4 = this.TBNombreE22;
		size = new System.Drawing.Size(197, 23);
		tBNombreE4.Size = size;
		this.TBNombreE22.TabIndex = 57;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(11, 19);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label14.Size = size;
		this.Label7.TabIndex = 56;
		this.Label7.Text = "Código";
		this.TBCodigoE22.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE22.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE3 = this.TBCodigoE22;
		location = new System.Drawing.Point(75, 15);
		tBCodigoE3.Location = location;
		this.TBCodigoE22.MaxLength = 5;
		this.TBCodigoE22.Name = "TBCodigoE22";
		this.TBCodigoE22.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE4 = this.TBCodigoE22;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE4.Size = size;
		this.TBCodigoE22.TabIndex = 55;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(6, 10);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(60, 13);
		label16.Size = size;
		this.Label8.TabIndex = 54;
		this.Label8.Text = "Elemento";
		this.TBElemento22.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento22.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento3 = this.TBElemento22;
		location = new System.Drawing.Point(70, 6);
		tBElemento3.Location = location;
		this.TBElemento22.MaxLength = 50;
		this.TBElemento22.Name = "TBElemento22";
		this.TBElemento22.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento4 = this.TBElemento22;
		size = new System.Drawing.Size(151, 23);
		tBElemento4.Size = size;
		this.TBElemento22.TabIndex = 53;
		System.Windows.Forms.Button bListarE3 = this._BListarE22;
		location = new System.Drawing.Point(229, 265);
		bListarE3.Location = location;
		this._BListarE22.Name = "BListarE22";
		System.Windows.Forms.Button bListarE4 = this._BListarE22;
		size = new System.Drawing.Size(67, 24);
		bListarE4.Size = size;
		this._BListarE22.TabIndex = 63;
		this._BListarE22.Text = "Listar";
		this._BListarE22.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE3 = this._BEliminarE22;
		location = new System.Drawing.Point(158, 265);
		bEliminarE3.Location = location;
		this._BEliminarE22.Name = "BEliminarE22";
		System.Windows.Forms.Button bEliminarE4 = this._BEliminarE22;
		size = new System.Drawing.Size(67, 24);
		bEliminarE4.Size = size;
		this._BEliminarE22.TabIndex = 62;
		this._BEliminarE22.Text = "Eliminar";
		this._BEliminarE22.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE3 = this._BCancelarE22;
		location = new System.Drawing.Point(230, 265);
		bCancelarE3.Location = location;
		this._BCancelarE22.Name = "BCancelarE22";
		System.Windows.Forms.Button bCancelarE4 = this._BCancelarE22;
		size = new System.Drawing.Size(67, 24);
		bCancelarE4.Size = size;
		this._BCancelarE22.TabIndex = 57;
		this._BCancelarE22.Text = "Cancelar";
		this._BCancelarE22.UseVisualStyleBackColor = true;
		this._BCancelarE22.Visible = false;
		System.Windows.Forms.Button bAceptarE3 = this._BAceptarE22;
		location = new System.Drawing.Point(157, 265);
		bAceptarE3.Location = location;
		this._BAceptarE22.Name = "BAceptarE22";
		System.Windows.Forms.Button bAceptarE4 = this._BAceptarE22;
		size = new System.Drawing.Size(67, 24);
		bAceptarE4.Size = size;
		this._BAceptarE22.TabIndex = 56;
		this._BAceptarE22.Text = "Aceptar";
		this._BAceptarE22.UseVisualStyleBackColor = true;
		this._BAceptarE22.Visible = false;
		this.PEle21.BackColor = System.Drawing.Color.Transparent;
		this.PEle21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle21.Controls.Add(this._BModificarE21);
		this.PEle21.Controls.Add(this._BCambiarE21);
		this.PEle21.Controls.Add(this.DGVElemento21);
		this.PEle21.Controls.Add(this._BCrearE21);
		this.PEle21.Controls.Add(this.GBElemento21);
		this.PEle21.Controls.Add(this.Label6);
		this.PEle21.Controls.Add(this.TBElemento21);
		this.PEle21.Controls.Add(this._BListarE21);
		this.PEle21.Controls.Add(this._BEliminarE21);
		this.PEle21.Controls.Add(this._BCancelarE21);
		this.PEle21.Controls.Add(this._BAceptarE21);
		System.Windows.Forms.Panel pEle5 = this.PEle21;
		location = new System.Drawing.Point(22, 204);
		pEle5.Location = location;
		this.PEle21.Name = "PEle21";
		System.Windows.Forms.Panel pEle6 = this.PEle21;
		size = new System.Drawing.Size(309, 295);
		pEle6.Size = size;
		this.PEle21.TabIndex = 50;
		System.Windows.Forms.Button bModificarE5 = this._BModificarE21;
		location = new System.Drawing.Point(84, 265);
		bModificarE5.Location = location;
		this._BModificarE21.Name = "BModificarE21";
		System.Windows.Forms.Button bModificarE6 = this._BModificarE21;
		size = new System.Drawing.Size(67, 24);
		bModificarE6.Size = size;
		this._BModificarE21.TabIndex = 61;
		this._BModificarE21.Text = "Modificar";
		this._BModificarE21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCambiarE5 = this._BCambiarE21;
		location = new System.Drawing.Point(230, 6);
		bCambiarE5.Location = location;
		this._BCambiarE21.Name = "BCambiarE21";
		System.Windows.Forms.Button bCambiarE6 = this._BCambiarE21;
		size = new System.Drawing.Size(67, 24);
		bCambiarE6.Size = size;
		this._BCambiarE21.TabIndex = 60;
		this._BCambiarE21.Text = "Cambiar";
		this._BCambiarE21.UseVisualStyleBackColor = true;
		this.DGVElemento21.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento5 = this.DGVElemento21;
		location = new System.Drawing.Point(11, 129);
		dGVElemento5.Location = location;
		this.DGVElemento21.Name = "DGVElemento21";
		this.DGVElemento21.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVElemento6 = this.DGVElemento21;
		size = new System.Drawing.Size(285, 130);
		dGVElemento6.Size = size;
		this.DGVElemento21.TabIndex = 59;
		System.Windows.Forms.Button bCrearE5 = this._BCrearE21;
		location = new System.Drawing.Point(11, 265);
		bCrearE5.Location = location;
		this._BCrearE21.Name = "BCrearE21";
		System.Windows.Forms.Button bCrearE6 = this._BCrearE21;
		size = new System.Drawing.Size(67, 24);
		bCrearE6.Size = size;
		this._BCrearE21.TabIndex = 58;
		this._BCrearE21.Text = "Crear";
		this._BCrearE21.UseVisualStyleBackColor = true;
		this.GBElemento21.Controls.Add(this.CHBSE21);
		this.GBElemento21.Controls.Add(this.CHBE21);
		this.GBElemento21.Controls.Add(this.Label3);
		this.GBElemento21.Controls.Add(this.TBIdE21);
		this.GBElemento21.Controls.Add(this.Label2);
		this.GBElemento21.Controls.Add(this.TBNombreE21);
		this.GBElemento21.Controls.Add(this.Label1);
		this.GBElemento21.Controls.Add(this.TBCodigoE21);
		System.Windows.Forms.GroupBox gBElemento5 = this.GBElemento21;
		location = new System.Drawing.Point(11, 29);
		gBElemento5.Location = location;
		this.GBElemento21.Name = "GBElemento21";
		System.Windows.Forms.GroupBox gBElemento6 = this.GBElemento21;
		size = new System.Drawing.Size(285, 94);
		gBElemento6.Size = size;
		this.GBElemento21.TabIndex = 55;
		this.GBElemento21.TabStop = false;
		this.CHBSE21.AutoSize = true;
		this.CHBSE21.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE5 = this.CHBSE21;
		location = new System.Drawing.Point(204, 68);
		cHBSE5.Location = location;
		this.CHBSE21.Name = "CHBSE21";
		System.Windows.Forms.CheckBox cHBSE6 = this.CHBSE21;
		size = new System.Drawing.Size(68, 17);
		cHBSE6.Size = size;
		this.CHBSE21.TabIndex = 63;
		this.CHBSE21.Text = "Selecto";
		this.CHBSE21.UseVisualStyleBackColor = true;
		this.CHBE21.AutoSize = true;
		this.CHBE21.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE5 = this.CHBE21;
		location = new System.Drawing.Point(190, 18);
		cHBE5.Location = location;
		this.CHBE21.Name = "CHBE21";
		System.Windows.Forms.CheckBox cHBE6 = this.CHBE21;
		size = new System.Drawing.Size(82, 17);
		cHBE6.Size = size;
		this.CHBE21.TabIndex = 62;
		this.CHBE21.Text = "Habilitado";
		this.CHBE21.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(11, 69);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label18.Size = size;
		this.Label3.TabIndex = 60;
		this.Label3.Text = "Id/Desc.";
		this.TBIdE21.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE5 = this.TBIdE21;
		location = new System.Drawing.Point(75, 65);
		tBIdE5.Location = location;
		this.TBIdE21.MaxLength = 25;
		this.TBIdE21.Name = "TBIdE21";
		this.TBIdE21.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE6 = this.TBIdE21;
		size = new System.Drawing.Size(123, 23);
		tBIdE6.Size = size;
		this.TBIdE21.TabIndex = 59;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(11, 44);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label20.Size = size;
		this.Label2.TabIndex = 58;
		this.Label2.Text = "Nombre";
		this.TBNombreE21.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE5 = this.TBNombreE21;
		location = new System.Drawing.Point(75, 40);
		tBNombreE5.Location = location;
		this.TBNombreE21.MaxLength = 50;
		this.TBNombreE21.Name = "TBNombreE21";
		this.TBNombreE21.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE6 = this.TBNombreE21;
		size = new System.Drawing.Size(197, 23);
		tBNombreE6.Size = size;
		this.TBNombreE21.TabIndex = 57;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(11, 19);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label22.Size = size;
		this.Label1.TabIndex = 56;
		this.Label1.Text = "Código";
		this.TBCodigoE21.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE5 = this.TBCodigoE21;
		location = new System.Drawing.Point(75, 15);
		tBCodigoE5.Location = location;
		this.TBCodigoE21.MaxLength = 5;
		this.TBCodigoE21.Name = "TBCodigoE21";
		this.TBCodigoE21.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE6 = this.TBCodigoE21;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE6.Size = size;
		this.TBCodigoE21.TabIndex = 55;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(6, 10);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(60, 13);
		label24.Size = size;
		this.Label6.TabIndex = 54;
		this.Label6.Text = "Elemento";
		this.TBElemento21.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento5 = this.TBElemento21;
		location = new System.Drawing.Point(70, 6);
		tBElemento5.Location = location;
		this.TBElemento21.MaxLength = 50;
		this.TBElemento21.Name = "TBElemento21";
		this.TBElemento21.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento6 = this.TBElemento21;
		size = new System.Drawing.Size(151, 23);
		tBElemento6.Size = size;
		this.TBElemento21.TabIndex = 53;
		System.Windows.Forms.Button bListarE5 = this._BListarE21;
		location = new System.Drawing.Point(229, 265);
		bListarE5.Location = location;
		this._BListarE21.Name = "BListarE21";
		System.Windows.Forms.Button bListarE6 = this._BListarE21;
		size = new System.Drawing.Size(67, 24);
		bListarE6.Size = size;
		this._BListarE21.TabIndex = 63;
		this._BListarE21.Text = "Listar";
		this._BListarE21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE5 = this._BEliminarE21;
		location = new System.Drawing.Point(157, 265);
		bEliminarE5.Location = location;
		this._BEliminarE21.Name = "BEliminarE21";
		System.Windows.Forms.Button bEliminarE6 = this._BEliminarE21;
		size = new System.Drawing.Size(67, 24);
		bEliminarE6.Size = size;
		this._BEliminarE21.TabIndex = 62;
		this._BEliminarE21.Text = "Eliminar";
		this._BEliminarE21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE5 = this._BCancelarE21;
		location = new System.Drawing.Point(230, 265);
		bCancelarE5.Location = location;
		this._BCancelarE21.Name = "BCancelarE21";
		System.Windows.Forms.Button bCancelarE6 = this._BCancelarE21;
		size = new System.Drawing.Size(67, 24);
		bCancelarE6.Size = size;
		this._BCancelarE21.TabIndex = 57;
		this._BCancelarE21.Text = "Cancelar";
		this._BCancelarE21.UseVisualStyleBackColor = true;
		this._BCancelarE21.Visible = false;
		System.Windows.Forms.Button bAceptarE5 = this._BAceptarE21;
		location = new System.Drawing.Point(157, 265);
		bAceptarE5.Location = location;
		this._BAceptarE21.Name = "BAceptarE21";
		System.Windows.Forms.Button bAceptarE6 = this._BAceptarE21;
		size = new System.Drawing.Size(67, 24);
		bAceptarE6.Size = size;
		this._BAceptarE21.TabIndex = 56;
		this._BAceptarE21.Text = "Aceptar";
		this._BAceptarE21.UseVisualStyleBackColor = true;
		this._BAceptarE21.Visible = false;
		this.MSPrincipal.Font = new System.Drawing.Font("Kartika", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 27);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 53;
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
		size = new System.Drawing.Size(98, 23);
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
		size = new System.Drawing.Size(124, 23);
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
		size = new System.Drawing.Size(279, 24);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(279, 24);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(279, 24);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(279, 24);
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
		this._TSMICostos.Enabled = false;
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
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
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
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(279, 24);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.PEle23);
		this.Controls.Add(this.PEle22);
		this.Controls.Add(this.PEle21);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu64_DefinicionesdeCostos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definiciones de Elementos de Costos]";
		this.PEle23.ResumeLayout(false);
		this.PEle23.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento23).EndInit();
		this.GBElemento23.ResumeLayout(false);
		this.GBElemento23.PerformLayout();
		this.PEle22.ResumeLayout(false);
		this.PEle22.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento22).EndInit();
		this.GBElemento22.ResumeLayout(false);
		this.GBElemento22.PerformLayout();
		this.PEle21.ResumeLayout(false);
		this.PEle21.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVElemento21).EndInit();
		this.GBElemento21.ResumeLayout(false);
		this.GBElemento21.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DefinicionesCos_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Elementos de Costos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Elementos de Costos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		LeerNombres();
		LeerElemento21();
		LeerElemento22();
		LeerElemento23();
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

	private void DefinCos_Activated(object sender, EventArgs e)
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
			TSMICostos.Enabled = false;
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

	public void FijarColumnas()
	{
		DataGridView dGVElemento = DGVElemento21;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("I/D", "I/D");
		dGVElemento.Columns.Add("hab", "hab");
		dGVElemento.Columns.Add("sel", "sel");
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[1].Width = 150;
		dGVElemento.Columns[2].Width = 50;
		dGVElemento.Columns[3].Visible = false;
		dGVElemento.Columns[4].Visible = false;
		dGVElemento = null;
		DataGridView dGVElemento2 = DGVElemento22;
		dGVElemento2.Columns.Clear();
		dGVElemento2.Columns.Add("Codigo", "Codigo");
		dGVElemento2.Columns.Add("Nombre", "Nombre");
		dGVElemento2.Columns.Add("I/D", "I/D");
		dGVElemento2.Columns.Add("hab", "hab");
		dGVElemento2.Columns.Add("sel", "sel");
		dGVElemento2.Columns[0].Width = 50;
		dGVElemento2.Columns[1].Width = 150;
		dGVElemento2.Columns[2].Width = 50;
		dGVElemento2.Columns[3].Visible = false;
		dGVElemento2.Columns[4].Visible = false;
		dGVElemento2 = null;
		DataGridView dGVElemento3 = DGVElemento23;
		dGVElemento3.Columns.Clear();
		dGVElemento3.Columns.Add("Codigo", "Codigo");
		dGVElemento3.Columns.Add("Nombre", "Nombre");
		dGVElemento3.Columns.Add("I/D", "I/D");
		dGVElemento3.Columns.Add("hab", "hab");
		dGVElemento3.Columns.Add("sel", "sel");
		dGVElemento3.Columns[0].Width = 50;
		dGVElemento3.Columns[1].Width = 150;
		dGVElemento3.Columns[2].Width = 50;
		dGVElemento3.Columns[3].Visible = false;
		dGVElemento3.Columns[4].Visible = false;
		dGVElemento3 = null;
	}

	private void LeerNombres()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'C' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			int num = 21;
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			while (oleDbDataReader.Read())
			{
				if (num == 21)
				{
					TBElemento21.Text = oleDbDataReader["nombre"].ToString();
				}
				if (num == 22)
				{
					TBElemento22.Text = oleDbDataReader["nombre"].ToString();
				}
				if (num == 23)
				{
					TBElemento23.Text = oleDbDataReader["nombre"].ToString();
				}
				num = checked(num + 1);
			}
		}
	}

	public void LeerElemento21()
	{
		DGVElemento21.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 21 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento21.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString());
				}
			}
		}
	}

	public void LeerElemento22()
	{
		DGVElemento22.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 22 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento22.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString());
				}
			}
		}
	}

	public void LeerElemento23()
	{
		DGVElemento23.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 23 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento23.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString());
				}
			}
		}
	}

	private void BCambiarE21_Click(object sender, EventArgs e)
	{
		GBElemento21.Enabled = false;
		DGVElemento21.Enabled = false;
		TBElemento21.ReadOnly = false;
		DesHabilitarBotones21();
		renombrar21 = true;
		TBElemento21.Focus();
	}

	private void BCambiarE22_Click(object sender, EventArgs e)
	{
		GBElemento22.Enabled = false;
		DGVElemento22.Enabled = false;
		TBElemento22.ReadOnly = false;
		DesHabilitarBotones22();
		renombrar22 = true;
		TBElemento22.Focus();
	}

	private void BCambiarE23_Click(object sender, EventArgs e)
	{
		GBElemento23.Enabled = false;
		DGVElemento23.Enabled = false;
		TBElemento23.ReadOnly = false;
		DesHabilitarBotones23();
		renombrar23 = true;
		TBElemento23.Focus();
	}

	private void BCrearE21_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones21();
		renombrar21 = false;
		nuevo21 = true;
		HabilitarTextos21();
		TBCodigoE21.Focus();
	}

	private void BCrearE22_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones22();
		renombrar22 = false;
		nuevo22 = true;
		HabilitarTextos22();
		TBCodigoE22.Focus();
	}

	private void BCrearE23_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones23();
		renombrar23 = false;
		nuevo23 = true;
		HabilitarTextos23();
		TBCodigoE23.Focus();
	}

	private void BModificarE21_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones21();
		nuevo21 = false;
		HabilitarTextos21();
		TBCodigoE21.Text = Conversions.ToString(DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[0].Value);
		TBNombreE21.Text = Conversions.ToString(DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[1].Value);
		TBIdE21.Text = Conversions.ToString(DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE21.Checked = true;
		}
		else
		{
			CHBE21.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE21.Checked = true;
		}
		else
		{
			CHBSE21.Checked = false;
		}
		TBNombreE21.Focus();
	}

	private void BModificarE22_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones22();
		nuevo22 = false;
		HabilitarTextos22();
		TBCodigoE22.Text = Conversions.ToString(DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[0].Value);
		TBNombreE22.Text = Conversions.ToString(DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[1].Value);
		TBIdE22.Text = Conversions.ToString(DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE22.Checked = true;
		}
		else
		{
			CHBE22.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE22.Checked = true;
		}
		else
		{
			CHBSE22.Checked = false;
		}
		TBNombreE22.Focus();
	}

	private void BModificarE23_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones23();
		nuevo23 = false;
		HabilitarTextos23();
		TBCodigoE23.Text = Conversions.ToString(DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[0].Value);
		TBNombreE23.Text = Conversions.ToString(DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[1].Value);
		TBIdE23.Text = Conversions.ToString(DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE23.Checked = true;
		}
		else
		{
			CHBE23.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE23.Checked = true;
		}
		else
		{
			CHBSE23.Checked = false;
		}
		TBNombreE23.Focus();
	}

	private void BAceptarE21_Click(object sender, EventArgs e)
	{
		if (renombrar21)
		{
			if (Operators.CompareString(TBElemento21.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento21.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento21.Text + "' WHERE numero= 21";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo21 & (Operators.CompareString(TBCodigoE21.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE21.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE21.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE21.Focus();
				return;
			}
			if (nuevo21 & ExisteElemento(21, TBCodigoE21.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE21.Focus();
				return;
			}
			int num = 0;
			int num2 = 0;
			if (CHBE21.Checked)
			{
				num = 1;
			}
			if (CHBSE21.Checked)
			{
				num2 = 1;
			}
			string cmdText2 = ((!nuevo21) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE21.Text + "', compacto= '" + TBIdE21.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + " WHERE numero= 21 AND codigo= '" + TBCodigoE21.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) VALUES (21, '" + TBCodigoE21.Text + "', '" + TBNombreE21.Text + "', '', '" + TBIdE21.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")"));
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LimpiarTextos21();
			LeerElemento21();
			DesHabilitarTextos21();
		}
		GBElemento21.Enabled = true;
		DGVElemento21.Enabled = true;
		TBElemento21.ReadOnly = true;
		HabilitarBotones21();
		renombrar21 = false;
	}

	private void BAceptarE22_Click(object sender, EventArgs e)
	{
		if (renombrar22)
		{
			if (Operators.CompareString(TBElemento22.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento22.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento22.Text + "' WHERE numero= 22";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo22 & (Operators.CompareString(TBCodigoE22.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE22.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE22.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE22.Focus();
				return;
			}
			if (nuevo22 & ExisteElemento(22, TBCodigoE22.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE22.Focus();
				return;
			}
			int num = 0;
			int num2 = 0;
			if (CHBE22.Checked)
			{
				num = 1;
			}
			if (CHBSE22.Checked)
			{
				num2 = 1;
			}
			string cmdText2 = ((!nuevo22) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE22.Text + "', compacto= '" + TBIdE22.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + " WHERE numero= 22 AND codigo= '" + TBCodigoE22.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) VALUES (22, '" + TBCodigoE22.Text + "', '" + TBNombreE22.Text + "', '', '" + TBIdE22.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")"));
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LimpiarTextos22();
			LeerElemento22();
			DesHabilitarTextos22();
		}
		GBElemento22.Enabled = true;
		DGVElemento22.Enabled = true;
		TBElemento22.ReadOnly = true;
		HabilitarBotones22();
		renombrar22 = false;
	}

	private void BAceptarE23_Click(object sender, EventArgs e)
	{
		if (renombrar23)
		{
			if (Operators.CompareString(TBElemento23.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento23.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento23.Text + "' WHERE numero= 23";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo23 & (Operators.CompareString(TBCodigoE23.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE23.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE23.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE23.Focus();
				return;
			}
			if (nuevo23 & ExisteElemento(23, TBCodigoE23.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE23.Focus();
				return;
			}
			int num = 0;
			int num2 = 0;
			if (CHBE23.Checked)
			{
				num = 1;
			}
			if (CHBSE23.Checked)
			{
				num2 = 1;
			}
			string cmdText2 = ((!nuevo23) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE23.Text + "', compacto= '" + TBIdE23.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + " WHERE numero= 23 AND codigo= '" + TBCodigoE23.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) VALUES (3, '" + TBCodigoE23.Text + "', '" + TBNombreE23.Text + "', '', '" + TBIdE23.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")"));
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LimpiarTextos23();
			LeerElemento23();
			DesHabilitarTextos23();
		}
		GBElemento23.Enabled = true;
		DGVElemento23.Enabled = true;
		TBElemento23.ReadOnly = true;
		HabilitarBotones23();
		renombrar23 = false;
	}

	private void BCancelarE21_Click(object sender, EventArgs e)
	{
		LimpiarTextos21();
		DesHabilitarTextos21();
		GBElemento21.Enabled = true;
		DGVElemento21.Enabled = true;
		TBElemento21.ReadOnly = true;
		HabilitarBotones21();
		renombrar21 = false;
	}

	private void BCancelarE22_Click(object sender, EventArgs e)
	{
		LimpiarTextos22();
		DesHabilitarTextos22();
		GBElemento22.Enabled = true;
		DGVElemento22.Enabled = true;
		TBElemento22.ReadOnly = true;
		HabilitarBotones22();
		renombrar22 = false;
	}

	private void BCancelarE23_Click(object sender, EventArgs e)
	{
		LimpiarTextos23();
		DesHabilitarTextos23();
		GBElemento23.Enabled = true;
		DGVElemento23.Enabled = true;
		TBElemento23.ReadOnly = true;
		HabilitarBotones23();
		renombrar23 = false;
	}

	private void BEliminarE21_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 21 AND codigo= '", DGVElemento21.Rows[DGVElemento21.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento21();
		}
	}

	private void BEliminarE22_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 22 AND codigo= '", DGVElemento22.Rows[DGVElemento22.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento22();
		}
	}

	private void BEliminarE23_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 23 AND codigo= '", DGVElemento23.Rows[DGVElemento23.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerElemento23();
		}
	}

	private void BListarE21_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Opción en preparación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void DesHabilitarBotones21()
	{
		BCambiarE21.Visible = false;
		BCrearE21.Visible = false;
		BModificarE21.Visible = false;
		BEliminarE21.Visible = false;
		BListarE21.Visible = false;
		BAceptarE21.Visible = true;
		BCancelarE21.Visible = true;
	}

	private void DesHabilitarBotones22()
	{
		BCambiarE22.Visible = false;
		BCrearE22.Visible = false;
		BModificarE22.Visible = false;
		BEliminarE22.Visible = false;
		BListarE22.Visible = false;
		BAceptarE22.Visible = true;
		BCancelarE22.Visible = true;
	}

	private void DesHabilitarBotones23()
	{
		BCambiarE23.Visible = false;
		BCrearE23.Visible = false;
		BModificarE23.Visible = false;
		BEliminarE23.Visible = false;
		BListarE23.Visible = false;
		BAceptarE23.Visible = true;
		BCancelarE23.Visible = true;
	}

	private void HabilitarBotones21()
	{
		BCambiarE21.Visible = true;
		BCrearE21.Visible = true;
		BModificarE21.Visible = true;
		BEliminarE21.Visible = true;
		BListarE21.Visible = true;
		BAceptarE21.Visible = false;
		BCancelarE21.Visible = false;
	}

	private void HabilitarBotones22()
	{
		BCambiarE22.Visible = true;
		BCrearE22.Visible = true;
		BModificarE22.Visible = true;
		BEliminarE22.Visible = true;
		BListarE22.Visible = true;
		BAceptarE22.Visible = false;
		BCancelarE22.Visible = false;
	}

	private void HabilitarBotones23()
	{
		BCambiarE23.Visible = true;
		BCrearE23.Visible = true;
		BModificarE23.Visible = true;
		BEliminarE23.Visible = true;
		BListarE23.Visible = true;
		BAceptarE23.Visible = false;
		BCancelarE23.Visible = false;
	}

	private void DesHabilitarTextos21()
	{
		TBCodigoE21.ReadOnly = true;
		TBNombreE21.ReadOnly = true;
		TBIdE21.ReadOnly = true;
		CHBE21.Enabled = false;
		CHBSE21.Enabled = false;
	}

	private void DesHabilitarTextos22()
	{
		TBCodigoE22.ReadOnly = true;
		TBNombreE22.ReadOnly = true;
		TBIdE22.ReadOnly = true;
		CHBE22.Enabled = false;
		CHBSE22.Enabled = false;
	}

	private void DesHabilitarTextos23()
	{
		TBCodigoE23.ReadOnly = true;
		TBNombreE23.ReadOnly = true;
		TBIdE23.ReadOnly = true;
		CHBE23.Enabled = false;
		CHBSE23.Enabled = false;
	}

	private void HabilitarTextos21()
	{
		if (nuevo21)
		{
			TBCodigoE21.ReadOnly = false;
		}
		else
		{
			TBCodigoE21.ReadOnly = true;
		}
		TBNombreE21.ReadOnly = false;
		TBIdE21.ReadOnly = false;
		CHBE21.Enabled = true;
		CHBSE21.Enabled = true;
	}

	private void HabilitarTextos22()
	{
		if (nuevo22)
		{
			TBCodigoE22.ReadOnly = false;
		}
		else
		{
			TBCodigoE22.ReadOnly = true;
		}
		TBNombreE22.ReadOnly = false;
		TBIdE22.ReadOnly = false;
		CHBE22.Enabled = true;
		CHBSE22.Enabled = true;
	}

	private void HabilitarTextos23()
	{
		if (nuevo23)
		{
			TBCodigoE23.ReadOnly = false;
		}
		else
		{
			TBCodigoE23.ReadOnly = true;
		}
		TBNombreE23.ReadOnly = false;
		TBIdE23.ReadOnly = false;
		CHBE23.Enabled = true;
		CHBSE23.Enabled = true;
	}

	public void LimpiarTextos21()
	{
		TBCodigoE21.Text = "";
		TBNombreE21.Text = "";
		TBIdE21.Text = "";
		CHBE21.Checked = false;
		CHBSE21.Checked = false;
	}

	public void LimpiarTextos22()
	{
		TBCodigoE22.Text = "";
		TBNombreE22.Text = "";
		TBIdE22.Text = "";
		CHBE22.Checked = false;
		CHBSE22.Checked = false;
	}

	public void LimpiarTextos23()
	{
		TBCodigoE23.Text = "";
		TBNombreE23.Text = "";
		TBIdE23.Text = "";
		CHBE23.Checked = false;
		CHBSE23.Checked = false;
	}

	private string NombreDeElemento(int numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'E' AND posicion= " + Conversions.ToString(numero), oleDbConnection);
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
