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
public class Menu61_DefinicionesBasicas : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PEle1")]
	private Panel _PEle1;

	[AccessedThroughProperty("BModificarE1")]
	private Button _BModificarE1;

	[AccessedThroughProperty("BCambiarE1")]
	private Button _BCambiarE1;

	[AccessedThroughProperty("DGVElemento1")]
	private DataGridView _DGVElemento1;

	[AccessedThroughProperty("BCrearE1")]
	private Button _BCrearE1;

	[AccessedThroughProperty("GBElemento1")]
	private GroupBox _GBElemento1;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TBIdE1")]
	private TextBox _TBIdE1;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TBNombreE1")]
	private TextBox _TBNombreE1;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBCodigoE1")]
	private TextBox _TBCodigoE1;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TBElemento1")]
	private TextBox _TBElemento1;

	[AccessedThroughProperty("BListarE1")]
	private Button _BListarE1;

	[AccessedThroughProperty("BEliminarE1")]
	private Button _BEliminarE1;

	[AccessedThroughProperty("BCancelarE1")]
	private Button _BCancelarE1;

	[AccessedThroughProperty("BAceptarE1")]
	private Button _BAceptarE1;

	[AccessedThroughProperty("CHBE1")]
	private CheckBox _CHBE1;

	[AccessedThroughProperty("CHSIR")]
	private CheckBox _CHSIR;

	[AccessedThroughProperty("GBEle1Adi1")]
	private GroupBox _GBEle1Adi1;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("TBCupoE1")]
	private TextBox _TBCupoE1;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("TBInicialE1")]
	private TextBox _TBInicialE1;

	[AccessedThroughProperty("TBCodigo1")]
	private TextBox _TBCodigo1;

	[AccessedThroughProperty("RBFGlo")]
	private RadioButton _RBFGlo;

	[AccessedThroughProperty("RBFPro")]
	private RadioButton _RBFPro;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("GBEle1Adi2")]
	private GroupBox _GBEle1Adi2;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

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

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("GBCorWeb")]
	private GroupBox _GBCorWeb;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("TBWeb")]
	private TextBox _TBWeb;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("TBAcceso")]
	private TextBox _TBAcceso;

	[AccessedThroughProperty("PEle1G")]
	private Panel _PEle1G;

	[AccessedThroughProperty("BModificarE1G")]
	private Button _BModificarE1G;

	[AccessedThroughProperty("DGVElemento1G")]
	private DataGridView _DGVElemento1G;

	[AccessedThroughProperty("BCrearE1G")]
	private Button _BCrearE1G;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("TBNombreE1G")]
	private TextBox _TBNombreE1G;

	[AccessedThroughProperty("TBCodigoE1G")]
	private TextBox _TBCodigoE1G;

	[AccessedThroughProperty("BListarE1G")]
	private Button _BListarE1G;

	[AccessedThroughProperty("BEliminarE1G")]
	private Button _BEliminarE1G;

	[AccessedThroughProperty("BCancelarE1G")]
	private Button _BCancelarE1G;

	[AccessedThroughProperty("BAceptarE1G")]
	private Button _BAceptarE1G;

	[AccessedThroughProperty("LSeleccion")]
	private Label _LSeleccion;

	[AccessedThroughProperty("DGVAgrupacion")]
	private DataGridView _DGVAgrupacion;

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

	[AccessedThroughProperty("TBAdicionalE1")]
	private TextBox _TBAdicionalE1;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("L1")]
	private Label _L1;

	[AccessedThroughProperty("GBAsociados")]
	private GroupBox _GBAsociados;

	[AccessedThroughProperty("DGVAgrupacion1")]
	private DataGridView _DGVAgrupacion1;

	[AccessedThroughProperty("RBMenos")]
	private RadioButton _RBMenos;

	[AccessedThroughProperty("RBSolo")]
	private RadioButton _RBSolo;

	[AccessedThroughProperty("RBTodas")]
	private RadioButton _RBTodas;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBPlural1")]
	private TextBox _TBPlural1;

	[AccessedThroughProperty("CHSelE1")]
	private CheckBox _CHSelE1;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("RBRecepcion")]
	private RadioButton _RBRecepcion;

	[AccessedThroughProperty("RBEtiquetas")]
	private RadioButton _RBEtiquetas;

	[AccessedThroughProperty("RBIngreso")]
	private RadioButton _RBIngreso;

	[AccessedThroughProperty("GBAlcance")]
	private GroupBox _GBAlcance;

	[AccessedThroughProperty("CBFormatoW")]
	private ComboBox _CBFormatoW;

	[AccessedThroughProperty("RBWPro")]
	private RadioButton _RBWPro;

	[AccessedThroughProperty("RBWGlo")]
	private RadioButton _RBWGlo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TBCuposE1G")]
	private TextBox _TBCuposE1G;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBCuposE1")]
	private TextBox _TBCuposE1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BFusionar")]
	private Button _BFusionar;

	[AccessedThroughProperty("BWeb")]
	private Button _BWeb;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBUbicacionE1G")]
	private TextBox _TBUbicacionE1G;

	[AccessedThroughProperty("CHSelE2")]
	private CheckBox _CHSelE2;

	[AccessedThroughProperty("RBnI1")]
	private RadioButton _RBnI1;

	[AccessedThroughProperty("RBIu1")]
	private RadioButton _RBIu1;

	[AccessedThroughProperty("RBIp1")]
	private RadioButton _RBIp1;

	[AccessedThroughProperty("RBIa1")]
	private RadioButton _RBIa1;

	[AccessedThroughProperty("RBIr1")]
	private RadioButton _RBIr1;

	[AccessedThroughProperty("CHR1")]
	private CheckBox _CHR1;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("RBnI2")]
	private RadioButton _RBnI2;

	[AccessedThroughProperty("CHR2")]
	private CheckBox _CHR2;

	[AccessedThroughProperty("RBIr2")]
	private RadioButton _RBIr2;

	[AccessedThroughProperty("RBIa2")]
	private RadioButton _RBIa2;

	[AccessedThroughProperty("RBIp2")]
	private RadioButton _RBIp2;

	[AccessedThroughProperty("RBIu2")]
	private RadioButton _RBIu2;

	[AccessedThroughProperty("CHDual")]
	private CheckBox _CHDual;

	[AccessedThroughProperty("RBP01")]
	private RadioButton _RBP01;

	[AccessedThroughProperty("RBP02")]
	private RadioButton _RBP02;

	private string servidorlab;

	private string servidorweb;

	private string servidorh;

	private string servidorl;

	private string perfil;

	private string actual;

	private bool renombrar1;

	private bool renombrar2;

	private bool renombrar3;

	private bool nuevo1;

	private bool nuevo2;

	private bool nuevo3;

	private bool nuevo1G;

	private bool proceso1;

	private bool proceso2;

	private bool proceso3;

	private bool proceso1G;

	private bool admin;

	private bool soporte;

	private bool activoweb;

	private DateTime finicio;

	internal virtual Panel PEle1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle1 = value;
		}
	}

	internal virtual Button BModificarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE1 != null)
			{
				_BModificarE1.Click -= BModificarE1_Click;
			}
			_BModificarE1 = value;
			if (_BModificarE1 != null)
			{
				_BModificarE1.Click += BModificarE1_Click;
			}
		}
	}

	internal virtual Button BCambiarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE1 != null)
			{
				_BCambiarE1.Click -= BCambiarE1_Click;
			}
			_BCambiarE1 = value;
			if (_BCambiarE1 != null)
			{
				_BCambiarE1.Click += BCambiarE1_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento1 != null)
			{
				_DGVElemento1.CurrentCellChanged -= DGVElemento1_CurrentCellChanged;
			}
			_DGVElemento1 = value;
			if (_DGVElemento1 != null)
			{
				_DGVElemento1.CurrentCellChanged += DGVElemento1_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE1 != null)
			{
				_BCrearE1.Click -= BCrearE1_Click;
			}
			_BCrearE1 = value;
			if (_BCrearE1 != null)
			{
				_BCrearE1.Click += BCrearE1_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento1 = value;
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

	internal virtual TextBox TBIdE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE1 = value;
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

	internal virtual TextBox TBNombreE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE1 = value;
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

	internal virtual TextBox TBCodigoE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE1 = value;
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

	internal virtual TextBox TBElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento1 = value;
		}
	}

	internal virtual Button BListarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE1 != null)
			{
				_BListarE1.Click -= BListarE2_Click;
			}
			_BListarE1 = value;
			if (_BListarE1 != null)
			{
				_BListarE1.Click += BListarE2_Click;
			}
		}
	}

	internal virtual Button BEliminarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE1 != null)
			{
				_BEliminarE1.MouseDown -= BEliminarE1_MouseDown;
				_BEliminarE1.Click -= BEliminarE1_Click;
			}
			_BEliminarE1 = value;
			if (_BEliminarE1 != null)
			{
				_BEliminarE1.MouseDown += BEliminarE1_MouseDown;
				_BEliminarE1.Click += BEliminarE1_Click;
			}
		}
	}

	internal virtual Button BCancelarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE1 != null)
			{
				_BCancelarE1.Click -= BCancelarE1_Click;
			}
			_BCancelarE1 = value;
			if (_BCancelarE1 != null)
			{
				_BCancelarE1.Click += BCancelarE1_Click;
			}
		}
	}

	internal virtual Button BAceptarE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE1 != null)
			{
				_BAceptarE1.Click -= BAceptarE1_Click;
			}
			_BAceptarE1 = value;
			if (_BAceptarE1 != null)
			{
				_BAceptarE1.Click += BAceptarE1_Click;
			}
		}
	}

	internal virtual CheckBox CHBE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE1 = value;
		}
	}

	internal virtual CheckBox CHSIR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSIR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSIR = value;
		}
	}

	internal virtual GroupBox GBEle1Adi1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBEle1Adi1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBEle1Adi1 = value;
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

	internal virtual TextBox TBCupoE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCupoE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCupoE1 = value;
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

	internal virtual TextBox TBInicialE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInicialE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInicialE1 = value;
		}
	}

	internal virtual TextBox TBCodigo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo1 = value;
		}
	}

	internal virtual RadioButton RBFGlo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFGlo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFGlo = value;
		}
	}

	internal virtual RadioButton RBFPro
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFPro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFPro = value;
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

	internal virtual GroupBox GBEle1Adi2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBEle1Adi2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBEle1Adi2 = value;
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

	internal virtual GroupBox GBCorWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCorWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCorWeb = value;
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

	internal virtual TextBox TBWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWeb = value;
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
			_TBAcceso = value;
		}
	}

	internal virtual Panel PEle1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle1G = value;
		}
	}

	internal virtual Button BModificarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE1G != null)
			{
				_BModificarE1G.Click -= BModificarE1G_Click;
			}
			_BModificarE1G = value;
			if (_BModificarE1G != null)
			{
				_BModificarE1G.Click += BModificarE1G_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento1G != null)
			{
				_DGVElemento1G.CurrentCellChanged -= DGVElemento1G_CurrentCellChanged;
			}
			_DGVElemento1G = value;
			if (_DGVElemento1G != null)
			{
				_DGVElemento1G.CurrentCellChanged += DGVElemento1G_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE1G != null)
			{
				_BCrearE1G.Click -= BCrearE1G_Click;
			}
			_BCrearE1G = value;
			if (_BCrearE1G != null)
			{
				_BCrearE1G.Click += BCrearE1G_Click;
			}
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual TextBox TBNombreE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE1G = value;
		}
	}

	internal virtual TextBox TBCodigoE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE1G = value;
		}
	}

	internal virtual Button BListarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BListarE1G = value;
		}
	}

	internal virtual Button BEliminarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE1G != null)
			{
				_BEliminarE1G.MouseDown -= BEliminarE1G_MouseDown;
				_BEliminarE1G.Click -= BEliminarE1G_Click;
			}
			_BEliminarE1G = value;
			if (_BEliminarE1G != null)
			{
				_BEliminarE1G.MouseDown += BEliminarE1G_MouseDown;
				_BEliminarE1G.Click += BEliminarE1G_Click;
			}
		}
	}

	internal virtual Button BCancelarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE1G != null)
			{
				_BCancelarE1G.Click -= BCancelarE1G_Click;
			}
			_BCancelarE1G = value;
			if (_BCancelarE1G != null)
			{
				_BCancelarE1G.Click += BCancelarE1G_Click;
			}
		}
	}

	internal virtual Button BAceptarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE1G != null)
			{
				_BAceptarE1G.Click -= BAceptarE1G_Click;
			}
			_BAceptarE1G = value;
			if (_BAceptarE1G != null)
			{
				_BAceptarE1G.Click += BAceptarE1G_Click;
			}
		}
	}

	internal virtual Label LSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSeleccion = value;
		}
	}

	internal virtual DataGridView DGVAgrupacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVAgrupacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVAgrupacion != null)
			{
				_DGVAgrupacion.CellBeginEdit -= DGVAgrupacion_CellBeginEdit;
			}
			_DGVAgrupacion = value;
			if (_DGVAgrupacion != null)
			{
				_DGVAgrupacion.CellBeginEdit += DGVAgrupacion_CellBeginEdit;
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

	internal virtual TextBox TBAdicionalE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAdicionalE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAdicionalE1 = value;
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

	internal virtual Label L1
	{
		[DebuggerNonUserCode]
		get
		{
			return _L1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L1 = value;
		}
	}

	internal virtual GroupBox GBAsociados
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBAsociados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBAsociados = value;
		}
	}

	internal virtual DataGridView DGVAgrupacion1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVAgrupacion1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVAgrupacion1 = value;
		}
	}

	internal virtual RadioButton RBMenos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBMenos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBMenos = value;
		}
	}

	internal virtual RadioButton RBSolo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSolo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSolo = value;
		}
	}

	internal virtual RadioButton RBTodas
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodas = value;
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

	internal virtual TextBox TBPlural1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural1 = value;
		}
	}

	internal virtual CheckBox CHSelE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSelE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSelE1 = value;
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

	internal virtual RadioButton RBRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBRecepcion = value;
		}
	}

	internal virtual RadioButton RBEtiquetas
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBEtiquetas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBEtiquetas = value;
		}
	}

	internal virtual RadioButton RBIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIngreso = value;
		}
	}

	internal virtual GroupBox GBAlcance
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBAlcance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBAlcance = value;
		}
	}

	internal virtual ComboBox CBFormatoW
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormatoW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormatoW = value;
		}
	}

	internal virtual RadioButton RBWPro
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBWPro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBWPro = value;
		}
	}

	internal virtual RadioButton RBWGlo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBWGlo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBWGlo = value;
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

	internal virtual TextBox TBCuposE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCuposE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCuposE1G = value;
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

	internal virtual TextBox TBCuposE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCuposE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCuposE1 = value;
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

	internal virtual TextBox TBUbicacionE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacionE1G = value;
		}
	}

	internal virtual CheckBox CHSelE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSelE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSelE2 = value;
		}
	}

	internal virtual RadioButton RBnI1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBnI1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBnI1 = value;
		}
	}

	internal virtual RadioButton RBIu1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIu1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIu1 = value;
		}
	}

	internal virtual RadioButton RBIp1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIp1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIp1 = value;
		}
	}

	internal virtual RadioButton RBIa1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIa1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIa1 = value;
		}
	}

	internal virtual RadioButton RBIr1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIr1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIr1 = value;
		}
	}

	internal virtual CheckBox CHR1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHR1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHR1 = value;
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

	internal virtual RadioButton RBnI2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBnI2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBnI2 = value;
		}
	}

	internal virtual CheckBox CHR2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHR2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHR2 = value;
		}
	}

	internal virtual RadioButton RBIr2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIr2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIr2 = value;
		}
	}

	internal virtual RadioButton RBIa2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIa2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIa2 = value;
		}
	}

	internal virtual RadioButton RBIp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIp2 = value;
		}
	}

	internal virtual RadioButton RBIu2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBIu2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBIu2 = value;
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

	internal virtual RadioButton RBP01
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBP01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBP01 = value;
		}
	}

	internal virtual RadioButton RBP02
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBP02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBP02 = value;
		}
	}

	[DebuggerNonUserCode]
	public Menu61_DefinicionesBasicas()
	{
		Load += DefinicionesBas_Load;
		Activated += DefinBas_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu61_DefinicionesBasicas));
		this.PEle1 = new System.Windows.Forms.Panel();
		this.CHDual = new System.Windows.Forms.CheckBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.RBP01 = new System.Windows.Forms.RadioButton();
		this.RBnI1 = new System.Windows.Forms.RadioButton();
		this.CHR1 = new System.Windows.Forms.CheckBox();
		this.RBIr1 = new System.Windows.Forms.RadioButton();
		this.RBIa1 = new System.Windows.Forms.RadioButton();
		this.RBIp1 = new System.Windows.Forms.RadioButton();
		this.RBIu1 = new System.Windows.Forms.RadioButton();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.RBP02 = new System.Windows.Forms.RadioButton();
		this.RBnI2 = new System.Windows.Forms.RadioButton();
		this.CHR2 = new System.Windows.Forms.CheckBox();
		this.RBIr2 = new System.Windows.Forms.RadioButton();
		this.RBIa2 = new System.Windows.Forms.RadioButton();
		this.RBIp2 = new System.Windows.Forms.RadioButton();
		this.RBIu2 = new System.Windows.Forms.RadioButton();
		this.GBAlcance = new System.Windows.Forms.GroupBox();
		this.RBTodas = new System.Windows.Forms.RadioButton();
		this.DGVAgrupacion1 = new System.Windows.Forms.DataGridView();
		this.RBSolo = new System.Windows.Forms.RadioButton();
		this.RBMenos = new System.Windows.Forms.RadioButton();
		this.GBAsociados = new System.Windows.Forms.GroupBox();
		this.RBRecepcion = new System.Windows.Forms.RadioButton();
		this.RBEtiquetas = new System.Windows.Forms.RadioButton();
		this.RBIngreso = new System.Windows.Forms.RadioButton();
		this._BWeb = new System.Windows.Forms.Button();
		this._BWeb.Click += new System.EventHandler(this.BWeb_Click);
		this._BFusionar = new System.Windows.Forms.Button();
		this._BFusionar.Click += new System.EventHandler(this.BFusionar_Click);
		this.GBEle1Adi2 = new System.Windows.Forms.GroupBox();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this.RBFPro = new System.Windows.Forms.RadioButton();
		this.RBFGlo = new System.Windows.Forms.RadioButton();
		this.Label22 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CBFormatoW = new System.Windows.Forms.ComboBox();
		this.RBWPro = new System.Windows.Forms.RadioButton();
		this.Label1 = new System.Windows.Forms.Label();
		this.RBWGlo = new System.Windows.Forms.RadioButton();
		this.Label18 = new System.Windows.Forms.Label();
		this.TBPlural1 = new System.Windows.Forms.TextBox();
		this.L1 = new System.Windows.Forms.Label();
		this.TBCodigo1 = new System.Windows.Forms.TextBox();
		this.GBEle1Adi1 = new System.Windows.Forms.GroupBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.TBAdicionalE1 = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.TBCupoE1 = new System.Windows.Forms.TextBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.TBInicialE1 = new System.Windows.Forms.TextBox();
		this._BModificarE1 = new System.Windows.Forms.Button();
		this._BModificarE1.Click += new System.EventHandler(this.BModificarE1_Click);
		this._BCambiarE1 = new System.Windows.Forms.Button();
		this._BCambiarE1.Click += new System.EventHandler(this.BCambiarE1_Click);
		this._DGVElemento1 = new System.Windows.Forms.DataGridView();
		this._DGVElemento1.CurrentCellChanged += new System.EventHandler(this.DGVElemento1_CurrentCellChanged);
		this._BCrearE1 = new System.Windows.Forms.Button();
		this._BCrearE1.Click += new System.EventHandler(this.BCrearE1_Click);
		this.GBElemento1 = new System.Windows.Forms.GroupBox();
		this.CHSelE2 = new System.Windows.Forms.CheckBox();
		this.TBCuposE1 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.CHSelE1 = new System.Windows.Forms.CheckBox();
		this.CHSIR = new System.Windows.Forms.CheckBox();
		this.CHBE1 = new System.Windows.Forms.CheckBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBIdE1 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBNombreE1 = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBCodigoE1 = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBElemento1 = new System.Windows.Forms.TextBox();
		this.GBCorWeb = new System.Windows.Forms.GroupBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.TBWeb = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.TBAcceso = new System.Windows.Forms.TextBox();
		this._BEliminarE1 = new System.Windows.Forms.Button();
		this._BEliminarE1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE1_MouseDown);
		this._BEliminarE1.Click += new System.EventHandler(this.BEliminarE1_Click);
		this._BAceptarE1 = new System.Windows.Forms.Button();
		this._BAceptarE1.Click += new System.EventHandler(this.BAceptarE1_Click);
		this._BListarE1 = new System.Windows.Forms.Button();
		this._BListarE1.Click += new System.EventHandler(this.BListarE2_Click);
		this._BCancelarE1 = new System.Windows.Forms.Button();
		this._BCancelarE1.Click += new System.EventHandler(this.BCancelarE1_Click);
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
		this.PEle1G = new System.Windows.Forms.Panel();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBUbicacionE1G = new System.Windows.Forms.TextBox();
		this.TBCuposE1G = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._DGVAgrupacion = new System.Windows.Forms.DataGridView();
		this._DGVAgrupacion.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVAgrupacion_CellBeginEdit);
		this._BModificarE1G = new System.Windows.Forms.Button();
		this._BModificarE1G.Click += new System.EventHandler(this.BModificarE1G_Click);
		this.Label33 = new System.Windows.Forms.Label();
		this._DGVElemento1G = new System.Windows.Forms.DataGridView();
		this._DGVElemento1G.CurrentCellChanged += new System.EventHandler(this.DGVElemento1G_CurrentCellChanged);
		this.TBNombreE1G = new System.Windows.Forms.TextBox();
		this.TBCodigoE1G = new System.Windows.Forms.TextBox();
		this._BCrearE1G = new System.Windows.Forms.Button();
		this._BCrearE1G.Click += new System.EventHandler(this.BCrearE1G_Click);
		this.BListarE1G = new System.Windows.Forms.Button();
		this._BCancelarE1G = new System.Windows.Forms.Button();
		this._BCancelarE1G.Click += new System.EventHandler(this.BCancelarE1G_Click);
		this._BAceptarE1G = new System.Windows.Forms.Button();
		this._BAceptarE1G.Click += new System.EventHandler(this.BAceptarE1G_Click);
		this._BEliminarE1G = new System.Windows.Forms.Button();
		this._BEliminarE1G.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE1G_MouseDown);
		this._BEliminarE1G.Click += new System.EventHandler(this.BEliminarE1G_Click);
		this.LSeleccion = new System.Windows.Forms.Label();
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
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.PEle1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GBAlcance.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVAgrupacion1).BeginInit();
		this.GBAsociados.SuspendLayout();
		this.GBEle1Adi2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GBEle1Adi1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento1).BeginInit();
		this.GBElemento1.SuspendLayout();
		this.GBCorWeb.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.PEle1G.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento1G).BeginInit();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.PEle1.BackColor = System.Drawing.Color.Transparent;
		this.PEle1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle1.Controls.Add(this.CHDual);
		this.PEle1.Controls.Add(this.TabControl1);
		this.PEle1.Controls.Add(this.GBAlcance);
		this.PEle1.Controls.Add(this.GBAsociados);
		this.PEle1.Controls.Add(this._BWeb);
		this.PEle1.Controls.Add(this._BFusionar);
		this.PEle1.Controls.Add(this.GBEle1Adi2);
		this.PEle1.Controls.Add(this.GroupBox1);
		this.PEle1.Controls.Add(this.Label18);
		this.PEle1.Controls.Add(this.TBPlural1);
		this.PEle1.Controls.Add(this.L1);
		this.PEle1.Controls.Add(this.TBCodigo1);
		this.PEle1.Controls.Add(this.GBEle1Adi1);
		this.PEle1.Controls.Add(this._BModificarE1);
		this.PEle1.Controls.Add(this._BCambiarE1);
		this.PEle1.Controls.Add(this._DGVElemento1);
		this.PEle1.Controls.Add(this._BCrearE1);
		this.PEle1.Controls.Add(this.GBElemento1);
		this.PEle1.Controls.Add(this.Label16);
		this.PEle1.Controls.Add(this.TBElemento1);
		this.PEle1.Controls.Add(this.GBCorWeb);
		this.PEle1.Controls.Add(this._BEliminarE1);
		this.PEle1.Controls.Add(this._BAceptarE1);
		this.PEle1.Controls.Add(this._BListarE1);
		this.PEle1.Controls.Add(this._BCancelarE1);
		System.Windows.Forms.Panel pEle = this.PEle1;
		System.Drawing.Point location = new System.Drawing.Point(18, 99);
		pEle.Location = location;
		this.PEle1.Name = "PEle1";
		System.Windows.Forms.Panel pEle2 = this.PEle1;
		System.Drawing.Size size = new System.Drawing.Size(645, 539);
		pEle2.Size = size;
		this.PEle1.TabIndex = 50;
		this.CHDual.AutoSize = true;
		System.Windows.Forms.CheckBox cHDual = this.CHDual;
		location = new System.Drawing.Point(308, 507);
		cHDual.Location = location;
		this.CHDual.Name = "CHDual";
		System.Windows.Forms.CheckBox cHDual2 = this.CHDual;
		size = new System.Drawing.Size(212, 17);
		cHDual2.Size = size;
		this.CHDual.TabIndex = 225;
		this.CHDual.Text = "replicar en la otra base de datos";
		this.CHDual.UseVisualStyleBackColor = true;
		this.CHDual.Visible = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(307, 176);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(327, 106);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 224;
		this.TabPage1.Controls.Add(this.RBP01);
		this.TabPage1.Controls.Add(this.RBnI1);
		this.TabPage1.Controls.Add(this.CHR1);
		this.TabPage1.Controls.Add(this.RBIr1);
		this.TabPage1.Controls.Add(this.RBIa1);
		this.TabPage1.Controls.Add(this.RBIp1);
		this.TabPage1.Controls.Add(this.RBIu1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(319, 80);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Copia 1 web";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.RBP01.AutoSize = true;
		this.RBP01.Enabled = false;
		System.Windows.Forms.RadioButton rBP = this.RBP01;
		location = new System.Drawing.Point(176, 51);
		rBP.Location = location;
		this.RBP01.Name = "RBP01";
		System.Windows.Forms.RadioButton rBP2 = this.RBP01;
		size = new System.Drawing.Size(143, 17);
		rBP2.Size = size;
		this.RBP01.TabIndex = 6;
		this.RBP01.Text = "Enviar Pendientes=0";
		this.RBP01.UseVisualStyleBackColor = true;
		this.RBnI1.Checked = true;
		this.RBnI1.Enabled = false;
		System.Windows.Forms.RadioButton rBnI = this.RBnI1;
		location = new System.Drawing.Point(7, 2);
		rBnI.Location = location;
		this.RBnI1.Name = "RBnI1";
		System.Windows.Forms.RadioButton rBnI2 = this.RBnI1;
		size = new System.Drawing.Size(114, 34);
		rBnI2.Size = size;
		this.RBnI1.TabIndex = 0;
		this.RBnI1.TabStop = true;
		this.RBnI1.Text = "No informar Pendientes";
		this.RBnI1.UseVisualStyleBackColor = true;
		this.CHR1.AutoSize = true;
		this.CHR1.Enabled = false;
		System.Windows.Forms.CheckBox cHR = this.CHR1;
		location = new System.Drawing.Point(7, 62);
		cHR.Location = location;
		this.CHR1.Name = "CHR1";
		System.Windows.Forms.CheckBox cHR2 = this.CHR1;
		size = new System.Drawing.Size(140, 17);
		cHR2.Size = size;
		this.CHR1.TabIndex = 5;
		this.CHR1.Text = "Utilizar Copia 2 web";
		this.CHR1.UseVisualStyleBackColor = true;
		this.RBIr1.Enabled = false;
		System.Windows.Forms.RadioButton rBIr = this.RBIr1;
		location = new System.Drawing.Point(7, 26);
		rBIr.Location = location;
		this.RBIr1.Name = "RBIr1";
		System.Windows.Forms.RadioButton rBIr2 = this.RBIr1;
		size = new System.Drawing.Size(114, 40);
		rBIr2.Size = size;
		this.RBIr1.TabIndex = 4;
		this.RBIr1.Text = "Informar como resultado";
		this.RBIr1.UseVisualStyleBackColor = true;
		this.RBIa1.AutoSize = true;
		this.RBIa1.Enabled = false;
		System.Windows.Forms.RadioButton rBIa = this.RBIa1;
		location = new System.Drawing.Point(127, 37);
		rBIa.Location = location;
		this.RBIa1.Name = "RBIa1";
		System.Windows.Forms.RadioButton rBIa2 = this.RBIa1;
		size = new System.Drawing.Size(181, 17);
		rBIa2.Size = size;
		this.RBIa1.TabIndex = 1;
		this.RBIa1.Text = "Informar en archivo aparte";
		this.RBIa1.UseVisualStyleBackColor = true;
		this.RBIp1.AutoSize = true;
		this.RBIp1.Enabled = false;
		System.Windows.Forms.RadioButton rBIp = this.RBIp1;
		location = new System.Drawing.Point(127, 3);
		rBIp.Location = location;
		this.RBIp1.Name = "RBIp1";
		System.Windows.Forms.RadioButton rBIp2 = this.RBIp1;
		size = new System.Drawing.Size(185, 17);
		rBIp2.Size = size;
		this.RBIp1.TabIndex = 2;
		this.RBIp1.Text = "Informar en primera página";
		this.RBIp1.UseVisualStyleBackColor = true;
		this.RBIu1.AutoSize = true;
		this.RBIu1.Enabled = false;
		System.Windows.Forms.RadioButton rBIu = this.RBIu1;
		location = new System.Drawing.Point(127, 20);
		rBIu.Location = location;
		this.RBIu1.Name = "RBIu1";
		System.Windows.Forms.RadioButton rBIu2 = this.RBIu1;
		size = new System.Drawing.Size(175, 17);
		rBIu2.Size = size;
		this.RBIu1.TabIndex = 3;
		this.RBIu1.TabStop = true;
		this.RBIu1.Text = "Informar en última página";
		this.RBIu1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.RBP02);
		this.TabPage2.Controls.Add(this.RBnI2);
		this.TabPage2.Controls.Add(this.CHR2);
		this.TabPage2.Controls.Add(this.RBIr2);
		this.TabPage2.Controls.Add(this.RBIa2);
		this.TabPage2.Controls.Add(this.RBIp2);
		this.TabPage2.Controls.Add(this.RBIu2);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(319, 80);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Copia 2 web";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.RBP02.AutoSize = true;
		this.RBP02.Enabled = false;
		System.Windows.Forms.RadioButton rBP3 = this.RBP02;
		location = new System.Drawing.Point(176, 51);
		rBP3.Location = location;
		this.RBP02.Name = "RBP02";
		System.Windows.Forms.RadioButton rBP4 = this.RBP02;
		size = new System.Drawing.Size(143, 17);
		rBP4.Size = size;
		this.RBP02.TabIndex = 12;
		this.RBP02.Text = "Enviar Pendientes=0";
		this.RBP02.UseVisualStyleBackColor = true;
		this.RBnI2.Checked = true;
		this.RBnI2.Enabled = false;
		System.Windows.Forms.RadioButton rBnI3 = this.RBnI2;
		location = new System.Drawing.Point(7, 2);
		rBnI3.Location = location;
		this.RBnI2.Name = "RBnI2";
		System.Windows.Forms.RadioButton rBnI4 = this.RBnI2;
		size = new System.Drawing.Size(114, 34);
		rBnI4.Size = size;
		this.RBnI2.TabIndex = 6;
		this.RBnI2.TabStop = true;
		this.RBnI2.Text = "No informar Pendientes";
		this.RBnI2.UseVisualStyleBackColor = true;
		this.CHR2.AutoSize = true;
		this.CHR2.Enabled = false;
		System.Windows.Forms.CheckBox cHR3 = this.CHR2;
		location = new System.Drawing.Point(7, 62);
		cHR3.Location = location;
		this.CHR2.Name = "CHR2";
		System.Windows.Forms.CheckBox cHR4 = this.CHR2;
		size = new System.Drawing.Size(162, 17);
		cHR4.Size = size;
		this.CHR2.TabIndex = 11;
		this.CHR2.Text = "Excluir Exs. Restrictivos";
		this.CHR2.UseVisualStyleBackColor = true;
		this.RBIr2.Enabled = false;
		System.Windows.Forms.RadioButton rBIr3 = this.RBIr2;
		location = new System.Drawing.Point(7, 26);
		rBIr3.Location = location;
		this.RBIr2.Name = "RBIr2";
		System.Windows.Forms.RadioButton rBIr4 = this.RBIr2;
		size = new System.Drawing.Size(114, 40);
		rBIr4.Size = size;
		this.RBIr2.TabIndex = 10;
		this.RBIr2.Text = "Informar como resultado";
		this.RBIr2.UseVisualStyleBackColor = true;
		this.RBIa2.AutoSize = true;
		this.RBIa2.Enabled = false;
		System.Windows.Forms.RadioButton rBIa3 = this.RBIa2;
		location = new System.Drawing.Point(127, 37);
		rBIa3.Location = location;
		this.RBIa2.Name = "RBIa2";
		System.Windows.Forms.RadioButton rBIa4 = this.RBIa2;
		size = new System.Drawing.Size(181, 17);
		rBIa4.Size = size;
		this.RBIa2.TabIndex = 7;
		this.RBIa2.Text = "Informar en archivo aparte";
		this.RBIa2.UseVisualStyleBackColor = true;
		this.RBIp2.AutoSize = true;
		this.RBIp2.Enabled = false;
		System.Windows.Forms.RadioButton rBIp3 = this.RBIp2;
		location = new System.Drawing.Point(127, 3);
		rBIp3.Location = location;
		this.RBIp2.Name = "RBIp2";
		System.Windows.Forms.RadioButton rBIp4 = this.RBIp2;
		size = new System.Drawing.Size(185, 17);
		rBIp4.Size = size;
		this.RBIp2.TabIndex = 8;
		this.RBIp2.Text = "Informar en primera página";
		this.RBIp2.UseVisualStyleBackColor = true;
		this.RBIu2.AutoSize = true;
		this.RBIu2.Enabled = false;
		System.Windows.Forms.RadioButton rBIu3 = this.RBIu2;
		location = new System.Drawing.Point(127, 20);
		rBIu3.Location = location;
		this.RBIu2.Name = "RBIu2";
		System.Windows.Forms.RadioButton rBIu4 = this.RBIu2;
		size = new System.Drawing.Size(175, 17);
		rBIu4.Size = size;
		this.RBIu2.TabIndex = 9;
		this.RBIu2.TabStop = true;
		this.RBIu2.Text = "Informar en última página";
		this.RBIu2.UseVisualStyleBackColor = true;
		this.GBAlcance.Controls.Add(this.RBTodas);
		this.GBAlcance.Controls.Add(this.DGVAgrupacion1);
		this.GBAlcance.Controls.Add(this.RBSolo);
		this.GBAlcance.Controls.Add(this.RBMenos);
		System.Windows.Forms.GroupBox gBAlcance = this.GBAlcance;
		location = new System.Drawing.Point(308, 324);
		gBAlcance.Location = location;
		this.GBAlcance.Name = "GBAlcance";
		System.Windows.Forms.GroupBox gBAlcance2 = this.GBAlcance;
		size = new System.Drawing.Size(324, 178);
		gBAlcance2.Size = size;
		this.GBAlcance.TabIndex = 150;
		this.GBAlcance.TabStop = false;
		this.GBAlcance.Text = "Alcance";
		this.RBTodas.AutoSize = true;
		this.RBTodas.Checked = true;
		this.RBTodas.Enabled = false;
		System.Windows.Forms.RadioButton rBTodas = this.RBTodas;
		location = new System.Drawing.Point(17, 14);
		rBTodas.Location = location;
		this.RBTodas.Name = "RBTodas";
		System.Windows.Forms.RadioButton rBTodas2 = this.RBTodas;
		size = new System.Drawing.Size(58, 17);
		rBTodas2.Size = size;
		this.RBTodas.TabIndex = 147;
		this.RBTodas.TabStop = true;
		this.RBTodas.Text = "Todas";
		this.RBTodas.UseVisualStyleBackColor = true;
		this.DGVAgrupacion1.AllowUserToAddRows = false;
		this.DGVAgrupacion1.AllowUserToDeleteRows = false;
		this.DGVAgrupacion1.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVAgrupacion1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVAgrupacion = this.DGVAgrupacion1;
		location = new System.Drawing.Point(84, 35);
		dGVAgrupacion.Location = location;
		this.DGVAgrupacion1.MultiSelect = false;
		this.DGVAgrupacion1.Name = "DGVAgrupacion1";
		this.DGVAgrupacion1.ReadOnly = true;
		this.DGVAgrupacion1.RowHeadersVisible = false;
		this.DGVAgrupacion1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVAgrupacion1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVAgrupacion2 = this.DGVAgrupacion1;
		size = new System.Drawing.Size(222, 133);
		dGVAgrupacion2.Size = size;
		this.DGVAgrupacion1.TabIndex = 146;
		this.RBSolo.AutoSize = true;
		this.RBSolo.Enabled = false;
		System.Windows.Forms.RadioButton rBSolo = this.RBSolo;
		location = new System.Drawing.Point(222, 14);
		rBSolo.Location = location;
		this.RBSolo.Name = "RBSolo";
		System.Windows.Forms.RadioButton rBSolo2 = this.RBSolo;
		size = new System.Drawing.Size(89, 17);
		rBSolo2.Size = size;
		this.RBSolo.TabIndex = 148;
		this.RBSolo.Text = "Sólo estas:";
		this.RBSolo.UseVisualStyleBackColor = true;
		this.RBMenos.AutoSize = true;
		this.RBMenos.Enabled = false;
		System.Windows.Forms.RadioButton rBMenos = this.RBMenos;
		location = new System.Drawing.Point(83, 14);
		rBMenos.Location = location;
		this.RBMenos.Name = "RBMenos";
		System.Windows.Forms.RadioButton rBMenos2 = this.RBMenos;
		size = new System.Drawing.Size(139, 17);
		rBMenos2.Size = size;
		this.RBMenos.TabIndex = 149;
		this.RBMenos.Text = "Todas menos estas:";
		this.RBMenos.UseVisualStyleBackColor = true;
		this.GBAsociados.Controls.Add(this.RBRecepcion);
		this.GBAsociados.Controls.Add(this.RBEtiquetas);
		this.GBAsociados.Controls.Add(this.RBIngreso);
		System.Windows.Forms.GroupBox gBAsociados = this.GBAsociados;
		location = new System.Drawing.Point(308, 287);
		gBAsociados.Location = location;
		this.GBAsociados.Name = "GBAsociados";
		System.Windows.Forms.GroupBox gBAsociados2 = this.GBAsociados;
		size = new System.Drawing.Size(324, 44);
		gBAsociados2.Size = size;
		this.GBAsociados.TabIndex = 148;
		this.GBAsociados.TabStop = false;
		this.GBAsociados.Text = "Prestaciones asociadas";
		this.RBRecepcion.AutoSize = true;
		this.RBRecepcion.Enabled = false;
		System.Windows.Forms.RadioButton rBRecepcion = this.RBRecepcion;
		location = new System.Drawing.Point(213, 18);
		rBRecepcion.Location = location;
		this.RBRecepcion.Name = "RBRecepcion";
		System.Windows.Forms.RadioButton rBRecepcion2 = this.RBRecepcion;
		size = new System.Drawing.Size(113, 17);
		rBRecepcion2.Size = size;
		this.RBRecepcion.TabIndex = 153;
		this.RBRecepcion.Text = "para Recepción";
		this.RBRecepcion.UseVisualStyleBackColor = true;
		this.RBEtiquetas.AutoSize = true;
		this.RBEtiquetas.Enabled = false;
		System.Windows.Forms.RadioButton rBEtiquetas = this.RBEtiquetas;
		location = new System.Drawing.Point(105, 18);
		rBEtiquetas.Location = location;
		this.RBEtiquetas.Name = "RBEtiquetas";
		System.Windows.Forms.RadioButton rBEtiquetas2 = this.RBEtiquetas;
		size = new System.Drawing.Size(107, 17);
		rBEtiquetas2.Size = size;
		this.RBEtiquetas.TabIndex = 152;
		this.RBEtiquetas.Text = "para Etiquetas";
		this.RBEtiquetas.UseVisualStyleBackColor = true;
		this.RBIngreso.AutoSize = true;
		this.RBIngreso.Checked = true;
		this.RBIngreso.Enabled = false;
		System.Windows.Forms.RadioButton rBIngreso = this.RBIngreso;
		location = new System.Drawing.Point(4, 18);
		rBIngreso.Location = location;
		this.RBIngreso.Name = "RBIngreso";
		System.Windows.Forms.RadioButton rBIngreso2 = this.RBIngreso;
		size = new System.Drawing.Size(99, 17);
		rBIngreso2.Size = size;
		this.RBIngreso.TabIndex = 151;
		this.RBIngreso.TabStop = true;
		this.RBIngreso.Text = "para Ingreso";
		this.RBIngreso.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bWeb = this._BWeb;
		location = new System.Drawing.Point(254, 38);
		bWeb.Location = location;
		this._BWeb.Name = "BWeb";
		System.Windows.Forms.Button bWeb2 = this._BWeb;
		size = new System.Drawing.Size(43, 24);
		bWeb2.Size = size;
		this._BWeb.TabIndex = 157;
		this._BWeb.Text = "Web";
		this._BWeb.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bFusionar = this._BFusionar;
		location = new System.Drawing.Point(307, 507);
		bFusionar.Location = location;
		this._BFusionar.Name = "BFusionar";
		System.Windows.Forms.Button bFusionar2 = this._BFusionar;
		size = new System.Drawing.Size(67, 24);
		bFusionar2.Size = size;
		this._BFusionar.TabIndex = 156;
		this._BFusionar.Text = "Fusionar";
		this._BFusionar.UseVisualStyleBackColor = true;
		this.GBEle1Adi2.Controls.Add(this.CBFormato);
		this.GBEle1Adi2.Controls.Add(this.RBFPro);
		this.GBEle1Adi2.Controls.Add(this.RBFGlo);
		this.GBEle1Adi2.Controls.Add(this.Label22);
		System.Windows.Forms.GroupBox gBEle1Adi = this.GBEle1Adi2;
		location = new System.Drawing.Point(308, 0);
		gBEle1Adi.Location = location;
		this.GBEle1Adi2.Name = "GBEle1Adi2";
		System.Windows.Forms.GroupBox gBEle1Adi2 = this.GBEle1Adi2;
		size = new System.Drawing.Size(324, 38);
		gBEle1Adi2.Size = size;
		this.GBEle1Adi2.TabIndex = 68;
		this.GBEle1Adi2.TabStop = false;
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Enabled = false;
		this.CBFormato.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(256, 12);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(46, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 62;
		this.RBFPro.AutoSize = true;
		this.RBFPro.Enabled = false;
		System.Windows.Forms.RadioButton rBFPro = this.RBFPro;
		location = new System.Drawing.Point(187, 15);
		rBFPro.Location = location;
		this.RBFPro.Name = "RBFPro";
		System.Windows.Forms.RadioButton rBFPro2 = this.RBFPro;
		size = new System.Drawing.Size(61, 17);
		rBFPro2.Size = size;
		this.RBFPro.TabIndex = 59;
		this.RBFPro.Text = "propio";
		this.RBFPro.UseVisualStyleBackColor = true;
		this.RBFGlo.AutoSize = true;
		this.RBFGlo.Checked = true;
		this.RBFGlo.Enabled = false;
		System.Windows.Forms.RadioButton rBFGlo = this.RBFGlo;
		location = new System.Drawing.Point(105, 15);
		rBFGlo.Location = location;
		this.RBFGlo.Name = "RBFGlo";
		System.Windows.Forms.RadioButton rBFGlo2 = this.RBFGlo;
		size = new System.Drawing.Size(59, 17);
		rBFGlo2.Size = size;
		this.RBFGlo.TabIndex = 61;
		this.RBFGlo.TabStop = true;
		this.RBFGlo.Text = "global";
		this.RBFGlo.UseVisualStyleBackColor = true;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label = this.Label22;
		location = new System.Drawing.Point(13, 17);
		label.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label2 = this.Label22;
		size = new System.Drawing.Size(82, 13);
		label2.Size = size;
		this.Label22.TabIndex = 60;
		this.Label22.Text = "Formato Lab.";
		this.GroupBox1.Controls.Add(this.CBFormatoW);
		this.GroupBox1.Controls.Add(this.RBWPro);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.RBWGlo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(308, 28);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(324, 37);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 155;
		this.GroupBox1.TabStop = false;
		this.CBFormatoW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormatoW.Enabled = false;
		this.CBFormatoW.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormatoW = this.CBFormatoW;
		location = new System.Drawing.Point(256, 12);
		cBFormatoW.Location = location;
		this.CBFormatoW.Name = "CBFormatoW";
		System.Windows.Forms.ComboBox cBFormatoW2 = this.CBFormatoW;
		size = new System.Drawing.Size(46, 21);
		cBFormatoW2.Size = size;
		this.CBFormatoW.TabIndex = 66;
		this.RBWPro.AutoSize = true;
		this.RBWPro.Enabled = false;
		System.Windows.Forms.RadioButton rBWPro = this.RBWPro;
		location = new System.Drawing.Point(187, 13);
		rBWPro.Location = location;
		this.RBWPro.Name = "RBWPro";
		System.Windows.Forms.RadioButton rBWPro2 = this.RBWPro;
		size = new System.Drawing.Size(61, 17);
		rBWPro2.Size = size;
		this.RBWPro.TabIndex = 63;
		this.RBWPro.Text = "propio";
		this.RBWPro.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(13, 15);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(82, 13);
		label4.Size = size;
		this.Label1.TabIndex = 64;
		this.Label1.Text = "Formato Web";
		this.RBWGlo.AutoSize = true;
		this.RBWGlo.Checked = true;
		this.RBWGlo.Enabled = false;
		System.Windows.Forms.RadioButton rBWGlo = this.RBWGlo;
		location = new System.Drawing.Point(105, 13);
		rBWGlo.Location = location;
		this.RBWGlo.Name = "RBWGlo";
		System.Windows.Forms.RadioButton rBWGlo2 = this.RBWGlo;
		size = new System.Drawing.Size(59, 17);
		rBWGlo2.Size = size;
		this.RBWGlo.TabIndex = 65;
		this.RBWGlo.TabStop = true;
		this.RBWGlo.Text = "global";
		this.RBWGlo.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label18;
		location = new System.Drawing.Point(27, 36);
		label5.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label6 = this.Label18;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.Label18.TabIndex = 154;
		this.Label18.Text = "Plural";
		this.TBPlural1.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural = this.TBPlural1;
		location = new System.Drawing.Point(70, 32);
		tBPlural.Location = location;
		this.TBPlural1.MaxLength = 50;
		this.TBPlural1.Name = "TBPlural1";
		this.TBPlural1.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural2 = this.TBPlural1;
		size = new System.Drawing.Size(151, 23);
		tBPlural2.Size = size;
		this.TBPlural1.TabIndex = 153;
		this.L1.AutoSize = true;
		this.L1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l = this.L1;
		location = new System.Drawing.Point(14, 178);
		l.Location = location;
		this.L1.Name = "L1";
		System.Windows.Forms.Label l2 = this.L1;
		size = new System.Drawing.Size(16, 13);
		l2.Size = size;
		this.L1.TabIndex = 147;
		this.L1.Text = "#";
		this.TBCodigo1.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo1;
		location = new System.Drawing.Point(193, 7);
		tBCodigo.Location = location;
		this.TBCodigo1.MaxLength = 5;
		this.TBCodigo1.Name = "TBCodigo1";
		this.TBCodigo1.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo1;
		size = new System.Drawing.Size(28, 23);
		tBCodigo2.Size = size;
		this.TBCodigo1.TabIndex = 67;
		this.TBCodigo1.Visible = false;
		this.GBEle1Adi1.Controls.Add(this.Label30);
		this.GBEle1Adi1.Controls.Add(this.TBAdicionalE1);
		this.GBEle1Adi1.Controls.Add(this.Label23);
		this.GBEle1Adi1.Controls.Add(this.TBCupoE1);
		this.GBEle1Adi1.Controls.Add(this.Label24);
		this.GBEle1Adi1.Controls.Add(this.TBInicialE1);
		System.Windows.Forms.GroupBox gBEle1Adi3 = this.GBEle1Adi1;
		location = new System.Drawing.Point(308, 65);
		gBEle1Adi3.Location = location;
		this.GBEle1Adi1.Name = "GBEle1Adi1";
		System.Windows.Forms.GroupBox gBEle1Adi4 = this.GBEle1Adi1;
		size = new System.Drawing.Size(324, 62);
		gBEle1Adi4.Size = size;
		this.GBEle1Adi1.TabIndex = 65;
		this.GBEle1Adi1.TabStop = false;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label30;
		location = new System.Drawing.Point(248, 11);
		label7.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label8 = this.Label30;
		size = new System.Drawing.Size(36, 13);
		label8.Size = size;
		this.Label30.TabIndex = 60;
		this.Label30.Text = "Salto";
		this.TBAdicionalE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBAdicionalE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAdicionalE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAdicionalE = this.TBAdicionalE1;
		location = new System.Drawing.Point(228, 28);
		tBAdicionalE.Location = location;
		this.TBAdicionalE1.MaxLength = 8;
		this.TBAdicionalE1.Name = "TBAdicionalE1";
		this.TBAdicionalE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBAdicionalE2 = this.TBAdicionalE1;
		size = new System.Drawing.Size(75, 23);
		tBAdicionalE2.Size = size;
		this.TBAdicionalE1.TabIndex = 59;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label23;
		location = new System.Drawing.Point(145, 11);
		label9.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label10 = this.Label23;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label23.TabIndex = 58;
		this.Label23.Text = "Rango";
		this.TBCupoE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBCupoE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCupoE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCupoE = this.TBCupoE1;
		location = new System.Drawing.Point(126, 28);
		tBCupoE.Location = location;
		this.TBCupoE1.MaxLength = 8;
		this.TBCupoE1.Name = "TBCupoE1";
		this.TBCupoE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBCupoE2 = this.TBCupoE1;
		size = new System.Drawing.Size(75, 23);
		tBCupoE2.Size = size;
		this.TBCupoE1.TabIndex = 57;
		System.Windows.Forms.Label label11 = this.Label24;
		location = new System.Drawing.Point(12, 11);
		label11.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label12 = this.Label24;
		size = new System.Drawing.Size(110, 12);
		label12.Size = size;
		this.Label24.TabIndex = 56;
		this.Label24.Text = "Correlativo Base";
		this.TBInicialE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBInicialE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBInicialE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInicialE = this.TBInicialE1;
		location = new System.Drawing.Point(25, 28);
		tBInicialE.Location = location;
		this.TBInicialE1.MaxLength = 8;
		this.TBInicialE1.Name = "TBInicialE1";
		this.TBInicialE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBInicialE2 = this.TBInicialE1;
		size = new System.Drawing.Size(75, 23);
		tBInicialE2.Size = size;
		this.TBInicialE1.TabIndex = 55;
		System.Windows.Forms.Button bModificarE = this._BModificarE1;
		location = new System.Drawing.Point(84, 507);
		bModificarE.Location = location;
		this._BModificarE1.Name = "BModificarE1";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE1;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE1.TabIndex = 61;
		this._BModificarE1.Text = "Modificar";
		this._BModificarE1.UseVisualStyleBackColor = true;
		this._BCambiarE1.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCambiarE = this._BCambiarE1;
		location = new System.Drawing.Point(229, 7);
		bCambiarE.Location = location;
		this._BCambiarE1.Name = "BCambiarE1";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE1;
		size = new System.Drawing.Size(68, 24);
		bCambiarE2.Size = size;
		this._BCambiarE1.TabIndex = 60;
		this._BCambiarE1.Text = "Cambiar";
		this._BCambiarE1.UseVisualStyleBackColor = true;
		this._DGVElemento1.AllowUserToAddRows = false;
		this._DGVElemento1.AllowUserToDeleteRows = false;
		this._DGVElemento1.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this._DGVElemento1;
		location = new System.Drawing.Point(11, 193);
		dGVElemento.Location = location;
		this._DGVElemento1.Name = "DGVElemento1";
		this._DGVElemento1.RowHeadersWidth = 24;
		this._DGVElemento1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVElemento2 = this._DGVElemento1;
		size = new System.Drawing.Size(285, 308);
		dGVElemento2.Size = size;
		this._DGVElemento1.TabIndex = 59;
		System.Windows.Forms.Button bCrearE = this._BCrearE1;
		location = new System.Drawing.Point(11, 507);
		bCrearE.Location = location;
		this._BCrearE1.Name = "BCrearE1";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE1;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE1.TabIndex = 58;
		this._BCrearE1.Text = "Crear";
		this._BCrearE1.UseVisualStyleBackColor = true;
		this.GBElemento1.Controls.Add(this.CHSelE2);
		this.GBElemento1.Controls.Add(this.TBCuposE1);
		this.GBElemento1.Controls.Add(this.Label3);
		this.GBElemento1.Controls.Add(this.CHSelE1);
		this.GBElemento1.Controls.Add(this.CHSIR);
		this.GBElemento1.Controls.Add(this.CHBE1);
		this.GBElemento1.Controls.Add(this.Label13);
		this.GBElemento1.Controls.Add(this.TBIdE1);
		this.GBElemento1.Controls.Add(this.Label14);
		this.GBElemento1.Controls.Add(this.TBNombreE1);
		this.GBElemento1.Controls.Add(this.Label15);
		this.GBElemento1.Controls.Add(this.TBCodigoE1);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento1;
		location = new System.Drawing.Point(11, 57);
		gBElemento.Location = location;
		this.GBElemento1.Name = "GBElemento1";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento1;
		size = new System.Drawing.Size(285, 121);
		gBElemento2.Size = size;
		this.GBElemento1.TabIndex = 55;
		this.GBElemento1.TabStop = false;
		this.CHSelE2.AutoSize = true;
		this.CHSelE2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHSelE2.Enabled = false;
		System.Windows.Forms.CheckBox cHSelE = this.CHSelE2;
		location = new System.Drawing.Point(197, 80);
		cHSelE.Location = location;
		this.CHSelE2.Name = "CHSelE2";
		System.Windows.Forms.CheckBox cHSelE2 = this.CHSelE2;
		size = new System.Drawing.Size(78, 17);
		cHSelE2.Size = size;
		this.CHSelE2.TabIndex = 67;
		this.CHSelE2.Text = "Apartado";
		this.CHSelE2.UseVisualStyleBackColor = true;
		this.TBCuposE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBCuposE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCuposE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCuposE = this.TBCuposE1;
		location = new System.Drawing.Point(67, 90);
		tBCuposE.Location = location;
		this.TBCuposE1.MaxLength = 3;
		this.TBCuposE1.Name = "TBCuposE1";
		this.TBCuposE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBCuposE2 = this.TBCuposE1;
		size = new System.Drawing.Size(44, 23);
		tBCuposE2.Size = size;
		this.TBCuposE1.TabIndex = 66;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(8, 93);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(43, 13);
		label14.Size = size;
		this.Label3.TabIndex = 65;
		this.Label3.Text = "Cupos";
		this.CHSelE1.AutoSize = true;
		this.CHSelE1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHSelE1.Enabled = false;
		System.Windows.Forms.CheckBox cHSelE3 = this.CHSelE1;
		location = new System.Drawing.Point(207, 64);
		cHSelE3.Location = location;
		this.CHSelE1.Name = "CHSelE1";
		System.Windows.Forms.CheckBox cHSelE4 = this.CHSelE1;
		size = new System.Drawing.Size(68, 17);
		cHSelE4.Size = size;
		this.CHSelE1.TabIndex = 63;
		this.CHSelE1.Text = "Selecto";
		this.CHSelE1.UseVisualStyleBackColor = true;
		this.CHSIR.AutoSize = true;
		this.CHSIR.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHSIR.Enabled = false;
		System.Windows.Forms.CheckBox cHSIR = this.CHSIR;
		location = new System.Drawing.Point(131, 96);
		cHSIR.Location = location;
		this.CHSIR.Name = "CHSIR";
		System.Windows.Forms.CheckBox cHSIR2 = this.CHSIR;
		size = new System.Drawing.Size(144, 17);
		cHSIR2.Size = size;
		this.CHSIR.TabIndex = 62;
		this.CHSIR.Text = "Sólo Ingreso remoto";
		this.CHSIR.UseVisualStyleBackColor = true;
		this.CHBE1.AutoSize = true;
		this.CHBE1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHBE1.Enabled = false;
		System.Windows.Forms.CheckBox cHBE = this.CHBE1;
		location = new System.Drawing.Point(193, 17);
		cHBE.Location = location;
		this.CHBE1.Name = "CHBE1";
		System.Windows.Forms.CheckBox cHBE2 = this.CHBE1;
		size = new System.Drawing.Size(82, 17);
		cHBE2.Size = size;
		this.CHBE1.TabIndex = 62;
		this.CHBE1.Text = "Habilitado";
		this.CHBE1.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(7, 69);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(56, 13);
		label16.Size = size;
		this.Label13.TabIndex = 60;
		this.Label13.Text = "Id/Desc.";
		this.TBIdE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE = this.TBIdE1;
		location = new System.Drawing.Point(67, 65);
		tBIdE.Location = location;
		this.TBIdE1.MaxLength = 25;
		this.TBIdE1.Name = "TBIdE1";
		this.TBIdE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE2 = this.TBIdE1;
		size = new System.Drawing.Size(128, 23);
		tBIdE2.Size = size;
		this.TBIdE1.TabIndex = 59;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label14;
		location = new System.Drawing.Point(7, 44);
		label17.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label18 = this.Label14;
		size = new System.Drawing.Size(52, 13);
		label18.Size = size;
		this.Label14.TabIndex = 58;
		this.Label14.Text = "Nombre";
		this.TBNombreE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE = this.TBNombreE1;
		location = new System.Drawing.Point(67, 40);
		tBNombreE.Location = location;
		this.TBNombreE1.MaxLength = 50;
		this.TBNombreE1.Name = "TBNombreE1";
		this.TBNombreE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE2 = this.TBNombreE1;
		size = new System.Drawing.Size(207, 23);
		tBNombreE2.Size = size;
		this.TBNombreE1.TabIndex = 57;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label15;
		location = new System.Drawing.Point(7, 19);
		label19.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label20 = this.Label15;
		size = new System.Drawing.Size(47, 13);
		label20.Size = size;
		this.Label15.TabIndex = 56;
		this.Label15.Text = "Código";
		this.TBCodigoE1.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE1;
		location = new System.Drawing.Point(67, 15);
		tBCodigoE.Location = location;
		this.TBCodigoE1.MaxLength = 5;
		this.TBCodigoE1.Name = "TBCodigoE1";
		this.TBCodigoE1.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE1;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE1.TabIndex = 55;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label16;
		location = new System.Drawing.Point(6, 11);
		label21.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label22 = this.Label16;
		size = new System.Drawing.Size(60, 13);
		label22.Size = size;
		this.Label16.TabIndex = 54;
		this.Label16.Text = "Elemento";
		this.TBElemento1.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento = this.TBElemento1;
		location = new System.Drawing.Point(70, 7);
		tBElemento.Location = location;
		this.TBElemento1.MaxLength = 50;
		this.TBElemento1.Name = "TBElemento1";
		this.TBElemento1.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento2 = this.TBElemento1;
		size = new System.Drawing.Size(151, 23);
		tBElemento2.Size = size;
		this.TBElemento1.TabIndex = 53;
		this.GBCorWeb.Controls.Add(this.Label29);
		this.GBCorWeb.Controls.Add(this.TBWeb);
		this.GBCorWeb.Controls.Add(this.Label26);
		this.GBCorWeb.Controls.Add(this.TBAcceso);
		System.Windows.Forms.GroupBox gBCorWeb = this.GBCorWeb;
		location = new System.Drawing.Point(308, 119);
		gBCorWeb.Location = location;
		this.GBCorWeb.Name = "GBCorWeb";
		System.Windows.Forms.GroupBox gBCorWeb2 = this.GBCorWeb;
		size = new System.Drawing.Size(324, 51);
		gBCorWeb2.Size = size;
		this.GBCorWeb.TabIndex = 69;
		this.GBCorWeb.TabStop = false;
		System.Windows.Forms.Label label23 = this.Label29;
		location = new System.Drawing.Point(12, 14);
		label23.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label24 = this.Label29;
		size = new System.Drawing.Size(76, 31);
		label24.Size = size;
		this.Label29.TabIndex = 56;
		this.Label29.Text = "Correlativo Web";
		this.TBWeb.BackColor = System.Drawing.SystemColors.Control;
		this.TBWeb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBWeb.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBWeb = this.TBWeb;
		location = new System.Drawing.Point(90, 17);
		tBWeb.Location = location;
		this.TBWeb.MaxLength = 8;
		this.TBWeb.Name = "TBWeb";
		this.TBWeb.ReadOnly = true;
		System.Windows.Forms.TextBox tBWeb2 = this.TBWeb;
		size = new System.Drawing.Size(75, 23);
		tBWeb2.Size = size;
		this.TBWeb.TabIndex = 55;
		System.Windows.Forms.Label label25 = this.Label26;
		location = new System.Drawing.Point(176, 14);
		label25.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label26 = this.Label26;
		size = new System.Drawing.Size(47, 28);
		label26.Size = size;
		this.Label26.TabIndex = 56;
		this.Label26.Text = "Acceso    Web";
		this.TBAcceso.BackColor = System.Drawing.SystemColors.Control;
		this.TBAcceso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAcceso.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAcceso = this.TBAcceso;
		location = new System.Drawing.Point(227, 17);
		tBAcceso.Location = location;
		this.TBAcceso.MaxLength = 8;
		this.TBAcceso.Name = "TBAcceso";
		this.TBAcceso.ReadOnly = true;
		System.Windows.Forms.TextBox tBAcceso2 = this.TBAcceso;
		size = new System.Drawing.Size(75, 23);
		tBAcceso2.Size = size;
		this.TBAcceso.TabIndex = 55;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE1;
		location = new System.Drawing.Point(155, 507);
		bEliminarE.Location = location;
		this._BEliminarE1.Name = "BEliminarE1";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE1;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE1.TabIndex = 62;
		this._BEliminarE1.Text = "Eliminar";
		this._BEliminarE1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE1;
		location = new System.Drawing.Point(156, 507);
		bAceptarE.Location = location;
		this._BAceptarE1.Name = "BAceptarE1";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE1;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE1.TabIndex = 56;
		this._BAceptarE1.Text = "Aceptar";
		this._BAceptarE1.UseVisualStyleBackColor = true;
		this._BAceptarE1.Visible = false;
		System.Windows.Forms.Button bListarE = this._BListarE1;
		location = new System.Drawing.Point(229, 507);
		bListarE.Location = location;
		this._BListarE1.Name = "BListarE1";
		System.Windows.Forms.Button bListarE2 = this._BListarE1;
		size = new System.Drawing.Size(67, 24);
		bListarE2.Size = size;
		this._BListarE1.TabIndex = 63;
		this._BListarE1.Text = "Exportar";
		this._BListarE1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE1;
		location = new System.Drawing.Point(228, 507);
		bCancelarE.Location = location;
		this._BCancelarE1.Name = "BCancelarE1";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE1;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE1.TabIndex = 57;
		this._BCancelarE1.Text = "Cancelar";
		this._BCancelarE1.UseVisualStyleBackColor = true;
		this._BCancelarE1.Visible = false;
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
		this.MSPrincipal.TabIndex = 51;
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
		this._TSMIBasicos.Enabled = false;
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
		this.PEle1G.BackColor = System.Drawing.Color.Transparent;
		this.PEle1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle1G.Controls.Add(this.Label4);
		this.PEle1G.Controls.Add(this.TBUbicacionE1G);
		this.PEle1G.Controls.Add(this.TBCuposE1G);
		this.PEle1G.Controls.Add(this.Label2);
		this.PEle1G.Controls.Add(this._DGVAgrupacion);
		this.PEle1G.Controls.Add(this._BModificarE1G);
		this.PEle1G.Controls.Add(this.Label33);
		this.PEle1G.Controls.Add(this._DGVElemento1G);
		this.PEle1G.Controls.Add(this.TBNombreE1G);
		this.PEle1G.Controls.Add(this.TBCodigoE1G);
		this.PEle1G.Controls.Add(this._BCrearE1G);
		this.PEle1G.Controls.Add(this.BListarE1G);
		this.PEle1G.Controls.Add(this._BCancelarE1G);
		this.PEle1G.Controls.Add(this._BAceptarE1G);
		this.PEle1G.Controls.Add(this._BEliminarE1G);
		System.Windows.Forms.Panel pEle1G = this.PEle1G;
		location = new System.Drawing.Point(677, 62);
		pEle1G.Location = location;
		this.PEle1G.Name = "PEle1G";
		System.Windows.Forms.Panel pEle1G2 = this.PEle1G;
		size = new System.Drawing.Size(309, 472);
		pEle1G2.Size = size;
		this.PEle1G.TabIndex = 53;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(18, 39);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(61, 13);
		label28.Size = size;
		this.Label4.TabIndex = 67;
		this.Label4.Text = "Ubicación";
		this.TBUbicacionE1G.BackColor = System.Drawing.SystemColors.Control;
		this.TBUbicacionE1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacionE1G.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionE1G = this.TBUbicacionE1G;
		location = new System.Drawing.Point(83, 35);
		tBUbicacionE1G.Location = location;
		this.TBUbicacionE1G.MaxLength = 50;
		this.TBUbicacionE1G.Name = "TBUbicacionE1G";
		this.TBUbicacionE1G.ReadOnly = true;
		System.Windows.Forms.TextBox tBUbicacionE1G2 = this.TBUbicacionE1G;
		size = new System.Drawing.Size(205, 23);
		tBUbicacionE1G2.Size = size;
		this.TBUbicacionE1G.TabIndex = 66;
		this.TBCuposE1G.BackColor = System.Drawing.SystemColors.Control;
		this.TBCuposE1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCuposE1G.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCuposE1G = this.TBCuposE1G;
		location = new System.Drawing.Point(83, 61);
		tBCuposE1G.Location = location;
		this.TBCuposE1G.MaxLength = 3;
		this.TBCuposE1G.Name = "TBCuposE1G";
		this.TBCuposE1G.ReadOnly = true;
		System.Windows.Forms.TextBox tBCuposE1G2 = this.TBCuposE1G;
		size = new System.Drawing.Size(44, 23);
		tBCuposE1G2.Size = size;
		this.TBCuposE1G.TabIndex = 65;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label2;
		location = new System.Drawing.Point(18, 64);
		label29.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label30 = this.Label2;
		size = new System.Drawing.Size(43, 13);
		label30.Size = size;
		this.Label2.TabIndex = 64;
		this.Label2.Text = "Cupos";
		this._DGVAgrupacion.AllowUserToAddRows = false;
		this._DGVAgrupacion.AllowUserToDeleteRows = false;
		this._DGVAgrupacion.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVAgrupacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVAgrupacion3 = this._DGVAgrupacion;
		location = new System.Drawing.Point(83, 93);
		dGVAgrupacion3.Location = location;
		this._DGVAgrupacion.MultiSelect = false;
		this._DGVAgrupacion.Name = "DGVAgrupacion";
		this._DGVAgrupacion.ReadOnly = true;
		this._DGVAgrupacion.RowHeadersVisible = false;
		this._DGVAgrupacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVAgrupacion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVAgrupacion4 = this._DGVAgrupacion;
		size = new System.Drawing.Size(206, 133);
		dGVAgrupacion4.Size = size;
		this._DGVAgrupacion.TabIndex = 59;
		System.Windows.Forms.Button bModificarE1G = this._BModificarE1G;
		location = new System.Drawing.Point(83, 439);
		bModificarE1G.Location = location;
		this._BModificarE1G.Name = "BModificarE1G";
		System.Windows.Forms.Button bModificarE1G2 = this._BModificarE1G;
		size = new System.Drawing.Size(67, 24);
		bModificarE1G2.Size = size;
		this._BModificarE1G.TabIndex = 61;
		this._BModificarE1G.Text = "Modificar";
		this._BModificarE1G.UseVisualStyleBackColor = true;
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label33;
		location = new System.Drawing.Point(18, 13);
		label31.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label32 = this.Label33;
		size = new System.Drawing.Size(52, 13);
		label32.Size = size;
		this.Label33.TabIndex = 58;
		this.Label33.Text = "Nombre";
		this._DGVElemento1G.AllowUserToAddRows = false;
		this._DGVElemento1G.AllowUserToDeleteRows = false;
		this._DGVElemento1G.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento1G.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento1G = this._DGVElemento1G;
		location = new System.Drawing.Point(11, 234);
		dGVElemento1G.Location = location;
		this._DGVElemento1G.Name = "DGVElemento1G";
		this._DGVElemento1G.ReadOnly = true;
		this._DGVElemento1G.RowHeadersWidth = 24;
		this._DGVElemento1G.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento1G.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVElemento1G2 = this._DGVElemento1G;
		size = new System.Drawing.Size(285, 199);
		dGVElemento1G2.Size = size;
		this._DGVElemento1G.TabIndex = 59;
		this.TBNombreE1G.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE1G.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE1G = this.TBNombreE1G;
		location = new System.Drawing.Point(83, 9);
		tBNombreE1G.Location = location;
		this.TBNombreE1G.MaxLength = 50;
		this.TBNombreE1G.Name = "TBNombreE1G";
		this.TBNombreE1G.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE1G2 = this.TBNombreE1G;
		size = new System.Drawing.Size(205, 23);
		tBNombreE1G2.Size = size;
		this.TBNombreE1G.TabIndex = 57;
		this.TBCodigoE1G.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE1G.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE1G = this.TBCodigoE1G;
		location = new System.Drawing.Point(27, 93);
		tBCodigoE1G.Location = location;
		this.TBCodigoE1G.MaxLength = 2;
		this.TBCodigoE1G.Name = "TBCodigoE1G";
		this.TBCodigoE1G.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE1G2 = this.TBCodigoE1G;
		size = new System.Drawing.Size(44, 23);
		tBCodigoE1G2.Size = size;
		this.TBCodigoE1G.TabIndex = 55;
		this.TBCodigoE1G.Visible = false;
		System.Windows.Forms.Button bCrearE1G = this._BCrearE1G;
		location = new System.Drawing.Point(10, 439);
		bCrearE1G.Location = location;
		this._BCrearE1G.Name = "BCrearE1G";
		System.Windows.Forms.Button bCrearE1G2 = this._BCrearE1G;
		size = new System.Drawing.Size(67, 24);
		bCrearE1G2.Size = size;
		this._BCrearE1G.TabIndex = 58;
		this._BCrearE1G.Text = "Crear";
		this._BCrearE1G.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bListarE1G = this.BListarE1G;
		location = new System.Drawing.Point(229, 439);
		bListarE1G.Location = location;
		this.BListarE1G.Name = "BListarE1G";
		System.Windows.Forms.Button bListarE1G2 = this.BListarE1G;
		size = new System.Drawing.Size(67, 24);
		bListarE1G2.Size = size;
		this.BListarE1G.TabIndex = 63;
		this.BListarE1G.Text = "Listar";
		this.BListarE1G.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE1G = this._BCancelarE1G;
		location = new System.Drawing.Point(229, 439);
		bCancelarE1G.Location = location;
		this._BCancelarE1G.Name = "BCancelarE1G";
		System.Windows.Forms.Button bCancelarE1G2 = this._BCancelarE1G;
		size = new System.Drawing.Size(67, 24);
		bCancelarE1G2.Size = size;
		this._BCancelarE1G.TabIndex = 57;
		this._BCancelarE1G.Text = "Cancelar";
		this._BCancelarE1G.UseVisualStyleBackColor = true;
		this._BCancelarE1G.Visible = false;
		System.Windows.Forms.Button bAceptarE1G = this._BAceptarE1G;
		location = new System.Drawing.Point(156, 439);
		bAceptarE1G.Location = location;
		this._BAceptarE1G.Name = "BAceptarE1G";
		System.Windows.Forms.Button bAceptarE1G2 = this._BAceptarE1G;
		size = new System.Drawing.Size(67, 24);
		bAceptarE1G2.Size = size;
		this._BAceptarE1G.TabIndex = 56;
		this._BAceptarE1G.Text = "Aceptar";
		this._BAceptarE1G.UseVisualStyleBackColor = true;
		this._BAceptarE1G.Visible = false;
		System.Windows.Forms.Button bEliminarE1G = this._BEliminarE1G;
		location = new System.Drawing.Point(156, 439);
		bEliminarE1G.Location = location;
		this._BEliminarE1G.Name = "BEliminarE1G";
		System.Windows.Forms.Button bEliminarE1G2 = this._BEliminarE1G;
		size = new System.Drawing.Size(67, 24);
		bEliminarE1G2.Size = size;
		this._BEliminarE1G.TabIndex = 62;
		this._BEliminarE1G.Text = "Eliminar";
		this._BEliminarE1G.UseVisualStyleBackColor = true;
		this.LSeleccion.AutoSize = true;
		this.LSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.LSeleccion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lSeleccion = this.LSeleccion;
		location = new System.Drawing.Point(686, 55);
		lSeleccion.Location = location;
		this.LSeleccion.Name = "LSeleccion";
		System.Windows.Forms.Label lSeleccion2 = this.LSeleccion;
		size = new System.Drawing.Size(96, 13);
		lSeleccion2.Size = size;
		this.LSeleccion.TabIndex = 55;
		this.LSeleccion.Text = "Agrupaciones";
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
		location = new System.Drawing.Point(939, 2);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 223;
		this._BRefresco.Tag = "";
		this._BRefresco.Text = "@";
		this._BRefresco.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BRefresco.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.LSeleccion);
		this.Controls.Add(this.PEle1G);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.PEle1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu61_DefinicionesBasicas";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definiciones Básicas]";
		this.PEle1.ResumeLayout(false);
		this.PEle1.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.GBAlcance.ResumeLayout(false);
		this.GBAlcance.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVAgrupacion1).EndInit();
		this.GBAsociados.ResumeLayout(false);
		this.GBAsociados.PerformLayout();
		this.GBEle1Adi2.ResumeLayout(false);
		this.GBEle1Adi2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GBEle1Adi1.ResumeLayout(false);
		this.GBEle1Adi1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento1).EndInit();
		this.GBElemento1.ResumeLayout(false);
		this.GBElemento1.PerformLayout();
		this.GBCorWeb.ResumeLayout(false);
		this.GBCorWeb.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.PEle1G.ResumeLayout(false);
		this.PEle1G.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVAgrupacion).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento1G).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DefinicionesBas_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Elementos Básicos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Elementos Básicos]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if (servidorlab.Contains("10.10.1.31"))
		{
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "H", TextCompare: false) == 0)
			{
				servidorh = servidorlab;
				servidorl = "Provider=SQLOLEDB;data source=10.10.1.31; initial catalog=labocenter; user id=sa; password=Labocenter123;";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "L", TextCompare: false) == 0)
			{
				servidorl = servidorlab;
				servidorh = "Provider=SQLOLEDB;data source=10.10.1.31; initial catalog=histopatologia; user id=sa; password=Labocenter123;";
			}
		}
		servidorweb = MyProject.Forms.Menu00_Base.LWeb.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		finicio = Conversions.ToDate(Class4.FechaInicio());
		LeerParametrizacion();
		if (Operators.CompareString(servidorweb, "?", TextCompare: false) == 0)
		{
			activoweb = false;
		}
		FijarColumnas();
		LeerNombres();
		LeerFormatos();
		LeerProcedencias();
		LeerElemento1();
		LeerAgrupaciones();
		LeerAsociados();
		if (Operators.CompareString(Strings.Mid(perfil, 36, 1), "1", TextCompare: false) == 0)
		{
			PEle1.Enabled = true;
		}
		else
		{
			PEle1.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 36, 1), "1", TextCompare: false) == 0)
		{
			PEle1G.Enabled = true;
		}
		else
		{
			PEle1G.Enabled = false;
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

	private void DefinBas_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void Refrescar()
	{
		LeerNombres();
		LeerFormatos();
		proceso1 = true;
		proceso2 = true;
		proceso3 = true;
		proceso1G = true;
		LeerElemento1();
		HabilitarBotones1();
		DesHabilitarTextos1();
		LeerAgrupaciones();
		HabilitarBotones1G();
		DesHabilitarTextos1G();
		proceso1 = false;
		proceso2 = false;
		proceso3 = false;
		proceso1G = false;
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
			TSMIBasicos.Enabled = false;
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

	public void FijarColumnas()
	{
		DataGridView dGVElemento = DGVElemento1;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("I/D", "I/D");
		dGVElemento.Columns.Add("hab", "hab");
		dGVElemento.Columns.Add("sel", "sel");
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[0].ReadOnly = true;
		dGVElemento.Columns[1].Width = 130;
		dGVElemento.Columns[1].ReadOnly = true;
		dGVElemento.Columns[2].Width = 40;
		dGVElemento.Columns[2].ReadOnly = true;
		dGVElemento.Columns[3].Visible = false;
		dGVElemento.Columns[4].Visible = false;
		dGVElemento.Columns.Add("inicial", "inicial");
		dGVElemento.Columns.Add("cupo", "cupo");
		dGVElemento.Columns.Add("formato", "formato");
		dGVElemento.Columns.Add("formatow", "formatow");
		dGVElemento.Columns.Add("base", "base");
		dGVElemento.Columns.Add("adicional", "adicional");
		dGVElemento.Columns.Add("grupo", "grupo");
		dGVElemento.Columns[5].Visible = false;
		dGVElemento.Columns[6].Visible = false;
		dGVElemento.Columns[7].Visible = false;
		dGVElemento.Columns[8].Visible = false;
		dGVElemento.Columns[9].Visible = false;
		dGVElemento.Columns[10].Visible = false;
		dGVElemento.Columns[11].Visible = false;
		dGVElemento.Columns.Add("remoto", "remoto");
		dGVElemento.Columns[12].Visible = false;
		dGVElemento.Columns.Add("pendientes", "pendientes");
		dGVElemento.Columns[13].Visible = false;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "+";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVElemento.Columns.Add(dataGridViewCheckBoxColumn);
		dGVElemento.Columns[14].Width = 25;
		dGVElemento.Columns.Add("", "");
		dGVElemento.Columns[15].Width = 15;
		dGVElemento = null;
		DataGridView dGVElemento1G = DGVElemento1G;
		dGVElemento1G.Columns.Clear();
		dGVElemento1G.Columns.Add("codigo", "codigo");
		dGVElemento1G.Columns.Add("Nombre", "Nombre");
		dGVElemento1G.Columns.Add("cupos", "cupos");
		dGVElemento1G.Columns.Add("ubicacion", "ubicacion");
		dGVElemento1G.Columns.Add("contenido", "contenido");
		dGVElemento1G.Columns[0].Visible = false;
		dGVElemento1G.Columns[1].Width = 235;
		dGVElemento1G.Columns[2].Visible = false;
		dGVElemento1G.Columns[3].Visible = false;
		dGVElemento1G.Columns[4].Visible = false;
		dGVElemento1G.Columns.Add("", "");
		dGVElemento1G.Columns[5].Width = 15;
		dGVElemento1G = null;
		DataGridView dGVAgrupacion = DGVAgrupacion;
		dGVAgrupacion.Columns.Clear();
		dGVAgrupacion.Columns.Add("codigo", "codigo");
		dGVAgrupacion.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "Marcar";
		dataGridViewCheckBoxColumn2.HeaderText = "+";
		dGVAgrupacion.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVAgrupacion.Columns[2].Width = 20;
		dGVAgrupacion.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVAgrupacion.Columns[0].Visible = false;
		dGVAgrupacion.Columns[1].Width = 165;
		dGVAgrupacion.Columns.Add("", "");
		dGVAgrupacion.Columns[3].Width = 15;
		dGVAgrupacion = null;
		DataGridView dGVAgrupacion2 = DGVAgrupacion1;
		dGVAgrupacion2.Columns.Clear();
		dGVAgrupacion2.Columns.Add("codigo", "codigo");
		dGVAgrupacion2.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn3.Name = "Marcar";
		dataGridViewCheckBoxColumn3.HeaderText = "+";
		dGVAgrupacion2.Columns.Add(dataGridViewCheckBoxColumn3);
		dGVAgrupacion2.Columns[2].Width = 20;
		dGVAgrupacion2.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVAgrupacion2.Columns[0].Visible = false;
		dGVAgrupacion2.Columns[1].Width = 165;
		dGVAgrupacion2.Columns.Add("", "");
		dGVAgrupacion2.Columns[3].Width = 15;
		dGVAgrupacion2 = null;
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

	private void LeerFormatos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'procedencias' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			CBFormato.Items.Clear();
			CBFormatoW.Items.Clear();
			while (oleDbDataReader.Read())
			{
				if (Operators.CompareString(oleDbDataReader["numero"].ToString(), "0", TextCompare: false) != 0)
				{
					CBFormato.Items.Add(oleDbDataReader["numero"].ToString());
					CBFormatoW.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
			CBFormato.Items.Add("");
			CBFormatoW.Items.Add("");
		}
	}

	private void LeerNombres()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'E' AND numero= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBElemento1.Text = oleDbDataReader["nombre"].ToString();
				TBCodigo1.Text = oleDbDataReader["numero"].ToString();
				TBPlural1.Text = oleDbDataReader["plural"].ToString();
				string left = oleDbDataReader["asociados"].ToString();
				if (Operators.CompareString(left, "Ing", TextCompare: false) == 0)
				{
					RBIngreso.Checked = true;
				}
				if (Operators.CompareString(left, "Etq", TextCompare: false) == 0)
				{
					RBEtiquetas.Checked = true;
				}
				if (Operators.CompareString(left, "Rec", TextCompare: false) == 0)
				{
					RBRecepcion.Checked = true;
				}
			}
		}
	}

	public void LeerProcedencias()
	{
		DGVAgrupacion.Rows.Clear();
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
					DGVAgrupacion.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), false);
				}
			}
		}
	}

	public void LeerElemento1()
	{
		DGVElemento1.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L ORDER BY nombre", oleDbConnection);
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
						DGVElemento1.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["inicial"].ToString(), oleDbDataReader["cupo"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["formatoweb"].ToString(), oleDbDataReader["grupo"].ToString(), oleDbDataReader["alternativa"].ToString(), text, oleDbDataReader["sigla"].ToString(), oleDbDataReader["comportamientoweb"].ToString());
					}
				}
			}
			L1.Text = (DGVElemento1.Rows.Count - 1).ToString();
		}
	}

	public void LeerAgrupaciones()
	{
		DGVElemento1G.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM agrupacionesL WHERE numero= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento1G.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["asociado"].ToString(), oleDbDataReader["subcarpeta"].ToString(), oleDbDataReader["contenido"].ToString());
				}
			}
		}
	}

	public void LeerAsociados()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE habilitado= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVAgrupacion1.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
				}
			}
		}
	}

	private void BCambiarE1_Click(object sender, EventArgs e)
	{
		GBElemento1.Enabled = false;
		DGVElemento1.Enabled = false;
		TBElemento1.ReadOnly = false;
		TBPlural1.ReadOnly = false;
		RBIngreso.Enabled = true;
		RBEtiquetas.Enabled = true;
		RBRecepcion.Enabled = true;
		GBAlcance.Enabled = false;
		DesHabilitarBotones1();
		renombrar1 = true;
		TBElemento1.Focus();
	}

	private void BCrearE1_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones1();
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "L", TextCompare: false) == 0)
		{
			CHDual.Checked = true;
		}
		else
		{
			CHDual.Checked = false;
		}
		proceso1 = true;
		renombrar1 = false;
		nuevo1 = true;
		LimpiarTextos1();
		HabilitarTextos1();
		TBCodigoE1.Focus();
	}

	private void BCrearE1G_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones1G();
		proceso1G = true;
		nuevo1G = true;
		LimpiarTextos1G();
		HabilitarTextos1G();
		TBNombreE1G.Focus();
	}

	private void BModificarE1_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones1();
				CHDual.Checked = false;
				nuevo1 = false;
				HabilitarTextos1();
				proceso1 = true;
				LeerContenidoElemento1();
				actual = TBCodigoE1.Text;
				TBNombreE1.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE1G_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones1G();
				nuevo1G = false;
				HabilitarTextos1G();
				proceso1G = true;
				LeerContenidoElemento1G();
				TBNombreE1G.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptarE1_Click(object sender, EventArgs e)
	{
		checked
		{
			if (renombrar1)
			{
				if (Operators.CompareString(TBElemento1.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBElemento1.Focus();
					return;
				}
				string text = default;
				if (RBIngreso.Checked)
				{
					text = "Ing";
				}
				if (RBEtiquetas.Checked)
				{
					text = "Etq";
				}
				if (RBRecepcion.Checked)
				{
					text = "Rec";
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento1.Text + "', plural= '" + TBPlural1.Text + "', asociados= '" + text + "' WHERE numero= '" + TBCodigo1.Text + "'";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				RBIngreso.Enabled = false;
				RBEtiquetas.Enabled = false;
				RBRecepcion.Enabled = false;
			}
			else
			{
				if (nuevo1 & (Operators.CompareString(TBCodigoE1.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE1.Focus();
					return;
				}
				if (Operators.CompareString(TBNombreE1.Text, "", TextCompare: false) == 0)
				{
					MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE1.Focus();
					return;
				}
				if (nuevo1 & ExisteElemento(1, TBCodigoE1.Text))
				{
					MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigoE1.Focus();
					return;
				}
				if (nuevo1 & ExisteNombre(1, TBNombreE1.Text))
				{
					MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombreE1.Focus();
					return;
				}
				if ((!nuevo1 & (Operators.CompareString(TBCodigoE1.Text, actual, TextCompare: false) != 0)) && MessageBox.Show("cambiar código " + actual + " por nuevo código " + TBCodigoE1.Text + " permanentemente?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					if (BuscarCodigo("elementos1L", TBCodigoE1.Text))
					{
						MessageBox.Show("este Código ya está asignado a otro Registro", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						TBCodigoE1.Focus();
						return;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					string cmdText2 = "UPDATE elementos1L SET codigo= '" + TBCodigoE1.Text + "' WHERE codigo= '" + actual + "'";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					int num = finicio.Year * 100 + finicio.Month;
					int num2 = DateTime.Now.Year * 100 + DateTime.Now.Month;
					int num3 = num;
					while (num3 <= num2)
					{
						cmdText2 = "UPDATE ordenesL" + num3 + " SET elemento1= '" + TBCodigoE1.Text + "' WHERE elemento1= '" + actual + "'";
						oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						num3++;
						if (Operators.CompareString(Strings.Mid(num3.ToString(), 5, 2), "13", TextCompare: false) == 0)
						{
							num3 += 88;
						}
					}
				}
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				string text2 = "";
				string text3 = "0";
				int num8 = 0;
				string text4 = "";
				string text5 = "";
				string sDest = "00000";
				if (CHBE1.Checked)
				{
					num4 = 1;
				}
				text5 = ((!CHSIR.Checked) ? "0" : "1");
				if (!CHSelE1.Checked & !CHSelE2.Checked)
				{
					num5 = 0;
				}
				if (CHSelE1.Checked & !CHSelE2.Checked)
				{
					num5 = 1;
				}
				if (!CHSelE1.Checked & CHSelE2.Checked)
				{
					num5 = 2;
				}
				if (CHSelE1.Checked & CHSelE2.Checked)
				{
					num5 = 3;
				}
				if (Operators.CompareString(TBInicialE1.Text, "", TextCompare: false) == 0)
				{
					TBInicialE1.Text = "0";
				}
				if (Operators.CompareString(TBCupoE1.Text, "", TextCompare: false) == 0)
				{
					TBCupoE1.Text = "0";
				}
				if (Operators.CompareString(TBAdicionalE1.Text, "", TextCompare: false) == 0)
				{
					TBAdicionalE1.Text = "0";
				}
				if (RBFPro.Checked)
				{
					num6 = Conversions.ToInteger(CBFormato.Text);
				}
				if (RBWPro.Checked)
				{
					num7 = Conversions.ToInteger(CBFormatoW.Text);
				}
				if (RBMenos.Checked)
				{
					text3 = "1";
				}
				if (RBSolo.Checked)
				{
					text3 = "2";
				}
				if (RBnI1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "0");
				}
				if (RBIp1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "1");
				}
				if (RBIu1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "2");
				}
				if (RBIa1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "3");
				}
				if (RBP01.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "4");
				}
				if (RBIr1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 1, 1, "5");
				}
				if (CHR1.Checked)
				{
					StringType.MidStmtStr(ref sDest, 5, 1, "1");
				}
				else
				{
					StringType.MidStmtStr(ref sDest, 5, 1, "0");
				}
				if (RBnI2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "0");
				}
				if (RBIp2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "1");
				}
				if (RBIu2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "2");
				}
				if (RBIa2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "3");
				}
				if (RBP02.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "4");
				}
				if (RBIr2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 2, 1, "5");
				}
				if (CHR2.Checked)
				{
					StringType.MidStmtStr(ref sDest, 4, 1, "1");
				}
				else
				{
					StringType.MidStmtStr(ref sDest, 3, 1, "0");
				}
				int num9 = 1;
				string text6 = "";
				string text7 = "";
				string text8 = "";
				int num10 = DGVAgrupacion1.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num13 = num10;
					if (num12 > num13)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVAgrupacion1.Rows[num11].Cells[2].Value, true, TextCompare: false))
					{
						if (nuevo1)
						{
							text6 = text6 + ", asociado" + num9;
							text7 = Conversions.ToString(Operators.AddObject(text7, Operators.ConcatenateObject(Operators.ConcatenateObject(", '", DGVAgrupacion1.Rows[num11].Cells[0].Value), "'")));
						}
						else
						{
							text8 = Conversions.ToString(Operators.AddObject(text8, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(", asociado" + num9, "= '"), DGVAgrupacion1.Rows[num11].Cells[0].Value), "'")));
						}
						num9++;
					}
					num11++;
				}
				int num14 = num9;
				while (true)
				{
					int num15 = num14;
					int num13 = 50;
					if (num15 > num13)
					{
						break;
					}
					if (nuevo1)
					{
						text6 = text6 + ", asociado" + num14;
						text7 += ", ''";
					}
					else
					{
						text8 = text8 + ", asociado" + num14 + "= ''";
					}
					num14++;
				}
				string text9;
				if (nuevo1)
				{
					text9 = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, comportamientoweb, formato, formatoweb, base, bloqueo, grupo" + text6 + ") VALUES (";
					text9 = text9 + "'" + TBCodigoE1.Text + "', '" + TBNombreE1.Text + "', '" + text5 + "', '" + TBIdE1.Text + "', " + Conversions.ToString(num4) + ", " + Conversions.ToString(num5) + ", " + Conversions.ToString(Conversions.ToInteger(TBInicialE1.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(TBCupoE1.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(TBAdicionalE1.Text)) + ", '" + sDest + "', " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", '" + text2 + "', 0, '" + text3 + "'" + text7 + ")";
				}
				else
				{
					text9 = "UPDATE elementos1L SET nombre= '" + TBNombreE1.Text + "', sigla= '" + text5 + "', compacto= '" + TBIdE1.Text + "', habilitado= " + Conversions.ToString(num4) + ", selecto= " + Conversions.ToString(num5) + ", ";
					text9 = text9 + "inicial= " + Conversions.ToString(Conversions.ToInteger(TBInicialE1.Text)) + ", cupo= " + Conversions.ToString(Conversions.ToInteger(TBCupoE1.Text)) + ", alternativa= " + Conversions.ToString(Conversions.ToInteger(TBAdicionalE1.Text)) + ", comportamientoweb= '" + sDest + "', formato= " + Conversions.ToString(num6) + ", formatoweb= " + Conversions.ToString(num7) + ", base= '" + text2 + "', grupo= '" + text3 + "'" + text8 + " WHERE codigo= '" + TBCodigoE1.Text + "'";
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand(text9, oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
				if (activoweb)
				{
					if (Versioned.IsNumeric(TBWeb.Text))
					{
						num8 = Conversions.ToInteger(TBWeb.Text) - 1;
					}
					if (Operators.CompareString(TBAcceso.Text, "", TextCompare: false) != 0)
					{
						text4 = TBAcceso.Text;
					}
					else
					{
						text4 = "1234";
					}
					string text10 = "";
					if (ExisteProcedenciaWeb(TBCodigoE1.Text))
					{
						if ((Operators.CompareString(TBAcceso.Text, "", TextCompare: false) != 0) & (Operators.CompareString(TBWeb.Text, "", TextCompare: false) != 0))
						{
							text10 = "UPDATE procedenciasL SET acceso= '" + TBAcceso.Text + "', correlativo= " + Conversions.ToString(num8) + " WHERE codigo= '" + TBCodigoE1.Text + "'";
						}
						if ((Operators.CompareString(TBAcceso.Text, "", TextCompare: false) != 0) & (Operators.CompareString(TBWeb.Text, "", TextCompare: false) == 0))
						{
							text10 = "UPDATE procedenciasL SET acceso= '" + TBAcceso.Text + "' WHERE codigo= '" + TBCodigoE1.Text + "'";
						}
						if ((Operators.CompareString(TBAcceso.Text, "", TextCompare: false) == 0) & (Operators.CompareString(TBWeb.Text, "", TextCompare: false) != 0))
						{
							text10 = "UPDATE procedenciasL SET correlativo= " + Conversions.ToString(num8) + " WHERE codigo= '" + TBCodigoE1.Text + "'";
						}
					}
					else
					{
						text10 = "INSERT INTO procedenciasL (codigo, nombre, acceso, correlativo, base, impresora, ajustex) VALUES ('" + TBCodigoE1.Text + "', '" + TBNombreE1.Text + "', '" + TBAcceso.Text + "', " + Conversions.ToString(num8) + ", 0, '', 0)";
					}
					if (Operators.CompareString(text10, "", TextCompare: false) != 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorweb);
						OleDbCommand oleDbCommand4 = new OleDbCommand(text10, oleDbConnection4);
						oleDbConnection4.Open();
						object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
						oleDbConnection4.Close();
					}
				}
				if (CHDual.Checked)
				{
					string text11 = default;
					if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "H", TextCompare: false) == 0)
					{
						text11 = servidorh;
					}
					if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "L", TextCompare: false) == 0)
					{
						text11 = servidorl;
					}
					string text12 = TBCodigoE1.Text;
					while (Conversions.ToBoolean(ExisteCodigo(text11, text12)))
					{
						text12 = (Conversions.ToInteger(TBCodigoE1.Text) + 1).ToString();
					}
					text9 = "INSERT INTO elementos1L (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, comportamientoweb, formato, formatoweb, base, bloqueo, grupo) VALUES (";
					text9 = text9 + "'" + text12 + "', '" + TBNombreE1.Text + "', '', '" + TBIdE1.Text + "', " + Conversions.ToString(num4) + ", " + Conversions.ToString(num5) + ", 0, 0, 0, '0000', 0, 0, '', 0, '0')";
					OleDbConnection oleDbConnection5 = new OleDbConnection(text11);
					OleDbCommand oleDbCommand5 = new OleDbCommand(text9, oleDbConnection5);
					oleDbConnection5.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
					oleDbConnection5.Close();
				}
				LeerElemento1();
				DesHabilitarTextos1();
			}
			GBElemento1.Enabled = true;
			DGVElemento1.Enabled = true;
			TBElemento1.ReadOnly = true;
			TBPlural1.ReadOnly = true;
			GBAlcance.Enabled = true;
			HabilitarBotones1();
			Class4.ActivarCambio();
			renombrar1 = false;
			proceso1 = false;
		}
	}

	private void BAceptarE1G_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNombreE1G.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreE1G.Focus();
			return;
		}
		string text = "";
		checked
		{
			int num = DGVAgrupacion.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVAgrupacion.Rows[num2].Cells[2].Value, true, TextCompare: false))
				{
					text += Strings.Mid(Conversions.ToString(Operators.ConcatenateObject(DGVAgrupacion.Rows[num2].Cells[0].Value, "     ")), 1, 5);
				}
				num2++;
			}
			string cmdText;
			if (nuevo1G)
			{
				TBCodigoE1G.Text = SgteCodigo("agrupacionesL");
				cmdText = "INSERT INTO agrupacionesL (numero, codigo, nombre, contenido, asociado, subcarpeta) VALUES (1, '" + TBCodigoE1G.Text + "', '" + TBNombreE1G.Text + "', '" + text + "', '" + TBCuposE1G.Text + "', '" + TBUbicacionE1G.Text + "')";
			}
			else
			{
				cmdText = "UPDATE agrupacionesL SET nombre= '" + TBNombreE1G.Text + "', asociado= '" + TBCuposE1G.Text + "', contenido= '" + text + "', subcarpeta= '" + TBUbicacionE1G.Text + "' WHERE numero= 1 AND codigo= '" + TBCodigoE1G.Text + "'";
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerAgrupaciones();
			DesHabilitarTextos1G();
			LeerContenidoElemento1G();
			DesHabilitarTextos1G();
			DGVElemento1G.Enabled = true;
			HabilitarBotones1G();
			Class4.ActivarCambio();
			proceso1G = false;
		}
	}

	private void BCancelarE1_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento1();
		DesHabilitarTextos1();
		DGVElemento1.Enabled = true;
		TBElemento1.ReadOnly = true;
		TBPlural1.ReadOnly = true;
		RBIngreso.Enabled = false;
		RBEtiquetas.Enabled = false;
		RBRecepcion.Enabled = false;
		HabilitarBotones1();
		renombrar1 = false;
		proceso1 = false;
	}

	private void BCancelarE1G_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento1G();
		DesHabilitarTextos1G();
		DGVElemento1G.Enabled = true;
		HabilitarBotones1G();
		proceso1G = false;
	}

	private void BEliminarE1_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso1 = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementos1L WHERE codigo= '", DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[0].Value), "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LimpiarTextos1();
				LeerElemento1();
				proceso1 = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminarE1_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento1.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento1.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementos1L", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso1 = true;
			LimpiarTextos1();
			LeerElemento1();
			proceso1 = false;
		}
	}

	private void BEliminarE1G_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso1G = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM agrupacionesL WHERE codigo= '", DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[0].Value), "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LeerAgrupaciones();
				proceso1G = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminarE1G_MouseDown(object sender, MouseEventArgs e)
	{
		if (admin && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de Agrupaciones?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de Agrupaciones?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM agrupacionesL", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso1G = true;
			TBCodigoE1G.Text = "";
			TBNombreE1G.Text = "";
			TBCuposE1G.Text = "";
			TBUbicacionE1G.Text = "";
			LeerAgrupaciones();
			proceso1G = false;
		}
	}

	private void BListarE2_Click(object sender, EventArgs e)
	{
		string text = "procedencias.lab";
		string text2 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text2 = "c:\\nobel1.0";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text2 = "c:\\neolab2.0";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text);
				while (oleDbDataReader.Read())
				{
					string text3 = "1234";
					if (activoweb)
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM procedenciasL WHERE codigo= '" + oleDbDataReader["codigo"].ToString() + "'", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								text3 = oleDbDataReader2["acceso"].ToString();
							}
						}
					}
					streamWriter.WriteLine(oleDbDataReader["codigo"].ToString() + ";" + oleDbDataReader["nombre"].ToString() + ";" + text3);
				}
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter.Dispose();
			}
		}
		MessageBox.Show("archivo '" + text2 + "\\" + text + "' generado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BFusionar_Click(object sender, EventArgs e)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVElemento1.Rows.Count - 1;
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
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[num4].Cells[14].Value, true, TextCompare: false))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(DGVElemento1.Rows[num4].Cells[0].Value);
					num++;
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(DGVElemento1.Rows[num4].Cells[0].Value, ", ")));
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
			string text2 = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[0].Value);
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
					text = text + "elemento1= '" + array[num8] + "' OR ";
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
				array2[num2] = "UPDATE ordenesL" + num12 + " SET elemento1= '" + text2 + "' WHERE " + text;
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
					array2[num2] = "DELETE FROM elementos1 WHERE codigo= '" + array[num14] + "'";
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
			LeerElemento1();
		}
	}

	private void BWeb_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_ProcedenciasWeb.ShowDialog();
	}

	private void DGVElemento1_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso1)
			{
				LeerContenidoElemento1();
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

	private void DGVElemento1G_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso1G)
			{
				LeerContenidoElemento1G();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DesHabilitarBotones1()
	{
		BCambiarE1.Visible = false;
		BCrearE1.Visible = false;
		BModificarE1.Visible = false;
		BEliminarE1.Visible = false;
		BListarE1.Visible = false;
		BAceptarE1.Visible = true;
		BCancelarE1.Visible = true;
		BFusionar.Visible = false;
		if (servidorlab.Contains("10.10.1.31") & (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "L", TextCompare: false) == 0))
		{
			CHDual.Visible = true;
		}
	}

	private void DesHabilitarBotones1G()
	{
		BCrearE1G.Visible = false;
		BModificarE1G.Visible = false;
		BEliminarE1G.Visible = false;
		BListarE1G.Visible = false;
		BAceptarE1G.Visible = true;
		BCancelarE1G.Visible = true;
	}

	private void HabilitarBotones1()
	{
		BCambiarE1.Visible = true;
		BCrearE1.Visible = true;
		BModificarE1.Visible = true;
		BEliminarE1.Visible = true;
		BListarE1.Visible = true;
		BAceptarE1.Visible = false;
		BCancelarE1.Visible = false;
		BFusionar.Visible = true;
		CHDual.Visible = false;
	}

	private void HabilitarBotones1G()
	{
		BCrearE1G.Visible = true;
		BModificarE1G.Visible = true;
		BEliminarE1G.Visible = true;
		BListarE1G.Visible = true;
		BAceptarE1G.Visible = false;
		BCancelarE1G.Visible = false;
	}

	private void DesHabilitarTextos1()
	{
		TBCodigoE1.ReadOnly = true;
		TBNombreE1.ReadOnly = true;
		TBIdE1.ReadOnly = true;
		CHBE1.Enabled = false;
		CHSIR.Enabled = false;
		CHSelE1.Enabled = false;
		CHSelE2.Enabled = false;
		RBnI1.Enabled = false;
		RBIp1.Enabled = false;
		RBIu1.Enabled = false;
		RBIa1.Enabled = false;
		RBP01.Enabled = false;
		RBIr1.Enabled = false;
		CHR1.Enabled = false;
		RBnI2.Enabled = false;
		RBIp2.Enabled = false;
		RBIu2.Enabled = false;
		RBIa2.Enabled = false;
		RBP02.Enabled = false;
		RBIr2.Enabled = false;
		CHR2.Enabled = false;
		TBInicialE1.ReadOnly = true;
		TBCupoE1.ReadOnly = true;
		TBAdicionalE1.ReadOnly = true;
		RBFGlo.Enabled = false;
		RBWGlo.Enabled = false;
		RBFPro.Enabled = false;
		RBWPro.Enabled = false;
		CBFormato.Enabled = false;
		CBFormatoW.Enabled = false;
		DGVElemento1.Enabled = true;
		TBWeb.ReadOnly = true;
		TBAcceso.ReadOnly = true;
		RBTodas.Enabled = false;
		RBMenos.Enabled = false;
		RBSolo.Enabled = false;
		DGVAgrupacion1.ReadOnly = true;
	}

	private void DesHabilitarTextos1G()
	{
		TBNombreE1G.ReadOnly = true;
		TBCuposE1G.ReadOnly = true;
		TBUbicacionE1G.ReadOnly = true;
		DGVAgrupacion.ReadOnly = true;
		DGVElemento1G.Enabled = true;
	}

	private void HabilitarTextos1()
	{
		TBCodigoE1.ReadOnly = false;
		TBNombreE1.ReadOnly = false;
		TBIdE1.ReadOnly = false;
		CHBE1.Enabled = true;
		CHSIR.Enabled = true;
		CHSelE1.Enabled = true;
		CHSelE2.Enabled = true;
		RBnI1.Enabled = true;
		RBIp1.Enabled = true;
		RBIu1.Enabled = true;
		RBIa1.Enabled = true;
		RBP01.Enabled = true;
		RBIr1.Enabled = true;
		CHR1.Enabled = true;
		RBnI2.Enabled = true;
		RBIp2.Enabled = true;
		RBIu2.Enabled = true;
		RBIa2.Enabled = true;
		RBP02.Enabled = true;
		RBIr2.Enabled = true;
		CHR2.Enabled = true;
		TBInicialE1.ReadOnly = false;
		TBCupoE1.ReadOnly = false;
		TBAdicionalE1.ReadOnly = false;
		RBFGlo.Enabled = true;
		RBWGlo.Enabled = true;
		RBFPro.Enabled = true;
		RBWPro.Enabled = true;
		CBFormato.Enabled = true;
		CBFormatoW.Enabled = true;
		DGVElemento1.Enabled = false;
		TBWeb.ReadOnly = false;
		TBAcceso.ReadOnly = false;
		RBTodas.Enabled = true;
		RBMenos.Enabled = true;
		RBSolo.Enabled = true;
		DGVAgrupacion1.ReadOnly = false;
	}

	private void HabilitarTextos1G()
	{
		TBNombreE1G.ReadOnly = false;
		TBCuposE1G.ReadOnly = false;
		TBUbicacionE1G.ReadOnly = false;
		DGVAgrupacion.ReadOnly = false;
		DGVElemento1G.Enabled = false;
	}

	public void LimpiarTextos1()
	{
		TBCodigoE1.Text = "";
		TBNombreE1.Text = "";
		TBIdE1.Text = "";
		CHBE1.Checked = false;
		CHSIR.Checked = false;
		CHSelE1.Checked = false;
		CHSelE2.Checked = false;
		TBInicialE1.Text = "";
		TBCupoE1.Text = "";
		TBAdicionalE1.Text = "";
		RBFGlo.Checked = true;
		RBWGlo.Checked = true;
		CBFormato.Text = "";
		CBFormatoW.Text = "";
		RBTodas.Checked = true;
		TBWeb.Text = "";
		TBAcceso.Text = "";
		RBnI1.Checked = true;
		RBnI2.Checked = true;
		CHR1.Checked = false;
		CHR2.Checked = false;
	}

	public void LimpiarTextos1G()
	{
		TBCodigoE1G.Text = "";
		TBNombreE1G.Text = "";
		TBCuposE1G.Text = "";
		TBUbicacionE1G.Text = "";
		LeerProcedencias();
	}

	public void LeerContenidoElemento1()
	{
		checked
		{
			try
			{
				TBCodigoE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[0].Value);
				TBNombreE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[1].Value);
				TBIdE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[2].Value);
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
				{
					CHBE1.Checked = true;
				}
				else
				{
					CHBE1.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[4].Value, "0", TextCompare: false))
				{
					CHSelE1.Checked = false;
					CHSelE2.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
				{
					CHSelE1.Checked = true;
					CHSelE2.Checked = false;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[4].Value, "2", TextCompare: false))
				{
					CHSelE1.Checked = false;
					CHSelE2.Checked = true;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[4].Value, "3", TextCompare: false))
				{
					CHSelE1.Checked = true;
					CHSelE2.Checked = true;
				}
				TBInicialE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[5].Value);
				TBCupoE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[6].Value);
				int num = Conversions.ToInteger(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[7].Value);
				if (num == 0)
				{
					RBFGlo.Checked = true;
					CBFormato.Text = "";
				}
				else
				{
					RBFPro.Checked = true;
					CBFormato.Text = Conversions.ToString(num);
				}
				int num2 = Conversions.ToInteger(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[8].Value);
				if (num2 == 0)
				{
					RBWGlo.Checked = true;
					CBFormatoW.Text = "";
				}
				else
				{
					RBWPro.Checked = true;
					CBFormatoW.Text = Conversions.ToString(num2);
				}
				string left = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[9].Value);
				if (Operators.CompareString(left, "0", TextCompare: false) == 0)
				{
					RBTodas.Checked = true;
				}
				if (Operators.CompareString(left, "1", TextCompare: false) == 0)
				{
					RBMenos.Checked = true;
				}
				if (Operators.CompareString(left, "2", TextCompare: false) == 0)
				{
					RBSolo.Checked = true;
				}
				TBAdicionalE1.Text = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[10].Value);
				string str = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[11].Value);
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
				if (Operators.ConditionalCompareObjectEqual(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[12].Value, "1", TextCompare: false))
				{
					CHSIR.Checked = true;
				}
				else
				{
					CHSIR.Checked = false;
				}
				string str2 = Conversions.ToString(DGVElemento1.Rows[DGVElemento1.CurrentRow.Index].Cells[13].Value);
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "0", TextCompare: false) == 0)
				{
					RBnI1.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "1", TextCompare: false) == 0)
				{
					RBIp1.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "2", TextCompare: false) == 0)
				{
					RBIu1.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "3", TextCompare: false) == 0)
				{
					RBIa1.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "4", TextCompare: false) == 0)
				{
					RBP01.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 1, 1), "5", TextCompare: false) == 0)
				{
					RBIr1.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 5, 1), "1", TextCompare: false) == 0)
				{
					CHR1.Checked = true;
				}
				else
				{
					CHR1.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "0", TextCompare: false) == 0)
				{
					RBnI2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "1", TextCompare: false) == 0)
				{
					RBIp2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "2", TextCompare: false) == 0)
				{
					RBIu2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "3", TextCompare: false) == 0)
				{
					RBIa2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "4", TextCompare: false) == 0)
				{
					RBP02.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 2, 1), "5", TextCompare: false) == 0)
				{
					RBIr2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str2, 4, 1), "1", TextCompare: false) == 0)
				{
					CHR2.Checked = true;
				}
				else
				{
					CHR2.Checked = false;
				}
				int num3 = DGVAgrupacion1.RowCount - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVAgrupacion1.Rows[num4].Cells[0].Value, right50, TextCompare: false))))
					{
						DGVAgrupacion1.Rows[num4].Cells[2].Value = true;
					}
					else
					{
						DGVAgrupacion1.Rows[num4].Cells[2].Value = false;
					}
					num4++;
				}
				if (!activoweb)
				{
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM procedenciasL WHERE codigo= '" + TBCodigoE1.Text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						if (Operators.CompareString(oleDbDataReader["correlativo"].ToString(), "0", TextCompare: false) == 0)
						{
							TBWeb.Text = (Conversions.ToInteger(oleDbDataReader["base"]) + 1).ToString();
						}
						else
						{
							TBWeb.Text = (Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1).ToString();
						}
						TBAcceso.Text = oleDbDataReader["acceso"].ToString();
					}
					else
					{
						TBWeb.Text = "";
						TBAcceso.Text = "";
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al mostrar contenido", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void LeerContenidoElemento1G()
	{
		TBCodigoE1G.Text = Conversions.ToString(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[0].Value);
		TBNombreE1G.Text = Conversions.ToString(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[1].Value);
		TBCuposE1G.Text = Conversions.ToString(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[2].Value);
		TBUbicacionE1G.Text = Conversions.ToString(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[3].Value);
		string text = Conversions.ToString(DGVElemento1G.Rows[DGVElemento1G.CurrentRow.Index].Cells[4].Value);
		LeerProcedencias();
		int length = text.Length;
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
				int num4 = DGVAgrupacion.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					num3 = num4;
					if (num6 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(Strings.Mid(text, num, 5).Trim(), DGVAgrupacion.Rows[num5].Cells[0].Value, TextCompare: false))
					{
						DGVAgrupacion.Rows[num5].Cells[2].Value = true;
						break;
					}
					num5++;
				}
				num += 5;
			}
		}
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
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L WHERE codigo= '" + codigo + "'", oleDbConnection);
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
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteProcedenciaWeb(string codigo)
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

	private string SgteCodigo(string tabla)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM agrupacionesL WHERE numero= 1 ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(checked(Conversions.ToInteger(oleDbDataReader["codigo"]) + 1));
			}
			return "1";
		}
	}

	private string ExisteCodigo(string servidor, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidor);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementos1L WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return Conversions.ToString(oleDbDataReader.HasRows);
		}
	}

	public bool BuscarCodigo(string tabla, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT codigo FROM " + tabla + " WHERE codigo= '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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
